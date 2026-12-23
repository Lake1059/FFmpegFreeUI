Imports System.Globalization
Imports System.IO
Imports System.Text

Public Enum 编码任务状态_v6
    未处理 = 0
    正在处理 = 1
    已暂停 = 2
    已完成 = 10
    已停止 = 20
    错误 = 99
End Enum

Public Enum 编码步骤状态_v6
    未处理 = 0
    正在处理 = 1
    已完成 = 10
    已停止 = 20
    错误 = 99
End Enum

Public Enum 编码任务日志类别_v6
    系统 = 0
    输出 = 1
    进度 = 2
    错误 = 3
End Enum

Public Class 编码任务日志条目_v6
    Public Property 序号 As Long
    Public Property 时间 As DateTime
    Public Property 阶段名 As String = ""
    Public Property 文本 As String = ""
    Public Property 类别 As 编码任务日志类别_v6 = 编码任务日志类别_v6.输出
    Public Property 是否错误 As Boolean = False
End Class

Friend Enum 编码任务日志显示模式_v6
    全部输出
    最新输出不含进度
    仅错误信息
    当前阶段输出
    进度日志
End Enum

Friend Structure 编码任务日志读取位置_v6
    Public 日志代数 As Long
    Public 进度日志代数 As Long
    Public 非进度行数 As Integer
    Public 最后序号 As Long
End Structure

