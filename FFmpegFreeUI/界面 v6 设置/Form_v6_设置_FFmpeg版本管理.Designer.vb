<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form_v6_设置_FFmpeg版本管理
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
        Dim ListColumn1 As LakeUI.UltraDetailListView.ListColumn = New LakeUI.UltraDetailListView.ListColumn()
        Dim ListColumn2 As LakeUI.UltraDetailListView.ListColumn = New LakeUI.UltraDetailListView.ListColumn()
        Dim ListColumn3 As LakeUI.UltraDetailListView.ListColumn = New LakeUI.UltraDetailListView.ListColumn()
        Dim ListColumn4 As LakeUI.UltraDetailListView.ListColumn = New LakeUI.UltraDetailListView.ListColumn()
        Dim ListGroup1 As LakeUI.UltraDetailListView.ListGroup = New LakeUI.UltraDetailListView.ListGroup()
        Dim ListGroup2 As LakeUI.UltraDetailListView.ListGroup = New LakeUI.UltraDetailListView.ListGroup()
        Dim ListGroup3 As LakeUI.UltraDetailListView.ListGroup = New LakeUI.UltraDetailListView.ListGroup()
        Dim ModernMenuItem1 As LakeUI.ModernContextMenu.ModernMenuItem = New LakeUI.ModernContextMenu.ModernMenuItem()
        Dim ModernMenuItem2 As LakeUI.ModernContextMenu.ModernMenuItem = New LakeUI.ModernContextMenu.ModernMenuItem()
        Dim ModernMenuItem3 As LakeUI.ModernContextMenu.ModernMenuItem = New LakeUI.ModernContextMenu.ModernMenuItem()
        Dim ModernMenuItem4 As LakeUI.ModernContextMenu.ModernMenuItem = New LakeUI.ModernContextMenu.ModernMenuItem()
        Dim ModernMenuItem5 As LakeUI.ModernContextMenu.ModernMenuItem = New LakeUI.ModernContextMenu.ModernMenuItem()
        Dim ModernMenuItem6 As LakeUI.ModernContextMenu.ModernMenuItem = New LakeUI.ModernContextMenu.ModernMenuItem()
        Dim ModernMenuItem7 As LakeUI.ModernContextMenu.ModernMenuItem = New LakeUI.ModernContextMenu.ModernMenuItem()
        Dim ModernMenuItem8 As LakeUI.ModernContextMenu.ModernMenuItem = New LakeUI.ModernContextMenu.ModernMenuItem()
        Dim ModernMenuItem9 As LakeUI.ModernContextMenu.ModernMenuItem = New LakeUI.ModernContextMenu.ModernMenuItem()
        Dim ModernMenuItem10 As LakeUI.ModernContextMenu.ModernMenuItem = New LakeUI.ModernContextMenu.ModernMenuItem()
        ModernPanel1 = New LakeUI.ModernPanel()
        UltraDetailListView1 = New LakeUI.UltraDetailListView()
        ModernPanel2 = New LakeUI.ModernPanel()
        MB_重置选中项所用功能 = New LakeUI.ModernButton()
        JustEmptyControl2 = New LakeUI.JustEmptyControl()
        MB_移除 = New LakeUI.ModernButton()
        JustEmptyControl1 = New LakeUI.JustEmptyControl()
        MB_添加新FFmpeg = New LakeUI.ModernButton()
        HtmlColorLabel1 = New LakeUI.HtmlColorLabel()
        右键菜单 = New LakeUI.ModernContextMenu()
        ModernPanel1.SuspendLayout()
        ModernPanel2.SuspendLayout()
        SuspendLayout()
        ' 
        ' ModernPanel1
        ' 
        ModernPanel1.BackColor = Color.Transparent
        ModernPanel1.BackColor1 = Color.Transparent
        ModernPanel1.BorderSize = 0
        ModernPanel1.Controls.Add(UltraDetailListView1)
        ModernPanel1.Controls.Add(ModernPanel2)
        ModernPanel1.Controls.Add(HtmlColorLabel1)
        ModernPanel1.Dock = DockStyle.Fill
        ModernPanel1.Location = New Point(0, 0)
        ModernPanel1.Name = "ModernPanel1"
        ModernPanel1.Padding = New Padding(20)
        ModernPanel1.Size = New Size(803, 605)
        ModernPanel1.TabIndex = 0
        ' 
        ' UltraDetailListView1
        ' 
        UltraDetailListView1.AllowDrop = True
        UltraDetailListView1.AllowSmoothScroll = True
        UltraDetailListView1.BackgroundColor = Color.Empty
        UltraDetailListView1.BorderSize = 0
        ListColumn1.AllowLabelEdit = True
        ListColumn1.Text = "版本来源"
        ListColumn1.Width = 200
        ListColumn1.WordWrapHeightFixed = True
        ListColumn2.Text = "包含组件"
        ListColumn2.WordWrapHeightFixed = True
        ListColumn3.Text = "形式"
        ListColumn3.WordWrapHeightFixed = True
        ListColumn4.Text = "所用功能"
        ListColumn4.Width = 150
        UltraDetailListView1.Columns.Add(ListColumn1)
        UltraDetailListView1.Columns.Add(ListColumn2)
        UltraDetailListView1.Columns.Add(ListColumn3)
        UltraDetailListView1.Columns.Add(ListColumn4)
        UltraDetailListView1.ContentPadding = New Padding(0)
        UltraDetailListView1.Dock = DockStyle.Fill
        UltraDetailListView1.DragSelectZoneRatio = 0.5F
        UltraDetailListView1.GroupBackColor = Color.Transparent
        UltraDetailListView1.GroupBorderColor = Color.Silver
        UltraDetailListView1.GroupForeColor = Color.Silver
        UltraDetailListView1.GroupHeight = 36
        ListGroup1.ForeColor = Color.Orange
        ListGroup1.Name = "当前目录"
        ListGroup1.Text = "当前目录"
        ListGroup2.ForeColor = Color.YellowGreen
        ListGroup2.Name = "环境变量"
        ListGroup2.Text = "环境变量"
        ListGroup3.ForeColor = Color.MediumSlateBlue
        ListGroup3.Name = "自定义"
        ListGroup3.Text = "自定义"
        UltraDetailListView1.Groups.Add(ListGroup1)
        UltraDetailListView1.Groups.Add(ListGroup2)
        UltraDetailListView1.Groups.Add(ListGroup3)
        UltraDetailListView1.HeaderBackColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        UltraDetailListView1.HeaderBorderColor = Color.Empty
        UltraDetailListView1.HeaderHeight = 36
        UltraDetailListView1.ItemPadding = New Padding(10)
        UltraDetailListView1.ItemSelectedBackColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        UltraDetailListView1.Location = New Point(20, 95)
        UltraDetailListView1.Margin = New Padding(2)
        UltraDetailListView1.MoreIndicatorColor = Color.FromArgb(CByte(120), CByte(220), CByte(220), CByte(220))
        UltraDetailListView1.MultiSelect = False
        UltraDetailListView1.Name = "UltraDetailListView1"
        UltraDetailListView1.ScrollBarThumbColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        UltraDetailListView1.ScrollBarThumbHoverColor = Color.FromArgb(CByte(120), CByte(220), CByte(220), CByte(220))
        UltraDetailListView1.ScrollBarTrackColor = Color.FromArgb(CByte(20), CByte(220), CByte(220), CByte(220))
        UltraDetailListView1.SelectionRectBorderColor = Color.FromArgb(CByte(80), CByte(220), CByte(220), CByte(220))
        UltraDetailListView1.SelectionRectFillColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        UltraDetailListView1.Size = New Size(763, 490)
        UltraDetailListView1.TabIndex = 28
        ' 
        ' ModernPanel2
        ' 
        ModernPanel2.BackColor = Color.Transparent
        ModernPanel2.BackColor1 = Color.Transparent
        ModernPanel2.BorderSize = 0
        ModernPanel2.Controls.Add(MB_重置选中项所用功能)
        ModernPanel2.Controls.Add(JustEmptyControl2)
        ModernPanel2.Controls.Add(MB_移除)
        ModernPanel2.Controls.Add(JustEmptyControl1)
        ModernPanel2.Controls.Add(MB_添加新FFmpeg)
        ModernPanel2.Dock = DockStyle.Top
        ModernPanel2.Location = New Point(20, 53)
        ModernPanel2.Name = "ModernPanel2"
        ModernPanel2.Padding = New Padding(0, 0, 0, 10)
        ModernPanel2.Size = New Size(763, 42)
        ModernPanel2.TabIndex = 27
        ' 
        ' MB_重置选中项所用功能
        ' 
        MB_重置选中项所用功能.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MB_重置选中项所用功能.BorderRadius = 10
        MB_重置选中项所用功能.BorderSize = 0
        MB_重置选中项所用功能.Dock = DockStyle.Left
        MB_重置选中项所用功能.HoverBackColor1 = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        MB_重置选中项所用功能.Location = New Point(250, 0)
        MB_重置选中项所用功能.Margin = New Padding(2)
        MB_重置选中项所用功能.Name = "MB_重置选中项所用功能"
        MB_重置选中项所用功能.PressedBackColor1 = Color.FromArgb(CByte(80), CByte(220), CByte(220), CByte(220))
        MB_重置选中项所用功能.Size = New Size(100, 32)
        MB_重置选中项所用功能.TabIndex = 7
        MB_重置选中项所用功能.Text = "重置功能"
        ' 
        ' JustEmptyControl2
        ' 
        JustEmptyControl2.Dock = DockStyle.Left
        JustEmptyControl2.Location = New Point(240, 0)
        JustEmptyControl2.Name = "JustEmptyControl2"
        JustEmptyControl2.Size = New Size(10, 32)
        JustEmptyControl2.TabIndex = 6
        ' 
        ' MB_移除
        ' 
        MB_移除.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MB_移除.BorderRadius = 10
        MB_移除.BorderSize = 0
        MB_移除.Dock = DockStyle.Left
        MB_移除.HoverBackColor1 = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        MB_移除.Location = New Point(160, 0)
        MB_移除.Margin = New Padding(2)
        MB_移除.Name = "MB_移除"
        MB_移除.PressedBackColor1 = Color.FromArgb(CByte(80), CByte(220), CByte(220), CByte(220))
        MB_移除.Size = New Size(80, 32)
        MB_移除.TabIndex = 5
        MB_移除.Text = "移除"
        ' 
        ' JustEmptyControl1
        ' 
        JustEmptyControl1.Dock = DockStyle.Left
        JustEmptyControl1.Location = New Point(150, 0)
        JustEmptyControl1.Name = "JustEmptyControl1"
        JustEmptyControl1.Size = New Size(10, 32)
        JustEmptyControl1.TabIndex = 2
        ' 
        ' MB_添加新FFmpeg
        ' 
        MB_添加新FFmpeg.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MB_添加新FFmpeg.BorderRadius = 10
        MB_添加新FFmpeg.BorderSize = 0
        MB_添加新FFmpeg.Dock = DockStyle.Left
        MB_添加新FFmpeg.HoverBackColor1 = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        MB_添加新FFmpeg.Location = New Point(0, 0)
        MB_添加新FFmpeg.Margin = New Padding(2)
        MB_添加新FFmpeg.Name = "MB_添加新FFmpeg"
        MB_添加新FFmpeg.PressedBackColor1 = Color.FromArgb(CByte(80), CByte(220), CByte(220), CByte(220))
        MB_添加新FFmpeg.Size = New Size(150, 32)
        MB_添加新FFmpeg.TabIndex = 0
        MB_添加新FFmpeg.Text = "添加新 FFmpeg"
        ' 
        ' HtmlColorLabel1
        ' 
        HtmlColorLabel1.AutoSize = True
        HtmlColorLabel1.AutoSizeMode = AutoSizeMode.GrowAndShrink
        HtmlColorLabel1.Dock = DockStyle.Top
        HtmlColorLabel1.ForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        HtmlColorLabel1.LineSpacing = 3
        HtmlColorLabel1.Location = New Point(20, 20)
        HtmlColorLabel1.Margin = New Padding(2)
        HtmlColorLabel1.Name = "HtmlColorLabel1"
        HtmlColorLabel1.Padding = New Padding(0, 0, 0, 10)
        HtmlColorLabel1.Size = New Size(763, 33)
        HtmlColorLabel1.TabIndex = 26
        HtmlColorLabel1.Text = "<span style=""font-size:13; color:Silver"">管理 FFmpeg 版本</span>   可对不同的功能使用不同的 FFmpeg，选中后在右键菜单中选择"
        ' 
        ' 右键菜单
        ' 
        右键菜单.BackdropBlurPasses = 2
        右键菜单.BackdropBlurRadius = 30
        右键菜单.BackdropMode = LakeUI.ModernContextMenu.BackdropModeEnum.Auto
        右键菜单.BackdropNoiseOpacity = CByte(0)
        右键菜单.BackdropTintColor = Color.FromArgb(CByte(40), CByte(0), CByte(0), CByte(0))
        右键菜单.BorderColor = Color.FromArgb(CByte(80), CByte(220), CByte(220), CByte(220))
        右键菜单.DescriptionFont = New Font("Microsoft YaHei UI", 10F)
        右键菜单.DescriptionForeColor = Color.Orange
        右键菜单.HoverBackColor = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        右键菜单.HoverRadius = 5
        右键菜单.IconSize = 0
        右键菜单.ItemHeight = 28
        右键菜单.ItemPadding = New Padding(10, 0, 10, 0)
        ModernMenuItem1.Font = Nothing
        ModernMenuItem1.IsDescription = True
        ModernMenuItem1.Text = "未设置时按照 主要任务 -> 系统自动找 依次回退"
        ModernMenuItem2.Font = Nothing
        ModernMenuItem2.IsSeparator = True
        ModernMenuItem3.CloseOnClick = False
        ModernMenuItem3.Font = Nothing
        ModernMenuItem3.Text = "主要编码任务"
        ModernMenuItem3.ToggleCheckOnClick = True
        ModernMenuItem4.CloseOnClick = False
        ModernMenuItem4.Font = Nothing
        ModernMenuItem4.Text = "媒体信息"
        ModernMenuItem4.ToggleCheckOnClick = True
        ModernMenuItem5.CloseOnClick = False
        ModernMenuItem5.Font = Nothing
        ModernMenuItem5.Text = "调试播放器"
        ModernMenuItem5.ToggleCheckOnClick = True
        ModernMenuItem6.CloseOnClick = False
        ModernMenuItem6.Font = Nothing
        ModernMenuItem6.Text = "合并"
        ModernMenuItem6.ToggleCheckOnClick = True
        ModernMenuItem7.CloseOnClick = False
        ModernMenuItem7.Font = Nothing
        ModernMenuItem7.Text = "混流"
        ModernMenuItem7.ToggleCheckOnClick = True
        ModernMenuItem8.CloseOnClick = False
        ModernMenuItem8.Font = Nothing
        ModernMenuItem8.Text = "抽流"
        ModernMenuItem8.ToggleCheckOnClick = True
        ModernMenuItem9.CloseOnClick = False
        ModernMenuItem9.Font = Nothing
        ModernMenuItem9.Text = "质量评测"
        ModernMenuItem9.ToggleCheckOnClick = True
        ModernMenuItem10.CloseOnClick = False
        ModernMenuItem10.Font = Nothing
        ModernMenuItem10.Text = "比特率可视化"
        ModernMenuItem10.ToggleCheckOnClick = True
        右键菜单.Items.Add(ModernMenuItem1)
        右键菜单.Items.Add(ModernMenuItem2)
        右键菜单.Items.Add(ModernMenuItem3)
        右键菜单.Items.Add(ModernMenuItem4)
        右键菜单.Items.Add(ModernMenuItem5)
        右键菜单.Items.Add(ModernMenuItem6)
        右键菜单.Items.Add(ModernMenuItem7)
        右键菜单.Items.Add(ModernMenuItem8)
        右键菜单.Items.Add(ModernMenuItem9)
        右键菜单.Items.Add(ModernMenuItem10)
        右键菜单.MenuFont = New Font("Microsoft YaHei UI", 10F)
        右键菜单.MenuPadding = New Padding(10)
        右键菜单.PressedBackColor = Color.FromArgb(CByte(80), CByte(220), CByte(220), CByte(220))
        右键菜单.SeparatorColor = Color.FromArgb(CByte(80), CByte(220), CByte(220), CByte(220))
        右键菜单.SeparatorHeight = 20
        ' 
        ' Form_v6_设置_FFmpeg版本管理
        ' 
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.FromArgb(CByte(24), CByte(24), CByte(24))
        ClientSize = New Size(803, 605)
        Controls.Add(ModernPanel1)
        Font = New Font("Microsoft YaHei UI", 10F)
        ForeColor = Color.Silver
        Name = "Form_v6_设置_FFmpeg版本管理"
        Text = "Form_v6_设置_FFmpeg版本管理"
        ModernPanel1.ResumeLayout(False)
        ModernPanel1.PerformLayout()
        ModernPanel2.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents ModernPanel1 As LakeUI.ModernPanel
    Friend WithEvents HtmlColorLabel1 As LakeUI.HtmlColorLabel
    Friend WithEvents ModernPanel2 As LakeUI.ModernPanel
    Friend WithEvents MB_移除 As LakeUI.ModernButton
    Friend WithEvents JustEmptyControl1 As LakeUI.JustEmptyControl
    Friend WithEvents MB_添加新FFmpeg As LakeUI.ModernButton
    Friend WithEvents UltraDetailListView1 As LakeUI.UltraDetailListView
    Friend WithEvents 右键菜单 As LakeUI.ModernContextMenu
    Friend WithEvents MB_重置选中项所用功能 As LakeUI.ModernButton
    Friend WithEvents JustEmptyControl2 As LakeUI.JustEmptyControl
End Class
