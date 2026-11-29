<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form_v6_编码队列_任务日志
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        ModernPanel1 = New LakeUI.ModernPanel()
        ModernPanel1.BackColor = Color.Transparent
        ModernPanel1.BackColor1 = Color.Transparent
        ModernTextBox1 = New LakeUI.ModernTextBox()
        Panel2 = New LakeUI.ModernPanel()
        Panel2.BackColor = Color.Transparent
        Panel2.BackColor1 = Color.Transparent
        Panel2.BorderSize = 0
        MB_任务性能计数器 = New LakeUI.ModernButton()
        ModernPanel1.SuspendLayout()
        Panel2.SuspendLayout()
        SuspendLayout()
        ' 
        ' ModernPanel1
        ' 
        ModernPanel1.BorderSize = 0
        ModernPanel1.Controls.Add(ModernTextBox1)
        ModernPanel1.Controls.Add(Panel2)
        ModernPanel1.Dock = DockStyle.Fill
        ModernPanel1.Location = New Point(0, 0)
        ModernPanel1.Name = "ModernPanel1"
        ModernPanel1.Padding = New Padding(10)
        ModernPanel1.Size = New Size(634, 210)
        ModernPanel1.TabIndex = 0
        ' 
        ' ModernTextBox1
        ' 
        ModernTextBox1.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        ModernTextBox1.BorderColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        ModernTextBox1.BorderColorFocus = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        ModernTextBox1.BorderRadius = 10
        ModernTextBox1.BorderSize = 0
        ModernTextBox1.Dock = DockStyle.Fill
        ModernTextBox1.Font = New Font("Microsoft YaHei UI", 11F)
        ModernTextBox1.LineHeight = 20
        ModernTextBox1.Location = New Point(10, 10)
        ModernTextBox1.Margin = New Padding(2)
        ModernTextBox1.MultiLine = True
        ModernTextBox1.Name = "ModernTextBox1"
        ModernTextBox1.Padding = New Padding(10, 8, 10, 8)
        ModernTextBox1.PreserveScrollPosition = True
        ModernTextBox1.ReadOnly = True
        ModernTextBox1.SelectionColor = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        ModernTextBox1.Size = New Size(614, 148)
        ModernTextBox1.TabIndex = 3
        ' 
        ' Panel2
        ' 
        Panel2.Controls.Add(MB_任务性能计数器)
        Panel2.Dock = DockStyle.Bottom
        Panel2.Location = New Point(10, 158)
        Panel2.Name = "Panel2"
        Panel2.Padding = New Padding(0, 10, 0, 0)
        Panel2.Size = New Size(614, 42)
        Panel2.TabIndex = 4
        ' 
        ' MB_任务性能计数器
        ' 
        MB_任务性能计数器.BackColor1 = Color.FromArgb(CByte(40), CByte(220), CByte(220), CByte(220))
        MB_任务性能计数器.BorderRadius = 10
        MB_任务性能计数器.BorderSize = 0
        MB_任务性能计数器.Dock = DockStyle.Fill
        MB_任务性能计数器.Location = New Point(0, 10)
        MB_任务性能计数器.Margin = New Padding(2)
        MB_任务性能计数器.Name = "MB_任务性能计数器"
        MB_任务性能计数器.Size = New Size(614, 32)
        MB_任务性能计数器.TabIndex = 4
        MB_任务性能计数器.Text = ""
        ' 
        ' Form_v6_编码队列_任务日志
        ' 
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.FromArgb(CByte(24), CByte(24), CByte(24))
        ClientSize = New Size(634, 210)
        Controls.Add(ModernPanel1)
        Font = New Font("Microsoft YaHei UI", 10F)
        ForeColor = Color.Silver
        MinimumSize = New Size(650, 249)
        Name = "Form_v6_编码队列_任务日志"
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterParent
        Text = "编码队列任务状态"
        ModernPanel1.ResumeLayout(False)
        Panel2.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents ModernPanel1 As LakeUI.ModernPanel
    Friend WithEvents ModernTextBox1 As LakeUI.ModernTextBox
    Friend WithEvents Panel2 As LakeUI.ModernPanel
    Friend WithEvents MB_任务性能计数器 As LakeUI.ModernButton
End Class