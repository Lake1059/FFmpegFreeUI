Imports LakeUI

Friend NotInheritable Class 编码队列新手提示_v6
    Private Enum 提示类型
        找不到程序
        FFmpeg错误退出
        物理核心选择
    End Enum

    Private Const FFmpeg错误退出提示标识 As String = "编码队列.FFmpeg错误退出"

    ' 仅在 UI 线程访问，队首在弹窗关闭前保留，以合并并发任务的同类提示。
    Private Shared ReadOnly 待显示提示 As New Queue(Of (类型 As 提示类型, 显示 As Action(Of FormMain_v6)))

    Private Const 核心选择提示标识 As String = "编码队列.物理核心选择"
    Private Shared 本次启动已关闭核心提示 As Boolean

    ' 同时启动的任务共用一次提示，不能让后到的任务在弹窗关闭前抢先启动。
    Private Shared ReadOnly 核心提示等待者 As New List(Of TaskCompletionSource)

    Friend Shared Function 提示物理核心选择Async() As Task
        Dim 完成 As New TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously)
        请求提示(提示类型.物理核心选择, AddressOf 显示物理核心提示, 完成)
        Return 完成.Task
    End Function

    Private Shared Sub 显示物理核心提示(主窗体 As FormMain_v6)
        Dim 设置 = 设置_v6.实例对象
        Dim 今日 = DateOnly.FromDateTime(Date.Today)
        If 本次启动已关闭核心提示 OrElse 设置.不再提示列表.Contains(核心选择提示标识) OrElse
           今日 < 设置.核心选择提示暂停至.GetValueOrDefault() Then Return
        Dim 正文 = $"{vbCrLf}新开始的任务将使用你在性能监控页面中选择的 CPU 核心{vbCrLf}{vbCrLf}在「性能监控」页面点击 CPU 占用图，同一物理核心的线程会一起选中或取消，按住拖动可连续选择。长按左键 3 秒全选，长按右键 3 秒清空。清空后新任务由系统调度，已启动的任务不受影响。"
        Dim 按钮 As String() = {"本次启动不再提示", "今日不再提示", "永远不再提示"}
        Select Case ExOverlayMsgBox(主窗体, 正文, 按钮, "隐藏功能：可视化选择处理器核心",, 0)
            Case 0
                本次启动已关闭核心提示 = True
            Case 1
                设置.核心选择提示暂停至 = 今日.AddDays(1)
            Case 2
                设置_v6.保存不再提示选择(核心选择提示标识)
        End Select
    End Sub

    Friend Shared Sub 提示找不到程序(程序名称 As String)
        请求提示(提示类型.找不到程序, Sub(主窗体) 显示找不到程序提示(主窗体, 程序名称))
    End Sub

    Friend Shared Sub 提示FFmpeg错误退出(退出码 As Integer, 建议 As String)
        请求提示(提示类型.FFmpeg错误退出, Sub(主窗体) 显示FFmpeg错误退出提示(主窗体, 退出码, 建议))
    End Sub

    Private Shared Sub 请求提示(类型 As 提示类型, 显示 As Action(Of FormMain_v6), Optional 核心提示完成 As TaskCompletionSource = Nothing)
        ' 队列关闭期间 UI 消息循环可能已退出，保留任务日志即可。
        Dim context = TryCast(UI同步上下文, WindowsFormsSynchronizationContext)
        If context Is Nothing Then
            核心提示完成?.TrySetResult()
            Return
        End If
        Try
            context.Post(
                Sub(状态)
                    If 核心提示完成 IsNot Nothing Then 核心提示等待者.Add(核心提示完成)
                    If 待显示提示.Any(Function(提示) 提示.类型 = 类型) Then Return
                    待显示提示.Enqueue((类型, 显示))
                    If 待显示提示.Count = 1 Then 显示下一条提示()
                End Sub, Nothing)
        Catch ex As InvalidOperationException
            核心提示完成?.TrySetResult()
            Diagnostics.Trace.TraceWarning(ex.Message)
        End Try
    End Sub

    Private Shared Sub 显示下一条提示()
        While 待显示提示.Count > 0
            Try
                Dim 主窗体 = Application.OpenForms.OfType(Of FormMain_v6)().FirstOrDefault()
                If 主窗体 IsNot Nothing AndAlso 主窗体.IsHandleCreated AndAlso Not 主窗体.Disposing Then 待显示提示.Peek().显示(主窗体)
            Catch ex As Exception
                ' 可选的新手提示不应阻断后续任务或引发第二个异常弹窗。
                Diagnostics.Trace.TraceError(ex.ToString())
            Finally
                If 待显示提示.Dequeue().类型 = 提示类型.物理核心选择 Then
                    For Each 等待者 In 核心提示等待者
                        等待者.TrySetResult()
                    Next
                    核心提示等待者.Clear()
                End If
            End Try
        End While
    End Sub

    Private Shared Sub 显示找不到程序提示(主窗体 As FormMain_v6, 程序名称 As String)
        ' 在这里填写找不到 ffmpeg / ffprobe 时的标题、正文和按钮文案。
        Dim 标题 = $"Windows 找不到 {程序名称}"
        Dim 正文 = $"{vbCrLf}新手教程：3FUI 只是一层壳，真正干活的是 ffmpeg，请将 ffmpeg、ffprobe、ffplay 放入环境变量 Path 或 3FUI 当前目录，如果你下载的是 Shared 版本，其附带的一堆 dll 全部都要放。{vbCrLf}{vbCrLf}如何正确添加环境变量：在 Windows 开始菜单里边或者它旁边的搜索栏搜 '环境变量' 四个字，出现 '编辑系统环境变量' 候选项，点击会打开 '系统属性' 页面，右下角区域就有环境变量按钮；将直接包含 ffmpeg 的文件夹路径添加到 Path 条目中，用户和系统两边都可以。当然如果你缺乏路径相关知识，那我教不了一点。"
        Dim 按钮文字 As String() = {"确定"}

        If 主窗体.WindowState = FormWindowState.Minimized Then 主窗体.WindowState = FormWindowState.Normal
        Dim 原先置顶 = 主窗体.TopMost
        Try
            主窗体.TopMost = True
            主窗体.Activate()
            ExOverlayMsgBox(主窗体, 正文, 按钮文字, 标题)
        Finally
            If Not 主窗体.IsDisposed Then 主窗体.TopMost = 原先置顶
        End Try
    End Sub

    Private Shared Sub 显示FFmpeg错误退出提示(主窗体 As FormMain_v6, 退出码 As Integer, 建议 As String)
        Dim 设置 = 设置_v6.实例对象
        If 设置.不再提示列表.Contains(FFmpeg错误退出提示标识) Then Return
        Dim 暂停至 = 设置.FFmpeg错误退出提示暂停至
        If 暂停至.HasValue AndAlso DateOnly.FromDateTime(Date.Today) < 暂停至.Value Then Return

        Dim 标题 = $"编码失败（退出码 {退出码}）"
        Dim 正文 = $"{vbCrLf}{建议}{vbCrLf}{vbCrLf}双击队列中出错的任务或使用右键菜单打开任务日志窗口"
        Dim 按钮文字 As String() = {"知道了", "今日不再提醒", "本月不再提醒", "我是大佬，永远不要提醒"}
        If 主窗体.WindowState = FormWindowState.Minimized Then 主窗体.WindowState = FormWindowState.Normal
        Dim 选择 = ExOverlayMsgBox(主窗体, 正文, 按钮文字, 标题,, 0)
        Dim 今日 = DateOnly.FromDateTime(Date.Today)
        Select Case 选择
            Case 1
                设置.FFmpeg错误退出提示暂停至 = 今日.AddDays(1)
            Case 2
                设置.FFmpeg错误退出提示暂停至 = New DateOnly(今日.Year, 今日.Month, 1).AddMonths(1)
            Case 3
                设置_v6.保存不再提示选择(FFmpeg错误退出提示标识)
        End Select
    End Sub
End Class
