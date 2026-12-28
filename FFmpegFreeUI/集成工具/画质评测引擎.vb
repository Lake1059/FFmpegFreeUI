Imports System.Globalization
Imports System.IO
Imports System.Text
Imports System.Text.RegularExpressions
Imports System.Threading
Imports System.Xml

' 每次评测创建一个引擎，资源预算和 FFmpeg 兼容性降级仅在本次任务内共享。
Partial Friend NotInheritable Class 画质评测引擎
    Private ReadOnly FFmpeg路径 As String
    Private ReadOnly 模型名称 As String
    Private ReadOnly 使用Cuda模型 As Boolean
    Private ReadOnly 使用Hdr模型 As Boolean
    Private ReadOnly 追加评测记录 As Action(Of String)
    Private ReadOnly 进度 As IProgress(Of 评分项)

    Friend Sub New(executable As String, model As VmafModelDisplayItem, log As Action(Of String), progress As IProgress(Of 评分项))
        FFmpeg路径 = executable
        模型名称 = If(model?.ModelValue, "")
        使用Cuda模型 = model IsNot Nothing AndAlso model.UseCuda
        使用Hdr模型 = model IsNot Nothing AndAlso model.IsHdr
        追加评测记录 = log
        进度 = progress
    End Sub

#Region "评测任务与结果"

    Friend NotInheritable Class 指标结果数据
        Public Property 成功 As Boolean = False
        Public Property 误差 As Double?
        Public Property 坏帧占比 As Double?
        Public Property 总帧数 As Integer
        Public Property 抽样 As Boolean
        Public Property 汇总值 As Double = Double.NaN
        Public Property 每帧数据 As New List(Of Double)
        ' 帧号为评测片段内的零基索引；VMAF 子采样时不连续。
        Public Property 每帧帧号 As New List(Of Integer)
        Public Property 评测帧率 As Double = 0
        Public Property 评测起始秒数 As Double = 0
        Public Property 原始首帧号 As Integer
        Public Property 帧间隔 As Integer = 1
        Public Property 已处理帧数 As Integer = 0
        Public Property 错误信息 As String = ""
        ' 仅供运行中已打开的图表读取，失败、取消或发布最终数据时释放。
        Public Property 预览帧 As List(Of 帧成绩)
        Public ReadOnly Property 数据锁 As New Object()
        Public Property 实际模型 As String = ""
        Public Property 模型说明 As String = ""
    End Class

    Friend NotInheritable Class 进程运行结果
        Public Property ExitCode As Integer = -1
        Public Property Output As String = ""
    End Class

    Friend NotInheritable Class 视频流信息
        Public Property 宽度 As Integer = 0
        Public Property 高度 As Integer = 0
        Public Property 像素格式 As String = ""
        Public Property 帧率 As String = ""
        Public Property 色彩范围 As String = ""
        Public Property 色彩矩阵 As String = ""
        Public Property 色彩原色 As String = ""
        Public Property 色彩传递 As String = ""
        Public Property 色度位置 As String = ""
        Public Property 时长 As Long
        Public Property 开头 As Long
        Public Property 码率 As Double = Double.NaN
    End Class

    Friend NotInheritable Class 候选任务
        Public 参考, 对比 As 评测时间轴
        Public 参考信息, 对比信息 As 视频流信息
        Public 参考首帧, 对比首帧, 帧数 As Integer
        Public 起点, 终点 As Long
        Public 同步, 截尾 As Boolean
        Public 分层 As 分层帧表
        Public 项目 As New List(Of 评分项)
    End Class

    Friend NotInheritable Class 评分项
        Public 文件 As 候选任务
        Public 类型 As 指标类型
        Public 结果 As New 指标结果数据
        Public 上限 As Double
        Public Pool As String = ""
        Public 深度 As Integer
        Public 本轮目标 As Integer()
        Public 进度帧数 As Integer
        Public 原始值 As New List(Of 帧成绩)
        Public ReadOnly Property 抽样 As Boolean
            Get
                Return 上限 > 0
            End Get
        End Property
        Public ReadOnly Property 待处理 As Boolean
            Get
                Return Not 结果.成功 AndAlso 结果.错误信息 = ""
            End Get
        End Property

        ' 同批任务共享评测区间和分层帧表，目标数组生成后只读。
        Public Sub 取目标(cache As Dictionary(Of (步长 As Integer, 起始深度 As Integer, 结束深度 As Integer), Integer()))
            If Not 抽样 Then
                Dim stride = 结果.帧间隔
                If cache.TryGetValue((stride, 0, 0), 本轮目标) Then Return
                ReDim 本轮目标((文件.帧数 - 1) \ stride)
                For i = 0 To 本轮目标.Length - 1
                    本轮目标(i) = i * stride
                Next
                cache.Add((stride, 0, 0), 本轮目标)
                Return
            End If
            Dim previous = 深度
            深度 = If(previous = 0, 2, 文件.分层.补样深度(previous, 结果.误差, 上限))
            If cache.TryGetValue((0, previous, 深度), 本轮目标) Then Return
            本轮目标 = 文件.分层.新增目标(previous, 深度)
            cache.Add((0, previous, 深度), 本轮目标)
        End Sub

        Public Sub 轮末统计()
            Dim count = If(抽样, 文件.帧数, 原始值.Count)
            Dim width = If(抽样, 文件.分层.层宽, count)
            Dim stats = 汇总成绩(原始值, 类型, count, width, 深度, 文件.截尾, Pool)
            结果.误差 = stats.误差
            结果.总帧数 = If(Not 文件.同步 AndAlso 结果.帧间隔 = 1, 原始值.Count, 文件.帧数)
            结果.抽样 = Not stats.全量
            If Not stats.可以停止(上限) Then Return
            SyncLock 结果.数据锁
                结果.预览帧 = Nothing
                If stats.坏帧过多 Then
                    结果.坏帧占比 = stats.坏帧占比
                    结果.错误信息 = 坏帧过多提示
                    原始值 = Nothing
                    本轮目标 = Nothing
                    Return
                End If
            End SyncLock
            If Double.IsNaN(stats.分数) Then Throw New InvalidDataException("无法汇总计分帧")
            ' 单轮内按帧号顺序提交，只有补样后才需要合并排序。
            If 深度 > 2 Then 原始值.Sort(Function(a, b) a.帧号.CompareTo(b.帧号))
            Dim values As New List(Of Double)(原始值.Count)
            Dim indices As New List(Of Integer)(原始值.Count)
            For Each row In 原始值
                If indices.Count > 0 AndAlso row.帧号 <= indices.Last() Then Throw New InvalidDataException("帧号重复")
                indices.Add(row.帧号)
                values.Add(规范化FFMetrics帧值(类型, row.分数))
            Next
            SyncLock 结果.数据锁
                结果.每帧帧号 = indices
                结果.每帧数据 = values
                结果.汇总值 = stats.分数
                结果.成功 = True
            End SyncLock
            原始值 = Nothing
            本轮目标 = Nothing
        End Sub
    End Class

#End Region

