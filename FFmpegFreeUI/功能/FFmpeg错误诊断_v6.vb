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

        Public Function 匹配后续(line As String, start As Integer) As Boolean
            Dim pos = start + 片段(0).Length
            For i = 1 To 片段.Length - 1
                Dim found = line.IndexOf(片段(i), pos, StringComparison.OrdinalIgnoreCase)
                If found < 0 Then Return False
                pos = found + 片段(i).Length
            Next
            Return True
        End Function
    End Class

    ' 首片段按 OrdinalIgnoreCase 排序，互为前缀的句式放在同组。组间不存在前缀重叠，
    ' 所以 SearchValues 找到位置后可二分定位，避免逐个检查数百条以 E 或 I 开头的规则。
    Private Shared ReadOnly 索引 As 规则()()
    Private Shared ReadOnly 起始片段 As SearchValues(Of String)
    Private Shared ReadOnly 索引错误 As String
    Private Const 未知建议 As String = "暂时无法确定原因。请在任务日志中查看失败前的输出，用默认预设试转同一文件的一小段，确认问题是否与自定义参数有关。"
    Private Shared ReadOnly 未知错误 As New 规则(1, 未知建议, "")
    Private Const 正则选项 As RegexOptions = RegexOptions.IgnoreCase Or RegexOptions.CultureInvariant
    Private Shared ReadOnly 非错误 As New Regex(
        "^(?:(?:Input|Output|Chapter|Program) #|Stream #\d+:\d+(?:\[|\(|:| ->)|(?:ffmpeg|ffprobe) version |configuration:|(?:frame|size|progress)\s*=)", 正则选项)
    Private Shared ReadOnly 错误开头 As New Regex(
        "^(?:(?:error|fatal):|(?:Error (?:during|while|opening|reading|writing|initializing|parsing|setting|creating|decoding|encoding)|Failed to (?:open|initialize|create|configure|read|write)|Could not (?:open|initialize|create))\b)", 正则选项)

    Shared Sub New()
        Try
            Dim entries As New List(Of 规则)
            For Each item In FFmpeg错误字典_v6.条目
                For Each pattern In item.句式.Split("|"c)
                    If String.IsNullOrWhiteSpace(pattern) OrElse pattern(0) = "*"c Then Throw New FormatException("错误句式缺少固定开头：" & item.句式)
                    entries.Add(New 规则(item.优先级, item.建议, pattern))
                Next
            Next
            Dim groups As New List(Of List(Of 规则))
            Dim current As List(Of 规则) = Nothing
            For Each entry In entries.OrderBy(Function(r) r.片段(0), StringComparer.OrdinalIgnoreCase)
                If current Is Nothing OrElse Not entry.片段(0).StartsWith(current(0).片段(0), StringComparison.OrdinalIgnoreCase) Then
                    current = New List(Of 规则)
                    groups.Add(current)
                End If
                current.Add(entry)
            Next
            索引 = groups.Select(Function(g) g.ToArray()).ToArray()
            起始片段 = SearchValues.Create(索引.Select(Function(g) g(0).片段(0)).ToArray(), StringComparison.OrdinalIgnoreCase)
        Catch ex As Exception
            索引错误 = ex.GetBaseException().Message
            Diagnostics.Trace.TraceError(ex.ToString())
        End Try
    End Sub

    Private Shared Function 查找分组(line As String, offset As Integer) As 规则()
        Dim lo = 0, hi = 索引.Length - 1
        While lo <= hi
            Dim mid = (lo + hi) \ 2
            Dim prefix = 索引(mid)(0).片段(0)
            Dim cmp = String.Compare(line, offset, prefix, 0, prefix.Length, StringComparison.OrdinalIgnoreCase)
            If cmp = 0 Then Return 索引(mid)
            If cmp < 0 Then hi = mid - 1 Else lo = mid + 1
        End While
        Return Nothing
    End Function

    ' 仅解析行首的日志级别，不把路径中包含的 [error] 当作级别。
    Private Shared Function 正文位置(line As String, ByRef 显式错误 As Boolean, ByRef 警告 As Boolean) As Integer
        Dim pos = 0
        While pos < line.Length
            If Char.IsWhiteSpace(line(pos)) Then
                pos += 1
                Continue While
            End If
            If line(pos) <> "["c Then Exit While
            Dim close = line.IndexOf("]"c, pos + 1)
            If close < 0 Then Exit While
            Dim tag = line.AsSpan(pos + 1, close - pos - 1)
            pos = close + 1
            If tag.Length > 7 Then Continue While ' [组件名 @ 地址]
            If MemoryExtensions.Equals(tag, "warning".AsSpan(), StringComparison.OrdinalIgnoreCase) Then
                警告 = True
            ElseIf MemoryExtensions.Equals(tag, "error".AsSpan(), StringComparison.OrdinalIgnoreCase) OrElse
                   MemoryExtensions.Equals(tag, "fatal".AsSpan(), StringComparison.OrdinalIgnoreCase) OrElse
                   MemoryExtensions.Equals(tag, "panic".AsSpan(), StringComparison.OrdinalIgnoreCase) Then
                显式错误 = True
            ElseIf MemoryExtensions.Equals(tag, "info".AsSpan(), StringComparison.OrdinalIgnoreCase) OrElse
                   MemoryExtensions.Equals(tag, "verbose".AsSpan(), StringComparison.OrdinalIgnoreCase) OrElse
                   MemoryExtensions.Equals(tag, "debug".AsSpan(), StringComparison.OrdinalIgnoreCase) OrElse
                   MemoryExtensions.Equals(tag, "trace".AsSpan(), StringComparison.OrdinalIgnoreCase) Then
                Return -1
            End If
        End While
        Return pos
    End Function

    Private Shared Function 识别(line As String, ByRef start As Integer, ByRef warning As Boolean) As 规则
        If String.IsNullOrEmpty(line) OrElse line.StartsWith("[3FUI]", StringComparison.Ordinal) Then Return Nothing
        Dim explicitError As Boolean
        start = 正文位置(line, explicitError, warning)
        If start < 0 OrElse warning Then Return Nothing
        If 索引错误 IsNot Nothing Then Return If(explicitError OrElse 错误开头.IsMatch(line.AsSpan(start)), 未知错误, Nothing)
        Dim hit = 匹配日志正文(line, start)
        If explicitError Then Return If(hit, 未知错误)
        If hit IsNot Nothing AndAlso start > 0 AndAlso line.AsSpan(0, start).Contains("_nvenc @".AsSpan(), StringComparison.OrdinalIgnoreCase) AndAlso
           NVENC能力警告.IsMatch(line.AsSpan(start)) Then
            warning = True
            Return Nothing
        End If
        If start >= line.Length Then Return Nothing
        Dim body = line.AsSpan(start)
        If hit Is Nothing Then
            Select Case Char.ToUpperInvariant(line(start))
                Case "E"c, "F"c, "C"c
                    If 错误开头.IsMatch(body) Then Return 未知错误
            End Select
            Return Nothing
        End If
        ' 仅命中规则后才需要排除元数据、媒体标题等非错误行。
        If 非错误.IsMatch(body) Then Return Nothing
        If start > 0 AndAlso Char.IsWhiteSpace(line(0)) Then
            Dim colon = body.IndexOf(":"c)
            If colon > 0 AndAlso (Char.IsWhiteSpace(line(start + colon - 1)) OrElse body.Slice(0, colon).IndexOf(" "c) < 0) Then Return Nothing
        End If
        Return hit
    End Function

    ' 不把出错路径内的英文文件名当作失败原因。保留操作与路径后的系统错误。
    Private Shared Function 匹配日志正文(line As String, start As Integer) As 规则
        If line.Length - start > 3 AndAlso line(start + 1) = ":"c AndAlso (line(start + 2) = "\"c OrElse line(start + 2) = "/"c) Then
            Dim reason = line.LastIndexOf(": ", StringComparison.Ordinal)
            Return If(reason > start + 2, 匹配句式(line, reason), Nothing)
        End If
        If start < line.Length AndAlso (line(start) = "E"c OrElse line(start) = "e"c) Then
            Dim text = line.AsSpan(start)
            Const input As String = "Error opening input"
            Const output As String = "Error opening output"
            Dim operation As String = Nothing
            If text.StartsWith((input & " file ").AsSpan(), StringComparison.OrdinalIgnoreCase) Then
                operation = input
            ElseIf text.StartsWith((output & " ").AsSpan(), StringComparison.OrdinalIgnoreCase) AndAlso
                   Not text.StartsWith((output & " files:").AsSpan(), StringComparison.OrdinalIgnoreCase) Then
                operation = output
            End If
            If operation IsNot Nothing Then
                Dim reason = line.LastIndexOf(": ", StringComparison.Ordinal)
                If reason <= start + operation.Length Then Return 匹配句式(operation)
                Return 匹配句式(String.Concat(operation.AsSpan(), line.AsSpan(reason)))
            End If
        End If
        Return 匹配句式(line)
    End Function

    Private Shared Function 匹配句式(line As String, Optional offset As Integer = 0) As 规则
        If 起始片段 Is Nothing Then Return Nothing
        Dim best As 规则 = Nothing
        Dim 已检查 As HashSet(Of 规则) = Nothing
        While offset < line.Length
            Dim found = line.AsSpan(offset).IndexOfAny(起始片段)
            If found < 0 Then Exit While
            offset += found
            If offset = 0 OrElse Not Char.IsLetterOrDigit(line(offset)) OrElse Not Char.IsLetterOrDigit(line(offset - 1)) Then
                Dim candidates = 查找分组(line, offset)
                If candidates IsNot Nothing Then
                    For Each entry In candidates
                        If best IsNot Nothing AndAlso (entry.优先级 < best.优先级 OrElse
                           (entry.优先级 = best.优先级 AndAlso entry.固定长度 <= best.固定长度)) Then Continue For
                        If Not line.AsSpan(offset).StartsWith(entry.片段(0).AsSpan(), StringComparison.OrdinalIgnoreCase) Then Continue For
                        ' * 可跨过任意文本。第一次完整前缀之后缺少的片段，后面的同一前缀也不可能找到。
                        If line.Length > 1024 AndAlso entry.片段.Length > 1 Then
                            If 已检查 Is Nothing Then 已检查 = New HashSet(Of 规则)
                            If Not 已检查.Add(entry) Then Continue For
                        End If
                        If entry.匹配后续(line, offset) Then best = entry
                    Next
                End If
            End If
            offset += 1
        End While
        Return best
    End Function

    Friend Shared Function 是否错误输出(line As String) As Boolean
        If line IsNot Nothing AndAlso line.StartsWith("[3FUI]", StringComparison.Ordinal) Then
            Return line.StartsWith("[3FUI] ffprobe 未能获取媒体总时长", StringComparison.Ordinal) OrElse
                   line.StartsWith("[3FUI] 处理建议：", StringComparison.Ordinal) OrElse line.StartsWith("[3FUI] 关键日志：", StringComparison.Ordinal) OrElse
                   (line.StartsWith("[3FUI] 阶段 ", StringComparison.Ordinal) AndAlso line.Contains(" 退出码 "))
        End If
        Return 识别(line, Nothing, Nothing) IsNot Nothing
    End Function

    Private 最佳 As 规则
    Private 关键行 As String
    Private 最低驱动版本 As String
    Private 版本原文 As String
    Private 待确认转换 As String
    Private 上一行 As String
    Private 上一行命中 As 规则
    Private 上一行正文位置 As Integer
    Private 上一行警告 As Boolean
    Private 设备限制 As 规则
    Private 设备限制原文 As String

    ' nvenc_check_capabilities 在逐卡探测时也会输出警告，仅在随后找不到可用设备时用于诊断。
    Private Shared ReadOnly NVENC能力警告 As New Regex(
        "^(?:Codec not supported|RC lookahead|Lookahead level|Max B-frames|10 bit encode|YUV4[24][24]P|Temporal AQ|Weighted Prediction|" &
        "Lossless encoding|CABAC entropy coding|(?:Each|Middle|Hierarchical) B frame reference mode|" &
        "Multiple reference frames|Interlaced encoding|Intra refresh|Temporal filtering|Unidirectional B-Frames|" &
        "Constrained encoding|Multiview not supported|Width \d+ exceeds|Height \d+ exceeds)",
        正则选项)

    ' nvenc_load_libraries 在库缺失和 API 版本不足时都会输出最低要求。只提取原文中的数字，
    ' 不用编译时的头文件版本反推驱动，也不把 Required / Found 当作显卡驱动版本。
    Private Shared ReadOnly 驱动版本正则 As New Regex("minimum required Nvidia driver for nvenc is\s+([0-9]+(?:\.[0-9]+)+)\b", RegexOptions.IgnoreCase Or RegexOptions.CultureInvariant)
    Private Shared ReadOnly 接口版本正则 As New Regex("Required:\s*([0-9]+\.[0-9]+)\s+Found:\s*([0-9]+\.[0-9]+)", RegexOptions.IgnoreCase Or RegexOptions.CultureInvariant)

    Friend Function 接收(line As String) As Boolean
        If String.IsNullOrWhiteSpace(line) Then Return False
        Dim start As Integer, warning As Boolean
        ' 只缓存当前进程最近一行的静态结果。跨行状态仍须逐行处理。
        Dim hit As 规则
        If String.Equals(上一行, line, StringComparison.Ordinal) Then
            hit = 上一行命中
            start = 上一行正文位置
            warning = 上一行警告
        Else
            hit = 识别(line, start, warning)
            上一行 = If(line.Length <= 1024, line, Nothing)
            上一行命中 = hit
            上一行正文位置 = start
            上一行警告 = warning
        End If
        If 设备限制 IsNot Nothing AndAlso line.Contains("Nvenc initialized successfully", StringComparison.OrdinalIgnoreCase) AndAlso
           同一编码器(设备限制原文, line) Then 清除设备限制()
        If start < 0 Then Return False
        ' 默认日志不含级别。NVENC 会逐卡测试能力，只有全都失败时才能把探测警告当作根因。
        If warning Then
            If 索引错误 Is Nothing AndAlso NVENC能力警告.IsMatch(line.AsSpan(start)) Then
                设备限制 = 匹配句式(line)
                设备限制原文 = line
            End If
            Return False
        End If
        ' 新版 FFmpeg 有时只在格式协商失败后的 Link 行显示 scale_cuda。
        If 待确认转换 IsNot Nothing Then
            Dim detail = line.AsSpan(start)
            If detail.StartsWith("Link '".AsSpan(), StringComparison.OrdinalIgnoreCase) Then
                If line.Contains("scale_cuda", StringComparison.OrdinalIgnoreCase) Then
                    line = 待确认转换 & "  " & line
                    hit = 匹配句式(line)
                    待确认转换 = Nothing
                End If
            ElseIf Not (detail.StartsWith("Pixel formats:".AsSpan(), StringComparison.OrdinalIgnoreCase) OrElse
                        detail.StartsWith("src:".AsSpan(), StringComparison.OrdinalIgnoreCase) OrElse
                        detail.StartsWith("dst:".AsSpan(), StringComparison.OrdinalIgnoreCase)) Then
                待确认转换 = Nothing
            End If
        End If
        If hit Is Nothing Then Return False
        If hit.片段(0) = "Impossible to convert between the formats" AndAlso
           Not line.Contains("scale_cuda", StringComparison.OrdinalIgnoreCase) Then 待确认转换 = line
        If 设备限制 IsNot Nothing AndAlso hit.建议 = NVENC设备不可用 AndAlso 同一编码器(设备限制原文, line) Then
            hit = 设备限制
            line = 设备限制原文
            清除设备限制()
        End If
        If hit.建议 = NVENC驱动要求 AndAlso (最低驱动版本 Is Nothing OrElse 同一编码器(关键行, line)) Then
            Dim version = 驱动版本正则.Match(line)
            If version.Success Then
                最低驱动版本 = version.Groups(1).Value
                版本原文 = line
            End If
        End If
        ' 同等优先级保留首条，避免重复报错及后续的退出信息淹没起因。
        If 最佳 Is Nothing OrElse hit.优先级 > 最佳.优先级 Then
            最佳 = hit
            关键行 = line
        End If
        Return True
    End Function

    Private Shared Function 同一编码器(previous As String, current As String) As Boolean
        Dim a = previous.IndexOf("_nvenc @", StringComparison.OrdinalIgnoreCase)
        Dim b = current.IndexOf("_nvenc @", StringComparison.OrdinalIgnoreCase)
        If a < 0 OrElse b < 0 Then Return True
        Dim endA = previous.IndexOf("]"c, a), endB = current.IndexOf("]"c, b)
        If endA < 0 OrElse endB < 0 Then Return False
        Return MemoryExtensions.Equals(previous.AsSpan(a, endA - a), current.AsSpan(b, endB - b), StringComparison.OrdinalIgnoreCase)
    End Function

    Private Sub 清除设备限制()
        设备限制 = Nothing
        设备限制原文 = Nothing
    End Sub

    Friend ReadOnly Property 原文 As String
        Get
            Return 关键行
        End Get
    End Property

    Friend ReadOnly Property 建议 As String
        Get
            If 索引错误 IsNot Nothing Then Return $"错误诊断暂不可用，请查看上方的原始日志。索引初始化失败（{索引错误}）"
            If 最佳 Is Nothing Then Return 未知建议
            Dim 驱动要求 = If(版本原文 IsNot Nothing AndAlso 同一编码器(版本原文, 关键行), 最低驱动版本, Nothing)
            Select Case 最佳.建议
                Case NVENC接口过旧
                    Dim api = 接口版本正则.Match(关键行)
                    If Not api.Success AndAlso 驱动要求 Is Nothing Then Return 最佳.建议
                    Dim detail = If(api.Success, $"当前驱动支持 NVENC API {api.Groups(2).Value}，FFmpeg 需要 {api.Groups(1).Value}。", "")
                    Dim target = If(驱动要求 Is Nothing, "适用于该显卡的新版驱动", $" {驱动要求} 或更高版本的驱动")
                    Return $"NVIDIA 驱动版本过低。请安装{target}并重启。{detail}若显卡已停止更新，可换用兼容的 FFmpeg 或软件编码。"
                Case NVENC驱动要求, NVENC库缺失
                    If 驱动要求 IsNot Nothing Then Return $"本次 NVENC 编码要求 NVIDIA 驱动 {驱动要求} 或更高版本。{最佳.建议}"
            End Select
            Return 最佳.建议
        End Get
    End Property
End Class
