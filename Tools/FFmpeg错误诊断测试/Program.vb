' dotnet run --project Tools/FFmpeg错误诊断测试 -- --ffmpeg
' 不带 --ffmpeg 时仅使用固定样例，无需本机安装 FFmpeg。

Imports System.Diagnostics

Module 测试
    Private Sub 验证(expected As String, ParamArray lines As String())
        Dim result As New FFmpeg错误诊断_v6
        For Each line In lines
            Dim hit = result.接收(line)
            If expected = "" AndAlso hit Then Throw New Exception("误报：" & line)
        Next
        If Not result.建议.Contains(expected) Then Throw New Exception($"预期 {expected}，得到 {result.建议}，原文 {result.原文}{vbLf}{String.Join(vbLf, lines)}")
    End Sub

    Private Sub 实测(expected As String, ParamArray args As String())
        Dim info As New ProcessStartInfo("ffmpeg") With {.UseShellExecute = False, .RedirectStandardError = True, .CreateNoWindow = True}
        For Each arg In {"-nostdin", "-hide_banner", "-f", "lavfi", "-i", "color=s=16x16:d=0.1"}.Concat(args).Concat({"-f", "null", "-"})
            info.ArgumentList.Add(arg)
        Next
        Using p = Process.Start(info)
            Dim log = p.StandardError.ReadToEnd()
            p.WaitForExit()
            If (p.ExitCode = 0) <> (expected = "") Then Throw New Exception(log)
            验证(expected, log.Split({vbCr, vbLf}, StringSplitOptions.RemoveEmptyEntries))
        End Using
    End Sub

    Sub Main(args As String())
        If args.Contains("--bad-index") Then
            ' 单独进程注入坏规则，验证首次初始化失败后高亮和诊断仍可使用。
            FFmpeg错误字典_v6.条目(0) = (5, "", "bad rule")
            验证("索引初始化失败", "[fatal] Unknown failure")
            If Not FFmpeg错误诊断_v6.是否错误输出("[error] Unknown failure") Then Throw New Exception("级别回退失败")
            Console.WriteLine("索引异常降级通过")
            Return
        End If
        If args.Contains("--bench") Then
            运行基准()
            Return
        End If
        ' 同一首字母必须保留多条规则，后台任务和日志高亮可能同时首次使用索引。
        Threading.Tasks.Parallel.For(0, 16,
            Sub(i)
                If Not FFmpeg错误诊断_v6.是否错误输出("Disk quota exceeded") Then Throw New Exception("索引缺少磁盘错误")
                验证("NVIDIA 驱动版本过低", "Driver does not support the required nvenc API version.")
            End Sub)
        Dim patterns As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        For Each item In FFmpeg错误字典_v6.条目
            If String.IsNullOrWhiteSpace(item.建议) Then Throw New Exception(item.句式)
            For Each pattern In item.句式.Split("|"c)
                If Not patterns.Add(pattern) OrElse Not FFmpeg错误诊断_v6.是否错误输出(pattern.Replace("*", "示例")) Then Throw New Exception(pattern)
                Dim sample As New FFmpeg错误诊断_v6
                sample.接收(pattern.Replace("*", "123"))
                If sample.建议 <> item.建议 Then Throw New Exception(pattern & " -> " & sample.建议)
            Next
        Next
        验证("", Nothing, "", "[3FUI] 执行：ffmpeg -i 'Invalid argument.mp4'", "[warning] Invalid argument", "[AVFilter @ 1234] [info] Error opening output", "  title : No space left on device", "Input #0, mov, from 'Unknown encoder.mp4':", "  Stream #0:0: Video: h264", "frame=20 size=42 time=0.1", "0 decoding errors", "Stream map '0:a?' matches no streams; ignoring.", "Initialized an internal MFX session using hardware implementation", "[libx264] using cpu capabilities: SSE2")
        验证("", "Output #0, mp4, to 'No space left on device.mp4':", "  comment : Failed to open input", "[3FUI] 任务开始：Unknown encoder", "[libav @ 1] [warning] No such file or directory")
        验证("没有匹配的轨道", "Stream #0:1 is disabled and cannot be mapped.")
        验证("转换中断", "[vf#0:0 @ 0] Task finished with error: custom failure", "Terminating thread with error: custom failure")
        验证("转换中断", "Task finished with error code: -1 (custom failure)")
        验证("暂时无法确定")
        Dim stage As New FFmpeg错误诊断_v6
        Const first As String = "[libx264 @ 0xA] width not divisible by 2 (15x15)"
        For Each line In {first, first, "Error while opening encoder", "Invalid argument", "Conversion failed!"}
            If Not stage.接收(line) Then Throw New Exception("未标为错误：" & line)
        Next
        If stage.原文 <> first OrElse Not stage.建议.Contains("偶数") Then Throw New Exception("关键日志被后续报错覆盖")
        For Each line In {"[3FUI] 阶段 单次 退出码 -22", "[3FUI] 关键日志：" & stage.原文, "[3FUI] 处理建议：" & stage.建议}
            If Not FFmpeg错误诊断_v6.是否错误输出(line) OrElse stage.接收(line) Then Throw New Exception("摘要高亮或重复诊断出错")
        Next
        验证("暂时无法确定", "[component @ a] [error] Something new", "Conversion failed!")
        验证("磁盘空间不足", "[out#0/mp4 @ 1234] Error writing trailer: No space left on device", "Conversion failed!")
        验证("找不到输出目录", "Error opening output D:\x\a.mp4: No such file or directory", "Error opening output files: No such file or directory")
        验证("找不到文件", "[in#0 @ 8888] Error opening input: No such file or directory")
        验证("文件访问被拒绝", "Error opening input file xxx", "Error opening input files: Permission denied")
        验证("缺少关键索引", "[mov @ 12345] moov atom not found", "Error opening input: Invalid data found when processing input")
        验证("NVIDIA 驱动版本过低", "[h264_nvenc @ 123] Driver does not support the required nvenc API version. Required: 12.2 Found: 12.0", "No capable devices found", "Error while opening encoder", "Conversion failed!")
        Const api As String = "[av1_nvenc @ 0x123] Driver does not support the required nvenc API version. Required: 13.1 Found: 12.2"
        Const minimum As String = "[av1_nvenc @ 0x123] The minimum required Nvidia driver for nvenc is 610.00 or newer"
        Const missing As String = "[h264_nvenc @ 0xA] Cannot load nvEncodeAPI64.dll"
        For Each lines In {New String() {api, minimum}, New String() {minimum, api}}
            Dim driver As New FFmpeg错误诊断_v6
            For Each line In lines.Concat({"No capable devices found", "Error while opening encoder", "Conversion failed!"})
                driver.接收(line)
            Next
            If driver.原文 <> api OrElse Not driver.建议.Contains("610.00 或更高版本") OrElse
               Not driver.建议.Contains("支持 NVENC API 12.2") OrElse Not driver.建议.Contains("需要 13.1") Then Throw New Exception(driver.建议)
        Next
        验证("驱动库", missing, minimum, "Error while opening encoder")
        验证("550.54.14", minimum.Replace("610.00", "550.54.14"))
        验证("适用于该显卡的新版驱动", api, minimum.Replace("610.00", "(unknown)"))
        验证("NVIDIA 驱动版本过低", api)
        验证("显存或帧缓冲区", "[hevc_nvenc @ 0] CreateBitstreamBuffer failed: out of memory (10)")
        验证("编码会话", "[h264_nvenc @ 0] OpenEncodeSessionEx failed: out of memory (10)", "No capable devices found")
        验证("低于 NVENC", "InitializeEncoder failed: invalid param (8): Frame Dimension less than the minimum supported value.")
        验证("拒绝当前参数", "InitializeEncoder failed: invalid param (8): invalid preset")
        验证("前瞻设置", "RC lookahead not supported", "No capable devices found")
        验证("", "[h264_nvenc @ 1] [warning] RC lookahead not supported", "[h264_nvenc @ 1] [info] Nvenc initialized successfully")
        验证("前瞻设置", "[h264_nvenc @ 1] [warning] RC lookahead not supported", "[h264_nvenc @ 1] [fatal] No capable devices found")
        验证("磁盘空间不足", "[h264_nvenc @ 1] [warning] RC lookahead not supported", "Error writing trailer: No space left on device")
        验证("B 帧", "Max B-frames 5 exceed 3", "Provided device doesn't support required NVENC features")
        验证("Intel QSV 不接受", "Error initializing the encoder: invalid video parameters (-15)")
        验证("失去响应", "[hevc_qsv @ 123] Error during encoding: device lost (-13)")
        验证("23.30", "[hevc_amf @ 0] 10-bit encoder is not supported by AMD GPU drivers versions lower than 23.30.")
        验证("运行库", "DLL amfrt64.dll failed to open", "Failed to create  hardware device context (AMF) : Unknown error occurred")
        验证("10 位输入", "[h264_amf @ 0] 10-bit input video is not supported by AMF H264 encoder")
        验证("", "[h264_nvenc @ 0] Nvenc initialized successfully", "[hevc_nvenc @ 123] Loaded Nvenc version 13.1", "[h264_amf @ 0] B-frames=4 is not supported by this GPU, switched to 3")
        验证("Intel QSV", "Error creating a MFX session: -9.")
        验证("AMD AMF", "[h264_amf @ 123] CreateComponent(AMFVideoEncoderVCE_AVC) failed with error 10")
        验证("采样率", "Specified sample rate 30000 is not supported by the aac encoder")
        验证("输出容器", "Could not find tag for codec subrip in stream #2, codec not currently supported in container", "Could not write header: Invalid argument")
        验证("硬件解码", "Impossible to convert between the formats supported by the filter 'x' and the filter 'y'")
        Const conversion As String = "Impossible to convert between the formats supported by the filter 'graph -1 input from stream 0:0' and the filter 'auto_scale_0'"
        Const cudaLink As String = "Link 'auto_scale_0.default' -> 'Parsed_scale_cuda_0.default':"
        验证("默认 CPU scale", conversion, "Link 'graph -1 input from stream 0:0.default' -> 'auto_scale_0.default':",
           "  Pixel formats:", "    src: yuv420p", "    dst: yuv420p", cudaLink, "  Pixel formats:", "    dst: cuda",
           "Error reinitializing filters!", "Task finished with error: Function not implemented", "Could not open encoder before EOF")
        验证("保留 NVENC", conversion.Replace("graph -1 input from stream 0:0", "Parsed_scale_cuda_1"))
        验证("硬件解码", conversion, "Error reinitializing filters!", cudaLink)
        验证("", cudaLink, "  Pixel formats:", "    dst: cuda")
        验证("服务器拒绝访问", "[https @ 0x1] HTTP ERROR 403 Forbidden")
        验证("找不到指定滤镜", "[AVFilterGraph @ 0] No such filter: 'xxx'", "Error opening output files: Invalid argument")
        验证("默认 CPU scale", "[error] " & conversion, "[error]   Pixel formats:", "[error]     src: yuv420p",
           "[error]     dst: yuv420p", "[error] " & cudaLink, "[vf#0:0 @ 1] [error] Error reinitializing filters!")
        验证("文件访问被拒绝", "Error opening output C:\No space left on device.mp4: Permission denied")
        验证("找不到文件", "Error opening input file D:\Unknown encoder.mkv.", "Error opening input files: No such file or directory")
        验证("找不到文件", "D:\No space left on device.mp4: No such file or directory")
        验证("", "C:\Invalid argument.mp4", "  title : Unknown encoder", "[info] [h264_nvenc @ 1] No capable devices found",
           "[h264_nvenc @ 1] RC lookahead not supported", "[hevc_nvenc @ 1] Nvenc initialized successfully")
        验证("磁盘空间不足", "[h264_nvenc @ 1] RC lookahead not supported", "Error writing trailer: No space left on device")
        验证("前瞻设置", "[h264_nvenc @ 1] RC lookahead not supported", "[h264_nvenc @ 1] No capable devices found")
        验证("没有可用的 NVENC", "[h264_nvenc @ 1] [warning] RC lookahead not supported", "[hevc_nvenc @ 2] No capable devices found")
        验证("没有可用的 NVENC", "[h264_nvenc @ 1] [warning] RC lookahead not supported", "[h264_nvenc @ 1] [info] Nvenc initialized successfully", "[h264_nvenc @ 1] No capable devices found")
        验证("适用于该显卡的新版驱动", api, minimum.Replace("0x123", "0x234"))
        验证("显卡不支持所选编码格式", "[hevc_nvenc @ 1] [warning] Codec not supported", "[hevc_nvenc @ 1] [fatal] No capable devices found")
        验证("磁盘空间不足", "[error] unrelated", "[fatal] No space left on device")
        验证("磁盘空间不足", String.Concat(Enumerable.Repeat("Option abc ", 8000)) & "No space left on device")
        验证("", String.Concat(Enumerable.Repeat("Option abc ", 8000)), New String(" "c, 64000) & "metadata:")
        If args.Contains("--nvenc") Then
            ' 本机 NVENC 的最小画面尺寸高于 16x16，独立于无显卡环境下也能运行的测试。
            实测("低于 NVENC", "-c:v", "h264_nvenc")
            实测("默认 CPU scale", "-filter:v", "scale_cuda=w=iw/2:h=-2", "-c:v", "hevc_nvenc", "-preset", "p7",
               "-tune", "uhq", "-pix_fmt", "p010le", "-rc", "vbr", "-cq", "28")
        End If
        If args.Contains("--ffmpeg") Then
            实测("")
            实测("", "-metadata", "title=No space left on device", "-metadata", "comment=Unknown encoder")
            实测("找不到文件", "-i", Guid.NewGuid().ToString("N") & ".mp4")
            实测("找不到输出目录", "-f", "mp4", IO.Path.Combine(IO.Path.GetTempPath(), Guid.NewGuid().ToString("N"), "out.mp4"))
            实测("找不到编码器", "-c:v", "__unknown__")
            实测("找不到指定滤镜", "-vf", "__unknown__")
            实测("没有匹配的轨道", "-map", "0:a")
            实测("直接复制", "-c:v", "copy", "-vf", "scale=8:8")
            实测("画面宽高", "-c:v", "libx264", "-vf", "scale=15:15")
            实测("不认识该选项", "-no_such_option", "1")
            实测("裁剪", "-vf", "crop=50:50")
        End If
        Console.WriteLine($"通过，{patterns.Count} 个句式，{FFmpeg错误字典_v6.条目.Length} 组建议。")
    End Sub
End Module
