Imports System.Globalization
Imports System.IO
Imports System.Security.Cryptography
Imports System.Text
Imports System.Text.Json

Partial Public Class 编码任务_v6
    Private ReadOnly Property 要分段 As Boolean
        Get
            Return 预设数据 IsNot Nothing AndAlso 预设数据.视频参数_分段分钟 <> 0
        End Get
    End Property

    Private Class 分段索引
        Public Property 分子 As Integer
        Public Property 分母 As Integer
        Public Property 总帧 As Integer
        Public Property 时长 As Double
        Public Property 编码头 As String
        Public Property 校验 As New List(Of String)
    End Class

    Private 分段目录 As String
    Private 已合并分段数 As Integer

    Private Shared Function 索引可复用(data As 分段索引) As Boolean
        If data Is Nothing OrElse data.总帧 <= 0 OrElse data.分子 <= 0 OrElse data.分母 <= 0 OrElse
           Not Double.IsFinite(data.时长) OrElse data.时长 <= 0 OrElse data.时长 >= TimeSpan.MaxValue.TotalSeconds OrElse
           data.校验 Is Nothing OrElse data.校验.Count > data.总帧 Then Return False
        Return data.校验.Count = 0 OrElse Not String.IsNullOrWhiteSpace(data.编码头)
    End Function

    Private Shared Function 文件校验(文件名 As String) As String
        Using stream = File.OpenRead(文件名)
            Return Convert.ToHexString(SHA256.HashData(stream))
        End Using
    End Function

    Private Shared Sub 保存索引(路径 As String, 数据 As 分段索引)
        File.WriteAllText(路径 & ".tmp", JsonSerializer.Serialize(数据))
        File.Move(路径 & ".tmp", 路径, True)
    End Sub

    Private Async Function 执行分段步骤(程序 As (FFmpeg As String, FFprobe As String), 名称 As String, 参数 As String,
                                     Optional 接收 As Action(Of String) = Nothing, Optional 起点 As TimeSpan? = Nothing) As Task
        If 手动停止 Then Throw New OperationCanceledException("已停止，保留已校验的分段。")
        Dim item As New 编码步骤_v6 With {
            .显示名称 = 名称, .命令行 = 参数, .分段起点 = 起点, .状态 = 编码步骤状态_v6.正在处理,
            .阶段 = If(接收 Is Nothing, 预设数据_v6.命令行阶段.普通单次, 预设数据_v6.命令行阶段.FFprobe获取时长)}
        步骤 = New List(Of 编码步骤_v6) From {item}
        当前步骤索引 = 0
        If 接收 Is Nothing Then 进度 = New 编码进度_v6 With {.总时长 = 计算当前总时长(), .当前时间 = 起点.GetValueOrDefault()}
        进度.当前阶段 = 名称
        记录输出("[3FUI] " & 名称, 编码任务日志类别_v6.系统, item)
        Dim 诊断 As New FFmpeg错误诊断_v6
        Dim code = Await 运行步骤Async(item, 诊断, 程序, "", 接收)
        If 手动停止 Then Throw New OperationCanceledException("已停止，保留已校验的分段。")
        If code <> 0 Then Throw New IOException($"{名称}失败，退出码 {code}。{诊断.建议}")
        item.状态 = 编码步骤状态_v6.已完成
    End Function

    Private Async Function 扫描原片(程序 As (FFmpeg As String, FFprobe As String)) As Task(Of 分段索引)
        Dim pts As New List(Of Double)
        Dim fields As New Dictionary(Of String, String)
        Await 执行分段步骤(程序, "检查原片帧时间戳", 预设管理_v6.分段探测参数(输入文件),
            Sub(line)
                Dim pair = line.Split("="c, 2)
                If pair.Length <> 2 Then Return
                If pair(0) = "pts_time" Then
                    Dim t As Double
                    If Not Double.TryParse(pair(1), NumberStyles.Float, CultureInfo.InvariantCulture, t) Then t = Double.NaN
                    pts.Add(t)
                Else
                    fields(pair(0)) = pair(1)
                End If
            End Sub)
        Dim rate = fields.GetValueOrDefault("r_frame_rate", "").Split("/"c)
        Dim data As New 分段索引 With {.总帧 = pts.Count}
        Dim start As Double
        If rate.Length <> 2 OrElse Not Integer.TryParse(rate(0), data.分子) OrElse Not Integer.TryParse(rate(1), data.分母) OrElse
           data.分子 <= 0 OrElse data.分母 <= 0 OrElse pts.Count = 0 OrElse
           Not Double.TryParse(fields.GetValueOrDefault("duration"), NumberStyles.Float, CultureInfo.InvariantCulture, data.时长) OrElse Not Double.IsFinite(data.时长) OrElse data.时长 <= 0 OrElse
           Not Double.TryParse(fields.GetValueOrDefault("start_time"), NumberStyles.Float, CultureInfo.InvariantCulture, start) OrElse start <> 0 Then
            Throw New InvalidDataException("分段编码需要时长、帧率已知且从零开始的视频。")
        End If
        ' B 帧按解码顺序存储，必须先还原显示顺序。允许容器毫秒量化，但拒绝缺帧、重复帧和 VFR。
        pts.Sort()
        Dim tolerance = Math.Min(0.001001, data.分母 / data.分子 / 8)
        For i = 0 To pts.Count - 1
            If Not Double.IsFinite(pts(i)) OrElse Math.Abs(pts(i) - CDbl(i) * data.分母 / data.分子) > tolerance Then Throw New InvalidDataException($"第 {i + 1} 帧偏离恒帧率时间轴，已拒绝分段，请改用普通编码。")
        Next
        Return data
    End Function

    Private Async Function 校验分段(程序 As (FFmpeg As String, FFprobe As String), 文件名 As String, 帧数 As Integer, data As 分段索引) As Task
        Dim seen As New BitArray(帧数)
        Dim count As Integer, bad As Boolean, header As String = "", timebase As String = ""
        Dim cmd = $"-v error -select_streams v:0 -show_entries packet=pts:stream=time_base,extradata_hash -show_data_hash sha256 -of default=nw=1 ""{文件名}"""
        Await 执行分段步骤(程序, "核对分段帧数和时间戳", cmd,
            Sub(line)
                If line.StartsWith("pts=", StringComparison.Ordinal) Then
                    Dim tick As Long
                    If Not Long.TryParse(line.AsSpan(4), tick) OrElse tick < 0 OrElse tick Mod data.分母 <> 0 OrElse tick \ data.分母 >= 帧数 OrElse seen(CInt(tick \ data.分母)) Then
                        bad = True
                    Else
                        seen(CInt(tick \ data.分母)) = True
                        count += 1
                    End If
                ElseIf line.StartsWith("extradata_hash=", StringComparison.Ordinal) Then
                    header = line
                ElseIf line.StartsWith("time_base=", StringComparison.Ordinal) Then
                    timebase = line
                End If
            End Sub)
        If bad OrElse count <> 帧数 OrElse timebase <> $"time_base=1/{data.分子}" Then Throw New InvalidDataException($"分段时间轴不连续或帧数异常（{count}/{帧数}），拒绝合并。")
        If header = "" OrElse (data.编码头 IsNot Nothing AndAlso data.编码头 <> header) Then Throw New InvalidDataException("分段编码头缺失或不一致，拒绝合并。")
        data.编码头 = header
    End Function

    Private Async Function 准备分段Async(程序 As (FFmpeg As String, FFprobe As String), 覆盖参数 As String) As Task
        分段目录 = Nothing
        If Not String.IsNullOrWhiteSpace(覆盖参数) Then Throw New InvalidOperationException("分段编码不支持覆盖参数传递。")
        If 输出文件是否等于输入文件() Then Throw New InvalidOperationException("分段输出不能覆盖原片。")
        Using source = File.Open(输入文件, FileMode.Open, FileAccess.Read, FileShare.Read)
            ' 任务 ID 在队列重载和重置时保留；自动命名的时间戳变化不影响恢复。
            Dim 参数快照 = 预设管理_v6.克隆预设数据(预设数据)
            For Each item In 参数快照.滤镜排序系统
                item.实例ID = ""
            Next
            Dim key = JsonSerializer.SerializeToUtf8Bytes(New With {.版本 = 1, .任务 = ID, .文件 = Path.GetFullPath(输入文件), .大小 = source.Length,
                .时间 = File.GetLastWriteTimeUtc(输入文件), .参数 = 参数快照, .程序路径 = 程序.FFmpeg, .程序时间 = File.GetLastWriteTimeUtc(程序.FFmpeg)})
            Dim folder = Path.Combine(Path.GetDirectoryName(Path.GetFullPath(输出文件)), ".3fui-" & Convert.ToHexString(SHA256.HashData(key)).Substring(0, 32))
            Dim manifest = Path.Combine(folder, "index.json")
            Dim data As 分段索引 = Nothing
            If File.Exists(manifest) Then
                Try
                    data = JsonSerializer.Deserialize(Of 分段索引)(File.ReadAllBytes(manifest))
                    If Not 索引可复用(data) Then
                        data = Nothing
                        记录输出("[3FUI] 检查点索引缺少有效帧率、时长或校验信息，重新扫描。", 编码任务日志类别_v6.系统)
                    End If
                Catch ex As JsonException
                    记录输出("[3FUI] 检查点索引损坏，重新扫描。", 编码任务日志类别_v6.系统)
                End Try
            End If
            If data Is Nothing AndAlso 预设数据.视频参数_分段最低分钟 > 0 Then
                ' 仅查容器头，短片无需扫描时间轴，也无需满足恒帧率约束。
                Dim probe = 预设管理_v6.生成命令行(预设数据, 输入文件, 输出文件, 预设数据_v6.命令行阶段.FFprobe获取时长)
                Dim seconds As Double
                Await 执行分段步骤(程序, "检查分段输入要求", probe.命令行,
                    Sub(line)
                        Dim value As Double
                        If Double.TryParse(line, NumberStyles.Float, CultureInfo.InvariantCulture, value) Then seconds = value
                    End Sub)
                If seconds > 0 AndAlso seconds < 预设数据.视频参数_分段最低分钟 * 60 Then data = New 分段索引 With {.时长 = seconds}
            End If
            If data Is Nothing Then data = Await 扫描原片(程序)
            媒体总时长 = data.时长.ToString(CultureInfo.InvariantCulture)
            If data.时长 < 预设数据.视频参数_分段最低分钟 * 60 Then
                记录输出("[3FUI] 未达到分段时长要求，使用普通编码。", 编码任务日志类别_v6.系统)
                重建编码步骤()
                Return
            End If
            If Not 索引可复用(data) Then Throw New InvalidDataException("分段索引无效：" & manifest)
            Directory.CreateDirectory(folder)
            分段目录 = folder
            记录输出("[3FUI] 检查点目录：" & folder, 编码任务日志类别_v6.系统)
            保存索引(manifest, data)
            Dim list As New StringBuilder("ffconcat version 1.0" & vbLf)
            Dim framesPerPart = 预设数据.视频参数_分段分钟 * 60.0 * data.分子 / data.分母
            Dim first = 0, index = 0
            While first < data.总帧
                If 手动停止 Then Throw New OperationCanceledException("已停止，保留已校验的分段。")
                ' 每次从绝对帧号计算，不能把舍入过的每段时长累加。
                Dim last = CInt(Math.Min(data.总帧, Math.Round((index + 1) * framesPerPart)))
                If last <= first Then Throw New InvalidDataException("分段时长不足一帧。")
                Dim name = $"{index:D6}.mp4"
                Dim part = Path.Combine(folder, name)
                Dim beginSeconds = CDbl(first) * data.分母 / data.分子
                Dim endSeconds = CDbl(last) * data.分母 / data.分子
                If index < data.校验.Count AndAlso File.Exists(part) AndAlso 文件校验(part) = data.校验(index) Then
                    记录输出($"[3FUI] 复用检查点 {index + 1}，已完成 {last} 帧。", 编码任务日志类别_v6.系统)
                Else
                    If index < data.校验.Count Then data.校验.RemoveRange(index, data.校验.Count - index)
                    Dim temp = Path.Combine(folder, "writing.mp4")
                    Dim seek = Math.Max(0, (first - 0.5) * data.分母 / data.分子).ToString("F6", CultureInfo.InvariantCulture)
                    Dim cmd = 预设管理_v6.视频分段命令(预设数据, 输入文件, temp, seek, (last - first).ToString(), $"{data.分子}/{data.分母}", data.分子.ToString())
                    Await 执行分段步骤(程序, $"视频分段 {index + 1}（帧 {first + 1}–{last}）", cmd, 起点:=TimeSpan.FromSeconds(beginSeconds))
                    Await 校验分段(程序, temp, last - first, data)
                    File.Move(temp, part, True)
                    data.校验.Add(文件校验(part))
                    保存索引(manifest, data)
                End If
                list.AppendLine("file " & name)
                list.AppendLine("duration " & (Math.Round(endSeconds, 6) - Math.Round(beginSeconds, 6)).ToString("F6", CultureInfo.InvariantCulture))
                first = last
                index += 1
            End While
            已合并分段数 = index
            Dim concat = Path.Combine(folder, "video.ffconcat")
            File.WriteAllText(concat, list.ToString(), New UTF8Encoding(False))
            Dim final = 预设管理_v6.生成命令行(预设数据, 输入文件, 输出文件, 分段清单:=concat)
            步骤 = New List(Of 编码步骤_v6) From {New 编码步骤_v6 With {.显示名称 = "合并视频并处理音频", .命令行 = final.命令行, .映射参数 = final.映射参数, .滤镜图 = final.滤镜图}}
        End Using
    End Function

    Private Sub 清理已完成分段()
        If 分段目录 Is Nothing Then Return
        Try
            ' 只清理本次清单引用的段，保留同目录中不属于本次合并的文件。
            For index = 0 To 已合并分段数 - 1
                File.Delete(Path.Combine(分段目录, $"{index:D6}.mp4"))
            Next
            File.Delete(Path.Combine(分段目录, "video.ffconcat"))
            File.Delete(Path.Combine(分段目录, "index.json"))
            Directory.Delete(分段目录, False)
        Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is UnauthorizedAccessException
            记录输出("[3FUI] 无法清理分段缓存：" & ex.Message, 编码任务日志类别_v6.系统)
        Finally
            分段目录 = Nothing
            已合并分段数 = 0
        End Try
    End Sub
End Class