#Region "输入对齐与滤镜图"

    ' 当两路像素格式不一致时，统一到常见且受全部四个滤镜支持的 10-bit 4:2:0 格式。
    ' 选择 4:2:0 而非 4:4:4 是为了让原始色度采样率不成为评分差异；同时保留 10-bit 精度。
    Private Const 统一评测像素格式 As String = "yuv420p10le"

    ' 每个分支有自己的输入帧表、计分目标和日志；相同路径只在输入表中登记一次。
    Private NotInheritable Class 计分分支
        Public 项 As 评分项
        Public 目标 As Integer()
        Public 输入帧 As Integer()
        Public 日志 As String
        Public 步长 As Integer = 1
        Public 连续 As Boolean
        ' 全量组即使借用了另一组的索引，也只需记录连续区间前后的时域上下文。
        Public 前置, 后置 As Integer
    End Class

    Private NotInheritable Class 输入路
        Public 源 As 评测时间轴
        Public 首帧 As Integer
        Public 末帧 As Integer
        Public ReadOnly 预处理 As New Dictionary(Of String, List(Of String))(StringComparer.Ordinal)
        Public 起点, 终点 As Long
        Public 检查帧, 按时间, 图内核对 As Boolean
        Public 已读 As Integer
        Public 顺序异常 As Boolean

        Public Sub 登记端口(filter As String, port As String)
            Dim ports As List(Of String) = Nothing
            If Not 预处理.TryGetValue(filter, ports) Then
                ports = New List(Of String)
                预处理.Add(filter, ports)
            End If
            ports.Add(port)
        End Sub

        Public Function 分流(head As String, index As Integer) As String
            Dim graph As New StringBuilder(head)
            If 预处理.Count > 1 Then
                graph.Append($",split={预处理.Count}")
                For i = 0 To 预处理.Count - 1
                    graph.Append($"[src{index}_{i}]")
                Next
            End If
            Dim branch = 0
            For Each item In 预处理
                graph.Append(If(预处理.Count > 1, $";[src{index}_{branch}]", ",")).Append(item.Key)
                If item.Value.Count > 1 Then graph.Append($",split={item.Value.Count}")
                For Each port In item.Value
                    graph.Append($"[{port}]")
                Next
                branch += 1
            Next
            Return graph.ToString()
        End Function
    End Class

    Private Shared Function 创建分支(job As 评分项, targets As Integer()) As 计分分支
        Dim owner = job.文件
        Dim branch As New 计分分支 With {.项 = job, .目标 = targets}
        Dim context = 邻帧数(job)
        If targets Is Nothing Then
            branch.连续 = True
            branch.步长 = job.结果.帧间隔
            If owner.同步 AndAlso Not owner.参考.图片 Then
                Dim available = Math.Min(owner.参考首帧, owner.对比首帧)
                branch.前置 = Math.Min(context.前, available)
                If branch.步长 > 1 AndAlso available > 0 Then
                    If available >= branch.步长 Then
                        branch.前置 = branch.步长
                    Else
                        ' 不足一个完整步长时按帧计算，再按全局相位保留目标。
                        branch.步长 = 1
                    End If
                End If
                Dim tail = Math.Min(owner.参考.数量 - owner.参考首帧, owner.对比.数量 - owner.对比首帧)
                branch.后置 = Math.Min(context.后, tail - owner.帧数)
            End If
            Return branch
        End If
        Dim previous = context.前, following = context.后
        Dim first = -Math.Min(owner.参考首帧, owner.对比首帧)
        Dim last = Math.Min(owner.参考.数量 - owner.参考首帧, owner.对比.数量 - owner.对比首帧) - 1
        If job.类型 = 指标类型.VMAF AndAlso Not job.抽样 AndAlso job.结果.帧间隔 > 1 Then
            ' 将本窗口起点对齐到全局 SubSample 相位。可用时多保留整步预滚，供时域特征使用。
            Dim stride = job.结果.帧间隔
            If targets(0) = first OrElse targets(0) - stride >= first Then
                Dim begin = If(targets(0) = first, first, targets(0) - stride)
                Dim finish = Math.Min(last, targets.Last() + following)
                branch.输入帧 = Enumerable.Range(begin, finish - begin + 1).ToArray()
                branch.步长 = stride
                Return branch
            End If
        End If
        Dim keep As New List(Of Integer)
        For Each index In targets
            For j = Math.Max(first, index - previous) To Math.Min(last, index + following)
                If keep.Count = 0 OrElse j > keep.Last() Then keep.Add(j)
            Next
        Next
        branch.输入帧 = keep.ToArray()
        Return branch
    End Function

    ' 稀疏目标用二分判断，连续段合并。脚本文件避开 Windows 命令行长度限制。
    Private Shared Function 选择帧(ids As Integer(), offset As Integer, count As Integer) As String
        If ids.Length = count AndAlso ids(0) = offset Then Return ""
        Dim ranges As New List(Of (A As Integer, B As Integer))
        For Each id In ids
            Dim index = id - offset
            If ranges.Count > 0 AndAlso ranges.Last().B + 1 = index Then
                ranges(ranges.Count - 1) = (ranges.Last().A, index)
            Else
                ranges.Add((index, index))
            End If
        Next
        Return "select='" & 范围表达式(ranges, 0, ranges.Count) & "',"
    End Function

    Private Shared Function 范围表达式(ranges As List(Of (A As Integer, B As Integer)), a As Integer, b As Integer) As String
        If b - a = 1 Then
            Dim r = ranges(a)
            Return If(r.A = r.B, $"eq(n,{r.A})", $"between(n,{r.A},{r.B})")
        End If
        Dim mid = (a + b) \ 2
        Return $"if(lt(n,{ranges(mid).A}),{范围表达式(ranges, a, mid)},{范围表达式(ranges, mid, b)})"
    End Function

    Private Shared Function 注册输入(inputs As List(Of 输入路), branch As 计分分支, isRef As Boolean) As 输入路
        Dim pair = branch.项.文件
        Dim source = If(isRef, pair.参考, pair.对比)
        Dim origin = If(isRef, pair.参考首帧, pair.对比首帧)
        Dim first = If(branch.连续, origin - branch.前置, origin + branch.输入帧.First())
        Dim last = If(source.仅元数据, 0, If(branch.连续, origin + pair.帧数 - 1 + branch.后置, origin + branch.输入帧.Last()))
        Dim route = inputs.FirstOrDefault(Function(q) q.源 Is source)
        If route Is Nothing Then
            route = New 输入路 With {.源 = source, .首帧 = first, .末帧 = last}
            inputs.Add(route)
        End If
        route.首帧 = Math.Min(route.首帧, first)
        route.末帧 = Math.Max(route.末帧, last)
        route.按时间 = Not pair.同步
        route.起点 = pair.起点
        route.终点 = pair.终点
        route.检查帧 = route.检查帧 OrElse branch.项.抽样
        Return route
    End Function

    Private Shared Function 构建输入图(route As 输入路, number As Integer, args As List(Of String), hardware As Boolean, threads As Integer,
                                   Optional inlineCheck As Boolean = True) As String
        Dim source = route.源
        args.AddRange({"-threads", threads.ToString(CultureInfo.InvariantCulture), "-hwaccel", If(hardware AndAlso Not source.图片, "auto", "none")})
        If route.按时间 Then
            If route.起点 > 0 Then args.AddRange({"-ss", (route.起点 / 1000000.0).ToString("0.######", CultureInfo.InvariantCulture)})
            If route.终点 < Long.MaxValue Then args.AddRange({"-t", ((route.终点 - route.起点) / 1000000.0).ToString("0.######", CultureInfo.InvariantCulture)})
            args.AddRange({"-i", source.路径})
            Return route.分流($"[{number}:v:0]settb=AVTB", number)
        End If
        Dim firstUs = source.相对时间(route.首帧), endUs = source.相对时间(route.末帧 + 1)
        If firstUs > 0 AndAlso Not source.图片 Then
            ' 从前一帧所在 GOP 开始解码，按原始 PTS 剔除预滚，不能直接用 seek 后的局部编号当作原帧号。
            Dim seek = source.上个关键帧(Math.Max(0L, firstUs - 1))
            If seek > 0 Then args.AddRange({"-ss", (seek / 1000000.0).ToString("0.######", CultureInfo.InvariantCulture), "-noaccurate_seek"})
        End If
        args.AddRange({"-i", source.路径})
        Dim head = $"[{number}:v:0]settb=AVTB,trim=start_pts={source.开头 + firstUs}:end_pts={source.开头 + endUs}"
        If route.检查帧 Then
            Dim clock = If(inlineCheck, source.索引时间表达式(route.首帧), "")
            route.图内核对 = clock <> ""
            If route.图内核对 Then
                ' 使用输入自带的序号和 PTS。仅给异常帧和末帧加临时标记，打印后删除，不改变评分帧。
                ' 少帧则缺少末帧确认，多帧或提前收到标记都视为对齐失败。
                Dim last = route.末帧 - route.首帧
                Dim check = $"isnan(t)+gte(n,{last})+gt(abs(round(t*1000000)-({clock})),2)"
                Dim key = $"lavfi.ffui.check{number}"
                head &= $",metadata=mode=add:key={key}:value=1:enable='{check}'," &
                        $"metadata@check{number}=mode=print:key={key},metadata=mode=delete:key={key}"
            Else
                head &= $",showinfo@check{number}=checksum=0"
            End If
        End If
        Return route.分流(head, number)
    End Function

    Private Shared Function 输入筛选(route As 输入路, branch As 计分分支, origin As Integer) As String
        If branch.连续 Then
            Dim pair = branch.项.文件
            If pair.同步 AndAlso Not route.源.图片 Then
                Dim skip = origin - branch.前置 - route.首帧
                Dim finish = skip + branch.前置 + pair.帧数 + branch.后置
                Dim trim = If(skip = 0 AndAlso finish = route.末帧 - route.首帧 + 1, "", $"trim=start_frame={skip}:end_frame={finish},")
                Return trim & "setpts=N/(" & pair.参考.帧率.ToString("R", CultureInfo.InvariantCulture) & "*TB)"
            End If
            If Not pair.同步 AndAlso pair.参考.帧率 > 0 AndAlso pair.参考.帧率 = pair.对比.帧率 Then
                ' 同帧率 MKV/MP4 的时间基可能不同。仅校正舍入偏差，变帧率和掉帧仍按实际时间配对。
                Dim stepUs = (1000000.0 / pair.参考.帧率).ToString("R", CultureInfo.InvariantCulture)
                Dim tolerance = Math.Min(1500, 250000 / pair.参考.帧率).ToString("R", CultureInfo.InvariantCulture)
                Return $"setpts='if(lte(abs(PTS-STARTPTS-N*{stepUs}),{tolerance}),round(N*{stepUs}),PTS-STARTPTS)'"
            End If
            Return "setpts=PTS-STARTPTS"
        End If
        If route.源.图片 Then Return "setpts=PTS-STARTPTS"
        Dim filter = 选择帧(branch.输入帧, route.首帧 - origin, route.末帧 - route.首帧 + 1)
        ' 两路已经按原帧配对，使用同一时间基和局部顺序。保留源帧率供时间特征使用。
        Return filter & "setpts=N/(" & branch.项.文件.参考.帧率.ToString("R", CultureInfo.InvariantCulture) & "*TB)"
    End Function

    Private Function 构建分支图(branch As 计分分支, index As Integer, reference As 输入路, candidate As 输入路, threads As Integer) As String
        Dim job = branch.项, pair = job.文件, metric = job.类型
        Dim refInfo = pair.参考信息, distInfo = pair.对比信息
        Dim cuda = metric = 指标类型.VMAF AndAlso 使用Cuda模型
        Dim fmt = If(cuda, 获取VmafCuda像素格式(refInfo, distInfo), 获取指标像素格式(refInfo, distInfo))
        Dim dist = 构建视频预处理滤镜(distInfo, refInfo.宽度, refInfo.高度, fmt)
        Dim orig = 构建像素格式滤镜(fmt)
        If metric = 指标类型.VMAF Then
            Dim filters = 构建Vmaf预处理滤镜(refInfo, distInfo, fmt, cuda)
            dist = filters.Distorted
            orig = filters.Reference
            If 使用Hdr模型 Then
                dist &= 构建Hdr色彩标记(distInfo)
                orig &= 构建Hdr色彩标记(refInfo)
            End If
            If cuda Then
                dist &= ",hwupload"
                orig &= ",hwupload"
            End If
        End If
        ' 只合并同一路输入上完整滤镜表达式相同的处理，含目标选择、邻帧、尺寸、色彩和设备。
        reference.登记端口(输入筛选(reference, branch, pair.参考首帧) & orig, $"ref{index}")
        candidate.登记端口(输入筛选(candidate, branch, pair.对比首帧) & dist, $"dist{index}")
        Dim inputs = If(metric = 指标类型.XPSNR, $"[ref{index}][dist{index}]", $"[dist{index}][ref{index}]")
        Dim path = 引用过滤器参数(branch.日志)
        Dim op As String
        If metric = 指标类型.VMAF Then
            Dim model = 构建Vmaf模型参数(模型名称)
            Dim opt = If(model = "", "", ":model=" & 转义过滤器值(model))
            op = If(cuda, "libvmaf_cuda", "libvmaf") &
                $"=eof_action=endall:ts_sync_mode=nearest:log_fmt=xml:log_path={path}:n_threads={If(cuda, 0, threads)}:n_subsample={branch.步长}:pool={job.Pool}{opt}"
        ElseIf metric = 指标类型.PSNR Then
            ' stats_file 中的 PSNR 已舍入到两位小数。帧元数据保留更多位用于统计。
            op = $"psnr=eof_action=endall,metadata=mode=print:key=lavfi.psnr.psnr_avg:file={path}"
        Else
            op = $"{metric.ToString().ToLowerInvariant()}=eof_action=endall:stats_file={path}"
        End If
        Return inputs & op & $"[out{index}]"
    End Function

    Private Function 构建共享命令(branches As List(Of 计分分支), inputs As List(Of 输入路), folder As String, limits As 启动预算, budget As Integer) As List(Of String)
        Dim args As New List(Of String) From {"-nostdin", "-hide_banner", "-nostats"}
        If branches(0).项.文件.同步 Then args.Add("-copyts")
        Dim graph As New List(Of String)
        Dim routes As New List(Of (R As 输入路, D As 输入路))
        Dim vmafCount = branches.Where(Function(b) b.项.类型 = 指标类型.VMAF).Count()
        If vmafCount > 0 AndAlso 使用Cuda模型 Then args.AddRange({"-init_hw_device", "cuda=vmaf:0", "-filter_hw_device", "vmaf"})
        For i = 0 To branches.Count - 1
            Dim b = branches(i)
            b.日志 = $"metric{i}.log"
            routes.Add((注册输入(inputs, b, True), 注册输入(inputs, b, False)))
        Next
        If 支持限制滤镜帧数 Then
            args.AddRange({"-filter_buffered_frames", limits.缓冲.ToString(CultureInfo.InvariantCulture)})
        End If
        ' 每张图有独立的调度线程。把 XPSNR 等分支放到独立计算图，共用同一张输入图和同一进程。
        ' 密集与稀疏分支所需帧差异很大时，跨图队列会反复等待。此时在同图内选帧和分流。
        Dim linked = 支持图间分流 AndAlso 支持限制滤镜帧数 AndAlso limits.可分流 AndAlso
            branches.Count > 1 AndAlso budget >= inputs.Count + branches.Count + 1 AndAlso
            branches.Any(Function(b) b.项.类型 = 指标类型.XPSNR) AndAlso
            branches.All(Function(b) b.目标 Is branches(0).目标)
        Dim graphCount = If(linked, branches.Count + 1, 1)
        ' 多文件抽样需要反复解码 GOP。先给每个图和 VMAF 评分器留线程，剩余预算优先供各路软解。
        Dim sampleBatch = Not branches(0).连续 AndAlso inputs.Count > 2 AndAlso
            Not limits.硬解 AndAlso Not (vmafCount > 0 AndAlso 使用Cuda模型)
        Dim reserved = graphCount + 2 * vmafCount
        Dim decoderThreads = Math.Clamp(If(sampleBatch, (budget - reserved) \ inputs.Count,
                                            budget \ (inputs.Count + reserved)), 1, If(vmafCount > 0, 2, 4))
        Dim remaining = Math.Max(1, budget - decoderThreads * inputs.Count)
        Dim filterThreads = If(sampleBatch AndAlso vmafCount > 0, 1, Math.Clamp(remaining \ reserved, 1, 4))
        Dim threads = Math.Clamp((remaining - graphCount * filterThreads) \ Math.Max(1, vmafCount), 1, 16)
        If Not linked AndAlso vmafCount > 0 AndAlso vmafCount < branches.Count Then
            ' 全量和抽样混跑时要给解码与选帧留出相应的线程。
            decoderThreads = Math.Clamp(budget \ (inputs.Count + vmafCount + 1), 1, 4)
            threads = decoderThreads
            filterThreads = Math.Clamp(budget - decoderThreads * (inputs.Count + vmafCount), 1, 4)
        End If
        args.AddRange({"-filter_complex_threads", filterThreads.ToString(CultureInfo.InvariantCulture)})
        Dim outputs As New List(Of String)
        For i = 0 To branches.Count - 1
            outputs.Add(构建分支图(branches(i), i, routes(i).R, routes(i).D, threads))
        Next
        For i = 0 To inputs.Count - 1
            graph.Add(构建输入图(inputs(i), i, args, limits.硬解, decoderThreads, 支持图内核对))
        Next
        If Not linked Then graph.AddRange(outputs)
        File.WriteAllText(Path.Combine(folder, "graph.txt"), String.Join(";" & vbLf, graph), New UTF8Encoding(False))
        args.AddRange({If(使用旧版脚本参数, "-filter_complex_script", "-/filter_complex"), "graph.txt"})
        If linked Then
            For Each output In outputs
                args.AddRange({"-filter_complex", output})
            Next
        End If
        For i = 0 To branches.Count - 1
            args.AddRange({"-map", $"[out{i}]"})
        Next
        If 支持分支进度 Then args.AddRange({"-stats_mux_pre", "pipe:1", "-stats_mux_pre_fmt", "{sidx}:{n}"})
        args.AddRange({"-threads:v", "1", "-fps_mode", "passthrough", "-f", "null", "-"})
        Return args
    End Function

    Private Shared Function 构建Vmaf模型参数(model As String) As String
        Dim value = If(model, "").Trim()
        If value = "" Then Return ""
        If value.EndsWith(".json", StringComparison.OrdinalIgnoreCase) Then Return "path=" & value
        Return "version=" & value
    End Function

    Private Shared Function 获取指标像素格式(referenceInfo As 视频流信息, distortedInfo As 视频流信息) As String
        Dim referenceFormat = 清理像素格式(If(referenceInfo?.像素格式, ""))
        Dim distortedFormat = 清理像素格式(If(distortedInfo?.像素格式, ""))

        ' 无需转换时不插入 format 滤镜，保留 FFMetrics 在同格式素材上的原始计分结果。
        If referenceFormat <> "" AndAlso String.Equals(referenceFormat, distortedFormat, StringComparison.OrdinalIgnoreCase) Then Return ""
        Return 统一评测像素格式
    End Function

    Private Shared Function 获取VmafCuda像素格式(referenceInfo As 视频流信息, distortedInfo As 视频流信息) As String
        Dim formats = {清理像素格式(If(referenceInfo?.像素格式, "")), 清理像素格式(If(distortedInfo?.像素格式, ""))}
        For Each pixelFormatValue In formats
            If pixelFormatValue.Contains("10", StringComparison.OrdinalIgnoreCase) OrElse
               pixelFormatValue.Contains("12", StringComparison.OrdinalIgnoreCase) OrElse
               pixelFormatValue.Contains("16", StringComparison.OrdinalIgnoreCase) OrElse
               pixelFormatValue.Contains("p010", StringComparison.OrdinalIgnoreCase) OrElse
               pixelFormatValue.Contains("p016", StringComparison.OrdinalIgnoreCase) Then
                Return "yuv444p16le"
            End If
        Next

        ' libvmaf_cuda 只接受 yuv420p 或 yuv444p16 的 CUDA 帧。
        Return "yuv420p"
    End Function

    Friend Shared Function 清理像素格式(value As String) As String
        Dim text = If(value, "").Trim()
        If text = "" OrElse text.Equals("unknown", StringComparison.OrdinalIgnoreCase) Then Return ""
        If Not Regex.IsMatch(text, "^[A-Za-z0-9_]+$", RegexOptions.CultureInvariant) Then Return ""
        Return text
    End Function

    Friend Shared Function 有奇数边(info As 视频流信息) As Boolean
        Return info.宽度 Mod 2 <> 0 OrElse info.高度 Mod 2 <> 0
    End Function

    Private Shared Function 构建Vmaf预处理滤镜(referenceInfo As 视频流信息, distortedInfo As 视频流信息, pixelFormat As String, 使用Cuda As Boolean) As (Distorted As String, Reference As String)
        Dim distortedWidth = distortedInfo.宽度
        Dim distortedHeight = distortedInfo.高度
        If distortedWidth <> referenceInfo.宽度 AndAlso distortedHeight <> referenceInfo.高度 Then
            distortedHeight = Math.Max(1, CInt(Math.Round(CDbl(distortedHeight) * referenceInfo.宽度 / distortedWidth, MidpointRounding.AwayFromZero)))
            distortedWidth = referenceInfo.宽度
        End If

        Dim width = Math.Max(referenceInfo.宽度, distortedWidth)
        Dim height = Math.Max(referenceInfo.高度, distortedHeight)
        ' 奇数尺寸或奇数补边偏移不能让 4:2:0 的色度对齐改写位置或画布。
        If 有奇数边(referenceInfo) OrElse distortedWidth Mod 2 <> 0 OrElse distortedHeight Mod 2 <> 0 OrElse
            Math.Abs(referenceInfo.宽度 - distortedWidth) Mod 4 <> 0 OrElse Math.Abs(referenceInfo.高度 - distortedHeight) Mod 4 <> 0 Then
            Dim depthMatch = Regex.Match(If(pixelFormat = "", referenceInfo.像素格式, pixelFormat), "(?:p|gray)(9|10|12|14|16)(?:le|be)$", RegexOptions.CultureInvariant)
            Dim depth As Integer
            Integer.TryParse(depthMatch.Groups(1).Value, depth)
            pixelFormat = If(使用Cuda OrElse depth > 12, "yuv444p16le", If(depth > 10, "yuv444p12le", If(depth > 8, "yuv444p10le", "yuv444p")))
        End If

        Dim distorted = 构建视频预处理滤镜(distortedInfo, distortedWidth, distortedHeight, pixelFormat) & 构建补边滤镜(distortedWidth, distortedHeight, width, height)
        Dim reference = 构建像素格式滤镜(pixelFormat) & 构建补边滤镜(referenceInfo.宽度, referenceInfo.高度, width, height)
        Return (distorted, reference)
    End Function

    Private Shared Function 构建补边滤镜(sourceWidth As Integer, sourceHeight As Integer, width As Integer, height As Integer) As String
        If sourceWidth = width AndAlso sourceHeight = height Then Return ""
        Return $",pad={width}:{height}:{(width - sourceWidth) \ 2}:{(height - sourceHeight) \ 2}:color=black"
    End Function

    Private Shared Function 构建视频预处理滤镜(sourceInfo As 视频流信息, targetWidth As Integer, targetHeight As Integer, pixelFormat As String) As String
        Dim hasScale = targetWidth > 0 AndAlso targetHeight > 0 AndAlso
                       (sourceInfo Is Nothing OrElse sourceInfo.宽度 <> targetWidth OrElse sourceInfo.高度 <> targetHeight)
        Return If(hasScale, $",scale={targetWidth}:{targetHeight}:flags=bicubic", "") & 构建像素格式滤镜(pixelFormat)
    End Function

    Private Shared Function 构建Hdr色彩标记(info As 视频流信息) As String
        If info Is Nothing OrElse String.IsNullOrWhiteSpace(info.色彩范围) OrElse
           String.IsNullOrWhiteSpace(info.色彩原色) OrElse String.IsNullOrWhiteSpace(info.色彩传递) OrElse
           String.IsNullOrWhiteSpace(info.色彩矩阵) Then
            Throw New InvalidOperationException("HDR VMAF 需要两路视频完整的色彩范围、原色、传递函数和矩阵信息；当前输入缺少标记，不能猜测。请检查源文件和 FFmpeg/libvmaf 的 HDR 支持。")
        End If
        Dim range = If(info.色彩范围 = "pc", "full", If(info.色彩范围 = "tv", "limited", info.色彩范围))
        Return $",setparams=range={range}:color_primaries={info.色彩原色}:color_trc={info.色彩传递}:colorspace={info.色彩矩阵}"
    End Function

    Private Shared Function 构建像素格式滤镜(pixelFormat As String) As String
        Dim text = 清理像素格式(pixelFormat)
        If text = "" Then Return ""
        Return $",format={text}"
    End Function

    Private Shared Function 引用过滤器参数(value As String) As String
        Return "'" & 转义过滤器值(value) & "'"
    End Function

    Private Shared Function 转义过滤器值(value As String) As String
        Return If(value, "").Replace("\", "\\").Replace(":", "\:").Replace("'", "\'")
    End Function

#End Region

#Region "逐帧日志与分数解析"

    Private Shared Function 读取分支(branch As 计分分支, folder As String, token As CancellationToken) As List(Of 帧成绩)
        Dim result As New List(Of 帧成绩)
        Dim filePath = Path.Combine(folder, branch.日志)
        Dim current = 0, cursor = 0
        Dim accept As Action(Of 帧成绩) =
            Sub(row)
                If branch.连续 Then
                    row.帧号 = current - branch.前置
                    If Not branch.项.文件.同步 OrElse
                        (row.帧号 >= 0 AndAlso row.帧号 < branch.项.文件.帧数 AndAlso row.帧号 Mod branch.项.结果.帧间隔 = 0) Then
                        result.Add(row)
                    End If
                Else
                    If current >= branch.输入帧.Length Then Throw New InvalidDataException("返回帧数超过预期")
                    Dim frame = branch.输入帧(current)
                    If cursor < branch.目标.Length AndAlso frame = branch.目标(cursor) Then
                        row.帧号 = frame
                        result.Add(row)
                        cursor += 1
                    End If
                End If
                current += branch.步长
            End Sub
        If branch.项.类型 = 指标类型.VMAF Then
            ' 连续时间轴可能覆盖整片。逐帧消费日志，避免为长片构建完整文档树。
            Using reader = XmlReader.Create(filePath)
                While reader.Read()
                    If reader.NodeType <> XmlNodeType.Element OrElse reader.LocalName <> "frame" Then Continue While
                    token.ThrowIfCancellationRequested()
                    Dim n As Integer
                    Dim value = 解析浮点(reader.GetAttribute("vmaf"))
                    If Not Integer.TryParse(reader.GetAttribute("frameNum"), NumberStyles.None, CultureInfo.InvariantCulture, n) OrElse
                        n <> current OrElse Not Double.IsFinite(value) Then Throw New InvalidDataException("VMAF 输出帧号或分数异常")
                    accept(New 帧成绩 With {.值 = value})
                End While
            End Using
        Else
            Dim needScore = False
            For Each line In File.ReadLines(filePath)
                token.ThrowIfCancellationRequested()
                If String.IsNullOrWhiteSpace(line) Then Continue For
                If branch.项.类型 = 指标类型.PSNR Then
                    If Not needScore Then
                        If Not line.StartsWith("frame:", StringComparison.Ordinal) OrElse 提取键值(line, "frame") <> current Then Throw New InvalidDataException("PSNR 元数据帧号不连续")
                    Else
                        Dim score = 提取键值(line, "lavfi.psnr.psnr_avg")
                        If Double.IsNaN(score) Then Throw New InvalidDataException("PSNR 元数据缺少分数")
                        accept(New 帧成绩 With {.值 = score})
                    End If
                    needScore = Not needScore
                    Continue For
                End If
                ' XPSNR 在逐帧日志后另写一行全片汇总，不计入帧号。
                If branch.项.类型 = 指标类型.XPSNR AndAlso line.TrimStart().StartsWith("XPSNR average,", StringComparison.OrdinalIgnoreCase) Then Continue For
                If 获取Stats帧号(line, -1) <> current Then Throw New InvalidDataException("统计日志帧号不连续")
                Dim row As New 帧成绩
                Select Case branch.项.类型
                    Case 指标类型.XPSNR
                        Dim channels = 提取Xpsnr通道值(line)
                        If Not channels.TryGetValue("y", row.值) Then
                            row.值 = 计算无亮度通道均值(channels)
                        Else
                            row.有色度 = channels.TryGetValue("u", row.U) AndAlso channels.TryGetValue("v", row.V)
                        End If
                    Case 指标类型.SSIM
                        row.值 = 提取键值(line, "All")
                End Select
                If Double.IsNaN(row.分数) Then Throw New InvalidDataException("统计日志缺少分数")
                accept(row)
            Next
            If needScore Then Throw New InvalidDataException("PSNR 元数据不完整")
        End If
        If branch.连续 AndAlso branch.项.文件.同步 AndAlso result.Count <> (branch.项.文件.帧数 - 1) \ branch.项.结果.帧间隔 + 1 Then
            Throw New InvalidDataException("连续计分帧数与区间不符")
        End If
        If result.Count = 0 OrElse (Not branch.连续 AndAlso (cursor <> branch.目标.Length OrElse current < branch.输入帧.Length)) Then
            Throw New InvalidDataException("计分帧数或邻帧映射不符")
        End If
        Return result
    End Function

    Private Shared Function 获取Stats帧号(line As String, fallback As Integer) As Integer
        Dim match = Regex.Match(line, "\bn\s*:\s*(\d+)", RegexOptions.CultureInvariant)
        Dim number As Integer
        If match.Success AndAlso Integer.TryParse(match.Groups(1).Value, NumberStyles.Integer, CultureInfo.InvariantCulture, number) AndAlso number > 0 Then Return number - 1
        Return fallback
    End Function

    Private Shared Function 提取键值(line As String, key As String) As Double
        If String.IsNullOrWhiteSpace(line) Then Return Double.NaN
        Dim pattern = Regex.Escape(key) & "[:=]\s*(?<value>[+\-]?(?:Infinity|inf|nan|\d+(?:\.\d+)?))"
        Dim match = Regex.Match(line, pattern, RegexOptions.IgnoreCase Or RegexOptions.CultureInvariant)
        If Not match.Success Then Return Double.NaN
        Return 解析浮点(match.Groups("value").Value)
    End Function

    Private Shared Function 提取Xpsnr通道值(line As String) As Dictionary(Of String, Double)
        Dim result As New Dictionary(Of String, Double)(StringComparer.OrdinalIgnoreCase)
        If String.IsNullOrWhiteSpace(line) Then Return result

        For Each match As Match In Regex.Matches(line, "XPSNR\s+(?<channel>[a-z0-9]+):\s*(?<value>[+\-]?(?:Infinity|inf|nan|\d+(?:\.\d+)?))", RegexOptions.IgnoreCase Or RegexOptions.CultureInvariant)
            Dim channel = match.Groups("channel").Value
            Dim value = 解析浮点(match.Groups("value").Value)
            If Not Double.IsNaN(value) Then result(channel) = value
        Next

        ' FFmpeg 的最终汇总行只有首个通道带有 "XPSNR" 前缀，例如：
        ' "XPSNR y: 43.5788  u: 47.0558  v: 46.2689"。必须在该行中继续解析无前缀通道。
        If result.Count < 3 AndAlso Regex.IsMatch(line, "\bXPSNR\b", RegexOptions.IgnoreCase Or RegexOptions.CultureInvariant) Then
            For Each match As Match In Regex.Matches(line, "(?<channel>[yuvrgb])\s*:\s*(?<value>[+\-]?(?:Infinity|inf|nan|\d+(?:\.\d+)?))", RegexOptions.IgnoreCase Or RegexOptions.CultureInvariant)
                Dim channel = match.Groups("channel").Value
                Dim value = 解析浮点(match.Groups("value").Value)
                If Not Double.IsNaN(value) Then result(channel) = value
            Next
        End If
        Return result
    End Function

    Private Shared Function 计算无亮度通道均值(values As Dictionary(Of String, Double)) As Double
        If values Is Nothing OrElse values.Count = 0 Then Return Double.NaN
        Dim finite = values.Values.Where(AddressOf Double.IsFinite).ToList()
        If finite.Count > 0 Then Return finite.Average()
        If values.Values.Any(Function(v) Double.IsPositiveInfinity(v)) Then Return Double.PositiveInfinity
        Return Double.NaN
    End Function

    Private Shared Function 解析浮点(value As String) As Double
        If String.IsNullOrWhiteSpace(value) Then Return Double.NaN
        If value.Equals("inf", StringComparison.OrdinalIgnoreCase) OrElse value.Equals("infinity", StringComparison.OrdinalIgnoreCase) Then Return Double.PositiveInfinity
        If value.Equals("nan", StringComparison.OrdinalIgnoreCase) Then Return Double.NaN
        Dim result As Double
        If Double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, result) Then Return result
        Return Double.NaN
    End Function

    Friend Shared Function 规范化FFMetrics帧值(metric As 指标类型, value As Double) As Double
        Dim minimum = 0.0
        Dim maximum = If(metric = 指标类型.SSIM, 1.0, 100.0)
        If Double.IsPositiveInfinity(value) Then Return maximum
        If Double.IsNegativeInfinity(value) Then Return minimum
        Return Math.Max(minimum, Math.Min(maximum, value))
    End Function

