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
        ModernPanel2 = New LakeUI.ModernPanel()
        HtmlColorLabel1 = New LakeUI.HtmlColorLabel()
        Panel1 = New LakeUI.ModernPanel()
        MCB_清理内存 = New LakeUI.ModernComboBox()
        HtmlColorLabel2 = New LakeUI.HtmlColorLabel()
        ModernPanel3 = New LakeUI.ModernPanel()
        ModernPanel1 = New LakeUI.ModernPanel()
        MP_1 = New LakeUI.ModernPanel()
        ModernPanel5 = New LakeUI.ModernPanel()
        MarkDownViewer2 = New LakeUI.MarkDownViewer()
        HtmlColorLabel7 = New LakeUI.HtmlColorLabel()
        ModernPanel9 = New LakeUI.ModernPanel()
        MB_更新器更新 = New LakeUI.ModernButton()
        MB_软件本体更新 = New LakeUI.ModernButton()
        HtmlColorLabel4 = New LakeUI.HtmlColorLabel()
        ModernPanel8 = New LakeUI.ModernPanel()
        JustEmptyControl2 = New LakeUI.JustEmptyControl()
        ModernPanel7 = New LakeUI.ModernPanel()
        JustEmptyControl1 = New LakeUI.JustEmptyControl()
        ModernPanel4 = New LakeUI.ModernPanel()
        MarkDownViewer1 = New LakeUI.MarkDownViewer()
        HtmlColorLabel3 = New LakeUI.HtmlColorLabel()
        MP_新闻列表 = New LakeUI.ModernPanel()
        MarkDownViewer3 = New LakeUI.MarkDownViewer()
        HtmlColorLabel6 = New LakeUI.HtmlColorLabel()
        ModernPanel6 = New LakeUI.ModernPanel()
        JustEmptyControl4 = New LakeUI.JustEmptyControl()
        ModernPanel2.SuspendLayout()
        Panel1.SuspendLayout()
        ModernPanel1.SuspendLayout()
        MP_1.SuspendLayout()
        ModernPanel5.SuspendLayout()
        ModernPanel9.SuspendLayout()
        ModernPanel8.SuspendLayout()
        ModernPanel7.SuspendLayout()
        ModernPanel4.SuspendLayout()
        MP_新闻列表.SuspendLayout()
        ModernPanel6.SuspendLayout()
        SuspendLayout()
        ' 
        ' ModernPanel2
        ' 
        ModernPanel2.BackColor1 = Color.Empty
        ModernPanel2.BorderSize = 0
        ModernPanel2.Controls.Add(HtmlColorLabel1)
        ModernPanel2.Controls.Add(Panel1)
        ModernPanel2.Controls.Add(ModernPanel3)
        ModernPanel2.Dock = DockStyle.Top
        ModernPanel2.Location = New Point(5, 5)
        ModernPanel2.Name = "ModernPanel2"
        ModernPanel2.OverlayColor = Color.Empty
        ModernPanel2.Padding = New Padding(15)
        ModernPanel2.Size = New Size(924, 90)
        ModernPanel2.TabIndex = 0
        ' 
        ' HtmlColorLabel1
        ' 
        HtmlColorLabel1.AutoSizeMode = AutoSizeMode.GrowAndShrink
        HtmlColorLabel1.Dock = DockStyle.Fill
        HtmlColorLabel1.LineSpacing = 5
        HtmlColorLabel1.Location = New Point(75, 15)
        HtmlColorLabel1.Margin = New Padding(2)
        HtmlColorLabel1.Name = "HtmlColorLabel1"
        HtmlColorLabel1.Padding = New Padding(15, 0, 0, 0)
        HtmlColorLabel1.Size = New Size(634, 60)
        HtmlColorLabel1.TabIndex = 1
        HtmlColorLabel1.Text = "主标题<br>副标题"
        HtmlColorLabel1.TextAlign = LakeUI.HtmlColorLabel.TextAlignEnum.MiddleLeft
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.Transparent
        Panel1.BackColor1 = Color.Transparent
        Panel1.BorderSize = 0
        Panel1.Controls.Add(MCB_清理内存)
        Panel1.Controls.Add(HtmlColorLabel2)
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
        MCB_清理内存.Margin = New Padding(2, 2, 2, 2)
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
        ' HtmlColorLabel2
        ' 
        HtmlColorLabel2.AutoSize = True
        HtmlColorLabel2.AutoSizeMode = AutoSizeMode.GrowAndShrink
        HtmlColorLabel2.Dock = DockStyle.Fill
        HtmlColorLabel2.Location = New Point(0, 0)
        HtmlColorLabel2.Margin = New Padding(2)
        HtmlColorLabel2.Name = "HtmlColorLabel2"
        HtmlColorLabel2.Size = New Size(200, 60)
        HtmlColorLabel2.TabIndex = 14
        HtmlColorLabel2.Text = "@湖边的稻草 (1059 Studio)"
        HtmlColorLabel2.TextAlign = LakeUI.HtmlColorLabel.TextAlignEnum.TopRight
        ' 
        ' ModernPanel3
        ' 
        ModernPanel3.BackColor = Color.Transparent
        ModernPanel3.BackColor1 = Color.Transparent
        ModernPanel3.BorderColor = Color.FromArgb(CByte(56), CByte(56), CByte(56))
        ModernPanel3.BorderRadius = 5
        ModernPanel3.BorderSize = 0
        ModernPanel3.Dock = DockStyle.Left
        ModernPanel3.Image = CType(resources.GetObject("ModernPanel3.Image"), Image)
        ModernPanel3.Location = New Point(15, 15)
        ModernPanel3.Name = "ModernPanel3"
        ModernPanel3.Size = New Size(60, 60)
        ModernPanel3.TabIndex = 0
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
        MP_1.Controls.Add(MP_新闻列表)
        MP_1.Controls.Add(ModernPanel6)
        MP_1.Controls.Add(ModernPanel2)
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
        ModernPanel5.Controls.Add(MarkDownViewer2)
        ModernPanel5.Controls.Add(HtmlColorLabel7)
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
        MarkDownViewer2.AllowSmoothScroll = True
        MarkDownViewer2.BackColor1 = Color.Empty
        MarkDownViewer2.BasePath = Nothing
        MarkDownViewer2.BlockQuoteBarColor = Color.DarkGoldenrod
        MarkDownViewer2.BlockQuoteForeColor = Color.DarkGoldenrod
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
        ' HtmlColorLabel7
        ' 
        HtmlColorLabel7.AutoSize = True
        HtmlColorLabel7.AutoSizeMode = AutoSizeMode.GrowAndShrink
        HtmlColorLabel7.Dock = DockStyle.Top
        HtmlColorLabel7.Font = New Font("Microsoft YaHei UI", 12F)
        HtmlColorLabel7.Location = New Point(15, 146)
        HtmlColorLabel7.Margin = New Padding(2)
        HtmlColorLabel7.Name = "HtmlColorLabel7"
        HtmlColorLabel7.Padding = New Padding(0, 20, 5, 15)
        HtmlColorLabel7.Size = New Size(277, 56)
        HtmlColorLabel7.TabIndex = 25
        HtmlColorLabel7.Text = "3F 生态合集"
        HtmlColorLabel7.TextAlign = LakeUI.HtmlColorLabel.TextAlignEnum.Center
        ' 
        ' ModernPanel9
        ' 
        ModernPanel9.AutoSize = True
        ModernPanel9.BackColor1 = Color.Empty
        ModernPanel9.BorderSize = 0
        ModernPanel9.Controls.Add(MB_更新器更新)
        ModernPanel9.Controls.Add(MB_软件本体更新)
        ModernPanel9.Controls.Add(HtmlColorLabel4)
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
        ' HtmlColorLabel4
        ' 
        HtmlColorLabel4.AutoSize = True
        HtmlColorLabel4.AutoSizeMode = AutoSizeMode.GrowAndShrink
        HtmlColorLabel4.Dock = DockStyle.Top
        HtmlColorLabel4.Font = New Font("Microsoft YaHei UI", 12F)
        HtmlColorLabel4.Location = New Point(0, 0)
        HtmlColorLabel4.Margin = New Padding(2)
        HtmlColorLabel4.Name = "HtmlColorLabel4"
        HtmlColorLabel4.Padding = New Padding(0, 0, 0, 10)
        HtmlColorLabel4.Size = New Size(272, 31)
        HtmlColorLabel4.TabIndex = 22
        HtmlColorLabel4.Text = "软件更新"
        HtmlColorLabel4.TextAlign = LakeUI.HtmlColorLabel.TextAlignEnum.Center
        ' 
        ' ModernPanel8
        ' 
        ModernPanel8.BackColor1 = Color.Empty
        ModernPanel8.BorderSize = 0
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
        ModernPanel4.Controls.Add(MarkDownViewer1)
        ModernPanel4.Controls.Add(HtmlColorLabel3)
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
        MarkDownViewer1.AllowSmoothScroll = True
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
        ' HtmlColorLabel3
        ' 
        HtmlColorLabel3.AutoSize = True
        HtmlColorLabel3.AutoSizeMode = AutoSizeMode.GrowAndShrink
        HtmlColorLabel3.Dock = DockStyle.Top
        HtmlColorLabel3.Font = New Font("Microsoft YaHei UI", 12F)
        HtmlColorLabel3.Location = New Point(15, 15)
        HtmlColorLabel3.Margin = New Padding(2)
        HtmlColorLabel3.Name = "HtmlColorLabel3"
        HtmlColorLabel3.Padding = New Padding(0, 0, 5, 10)
        HtmlColorLabel3.Size = New Size(280, 31)
        HtmlColorLabel3.TabIndex = 0
        HtmlColorLabel3.Text = "链接和文档"
        HtmlColorLabel3.TextAlign = LakeUI.HtmlColorLabel.TextAlignEnum.Center
        ' 
        ' MP_新闻列表
        ' 
        MP_新闻列表.BackColor1 = Color.Empty
        MP_新闻列表.BorderColor = Color.FromArgb(CByte(80), CByte(220), CByte(220), CByte(220))
        MP_新闻列表.BorderSize = 0
        MP_新闻列表.Controls.Add(MarkDownViewer3)
        MP_新闻列表.Controls.Add(HtmlColorLabel6)
        MP_新闻列表.Dock = DockStyle.Right
        MP_新闻列表.Location = New Point(629, 106)
        MP_新闻列表.Name = "MP_新闻列表"
        MP_新闻列表.OverlayColor = Color.Empty
        MP_新闻列表.Padding = New Padding(5, 15, 15, 15)
        MP_新闻列表.Size = New Size(300, 509)
        MP_新闻列表.TabIndex = 5
        ' 
        ' MarkDownViewer3
        ' 
        MarkDownViewer3.AllowSmoothScroll = True
        MarkDownViewer3.BackColor1 = Color.Empty
        MarkDownViewer3.BasePath = Nothing
        MarkDownViewer3.BlockQuoteBarColor = Color.DarkOliveGreen
        MarkDownViewer3.BlockQuoteForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        MarkDownViewer3.BlockSpacing = 5
        MarkDownViewer3.Dock = DockStyle.Fill
        MarkDownViewer3.Font = New Font("Microsoft YaHei UI", 10F)
        MarkDownViewer3.ForeColor = Color.Gray
        MarkDownViewer3.HeadingColor = Color.Orchid
        MarkDownViewer3.HorizontalRuleColor = Color.FromArgb(CByte(80), CByte(220), CByte(220), CByte(220))
        MarkDownViewer3.InlineLineSpacing = 1
        MarkDownViewer3.LinkColor = Color.MediumSlateBlue
        MarkDownViewer3.LinkUnderlineOffset = 0
        MarkDownViewer3.Location = New Point(5, 46)
        MarkDownViewer3.Name = "MarkDownViewer3"
        MarkDownViewer3.ScrollBarColor = Color.Empty
        MarkDownViewer3.ScrollBarHoverColor = Color.Empty
        MarkDownViewer3.ScrollBarTrackColor = Color.Empty
        MarkDownViewer3.ScrollBarWidth = 2
        MarkDownViewer3.Size = New Size(280, 448)
        MarkDownViewer3.TabIndex = 3
        ' 
        ' HtmlColorLabel6
        ' 
        HtmlColorLabel6.AutoSize = True
        HtmlColorLabel6.AutoSizeMode = AutoSizeMode.GrowAndShrink
        HtmlColorLabel6.Dock = DockStyle.Top
        HtmlColorLabel6.Font = New Font("Microsoft YaHei UI", 12F)
        HtmlColorLabel6.Location = New Point(5, 15)
        HtmlColorLabel6.Margin = New Padding(2)
        HtmlColorLabel6.Name = "HtmlColorLabel6"
        HtmlColorLabel6.Padding = New Padding(5, 0, 0, 10)
        HtmlColorLabel6.Size = New Size(280, 31)
        HtmlColorLabel6.TabIndex = 2
        HtmlColorLabel6.Text = "动态剧场"
        HtmlColorLabel6.TextAlign = LakeUI.HtmlColorLabel.TextAlignEnum.Center
        ' 
        ' ModernPanel6
        ' 
        ModernPanel6.BackColor1 = Color.Empty
        ModernPanel6.BorderSize = 0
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
        ModernPanel2.ResumeLayout(False)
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
        MP_新闻列表.ResumeLayout(False)
        MP_新闻列表.PerformLayout()
        ModernPanel6.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents ModernPanel2 As LakeUI.ModernPanel
    Friend WithEvents ModernPanel3 As LakeUI.ModernPanel
    Friend WithEvents HtmlColorLabel1 As LakeUI.HtmlColorLabel
    Friend WithEvents ModernPanel1 As LakeUI.ModernPanel
    Friend WithEvents Panel1 As LakeUI.ModernPanel
    Friend WithEvents HtmlColorLabel2 As LakeUI.HtmlColorLabel
    Friend WithEvents MCB_清理内存 As LakeUI.ModernComboBox
    Friend WithEvents ModernPanel4 As LakeUI.ModernPanel
    Friend WithEvents ModernPanel5 As LakeUI.ModernPanel
    Friend WithEvents MP_新闻列表 As LakeUI.ModernPanel
    Friend WithEvents HtmlColorLabel3 As LakeUI.HtmlColorLabel
    Friend WithEvents ModernButton8 As LakeUI.ModernButton
    Friend WithEvents HtmlColorLabel6 As LakeUI.HtmlColorLabel
    Friend WithEvents HtmlColorLabel7 As LakeUI.HtmlColorLabel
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
    Friend WithEvents HtmlColorLabel4 As LakeUI.HtmlColorLabel
End Class