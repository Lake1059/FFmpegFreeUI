<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form_v6_设置_编码队列自恢复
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
        HtmlColorLabel4 = New LakeUI.HtmlColorLabel()
        HtmlColorLabel3 = New LakeUI.HtmlColorLabel()
        HtmlColorLabel2 = New LakeUI.HtmlColorLabel()
        Panel1 = New LakeUI.ModernPanel()
        MCB_编码队列自恢复机制 = New LakeUI.ModernComboBox()
        HtmlColorLabel1 = New LakeUI.HtmlColorLabel()
        ModernPanel1.SuspendLayout()
        Panel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' ModernPanel1
        ' 
        ModernPanel1.BackColor = Color.Transparent
        ModernPanel1.BackColor1 = Color.Transparent
        ModernPanel1.BorderSize = 0
        ModernPanel1.Controls.Add(HtmlColorLabel4)
        ModernPanel1.Controls.Add(HtmlColorLabel3)
        ModernPanel1.Controls.Add(HtmlColorLabel2)
        ModernPanel1.Controls.Add(Panel1)
        ModernPanel1.Controls.Add(HtmlColorLabel1)
        ModernPanel1.Dock = DockStyle.Fill
        ModernPanel1.Location = New Point(0, 0)
        ModernPanel1.Name = "ModernPanel1"
        ModernPanel1.Padding = New Padding(20)
        ModernPanel1.Size = New Size(724, 536)
        ModernPanel1.TabIndex = 0
        ' 
        ' HtmlColorLabel4
        ' 
        HtmlColorLabel4.AutoSize = True
        HtmlColorLabel4.AutoSizeMode = AutoSizeMode.GrowAndShrink
        HtmlColorLabel4.Dock = DockStyle.Top
        HtmlColorLabel4.Font = New Font("Microsoft YaHei UI", 12F)
        HtmlColorLabel4.ForeColor = Color.Tomato
        HtmlColorLabel4.LineSpacing = 5
        HtmlColorLabel4.Location = New Point(20, 219)
        HtmlColorLabel4.Margin = New Padding(2)
        HtmlColorLabel4.Name = "HtmlColorLabel4"
        HtmlColorLabel4.Padding = New Padding(0, 10, 0, 0)
        HtmlColorLabel4.Size = New Size(684, 57)
        HtmlColorLabel4.TabIndex = 17
        HtmlColorLabel4.Text = "强烈不推荐关闭！<br>想想你配置了一大堆任务突然就熄灯了的感觉"
        ' 
        ' HtmlColorLabel3
        ' 
        HtmlColorLabel3.AutoSize = True
        HtmlColorLabel3.AutoSizeMode = AutoSizeMode.GrowAndShrink
        HtmlColorLabel3.Dock = DockStyle.Top
        HtmlColorLabel3.ForeColor = Color.CornflowerBlue
        HtmlColorLabel3.LineSpacing = 3
        HtmlColorLabel3.Location = New Point(20, 172)
        HtmlColorLabel3.Margin = New Padding(2)
        HtmlColorLabel3.Name = "HtmlColorLabel3"
        HtmlColorLabel3.Padding = New Padding(0, 10, 0, 0)
        HtmlColorLabel3.Size = New Size(684, 47)
        HtmlColorLabel3.TabIndex = 16
        HtmlColorLabel3.Text = "重启后仍存活的旧进程退出时，队列会重新检查可自动开始的任务<br>旧任务显示为已停止，无法判断是否成功，请检查输出文件"
        ' 
        ' HtmlColorLabel2
        ' 
        HtmlColorLabel2.AutoSize = True
        HtmlColorLabel2.AutoSizeMode = AutoSizeMode.GrowAndShrink
        HtmlColorLabel2.Dock = DockStyle.Top
        HtmlColorLabel2.ForeColor = Color.YellowGreen
        HtmlColorLabel2.LineSpacing = 3
        HtmlColorLabel2.Location = New Point(20, 85)
        HtmlColorLabel2.Margin = New Padding(2)
        HtmlColorLabel2.Name = "HtmlColorLabel2"
        HtmlColorLabel2.Padding = New Padding(0, 10, 0, 0)
        HtmlColorLabel2.Size = New Size(684, 87)
        HtmlColorLabel2.TabIndex = 15
        HtmlColorLabel2.Text = "此功能唯一的代价是需要向硬盘频繁写入数据<br>因此请将 3FUI 放在固态硬盘中，以便能随时保存最新变化<br>对于每几万个任务 + 基本上相同的预设，缓存占用 ≈ 1 MB<br>对于同时执行 1 个任务，每秒的写入量 ＜ 1 kbps"
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.Transparent
        Panel1.BackColor1 = Color.Transparent
        Panel1.BorderSize = 0
        Panel1.Controls.Add(MCB_编码队列自恢复机制)
        Panel1.Dock = DockStyle.Top
        Panel1.Location = New Point(20, 43)
        Panel1.Name = "Panel1"
        Panel1.Padding = New Padding(0, 10, 0, 0)
        Panel1.Size = New Size(684, 42)
        Panel1.TabIndex = 14
        ' 
        ' MCB_编码队列自恢复机制
        ' 
        MCB_编码队列自恢复机制.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_编码队列自恢复机制.BorderRadius = 10
        MCB_编码队列自恢复机制.BorderSize = 0
        MCB_编码队列自恢复机制.Dock = DockStyle.Left
        MCB_编码队列自恢复机制.DropDownBackdropBlurPasses = 2
        MCB_编码队列自恢复机制.DropDownBackdropBlurRadius = 30
        MCB_编码队列自恢复机制.DropDownBackdropMode = LakeUI.PopupBackdropMode.Auto
        MCB_编码队列自恢复机制.DropDownHoverColor = Color.FromArgb(CByte(20), CByte(220), CByte(220), CByte(220))
        MCB_编码队列自恢复机制.DropDownMode = LakeUI.ModernComboBox.DropDownDisplayMode.Overlay
        MCB_编码队列自恢复机制.DropDownPadding = New Padding(10)
        MCB_编码队列自恢复机制.DropDownSelectedColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_编码队列自恢复机制.DropDownSelectedForeColor = Color.White
        MCB_编码队列自恢复机制.HoverBackColor1 = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        MCB_编码队列自恢复机制.Items.Add("启用 (强烈推荐)")
        MCB_编码队列自恢复机制.Items.Add("禁用 (强烈警告)")
        MCB_编码队列自恢复机制.Location = New Point(0, 10)
        MCB_编码队列自恢复机制.Margin = New Padding(2)
        MCB_编码队列自恢复机制.MaxDropDownItems = 15
        MCB_编码队列自恢复机制.Name = "MCB_编码队列自恢复机制"
        MCB_编码队列自恢复机制.Padding = New Padding(10, 0, 10, 0)
        MCB_编码队列自恢复机制.SelectionColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MCB_编码队列自恢复机制.Size = New Size(200, 32)
        MCB_编码队列自恢复机制.TabIndex = 0
        MCB_编码队列自恢复机制.ToolTipGap = -1
        MCB_编码队列自恢复机制.ToolTipMaxWidth = 350
        MCB_编码队列自恢复机制.ToolTipPadding = New Padding(15)
        MCB_编码队列自恢复机制.WaterTextForeColor = Color.FromArgb(CByte(120), CByte(255), CByte(255), CByte(255))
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
        HtmlColorLabel1.Size = New Size(684, 23)
        HtmlColorLabel1.TabIndex = 11
        HtmlColorLabel1.Text = "<span style=""font-size:13; color:Silver"">编码队列自恢复机制</span>   在遭遇断电、进程强杀、意外退出时保留所有任务以便恢复"
        ' 
        ' Form_v6_设置_编码队列自恢复
        ' 
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.FromArgb(CByte(24), CByte(24), CByte(24))
        ClientSize = New Size(724, 536)
        Controls.Add(ModernPanel1)
        Font = New Font("Microsoft YaHei UI", 10F)
        ForeColor = Color.Silver
        Name = "Form_v6_设置_编码队列自恢复"
        Text = "Form_v6_设置_编码队列自恢复"
        ModernPanel1.ResumeLayout(False)
        ModernPanel1.PerformLayout()
        Panel1.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents ModernPanel1 As LakeUI.ModernPanel
    Friend WithEvents HtmlColorLabel1 As LakeUI.HtmlColorLabel
    Friend WithEvents Panel1 As LakeUI.ModernPanel
    Friend WithEvents MCB_编码队列自恢复机制 As LakeUI.ModernComboBox
    Friend WithEvents HtmlColorLabel2 As LakeUI.HtmlColorLabel
    Friend WithEvents HtmlColorLabel3 As LakeUI.HtmlColorLabel
    Friend WithEvents HtmlColorLabel4 As LakeUI.HtmlColorLabel
End Class
