Imports System.Globalization
Imports LakeUI

Partial Public Class Form_v6_集成工具_质量评测
    Private Shared ReadOnly 默认上限 As String() = {"0.1", "0.001", "0.1", "0.1"}
    Private ReadOnly 阈值框 As New Dictionary(Of 指标类型, ModernTextBox)
    Private ReadOnly 抽样项目 As New HashSet(Of 指标类型)
    Private ReadOnly 横线 As New Dictionary(Of 指标类型, ExcellentProgressBar)
    Private ReadOnly 上限标签 As New HtmlColorLabel With {.Name = "上限标签", .TextAlign = HtmlColorLabel.TextAlignEnum.MiddleRight}
    Private ReadOnly 去头尾 As New ModernCheckBox With {.Name = "MCB_掐头去尾", .Text = "掐头去尾"}
    Private ReadOnly 去极值 As New ModernCheckBox With {.Name = "MCB_去极值", .Text = "去除最高、最低各 5%"}
    Private ReadOnly 头尾说明 As New 左侧说明标签(Me)
    Private ReadOnly 极值说明 As New 左侧说明标签(Me)
    Private 指标提示窗 As FloatingToolTipForm
    Private 正在同步选项 As Boolean = True
    Private 上次汇总方式 As String = "mean"
    Private 上次抽帧间隔 As String = "1"

    ' 保留 HtmlColorLabel 自带的说明图标。独立图标整块可悬停，交由 LakeUI 按左侧优先定位。
    Private NotInheritable Class 左侧说明标签
        Inherits HtmlColorLabel

        Private ReadOnly 页面 As Form_v6_集成工具_质量评测

        Public Sub New(owner As Form_v6_集成工具_质量评测)
            页面 = owner
        End Sub

        Protected Overrides Sub OnMouseMove(e As MouseEventArgs)
            ' 基类固定朝右弹窗，不能在此重复触发。
            页面.显示评测提示(Me, ToolTipText, PointToScreen(New Point(0, e.Y)), FloatingToolTipSide.Left)
        End Sub

        Protected Overrides Sub OnMouseLeave(e As EventArgs)
            MyBase.OnMouseLeave(e)
            页面.指标提示窗?.Hide()
        End Sub
    End Class

    Private Shared Function 选项标题(text As String) As String
        Return $"<span style=""font-size:11"">{text}</span>"
    End Function

    Private Sub 初始化评测选项()
        Panel3.SuspendLayout()
        HtmlColorLabel4.Dock = DockStyle.None
        HtmlColorLabel3.Text = 选项标题("片头时间戳")
        HtmlColorLabel2.Text = 选项标题("片尾时间戳")
        上限标签.Text = 选项标题("2SE 上限")
        上限标签.InfoIconSizeRatio = HtmlColorLabel4.InfoIconSizeRatio
        ' “目”的右侧字面留白比“限”和“戳”多约 2 个逻辑像素，两行图标仍共用同一右边界。
        上限标签.InfoIconTextGap = HtmlColorLabel4.InfoIconTextGap + 2
        上限标签.ToolTipText = "快速抽样（Fast）把评测区间分成许多小段，每段先随机取两帧，逐轮补抽未评过的帧。" & vbCrLf & vbCrLf &
            "2SE 是两倍标准误。评测值 ± 2SE 可近似表示全量成绩的 95% 置信区间。" & vbCrLf & vbCrLf &
            "每项在实际 2SE 小于自己的上限或已评完全部帧时停止。上限越小，通常需要的帧越多。填 0 表示逐帧评测。"
        Panel3.Controls.Add(上限标签)
        For Each metric In 全部指标
            Dim current = metric
            Dim box = 获取指标复选框(current)
            box.Dock = DockStyle.None
            box.AutoSize = False
            box.Padding = Padding.Empty
            Dim input As New ModernTextBox With {
                .Name = "MTB_2SE_" & current.ToString(), .Text = 默认上限(current),
                .BorderColor = MTB_片头时间戳.BorderColor, .BorderColorFocus = MTB_片头时间戳.BorderColorFocus,
                .BackColor1 = MTB_片头时间戳.BackColor1, .BorderRadius = MTB_片头时间戳.BorderRadius,
                .Padding = MTB_片头时间戳.Padding, .TabIndex = 20 + CInt(current)}
            阈值框.Add(current, input)
            Panel3.Controls.Add(input)
            ' 用同一框架的细进度条画横线，沿用对勾的帧率与时长。禁用子控件，让点击落在复选框上。
            Dim mark As New ExcellentProgressBar With {
                .Enabled = False, .Visible = False, .TabStop = False, .Padding = Padding.Empty,
                .DisabledOverlayColor = Color.Transparent, .BackColor1 = box.BoxCheckedBackColor,
                .TrackColor = Color.Transparent, .FillColor = box.CheckMarkColor, .BorderSize = 0,
                .BorderRadius = 1, .Minimum = 0, .Maximum = 100, .AnimationFPS = box.AnimationFPS}
            box.Controls.Add(mark)
            横线.Add(current, mark)
            AddHandler box.CheckedChanged, Sub() 切换评测状态(current)
            AddHandler box.MouseMove, Sub(sender, e) 显示指标说明(current, box.PointToScreen(e.Location))
            AddHandler box.MouseLeave, Sub() 指标提示窗?.Hide()
            AddHandler input.Leave, Sub()
                                        If 整理阈值(input) Then 选项已更改()
                                    End Sub
        Next
        For Each opt In {去头尾, 去极值}
            opt.AutoSize = False
            opt.Checked = True
            opt.ClickAnywhere = True
            opt.BoxSize = MCB_PSNR.BoxSize
            opt.BoxBorderSize = MCB_PSNR.BoxBorderSize
            opt.BoxBorderRadius = MCB_PSNR.BoxBorderRadius
            opt.BoxInnerPadding = MCB_PSNR.BoxInnerPadding
            opt.BoxTextSpacing = MCB_PSNR.BoxTextSpacing
            opt.BoxCheckedBackColor = MCB_PSNR.BoxCheckedBackColor
            opt.BoxUncheckedBackColor = MCB_PSNR.BoxUncheckedBackColor
            Panel3.Controls.Add(opt)
            AddHandler opt.CheckedChanged, Sub() 选项已更改()
        Next
        头尾说明.ToolTipText = "原片满 30 分钟时，开头和结尾各略过 5 分钟，并排除切点所在且短于 360 秒的关键帧组。片头、片尾独立判断，手填的一端直接按时间戳评测。取消勾选后，留空的一端保留到文件边界。"
        极值说明.ToolTipText = "原片满 10 分钟时，每项成绩分别按分数排序，去除最高和最低各 5% 的权重。全量和抽样均适用，不改变区间码率。"
        For Each helpLabel In {头尾说明, 极值说明}
            helpLabel.Text = " "
            helpLabel.TextAlign = HtmlColorLabel.TextAlignEnum.MiddleLeft
            helpLabel.InfoIconSizeRatio = HtmlColorLabel9.InfoIconSizeRatio
            helpLabel.InfoIconTextGap = 0
            Panel3.Controls.Add(helpLabel)
        Next
        AddHandler MTB_片头时间戳.TextChanged, Sub() 选项已更改()
        AddHandler MTB_片尾时间戳.TextChanged, Sub() 选项已更改()
        AddHandler Panel3.SizeChanged, Sub() 排列评测选项()
        For Each ctrl As Control In Panel2.Controls
            ctrl.Dock = DockStyle.None
        Next
        AddHandler Panel2.SizeChanged, Sub() 排列时间戳()
        排列时间戳()
        排列评测选项()
        Panel3.ResumeLayout()
    End Sub

    ' 时间戳与评测选项共用文字右边界和输入列，只有前两行在文字后放说明图标。
    Private Shared Function 评测标题布局(width As Integer) As (项目标题 As String, 文字宽度 As Integer, 输入起点 As Integer)
        If width < 450 Then Return ("评测项目", 76, 106)
        Return ("要评测的项目", 92, 130)
    End Function

    Private Sub 排列时间戳()
        Dim width = Panel2.ClientSize.Width
        Dim layout = 评测标题布局(width)
        Dim stack = width < 584
        Dim field = Math.Clamp(If(stack, width, width \ 2) - layout.输入起点, 150, 200)
        Panel2.Height = If(stack, 82, 42)
        HtmlColorLabel3.Bounds = New Rectangle(0, 10, layout.文字宽度, 32)
        MTB_片头时间戳.Bounds = New Rectangle(layout.输入起点, 10, field, 32)
        Dim x = If(stack, 0, layout.输入起点 + field)
        Dim y = If(stack, 50, 10)
        HtmlColorLabel2.Bounds = New Rectangle(x, y, layout.文字宽度, 32)
        MTB_片尾时间戳.Bounds = New Rectangle(x + layout.输入起点, y, field, 32)
    End Sub

    Private Sub 排列评测选项()
        Dim width = Panel3.ClientSize.Width
        Dim layout = 评测标题布局(width)
        Dim wrap = width < 705
        Dim start = layout.输入起点
        HtmlColorLabel4.Text = 选项标题(layout.项目标题)
        Const 说明图标宽度 As Integer = 14 ' 11 磅标题、0.8 倍图标的逻辑宽度，DPI 由 LakeUI 处理。
        Dim titleWidth = layout.文字宽度 + 上限标签.InfoIconTextGap + 说明图标宽度
        Dim cell = Math.Clamp((width - start - If(wrap, 0, 220)) \ 4, 72, 112)
        Panel3.Height = If(wrap, 122, 84)
        HtmlColorLabel4.Bounds = New Rectangle(0, 10, titleWidth, 32)
        上限标签.Bounds = New Rectangle(0, 50, titleWidth, 32)
        For Each metric In 全部指标
            Dim box = 获取指标复选框(metric)
            Dim x = start + cell * CInt(metric)
            box.Bounds = New Rectangle(x, 10, cell, 32)
            Dim inset = Math.Max(1, box.BoxInnerPadding - 1)
            Dim thickness = Math.Max(1, CInt(box.CheckMarkWidth))
            横线(metric).Bounds = New Rectangle(inset, (box.Height - thickness) \ 2, box.BoxSize - 2 * inset, thickness)
            阈值框(metric).Bounds = New Rectangle(x, 50, cell - 12, 32)
        Next
        Dim left = If(wrap, 0, start + cell * 4)
        Dim top = If(wrap, 88, 10)
        去头尾.Bounds = New Rectangle(left, top, 104, 32)
        头尾说明.Bounds = New Rectangle(left + 104, top, 30, 32)
        If wrap Then
            left += 156
        Else
            top += 40
        End If
        去极值.Bounds = New Rectangle(left, top, 185, 32)
        极值说明.Bounds = New Rectangle(left + 185, top, 30, 32)
    End Sub

    Private Sub 刷新评测配色() Handles Me.Shown
        For Each metric In 全部指标
            If 横线.ContainsKey(metric) Then 更新指标配色(metric)
        Next
    End Sub

    Private Sub 更新指标配色(metric As 指标类型)
        Dim box = 获取指标复选框(metric)
        Dim sample = 抽样项目.Contains(metric)
        ' 横线时 Checked 为 False。保持动画两端同色，直至下一次关闭才恢复未选底色。
        box.BoxUncheckedBackColor = If(sample OrElse box.Checked, box.BoxCheckedBackColor, 去头尾.BoxUncheckedBackColor)
        横线(metric).BackColor1 = box.BoxCheckedBackColor
        横线(metric).FillColor = box.CheckMarkColor
        Dim normal = MTB_片头时间戳.ForeColor
        阈值框(metric).ForeColor = If(sample, normal, Color.FromArgb(128, normal))
    End Sub

    Private Sub 更新指标外观(metric As 指标类型, animate As Boolean)
        Dim sample = 抽样项目.Contains(metric)
        Dim mark = 横线(metric)
        更新指标配色(metric)
        阈值框(metric).Enabled = sample
        mark.Visible = sample
        mark.AnimationDuration = If(sample AndAlso animate, 获取指标复选框(metric).AnimationDuration, 0)
        mark.Value = If(sample, mark.Maximum, mark.Minimum)
    End Sub

    Private Sub 恢复选项完成()
        上次汇总方式 = 获取下拉框文本(MCB_Pooling, "mean")
        上次抽帧间隔 = 获取下拉框文本(MCB_SubSample, "1")
        For Each metric In 全部指标
            Dim sample = 抽样项目.Contains(metric)
            If sample Then 获取指标复选框(metric).Checked = False
            更新指标外观(metric, False)
        Next
        刷新Vmaf附加状态()
        正在同步选项 = False
    End Sub

    Private Sub 切换评测状态(metric As 指标类型)
        If 正在同步选项 OrElse 正在评测 Then Return
        Dim box = 获取指标复选框(metric)
        正在同步选项 = True
        Try
            If 抽样项目.Remove(metric) Then
                box.Checked = True
                If metric = 指标类型.VMAF Then
                    MCB_Pooling.Text = 上次汇总方式
                    MCB_SubSample.Text = 上次抽帧间隔
                End If
            ElseIf box.Checked Then
                If metric = 指标类型.VMAF Then
                    上次汇总方式 = 获取下拉框文本(MCB_Pooling, "mean")
                    上次抽帧间隔 = 获取下拉框文本(MCB_SubSample, "1")
                End If
                抽样项目.Add(metric)
                box.Checked = False
            End If
            更新指标外观(metric, True)
            If metric = 指标类型.VMAF Then 刷新Vmaf附加状态()
            If 指标提示窗 IsNot Nothing AndAlso 指标提示窗.Visible Then 显示指标说明(metric, Cursor.Position)
        Finally
            正在同步选项 = False
        End Try
        选项已更改()
    End Sub

    Private Sub 刷新Vmaf附加状态()
        Dim locked = 抽样项目.Contains(指标类型.VMAF)
        If locked Then
            MCB_Pooling.SelectedIndex = 0
            MCB_SubSample.SelectedIndex = 0
        End If
        MCB_Pooling.Enabled = Not locked AndAlso Not 正在评测
        MCB_SubSample.Enabled = MCB_Pooling.Enabled
    End Sub

    Private Sub 选项已更改()
        If Not 正在同步选项 AndAlso Not 正在评测 Then 原视频路径已更改(Me, EventArgs.Empty)
    End Sub

    Private Shared Function 整理阈值(input As ModernTextBox) As Boolean
        Dim value As Double
        If Not Double.TryParse(input.Text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, value) OrElse
            Not Double.IsFinite(value) OrElse value < 0 Then Return False
        Dim formatted = 阈值文本(value)
        If Not Double.TryParse(formatted, NumberStyles.Float, CultureInfo.InvariantCulture, value) OrElse Not Double.IsFinite(value) Then Return False
        input.Text = formatted
        Return True
    End Function

    Private Sub 显示指标说明(metric As 指标类型, position As Point)
        If 正在评测 OrElse IsDisposed Then Return
        Dim message As String
        If 抽样项目.Contains(metric) Then
            message = $"目前对 {metric} 进行抽样评测。评测值 ± 2SE 是全量成绩的约 95% 置信区间。再次点击切换为全量评测，更准但更慢。"
        ElseIf 获取指标复选框(metric).Checked Then
            message = $"目前对 {metric} 进行全量评测。再次点击关闭 {metric} 评测。"
        Else
            message = $"目前不评测 {metric}。再次点击切换为抽样评测，通常更快。"
        End If
        显示评测提示(HtmlColorLabel9, message, position, FloatingToolTipSide.Right)
    End Sub

    Private Sub 显示评测提示(label As HtmlColorLabel, message As String, position As Point, side As FloatingToolTipSide)
        If 正在评测 OrElse IsDisposed OrElse String.IsNullOrEmpty(message) Then Return
        If 指标提示窗 Is Nothing OrElse 指标提示窗.IsDisposed Then 指标提示窗 = New FloatingToolTipForm(Me)
        Dim style As New FloatingToolTipStyle With {
            .Font = label.Font, .BackColor = label.ToolTipBackColor, .ForeColor = label.ToolTipForeColor,
            .BorderColor = label.ToolTipBorderColor, .BorderSize = label.ToolTipBorderSize,
            .BorderRadius = label.ToolTipBorderRadius, .Padding = label.ToolTipPadding, .MaxWidth = label.ToolTipMaxWidth}
        Dim gap = Math.Max(1, CInt(label.ToolTipGap * 获取Dpi比例()))
        position.Offset(gap, gap)
        指标提示窗.ShowTip(message, position, style, gap * 2, side)
    End Sub
End Class
