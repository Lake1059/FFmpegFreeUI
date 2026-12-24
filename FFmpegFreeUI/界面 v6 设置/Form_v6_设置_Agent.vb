Imports LakeUI
Imports 端点配置 = FFmpegFreeUI.设置_v6.Agent端点配置

Public Class Form_v6_设置_Agent
    Private WithEvents 列宽调整计时器 As New System.Windows.Forms.Timer With {.Interval = 80}
    Private 上次有效宽度 As Integer = -1
    Private 上次Dpi As Single = -1

    Private Sub Form_v6_设置_Agent_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        UltraDetailListView1.AllowDragReorder = True
        UltraDetailListView1.AllowColumnResize = False
        AddHandler 界面主题_v6.主题已更改, AddressOf 更新端点颜色
        刷新端点列表()
        请求校准列宽()
    End Sub

    Private Sub 清理(sender As Object, e As EventArgs) Handles MyBase.Disposed
        RemoveHandler 界面主题_v6.主题已更改, AddressOf 更新端点颜色
        列宽调整计时器.Dispose()
    End Sub

    Private Shared Function 密钥掩码(key As String) As String
        If String.IsNullOrEmpty(key) OrElse key.Length <= 5 Then Return If(key, "")
        Return String.Concat(key.AsSpan(0, 5), New String("*"c, key.Length - 5))
    End Function

    Private Sub 刷新端点列表()
        UltraDetailListView1.BeginUpdate()
        Try
            UltraDetailListView1.Items.Clear()
            For Each 端点 In 设置_v6.实例对象.Agent端点列表
                Dim item As New UltraDetailListView.ListItem(
                    New UltraDetailListView.ListSubItem(If(端点.名称, "")),
                    New UltraDetailListView.ListSubItem(If(端点.BaseUrl, "")),
                    New UltraDetailListView.ListSubItem(密钥掩码(端点.ApiKey))) With {.Tag = 端点}
                UltraDetailListView1.Items.Add(item)
            Next
            更新端点颜色()
        Finally
            UltraDetailListView1.EndUpdate()
        End Try
    End Sub

    Private Sub 更新端点颜色()
        Dim 当前 = 设置_v6.实例对象.获取当前Agent端点()
        Dim 绿色 = 界面主题_v6.获取当前主题前景色(Color.YellowGreen)
        For Each item In UltraDetailListView1.Items
            For Each cell In item.SubItems
                cell.ForeColor = If(item.Tag Is 当前, 绿色, Color.Empty)
            Next
        Next
        UltraDetailListView1.RefreshItems()
    End Sub

    Private Sub 添加端点(sender As Object, e As EventArgs) Handles MB_添加新端点.Click
        With 设置_v6.实例对象
            .Agent端点列表.Add(New 端点配置 With {.名称 = "新端点"})
            If .Agent端点列表.Count = 1 Then .Agent当前端点索引 = 0
        End With
        刷新端点列表()
        Dim index = UltraDetailListView1.Items.Count - 1
        UltraDetailListView1.SelectedIndex = index
        UltraDetailListView1.EnsureVisible(index)
        UltraDetailListView1.开始标签编辑(index, 0)
    End Sub

    Private Sub 端点列表_KeyDown(sender As Object, e As KeyEventArgs) Handles UltraDetailListView1.KeyDown
        If e.KeyData <> Keys.Delete Then Return
        e.SuppressKeyPress = True
        移除端点(sender, e)
    End Sub

    Private Sub 移除端点(sender As Object, e As EventArgs) Handles MB_移除端点.Click
        Dim 选中 = UltraDetailListView1.SelectedItems
        If 选中.Count = 0 Then Return
        Dim 配置 = 设置_v6.实例对象
        Dim 当前 = 配置.获取当前Agent端点()
        For Each item In 选中
            配置.Agent端点列表.Remove(DirectCast(item.Tag, 端点配置))
        Next
        配置.Agent当前端点索引 = 配置.Agent端点列表.IndexOf(当前)
        If 配置.Agent当前端点索引 < 0 AndAlso 配置.Agent端点列表.Count > 0 Then 配置.Agent当前端点索引 = 0
        刷新端点列表()
        If 当前 IsNot 配置.获取当前Agent端点() Then Form_v6_Agent.请求刷新模型列表()
    End Sub

    Private Sub 切换端点(sender As Object, e As UltraDetailListView.ListItemEventArgs) Handles UltraDetailListView1.ItemDoubleClick
        With 设置_v6.实例对象
            If e.Item.Tag Is .获取当前Agent端点() Then Return
            .Agent当前端点索引 = .Agent端点列表.IndexOf(DirectCast(e.Item.Tag, 端点配置))
        End With
        更新端点颜色()
        Form_v6_Agent.请求刷新模型列表()
    End Sub

    Private Sub 端点排序(sender As Object, e As EventArgs) Handles UltraDetailListView1.ItemOrderChanged
        With 设置_v6.实例对象
            Dim 当前 = .获取当前Agent端点()
            .Agent端点列表 = UltraDetailListView1.Items.Select(Function(item) DirectCast(item.Tag, 端点配置)).ToList()
            .Agent当前端点索引 = .Agent端点列表.IndexOf(当前)
        End With
    End Sub

    ' LakeUI 挂载编辑框后才设置单元格位置，显示时再将真实密钥填入编辑框，不改列表文本。
    Private Sub 挂载编辑框(sender As Object, e As ControlEventArgs) Handles UltraDetailListView1.ControlAdded
        If TypeOf e.Control Is ModernTextBox Then AddHandler e.Control.VisibleChanged, AddressOf 初始化编辑框
    End Sub

    Private Sub 初始化编辑框(sender As Object, e As EventArgs)
        Dim editor = DirectCast(sender, ModernTextBox)
        If Not editor.Visible Then Return
        RemoveHandler editor.VisibleChanged, AddressOf 初始化编辑框
        Dim bounds = editor.DeviceLayout.Bounds
        With UltraDetailListView1
            If bounds.Left < .Columns(0).Width + .Columns(1).Width Then Return
            Dim index = .HitTest(bounds.Left, bounds.Top + bounds.Height \ 2)
            If index < 0 OrElse index >= .Items.Count Then Return
            Dim 端点 = DirectCast(.Items(index).Tag, 端点配置)
            If editor.Text = 密钥掩码(端点.ApiKey) Then editor.Text = If(端点.ApiKey, "")
        End With
    End Sub

    Private Sub 提交编辑(sender As Object, e As UltraDetailListView.LabelEditEventArgs) Handles UltraDetailListView1.AfterLabelEdit
        Dim 端点 = DirectCast(e.Item.Tag, 端点配置)
        Dim value = If(e.Label, "").Trim()
        Select Case e.ColumnIndex
            Case 0
                端点.名称 = value
                e.Label = value
            Case 1
                端点.BaseUrl = value
                e.Label = value
            Case 2
                If value <> e.OldLabel Then 端点.ApiKey = value
                e.Label = 密钥掩码(端点.ApiKey)
        End Select
    End Sub

    Private Sub 请求校准列宽() Handles UltraDetailListView1.SizeChanged, UltraDetailListView1.DpiChangedAfterParent, UltraDetailListView1.FontChanged, UltraDetailListView1.VisibleChanged
        If IsDisposed OrElse UltraDetailListView1 Is Nothing Then Return
        列宽调整计时器.Stop()
        列宽调整计时器.Start()
    End Sub

    Private Sub 校准列宽(sender As Object, e As EventArgs) Handles 列宽调整计时器.Tick
        列宽调整计时器.Stop()
        Dim dpi = D3D_D2DInterop.GetCurrentDpiScale(UltraDetailListView1)
        Dim 总宽 = 获取内容像素宽度(UltraDetailListView1) - CInt(18 * dpi)
        If 总宽 <= 0 OrElse (总宽 = 上次有效宽度 AndAlso Math.Abs(dpi - 上次Dpi) < 0.001F) Then Return
        上次有效宽度 = 总宽
        上次Dpi = dpi
        Dim 名称宽 = Math.Min(CInt(220 * dpi), 总宽 \ 4)
        Dim 密钥宽 = Math.Min(CInt(300 * dpi), 总宽 \ 3)
        With UltraDetailListView1
            .BeginUpdate()
            Try
                .Columns(0).Width = 名称宽
                .Columns(1).Width = 总宽 - 名称宽 - 密钥宽
                .Columns(2).Width = 密钥宽
            Finally
                .EndUpdate()
            End Try
        End With
    End Sub
End Class
