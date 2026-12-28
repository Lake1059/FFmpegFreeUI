Imports System.IO
Imports System.Runtime.InteropServices
Imports System.Text.RegularExpressions
Imports System.Threading

Partial Friend NotInheritable Class 画质评测引擎
    ' 分组取决于本次待评文件数，不随补样、重试或批次尾部的文件数改变。
    Friend Enum 评测组
        单文件混合
        VMAF
        XPSNR
        PSNR与SSIM
    End Enum

    Private Shared Function 属于组(job As 评分项, kind As 评测组) As Boolean
        Select Case kind
            Case 评测组.VMAF
                Return job.类型 = 指标类型.VMAF
            Case 评测组.XPSNR
                Return job.类型 = 指标类型.XPSNR
            Case 评测组.PSNR与SSIM
                Return job.类型 = 指标类型.PSNR OrElse job.类型 = 指标类型.SSIM
            Case Else
                Return True
        End Select
    End Function

    ' 能力降级只跟 FFmpeg 版本有关。峰值、吞吐量和资源压力按组独立学习。
    Private 支持限制滤镜帧数 As Boolean = True
    Private 使用旧版脚本参数 As Boolean
    Private 支持分支进度 As Boolean = True
    Private 支持图间分流 As Boolean = True
    Private 支持图内核对 As Boolean = True
    Private 调度 As 并发反馈

    Friend NotInheritable Class 并发反馈
        Public 每候选内存, 每候选显存 As Long
        Public 上限 As Integer = 2
        Public 窗口上限 As Integer = 4096
        Private 恢复次数 As Integer
        Private 低速次数 As Integer
        Private 基准速度 As Double
        Private 基准并发 As Integer

        Public Sub 降档(count As Integer)
            上限 = Math.Max(1, count \ 2)
            窗口上限 = 512
            恢复次数 = 0
            低速次数 = 0
            基准速度 = 0
        End Sub

        Public Sub 完成(count As Integer, frames As Long, elapsed As Double)
            If elapsed <= 0 OrElse frames <= 0 Then Return
            Dim speed = frames / elapsed
            If 基准速度 > 0 AndAlso count >= 基准并发 AndAlso speed < 基准速度 * 0.9 Then
                低速次数 += 1
                If 低速次数 >= 2 Then
                    上限 = Math.Max(1, count - 1)
                    基准速度 = 0
                    低速次数 = 0
                    恢复次数 = 0
                End If
                Return
            End If
            低速次数 = 0
            基准速度 = speed
            基准并发 = count
            恢复次数 += 1
            If 窗口上限 < 4096 Then
                If 恢复次数 < 2 Then Return
                窗口上限 = If(窗口上限 = 512, 2048, 4096)
                恢复次数 = 0
            ElseIf count >= 上限 Then
                上限 = Math.Min(4, 上限 + 1)
            End If
        End Sub
    End Class

    <StructLayout(LayoutKind.Sequential)>
    Private Structure 内存状态
        Public Size, Load As UInteger
        Public Total, Available, CommitLimit, CommitFree, VirtualTotal, VirtualFree, Extended As ULong
    End Structure

    <DllImport("kernel32.dll", SetLastError:=True)>
    Private Shared Function GlobalMemoryStatusEx(ByRef status As 内存状态) As Boolean
    End Function

    Private Const MiB As Long = 1024L * 1024
    Private Const 预算不足 As String = "可用内存或显存不足，无法安全启动评测"

    ' 预算以一整个滤镜图为单位发放。新批次在上个进程和输出管道全部退出后才准入。
    Private Shared Function 并发上限(ram As Long, video As Long?, hostCost As Long, deviceCost As Long, cpu As Integer) As Integer
        Dim n = Math.Min(4, Math.Max(1, cpu \ 3))
        n = CInt(Math.Min(n, Math.Max(0L, ram - Math.Max(384 * MiB, ram \ 4)) \ Math.Max(hostCost, 1L)))
        If deviceCost > 0 Then
            If Not video.HasValue Then Return Math.Min(1, n)
            n = CInt(Math.Min(n, Math.Max(0L, video.Value - Math.Max(256 * MiB, video.Value \ 4)) \ deviceCost))
        End If
        Return n
    End Function

    Private 硬解设备不明确 As Boolean

    Private Function 可用显存(cuda As Boolean) As Long?
        If Not cuda AndAlso 硬解设备不明确 Then Return Nothing
        Try
            Dim cards = LakeUI.GpuMonitor.Sample().Where(Function(g) g.DedicatedVideoMemoryBytes > 0 AndAlso
                         (Not cuda OrElse g.Name.Contains("NVIDIA", StringComparison.OrdinalIgnoreCase))).ToList()
            If cards.Count <> 1 Then
                ' 同一次评测内不再为无法确定设备的自动硬解重复查询。CUDA 模型仍单独检查。
                If Not cuda Then 硬解设备不明确 = True
                Return Nothing
            End If
            Dim gpu = cards(0)
            Return Math.Max(0L, CLng(gpu.DedicatedVideoMemoryBytes) - CLng(gpu.DedicatedMemoryUsedBytes))
        Catch
            Return Nothing
        End Try
    End Function

    Private Shared Function 可用内存() As Long
        Dim m As New 内存状态 With {.Size = CUInt(Marshal.SizeOf(Of 内存状态)())}
        If GlobalMemoryStatusEx(m) Then Return CLng(Math.Min(m.Available, m.CommitFree))
        Return CLng(My.Computer.Info.AvailablePhysicalMemory)
    End Function

    Private Structure 启动预算
        Public 数量, 窗口, 缓冲 As Integer
        Public 硬解, 可分流 As Boolean
    End Structure

    Private Shared Function 高位深(p As 候选任务) As Boolean
        Return Regex.IsMatch(p.对比信息.像素格式 & " " & p.参考信息.像素格式, "10|12|14|16|48|64|444|rgb|bgr")
    End Function

    Private Shared Function 画面大小(p As 候选任务) As Long
        Dim src = CLng(p.参考信息.宽度) * p.参考信息.高度, dst = CLng(p.对比信息.宽度) * p.对比信息.高度
        Dim pixels = Math.Max(src, dst)
        ' 尺寸未知时按至少一帧 4K 高位深画面预留，不能把未知帧当成一个字节。
        If src <= 0 OrElse dst <= 0 Then Return Math.Max(3840L * 2160, pixels) * 6L
        Return ((pixels + 255L) \ 256L) * 256L * If(高位深(p), 6L, 3L)
    End Function

    Private Function 预算(jobs As List(Of 评分项), cpu As Integer, Optional soft As Boolean = False) As 启动预算
        Dim groups = jobs.GroupBy(Function(j) j.文件).ToList()
        Dim pairs = groups.Select(Function(g) g.Key).ToList()
        Dim n = groups.Max(Function(g) g.Count())
        Dim hasVmaf = jobs.Any(Function(j) j.类型 = 指标类型.VMAF)
        Dim cuda = hasVmaf AndAlso 使用Cuda模型
        Dim frame = pairs.Max(Function(p) 画面大小(p))
        Dim hostCost = 96 * MiB + frame * (24 + 4 * n + If(hasVmaf, 10, 0)) + pairs.Max(Function(p) CLng(p.帧数)) * (48L * n + 96L)
        Dim deviceCost = 96 * MiB + frame * 32
        Dim cudaCost = If(cuda, 256 * MiB + frame * 20, 0L)
        hostCost = Math.Max(hostCost, 调度.每候选内存)
        Dim ram = 可用内存()
        Dim video = If((soft OrElse pairs(0).参考.图片) AndAlso Not cuda, Nothing, 可用显存(cuda))
        Dim capacity = 并发上限(ram, video, hostCost, Math.Max(调度.每候选显存, deviceCost + cudaCost), cpu)
        Dim hardware = Not soft AndAlso Not pairs(0).参考.图片 AndAlso capacity > 0 AndAlso video.HasValue AndAlso (Not cuda OrElse 可用显存(False).HasValue)
        If Not hardware Then
            capacity = 并发上限(ram, video, hostCost, If(cuda, Math.Max(cudaCost, 调度.每候选显存), 0L), cpu)
        End If
        Dim frames = If(ram > 4 * hostCost, 4096, If(ram > 2 * hostCost, 2048, 512))
        capacity = Math.Min(capacity, If(支持限制滤镜帧数, 调度.上限, 1))
        Dim count = Math.Min(capacity, pairs.Count)
        ' 滤镜排队帧只可用余量的一部分。解码器、评分器及其设备缓冲还受上面的整图预算约束。
        Dim free = Math.Max(0L, ram - Math.Max(384 * MiB, ram \ 4))
        If (cuda OrElse hardware) AndAlso video.HasValue Then
            free = Math.Min(free, Math.Max(0L, video.Value - Math.Max(256 * MiB, video.Value \ 4)))
        End If
        Dim desired = Math.Max(64, 16 * (count + 1) + 8 * jobs.Count)
        Dim buffer = CInt(Math.Min(desired, Math.Max(8L, free \ (2 * frame))))
        Dim queues = frame * 16 * jobs.Count
        Dim parallel = Not cuda AndAlso free > hostCost * count + queues AndAlso
            调度.窗口上限 = 4096 AndAlso Not pairs(0).参考.图片
        Return New 启动预算 With {.数量 = capacity, .硬解 = hardware, .缓冲 = buffer, .可分流 = parallel,
            .窗口 = If(支持限制滤镜帧数, Math.Min(frames, 调度.窗口上限), 512)}
    End Function

    Friend Async Function 调度Async(pairs As List(Of 候选任务), token As CancellationToken) As Task
        Dim pending = pairs.Where(Function(p) p.项目.Any(Function(j) j.待处理)).ToList()
        Dim cpu = Math.Max(1, Environment.ProcessorCount - 1)
        Dim order = If(pending.Count = 1, {评测组.单文件混合}, {评测组.VMAF, 评测组.XPSNR, 评测组.PSNR与SSIM})
        For Each kind In order
            token.ThrowIfCancellationRequested()
            Dim tasks = pending.Select(Function(p) p.项目.Where(Function(j) j.待处理 AndAlso 属于组(j, kind)).ToList()).
                Where(Function(list) list.Count > 0).ToList()
            If tasks.Count = 0 Then Continue For
            追加评测记录($"评测组 {kind} 开始，{tasks.Count} 个文件")
            ' 帧表、区间和原片必须相同。宽高或分支负载差异大的任务另行安排。
            For Each bucket In tasks.GroupBy(Function(list)
                                                Dim p = list(0).文件
                                                Dim sampled = list.Any(Function(j) j.抽样)
                                                Dim load = Math.ILogB(CDbl(Math.Max(1L, 画面大小(p) * list.Count)))
                                                Return (p.参考, p.起点, p.终点, p.同步, p.帧数, If(sampled, p.分层, Nothing), load)
                                            End Function)
                调度 = New 并发反馈()
                Dim queue = bucket.ToList()
                While queue.Count > 0
                    token.ThrowIfCancellationRequested()
                    Dim count = Math.Min(queue.Count, 调度.上限)
                    Dim active = queue.Take(count).SelectMany(Function(x) x).ToList()
                    Dim limits = 预算(active, cpu)
                    If limits.数量 < count Then
                        count = Math.Max(1, limits.数量)
                        active = queue.Take(count).SelectMany(Function(x) x).ToList()
                        limits = 预算(active, cpu)
                    End If
                    Await 执行批次Async(active, cpu, limits, token).ConfigureAwait(False)
                    queue.RemoveRange(0, count)
                End While
            Next
            token.ThrowIfCancellationRequested()
            追加评测记录($"评测组 {kind} 完成")
        Next
    End Function

    Private Async Function 执行批次Async(active As List(Of 评分项), cpu As Integer, limits As 启动预算, token As CancellationToken) As Task
        Dim round = 0
        While active.Count > 0
            token.ThrowIfCancellationRequested()
            If round > 0 Then limits = 预算(active, cpu)
            If limits.数量 = 0 Then
                ' 不在已知预算不足时先为整轮分配目标数组。拆分后重新检查每个待评项，保留上轮已计分的帧。
                If active.Count = 1 Then
                    Dim job = active(0)
                    job.结果.错误信息 = 预算不足
                    追加评测记录($"{job.类型}：{预算不足}")
                    进度.Report(job)
                Else
                    For Each job In active
                        token.ThrowIfCancellationRequested()
                        Dim singleJob As New List(Of 评分项) From {job}
                        Await 执行批次Async(singleJob, cpu, 预算(singleJob, cpu), token).ConfigureAwait(False)
                    Next
                End If
                Return
            End If
            If active.Any(Function(j) j.抽样) Then
                round += 1
                Dim targets As New Dictionary(Of (步长 As Integer, 起始深度 As Integer, 结束深度 As Integer), Integer())
                For Each job In active
                    job.取目标(targets)
                Next
                追加评测记录($"第 {round} 轮：{String.Join("，", active.Select(Function(j) $"{Path.GetFileName(j.文件.对比.路径)} / {j.类型} +{j.本轮目标.Length}"))}")
                Await 执行一轮Async(active, cpu, limits, token).ConfigureAwait(False)
            Else
                ' 即使别的组需要抽样，本组全量也只连续解码一次。
                Dim branches = active.Select(Function(job) 创建分支(job, Nothing)).ToList()
                Await 执行窗口Async(branches, cpu, token, limits).ConfigureAwait(False)
            End If
            ' 同一进程的全部分支退出、日志校验完毕后，才发布各项成绩和决定下一轮。
            For Each job In active
                token.ThrowIfCancellationRequested()
                If job.待处理 Then
                    Try
                        job.轮末统计()
                    Catch ex As Exception
                        job.结果.错误信息 = ex.Message
                    End Try
                End If
                进度.Report(job)
            Next
            active.RemoveAll(Function(j) Not j.待处理)
        End While
    End Function

    Private Async Function 执行一轮Async(jobs As List(Of 评分项), cpu As Integer, limits As 启动预算, token As CancellationToken) As Task
        Dim active = jobs.ToList()
        Dim offset = 0, size = limits.窗口
        Dim cuts = 划分窗口(active, offset, size, token)
        Dim index = 0
        While index < cuts.Count AndAlso active.Count > 0
            token.ThrowIfCancellationRequested()
            If offset > 0 Then
                Dim changed = active.RemoveAll(Function(j) Not j.待处理 OrElse j.本轮目标.Last() < offset) > 0
                If active.Count = 0 Then Exit While
                limits = 预算(active, cpu)
                ' 尚未推进任何目标。预算变化时只重排未处理的后缀，避免跨过降档后的第一窗。
                If changed OrElse limits.窗口 <> size Then
                    size = limits.窗口
                    cuts = 划分窗口(active, offset, size, token)
                    index = 0
                    If cuts.Count = 0 Then Exit While
                End If
            End If
            Dim finish = cuts(index)
            Dim branches As New List(Of 计分分支)
            Dim slices As New Dictionary(Of Integer(), Integer())
            For Each job In active
                Dim source = job.本轮目标
                Dim ids As Integer() = Nothing
                If Not slices.TryGetValue(source, ids) Then
                    Dim first = 目标下界(source, offset), count = 目标下界(source, finish) - first
                    If count = 0 Then Continue For
                    If count = source.Length Then
                        ids = source
                    Else
                        ReDim ids(count - 1)
                        Array.Copy(source, first, ids, 0, count)
                    End If
                    slices.Add(source, ids)
                End If
                branches.Add(创建分支(job, ids))
            Next
            Await 执行窗口Async(branches, cpu, token, limits).ConfigureAwait(False)
            For Each b In branches
                token.ThrowIfCancellationRequested()
                进度.Report(b.项)
            Next
            offset = finish
            index += 1
        End While
    End Function

    Private Shared Function 目标下界(ids As Integer(), frame As Integer) As Integer
        Dim index = Array.BinarySearch(ids, frame)
        Return If(index < 0, Not index, index)
    End Function

    ' 先按原有帧数上限分窗。有序目标按需合并，同一份目标只遍历一次。
    Friend Shared Function 划分窗口(jobs As List(Of 评分项), offset As Integer, size As Integer, token As CancellationToken) As List(Of Integer)
        Dim pair = jobs(0).文件
        Dim cuts As New List(Of Integer)
        Dim gap = Math.Max(8, CInt(pair.参考.帧率))
        If jobs.Any(Function(j) Not j.抽样 AndAlso j.结果.帧间隔 = 1) Then
            For i = offset To pair.帧数 - 1 Step size
                cuts.Add(CInt(Math.Min(pair.帧数, CLng(i) + size)))
            Next
        Else
            Dim lists = jobs.Select(Function(j) j.本轮目标).Distinct().ToArray()
            Dim cursor = lists.Select(Function(ids) 目标下界(ids, offset)).ToArray()
            Dim begin = -1, last = -1
            Dim sparse = jobs.All(Function(j) j.抽样)
            Do
                Dim frame = Integer.MaxValue
                For i = 0 To lists.Length - 1
                    If cursor(i) < lists(i).Length Then frame = Math.Min(frame, lists(i)(cursor(i)))
                Next
                If frame = Integer.MaxValue Then Exit Do
                If begin < 0 Then
                    begin = frame
                ElseIf frame - begin >= size OrElse
                    (sparse AndAlso frame - last > gap AndAlso 可跳过空隙(jobs, last, frame, gap)) Then
                    token.ThrowIfCancellationRequested()
                    cuts.Add(last + 1)
                    begin = frame
                End If
                last = frame
                For i = 0 To lists.Length - 1
                    If cursor(i) < lists(i).Length AndAlso lists(i)(cursor(i)) = frame Then cursor(i) += 1
                Next
            Loop
            If last >= 0 Then cuts.Add(last + 1)
        End If

        ' 自后向前利用下一窗剩余空间，调整后两窗仍在预算内，且不把成本转移给第三窗。
        Dim stride = jobs.Max(Function(j) j.结果.帧间隔)
        For i = cuts.Count - 2 To 0 Step -1
            token.ThrowIfCancellationRequested()
            Dim first = If(i = 0, offset, cuts(i - 1)), middle = cuts(i), finish = cuts(i + 1)
            Dim earliest = Math.Max(first + 1, finish - size)
            If middle - earliest < gap Then Continue For
            Dim choices As New HashSet(Of Integer)
            For Each p In jobs.Select(Function(j) j.文件).Distinct()
                加入切点(choices, p.参考, p.参考首帧, earliest, middle, gap, stride)
                加入切点(choices, p.对比, p.对比首帧, earliest, middle, gap, stride)
            Next
            If choices.Count = 0 Then Continue For
            Dim cost = 窗口解码量(jobs, first, middle) + 窗口解码量(jobs, middle, finish)
            For Each cut In choices
                Dim left = 窗口解码量(jobs, first, cut)
                If left = 0 Then Continue For
                Dim nextCost = left + 窗口解码量(jobs, cut, finish)
                If nextCost < cost Then
                    cost = nextCost
                    cuts(i) = cut
                End If
            Next
        Next
        Return cuts
    End Function

    Private Shared Function 可跳过空隙(jobs As List(Of 评分项), last As Integer, frame As Integer, gap As Integer) As Boolean
        ' 按最多两帧时域预滚保守判断。各路都能跳过有意义的空隙时才保留原有的进程分割。
        For Each pair In jobs.Select(Function(j) j.文件).Distinct()
            For Each isRef In {True, False}
                Dim axis = If(isRef, pair.参考, pair.对比)
                Dim origin = If(isRef, pair.参考首帧, pair.对比首帧)
                Dim seek = axis.上个关键帧(axis.相对时间(origin + frame - 2) - 1)
                If seek <= axis.相对时间(origin + last + 1) OrElse axis.下界(seek) - origin - last < gap Then Return False
            Next
        Next
        Return True
    End Function

    Private Shared Sub 加入切点(choices As HashSet(Of Integer), axis As 评测时间轴, origin As Integer, earliest As Integer, middle As Integer, gap As Integer, stride As Integer)
        If axis.仅元数据 OrElse origin + middle >= axis.数量 Then Return
        Dim key = axis.下界(axis.上个关键帧(axis.相对时间(origin + middle) - 1)) - origin
        If middle - key < gap Then Return
        ' 构建输入图会从首个所需时间戳严格之前的关键帧起读。再为时域滤镜留 0、1 或 2 帧。
        For context = 0 To 2
            Dim cut = Math.Max(earliest, key + 1 + context)
            If cut < middle Then choices.Add(cut)
        Next
        If stride > 2 AndAlso key + stride + 1 < middle Then choices.Add(Math.Max(earliest, key + stride + 1))
    End Sub

    Private Shared Function 邻帧数(job As 评分项) As (前 As Integer, 后 As Integer)
        Select Case job.类型
            Case 指标类型.VMAF
                Return (1, 1)
            Case 指标类型.XPSNR
                Return (If(job.文件.参考.帧率 >= 32, 2, 1), 0)
            Case Else
                Return (0, 0)
        End Select
    End Function

    Private Shared Function 窗口解码量(jobs As List(Of 评分项), first As Integer, finish As Integer) As Long
        Dim ranges As New Dictionary(Of 评测时间轴, (起 As Integer, 止 As Integer))
        For Each job In jobs
            Dim ids = job.本轮目标
            Dim a = 目标下界(ids, first), b = 目标下界(ids, finish) - 1
            If a > b Then Continue For
            Dim pair = job.文件, context = 邻帧数(job)
            Dim left = -Math.Min(pair.参考首帧, pair.对比首帧)
            Dim begin = Math.Max(ids(a) - context.前, left)
            If job.结果.帧间隔 > 1 AndAlso ids(a) - job.结果.帧间隔 >= left Then begin = ids(a) - job.结果.帧间隔
            Dim last = Math.Min(ids(b) + context.后, Math.Min(pair.参考.数量 - pair.参考首帧, pair.对比.数量 - pair.对比首帧) - 1)
            For Each isRef In {True, False}
                Dim axis = If(isRef, pair.参考, pair.对比)
                Dim origin = If(isRef, pair.参考首帧, pair.对比首帧)
                Dim old As (起 As Integer, 止 As Integer)
                If ranges.TryGetValue(axis, old) Then
                    ranges(axis) = (Math.Min(old.起, origin + begin), Math.Max(old.止, origin + last))
                Else
                    ranges.Add(axis, (origin + begin, origin + last))
                End If
            Next
        Next
        Dim count As Long = 0
        For Each item In ranges
            Dim axis = item.Key
            Dim seek = axis.上个关键帧(axis.相对时间(item.Value.起) - 1)
            count += item.Value.止 - axis.下界(seek) + 1L
        Next
        Return count
    End Function
End Class
