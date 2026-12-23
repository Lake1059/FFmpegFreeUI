Imports System.IO
Imports System.Text
Imports System.Text.Json
Imports System.Text.Json.Serialization
Imports System.Security.Cryptography
Imports System.IO.Compression

Partial Public Class 编码队列_v6
    Private Class 队列持久化文件_v6
        <JsonRequired>
        Public Property 版本 As Integer = 3
        Public Property 序号 As Long
        <JsonIgnore>
        Public Property 增量长度 As Long
        <JsonRequired>
        Public Property 任务 As New List(Of 编码任务快照_v6)
        <JsonIgnore>
        Public Property 预设ID集合 As New HashSet(Of String)(StringComparer.Ordinal)
    End Class

    Friend Class 编码任务快照_v6
        Public Property ID As String
        Public Property 任务名称 As String
        Public Property 输入文件 As String
        Public Property 输出文件 As String
        Public Property 输出文件由自动命名生成 As Boolean
        <JsonIgnore>
        Public Property 预设数据 As 预设数据_v6
        Public Property 预设ID As String
        Public Property 命令行 As String
        Public Property 状态 As 编码任务状态_v6
        ' 只记录任务所属功能。可执行文件路径和转译后的参数仅在本次执行中使用。
        Public Property FFmpeg功能 As FFmpeg功能_v6 = FFmpeg功能_v6.主要编码任务
        Public Property 完成后自动调度队列 As Boolean = True
        Public Property 步骤 As List(Of 编码步骤快照_v6)
        Public Property 当前步骤索引 As Integer
        Public Property 允许自动启动 As Boolean
        Public Property 手动停止 As Boolean
        Public Property 进度 As 编码进度_v6
        Public Property 输入文件大小 As Long
        Public Property 媒体总时长 As String
        Public Property AviSynthCachePath As String
        Public Property VapourSynthCachePath As String
        Public Property 恢复进程ID As Integer
        Public Property 进程启动时间Utc As DateTime
        Public Property 已保存耗时 As TimeSpan
        Public Property 恢复输出大小KB As Long
    End Class

    Friend Class 编码步骤快照_v6
        Public Property 阶段 As 预设数据_v6.命令行阶段
        Public Property 显示名称 As String
        Public Property 命令行 As String
        Public Property 滤镜图 As String
        Public Property 映射参数 As String
        Public Property 输出滤镜参数 As String
        Public Property 需要媒体总时长 As Boolean
        Public Property 说明 As String
        Public Property 状态 As 编码步骤状态_v6
    End Class

    Private Class 队列检查点头_v6
        <JsonRequired>
        Public Property 序号 As Long
        <JsonRequired>
        Public Property 任务数 As Integer
        <JsonRequired>
        Public Property 预设数据表 As Dictionary(Of String, 预设数据_v6)
    End Class

    Private Class 队列增量_v6
        <JsonRequired>
        Public Property 序号 As Long
        Public Property 更新 As List(Of 编码任务快照_v6)
        <JsonRequired>
        Public Property 预设数据表 As Dictionary(Of String, 预设数据_v6)
        Public Property 删除 As List(Of String)
        Public Property 顺序 As List(Of String)
    End Class

    Private Const 队列日志标识 As String = "3FUI Queue Journal v3"
    Private Const 保存间隔毫秒 As Integer = 500
    Private Const 最小压缩阈值 As Long = 4L * 1024 * 1024
    Private Shared ReadOnly 队列Json选项 As New JsonSerializerOptions(JsonSO) With {
        .WriteIndented = False, .DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    }
    Private Shared ReadOnly 持久化路径 As String = Path.Combine(Application.StartupPath, "QueueTasks.json")
    Private Shared ReadOnly 持久化备份路径 As String = 持久化路径 & ".bak"
    Private Shared ReadOnly 持久化写入锁 As New Object
    ' 待写集合使用队列锁。写入方先取写入锁，再取队列锁；通知不等待磁盘 I/O。
    Private Shared ReadOnly 待写任务 As New HashSet(Of String)(StringComparer.Ordinal)
    Private Shared ReadOnly 待写新增任务 As New List(Of String)
    Private Shared 待写排序 As Boolean
    Private Shared 待修复副本 As Boolean
    Private Shared 持久化定时器 As System.Threading.Timer
    Private Shared 持久化定时器已预约 As Boolean
    Private Shared 写入序号 As Long
    Private Shared 检查点字节数 As Long
    Private Shared 增量字节数 As Long
    Private Shared ReadOnly 已保存预设ID集合 As New HashSet(Of String)(StringComparer.Ordinal)
    Private Shared ReadOnly 恢复监视器锁 As New Object
    Private Shared ReadOnly 恢复监视任务 As New HashSet(Of 编码任务_v6)
    Private Shared 恢复进程监视器 As System.Threading.Timer

    Friend Shared Sub 应用自恢复设置(启用 As Boolean)
        ' 等待正在写入的副本完成，再切换开关。已投递的回调也会在写入锁内检查开关。
        SyncLock 持久化写入锁
            SyncLock 队列锁
                设置_v6.实例对象.启用编码队列自恢复 = 启用
                If 启用 Then
                    ' 禁用期间不记录增量，重新启用时从当前队列重建两个副本。
                    待修复副本 = True
                    请求保存队列核心(延迟毫秒:=0)
                    Return
                End If
                持久化定时器?.Dispose()
                持久化定时器 = Nothing
                持久化定时器已预约 = False
                待写任务.Clear()
                待写新增任务.Clear()
                待写排序 = False
                待修复副本 = False
            End SyncLock
            检查点字节数 = 0
            增量字节数 = 0
            已保存预设ID集合.Clear()
            删除自恢复缓存()
        End SyncLock
    End Sub

    Private Shared Sub 删除自恢复缓存()
        Dim 错误列表 As New List(Of String)
        For Each 文件路径 In {持久化路径, 持久化备份路径, 未处理任务缓存文件路径}
            Try
                File.Delete(文件路径)
            Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is UnauthorizedAccessException
                错误列表.Add(ex.Message)
            End Try
        Next
        If 错误列表.Count > 0 Then Throw New IOException(String.Join(vbCrLf, 错误列表))
    End Sub

    ' 在队列锁内登记新增顺序，保证交叉通知不会改变任务的恢复顺序。
    Private Shared Sub 登记新增任务(task As 编码任务_v6)
        If Not 设置_v6.实例对象.启用编码队列自恢复 Then Return
        待写新增任务.Add(task.ID)
        待写任务.Add(task.ID)
    End Sub

    Private Shared Sub 请求保存队列核心(Optional 延迟毫秒 As Integer = 保存间隔毫秒, Optional 排序变更 As Boolean = False)
        If Not 设置_v6.实例对象.启用编码队列自恢复 Then Return
        If 排序变更 Then 待写排序 = True
        If 持久化定时器已预约 Then Return
        If 持久化定时器 Is Nothing Then
            持久化定时器 = New System.Threading.Timer(AddressOf 持久化计时到期)
        End If
        持久化定时器已预约 = True
        持久化定时器.Change(延迟毫秒, System.Threading.Timeout.Infinite)
    End Sub

    Friend Shared Sub 请求保存任务(task As 编码任务_v6)
        SyncLock 队列锁
            If Not 设置_v6.实例对象.启用编码队列自恢复 Then Return
            Dim current As 编码任务_v6 = Nothing
            If Not 任务索引.TryGetValue(task.ID, current) OrElse current IsNot task Then Return
            待写任务.Add(task.ID)
            请求保存队列核心()
        End SyncLock
    End Sub

    Public Shared Sub 立即保存队列(Optional 刷新运行任务 As Boolean = False)
        保存队列变更(刷新运行任务:=刷新运行任务)
    End Sub

    Private Shared Sub 持久化计时到期(state As Object)
        Try
            保存队列变更(计时到期:=True)
        Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is UnauthorizedAccessException
            Trace.TraceWarning("自动保存编码队列失败：" & ex.Message)
        End Try
    End Sub

    Private Shared Sub 保存队列变更(Optional 计时到期 As Boolean = False, Optional 刷新运行任务 As Boolean = False)
        SyncLock 持久化写入锁
            If Not 设置_v6.实例对象.启用编码队列自恢复 Then Return
            Dim checkpoint As List(Of 编码任务快照_v6) = Nothing
            Dim checkpointTasks As List(Of 编码任务_v6) = Nothing
            Dim deltaTasks As List(Of 编码任务_v6) = Nothing
            Dim delta As New 队列增量_v6 With {.序号 = 写入序号 + 1}
            Try
                SyncLock 队列锁
                    If 计时到期 Then 持久化定时器已预约 = False
                    If 刷新运行任务 Then
                        For Each task In 队列项目
                            If 是否进行中任务(task) OrElse task.正在执行 Then 待写任务.Add(task.ID)
                        Next
                    End If
                    If 待写任务.Count = 0 AndAlso Not 待写排序 AndAlso Not 待修复副本 Then Return
                    ' 即使只写成一个副本，下次写入也必须使用更大的序号。
                    写入序号 = delta.序号
                    If 待修复副本 OrElse 检查点字节数 = 0 OrElse 队列项目.Count = 0 OrElse
                       增量字节数 >= Math.Max(最小压缩阈值, 检查点字节数) Then
                        checkpointTasks = 队列项目.ToList()
                    Else
                        deltaTasks = New List(Of 编码任务_v6)
                        ' 新增的任务必须按入队顺序回放。其余更新保留原有位置。
                        For Each id In 待写新增任务
                            Dim task As 编码任务_v6 = Nothing
                            If 任务索引.TryGetValue(id, task) Then
                                deltaTasks.Add(task)
                                待写任务.Remove(id)
                            End If
                        Next
                        For Each id In 待写任务
                            Dim task As 编码任务_v6 = Nothing
                            If 任务索引.TryGetValue(id, task) Then
                                deltaTasks.Add(task)
                            Else
                                If delta.删除 Is Nothing Then delta.删除 = New List(Of String)
                                delta.删除.Add(id)
                            End If
                        Next
                        If 待写排序 Then delta.顺序 = 队列项目.Select(Function(task) task.ID).ToList()
                    End If
                    待写新增任务.Clear()
                    待写任务.Clear()
                    待写排序 = False
                End SyncLock

                If checkpointTasks IsNot Nothing Then
                    checkpoint = checkpointTasks.Select(Function(task) task.创建持久化快照()).ToList()
                ElseIf deltaTasks IsNot Nothing Then
                    delta.更新 = deltaTasks.Select(Function(task) task.创建持久化快照()).ToList()
                End If

                Dim 本次预设数据表 As Dictionary(Of String, 预设数据_v6)
                If checkpoint IsNot Nothing Then
                    本次预设数据表 = 生成持久化预设数据表(checkpoint, Nothing)
                    Dim size = 写入队列检查点(持久化路径, checkpoint, 本次预设数据表, delta.序号)
                    写入队列检查点(持久化备份路径, checkpoint, 本次预设数据表, delta.序号)
                    检查点字节数 = size
                    增量字节数 = 0
                Else
                    本次预设数据表 = 生成持久化预设数据表(delta.更新, 已保存预设ID集合)
                    delta.预设数据表 = 本次预设数据表
                    Dim data = 序列化压缩Json行(delta)
                    追加队列增量(持久化路径, data)
                    追加队列增量(持久化备份路径, data)
                    增量字节数 += data.Length + 1L
                End If
                If checkpoint IsNot Nothing Then
                    已保存预设ID集合.Clear()
                    For Each id In 本次预设数据表.Keys
                        已保存预设ID集合.Add(id)
                    Next
                Else
                    已保存预设ID集合.UnionWith(本次预设数据表.Keys)
                End If
                待修复副本 = False
            Catch
                ' 任一副本写入中断时不能继续追加。下次从当前队列重建两个副本。
                SyncLock 队列锁
                    待修复副本 = True
                    请求保存队列核心(延迟毫秒:=5000)
                End SyncLock
                Throw
            End Try
        End SyncLock
    End Sub

    Private Shared Function 生成持久化预设数据表(tasks As IEnumerable(Of 编码任务快照_v6), 已存在ID As HashSet(Of String)) As Dictionary(Of String, 预设数据_v6)
        Dim table As New Dictionary(Of String, 预设数据_v6)(StringComparer.Ordinal)
        Dim objectIds As New Dictionary(Of 预设数据_v6, String)
        For Each task In If(tasks, Enumerable.Empty(Of 编码任务快照_v6)())
            If task.预设数据 Is Nothing Then
                task.预设ID = Nothing
                Continue For
            End If
            Dim presetId As String = Nothing
            If Not objectIds.TryGetValue(task.预设数据, presetId) Then
                Dim bytes = JsonSerializer.SerializeToUtf8Bytes(task.预设数据, 队列Json选项)
                presetId = Convert.ToHexString(SHA256.HashData(bytes))
                objectIds.Add(task.预设数据, presetId)
            End If
            task.预设ID = presetId
            If Not table.ContainsKey(presetId) AndAlso (已存在ID Is Nothing OrElse Not 已存在ID.Contains(presetId)) Then
                table.Add(presetId, task.预设数据)
            End If
            task.预设数据 = Nothing
        Next
        Return table
    End Function

    Private Shared Function 序列化压缩Json行(Of T)(value As T) As Byte()
        Using buffer As New MemoryStream()
            Using gzip As New GZipStream(buffer, CompressionLevel.Optimal, leaveOpen:=True)
                JsonSerializer.Serialize(gzip, value, 队列Json选项)
            End Using
            Return Encoding.ASCII.GetBytes(Convert.ToBase64String(buffer.ToArray()))
        End Using
    End Function

    Private Shared Function 反序列化压缩Json行(Of T)(line As String) As T
        Dim compressed = Convert.FromBase64String(line)
        Using buffer As New MemoryStream(compressed, writable:=False)
            Using gzip As New GZipStream(buffer, CompressionMode.Decompress)
                Return JsonSerializer.Deserialize(Of T)(gzip, 队列Json选项)
            End Using
        End Using
    End Function

    Private Shared Function 写入队列检查点(文件路径 As String, tasks As List(Of 编码任务快照_v6), 预设数据表 As Dictionary(Of String, 预设数据_v6), 序号 As Long) As Long
        Dim size As Long
        原子文件写入_v6.写入流(文件路径,
            Sub(stream)
                stream.Write(Encoding.ASCII.GetBytes(队列日志标识 & vbLf))
                JsonSerializer.Serialize(stream, New 队列检查点头_v6 With {.序号 = 序号, .任务数 = tasks.Count, .预设数据表 = 预设数据表}, 队列Json选项)
                stream.WriteByte(10)
                stream.Write(序列化压缩Json行(tasks))
                stream.WriteByte(10)
                size = stream.Position
            End Sub, 刷新到磁盘:=True)
        Return size
    End Function

    Private Shared Sub 追加队列增量(文件路径 As String, data As Byte())
        Using stream As New FileStream(文件路径, FileMode.Open, FileAccess.Write, FileShare.Read)
            stream.Seek(0, SeekOrigin.End)
            stream.Write(data)
            ' 换行作为提交标记，恢复时忽略未写完的尾记录。
            stream.WriteByte(10)
            stream.Flush(True)
        End Using
    End Sub

    Private Shared Sub 校验任务快照(item As 编码任务快照_v6)
        If item Is Nothing OrElse String.IsNullOrWhiteSpace(item.ID) OrElse
           (item.步骤 IsNot Nothing AndAlso item.步骤.Any(Function(stepItem) stepItem Is Nothing)) Then
            Throw New InvalidDataException("队列持久化文件包含无效任务")
        End If
    End Sub

    Private Shared Function 读取队列日志(reader As StreamReader, 尾行完整 As Boolean) As 队列持久化文件_v6
        Dim header = JsonSerializer.Deserialize(Of 队列检查点头_v6)(If(reader.ReadLine(), ""), 队列Json选项)
        If header Is Nothing OrElse header.序号 <= 0 OrElse header.任务数 < 0 OrElse header.预设数据表 Is Nothing Then Throw New InvalidDataException("队列检查点无效")
        Dim sequence = header.序号
        Dim presetTable = New Dictionary(Of String, 预设数据_v6)(header.预设数据表, StringComparer.Ordinal)
        Dim tasks As New LinkedList(Of 编码任务快照_v6)
        Dim byId As New Dictionary(Of String, LinkedListNode(Of 编码任务快照_v6))(StringComparer.Ordinal)
        Dim checkpointLine = reader.ReadLine()
        If String.IsNullOrWhiteSpace(checkpointLine) Then Throw New InvalidDataException("队列检查点未写完")
        Dim checkpointTasks = 反序列化压缩Json行(Of List(Of 编码任务快照_v6))(checkpointLine)
        If checkpointTasks Is Nothing OrElse checkpointTasks.Count <> header.任务数 Then Throw New InvalidDataException("队列检查点任务数无效")
        For Each item In checkpointTasks
            校验任务快照(item)
            解析任务预设(item, presetTable)
            If byId.ContainsKey(item.ID) Then Throw New InvalidDataException("队列检查点包含重复任务")
            byId.Add(item.ID, tasks.AddLast(item))
        Next

        If Not 尾行完整 AndAlso reader.EndOfStream Then Throw New InvalidDataException("队列检查点未写完")
        Dim deltaBytes As Long
        While Not reader.EndOfStream
            Dim line = reader.ReadLine()
            If Not 尾行完整 AndAlso reader.EndOfStream Then Exit While
            Dim delta = 反序列化压缩Json行(Of 队列增量_v6)(line)
            If delta Is Nothing OrElse delta.序号 <> sequence + 1 OrElse delta.预设数据表 Is Nothing Then Throw New InvalidDataException("队列增量序号无效")
            For Each entry In delta.预设数据表
                If String.IsNullOrWhiteSpace(entry.Key) OrElse entry.Value Is Nothing Then Throw New InvalidDataException("队列增量包含无效预设")
                presetTable(entry.Key) = entry.Value
            Next
            If delta.删除 IsNot Nothing Then
                For Each id In delta.删除
                    If String.IsNullOrWhiteSpace(id) Then Throw New InvalidDataException("队列增量包含无效的删除项")
                    Dim node As LinkedListNode(Of 编码任务快照_v6) = Nothing
                    If byId.Remove(id, node) Then tasks.Remove(node)
                Next
            End If
            If delta.更新 IsNot Nothing Then
                For Each item In delta.更新
                    校验任务快照(item)
                    解析任务预设(item, presetTable)
                    Dim node As LinkedListNode(Of 编码任务快照_v6) = Nothing
                    If byId.TryGetValue(item.ID, node) Then
                        node.Value = item
                    Else
                        byId.Add(item.ID, tasks.AddLast(item))
                    End If
                Next
            End If
            If delta.顺序 IsNot Nothing Then
                If delta.顺序.Count <> tasks.Count OrElse delta.顺序.Distinct(StringComparer.Ordinal).Count() <> tasks.Count Then
                    Throw New InvalidDataException("队列增量的任务顺序无效")
                End If
                For Each id In delta.顺序
                    Dim node As LinkedListNode(Of 编码任务快照_v6) = Nothing
                    If String.IsNullOrWhiteSpace(id) OrElse Not byId.TryGetValue(id, node) Then Throw New InvalidDataException("队列增量的任务顺序无效")
                    tasks.Remove(node)
                    tasks.AddLast(node)
                Next
            End If
            sequence = delta.序号
            deltaBytes += Encoding.UTF8.GetByteCount(line) + 1L
        End While
        Return New 队列持久化文件_v6 With {
            .序号 = sequence, .增量长度 = deltaBytes, .任务 = tasks.ToList(),
            .预设ID集合 = New HashSet(Of String)(presetTable.Keys, StringComparer.Ordinal)
        }
    End Function

    Private Shared Sub 解析任务预设(task As 编码任务快照_v6, presetTable As Dictionary(Of String, 预设数据_v6))
        If String.IsNullOrWhiteSpace(task.预设ID) Then
            task.预设数据 = Nothing
            Return
        End If
        If Not presetTable.TryGetValue(task.预设ID, task.预设数据) OrElse task.预设数据 Is Nothing Then Throw New InvalidDataException("队列任务引用了不存在的预设")
    End Sub

    Private Shared Function 尝试读取队列快照(文件路径 As String, 读取错误 As List(Of String), ByRef 需要修复 As Boolean) As 队列持久化文件_v6
        Try
            Using stream As New FileStream(文件路径, FileMode.Open, FileAccess.Read, FileShare.Read)
                If stream.Length = 0 Then Throw New InvalidDataException("队列文件为空")
                stream.Seek(-1, SeekOrigin.End)
                Dim 尾行完整 = stream.ReadByte() = 10
                stream.Position = 0
                Using reader As New StreamReader(stream, Encoding.UTF8)
                    Dim firstLine = reader.ReadLine()
                    If firstLine <> 队列日志标识 Then Return Nothing
                    需要修复 = Not 尾行完整
                    Return 读取队列日志(reader, 尾行完整)
                End Using
            End Using
        Catch ex As FileNotFoundException
            Return Nothing
        Catch ex As Exception When TypeOf ex Is JsonException OrElse TypeOf ex Is InvalidDataException OrElse TypeOf ex Is FormatException
            Dim 归档路径 = 文件路径 & ".corrupt-" & Guid.NewGuid().ToString("N")
            Try
                File.Move(文件路径, 归档路径)
                读取错误.Add($"{ex.Message}{vbCrLf}原文件已保留在 {归档路径}")
            Catch archiveError As Exception When TypeOf archiveError Is IOException OrElse TypeOf archiveError Is UnauthorizedAccessException
                读取错误.Add($"{ex.Message}{vbCrLf}无法归档 {文件路径}：{archiveError.Message}")
            End Try
            Return Nothing
        Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is UnauthorizedAccessException
            读取错误.Add($"无法读取 {文件路径}：{ex.Message}")
            Return Nothing
        End Try
    End Function

    Public Shared Function 恢复持久化队列() As Integer
        Dim snapshot As 队列持久化文件_v6
        Dim 读取错误 As New List(Of String)
        Dim 需要修复 As Boolean
        SyncLock 持久化写入锁
            If Not 设置_v6.实例对象.启用编码队列自恢复 Then
                删除自恢复缓存()
                Return 0
            End If
            snapshot = 尝试读取队列快照(持久化路径, 读取错误, 需要修复)
            Dim mainFile As New FileInfo(持久化路径)
            Dim backupFile As New FileInfo(持久化备份路径)
            If snapshot Is Nothing OrElse 需要修复 OrElse Not backupFile.Exists OrElse mainFile.Length <> backupFile.Length Then
                Dim backup = 尝试读取队列快照(持久化备份路径, 读取错误, False)
                If backup IsNot Nothing AndAlso (snapshot Is Nothing OrElse backup.序号 > snapshot.序号) Then snapshot = backup
                需要修复 = snapshot IsNot Nothing
            End If
            If snapshot IsNot Nothing Then
                已保存预设ID集合.Clear()
                已保存预设ID集合.UnionWith(snapshot.预设ID集合)
                写入序号 = snapshot.序号
                If Not 需要修复 Then
                    增量字节数 = snapshot.增量长度
                    检查点字节数 = mainFile.Length - 增量字节数
                End If
            End If
        End SyncLock
        If snapshot Is Nothing Then
            If 读取错误.Count > 0 Then Throw New InvalidDataException(String.Join(vbCrLf, 读取错误))
            Return 0
        End If
        Dim restored As New List(Of 编码任务_v6)(snapshot.任务.Count)
        Dim 已结束的进程 As New List(Of 编码任务_v6)
        For Each item In snapshot.任务
            If item.预设数据 IsNot Nothing AndAlso Not item.预设数据.是队列快照 Then
                预设管理_v6.初始化空集合(item.预设数据)
                item.预设数据.是队列快照 = True
            End If
            Dim task As New 编码任务_v6 With {
                .ID = item.ID, .任务名称 = If(item.任务名称, ""), .输入文件 = If(item.输入文件, ""), .输出文件 = If(item.输出文件, ""),
                .输出文件由自动命名生成 = item.输出文件由自动命名生成,
                .预设数据 = item.预设数据,
                .命令行 = If(item.命令行, ""), .状态 = item.状态,
                .完成后自动调度队列 = item.完成后自动调度队列, .FFmpeg功能 = item.FFmpeg功能,
                .步骤 = If(item.步骤, New List(Of 编码步骤快照_v6)()).Select(Function(stepItem) New 编码步骤_v6 With {
                    .阶段 = stepItem.阶段, .显示名称 = If(stepItem.显示名称, ""), .命令行 = If(stepItem.命令行, ""),
                    .滤镜图 = If(stepItem.滤镜图, ""), .映射参数 = If(stepItem.映射参数, ""),
                    .输出滤镜参数 = If(stepItem.输出滤镜参数, ""), .需要媒体总时长 = stepItem.需要媒体总时长,
                    .说明 = If(stepItem.说明, ""), .状态 = stepItem.状态
                }).ToList(),
                .当前步骤索引 = item.当前步骤索引, .允许自动启动 = item.允许自动启动 AndAlso item.完成后自动调度队列,
                .手动停止 = item.手动停止, .进度 = If(item.进度, New 编码进度_v6),
                .输入文件大小 = item.输入文件大小, .媒体总时长 = If(item.媒体总时长, ""),
                .AviSynthCachePath = If(item.AviSynthCachePath, ""), .VapourSynthCachePath = If(item.VapourSynthCachePath, ""),
                .恢复进程ID = item.恢复进程ID, .进程启动时间Utc = item.进程启动时间Utc, .已保存耗时 = item.已保存耗时,
                .恢复输出大小KB = item.恢复输出大小KB
            }
            If task.状态 = 编码任务状态_v6.正在处理 OrElse task.状态 = 编码任务状态_v6.已暂停 Then
                ' 即使快照恰好写在两个进程之间，也要把中断的步骤一并收尾。
                task.恢复进程仍在运行 = True
                If task.检查恢复进程() Then
                    If task.状态 = 编码任务状态_v6.正在处理 Then task.任务耗时计时器.Start()
                Else
                    已结束的进程.Add(task)
                End If
            Else
                task.恢复进程ID = 0
            End If
            restored.Add(task)
        Next
        SyncLock 队列锁
            If restored.Any(Function(item) 任务索引.ContainsKey(item.ID)) Then Throw New InvalidOperationException("当前队列已包含要恢复的任务。")
            队列项目.AddRange(restored)
            For Each task In restored
                任务索引.Add(task.ID, task)
            Next
            待修复副本 = 需要修复
            For Each task In 已结束的进程
                待写任务.Add(task.ID)
            Next
            If 待修复副本 OrElse 待写任务.Count > 0 Then 请求保存队列核心()
        End SyncLock
        SyncLock 恢复监视器锁
            For Each task In restored
                If task.恢复进程仍在运行 Then 恢复监视任务.Add(task)
            Next
            If 恢复监视任务.Count > 0 AndAlso 恢复进程监视器 Is Nothing Then
                恢复进程监视器 = New System.Threading.Timer(AddressOf 检查恢复进程计时到期, Nothing, 1000, System.Threading.Timeout.Infinite)
            End If
        End SyncLock
        If restored.Count > 0 Then RaiseEvent 队列已变化()
        删除未处理任务缓存()
        Return restored.Count
    End Function

    Private Shared Sub 检查恢复进程计时到期(state As Object)
        Dim watching As 编码任务_v6()
        SyncLock 恢复监视器锁
            watching = 恢复监视任务.ToArray()
        End SyncLock
        Dim changed As Boolean
        Try
            For Each task In watching
                Try
                    If task.恢复进程仍在运行 AndAlso task.检查恢复进程() Then Continue For
                    取消监视恢复任务(task)
                    changed = True
                    通知任务更新(task)
                Catch ex As IOException
                    Trace.TraceWarning("检查恢复进程失败：" & ex.Message)
                End Try
            Next
            If changed Then
                Try
                    立即保存队列()
                Finally
                    请求自动调度()
                End Try
            End If
        Catch ex As Exception
            Trace.TraceWarning("检查恢复队列失败：" & ex.Message)
        Finally
            SyncLock 恢复监视器锁
                If 恢复监视任务.Count = 0 Then
                    恢复进程监视器.Dispose()
                    恢复进程监视器 = Nothing
                Else
                    恢复进程监视器.Change(2000, System.Threading.Timeout.Infinite)
                End If
            End SyncLock
        End Try
    End Sub

    Friend Shared Sub 取消监视恢复任务(task As 编码任务_v6)
        SyncLock 恢复监视器锁
            恢复监视任务.Remove(task)
        End SyncLock
    End Sub

End Class
