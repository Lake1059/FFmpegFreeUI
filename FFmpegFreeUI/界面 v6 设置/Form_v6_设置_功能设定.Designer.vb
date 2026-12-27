<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form_v6_设置_功能设定
    Inherits System.Windows.Forms.Form

    'Form 重写 Dispose，以清理组件列表。
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Windows 窗体设计器所必需的
    Private components As System.ComponentModel.IContainer

    '注意: 以下过程是 Windows 窗体设计器所必需的
    '可以使用 Windows 窗体设计器修改它。
    '不要使用代码编辑器修改它。
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        ModernPanel1 = New LakeUI.ModernPanel()
        Panel6 = New LakeUI.ModernPanel()
        MCB_编码队列刷新速度 = New LakeUI.ModernComboBox()
        Panel5 = New LakeUI.ModernPanel()
        MCB_在日志窗口显示性能计数器 = New LakeUI.ModernCheckBox()
        MCB_在任务底部显示最新日志 = New LakeUI.ModernCheckBox()
        MCB_进度日志保留等级 = New LakeUI.ModernComboBox()
        Panel4 = New LakeUI.ModernPanel()
        MCB_自动删除报废MP4到回收站 = New LakeUI.ModernCheckBox()
        MCB_任务名称混淆 = New LakeUI.ModernComboBox()
        Panel3 = New LakeUI.ModernPanel()
        ETB_自动开始任务数量 = New LakeUI.ExcellentTrackBar()
        HtmlColorLabel4 = New LakeUI.HtmlColorLabel()
        Panel1 = New LakeUI.ModernPanel()
        MCB_提示音 = New LakeUI.ModernCheckBox()
        MCB_有任务时系统状态 = New LakeUI.ModernComboBox()
        ModernPanel1.SuspendLayout()
        Panel6.SuspendLayout()
        Panel5.SuspendLayout()
        Panel4.SuspendLayout()
        Panel3.SuspendLayout()
        Panel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' ModernPanel1
        ' 
        ModernPanel1.BackColor = Color.Transparent
        ModernPanel1.BackColor1 = Color.Transparent
        ModernPanel1.BorderSize = 0
        ModernPanel1.Controls.Add(Panel6)
        ModernPanel1.Controls.Add(Panel5)
        ModernPanel1.Controls.Add(Panel4)
        ModernPanel1.Controls.Add(Panel3)
        ModernPanel1.Controls.Add(Panel1)
        ModernPanel1.Dock = DockStyle.Fill
        ModernPanel1.Location = New Point(0, 0)
        ModernPanel1.Name = "ModernPanel1"
        ModernPanel1.Padding = New Padding(20)
        ModernPanel1.ScrollBarMode = LakeUI.ModernPanel.ScrollMode.Vertical
        ModernPanel1.Size = New Size(742, 651)
        ModernPanel1.TabIndex = 2
        ' 
        ' Panel6
        ' 
        Panel6.BackColor = Color.Transparent
        Panel6.BackColor1 = Color.Transparent
        Panel6.BorderSize = 0
        Panel6.Controls.Add(MCB_编码队列刷新速度)
        Panel6.Dock = DockStyle.Top
        Panel6.Location = New Point(20, 188)
        Panel6.Name = "Panel6"
        Panel6.Padding = New Padding(0, 0, 0, 10)
        Panel6.Size = New Size(702, 42)
        Panel6.TabIndex = 23
        ' 
        ' MCB_编码队列刷新速度
        ' 
        MCB_编码队列刷新速度.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_编码队列刷新速度.BorderRadius = 10
        MCB_编码队列刷新速度.BorderSize = 0
        MCB_编码队列刷新速度.Dock = DockStyle.Left
        MCB_编码队列刷新速度.DropDownBackdropBlurPasses = 2
        MCB_编码队列刷新速度.DropDownBackdropBlurRadius = 30
        MCB_编码队列刷新速度.DropDownBackdropMode = LakeUI.PopupBackdropMode.Auto
        MCB_编码队列刷新速度.DropDownHoverColor = Color.FromArgb(CByte(20), CByte(220), CByte(220), CByte(220))
        MCB_编码队列刷新速度.DropDownMode = LakeUI.ModernComboBox.DropDownDisplayMode.Overlay
        MCB_编码队列刷新速度.DropDownPadding = New Padding(10)
        MCB_编码队列刷新速度.DropDownSelectedColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_编码队列刷新速度.DropDownSelectedForeColor = Color.White
        MCB_编码队列刷新速度.HoverBackColor1 = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        MCB_编码队列刷新速度.Items.Add("极快速度（200ms）")
        MCB_编码队列刷新速度.Items.Add("较快速度（500ms）")
        MCB_编码队列刷新速度.Items.Add("默认速度（1s）")
        MCB_编码队列刷新速度.Items.Add("较慢速度（2s）")
        MCB_编码队列刷新速度.Items.Add("极慢速度（3s）")
        MCB_编码队列刷新速度.Location = New Point(0, 0)
        MCB_编码队列刷新速度.Margin = New Padding(2)
        MCB_编码队列刷新速度.Name = "MCB_编码队列刷新速度"
        MCB_编码队列刷新速度.Padding = New Padding(10, 0, 10, 0)
        MCB_编码队列刷新速度.PrefixForeColor = Color.Orange
        MCB_编码队列刷新速度.PrefixGap = 10
        MCB_编码队列刷新速度.PrefixText = "编码队列刷新速度"
        MCB_编码队列刷新速度.SelectionColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_编码队列刷新速度.Size = New Size(300, 32)
        MCB_编码队列刷新速度.TabIndex = 2
        MCB_编码队列刷新速度.ToolTipGap = -1
        MCB_编码队列刷新速度.ToolTipMaxWidth = 350
        MCB_编码队列刷新速度.ToolTipPadding = New Padding(15)
        MCB_编码队列刷新速度.WaterTextForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        ' 
        ' Panel5
        ' 
        Panel5.BackColor = Color.Transparent
        Panel5.BackColor1 = Color.Transparent
        Panel5.BorderSize = 0
        Panel5.Controls.Add(MCB_在日志窗口显示性能计数器)
        Panel5.Controls.Add(MCB_在任务底部显示最新日志)
        Panel5.Controls.Add(MCB_进度日志保留等级)
        Panel5.Dock = DockStyle.Top
        Panel5.Location = New Point(20, 146)
        Panel5.Name = "Panel5"
        Panel5.Padding = New Padding(0, 0, 0, 10)
        Panel5.Size = New Size(702, 42)
        Panel5.TabIndex = 21
        ' 
        ' MCB_在日志窗口显示性能计数器
        ' 
        MCB_在日志窗口显示性能计数器.AutoSize = True
        MCB_在日志窗口显示性能计数器.BoxBorderRadius = 5
        MCB_在日志窗口显示性能计数器.BoxBorderSize = 0
        MCB_在日志窗口显示性能计数器.BoxCheckedBackColor = Color.OliveDrab
        MCB_在日志窗口显示性能计数器.BoxInnerPadding = 6
        MCB_在日志窗口显示性能计数器.BoxSize = 22
        MCB_在日志窗口显示性能计数器.BoxTextSpacing = 10
        MCB_在日志窗口显示性能计数器.BoxUncheckedBackColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_在日志窗口显示性能计数器.Dock = DockStyle.Left
        MCB_在日志窗口显示性能计数器.Location = New Point(389, 0)
        MCB_在日志窗口显示性能计数器.Name = "MCB_在日志窗口显示性能计数器"
        MCB_在日志窗口显示性能计数器.Padding = New Padding(10, 0, 0, 0)
        MCB_在日志窗口显示性能计数器.Size = New Size(202, 32)
        MCB_在日志窗口显示性能计数器.TabIndex = 16
        MCB_在日志窗口显示性能计数器.Text = "在日志窗口显示性能计数器"
        ' 
        ' MCB_在任务底部显示最新日志
        ' 
        MCB_在任务底部显示最新日志.AutoSize = True
        MCB_在任务底部显示最新日志.BoxBorderRadius = 5
        MCB_在任务底部显示最新日志.BoxBorderSize = 0
        MCB_在任务底部显示最新日志.BoxCheckedBackColor = Color.OliveDrab
        MCB_在任务底部显示最新日志.BoxInnerPadding = 6
        MCB_在任务底部显示最新日志.BoxSize = 22
        MCB_在任务底部显示最新日志.BoxTextSpacing = 10
        MCB_在任务底部显示最新日志.BoxUncheckedBackColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_在任务底部显示最新日志.Dock = DockStyle.Left
        MCB_在任务底部显示最新日志.Location = New Point(200, 0)
        MCB_在任务底部显示最新日志.Name = "MCB_在任务底部显示最新日志"
        MCB_在任务底部显示最新日志.Padding = New Padding(10, 0, 0, 0)
        MCB_在任务底部显示最新日志.Size = New Size(189, 32)
        MCB_在任务底部显示最新日志.TabIndex = 15
        MCB_在任务底部显示最新日志.Text = "在任务底部显示最新日志"
        ' 
        ' MCB_进度日志保留等级
        ' 
        MCB_进度日志保留等级.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_进度日志保留等级.BorderRadius = 10
        MCB_进度日志保留等级.BorderSize = 0
        MCB_进度日志保留等级.Dock = DockStyle.Left
        MCB_进度日志保留等级.DropDownBackdropBlurPasses = 2
        MCB_进度日志保留等级.DropDownBackdropBlurRadius = 30
        MCB_进度日志保留等级.DropDownBackdropMode = LakeUI.PopupBackdropMode.Auto
        MCB_进度日志保留等级.DropDownHoverColor = Color.FromArgb(CByte(20), CByte(220), CByte(220), CByte(220))
        MCB_进度日志保留等级.DropDownMode = LakeUI.ModernComboBox.DropDownDisplayMode.Overlay
        MCB_进度日志保留等级.DropDownPadding = New Padding(10)
        MCB_进度日志保留等级.DropDownSelectedColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_进度日志保留等级.DropDownSelectedForeColor = Color.White
        MCB_进度日志保留等级.HoverBackColor1 = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        MCB_进度日志保留等级.Items.Add("关闭")
        MCB_进度日志保留等级.Items.Add("100条")
        MCB_进度日志保留等级.Items.Add("200条")
        MCB_进度日志保留等级.Items.Add("300条")
        MCB_进度日志保留等级.Location = New Point(0, 0)
        MCB_进度日志保留等级.Margin = New Padding(2)
        MCB_进度日志保留等级.Name = "MCB_进度日志保留等级"
        MCB_进度日志保留等级.Padding = New Padding(10, 0, 10, 0)
        MCB_进度日志保留等级.PrefixForeColor = Color.Orange
        MCB_进度日志保留等级.PrefixGap = 10
        MCB_进度日志保留等级.PrefixText = "任务日志保留"
        MCB_进度日志保留等级.SelectionColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_进度日志保留等级.Size = New Size(200, 32)
        MCB_进度日志保留等级.TabIndex = 1
        MCB_进度日志保留等级.ToolTipGap = -1
        MCB_进度日志保留等级.ToolTipMaxWidth = 350
        MCB_进度日志保留等级.ToolTipPadding = New Padding(15)
        MCB_进度日志保留等级.WaterTextForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        ' 
        ' Panel4
        ' 
        Panel4.BackColor = Color.Transparent
        Panel4.BackColor1 = Color.Transparent
        Panel4.BorderSize = 0
        Panel4.Controls.Add(MCB_自动删除报废MP4到回收站)
        Panel4.Controls.Add(MCB_任务名称混淆)
        Panel4.Dock = DockStyle.Top
        Panel4.Location = New Point(20, 104)
        Panel4.Name = "Panel4"
        Panel4.Padding = New Padding(0, 0, 0, 10)
        Panel4.Size = New Size(702, 42)
        Panel4.TabIndex = 19
        ' 
        ' MCB_自动删除报废MP4到回收站
        ' 
        MCB_自动删除报废MP4到回收站.AutoSize = True
        MCB_自动删除报废MP4到回收站.BoxBorderRadius = 5
        MCB_自动删除报废MP4到回收站.BoxBorderSize = 0
        MCB_自动删除报废MP4到回收站.BoxCheckedBackColor = Color.OliveDrab
        MCB_自动删除报废MP4到回收站.BoxInnerPadding = 6
        MCB_自动删除报废MP4到回收站.BoxSize = 22
        MCB_自动删除报废MP4到回收站.BoxTextSpacing = 10
        MCB_自动删除报废MP4到回收站.BoxUncheckedBackColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_自动删除报废MP4到回收站.Dock = DockStyle.Left
        MCB_自动删除报废MP4到回收站.Location = New Point(300, 0)
        MCB_自动删除报废MP4到回收站.Name = "MCB_自动删除报废MP4到回收站"
        MCB_自动删除报废MP4到回收站.Padding = New Padding(10, 0, 0, 0)
        MCB_自动删除报废MP4到回收站.Size = New Size(213, 32)
        MCB_自动删除报废MP4到回收站.TabIndex = 14
        MCB_自动删除报废MP4到回收站.Text = "自动删除报废 MP4 到回收站"
        ' 
        ' MCB_任务名称混淆
        ' 
        MCB_任务名称混淆.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_任务名称混淆.BorderRadius = 10
        MCB_任务名称混淆.BorderSize = 0
        MCB_任务名称混淆.Dock = DockStyle.Left
        MCB_任务名称混淆.DropDownBackdropBlurPasses = 2
        MCB_任务名称混淆.DropDownBackdropBlurRadius = 30
        MCB_任务名称混淆.DropDownBackdropMode = LakeUI.PopupBackdropMode.Auto
        MCB_任务名称混淆.DropDownHoverColor = Color.FromArgb(CByte(20), CByte(220), CByte(220), CByte(220))
        MCB_任务名称混淆.DropDownMode = LakeUI.ModernComboBox.DropDownDisplayMode.Overlay
        MCB_任务名称混淆.DropDownPadding = New Padding(10)
        MCB_任务名称混淆.DropDownSelectedColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_任务名称混淆.DropDownSelectedForeColor = Color.White
        MCB_任务名称混淆.HoverBackColor1 = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        MCB_任务名称混淆.Items.Add("默认")
        MCB_任务名称混淆.Items.Add("我请来了喵喵星神")
        MCB_任务名称混淆.Items.Add("华强买瓜宇宙")
        MCB_任务名称混淆.Location = New Point(0, 0)
        MCB_任务名称混淆.Margin = New Padding(2)
        MCB_任务名称混淆.Name = "MCB_任务名称混淆"
        MCB_任务名称混淆.Padding = New Padding(10, 0, 10, 0)
        MCB_任务名称混淆.PrefixForeColor = Color.Orange
        MCB_任务名称混淆.PrefixGap = 10
        MCB_任务名称混淆.PrefixText = "掩盖任务名称"
        MCB_任务名称混淆.SelectionColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_任务名称混淆.Size = New Size(300, 32)
        MCB_任务名称混淆.TabIndex = 1
        MCB_任务名称混淆.ToolTipGap = -1
        MCB_任务名称混淆.ToolTipMaxWidth = 350
        MCB_任务名称混淆.ToolTipPadding = New Padding(15)
        MCB_任务名称混淆.WaterTextForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        ' 
        ' Panel3
        ' 
        Panel3.BackColor = Color.Transparent
        Panel3.BackColor1 = Color.Transparent
        Panel3.BorderSize = 0
        Panel3.Controls.Add(ETB_自动开始任务数量)
        Panel3.Controls.Add(HtmlColorLabel4)
        Panel3.Dock = DockStyle.Top
        Panel3.Location = New Point(20, 62)
        Panel3.Name = "Panel3"
        Panel3.Padding = New Padding(0, 0, 0, 10)
        Panel3.Size = New Size(702, 42)
        Panel3.TabIndex = 17
        ' 
        ' ETB_自动开始任务数量
        ' 
        ETB_自动开始任务数量.BackColor = Color.Transparent
        ETB_自动开始任务数量.Dock = DockStyle.Left
        ETB_自动开始任务数量.LabelColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        ETB_自动开始任务数量.LabelLineColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        ETB_自动开始任务数量.LabelLineLength = 20
        ETB_自动开始任务数量.LargeChange = 1R
        ETB_自动开始任务数量.Location = New Point(200, 0)
        ETB_自动开始任务数量.Margin = New Padding(2)
        ETB_自动开始任务数量.Maximum = 10R
        ETB_自动开始任务数量.Name = "ETB_自动开始任务数量"
        ETB_自动开始任务数量.Size = New Size(400, 32)
        ETB_自动开始任务数量.TabIndex = 21
        ETB_自动开始任务数量.ThumbBorderWidth = 0
        ETB_自动开始任务数量.ThumbColor = Color.IndianRed
        ETB_自动开始任务数量.ThumbHeight = 28
        ETB_自动开始任务数量.ThumbTextDecimalPlaces = 0
        ETB_自动开始任务数量.ThumbTextMode = LakeUI.ExcellentTrackBar.ThumbTextModeEnum.Value
        ETB_自动开始任务数量.ThumbWidth = 38
        ETB_自动开始任务数量.TrackColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        ETB_自动开始任务数量.TrackFillColor = Color.Transparent
        ' 
        ' HtmlColorLabel4
        ' 
        HtmlColorLabel4.AutoSizeMode = AutoSizeMode.GrowAndShrink
        HtmlColorLabel4.Dock = DockStyle.Left
        HtmlColorLabel4.Location = New Point(0, 0)
        HtmlColorLabel4.Margin = New Padding(2)
        HtmlColorLabel4.Name = "HtmlColorLabel4"
        HtmlColorLabel4.Padding = New Padding(0, 0, 10, 0)
        HtmlColorLabel4.Size = New Size(200, 32)
        HtmlColorLabel4.TabIndex = 20
        HtmlColorLabel4.Text = "自动开始任务数量（0 关闭）"
        HtmlColorLabel4.TextAlign = LakeUI.HtmlColorLabel.TextAlignEnum.MiddleLeft
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.Transparent
        Panel1.BackColor1 = Color.Transparent
        Panel1.BorderSize = 0
        Panel1.Controls.Add(MCB_提示音)
        Panel1.Controls.Add(MCB_有任务时系统状态)
        Panel1.Dock = DockStyle.Top
        Panel1.Location = New Point(20, 20)
        Panel1.Name = "Panel1"
        Panel1.Padding = New Padding(0, 0, 0, 10)
        Panel1.Size = New Size(702, 42)
        Panel1.TabIndex = 15
        ' 
        ' MCB_提示音
        ' 
        MCB_提示音.AutoSize = True
        MCB_提示音.BoxBorderRadius = 5
        MCB_提示音.BoxBorderSize = 0
        MCB_提示音.BoxCheckedBackColor = Color.OliveDrab
        MCB_提示音.BoxInnerPadding = 6
        MCB_提示音.BoxSize = 22
        MCB_提示音.BoxTextSpacing = 10
        MCB_提示音.BoxUncheckedBackColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_提示音.Dock = DockStyle.Left
        MCB_提示音.Location = New Point(300, 0)
        MCB_提示音.Name = "MCB_提示音"
        MCB_提示音.Padding = New Padding(10, 0, 0, 0)
        MCB_提示音.Size = New Size(82, 32)
        MCB_提示音.TabIndex = 13
        MCB_提示音.Text = "提示音"
        ' 
        ' MCB_有任务时系统状态
        ' 
        MCB_有任务时系统状态.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_有任务时系统状态.BorderRadius = 10
        MCB_有任务时系统状态.BorderSize = 0
        MCB_有任务时系统状态.Dock = DockStyle.Left
        MCB_有任务时系统状态.DropDownBackdropBlurPasses = 2
        MCB_有任务时系统状态.DropDownBackdropBlurRadius = 30
        MCB_有任务时系统状态.DropDownBackdropMode = LakeUI.PopupBackdropMode.Auto
        MCB_有任务时系统状态.DropDownHoverColor = Color.FromArgb(CByte(20), CByte(220), CByte(220), CByte(220))
        MCB_有任务时系统状态.DropDownMode = LakeUI.ModernComboBox.DropDownDisplayMode.Overlay
        MCB_有任务时系统状态.DropDownPadding = New Padding(10)
        MCB_有任务时系统状态.DropDownSelectedColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_有任务时系统状态.DropDownSelectedForeColor = Color.White
        MCB_有任务时系统状态.HoverBackColor1 = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        MCB_有任务时系统状态.Items.Add("阻止系统休眠 (默认)")
        MCB_有任务时系统状态.Items.Add("阻止显示器超时关闭")
        MCB_有任务时系统状态.Items.Add("默认状态 (不推荐)")
        MCB_有任务时系统状态.Location = New Point(0, 0)
        MCB_有任务时系统状态.Margin = New Padding(2)
        MCB_有任务时系统状态.Name = "MCB_有任务时系统状态"
        MCB_有任务时系统状态.Padding = New Padding(10, 0, 10, 0)
        MCB_有任务时系统状态.PrefixForeColor = Color.Orange
        MCB_有任务时系统状态.PrefixGap = 10
        MCB_有任务时系统状态.PrefixText = "有任务时系统状态"
        MCB_有任务时系统状态.SelectionColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_有任务时系统状态.Size = New Size(300, 32)
        MCB_有任务时系统状态.TabIndex = 0
        MCB_有任务时系统状态.ToolTipGap = -1
        MCB_有任务时系统状态.ToolTipMaxWidth = 350
        MCB_有任务时系统状态.ToolTipPadding = New Padding(15)
        MCB_有任务时系统状态.WaterTextForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        ' 
        ' Form_v6_设置_功能设定
        ' 
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.FromArgb(CByte(24), CByte(24), CByte(24))
        ClientSize = New Size(742, 651)
        Controls.Add(ModernPanel1)
        Font = New Font("Microsoft YaHei UI", 10F)
        ForeColor = Color.Silver
        Name = "Form_v6_设置_功能设定"
        Text = "Form_v6_设置_功能设定"
        ModernPanel1.ResumeLayout(False)
        Panel6.ResumeLayout(False)
        Panel5.ResumeLayout(False)
        Panel5.PerformLayout()
        Panel4.ResumeLayout(False)
        Panel4.PerformLayout()
        Panel3.ResumeLayout(False)
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents ModernPanel1 As LakeUI.ModernPanel
    Friend WithEvents Panel3 As LakeUI.ModernPanel
    Friend WithEvents Panel1 As LakeUI.ModernPanel
    Friend WithEvents MCB_有任务时系统状态 As LakeUI.ModernComboBox
    Friend WithEvents Panel6 As LakeUI.ModernPanel
    Friend WithEvents Panel5 As LakeUI.ModernPanel
    Friend WithEvents Panel4 As LakeUI.ModernPanel
    Friend WithEvents MCB_提示音 As LakeUI.ModernCheckBox
    Friend WithEvents HtmlColorLabel4 As LakeUI.HtmlColorLabel
    Friend WithEvents ETB_自动开始任务数量 As LakeUI.ExcellentTrackBar
    Friend WithEvents MCB_任务名称混淆 As LakeUI.ModernComboBox
    Friend WithEvents MCB_自动删除报废MP4到回收站 As LakeUI.ModernCheckBox
    Friend WithEvents MCB_进度日志保留等级 As LakeUI.ModernComboBox
    Friend WithEvents MCB_在日志窗口显示性能计数器 As LakeUI.ModernCheckBox
    Friend WithEvents MCB_在任务底部显示最新日志 As LakeUI.ModernCheckBox
    Friend WithEvents MCB_编码队列刷新速度 As LakeUI.ModernComboBox
End Class
