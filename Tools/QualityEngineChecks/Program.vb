' Windows: dotnet run -c Release --project Tools\QualityEngineChecks
' 用固定时间戳和评分日志验证本项目调度。测试进程自身充当可控的子进程，无需 FFmpeg 或媒体。
Imports System.IO
Imports System.Text.RegularExpressions
Imports System.Threading
Imports QualityEngineChecks.画质评测引擎

Module Program
    Private Sub 检查(ok As Boolean, message As String)
        If Not ok Then Throw New InvalidOperationException(message)
        Console.WriteLine("通过  " & message)
    End Sub

    Sub Main(args As String())
        If args.Contains("-read_intervals") Then
            模拟探测(args)
            Return
        End If
        If args.Contains("-nostdin") Then
            模拟评分(args)
            Return
        End If
        检查时间轴()
        检查切点Async().GetAwaiter().GetResult()
        检查窗口()
        检查对齐()
        检查抽样坏帧()
        检查预算()
        检查调度Async().GetAwaiter().GetResult()
    End Sub

    Private Function 建轴(name As String, frames As Integer, fps As Integer, gop As Integer) As 评测时间轴
        Dim axis As New 评测时间轴(name, fps)
        For i = 0 To frames - 1
            axis.添加(New 比特率可视化数据核心.包信息 With {
                .时间秒 = 7 + i / fps, .时长秒 = 1 / fps, .关键帧 = i Mod gop = 0, .字节数 = i + 1})
        Next
        axis.完成()
        Return axis
    End Function

    Private Sub 检查时间轴()
        Dim axis = 建轴("ref", 1800, 1, 70)
        Dim cached = 评测时间轴.连续评测("ref", 1, axis.时长, axis)
        Dim empty = 评测时间轴.连续评测("ref", 1, axis.时长, Nothing)
        检查(cached.仅元数据 AndAlso cached.码率(1000000, 4000000) = 24 AndAlso
           Double.IsNaN(empty.码率(0, 1000000)), "缓存按左闭右开区间取视频包，未命中不新建索引")
        Dim bounds = 评测时间轴.公共区间({cached}, Nothing, Nothing, True)
        检查(bounds.StartUs = 350000000 AndAlso bounds.EndUs = 1470000000, "满 30 分钟的片头和片尾独立定位")
        bounds = 评测时间轴.公共区间({cached}, 9000000L, Nothing, True)
        检查(bounds.StartUs = 9000000 AndAlso bounds.EndUs = 1470000000, "手填片头不触发自动裁剪")
        Dim shortClip = 建轴("short", 1799, 1, 70)
        检查(评测时间轴.公共区间({shortClip}, Nothing, Nothing, True).StartUs = 0, "不满 30 分钟保留原边界")
        For Each size In {359, 360, 361}
            Dim t = 建轴("gop", 1800, 1, size)
            检查(t.自动切点(300000000, True) = If(size < 360, size * 1000000L, 300000000L), $"GOP 长 {size} 秒")
        Next
        Dim scan As New 评测时间轴.切点范围(300000000L, 7000000L)
        scan.读取("287.0|286.0|K__")
        scan.读取("303.0|302.0|___")
        检查(Not scan.结束, "定位后超过 15 秒仍没有找到后一关键帧，继续读")
        scan.读取("357.0|356.0|K__")
        Dim cut As (起 As Long, 止 As Long)
        检查(scan.结束 AndAlso scan.取范围(axis.时长, cut) AndAlso cut.起 = 280000000 AndAlso cut.止 = 350000000,
           "按实际起始 PTS 确认局部边界")
        Dim late As New 评测时间轴.切点范围(300000000L, 0)
        late.读取("350|349|K__")
        检查(late.缺前帧 AndAlso Not late.取范围(axis.时长, cut), "定位过晚不能猜测前一关键帧")
        Dim veryLong As New 评测时间轴.切点范围(300000000L, 0)
        veryLong.读取("0|0|K__")
        veryLong.读取("361|359|___")
        检查(Not veryLong.结束, "不能用重排序的 PTS 提前结束")
        veryLong.读取("362|360|___")
        检查(veryLong.结束, "已能确定 GOP 达到 360 秒就停止探测")
    End Sub

    Private Sub 模拟探测(args As String())
        Dim interval = args(Array.IndexOf(args, "-read_intervals") + 1)
        Select Case args.Last()
            Case "seek"
                If interval.StartsWith("1507%") Then Return
                If Not interval.StartsWith("1147%") Then Throw New InvalidOperationException(interval)
                Console.WriteLine("1477|1476|K__")
                Console.WriteLine("1547|1546|K__")
            Case "boundary"
                Console.WriteLine("307|306|K__")
                If Double.Parse(interval.Split("%"c)(1), Globalization.CultureInfo.InvariantCulture) > 667 Then
                    Console.WriteLine("667|666|K__")
                End If
        End Select
    End Sub

    Private Async Function 检查切点Async() As Task
        Dim exe = Path.Combine(AppContext.BaseDirectory, "QualityEngineChecks.exe")
        Dim t = 评测时间轴.连续评测("seek", 24, 1800000000L, Nothing)
        Dim ok = Await t.补查切点Async(exe, 7000000, 1500000000, CancellationToken.None)
        检查(ok AndAlso t.自动切点(1500000000, False) = 1470000000, "首次定位为空时向前补查，正确扣除非零起始时间")
        检查(Await t.补查切点Async("不应启动探测器", 7000000, 1500000000, CancellationToken.None), "重复查询复用已确认的局部切点")
        t = 评测时间轴.连续评测("boundary", 24, 1800000000L, Nothing)
        ok = Await t.补查切点Async(exe, 7000000, 300000000, CancellationToken.None)
        检查(ok AndAlso t.自动切点(300000000, True) = 300000000, "局部探测能确认恰好 360 秒的 GOP")
    End Function

    Private Sub 检查窗口()
        Dim src = 建轴("ref", 6800, 24, 3000)
        Dim p As New 候选任务 With {.参考 = src, .对比 = 建轴("a", 6800, 24, 3000), .同步 = True, .帧数 = 6800}
        Dim ids = Enumerable.Range(0, 6800).ToArray()
        Dim jobs As New List(Of 评分项) From {New 评分项 With {.文件 = p, .类型 = 指标类型.XPSNR, .本轮目标 = ids}}
        Dim cuts = 划分窗口(jobs, 0, 4096, CancellationToken.None)
        检查(cuts.SequenceEqual({3002, 6800}), "长 GOP 的切点给 XPSNR 留出邻帧，仍只用两窗")
        p.对比 = 建轴("b", 6800, 24, 3700)
        cuts = 划分窗口(jobs, 0, 4096, CancellationToken.None)
        检查(cuts.SequenceEqual({3702, 6800}), "原片与对比文件关键帧错开时按合计解码量选切点")
        Dim nextCuts = 划分窗口(jobs, cuts(0), 512, CancellationToken.None)
        Dim last = cuts(0)
        For Each finish In nextCuts
            If finish <= last OrElse finish - last > 512 Then Throw New InvalidOperationException("窗口越界")
            last = finish
        Next
        检查(last = 6800 AndAlso ids.SequenceEqual(Enumerable.Range(0, 6800)), "降档只重排待处理后缀，不改计分目标")
        Dim timed As New 候选任务 With {.参考 = 建轴("ref", 120, 60, 60), .对比 = 建轴("x", 120, 60, 60),
            .同步 = True, .参考首帧 = 3, .对比首帧 = 4, .帧数 = 100}
        Dim x As New 评分项 With {.文件 = timed, .类型 = 指标类型.XPSNR}
        检查(测试输入帧(x, {0, 10}).SequenceEqual({-2, -1, 0, 8, 9, 10}), "高帧率 XPSNR 保留前两帧，不改变非零起点")
        Dim feedback As New 并发反馈()
        feedback.降档(2)
        检查(feedback.上限 = 1 AndAlso feedback.窗口上限 = 512, "资源压力下减小并发和窗口")
        For i = 1 To 5
            feedback.完成(1, 100, 1)
        Next
        检查(feedback.上限 = 2 AndAlso feedback.窗口上限 = 4096, "资源恢复后逐步扩大窗口和并发")
        feedback.完成(2, 70, 1)
        feedback.完成(2, 70, 1)
        检查(feedback.上限 = 1, "并发提高而吞吐量持续下降时退档")
    End Sub

    Private Sub 检查对齐()
        Dim regular = 建轴("ref", 100, 24, 48)
        Dim ms As New 评测时间轴("milliseconds", 24)
        Dim uneven As New 评测时间轴("irregular", 24)
        For i = 0 To 99
            ms.添加(New 比特率可视化数据核心.包信息 With {.时间秒 = Math.Round(i / 24, 3), .时长秒 = 1 / 24})
            uneven.添加(New 比特率可视化数据核心.包信息 With {.时间秒 = 7 + i / 24 + If(i = 12, 0.000004, 0), .时长秒 = 1 / 24})
        Next
        ms.完成()
        uneven.完成()
        检查(regular.索引时间表达式(10).Contains("7000000+round((n+10)") AndAlso ms.索引时间表达式(0).EndsWith("*1000"),
           "仅对能精确复原的微秒或毫秒时基生成核对表达式")
        检查(测试对齐(regular, {3}) AndAlso Not 测试对齐(regular, {}) AndAlso
           Not 测试对齐(regular, {2, 3}) AndAlso Not 测试对齐(regular, {3, 4}),
           "图内核对要求唯一的正确末帧，缺帧、多帧和越界标记均失败")
        Dim fullLog = Enumerable.Range(10, 4).Select(Function(i) CInt(regular.开头 + regular.相对时间(i))).ToArray()
        检查(测试对齐(regular, fullLog, False) AndAlso Not 测试对齐(regular, fullLog.Take(3).ToArray(), False),
           "不支持图内核对时逐帧比对完整日志，缺帧仍然报错")
        Dim stamps = Enumerable.Range(10, 4).Select(Function(i) CInt(uneven.开头 + uneven.相对时间(i))).ToArray()
        检查(uneven.可抽样 AndAlso uneven.索引时间表达式(10) = "" AndAlso 测试对齐(uneven, stamps),
           "索引有微小偏差时保留完整的逐帧 PTS 校验")
        stamps(2) += 3
        检查(Not 测试对齐(uneven, stamps), "非规则时间戳偏差超过 2 微秒时不能通过")
    End Sub

    Private Sub 检查抽样坏帧()
        Dim p As New 候选任务 With {.分层 = New 分层帧表(10000, 24, 0.1, 42), .帧数 = 10000, .截尾 = True, .同步 = True}
        For Each metric In [Enum].GetValues(Of 指标类型)()
            Dim item As New 评分项 With {.文件 = p, .类型 = metric, .上限 = 0.1, .深度 = 2}
            Dim lower = If(metric = 指标类型.SSIM, 0.49, If(metric = 指标类型.VMAF, 29.0, 19.0))
            Dim normal = If(metric = 指标类型.SSIM, 0.9, 70.0)
            item.原始值.AddRange(p.分层.新增目标(0, 2).Select(
                Function(id, i) New 帧成绩 With {.帧号 = id, .值 = If(i Mod 20 < 7, lower, normal)}))
            item.轮末统计()
            检查(Not item.待处理 AndAlso Not item.结果.成功 AndAlso item.结果.抽样 AndAlso item.结果.坏帧占比.Value = 0.35 AndAlso
               item.结果.错误信息 = "坏帧过多" AndAlso item.原始值 Is Nothing, $"{metric} 抽样坏帧超限只保留比例与失败状态，不补样")
        Next
    End Sub

    Private Sub 检查预算()
        检查(测试并发上限(512, 8192, 512, 0, 16) = 0, "主存余量不足时拒绝启动")
        检查(测试并发上限(8192, 300, 256, 128, 16) = 0 AndAlso 测试并发上限(8192, 1024, 256, 512, 16) = 1,
           "显存余量不足时不扩大并发")
        检查(测试并发上限(8192, 8192, 512, 256, 16) = 4 AndAlso 测试并发上限(8192, 8192, 512, 256, 3) = 1,
           "总并发同时受 CPU 和单批上限约束")
    End Sub

    Private Class 进度接收器
        Implements IProgress(Of 评分项)
        Public Sub Report(value As 评分项) Implements IProgress(Of 评分项).Report
        End Sub
    End Class

    Private Function 构造任务(ParamArray files As String()) As List(Of 候选任务)
        Dim src = 评测时间轴.连续评测("ref", 24, 1000000, Nothing)
        Dim info As New 视频流信息 With {.宽度 = 640, .高度 = 360, .像素格式 = "yuv420p"}
        Dim tasks As New List(Of 候选任务)
        For Each file In files
            Dim p As New 候选任务 With {.参考 = src, .对比 = 评测时间轴.连续评测(file, 24, 1000000, Nothing),
                .参考信息 = info, .对比信息 = info, .帧数 = 1, .终点 = 1000000}
            For Each m In {指标类型.PSNR, 指标类型.SSIM, 指标类型.VMAF, 指标类型.XPSNR}
                p.项目.Add(New 评分项 With {.文件 = p, .类型 = m, .Pool = "mean"})
            Next
            tasks.Add(p)
        Next
        Return tasks
    End Function

    Private Async Function 检查调度Async() As Task
        Dim exe = Path.Combine(AppContext.BaseDirectory, "QualityEngineChecks.exe")
        Dim log As New List(Of String)
        Dim run As Func(Of List(Of 候选任务), Task) =
            Function(files) New 画质评测引擎(exe, Nothing, AddressOf log.Add, New 进度接收器()).调度Async(files, CancellationToken.None)
        Dim runner As New 画质评测引擎(exe, Nothing, AddressOf log.Add, New 进度接收器())
        Dim blocked = 构造任务("blocked")(0).项目(1)
        blocked.上限 = 0.001
        Await runner.测试预算执行Async({blocked}.ToList(), 0)
        检查(Not blocked.待处理 AndAlso blocked.深度 = 0 AndAlso blocked.本轮目标 Is Nothing AndAlso
           blocked.结果.错误信息.Contains("可用内存或显存不足") AndAlso Not log.Any(Function(s) s.StartsWith("共享解码")),
           "无预算时不启动进程，也不分配目标数组")
        log.Clear()
        Dim staged = 构造任务("a", "b", "c", "d")
        For Each kind In {评测组.VMAF, 评测组.XPSNR, 评测组.PSNR与SSIM}
            Dim capacity = 测试并发上限(8192, 1536, 512, If(kind = 评测组.VMAF, 512, 256), 16)
            For Each group In staged.Chunk(capacity)
                Dim tasks = group.SelectMany(Function(p) p.项目).Where(Function(j) 测试分组(j, kind)).ToList()
                Await runner.测试预算执行Async(tasks, capacity)
            Next
        Next
        Dim inputs = log.Where(Function(s) s.StartsWith("共享解码")).Select(Function(s) s.Split("（"c)(0))
        检查(staged.SelectMany(Function(p) p.项目).All(Function(j) j.结果.成功) AndAlso
           inputs.SequenceEqual({"共享解码：3 路输入，2 个分支", "共享解码：3 路输入，2 个分支", "共享解码：5 路输入，4 个分支", "共享解码：5 路输入，8 个分支"}),
           "模拟各组上限 2、4、4 时，四个版本分四批，每批只登记一次原片")
        log.Clear()
        Dim one = 构造任务("one")
        Await run(one)
        检查(one(0).项目.All(Function(j) j.结果.成功) AndAlso
           log.Where(Function(s) s.StartsWith("共享解码")).Count() = 1 AndAlso log.Any(Function(s) s.Contains("2 路输入，4 个分支")),
           "单视频四项混合，只启动一个评分进程")
        log.Clear()
        Dim many = 构造任务("a", "b", "c", "d")
        Await run(many)
        Dim order = log.Where(Function(s) s.StartsWith("评测组 ")).Select(Function(s) s.Split("，"c)(0))
        检查(order.SequenceEqual({"评测组 VMAF 开始", "评测组 VMAF 完成", "评测组 XPSNR 开始", "评测组 XPSNR 完成",
                              "评测组 PSNR与SSIM 开始", "评测组 PSNR与SSIM 完成"}) AndAlso
           many.SelectMany(Function(p) p.项目).All(Function(j) j.结果.成功), "四文件分组不交叉，尾批仍遵循原分组")
        log.Clear()
        Dim cpu = 构造任务("a", "b")
        For Each p In cpu
            p.项目.RemoveAll(Function(j) j.类型 <> 指标类型.SSIM)
        Next
        Await run(cpu)
        检查(log.Where(Function(s) s.StartsWith("评测组 ")).Count() = 2 AndAlso cpu.All(Function(p) p.项目(0).结果.成功),
           "只评 SSIM 时不启动空组")
        log.Clear()
        Dim missing = 构造任务("missing")
        Await run(missing)
        检查(missing(0).项目.All(Function(j) j.结果.成功 = (j.类型 <> 指标类型.SSIM)), "单项日志丢失不影响其他分支")
        log.Clear()
        For Each kind In [Enum].GetValues(Of 指标类型)()
            Dim metric = kind
            Dim bad = 构造任务("bad-" & metric.ToString().ToLowerInvariant())
            bad(0).截尾 = True
            Await run(bad)
            Dim failed = bad(0).项目.Single(Function(j) j.类型 = metric)
            检查(Not failed.待处理 AndAlso Not failed.结果.成功 AndAlso failed.结果.错误信息 = "坏帧过多" AndAlso
               failed.结果.坏帧占比.Value = 1 AndAlso bad(0).项目.Where(Function(j) j IsNot failed).All(Function(j) j.结果.成功),
               $"全量 {metric} 坏帧超限时另外三项正常完成")
        Next
        Dim unfiltered = 构造任务("bad-vmaf")
        Await run(unfiltered)
        检查(unfiltered(0).项目.All(Function(j) j.结果.成功) AndAlso
           unfiltered(0).项目.Single(Function(j) j.类型 = 指标类型.VMAF).结果.汇总值 = 29.999, "关闭剔除后允许低分")
        log.Clear()
        Dim retry = 构造任务("pressure", "b")
        Await run(retry)
        检查(retry.SelectMany(Function(p) p.项目).All(Function(j) j.结果.成功 AndAlso j.结果.已处理帧数 = 1) AndAlso
           log.Any(Function(s) s.Contains("cannot allocate memory")), "共享进程失败后原组内拆批，没有重复成绩")
    End Function

    Private Sub 模拟评分(args As String())
        Dim graph = File.ReadAllText("graph.txt") & vbLf & String.Join(vbLf, args)
        If args.Contains("pressure") AndAlso graph.Contains("psnr=") AndAlso graph.Contains("ssim=") Then
            Console.Error.WriteLine("cannot allocate memory")
            Environment.ExitCode = 1
            Return
        End If
        For Each m As Match In Regex.Matches(graph, "\](psnr|ssim|xpsnr|libvmaf)=[^\r\n;]*?'(metric\d+\.log)'")
            Dim path = m.Groups(2).Value
            Select Case m.Groups(1).Value
                Case "libvmaf"
                    Dim score = If(args.Contains("bad-vmaf"), "29.999", "80")
                    File.WriteAllText(path, $"<frames><frame frameNum=""0"" vmaf=""{score}""/></frames>")
                Case "psnr"
                    File.WriteAllText(path, "frame:0" & vbLf & "lavfi.psnr.psnr_avg=" & If(args.Contains("bad-psnr"), "19.999", "40"))
                Case "ssim"
                    If Not args.Contains("missing") Then File.WriteAllText(path, "n:1 All:" & If(args.Contains("bad-ssim"), "0.499", "0.99"))
                Case "xpsnr"
                    File.WriteAllText(path, "n:1 XPSNR y: " & If(args.Contains("bad-xpsnr"), "21  u: 17  v: 17", "40"))
            End Select
        Next
    End Sub
