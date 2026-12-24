<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form_v6_Agent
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
        Dim ToolTipEntry1 As LakeUI.ModernComboBox.ToolTipEntry = New LakeUI.ModernComboBox.ToolTipEntry()
        Dim ToolTipEntry2 As LakeUI.ModernComboBox.ToolTipEntry = New LakeUI.ModernComboBox.ToolTipEntry()
        Dim ToolTipEntry3 As LakeUI.ModernComboBox.ToolTipEntry = New LakeUI.ModernComboBox.ToolTipEntry()
        Dim ToolTipEntry4 As LakeUI.ModernComboBox.ToolTipEntry = New LakeUI.ModernComboBox.ToolTipEntry()
        Dim ToolTipEntry5 As LakeUI.ModernComboBox.ToolTipEntry = New LakeUI.ModernComboBox.ToolTipEntry()
        Dim ToolTipEntry6 As LakeUI.ModernComboBox.ToolTipEntry = New LakeUI.ModernComboBox.ToolTipEntry()
        ModernPanel1 = New LakeUI.ModernPanel()
        AgentRoom1 = New LakeUI.AgentRoom()
        JustEmptyControl7 = New LakeUI.JustEmptyControl()
        ModernTextBox1 = New LakeUI.ModernTextBox()
        Panel2 = New LakeUI.ModernPanel()
        MCB_模型选择 = New LakeUI.ModernComboBox()
        JustEmptyControl4 = New LakeUI.JustEmptyControl()
        MCB_推理级别 = New LakeUI.ModernComboBox()
        JustEmptyControl8 = New LakeUI.JustEmptyControl()
        JustEmptyControl3 = New LakeUI.JustEmptyControl()
        MB_发送 = New LakeUI.ModernButton()
        MCB_权限控制 = New LakeUI.ModernComboBox()
        JustEmptyControl2 = New LakeUI.JustEmptyControl()
        MCB_联网设置 = New LakeUI.ModernComboBox()
        JustEmptyControl1 = New LakeUI.JustEmptyControl()
        Panel3 = New LakeUI.ModernPanel()
        ModernPanel2 = New LakeUI.ModernPanel()
        ModernListBox1 = New LakeUI.ModernListBox()
        HtmlColorLabel2 = New LakeUI.HtmlColorLabel()
        HtmlColorLabel1 = New LakeUI.HtmlColorLabel()
        ModernListBox2 = New LakeUI.ModernListBox()
        Panel4 = New LakeUI.ModernPanel()
        MB_删除对话 = New LakeUI.ModernButton()
        JustEmptyControl5 = New LakeUI.JustEmptyControl()
        MB_新对话 = New LakeUI.ModernButton()
        Panel1 = New LakeUI.ModernPanel()
        MB_操作提示 = New LakeUI.ModernButton()
        JustEmptyControl6 = New LakeUI.JustEmptyControl()
        MB_重载连接 = New LakeUI.ModernButton()
        Panel5 = New LakeUI.ModernPanel()
        MB_页面用量 = New LakeUI.ModernButton()
        ModernPanel1.SuspendLayout()
        Panel2.SuspendLayout()
        Panel3.SuspendLayout()
        ModernPanel2.SuspendLayout()
        Panel4.SuspendLayout()
        Panel1.SuspendLayout()
        Panel5.SuspendLayout()
        SuspendLayout()
        ' 
        ' ModernPanel1
        ' 
        ModernPanel1.BackColor = Color.Transparent
        ModernPanel1.BorderSize = 0
        ModernPanel1.Controls.Add(AgentRoom1)
        ModernPanel1.Controls.Add(JustEmptyControl7)
        ModernPanel1.Controls.Add(ModernTextBox1)
        ModernPanel1.Controls.Add(Panel2)
        ModernPanel1.Controls.Add(JustEmptyControl1)
        ModernPanel1.Controls.Add(Panel3)
        ModernPanel1.Dock = DockStyle.Fill
        ModernPanel1.Location = New Point(0, 0)
        ModernPanel1.Name = "ModernPanel1"
        ModernPanel1.Padding = New Padding(10)
        ModernPanel1.Size = New Size(996, 666)
        ModernPanel1.TabIndex = 0
        ' 
        ' AgentRoom1
        ' 
        AgentRoom1.AssistantBubbleBackColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        AgentRoom1.AssistantBubbleForeColor = Color.Silver
        AgentRoom1.BackColor = Color.Transparent
        AgentRoom1.BackColor1 = Color.FromArgb(CByte(40), CByte(0), CByte(0), CByte(0))
        AgentRoom1.BorderColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        AgentRoom1.BorderRadius = 10
        AgentRoom1.BorderSize = 2
        AgentRoom1.BubbleMaxWidthRatio = 1F
        AgentRoom1.BubblePadding = New Padding(10)
        AgentRoom1.BubbleRadius = 10
        AgentRoom1.CardBackColor = Color.FromArgb(CByte(40), CByte(0), CByte(0), CByte(0))
        AgentRoom1.CardBorderColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        AgentRoom1.CardForeColor = Color.Silver
        AgentRoom1.CardMaxWidthRatio = 1F
        AgentRoom1.CardPadding = New Padding(10)
        AgentRoom1.CardRadius = 10
        AgentRoom1.Dock = DockStyle.Fill
        AgentRoom1.HorizontalRuleColor = Color.FromArgb(CByte(80), CByte(220), CByte(220), CByte(220))
        AgentRoom1.HorizontalRuleThickness = 2
        AgentRoom1.Location = New Point(270, 10)
        AgentRoom1.MarkdownBasePath = Nothing
        AgentRoom1.Name = "AgentRoom1"
        AgentRoom1.Padding = New Padding(10)
        AgentRoom1.ScrollBarThumbColor = Color.FromArgb(CByte(80), CByte(220), CByte(220), CByte(220))
        AgentRoom1.ScrollBarThumbHoverColor = Color.FromArgb(CByte(120), CByte(220), CByte(220), CByte(220))
        AgentRoom1.ScrollBarTrackColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        AgentRoom1.ScrollBarWidth = 10
        AgentRoom1.SelectionBackColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        AgentRoom1.Size = New Size(716, 520)
        AgentRoom1.TabIndex = 7
        AgentRoom1.Text = "AgentRoom1"
        AgentRoom1.ToolCallExpandedMaxHeight = 200
        AgentRoom1.ToolCallForeColor = Color.FromArgb(CByte(220), CByte(220), CByte(220))
        AgentRoom1.UserBubbleBackColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        AgentRoom1.UserBubbleForeColor = Color.Silver
        ' 
        ' JustEmptyControl7
        ' 
        JustEmptyControl7.Dock = DockStyle.Bottom
        JustEmptyControl7.Location = New Point(270, 530)
        JustEmptyControl7.Name = "JustEmptyControl7"
        JustEmptyControl7.Size = New Size(716, 10)
        JustEmptyControl7.TabIndex = 6
        ' 
        ' ModernTextBox1
        ' 
        ModernTextBox1.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        ModernTextBox1.BorderColor = Color.Transparent
        ModernTextBox1.BorderColorFocus = Color.FromArgb(CByte(80), CByte(220), CByte(220), CByte(220))
        ModernTextBox1.BorderRadius = 10
        ModernTextBox1.CaretColor = Color.FromArgb(CByte(220), CByte(220), CByte(220))
        ModernTextBox1.Dock = DockStyle.Bottom
        ModernTextBox1.LineHeight = 20
        ModernTextBox1.Location = New Point(270, 540)
        ModernTextBox1.Margin = New Padding(2)
        ModernTextBox1.MultiLine = True
        ModernTextBox1.Name = "ModernTextBox1"
        ModernTextBox1.Padding = New Padding(10, 8, 10, 8)
        ModernTextBox1.ScrollBarColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        ModernTextBox1.ScrollBarHoverColor = Color.FromArgb(CByte(120), CByte(220), CByte(220), CByte(220))
        ModernTextBox1.ScrollBarTrackColor = Color.FromArgb(CByte(20), CByte(220), CByte(220), CByte(220))
        ModernTextBox1.SelectionColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        ModernTextBox1.Size = New Size(716, 74)
        ModernTextBox1.TabIndex = 17
        ModernTextBox1.WaterTextForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.Transparent
        Panel2.BackColor1 = Color.Transparent
        Panel2.BorderSize = 0
        Panel2.Controls.Add(MCB_模型选择)
        Panel2.Controls.Add(JustEmptyControl4)
        Panel2.Controls.Add(MCB_推理级别)
        Panel2.Controls.Add(JustEmptyControl8)
        Panel2.Controls.Add(JustEmptyControl3)
        Panel2.Controls.Add(MB_发送)
        Panel2.Controls.Add(MCB_权限控制)
        Panel2.Controls.Add(JustEmptyControl2)
        Panel2.Controls.Add(MCB_联网设置)
        Panel2.Dock = DockStyle.Bottom
        Panel2.Location = New Point(270, 614)
        Panel2.Name = "Panel2"
        Panel2.Padding = New Padding(0, 10, 0, 0)
        Panel2.Size = New Size(716, 42)
        Panel2.TabIndex = 16
        ' 
        ' MCB_模型选择
        ' 
        MCB_模型选择.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_模型选择.BorderRadius = 10
        MCB_模型选择.BorderSize = 0
        MCB_模型选择.Dock = DockStyle.Fill
        MCB_模型选择.DropDownBackdropBlurPasses = 2
        MCB_模型选择.DropDownBackdropBlurRadius = 30
        MCB_模型选择.DropDownBackdropMode = LakeUI.PopupBackdropMode.Auto
        MCB_模型选择.DropDownHoverColor = Color.FromArgb(CByte(20), CByte(220), CByte(220), CByte(220))
        MCB_模型选择.DropDownMode = LakeUI.ModernComboBox.DropDownDisplayMode.Overlay
        MCB_模型选择.DropDownPadding = New Padding(10)
        MCB_模型选择.DropDownSelectedColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_模型选择.DropDownSelectedForeColor = Color.White
        MCB_模型选择.HoverBackColor1 = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        MCB_模型选择.Location = New Point(390, 10)
        MCB_模型选择.Margin = New Padding(2, 2, 2, 2)
        MCB_模型选择.Name = "MCB_模型选择"
        MCB_模型选择.Padding = New Padding(10, 0, 10, 0)
        MCB_模型选择.SelectionColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_模型选择.Size = New Size(236, 32)
        MCB_模型选择.TabIndex = 19
        MCB_模型选择.ToolTipGap = -1
        MCB_模型选择.ToolTipMaxWidth = 350
        MCB_模型选择.ToolTipPadding = New Padding(15)
        MCB_模型选择.WaterText = "模型选择"
        MCB_模型选择.WaterTextForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        ' 
        ' JustEmptyControl4
        ' 
        JustEmptyControl4.BackColor = Color.Transparent
        JustEmptyControl4.Dock = DockStyle.Left
        JustEmptyControl4.Location = New Point(380, 10)
        JustEmptyControl4.Name = "JustEmptyControl4"
        JustEmptyControl4.Size = New Size(10, 32)
        JustEmptyControl4.TabIndex = 20
        ' 
        ' MCB_推理级别
        ' 
        MCB_推理级别.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_推理级别.BorderRadius = 10
        MCB_推理级别.BorderSize = 0
        MCB_推理级别.Dock = DockStyle.Left
        MCB_推理级别.DropDownBackdropBlurPasses = 2
        MCB_推理级别.DropDownBackdropBlurRadius = 30
        MCB_推理级别.DropDownBackdropMode = LakeUI.PopupBackdropMode.Auto
        MCB_推理级别.DropDownHoverColor = Color.FromArgb(CByte(20), CByte(220), CByte(220), CByte(220))
        MCB_推理级别.DropDownMode = LakeUI.ModernComboBox.DropDownDisplayMode.Overlay
        MCB_推理级别.DropDownPadding = New Padding(10)
        MCB_推理级别.DropDownSelectedColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_推理级别.DropDownSelectedForeColor = Color.White
        MCB_推理级别.HoverBackColor1 = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        MCB_推理级别.Location = New Point(260, 10)
        MCB_推理级别.Margin = New Padding(2, 2, 2, 2)
        MCB_推理级别.Name = "MCB_推理级别"
        MCB_推理级别.Padding = New Padding(10, 0, 10, 0)
        MCB_推理级别.SelectionColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_推理级别.Size = New Size(120, 32)
        MCB_推理级别.TabIndex = 21
        MCB_推理级别.ToolTipGap = -1
        MCB_推理级别.ToolTipMaxWidth = 350
        MCB_推理级别.ToolTipPadding = New Padding(15)
        MCB_推理级别.WaterText = "推理级别"
        MCB_推理级别.WaterTextForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        ' 
        ' JustEmptyControl8
        ' 
        JustEmptyControl8.BackColor = Color.Transparent
        JustEmptyControl8.Dock = DockStyle.Left
        JustEmptyControl8.Location = New Point(250, 10)
        JustEmptyControl8.Name = "JustEmptyControl8"
        JustEmptyControl8.Size = New Size(10, 32)
        JustEmptyControl8.TabIndex = 22
        ' 
        ' JustEmptyControl3
        ' 
        JustEmptyControl3.BackColor = Color.Transparent
        JustEmptyControl3.Dock = DockStyle.Right
        JustEmptyControl3.Location = New Point(626, 10)
        JustEmptyControl3.Name = "JustEmptyControl3"
        JustEmptyControl3.Size = New Size(10, 32)
        JustEmptyControl3.TabIndex = 18
        ' 
        ' MB_发送
        ' 
        MB_发送.BackColor = Color.Transparent
        MB_发送.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MB_发送.BorderRadius = 10
        MB_发送.BorderSize = 0
        MB_发送.Dock = DockStyle.Right
        MB_发送.HoverBackColor1 = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        MB_发送.Location = New Point(636, 10)
        MB_发送.Margin = New Padding(2)
        MB_发送.Name = "MB_发送"
        MB_发送.PressedBackColor1 = Color.FromArgb(CByte(80), CByte(220), CByte(220), CByte(220))
        MB_发送.Size = New Size(80, 32)
        MB_发送.TabIndex = 17
        MB_发送.Text = "发送"
        ' 
        ' MCB_权限控制
        ' 
        MCB_权限控制.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_权限控制.BorderRadius = 10
        MCB_权限控制.BorderSize = 0
        MCB_权限控制.Dock = DockStyle.Left
        MCB_权限控制.DropDownBackdropBlurPasses = 2
        MCB_权限控制.DropDownBackdropBlurRadius = 30
        MCB_权限控制.DropDownBackdropMode = LakeUI.PopupBackdropMode.Auto
        MCB_权限控制.DropDownHoverColor = Color.FromArgb(CByte(20), CByte(220), CByte(220), CByte(220))
        MCB_权限控制.DropDownMode = LakeUI.ModernComboBox.DropDownDisplayMode.Overlay
        MCB_权限控制.DropDownPadding = New Padding(10)
        MCB_权限控制.DropDownSelectedColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_权限控制.DropDownSelectedForeColor = Color.White
        MCB_权限控制.HoverBackColor1 = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        MCB_权限控制.Items.Add("安全区域")
        MCB_权限控制.Items.Add("环境控制")
        MCB_权限控制.Items.Add("系统访问")
        ToolTipEntry1.ItemText = "安全区域"
        ToolTipEntry1.ToolTipText = "仅向 AI 开放参数面板的操作，这通常是最安全的"
        ToolTipEntry2.ItemText = "环境控制"
        ToolTipEntry2.ToolTipText = "AI 将可以控制整个 3FUI 环境，包括但不限于：编码队列、页面切换、修改设置。但仍旧在 3FUI 程序之内，不会对系统造成任何影响。"
        ToolTipEntry3.ItemText = "系统访问"
        ToolTipEntry3.ToolTipText = "AI 将获得当前权限下的操作系统访问能力，如果模型能力较差，可能会导致用户数据损失！"
        MCB_权限控制.ItemToolTips.AddRange(New LakeUI.ModernComboBox.ToolTipEntry() {ToolTipEntry1, ToolTipEntry2, ToolTipEntry3})
        MCB_权限控制.Location = New Point(130, 10)
        MCB_权限控制.Margin = New Padding(2, 2, 2, 2)
        MCB_权限控制.Name = "MCB_权限控制"
        MCB_权限控制.Padding = New Padding(10, 0, 10, 0)
        MCB_权限控制.SelectionColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_权限控制.Size = New Size(120, 32)
        MCB_权限控制.TabIndex = 16
        MCB_权限控制.ToolTipGap = -1
        MCB_权限控制.ToolTipMaxWidth = 350
        MCB_权限控制.ToolTipPadding = New Padding(15)
        MCB_权限控制.WaterText = "权限控制"
        MCB_权限控制.WaterTextForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        ' 
        ' JustEmptyControl2
        ' 
        JustEmptyControl2.BackColor = Color.Transparent
        JustEmptyControl2.Dock = DockStyle.Left
        JustEmptyControl2.Location = New Point(120, 10)
        JustEmptyControl2.Name = "JustEmptyControl2"
        JustEmptyControl2.Size = New Size(10, 32)
        JustEmptyControl2.TabIndex = 15
        ' 
        ' MCB_联网设置
        ' 
        MCB_联网设置.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_联网设置.BorderRadius = 10
        MCB_联网设置.BorderSize = 0
        MCB_联网设置.Dock = DockStyle.Left
        MCB_联网设置.DropDownBackdropBlurPasses = 2
        MCB_联网设置.DropDownBackdropBlurRadius = 30
        MCB_联网设置.DropDownBackdropMode = LakeUI.PopupBackdropMode.Auto
        MCB_联网设置.DropDownHoverColor = Color.FromArgb(CByte(20), CByte(220), CByte(220), CByte(220))
        MCB_联网设置.DropDownMode = LakeUI.ModernComboBox.DropDownDisplayMode.Overlay
        MCB_联网设置.DropDownPadding = New Padding(10)
        MCB_联网设置.DropDownSelectedColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_联网设置.DropDownSelectedForeColor = Color.White
        MCB_联网设置.HoverBackColor1 = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        MCB_联网设置.Items.Add("本地联网")
        MCB_联网设置.Items.Add("端点联网")
        MCB_联网设置.Items.Add("禁用联网")
        ToolTipEntry4.ItemText = "本地联网"
        ToolTipEntry4.ToolTipText = "AI 通过 3FUI 在本机发起 HTTP 请求访问网络"
        ToolTipEntry5.ItemText = "端点联网"
        ToolTipEntry5.ToolTipText = "AI 通过模型端点的原生联网能力访问网络"
        ToolTipEntry6.ItemText = "禁用联网"
        ToolTipEntry6.ToolTipText = "不向 AI 暴露任何联网工具"
        MCB_联网设置.ItemToolTips.AddRange(New LakeUI.ModernComboBox.ToolTipEntry() {ToolTipEntry4, ToolTipEntry5, ToolTipEntry6})
        MCB_联网设置.Location = New Point(0, 10)
        MCB_联网设置.Margin = New Padding(2, 2, 2, 2)
        MCB_联网设置.Name = "MCB_联网设置"
        MCB_联网设置.Padding = New Padding(10, 0, 10, 0)
        MCB_联网设置.SelectionColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_联网设置.Size = New Size(120, 32)
        MCB_联网设置.TabIndex = 7
        MCB_联网设置.ToolTipGap = -1
        MCB_联网设置.ToolTipMaxWidth = 350
        MCB_联网设置.ToolTipPadding = New Padding(15)
        MCB_联网设置.WaterText = "联网设置"
        MCB_联网设置.WaterTextForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        ' 
        ' JustEmptyControl1
        ' 
        JustEmptyControl1.Dock = DockStyle.Left
        JustEmptyControl1.Location = New Point(260, 10)
        JustEmptyControl1.Name = "JustEmptyControl1"
        JustEmptyControl1.Size = New Size(10, 646)
        JustEmptyControl1.TabIndex = 1
        ' 
        ' Panel3
        ' 
        Panel3.BackColor = Color.Transparent
        Panel3.BackColor1 = Color.Transparent
        Panel3.BorderSize = 0
        Panel3.Controls.Add(ModernPanel2)
        Panel3.Controls.Add(HtmlColorLabel1)
        Panel3.Controls.Add(ModernListBox2)
        Panel3.Controls.Add(Panel4)
        Panel3.Controls.Add(Panel1)
        Panel3.Controls.Add(Panel5)
        Panel3.Dock = DockStyle.Left
        Panel3.Location = New Point(10, 10)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(250, 646)
        Panel3.TabIndex = 18
        ' 
        ' ModernPanel2
        ' 
        ModernPanel2.BackColor = Color.Transparent
        ModernPanel2.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        ModernPanel2.BorderRadius = 10
        ModernPanel2.BorderSize = 0
        ModernPanel2.Controls.Add(ModernListBox1)
        ModernPanel2.Controls.Add(HtmlColorLabel2)
        ModernPanel2.Dock = DockStyle.Fill
        ModernPanel2.Location = New Point(0, 0)
        ModernPanel2.Name = "ModernPanel2"
        ModernPanel2.Padding = New Padding(5)
        ModernPanel2.Size = New Size(250, 366)
        ModernPanel2.TabIndex = 1
        ' 
        ' ModernListBox1
        ' 
        ModernListBox1.AllowDragReorder = True
        ModernListBox1.BackColor = Color.Transparent
        ModernListBox1.BackColor1 = Color.Transparent
        ModernListBox1.BorderSize = 0
        ModernListBox1.Dock = DockStyle.Fill
        ModernListBox1.DragSelectZoneRatio = 0.5F
        ModernListBox1.ItemHoverColor = Color.FromArgb(CByte(20), CByte(220), CByte(220), CByte(220))
        ModernListBox1.ItemPaddingLeft = 10
        ModernListBox1.ItemSelectedColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        ModernListBox1.Location = New Point(10, 32)
        ModernListBox1.MultiSelect = False
        ModernListBox1.Name = "ModernListBox1"
        ModernListBox1.Padding = New Padding(0, 5, 0, 0)
        ModernListBox1.ScrollBarColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        ModernListBox1.ScrollBarHoverColor = Color.FromArgb(CByte(120), CByte(220), CByte(220), CByte(220))
        ModernListBox1.ScrollBarTrackColor = Color.FromArgb(CByte(20), CByte(220), CByte(220), CByte(220))
        ModernListBox1.SelectionRectBorderColor = Color.FromArgb(CByte(80), CByte(220), CByte(220), CByte(220))
        ModernListBox1.SelectionRectFillColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        ModernListBox1.Size = New Size(230, 324)
        ModernListBox1.TabIndex = 8
        ' 
        ' HtmlColorLabel2
        ' 
        HtmlColorLabel2.AutoSize = True
        HtmlColorLabel2.AutoSizeMode = AutoSizeMode.GrowAndShrink
        HtmlColorLabel2.BackColor = Color.Transparent
        HtmlColorLabel2.Dock = DockStyle.Top
        HtmlColorLabel2.ForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        HtmlColorLabel2.InfoIconSizeRatio = 0.8F
        HtmlColorLabel2.InfoIconTextGap = 5
        HtmlColorLabel2.Location = New Point(10, 10)
        HtmlColorLabel2.Margin = New Padding(2)
        HtmlColorLabel2.Name = "HtmlColorLabel2"
        HtmlColorLabel2.Padding = New Padding(0, 0, 0, 5)
        HtmlColorLabel2.Size = New Size(230, 22)
        HtmlColorLabel2.TabIndex = 19
        HtmlColorLabel2.Text = "Agent 对话列表"
        HtmlColorLabel2.TextAlign = LakeUI.HtmlColorLabel.TextAlignEnum.Center
        HtmlColorLabel2.ToolTipText = "按 F2 重命名，按 Delete 删除，可直接拖动排序"
        ' 
        ' HtmlColorLabel1
        ' 
        HtmlColorLabel1.AutoSize = True
        HtmlColorLabel1.AutoSizeMode = AutoSizeMode.GrowAndShrink
        HtmlColorLabel1.Dock = DockStyle.Bottom
        HtmlColorLabel1.ForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        HtmlColorLabel1.InfoIconSizeRatio = 0.8F
        HtmlColorLabel1.InfoIconTextGap = 5
        HtmlColorLabel1.Location = New Point(0, 366)
        HtmlColorLabel1.Margin = New Padding(2)
        HtmlColorLabel1.Name = "HtmlColorLabel1"
        HtmlColorLabel1.Padding = New Padding(0, 10, 0, 7)
        HtmlColorLabel1.Size = New Size(250, 34)
        HtmlColorLabel1.TabIndex = 17
        HtmlColorLabel1.Text = "向 AI 发送文件(夹)"
        HtmlColorLabel1.TextAlign = LakeUI.HtmlColorLabel.TextAlignEnum.Center
        HtmlColorLabel1.ToolTipText = "将文件拖至下方列表来添加，右键任何项或空白区域打开对话框，双击或按 Delete 来移除，可直接拖拽排序"
        ' 
        ' ModernListBox2
        ' 
        ModernListBox2.AllowDragReorder = True
        ModernListBox2.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        ModernListBox2.BorderRadius = 10
        ModernListBox2.BorderSize = 0
        ModernListBox2.Dock = DockStyle.Bottom
        ModernListBox2.DragSelectZoneRatio = 0.5F
        ModernListBox2.ItemHeight = 26
        ModernListBox2.ItemHoverColor = Color.FromArgb(CByte(20), CByte(220), CByte(220), CByte(220))
        ModernListBox2.ItemSelectedColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        ModernListBox2.Location = New Point(0, 400)
        ModernListBox2.Name = "ModernListBox2"
        ModernListBox2.ScrollBarColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        ModernListBox2.ScrollBarHoverColor = Color.FromArgb(CByte(120), CByte(220), CByte(220), CByte(220))
        ModernListBox2.ScrollBarTrackColor = Color.FromArgb(CByte(20), CByte(220), CByte(220), CByte(220))
        ModernListBox2.SelectionRectBorderColor = Color.FromArgb(CByte(80), CByte(220), CByte(220), CByte(220))
        ModernListBox2.SelectionRectFillColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        ModernListBox2.Size = New Size(250, 120)
        ModernListBox2.TabIndex = 16
        ' 
        ' Panel4
        ' 
        Panel4.BackColor = Color.Transparent
        Panel4.BackColor1 = Color.Transparent
        Panel4.BorderSize = 0
        Panel4.Controls.Add(MB_删除对话)
        Panel4.Controls.Add(JustEmptyControl5)
        Panel4.Controls.Add(MB_新对话)
        Panel4.Dock = DockStyle.Bottom
        Panel4.Location = New Point(0, 520)
        Panel4.Name = "Panel4"
        Panel4.Padding = New Padding(0, 10, 0, 0)
        Panel4.Size = New Size(250, 42)
        Panel4.TabIndex = 9
        ' 
        ' MB_删除对话
        ' 
        MB_删除对话.BackColor = Color.Transparent
        MB_删除对话.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MB_删除对话.BorderRadius = 10
        MB_删除对话.BorderSize = 0
        MB_删除对话.Dock = DockStyle.Fill
        MB_删除对话.ForeColor = Color.IndianRed
        MB_删除对话.HoverBackColor1 = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        MB_删除对话.Location = New Point(130, 10)
        MB_删除对话.Margin = New Padding(2)
        MB_删除对话.Name = "MB_删除对话"
        MB_删除对话.PressedBackColor1 = Color.FromArgb(CByte(80), CByte(220), CByte(220), CByte(220))
        MB_删除对话.Size = New Size(120, 32)
        MB_删除对话.TabIndex = 15
        MB_删除对话.Text = "删除对话"
        ' 
        ' JustEmptyControl5
        ' 
        JustEmptyControl5.BackColor = Color.Transparent
        JustEmptyControl5.Dock = DockStyle.Left
        JustEmptyControl5.Location = New Point(120, 10)
        JustEmptyControl5.Name = "JustEmptyControl5"
        JustEmptyControl5.Size = New Size(10, 32)
        JustEmptyControl5.TabIndex = 14
        ' 
        ' MB_新对话
        ' 
        MB_新对话.BackColor = Color.Transparent
        MB_新对话.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MB_新对话.BorderRadius = 10
        MB_新对话.BorderSize = 0
        MB_新对话.Dock = DockStyle.Left
        MB_新对话.ForeColor = Color.YellowGreen
        MB_新对话.HoverBackColor1 = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        MB_新对话.Location = New Point(0, 10)
        MB_新对话.Margin = New Padding(2)
        MB_新对话.Name = "MB_新对话"
        MB_新对话.PressedBackColor1 = Color.FromArgb(CByte(80), CByte(220), CByte(220), CByte(220))
        MB_新对话.Size = New Size(120, 32)
        MB_新对话.TabIndex = 13
        MB_新对话.Text = "新建对话"
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.Transparent
        Panel1.BackColor1 = Color.Transparent
        Panel1.BorderSize = 0
        Panel1.Controls.Add(MB_操作提示)
        Panel1.Controls.Add(JustEmptyControl6)
        Panel1.Controls.Add(MB_重载连接)
        Panel1.Dock = DockStyle.Bottom
        Panel1.Location = New Point(0, 562)
        Panel1.Name = "Panel1"
        Panel1.Padding = New Padding(0, 10, 0, 0)
        Panel1.Size = New Size(250, 42)
        Panel1.TabIndex = 11
        ' 
        ' MB_操作提示
        ' 
        MB_操作提示.BackColor = Color.Transparent
        MB_操作提示.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MB_操作提示.BorderRadius = 10
        MB_操作提示.BorderSize = 0
        MB_操作提示.Dock = DockStyle.Fill
        MB_操作提示.HoverBackColor1 = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        MB_操作提示.Location = New Point(130, 10)
        MB_操作提示.Margin = New Padding(2)
        MB_操作提示.Name = "MB_操作提示"
        MB_操作提示.PressedBackColor1 = Color.FromArgb(CByte(80), CByte(220), CByte(220), CByte(220))
        MB_操作提示.Size = New Size(120, 32)
        MB_操作提示.TabIndex = 15
        MB_操作提示.Text = "操作提示"
        ' 
        ' JustEmptyControl6
        ' 
        JustEmptyControl6.BackColor = Color.Transparent
        JustEmptyControl6.Dock = DockStyle.Left
        JustEmptyControl6.Location = New Point(120, 10)
        JustEmptyControl6.Name = "JustEmptyControl6"
        JustEmptyControl6.Size = New Size(10, 32)
        JustEmptyControl6.TabIndex = 14
        ' 
        ' MB_重载连接
        ' 
        MB_重载连接.BackColor = Color.Transparent
        MB_重载连接.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MB_重载连接.BorderRadius = 10
        MB_重载连接.BorderSize = 0
        MB_重载连接.Dock = DockStyle.Left
        MB_重载连接.HoverBackColor1 = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        MB_重载连接.Location = New Point(0, 10)
        MB_重载连接.MainSubTextSpacing = 0
        MB_重载连接.Margin = New Padding(2)
        MB_重载连接.Name = "MB_重载连接"
        MB_重载连接.PressedBackColor1 = Color.FromArgb(CByte(80), CByte(220), CByte(220), CByte(220))
        MB_重载连接.Size = New Size(120, 32)
        MB_重载连接.TabIndex = 13
        MB_重载连接.Text = "重载连接"
        ' 
        ' Panel5
        ' 
        Panel5.BackColor = Color.Transparent
        Panel5.BackColor1 = Color.Transparent
        Panel5.BorderSize = 0
        Panel5.Controls.Add(MB_页面用量)
        Panel5.Dock = DockStyle.Bottom
        Panel5.Location = New Point(0, 604)
        Panel5.Name = "Panel5"
        Panel5.Padding = New Padding(0, 10, 0, 0)
        Panel5.Size = New Size(250, 42)
        Panel5.TabIndex = 10
        ' 
        ' MB_页面用量
        ' 
        MB_页面用量.BackColor = Color.Transparent
        MB_页面用量.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MB_页面用量.BorderRadius = 10
        MB_页面用量.BorderSize = 0
        MB_页面用量.Dock = DockStyle.Fill
        MB_页面用量.HoverBackColor1 = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        MB_页面用量.Location = New Point(0, 10)
        MB_页面用量.Margin = New Padding(2)
        MB_页面用量.Name = "MB_页面用量"
        MB_页面用量.PressedBackColor1 = Color.FromArgb(CByte(80), CByte(220), CByte(220), CByte(220))
        MB_页面用量.Size = New Size(250, 32)
        MB_页面用量.TabIndex = 17
        MB_页面用量.Text = "页面用量"
        ' 
        ' Form_v6_Agent
        ' 
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.FromArgb(CByte(36), CByte(36), CByte(36))
        ClientSize = New Size(996, 666)
        Controls.Add(ModernPanel1)
        Font = New Font("Microsoft YaHei UI", 10F)
        ForeColor = Color.Silver
        Name = "Form_v6_Agent"
        Text = "Form_v6_Agent"
        ModernPanel1.ResumeLayout(False)
        Panel2.ResumeLayout(False)
        Panel3.ResumeLayout(False)
        Panel3.PerformLayout()
        ModernPanel2.ResumeLayout(False)
        ModernPanel2.PerformLayout()
        Panel4.ResumeLayout(False)
        Panel1.ResumeLayout(False)
        Panel5.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents ModernPanel1 As LakeUI.ModernPanel
    Friend WithEvents JustEmptyControl1 As LakeUI.JustEmptyControl
    Friend WithEvents JustEmptyControl5 As LakeUI.JustEmptyControl
    Friend WithEvents MB_新对话 As LakeUI.ModernButton
    Friend WithEvents AgentRoom1 As LakeUI.AgentRoom
    Friend WithEvents JustEmptyControl7 As LakeUI.JustEmptyControl
    Friend WithEvents ModernListBox1 As LakeUI.ModernListBox
    Friend WithEvents MB_删除对话 As LakeUI.ModernButton
    Friend WithEvents ModernTextBox1 As LakeUI.ModernTextBox
    Friend WithEvents Panel2 As LakeUI.ModernPanel
    Friend WithEvents MCB_推理级别 As LakeUI.ModernComboBox
    Friend WithEvents JustEmptyControl4 As LakeUI.JustEmptyControl
    Friend WithEvents MCB_模型选择 As LakeUI.ModernComboBox
    Friend WithEvents JustEmptyControl3 As LakeUI.JustEmptyControl
    Friend WithEvents MB_发送 As LakeUI.ModernButton
    Friend WithEvents MCB_权限控制 As LakeUI.ModernComboBox
    Friend WithEvents JustEmptyControl2 As LakeUI.JustEmptyControl
    Friend WithEvents MCB_联网设置 As LakeUI.ModernComboBox
    Friend WithEvents MB_页面用量 As LakeUI.ModernButton
    Friend WithEvents JustEmptyControl8 As LakeUI.JustEmptyControl
    Friend WithEvents Panel3 As LakeUI.ModernPanel
    Friend WithEvents Panel4 As LakeUI.ModernPanel
    Friend WithEvents Panel5 As LakeUI.ModernPanel
    Friend WithEvents Panel1 As LakeUI.ModernPanel
    Friend WithEvents MB_操作提示 As LakeUI.ModernButton
    Friend WithEvents JustEmptyControl6 As LakeUI.JustEmptyControl
    Friend WithEvents MB_重载连接 As LakeUI.ModernButton
    Friend WithEvents HtmlColorLabel1 As LakeUI.HtmlColorLabel
    Friend WithEvents ModernListBox2 As LakeUI.ModernListBox
    Friend WithEvents ModernPanel2 As LakeUI.ModernPanel
    Friend WithEvents HtmlColorLabel2 As LakeUI.HtmlColorLabel
End Class
