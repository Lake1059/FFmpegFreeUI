Public Class Form_v6_编码队列_任务日志
    Private Shared ReadOnly 任务窗口 As New 编码队列任务窗口组_v6(Of Form_v6_编码队列_任务日志)(
        Function(task) New Form_v6_编码队列_任务日志(task))

    Private ReadOnly 当前任务ID As String
    Private ReadOnly 刷新计时器 As New Timer With {.Interval = 500}
    Private ReadOnly 性能计数器刷新计时器 As New Timer With {.Interval = 1000}
    Private 已读进度日志版本 As Long
    Private 进度日志文本 As String = ""
    Private 上次状态文本 As String
    Private 当前性能计数器 As LakeUI.MainAppUsageCounter
    Private 当前性能计数器进程ID As Integer

    Public Sub New()
        Me.New(Nothing)
    End Sub

    Private Sub New(task As 编码任务_v6)
        InitializeComponent()
        当前任务ID = If(task?.ID, "")
    End Sub

    Friend Shared Sub 打开或激活(owner As Form, tasks As IEnumerable(Of 编码任务_v6))
        任务窗口.打开或激活(owner, tasks)
    End Sub

    Public Shared Sub 刷新任务性能计数器设置()
        For Each window In 任务窗口.获取已打开窗口()
            If Not window.IsDisposed Then window.刷新任务性能计数器()
        Next
    End Sub

    Private Sub 任务状态窗口_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Icon = FormMain_v6.Icon
        SetControlFont(设置_v6.实例对象.字体, Me, , True)
        If FormMain_v6.ThisIsYourWindow1.AttachedForms.Count > 0 Then
            FormMain_v6.ThisIsYourWindow1.Attach(Me)
            ModernPanel1.BackColor = Color.Transparent
            ModernPanel1.BackColor1 = Color.Transparent
        End If
        AddHandler 刷新计时器.Tick, AddressOf 刷新计时器_Tick
        AddHandler 性能计数器刷新计时器.Tick, AddressOf 性能计数器刷新计时器_Tick
        刷新计时器.Start()
        刷新当前任务()
        刷新任务性能计数器()
    End Sub

    Private Sub 任务状态窗口_Disposed(sender As Object, e As EventArgs) Handles MyBase.Disposed
        刷新计时器.Dispose()
        性能计数器刷新计时器.Dispose()
        释放当前性能计数器()
    End Sub

    Private Sub 刷新计时器_Tick(sender As Object, e As EventArgs)
        刷新当前任务()
    End Sub

    Private Sub 刷新当前任务()
        Dim task = 编码队列_v6.根据ID获取任务(当前任务ID)
        If task Is Nothing Then
            进度日志文本 = ""
            ModernTextBox1.Text = "任务已移除"
            刷新计时器.Stop()
            性能计数器刷新计时器.Stop()
            释放当前性能计数器()
            MB_任务性能计数器.Text = "当前任务没有活动进程"
            Return
        End If
        Dim title = "任务状态 - " & 获取任务显示名称(task)
        If Text <> title Then Text = title
        Dim progress = task.进度
        Dim stage = If(task.当前步骤?.显示名称, progress?.当前阶段)
        Dim details = $"状态：{task.状态}{vbCrLf}阶段：{stage}{vbCrLf}进度：{progress?.进度文本}{vbCrLf}耗时：{编码进度_v6.格式化秒(task.总耗时.TotalSeconds)}"
        If task.恢复进程仍在运行 Then details &= vbCrLf & "恢复的进程仍在运行"
        Dim updatedLog = task.读取更新的进度日志(已读进度日志版本)
        If updatedLog Is Nothing AndAlso 上次状态文本 = details Then Return
        上次状态文本 = details
        If updatedLog IsNot Nothing Then 进度日志文本 = updatedLog
        If 进度日志文本.Length > 0 Then details &= vbCrLf & vbCrLf & "进度日志" & vbCrLf & 进度日志文本
        ModernTextBox1.Text = details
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
