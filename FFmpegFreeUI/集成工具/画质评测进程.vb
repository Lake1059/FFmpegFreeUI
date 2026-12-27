Imports System.Globalization
Imports System.IO
Imports System.Text
Imports System.Text.RegularExpressions
Imports System.Threading

Partial Public Class Form_v6_集成工具_质量评测
    Private Shared ReadOnly 帧位置 As New Regex("showinfo@check(?<id>\d+).*?\bn:\s*(?<n>\d+)\s+pts:\s*(?<pts>-?\d+)", RegexOptions.Compiled Or RegexOptions.CultureInvariant)

    Private Shared Sub 记录位置(line As String, inputs As List(Of 输入路))
        Dim m = 帧位置.Match(line)
        If Not m.Success Then Return
        Dim index As Integer
        If Not Integer.TryParse(m.Groups("id").Value, index) OrElse index >= inputs.Count Then Return
        Dim route = inputs(index)
        Dim n = Integer.Parse(m.Groups("n").Value, CultureInfo.InvariantCulture)
        Dim stamp = Long.Parse(m.Groups("pts").Value, CultureInfo.InvariantCulture)
        Dim src = route.源
        If n <> route.已读 OrElse route.首帧 + n > route.末帧 OrElse
            Math.Abs(stamp - src.开头 - src.相对时间(route.首帧 + n)) > 2 Then route.顺序异常 = True
        route.已读 += 1
    End Sub

    Private Shared Sub 终止工作进程(p As Process)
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
            If line.Contains("showinfo@check", StringComparison.Ordinal) Then
                记录位置(line, inputs)
            ElseIf Not String.IsNullOrWhiteSpace(line) Then
                If messages.Count >= 48 Then messages.Dequeue()
                messages.Enqueue(line)
            End If
        End While
        Return String.Join(vbLf, messages)
    End Function

    ' 窗口只保留日志尾部。运行中用系统余量约束突发占用，并用已观测峰值修正后续批次。
    Private Async Function 运行共享进程Async(executable As String, args As List(Of String), folder As String,
                                         inputs As List(Of 输入路), token As CancellationToken) As Task(Of 进程运行结果)
        Dim start As New ProcessStartInfo(executable) With {
            .UseShellExecute = False, .RedirectStandardError = True, .StandardErrorEncoding = Encoding.UTF8,
            .WorkingDirectory = folder, .CreateNoWindow = True}
        For Each arg In args
            start.ArgumentList.Add(arg)
        Next
        Dim cuda = args.Contains("-init_hw_device")
        Dim video = If(cuda OrElse args.Contains("auto"), 可用显存(cuda), Nothing)
        Dim peak As Long = 0, deviceDelta As Long = 0
        Dim message As String = ""
        Using p As New Process With {.StartInfo = start}
            token.ThrowIfCancellationRequested()
            p.Start()
            Using cancel = token.Register(Sub() 终止工作进程(p))
                Try
                    Dim stderr = 读取进程消息Async(p.StandardError, inputs)
                    Dim exited = p.WaitForExitAsync()
                    While Not exited.IsCompleted
                        If Await Task.WhenAny(exited, Task.Delay(400)).ConfigureAwait(False) Is exited Then Exit While
                        If stderr.IsFaulted Then Exit While
                        Try
                            p.Refresh()
                            peak = Math.Max(peak, p.PeakWorkingSet64)
                        Catch ex As InvalidOperationException When p.HasExited
                            Exit While
                        End Try
                        If 可用内存() < 256 * MiB Then message = "内存余量不足"
                        If video.HasValue Then
                            Dim free = 可用显存(cuda)
                            If free.HasValue Then
                                deviceDelta = Math.Max(deviceDelta, video.Value - free.Value)
                                If free.Value < 128 * MiB Then message = "显存余量不足"
                            End If
                        End If
                        If message <> "" Then
                            终止工作进程(p)
                            Exit While
                        End If
                    End While
                    Dim output = Await stderr.ConfigureAwait(False)
                    Await exited.ConfigureAwait(False)
                    token.ThrowIfCancellationRequested()
                    Dim count = Math.Max(1, inputs.Count - 1)
                    已测每候选内存 = Math.Max(已测每候选内存, peak * 5 \ (4 * count))
                    已测每候选显存 = Math.Max(已测每候选显存, deviceDelta * 5 \ (4 * count))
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

    Private Async Function 尝试窗口Async(branches As List(Of 计分分支), budget As Integer, hardware As Boolean,
                                      token As CancellationToken) As Task(Of String)
        Dim folder = Directory.CreateTempSubdirectory("ffui-metrics-")
        Try
            Dim inputs As New List(Of 输入路)
            Dim args = 构建共享命令(branches, inputs, folder.FullName, hardware, budget)
            Dim exe = 获取FFmpeg文件名()
            If Not Path.IsPathRooted(exe) Then
                Dim fullPath = 解析可执行文件实际路径(exe)
                If fullPath <> "" Then exe = fullPath
            End If
            追加评测记录($"共享解码：{inputs.Count} 路输入，{branches.Count} 个分支，硬解优先={hardware}，线程预算={budget}")
            Dim run = Await 运行共享进程Async(exe, args, folder.FullName, inputs, token).ConfigureAwait(False)
            If run.ExitCode <> 0 Then
                If Regex.IsMatch(run.Output, "Unrecognized option|Option not found", RegexOptions.IgnoreCase) Then
                    If 支持限制滤镜帧数 AndAlso run.Output.Contains("filter_buffered_frames", StringComparison.Ordinal) Then
                        支持限制滤镜帧数 = False
                        Return "重建滤镜参数"
                    End If
                    If Not 使用旧版脚本参数 AndAlso run.Output.Contains("/filter_complex", StringComparison.Ordinal) Then
                        使用旧版脚本参数 = True
                        Return "重建滤镜参数"
                    End If
                End If
                追加评测记录(run.Output)
                Return If(String.IsNullOrWhiteSpace(run.Output), $"FFmpeg 退出码 {run.ExitCode}", run.Output)
            End If
            For Each branch In branches
                token.ThrowIfCancellationRequested()
                Dim job = branch.项
                Try
                    If 对齐异常(inputs, job) Then Throw New InvalidDataException("抽样帧无法可靠对齐，请检查时间戳或手动选择全量评测")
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
            Try
                folder.Delete(True)
            Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is UnauthorizedAccessException
                追加评测记录($"临时文件清理失败：{ex.Message}")
            End Try
        End Try
    End Function

    Private Async Function 执行窗口Async(branches As List(Of 计分分支), budget As Integer, hardware As Boolean,
                                     token As CancellationToken) As Task
        If branches.Count = 0 Then Return
        token.ThrowIfCancellationRequested()
        Dim problem = Await 尝试窗口Async(branches, budget, hardware, token).ConfigureAwait(False)
        If problem = "" Then Return
        If problem = "重建滤镜参数" Then
            Await 执行窗口Async(branches, budget, hardware, token).ConfigureAwait(False)
            Return
        End If
        Dim pressure = Regex.IsMatch(problem, "out of memory|cannot allocate memory|CUDA_ERROR_OUT_OF_MEMORY|insufficient memory|buffered frames|buffered.*limit|[内显]存余量不足", RegexOptions.IgnoreCase)
        If pressure Then
            限制共享候选数 = 1
            If 可用内存() < 256 * MiB Then
                For Each b In branches
                    b.项.结果.错误信息 = "内存余量不足，已停止该项"
                Next
                Return
            End If
        End If
        If hardware AndAlso Not pressure Then
            追加评测记录("硬件优先执行失败，改用软件解码，保留原评分模型。")
            Await 执行窗口Async(branches, budget, False, token).ConfigureAwait(False)
            Return
        End If
        ' 失败的窗口尚未提交任何分数。先隔离候选，再隔离滤镜，避免一个失败项污染其余成绩。
        If branches.Count > 1 Then
            Dim count = branches.TakeWhile(Function(b) b.项.文件 Is branches(0).项.文件).Count()
            If count = branches.Count Then count = branches.Count \ 2
            For Each part In {branches.GetRange(0, count), branches.GetRange(count, branches.Count - count)}
                Await 执行窗口Async(part, Math.Max(1, budget \ 2), False, token).ConfigureAwait(False)
            Next
        ElseIf pressure AndAlso hardware Then
            Await 执行窗口Async(branches, 1, False, token).ConfigureAwait(False)
        Else
            branches(0).项.结果.错误信息 = 提取错误信息(problem)
            追加评测记录($"{branches(0).项.类型}：{problem}")
        End If
    End Function
End Class
