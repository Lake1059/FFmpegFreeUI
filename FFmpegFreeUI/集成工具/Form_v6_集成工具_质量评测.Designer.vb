<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form_v6_集成工具_质量评测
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
        Dim ListColumn5 As LakeUI.UltraDetailListView.ListColumn = New LakeUI.UltraDetailListView.ListColumn()
        Dim ListColumn6 As LakeUI.UltraDetailListView.ListColumn = New LakeUI.UltraDetailListView.ListColumn()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form_v6_集成工具_质量评测))
        ModernPanel1 = New LakeUI.ModernPanel()
        UltraDetailListView1 = New LakeUI.UltraDetailListView()
        Panel6 = New LakeUI.ModernPanel()
        MB_图表窗口 = New LakeUI.ModernButton()
        JustEmptyControl9 = New LakeUI.JustEmptyControl()
        MB_导出记录 = New LakeUI.ModernButton()
        JustEmptyControl8 = New LakeUI.JustEmptyControl()
        MB_移除全部文件 = New LakeUI.ModernButton()
        JustEmptyControl7 = New LakeUI.JustEmptyControl()
        MB_移除选中文件 = New LakeUI.ModernButton()
        JustEmptyControl4 = New LakeUI.JustEmptyControl()
        MB_清除全部记录 = New LakeUI.ModernButton()
        JustEmptyControl3 = New LakeUI.JustEmptyControl()
        MB_清除选中记录 = New LakeUI.ModernButton()
        JustEmptyControl6 = New LakeUI.JustEmptyControl()
        MB_开始评测 = New LakeUI.ModernButton()
        HtmlColorLabel8 = New LakeUI.HtmlColorLabel()
        Panel4 = New LakeUI.ModernPanel()
        MCB_模型选择 = New VmafModelComboBox()
        JustEmptyControl2 = New LakeUI.JustEmptyControl()
        MB_刷新VMAF模型 = New LakeUI.ModernButton()
        JustEmptyControl10 = New LakeUI.JustEmptyControl()
        MCB_SubSample = New LakeUI.ModernComboBox()
        JustEmptyControl1 = New LakeUI.JustEmptyControl()
        MCB_Pooling = New LakeUI.ModernComboBox()
        Panel5 = New LakeUI.ModernPanel()
        HtmlColorLabel9 = New LakeUI.HtmlColorLabel()
        HtmlColorLabel7 = New LakeUI.HtmlColorLabel()
        HtmlColorLabel6 = New LakeUI.HtmlColorLabel()
        Panel2 = New LakeUI.ModernPanel()
        MTB_片尾时间戳 = New LakeUI.ModernTextBox()
        HtmlColorLabel2 = New LakeUI.HtmlColorLabel()
        MTB_片头时间戳 = New LakeUI.ModernTextBox()
        HtmlColorLabel3 = New LakeUI.HtmlColorLabel()
        Panel7 = New LakeUI.ModernPanel()
        MCB_去极值 = New LakeUI.ModernCheckBox()
        HCL_极值说明 = New 评测说明标签()
        JustEmptyControl17 = New LakeUI.JustEmptyControl()
        MTB_2SE_XPSNR = New LakeUI.ModernTextBox()
        JustEmptyControl16 = New LakeUI.JustEmptyControl()
        MTB_2SE_VMAF = New LakeUI.ModernTextBox()
        JustEmptyControl15 = New LakeUI.JustEmptyControl()
        MTB_2SE_SSIM = New LakeUI.ModernTextBox()
        JustEmptyControl14 = New LakeUI.JustEmptyControl()
        MTB_2SE_PSNR = New LakeUI.ModernTextBox()
        上限标签 = New LakeUI.HtmlColorLabel()
        Panel3 = New LakeUI.ModernPanel()
        MCB_掐头去尾 = New LakeUI.ModernCheckBox()
        HCL_评测项目和掐头去尾说明 = New 评测说明标签()
        MCB_XPSNR = New LakeUI.ModernCheckBox()
        EPB_抽样_XPSNR = New LakeUI.ExcellentProgressBar()
        MCB_VMAF = New LakeUI.ModernCheckBox()
        EPB_抽样_VMAF = New LakeUI.ExcellentProgressBar()
        MCB_SSIM = New LakeUI.ModernCheckBox()
        EPB_抽样_SSIM = New LakeUI.ExcellentProgressBar()
        MCB_PSNR = New LakeUI.ModernCheckBox()
        EPB_抽样_PSNR = New LakeUI.ExcellentProgressBar()
        HtmlColorLabel4 = New LakeUI.HtmlColorLabel()
        Panel1 = New LakeUI.ModernPanel()
        MTB_原视频文件路径 = New LakeUI.ModernTextBox()
        JustEmptyControl11 = New LakeUI.JustEmptyControl()
        MB_添加对比视频 = New LakeUI.ModernButton()
        JustEmptyControl5 = New LakeUI.JustEmptyControl()
        MB_选择原视频 = New LakeUI.ModernButton()
        HtmlColorLabel1 = New LakeUI.HtmlColorLabel()
        ModernPanel1.SuspendLayout()
        Panel6.SuspendLayout()
        Panel4.SuspendLayout()
        Panel5.SuspendLayout()
        Panel2.SuspendLayout()
        Panel7.SuspendLayout()
        Panel3.SuspendLayout()
        MCB_XPSNR.SuspendLayout()
        MCB_VMAF.SuspendLayout()
        MCB_SSIM.SuspendLayout()
        MCB_PSNR.SuspendLayout()
        Panel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' ModernPanel1
        ' 
        ModernPanel1.AllowDrop = True
        ModernPanel1.AutoScroll = True
        ModernPanel1.AutoScrollMinSize = New Size(785, 0)
        ModernPanel1.BackColor = Color.Transparent
        ModernPanel1.BackColor1 = Color.Transparent
        ModernPanel1.BorderSize = 0
        ModernPanel1.Controls.Add(UltraDetailListView1)
        ModernPanel1.Controls.Add(Panel6)
        ModernPanel1.Controls.Add(HtmlColorLabel8)
        ModernPanel1.Controls.Add(Panel4)
        ModernPanel1.Controls.Add(Panel5)
        ModernPanel1.Controls.Add(Panel2)
        ModernPanel1.Controls.Add(Panel7)
        ModernPanel1.Controls.Add(Panel3)
        ModernPanel1.Controls.Add(Panel1)
        ModernPanel1.Controls.Add(HtmlColorLabel1)
        ModernPanel1.Dock = DockStyle.Fill
        ModernPanel1.Location = New Point(0, 0)
        ModernPanel1.Name = "ModernPanel1"
        ModernPanel1.Padding = New Padding(20)
        ModernPanel1.Size = New Size(817, 603)
        ModernPanel1.TabIndex = 0
        ' 
        ' UltraDetailListView1
        ' 
        UltraDetailListView1.AllowDragReorder = True
        UltraDetailListView1.AllowDrop = True
        UltraDetailListView1.BackgroundColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        UltraDetailListView1.BorderRadius = 10
        UltraDetailListView1.BorderSize = 0
        ListColumn1.Text = "文件"
        ListColumn1.Width = 300
        ListColumn1.WordWrapHeightFixed = True
        ListColumn2.Text = "码率/体积"
        ListColumn2.Width = 110
        ListColumn2.WordWrapHeightFixed = True
        ListColumn3.Text = "PSNR"
        ListColumn3.Width = 80
        ListColumn3.WordWrapHeightFixed = True
        ListColumn4.Text = "SSIM"
        ListColumn4.Width = 80
        ListColumn4.WordWrapHeightFixed = True
        ListColumn5.Text = "VMAF"
        ListColumn5.Width = 80
        ListColumn5.WordWrapHeightFixed = True
        ListColumn6.Text = "XPSNR"
        ListColumn6.Width = 80
        ListColumn6.WordWrapHeightFixed = True
        UltraDetailListView1.Columns.Add(ListColumn1)
        UltraDetailListView1.Columns.Add(ListColumn2)
        UltraDetailListView1.Columns.Add(ListColumn3)
        UltraDetailListView1.Columns.Add(ListColumn4)
        UltraDetailListView1.Columns.Add(ListColumn5)
        UltraDetailListView1.Columns.Add(ListColumn6)
        UltraDetailListView1.Dock = DockStyle.Fill
        UltraDetailListView1.DragSelectZoneRatio = 0.5F
        UltraDetailListView1.GroupBorderColor = Color.Silver
        UltraDetailListView1.GroupHeight = 35
        UltraDetailListView1.HeaderBackColor = Color.Transparent
        UltraDetailListView1.HeaderBorderColor = Color.FromArgb(CByte(80), CByte(220), CByte(220), CByte(220))
        UltraDetailListView1.HeaderHeight = 40
        UltraDetailListView1.ItemCornerRadius = 10
        UltraDetailListView1.ItemPadding = New Padding(10, 5, 10, 5)
        UltraDetailListView1.ItemSelectedBackColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        UltraDetailListView1.Location = New Point(20, 321)
        UltraDetailListView1.Margin = New Padding(2)
        UltraDetailListView1.Name = "UltraDetailListView1"
        UltraDetailListView1.Padding = New Padding(10, 0, 10, 10)
        UltraDetailListView1.ScrollBarThumbColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        UltraDetailListView1.ScrollBarThumbHoverColor = Color.FromArgb(CByte(120), CByte(220), CByte(220), CByte(220))
        UltraDetailListView1.ScrollBarTrackColor = Color.FromArgb(CByte(20), CByte(220), CByte(220), CByte(220))
        UltraDetailListView1.SelectionRectBorderColor = Color.FromArgb(CByte(80), CByte(220), CByte(220), CByte(220))
        UltraDetailListView1.SelectionRectFillColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        UltraDetailListView1.Size = New Size(777, 220)
        UltraDetailListView1.TabIndex = 13
        ' 
        ' Panel6
        ' 
        Panel6.AllowDrop = True
        Panel6.BackColor = Color.Transparent
        Panel6.BackColor1 = Color.Transparent
        Panel6.BorderSize = 0
        Panel6.Controls.Add(MB_图表窗口)
        Panel6.Controls.Add(JustEmptyControl9)
        Panel6.Controls.Add(MB_导出记录)
        Panel6.Controls.Add(JustEmptyControl8)
        Panel6.Controls.Add(MB_移除全部文件)
        Panel6.Controls.Add(JustEmptyControl7)
        Panel6.Controls.Add(MB_移除选中文件)
        Panel6.Controls.Add(JustEmptyControl4)
        Panel6.Controls.Add(MB_清除全部记录)
        Panel6.Controls.Add(JustEmptyControl3)
        Panel6.Controls.Add(MB_清除选中记录)
        Panel6.Controls.Add(JustEmptyControl6)
        Panel6.Controls.Add(MB_开始评测)
        Panel6.Dock = DockStyle.Bottom
        Panel6.Location = New Point(20, 541)
        Panel6.Name = "Panel6"
        Panel6.Padding = New Padding(0, 10, 0, 0)
        Panel6.Size = New Size(777, 42)
        Panel6.TabIndex = 12
        ' 
        ' MB_图表窗口
        ' 
        MB_图表窗口.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MB_图表窗口.BorderRadius = 10
        MB_图表窗口.BorderSize = 0
        MB_图表窗口.Dock = DockStyle.Left
        MB_图表窗口.HoverBackColor1 = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        MB_图表窗口.Location = New Point(675, 10)
        MB_图表窗口.Margin = New Padding(2)
        MB_图表窗口.Name = "MB_图表窗口"
        MB_图表窗口.PressedBackColor1 = Color.FromArgb(CByte(80), CByte(220), CByte(220), CByte(220))
        MB_图表窗口.Size = New Size(102, 32)
        MB_图表窗口.TabIndex = 12
        MB_图表窗口.Text = "图表窗口"
        ' 
        ' JustEmptyControl9
        ' 
        JustEmptyControl9.Dock = DockStyle.Left
        JustEmptyControl9.Location = New Point(665, 10)
        JustEmptyControl9.Name = "JustEmptyControl9"
        JustEmptyControl9.Size = New Size(10, 32)
        JustEmptyControl9.TabIndex = 17
        ' 
        ' MB_导出记录
        ' 
        MB_导出记录.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MB_导出记录.BorderRadius = 10
        MB_导出记录.BorderSize = 0
        MB_导出记录.Dock = DockStyle.Left
        MB_导出记录.HoverBackColor1 = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        MB_导出记录.Location = New Point(563, 10)
        MB_导出记录.Margin = New Padding(2)
        MB_导出记录.Name = "MB_导出记录"
        MB_导出记录.PressedBackColor1 = Color.FromArgb(CByte(80), CByte(220), CByte(220), CByte(220))
        MB_导出记录.Size = New Size(102, 32)
        MB_导出记录.TabIndex = 16
        MB_导出记录.Text = "导出记录"
        ' 
        ' JustEmptyControl8
        ' 
        JustEmptyControl8.Dock = DockStyle.Left
        JustEmptyControl8.Location = New Point(553, 10)
        JustEmptyControl8.Name = "JustEmptyControl8"
        JustEmptyControl8.Size = New Size(10, 32)
        JustEmptyControl8.TabIndex = 15
        ' 
        ' MB_移除全部文件
        ' 
        MB_移除全部文件.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MB_移除全部文件.BorderRadius = 10
        MB_移除全部文件.BorderSize = 0
        MB_移除全部文件.Dock = DockStyle.Left
        MB_移除全部文件.ForeColor = Color.IndianRed
        MB_移除全部文件.HoverBackColor1 = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        MB_移除全部文件.Location = New Point(451, 10)
        MB_移除全部文件.Margin = New Padding(2)
        MB_移除全部文件.Name = "MB_移除全部文件"
        MB_移除全部文件.PressedBackColor1 = Color.FromArgb(CByte(80), CByte(220), CByte(220), CByte(220))
        MB_移除全部文件.Size = New Size(102, 32)
        MB_移除全部文件.TabIndex = 14
        MB_移除全部文件.Text = "移除全部"
        ' 
        ' JustEmptyControl7
        ' 
        JustEmptyControl7.Dock = DockStyle.Left
        JustEmptyControl7.Location = New Point(441, 10)
        JustEmptyControl7.Name = "JustEmptyControl7"
        JustEmptyControl7.Size = New Size(10, 32)
        JustEmptyControl7.TabIndex = 13
        ' 
        ' MB_移除选中文件
        ' 
        MB_移除选中文件.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MB_移除选中文件.BorderRadius = 10
        MB_移除选中文件.BorderSize = 0
        MB_移除选中文件.Dock = DockStyle.Left
        MB_移除选中文件.ForeColor = Color.IndianRed
        MB_移除选中文件.HoverBackColor1 = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        MB_移除选中文件.Location = New Point(339, 10)
        MB_移除选中文件.Margin = New Padding(2)
        MB_移除选中文件.Name = "MB_移除选中文件"
        MB_移除选中文件.PressedBackColor1 = Color.FromArgb(CByte(80), CByte(220), CByte(220), CByte(220))
        MB_移除选中文件.Size = New Size(102, 32)
        MB_移除选中文件.TabIndex = 10
        MB_移除选中文件.Text = "移除文件"
        ' 
        ' JustEmptyControl4
        ' 
        JustEmptyControl4.Dock = DockStyle.Left
        JustEmptyControl4.Location = New Point(329, 10)
        JustEmptyControl4.Name = "JustEmptyControl4"
        JustEmptyControl4.Size = New Size(10, 32)
        JustEmptyControl4.TabIndex = 9
        ' 
        ' MB_清除全部记录
        ' 
        MB_清除全部记录.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MB_清除全部记录.BorderRadius = 10
        MB_清除全部记录.BorderSize = 0
        MB_清除全部记录.Dock = DockStyle.Left
        MB_清除全部记录.HoverBackColor1 = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        MB_清除全部记录.Location = New Point(226, 10)
        MB_清除全部记录.Margin = New Padding(2)
        MB_清除全部记录.Name = "MB_清除全部记录"
        MB_清除全部记录.PressedBackColor1 = Color.FromArgb(CByte(80), CByte(220), CByte(220), CByte(220))
        MB_清除全部记录.Size = New Size(103, 32)
        MB_清除全部记录.TabIndex = 8
        MB_清除全部记录.Text = "清除全部"
        ' 
        ' JustEmptyControl3
        ' 
        JustEmptyControl3.Dock = DockStyle.Left
        JustEmptyControl3.Location = New Point(216, 10)
        JustEmptyControl3.Name = "JustEmptyControl3"
        JustEmptyControl3.Size = New Size(10, 32)
        JustEmptyControl3.TabIndex = 7
        ' 
        ' MB_清除选中记录
        ' 
        MB_清除选中记录.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MB_清除选中记录.BorderRadius = 10
        MB_清除选中记录.BorderSize = 0
        MB_清除选中记录.Dock = DockStyle.Left
        MB_清除选中记录.HoverBackColor1 = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        MB_清除选中记录.Location = New Point(113, 10)
        MB_清除选中记录.Margin = New Padding(2)
        MB_清除选中记录.Name = "MB_清除选中记录"
        MB_清除选中记录.PressedBackColor1 = Color.FromArgb(CByte(80), CByte(220), CByte(220), CByte(220))
        MB_清除选中记录.Size = New Size(103, 32)
        MB_清除选中记录.TabIndex = 6
        MB_清除选中记录.Text = "清除记录"
        ' 
        ' JustEmptyControl6
        ' 
        JustEmptyControl6.Dock = DockStyle.Left
        JustEmptyControl6.Location = New Point(103, 10)
        JustEmptyControl6.Name = "JustEmptyControl6"
        JustEmptyControl6.Size = New Size(10, 32)
        JustEmptyControl6.TabIndex = 2
        ' 
        ' MB_开始评测
        ' 
        MB_开始评测.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MB_开始评测.BorderRadius = 10
        MB_开始评测.BorderSize = 0
        MB_开始评测.Dock = DockStyle.Left
        MB_开始评测.ForeColor = Color.YellowGreen
        MB_开始评测.HoverBackColor1 = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        MB_开始评测.Location = New Point(0, 10)
        MB_开始评测.Margin = New Padding(2)
        MB_开始评测.Name = "MB_开始评测"
        MB_开始评测.PressedBackColor1 = Color.FromArgb(CByte(80), CByte(220), CByte(220), CByte(220))
        MB_开始评测.Size = New Size(103, 32)
        MB_开始评测.TabIndex = 0
        MB_开始评测.Text = "开始评测"
        ' 
        ' HtmlColorLabel8
        ' 
        HtmlColorLabel8.AutoSize = True
        HtmlColorLabel8.AutoSizeMode = AutoSizeMode.GrowAndShrink
        HtmlColorLabel8.Dock = DockStyle.Top
        HtmlColorLabel8.ForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        HtmlColorLabel8.Location = New Point(20, 278)
        HtmlColorLabel8.Margin = New Padding(2)
        HtmlColorLabel8.Name = "HtmlColorLabel8"
        HtmlColorLabel8.Padding = New Padding(0, 10, 0, 10)
        HtmlColorLabel8.Size = New Size(777, 43)
        HtmlColorLabel8.TabIndex = 11
        HtmlColorLabel8.Text = "<span style=""font-size:13; color:Silver"">对比文件列表</span>   这里放编码之后的文件，原文件放最顶上那个文本框"
        ' 
        ' Panel4
        ' 
        Panel4.BackColor = Color.Transparent
        Panel4.BackColor1 = Color.Transparent
        Panel4.BorderSize = 0
        Panel4.Controls.Add(MCB_模型选择)
        Panel4.Controls.Add(JustEmptyControl2)
        Panel4.Controls.Add(MB_刷新VMAF模型)
        Panel4.Controls.Add(JustEmptyControl10)
        Panel4.Controls.Add(MCB_SubSample)
        Panel4.Controls.Add(JustEmptyControl1)
        Panel4.Controls.Add(MCB_Pooling)
        Panel4.Dock = DockStyle.Top
        Panel4.Location = New Point(20, 236)
        Panel4.Name = "Panel4"
        Panel4.Padding = New Padding(0, 10, 0, 0)
        Panel4.Size = New Size(777, 42)
        Panel4.TabIndex = 9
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
        MCB_模型选择.DropDownItemHeight = 32
        MCB_模型选择.DropDownMode = LakeUI.ModernComboBox.DropDownDisplayMode.Overlay
        MCB_模型选择.DropDownPadding = New Padding(10)
        MCB_模型选择.DropDownSelectedColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_模型选择.DropDownSelectedForeColor = Color.White
        MCB_模型选择.HoverBackColor1 = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        MCB_模型选择.Location = New Point(70, 10)
        MCB_模型选择.Margin = New Padding(2)
        MCB_模型选择.MaxDropDownItems = 12
        MCB_模型选择.Name = "MCB_模型选择"
        MCB_模型选择.Padding = New Padding(10, 0, 10, 0)
        MCB_模型选择.SelectionColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_模型选择.Size = New Size(417, 32)
        MCB_模型选择.TabIndex = 6
        MCB_模型选择.ToolTipGap = -1
        MCB_模型选择.ToolTipMaxWidth = 320
        MCB_模型选择.ToolTipPadding = New Padding(15)
        MCB_模型选择.WaterTextForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        ' 
        ' JustEmptyControl2
        ' 
        JustEmptyControl2.Dock = DockStyle.Left
        JustEmptyControl2.Location = New Point(60, 10)
        JustEmptyControl2.Name = "JustEmptyControl2"
        JustEmptyControl2.Size = New Size(10, 32)
        JustEmptyControl2.TabIndex = 23
        ' 
        ' MB_刷新VMAF模型
        ' 
        MB_刷新VMAF模型.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MB_刷新VMAF模型.BorderRadius = 10
        MB_刷新VMAF模型.BorderSize = 0
        MB_刷新VMAF模型.Dock = DockStyle.Left
        MB_刷新VMAF模型.HoverBackColor1 = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        MB_刷新VMAF模型.Location = New Point(0, 10)
        MB_刷新VMAF模型.Margin = New Padding(2)
        MB_刷新VMAF模型.Name = "MB_刷新VMAF模型"
        MB_刷新VMAF模型.PressedBackColor1 = Color.FromArgb(CByte(80), CByte(220), CByte(220), CByte(220))
        MB_刷新VMAF模型.Size = New Size(60, 32)
        MB_刷新VMAF模型.TabIndex = 22
        MB_刷新VMAF模型.Text = "刷新"
        ' 
        ' JustEmptyControl10
        ' 
        JustEmptyControl10.Dock = DockStyle.Right
        JustEmptyControl10.Location = New Point(487, 10)
        JustEmptyControl10.Name = "JustEmptyControl10"
        JustEmptyControl10.Size = New Size(10, 32)
        JustEmptyControl10.TabIndex = 24
        ' 
        ' MCB_SubSample
        ' 
        MCB_SubSample.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_SubSample.BorderRadius = 10
        MCB_SubSample.BorderSize = 0
        MCB_SubSample.Dock = DockStyle.Right
        MCB_SubSample.DropDownBackdropBlurPasses = 2
        MCB_SubSample.DropDownBackdropBlurRadius = 30
        MCB_SubSample.DropDownBackdropMode = LakeUI.PopupBackdropMode.Auto
        MCB_SubSample.DropDownHoverColor = Color.FromArgb(CByte(20), CByte(220), CByte(220), CByte(220))
        MCB_SubSample.DropDownMode = LakeUI.ModernComboBox.DropDownDisplayMode.Overlay
        MCB_SubSample.DropDownPadding = New Padding(10)
        MCB_SubSample.DropDownSelectedColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_SubSample.DropDownSelectedForeColor = Color.White
        MCB_SubSample.HoverBackColor1 = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        MCB_SubSample.Items.Add("1")
        MCB_SubSample.Items.Add("2")
        MCB_SubSample.Items.Add("3")
        MCB_SubSample.Items.Add("5")
        MCB_SubSample.Items.Add("10")
        MCB_SubSample.Items.Add("15")
        MCB_SubSample.Location = New Point(497, 10)
        MCB_SubSample.Margin = New Padding(2)
        MCB_SubSample.Name = "MCB_SubSample"
        MCB_SubSample.Padding = New Padding(10, 0, 10, 0)
        MCB_SubSample.SelectionColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_SubSample.Size = New Size(120, 32)
        MCB_SubSample.TabIndex = 20
        MCB_SubSample.Text = "1"
        MCB_SubSample.ToolTipGap = -1
        MCB_SubSample.ToolTipMaxWidth = 350
        MCB_SubSample.ToolTipPadding = New Padding(15)
        MCB_SubSample.WaterTextForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        ' 
        ' JustEmptyControl1
        ' 
        JustEmptyControl1.Dock = DockStyle.Right
        JustEmptyControl1.Location = New Point(617, 10)
        JustEmptyControl1.Name = "JustEmptyControl1"
        JustEmptyControl1.Size = New Size(10, 32)
        JustEmptyControl1.TabIndex = 18
        ' 
        ' MCB_Pooling
        ' 
        MCB_Pooling.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_Pooling.BorderRadius = 10
        MCB_Pooling.BorderSize = 0
        MCB_Pooling.Dock = DockStyle.Right
        MCB_Pooling.DropDownBackdropBlurPasses = 2
        MCB_Pooling.DropDownBackdropBlurRadius = 30
        MCB_Pooling.DropDownBackdropMode = LakeUI.PopupBackdropMode.Auto
        MCB_Pooling.DropDownHoverColor = Color.FromArgb(CByte(20), CByte(220), CByte(220), CByte(220))
        MCB_Pooling.DropDownMode = LakeUI.ModernComboBox.DropDownDisplayMode.Overlay
        MCB_Pooling.DropDownPadding = New Padding(10)
        MCB_Pooling.DropDownSelectedColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_Pooling.DropDownSelectedForeColor = Color.White
        MCB_Pooling.HoverBackColor1 = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        MCB_Pooling.Items.Add("mean")
        MCB_Pooling.Items.Add("harmonic_mean")
        MCB_Pooling.Items.Add("min")
        MCB_Pooling.Location = New Point(627, 10)
        MCB_Pooling.Margin = New Padding(2)
        MCB_Pooling.Name = "MCB_Pooling"
        MCB_Pooling.Padding = New Padding(10, 0, 10, 0)
        MCB_Pooling.SelectionColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_Pooling.Size = New Size(150, 32)
        MCB_Pooling.TabIndex = 17
        MCB_Pooling.Text = "mean"
        MCB_Pooling.ToolTipGap = -1
        MCB_Pooling.ToolTipMaxWidth = 350
        MCB_Pooling.ToolTipPadding = New Padding(15)
        MCB_Pooling.WaterTextForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        ' 
        ' Panel5
        ' 
        Panel5.BackColor = Color.Transparent
        Panel5.BackColor1 = Color.Transparent
        Panel5.BorderSize = 0
        Panel5.Controls.Add(HtmlColorLabel9)
        Panel5.Controls.Add(HtmlColorLabel7)
        Panel5.Controls.Add(HtmlColorLabel6)
        Panel5.Dock = DockStyle.Top
        Panel5.Location = New Point(20, 211)
        Panel5.Name = "Panel5"
        Panel5.Size = New Size(777, 25)
        Panel5.TabIndex = 10
        ' 
        ' HtmlColorLabel9
        ' 
        HtmlColorLabel9.AutoSizeMode = AutoSizeMode.GrowAndShrink
        HtmlColorLabel9.Dock = DockStyle.Fill
        HtmlColorLabel9.InfoIconTextGap = 8
        HtmlColorLabel9.Location = New Point(0, 0)
        HtmlColorLabel9.Margin = New Padding(2)
        HtmlColorLabel9.Name = "HtmlColorLabel9"
        HtmlColorLabel9.Size = New Size(497, 25)
        HtmlColorLabel9.TabIndex = 0
        HtmlColorLabel9.Text = "选择 VMAF 模型"
        HtmlColorLabel9.TextAlign = LakeUI.HtmlColorLabel.TextAlignEnum.BottomLeft
        HtmlColorLabel9.ToolTipText = "AUTO 会根据原视频的分辨率、帧率和 HDR 信息，从已检测到的模型中选择。比较不同编码方案时，请使用相同的模型和设置。"
        ' 
        ' HtmlColorLabel7
        ' 
        HtmlColorLabel7.AutoSizeMode = AutoSizeMode.GrowAndShrink
        HtmlColorLabel7.Dock = DockStyle.Right
        HtmlColorLabel7.Location = New Point(497, 0)
        HtmlColorLabel7.Margin = New Padding(2)
        HtmlColorLabel7.Name = "HtmlColorLabel7"
        HtmlColorLabel7.Size = New Size(130, 25)
        HtmlColorLabel7.TabIndex = 2
        HtmlColorLabel7.Text = "SubSample"
        HtmlColorLabel7.TextAlign = LakeUI.HtmlColorLabel.TextAlignEnum.BottomLeft
        HtmlColorLabel7.ToolTipText = "VMAF 计分间隔。设为 1 时逐帧计分，设为 5 时每 5 帧计 1 帧。自适应抽样时固定为 1，由程序选择计分帧。"
        ' 
        ' HtmlColorLabel6
        ' 
        HtmlColorLabel6.AutoSizeMode = AutoSizeMode.GrowAndShrink
        HtmlColorLabel6.Dock = DockStyle.Right
        HtmlColorLabel6.Location = New Point(627, 0)
        HtmlColorLabel6.Margin = New Padding(2)
        HtmlColorLabel6.Name = "HtmlColorLabel6"
        HtmlColorLabel6.Size = New Size(150, 25)
        HtmlColorLabel6.TabIndex = 1
        HtmlColorLabel6.Text = "Pooling"
        HtmlColorLabel6.TextAlign = LakeUI.HtmlColorLabel.TextAlignEnum.BottomLeft
        HtmlColorLabel6.ToolTipText = "VMAF 汇总方式：mean 为算术平均，harmonic_mean 先将各分数加 1，取调和平均后再减 1，min 取最低分。自适应抽样时固定为 mean。"
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.Transparent
        Panel2.BackColor1 = Color.Transparent
        Panel2.BorderSize = 0
        Panel2.Controls.Add(MTB_片尾时间戳)
        Panel2.Controls.Add(HtmlColorLabel2)
        Panel2.Controls.Add(MTB_片头时间戳)
        Panel2.Controls.Add(HtmlColorLabel3)
        Panel2.Dock = DockStyle.Top
        Panel2.Location = New Point(20, 169)
        Panel2.MinimumSize = New Size(630, 0)
        Panel2.Name = "Panel2"
        Panel2.Padding = New Padding(0, 10, 0, 0)
        Panel2.Size = New Size(777, 42)
        Panel2.TabIndex = 8
        ' 
        ' MTB_片尾时间戳
        ' 
        MTB_片尾时间戳.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MTB_片尾时间戳.BorderColor = Color.Transparent
        MTB_片尾时间戳.BorderColorFocus = Color.FromArgb(CByte(80), CByte(220), CByte(220), CByte(220))
        MTB_片尾时间戳.BorderRadius = 10
        MTB_片尾时间戳.CaretColor = Color.FromArgb(CByte(220), CByte(220), CByte(220))
        MTB_片尾时间戳.Dock = DockStyle.Left
        MTB_片尾时间戳.Location = New Point(430, 10)
        MTB_片尾时间戳.Margin = New Padding(2)
        MTB_片尾时间戳.Name = "MTB_片尾时间戳"
        MTB_片尾时间戳.Padding = New Padding(10, 0, 10, 0)
        MTB_片尾时间戳.ScrollBarColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MTB_片尾时间戳.ScrollBarHoverColor = Color.FromArgb(CByte(120), CByte(220), CByte(220), CByte(220))
        MTB_片尾时间戳.ScrollBarTrackColor = Color.FromArgb(CByte(20), CByte(220), CByte(220), CByte(220))
        MTB_片尾时间戳.SelectionColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MTB_片尾时间戳.Size = New Size(190, 32)
        MTB_片尾时间戳.TabIndex = 15
        MTB_片尾时间戳.WaterText = "留空则评至共同终点"
        MTB_片尾时间戳.WaterTextForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        ' 
        ' HtmlColorLabel2
        ' 
        HtmlColorLabel2.AutoSizeMode = AutoSizeMode.GrowAndShrink
        HtmlColorLabel2.Dock = DockStyle.Left
        HtmlColorLabel2.Location = New Point(320, 10)
        HtmlColorLabel2.Margin = New Padding(2)
        HtmlColorLabel2.Name = "HtmlColorLabel2"
        HtmlColorLabel2.Padding = New Padding(0, 0, 10, 0)
        HtmlColorLabel2.Size = New Size(110, 32)
        HtmlColorLabel2.TabIndex = 14
        HtmlColorLabel2.Text = "片尾时间戳"
        HtmlColorLabel2.TextAlign = LakeUI.HtmlColorLabel.TextAlignEnum.MiddleRight
        ' 
        ' MTB_片头时间戳
        ' 
        MTB_片头时间戳.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MTB_片头时间戳.BorderColor = Color.Transparent
        MTB_片头时间戳.BorderColorFocus = Color.FromArgb(CByte(80), CByte(220), CByte(220), CByte(220))
        MTB_片头时间戳.BorderRadius = 10
        MTB_片头时间戳.CaretColor = Color.FromArgb(CByte(220), CByte(220), CByte(220))
        MTB_片头时间戳.Dock = DockStyle.Left
        MTB_片头时间戳.Location = New Point(130, 10)
        MTB_片头时间戳.Margin = New Padding(2)
        MTB_片头时间戳.Name = "MTB_片头时间戳"
        MTB_片头时间戳.Padding = New Padding(10, 0, 10, 0)
        MTB_片头时间戳.ScrollBarColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MTB_片头时间戳.ScrollBarHoverColor = Color.FromArgb(CByte(120), CByte(220), CByte(220), CByte(220))
        MTB_片头时间戳.ScrollBarTrackColor = Color.FromArgb(CByte(20), CByte(220), CByte(220), CByte(220))
        MTB_片头时间戳.SelectionColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MTB_片头时间戳.Size = New Size(190, 32)
        MTB_片头时间戳.TabIndex = 13
        MTB_片头时间戳.WaterText = "留空则从头评测"
        MTB_片头时间戳.WaterTextForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        ' 
        ' HtmlColorLabel3
        ' 
        HtmlColorLabel3.AutoSizeMode = AutoSizeMode.GrowAndShrink
        HtmlColorLabel3.Dock = DockStyle.Left
        HtmlColorLabel3.Location = New Point(0, 10)
        HtmlColorLabel3.Margin = New Padding(2)
        HtmlColorLabel3.Name = "HtmlColorLabel3"
        HtmlColorLabel3.Padding = New Padding(0, 0, 10, 0)
        HtmlColorLabel3.Size = New Size(130, 32)
        HtmlColorLabel3.TabIndex = 12
        HtmlColorLabel3.Text = "片头时间戳"
        HtmlColorLabel3.TextAlign = LakeUI.HtmlColorLabel.TextAlignEnum.MiddleRight
        ' 
        ' Panel7
        ' 
        Panel7.BackColor = Color.Transparent
        Panel7.BackColor1 = Color.Transparent
        Panel7.BorderSize = 0
        Panel7.Controls.Add(MCB_去极值)
        Panel7.Controls.Add(HCL_极值说明)
        Panel7.Controls.Add(JustEmptyControl17)
        Panel7.Controls.Add(MTB_2SE_XPSNR)
        Panel7.Controls.Add(JustEmptyControl16)
        Panel7.Controls.Add(MTB_2SE_VMAF)
        Panel7.Controls.Add(JustEmptyControl15)
        Panel7.Controls.Add(MTB_2SE_SSIM)
        Panel7.Controls.Add(JustEmptyControl14)
        Panel7.Controls.Add(MTB_2SE_PSNR)
        Panel7.Controls.Add(上限标签)
        Panel7.Dock = DockStyle.Top
        Panel7.Location = New Point(20, 127)
        Panel7.MinimumSize = New Size(745, 0)
        Panel7.Name = "Panel7"
        Panel7.Padding = New Padding(0, 10, 0, 0)
        Panel7.Size = New Size(777, 42)
        Panel7.TabIndex = 7
        ' 
        ' MCB_去极值
        ' 
        MCB_去极值.BoxBorderRadius = 5
        MCB_去极值.BoxBorderSize = 0
        MCB_去极值.BoxCheckedBackColor = Color.OliveDrab
        MCB_去极值.BoxInnerPadding = 6
        MCB_去极值.BoxSize = 22
        MCB_去极值.BoxTextSpacing = 10
        MCB_去极值.BoxUncheckedBackColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_去极值.ClickAnywhere = True
        MCB_去极值.Dock = DockStyle.Fill
        MCB_去极值.Location = New Point(560, 10)
        MCB_去极值.Name = "MCB_去极值"
        MCB_去极值.Size = New Size(217, 32)
        MCB_去极值.TabIndex = 10
        MCB_去极值.Text = "剔除最高、最低各 5%"
        ' 
        ' HCL_极值说明
        ' 
        HCL_极值说明.AutoSizeMode = AutoSizeMode.GrowAndShrink
        HCL_极值说明.Dock = DockStyle.Left
        HCL_极值说明.InfoIconTextGap = 0
        HCL_极值说明.Location = New Point(530, 10)
        HCL_极值说明.Margin = New Padding(2)
        HCL_极值说明.Name = "HCL_极值说明"
        HCL_极值说明.Size = New Size(30, 32)
        HCL_极值说明.TabIndex = 11
        HCL_极值说明.Text = " "
        HCL_极值说明.TextAlign = LakeUI.HtmlColorLabel.TextAlignEnum.MiddleLeft
        HCL_极值说明.ToolTipMaxWidth = 500
        HCL_极值说明.ToolTipText = resources.GetString("HCL_极值说明.ToolTipText")
        ' 
        ' JustEmptyControl17
        ' 
        JustEmptyControl17.Dock = DockStyle.Left
        JustEmptyControl17.Location = New Point(520, 10)
        JustEmptyControl17.Name = "JustEmptyControl17"
        JustEmptyControl17.Size = New Size(10, 32)
        JustEmptyControl17.TabIndex = 9
        ' 
        ' MTB_2SE_XPSNR
        ' 
        MTB_2SE_XPSNR.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MTB_2SE_XPSNR.BorderColor = Color.Transparent
        MTB_2SE_XPSNR.BorderColorFocus = Color.FromArgb(CByte(80), CByte(220), CByte(220), CByte(220))
        MTB_2SE_XPSNR.BorderRadius = 10
        MTB_2SE_XPSNR.CaretColor = Color.FromArgb(CByte(220), CByte(220), CByte(220))
        MTB_2SE_XPSNR.Dock = DockStyle.Left
        MTB_2SE_XPSNR.Location = New Point(430, 10)
        MTB_2SE_XPSNR.Margin = New Padding(2)
        MTB_2SE_XPSNR.Name = "MTB_2SE_XPSNR"
        MTB_2SE_XPSNR.Padding = New Padding(10, 0, 10, 0)
        MTB_2SE_XPSNR.ScrollBarColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MTB_2SE_XPSNR.ScrollBarHoverColor = Color.FromArgb(CByte(120), CByte(220), CByte(220), CByte(220))
        MTB_2SE_XPSNR.ScrollBarTrackColor = Color.FromArgb(CByte(20), CByte(220), CByte(220), CByte(220))
        MTB_2SE_XPSNR.SelectionColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MTB_2SE_XPSNR.Size = New Size(90, 32)
        MTB_2SE_XPSNR.TabIndex = 8
        MTB_2SE_XPSNR.Text = "0.1"
        MTB_2SE_XPSNR.WaterTextForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        ' 
        ' JustEmptyControl16
        ' 
        JustEmptyControl16.Dock = DockStyle.Left
        JustEmptyControl16.Location = New Point(420, 10)
        JustEmptyControl16.Name = "JustEmptyControl16"
        JustEmptyControl16.Size = New Size(10, 32)
        JustEmptyControl16.TabIndex = 7
        ' 
        ' MTB_2SE_VMAF
        ' 
        MTB_2SE_VMAF.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MTB_2SE_VMAF.BorderColor = Color.Transparent
        MTB_2SE_VMAF.BorderColorFocus = Color.FromArgb(CByte(80), CByte(220), CByte(220), CByte(220))
        MTB_2SE_VMAF.BorderRadius = 10
        MTB_2SE_VMAF.CaretColor = Color.FromArgb(CByte(220), CByte(220), CByte(220))
        MTB_2SE_VMAF.Dock = DockStyle.Left
        MTB_2SE_VMAF.Location = New Point(330, 10)
        MTB_2SE_VMAF.Margin = New Padding(2)
        MTB_2SE_VMAF.Name = "MTB_2SE_VMAF"
        MTB_2SE_VMAF.Padding = New Padding(10, 0, 10, 0)
        MTB_2SE_VMAF.ScrollBarColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MTB_2SE_VMAF.ScrollBarHoverColor = Color.FromArgb(CByte(120), CByte(220), CByte(220), CByte(220))
        MTB_2SE_VMAF.ScrollBarTrackColor = Color.FromArgb(CByte(20), CByte(220), CByte(220), CByte(220))
        MTB_2SE_VMAF.SelectionColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MTB_2SE_VMAF.Size = New Size(90, 32)
        MTB_2SE_VMAF.TabIndex = 6
        MTB_2SE_VMAF.Text = "0.1"
        MTB_2SE_VMAF.WaterTextForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        ' 
        ' JustEmptyControl15
        ' 
        JustEmptyControl15.Dock = DockStyle.Left
        JustEmptyControl15.Location = New Point(320, 10)
        JustEmptyControl15.Name = "JustEmptyControl15"
        JustEmptyControl15.Size = New Size(10, 32)
        JustEmptyControl15.TabIndex = 5
        ' 
        ' MTB_2SE_SSIM
        ' 
        MTB_2SE_SSIM.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MTB_2SE_SSIM.BorderColor = Color.Transparent
        MTB_2SE_SSIM.BorderColorFocus = Color.FromArgb(CByte(80), CByte(220), CByte(220), CByte(220))
        MTB_2SE_SSIM.BorderRadius = 10
        MTB_2SE_SSIM.CaretColor = Color.FromArgb(CByte(220), CByte(220), CByte(220))
        MTB_2SE_SSIM.Dock = DockStyle.Left
        MTB_2SE_SSIM.Location = New Point(230, 10)
        MTB_2SE_SSIM.Margin = New Padding(2)
        MTB_2SE_SSIM.Name = "MTB_2SE_SSIM"
        MTB_2SE_SSIM.Padding = New Padding(10, 0, 10, 0)
        MTB_2SE_SSIM.ScrollBarColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MTB_2SE_SSIM.ScrollBarHoverColor = Color.FromArgb(CByte(120), CByte(220), CByte(220), CByte(220))
        MTB_2SE_SSIM.ScrollBarTrackColor = Color.FromArgb(CByte(20), CByte(220), CByte(220), CByte(220))
        MTB_2SE_SSIM.SelectionColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MTB_2SE_SSIM.Size = New Size(90, 32)
        MTB_2SE_SSIM.TabIndex = 4
        MTB_2SE_SSIM.Text = "0.001"
        MTB_2SE_SSIM.WaterTextForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        ' 
        ' JustEmptyControl14
        ' 
        JustEmptyControl14.Dock = DockStyle.Left
        JustEmptyControl14.Location = New Point(220, 10)
        JustEmptyControl14.Name = "JustEmptyControl14"
        JustEmptyControl14.Size = New Size(10, 32)
        JustEmptyControl14.TabIndex = 3
        ' 
        ' MTB_2SE_PSNR
        ' 
        MTB_2SE_PSNR.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MTB_2SE_PSNR.BorderColor = Color.Transparent
        MTB_2SE_PSNR.BorderColorFocus = Color.FromArgb(CByte(80), CByte(220), CByte(220), CByte(220))
        MTB_2SE_PSNR.BorderRadius = 10
        MTB_2SE_PSNR.CaretColor = Color.FromArgb(CByte(220), CByte(220), CByte(220))
        MTB_2SE_PSNR.Dock = DockStyle.Left
        MTB_2SE_PSNR.Location = New Point(130, 10)
        MTB_2SE_PSNR.Margin = New Padding(2)
        MTB_2SE_PSNR.Name = "MTB_2SE_PSNR"
        MTB_2SE_PSNR.Padding = New Padding(10, 0, 10, 0)
        MTB_2SE_PSNR.ScrollBarColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MTB_2SE_PSNR.ScrollBarHoverColor = Color.FromArgb(CByte(120), CByte(220), CByte(220), CByte(220))
        MTB_2SE_PSNR.ScrollBarTrackColor = Color.FromArgb(CByte(20), CByte(220), CByte(220), CByte(220))
        MTB_2SE_PSNR.SelectionColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MTB_2SE_PSNR.Size = New Size(90, 32)
        MTB_2SE_PSNR.TabIndex = 2
        MTB_2SE_PSNR.Text = "0.1"
        MTB_2SE_PSNR.WaterTextForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        ' 
        ' 上限标签
        ' 
        上限标签.AutoSizeMode = AutoSizeMode.GrowAndShrink
        上限标签.Dock = DockStyle.Left
        上限标签.InfoIconSizeRatio = 0.8F
        上限标签.InfoIconTextGap = 8
        上限标签.Location = New Point(0, 10)
        上限标签.Margin = New Padding(2)
        上限标签.Name = "上限标签"
        上限标签.Padding = New Padding(0, 0, 10, 0)
        上限标签.Size = New Size(130, 32)
        上限标签.TabIndex = 0
        上限标签.Text = "2SE 上限"
        上限标签.TextAlign = LakeUI.HtmlColorLabel.TextAlignEnum.MiddleRight
        ' 
        ' Panel3
        ' 
        Panel3.BackColor = Color.Transparent
        Panel3.BackColor1 = Color.Transparent
        Panel3.BorderSize = 0
        Panel3.Controls.Add(MCB_掐头去尾)
        Panel3.Controls.Add(HCL_评测项目和掐头去尾说明)
        Panel3.Controls.Add(MCB_XPSNR)
        Panel3.Controls.Add(MCB_VMAF)
        Panel3.Controls.Add(MCB_SSIM)
        Panel3.Controls.Add(MCB_PSNR)
        Panel3.Controls.Add(HtmlColorLabel4)
        Panel3.Dock = DockStyle.Top
        Panel3.Location = New Point(20, 85)
        Panel3.MinimumSize = New Size(745, 0)
        Panel3.Name = "Panel3"
        Panel3.Padding = New Padding(0, 10, 0, 0)
        Panel3.Size = New Size(777, 42)
        Panel3.TabIndex = 6
        ' 
        ' MCB_掐头去尾
        ' 
        MCB_掐头去尾.BoxBorderRadius = 5
        MCB_掐头去尾.BoxBorderSize = 0
        MCB_掐头去尾.BoxCheckedBackColor = Color.OliveDrab
        MCB_掐头去尾.BoxInnerPadding = 6
        MCB_掐头去尾.BoxSize = 22
        MCB_掐头去尾.BoxTextSpacing = 10
        MCB_掐头去尾.BoxUncheckedBackColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_掐头去尾.ClickAnywhere = True
        MCB_掐头去尾.Dock = DockStyle.Fill
        MCB_掐头去尾.Location = New Point(560, 10)
        MCB_掐头去尾.Name = "MCB_掐头去尾"
        MCB_掐头去尾.Size = New Size(217, 32)
        MCB_掐头去尾.TabIndex = 6
        MCB_掐头去尾.Text = "掐头去尾"
        ' 
        ' HCL_评测项目和掐头去尾说明
        ' 
        HCL_评测项目和掐头去尾说明.AutoSizeMode = AutoSizeMode.GrowAndShrink
        HCL_评测项目和掐头去尾说明.Dock = DockStyle.Left
        HCL_评测项目和掐头去尾说明.InfoIconTextGap = 0
        HCL_评测项目和掐头去尾说明.Location = New Point(530, 10)
        HCL_评测项目和掐头去尾说明.Margin = New Padding(2)
        HCL_评测项目和掐头去尾说明.Name = "HCL_评测项目和掐头去尾说明"
        HCL_评测项目和掐头去尾说明.Size = New Size(30, 32)
        HCL_评测项目和掐头去尾说明.TabIndex = 7
        HCL_评测项目和掐头去尾说明.Text = " "
        HCL_评测项目和掐头去尾说明.TextAlign = LakeUI.HtmlColorLabel.TextAlignEnum.MiddleLeft
        HCL_评测项目和掐头去尾说明.ToolTipMaxWidth = 500
        HCL_评测项目和掐头去尾说明.ToolTipText = resources.GetString("HCL_评测项目和掐头去尾说明.ToolTipText")
        ' 
        ' MCB_XPSNR
        ' 
        MCB_XPSNR.BoxBorderRadius = 5
        MCB_XPSNR.BoxBorderSize = 0
        MCB_XPSNR.BoxCheckedBackColor = Color.OliveDrab
        MCB_XPSNR.BoxInnerPadding = 6
        MCB_XPSNR.BoxSize = 22
        MCB_XPSNR.BoxTextSpacing = 10
        MCB_XPSNR.BoxUncheckedBackColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_XPSNR.ClickAnywhere = True
        MCB_XPSNR.Controls.Add(EPB_抽样_XPSNR)
        MCB_XPSNR.Dock = DockStyle.Left
        MCB_XPSNR.Location = New Point(430, 10)
        MCB_XPSNR.Name = "MCB_XPSNR"
        MCB_XPSNR.Size = New Size(100, 32)
        MCB_XPSNR.TabIndex = 5
        MCB_XPSNR.Text = "XPSNR"
        ' 
        ' EPB_抽样_XPSNR
        ' 
        EPB_抽样_XPSNR.BackColor1 = Color.OliveDrab
        EPB_抽样_XPSNR.BorderRadius = 1
        EPB_抽样_XPSNR.DisabledOverlayColor = Color.Transparent
        EPB_抽样_XPSNR.Enabled = False
        EPB_抽样_XPSNR.FillColor = Color.White
        EPB_抽样_XPSNR.Location = New Point(5, 15)
        EPB_抽样_XPSNR.Name = "EPB_抽样_XPSNR"
        EPB_抽样_XPSNR.Size = New Size(12, 2)
        EPB_抽样_XPSNR.TabIndex = 0
        EPB_抽样_XPSNR.TabStop = False
        EPB_抽样_XPSNR.TrackColor = Color.Transparent
        EPB_抽样_XPSNR.Visible = False
        ' 
        ' MCB_VMAF
        ' 
        MCB_VMAF.BoxBorderRadius = 5
        MCB_VMAF.BoxBorderSize = 0
        MCB_VMAF.BoxCheckedBackColor = Color.OliveDrab
        MCB_VMAF.BoxInnerPadding = 6
        MCB_VMAF.BoxSize = 22
        MCB_VMAF.BoxTextSpacing = 10
        MCB_VMAF.BoxUncheckedBackColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_VMAF.ClickAnywhere = True
        MCB_VMAF.Controls.Add(EPB_抽样_VMAF)
        MCB_VMAF.Dock = DockStyle.Left
        MCB_VMAF.Location = New Point(330, 10)
        MCB_VMAF.Name = "MCB_VMAF"
        MCB_VMAF.Size = New Size(100, 32)
        MCB_VMAF.TabIndex = 4
        MCB_VMAF.Text = "VMAF"
        ' 
        ' EPB_抽样_VMAF
        ' 
        EPB_抽样_VMAF.BackColor1 = Color.OliveDrab
        EPB_抽样_VMAF.BorderRadius = 1
        EPB_抽样_VMAF.DisabledOverlayColor = Color.Transparent
        EPB_抽样_VMAF.Enabled = False
        EPB_抽样_VMAF.FillColor = Color.White
        EPB_抽样_VMAF.Location = New Point(5, 15)
        EPB_抽样_VMAF.Name = "EPB_抽样_VMAF"
        EPB_抽样_VMAF.Size = New Size(12, 2)
        EPB_抽样_VMAF.TabIndex = 0
        EPB_抽样_VMAF.TabStop = False
        EPB_抽样_VMAF.TrackColor = Color.Transparent
        EPB_抽样_VMAF.Visible = False
        ' 
        ' MCB_SSIM
        ' 
        MCB_SSIM.BoxBorderRadius = 5
        MCB_SSIM.BoxBorderSize = 0
        MCB_SSIM.BoxCheckedBackColor = Color.OliveDrab
        MCB_SSIM.BoxInnerPadding = 6
        MCB_SSIM.BoxSize = 22
        MCB_SSIM.BoxTextSpacing = 10
        MCB_SSIM.BoxUncheckedBackColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_SSIM.ClickAnywhere = True
        MCB_SSIM.Controls.Add(EPB_抽样_SSIM)
        MCB_SSIM.Dock = DockStyle.Left
        MCB_SSIM.Location = New Point(230, 10)
        MCB_SSIM.Name = "MCB_SSIM"
        MCB_SSIM.Size = New Size(100, 32)
        MCB_SSIM.TabIndex = 3
        MCB_SSIM.Text = "SSIM"
        ' 
        ' EPB_抽样_SSIM
        ' 
        EPB_抽样_SSIM.BackColor1 = Color.OliveDrab
        EPB_抽样_SSIM.BorderRadius = 1
        EPB_抽样_SSIM.DisabledOverlayColor = Color.Transparent
        EPB_抽样_SSIM.Enabled = False
        EPB_抽样_SSIM.FillColor = Color.White
        EPB_抽样_SSIM.Location = New Point(5, 15)
        EPB_抽样_SSIM.Name = "EPB_抽样_SSIM"
        EPB_抽样_SSIM.Size = New Size(12, 2)
        EPB_抽样_SSIM.TabIndex = 0
        EPB_抽样_SSIM.TabStop = False
        EPB_抽样_SSIM.TrackColor = Color.Transparent
        EPB_抽样_SSIM.Visible = False
        ' 
        ' MCB_PSNR
        ' 
        MCB_PSNR.BoxBorderRadius = 5
        MCB_PSNR.BoxBorderSize = 0
        MCB_PSNR.BoxCheckedBackColor = Color.OliveDrab
        MCB_PSNR.BoxInnerPadding = 6
        MCB_PSNR.BoxSize = 22
        MCB_PSNR.BoxTextSpacing = 10
        MCB_PSNR.BoxUncheckedBackColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_PSNR.ClickAnywhere = True
        MCB_PSNR.Controls.Add(EPB_抽样_PSNR)
        MCB_PSNR.Dock = DockStyle.Left
        MCB_PSNR.Location = New Point(130, 10)
        MCB_PSNR.Name = "MCB_PSNR"
        MCB_PSNR.Size = New Size(100, 32)
        MCB_PSNR.TabIndex = 2
        MCB_PSNR.Text = "PSNR"
        ' 
        ' EPB_抽样_PSNR
        ' 
        EPB_抽样_PSNR.BackColor1 = Color.OliveDrab
        EPB_抽样_PSNR.BorderRadius = 1
        EPB_抽样_PSNR.DisabledOverlayColor = Color.Transparent
        EPB_抽样_PSNR.Enabled = False
        EPB_抽样_PSNR.FillColor = Color.White
        EPB_抽样_PSNR.Location = New Point(5, 15)
        EPB_抽样_PSNR.Name = "EPB_抽样_PSNR"
        EPB_抽样_PSNR.Size = New Size(12, 2)
        EPB_抽样_PSNR.TabIndex = 0
        EPB_抽样_PSNR.TabStop = False
        EPB_抽样_PSNR.TrackColor = Color.Transparent
        EPB_抽样_PSNR.Visible = False
        ' 
        ' HtmlColorLabel4
        ' 
        HtmlColorLabel4.AutoSizeMode = AutoSizeMode.GrowAndShrink
        HtmlColorLabel4.Dock = DockStyle.Left
        HtmlColorLabel4.InfoIconSizeRatio = 0.8F
        HtmlColorLabel4.InfoIconTextGap = 6
        HtmlColorLabel4.Location = New Point(0, 10)
        HtmlColorLabel4.Margin = New Padding(2)
        HtmlColorLabel4.Name = "HtmlColorLabel4"
        HtmlColorLabel4.Padding = New Padding(0, 0, 10, 0)
        HtmlColorLabel4.Size = New Size(130, 32)
        HtmlColorLabel4.TabIndex = 0
        HtmlColorLabel4.Text = "<span style=""font-size:11"">要评测的项目</span>"
        HtmlColorLabel4.TextAlign = LakeUI.HtmlColorLabel.TextAlignEnum.MiddleRight
        HtmlColorLabel4.ToolTipMaxWidth = 500
        ' 
        ' Panel1
        ' 
        Panel1.AllowDrop = True
        Panel1.BackColor = Color.Transparent
        Panel1.BackColor1 = Color.Transparent
        Panel1.BorderSize = 0
        Panel1.Controls.Add(MTB_原视频文件路径)
        Panel1.Controls.Add(JustEmptyControl11)
        Panel1.Controls.Add(MB_添加对比视频)
        Panel1.Controls.Add(JustEmptyControl5)
        Panel1.Controls.Add(MB_选择原视频)
        Panel1.Dock = DockStyle.Top
        Panel1.Location = New Point(20, 43)
        Panel1.Name = "Panel1"
        Panel1.Padding = New Padding(0, 10, 0, 0)
        Panel1.Size = New Size(777, 42)
        Panel1.TabIndex = 5
        ' 
        ' MTB_原视频文件路径
        ' 
        MTB_原视频文件路径.AllowDrop = True
        MTB_原视频文件路径.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MTB_原视频文件路径.BorderColor = Color.Transparent
        MTB_原视频文件路径.BorderColorFocus = Color.FromArgb(CByte(80), CByte(220), CByte(220), CByte(220))
        MTB_原视频文件路径.BorderRadius = 10
        MTB_原视频文件路径.CaretColor = Color.FromArgb(CByte(220), CByte(220), CByte(220))
        MTB_原视频文件路径.Dock = DockStyle.Fill
        MTB_原视频文件路径.Location = New Point(130, 10)
        MTB_原视频文件路径.Margin = New Padding(2)
        MTB_原视频文件路径.Name = "MTB_原视频文件路径"
        MTB_原视频文件路径.Padding = New Padding(10, 0, 10, 0)
        MTB_原视频文件路径.ScrollBarColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MTB_原视频文件路径.ScrollBarHoverColor = Color.FromArgb(CByte(120), CByte(220), CByte(220), CByte(220))
        MTB_原视频文件路径.ScrollBarTrackColor = Color.FromArgb(CByte(20), CByte(220), CByte(220), CByte(220))
        MTB_原视频文件路径.SelectionColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MTB_原视频文件路径.Size = New Size(517, 32)
        MTB_原视频文件路径.TabIndex = 14
        MTB_原视频文件路径.WaterText = "原视频文件路径"
        MTB_原视频文件路径.WaterTextForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        ' 
        ' JustEmptyControl11
        ' 
        JustEmptyControl11.Dock = DockStyle.Right
        JustEmptyControl11.Location = New Point(647, 10)
        JustEmptyControl11.Name = "JustEmptyControl11"
        JustEmptyControl11.Size = New Size(10, 32)
        JustEmptyControl11.TabIndex = 18
        ' 
        ' MB_添加对比视频
        ' 
        MB_添加对比视频.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MB_添加对比视频.BorderRadius = 10
        MB_添加对比视频.BorderSize = 0
        MB_添加对比视频.Dock = DockStyle.Right
        MB_添加对比视频.HoverBackColor1 = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        MB_添加对比视频.Location = New Point(657, 10)
        MB_添加对比视频.Margin = New Padding(2)
        MB_添加对比视频.Name = "MB_添加对比视频"
        MB_添加对比视频.PressedBackColor1 = Color.FromArgb(CByte(80), CByte(220), CByte(220), CByte(220))
        MB_添加对比视频.Size = New Size(120, 32)
        MB_添加对比视频.TabIndex = 17
        MB_添加对比视频.Text = "添加对比视频"
        ' 
        ' JustEmptyControl5
        ' 
        JustEmptyControl5.Dock = DockStyle.Left
        JustEmptyControl5.Location = New Point(120, 10)
        JustEmptyControl5.Name = "JustEmptyControl5"
        JustEmptyControl5.Size = New Size(10, 32)
        JustEmptyControl5.TabIndex = 16
        ' 
        ' MB_选择原视频
        ' 
        MB_选择原视频.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MB_选择原视频.BorderRadius = 10
        MB_选择原视频.BorderSize = 0
        MB_选择原视频.Dock = DockStyle.Left
        MB_选择原视频.HoverBackColor1 = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        MB_选择原视频.Location = New Point(0, 10)
        MB_选择原视频.Margin = New Padding(2)
        MB_选择原视频.Name = "MB_选择原视频"
        MB_选择原视频.PressedBackColor1 = Color.FromArgb(CByte(80), CByte(220), CByte(220), CByte(220))
        MB_选择原视频.Size = New Size(120, 32)
        MB_选择原视频.TabIndex = 15
        MB_选择原视频.Text = "选择原视频"
        ' 
        ' HtmlColorLabel1
        ' 
        HtmlColorLabel1.AutoSize = True
        HtmlColorLabel1.AutoSizeMode = AutoSizeMode.GrowAndShrink
        HtmlColorLabel1.Dock = DockStyle.Top
        HtmlColorLabel1.ForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        HtmlColorLabel1.Location = New Point(20, 20)
        HtmlColorLabel1.Margin = New Padding(2)
        HtmlColorLabel1.Name = "HtmlColorLabel1"
        HtmlColorLabel1.Size = New Size(777, 23)
        HtmlColorLabel1.TabIndex = 4
        HtmlColorLabel1.Text = "<span style=""font-size:13; color:Silver"">简易质量评测</span>   任何一种评测标准都不是万能的，请以人眼视觉感受为准；此功能由社区提供部分支持"
        ' 
        ' Form_v6_集成工具_质量评测
        ' 
        AllowDrop = True
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.FromArgb(CByte(24), CByte(24), CByte(24))
        ClientSize = New Size(817, 603)
        Controls.Add(ModernPanel1)
        Font = New Font("Microsoft YaHei UI", 10F)
        ForeColor = Color.Silver
        Name = "Form_v6_集成工具_质量评测"
        Text = "Form_v6_集成工具_质量评测"
        ModernPanel1.ResumeLayout(False)
        ModernPanel1.PerformLayout()
        Panel6.ResumeLayout(False)
        Panel4.ResumeLayout(False)
        Panel5.ResumeLayout(False)
        Panel2.ResumeLayout(False)
        Panel7.ResumeLayout(False)
        Panel3.ResumeLayout(False)
        MCB_XPSNR.ResumeLayout(False)
        MCB_VMAF.ResumeLayout(False)
        MCB_SSIM.ResumeLayout(False)
        MCB_PSNR.ResumeLayout(False)
        Panel1.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents ModernPanel1 As LakeUI.ModernPanel
    Friend WithEvents HtmlColorLabel1 As LakeUI.HtmlColorLabel
    Friend WithEvents Panel1 As LakeUI.ModernPanel
    Friend WithEvents Panel2 As LakeUI.ModernPanel
    Friend WithEvents HtmlColorLabel3 As LakeUI.HtmlColorLabel
    Friend WithEvents MTB_片头时间戳 As LakeUI.ModernTextBox
    Friend WithEvents MTB_片尾时间戳 As LakeUI.ModernTextBox
    Friend WithEvents HtmlColorLabel2 As LakeUI.HtmlColorLabel
    Friend WithEvents Panel7 As LakeUI.ModernPanel
    Friend WithEvents HCL_极值说明 As 评测说明标签
    Friend WithEvents MCB_去极值 As LakeUI.ModernCheckBox
    Friend WithEvents MTB_2SE_XPSNR As LakeUI.ModernTextBox
    Friend WithEvents JustEmptyControl16 As LakeUI.JustEmptyControl
    Friend WithEvents MTB_2SE_VMAF As LakeUI.ModernTextBox
    Friend WithEvents JustEmptyControl15 As LakeUI.JustEmptyControl
    Friend WithEvents MTB_2SE_SSIM As LakeUI.ModernTextBox
    Friend WithEvents JustEmptyControl14 As LakeUI.JustEmptyControl
    Friend WithEvents MTB_2SE_PSNR As LakeUI.ModernTextBox
    Friend WithEvents 上限标签 As LakeUI.HtmlColorLabel
    Friend WithEvents Panel3 As LakeUI.ModernPanel
    Friend WithEvents HCL_评测项目和掐头去尾说明 As 评测说明标签
    Friend WithEvents MCB_掐头去尾 As LakeUI.ModernCheckBox
    Friend WithEvents MCB_XPSNR As LakeUI.ModernCheckBox
    Friend WithEvents EPB_抽样_XPSNR As LakeUI.ExcellentProgressBar
    Friend WithEvents MCB_VMAF As LakeUI.ModernCheckBox
    Friend WithEvents EPB_抽样_VMAF As LakeUI.ExcellentProgressBar
    Friend WithEvents MCB_SSIM As LakeUI.ModernCheckBox
    Friend WithEvents EPB_抽样_SSIM As LakeUI.ExcellentProgressBar
    Friend WithEvents MCB_PSNR As LakeUI.ModernCheckBox
    Friend WithEvents EPB_抽样_PSNR As LakeUI.ExcellentProgressBar
    Friend WithEvents HtmlColorLabel4 As LakeUI.HtmlColorLabel
    Friend WithEvents Panel4 As LakeUI.ModernPanel
    Friend WithEvents MCB_模型选择 As VmafModelComboBox
    Friend WithEvents MCB_Pooling As LakeUI.ModernComboBox
    Friend WithEvents MCB_SubSample As LakeUI.ModernComboBox
    Friend WithEvents JustEmptyControl1 As LakeUI.JustEmptyControl
    Friend WithEvents Panel5 As LakeUI.ModernPanel
    Friend WithEvents HtmlColorLabel7 As LakeUI.HtmlColorLabel
    Friend WithEvents HtmlColorLabel6 As LakeUI.HtmlColorLabel
    Friend WithEvents HtmlColorLabel9 As LakeUI.HtmlColorLabel
    Friend WithEvents HtmlColorLabel8 As LakeUI.HtmlColorLabel
    Friend WithEvents Panel6 As LakeUI.ModernPanel
    Friend WithEvents MB_图表窗口 As LakeUI.ModernButton
    Friend WithEvents MB_移除选中文件 As LakeUI.ModernButton
    Friend WithEvents JustEmptyControl4 As LakeUI.JustEmptyControl
    Friend WithEvents MB_清除全部记录 As LakeUI.ModernButton
    Friend WithEvents JustEmptyControl3 As LakeUI.JustEmptyControl
    Friend WithEvents MB_清除选中记录 As LakeUI.ModernButton
    Friend WithEvents JustEmptyControl6 As LakeUI.JustEmptyControl
    Friend WithEvents MB_开始评测 As LakeUI.ModernButton
    Friend WithEvents UltraDetailListView1 As LakeUI.UltraDetailListView
    Friend WithEvents MTB_原视频文件路径 As LakeUI.ModernTextBox
    Friend WithEvents JustEmptyControl5 As LakeUI.JustEmptyControl
    Friend WithEvents MB_选择原视频 As LakeUI.ModernButton
    Friend WithEvents MB_移除全部文件 As LakeUI.ModernButton
    Friend WithEvents JustEmptyControl7 As LakeUI.JustEmptyControl
    Friend WithEvents MB_导出记录 As LakeUI.ModernButton
    Friend WithEvents JustEmptyControl9 As LakeUI.JustEmptyControl
    Friend WithEvents JustEmptyControl8 As LakeUI.JustEmptyControl
    Friend WithEvents JustEmptyControl2 As LakeUI.JustEmptyControl
    Friend WithEvents JustEmptyControl10 As LakeUI.JustEmptyControl
    Friend WithEvents MB_刷新VMAF模型 As LakeUI.ModernButton
    Friend WithEvents JustEmptyControl11 As LakeUI.JustEmptyControl
    Friend WithEvents MB_添加对比视频 As LakeUI.ModernButton
    Friend WithEvents JustEmptyControl17 As LakeUI.JustEmptyControl
End Class
