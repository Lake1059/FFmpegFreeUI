<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form_v6_参数面板_视频编码器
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form_v6_参数面板_视频编码器))
        ModernPanel1 = New LakeUI.ModernPanel()
        HCL_基准测试详情 = New LakeUI.HtmlColorLabel()
        ModernPanel2 = New LakeUI.ModernPanel()
        HCL_基准测试结果评价 = New LakeUI.HtmlColorLabel()
        MCB_选择分辨率以开始测试 = New LakeUI.ModernComboBox()
        HCL_当前配置显示 = New LakeUI.HtmlColorLabel()
        HCL_基准测试 = New LakeUI.HtmlColorLabel()
        ModernPanel3 = New LakeUI.ModernPanel()
        MCB_分段编码的输入要求 = New LakeUI.ModernComboBox()
        JustEmptyControl3 = New LakeUI.JustEmptyControl()
        MCB_分段编码的时长 = New LakeUI.ModernComboBox()
        HtmlColorLabel1 = New LakeUI.HtmlColorLabel()
        Panel5 = New LakeUI.ModernPanel()
        HCL_GPU编号说明 = New LakeUI.HtmlColorLabel()
        MTB_编码线程数 = New LakeUI.ModernTextBox()
        HCL_编码线程数说明 = New LakeUI.HtmlColorLabel()
        MTB_GPU编号 = New LakeUI.ModernTextBox()
        HCL_性能选项 = New LakeUI.HtmlColorLabel()
        Panel4 = New LakeUI.ModernPanel()
        HCL_场景优化 = New LakeUI.HtmlColorLabel()
        MCB_场景优化 = New LakeUI.ModernComboBox()
        Panel3 = New LakeUI.ModernPanel()
        HCL_配置文件 = New LakeUI.HtmlColorLabel()
        MCB_配置文件 = New LakeUI.ModernComboBox()
        Panel1 = New LakeUI.ModernPanel()
        HCL_编码预设 = New LakeUI.HtmlColorLabel()
        MCB_编码预设 = New LakeUI.ModernComboBox()
        HCL_编码器通用设置 = New LakeUI.HtmlColorLabel()
        Panel7 = New LakeUI.ModernPanel()
        MTB_图片编码器主要质量参数简短说明 = New LakeUI.ModernTextBox()
        MTB_图片编码器质量值 = New LakeUI.ModernTextBox()
        Panel2 = New LakeUI.ModernPanel()
        MCB_具体编码器 = New LakeUI.ModernComboBox()
        JustEmptyControl2 = New LakeUI.JustEmptyControl()
        MCB_视频编码器分类 = New LakeUI.ModernComboBox()
        JustEmptyControl1 = New LakeUI.JustEmptyControl()
        MCB_视频编码器类型 = New LakeUI.ModernComboBox()
        HCL_视频编码器 = New LakeUI.HtmlColorLabel()
        HCL_视频编码器2 = New LakeUI.HtmlColorLabel()
        ModernPanel1.SuspendLayout()
        ModernPanel2.SuspendLayout()
        ModernPanel3.SuspendLayout()
        Panel5.SuspendLayout()
        Panel4.SuspendLayout()
        Panel3.SuspendLayout()
        Panel1.SuspendLayout()
        Panel7.SuspendLayout()
        Panel2.SuspendLayout()
        SuspendLayout()
        ' 
        ' ModernPanel1
        ' 
        ModernPanel1.BackColor = Color.Transparent
        ModernPanel1.BackColor1 = Color.Transparent
        ModernPanel1.BorderSize = 0
        ModernPanel1.Controls.Add(HCL_基准测试详情)
        ModernPanel1.Controls.Add(ModernPanel2)
        ModernPanel1.Controls.Add(HCL_当前配置显示)
        ModernPanel1.Controls.Add(HCL_基准测试)
        ModernPanel1.Controls.Add(ModernPanel3)
        ModernPanel1.Controls.Add(HtmlColorLabel1)
        ModernPanel1.Controls.Add(Panel5)
        ModernPanel1.Controls.Add(HCL_性能选项)
        ModernPanel1.Controls.Add(Panel4)
        ModernPanel1.Controls.Add(Panel3)
        ModernPanel1.Controls.Add(Panel1)
        ModernPanel1.Controls.Add(HCL_编码器通用设置)
        ModernPanel1.Controls.Add(Panel7)
        ModernPanel1.Controls.Add(Panel2)
        ModernPanel1.Controls.Add(HCL_视频编码器)
        ModernPanel1.Controls.Add(HCL_视频编码器2)
        ModernPanel1.Dock = DockStyle.Fill
        ModernPanel1.Location = New Point(0, 0)
        ModernPanel1.Name = "ModernPanel1"
        ModernPanel1.Padding = New Padding(20)
        ModernPanel1.ScrollBarMode = LakeUI.ModernPanel.ScrollMode.Vertical
        ModernPanel1.Size = New Size(704, 684)
        ModernPanel1.TabIndex = 0
        ' 
        ' HCL_基准测试详情
        ' 
        HCL_基准测试详情.AutoSize = True
        HCL_基准测试详情.AutoSizeMode = AutoSizeMode.GrowAndShrink
        HCL_基准测试详情.Dock = DockStyle.Top
        HCL_基准测试详情.ForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        HCL_基准测试详情.Location = New Point(20, 595)
        HCL_基准测试详情.Margin = New Padding(2)
        HCL_基准测试详情.Name = "HCL_基准测试详情"
        HCL_基准测试详情.Padding = New Padding(0, 10, 0, 0)
        HCL_基准测试详情.Size = New Size(664, 27)
        HCL_基准测试详情.TabIndex = 18
        HCL_基准测试详情.Text = "基准测试详情"
        HCL_基准测试详情.Visible = False
        ' 
        ' ModernPanel2
        ' 
        ModernPanel2.BackColor = Color.Transparent
        ModernPanel2.BackColor1 = Color.Transparent
        ModernPanel2.BorderSize = 0
        ModernPanel2.Controls.Add(HCL_基准测试结果评价)
        ModernPanel2.Controls.Add(MCB_选择分辨率以开始测试)
        ModernPanel2.Dock = DockStyle.Top
        ModernPanel2.Location = New Point(20, 553)
        ModernPanel2.Name = "ModernPanel2"
        ModernPanel2.Padding = New Padding(0, 10, 0, 0)
        ModernPanel2.Size = New Size(664, 42)
        ModernPanel2.TabIndex = 17
        ' 
        ' HCL_基准测试结果评价
        ' 
        HCL_基准测试结果评价.AutoSizeMode = AutoSizeMode.GrowAndShrink
        HCL_基准测试结果评价.Dock = DockStyle.Fill
        HCL_基准测试结果评价.ForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        HCL_基准测试结果评价.Location = New Point(180, 10)
        HCL_基准测试结果评价.Margin = New Padding(2)
        HCL_基准测试结果评价.Name = "HCL_基准测试结果评价"
        HCL_基准测试结果评价.Padding = New Padding(10, 0, 0, 0)
        HCL_基准测试结果评价.Size = New Size(484, 32)
        HCL_基准测试结果评价.TabIndex = 2
        HCL_基准测试结果评价.Text = "<span style=""color:Silver"">结果评价</span>"
        HCL_基准测试结果评价.TextAlign = LakeUI.HtmlColorLabel.TextAlignEnum.MiddleLeft
        HCL_基准测试结果评价.Visible = False
        ' 
        ' MCB_选择分辨率以开始测试
        ' 
        MCB_选择分辨率以开始测试.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_选择分辨率以开始测试.BorderRadius = 10
        MCB_选择分辨率以开始测试.BorderSize = 0
        MCB_选择分辨率以开始测试.Dock = DockStyle.Left
        MCB_选择分辨率以开始测试.DropDownBackdropBlurPasses = 2
        MCB_选择分辨率以开始测试.DropDownBackdropBlurRadius = 30
        MCB_选择分辨率以开始测试.DropDownBackdropMode = LakeUI.PopupBackdropMode.Auto
        MCB_选择分辨率以开始测试.DropDownHoverColor = Color.FromArgb(CByte(20), CByte(220), CByte(220), CByte(220))
        MCB_选择分辨率以开始测试.DropDownMode = LakeUI.ModernComboBox.DropDownDisplayMode.Overlay
        MCB_选择分辨率以开始测试.DropDownPadding = New Padding(10)
        MCB_选择分辨率以开始测试.DropDownSelectedColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_选择分辨率以开始测试.DropDownSelectedForeColor = Color.White
        MCB_选择分辨率以开始测试.HoverBackColor1 = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        MCB_选择分辨率以开始测试.Items.Add("720P")
        MCB_选择分辨率以开始测试.Items.Add("900P")
        MCB_选择分辨率以开始测试.Items.Add("1080P")
        MCB_选择分辨率以开始测试.Items.Add("1440P")
        MCB_选择分辨率以开始测试.Items.Add("2160P")
        MCB_选择分辨率以开始测试.Items.Add("4320P")
        MCB_选择分辨率以开始测试.Location = New Point(0, 10)
        MCB_选择分辨率以开始测试.Margin = New Padding(2)
        MCB_选择分辨率以开始测试.Name = "MCB_选择分辨率以开始测试"
        MCB_选择分辨率以开始测试.Padding = New Padding(10, 0, 10, 0)
        MCB_选择分辨率以开始测试.PrefixForeColor = Color.Violet
        MCB_选择分辨率以开始测试.PrefixGap = 10
        MCB_选择分辨率以开始测试.PrefixText = "测试分辨率"
        MCB_选择分辨率以开始测试.SelectionColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_选择分辨率以开始测试.Size = New Size(180, 32)
        MCB_选择分辨率以开始测试.TabIndex = 3
        MCB_选择分辨率以开始测试.ToolTipMaxWidth = 350
        MCB_选择分辨率以开始测试.ToolTipPadding = New Padding(15)
        MCB_选择分辨率以开始测试.WaterTextForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        ' 
        ' HCL_当前配置显示
        ' 
        HCL_当前配置显示.AutoSize = True
        HCL_当前配置显示.AutoSizeMode = AutoSizeMode.GrowAndShrink
        HCL_当前配置显示.Dock = DockStyle.Top
        HCL_当前配置显示.ForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        HCL_当前配置显示.Location = New Point(20, 531)
        HCL_当前配置显示.Margin = New Padding(2)
        HCL_当前配置显示.Name = "HCL_当前配置显示"
        HCL_当前配置显示.Padding = New Padding(0, 5, 0, 0)
        HCL_当前配置显示.Size = New Size(664, 22)
        HCL_当前配置显示.TabIndex = 16
        HCL_当前配置显示.Text = "当前配置：无"
        ' 
        ' HCL_基准测试
        ' 
        HCL_基准测试.AutoSize = True
        HCL_基准测试.AutoSizeMode = AutoSizeMode.GrowAndShrink
        HCL_基准测试.Dock = DockStyle.Top
        HCL_基准测试.ForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        HCL_基准测试.Location = New Point(20, 488)
        HCL_基准测试.Margin = New Padding(2)
        HCL_基准测试.Name = "HCL_基准测试"
        HCL_基准测试.Padding = New Padding(0, 20, 0, 0)
        HCL_基准测试.Size = New Size(664, 43)
        HCL_基准测试.TabIndex = 15
        HCL_基准测试.Text = "<span style=""font-size:13; color:Silver"">基准测试</span>   使用 testsrc2 和当前所有视频参数进行 10 秒测试"
        ' 
        ' ModernPanel3
        ' 
        ModernPanel3.BackColor = Color.Transparent
        ModernPanel3.BackColor1 = Color.Transparent
        ModernPanel3.BorderSize = 0
        ModernPanel3.Controls.Add(MCB_分段编码的输入要求)
        ModernPanel3.Controls.Add(JustEmptyControl3)
        ModernPanel3.Controls.Add(MCB_分段编码的时长)
        ModernPanel3.Dock = DockStyle.Top
        ModernPanel3.Location = New Point(20, 446)
        ModernPanel3.Name = "ModernPanel3"
        ModernPanel3.Padding = New Padding(0, 10, 0, 0)
        ModernPanel3.Size = New Size(664, 42)
        ModernPanel3.TabIndex = 22
        ' 
        ' MCB_分段编码的输入要求
        ' 
        MCB_分段编码的输入要求.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_分段编码的输入要求.BorderRadius = 10
        MCB_分段编码的输入要求.BorderSize = 0
        MCB_分段编码的输入要求.Dock = DockStyle.Left
        MCB_分段编码的输入要求.DropDownBackdropBlurPasses = 2
        MCB_分段编码的输入要求.DropDownBackdropBlurRadius = 30
        MCB_分段编码的输入要求.DropDownBackdropMode = LakeUI.PopupBackdropMode.Auto
        MCB_分段编码的输入要求.DropDownHoverColor = Color.FromArgb(CByte(20), CByte(220), CByte(220), CByte(220))
        MCB_分段编码的输入要求.DropDownMode = LakeUI.ModernComboBox.DropDownDisplayMode.Overlay
        MCB_分段编码的输入要求.DropDownPadding = New Padding(10)
        MCB_分段编码的输入要求.DropDownSelectedColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_分段编码的输入要求.DropDownSelectedForeColor = Color.White
        MCB_分段编码的输入要求.HoverBackColor1 = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        MCB_分段编码的输入要求.Items.Add("")
        MCB_分段编码的输入要求.Items.Add("任何长度都使用")
        MCB_分段编码的输入要求.Items.Add("原片 ≥ 10 分钟")
        MCB_分段编码的输入要求.Items.Add("原片 ≥ 20 分钟")
        MCB_分段编码的输入要求.Items.Add("原片 ≥ 30 分钟")
        MCB_分段编码的输入要求.Items.Add("原片 ≥ 1 小时")
        MCB_分段编码的输入要求.Location = New Point(230, 10)
        MCB_分段编码的输入要求.Margin = New Padding(2)
        MCB_分段编码的输入要求.Name = "MCB_分段编码的输入要求"
        MCB_分段编码的输入要求.Padding = New Padding(10, 0, 10, 0)
        MCB_分段编码的输入要求.PrefixForeColor = Color.Orange
        MCB_分段编码的输入要求.PrefixGap = 10
        MCB_分段编码的输入要求.PrefixText = "输入要求"
        MCB_分段编码的输入要求.SelectionColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_分段编码的输入要求.Size = New Size(220, 32)
        MCB_分段编码的输入要求.TabIndex = 8
        MCB_分段编码的输入要求.ToolTipGap = -1
        MCB_分段编码的输入要求.ToolTipMaxWidth = 350
        MCB_分段编码的输入要求.ToolTipPadding = New Padding(15)
        MCB_分段编码的输入要求.WaterTextForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        ' 
        ' JustEmptyControl3
        ' 
        JustEmptyControl3.Dock = DockStyle.Left
        JustEmptyControl3.Location = New Point(220, 10)
        JustEmptyControl3.Name = "JustEmptyControl3"
        JustEmptyControl3.Size = New Size(10, 32)
        JustEmptyControl3.TabIndex = 7
        ' 
        ' MCB_分段编码的时长
        ' 
        MCB_分段编码的时长.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_分段编码的时长.BorderRadius = 10
        MCB_分段编码的时长.BorderSize = 0
        MCB_分段编码的时长.Dock = DockStyle.Left
        MCB_分段编码的时长.DropDownBackdropBlurPasses = 2
        MCB_分段编码的时长.DropDownBackdropBlurRadius = 30
        MCB_分段编码的时长.DropDownBackdropMode = LakeUI.PopupBackdropMode.Auto
        MCB_分段编码的时长.DropDownHoverColor = Color.FromArgb(CByte(20), CByte(220), CByte(220), CByte(220))
        MCB_分段编码的时长.DropDownMode = LakeUI.ModernComboBox.DropDownDisplayMode.Overlay
        MCB_分段编码的时长.DropDownPadding = New Padding(10)
        MCB_分段编码的时长.DropDownSelectedColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_分段编码的时长.DropDownSelectedForeColor = Color.White
        MCB_分段编码的时长.HoverBackColor1 = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        MCB_分段编码的时长.Items.Add("关闭")
        MCB_分段编码的时长.Items.Add("每 1 分钟")
        MCB_分段编码的时长.Items.Add("每 2 分钟")
        MCB_分段编码的时长.Items.Add("每 3 分钟")
        MCB_分段编码的时长.Items.Add("每 5 分钟")
        MCB_分段编码的时长.Items.Add("每 10 分钟")
        MCB_分段编码的时长.Items.Add("每 15 分钟")
        MCB_分段编码的时长.Items.Add("每 20 分钟")
        MCB_分段编码的时长.Items.Add("每 30 分钟")
        MCB_分段编码的时长.Items.Add("每 1 小时")
        MCB_分段编码的时长.Location = New Point(0, 10)
        MCB_分段编码的时长.Margin = New Padding(2)
        MCB_分段编码的时长.Name = "MCB_分段编码的时长"
        MCB_分段编码的时长.Padding = New Padding(10, 0, 10, 0)
        MCB_分段编码的时长.PrefixForeColor = Color.Orange
        MCB_分段编码的时长.PrefixGap = 10
        MCB_分段编码的时长.PrefixText = "分段时长"
        MCB_分段编码的时长.SelectionColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_分段编码的时长.Size = New Size(220, 32)
        MCB_分段编码的时长.TabIndex = 6
        MCB_分段编码的时长.ToolTipGap = -1
        MCB_分段编码的时长.ToolTipMaxWidth = 350
        MCB_分段编码的时长.ToolTipPadding = New Padding(15)
        MCB_分段编码的时长.WaterTextForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        ' 
        ' HtmlColorLabel1
        ' 
        HtmlColorLabel1.AutoSize = True
        HtmlColorLabel1.AutoSizeMode = AutoSizeMode.GrowAndShrink
        HtmlColorLabel1.Dock = DockStyle.Top
        HtmlColorLabel1.ForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        HtmlColorLabel1.InfoIconTextGap = 10
        HtmlColorLabel1.Location = New Point(20, 403)
        HtmlColorLabel1.Margin = New Padding(2)
        HtmlColorLabel1.Name = "HtmlColorLabel1"
        HtmlColorLabel1.Padding = New Padding(0, 20, 0, 0)
        HtmlColorLabel1.Size = New Size(664, 43)
        HtmlColorLabel1.TabIndex = 21
        HtmlColorLabel1.Text = "<span style=""font-size:13; color:Silver"">分段编码 & 断点续编</span>   仅支持标准编码任务 + 恒定帧率，不支持剪辑区间"
        ' 
        ' Panel5
        ' 
        Panel5.BackColor = Color.Transparent
        Panel5.BackColor1 = Color.Transparent
        Panel5.BorderSize = 0
        Panel5.Controls.Add(HCL_GPU编号说明)
        Panel5.Controls.Add(MTB_编码线程数)
        Panel5.Controls.Add(HCL_编码线程数说明)
        Panel5.Controls.Add(MTB_GPU编号)
        Panel5.Dock = DockStyle.Top
        Panel5.Location = New Point(20, 361)
        Panel5.Name = "Panel5"
        Panel5.Padding = New Padding(0, 10, 0, 0)
        Panel5.Size = New Size(664, 42)
        Panel5.TabIndex = 11
        ' 
        ' HCL_GPU编号说明
        ' 
        HCL_GPU编号说明.AutoSizeMode = AutoSizeMode.GrowAndShrink
        HCL_GPU编号说明.Dock = DockStyle.Fill
        HCL_GPU编号说明.ForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        HCL_GPU编号说明.Location = New Point(421, 10)
        HCL_GPU编号说明.Margin = New Padding(2)
        HCL_GPU编号说明.Name = "HCL_GPU编号说明"
        HCL_GPU编号说明.Padding = New Padding(10, 0, 0, 0)
        HCL_GPU编号说明.Size = New Size(243, 32)
        HCL_GPU编号说明.TabIndex = 9
        HCL_GPU编号说明.Text = "CPU 编码线程数"
        HCL_GPU编号说明.TextAlign = LakeUI.HtmlColorLabel.TextAlignEnum.MiddleLeft
        HCL_GPU编号说明.ToolTipText = "不一定有效，编码器有自己的逻辑"
        ' 
        ' MTB_编码线程数
        ' 
        MTB_编码线程数.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MTB_编码线程数.BorderColor = Color.Transparent
        MTB_编码线程数.BorderColorFocus = Color.FromArgb(CByte(80), CByte(220), CByte(220), CByte(220))
        MTB_编码线程数.BorderRadius = 10
        MTB_编码线程数.CaretColor = Color.FromArgb(CByte(220), CByte(220), CByte(220))
        MTB_编码线程数.Dock = DockStyle.Left
        MTB_编码线程数.Location = New Point(301, 10)
        MTB_编码线程数.Margin = New Padding(2)
        MTB_编码线程数.Name = "MTB_编码线程数"
        MTB_编码线程数.Padding = New Padding(10, 0, 10, 0)
        MTB_编码线程数.PrefixForeColor = Color.MediumPurple
        MTB_编码线程数.PrefixGap = 10
        MTB_编码线程数.PrefixText = "-threads"
        MTB_编码线程数.ScrollBarColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MTB_编码线程数.ScrollBarHoverColor = Color.FromArgb(CByte(120), CByte(220), CByte(220), CByte(220))
        MTB_编码线程数.ScrollBarTrackColor = Color.FromArgb(CByte(20), CByte(220), CByte(220), CByte(220))
        MTB_编码线程数.SelectionColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MTB_编码线程数.Size = New Size(120, 32)
        MTB_编码线程数.TabIndex = 8
        MTB_编码线程数.WaterTextForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        ' 
        ' HCL_编码线程数说明
        ' 
        HCL_编码线程数说明.AutoSizeMode = AutoSizeMode.GrowAndShrink
        HCL_编码线程数说明.Dock = DockStyle.Left
        HCL_编码线程数说明.ForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        HCL_编码线程数说明.Location = New Point(100, 10)
        HCL_编码线程数说明.Margin = New Padding(2)
        HCL_编码线程数说明.Name = "HCL_编码线程数说明"
        HCL_编码线程数说明.Padding = New Padding(10, 0, 0, 0)
        HCL_编码线程数说明.Size = New Size(201, 32)
        HCL_编码线程数说明.TabIndex = 7
        HCL_编码线程数说明.Text = "NVIDIA GPU 索引"
        HCL_编码线程数说明.TextAlign = LakeUI.HtmlColorLabel.TextAlignEnum.MiddleLeft
        HCL_编码线程数说明.ToolTipText = "使用解码页面的工具查看对应索引，此索引与任务管理器和 NVIDIA 工具中显示的不同。此选项仅适用于 CPU 解码 + NV 编码的组合，如果使用全流程 NV cuda 链路，无需设置此参数，在解码参数里指定硬件即可"
        ' 
        ' MTB_GPU编号
        ' 
        MTB_GPU编号.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MTB_GPU编号.BorderColor = Color.Transparent
        MTB_GPU编号.BorderColorFocus = Color.FromArgb(CByte(80), CByte(220), CByte(220), CByte(220))
        MTB_GPU编号.BorderRadius = 10
        MTB_GPU编号.CaretColor = Color.FromArgb(CByte(220), CByte(220), CByte(220))
        MTB_GPU编号.Dock = DockStyle.Left
        MTB_GPU编号.Location = New Point(0, 10)
        MTB_GPU编号.Margin = New Padding(2)
        MTB_GPU编号.Name = "MTB_GPU编号"
        MTB_GPU编号.Padding = New Padding(10, 0, 10, 0)
        MTB_GPU编号.PrefixForeColor = Color.YellowGreen
        MTB_GPU编号.PrefixGap = 10
        MTB_GPU编号.PrefixText = "-gpu"
        MTB_GPU编号.ScrollBarColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MTB_GPU编号.ScrollBarHoverColor = Color.FromArgb(CByte(120), CByte(220), CByte(220), CByte(220))
        MTB_GPU编号.ScrollBarTrackColor = Color.FromArgb(CByte(20), CByte(220), CByte(220), CByte(220))
        MTB_GPU编号.SelectionColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MTB_GPU编号.Size = New Size(100, 32)
        MTB_GPU编号.TabIndex = 4
        MTB_GPU编号.WaterTextForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        ' 
        ' HCL_性能选项
        ' 
        HCL_性能选项.AutoSize = True
        HCL_性能选项.AutoSizeMode = AutoSizeMode.GrowAndShrink
        HCL_性能选项.Dock = DockStyle.Top
        HCL_性能选项.ForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        HCL_性能选项.Location = New Point(20, 318)
        HCL_性能选项.Margin = New Padding(2)
        HCL_性能选项.Name = "HCL_性能选项"
        HCL_性能选项.Padding = New Padding(0, 20, 0, 0)
        HCL_性能选项.Size = New Size(664, 43)
        HCL_性能选项.TabIndex = 10
        HCL_性能选项.Text = "<span style=""font-size:13; color:Silver"">特定选项</span>"
        ' 
        ' Panel4
        ' 
        Panel4.BackColor = Color.Transparent
        Panel4.BackColor1 = Color.Transparent
        Panel4.BorderSize = 0
        Panel4.Controls.Add(HCL_场景优化)
        Panel4.Controls.Add(MCB_场景优化)
        Panel4.Dock = DockStyle.Top
        Panel4.Location = New Point(20, 276)
        Panel4.Name = "Panel4"
        Panel4.Padding = New Padding(0, 10, 0, 0)
        Panel4.Size = New Size(664, 42)
        Panel4.TabIndex = 9
        ' 
        ' HCL_场景优化
        ' 
        HCL_场景优化.AutoSizeMode = AutoSizeMode.GrowAndShrink
        HCL_场景优化.Dock = DockStyle.Fill
        HCL_场景优化.ForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        HCL_场景优化.Location = New Point(180, 10)
        HCL_场景优化.Margin = New Padding(2)
        HCL_场景优化.Name = "HCL_场景优化"
        HCL_场景优化.Padding = New Padding(10, 0, 0, 0)
        HCL_场景优化.Size = New Size(484, 32)
        HCL_场景优化.TabIndex = 4
        HCL_场景优化.Text = "<span style=""color:Silver"">场景优化</span>   例如 CPU 编码的颗粒保留或是 GPU 编码的特调模式"
        HCL_场景优化.TextAlign = LakeUI.HtmlColorLabel.TextAlignEnum.MiddleLeft
        ' 
        ' MCB_场景优化
        ' 
        MCB_场景优化.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_场景优化.BorderRadius = 10
        MCB_场景优化.BorderSize = 0
        MCB_场景优化.Dock = DockStyle.Left
        MCB_场景优化.DropDownBackdropBlurPasses = 2
        MCB_场景优化.DropDownBackdropBlurRadius = 30
        MCB_场景优化.DropDownBackdropMode = LakeUI.PopupBackdropMode.Auto
        MCB_场景优化.DropDownHoverColor = Color.FromArgb(CByte(20), CByte(220), CByte(220), CByte(220))
        MCB_场景优化.DropDownMode = LakeUI.ModernComboBox.DropDownDisplayMode.Overlay
        MCB_场景优化.DropDownPadding = New Padding(10)
        MCB_场景优化.DropDownSelectedColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_场景优化.DropDownSelectedForeColor = Color.White
        MCB_场景优化.HoverBackColor1 = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        MCB_场景优化.Location = New Point(0, 10)
        MCB_场景优化.Margin = New Padding(2)
        MCB_场景优化.Name = "MCB_场景优化"
        MCB_场景优化.Padding = New Padding(10, 0, 10, 0)
        MCB_场景优化.PrefixForeColor = Color.Orange
        MCB_场景优化.PrefixGap = 10
        MCB_场景优化.PrefixText = "-tune"
        MCB_场景优化.SelectionColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_场景优化.Size = New Size(180, 32)
        MCB_场景优化.TabIndex = 0
        MCB_场景优化.ToolTipMaxWidth = 350
        MCB_场景优化.ToolTipPadding = New Padding(15)
        MCB_场景优化.WaterTextForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        ' 
        ' Panel3
        ' 
        Panel3.BackColor = Color.Transparent
        Panel3.BackColor1 = Color.Transparent
        Panel3.BorderSize = 0
        Panel3.Controls.Add(HCL_配置文件)
        Panel3.Controls.Add(MCB_配置文件)
        Panel3.Dock = DockStyle.Top
        Panel3.Location = New Point(20, 234)
        Panel3.Name = "Panel3"
        Panel3.Padding = New Padding(0, 10, 0, 0)
        Panel3.Size = New Size(664, 42)
        Panel3.TabIndex = 7
        ' 
        ' HCL_配置文件
        ' 
        HCL_配置文件.AutoSizeMode = AutoSizeMode.GrowAndShrink
        HCL_配置文件.Dock = DockStyle.Fill
        HCL_配置文件.ForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        HCL_配置文件.Location = New Point(180, 10)
        HCL_配置文件.Margin = New Padding(2)
        HCL_配置文件.Name = "HCL_配置文件"
        HCL_配置文件.Padding = New Padding(10, 0, 0, 0)
        HCL_配置文件.Size = New Size(484, 32)
        HCL_配置文件.TabIndex = 3
        HCL_配置文件.Text = "<span style=""color:Silver"">配置文件</span>   控制要支持怎样的技术规格和功能，一般不用指定"
        HCL_配置文件.TextAlign = LakeUI.HtmlColorLabel.TextAlignEnum.MiddleLeft
        ' 
        ' MCB_配置文件
        ' 
        MCB_配置文件.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_配置文件.BorderRadius = 10
        MCB_配置文件.BorderSize = 0
        MCB_配置文件.Dock = DockStyle.Left
        MCB_配置文件.DropDownBackdropBlurPasses = 2
        MCB_配置文件.DropDownBackdropBlurRadius = 30
        MCB_配置文件.DropDownBackdropMode = LakeUI.PopupBackdropMode.Auto
        MCB_配置文件.DropDownHoverColor = Color.FromArgb(CByte(20), CByte(220), CByte(220), CByte(220))
        MCB_配置文件.DropDownMode = LakeUI.ModernComboBox.DropDownDisplayMode.Overlay
        MCB_配置文件.DropDownPadding = New Padding(10)
        MCB_配置文件.DropDownSelectedColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_配置文件.DropDownSelectedForeColor = Color.White
        MCB_配置文件.HoverBackColor1 = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        MCB_配置文件.Location = New Point(0, 10)
        MCB_配置文件.Margin = New Padding(2)
        MCB_配置文件.Name = "MCB_配置文件"
        MCB_配置文件.Padding = New Padding(10, 0, 10, 0)
        MCB_配置文件.PrefixForeColor = Color.Orange
        MCB_配置文件.PrefixGap = 10
        MCB_配置文件.PrefixText = "-profile"
        MCB_配置文件.SelectionColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_配置文件.Size = New Size(180, 32)
        MCB_配置文件.TabIndex = 0
        MCB_配置文件.ToolTipMaxWidth = 350
        MCB_配置文件.ToolTipPadding = New Padding(15)
        MCB_配置文件.WaterTextForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.Transparent
        Panel1.BackColor1 = Color.Transparent
        Panel1.BorderSize = 0
        Panel1.Controls.Add(HCL_编码预设)
        Panel1.Controls.Add(MCB_编码预设)
        Panel1.Dock = DockStyle.Top
        Panel1.Location = New Point(20, 192)
        Panel1.Name = "Panel1"
        Panel1.Padding = New Padding(0, 10, 0, 0)
        Panel1.Size = New Size(664, 42)
        Panel1.TabIndex = 5
        ' 
        ' HCL_编码预设
        ' 
        HCL_编码预设.AutoSizeMode = AutoSizeMode.GrowAndShrink
        HCL_编码预设.Dock = DockStyle.Fill
        HCL_编码预设.ForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        HCL_编码预设.Location = New Point(180, 10)
        HCL_编码预设.Margin = New Padding(2)
        HCL_编码预设.Name = "HCL_编码预设"
        HCL_编码预设.Padding = New Padding(10, 0, 0, 0)
        HCL_编码预设.Size = New Size(484, 32)
        HCL_编码预设.TabIndex = 2
        HCL_编码预设.Text = "<span style=""color:Silver"">编码预设</span>   控制压缩度和速度，往上越慢，往下越快"
        HCL_编码预设.TextAlign = LakeUI.HtmlColorLabel.TextAlignEnum.MiddleLeft
        ' 
        ' MCB_编码预设
        ' 
        MCB_编码预设.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_编码预设.BorderRadius = 10
        MCB_编码预设.BorderSize = 0
        MCB_编码预设.Dock = DockStyle.Left
        MCB_编码预设.DropDownBackdropBlurPasses = 2
        MCB_编码预设.DropDownBackdropBlurRadius = 30
        MCB_编码预设.DropDownBackdropMode = LakeUI.PopupBackdropMode.Auto
        MCB_编码预设.DropDownHoverColor = Color.FromArgb(CByte(20), CByte(220), CByte(220), CByte(220))
        MCB_编码预设.DropDownMode = LakeUI.ModernComboBox.DropDownDisplayMode.Overlay
        MCB_编码预设.DropDownPadding = New Padding(10)
        MCB_编码预设.DropDownSelectedColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_编码预设.DropDownSelectedForeColor = Color.White
        MCB_编码预设.HoverBackColor1 = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        MCB_编码预设.Location = New Point(0, 10)
        MCB_编码预设.Margin = New Padding(2)
        MCB_编码预设.Name = "MCB_编码预设"
        MCB_编码预设.Padding = New Padding(10, 0, 10, 0)
        MCB_编码预设.PrefixForeColor = Color.Orange
        MCB_编码预设.PrefixGap = 10
        MCB_编码预设.PrefixText = "-preset"
        MCB_编码预设.SelectionColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_编码预设.Size = New Size(180, 32)
        MCB_编码预设.TabIndex = 0
        MCB_编码预设.ToolTipMaxWidth = 350
        MCB_编码预设.ToolTipPadding = New Padding(15)
        MCB_编码预设.WaterTextForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        ' 
        ' HCL_编码器通用设置
        ' 
        HCL_编码器通用设置.AutoSize = True
        HCL_编码器通用设置.AutoSizeMode = AutoSizeMode.GrowAndShrink
        HCL_编码器通用设置.Dock = DockStyle.Top
        HCL_编码器通用设置.ForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        HCL_编码器通用设置.Location = New Point(20, 149)
        HCL_编码器通用设置.Margin = New Padding(2)
        HCL_编码器通用设置.Name = "HCL_编码器通用设置"
        HCL_编码器通用设置.Padding = New Padding(0, 20, 0, 0)
        HCL_编码器通用设置.Size = New Size(664, 43)
        HCL_编码器通用设置.TabIndex = 4
        HCL_编码器通用设置.Text = "<span style=""font-size:13; color:Silver"">通用设置</span>"
        ' 
        ' Panel7
        ' 
        Panel7.BackColor = Color.Transparent
        Panel7.BackColor1 = Color.Transparent
        Panel7.BorderSize = 0
        Panel7.Controls.Add(MTB_图片编码器主要质量参数简短说明)
        Panel7.Controls.Add(MTB_图片编码器质量值)
        Panel7.Dock = DockStyle.Top
        Panel7.Location = New Point(20, 107)
        Panel7.Name = "Panel7"
        Panel7.Padding = New Padding(0, 10, 0, 0)
        Panel7.Size = New Size(664, 42)
        Panel7.TabIndex = 14
        Panel7.Visible = False
        ' 
        ' MTB_图片编码器主要质量参数简短说明
        ' 
        MTB_图片编码器主要质量参数简短说明.BackColor1 = Color.Transparent
        MTB_图片编码器主要质量参数简短说明.BorderColor = Color.Empty
        MTB_图片编码器主要质量参数简短说明.BorderColorFocus = Color.Empty
        MTB_图片编码器主要质量参数简短说明.CaretColor = Color.FromArgb(CByte(220), CByte(220), CByte(220))
        MTB_图片编码器主要质量参数简短说明.Dock = DockStyle.Fill
        MTB_图片编码器主要质量参数简短说明.Location = New Point(180, 10)
        MTB_图片编码器主要质量参数简短说明.Margin = New Padding(2)
        MTB_图片编码器主要质量参数简短说明.Name = "MTB_图片编码器主要质量参数简短说明"
        MTB_图片编码器主要质量参数简短说明.Padding = New Padding(10, 0, 10, 0)
        MTB_图片编码器主要质量参数简短说明.ReadOnly = True
        MTB_图片编码器主要质量参数简短说明.ScrollBarColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MTB_图片编码器主要质量参数简短说明.ScrollBarHoverColor = Color.FromArgb(CByte(120), CByte(220), CByte(220), CByte(220))
        MTB_图片编码器主要质量参数简短说明.ScrollBarTrackColor = Color.FromArgb(CByte(20), CByte(220), CByte(220), CByte(220))
        MTB_图片编码器主要质量参数简短说明.SelectionColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MTB_图片编码器主要质量参数简短说明.Size = New Size(484, 32)
        MTB_图片编码器主要质量参数简短说明.TabIndex = 6
        MTB_图片编码器主要质量参数简短说明.WaterTextForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        ' 
        ' MTB_图片编码器质量值
        ' 
        MTB_图片编码器质量值.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MTB_图片编码器质量值.BorderColor = Color.Transparent
        MTB_图片编码器质量值.BorderColorFocus = Color.FromArgb(CByte(80), CByte(220), CByte(220), CByte(220))
        MTB_图片编码器质量值.BorderRadius = 10
        MTB_图片编码器质量值.CaretColor = Color.FromArgb(CByte(220), CByte(220), CByte(220))
        MTB_图片编码器质量值.Dock = DockStyle.Left
        MTB_图片编码器质量值.Location = New Point(0, 10)
        MTB_图片编码器质量值.Margin = New Padding(2)
        MTB_图片编码器质量值.Name = "MTB_图片编码器质量值"
        MTB_图片编码器质量值.Padding = New Padding(10, 0, 10, 0)
        MTB_图片编码器质量值.ScrollBarColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MTB_图片编码器质量值.ScrollBarHoverColor = Color.FromArgb(CByte(120), CByte(220), CByte(220), CByte(220))
        MTB_图片编码器质量值.ScrollBarTrackColor = Color.FromArgb(CByte(20), CByte(220), CByte(220), CByte(220))
        MTB_图片编码器质量值.SelectionColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MTB_图片编码器质量值.Size = New Size(180, 32)
        MTB_图片编码器质量值.TabIndex = 5
        MTB_图片编码器质量值.WaterTextForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.Transparent
        Panel2.BackColor1 = Color.Transparent
        Panel2.BorderSize = 0
        Panel2.Controls.Add(MCB_具体编码器)
        Panel2.Controls.Add(JustEmptyControl2)
        Panel2.Controls.Add(MCB_视频编码器分类)
        Panel2.Controls.Add(JustEmptyControl1)
        Panel2.Controls.Add(MCB_视频编码器类型)
        Panel2.Dock = DockStyle.Top
        Panel2.Location = New Point(20, 65)
        Panel2.Name = "Panel2"
        Panel2.Padding = New Padding(0, 10, 0, 0)
        Panel2.Size = New Size(664, 42)
        Panel2.TabIndex = 3
        ' 
        ' MCB_具体编码器
        ' 
        MCB_具体编码器.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_具体编码器.BorderRadius = 10
        MCB_具体编码器.BorderSize = 0
        MCB_具体编码器.Dock = DockStyle.Left
        MCB_具体编码器.DropDownBackdropBlurPasses = 2
        MCB_具体编码器.DropDownBackdropBlurRadius = 30
        MCB_具体编码器.DropDownBackdropMode = LakeUI.PopupBackdropMode.Auto
        MCB_具体编码器.DropDownHoverColor = Color.FromArgb(CByte(20), CByte(220), CByte(220), CByte(220))
        MCB_具体编码器.DropDownMode = LakeUI.ModernComboBox.DropDownDisplayMode.Overlay
        MCB_具体编码器.DropDownPadding = New Padding(10)
        MCB_具体编码器.DropDownSelectedColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_具体编码器.DropDownSelectedForeColor = Color.White
        MCB_具体编码器.HoverBackColor1 = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        MCB_具体编码器.Location = New Point(400, 10)
        MCB_具体编码器.Margin = New Padding(2)
        MCB_具体编码器.MaxDropDownItems = 20
        MCB_具体编码器.Name = "MCB_具体编码器"
        MCB_具体编码器.Padding = New Padding(10, 0, 10, 0)
        MCB_具体编码器.PrefixForeColor = Color.Orange
        MCB_具体编码器.PrefixGap = 10
        MCB_具体编码器.PrefixText = "编码器"
        MCB_具体编码器.SelectionColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_具体编码器.Size = New Size(200, 32)
        MCB_具体编码器.TabIndex = 6
        MCB_具体编码器.ToolTipGap = -1
        MCB_具体编码器.ToolTipMaxWidth = 500
        MCB_具体编码器.ToolTipPadding = New Padding(15)
        MCB_具体编码器.ToolTipSide = LakeUI.ModernComboBox.ToolTipSideEnum.Left
        MCB_具体编码器.WaterTextForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        ' 
        ' JustEmptyControl2
        ' 
        JustEmptyControl2.Dock = DockStyle.Left
        JustEmptyControl2.Location = New Point(390, 10)
        JustEmptyControl2.Name = "JustEmptyControl2"
        JustEmptyControl2.Size = New Size(10, 32)
        JustEmptyControl2.TabIndex = 5
        ' 
        ' MCB_视频编码器分类
        ' 
        MCB_视频编码器分类.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_视频编码器分类.BorderRadius = 10
        MCB_视频编码器分类.BorderSize = 0
        MCB_视频编码器分类.Dock = DockStyle.Left
        MCB_视频编码器分类.DropDownBackdropBlurPasses = 2
        MCB_视频编码器分类.DropDownBackdropBlurRadius = 30
        MCB_视频编码器分类.DropDownBackdropMode = LakeUI.PopupBackdropMode.Auto
        MCB_视频编码器分类.DropDownHoverColor = Color.FromArgb(CByte(20), CByte(220), CByte(220), CByte(220))
        MCB_视频编码器分类.DropDownMode = LakeUI.ModernComboBox.DropDownDisplayMode.Overlay
        MCB_视频编码器分类.DropDownPadding = New Padding(10)
        MCB_视频编码器分类.DropDownSelectedColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_视频编码器分类.DropDownSelectedForeColor = Color.White
        MCB_视频编码器分类.HoverBackColor1 = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        MCB_视频编码器分类.Location = New Point(190, 10)
        MCB_视频编码器分类.Margin = New Padding(2)
        MCB_视频编码器分类.MaxDropDownItems = 15
        MCB_视频编码器分类.Name = "MCB_视频编码器分类"
        MCB_视频编码器分类.Padding = New Padding(10, 0, 10, 0)
        MCB_视频编码器分类.PrefixForeColor = Color.Orange
        MCB_视频编码器分类.PrefixGap = 10
        MCB_视频编码器分类.PrefixText = "编码标准"
        MCB_视频编码器分类.SelectionColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_视频编码器分类.Size = New Size(200, 32)
        MCB_视频编码器分类.TabIndex = 4
        MCB_视频编码器分类.ToolTipGap = -1
        MCB_视频编码器分类.ToolTipMaxWidth = 350
        MCB_视频编码器分类.ToolTipPadding = New Padding(15)
        MCB_视频编码器分类.WaterTextForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        ' 
        ' JustEmptyControl1
        ' 
        JustEmptyControl1.Dock = DockStyle.Left
        JustEmptyControl1.Location = New Point(180, 10)
        JustEmptyControl1.Name = "JustEmptyControl1"
        JustEmptyControl1.Size = New Size(10, 32)
        JustEmptyControl1.TabIndex = 3
        ' 
        ' MCB_视频编码器类型
        ' 
        MCB_视频编码器类型.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_视频编码器类型.BorderRadius = 10
        MCB_视频编码器类型.BorderSize = 0
        MCB_视频编码器类型.Dock = DockStyle.Left
        MCB_视频编码器类型.DropDownBackdropBlurPasses = 2
        MCB_视频编码器类型.DropDownBackdropBlurRadius = 30
        MCB_视频编码器类型.DropDownBackdropMode = LakeUI.PopupBackdropMode.Auto
        MCB_视频编码器类型.DropDownHoverColor = Color.FromArgb(CByte(20), CByte(220), CByte(220), CByte(220))
        MCB_视频编码器类型.DropDownMode = LakeUI.ModernComboBox.DropDownDisplayMode.Overlay
        MCB_视频编码器类型.DropDownPadding = New Padding(10)
        MCB_视频编码器类型.DropDownSelectedColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_视频编码器类型.DropDownSelectedForeColor = Color.White
        MCB_视频编码器类型.HoverBackColor1 = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        MCB_视频编码器类型.Items.Add("")
        MCB_视频编码器类型.Items.Add("视频")
        MCB_视频编码器类型.Items.Add("图片")
        MCB_视频编码器类型.Location = New Point(0, 10)
        MCB_视频编码器类型.Margin = New Padding(2)
        MCB_视频编码器类型.Name = "MCB_视频编码器类型"
        MCB_视频编码器类型.Padding = New Padding(10, 0, 10, 0)
        MCB_视频编码器类型.PrefixForeColor = Color.Orange
        MCB_视频编码器类型.PrefixGap = 10
        MCB_视频编码器类型.PrefixText = "媒体类型"
        MCB_视频编码器类型.SelectionColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_视频编码器类型.Size = New Size(180, 32)
        MCB_视频编码器类型.TabIndex = 0
        MCB_视频编码器类型.ToolTipMaxWidth = 350
        MCB_视频编码器类型.ToolTipPadding = New Padding(15)
        MCB_视频编码器类型.WaterTextForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        ' 
        ' HCL_视频编码器
        ' 
        HCL_视频编码器.AutoSize = True
        HCL_视频编码器.AutoSizeMode = AutoSizeMode.GrowAndShrink
        HCL_视频编码器.Dock = DockStyle.Top
        HCL_视频编码器.ForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        HCL_视频编码器.Location = New Point(20, 48)
        HCL_视频编码器.Margin = New Padding(2)
        HCL_视频编码器.Name = "HCL_视频编码器"
        HCL_视频编码器.Size = New Size(664, 17)
        HCL_视频编码器.TabIndex = 13
        HCL_视频编码器.Text = resources.GetString("HCL_视频编码器.Text")
        ' 
        ' HCL_视频编码器2
        ' 
        HCL_视频编码器2.AutoSize = True
        HCL_视频编码器2.AutoSizeMode = AutoSizeMode.GrowAndShrink
        HCL_视频编码器2.Dock = DockStyle.Top
        HCL_视频编码器2.ForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        HCL_视频编码器2.Location = New Point(20, 20)
        HCL_视频编码器2.Margin = New Padding(2)
        HCL_视频编码器2.Name = "HCL_视频编码器2"
        HCL_视频编码器2.Padding = New Padding(0, 0, 0, 5)
        HCL_视频编码器2.Size = New Size(664, 28)
        HCL_视频编码器2.TabIndex = 1
        HCL_视频编码器2.Text = "<span style=""font-size:13; color:Silver"">视频编码器</span>   依次选择类别，再选具体；可编辑设置文件添加自定义"
        HCL_视频编码器2.ToolTipText = "新手扫盲：分清标准和实际编码器，所谓的 GPU 加速其实就是换一个编码器，并不是真的帮着加速，每个编码器都有自己的特色，没有适合所有人的万金油。3FUI 的收录按照 ffmpeg 源码支持，而不是公开发布的版本，要使用某些编码器请到群获取自编译版本"
        ' 
        ' Form_v6_参数面板_视频编码器
        ' 
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.FromArgb(CByte(24), CByte(24), CByte(24))
        ClientSize = New Size(704, 684)
        Controls.Add(ModernPanel1)
        Font = New Font("Microsoft YaHei UI", 10F)
        ForeColor = Color.Silver
        Name = "Form_v6_参数面板_视频编码器"
        Text = "Form_v6_参数面板_视频编码器"
        ModernPanel1.ResumeLayout(False)
        ModernPanel1.PerformLayout()
        ModernPanel2.ResumeLayout(False)
        ModernPanel3.ResumeLayout(False)
        Panel5.ResumeLayout(False)
        Panel4.ResumeLayout(False)
        Panel3.ResumeLayout(False)
        Panel1.ResumeLayout(False)
        Panel7.ResumeLayout(False)
        Panel2.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents ModernPanel1 As LakeUI.ModernPanel
    Friend WithEvents HCL_视频编码器2 As LakeUI.HtmlColorLabel
    Friend WithEvents Panel2 As LakeUI.ModernPanel
    Friend WithEvents MCB_视频编码器类型 As LakeUI.ModernComboBox
    Friend WithEvents MCB_具体编码器 As LakeUI.ModernComboBox
    Friend WithEvents JustEmptyControl2 As LakeUI.JustEmptyControl
    Friend WithEvents MCB_视频编码器分类 As LakeUI.ModernComboBox
    Friend WithEvents JustEmptyControl1 As LakeUI.JustEmptyControl
    Friend WithEvents HCL_编码器通用设置 As LakeUI.HtmlColorLabel
    Friend WithEvents Panel1 As LakeUI.ModernPanel
    Friend WithEvents MCB_编码预设 As LakeUI.ModernComboBox
    Friend WithEvents Panel3 As LakeUI.ModernPanel
    Friend WithEvents MCB_配置文件 As LakeUI.ModernComboBox
    Friend WithEvents Panel4 As LakeUI.ModernPanel
    Friend WithEvents MCB_场景优化 As LakeUI.ModernComboBox
    Friend WithEvents HCL_性能选项 As LakeUI.HtmlColorLabel
    Friend WithEvents Panel5 As LakeUI.ModernPanel
    Friend WithEvents HCL_视频编码器 As LakeUI.HtmlColorLabel
    Friend WithEvents Panel7 As LakeUI.ModernPanel
    Friend WithEvents MTB_图片编码器质量值 As LakeUI.ModernTextBox
    Friend WithEvents HCL_编码线程数说明 As LakeUI.HtmlColorLabel
    Friend WithEvents HCL_编码预设 As LakeUI.HtmlColorLabel
    Friend WithEvents HCL_场景优化 As LakeUI.HtmlColorLabel
    Friend WithEvents HCL_配置文件 As LakeUI.HtmlColorLabel
    Friend WithEvents HCL_基准测试 As LakeUI.HtmlColorLabel
    Friend WithEvents HCL_当前配置显示 As LakeUI.HtmlColorLabel
    Friend WithEvents ModernPanel2 As LakeUI.ModernPanel
    Friend WithEvents HCL_基准测试结果评价 As LakeUI.HtmlColorLabel
    Friend WithEvents HCL_基准测试详情 As LakeUI.HtmlColorLabel
    Friend WithEvents HCL_GPU编号说明 As LakeUI.HtmlColorLabel
    Friend WithEvents MTB_编码线程数 As LakeUI.ModernTextBox
    Friend WithEvents MTB_GPU编号 As LakeUI.ModernTextBox
    Friend WithEvents ModernPanel3 As LakeUI.ModernPanel
    Friend WithEvents MCB_NVGPU索引 As LakeUI.ModernComboBox
    Friend WithEvents MTB_图片编码器主要质量参数简短说明 As LakeUI.ModernTextBox
    Friend WithEvents MCB_选择分辨率以开始测试 As LakeUI.ModernComboBox
    Friend WithEvents MCB_分段编码的输入要求 As LakeUI.ModernComboBox
    Friend WithEvents JustEmptyControl3 As LakeUI.JustEmptyControl
    Friend WithEvents MCB_分段编码的时长 As LakeUI.ModernComboBox
    Friend WithEvents HtmlColorLabel1 As LakeUI.HtmlColorLabel
End Class