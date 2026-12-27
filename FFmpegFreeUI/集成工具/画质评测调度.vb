Imports System.Text.RegularExpressions
Imports System.Globalization
Imports System.IO
Imports System.Runtime.InteropServices
Imports System.Threading
Imports LakeUI

Partial Public Class Form_v6_集成工具_质量评测
    Private Class 候选任务
        Public 列表项 As UltraDetailListView.ListItem
        Public 参考, 对比 As 评测时间轴
        Public 参考信息, 对比信息 As 视频流信息
        Public 参考首帧, 对比首帧, 帧数 As Integer
        Public 终点 As Long
        Public 同步, 截尾 As Boolean
        Public 分层 As 分层帧表
        Public 项目 As New List(Of 评分项)
    End Class

    Private Class 评分项
        Public 文件 As 候选任务
        Public 类型 As 指标类型
        Public 结果 As New 指标结果数据
        Public 上限 As Double
        Public Pool As String = ""
        Public 深度 As Integer
        Public 本轮目标 As Integer()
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

        Public Sub 取目标()
            If Not 抽样 Then
                本轮目标 = Enumerable.Range(0, 文件.帧数).Where(Function(i) i Mod 结果.帧间隔 = 0).ToArray()
                Return
            End If
            Dim previous = 深度
            深度 = If(previous = 0, 2, 文件.分层.补样深度(previous, 结果.误差, 上限))
            本轮目标 = 文件.分层.新增目标(previous, 深度)
        End Sub

        Public Sub 轮末统计()
            Dim count = If(抽样, 文件.帧数, 原始值.Count)
            Dim width = If(抽样, 文件.分层.层宽, count)
            Dim stats = 汇总成绩(原始值, 类型, count, width, 深度, 文件.截尾, Pool)
            结果.误差 = stats.误差
            结果.总帧数 = 文件.帧数
            结果.抽样 = Not stats.全量
            If Not stats.可以停止(上限) Then Return
            If Double.IsNaN(stats.分数) Then Throw New InvalidDataException("无法汇总计分帧")
            SyncLock 结果.数据锁
                结果.预览帧 = Nothing
            End SyncLock
            原始值.Sort(Function(a, b) a.帧号.CompareTo(b.帧号))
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

    Private Function 准备评分项(pair As 候选任务, metric As 指标类型, oddAllowed As Boolean) As 评分项
        Dim job As New 评分项 With {.文件 = pair, .类型 = metric}
        Dim result = job.结果
        Dim primary = If(metric = 指标类型.XPSNR, pair.参考, pair.对比)
        result.评测帧率 = primary.帧率
        result.原始首帧号 = If(metric = 指标类型.XPSNR, pair.参考首帧, pair.对比首帧)
        result.评测起始秒数 = primary.相对时间(result.原始首帧号) / 1000000.0
        If 抽样项目.Contains(metric) AndAlso Not primary.图片 Then
            job.上限 = Double.Parse(阈值框(metric).Text, CultureInfo.InvariantCulture)
            If job.抽样 AndAlso Not pair.同步 Then result.错误信息 = "无法可靠对齐抽样帧，请检查帧率和时间戳"
        End If
        If metric = 指标类型.VMAF Then
            job.Pool = 获取下拉框文本(MCB_Pooling, "mean")
            result.帧间隔 = 获取Vmaf帧间隔(获取下拉框文本(MCB_SubSample, "1"))
            result.实际模型 = If(本轮Vmaf模型?.IsAuto = False, 本轮Vmaf模型.ModelValue, "")
            result.模型说明 = 本轮Vmaf说明
            If 本轮Vmaf错误 <> "" Then
                result.错误信息 = 本轮Vmaf错误
            ElseIf Not 有视频尺寸(pair.参考信息) OrElse Not 有视频尺寸(pair.对比信息) Then
                result.错误信息 = "无法读取原视频或对比视频的尺寸，不能进行 VMAF 对齐"
            ElseIf Not oddAllowed AndAlso (有奇数边(pair.参考信息) OrElse 有奇数边(pair.对比信息)) Then
                result.错误信息 = Vmaf奇数边错误
            ElseIf 本轮Vmaf模型.IsHdr AndAlso (是已探测非Hdr源(pair.参考信息) OrElse 是已探测非Hdr源(pair.对比信息)) Then
                result.错误信息 = Vmaf非Hdr源错误
            End If
        End If
        Return job
    End Function

    Private Shared Function 可按帧配对(pair As 候选任务) As Boolean
        Dim a = pair.参考, b = pair.对比
        If a.图片 AndAlso b.图片 Then Return True
        If Not a.可抽样 OrElse Not b.可抽样 OrElse b.下界(pair.终点) - pair.对比首帧 <> pair.帧数 Then Return False
        Dim tolerance = Math.Min(1500, 250000 / Math.Max(a.帧率, b.帧率))
        For i = 0 To pair.帧数 - 1
            If Math.Abs(a.相对时间(i + pair.参考首帧) - b.相对时间(i + pair.对比首帧)) > tolerance Then Return False
        Next
        Return True
    End Function

    Private Async Function 评测候选Async(reference As String, info As 视频流信息, items As List(Of UltraDetailListView.ListItem),
                                   metrics As List(Of 指标类型), overwrite As Boolean, token As CancellationToken) As Task
        Dim probe = 获取FFprobe文件名()
        Dim src = Await 评测时间轴.探测Async(reference, 解析帧率值(info.帧率), probe, token)
        Dim pairs As New List(Of 候选任务)
        For Each item In items
            token.ThrowIfCancellationRequested()
            Dim data = 获取项数据(item)
            If Not overwrite AndAlso metrics.All(Function(m) 指标已有成绩(data, m)) Then
                data.状态 = "完成"
                Continue For
            End If
            Try
                Dim sameFile = String.Equals(Path.GetFullPath(reference), Path.GetFullPath(data.文件路径), StringComparison.OrdinalIgnoreCase)
                Dim other = If(sameFile, info, Await 获取视频流信息Async(data.文件路径, token))
                Dim dst = If(sameFile, src, Await 评测时间轴.探测Async(data.文件路径, 解析帧率值(other.帧率), probe, token))
                If src.图片 <> dst.图片 Then Throw New InvalidDataException("图片与视频不能共用评测区间")
                pairs.Add(New 候选任务 With {.参考 = src, .对比 = dst, .列表项 = item, .参考信息 = info, .对比信息 = other})
            Catch ex As Exception When Not TypeOf ex Is OperationCanceledException
                标记文件失败(item, metrics, overwrite, ex.Message)
            End Try
        Next
        If pairs.Count = 0 Then Return
        Dim oddAllowed = 有视频尺寸(info) AndAlso pairs.All(Function(p) 有视频尺寸(p.对比信息) AndAlso
            info.宽度 Mod p.对比信息.宽度 = 0 AndAlso info.高度 Mod p.对比信息.高度 = 0)
        Dim first As Long? = Nothing, last As Long? = Nothing
        If MTB_片头时间戳.Text.Trim() <> "" Then first = CLng(Decimal.Ceiling(解析秒数(MTB_片头时间戳.Text) * 1000000D))
        If MTB_片尾时间戳.Text.Trim() <> "" Then last = CLng(Decimal.Ceiling(解析秒数(MTB_片尾时间戳.Text) * 1000000D))
        Dim bounds = 评测时间轴.公共区间(pairs.Select(Function(p) p.对比).Prepend(src).ToArray(), first, last, 去头尾.Checked)
        Dim start = src.下界(bounds.StartUs), count = src.下界(bounds.EndUs) - start
        Dim trim = 去极值.Checked AndAlso Not src.图片 AndAlso src.时长 >= 600000000L
        Dim seed = Random.Shared.Next()
        Dim plan As 分层帧表 = Nothing
        Dim goal = If(抽样项目.Contains(指标类型.VMAF), Double.Parse(阈值框(指标类型.VMAF).Text, CultureInfo.InvariantCulture), 0.1)
        追加评测记录($"有效区间 [{bounds.StartUs / 1000000.0}, {bounds.EndUs / 1000000.0}) 秒，{count} 帧，截尾={trim}，随机种子={seed}")
        For Each pair In pairs
            Dim item = pair.列表项, data = 获取项数据(item)
            pair.参考首帧 = start
            pair.对比首帧 = pair.对比.下界(bounds.StartUs)
            pair.帧数 = count
            pair.终点 = bounds.EndUs
            pair.截尾 = trim
            pair.同步 = 可按帧配对(pair)
            data.状态 = "处理中"
            data.体积或码率 = If(src.图片, 大小文本(New FileInfo(data.文件路径).Length, True), 大小文本(pair.对比.码率(bounds.StartUs, bounds.EndUs), False))
            item.SubItems(码率列).Text = data.体积或码率
            For Each metric In metrics
                If Not overwrite AndAlso 指标已有成绩(data, metric) Then Continue For
                Dim job = 准备评分项(pair, metric, oddAllowed)
                If job.抽样 AndAlso job.待处理 AndAlso plan Is Nothing Then plan = New 分层帧表(count, src.帧率, If(goal > 0, goal, 0.1), seed)
                pair.分层 = plan
                pair.项目.Add(job)
                data.指标结果(metric) = job.结果
                反映进度(job)
            Next
        Next
        调整列宽()
        刷新列表项显示()
        Dim lastRefresh As Long = 0
        Dim progress As New Progress(Of 评分项)(Sub(job)
                                               If IsDisposed OrElse token.IsCancellationRequested OrElse 取消令牌源 Is Nothing OrElse 取消令牌源.Token <> token Then Return
                                               反映进度(job)
                                               If Environment.TickCount64 - lastRefresh < 150 Then Return
                                               lastRefresh = Environment.TickCount64
                                               刷新列表项显示()
                                               请求动态图表刷新()
                                           End Sub)
        Try
            Await Task.Run(Function() 调度Async(pairs, progress, token), token)
        Finally
            For Each job In pairs.SelectMany(Function(pair) pair.项目)
                job.结果.预览帧 = Nothing
            Next
        End Try
        For Each pair In pairs
            Dim data = 获取项数据(pair.列表项)
            For Each job In pair.项目
                反映进度(job)
            Next
            data.状态 = If(pair.项目.All(Function(j) j.结果.成功), "完成", If(pair.项目.Any(Function(j) j.结果.成功), "部分失败", "失败"))
        Next
        刷新全部评分颜色()
    End Function

    Private Sub 标记文件失败(item As UltraDetailListView.ListItem, metrics As List(Of 指标类型), overwrite As Boolean, message As String)
        Dim data = 获取项数据(item)
        data.状态 = "失败"
        data.最近错误 = message
        For Each metric In metrics
            If Not overwrite AndAlso 指标已有成绩(data, metric) Then Continue For
            data.指标结果(metric) = New 指标结果数据 With {.错误信息 = message}
            设置指标文本(item, metric, "失败")
        Next
        追加评测记录($"{data.文件路径}：{message}")
    End Sub

    Private Sub 反映进度(job As 评分项)
        Dim item = job.文件.列表项
        If Not job.待处理 Then
            If Not job.结果.成功 Then 获取项数据(item).最近错误 = job.结果.错误信息
            设置指标文本(item, job.类型, 获取指标文本(job.类型, job.结果, "失败"))
        Else
            设置指标文本(item, job.类型, If(job.结果.已处理帧数 > 0, $"帧 {job.结果.已处理帧数}", "处理中"))
        End If
    End Sub

    <StructLayout(LayoutKind.Sequential)>
    Private Structure 内存状态
        Public Size, Load As UInteger
        Public Total, Available, CommitLimit, CommitFree, VirtualTotal, VirtualFree, Extended As ULong
    End Structure

    <DllImport("kernel32.dll", SetLastError:=True)>
    Private Shared Function GlobalMemoryStatusEx(ByRef status As 内存状态) As Boolean
    End Function

    Private Const MiB As Long = 1024L * 1024

    ' 预算以一整个滤镜图为单位发放。新批次在上个进程和输出管道全部退出后才准入。
    Friend Shared Function 并发上限(ram As Long, video As Long?, hostCost As Long, deviceCost As Long, cpu As Integer) As Integer
        Dim n = Math.Min(4, Math.Max(1, cpu \ 3))
        n = CInt(Math.Min(n, Math.Max(0L, ram - Math.Max(384 * MiB, ram \ 4)) \ Math.Max(hostCost, 1L)))
        If deviceCost > 0 Then
            If Not video.HasValue Then Return Math.Min(1, n)
            n = CInt(Math.Min(n, Math.Max(0L, video.Value - Math.Max(256 * MiB, video.Value \ 4)) \ deviceCost))
        End If
        Return n
    End Function

    Private Shared Function 可用显存(cuda As Boolean) As Long?
        Try
            Dim cards = GpuMonitor.Sample().Where(Function(g) g.DedicatedVideoMemoryBytes > 0 AndAlso
                         (Not cuda OrElse g.Name.Contains("NVIDIA", StringComparison.OrdinalIgnoreCase))).ToList()
            If cards.Count <> 1 Then Return Nothing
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

    ' 评测窗口串行准入，窗口内部多个候选和滤镜由同一进程并行处理。
    Private 已测每候选内存 As Long
    Private 已测每候选显存 As Long
    Private 限制共享候选数 As Integer = 4
    Private 支持限制滤镜帧数 As Boolean = True
    Private 使用旧版脚本参数 As Boolean

    Private Function 预算(pairs As List(Of 候选任务), cpu As Integer) As (Count As Integer, Hardware As Boolean, Frames As Integer)
        Dim pixels = pairs.Max(Function(p) Math.Max(CLng(p.参考信息.宽度) * p.参考信息.高度, CLng(p.对比信息.宽度) * p.对比信息.高度))
        Dim n = pairs.Max(Function(p) p.项目.Where(Function(j) j.待处理).Count())
        Dim hasVmaf = pairs.Any(Function(p) p.项目.Any(Function(j) j.类型 = 指标类型.VMAF AndAlso j.待处理))
        Dim cuda = hasVmaf AndAlso 本轮Vmaf模型 IsNot Nothing AndAlso 本轮Vmaf模型.UseCuda
        Dim high = pairs.Any(Function(p) Regex.IsMatch(p.对比信息.像素格式 & " " & p.参考信息.像素格式, "10|12|14|16|48|64|444|rgb|bgr"))
        ' 高位深 4:4:4 每像素 6 字节，普通格式至少按 3 字节估算含转换缓冲。
        Dim frame = ((pixels + 255L) \ 256L) * 256L * If(high, 6L, 3L)
        Dim hostCost = 96 * MiB + frame * (24 + 4 * n + If(hasVmaf, 10, 0)) + pairs.Max(Function(p) CLng(p.帧数)) * (48L * n + 96L)
        Dim deviceCost = 96 * MiB + frame * 32
        Dim cudaCost = If(cuda, 256 * MiB + pixels * If(high, 6L, 2L) * 20, 0L)
        hostCost = Math.Max(hostCost, 已测每候选内存)
        Dim ram = 可用内存()
        Dim video = If(pairs(0).参考.图片 AndAlso Not cuda, Nothing, 可用显存(cuda))
        Dim capacity = 并发上限(ram, video, hostCost, Math.Max(已测每候选显存, deviceCost + cudaCost), cpu)
        Dim hardware = Not pairs(0).参考.图片 AndAlso capacity > 0 AndAlso video.HasValue AndAlso (Not cuda OrElse 可用显存(False).HasValue)
        ' 无法确定硬解设备时，改由 CPU 共享解码。显存约束始终应用于 CUDA 评分。
        If Not hardware Then
            capacity = 并发上限(ram, video, hostCost, If(cuda, Math.Max(cudaCost, 已测每候选显存), 0L), cpu)
        End If
        Dim frames = If(ram > 4 * hostCost, 4096, If(ram > 2 * hostCost, 2048, 512))
        If Not 支持限制滤镜帧数 Then frames = Math.Min(frames, 512)
        Return (Math.Min(capacity, 限制共享候选数), hardware, frames)
    End Function

    Private Async Function 调度Async(pairs As List(Of 候选任务), progress As IProgress(Of 评分项), token As CancellationToken) As Task
        Dim cpu = Math.Max(1, Environment.ProcessorCount - 1)
        已测每候选内存 = 0
        已测每候选显存 = 0
        限制共享候选数 = 4
        支持限制滤镜帧数 = True
        使用旧版脚本参数 = False
        ' 同步候选才可共用相同的原帧表；普通模式的不等帧率素材按各自的连续时间轴处理。
        Dim pending = pairs.Where(Function(p) p.项目.Any(Function(j) j.待处理)).OrderByDescending(Function(p) p.同步).ToList()
        Dim previousCapacity = 1
        While pending.Count > 0
            token.ThrowIfCancellationRequested()
            Dim group = pending.Take(If(pending(0).同步, Math.Min(4, previousCapacity + 1), 1)).
                TakeWhile(Function(p) p.同步 = pending(0).同步).ToList()
            Dim limits = 预算(group, cpu)
            If limits.Count = 0 AndAlso group.Count > 1 Then
                group = group.Take(1).ToList()
                limits = 预算(group, cpu)
            End If
            If limits.Count = 0 Then
                排除超预算项目(pending(0), progress)
                If Not pending(0).项目.Any(Function(j) j.待处理) Then pending.RemoveAt(0)
                Continue While
            End If
            group = group.Take(limits.Count).ToList()
            previousCapacity = group.Count
            pending.RemoveRange(0, group.Count)
            Dim active = group.SelectMany(Function(p) p.项目).Where(Function(j) j.待处理).ToList()
            Dim round = 0
            While active.Count > 0
                token.ThrowIfCancellationRequested()
                round += 1
                For Each job In active
                    job.取目标()
                Next
                追加评测记录($"第 {round} 轮：{String.Join("，", active.Select(Function(j) $"{Path.GetFileName(j.文件.对比.路径)} / {j.类型} +{j.本轮目标.Length}"))}")
                Await 执行一轮Async(active, cpu, limits.Frames, limits.Hardware, progress, token).ConfigureAwait(False)
                For Each job In active
                    token.ThrowIfCancellationRequested()
                    If job.待处理 Then
                        Try
                            job.轮末统计()
                        Catch ex As Exception
                            job.结果.错误信息 = ex.Message
                        End Try
                    End If
                    progress.Report(job)
                Next
                active.RemoveAll(Function(j) Not j.待处理)
            End While
        End While
    End Function

    Private Shared Sub 排除超预算项目(pair As 候选任务, progress As IProgress(Of 评分项))
        ' 分开开销最大的 VMAF 项，再为剩余的 CPU 指标重新核算预算。
        Dim jobs = pair.项目.Where(Function(j) j.待处理).ToList()
        If jobs.Any(Function(j) j.类型 = 指标类型.VMAF) Then jobs.RemoveAll(Function(j) j.类型 <> 指标类型.VMAF)
        For Each job In jobs
            job.结果.错误信息 = "可用内存或显存不足，无法安全启动评测"
            progress.Report(job)
        Next
    End Sub

    Private Async Function 执行一轮Async(jobs As List(Of 评分项), cpu As Integer, size As Integer, hardware As Boolean,
                                    progress As IProgress(Of 评分项), token As CancellationToken) As Task
        Dim pair = jobs(0).文件
        Dim offset = 0, cursor(jobs.Count - 1) As Integer
        Dim lastSample = Environment.TickCount64
        Dim capacity = Math.Min(限制共享候选数, jobs.Select(Function(j) j.文件).Distinct().Count())
        While offset < pair.帧数
            token.ThrowIfCancellationRequested()
            Dim start = Integer.MaxValue
            For i = 0 To jobs.Count - 1
                Dim j = jobs(i)
                If j.待处理 AndAlso cursor(i) < j.本轮目标.Length Then start = Math.Min(start, j.本轮目标(cursor(i)))
            Next
            If start = Integer.MaxValue Then Exit While
            Dim finish = If(pair.同步, Math.Min(pair.帧数, start + size), pair.帧数)
            ' 只有稀疏补样时才跳过长空洞。若必须从同一关键帧预滚，连续解码更省。
            If jobs.All(Function(j) j.抽样) Then
                Dim last = start
                Dim gap = Math.Max(8, CInt(pair.参考.帧率))
                Dim indices = jobs.SelectMany(Function(j, i) If(j.待处理, j.本轮目标.Skip(cursor(i)).TakeWhile(Function(x) x < finish), Enumerable.Empty(Of Integer)())).OrderBy(Function(x) x)
                For Each index In indices
                    If index - last > gap AndAlso pair.参考.上个关键帧(pair.参考.相对时间(pair.参考首帧 + index - 2)) > pair.参考.相对时间(pair.参考首帧 + last + 1) Then
                        finish = index
                        Exit For
                    End If
                    last = index
                Next
            End If
            Dim branches As New List(Of 计分分支)
            For i = 0 To jobs.Count - 1
                Dim job = jobs(i)
                If Not job.待处理 Then Continue For
                Dim begin = cursor(i)
                While cursor(i) < job.本轮目标.Length AndAlso job.本轮目标(cursor(i)) < finish
                    cursor(i) += 1
                End While
                If cursor(i) = begin Then Continue For
                Dim ids(cursor(i) - begin - 1) As Integer
                Array.Copy(job.本轮目标, begin, ids, 0, ids.Length)
                branches.Add(创建分支(job, ids))
            Next
            ' 同一候选的所有分支作为整体拆批。每次降档对本轮剩余窗口都生效。
            Dim candidates = branches.Select(Function(b) b.项.文件).Distinct().ToList()
            While candidates.Count > 0
                token.ThrowIfCancellationRequested()
                capacity = Math.Min(capacity, 限制共享候选数)
                If Environment.TickCount64 - lastSample >= 1000 OrElse 可用内存() < 512 * MiB Then
                    Dim limits = 预算(candidates, cpu)
                    If limits.Count = 0 AndAlso candidates.Count > 1 Then
                        capacity = 1
                        limits = 预算(candidates.Take(1).ToList(), cpu)
                    End If
                    If limits.Count = 0 Then
                        排除超预算项目(candidates(0), progress)
                        If Not candidates(0).项目.Any(Function(j) j.待处理) Then candidates.RemoveAt(0)
                        Continue While
                    End If
                    lastSample = Environment.TickCount64
                    hardware = hardware AndAlso limits.Hardware
                    size = Math.Min(size, limits.Frames)
                    capacity = Math.Min(capacity, limits.Count)
                End If
                Dim group = candidates.Take(capacity).ToList()
                Dim batch = branches.Where(Function(b) b.项.待处理 AndAlso group.Contains(b.项.文件)).ToList()
                Await 执行窗口Async(batch, cpu, hardware, token).ConfigureAwait(False)
                candidates.RemoveRange(0, group.Count)
            End While
            For Each b In branches
                progress.Report(b.项)
            Next
            offset = finish
        End While
    End Function
End Class
