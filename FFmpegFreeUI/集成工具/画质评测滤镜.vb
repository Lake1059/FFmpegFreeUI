Imports System.Globalization
Imports System.IO
Imports System.Text
Imports System.Xml
Imports System.Threading

Partial Public Class Form_v6_集成工具_质量评测
    ' 每个分支有自己的输入帧表、计分目标和日志；相同路径只在输入表中登记一次。
    Private Class 计分分支
        Public 项 As 评分项
        Public 目标 As Integer()
        Public 输入帧 As Integer()
        Public 日志 As String
        Public 步长 As Integer = 1
        Public 连续 As Boolean
    End Class

    Private Class 输入路
        Public 源 As 评测时间轴
        Public 首帧 As Integer
        Public 末帧 As Integer
        Public 端口 As New List(Of String)
        Public 检查帧 As Boolean
        Public 已读 As Integer
        Public 顺序异常 As Boolean
    End Class

    Private Shared Function 创建分支(job As 评分项, targets As Integer()) As 计分分支
        Dim owner = job.文件
        Dim branch As New 计分分支 With {.项 = job, .目标 = targets}
        If Not owner.同步 Then
            branch.连续 = True
            branch.步长 = job.结果.帧间隔
            Return branch
        End If
        Dim previous = 0, following = 0
        If job.类型 = 指标类型.XPSNR Then previous = If(owner.参考.帧率 >= 32, 2, 1)
        If job.类型 = 指标类型.VMAF Then
            previous = 1
            following = 1
        End If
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

    Private Shared Function 注册输入(inputs As List(Of 输入路), branch As 计分分支, isRef As Boolean, port As String) As 输入路
        Dim pair = branch.项.文件
        Dim source = If(isRef, pair.参考, pair.对比)
        Dim origin = If(isRef, pair.参考首帧, pair.对比首帧)
        Dim first = If(branch.连续, origin, origin + branch.输入帧.First())
        Dim last = If(branch.连续, source.下界(pair.终点) - 1, origin + branch.输入帧.Last())
        Dim route = inputs.FirstOrDefault(Function(q) q.源 Is source)
        If route Is Nothing Then
            route = New 输入路 With {.源 = source, .首帧 = first, .末帧 = last}
            inputs.Add(route)
        End If
        route.首帧 = Math.Min(route.首帧, first)
        route.末帧 = Math.Max(route.末帧, last)
        route.端口.Add(port)
        route.检查帧 = route.检查帧 OrElse branch.项.抽样
        Return route
    End Function

    Private Shared Function 构建输入图(route As 输入路, number As Integer, args As List(Of String), hardware As Boolean, threads As Integer) As String
        Dim source = route.源
        Dim firstUs = source.相对时间(route.首帧), endUs = source.相对时间(route.末帧 + 1)
        args.AddRange({"-threads", threads.ToString(CultureInfo.InvariantCulture), "-hwaccel", If(hardware AndAlso Not source.图片, "auto", "none")})
        If firstUs > 0 AndAlso Not source.图片 Then
            ' 从前一帧所在 GOP 开始解码，按原始 PTS 剔除预滚，不能直接用 seek 后的局部编号当作原帧号。
            Dim seek = source.上个关键帧(Math.Max(0L, firstUs - 1))
            If seek > 0 Then args.AddRange({"-ss", (seek / 1000000.0).ToString("0.######", CultureInfo.InvariantCulture), "-noaccurate_seek"})
        End If
        args.AddRange({"-i", source.路径})
        Dim head = $"[{number}:v:0]settb=AVTB,trim=start_pts={source.开头 + firstUs}:end_pts={source.开头 + endUs}"
        If route.检查帧 Then head &= $",showinfo@check{number}=checksum=0"
        Return head & If(route.端口.Count = 1, "", $",split={route.端口.Count}") & String.Concat(route.端口.Select(Function(p) $"[{p}]"))
    End Function

    Private Shared Function 输入筛选(route As 输入路, branch As 计分分支, origin As Integer) As String
        If branch.连续 Then Return "setpts=PTS-STARTPTS"
        If route.源.图片 Then Return "setpts=PTS-STARTPTS"
        Dim filter = 选择帧(branch.输入帧, route.首帧 - origin, route.末帧 - route.首帧 + 1)
        ' 两路已经按原帧配对，使用同一时间基和局部顺序。保留源帧率供时间特征使用。
        Return filter & "setpts=N/(" & branch.项.文件.参考.帧率.ToString("R", CultureInfo.InvariantCulture) & "*TB)"
    End Function

    Private Function 构建分支图(branch As 计分分支, index As Integer, reference As 输入路, candidate As 输入路, threads As Integer) As String
        Dim job = branch.项, pair = job.文件, metric = job.类型
        Dim refInfo = pair.参考信息, distInfo = pair.对比信息
        Dim cuda = metric = 指标类型.VMAF AndAlso 本轮Vmaf模型.UseCuda
        Dim fmt = If(cuda, 获取VmafCuda像素格式(refInfo, distInfo), 获取指标像素格式(refInfo, distInfo))
        Dim dist = 构建视频预处理滤镜(distInfo, refInfo.宽度, refInfo.高度, fmt)
        Dim orig = 构建像素格式滤镜(fmt)
        If metric = 指标类型.VMAF Then
            Dim filters = 构建Vmaf预处理滤镜(refInfo, distInfo, fmt, cuda)
            dist = filters.Distorted
            orig = filters.Reference
            If 本轮Vmaf模型.IsHdr Then
                dist &= 构建Hdr色彩标记(distInfo)
                orig &= 构建Hdr色彩标记(refInfo)
            End If
            If cuda Then
                dist &= ",hwupload"
                orig &= ",hwupload"
            End If
        End If
        Dim r = $"[r{index}]" & 输入筛选(reference, branch, pair.参考首帧) & orig & $"[ref{index}];"
        Dim d = $"[d{index}]" & 输入筛选(candidate, branch, pair.对比首帧) & dist & $"[dist{index}];"
        Dim inputs = If(metric = 指标类型.XPSNR, $"[ref{index}][dist{index}]", $"[dist{index}][ref{index}]")
        Dim path = 引用过滤器参数(branch.日志)
        Dim op As String
        If metric = 指标类型.VMAF Then
            Dim model = 构建Vmaf模型参数(本轮Vmaf模型.ModelValue)
            Dim opt = If(model = "", "", ":model=" & 转义过滤器值(model))
            op = If(cuda, "libvmaf_cuda", "libvmaf") &
                $"=eof_action=endall:ts_sync_mode=nearest:log_fmt=xml:log_path={path}:n_threads={If(cuda, 0, threads)}:n_subsample={branch.步长}:pool={job.Pool}{opt}"
        ElseIf metric = 指标类型.PSNR Then
            ' stats_file 中的 PSNR 已舍入到两位小数。帧元数据保留更多位用于统计。
            op = $"psnr=eof_action=endall,metadata=mode=print:key=lavfi.psnr.psnr_avg:file={path}"
        Else
            op = $"{metric.ToString().ToLowerInvariant()}=eof_action=endall:stats_file={path}"
        End If
        Return r & d & inputs & op & $"[out{index}]"
    End Function

    Private Function 构建共享命令(branches As List(Of 计分分支), inputs As List(Of 输入路), folder As String, hardware As Boolean, budget As Integer) As List(Of String)
        Dim args As New List(Of String) From {"-nostdin", "-hide_banner", "-nostats", "-copyts", "-filter_complex_threads", Math.Min(4, budget).ToString()}
        Dim graph As New List(Of String)
        Dim routes As New List(Of (R As 输入路, D As 输入路))
        Dim vmafCount = branches.Where(Function(b) b.项.类型 = 指标类型.VMAF).Count()
        If vmafCount > 0 AndAlso 本轮Vmaf模型.UseCuda Then args.AddRange({"-init_hw_device", "cuda=vmaf:0", "-filter_hw_device", "vmaf"})
        For i = 0 To branches.Count - 1
            Dim b = branches(i)
            b.日志 = $"metric{i}.log"
            routes.Add((注册输入(inputs, b, True, $"r{i}"), 注册输入(inputs, b, False, $"d{i}")))
        Next
        If 支持限制滤镜帧数 Then
            ' 上限涵盖整个滤镜图，防止稀疏分支与连续分支的进度差累积成无界队列。
            Dim bufferLimit = Math.Max(64, 16 * inputs.Count + 8 * branches.Count)
            args.AddRange({"-filter_buffered_frames", bufferLimit.ToString(CultureInfo.InvariantCulture)})
        End If
        Dim threads = Math.Max(1, budget \ (inputs.Count + vmafCount + 1))
        For i = 0 To inputs.Count - 1
            graph.Add(构建输入图(inputs(i), i, args, hardware, Math.Min(threads, 4)))
        Next
        For i = 0 To branches.Count - 1
            graph.Add(构建分支图(branches(i), i, routes(i).R, routes(i).D, threads))
        Next
        File.WriteAllText(Path.Combine(folder, "graph.txt"), String.Join(";" & vbLf, graph), New UTF8Encoding(False))
        args.AddRange({If(使用旧版脚本参数, "-filter_complex_script", "-/filter_complex"), "graph.txt"})
        For i = 0 To branches.Count - 1
            args.AddRange({"-map", $"[out{i}]"})
        Next
        args.AddRange({"-threads:v", "1", "-fps_mode", "passthrough", "-f", "null", "-"})
        Return args
    End Function

    Private Shared Function 读取分支(branch As 计分分支, folder As String, token As CancellationToken) As List(Of 帧成绩)
        Dim result As New List(Of 帧成绩)
        Dim filePath = Path.Combine(folder, branch.日志)
        Dim current = 0, cursor = 0
        Dim accept As Action(Of 帧成绩) =
            Sub(row)
                If branch.连续 Then
                    row.帧号 = current
                    result.Add(row)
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
                            row.值 = 计算Xpsnr加权值(channels)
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
        If result.Count = 0 OrElse (Not branch.连续 AndAlso (cursor <> branch.目标.Length OrElse current < branch.输入帧.Length)) Then
            Throw New InvalidDataException("计分帧数或邻帧映射不符")
        End If
        Return result
    End Function
End Class
