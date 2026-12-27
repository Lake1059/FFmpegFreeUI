Imports LakeUI

Public Class FormMain_v6
    Private 数量刷新已投递 As Integer
    Private 队列恢复错误 As String
    Private ReadOnly 插件选项卡页 As New Dictionary(Of String, ModernTabListControl.ModernTabPage)(StringComparer.CurrentCultureIgnoreCase)
    Private 退出确认已完成 As Boolean
    Private 退出时清除所有任务 As Boolean = True
    Private 退出时启动更新器 As Boolean
    Private 退出里程碑检查进行中 As Boolean
    Private 退出里程碑检查已完成 As Boolean
    Private 首帧显示准备 As Task(Of Boolean)

    Private Sub FormMain_v6_Load(发送者 As Object, 事件参数 As EventArgs) Handles Me.Load
        首帧显示准备 = GlobalOptions.DeferWindowDisplayUntilFirstFrameAsync(Me, fallbackToDx11:=True)
        UI同步上下文 = Threading.SynchronizationContext.Current
        设置_v6.启动时读取SP解锁器()
        设置_v6.启动时加载设置()
        设置_v6.初始化界面外观()
        '网络功能.启动时后台获取SPAgent端点()

        设置_v6.加载SP自定义图标()
        设置_v6.加载SP自定义起始页顶栏背景图()
        设置_v6.加载SP自定义背景图()
        绑定主页面选项卡()
        Form_v6_参数面板.初始化默认参数()
        AddHandler 编码队列_v6.队列已变化, AddressOf 请求刷新任务数量选项卡
        AddHandler 编码队列_v6.任务需立即刷新, AddressOf 请求刷新任务数量选项卡
        AddHandler Form_v6_Agent.正在推理任务数量已变化, AddressOf 请求刷新任务数量选项卡
        刷新任务数量选项卡()
        应用窗口样式()
        同步主页面内容区域()

        ' 先恢复旧任务，再允许插件和远程接口添加新任务。
        Try
            编码队列_v6.恢复持久化队列()
        Catch 异常 As Exception
            队列恢复错误 = If(设置_v6.实例对象.启用编码队列自恢复, "恢复编码队列失败：", "删除编码队列缓存失败：") & 异常.Message
        End Try
        ModernTabListControl1.SelectedIndex = 0
        ModernTextBox1.Parent = ModernTabListControl1
        If System.IO.Directory.Exists(System.IO.Path.Combine(Application.StartupPath, "Plugin")) Then
            插件管理.启动时加载插件()
        End If
        If 设置_v6.实例对象.是否监听端口 Then 端口监听_v6.启动客户端()
        If WindowState = FormWindowState.Normal Then CenterToScreen()
    End Sub

    Private Sub FormMain_v6_Layout(sender As Object, e As LayoutEventArgs) Handles Me.Layout
        同步主页面内容区域()
    End Sub

    Private Sub 同步主页面内容区域()
        If ModernTabListControl1 Is Nothing OrElse ModernTabListControl1.IsDisposed Then Return
        ' 最小化时保留页面布局，避免按图标尺寸重排后，DX12 恢复时的重绘区域超出纹理范围。
        If WindowState = FormWindowState.Minimized Then Return

        Dim 圆角额外底部预留 = ThisIsYourWindow1.GetRoundedBottomExtraInset(Me)
        ModernTabListControl1.BottomCornerRadius = ThisIsYourWindow1.GetRoundedBottomCornerRadius(Me)
        ModernTabListControl1.Dock = DockStyle.None
        ModernTabListControl1.Anchor = AnchorStyles.Top Or AnchorStyles.Left

        Dim 左侧 = Padding.Left
        Dim 顶部 = Padding.Top
        Dim 右侧 = Math.Max(左侧, ClientSize.Width - Padding.Right)
        Dim 底部 = Math.Max(顶部, ClientSize.Height - Padding.Bottom + 圆角额外底部预留)
        ' 窗体客户区、Padding 和圆角预留都是设备像素。
        ModernTabListControl1.DeviceLayout.Bounds = Rectangle.FromLTRB(左侧, 顶部, 右侧, 底部)
    End Sub

    Private Sub FormMain_v6_FormClosed(发送者 As Object, 事件参数 As FormClosedEventArgs) Handles Me.FormClosed
        Form_v6_参数面板.私有界面_视频编码器.停止基准测试()
        RemoveHandler 编码队列_v6.队列已变化, AddressOf 请求刷新任务数量选项卡
        RemoveHandler 编码队列_v6.任务需立即刷新, AddressOf 请求刷新任务数量选项卡
        RemoveHandler Form_v6_Agent.正在推理任务数量已变化, AddressOf 请求刷新任务数量选项卡
    End Sub

    Private Async Sub 后台加载基准测试配置()
        Dim 配置 = Await Task.Run(AddressOf 视频编码器基准测试_v6.获取当前配置显示)
        If IsDisposed OrElse Disposing Then Return
        Form_v6_参数面板.私有界面_视频编码器.HCL_当前配置显示.Text = 配置
    End Sub

    <CodeAnalysis.SuppressMessage("Performance", "CA1861:不要将常量数组作为参数", Justification:="<挂起>")>
    Private Async Sub FormMain_v6_Shown(发送者 As Object, 事件参数 As EventArgs) Handles Me.Shown
        Await 首帧显示准备
        If IsDisposed OrElse Not Visible Then Return
        Form_v6_设置_LakeUI性能选项.同步DX版本()
        ModernTabListControl1.Focus()
        后台加载基准测试配置()
        If 队列恢复错误 IsNot Nothing Then
            ExOverlayMsgBox(Me, 队列恢复错误, MsgBoxStyle.Critical, "编码队列自恢复")
        End If
        启动参数响应_v6.处理首次启动参数()
        询问国内更新服务器()
        网络功能.检查软件本体更新()
        网络功能.检查更新器更新()

        If 设置_v6.实例对象.启用性能计数器 = 0 Then
            MainAppUsageCounter.Start()
            PrecisionTimer1.Start()
        End If

        用户使用统计_v6.启动时后台检查(Me)

        If Not 设置_v6.实例对象.启用编码队列自恢复 OrElse 设置_v6.实例对象.不再提示列表.Contains("编码队列自恢复机制说明") Then Return
        If ExOverlayMsgBox(Me, $"{vbCrLf}3FUI 会将任务状态写入硬盘以对抗断电、进程强杀等{vbCrLf}请确保将 3FUI 放置于足够快且稳定的固态硬盘中以最大程度发挥该功能的可靠性{vbCrLf}该机制已经优化，正常使用不会影响硬盘的健康度{vbCrLf}{vbCrLf}重启后可监视仍在运行的旧进程，但无法重连其输入输出{vbCrLf}任务日志不会随队列保存，中断的编码无法从断点续跑", {"稍后再说", "不再提示"}, "编码队列自恢复机制说明",, 1) = 1 Then 设置_v6.保存不再提示选择("编码队列自恢复机制说明")
    End Sub

    Private Sub ModernTabListControl1_SelectedIndexChanged(发送者 As Object, 事件参数 As EventArgs) Handles ModernTabListControl1.SelectedIndexChanged
        Select Case ModernTabListControl1.SelectedIndex
            Case 5
                Form_v6_性能监控.停止()
                Form_v6_Agent.检查并刷新模型列表()
            Case 10
                Form_v6_性能监控.开始()
            Case Else
                Form_v6_性能监控.停止()
        End Select
    End Sub

    Private Sub PrecisionTimer1_Tick(发送者 As Object, 事件参数 As EventArgs) Handles PrecisionTimer1.Tick
        ThisIsYourWindow1.TitleTextPrivateProtocol = String.Concat(
            "<Title>",
            $"   |   CPU {MainAppUsageCounter.GetCpuUsagePercent():F1}%",
            $"   |   RAM {MainAppUsageCounter.GetActivePrivateWorkingSetBytes() / 1024 / 1024:F0}M / {MainAppUsageCounter.GetCommitSizeBytes() / 1024 / 1024:F0}M",
            $"   |   GPU {MainAppUsageCounter.GetGpuUsagePercent():F1}% {MainAppUsageCounter.GetGpuDedicatedMemoryBytes() / 1024 / 1024:F0}M + {MainAppUsageCounter.GetGpuSharedMemoryBytes() / 1024 / 1024:F0}M")
    End Sub

    Private Sub 请求刷新任务数量选项卡()
        If IsDisposed OrElse Disposing OrElse Not IsHandleCreated Then Return
        If Threading.Interlocked.Exchange(数量刷新已投递, 1) <> 0 Then Return
        Try
            BeginInvoke(Sub()
                            Threading.Interlocked.Exchange(数量刷新已投递, 0)
                            刷新任务数量选项卡()
                        End Sub)
        Catch ex As InvalidOperationException
            Threading.Interlocked.Exchange(数量刷新已投递, 0)
        End Try
    End Sub

    Private Sub 刷新任务数量选项卡()
        If IsDisposed OrElse Disposing OrElse ModernTabListControl1 Is Nothing Then Return
        Dim queueCount = 编码队列_v6.获取进行中任务数量()
        Dim agentCount = Form_v6_Agent.获取正在推理任务数量()
        ModernTabListControl1.Items(1).Text = If(queueCount > 0, $"编码队列 ({queueCount})", "编码队列")
        ModernTabListControl1.Items(5).Text = If(agentCount > 0, $"Agent 智能体 ({agentCount})", "Agent 智能体")
    End Sub
End Class
