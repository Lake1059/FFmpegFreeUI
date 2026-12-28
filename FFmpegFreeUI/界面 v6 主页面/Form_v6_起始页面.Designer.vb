<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form_v6_起始页面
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form_v6_起始页面))
        MP_横向置顶标题容器 = New LakeUI.ModernPanel()
        HCL_主标题和副标题 = New LakeUI.HtmlColorLabel()
        Panel1 = New LakeUI.ModernPanel()
        MCB_清理内存 = New LakeUI.ModernComboBox()
        HCL_作者信息 = New LakeUI.HtmlColorLabel()
        MP_图标展示 = New LakeUI.ModernPanel()
        ModernPanel1 = New LakeUI.ModernPanel()
        MP_1 = New LakeUI.ModernPanel()
        ModernPanel5 = New LakeUI.ModernPanel()
        MarkDownViewer2 = New LakeUI.MarkDownViewer()
        HCL_3F生态合集 = New LakeUI.HtmlColorLabel()
        ModernPanel9 = New LakeUI.ModernPanel()
        MB_更新器更新 = New LakeUI.ModernButton()
        MB_软件本体更新 = New LakeUI.ModernButton()
        HCL_软件更新 = New LakeUI.HtmlColorLabel()
        ModernPanel8 = New LakeUI.ModernPanel()
        JustEmptyControl2 = New LakeUI.JustEmptyControl()
        ModernPanel7 = New LakeUI.ModernPanel()
        JustEmptyControl1 = New LakeUI.JustEmptyControl()
        ModernPanel4 = New LakeUI.ModernPanel()
        MarkDownViewer1 = New LakeUI.MarkDownViewer()
        HCL_链接和文档 = New LakeUI.HtmlColorLabel()
        MP_动态栏 = New LakeUI.ModernPanel()
        MarkDownViewer3 = New LakeUI.MarkDownViewer()
        HCL_动态剧场 = New LakeUI.HtmlColorLabel()
        ModernPanel6 = New LakeUI.ModernPanel()
        JustEmptyControl4 = New LakeUI.JustEmptyControl()
        MP_横向置顶标题容器.SuspendLayout()
        Panel1.SuspendLayout()
        ModernPanel1.SuspendLayout()
        MP_1.SuspendLayout()
        ModernPanel5.SuspendLayout()
        ModernPanel9.SuspendLayout()
        ModernPanel8.SuspendLayout()
        ModernPanel7.SuspendLayout()
        ModernPanel4.SuspendLayout()
        MP_动态栏.SuspendLayout()
        ModernPanel6.SuspendLayout()
        SuspendLayout()
        ' 
        ' MP_横向置顶标题容器
        ' 
        MP_横向置顶标题容器.BackColor1 = Color.Empty
        MP_横向置顶标题容器.BorderSize = 0
        MP_横向置顶标题容器.Controls.Add(HCL_主标题和副标题)
        MP_横向置顶标题容器.Controls.Add(Panel1)
        MP_横向置顶标题容器.Controls.Add(MP_图标展示)
        MP_横向置顶标题容器.Dock = DockStyle.Top
        MP_横向置顶标题容器.Location = New Point(5, 5)
        MP_横向置顶标题容器.Name = "MP_横向置顶标题容器"
        MP_横向置顶标题容器.OverlayColor = Color.Empty
        MP_横向置顶标题容器.Padding = New Padding(15)
        MP_横向置顶标题容器.Size = New Size(924, 90)
        MP_横向置顶标题容器.TabIndex = 0
        ' 
        ' HCL_主标题和副标题
        ' 
        HCL_主标题和副标题.AutoSizeMode = AutoSizeMode.GrowAndShrink
        HCL_主标题和副标题.Dock = DockStyle.Fill
        HCL_主标题和副标题.LineSpacing = 5
        HCL_主标题和副标题.Location = New Point(75, 15)
        HCL_主标题和副标题.Margin = New Padding(2)
        HCL_主标题和副标题.Name = "HCL_主标题和副标题"
        HCL_主标题和副标题.Padding = New Padding(15, 0, 0, 0)
        HCL_主标题和副标题.Size = New Size(634, 60)
        HCL_主标题和副标题.TabIndex = 1
        HCL_主标题和副标题.Text = "主标题<br>副标题"
        HCL_主标题和副标题.TextAlign = LakeUI.HtmlColorLabel.TextAlignEnum.MiddleLeft
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.Transparent
        Panel1.BackColor1 = Color.Transparent
        Panel1.BorderSize = 0
        Panel1.TransparentRenderMode = LakeUI.ModernPanel.TransparentRenderModeEnum.SkipWhenFullyTransparent
        Panel1.Controls.Add(MCB_清理内存)
        Panel1.Controls.Add(HCL_作者信息)
        Panel1.Dock = DockStyle.Right
        Panel1.Location = New Point(709, 15)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(200, 60)
        Panel1.TabIndex = 14
        ' 
        ' MCB_清理内存
        ' 
        MCB_清理内存.BackColor = Color.Transparent
        MCB_清理内存.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_清理内存.BorderRadius = 10
        MCB_清理内存.BorderSize = 0
        MCB_清理内存.Dock = DockStyle.Bottom
        MCB_清理内存.DropDownBackdropBlurPasses = 2
        MCB_清理内存.DropDownBackdropBlurRadius = 30
        MCB_清理内存.DropDownBackdropMode = LakeUI.PopupBackdropMode.Auto
        MCB_清理内存.DropDownHoverColor = Color.FromArgb(CByte(20), CByte(220), CByte(220), CByte(220))
        MCB_清理内存.DropDownMode = LakeUI.ModernComboBox.DropDownDisplayMode.Overlay
        MCB_清理内存.DropDownPadding = New Padding(10)
        MCB_清理内存.DropDownSelectedColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_清理内存.DropDownSelectedForeColor = Color.White
        MCB_清理内存.HoverBackColor1 = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        MCB_清理内存.Items.Add("清理 3FUI 内存 (GC)")
        MCB_清理内存.Items.Add("清理 3FUI 内存 (内核)")
        MCB_清理内存.Items.Add("D2D 预算清理")
        MCB_清理内存.Items.Add("D2D 激进清理")
        MCB_清理内存.Items.Add("D2D 全量清理")
        MCB_清理内存.Location = New Point(0, 28)
        MCB_清理内存.Margin = New Padding(2)
        MCB_清理内存.MaxDropDownItems = 15
        MCB_清理内存.Name = "MCB_清理内存"
        MCB_清理内存.Padding = New Padding(10, 0, 10, 0)
        MCB_清理内存.PrefixForeColor = Color.Orange
        MCB_清理内存.PrefixText = "内存 & 显存 清理选项"
        MCB_清理内存.SelectionColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_清理内存.Size = New Size(200, 32)
        MCB_清理内存.TabIndex = 16
        MCB_清理内存.ToolTipGap = -1
        MCB_清理内存.ToolTipMaxWidth = 350
        MCB_清理内存.ToolTipPadding = New Padding(15)
        ' 
        ' HCL_作者信息
        ' 
        HCL_作者信息.AutoSize = True
        HCL_作者信息.AutoSizeMode = AutoSizeMode.GrowAndShrink
        HCL_作者信息.Dock = DockStyle.Fill
        HCL_作者信息.Location = New Point(0, 0)
        HCL_作者信息.Margin = New Padding(2)
        HCL_作者信息.Name = "HCL_作者信息"
        HCL_作者信息.Size = New Size(200, 60)
        HCL_作者信息.TabIndex = 14
        HCL_作者信息.Text = "@湖边的稻草 (1059 Studio)"
        HCL_作者信息.TextAlign = LakeUI.HtmlColorLabel.TextAlignEnum.TopRight
        ' 
        ' MP_图标展示
        ' 
        MP_图标展示.BackColor = Color.Transparent
        MP_图标展示.BackColor1 = Color.Transparent
        MP_图标展示.BorderColor = Color.FromArgb(CByte(56), CByte(56), CByte(56))
        MP_图标展示.BorderRadius = 5
        MP_图标展示.BorderSize = 0
        MP_图标展示.Dock = DockStyle.Left
        MP_图标展示.Image = CType(resources.GetObject("MP_图标展示.Image"), Image)
        MP_图标展示.Location = New Point(15, 15)
        MP_图标展示.Name = "MP_图标展示"
        MP_图标展示.Size = New Size(60, 60)
        MP_图标展示.TabIndex = 0
        ' 
        ' ModernPanel1
        ' 
        ModernPanel1.BackColor = Color.Transparent
        ModernPanel1.BackColor1 = Color.Transparent
        ModernPanel1.BorderRoundCorners = New LakeUI.RoundCorners(False, False, False, False)
        ModernPanel1.BorderSize = 0
        ModernPanel1.Controls.Add(MP_1)
        ModernPanel1.Dock = DockStyle.Fill
        ModernPanel1.Location = New Point(0, 0)
        ModernPanel1.Name = "ModernPanel1"
        ModernPanel1.Padding = New Padding(15)
        ModernPanel1.Size = New Size(964, 650)
        ModernPanel1.TabIndex = 1
        ' 
        ' MP_1
        ' 
        MP_1.BackColor = Color.Transparent
        MP_1.BackColor1 = Color.Transparent
        MP_1.BorderRadius = 10
        MP_1.BorderSize = 0
        MP_1.Controls.Add(ModernPanel5)
        MP_1.Controls.Add(ModernPanel8)
        MP_1.Controls.Add(ModernPanel7)
        MP_1.Controls.Add(ModernPanel4)
        MP_1.Controls.Add(MP_动态栏)
        MP_1.Controls.Add(ModernPanel6)
        MP_1.Controls.Add(MP_横向置顶标题容器)
        MP_1.Dock = DockStyle.Fill
        MP_1.Location = New Point(15, 15)
        MP_1.Name = "MP_1"
        MP_1.OverlayColor = Color.FromArgb(CByte(120), CByte(0), CByte(0), CByte(0))
        MP_1.Size = New Size(934, 620)
        MP_1.TabIndex = 7
        ' 
        ' ModernPanel5
        ' 
        ModernPanel5.BackColor1 = Color.Empty
        ModernPanel5.BorderColor = Color.FromArgb(CByte(80), CByte(220), CByte(220), CByte(220))
        ModernPanel5.BorderSize = 0
        ModernPanel5.TransparentRenderMode = LakeUI.ModernPanel.TransparentRenderModeEnum.SkipWhenFullyTransparent
        ModernPanel5.Controls.Add(MarkDownViewer2)
        ModernPanel5.Controls.Add(HCL_3F生态合集)
        ModernPanel5.Controls.Add(ModernPanel9)
        ModernPanel5.Dock = DockStyle.Fill
        ModernPanel5.Location = New Point(316, 106)
        ModernPanel5.Name = "ModernPanel5"
        ModernPanel5.OverlayColor = Color.Empty
        ModernPanel5.Padding = New Padding(15, 15, 10, 15)
        ModernPanel5.Size = New Size(302, 509)
        ModernPanel5.TabIndex = 4
        ' 
        ' MarkDownViewer2
        ' 
        MarkDownViewer2.BackColor1 = Color.Empty
        MarkDownViewer2.BasePath = Nothing
        MarkDownViewer2.BlockQuoteBarColor = Color.DarkGoldenrod
        MarkDownViewer2.BlockQuoteForeColor = Color.DarkGoldenrod
        MarkDownViewer2.BlockSpacing = 16
        MarkDownViewer2.BoldColor = Color.MediumPurple
        MarkDownViewer2.Dock = DockStyle.Fill
        MarkDownViewer2.Font = New Font("Microsoft YaHei UI", 10F)
        MarkDownViewer2.ForeColor = Color.Gray
        MarkDownViewer2.HeadingColor = Color.OliveDrab
        MarkDownViewer2.InlineLineSpacing = 1
        MarkDownViewer2.LinkColor = Color.OliveDrab
        MarkDownViewer2.LinkUnderlineOffset = 0
        MarkDownViewer2.LinkUnderlineThickness = 2
        MarkDownViewer2.Location = New Point(15, 202)
        MarkDownViewer2.Name = "MarkDownViewer2"
        MarkDownViewer2.ScrollBarColor = Color.Empty
        MarkDownViewer2.ScrollBarHoverColor = Color.Empty
        MarkDownViewer2.ScrollBarTrackColor = Color.Empty
        MarkDownViewer2.ScrollBarWidth = 2
        MarkDownViewer2.Size = New Size(277, 292)
        MarkDownViewer2.TabIndex = 30
        ' 
        ' HCL_3F生态合集
        ' 
        HCL_3F生态合集.AutoSize = True
        HCL_3F生态合集.AutoSizeMode = AutoSizeMode.GrowAndShrink
        HCL_3F生态合集.Dock = DockStyle.Top
        HCL_3F生态合集.Font = New Font("Microsoft YaHei UI", 12F)
        HCL_3F生态合集.Location = New Point(15, 146)
        HCL_3F生态合集.Margin = New Padding(2)
        HCL_3F生态合集.Name = "HCL_3F生态合集"
        HCL_3F生态合集.Padding = New Padding(0, 20, 5, 15)
        HCL_3F生态合集.Size = New Size(277, 56)
        HCL_3F生态合集.TabIndex = 25
        HCL_3F生态合集.Text = "3F 生态合集"
        HCL_3F生态合集.TextAlign = LakeUI.HtmlColorLabel.TextAlignEnum.Center
        ' 
        ' ModernPanel9
        ' 
        ModernPanel9.AutoSize = True
        ModernPanel9.BackColor1 = Color.Empty
        ModernPanel9.BorderSize = 0
        ModernPanel9.TransparentRenderMode = LakeUI.ModernPanel.TransparentRenderModeEnum.SkipWhenFullyTransparent
        ModernPanel9.Controls.Add(MB_更新器更新)
        ModernPanel9.Controls.Add(MB_软件本体更新)
        ModernPanel9.Controls.Add(HCL_软件更新)
        ModernPanel9.Dock = DockStyle.Top
        ModernPanel9.Location = New Point(15, 15)
        ModernPanel9.Name = "ModernPanel9"
        ModernPanel9.Padding = New Padding(0, 0, 5, 0)
        ModernPanel9.Size = New Size(277, 131)
        ModernPanel9.TabIndex = 31
        ' 
        ' MB_更新器更新
        ' 
        MB_更新器更新.BackColor1 = Color.Empty
        MB_更新器更新.BorderRadius = 10
        MB_更新器更新.BorderSize = 0
        MB_更新器更新.Dock = DockStyle.Top
        MB_更新器更新.HoverBackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MB_更新器更新.Location = New Point(0, 81)
        MB_更新器更新.Margin = New Padding(2)
        MB_更新器更新.Name = "MB_更新器更新"
        MB_更新器更新.PressedBackColor1 = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        MB_更新器更新.Size = New Size(272, 50)
        MB_更新器更新.SubText = "体积/版本/下载速度/百分比"
        MB_更新器更新.SubTextForeColor = Color.CornflowerBlue
        MB_更新器更新.TabIndex = 24
        MB_更新器更新.Text = "控制台更新程序 0.0.1"
        MB_更新器更新.TextAlign = LakeUI.ModernButton.TextAlignEnum.Left
        ' 
        ' MB_软件本体更新
        ' 
        MB_软件本体更新.BackColor1 = Color.Empty
        MB_软件本体更新.BorderRadius = 10
        MB_软件本体更新.BorderSize = 0
        MB_软件本体更新.Dock = DockStyle.Top
        MB_软件本体更新.HoverBackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MB_软件本体更新.Location = New Point(0, 31)
        MB_软件本体更新.Margin = New Padding(2)
        MB_软件本体更新.Name = "MB_软件本体更新"
        MB_软件本体更新.PressedBackColor1 = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        MB_软件本体更新.Size = New Size(272, 50)
        MB_软件本体更新.SubText = "体积/版本/下载速度/百分比"
        MB_软件本体更新.SubTextForeColor = Color.YellowGreen
        MB_软件本体更新.TabIndex = 23
        MB_软件本体更新.Text = "[更新来源] 云端版本 6.0.0"
        MB_软件本体更新.TextAlign = LakeUI.ModernButton.TextAlignEnum.Left
        ' 
        ' HCL_软件更新
        ' 
        HCL_软件更新.AutoSize = True
        HCL_软件更新.AutoSizeMode = AutoSizeMode.GrowAndShrink
        HCL_软件更新.Dock = DockStyle.Top
        HCL_软件更新.Font = New Font("Microsoft YaHei UI", 12F)
        HCL_软件更新.Location = New Point(0, 0)
        HCL_软件更新.Margin = New Padding(2)
        HCL_软件更新.Name = "HCL_软件更新"
        HCL_软件更新.Padding = New Padding(0, 0, 0, 10)
        HCL_软件更新.Size = New Size(272, 31)
        HCL_软件更新.TabIndex = 22
        HCL_软件更新.Text = "软件更新"
        HCL_软件更新.TextAlign = LakeUI.HtmlColorLabel.TextAlignEnum.Center
        ' 
        ' ModernPanel8
        ' 
        ModernPanel8.BackColor1 = Color.Empty
        ModernPanel8.BorderSize = 0
        ModernPanel8.TransparentRenderMode = LakeUI.ModernPanel.TransparentRenderModeEnum.SkipWhenFullyTransparent
        ModernPanel8.Controls.Add(JustEmptyControl2)
        ModernPanel8.Dock = DockStyle.Right
        ModernPanel8.Location = New Point(618, 106)
        ModernPanel8.Name = "ModernPanel8"
        ModernPanel8.OverlayColor = Color.Empty
        ModernPanel8.Padding = New Padding(5, 15, 5, 15)
        ModernPanel8.Size = New Size(11, 509)
        ModernPanel8.TabIndex = 7
        ' 
        ' JustEmptyControl2
        ' 
        JustEmptyControl2.BackColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        JustEmptyControl2.Dock = DockStyle.Fill
        JustEmptyControl2.Location = New Point(5, 15)
        JustEmptyControl2.Name = "JustEmptyControl2"
        JustEmptyControl2.Size = New Size(1, 479)
        JustEmptyControl2.TabIndex = 0
        ' 
        ' ModernPanel7
        ' 
        ModernPanel7.BackColor1 = Color.Empty
        ModernPanel7.BorderSize = 0
        ModernPanel7.TransparentRenderMode = LakeUI.ModernPanel.TransparentRenderModeEnum.SkipWhenFullyTransparent
        ModernPanel7.Controls.Add(JustEmptyControl1)
        ModernPanel7.Dock = DockStyle.Left
        ModernPanel7.Location = New Point(305, 106)
        ModernPanel7.Name = "ModernPanel7"
        ModernPanel7.OverlayColor = Color.Empty
        ModernPanel7.Padding = New Padding(5, 15, 5, 15)
        ModernPanel7.Size = New Size(11, 509)
        ModernPanel7.TabIndex = 6
        ' 
        ' JustEmptyControl1
        ' 
        JustEmptyControl1.BackColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        JustEmptyControl1.Dock = DockStyle.Fill
        JustEmptyControl1.Location = New Point(5, 15)
        JustEmptyControl1.Name = "JustEmptyControl1"
        JustEmptyControl1.Size = New Size(1, 479)
        JustEmptyControl1.TabIndex = 0
        ' 
        ' ModernPanel4
        ' 
        ModernPanel4.BackColor1 = Color.Empty
        ModernPanel4.BorderSize = 0
        ModernPanel4.TransparentRenderMode = LakeUI.ModernPanel.TransparentRenderModeEnum.SkipWhenFullyTransparent
        ModernPanel4.Controls.Add(MarkDownViewer1)
        ModernPanel4.Controls.Add(HCL_链接和文档)
        ModernPanel4.Dock = DockStyle.Left
        ModernPanel4.Location = New Point(5, 106)
        ModernPanel4.Name = "ModernPanel4"
        ModernPanel4.OverlayColor = Color.Empty
        ModernPanel4.Padding = New Padding(15, 15, 5, 15)
        ModernPanel4.Size = New Size(300, 509)
        ModernPanel4.TabIndex = 2
        ' 
        ' MarkDownViewer1
        ' 
        MarkDownViewer1.BackColor1 = Color.Empty
        MarkDownViewer1.BasePath = Nothing
        MarkDownViewer1.BlockQuoteBarColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        MarkDownViewer1.BlockQuoteForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        MarkDownViewer1.Dock = DockStyle.Fill
        MarkDownViewer1.Font = New Font("Microsoft YaHei UI", 10F)
        MarkDownViewer1.ForeColor = Color.Silver
        MarkDownViewer1.LinkUnderlineOffset = 0
        MarkDownViewer1.LinkUnderlineThickness = 2
        MarkDownViewer1.Location = New Point(15, 46)
        MarkDownViewer1.Name = "MarkDownViewer1"
        MarkDownViewer1.ScrollBarColor = Color.Empty
        MarkDownViewer1.ScrollBarHoverColor = Color.Empty
        MarkDownViewer1.ScrollBarTrackColor = Color.Empty
        MarkDownViewer1.ScrollBarWidth = 2
        MarkDownViewer1.Size = New Size(280, 448)
        MarkDownViewer1.TabIndex = 1
        ' 
        ' HCL_链接和文档
        ' 
        HCL_链接和文档.AutoSize = True
        HCL_链接和文档.AutoSizeMode = AutoSizeMode.GrowAndShrink
        HCL_链接和文档.Dock = DockStyle.Top
        HCL_链接和文档.Font = New Font("Microsoft YaHei UI", 12F)
        HCL_链接和文档.Location = New Point(15, 15)
        HCL_链接和文档.Margin = New Padding(2)
        HCL_链接和文档.Name = "HCL_链接和文档"
        HCL_链接和文档.Padding = New Padding(0, 0, 5, 10)
        HCL_链接和文档.Size = New Size(280, 31)
        HCL_链接和文档.TabIndex = 0
        HCL_链接和文档.Text = "链接和文档"
        HCL_链接和文档.TextAlign = LakeUI.HtmlColorLabel.TextAlignEnum.Center
        ' 
        ' MP_动态栏
        ' 
        MP_动态栏.BackColor1 = Color.Empty
        MP_动态栏.BorderColor = Color.FromArgb(CByte(80), CByte(220), CByte(220), CByte(220))
        MP_动态栏.BorderSize = 0
        MP_动态栏.TransparentRenderMode = LakeUI.ModernPanel.TransparentRenderModeEnum.SkipWhenFullyTransparent
        MP_动态栏.Controls.Add(MarkDownViewer3)
        MP_动态栏.Controls.Add(HCL_动态剧场)
        MP_动态栏.Dock = DockStyle.Right
        MP_动态栏.Location = New Point(629, 106)
        MP_动态栏.Name = "MP_动态栏"
        MP_动态栏.OverlayColor = Color.Empty
        MP_动态栏.Padding = New Padding(15)
        MP_动态栏.Size = New Size(300, 509)
        MP_动态栏.TabIndex = 5
        ' 
        ' MarkDownViewer3
        ' 
        MarkDownViewer3.BackColor1 = Color.Empty
        MarkDownViewer3.BasePath = Nothing
        MarkDownViewer3.BlockQuoteBarColor = Color.DarkOliveGreen
        MarkDownViewer3.BlockQuoteForeColor = Color.DarkOliveGreen
        MarkDownViewer3.BlockSpacing = 5
        MarkDownViewer3.Dock = DockStyle.Fill
        MarkDownViewer3.Font = New Font("Microsoft YaHei UI", 10F)
        MarkDownViewer3.ForeColor = Color.Gray
        MarkDownViewer3.HeadingColor = Color.Orchid
        MarkDownViewer3.HorizontalRuleColor = Color.FromArgb(CByte(80), CByte(220), CByte(220), CByte(220))
        MarkDownViewer3.HorizontalRuleInset = 0
        MarkDownViewer3.InlineLineSpacing = 1
        MarkDownViewer3.LinkColor = Color.MediumSlateBlue
        MarkDownViewer3.LinkUnderlineOffset = 0
        MarkDownViewer3.Location = New Point(15, 46)
        MarkDownViewer3.Name = "MarkDownViewer3"
        MarkDownViewer3.ScrollBarColor = Color.Empty
        MarkDownViewer3.ScrollBarHoverColor = Color.Empty
        MarkDownViewer3.ScrollBarTrackColor = Color.Empty
        MarkDownViewer3.ScrollBarWidth = 2
        MarkDownViewer3.Size = New Size(270, 448)
        MarkDownViewer3.TabIndex = 3
        ' 
        ' HCL_动态剧场
        ' 
        HCL_动态剧场.AutoSize = True
        HCL_动态剧场.AutoSizeMode = AutoSizeMode.GrowAndShrink
        HCL_动态剧场.Dock = DockStyle.Top
        HCL_动态剧场.Font = New Font("Microsoft YaHei UI", 12F)
        HCL_动态剧场.Location = New Point(15, 15)
        HCL_动态剧场.Margin = New Padding(2)
        HCL_动态剧场.Name = "HCL_动态剧场"
        HCL_动态剧场.Padding = New Padding(0, 0, 5, 10)
        HCL_动态剧场.Size = New Size(270, 31)
        HCL_动态剧场.TabIndex = 4
        HCL_动态剧场.Text = "动态剧场"
        HCL_动态剧场.TextAlign = LakeUI.HtmlColorLabel.TextAlignEnum.Center
        ' 
        ' ModernPanel6
        ' 
        ModernPanel6.BackColor1 = Color.Empty
        ModernPanel6.BorderSize = 0
        ModernPanel6.TransparentRenderMode = LakeUI.ModernPanel.TransparentRenderModeEnum.SkipWhenFullyTransparent
        ModernPanel6.Controls.Add(JustEmptyControl4)
        ModernPanel6.Dock = DockStyle.Top
        ModernPanel6.Location = New Point(5, 95)
        ModernPanel6.Name = "ModernPanel6"
        ModernPanel6.OverlayColor = Color.Empty
        ModernPanel6.Padding = New Padding(15, 5, 15, 5)
        ModernPanel6.Size = New Size(924, 11)
        ModernPanel6.TabIndex = 1
        ' 
        ' JustEmptyControl4
        ' 
        JustEmptyControl4.BackColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        JustEmptyControl4.Dock = DockStyle.Fill
        JustEmptyControl4.Location = New Point(15, 5)
        JustEmptyControl4.Name = "JustEmptyControl4"
        JustEmptyControl4.Size = New Size(894, 1)
        JustEmptyControl4.TabIndex = 0
        ' 
        ' Form_v6_起始页面
        ' 
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.FromArgb(CByte(24), CByte(24), CByte(24))
        BackgroundImageLayout = ImageLayout.None
        ClientSize = New Size(964, 650)
        Controls.Add(ModernPanel1)
        Font = New Font("Microsoft YaHei UI", 10F)
        ForeColor = Color.Silver
        Name = "Form_v6_起始页面"
        Text = "Form_v6_起始页面"
        MP_横向置顶标题容器.ResumeLayout(False)
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        ModernPanel1.ResumeLayout(False)
        MP_1.ResumeLayout(False)
        ModernPanel5.ResumeLayout(False)
        ModernPanel5.PerformLayout()
        ModernPanel9.ResumeLayout(False)
        ModernPanel9.PerformLayout()
        ModernPanel8.ResumeLayout(False)
        ModernPanel7.ResumeLayout(False)
        ModernPanel4.ResumeLayout(False)
        ModernPanel4.PerformLayout()
        MP_动态栏.ResumeLayout(False)
        MP_动态栏.PerformLayout()
        ModernPanel6.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents MP_横向置顶标题容器 As LakeUI.ModernPanel
    Friend WithEvents MP_图标展示 As LakeUI.ModernPanel
    Friend WithEvents HCL_主标题和副标题 As LakeUI.HtmlColorLabel
    Friend WithEvents ModernPanel1 As LakeUI.ModernPanel
    Friend WithEvents Panel1 As LakeUI.ModernPanel
    Friend WithEvents HCL_作者信息 As LakeUI.HtmlColorLabel
    Friend WithEvents MCB_清理内存 As LakeUI.ModernComboBox
    Friend WithEvents ModernPanel4 As LakeUI.ModernPanel
    Friend WithEvents ModernPanel5 As LakeUI.ModernPanel
    Friend WithEvents MP_动态栏 As LakeUI.ModernPanel
    Friend WithEvents HCL_链接和文档 As LakeUI.HtmlColorLabel
    Friend WithEvents ModernButton8 As LakeUI.ModernButton
    Friend WithEvents HCL_3F生态合集 As LakeUI.HtmlColorLabel
    Friend WithEvents MP_1 As LakeUI.ModernPanel
    Friend WithEvents ModernPanel6 As LakeUI.ModernPanel
    Friend WithEvents JustEmptyControl4 As LakeUI.JustEmptyControl
    Friend WithEvents ModernPanel8 As LakeUI.ModernPanel
    Friend WithEvents JustEmptyControl2 As LakeUI.JustEmptyControl
    Friend WithEvents ModernPanel7 As LakeUI.ModernPanel
    Friend WithEvents JustEmptyControl1 As LakeUI.JustEmptyControl
    Friend WithEvents MarkDownViewer1 As LakeUI.MarkDownViewer
    Friend WithEvents MarkDownViewer2 As LakeUI.MarkDownViewer
    Friend WithEvents MarkDownViewer3 As LakeUI.MarkDownViewer
    Friend WithEvents ModernPanel9 As LakeUI.ModernPanel
    Friend WithEvents MB_更新器更新 As LakeUI.ModernButton
    Friend WithEvents MB_软件本体更新 As LakeUI.ModernButton
    Friend WithEvents HCL_软件更新 As LakeUI.HtmlColorLabel
    Friend WithEvents HCL_动态剧场 As LakeUI.HtmlColorLabel
End Class

