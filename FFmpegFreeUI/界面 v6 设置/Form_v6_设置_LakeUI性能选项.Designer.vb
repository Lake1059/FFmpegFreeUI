<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form_v6_设置_LakeUI性能选项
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
        Dim ToolTipEntry3 As LakeUI.ModernComboBox.ToolTipEntry = New LakeUI.ModernComboBox.ToolTipEntry()
        Dim ToolTipEntry4 As LakeUI.ModernComboBox.ToolTipEntry = New LakeUI.ModernComboBox.ToolTipEntry()
        ModernPanel1 = New LakeUI.ModernPanel()
        ModernPanel3 = New LakeUI.ModernPanel()
        HtmlColorLabel4 = New LakeUI.HtmlColorLabel()
        MCB_渲染任务后台并发 = New LakeUI.ModernComboBox()
        Panel6 = New LakeUI.ModernPanel()
        HtmlColorLabel2 = New LakeUI.HtmlColorLabel()
        MCB_全局动画帧率 = New LakeUI.ModernComboBox()
        HtmlColorLabel3 = New LakeUI.HtmlColorLabel()
        Panel11 = New LakeUI.ModernPanel()
        MCB_SSAA分桶粒度 = New LakeUI.ModernComboBox()
        JustEmptyControl5 = New LakeUI.JustEmptyControl()
        MCB_超容器背景映射脏区策略极限 = New LakeUI.ModernComboBox()
        Panel4 = New LakeUI.ModernPanel()
        MCB_DW字体相关预算 = New LakeUI.ModernComboBox()
        JustEmptyControl3 = New LakeUI.JustEmptyControl()
        MCB_D2D每对象画刷缓存数量 = New LakeUI.ModernComboBox()
        Panel1 = New LakeUI.ModernPanel()
        MCB_超容器背景映射源位图缓存 = New LakeUI.ModernComboBox()
        JustEmptyControl4 = New LakeUI.JustEmptyControl()
        MCB_D2DImage缓存预算 = New LakeUI.ModernComboBox()
        HtmlColorLabel7 = New LakeUI.HtmlColorLabel()
        Panel8 = New LakeUI.ModernPanel()
        MCB_SSAA = New LakeUI.ModernComboBox()
        JustEmptyControl2 = New LakeUI.JustEmptyControl()
        MCB_文字渲染模式 = New LakeUI.ModernComboBox()
        JustEmptyControl1 = New LakeUI.JustEmptyControl()
        MCB_GPU抗锯齿 = New LakeUI.ModernComboBox()
        HtmlColorLabel11 = New LakeUI.HtmlColorLabel()
        ModernPanel4 = New LakeUI.ModernPanel()
        HtmlColorLabel5 = New LakeUI.HtmlColorLabel()
        MCB_DX12Atlas并行命令录制 = New LakeUI.ModernComboBox()
        ModernPanel2 = New LakeUI.ModernPanel()
        HtmlColorLabel1 = New LakeUI.HtmlColorLabel()
        MCB_DX版本 = New LakeUI.ModernComboBox()
        HtmlColorLabel15 = New LakeUI.HtmlColorLabel()
        JustEmptyControl6 = New LakeUI.JustEmptyControl()
        MCB_全局平滑滚动 = New LakeUI.ModernComboBox()
        ModernPanel1.SuspendLayout()
        ModernPanel3.SuspendLayout()
        Panel6.SuspendLayout()
        Panel11.SuspendLayout()
        Panel4.SuspendLayout()
        Panel1.SuspendLayout()
        Panel8.SuspendLayout()
        ModernPanel4.SuspendLayout()
        ModernPanel2.SuspendLayout()
        SuspendLayout()
        ' 
        ' ModernPanel1
        ' 
        ModernPanel1.BackColor = Color.Transparent
        ModernPanel1.BackColor1 = Color.Transparent
        ModernPanel1.BorderSize = 0
        ModernPanel1.Controls.Add(ModernPanel3)
        ModernPanel1.Controls.Add(Panel6)
        ModernPanel1.Controls.Add(HtmlColorLabel3)
        ModernPanel1.Controls.Add(Panel11)
        ModernPanel1.Controls.Add(Panel4)
        ModernPanel1.Controls.Add(Panel1)
        ModernPanel1.Controls.Add(HtmlColorLabel7)
        ModernPanel1.Controls.Add(Panel8)
        ModernPanel1.Controls.Add(HtmlColorLabel11)
        ModernPanel1.Controls.Add(ModernPanel4)
        ModernPanel1.Controls.Add(ModernPanel2)
        ModernPanel1.Controls.Add(HtmlColorLabel15)
        ModernPanel1.Dock = DockStyle.Fill
        ModernPanel1.Location = New Point(0, 0)
        ModernPanel1.Name = "ModernPanel1"
        ModernPanel1.Padding = New Padding(20)
        ModernPanel1.ScrollBarMode = LakeUI.ModernPanel.ScrollMode.Vertical
        ModernPanel1.Size = New Size(769, 683)
        ModernPanel1.TabIndex = 0
        ' 
        ' ModernPanel3
        ' 
        ModernPanel3.BackColor = Color.Transparent
        ModernPanel3.BackColor1 = Color.Transparent
        ModernPanel3.BorderSize = 0
        ModernPanel3.Controls.Add(HtmlColorLabel4)
        ModernPanel3.Controls.Add(MCB_渲染任务后台并发)
        ModernPanel3.Dock = DockStyle.Top
        ModernPanel3.Location = New Point(20, 466)
        ModernPanel3.Name = "ModernPanel3"
        ModernPanel3.Padding = New Padding(0, 10, 0, 0)
        ModernPanel3.Size = New Size(729, 42)
        ModernPanel3.TabIndex = 42
        ' 
        ' HtmlColorLabel4
        ' 
        HtmlColorLabel4.AutoSizeMode = AutoSizeMode.GrowAndShrink
        HtmlColorLabel4.Dock = DockStyle.Fill
        HtmlColorLabel4.ForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        HtmlColorLabel4.Location = New Point(300, 10)
        HtmlColorLabel4.Margin = New Padding(2)
        HtmlColorLabel4.Name = "HtmlColorLabel4"
        HtmlColorLabel4.Padding = New Padding(10, 0, 0, 0)
        HtmlColorLabel4.Size = New Size(429, 32)
        HtmlColorLabel4.TabIndex = 18
        HtmlColorLabel4.Text = "总是不会超过 CPU 物理核心数"
        HtmlColorLabel4.TextAlign = LakeUI.HtmlColorLabel.TextAlignEnum.MiddleLeft
        ' 
        ' MCB_渲染任务后台并发
        ' 
        MCB_渲染任务后台并发.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_渲染任务后台并发.BorderRadius = 10
        MCB_渲染任务后台并发.BorderSize = 0
        MCB_渲染任务后台并发.Dock = DockStyle.Left
        MCB_渲染任务后台并发.DropDownBackdropBlurPasses = 2
        MCB_渲染任务后台并发.DropDownBackdropBlurRadius = 30
        MCB_渲染任务后台并发.DropDownBackdropMode = LakeUI.PopupBackdropMode.Auto
        MCB_渲染任务后台并发.DropDownHoverColor = Color.FromArgb(CByte(20), CByte(220), CByte(220), CByte(220))
        MCB_渲染任务后台并发.DropDownMode = LakeUI.ModernComboBox.DropDownDisplayMode.Overlay
        MCB_渲染任务后台并发.DropDownPadding = New Padding(10)
        MCB_渲染任务后台并发.DropDownSelectedColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_渲染任务后台并发.DropDownSelectedForeColor = Color.White
        MCB_渲染任务后台并发.HoverBackColor1 = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        MCB_渲染任务后台并发.Items.Add("1")
        MCB_渲染任务后台并发.Items.Add("2")
        MCB_渲染任务后台并发.Items.Add("3")
        MCB_渲染任务后台并发.Items.Add("4")
        MCB_渲染任务后台并发.Items.Add("5")
        MCB_渲染任务后台并发.Items.Add("6")
        MCB_渲染任务后台并发.Items.Add("7")
        MCB_渲染任务后台并发.Items.Add("8")
        MCB_渲染任务后台并发.Items.Add("9")
        MCB_渲染任务后台并发.Items.Add("10")
        MCB_渲染任务后台并发.Items.Add("11")
        MCB_渲染任务后台并发.Items.Add("12")
        MCB_渲染任务后台并发.Location = New Point(0, 10)
        MCB_渲染任务后台并发.Margin = New Padding(2)
        MCB_渲染任务后台并发.Name = "MCB_渲染任务后台并发"
        MCB_渲染任务后台并发.Padding = New Padding(10, 0, 10, 0)
        MCB_渲染任务后台并发.PrefixForeColor = Color.Orange
        MCB_渲染任务后台并发.PrefixGap = 10
        MCB_渲染任务后台并发.PrefixText = "渲染任务后台并发"
        MCB_渲染任务后台并发.SelectionColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_渲染任务后台并发.Size = New Size(300, 32)
        MCB_渲染任务后台并发.TabIndex = 0
        MCB_渲染任务后台并发.ToolTipGap = -1
        MCB_渲染任务后台并发.ToolTipMaxWidth = 350
        MCB_渲染任务后台并发.ToolTipPadding = New Padding(15)
        MCB_渲染任务后台并发.WaterTextForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        ' 
        ' Panel6
        ' 
        Panel6.BackColor = Color.Transparent
        Panel6.BackColor1 = Color.Transparent
        Panel6.BorderSize = 0
        Panel6.Controls.Add(HtmlColorLabel2)
        Panel6.Controls.Add(MCB_全局平滑滚动)
        Panel6.Controls.Add(JustEmptyControl6)
        Panel6.Controls.Add(MCB_全局动画帧率)
        Panel6.Dock = DockStyle.Top
        Panel6.Location = New Point(20, 424)
        Panel6.Name = "Panel6"
        Panel6.Padding = New Padding(0, 10, 0, 0)
        Panel6.Size = New Size(729, 42)
        Panel6.TabIndex = 23
        ' 
        ' HtmlColorLabel2
        ' 
        HtmlColorLabel2.AutoSizeMode = AutoSizeMode.GrowAndShrink
        HtmlColorLabel2.Dock = DockStyle.Fill
        HtmlColorLabel2.ForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        HtmlColorLabel2.Location = New Point(410, 10)
        HtmlColorLabel2.Margin = New Padding(2)
        HtmlColorLabel2.Name = "HtmlColorLabel2"
        HtmlColorLabel2.Padding = New Padding(10, 0, 0, 0)
        HtmlColorLabel2.Size = New Size(319, 32)
        HtmlColorLabel2.TabIndex = 18
        HtmlColorLabel2.Text = "动一下字体或重启来应用"
        HtmlColorLabel2.TextAlign = LakeUI.HtmlColorLabel.TextAlignEnum.MiddleLeft
        ' 
        ' MCB_全局动画帧率
        ' 
        MCB_全局动画帧率.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_全局动画帧率.BorderRadius = 10
        MCB_全局动画帧率.BorderSize = 0
        MCB_全局动画帧率.Dock = DockStyle.Left
        MCB_全局动画帧率.DropDownBackdropBlurPasses = 2
        MCB_全局动画帧率.DropDownBackdropBlurRadius = 30
        MCB_全局动画帧率.DropDownBackdropMode = LakeUI.PopupBackdropMode.Auto
        MCB_全局动画帧率.DropDownHoverColor = Color.FromArgb(CByte(20), CByte(220), CByte(220), CByte(220))
        MCB_全局动画帧率.DropDownMode = LakeUI.ModernComboBox.DropDownDisplayMode.Overlay
        MCB_全局动画帧率.DropDownPadding = New Padding(10)
        MCB_全局动画帧率.DropDownSelectedColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_全局动画帧率.DropDownSelectedForeColor = Color.White
        MCB_全局动画帧率.HoverBackColor1 = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        MCB_全局动画帧率.Items.Add("0")
        MCB_全局动画帧率.Items.Add("15")
        MCB_全局动画帧率.Items.Add("30")
        MCB_全局动画帧率.Items.Add("45")
        MCB_全局动画帧率.Items.Add("50")
        MCB_全局动画帧率.Items.Add("60")
        MCB_全局动画帧率.Items.Add("90")
        MCB_全局动画帧率.Items.Add("120")
        MCB_全局动画帧率.Location = New Point(0, 10)
        MCB_全局动画帧率.Margin = New Padding(2)
        MCB_全局动画帧率.Name = "MCB_全局动画帧率"
        MCB_全局动画帧率.Padding = New Padding(10, 0, 10, 0)
        MCB_全局动画帧率.PrefixForeColor = Color.Orange
        MCB_全局动画帧率.PrefixGap = 10
        MCB_全局动画帧率.PrefixText = "全局动画帧率"
        MCB_全局动画帧率.SelectionColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_全局动画帧率.Size = New Size(200, 32)
        MCB_全局动画帧率.TabIndex = 0
        MCB_全局动画帧率.ToolTipGap = -1
        MCB_全局动画帧率.ToolTipMaxWidth = 350
        MCB_全局动画帧率.ToolTipPadding = New Padding(15)
        MCB_全局动画帧率.WaterTextForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        ' 
        ' HtmlColorLabel3
        ' 
        HtmlColorLabel3.AutoSize = True
        HtmlColorLabel3.AutoSizeMode = AutoSizeMode.GrowAndShrink
        HtmlColorLabel3.Dock = DockStyle.Top
        HtmlColorLabel3.ForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        HtmlColorLabel3.Location = New Point(20, 381)
        HtmlColorLabel3.Margin = New Padding(2)
        HtmlColorLabel3.Name = "HtmlColorLabel3"
        HtmlColorLabel3.Padding = New Padding(0, 20, 0, 0)
        HtmlColorLabel3.Size = New Size(729, 43)
        HtmlColorLabel3.TabIndex = 22
        HtmlColorLabel3.Text = "<span style=""font-size:13; color:Silver"">渲染压力</span>"
        ' 
        ' Panel11
        ' 
        Panel11.BackColor = Color.Transparent
        Panel11.BackColor1 = Color.Transparent
        Panel11.BorderSize = 0
        Panel11.Controls.Add(MCB_SSAA分桶粒度)
        Panel11.Controls.Add(JustEmptyControl5)
        Panel11.Controls.Add(MCB_超容器背景映射脏区策略极限)
        Panel11.Dock = DockStyle.Top
        Panel11.Location = New Point(20, 339)
        Panel11.Name = "Panel11"
        Panel11.Padding = New Padding(0, 10, 0, 0)
        Panel11.Size = New Size(729, 42)
        Panel11.TabIndex = 39
        ' 
        ' MCB_SSAA分桶粒度
        ' 
        MCB_SSAA分桶粒度.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_SSAA分桶粒度.BorderRadius = 10
        MCB_SSAA分桶粒度.BorderSize = 0
        MCB_SSAA分桶粒度.Dock = DockStyle.Left
        MCB_SSAA分桶粒度.DropDownBackdropBlurPasses = 2
        MCB_SSAA分桶粒度.DropDownBackdropBlurRadius = 30
        MCB_SSAA分桶粒度.DropDownBackdropMode = LakeUI.PopupBackdropMode.Auto
        MCB_SSAA分桶粒度.DropDownHoverColor = Color.FromArgb(CByte(20), CByte(220), CByte(220), CByte(220))
        MCB_SSAA分桶粒度.DropDownMode = LakeUI.ModernComboBox.DropDownDisplayMode.Overlay
        MCB_SSAA分桶粒度.DropDownPadding = New Padding(10)
        MCB_SSAA分桶粒度.DropDownSelectedColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_SSAA分桶粒度.DropDownSelectedForeColor = Color.White
        MCB_SSAA分桶粒度.HoverBackColor1 = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        MCB_SSAA分桶粒度.Items.Add("32 px")
        MCB_SSAA分桶粒度.Items.Add("64 px 默认")
        MCB_SSAA分桶粒度.Items.Add("96 px")
        MCB_SSAA分桶粒度.Items.Add("128 px")
        MCB_SSAA分桶粒度.Items.Add("192 px")
        MCB_SSAA分桶粒度.Items.Add("256 px")
        MCB_SSAA分桶粒度.Items.Add("384 px")
        MCB_SSAA分桶粒度.Items.Add("512 px")
        MCB_SSAA分桶粒度.Items.Add("1024 px")
        MCB_SSAA分桶粒度.Location = New Point(310, 10)
        MCB_SSAA分桶粒度.Margin = New Padding(2)
        MCB_SSAA分桶粒度.Name = "MCB_SSAA分桶粒度"
        MCB_SSAA分桶粒度.Padding = New Padding(10, 0, 10, 0)
        MCB_SSAA分桶粒度.PrefixForeColor = Color.Orange
        MCB_SSAA分桶粒度.PrefixGap = 10
        MCB_SSAA分桶粒度.PrefixText = "SSAA 分桶粒度"
        MCB_SSAA分桶粒度.SelectionColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_SSAA分桶粒度.Size = New Size(300, 32)
        MCB_SSAA分桶粒度.TabIndex = 1
        MCB_SSAA分桶粒度.ToolTipGap = -1
        MCB_SSAA分桶粒度.ToolTipMaxWidth = 350
        MCB_SSAA分桶粒度.ToolTipPadding = New Padding(15)
        MCB_SSAA分桶粒度.WaterTextForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        ' 
        ' JustEmptyControl5
        ' 
        JustEmptyControl5.Dock = DockStyle.Left
        JustEmptyControl5.Location = New Point(300, 10)
        JustEmptyControl5.Name = "JustEmptyControl5"
        JustEmptyControl5.Size = New Size(10, 32)
        JustEmptyControl5.TabIndex = 10
        ' 
        ' MCB_超容器背景映射脏区策略极限
        ' 
        MCB_超容器背景映射脏区策略极限.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_超容器背景映射脏区策略极限.BorderRadius = 10
        MCB_超容器背景映射脏区策略极限.BorderSize = 0
        MCB_超容器背景映射脏区策略极限.Dock = DockStyle.Left
        MCB_超容器背景映射脏区策略极限.DropDownBackdropBlurPasses = 2
        MCB_超容器背景映射脏区策略极限.DropDownBackdropBlurRadius = 30
        MCB_超容器背景映射脏区策略极限.DropDownBackdropMode = LakeUI.PopupBackdropMode.Auto
        MCB_超容器背景映射脏区策略极限.DropDownHoverColor = Color.FromArgb(CByte(20), CByte(220), CByte(220), CByte(220))
        MCB_超容器背景映射脏区策略极限.DropDownMode = LakeUI.ModernComboBox.DropDownDisplayMode.Overlay
        MCB_超容器背景映射脏区策略极限.DropDownPadding = New Padding(10)
        MCB_超容器背景映射脏区策略极限.DropDownSelectedColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_超容器背景映射脏区策略极限.DropDownSelectedForeColor = Color.White
        MCB_超容器背景映射脏区策略极限.HoverBackColor1 = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        MCB_超容器背景映射脏区策略极限.Items.Add("4 区 + 40% 面积")
        MCB_超容器背景映射脏区策略极限.Items.Add("4 区 + 60% 面积")
        MCB_超容器背景映射脏区策略极限.Items.Add("4 区 + 80% 面积")
        MCB_超容器背景映射脏区策略极限.Items.Add("8 区 + 40% 面积")
        MCB_超容器背景映射脏区策略极限.Items.Add("8 区 + 60% 面积 默认")
        MCB_超容器背景映射脏区策略极限.Items.Add("8 区 + 80% 面积")
        MCB_超容器背景映射脏区策略极限.Items.Add("16 区 + 40% 面积")
        MCB_超容器背景映射脏区策略极限.Items.Add("16 区 + 60% 面积")
        MCB_超容器背景映射脏区策略极限.Items.Add("16 区 + 80% 面积")
        MCB_超容器背景映射脏区策略极限.Location = New Point(0, 10)
        MCB_超容器背景映射脏区策略极限.Margin = New Padding(2)
        MCB_超容器背景映射脏区策略极限.Name = "MCB_超容器背景映射脏区策略极限"
        MCB_超容器背景映射脏区策略极限.Padding = New Padding(10, 0, 10, 0)
        MCB_超容器背景映射脏区策略极限.PrefixForeColor = Color.Orange
        MCB_超容器背景映射脏区策略极限.PrefixGap = 10
        MCB_超容器背景映射脏区策略极限.PrefixText = "背景脏区策略"
        MCB_超容器背景映射脏区策略极限.SelectionColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_超容器背景映射脏区策略极限.Size = New Size(300, 32)
        MCB_超容器背景映射脏区策略极限.TabIndex = 0
        MCB_超容器背景映射脏区策略极限.ToolTipGap = -1
        MCB_超容器背景映射脏区策略极限.ToolTipMaxWidth = 350
        MCB_超容器背景映射脏区策略极限.ToolTipPadding = New Padding(15)
        MCB_超容器背景映射脏区策略极限.WaterTextForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        ' 
        ' Panel4
        ' 
        Panel4.BackColor = Color.Transparent
        Panel4.BackColor1 = Color.Transparent
        Panel4.BorderSize = 0
        Panel4.Controls.Add(MCB_DW字体相关预算)
        Panel4.Controls.Add(JustEmptyControl3)
        Panel4.Controls.Add(MCB_D2D每对象画刷缓存数量)
        Panel4.Dock = DockStyle.Top
        Panel4.Location = New Point(20, 297)
        Panel4.Name = "Panel4"
        Panel4.Padding = New Padding(0, 10, 0, 0)
        Panel4.Size = New Size(729, 42)
        Panel4.TabIndex = 36
        ' 
        ' MCB_DW字体相关预算
        ' 
        MCB_DW字体相关预算.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_DW字体相关预算.BorderRadius = 10
        MCB_DW字体相关预算.BorderSize = 0
        MCB_DW字体相关预算.Dock = DockStyle.Left
        MCB_DW字体相关预算.DropDownBackdropBlurPasses = 2
        MCB_DW字体相关预算.DropDownBackdropBlurRadius = 30
        MCB_DW字体相关预算.DropDownBackdropMode = LakeUI.PopupBackdropMode.Auto
        MCB_DW字体相关预算.DropDownHoverColor = Color.FromArgb(CByte(20), CByte(220), CByte(220), CByte(220))
        MCB_DW字体相关预算.DropDownMode = LakeUI.ModernComboBox.DropDownDisplayMode.Overlay
        MCB_DW字体相关预算.DropDownPadding = New Padding(10)
        MCB_DW字体相关预算.DropDownSelectedColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_DW字体相关预算.DropDownSelectedForeColor = Color.White
        MCB_DW字体相关预算.HoverBackColor1 = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        MCB_DW字体相关预算.Items.Add("禁用字体缓存")
        MCB_DW字体相关预算.Items.Add("32 TF + 32 解析")
        MCB_DW字体相关预算.Items.Add("64 TF + 64 解析")
        MCB_DW字体相关预算.Items.Add("128 TF + 128 解析 默认")
        MCB_DW字体相关预算.Items.Add("256 TF + 256 解析")
        MCB_DW字体相关预算.Items.Add("512 TF + 512 解析")
        MCB_DW字体相关预算.Items.Add("1024 TF + 1024 解析")
        MCB_DW字体相关预算.Location = New Point(310, 10)
        MCB_DW字体相关预算.Margin = New Padding(2)
        MCB_DW字体相关预算.Name = "MCB_DW字体相关预算"
        MCB_DW字体相关预算.Padding = New Padding(10, 0, 10, 0)
        MCB_DW字体相关预算.PrefixForeColor = Color.Orange
        MCB_DW字体相关预算.PrefixGap = 10
        MCB_DW字体相关预算.PrefixText = "字体缓存上限"
        MCB_DW字体相关预算.SelectionColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_DW字体相关预算.Size = New Size(300, 32)
        MCB_DW字体相关预算.TabIndex = 1
        MCB_DW字体相关预算.ToolTipGap = -1
        MCB_DW字体相关预算.ToolTipMaxWidth = 350
        MCB_DW字体相关预算.ToolTipPadding = New Padding(15)
        MCB_DW字体相关预算.WaterTextForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        ' 
        ' JustEmptyControl3
        ' 
        JustEmptyControl3.Dock = DockStyle.Left
        JustEmptyControl3.Location = New Point(300, 10)
        JustEmptyControl3.Name = "JustEmptyControl3"
        JustEmptyControl3.Size = New Size(10, 32)
        JustEmptyControl3.TabIndex = 9
        ' 
        ' MCB_D2D每对象画刷缓存数量
        ' 
        MCB_D2D每对象画刷缓存数量.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_D2D每对象画刷缓存数量.BorderRadius = 10
        MCB_D2D每对象画刷缓存数量.BorderSize = 0
        MCB_D2D每对象画刷缓存数量.Dock = DockStyle.Left
        MCB_D2D每对象画刷缓存数量.DropDownBackdropBlurPasses = 2
        MCB_D2D每对象画刷缓存数量.DropDownBackdropBlurRadius = 30
        MCB_D2D每对象画刷缓存数量.DropDownBackdropMode = LakeUI.PopupBackdropMode.Auto
        MCB_D2D每对象画刷缓存数量.DropDownHoverColor = Color.FromArgb(CByte(20), CByte(220), CByte(220), CByte(220))
        MCB_D2D每对象画刷缓存数量.DropDownMode = LakeUI.ModernComboBox.DropDownDisplayMode.Overlay
        MCB_D2D每对象画刷缓存数量.DropDownPadding = New Padding(10)
        MCB_D2D每对象画刷缓存数量.DropDownSelectedColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_D2D每对象画刷缓存数量.DropDownSelectedForeColor = Color.White
        MCB_D2D每对象画刷缓存数量.HoverBackColor1 = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        MCB_D2D每对象画刷缓存数量.Items.Add("禁用画刷缓存")
        MCB_D2D每对象画刷缓存数量.Items.Add("8")
        MCB_D2D每对象画刷缓存数量.Items.Add("16")
        MCB_D2D每对象画刷缓存数量.Items.Add("32")
        MCB_D2D每对象画刷缓存数量.Items.Add("64")
        MCB_D2D每对象画刷缓存数量.Items.Add("128")
        MCB_D2D每对象画刷缓存数量.Items.Add("256 默认")
        MCB_D2D每对象画刷缓存数量.Items.Add("512")
        MCB_D2D每对象画刷缓存数量.Items.Add("1024")
        MCB_D2D每对象画刷缓存数量.Location = New Point(0, 10)
        MCB_D2D每对象画刷缓存数量.Margin = New Padding(2)
        MCB_D2D每对象画刷缓存数量.Name = "MCB_D2D每对象画刷缓存数量"
        MCB_D2D每对象画刷缓存数量.Padding = New Padding(10, 0, 10, 0)
        MCB_D2D每对象画刷缓存数量.PrefixForeColor = Color.Orange
        MCB_D2D每对象画刷缓存数量.PrefixGap = 10
        MCB_D2D每对象画刷缓存数量.PrefixText = "纯色画刷上限"
        MCB_D2D每对象画刷缓存数量.SelectionColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_D2D每对象画刷缓存数量.Size = New Size(300, 32)
        MCB_D2D每对象画刷缓存数量.TabIndex = 0
        MCB_D2D每对象画刷缓存数量.ToolTipGap = -1
        MCB_D2D每对象画刷缓存数量.ToolTipMaxWidth = 350
        MCB_D2D每对象画刷缓存数量.ToolTipPadding = New Padding(15)
        MCB_D2D每对象画刷缓存数量.WaterTextForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.Transparent
        Panel1.BackColor1 = Color.Transparent
        Panel1.BorderSize = 0
        Panel1.Controls.Add(MCB_超容器背景映射源位图缓存)
        Panel1.Controls.Add(JustEmptyControl4)
        Panel1.Controls.Add(MCB_D2DImage缓存预算)
        Panel1.Dock = DockStyle.Top
        Panel1.Location = New Point(20, 255)
        Panel1.Name = "Panel1"
        Panel1.Padding = New Padding(0, 10, 0, 0)
        Panel1.Size = New Size(729, 42)
        Panel1.TabIndex = 30
        ' 
        ' MCB_超容器背景映射源位图缓存
        ' 
        MCB_超容器背景映射源位图缓存.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_超容器背景映射源位图缓存.BorderRadius = 10
        MCB_超容器背景映射源位图缓存.BorderSize = 0
        MCB_超容器背景映射源位图缓存.Dock = DockStyle.Left
        MCB_超容器背景映射源位图缓存.DropDownBackdropBlurPasses = 2
        MCB_超容器背景映射源位图缓存.DropDownBackdropBlurRadius = 30
        MCB_超容器背景映射源位图缓存.DropDownBackdropMode = LakeUI.PopupBackdropMode.Auto
        MCB_超容器背景映射源位图缓存.DropDownHoverColor = Color.FromArgb(CByte(20), CByte(220), CByte(220), CByte(220))
        MCB_超容器背景映射源位图缓存.DropDownMode = LakeUI.ModernComboBox.DropDownDisplayMode.Overlay
        MCB_超容器背景映射源位图缓存.DropDownPadding = New Padding(10)
        MCB_超容器背景映射源位图缓存.DropDownSelectedColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_超容器背景映射源位图缓存.DropDownSelectedForeColor = Color.White
        MCB_超容器背景映射源位图缓存.HoverBackColor1 = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        MCB_超容器背景映射源位图缓存.Items.Add("禁用 CPU 位图缓存")
        MCB_超容器背景映射源位图缓存.Items.Add("32 MiB")
        MCB_超容器背景映射源位图缓存.Items.Add("64 MiB")
        MCB_超容器背景映射源位图缓存.Items.Add("96 MiB 默认")
        MCB_超容器背景映射源位图缓存.Items.Add("128 MiB")
        MCB_超容器背景映射源位图缓存.Items.Add("256 MiB")
        MCB_超容器背景映射源位图缓存.Items.Add("512 MiB")
        MCB_超容器背景映射源位图缓存.Items.Add("1 GiB")
        MCB_超容器背景映射源位图缓存.Items.Add("2 GiB")
        MCB_超容器背景映射源位图缓存.Location = New Point(310, 10)
        MCB_超容器背景映射源位图缓存.Margin = New Padding(2)
        MCB_超容器背景映射源位图缓存.Name = "MCB_超容器背景映射源位图缓存"
        MCB_超容器背景映射源位图缓存.Padding = New Padding(10, 0, 10, 0)
        MCB_超容器背景映射源位图缓存.PrefixForeColor = Color.Orange
        MCB_超容器背景映射源位图缓存.PrefixGap = 10
        MCB_超容器背景映射源位图缓存.PrefixText = "CPU 位图预算"
        MCB_超容器背景映射源位图缓存.SelectionColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_超容器背景映射源位图缓存.Size = New Size(300, 32)
        MCB_超容器背景映射源位图缓存.TabIndex = 11
        MCB_超容器背景映射源位图缓存.ToolTipGap = -1
        MCB_超容器背景映射源位图缓存.ToolTipMaxWidth = 350
        MCB_超容器背景映射源位图缓存.ToolTipPadding = New Padding(15)
        MCB_超容器背景映射源位图缓存.WaterTextForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        ' 
        ' JustEmptyControl4
        ' 
        JustEmptyControl4.Dock = DockStyle.Left
        JustEmptyControl4.Location = New Point(300, 10)
        JustEmptyControl4.Name = "JustEmptyControl4"
        JustEmptyControl4.Size = New Size(10, 32)
        JustEmptyControl4.TabIndex = 10
        ' 
        ' MCB_D2DImage缓存预算
        ' 
        MCB_D2DImage缓存预算.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_D2DImage缓存预算.BorderRadius = 10
        MCB_D2DImage缓存预算.BorderSize = 0
        MCB_D2DImage缓存预算.Dock = DockStyle.Left
        MCB_D2DImage缓存预算.DropDownBackdropBlurPasses = 2
        MCB_D2DImage缓存预算.DropDownBackdropBlurRadius = 30
        MCB_D2DImage缓存预算.DropDownBackdropMode = LakeUI.PopupBackdropMode.Auto
        MCB_D2DImage缓存预算.DropDownHoverColor = Color.FromArgb(CByte(20), CByte(220), CByte(220), CByte(220))
        MCB_D2DImage缓存预算.DropDownMode = LakeUI.ModernComboBox.DropDownDisplayMode.Overlay
        MCB_D2DImage缓存预算.DropDownPadding = New Padding(10)
        MCB_D2DImage缓存预算.DropDownSelectedColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_D2DImage缓存预算.DropDownSelectedForeColor = Color.White
        MCB_D2DImage缓存预算.HoverBackColor1 = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        MCB_D2DImage缓存预算.Items.Add("禁用 GPU 缓存")
        MCB_D2DImage缓存预算.Items.Add("64 MiB")
        MCB_D2DImage缓存预算.Items.Add("128 MiB 默认")
        MCB_D2DImage缓存预算.Items.Add("256 MiB")
        MCB_D2DImage缓存预算.Items.Add("512 MiB")
        MCB_D2DImage缓存预算.Items.Add("1 GiB")
        MCB_D2DImage缓存预算.Items.Add("2 GiB")
        MCB_D2DImage缓存预算.Items.Add("4 GiB")
        MCB_D2DImage缓存预算.Items.Add("8 GiB")
        MCB_D2DImage缓存预算.Location = New Point(0, 10)
        MCB_D2DImage缓存预算.Margin = New Padding(2)
        MCB_D2DImage缓存预算.Name = "MCB_D2DImage缓存预算"
        MCB_D2DImage缓存预算.Padding = New Padding(10, 0, 10, 0)
        MCB_D2DImage缓存预算.PrefixForeColor = Color.Orange
        MCB_D2DImage缓存预算.PrefixGap = 10
        MCB_D2DImage缓存预算.PrefixText = "GPU 显存总预算"
        MCB_D2DImage缓存预算.SelectionColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_D2DImage缓存预算.Size = New Size(300, 32)
        MCB_D2DImage缓存预算.TabIndex = 0
        MCB_D2DImage缓存预算.ToolTipGap = -1
        MCB_D2DImage缓存预算.ToolTipMaxWidth = 350
        MCB_D2DImage缓存预算.ToolTipPadding = New Padding(15)
        MCB_D2DImage缓存预算.WaterTextForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        ' 
        ' HtmlColorLabel7
        ' 
        HtmlColorLabel7.AutoSize = True
        HtmlColorLabel7.AutoSizeMode = AutoSizeMode.GrowAndShrink
        HtmlColorLabel7.Dock = DockStyle.Top
        HtmlColorLabel7.ForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        HtmlColorLabel7.Location = New Point(20, 212)
        HtmlColorLabel7.Margin = New Padding(2)
        HtmlColorLabel7.Name = "HtmlColorLabel7"
        HtmlColorLabel7.Padding = New Padding(0, 20, 0, 0)
        HtmlColorLabel7.Size = New Size(729, 43)
        HtmlColorLabel7.TabIndex = 29
        HtmlColorLabel7.Text = "<span style=""font-size:13; color:Silver"">渲染缓存预算</span>"
        ' 
        ' Panel8
        ' 
        Panel8.BackColor = Color.Transparent
        Panel8.BackColor1 = Color.Transparent
        Panel8.BorderSize = 0
        Panel8.Controls.Add(MCB_SSAA)
        Panel8.Controls.Add(JustEmptyControl2)
        Panel8.Controls.Add(MCB_文字渲染模式)
        Panel8.Controls.Add(JustEmptyControl1)
        Panel8.Controls.Add(MCB_GPU抗锯齿)
        Panel8.Dock = DockStyle.Top
        Panel8.Location = New Point(20, 170)
        Panel8.Name = "Panel8"
        Panel8.Padding = New Padding(0, 10, 0, 0)
        Panel8.Size = New Size(729, 42)
        Panel8.TabIndex = 26
        ' 
        ' MCB_SSAA
        ' 
        MCB_SSAA.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_SSAA.BorderRadius = 10
        MCB_SSAA.BorderSize = 0
        MCB_SSAA.Dock = DockStyle.Left
        MCB_SSAA.DropDownBackdropBlurPasses = 2
        MCB_SSAA.DropDownBackdropBlurRadius = 30
        MCB_SSAA.DropDownBackdropMode = LakeUI.PopupBackdropMode.Auto
        MCB_SSAA.DropDownHoverColor = Color.FromArgb(CByte(20), CByte(220), CByte(220), CByte(220))
        MCB_SSAA.DropDownMode = LakeUI.ModernComboBox.DropDownDisplayMode.Overlay
        MCB_SSAA.DropDownPadding = New Padding(10)
        MCB_SSAA.DropDownSelectedColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_SSAA.DropDownSelectedForeColor = Color.White
        MCB_SSAA.HoverBackColor1 = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        MCB_SSAA.Items.Add("OFF / 独立")
        MCB_SSAA.Items.Add("x2")
        MCB_SSAA.Items.Add("x3")
        MCB_SSAA.Items.Add("x4")
        ToolTipEntry3.ItemText = "矢量几何 (试验选项)"
        ToolTipEntry3.ToolTipText = "矢量几何 Outline 是仿制 MacType 的超高质量绘制模式，彻底避开 Windows 的 GASP表 和 TrueType hinting 字节码，让不想安装三方软件的用户也能体验到 Web 甚至 macOS 的文字效果，其效果由开发者定制，如有不适请及时切换到其他模式"
        MCB_SSAA.ItemToolTips.AddRange(New LakeUI.ModernComboBox.ToolTipEntry() {ToolTipEntry3})
        MCB_SSAA.Location = New Point(420, 10)
        MCB_SSAA.Margin = New Padding(2)
        MCB_SSAA.Name = "MCB_SSAA"
        MCB_SSAA.Padding = New Padding(10, 0, 10, 0)
        MCB_SSAA.PrefixForeColor = Color.Tomato
        MCB_SSAA.PrefixGap = 10
        MCB_SSAA.PrefixText = "SSAA"
        MCB_SSAA.SelectionColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_SSAA.Size = New Size(190, 32)
        MCB_SSAA.TabIndex = 9
        MCB_SSAA.ToolTipGap = -1
        MCB_SSAA.ToolTipMaxWidth = 350
        MCB_SSAA.ToolTipPadding = New Padding(15)
        MCB_SSAA.WaterTextForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        ' 
        ' JustEmptyControl2
        ' 
        JustEmptyControl2.Dock = DockStyle.Left
        JustEmptyControl2.Location = New Point(410, 10)
        JustEmptyControl2.Name = "JustEmptyControl2"
        JustEmptyControl2.Size = New Size(10, 32)
        JustEmptyControl2.TabIndex = 8
        ' 
        ' MCB_文字渲染模式
        ' 
        MCB_文字渲染模式.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_文字渲染模式.BorderRadius = 10
        MCB_文字渲染模式.BorderSize = 0
        MCB_文字渲染模式.Dock = DockStyle.Left
        MCB_文字渲染模式.DropDownBackdropBlurPasses = 2
        MCB_文字渲染模式.DropDownBackdropBlurRadius = 30
        MCB_文字渲染模式.DropDownBackdropMode = LakeUI.PopupBackdropMode.Auto
        MCB_文字渲染模式.DropDownHoverColor = Color.FromArgb(CByte(20), CByte(220), CByte(220), CByte(220))
        MCB_文字渲染模式.DropDownMode = LakeUI.ModernComboBox.DropDownDisplayMode.Overlay
        MCB_文字渲染模式.DropDownPadding = New Padding(10)
        MCB_文字渲染模式.DropDownSelectedColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_文字渲染模式.DropDownSelectedForeColor = Color.White
        MCB_文字渲染模式.HoverBackColor1 = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        MCB_文字渲染模式.Items.Add("ClearType")
        MCB_文字渲染模式.Items.Add("灰度抗锯齿")
        MCB_文字渲染模式.Items.Add("禁用抗锯齿")
        MCB_文字渲染模式.Items.Add("矢量几何")
        ToolTipEntry4.ItemText = "矢量几何"
        ToolTipEntry4.ToolTipText = "矢量几何 Outline 是仿制 MacType 的超高质量绘制模式，彻底避开 Windows 的 GASP表 和 TrueType hinting 字节码，让不想安装三方软件的用户也能体验到 Web 甚至 macOS 的文字效果，其效果由开发者定制，如有不适请及时切换到其他模式"
        MCB_文字渲染模式.ItemToolTips.AddRange(New LakeUI.ModernComboBox.ToolTipEntry() {ToolTipEntry4})
        MCB_文字渲染模式.Location = New Point(210, 10)
        MCB_文字渲染模式.Margin = New Padding(2)
        MCB_文字渲染模式.Name = "MCB_文字渲染模式"
        MCB_文字渲染模式.Padding = New Padding(10, 0, 10, 0)
        MCB_文字渲染模式.PrefixForeColor = Color.YellowGreen
        MCB_文字渲染模式.PrefixGap = 10
        MCB_文字渲染模式.PrefixText = "文字渲染"
        MCB_文字渲染模式.SelectionColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_文字渲染模式.Size = New Size(200, 32)
        MCB_文字渲染模式.TabIndex = 7
        MCB_文字渲染模式.ToolTipGap = -1
        MCB_文字渲染模式.ToolTipMaxWidth = 350
        MCB_文字渲染模式.ToolTipPadding = New Padding(15)
        MCB_文字渲染模式.WaterTextForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        ' 
        ' JustEmptyControl1
        ' 
        JustEmptyControl1.Dock = DockStyle.Left
        JustEmptyControl1.Location = New Point(200, 10)
        JustEmptyControl1.Name = "JustEmptyControl1"
        JustEmptyControl1.Size = New Size(10, 32)
        JustEmptyControl1.TabIndex = 6
        ' 
        ' MCB_GPU抗锯齿
        ' 
        MCB_GPU抗锯齿.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_GPU抗锯齿.BorderRadius = 10
        MCB_GPU抗锯齿.BorderSize = 0
        MCB_GPU抗锯齿.Dock = DockStyle.Left
        MCB_GPU抗锯齿.DropDownBackdropBlurPasses = 2
        MCB_GPU抗锯齿.DropDownBackdropBlurRadius = 30
        MCB_GPU抗锯齿.DropDownBackdropMode = LakeUI.PopupBackdropMode.Auto
        MCB_GPU抗锯齿.DropDownHoverColor = Color.FromArgb(CByte(20), CByte(220), CByte(220), CByte(220))
        MCB_GPU抗锯齿.DropDownMode = LakeUI.ModernComboBox.DropDownDisplayMode.Overlay
        MCB_GPU抗锯齿.DropDownPadding = New Padding(10)
        MCB_GPU抗锯齿.DropDownSelectedColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_GPU抗锯齿.DropDownSelectedForeColor = Color.White
        MCB_GPU抗锯齿.HoverBackColor1 = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        MCB_GPU抗锯齿.Items.Add("启用")
        MCB_GPU抗锯齿.Items.Add("禁用")
        MCB_GPU抗锯齿.Location = New Point(0, 10)
        MCB_GPU抗锯齿.Margin = New Padding(2)
        MCB_GPU抗锯齿.Name = "MCB_GPU抗锯齿"
        MCB_GPU抗锯齿.Padding = New Padding(10, 0, 10, 0)
        MCB_GPU抗锯齿.PrefixForeColor = Color.Orange
        MCB_GPU抗锯齿.PrefixGap = 10
        MCB_GPU抗锯齿.PrefixText = "抗锯齿"
        MCB_GPU抗锯齿.SelectionColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_GPU抗锯齿.Size = New Size(200, 32)
        MCB_GPU抗锯齿.TabIndex = 0
        MCB_GPU抗锯齿.ToolTipGap = -1
        MCB_GPU抗锯齿.ToolTipMaxWidth = 350
        MCB_GPU抗锯齿.ToolTipPadding = New Padding(15)
        MCB_GPU抗锯齿.WaterTextForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        ' 
        ' HtmlColorLabel11
        ' 
        HtmlColorLabel11.AutoSize = True
        HtmlColorLabel11.AutoSizeMode = AutoSizeMode.GrowAndShrink
        HtmlColorLabel11.Dock = DockStyle.Top
        HtmlColorLabel11.ForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        HtmlColorLabel11.Location = New Point(20, 127)
        HtmlColorLabel11.Margin = New Padding(2)
        HtmlColorLabel11.Name = "HtmlColorLabel11"
        HtmlColorLabel11.Padding = New Padding(0, 20, 0, 0)
        HtmlColorLabel11.Size = New Size(729, 43)
        HtmlColorLabel11.TabIndex = 25
        HtmlColorLabel11.Text = "<span style=""font-size:13; color:Silver"">图形质量</span>   直接影响全局效果"
        ' 
        ' ModernPanel4
        ' 
        ModernPanel4.BackColor = Color.Transparent
        ModernPanel4.BackColor1 = Color.Transparent
        ModernPanel4.BorderSize = 0
        ModernPanel4.Controls.Add(HtmlColorLabel5)
        ModernPanel4.Controls.Add(MCB_DX12Atlas并行命令录制)
        ModernPanel4.Dock = DockStyle.Top
        ModernPanel4.Location = New Point(20, 85)
        ModernPanel4.Name = "ModernPanel4"
        ModernPanel4.Padding = New Padding(0, 10, 0, 0)
        ModernPanel4.Size = New Size(729, 42)
        ModernPanel4.TabIndex = 43
        ' 
        ' HtmlColorLabel5
        ' 
        HtmlColorLabel5.AutoSizeMode = AutoSizeMode.GrowAndShrink
        HtmlColorLabel5.Dock = DockStyle.Fill
        HtmlColorLabel5.ForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        HtmlColorLabel5.Location = New Point(200, 10)
        HtmlColorLabel5.Margin = New Padding(2)
        HtmlColorLabel5.Name = "HtmlColorLabel5"
        HtmlColorLabel5.Padding = New Padding(10, 0, 0, 0)
        HtmlColorLabel5.Size = New Size(529, 32)
        HtmlColorLabel5.TabIndex = 19
        HtmlColorLabel5.Text = "实验性 DX12 同格式 Atlas 并行命令录制，不一定会有性能改善"
        HtmlColorLabel5.TextAlign = LakeUI.HtmlColorLabel.TextAlignEnum.MiddleLeft
        ' 
        ' MCB_DX12Atlas并行命令录制
        ' 
        MCB_DX12Atlas并行命令录制.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_DX12Atlas并行命令录制.BorderRadius = 10
        MCB_DX12Atlas并行命令录制.BorderSize = 0
        MCB_DX12Atlas并行命令录制.Dock = DockStyle.Left
        MCB_DX12Atlas并行命令录制.DropDownBackdropBlurPasses = 2
        MCB_DX12Atlas并行命令录制.DropDownBackdropBlurRadius = 30
        MCB_DX12Atlas并行命令录制.DropDownBackdropMode = LakeUI.PopupBackdropMode.Auto
        MCB_DX12Atlas并行命令录制.DropDownHoverColor = Color.FromArgb(CByte(20), CByte(220), CByte(220), CByte(220))
        MCB_DX12Atlas并行命令录制.DropDownMode = LakeUI.ModernComboBox.DropDownDisplayMode.Overlay
        MCB_DX12Atlas并行命令录制.DropDownPadding = New Padding(10)
        MCB_DX12Atlas并行命令录制.DropDownSelectedColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_DX12Atlas并行命令录制.DropDownSelectedForeColor = Color.White
        MCB_DX12Atlas并行命令录制.HoverBackColor1 = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        MCB_DX12Atlas并行命令录制.Items.Add("默认策略")
        MCB_DX12Atlas并行命令录制.Items.Add("并行策略")
        MCB_DX12Atlas并行命令录制.Location = New Point(0, 10)
        MCB_DX12Atlas并行命令录制.Margin = New Padding(2)
        MCB_DX12Atlas并行命令录制.Name = "MCB_DX12Atlas并行命令录制"
        MCB_DX12Atlas并行命令录制.Padding = New Padding(10, 0, 10, 0)
        MCB_DX12Atlas并行命令录制.PrefixForeColor = Color.Orange
        MCB_DX12Atlas并行命令录制.PrefixGap = 10
        MCB_DX12Atlas并行命令录制.PrefixText = "DX12 Atlas"
        MCB_DX12Atlas并行命令录制.SelectionColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_DX12Atlas并行命令录制.Size = New Size(200, 32)
        MCB_DX12Atlas并行命令录制.TabIndex = 0
        MCB_DX12Atlas并行命令录制.ToolTipGap = -1
        MCB_DX12Atlas并行命令录制.ToolTipMaxWidth = 350
        MCB_DX12Atlas并行命令录制.ToolTipPadding = New Padding(15)
        MCB_DX12Atlas并行命令录制.WaterTextForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        ' 
        ' ModernPanel2
        ' 
        ModernPanel2.BackColor = Color.Transparent
        ModernPanel2.BackColor1 = Color.Transparent
        ModernPanel2.BorderSize = 0
        ModernPanel2.Controls.Add(HtmlColorLabel1)
        ModernPanel2.Controls.Add(MCB_DX版本)
        ModernPanel2.Dock = DockStyle.Top
        ModernPanel2.Location = New Point(20, 43)
        ModernPanel2.Name = "ModernPanel2"
        ModernPanel2.Padding = New Padding(0, 10, 0, 0)
        ModernPanel2.Size = New Size(729, 42)
        ModernPanel2.TabIndex = 41
        ' 
        ' HtmlColorLabel1
        ' 
        HtmlColorLabel1.AutoSizeMode = AutoSizeMode.GrowAndShrink
        HtmlColorLabel1.Dock = DockStyle.Fill
        HtmlColorLabel1.ForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        HtmlColorLabel1.Location = New Point(200, 10)
        HtmlColorLabel1.Margin = New Padding(2)
        HtmlColorLabel1.Name = "HtmlColorLabel1"
        HtmlColorLabel1.Padding = New Padding(10, 0, 0, 0)
        HtmlColorLabel1.Size = New Size(529, 32)
        HtmlColorLabel1.TabIndex = 17
        HtmlColorLabel1.Text = "切换后立即重载，DX12 较难优化，可能存在性能问题或质量瑕疵"
        HtmlColorLabel1.TextAlign = LakeUI.HtmlColorLabel.TextAlignEnum.MiddleLeft
        ' 
        ' MCB_DX版本
        ' 
        MCB_DX版本.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_DX版本.BorderRadius = 10
        MCB_DX版本.BorderSize = 0
        MCB_DX版本.Dock = DockStyle.Left
        MCB_DX版本.DropDownBackdropBlurPasses = 2
        MCB_DX版本.DropDownBackdropBlurRadius = 30
        MCB_DX版本.DropDownBackdropMode = LakeUI.PopupBackdropMode.Auto
        MCB_DX版本.DropDownHoverColor = Color.FromArgb(CByte(20), CByte(220), CByte(220), CByte(220))
        MCB_DX版本.DropDownMode = LakeUI.ModernComboBox.DropDownDisplayMode.Overlay
        MCB_DX版本.DropDownPadding = New Padding(10)
        MCB_DX版本.DropDownSelectedColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_DX版本.DropDownSelectedForeColor = Color.White
        MCB_DX版本.HoverBackColor1 = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        MCB_DX版本.Items.Add("DirectX 11")
        MCB_DX版本.Items.Add("DirectX 12")
        MCB_DX版本.Location = New Point(0, 10)
        MCB_DX版本.Margin = New Padding(2)
        MCB_DX版本.Name = "MCB_DX版本"
        MCB_DX版本.Padding = New Padding(10, 0, 10, 0)
        MCB_DX版本.PrefixForeColor = Color.Orange
        MCB_DX版本.PrefixGap = 10
        MCB_DX版本.PrefixText = "渲染引擎"
        MCB_DX版本.SelectionColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_DX版本.Size = New Size(200, 32)
        MCB_DX版本.TabIndex = 0
        MCB_DX版本.ToolTipGap = -1
        MCB_DX版本.ToolTipMaxWidth = 350
        MCB_DX版本.ToolTipPadding = New Padding(15)
        MCB_DX版本.WaterTextForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        ' 
        ' HtmlColorLabel15
        ' 
        HtmlColorLabel15.AutoSize = True
        HtmlColorLabel15.AutoSizeMode = AutoSizeMode.GrowAndShrink
        HtmlColorLabel15.Dock = DockStyle.Top
        HtmlColorLabel15.ForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        HtmlColorLabel15.Location = New Point(20, 20)
        HtmlColorLabel15.Margin = New Padding(2)
        HtmlColorLabel15.Name = "HtmlColorLabel15"
        HtmlColorLabel15.Size = New Size(729, 23)
        HtmlColorLabel15.TabIndex = 40
        HtmlColorLabel15.Text = "<span style=""font-size:13; color:Silver"">LakeUI DirectX 渲染引擎 API</span>"
        ' 
        ' JustEmptyControl6
        ' 
        JustEmptyControl6.Dock = DockStyle.Left
        JustEmptyControl6.Location = New Point(200, 10)
        JustEmptyControl6.Name = "JustEmptyControl6"
        JustEmptyControl6.Size = New Size(10, 32)
        JustEmptyControl6.TabIndex = 19
        ' 
        ' MCB_全局平滑滚动
        ' 
        MCB_全局平滑滚动.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_全局平滑滚动.BorderRadius = 10
        MCB_全局平滑滚动.BorderSize = 0
        MCB_全局平滑滚动.Dock = DockStyle.Left
        MCB_全局平滑滚动.DropDownBackdropBlurPasses = 2
        MCB_全局平滑滚动.DropDownBackdropBlurRadius = 30
        MCB_全局平滑滚动.DropDownBackdropMode = LakeUI.PopupBackdropMode.Auto
        MCB_全局平滑滚动.DropDownHoverColor = Color.FromArgb(CByte(20), CByte(220), CByte(220), CByte(220))
        MCB_全局平滑滚动.DropDownMode = LakeUI.ModernComboBox.DropDownDisplayMode.Overlay
        MCB_全局平滑滚动.DropDownPadding = New Padding(10)
        MCB_全局平滑滚动.DropDownSelectedColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_全局平滑滚动.DropDownSelectedForeColor = Color.White
        MCB_全局平滑滚动.HoverBackColor1 = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        MCB_全局平滑滚动.Items.Add("启用")
        MCB_全局平滑滚动.Items.Add("禁用")
        MCB_全局平滑滚动.Location = New Point(210, 10)
        MCB_全局平滑滚动.Margin = New Padding(2)
        MCB_全局平滑滚动.Name = "MCB_全局平滑滚动"
        MCB_全局平滑滚动.Padding = New Padding(10, 0, 10, 0)
        MCB_全局平滑滚动.PrefixForeColor = Color.Orange
        MCB_全局平滑滚动.PrefixGap = 10
        MCB_全局平滑滚动.PrefixText = "全局平滑滚动"
        MCB_全局平滑滚动.SelectionColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_全局平滑滚动.Size = New Size(200, 32)
        MCB_全局平滑滚动.TabIndex = 20
        MCB_全局平滑滚动.ToolTipGap = -1
        MCB_全局平滑滚动.ToolTipMaxWidth = 350
        MCB_全局平滑滚动.ToolTipPadding = New Padding(15)
        MCB_全局平滑滚动.WaterTextForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
        ' 
        ' Form_v6_设置_LakeUI性能选项
        ' 
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.FromArgb(CByte(24), CByte(24), CByte(24))
        ClientSize = New Size(769, 683)
        Controls.Add(ModernPanel1)
        Font = New Font("Microsoft YaHei UI", 10F)
        ForeColor = Color.Silver
        Name = "Form_v6_设置_LakeUI性能选项"
        Text = "Form_v6_设置_LakeUI性能选项"
        ModernPanel1.ResumeLayout(False)
        ModernPanel1.PerformLayout()
        ModernPanel3.ResumeLayout(False)
        Panel6.ResumeLayout(False)
        Panel11.ResumeLayout(False)
        Panel4.ResumeLayout(False)
        Panel1.ResumeLayout(False)
        Panel8.ResumeLayout(False)
        ModernPanel4.ResumeLayout(False)
        ModernPanel2.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents ModernPanel1 As LakeUI.ModernPanel
    Friend WithEvents HtmlColorLabel3 As LakeUI.HtmlColorLabel
    Friend WithEvents Panel6 As LakeUI.ModernPanel
    Friend WithEvents MCB_全局动画帧率 As LakeUI.ModernComboBox
    Friend WithEvents HtmlColorLabel11 As LakeUI.HtmlColorLabel
    Friend WithEvents Panel8 As LakeUI.ModernPanel
    Friend WithEvents MCB_GPU抗锯齿 As LakeUI.ModernComboBox
    Friend WithEvents HtmlColorLabel7 As LakeUI.HtmlColorLabel
    Friend WithEvents Panel1 As LakeUI.ModernPanel
    Friend WithEvents MCB_D2DImage缓存预算 As LakeUI.ModernComboBox
    Friend WithEvents Panel11 As LakeUI.ModernPanel
    Friend WithEvents MCB_超容器背景映射脏区策略极限 As LakeUI.ModernComboBox
    Friend WithEvents Panel4 As LakeUI.ModernPanel
    Friend WithEvents MCB_D2D每对象画刷缓存数量 As LakeUI.ModernComboBox
    Friend WithEvents ModernPanel2 As LakeUI.ModernPanel
    Friend WithEvents HtmlColorLabel1 As LakeUI.HtmlColorLabel
    Friend WithEvents MCB_DX版本 As LakeUI.ModernComboBox
    Friend WithEvents HtmlColorLabel15 As LakeUI.HtmlColorLabel
    Friend WithEvents MCB_SSAA As LakeUI.ModernComboBox
    Friend WithEvents JustEmptyControl2 As LakeUI.JustEmptyControl
    Friend WithEvents MCB_文字渲染模式 As LakeUI.ModernComboBox
    Friend WithEvents JustEmptyControl1 As LakeUI.JustEmptyControl
    Friend WithEvents MCB_SSAA分桶粒度 As LakeUI.ModernComboBox
    Friend WithEvents JustEmptyControl5 As LakeUI.JustEmptyControl
    Friend WithEvents MCB_DW字体相关预算 As LakeUI.ModernComboBox
    Friend WithEvents JustEmptyControl3 As LakeUI.JustEmptyControl
    Friend WithEvents MCB_超容器背景映射源位图缓存 As LakeUI.ModernComboBox
    Friend WithEvents JustEmptyControl4 As LakeUI.JustEmptyControl
    Friend WithEvents ModernPanel3 As LakeUI.ModernPanel
    Friend WithEvents MCB_渲染任务后台并发 As LakeUI.ModernComboBox
    Friend WithEvents ModernPanel4 As LakeUI.ModernPanel
    Friend WithEvents MCB_DX12Atlas并行命令录制 As LakeUI.ModernComboBox
    Friend WithEvents HtmlColorLabel4 As LakeUI.HtmlColorLabel
    Friend WithEvents HtmlColorLabel2 As LakeUI.HtmlColorLabel
    Friend WithEvents HtmlColorLabel5 As LakeUI.HtmlColorLabel
    Friend WithEvents MCB_全局平滑滚动 As LakeUI.ModernComboBox
    Friend WithEvents JustEmptyControl6 As LakeUI.JustEmptyControl
End Class