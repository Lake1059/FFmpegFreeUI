Imports System.Buffers
Imports System.Text.RegularExpressions

' 实例仅属于一次进程调用。输出锁串行接收两个流，进程排空后再读取结果。
Friend NotInheritable Class FFmpeg错误诊断_v6
    Private Class 规则
        Public ReadOnly 优先级 As Integer
        Public ReadOnly 建议 As String
        Public ReadOnly 片段 As String()
        Public ReadOnly 固定长度 As Integer

        Public Sub New(level As Integer, advice As String, pattern As String)
            优先级 = level
            建议 = advice
            片段 = pattern.Split("*"c)
            固定长度 = pattern.Length - 片段.Length + 1
        End Sub

        Public Function 匹配(line As String, start As Integer) As Boolean
            If String.Compare(line, start, 片段(0), 0, 片段(0).Length, StringComparison.OrdinalIgnoreCase) <> 0 Then Return False
            Dim pos = start + 片段(0).Length
            For i = 1 To 片段.Length - 1
                Dim found = line.IndexOf(片段(i), pos, StringComparison.OrdinalIgnoreCase)
                If found < 0 Then Return False
                pos = found + 片段(i).Length
            Next
            Return True
        End Function
    End Class

    ' SearchValues 一次搜索全部句首片段，只有命中时才检查该首字符下的候选句式。
    Private Shared ReadOnly 索引 As New Dictionary(Of Char, List(Of 规则))
    Private Shared ReadOnly 起始片段 As SearchValues(Of String)
    Private Shared ReadOnly 非错误 As New Regex("^\s*(?:(?:Input|Output|Chapter|Program) #|Stream #\d+:\d+(?:\[|\(|:| ->)|(?:ffmpeg|ffprobe) version |configuration:|(?:frame|size|progress)\s*=|(?:\[[^\]]+\]\s*)*\[(?:warning|info|verbose|debug|trace)\])|^\s+[\w .-]+\s*:\s+", RegexOptions.IgnoreCase Or RegexOptions.CultureInvariant Or RegexOptions.NonBacktracking)
    Private Shared ReadOnly 错误级别 As New Regex("^\s*(?:\[[^\]]+\]\s*)*(?:\[(?:error|fatal|panic)\]|(?:error|fatal):|(?:Error (?:during|while|opening|reading|writing|initializing|parsing|setting|creating|decoding|encoding)|Failed to (?:open|initialize|create|configure|read|write)|Could not (?:open|initialize|create))\b)", RegexOptions.IgnoreCase Or RegexOptions.CultureInvariant Or RegexOptions.NonBacktracking)
    Private Const 未知建议 As String = "暂时无法确定原因。请在任务日志中查看失败前的输出，用默认预设试转同一文件的一小段，确认问题是否与自定义参数有关。"
    Private Shared ReadOnly 未知错误 As New 规则(2, 未知建议, "")

    Shared Sub New()
        Dim starts As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        For Each item In FFmpeg错误字典_v6.条目
            For Each pattern In item.句式.Split("|"c)
                Dim entry As New 规则(item.优先级, item.建议, pattern)
                starts.Add(entry.片段(0))
                Dim key = Char.ToUpperInvariant(pattern(0))
                Dim value1 As List(Of 规则) = Nothing
                If Not 索引.TryGetValue(key, value1) Then value1 = New List(Of 规则)
                索引.Add(key, value1)
                value1.Add(entry)
            Next
        Next
        起始片段 = SearchValues.Create(starts.ToArray(), StringComparison.OrdinalIgnoreCase)
    End Sub

    Private Shared Function 识别(line As String) As 规则
        If String.IsNullOrWhiteSpace(line) OrElse line.StartsWith("[3FUI]", StringComparison.Ordinal) OrElse 非错误.IsMatch(line) Then Return Nothing
        Return 匹配句式(line)
    End Function

    Private Shared Function 匹配句式(line As String) As 规则
        Dim best As 规则 = Nothing
        Dim offset = 0
        While offset < line.Length
            Dim found = line.AsSpan(offset).IndexOfAny(起始片段)
            If found < 0 Then Exit While
            offset += found
            Dim candidates As List(Of 规则) = Nothing
            If (offset = 0 OrElse Not Char.IsLetterOrDigit(line(offset)) OrElse Not Char.IsLetterOrDigit(line(offset - 1))) AndAlso
               索引.TryGetValue(Char.ToUpperInvariant(line(offset)), candidates) Then
                For Each entry In candidates
                    If best IsNot Nothing AndAlso (entry.优先级 < best.优先级 OrElse
                       (entry.优先级 = best.优先级 AndAlso entry.固定长度 <= best.固定长度)) Then Continue For
                    If entry.匹配(line, offset) Then best = entry
                Next
            End If
            offset += 1
        End While
        If (best Is Nothing OrElse best.优先级 < 未知错误.优先级) AndAlso 错误级别.IsMatch(line) Then Return 未知错误
        Return best
    End Function

    Friend Shared Function 是否错误输出(line As String) As Boolean
        If line IsNot Nothing AndAlso line.StartsWith("[3FUI]", StringComparison.Ordinal) Then
            Return line.StartsWith("[3FUI] 处理建议：", StringComparison.Ordinal) OrElse line.StartsWith("[3FUI] 关键日志：", StringComparison.Ordinal) OrElse
                   (line.StartsWith("[3FUI] 阶段 ", StringComparison.Ordinal) AndAlso line.Contains(" 退出码 "))
        End If
        Return 识别(line) IsNot Nothing
    End Function

    Private 最佳 As 规则
    Private 关键行 As String
    Private 最低驱动版本 As String
    Private 设备限制 As 规则
    Private 设备限制原文 As String

    ' nvenc_check_capabilities 在逐卡探测时也会输出警告，仅在随后找不到可用设备时用于诊断。
    Private Shared ReadOnly NVENC能力警告 As New Regex(
        "^\s*(?:\[[^\]]+\]\s*)*\[warning\]\s*(?:\[[^\]]+\]\s*)*" &
        "(?:RC lookahead|Lookahead level|Max B-frames|10 bit encode|YUV4[24][24]P|Temporal AQ|Weighted Prediction|" &
        "Lossless encoding|CABAC entropy coding|(?:Each|Middle|Hierarchical) B frame reference mode|" &
        "Multiple reference frames|Interlaced encoding|Intra refresh|Temporal filtering|Unidirectional B-Frames|" &
        "Constrained encoding|Multiview not supported|Width \d+ exceeds|Height \d+ exceeds)",
        RegexOptions.IgnoreCase Or RegexOptions.CultureInvariant Or RegexOptions.NonBacktracking)

    ' nvenc_load_libraries 在库缺失和 API 版本不足时都会输出最低要求。只提取原文中的数字，
    ' 不用编译时的头文件版本反推驱动，也不把 Required / Found 当作显卡驱动版本。
    Private Shared ReadOnly 驱动版本正则 As New Regex("minimum required Nvidia driver for nvenc is\s+([0-9]+(?:\.[0-9]+)+)\b", RegexOptions.IgnoreCase Or RegexOptions.CultureInvariant)
    Private Shared ReadOnly 接口版本正则 As New Regex("Required:\s*([0-9]+\.[0-9]+)\s+Found:\s*([0-9]+\.[0-9]+)", RegexOptions.IgnoreCase Or RegexOptions.CultureInvariant)

    Friend Function 接收(line As String) As Boolean
        Dim hit = 识别(line)
        If hit Is Nothing Then
            If line IsNot Nothing AndAlso line.Contains("[warning]", StringComparison.OrdinalIgnoreCase) AndAlso NVENC能力警告.IsMatch(line) Then
                设备限制 = 匹配句式(line)
                设备限制原文 = line
            End If
            Return False
        End If
        If hit.建议 = NVENC设备不可用 AndAlso 设备限制 IsNot Nothing Then
            hit = 设备限制
            line = 设备限制原文
        End If
        If hit.建议 = NVENC驱动要求 AndAlso 最低驱动版本 Is Nothing Then
            Dim version = 驱动版本正则.Match(line)
            If version.Success Then 最低驱动版本 = version.Groups(1).Value
        End If
        ' 同等优先级保留首条，避免重复报错及后续的退出信息淹没起因。
        If 最佳 Is Nothing OrElse hit.优先级 > 最佳.优先级 Then
            最佳 = hit
            关键行 = line
        End If
        Return True
    End Function

    Friend ReadOnly Property 原文 As String
        Get
            Return 关键行
        End Get
    End Property

    Friend ReadOnly Property 建议 As String
        Get
            If 最佳 Is Nothing Then Return 未知建议
            Select Case 最佳.建议
                Case NVENC接口过旧
                    Dim api = 接口版本正则.Match(关键行)
                    If Not api.Success AndAlso 最低驱动版本 Is Nothing Then Return 最佳.建议
                    Dim detail = If(api.Success, $"当前驱动支持 NVENC API {api.Groups(2).Value}，FFmpeg 需要 {api.Groups(1).Value}。", "")
                    Dim target = If(最低驱动版本 Is Nothing, "适用于该显卡的新版驱动", $" {最低驱动版本} 或更高版本的驱动")
                    Return $"NVIDIA 驱动版本过低。请安装{target}并重启。{detail}若显卡已停止更新，可换用兼容的 FFmpeg 或软件编码。"
                Case NVENC驱动要求, NVENC库缺失
                    If 最低驱动版本 IsNot Nothing Then Return $"本次 NVENC 编码要求 NVIDIA 驱动 {最低驱动版本} 或更高版本。{最佳.建议}"
            End Select
            Return 最佳.建议
        End Get
    End Property
End Class
