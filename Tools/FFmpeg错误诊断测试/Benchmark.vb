' dotnet run --project Tools/FFmpeg错误诊断测试 -c Release -- --bench
' 每组预热一次，报告后续五轮耗时中位数及最后一轮当前线程的内存分配。
Imports System.Diagnostics

Module 诊断性能测试
    Friend Sub 运行基准()
        Dim watch = Stopwatch.StartNew()
        Dim stage As New FFmpeg错误诊断_v6
        stage.接收("[hevc_nvenc @ 123] No capable devices found")
        Console.WriteLine($"首次诊断 {watch.Elapsed.TotalMilliseconds:F2} ms")
        测量("常规输出", 100000, "[libx264 @ 0x1234] using cpu capabilities: MMX2 SSE2Fast SSSE3 SSE4.2 AVX", "  Stream #0:0: Video: h264, yuv420p", "  title : test title", "[out#0/mp4 @ 0] video:162KiB audio:0KiB subtitle:0KiB", "Output #0, mp4, to 'title.mp4':")
        测量("错误输出", 100000, "[AVFilterGraph @ 123] No such filter: 'blur2'", "[h264_nvenc @ 11] InitializeEncoder failed: invalid param (8)", "[vf#0:0 @ 0] Task finished with error: Invalid argument", "Error opening output file C:\path\x.mp4.", "[h264 @ 1] Invalid NAL unit size (4 > 3).")
        Const repeated As String = "[h264 @ 1] Invalid NAL unit size (4 > 3)."
        测量("重复输出", 100000, repeated, New String(repeated.ToCharArray()))
        测量("长行", 20, String.Concat(Enumerable.Repeat("Option abc ", 1400)))
    End Sub

    Private Sub 测量(name As String, count As Integer, ParamArray lines As String())
        Dim stage As New FFmpeg错误诊断_v6
        Dim elapsed(4) As Double
        Dim hits = 0
        Dim watch As New Stopwatch()
        Dim bytes As Long
        For round = -1 To elapsed.Length - 1
            Dim allocated = GC.GetAllocatedBytesForCurrentThread()
            watch.Restart()
            For i = 1 To count \ lines.Length
                For Each line In lines
                    If stage.接收(line) Then hits += 1
                Next
            Next
            watch.Stop()
            bytes = GC.GetAllocatedBytesForCurrentThread() - allocated
            If round >= 0 Then elapsed(round) = watch.Elapsed.TotalMilliseconds
        Next
        Array.Sort(elapsed)
        Console.WriteLine($"{name} {count} 行 {elapsed(2):F2} ms，分配 {bytes} B，命中 {hits \ 6}")
    End Sub
End Module