Partial Public Class 编码任务_v6
    Public Property ID As String = Guid.NewGuid().ToString("N")
    Public Property 任务名称 As String = ""
    Public Property 输入文件 As String = ""
    Public Property 输出文件 As String = ""
    Public Property 输出文件由自动命名生成 As Boolean = False
    Public Property 预设数据 As 预设数据_v6
    Public Property 命令行 As String = ""
    Public Property 状态 As 编码任务状态_v6 = 编码任务状态_v6.未处理
    Public Property FFmpeg功能 As FFmpeg功能_v6 = FFmpeg功能_v6.主要编码任务
    Public Property 完成后自动调度队列 As Boolean = True
    Public Property 步骤 As New List(Of 编码步骤_v6)
    Public Property 当前步骤索引 As Integer = -1
    Public Property 允许自动启动 As Boolean = 设置_v6.实例对象.自动开始任务选项 = 0
    Public Property 手动停止 As Boolean = False
    Public Property 进度 As New 编码进度_v6
    Public Property 任务耗时计时器 As New Stopwatch
    Public Property 输入文件大小 As Long = 0
    Public Property 媒体总时长 As String = ""
    Public Property AviSynthCachePath As String = ""
    Public Property VapourSynthCachePath As String = ""
    Public Property 恢复进程ID As Integer
    Public Property 恢复进程仍在运行 As Boolean
    Public Property 进程启动时间Utc As DateTime
    Public Property 已保存耗时 As TimeSpan
    Public Property 恢复输出大小KB As Long
    Public ReadOnly Property 总耗时 As TimeSpan
        Get
            Return 已保存耗时 + 任务耗时计时器.Elapsed
        End Get
    End Property

    Private 当前进程 As Process
    Private ReadOnly 状态锁 As New Object
    Private ReadOnly 输出锁 As New Object
    Private ReadOnly 进度锁 As New Object
    Private Const 单条进度日志最大字符数 As Integer = 256
    Private Structure 日志行
        Public 序号 As Long
        Public 阶段名 As String
        Public 文本 As String
        Public 是否错误 As Boolean
    End Structure

    Private 进度日志 As Queue(Of 日志行)
    Private 非进度日志 As List(Of 日志行)
    Private 日志代数 As Long
    Private 进度日志代数 As Long
    Private 窗口日志序号 As Long
    Private 最新底部日志 As 日志行
    Private 上次进度保存请求 As Long = -500
    Private 正在执行标记 As Boolean = False
    Private 已实际开始标记 As Boolean = False
    Private 启动准备异常 As Exception
    Private 当前执行已请求停止 As Boolean = False
    Private 执行版本 As Long = 0
    Private ReadOnly 输出事件锁 As New Object
    Private Const 单条日志最大字符数 As Integer = 16 * 1024
    Private 日志序号 As Long = 0
    Private 上次进度通知时间 As Long = -1000

    Public ReadOnly Property 可移除 As Boolean
        Get
            Return Not 正在执行 AndAlso (状态 = 编码任务状态_v6.未处理 OrElse 状态 = 编码任务状态_v6.已完成 OrElse 状态 = 编码任务状态_v6.已停止 OrElse 状态 = 编码任务状态_v6.错误)
        End Get
    End Property

    Public ReadOnly Property 可重置 As Boolean
        Get
            Return Not 正在执行 AndAlso (状态 = 编码任务状态_v6.已完成 OrElse 状态 = 编码任务状态_v6.已停止 OrElse 状态 = 编码任务状态_v6.错误)
        End Get
    End Property

    Public ReadOnly Property 可停止 As Boolean
        Get
            Return 状态 = 编码任务状态_v6.正在处理 OrElse 状态 = 编码任务状态_v6.已暂停 OrElse 状态 = 编码任务状态_v6.错误
        End Get
    End Property

    Public ReadOnly Property 可排序 As Boolean
        Get
            Return Not 正在执行 AndAlso 状态 <> 编码任务状态_v6.正在处理 AndAlso 状态 <> 编码任务状态_v6.已暂停
        End Get
    End Property

    Public ReadOnly Property 当前步骤 As 编码步骤_v6
        Get
            Dim items = 步骤
            Dim index = 当前步骤索引
            If index < 0 OrElse index >= items.Count Then Return Nothing
            Return items(index)
        End Get
    End Property

    Public ReadOnly Property 当前进程ID As Integer
        Get
            Try
                Dim process = 当前进程
                If process Is Nothing Then
                    If 恢复进程仍在运行 OrElse 状态 = 编码任务状态_v6.正在处理 OrElse 状态 = 编码任务状态_v6.已暂停 Then Return 恢复进程ID
                    Return 0
                End If
                If process.HasExited Then Return 0
                Return process.Id
            Catch
                Return 0
            End Try
        End Get
    End Property

    Friend Function 检查恢复进程() As Boolean
        SyncLock 状态锁
            ' 手动停止或重置可能发生在监视器获取任务列表之后。
            If Not 恢复进程仍在运行 Then Return False
            Try
                Using recoveredProcess = 打开匹配的恢复进程()
                    If recoveredProcess IsNot Nothing Then Return True
                End Using
            Catch ex As ComponentModel.Win32Exception
                Throw New IOException("无法检查恢复任务的进程身份：" & 恢复进程ID, ex)
            End Try
            恢复进程仍在运行 = False
            恢复进程ID = 0
            进程启动时间Utc = DateTime.MinValue
            任务耗时计时器.Stop()
            If 当前步骤?.状态 = 编码步骤状态_v6.正在处理 Then 当前步骤.状态 = 编码步骤状态_v6.已停止
            状态 = 编码任务状态_v6.已停止
            Return False
        End SyncLock
    End Function

    Private Function 打开匹配的恢复进程() As Process
        If 恢复进程ID <= 0 OrElse 进程启动时间Utc = DateTime.MinValue Then Return Nothing
        Dim process As Process = Nothing
        Try
            process = Process.GetProcessById(恢复进程ID)
            ' 固定进程句柄，避免身份校验后对复用 PID 的新进程执行控制。
            Dim handle = process.Handle
            If Not process.HasExited AndAlso process.StartTime.ToUniversalTime() = 进程启动时间Utc Then
                Dim result = process
                process = Nothing
                Return result
            End If
        Catch ex As ArgumentException
        Catch ex As InvalidOperationException
        Finally
            process?.Dispose()
        End Try
        Return Nothing
    End Function

    ' 队列锁负责筛选未处理任务；与后台快照共用状态锁，避免写出新预设和旧步骤的组合。
    Friend Sub 替换预设快照(snapshot As 预设数据_v6)
        SyncLock 状态锁
            预设数据 = snapshot
            If 输出文件由自动命名生成 Then
                输出文件 = ""
                输出文件由自动命名生成 = False
            End If
            步骤 = New List(Of 编码步骤_v6)
            当前步骤索引 = -1
            媒体总时长 = ""
            AviSynthCachePath = ""
            VapourSynthCachePath = ""
            进度 = New 编码进度_v6
        End SyncLock
    End Sub

    Friend Function 创建持久化快照() As 编码队列_v6.编码任务快照_v6
        SyncLock 状态锁
            Dim progressCopy As 编码进度_v6 = Nothing
            Dim needsProgress = 状态 = 编码任务状态_v6.正在处理 OrElse 状态 = 编码任务状态_v6.已暂停
            If needsProgress Then
                SyncLock 进度锁
                    progressCopy = 进度?.创建持久化副本()
                End SyncLock
            End If
            ' 同批任务可以共享只读预设；编辑任务时替换实例，避免修改共享数据。
            Return New 编码队列_v6.编码任务快照_v6 With {
                .ID = ID, .任务名称 = If(任务名称, Nothing), .输入文件 = If(输入文件, Nothing), .输出文件 = If(输出文件, Nothing),
                .输出文件由自动命名生成 = 输出文件由自动命名生成, .预设数据 = 预设数据,
                .命令行 = If(String.IsNullOrEmpty(命令行), Nothing, 命令行), .状态 = 状态, .完成后自动调度队列 = 完成后自动调度队列, .FFmpeg功能 = FFmpeg功能,
                .步骤 = If(步骤 Is Nothing OrElse 步骤.Count = 0, Nothing, 步骤.Select(Function(item) New 编码队列_v6.编码步骤快照_v6 With {
                    .阶段 = item.阶段, .显示名称 = item.显示名称, .命令行 = item.命令行,
                    .滤镜图 = item.滤镜图, .映射参数 = item.映射参数, .输出滤镜参数 = item.输出滤镜参数,
                    .需要媒体总时长 = item.需要媒体总时长, .说明 = item.说明, .状态 = item.状态
                }).ToList()),
                .当前步骤索引 = 当前步骤索引, .允许自动启动 = 允许自动启动, .手动停止 = 手动停止,
                .进度 = If(Not needsProgress OrElse progressCopy Is Nothing OrElse progressCopy.没有可恢复进度, Nothing, progressCopy),
                .输入文件大小 = 输入文件大小, .媒体总时长 = If(String.IsNullOrEmpty(媒体总时长), Nothing, 媒体总时长),
                .AviSynthCachePath = If(String.IsNullOrEmpty(AviSynthCachePath), Nothing, AviSynthCachePath),
                .VapourSynthCachePath = If(String.IsNullOrEmpty(VapourSynthCachePath), Nothing, VapourSynthCachePath),
                .恢复进程ID = 恢复进程ID, .进程启动时间Utc = 进程启动时间Utc, .已保存耗时 = 总耗时,
                .恢复输出大小KB = If(needsProgress, If(progressCopy?.输出大小KB, 恢复输出大小KB), 0L)
            }
        End SyncLock
    End Function

    Public ReadOnly Property 正在执行 As Boolean
        Get
            SyncLock 状态锁
                Return 正在执行标记
            End SyncLock
        End Get
    End Property

    Public ReadOnly Property 已实际开始 As Boolean
        Get
            SyncLock 状态锁
                Return 已实际开始标记
            End SyncLock
        End Get
    End Property

    Friend ReadOnly Property 可自动开始 As Boolean
        Get
            SyncLock 状态锁
                Return 状态 = 编码任务状态_v6.未处理 AndAlso 完成后自动调度队列 AndAlso 允许自动启动 AndAlso
                       Not 已实际开始标记 AndAlso Not 正在执行标记
            End SyncLock
        End Get
    End Property

    Friend Function 开始执行() As Long
        SyncLock 状态锁
            If 正在执行标记 OrElse 状态 <> 编码任务状态_v6.未处理 Then Return 0
            正在执行标记 = True
            已实际开始标记 = True
            启动准备异常 = Nothing
            当前执行已请求停止 = False
            手动停止 = False
            状态 = 编码任务状态_v6.正在处理
            执行版本 += 1
            Return 执行版本
        End SyncLock
    End Function

    Friend Function 结束执行() As Boolean
        SyncLock 状态锁
            Dim result = 当前执行已请求停止
            正在执行标记 = False
            If result Then 已实际开始标记 = False
            当前执行已请求停止 = False
            Return result
        End SyncLock
    End Function

    Friend Sub 准备启动输出文件()
        Try
            编码队列_v6.为任务保留输出文件(Me)
        Catch ex As Exception
            ' 交给执行流程统一记录失败、清理资源并推进队列。
            启动准备异常 = ex
        End Try
    End Sub

    Private Function 是当前执行(执行标识 As Long) As Boolean
        SyncLock 状态锁
            Return 正在执行标记 AndAlso 执行版本 = 执行标识
        End SyncLock
    End Function

    Public ReadOnly Property 当前进程名称 As String
        Get
            Try
                Dim process = 当前进程
                If process Is Nothing OrElse process.HasExited Then Return ""
                Dim fileName = If(process.StartInfo?.FileName, "")
                If String.IsNullOrWhiteSpace(fileName) Then Return "ffmpeg"
                Return Path.GetFileNameWithoutExtension(fileName)
            Catch
                Return ""
            End Try
        End Get
    End Property

    Friend Function 读取底部日志() As (文本 As String, 是否错误 As Boolean)
        SyncLock 进度锁
            Return (最新底部日志.文本, 最新底部日志.是否错误)
        End SyncLock
    End Function

    Friend Function 读取新增日志(模式 As 编码任务日志显示模式_v6, 阶段名 As String,
                                 ByRef 位置 As 编码任务日志读取位置_v6, ByRef 需要重载 As Boolean) As String()
        Dim includeProgress = 模式 = 编码任务日志显示模式_v6.全部输出 OrElse
                              模式 = 编码任务日志显示模式_v6.当前阶段输出 OrElse
                              模式 = 编码任务日志显示模式_v6.进度日志
        Dim entries As List(Of 日志行) = Nothing
        Dim progressStart As Integer
        SyncLock 进度锁
            需要重载 = 位置.日志代数 <> 日志代数 OrElse (includeProgress AndAlso 位置.进度日志代数 <> 进度日志代数)
            If 需要重载 Then 位置 = New 编码任务日志读取位置_v6 With {.日志代数 = 日志代数, .进度日志代数 = 进度日志代数}
            If 位置.最后序号 = 窗口日志序号 Then Return Array.Empty(Of String)()

            entries = New List(Of 日志行)()

            If 非进度日志 IsNot Nothing AndAlso 模式 <> 编码任务日志显示模式_v6.进度日志 Then
                For i = 位置.非进度行数 To 非进度日志.Count - 1
                    Dim entry = 非进度日志(i)
                    If 日志行符合筛选(entry, 模式, 阶段名) Then entries.Add(entry)
                Next
                位置.非进度行数 = 非进度日志.Count
            End If
            progressStart = entries.Count
            If includeProgress AndAlso 进度日志 IsNot Nothing Then
                For Each entry In 进度日志
                    If entry.序号 > 位置.最后序号 AndAlso 日志行符合筛选(entry, 模式, 阶段名) Then entries.Add(entry)
                Next
            End If
            位置.最后序号 = 窗口日志序号
        End SyncLock

        ' 两段分别有序，在锁外线性归并。进度环形队列滚动时不必反复排序完整日志。
        If entries.Count = 0 Then Return Array.Empty(Of String)()
        Dim result(entries.Count - 1) As String
        Dim normal = 0, progress = progressStart
        For i = 0 To result.Length - 1
            If progress = entries.Count OrElse (normal < progressStart AndAlso entries(normal).序号 < entries(progress).序号) Then
                result(i) = entries(normal).文本
                normal += 1
            Else
                result(i) = entries(progress).文本
                progress += 1
            End If
        Next
        Return result
    End Function

    Private Shared Function 日志行符合筛选(entry As 日志行, 模式 As 编码任务日志显示模式_v6, 阶段名 As String) As Boolean
        Select Case 模式
            Case 编码任务日志显示模式_v6.仅错误信息
                Return entry.是否错误
            Case 编码任务日志显示模式_v6.当前阶段输出
                Return Not String.IsNullOrEmpty(阶段名) AndAlso String.Equals(entry.阶段名, 阶段名, StringComparison.Ordinal)
            Case Else
                Return True
        End Select
    End Function

    Friend Sub 应用进度日志保留设置()
        SyncLock 进度锁
            If 进度日志 Is Nothing Then Return
            Dim limit = 设置_v6.实例对象.进度日志保留条数
            If limit = 0 Then
                进度日志 = Nothing
                进度日志代数 += 1
                Return
            End If
            If 进度日志.Count > limit Then
                While 进度日志.Count > limit
                    进度日志.Dequeue()
                End While
                进度日志代数 += 1
            End If
            If 进度日志.Capacity > limit Then 进度日志.TrimExcess(limit)
        End SyncLock
    End Sub

    ' 调用者持有进度锁。
    Private Sub 清除日志核心()
        进度日志 = Nothing
        非进度日志 = Nothing
        最新底部日志 = Nothing
        窗口日志序号 = 0
        日志代数 += 1
    End Sub

    Private Sub 保留任务日志(文本 As String, 阶段名 As String, 是否错误 As Boolean, 是否进度 As Boolean)
        SyncLock 进度锁
            Dim entry As New 日志行 With {.文本 = 文本, .阶段名 = 阶段名, .是否错误 = 是否错误}
            If 是否进度 Then entry.文本 = 限制日志长度(文本, 单条进度日志最大字符数)
            ' 底部只显示最新一行，与是否保存进度历史无关。
            If Not String.IsNullOrWhiteSpace(entry.文本) Then 最新底部日志 = entry

            If 是否进度 Then
                Dim limit = 设置_v6.实例对象.进度日志保留条数
                If limit = 0 Then Return
                If 进度日志 Is Nothing Then 进度日志 = New Queue(Of 日志行)()
                If 进度日志.Count >= limit Then
                    进度日志.Dequeue()
                    进度日志代数 += 1
                End If
            End If

            窗口日志序号 += 1
            entry.序号 = 窗口日志序号
            If 是否进度 Then
                进度日志.Enqueue(entry)
            Else
                If 非进度日志 Is Nothing Then 非进度日志 = New List(Of 日志行)()
                ' 连续重复的解码报错复用文本，仍保留每一行和原始序号。
                If 非进度日志.Count > 0 Then
                    Dim previous = 非进度日志(非进度日志.Count - 1).文本
                    If String.Equals(entry.文本, previous, StringComparison.Ordinal) Then entry.文本 = previous
                End If
                非进度日志.Add(entry)
            End If
        End SyncLock
    End Sub

    Private Shared Function 限制日志长度(line As String, maxLength As Integer) As String
        If line.Length <= maxLength Then Return line
        Dim length = maxLength - 1
        If Char.IsHighSurrogate(line(length - 1)) Then length -= 1
        Return line.Substring(0, length) & "…"
    End Function

    Private Sub 记录输出(文本 As String, 类别 As 编码任务日志类别_v6, Optional 步骤项 As 编码步骤_v6 = Nothing)
        If 文本 Is Nothing Then Return
        Dim isError = 类别 = 编码任务日志类别_v6.错误
        Dim isProgress = 类别 = 编码任务日志类别_v6.进度
        Dim stageName = If(步骤项?.显示名称, If(当前步骤?.显示名称, ""))
        保留任务日志(文本, stageName, isError, isProgress)
        If Not isProgress Then 编码队列_v6.通知任务更新(Me, 立即刷新:=False)
        If Not 编码队列_v6.有插件事件监听器() Then Return

        Dim sequence As Long
        SyncLock 输出事件锁
            If isProgress Then
                Dim nowTime = Environment.TickCount64
                If nowTime - 上次进度通知时间 < 1000 Then Return
                上次进度通知时间 = nowTime
            End If
            日志序号 += 1
            sequence = 日志序号
        End SyncLock
        文本 = 限制日志长度(文本, 单条日志最大字符数)
        Dim entry As New 编码任务日志条目_v6 With {
            .序号 = sequence, .时间 = DateTime.Now,
            .阶段名 = stageName,
            .文本 = 文本, .类别 = If(isError, 编码任务日志类别_v6.错误, 类别), .是否错误 = isError
        }
        编码队列_v6.触发插件事件(If(isProgress, "task.progress", "task.log"), Me, entry)
    End Sub

    Public Async Function 开始Async(执行标识 As Long) As Task
        SyncLock 状态锁
            If Not 正在执行标记 OrElse 执行版本 <> 执行标识 Then Exit Function
            If 手动停止 OrElse 状态 = 编码任务状态_v6.已停止 Then Exit Function
            状态 = 编码任务状态_v6.正在处理
        End SyncLock
        Try
            SyncLock 进度锁
                进度 = New 编码进度_v6
                清除日志核心()
            End SyncLock
            上次进度保存请求 = -500
            SyncLock 输出事件锁
                上次进度通知时间 = -1000
            End SyncLock
            已保存耗时 = TimeSpan.Zero
            任务耗时计时器.Restart()
            记录输出($"[3FUI] 任务开始：{If(任务名称 <> "", 任务名称, Path.GetFileName(输入文件))}", 编码任务日志类别_v6.系统)
            If 启动准备异常 IsNot Nothing Then Throw 启动准备异常
            准备输入输出与步骤()
            If Not 是当前执行(执行标识) Then Exit Try
            ' 每次启动只解析一次，探测时长后重建步骤及二次编码都沿用本次配置。
            Dim 需要FFprobe = 要分段 OrElse 步骤.Any(Function(item) item.阶段 = 预设数据_v6.命令行阶段.FFprobe获取时长)
            Dim 程序 = FFmpeg版本管理_v6.获取任务进程文件名(FFmpeg功能, 需要FFprobe)
            Dim 覆盖参数传递 = 设置_v6.实例对象.覆盖参数传递
            设定系统状态_v6()
            编码队列_v6.通知任务更新(Me)

            分段目录 = Nothing
            If 要分段 Then Await 准备分段Async(程序, 覆盖参数传递)
            当前步骤索引 = 0
            While 当前步骤索引 < 步骤.Count
                If 手动停止 Then Exit While
                Dim stepItem = 步骤(当前步骤索引)
                进度 = New 编码进度_v6 With {.总时长 = 计算当前总时长()}
                stepItem.状态 = 编码步骤状态_v6.正在处理
                进度.当前阶段 = stepItem.显示名称
                记录输出($"[3FUI] 开始阶段：{stepItem.显示名称}", 编码任务日志类别_v6.系统, stepItem)
                编码队列_v6.通知任务更新(Me)
                Dim 诊断 As New FFmpeg错误诊断_v6()
                Dim 清理候选 = 获取本阶段清理候选(stepItem, 覆盖参数传递)
                Dim exitCode = Await 运行步骤Async(stepItem, 诊断, 程序, 覆盖参数传递)
                If Not 是当前执行(执行标识) Then Exit While
                If 手动停止 Then
                    stepItem.状态 = 编码步骤状态_v6.已停止
                    状态 = 编码任务状态_v6.已停止
                    记录输出("[3FUI] 任务已手动停止", 编码任务日志类别_v6.系统, stepItem)
                    清理已报废MP4输出("手动停止", 清理候选)
                    Exit While
                End If
                If exitCode <> 0 Then
                    Dim message = $"[3FUI] 阶段 {stepItem.显示名称} 退出码 {exitCode}"
                    stepItem.状态 = 编码步骤状态_v6.错误
                    状态 = 编码任务状态_v6.错误
                    记录输出(message, 编码任务日志类别_v6.错误, stepItem)
                    编码队列_v6.标记任务出错()
                    清理已报废MP4输出("失败", 清理候选)
                    Dim 建议 = 诊断.建议
                    If 诊断.原文 IsNot Nothing Then 记录输出("[3FUI] 关键日志：" & 限制日志长度(诊断.原文, 512), 编码任务日志类别_v6.错误, stepItem)
                    记录输出("[3FUI] 处理建议：" & 建议, 编码任务日志类别_v6.错误, stepItem)
                    If stepItem.阶段 <> 预设数据_v6.命令行阶段.FFprobe获取时长 Then
                        编码队列新手提示_v6.提示FFmpeg错误退出(exitCode, 建议)
                    End If
                    Exit While
                End If
                If stepItem.阶段 = 预设数据_v6.命令行阶段.FFprobe获取时长 Then
                    媒体总时长 = stepItem.FFprobe时长
                    If String.IsNullOrWhiteSpace(媒体总时长) Then
                        Const message As String = "[3FUI] ffprobe 未能获取媒体总时长。请检查文件是否完整。若是直播或时长未知的素材，请改用不依赖总时长的预设。"
                        stepItem.状态 = 编码步骤状态_v6.错误
                        状态 = 编码任务状态_v6.错误
                        记录输出(message, 编码任务日志类别_v6.错误, stepItem)
                        编码队列_v6.标记任务出错()
                        Exit While
                    End If
                End If
                stepItem.状态 = 编码步骤状态_v6.已完成
                记录输出($"[3FUI] 完成阶段：{stepItem.显示名称}", 编码任务日志类别_v6.系统, stepItem)
                If stepItem.阶段 = 预设数据_v6.命令行阶段.FFprobe获取时长 Then
                    记录输出($"[3FUI] 已获取媒体总时长：{媒体总时长}s", 编码任务日志类别_v6.系统, stepItem)
                    重建编码步骤()
                    当前步骤索引 = 0
                    Continue While
                End If
                当前步骤索引 += 1
            End While

            SyncLock 状态锁
                If 是当前执行(执行标识) AndAlso Not 手动停止 AndAlso (状态 = 编码任务状态_v6.正在处理 OrElse 状态 = 编码任务状态_v6.已暂停) Then
                    状态 = 编码任务状态_v6.已完成
                End If
            End SyncLock
            If 状态 = 编码任务状态_v6.已完成 Then
                清理已完成分段()
                进度.百分比 = 1
                进度.进度文本 = "100%"
                完成后处理输出时间()
                记录输出("[3FUI] 任务完成", 编码任务日志类别_v6.系统)
            End If
        Catch ex As Exception
            If Not 是当前执行(执行标识) Then Exit Try
            Dim message = "[3FUI] " & ex.GetBaseException().Message
            If 当前步骤?.状态 = 编码步骤状态_v6.正在处理 Then 当前步骤.状态 = If(手动停止, 编码步骤状态_v6.已停止, 编码步骤状态_v6.错误)
            Dim finalStatus = If(手动停止, 编码任务状态_v6.已停止, 编码任务状态_v6.错误)
            状态 = finalStatus
            Dim logCategory = If(finalStatus = 编码任务状态_v6.已停止, 编码任务日志类别_v6.系统, 编码任务日志类别_v6.错误)
            记录输出(message, logCategory, 当前步骤)
            If 状态 = 编码任务状态_v6.错误 Then 编码队列_v6.标记任务出错()
        Finally
            任务耗时计时器.Stop()
            用户使用统计_v6.记录编码任务执行结果(状态 = 编码任务状态_v6.已完成, 任务耗时计时器.Elapsed)
            释放进程()
            清理帧服务器缓存()
            恢复系统状态_v6()
            编码队列_v6.通知任务更新(Me)
            If 状态 = 编码任务状态_v6.已完成 Then
                编码队列_v6.触发插件事件("task.completed", Me)
            ElseIf 状态 = 编码任务状态_v6.错误 Then
                编码队列_v6.触发插件事件("task.failed", Me)
            End If
        End Try
    End Function

    Private Sub 准备输入输出与步骤()
        If File.Exists(输入文件) Then
            Try
                输入文件大小 = New FileInfo(输入文件).Length
            Catch
            End Try
        End If

        If 预设数据 IsNot Nothing Then
            If 要分段 Then
                Dim 冲突 = 预设管理_v6.分段冲突(预设数据)
                If 冲突 <> "" Then Throw New InvalidOperationException(冲突)
                If FFmpeg功能 <> FFmpeg功能_v6.主要编码任务 OrElse Not File.Exists(输入文件) Then Throw New InvalidOperationException("分段编码仅适用于本地文件的标准编码任务。")
                ' 实际分段、短片回退、合并步骤在探测后确定，无需先构造普通编码命令。
                步骤 = New List(Of 编码步骤_v6)
                Return
            End If
            生成帧服务器脚本()
            重建编码步骤()
        Else
            步骤 = New List(Of 编码步骤_v6) From {New 编码步骤_v6 With {
                .阶段 = 预设数据_v6.命令行阶段.普通单次,
                .命令行 = 命令行,
                .显示名称 = "命令行"
            }}
        End If
        If 步骤.Count = 0 Then Throw New InvalidOperationException("没有可执行的编码步骤")
    End Sub

    Private Sub 重建编码步骤()
        If 预设数据 Is Nothing Then Exit Sub
        Dim generated = 预设管理_v6.生成阶段化命令行(预设数据, 输入文件, 输出文件, 媒体总时长, ID)
        Dim items As New List(Of 编码步骤_v6)
        For Each item In generated
            If item.阶段 = 预设数据_v6.命令行阶段.FFprobe获取时长 AndAlso Not String.IsNullOrWhiteSpace(媒体总时长) Then Continue For
            items.Add(New 编码步骤_v6 With {
                .阶段 = item.阶段,
                .命令行 = item.命令行,
                .滤镜图 = item.滤镜图,
                .映射参数 = item.映射参数,
                .输出滤镜参数 = item.输出滤镜参数,
                .需要媒体总时长 = item.需要媒体总时长,
                .说明 = item.说明,
                .显示名称 = 获取阶段显示名称(item.阶段)
            })
        Next
        步骤 = items
    End Sub

    Friend Shared Function 创建媒体进程启动信息(进程文件名 As String, 参数 As String, Optional 重定向输入 As Boolean = True) As ProcessStartInfo
        Return New ProcessStartInfo With {
            .FileName = 进程文件名,
            .Arguments = 参数,
            .UseShellExecute = False,
            .RedirectStandardOutput = True,
            .RedirectStandardError = True,
            .StandardOutputEncoding = Encoding.UTF8,
            .StandardErrorEncoding = Encoding.UTF8,
            .RedirectStandardInput = 重定向输入,
            .StandardInputEncoding = If(重定向输入, Encoding.UTF8, Nothing),
            .CreateNoWindow = True
        }
    End Function

    Private Async Function 运行步骤Async(stepItem As 编码步骤_v6, 诊断 As FFmpeg错误诊断_v6,
                                     程序 As (FFmpeg As String, FFprobe As String), 覆盖参数传递 As String, Optional 探测接收 As Action(Of String) = Nothing) As Task(Of Integer)
        Const ERROR_FILE_NOT_FOUND As Integer = 2
        Const ERROR_PATH_NOT_FOUND As Integer = 3
        Dim 是FFprobe = stepItem.阶段 = 预设数据_v6.命令行阶段.FFprobe获取时长
        Dim 参数 = If(是FFprobe OrElse 覆盖参数传递 = "", stepItem.命令行, 覆盖参数传递.Replace("<args>", stepItem.命令行))
        Dim process As New Process With {.StartInfo = 创建媒体进程启动信息(If(是FFprobe, 程序.FFprobe, 程序.FFmpeg), 参数)}
        stepItem.实际执行文件名 = process.StartInfo.FileName
        stepItem.实际执行参数 = process.StartInfo.Arguments
        Dim outputHandler As DataReceivedEventHandler =
            Sub(sender, e)
                If 探测接收 Is Nothing Then
                    处理输出(stepItem, 诊断, e.Data)
                ElseIf e.Data IsNot Nothing Then
                    探测接收(e.Data)
                End If
            End Sub
        Dim errorHandler As DataReceivedEventHandler = Sub(sender, e) 处理输出(stepItem, 诊断, e.Data, False)
        AddHandler process.OutputDataReceived, outputHandler
        AddHandler process.ErrorDataReceived, errorHandler
        Dim processId As Integer = 0
        Try
            记录输出($"[3FUI] 执行：{process.StartInfo.FileName} {process.StartInfo.Arguments}", 编码任务日志类别_v6.系统, stepItem)
            ' Serialize launch and stop so a stop request cannot miss a not-yet-started process.
            SyncLock 状态锁
                If 手动停止 Then Return -1
                Try
                    process.Start()
                Catch ex As ComponentModel.Win32Exception When ex.NativeErrorCode = ERROR_FILE_NOT_FOUND OrElse ex.NativeErrorCode = ERROR_PATH_NOT_FOUND
                    编码队列新手提示_v6.提示找不到程序(If(是FFprobe, "ffprobe", "ffmpeg"))
                    Throw
                End Try
                当前进程 = process
                processId = process.Id
                恢复进程ID = processId
                进程启动时间Utc = process.StartTime.ToUniversalTime()
            End SyncLock
            process.BeginOutputReadLine()
            process.BeginErrorReadLine()
            编码队列_v6.通知任务更新(Me)
            Try
                编码队列_v6.立即保存队列()
            Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is UnauthorizedAccessException
                ' 保存逻辑已预约重试。缓存不可写不能导致刚启动的媒体进程被 Finally 终止。
                记录输出("[3FUI] 队列自恢复保存失败，将重试：" & ex.Message, 编码任务日志类别_v6.系统, stepItem)
            End Try
            If 设置_v6.实例对象.指定处理器核心 <> "" Then
                Try
                    process.ProcessorAffinity = GetAffinityMask(设置_v6.实例对象.指定处理器核心.Split(","c).Select(Function(s) s.Trim()).Where(Function(s) Integer.TryParse(s, Nothing)).Select(Function(s) Integer.Parse(s)).ToArray())
                Catch ex As InvalidOperationException
                    ' A short ffprobe step may already have exited.
                Catch ex As ComponentModel.Win32Exception
                    记录输出("[3FUI] 设置处理器核心失败：" & ex.Message, 编码任务日志类别_v6.系统, stepItem)
                End Try
            End If
            ' WaitForExitAsync also drains both redirected streams before completing.
            Await process.WaitForExitAsync().ConfigureAwait(False)
            Return process.ExitCode
        Finally
            SyncLock 状态锁
                If 当前进程 Is process Then
                    当前进程 = Nothing
                    恢复进程ID = 0
                    进程启动时间Utc = DateTime.MinValue
                End If
            End SyncLock
            RemoveHandler process.OutputDataReceived, outputHandler
            RemoveHandler process.ErrorDataReceived, errorHandler
            Try
                If processId > 0 AndAlso Not process.HasExited Then process.Kill(True)
            Finally
                任务性能统计_v6.释放进程计数器(processId)
                process.Dispose()
            End Try
        End Try
    End Function

    Private Sub 处理输出(stepItem As 编码步骤_v6, 诊断 As FFmpeg错误诊断_v6, line As String, Optional 是标准输出 As Boolean = True)
        If line Is Nothing Then Exit Sub
        SyncLock 输出锁
            处理输出核心(stepItem, 诊断, line, 是标准输出)
        End SyncLock
    End Sub

    Private Sub 处理输出核心(stepItem As 编码步骤_v6, 诊断 As FFmpeg错误诊断_v6, line As String, 是标准输出 As Boolean)
        If 是标准输出 AndAlso stepItem.阶段 = 预设数据_v6.命令行阶段.FFprobe获取时长 AndAlso stepItem.FFprobe时长 = "" Then
            Dim duration As Double
            If Double.TryParse(line.AsSpan().Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, duration) AndAlso
               Double.IsFinite(duration) AndAlso duration > 0 Then
                stepItem.FFprobe时长 = duration.ToString("0.###", CultureInfo.InvariantCulture)
            End If
        End If
        Dim isProgressLine = 编码队列_v6.是否进度输出(line)
        Dim hasDuration = line.Contains("Duration:", StringComparison.OrdinalIgnoreCase)
        If isProgressLine OrElse hasDuration Then
            SyncLock 进度锁
                If hasDuration Then
                    Dim detectedDuration = 编码进度_v6.提取媒体总时长(line)
                    If String.IsNullOrWhiteSpace(媒体总时长) AndAlso detectedDuration > TimeSpan.Zero Then
                        媒体总时长 = detectedDuration.TotalSeconds.ToString("0.###", CultureInfo.InvariantCulture)
                    End If
                End If
                进度.解析FFmpeg输出(line, 计算当前总时长(), stepItem.分段起点.GetValueOrDefault())
            End SyncLock
            Dim nowTime = Environment.TickCount64
            If nowTime - 上次进度保存请求 >= 500 Then
                上次进度保存请求 = nowTime
                编码队列_v6.请求保存任务(Me)
            End If
        End If
        Dim 类别 = If(isProgressLine, 编码任务日志类别_v6.进度, 编码任务日志类别_v6.输出)
        If Not isProgressLine AndAlso 诊断.接收(line) Then 类别 = 编码任务日志类别_v6.错误
        记录输出(line, 类别, stepItem)
        If isProgressLine Then
            编码队列_v6.通知任务更新(Me, 立即刷新:=False)
        End If
    End Sub

    Private Function 计算当前总时长() As TimeSpan
        Dim originalDuration = If(Not String.IsNullOrWhiteSpace(媒体总时长),
                                  编码进度_v6.转换时间(媒体总时长),
                                  进度.总时长)
        If 预设数据 Is Nothing OrElse 预设数据.剪辑区间_方法 = 预设数据_v6.剪辑方法.未知 Then Return originalDuration

        Dim inPointText = If(预设数据.剪辑区间_入点, "").Trim()
        Dim outPointText = If(预设数据.剪辑区间_出点, "").Trim()
        If inPointText = "" AndAlso outPointText = "" Then Return originalDuration

        Dim inPoint = 编码进度_v6.转换时间(inPointText)
        Dim outPoint = 编码进度_v6.转换时间(outPointText)
        If 预设数据.剪辑区间_方法 = 预设数据_v6.剪辑方法.掐头去尾 Then
            If originalDuration <= TimeSpan.Zero Then Return originalDuration
            If outPointText <> "" Then
                Return TimeSpan.FromSeconds(Math.Max(0, Math.Min(originalDuration.TotalSeconds, outPoint.TotalSeconds) - Math.Min(originalDuration.TotalSeconds, inPoint.TotalSeconds)))
            ElseIf inPointText <> "" Then
                Return TimeSpan.FromSeconds(Math.Max(0, originalDuration.TotalSeconds - Math.Min(originalDuration.TotalSeconds, inPoint.TotalSeconds)))
            End If
            Return originalDuration
        End If

        If 预设数据.剪辑区间_方法 = 预设数据_v6.剪辑方法.剔除中间 Then
            If originalDuration <= TimeSpan.Zero Then Return originalDuration
            If inPointText <> "" AndAlso outPointText <> "" Then
                Dim removed = Math.Max(0, Math.Min(outPoint.TotalSeconds, originalDuration.TotalSeconds) - inPoint.TotalSeconds)
                Return TimeSpan.FromSeconds(originalDuration.TotalSeconds - removed)
            ElseIf inPointText <> "" Then
                Return TimeSpan.FromSeconds(Math.Min(originalDuration.TotalSeconds, Math.Max(0, inPoint.TotalSeconds)))
            ElseIf outPointText <> "" Then
                Return TimeSpan.FromSeconds(Math.Max(0, originalDuration.TotalSeconds - Math.Max(0, outPoint.TotalSeconds)))
            End If
        End If

        If outPointText <> "" Then
            If originalDuration > TimeSpan.Zero AndAlso outPoint > originalDuration Then outPoint = originalDuration
            Return TimeSpan.FromSeconds(Math.Max(0, outPoint.TotalSeconds - inPoint.TotalSeconds))
        End If
        If inPointText <> "" AndAlso originalDuration > TimeSpan.Zero Then
            Return TimeSpan.FromSeconds(Math.Max(0, originalDuration.TotalSeconds - inPoint.TotalSeconds))
        End If
        Return originalDuration
    End Function

    Public Sub 暂停()
        Try
            Dim changed As Boolean = False
            SyncLock 状态锁
                If 状态 = 编码任务状态_v6.正在处理 AndAlso (当前进程 IsNot Nothing OrElse 恢复进程仍在运行) Then
                    If 执行恢复进程控制(Function(process) NtSuspendProcess(process.Handle)) Then
                        状态 = 编码任务状态_v6.已暂停
                        任务耗时计时器.Stop()
                        changed = True
                    End If
                End If
            End SyncLock
            If changed Then
                记录输出("[3FUI] 任务已暂停", 编码任务日志类别_v6.系统, 当前步骤)
                编码队列_v6.通知任务更新(Me)
                编码队列_v6.触发插件事件("task.paused", Me)
            End If
        Catch ex As Exception
            记录输出("[3FUI] 暂停失败：" & ex.Message, 编码任务日志类别_v6.错误, 当前步骤)
        End Try
    End Sub

    Public Sub 恢复()
        Try
            Dim changed As Boolean = False
            SyncLock 状态锁
                If 状态 = 编码任务状态_v6.已暂停 AndAlso (当前进程 IsNot Nothing OrElse 恢复进程仍在运行) Then
                    If 执行恢复进程控制(Function(process) NtResumeProcess(process.Handle)) Then
                        状态 = 编码任务状态_v6.正在处理
                        任务耗时计时器.Start()
                        changed = True
                    End If
                End If
            End SyncLock
            If changed Then
                设定系统状态_v6()
                记录输出("[3FUI] 任务已恢复", 编码任务日志类别_v6.系统, 当前步骤)
                编码队列_v6.通知任务更新(Me)
                编码队列_v6.触发插件事件("task.resumed", Me)
            End If
        Catch ex As Exception
            记录输出("[3FUI] 恢复失败：" & ex.Message, 编码任务日志类别_v6.错误, 当前步骤)
        End Try
    End Sub

    Private Function 执行恢复进程控制(control As Func(Of Process, Integer)) As Boolean
        If 当前进程 IsNot Nothing Then Return Not 当前进程.HasExited AndAlso control(当前进程) = 0
        If Not 恢复进程仍在运行 OrElse 恢复进程ID <= 0 Then Return False
        Using recoveredProcess = 打开匹配的恢复进程()
            Return recoveredProcess IsNot Nothing AndAlso control(recoveredProcess) = 0
        End Using
    End Function

    Public Sub 停止()
        停止并报告是否停止执行()
    End Sub

    Friend Function 停止并报告是否停止执行() As Boolean
        Dim stoppedExecution As Boolean = False
        Try
            SyncLock 状态锁
                If Not 可停止 Then Return False
                ' 在进程句柄仍由本次执行持有时终止。失败时保留运行状态，允许重试。
                If 当前进程 IsNot Nothing AndAlso Not 当前进程.HasExited Then
                    Try
                        当前进程.Kill(True)
                    Catch ex As InvalidOperationException When 当前进程.HasExited
                        ' 已自然退出，仍需阻止后续阶段。
                    End Try
                End If
                stoppedExecution = 正在执行标记
                If stoppedExecution Then 当前执行已请求停止 = True
                If 恢复进程仍在运行 Then
                    Using recoveredProcess = 打开匹配的恢复进程()
                        recoveredProcess?.Kill(True)
                    End Using
                    恢复进程仍在运行 = False
                    恢复进程ID = 0
                End If
                If Not stoppedExecution Then 已实际开始标记 = False
                手动停止 = True
                状态 = 编码任务状态_v6.已停止
                任务耗时计时器.Stop()
                If 当前步骤?.状态 = 编码步骤状态_v6.正在处理 Then 当前步骤.状态 = 编码步骤状态_v6.已停止
            End SyncLock
            编码队列_v6.取消监视恢复任务(Me)
            记录输出("[3FUI] 正在停止任务", 编码任务日志类别_v6.系统, 当前步骤)
            编码队列_v6.通知任务更新(Me)
            编码队列_v6.触发插件事件("task.stopped", Me)
            Return stoppedExecution
        Catch ex As Exception
            记录输出("[3FUI] 停止失败：" & ex.Message, 编码任务日志类别_v6.错误, 当前步骤)
            Return stoppedExecution
        End Try
    End Function

    Public Sub 重置(Optional 保留已分配输出 As Boolean = False)
        SyncLock 状态锁
            If Not 可重置 Then Exit Sub
            释放资源()
            If Not 保留已分配输出 Then
                If 输出文件由自动命名生成 Then 输出文件 = ""
                输出文件由自动命名生成 = False
            End If
            当前步骤索引 = -1
            手动停止 = False
            允许自动启动 = 允许自动启动 AndAlso 设置_v6.实例对象.自动开始任务选项 = 0
            已实际开始标记 = False
            启动准备异常 = Nothing
            步骤 = New List(Of 编码步骤_v6)
            SyncLock 进度锁
                进度 = New 编码进度_v6
                清除日志核心()
            End SyncLock
            输入文件大小 = 0
            媒体总时长 = ""
            任务耗时计时器.Reset()
            已保存耗时 = TimeSpan.Zero
            恢复输出大小KB = 0
            恢复进程ID = 0
            恢复进程仍在运行 = False
            状态 = 编码任务状态_v6.未处理
        End SyncLock
    End Sub

    Public Sub 释放资源()
        释放进程()
        清理帧服务器缓存()
    End Sub

    Private Sub 释放进程()
        Try
            If 当前进程 IsNot Nothing Then
                If Not 当前进程.HasExited Then 当前进程.Kill()
                当前进程.Dispose()
            End If
        Catch
        Finally
            当前进程 = Nothing
        End Try
    End Sub

    Private Sub 生成帧服务器脚本()
        If 预设数据 Is Nothing Then Exit Sub
        If 预设数据.视频参数_视频帧服务器_使用AviSynth Then
            Dim scriptPath = 解析帧服务器模板路径(预设数据.视频参数_视频帧服务器_avs脚本文件)
            If Not File.Exists(scriptPath) Then Throw New FileNotFoundException("AviSynth 脚本模板文件不存在", scriptPath)
            Dim content = File.ReadAllText(scriptPath).Replace("<FilePath>", 输入文件)
            AviSynthCachePath = 预设管理_v6.派生帧服务器脚本路径(输入文件, ".avs", ID)
            File.WriteAllText(AviSynthCachePath, content, New UTF8Encoding(False))
        End If
        If 预设数据.视频参数_视频帧服务器_使用VapourSynth Then
            Dim scriptPath = 解析帧服务器模板路径(预设数据.视频参数_视频帧服务器_vpy脚本文件)
            If Not File.Exists(scriptPath) Then Throw New FileNotFoundException("VapourSynth 脚本模板文件不存在", scriptPath)
            Dim content = File.ReadAllText(scriptPath).Replace("<FilePath>", 输入文件)
            VapourSynthCachePath = 预设管理_v6.派生帧服务器脚本路径(输入文件, Path.GetExtension(scriptPath), ID)
            File.WriteAllText(VapourSynthCachePath, content, New UTF8Encoding(False))
        End If
    End Sub

    Private Shared Function 解析帧服务器模板路径(pathText As String) As String
        Dim raw = If(pathText, "").Trim()
        If raw = "" Then Return raw
        Try
            If Path.IsPathRooted(raw) Then Return raw
            Return Path.GetFullPath(Path.Combine(Application.StartupPath, raw))
        Catch
            Return raw
        End Try
    End Function

    Private Sub 清理帧服务器缓存()
        Try
            If File.Exists(AviSynthCachePath) Then File.Delete(AviSynthCachePath)
            If File.Exists(VapourSynthCachePath) Then File.Delete(VapourSynthCachePath)
        Catch
        End Try
    End Sub

    Private Sub 完成后处理输出时间()
        If 预设数据 Is Nothing OrElse String.IsNullOrWhiteSpace(输出文件) Then Exit Sub
        Try
            If File.Exists(输出文件) AndAlso File.Exists(输入文件) Then
                If 预设数据.输出命名_保留创建时间 Then File.SetCreationTime(输出文件, File.GetCreationTime(输入文件))
                If 预设数据.输出命名_保留修改时间 Then File.SetLastWriteTime(输出文件, File.GetLastWriteTime(输入文件))
                If 预设数据.输出命名_保留访问时间 Then File.SetLastAccessTime(输出文件, File.GetLastAccessTime(输入文件))
            End If
        Catch ex As Exception
            记录输出("[3FUI] 保留文件时间失败：" & ex.Message, 编码任务日志类别_v6.输出)
        End Try
    End Sub

    ' 探测、第一遍和自定义输出并不一定写入目标文件。禁止在失败时删除已有文件。
    Private Function 获取本阶段清理候选(stepItem As 编码步骤_v6, 覆盖参数传递 As String) As String
        If 设置_v6.实例对象.任务失败自动删除输出文件 > 1 Then Return Nothing
        If 预设数据 Is Nothing OrElse 预设数据.输出_输出文件参数使用方法 <> 预设数据_v6.输出文件参数使用方法.正常使用 OrElse
           Not String.IsNullOrWhiteSpace(预设数据.自定义参数_完全自己写) OrElse
           Not String.IsNullOrWhiteSpace(覆盖参数传递) Then Return Nothing
        If stepItem.阶段 <> 预设数据_v6.命令行阶段.普通单次 AndAlso stepItem.阶段 <> 预设数据_v6.命令行阶段.二次编码第二遍 Then Return Nothing
        If String.IsNullOrEmpty(输出文件) OrElse Not 输出文件.EndsWith(".mp4", StringComparison.OrdinalIgnoreCase) OrElse
           Not Path.IsPathFullyQualified(输出文件) OrElse 输出文件是否等于输入文件() Then Return Nothing
        Try
            ' FileInfo.Attributes 仅在路径不存在时返回 -1。
            If New FileInfo(输出文件).Attributes = CType(-1, FileAttributes) Then Return 输出文件
        Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is UnauthorizedAccessException OrElse TypeOf ex Is ArgumentException
            ' 无法确认文件不存在时，放弃清理。
        End Try
        Return Nothing
    End Function

    Private Sub 清理已报废MP4输出(触发原因 As String, 候选路径 As String)
        If 候选路径 Is Nothing OrElse Not File.Exists(候选路径) Then Return
        If 编码队列_v6.有其他任务使用输出(Me, 候选路径) Then Return
        Try
            Select Case 设置_v6.实例对象.任务失败自动删除输出文件
                Case 0
                    FileIO.FileSystem.DeleteFile(候选路径, FileIO.UIOption.OnlyErrorDialogs, FileIO.RecycleOption.SendToRecycleBin)
                    记录输出($"[3FUI] {触发原因}后已将报废 MP4 输出文件删除到回收站", 编码任务日志类别_v6.系统, 当前步骤)
                Case 1
                    FileIO.FileSystem.DeleteFile(候选路径, FileIO.UIOption.OnlyErrorDialogs, FileIO.RecycleOption.DeletePermanently)
                    记录输出($"[3FUI] {触发原因}后已永久删除报废 MP4 输出文件", 编码任务日志类别_v6.系统, 当前步骤)
            End Select
        Catch ex As Exception
            记录输出($"[3FUI] {触发原因}后删除报废 MP4 输出文件失败：" & ex.Message, 编码任务日志类别_v6.错误, 当前步骤)
        End Try
    End Sub

    Private Function 输出文件是否等于输入文件() As Boolean
        If String.IsNullOrWhiteSpace(输出文件) OrElse String.IsNullOrWhiteSpace(输入文件) Then Return False
        Try
            Return Path.GetFullPath(输出文件).Equals(Path.GetFullPath(输入文件), StringComparison.OrdinalIgnoreCase)
        Catch
            Return 输出文件.Equals(输入文件, StringComparison.OrdinalIgnoreCase)
        End Try
    End Function

    Private Shared Function 获取阶段显示名称(stage As 预设数据_v6.命令行阶段) As String
        Select Case stage
            Case 预设数据_v6.命令行阶段.FFprobe获取时长 : Return "ffprobe 获取时长"
            Case 预设数据_v6.命令行阶段.二次编码第一遍 : Return "二次编码 1/2"
            Case 预设数据_v6.命令行阶段.二次编码第二遍 : Return "二次编码 2/2"
            Case Else : Return "编码"
        End Select
    End Function

    Private Shared Sub 设定系统状态_v6()
        Select Case 设置_v6.实例对象.有任务时系统保持状态选项
            Case 0
                SetThreadExecutionState(EXECUTION_STATE.ES_CONTINUOUS Or EXECUTION_STATE.ES_SYSTEM_REQUIRED)
            Case 1
                SetThreadExecutionState(EXECUTION_STATE.ES_CONTINUOUS Or EXECUTION_STATE.ES_SYSTEM_REQUIRED Or EXECUTION_STATE.ES_DISPLAY_REQUIRED)
            Case 2
                SetThreadExecutionState(EXECUTION_STATE.ES_CONTINUOUS)
        End Select
    End Sub

    Private Shared Sub 恢复系统状态_v6()
        SetThreadExecutionState(EXECUTION_STATE.ES_CONTINUOUS)
    End Sub
End Class

Public Class 编码步骤_v6
    Public Property 阶段 As 预设数据_v6.命令行阶段 = 预设数据_v6.命令行阶段.普通单次
    Public Property 显示名称 As String = ""
    Public Property 命令行 As String = ""
    Public Property 实际执行文件名 As String = ""
    Public Property 实际执行参数 As String = ""
    Public Property 滤镜图 As String = ""
    Public Property 映射参数 As String = ""
    Public Property 输出滤镜参数 As String = ""
    Public Property 需要媒体总时长 As Boolean = False
    Public Property 说明 As String = ""
    Public Property 状态 As 编码步骤状态_v6 = 编码步骤状态_v6.未处理
    Friend Property 分段起点 As TimeSpan?
    Friend Property FFprobe时长 As String = ""
End Class