End Module

Partial Friend NotInheritable Class 画质评测引擎
    Friend Shared Function 测试对齐(axis As 评测时间轴, stamps As Integer(), Optional compact As Boolean = True) As Boolean
        Dim route As New 输入路 With {.源 = axis, .首帧 = 10, .末帧 = 13, .检查帧 = True}
        route.登记端口("null", "output")
        构建输入图(route, 0, New List(Of String), False, 1, compact)
        Dim inputs As New List(Of 输入路) From {route}
        For i = 0 To stamps.Length - 1
            If route.图内核对 Then
                记录位置($"[metadata@check0] frame:{stamps(i)}   pts:{axis.开头 + axis.相对时间(10 + stamps(i))}", inputs)
            Else
                记录位置($"[showinfo@check0] n: {i} pts: {stamps(i)}", inputs)
            End If
        Next
        Dim job As New 评分项 With {.上限 = 0.1, .文件 = New 候选任务 With {.参考 = axis}}
        Return Not 对齐异常(inputs, job)
    End Function

    Friend Shared Function 测试输入帧(j As 评分项, ids As Integer()) As Integer()
        Return 创建分支(j, ids).输入帧
    End Function

    Friend Shared Function 测试分组(j As 评分项, kind As 评测组) As Boolean
        Return 属于组(j, kind)
    End Function

    Friend Function 测试预算执行Async(jobs As List(Of 评分项), capacity As Integer) As Task
        调度 = New 并发反馈()
        Dim limits As New 启动预算 With {.数量 = capacity, .窗口 = 4096, .缓冲 = 128}
        Return 执行批次Async(jobs, 16, limits, CancellationToken.None)
    End Function

    Friend Shared Function 测试并发上限(ram As Long, video As Long, host As Long, device As Long, cpu As Integer) As Integer
        Return 并发上限(ram * MiB, video * MiB, host * MiB, device * MiB, cpu)
    End Function
End Class
