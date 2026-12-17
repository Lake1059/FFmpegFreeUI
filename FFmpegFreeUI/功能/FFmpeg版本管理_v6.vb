Imports System.IO
Imports System.Text.RegularExpressions
Imports System.Threading

Public Enum FFmpeg功能_v6
    主要编码任务 = 0
    媒体信息 = 1
    调试播放器 = 2
    合并 = 3
    混流 = 4
    抽流 = 5
    质量评测 = 6
    比特率可视化 = 7
End Enum

Public Class FFmpeg版本条目_v6
    Public Property 文件夹路径 As String
    Public Property 分组 As String
    Public Property 版本号 As String = "未找到组件"
    Public Property 包含组件 As New List(Of String)
    Public Property 共享构建 As Boolean
    Public Property 可用 As Boolean
End Class

Public NotInheritable Class FFmpeg版本管理_v6
    Private Shared ReadOnly 配置锁 As New Object
    Public Shared ReadOnly 功能列表 As FFmpeg功能_v6() = [Enum].GetValues(Of FFmpeg功能_v6)()
    Private Shared ReadOnly 组件名称 As String() = {"ffmpeg", "ffprobe", "ffplay"}

    Public Shared Function 规范文件夹路径(value As String) As String
        If String.IsNullOrWhiteSpace(value) Then Return ""
        Try
            Return Path.TrimEndingDirectorySeparator(Path.GetFullPath(Environment.ExpandEnvironmentVariables(value.Trim().Trim(""""c))))
        Catch ex As Exception When TypeOf ex Is ArgumentException OrElse TypeOf ex Is NotSupportedException OrElse TypeOf ex Is IOException
            Return ""
        End Try
    End Function

    Public Shared Function 获取指定目录(功能 As FFmpeg功能_v6, Optional 包含回退 As Boolean = True) As String
        SyncLock 配置锁
            Dim bindings = 设置_v6.实例对象?.FFmpeg功能分配
            If bindings Is Nothing Then Return ""
            Dim directory As String = Nothing
            If bindings.TryGetValue(功能.ToString(), directory) AndAlso Not String.IsNullOrWhiteSpace(directory) Then Return directory
            If 包含回退 AndAlso 功能 <> FFmpeg功能_v6.主要编码任务 AndAlso
                bindings.TryGetValue(FFmpeg功能_v6.主要编码任务.ToString(), directory) Then Return If(directory, "")
            Return ""
        End SyncLock
    End Function

    Public Shared Function 获取进程文件名(组件 As String, 功能 As FFmpeg功能_v6) As String
        Dim directory = 获取指定目录(功能, False)
        ' 显式指定的条目即使暂时不可用也保留原路径，以便准确报告错误。
        If Not String.IsNullOrWhiteSpace(directory) Then Return Path.Combine(directory, 组件 & ".exe")
        If 功能 <> FFmpeg功能_v6.主要编码任务 Then
            directory = 获取指定目录(FFmpeg功能_v6.主要编码任务, False)
            If Not String.IsNullOrWhiteSpace(directory) Then
                Dim candidate = Path.Combine(directory, 组件 & ".exe")
                If File.Exists(candidate) Then Return candidate
            End If
        End If
        ' 未分配或无法复用主要编码版本的组件时，由 Windows 查找。
        Return 组件 & ".exe"
    End Function

    Friend Shared Function 获取任务进程文件名(功能 As FFmpeg功能_v6, 需要FFprobe As Boolean) As (FFmpeg As String, FFprobe As String)
        ' 确保读取两个组件期间，功能分配不会被切换。
        SyncLock 配置锁
            Return (设置_v6.获取FFmpeg进程文件名(功能), If(需要FFprobe, 设置_v6.获取FFprobe进程文件名(功能), Nothing))
        End SyncLock
    End Function

    Public Shared Function 获取所需组件(功能 As FFmpeg功能_v6) As String()
        Select Case 功能
            Case FFmpeg功能_v6.媒体信息, FFmpeg功能_v6.比特率可视化
                Return {"ffprobe"}
            Case FFmpeg功能_v6.调试播放器
                Return {"ffplay"}
            Case FFmpeg功能_v6.混流, FFmpeg功能_v6.抽流, FFmpeg功能_v6.质量评测
                Return {"ffmpeg", "ffprobe"}
            Case Else
                Return {"ffmpeg"}
        End Select
    End Function

    Public Shared Sub 设置功能目录(功能 As FFmpeg功能_v6, directory As String)
        SyncLock 配置锁
            Dim settings = 设置_v6.实例对象
            If settings.FFmpeg功能分配 Is Nothing Then settings.FFmpeg功能分配 = New Dictionary(Of String, String)
            directory = 规范文件夹路径(directory)
            If directory = "" Then
                settings.FFmpeg功能分配.Remove(功能.ToString())
            Else
                ' 每个功能只有一个目录，重新选择会直接替换原来的分配。
                settings.FFmpeg功能分配(功能.ToString()) = directory
            End If
        End SyncLock
    End Sub

    Public Shared Function 获取自定义目录() As String()
        SyncLock 配置锁
            Return If(设置_v6.实例对象?.FFmpeg自定义目录, New List(Of String)).ToArray()
        End SyncLock
    End Function

    Public Shared Sub 添加自定义目录(directory As String)
        directory = 规范文件夹路径(directory)
        If directory = "" Then Return
        SyncLock 配置锁
            Dim settings = 设置_v6.实例对象
            If settings.FFmpeg自定义目录 Is Nothing Then settings.FFmpeg自定义目录 = New List(Of String)
            If Not settings.FFmpeg自定义目录.Contains(directory, StringComparer.OrdinalIgnoreCase) Then settings.FFmpeg自定义目录.Add(directory)
        End SyncLock
    End Sub

    Public Shared Function 识别自定义目录(paths As IEnumerable(Of String)) As String()
        Dim directories As New List(Of String)
        Dim seen As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        For Each value In If(paths, Array.Empty(Of String)())
            Dim directory = 规范文件夹路径(value)
            If directory = "" Then Continue For
            If File.Exists(directory) Then directory = Path.GetDirectoryName(directory)
            If Not System.IO.Directory.Exists(directory) Then Continue For
            For Each candidate In {directory, Path.Combine(directory, "bin")}
                If 组件名称.Any(Function(component) File.Exists(Path.Combine(candidate, component & ".exe"))) AndAlso seen.Add(candidate) Then
                    directories.Add(candidate)
                End If
            Next
        Next
        Return directories.ToArray()
    End Function

    Public Shared Function 设置自定义目录顺序(directories As IEnumerable(Of String)) As Boolean
        SyncLock 配置锁
            Dim existing = If(设置_v6.实例对象.FFmpeg自定义目录, New List(Of String))
            ' 未参与本次排序的记录继续保留，排序不会删除自定义目录。
            Dim ordered = If(directories, Array.Empty(Of String)()).Concat(existing).
                Select(Function(value) 规范文件夹路径(value)).Where(Function(value) value <> "").
                Distinct(StringComparer.OrdinalIgnoreCase).ToList()
            If existing.SequenceEqual(ordered, StringComparer.OrdinalIgnoreCase) Then Return False
            设置_v6.实例对象.FFmpeg自定义目录 = ordered
            Return True
        End SyncLock
    End Function

    Public Shared Function 重置目录功能(directory As String) As Boolean
        directory = 规范文件夹路径(directory)
        If directory = "" Then Return False
        SyncLock 配置锁
            Return 清除目录功能分配(directory)
        End SyncLock
    End Function

    Private Shared Function 清除目录功能分配(directory As String) As Boolean
        Dim bindings = 设置_v6.实例对象.FFmpeg功能分配
        If bindings Is Nothing Then Return False
        Dim keys = bindings.Where(Function(x) String.Equals(规范文件夹路径(x.Value), directory, StringComparison.OrdinalIgnoreCase)).
            Select(Function(x) x.Key).ToArray()
        For Each key In keys
            bindings.Remove(key)
        Next
        Return keys.Length > 0
    End Function

    Public Shared Sub 移除自定义目录(directory As String)
        directory = 规范文件夹路径(directory)
        If directory = "" Then Return
        SyncLock 配置锁
            设置_v6.实例对象.FFmpeg自定义目录?.RemoveAll(Function(x) String.Equals(规范文件夹路径(x), directory, StringComparison.OrdinalIgnoreCase))
            清除目录功能分配(directory)
        End SyncLock
    End Sub

    Public Shared Async Function 扫描Async(取消 As CancellationToken) As Task(Of List(Of FFmpeg版本条目_v6))
        Dim candidates As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)
        添加候选目录(candidates, Environment.CurrentDirectory, "当前目录")
        添加候选目录(candidates, Application.StartupPath, "当前目录")
        For Each target In {EnvironmentVariableTarget.Process, EnvironmentVariableTarget.Machine, EnvironmentVariableTarget.User}
            For Each directory In If(Environment.GetEnvironmentVariable("PATH", target), "").Split(Path.PathSeparator)
                添加候选目录(candidates, directory, "环境变量")
            Next
        Next
        For Each directory In 获取自定义目录()
            添加候选目录(candidates, directory, "自定义", True)
        Next
        ' 保留已经分配但暂时不可用的目录，用户仍可取消分配。
        For Each feature In 功能列表
            添加候选目录(candidates, 获取指定目录(feature, False), "自定义", True, False)
        Next
        Using gate As New SemaphoreSlim(4)
            Dim tasks = candidates.Select(Async Function(candidate)
                                              Await gate.WaitAsync(取消).ConfigureAwait(False)
                                              Try
                                                  Return Await 检测目录Async(candidate.Key, candidate.Value, 取消).ConfigureAwait(False)
                                              Finally
                                                  gate.Release()
                                              End Try
                                          End Function).ToArray()
            Dim entries = Await Task.WhenAll(tasks).ConfigureAwait(False)
            Dim customOrder = 获取自定义目录().Select(Function(value) 规范文件夹路径(value)).ToList()
            ' PATH 中的目录可能同时登记为自定义，显示顺序以设置中的自定义记录为准。
            Return entries.Where(Function(entry) entry.分组 <> "自定义").Concat(
                entries.Where(Function(entry) entry.分组 = "自定义").OrderBy(
                    Function(entry)
                        Dim index = customOrder.FindIndex(Function(value) String.Equals(value, entry.文件夹路径, StringComparison.OrdinalIgnoreCase))
                        Return If(index < 0, Integer.MaxValue, index)
                    End Function)).ToList()
        End Using
    End Function

    Private Shared Sub 添加候选目录(candidates As Dictionary(Of String, String), value As String, group As String,
                                        Optional 保留空目录 As Boolean = False, Optional 覆盖分组 As Boolean = True)
        Dim directory = 规范文件夹路径(value)
        If directory = "" Then Return
        If Not 保留空目录 AndAlso Not 组件名称.Any(Function(x) File.Exists(Path.Combine(directory, x & ".exe"))) Then Return
        If candidates.ContainsKey(directory) Then
            If group = "自定义" AndAlso 覆盖分组 Then candidates(directory) = group
        Else
            candidates.Add(directory, group)
        End If
    End Sub

    Public Shared Async Function 检测目录Async(directory As String, group As String, 取消 As CancellationToken) As Task(Of FFmpeg版本条目_v6)
        Dim entry As New FFmpeg版本条目_v6 With {.文件夹路径 = directory, .分组 = group}
        For Each component In 组件名称
            If File.Exists(Path.Combine(directory, component & ".exe")) Then entry.包含组件.Add(component)
        Next
        If entry.包含组件.Count = 0 Then Return entry
        entry.版本号 = "无法读取版本"
        For Each component In entry.包含组件
            取消.ThrowIfCancellationRequested()
            Using process As New Process With {.StartInfo = New ProcessStartInfo With {
                .FileName = Path.Combine(directory, component & ".exe"), .Arguments = "-version",
                .UseShellExecute = False, .CreateNoWindow = True, .RedirectStandardOutput = True, .RedirectStandardError = True}}
                Try
                    process.Start()
                    Using timeout = CancellationTokenSource.CreateLinkedTokenSource(取消)
                        timeout.CancelAfter(TimeSpan.FromSeconds(5))
                        Dim stdout = process.StandardOutput.ReadToEndAsync(timeout.Token)
                        Dim stderr = process.StandardError.ReadToEndAsync(timeout.Token)
                        Try
                            Await Task.WhenAll(stdout, stderr, process.WaitForExitAsync(timeout.Token)).ConfigureAwait(False)
                        Catch ex As OperationCanceledException When Not 取消.IsCancellationRequested
                            Continue For
                        End Try
                        Dim output = stdout.Result & vbLf & stderr.Result
                        Dim version = Regex.Match(output, "(?m)^(?:ffmpeg|ffprobe|ffplay) version\s+(\S+)")
                        If process.ExitCode = 0 AndAlso version.Success Then
                            entry.版本号 = version.Groups(1).Value
                            entry.共享构建 = output.Contains("--enable-shared", StringComparison.OrdinalIgnoreCase)
                            entry.可用 = True
                            Exit For
                        End If
                    End Using
                Catch ex As Exception When TypeOf ex Is System.ComponentModel.Win32Exception OrElse TypeOf ex Is IOException OrElse TypeOf ex Is InvalidOperationException
                    ' 单个无效程序不会阻止其他目录或配套组件的检测。
                Finally
                    Try
                        If Not process.HasExited Then process.Kill(True)
                    Catch ex As Exception When TypeOf ex Is InvalidOperationException OrElse TypeOf ex Is System.ComponentModel.Win32Exception
                    End Try
                End Try
            End Using
        Next
        Return entry
    End Function
End Class