#End Region

#Region "FFmpeg 进程与失败重试"

    Private Shared ReadOnly 帧位置 As New Regex("(?:showinfo|metadata)@check(?<id>\d+).*?\b(?:n|frame):\s*(?<n>\d+)\s+pts:\s*(?<pts>-?\d+|NOPTS)", RegexOptions.Compiled Or RegexOptions.CultureInvariant)

    Private Shared Sub 记录位置(line As String, inputs As List(Of 输入路))
        Dim m = 帧位置.Match(line)
        If Not m.Success Then Return
        Dim index As Integer
        If Not Integer.TryParse(m.Groups("id").Value, index) OrElse index >= inputs.Count Then Return
        Dim route = inputs(index)
        Dim n = Integer.Parse(m.Groups("n").Value, CultureInfo.InvariantCulture)
        Dim stamp As Long
        If Not Long.TryParse(m.Groups("pts").Value, NumberStyles.Integer, CultureInfo.InvariantCulture, stamp) Then
            route.顺序异常 = True
            Return
        End If
        Dim src = route.源
        If route.图内核对 Then
            Dim count = route.末帧 - route.首帧 + 1
            If n <> count - 1 OrElse route.已读 <> 0 OrElse
                Math.Abs(stamp - src.开头 - src.相对时间(route.末帧)) > 2 Then route.顺序异常 = True
            route.已读 = count
            Return
        End If
        If n <> route.已读 OrElse route.首帧 + n > route.末帧 OrElse
            Math.Abs(stamp - src.开头 - src.相对时间(route.首帧 + n)) > 2 Then route.顺序异常 = True
        route.已读 += 1
    End Sub

    Friend Shared Sub 终止工作进程(p As Process)
        Try
            If Not p.HasExited Then p.Kill(True)
        Catch ex As InvalidOperationException
            ' 退出与取消可能同时发生。
        Catch ex As ComponentModel.Win32Exception
            Try
                If Not p.HasExited Then p.Kill()
            Catch ex2 As InvalidOperationException
            End Try
        End Try
    End Sub

    Private Shared Async Function 读取进程消息Async(reader As StreamReader, inputs As List(Of 输入路)) As Task(Of String)
        Dim messages As New Queue(Of String)
        While True
            Dim line = Await reader.ReadLineAsync().ConfigureAwait(False)
            If line Is Nothing Then Exit While
            If line.Contains("metadata@check", StringComparison.Ordinal) OrElse line.Contains("showinfo@check", StringComparison.Ordinal) Then
                If line.Contains("pts:", StringComparison.Ordinal) Then 记录位置(line, inputs)
            ElseIf Not String.IsNullOrWhiteSpace(line) Then
                If messages.Count >= 48 Then messages.Dequeue()
                messages.Enqueue(line)
            End If
        End While
        Return String.Join(vbLf, messages)
    End Function

    ' 输出流顺序与 -map 一致。临时进度只用于显示，日志校验通过后才提交成绩。
    Private Async Function 读取分支进度Async(reader As StreamReader, branches As List(Of 计分分支)) As Task
        Dim lastReport(branches.Count - 1) As Long
        While True
            Dim line = Await reader.ReadLineAsync().ConfigureAwait(False)
            If line Is Nothing Then Return
            Dim separator = line.IndexOf(":"c)
            Dim index, n As Integer
            If separator < 1 OrElse Not Integer.TryParse(line.AsSpan(0, separator), index) OrElse
                index < 0 OrElse index >= branches.Count OrElse Not Integer.TryParse(line.AsSpan(separator + 1), n) OrElse n < 0 Then Continue While
            Dim now = Environment.TickCount64
            If now - lastReport(index) < 200 Then Continue While
            Dim branch = branches(index), job = branch.项
            Dim count As Integer
            If branch.连续 Then
                count = Math.Max(0, (n - branch.前置 + job.结果.帧间隔) \ job.结果.帧间隔)
                If job.文件.同步 Then count = Math.Min(count, (job.文件.帧数 - 1) \ job.结果.帧间隔 + 1)
            Else
                ' 只计目标帧，排除时域邻帧及 SubSample 的预滚帧。
                If n >= branch.输入帧.Length Then Continue While
                Dim position = Array.BinarySearch(branch.目标, branch.输入帧(n))
                count = If(position < 0, Not position, position + 1)
            End If
            job.进度帧数 = job.结果.已处理帧数 + count
            lastReport(index) = now
            进度.Report(job)
        End While
    End Function

    ' 窗口只保留日志尾部。运行中用系统余量约束突发占用，并用已观测峰值修正后续批次。
    Private Async Function 运行共享进程Async(executable As String, args As List(Of String), folder As String,
                                         inputs As List(Of 输入路), branches As List(Of 计分分支), token As CancellationToken) As Task(Of 进程运行结果)
        Dim start As New ProcessStartInfo(executable) With {
            .UseShellExecute = False, .RedirectStandardOutput = True, .RedirectStandardError = True, .StandardErrorEncoding = Encoding.UTF8,
            .WorkingDirectory = folder, .CreateNoWindow = True}
        For Each arg In args
            start.ArgumentList.Add(arg)
        Next
        Dim cuda = args.Contains("-init_hw_device")
        Dim video = If(cuda OrElse args.Contains("auto"), 可用显存(cuda), Nothing)
        Dim peak As Long = 0, deviceDelta As Long = 0
        Dim warningCount = 0
        Dim message As String = ""
        Using p As New Process With {.StartInfo = start}
            token.ThrowIfCancellationRequested()
            p.Start()
            Using cancel = token.Register(Sub() 终止工作进程(p))
                Try
                    Dim stderr = 读取进程消息Async(p.StandardError, inputs)
                    Dim stdout = 读取分支进度Async(p.StandardOutput, branches)
                    Dim exited = p.WaitForExitAsync()
                    While Not exited.IsCompleted
                        If Await Task.WhenAny(exited, Task.Delay(400)).ConfigureAwait(False) Is exited Then Exit While
                        If stdout.IsFaulted Then Await stdout.ConfigureAwait(False)
                        If stderr.IsFaulted Then Exit While
                        Try
                            p.Refresh()
                            peak = Math.Max(peak, p.PeakWorkingSet64)
                        Catch ex As InvalidOperationException When p.HasExited
                            Exit While
                        End Try
                        Dim ram = 可用内存()
                        Dim warning = ram < 512 * MiB
                        If ram < 256 * MiB Then message = "内存余量不足"
                        If video.HasValue Then
                            Dim free = 可用显存(cuda)
                            If free.HasValue Then
                                deviceDelta = Math.Max(deviceDelta, video.Value - free.Value)
                                warning = warning OrElse free.Value < 256 * MiB
                                If free.Value < 128 * MiB Then message = "显存余量不足"
                            End If
                        End If
                        warningCount = If(warning, warningCount + 1, 0)
                        If warningCount = 2 Then 调度.降档(Math.Max(1, inputs.Count - 1))
                        If message <> "" Then
                            终止工作进程(p)
                            Exit While
                        End If
                    End While
                    Dim output = Await stderr.ConfigureAwait(False)
                    Await stdout.ConfigureAwait(False)
                    Await exited.ConfigureAwait(False)
                    token.ThrowIfCancellationRequested()
                    Dim count = Math.Max(1, inputs.Count - 1)
                    调度.每候选内存 = Math.Max(调度.每候选内存, peak * 5 \ (4 * count))
                    调度.每候选显存 = Math.Max(调度.每候选显存, deviceDelta * 5 \ (4 * count))
                    If message <> "" Then Return New 进程运行结果 With {.ExitCode = -1, .Output = message}
                    Return New 进程运行结果 With {.ExitCode = p.ExitCode, .Output = output}
                Finally
                    If Not p.HasExited Then
                        终止工作进程(p)
                        p.WaitForExit()
                    End If
                End Try
            End Using
        End Using
    End Function

    Private Shared Function 对齐异常(inputs As List(Of 输入路), job As 评分项) As Boolean
        If Not job.抽样 Then Return False
        Return inputs.Any(Function(r) (r.源 Is job.文件.参考 OrElse r.源 Is job.文件.对比) AndAlso
                                   (r.顺序异常 OrElse r.已读 <> r.末帧 - r.首帧 + 1))
    End Function

    Private Async Function 尝试窗口Async(branches As List(Of 计分分支), budget As Integer, limits As 启动预算,
                                      token As CancellationToken) As Task(Of String)
        Dim folder = Directory.CreateTempSubdirectory("ffui-metrics-")
        Try
            Dim inputs As New List(Of 输入路)
            Dim args = 构建共享命令(branches, inputs, folder.FullName, limits, budget)
            Dim linked = args.Contains("-filter_complex")
            追加评测记录($"共享解码：{inputs.Count} 路输入，{branches.Count} 个分支（{String.Join("、", branches.Select(Function(b) b.项.类型))}），独立计算图={linked}，硬解优先={limits.硬解}，线程预算={budget}，滤镜缓冲上限={limits.缓冲}")
            Dim run = Await 运行共享进程Async(FFmpeg路径, args, folder.FullName, inputs, branches, token).ConfigureAwait(False)
            If run.ExitCode <> 0 Then
                If Regex.IsMatch(run.Output, "Unrecognized option|Option not found", RegexOptions.IgnoreCase) Then
                    If 支持分支进度 AndAlso run.Output.Contains("stats_mux_pre", StringComparison.Ordinal) Then
                        支持分支进度 = False
                        Return "重建滤镜参数"
                    End If
                    If 支持限制滤镜帧数 AndAlso run.Output.Contains("filter_buffered_frames", StringComparison.Ordinal) Then
                        支持限制滤镜帧数 = False
                        Return "重建滤镜参数"
                    End If
                    If Not 使用旧版脚本参数 AndAlso run.Output.Contains("/filter_complex", StringComparison.Ordinal) Then
                        使用旧版脚本参数 = True
                        Return "重建滤镜参数"
                    End If
                End If
                If 支持图内核对 AndAlso inputs.Any(Function(r) r.图内核对) AndAlso
                    Regex.IsMatch(run.Output, "timeline.*not supported.*metadata|no such filter: '?metadata|option.*enable.*not found|error applying option.*enable.*metadata", RegexOptions.IgnoreCase) Then
                    支持图内核对 = False
                    追加评测记录("当前 FFmpeg 不支持图内核对，改用逐帧 PTS 日志校验。")
                    Return "重建滤镜参数"
                End If
                If linked AndAlso Regex.IsMatch(run.Output, "matches no streams|Invalid stream specifier|unconnected output|cannot find a matching stream|Invalid input file index|Invalid file index|unconnected input", RegexOptions.IgnoreCase) Then
                    支持图间分流 = False
                    追加评测记录("当前 FFmpeg 不支持图间分流，改用单图共享解码。")
                    Return "重建滤镜参数"
                End If
                追加评测记录(run.Output)
                Return If(String.IsNullOrWhiteSpace(run.Output), $"FFmpeg 退出码 {run.ExitCode}", run.Output)
            End If
            For Each branch In branches
                token.ThrowIfCancellationRequested()
                Dim job = branch.项
                Try
                    If 对齐异常(inputs, job) Then Throw New InvalidDataException("抽样帧无法可靠对齐，请检查时间戳，或将 2SE 上限设为 0")
                    ' libvmaf 计分失败时 FFmpeg 仍可能返回 0，不能把缺失的日志误报为输入文件不存在。
                    If Not File.Exists(Path.Combine(folder.FullName, branch.日志)) Then
                        追加评测记录(run.Output)
                        Dim hint = If(job.类型 = 指标类型.VMAF, "，请检查模型是否适用于当前分辨率，或尝试其他模型", "")
                        Throw New InvalidDataException($"FFmpeg 未生成 {job.类型} 逐帧成绩{hint}。详见评测记录。")
                    End If
                    Dim rows = 读取分支(branch, folder.FullName, token)
                    SyncLock job.结果.数据锁
                        job.原始值.AddRange(rows)
                        job.结果.预览帧 = job.原始值
                        job.结果.已处理帧数 = job.原始值.Count
                    End SyncLock
                Catch ex As Exception When Not TypeOf ex Is OperationCanceledException
                    job.结果.错误信息 = If(job.抽样 AndAlso ex.Message.Contains("帧号", StringComparison.Ordinal),
                                      "抽样帧无法可靠对齐，" & ex.Message, ex.Message)
                    追加评测记录($"{job.类型}：{job.结果.错误信息}")
                End Try
            Next
            Return ""
        Catch ex As Exception When Not TypeOf ex Is OperationCanceledException
            Return ex.Message
        Finally
            For Each branch In branches
                branch.项.进度帧数 = branch.项.结果.已处理帧数
            Next
            Try
                folder.Delete(True)
            Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is UnauthorizedAccessException
                追加评测记录($"临时文件清理失败：{ex.Message}")
            End Try
        End Try
    End Function

    Private Async Function 执行窗口Async(branches As List(Of 计分分支), cpu As Integer, token As CancellationToken,
                                      Optional 批准 As 启动预算? = Nothing, Optional soft As Boolean = False) As Task
        If branches.Count = 0 Then Return
        token.ThrowIfCancellationRequested()
        Dim limits = If(批准.HasValue, 批准.Value, 预算(branches.Select(Function(b) b.项).ToList(), cpu, soft))
        Dim files = branches.Select(Function(b) b.项.文件).Distinct().ToList()
        Dim problem = 预算不足
        If limits.数量 >= files.Count Then
            Dim start = Stopwatch.GetTimestamp()
            problem = Await 尝试窗口Async(branches, cpu, limits, token).ConfigureAwait(False)
            token.ThrowIfCancellationRequested()
            If problem = "" Then
                If branches.All(Function(b) b.项.待处理) Then
                    Dim frames = branches.Sum(Function(b) If(b.连续, CLng(b.项.结果.已处理帧数), b.目标.LongLength))
                    调度.完成(files.Count, frames, Stopwatch.GetElapsedTime(start).TotalSeconds)
                End If
                Return
            End If
            If problem = "重建滤镜参数" Then
                Await 执行窗口Async(branches, cpu, token, soft:=soft).ConfigureAwait(False)
                Return
            End If
            Dim pressure = Regex.IsMatch(problem, "out of memory|cannot allocate memory|CUDA_ERROR_OUT_OF_MEMORY|insufficient memory|buffered frames|buffered.*limit|[内显]存余量不足", RegexOptions.IgnoreCase)
            If pressure Then 调度.降档(files.Count)
        End If
        ' 进程失败时尚未提交日志。先隔离文件，每次重新核算余量；失败的单文件再降为软解或拆指标。
        If files.Count > 1 Then
            Dim count = If(limits.数量 < files.Count, Math.Max(1, limits.数量), 1)
            For Each part In files.Chunk(count)
                Dim subset = branches.Where(Function(b) part.Contains(b.项.文件)).ToList()
                Await 执行窗口Async(subset, cpu, token, soft:=soft).ConfigureAwait(False)
            Next
        ElseIf limits.硬解 AndAlso limits.数量 > 0 Then
            追加评测记录("硬件优先执行失败，改用软件解码，保留原评分模型。")
            Await 执行窗口Async(branches, cpu, token, soft:=True).ConfigureAwait(False)
        ElseIf branches.Count > 1 Then
            For Each branch In branches
                Await 执行窗口Async(New List(Of 计分分支) From {branch}, cpu, token, soft:=soft).ConfigureAwait(False)
            Next
        Else
            branches(0).项.结果.错误信息 = 提取错误信息(problem)
            追加评测记录($"{branches(0).项.类型}：{problem}")
        End If
    End Function

    Private Shared Function 提取错误信息(output As String) As String
        If String.IsNullOrWhiteSpace(output) Then Return "FFmpeg 执行失败"
        Dim lines = output.Split({vbCrLf, vbLf}, StringSplitOptions.RemoveEmptyEntries).
            Select(Function(x) x.Trim()).
            Where(Function(x) x <> "").
            ToList()
        If lines.Count = 0 Then Return "FFmpeg 执行失败"
        Return lines(Math.Max(0, lines.Count - 1))
    End Function

#End Region

End Class
