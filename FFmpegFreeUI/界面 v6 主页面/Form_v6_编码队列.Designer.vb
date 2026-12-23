<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form_v6_编码队列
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
        Dim ModernMenuItem11 As LakeUI.ModernContextMenu.ModernMenuItem = New LakeUI.ModernContextMenu.ModernMenuItem()
        Dim ModernMenuItem12 As LakeUI.ModernContextMenu.ModernMenuItem = New LakeUI.ModernContextMenu.ModernMenuItem()
        Dim ModernMenuItem13 As LakeUI.ModernContextMenu.ModernMenuItem = New LakeUI.ModernContextMenu.ModernMenuItem()
        Dim ModernMenuItem14 As LakeUI.ModernContextMenu.ModernMenuItem = New LakeUI.ModernContextMenu.ModernMenuItem()
        Dim ModernMenuItem15 As LakeUI.ModernContextMenu.ModernMenuItem = New LakeUI.ModernContextMenu.ModernMenuItem()
        Dim ListColumn1 As LakeUI.UltraDetailListView.ListColumn = New LakeUI.UltraDetailListView.ListColumn()
        Dim ListColumn2 As LakeUI.UltraDetailListView.ListColumn = New LakeUI.UltraDetailListView.ListColumn()
        Dim ListColumn3 As LakeUI.UltraDetailListView.ListColumn = New LakeUI.UltraDetailListView.ListColumn()
        Dim ListColumn4 As LakeUI.UltraDetailListView.ListColumn = New LakeUI.UltraDetailListView.ListColumn()
        Dim ListColumn5 As LakeUI.UltraDetailListView.ListColumn = New LakeUI.UltraDetailListView.ListColumn()
        Dim ListColumn6 As LakeUI.UltraDetailListView.ListColumn = New LakeUI.UltraDetailListView.ListColumn()
        Dim ListColumn7 As LakeUI.UltraDetailListView.ListColumn = New LakeUI.UltraDetailListView.ListColumn()
        Dim ListColumn8 As LakeUI.UltraDetailListView.ListColumn = New LakeUI.UltraDetailListView.ListColumn()
        任务菜单 = New LakeUI.ModernContextMenu()
        右键菜单 = New LakeUI.ModernContextMenu()
        Panel1 = New LakeUI.ModernPanel()
        HtmlColorLabel1 = New LakeUI.HtmlColorLabel()
        ModernButton7 = New LakeUI.ModernButton()
        ModernButton6 = New LakeUI.ModernButton()
        ModernButton5 = New LakeUI.ModernButton()
        ModernButton4 = New LakeUI.ModernButton()
        ModernButton3 = New LakeUI.ModernButton()
        ModernButton2 = New LakeUI.ModernButton()
        ModernButton1 = New LakeUI.ModernButton()
        JustEmptyControl1 = New LakeUI.JustEmptyControl()
        ModernButton8 = New LakeUI.ModernButton()
        UltraDetailListView1 = New LakeUI.UltraDetailListView()
        ModernPanel1 = New LakeUI.ModernPanel()
        Panel1.SuspendLayout()
        ModernPanel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' 任务菜单
        ' 
        任务菜单.BackdropBlurPasses = 2
        任务菜单.BackdropBlurRadius = 30
        任务菜单.BackdropMode = LakeUI.ModernContextMenu.BackdropModeEnum.Auto
        任务菜单.BackdropNoiseOpacity = CByte(0)
        任务菜单.BackdropTintColor = Color.FromArgb(CByte(40), CByte(0), CByte(0), CByte(0))
        任务菜单.BorderColor = Color.FromArgb(CByte(80), CByte(220), CByte(220), CByte(220))
        任务菜单.DescriptionFont = New Font("Microsoft YaHei UI", 9F)
        任务菜单.HoverBackColor = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        任务菜单.HoverRadius = 5
        任务菜单.IconSize = 0
        任务菜单.ItemHeight = 28
        任务菜单.ItemPadding = New Padding(10, 0, 10, 0)
        ModernMenuItem1.Font = Nothing
        ModernMenuItem1.Text = "添加文件到队列"
        ModernMenuItem2.Font = Nothing
        ModernMenuItem2.Text = "复制选中任务命令行"
        ModernMenuItem3.Font = Nothing
        ModernMenuItem3.Text = "打开任务日志"
        ModernMenuItem4.Font = Nothing
        ModernMenuItem4.Text = "将任务参数覆盖到参数面板"
        ModernMenuItem5.Font = Nothing
        ModernMenuItem5.Text = "将参数面板应用到选中任务"
        ModernMenuItem6.Font = Nothing
        ModernMenuItem6.IsSeparator = True
        ModernMenuItem7.Font = Nothing
        ModernMenuItem7.Text = "全选"
        ModernMenuItem8.Font = Nothing
        ModernMenuItem8.Text = "选中所有错误任务"
        ModernMenuItem9.Font = Nothing
        ModernMenuItem9.Text = "上移选中任务"
        ModernMenuItem10.Font = Nothing
        ModernMenuItem10.Text = "下移选中任务"
        任务菜单.Items.Add(ModernMenuItem1)
        任务菜单.Items.Add(ModernMenuItem2)
        任务菜单.Items.Add(ModernMenuItem3)
        任务菜单.Items.Add(ModernMenuItem4)
        任务菜单.Items.Add(ModernMenuItem5)
        任务菜单.Items.Add(ModernMenuItem6)
        任务菜单.Items.Add(ModernMenuItem7)
        任务菜单.Items.Add(ModernMenuItem8)
        任务菜单.Items.Add(ModernMenuItem9)
        任务菜单.Items.Add(ModernMenuItem10)
        任务菜单.MenuFont = New Font("Microsoft YaHei UI", 10F)
        任务菜单.MenuPadding = New Padding(10)
        任务菜单.PressedBackColor = Color.FromArgb(CByte(80), CByte(220), CByte(220), CByte(220))
        任务菜单.SeparatorColor = Color.FromArgb(CByte(80), CByte(220), CByte(220), CByte(220))
        任务菜单.SeparatorHeight = 20
        ' 
        ' 右键菜单
        ' 
        右键菜单.BackdropBlurPasses = 2
        右键菜单.BackdropBlurRadius = 30
        右键菜单.BackdropMode = LakeUI.ModernContextMenu.BackdropModeEnum.Auto
        右键菜单.BackdropNoiseOpacity = CByte(0)
        右键菜单.BackdropTintColor = Color.FromArgb(CByte(40), CByte(0), CByte(0), CByte(0))
        右键菜单.BorderColor = Color.FromArgb(CByte(80), CByte(220), CByte(220), CByte(220))
        右键菜单.DescriptionFont = New Font("Microsoft YaHei UI", 9F)
        右键菜单.HoverBackColor = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        右键菜单.HoverRadius = 5
        右键菜单.IconSize = 0
        右键菜单.ItemHeight = 28
        右键菜单.ItemPadding = New Padding(10, 0, 10, 0)
        ModernMenuItem11.Font = Nothing
        ModernMenuItem11.Text = "打开任务日志"
        ModernMenuItem12.Font = Nothing
        ModernMenuItem12.Text = "定位输入"
        ModernMenuItem13.Font = Nothing
        ModernMenuItem13.Text = "定位输出"
        ModernMenuItem14.Font = Nothing
        ModernMenuItem14.Text = "复制命令行"
        ModernMenuItem15.Font = Nothing
        ModernMenuItem15.Text = "查看任务参数"
        右键菜单.Items.Add(ModernMenuItem11)
        右键菜单.Items.Add(ModernMenuItem12)
        右键菜单.Items.Add(ModernMenuItem13)
        右键菜单.Items.Add(ModernMenuItem14)
        右键菜单.Items.Add(ModernMenuItem15)
        右键菜单.MenuFont = New Font("Microsoft YaHei UI", 10F)
        右键菜单.MenuPadding = New Padding(10)
        右键菜单.PressedBackColor = Color.FromArgb(CByte(80), CByte(220), CByte(220), CByte(220))
        右键菜单.SeparatorColor = Color.FromArgb(CByte(80), CByte(220), CByte(220), CByte(220))
        右键菜单.SeparatorHeight = 20
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.Transparent
        Panel1.BackColor1 = Color.Transparent
        Panel1.BorderSize = 0
        Panel1.Controls.Add(HtmlColorLabel1)
        Panel1.Controls.Add(ModernButton7)
        Panel1.Controls.Add(ModernButton6)
        Panel1.Controls.Add(ModernButton5)
        Panel1.Controls.Add(ModernButton4)
        Panel1.Controls.Add(ModernButton3)
        Panel1.Controls.Add(ModernButton2)
        Panel1.Controls.Add(ModernButton1)
        Panel1.Controls.Add(JustEmptyControl1)
        Panel1.Controls.Add(ModernButton8)
        Panel1.Dock = DockStyle.Top
        Panel1.Location = New Point(0, 0)
        Panel1.Name = "Panel1"
        Panel1.Padding = New Padding(10)
        Panel1.Size = New Size(984, 55)
        Panel1.TabIndex = 0
        ' 
        ' HtmlColorLabel1
        ' 
        HtmlColorLabel1.AutoSizeMode = AutoSizeMode.GrowAndShrink
        HtmlColorLabel1.Dock = DockStyle.Fill
        HtmlColorLabel1.Location = New Point(727, 10)
        HtmlColorLabel1.Margin = New Padding(2)
        HtmlColorLabel1.Name = "HtmlColorLabel1"
        HtmlColorLabel1.Padding = New Padding(10, 0, 10, 0)
        HtmlColorLabel1.Size = New Size(247, 35)
        HtmlColorLabel1.TabIndex = 9
        HtmlColorLabel1.TextAlign = LakeUI.HtmlColorLabel.TextAlignEnum.MiddleRight
        ' 
        ' ModernButton7
        ' 
        ModernButton7.BackColor1 = Color.Transparent
        ModernButton7.BorderColor = Color.Transparent
        ModernButton7.BorderRadius = 10
        ModernButton7.BorderSize = 0
        ModernButton7.Dock = DockStyle.Left
        ModernButton7.Font = New Font("Microsoft YaHei UI", 11F)
        ModernButton7.ForeColor = Color.MediumPurple
        ModernButton7.HoverBackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        ModernButton7.HoverBorderColor = Color.Transparent
        ModernButton7.Location = New Point(667, 10)
        ModernButton7.Margin = New Padding(2)
        ModernButton7.Name = "ModernButton7"
        ModernButton7.PressedBackColor1 = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        ModernButton7.PressedBorderColor = Color.MediumPurple
        ModernButton7.Size = New Size(60, 35)
        ModernButton7.TabIndex = 6
        ModernButton7.Text = "定位"
        ' 
        ' ModernButton6
        ' 
        ModernButton6.BackColor1 = Color.Transparent
        ModernButton6.BorderColor = Color.Transparent
        ModernButton6.BorderRadius = 10
        ModernButton6.BorderSize = 0
        ModernButton6.Dock = DockStyle.Left
        ModernButton6.Font = New Font("Microsoft YaHei UI", 11F)
        ModernButton6.ForeColor = Color.Goldenrod
        ModernButton6.HoverBackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        ModernButton6.HoverBorderColor = Color.Transparent
        ModernButton6.Location = New Point(607, 10)
        ModernButton6.Margin = New Padding(2)
        ModernButton6.Name = "ModernButton6"
        ModernButton6.PressedBackColor1 = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        ModernButton6.PressedBorderColor = Color.Goldenrod
        ModernButton6.Size = New Size(60, 35)
        ModernButton6.TabIndex = 5
        ModernButton6.Text = "重置"
        ' 
        ' ModernButton5
        ' 
        ModernButton5.BackColor1 = Color.Transparent
        ModernButton5.BorderColor = Color.Transparent
        ModernButton5.BorderRadius = 10
        ModernButton5.BorderSize = 0
        ModernButton5.Dock = DockStyle.Left
        ModernButton5.Font = New Font("Microsoft YaHei UI", 11F)
        ModernButton5.ForeColor = Color.IndianRed
        ModernButton5.HoverBackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        ModernButton5.HoverBorderColor = Color.Transparent
        ModernButton5.Location = New Point(547, 10)
        ModernButton5.Margin = New Padding(2)
        ModernButton5.Name = "ModernButton5"
        ModernButton5.PressedBackColor1 = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        ModernButton5.PressedBorderColor = Color.IndianRed
        ModernButton5.Size = New Size(60, 35)
        ModernButton5.TabIndex = 4
        ModernButton5.Text = "移除"
        ' 
        ' ModernButton4
        ' 
        ModernButton4.BackColor1 = Color.Transparent
        ModernButton4.BorderColor = Color.Transparent
        ModernButton4.BorderRadius = 10
        ModernButton4.BorderSize = 0
        ModernButton4.Dock = DockStyle.Left
        ModernButton4.Font = New Font("Microsoft YaHei UI", 11F)
        ModernButton4.ForeColor = Color.IndianRed
        ModernButton4.HoverBackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        ModernButton4.HoverBorderColor = Color.Transparent
        ModernButton4.Location = New Point(487, 10)
        ModernButton4.Margin = New Padding(2)
        ModernButton4.Name = "ModernButton4"
        ModernButton4.PressedBackColor1 = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        ModernButton4.PressedBorderColor = Color.IndianRed
        ModernButton4.Size = New Size(60, 35)
        ModernButton4.TabIndex = 3
        ModernButton4.Text = "停止"
        ' 
        ' ModernButton3
        ' 
        ModernButton3.BackColor1 = Color.Transparent
        ModernButton3.BorderColor = Color.Transparent
        ModernButton3.BorderRadius = 10
        ModernButton3.BorderSize = 0
        ModernButton3.Dock = DockStyle.Left
        ModernButton3.Font = New Font("Microsoft YaHei UI", 11F)
        ModernButton3.ForeColor = Color.YellowGreen
        ModernButton3.HoverBackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        ModernButton3.HoverBorderColor = Color.Transparent
        ModernButton3.Location = New Point(427, 10)
        ModernButton3.Margin = New Padding(2)
        ModernButton3.Name = "ModernButton3"
        ModernButton3.PressedBackColor1 = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        ModernButton3.PressedBorderColor = Color.YellowGreen
        ModernButton3.Size = New Size(60, 35)
        ModernButton3.TabIndex = 2
        ModernButton3.Text = "恢复"
        ' 
        ' ModernButton2
        ' 
        ModernButton2.BackColor1 = Color.Transparent
        ModernButton2.BorderColor = Color.Transparent
        ModernButton2.BorderRadius = 10
        ModernButton2.BorderSize = 0
        ModernButton2.Dock = DockStyle.Left
        ModernButton2.Font = New Font("Microsoft YaHei UI", 11F)
        ModernButton2.ForeColor = Color.Goldenrod
        ModernButton2.HoverBackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        ModernButton2.HoverBorderColor = Color.Transparent
        ModernButton2.Location = New Point(367, 10)
        ModernButton2.Margin = New Padding(2)
        ModernButton2.Name = "ModernButton2"
        ModernButton2.PressedBackColor1 = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        ModernButton2.PressedBorderColor = Color.Goldenrod
        ModernButton2.Size = New Size(60, 35)
        ModernButton2.TabIndex = 1
        ModernButton2.Text = "暂停"
        ' 
        ' ModernButton1
        ' 
        ModernButton1.BackColor1 = Color.Transparent
        ModernButton1.BorderColor = Color.Transparent
        ModernButton1.BorderRadius = 10
        ModernButton1.BorderSize = 0
        ModernButton1.Dock = DockStyle.Left
        ModernButton1.Font = New Font("Microsoft YaHei UI", 11F)
        ModernButton1.ForeColor = Color.YellowGreen
        ModernButton1.HoverBackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        ModernButton1.HoverBorderColor = Color.Transparent
        ModernButton1.Location = New Point(307, 10)
        ModernButton1.Margin = New Padding(2)
        ModernButton1.Name = "ModernButton1"
        ModernButton1.PressedBackColor1 = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        ModernButton1.PressedBorderColor = Color.YellowGreen
        ModernButton1.Size = New Size(60, 35)
        ModernButton1.TabIndex = 0
        ModernButton1.Text = "开始"
        ' 
        ' JustEmptyControl1
        ' 
        JustEmptyControl1.Dock = DockStyle.Left
        JustEmptyControl1.Location = New Point(130, 10)
        JustEmptyControl1.Name = "JustEmptyControl1"
        JustEmptyControl1.Size = New Size(177, 35)
        JustEmptyControl1.TabIndex = 10
        ' 
        ' ModernButton8
        ' 
        ModernButton8.BackColor1 = Color.Transparent
        ModernButton8.BorderColor = Color.Transparent
        ModernButton8.BorderRadius = 10
        ModernButton8.BorderSize = 0
        ModernButton8.Dock = DockStyle.Left
        ModernButton8.Font = New Font("Microsoft YaHei UI", 11F)
        ModernButton8.ForeColor = Color.CornflowerBlue
        ModernButton8.HoverBackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        ModernButton8.HoverBorderColor = Color.Transparent
        ModernButton8.Location = New Point(10, 10)
        ModernButton8.Margin = New Padding(2)
        ModernButton8.Name = "ModernButton8"
        ModernButton8.PressedBackColor1 = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        ModernButton8.PressedBorderColor = Color.CornflowerBlue
        ModernButton8.Size = New Size(120, 35)
        ModernButton8.TabIndex = 7
        ModernButton8.Text = "任务管理菜单"
        ' 
        ' UltraDetailListView1
        ' 
        UltraDetailListView1.AllowSmoothScroll = True
        UltraDetailListView1.BackgroundColor = Color.Transparent
        UltraDetailListView1.BorderSize = 0
        ListColumn1.AllowLabelEdit = True
        ListColumn1.Text = "任务名称"
        ListColumn1.Width = 200
        ListColumn1.WordWrapHeightFixed = True
        ListColumn2.Text = "状态"
        ListColumn2.WordWrapHeightFixed = True
        ListColumn3.Text = "进度"
        ListColumn3.Width = 80
        ListColumn3.WordWrapHeightFixed = True
        ListColumn4.Text = "效率"
        ListColumn4.Width = 80
        ListColumn4.WordWrapHeightFixed = True
        ListColumn5.Text = "大小/预估"
        ListColumn5.Width = 150
        ListColumn5.WordWrapHeightFixed = True
        ListColumn6.Text = "质量"
        ListColumn6.Width = 80
        ListColumn6.WordWrapHeightFixed = True
        ListColumn7.Text = "比特率"
        ListColumn7.WordWrapHeightFixed = True
        ListColumn8.Text = "剩余/已用"
        ListColumn8.WordWrapHeightFixed = True
        UltraDetailListView1.Columns.Add(ListColumn1)
        UltraDetailListView1.Columns.Add(ListColumn2)
        UltraDetailListView1.Columns.Add(ListColumn3)
        UltraDetailListView1.Columns.Add(ListColumn4)
        UltraDetailListView1.Columns.Add(ListColumn5)
        UltraDetailListView1.Columns.Add(ListColumn6)
        UltraDetailListView1.Columns.Add(ListColumn7)
        UltraDetailListView1.Columns.Add(ListColumn8)
        UltraDetailListView1.Dock = DockStyle.Fill
        UltraDetailListView1.DragSelectZoneRatio = 0.5F
        UltraDetailListView1.GroupBackColor = Color.FromArgb(CByte(36), CByte(36), CByte(36))
        UltraDetailListView1.GroupForeColor = Color.Gainsboro
        UltraDetailListView1.GroupHeight = 40
        UltraDetailListView1.HeaderBackColor = Color.Transparent
        UltraDetailListView1.HeaderBorderColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        UltraDetailListView1.HeaderBorderWidth = 2
        UltraDetailListView1.HeaderForeColor = Color.DarkGray
        UltraDetailListView1.HeaderHeight = 40
        UltraDetailListView1.ItemCornerRadius = 10
        UltraDetailListView1.ItemPadding = New Padding(10, 5, 5, 5)
        UltraDetailListView1.ItemSelectedBackColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        UltraDetailListView1.Location = New Point(0, 55)
        UltraDetailListView1.Margin = New Padding(2)
        UltraDetailListView1.MoreIndicatorColor = Color.FromArgb(CByte(120), CByte(220), CByte(220), CByte(220))
        UltraDetailListView1.Name = "UltraDetailListView1"
        UltraDetailListView1.Padding = New Padding(10, 0, 10, 10)
        UltraDetailListView1.ScrollBarThumbColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        UltraDetailListView1.ScrollBarThumbHoverColor = Color.FromArgb(CByte(120), CByte(220), CByte(220), CByte(220))
        UltraDetailListView1.ScrollBarTrackColor = Color.FromArgb(CByte(20), CByte(220), CByte(220), CByte(220))
        UltraDetailListView1.SelectionRectBorderColor = Color.FromArgb(CByte(80), CByte(220), CByte(220), CByte(220))
        UltraDetailListView1.SelectionRectFillColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        UltraDetailListView1.Size = New Size(984, 626)
        UltraDetailListView1.TabIndex = 1
        ' 
        ' ModernPanel1
        ' 
        ModernPanel1.BackColor = Color.Transparent
        ModernPanel1.BackColor1 = Color.Transparent
        ModernPanel1.BorderSize = 0
        ModernPanel1.Controls.Add(UltraDetailListView1)
        ModernPanel1.Controls.Add(Panel1)
        ModernPanel1.Dock = DockStyle.Fill
        ModernPanel1.Location = New Point(0, 0)
        ModernPanel1.Name = "ModernPanel1"
        ModernPanel1.Size = New Size(984, 681)
        ModernPanel1.TabIndex = 2
        ' 
        ' Form_v6_编码队列
        ' 
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.FromArgb(CByte(24), CByte(24), CByte(24))
        ClientSize = New Size(984, 681)
        Controls.Add(ModernPanel1)
        Font = New Font("Microsoft YaHei UI", 10F)
        ForeColor = Color.Silver
        Name = "Form_v6_编码队列"
        Text = "Form_v6_编码队列"
        Panel1.ResumeLayout(False)
        ModernPanel1.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As LakeUI.ModernPanel
    Friend WithEvents ModernButton1 As LakeUI.ModernButton
    Friend WithEvents ModernButton3 As LakeUI.ModernButton
    Friend WithEvents ModernButton2 As LakeUI.ModernButton
    Friend WithEvents ModernButton5 As LakeUI.ModernButton
    Friend WithEvents ModernButton4 As LakeUI.ModernButton
    Friend WithEvents ModernButton7 As LakeUI.ModernButton
    Friend WithEvents ModernButton6 As LakeUI.ModernButton
    Friend WithEvents UltraDetailListView1 As LakeUI.UltraDetailListView
    Friend WithEvents ModernButton8 As LakeUI.ModernButton
    Friend WithEvents ModernPanel1 As LakeUI.ModernPanel
    Friend WithEvents 任务菜单 As LakeUI.ModernContextMenu
    Friend WithEvents 右键菜单 As LakeUI.ModernContextMenu
    Friend WithEvents HtmlColorLabel1 As LakeUI.HtmlColorLabel
    Friend WithEvents JustEmptyControl1 As LakeUI.JustEmptyControl
End Class
