<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form_v6_参数面板_参数总览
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
        Panel1 = New LakeUI.ModernPanel()
        MTB_参数总览 = New LakeUI.ModernTextBox()
        Panel3 = New LakeUI.ModernPanel()
        MB_复制参数总览 = New LakeUI.ModernButton()
        HCL_参数总览标题 = New LakeUI.HtmlColorLabel()
        Panel2 = New LakeUI.ModernPanel()
        MTB_命令行模板 = New LakeUI.ModernTextBox()
        Panel70 = New LakeUI.ModernPanel()
        MB_复制命令行模板 = New LakeUI.ModernButton()
        HCL_命令行模板标题 = New LakeUI.HtmlColorLabel()
        ModernPanel1 = New LakeUI.ModernPanel()
        Panel1.SuspendLayout()
        Panel3.SuspendLayout()
        Panel2.SuspendLayout()
        Panel70.SuspendLayout()
        ModernPanel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.Transparent
        Panel1.BackColor1 = Color.Transparent
        Panel1.BorderSize = 0
        Panel1.Controls.Add(MTB_参数总览)
        Panel1.Controls.Add(Panel3)
        Panel1.Controls.Add(HCL_参数总览标题)
        Panel1.Dock = DockStyle.Left
        Panel1.Location = New Point(20, 20)
        Panel1.Name = "Panel1"
        Panel1.Padding = New Padding(0, 0, 5, 0)
        Panel1.Size = New Size(370, 571)
        Panel1.TabIndex = 0
        ' 
        ' MTB_参数总览
        ' 
        MTB_参数总览.AllowSmoothScroll = True
        MTB_参数总览.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MTB_参数总览.BorderColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MTB_参数总览.BorderColorFocus = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MTB_参数总览.BorderRadius = 10
        MTB_参数总览.BorderSize = 0
        MTB_参数总览.Dock = DockStyle.Fill
        MTB_参数总览.Font = New Font("Microsoft YaHei UI", 11F)
        MTB_参数总览.LineHeight = 20
        MTB_参数总览.LineNumberBackColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MTB_参数总览.LineNumberForeColor = Color.Silver
        MTB_参数总览.Location = New Point(0, 38)
        MTB_参数总览.Margin = New Padding(2)
        MTB_参数总览.MultiLine = True
        MTB_参数总览.Name = "MTB_参数总览"
        MTB_参数总览.Padding = New Padding(10, 8, 10, 8)
        MTB_参数总览.ReadOnly = True
        MTB_参数总览.ScrollBarColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MTB_参数总览.ScrollBarHoverColor = Color.FromArgb(CByte(120), CByte(220), CByte(220), CByte(220))
        MTB_参数总览.ScrollBarTrackColor = Color.FromArgb(CByte(20), CByte(220), CByte(220), CByte(220))
        MTB_参数总览.SelectionColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MTB_参数总览.ShowLineNumbers = True
        MTB_参数总览.Size = New Size(365, 488)
        MTB_参数总览.TabIndex = 1
        ' 
        ' Panel3
        ' 
        Panel3.BackColor = Color.Transparent
        Panel3.BackColor1 = Color.Transparent
        Panel3.BorderSize = 0
        Panel3.Controls.Add(MB_复制参数总览)
        Panel3.Dock = DockStyle.Bottom
        Panel3.Location = New Point(0, 526)
        Panel3.Name = "Panel3"
        Panel3.Padding = New Padding(0, 10, 0, 0)
        Panel3.Size = New Size(365, 45)
        Panel3.TabIndex = 40
        ' 
        ' MB_复制参数总览
        ' 
        MB_复制参数总览.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MB_复制参数总览.BorderRadius = 10
        MB_复制参数总览.BorderSize = 0
        MB_复制参数总览.Dock = DockStyle.Fill
        MB_复制参数总览.HoverBackColor1 = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        MB_复制参数总览.Location = New Point(0, 10)
        MB_复制参数总览.Margin = New Padding(2)
        MB_复制参数总览.Name = "MB_复制参数总览"
        MB_复制参数总览.PressedBackColor1 = Color.FromArgb(CByte(80), CByte(220), CByte(220), CByte(220))
        MB_复制参数总览.Size = New Size(365, 35)
        MB_复制参数总览.TabIndex = 2
        MB_复制参数总览.Text = "复制参数总览"
        ' 
        ' HCL_参数总览标题
        ' 
        HCL_参数总览标题.AutoSize = True
        HCL_参数总览标题.AutoSizeMode = AutoSizeMode.GrowAndShrink
        HCL_参数总览标题.Dock = DockStyle.Top
        HCL_参数总览标题.Font = New Font("Microsoft YaHei UI", 13F)
        HCL_参数总览标题.Location = New Point(0, 0)
        HCL_参数总览标题.Margin = New Padding(2)
        HCL_参数总览标题.Name = "HCL_参数总览标题"
        HCL_参数总览标题.Padding = New Padding(0, 0, 0, 15)
        HCL_参数总览标题.Size = New Size(365, 38)
        HCL_参数总览标题.TabIndex = 0
        HCL_参数总览标题.Text = "参数总览"
        HCL_参数总览标题.TextAlign = LakeUI.HtmlColorLabel.TextAlignEnum.Center
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.Transparent
        Panel2.BackColor1 = Color.Transparent
        Panel2.BorderSize = 0
        Panel2.Controls.Add(MTB_命令行模板)
        Panel2.Controls.Add(Panel70)
        Panel2.Controls.Add(HCL_命令行模板标题)
        Panel2.Dock = DockStyle.Fill
        Panel2.Location = New Point(390, 20)
        Panel2.Name = "Panel2"
        Panel2.Padding = New Padding(5, 0, 0, 0)
        Panel2.Size = New Size(352, 571)
        Panel2.TabIndex = 1
        ' 
        ' MTB_命令行模板
        ' 
        MTB_命令行模板.AllowSmoothScroll = True
        MTB_命令行模板.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MTB_命令行模板.BorderColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MTB_命令行模板.BorderColorFocus = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MTB_命令行模板.BorderRadius = 10
        MTB_命令行模板.BorderSize = 0
        MTB_命令行模板.Dock = DockStyle.Fill
        MTB_命令行模板.Font = New Font("Microsoft YaHei UI", 11F)
        MTB_命令行模板.LineHeight = 20
        MTB_命令行模板.Location = New Point(5, 38)
        MTB_命令行模板.Margin = New Padding(2)
        MTB_命令行模板.MultiLine = True
        MTB_命令行模板.Name = "MTB_命令行模板"
        MTB_命令行模板.Padding = New Padding(10, 8, 10, 8)
        MTB_命令行模板.ReadOnly = True
        MTB_命令行模板.ScrollBarColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MTB_命令行模板.ScrollBarHoverColor = Color.FromArgb(CByte(120), CByte(220), CByte(220), CByte(220))
        MTB_命令行模板.ScrollBarTrackColor = Color.FromArgb(CByte(20), CByte(220), CByte(220), CByte(220))
        MTB_命令行模板.SelectionColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MTB_命令行模板.Size = New Size(347, 488)
        MTB_命令行模板.TabIndex = 3
        ' 
        ' Panel70
        ' 
        Panel70.BackColor = Color.Transparent
        Panel70.BackColor1 = Color.Transparent
        Panel70.BorderSize = 0
        Panel70.Controls.Add(MB_复制命令行模板)
        Panel70.Dock = DockStyle.Bottom
        Panel70.Location = New Point(5, 526)
        Panel70.Name = "Panel70"
        Panel70.Padding = New Padding(0, 10, 0, 0)
        Panel70.Size = New Size(347, 45)
        Panel70.TabIndex = 39
        ' 
        ' MB_复制命令行模板
        ' 
        MB_复制命令行模板.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MB_复制命令行模板.BorderRadius = 10
        MB_复制命令行模板.BorderSize = 0
        MB_复制命令行模板.Dock = DockStyle.Fill
        MB_复制命令行模板.HoverBackColor1 = Color.FromArgb(CByte(60), CByte(220), CByte(220), CByte(220))
        MB_复制命令行模板.Location = New Point(0, 10)
        MB_复制命令行模板.Margin = New Padding(2)
        MB_复制命令行模板.Name = "MB_复制命令行模板"
        MB_复制命令行模板.PressedBackColor1 = Color.FromArgb(CByte(80), CByte(220), CByte(220), CByte(220))
        MB_复制命令行模板.Size = New Size(347, 35)
        MB_复制命令行模板.TabIndex = 3
        MB_复制命令行模板.Text = "复制命令行模版"
        ' 
        ' HCL_命令行模板标题
        ' 
        HCL_命令行模板标题.AutoSize = True
        HCL_命令行模板标题.AutoSizeMode = AutoSizeMode.GrowAndShrink
        HCL_命令行模板标题.Dock = DockStyle.Top
        HCL_命令行模板标题.Font = New Font("Microsoft YaHei UI", 13F)
        HCL_命令行模板标题.Location = New Point(5, 0)
        HCL_命令行模板标题.Margin = New Padding(2)
        HCL_命令行模板标题.Name = "HCL_命令行模板标题"
        HCL_命令行模板标题.Padding = New Padding(0, 0, 0, 15)
        HCL_命令行模板标题.Size = New Size(347, 38)
        HCL_命令行模板标题.TabIndex = 2
        HCL_命令行模板标题.Text = "命令行模板"
        HCL_命令行模板标题.TextAlign = LakeUI.HtmlColorLabel.TextAlignEnum.Center
        ' 
        ' ModernPanel1
        ' 
        ModernPanel1.BackColor = Color.Transparent
        ModernPanel1.BackColor1 = Color.Transparent
        ModernPanel1.BorderSize = 0
        ModernPanel1.Controls.Add(Panel2)
        ModernPanel1.Controls.Add(Panel1)
        ModernPanel1.Dock = DockStyle.Fill
        ModernPanel1.Location = New Point(0, 0)
        ModernPanel1.Name = "ModernPanel1"
        ModernPanel1.Padding = New Padding(20)
        ModernPanel1.Size = New Size(762, 611)
        ModernPanel1.TabIndex = 2
        ' 
        ' Form_v6_参数面板_参数总览
        ' 
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.FromArgb(CByte(24), CByte(24), CByte(24))
        ClientSize = New Size(762, 611)
        Controls.Add(ModernPanel1)
        Font = New Font("Microsoft YaHei UI", 10F)
        ForeColor = Color.Silver
        Name = "Form_v6_参数面板_参数总览"
        Text = "Form_v6_参数面板_参数总览"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        Panel3.ResumeLayout(False)
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        Panel70.ResumeLayout(False)
        ModernPanel1.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As LakeUI.ModernPanel
    Friend WithEvents Panel2 As LakeUI.ModernPanel
    Friend WithEvents HCL_参数总览标题 As LakeUI.HtmlColorLabel
    Friend WithEvents MTB_参数总览 As LakeUI.ModernTextBox
    Friend WithEvents MTB_命令行模板 As LakeUI.ModernTextBox
    Friend WithEvents HCL_命令行模板标题 As LakeUI.HtmlColorLabel
    Friend WithEvents Panel70 As LakeUI.ModernPanel
    Friend WithEvents Panel3 As LakeUI.ModernPanel
    Friend WithEvents MB_复制参数总览 As LakeUI.ModernButton
    Friend WithEvents MB_复制命令行模板 As LakeUI.ModernButton
    Friend WithEvents ModernPanel1 As LakeUI.ModernPanel
End Class