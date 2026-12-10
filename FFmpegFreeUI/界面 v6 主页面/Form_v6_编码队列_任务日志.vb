Public Class Form_v6_编码队列_任务日志
    Private Shared ReadOnly 任务窗口 As New 编码队列任务窗口组_v6(Of Form_v6_编码队列_任务日志)(
        Function(task) New Form_v6_编码队列_任务日志(task))

    Private ReadOnly 当前任务ID As String
    Private ReadOnly 刷新计时器 As New Timer With {.Interval = 500}
    Private ReadOnly 性能计数器刷新计时器 As New Timer With {.Interval = 1000}
    Private 日志读取位置 As 编码任务日志读取位置_v6
    Private 当前阶段名 As String
    Private 当前性能计数器 As LakeUI.MainAppUsageCounter
    Private 当前性能计数器进程ID As Integer

    Public Sub New()
        Me.New(Nothing)
    End Sub

    Private Sub New(task As 编码任务_v6)
        InitializeComponent()
        当前任务ID = If(task?.ID, "")
        MCB_显示模式.SelectedIndex = CInt(编码任务日志显示模式_v6.最新输出不含进度)
    End Sub

    Friend Shared Sub 打开或激活(owner As Form, tasks As IEnumerable(Of 编码任务_v6))
        任务窗口.打开或激活(owner, tasks)
    End Sub

    Public Shared Sub 刷新任务性能计数器设置()
        For Each window In 任务窗口.获取已打开窗口()
            If Not window.IsDisposed Then window.刷新任务性能计数器()
        Next
    End Sub

    Private Sub 任务日志窗口_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Icon = FormMain_v6.Icon
        SetControlFont(设置_v6.实例对象.字体, Me, , True)
        If FormMain_v6.ThisIsYourWindow1.AttachedForms.Count > 0 Then
            弹出窗口布局_v6.附加窗口样式(FormMain_v6.ThisIsYourWindow1, Me, ModernPanel1)
            ModernPanel1.BackColor = Color.Transparent
            ModernPanel1.BackColor1 = Color.Transparent
        End If
        ModernTextBox1.SyntaxHighlighter = FFmpeg输出语法高亮器_v6.默认实例
        ModernTextBox1.EnableSyntaxHighlight = True
        ModernTextBox1.MaxUndoCount = 0
        ModernTextBox1.PreserveScrollPosition = True
        AddHandler MCB_显示模式.SelectedIndexChanged, AddressOf 日志类型已更改
        AddHandler 刷新计时器.Tick, AddressOf 刷新计时器_Tick
        AddHandler 性能计数器刷新计时器.Tick, AddressOf 性能计数器刷新计时器_Tick
        刷新计时器.Start()
        刷新当前任务(forceReload:=True)
        刷新任务性能计数器()
    End Sub

    Private Sub 任务日志窗口_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        ModernTextBox1.ScrollToBottom()
    End Sub

    Private Sub 任务日志窗口_Disposed(sender As Object, e As EventArgs) Handles MyBase.Disposed
        刷新计时器.Dispose()
        性能计数器刷新计时器.Dispose()
        释放当前性能计数器()
    End Sub

    Private Sub 刷新计时器_Tick(sender As Object, e As EventArgs)
        刷新当前任务()
    End Sub

    Private Sub 日志类型已更改(sender As Object, e As EventArgs)
        刷新当前任务(forceReload:=True)
    End Sub

    Private Sub 刷新当前任务(Optional forceReload As Boolean = False)
        Dim task = 编码队列_v6.根据ID获取任务(当前任务ID)
        If task Is Nothing Then
            Text = "任务日志 - 任务已移除"
            ModernTextBox1.Clear()
            MCB_显示模式.Enabled = False
            刷新计时器.Stop()
            性能计数器刷新计时器.Stop()
            释放当前性能计数器()
            MB_任务性能计数器.Text = "当前任务没有活动进程"
            Return
        End If
        Dim title = "任务日志 - " & 获取任务显示名称(task)
        If task.恢复进程仍在运行 Then title &= "（恢复的进程仍在运行）"
        If Text <> title Then Text = title

        Dim mode = CType(MCB_显示模式.SelectedIndex, 编码任务日志显示模式_v6)
        Dim stage = If(task.当前步骤?.显示名称, "")
        If mode = 编码任务日志显示模式_v6.当前阶段输出 AndAlso 当前阶段名 <> stage Then
            forceReload = True
        End If
        当前阶段名 = stage

        If forceReload Then 日志读取位置 = Nothing
        Dim reload As Boolean
        Dim lines = task.读取新增日志(mode, stage, 日志读取位置, reload)
        If forceReload OrElse reload OrElse lines.Length > 0 Then
            If forceReload OrElse reload Then
                ModernTextBox1.Text = String.Join(vbCrLf, lines)
            Else
                For Each line In lines
                    If Not line.Contains(vbCr) AndAlso Not line.Contains(vbLf) Then
                        ModernTextBox1.AppendLine(line)
                        Continue For
                    End If
                    Using reader As New IO.StringReader(line)
                        Dim part = reader.ReadLine()
                        While part IsNot Nothing
                            ModernTextBox1.AppendLine(part)
                            part = reader.ReadLine()
                        End While
                    End Using
                Next
            End If
            If ModernCheckBox1.Checked Then ModernTextBox1.ScrollToBottom()
        End If
    End Sub

    Private Sub 自动滚动已更改(sender As Object, e As EventArgs) Handles ModernCheckBox1.CheckedChanged
        If ModernCheckBox1.Checked Then ModernTextBox1.ScrollToBottom()
    End Sub

    Private Sub 复制当前日志(sender As Object, e As EventArgs) Handles MB_复制当前视图.Click
        Dim log = ModernTextBox1.Text
        If Not String.IsNullOrWhiteSpace(log) Then Clipboard.SetText(log)
    End Sub

    Private Sub 应用任务性能计数器可见性()
        Dim visible = 设置_v6.实例对象.任务日志性能计数器 = 0
        Panel2.Visible = visible
        If visible AndAlso 当前任务ID <> "" Then
            If Not 性能计数器刷新计时器.Enabled Then 性能计数器刷新计时器.Start()
        Else
            性能计数器刷新计时器.Stop()
            释放当前性能计数器()
            MB_任务性能计数器.Text = If(visible, "当前任务没有活动进程", "")
        End If
    End Sub

    Private Sub 性能计数器刷新计时器_Tick(sender As Object, e As EventArgs)
        刷新任务性能计数器()
    End Sub

    Private Sub 刷新任务性能计数器()
        更新任务性能计数器(编码队列_v6.根据ID获取任务(当前任务ID))
    End Sub

    Private Sub 更新任务性能计数器(task As 编码任务_v6)
        应用任务性能计数器可见性()
        If Not Panel2.Visible Then Exit Sub

        Dim processId = If(task Is Nothing, 0, task.当前进程ID)
        If processId <= 0 Then
            释放当前性能计数器()
            MB_任务性能计数器.Text = "当前任务没有活动进程"
            Exit Sub
        End If

        If 当前性能计数器 Is Nothing OrElse 当前性能计数器进程ID <> processId Then
            释放当前性能计数器()
            Try
                当前性能计数器 = LakeUI.MainAppUsageCounter.Start(processId, True)
                当前性能计数器进程ID = processId
            Catch ex As Exception
                当前性能计数器 = Nothing
                当前性能计数器进程ID = 0
                MB_任务性能计数器.Text = "任务性能计数器不可用"
                Exit Sub
            End Try
        End If

        Try
            Dim snapshot = 当前性能计数器.GetSnapshot(True)
            MB_任务性能计数器.Text = $"CPU {snapshot.CpuUsagePercent:F1}%   |   RAM {snapshot.ActivePrivateWorkingSetBytes / 1024 / 1024:F0}M / {snapshot.CommitSizeBytes / 1024 / 1024:F0}M   |   GPU {snapshot.GpuUsagePercent:F1}% {snapshot.GpuDedicatedMemoryBytes / 1024 / 1024:F0}M + {snapshot.GpuSharedMemoryBytes / 1024 / 1024:F0}M"
        Catch
            释放当前性能计数器()
            MB_任务性能计数器.Text = "当前任务没有活动进程"
        End Try
    End Sub

    Private Sub 释放当前性能计数器()
        If 当前性能计数器 IsNot Nothing Then
            Try
                当前性能计数器.Dispose()
            Catch
            End Try
        End If
        当前性能计数器 = Nothing
        当前性能计数器进程ID = 0
    End Sub

    Private Shared Function 获取任务显示名称(task As 编码任务_v6) As String
        If task Is Nothing Then Return ""
        If task.任务名称 <> "" Then Return task.任务名称
        Return IO.Path.GetFileName(task.输入文件)
    End Function

End Class
