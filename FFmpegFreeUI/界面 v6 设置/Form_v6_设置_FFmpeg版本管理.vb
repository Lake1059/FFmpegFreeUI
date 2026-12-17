Imports System.IO
Imports System.Threading
Imports LakeUI

Public Class Form_v6_设置_FFmpeg版本管理
    Private ReadOnly 功能菜单 As New Dictionary(Of FFmpeg功能_v6, ModernContextMenu.ModernMenuItem)
    Private 扫描取消源 As CancellationTokenSource
    Private 页面已加载 As Boolean
    Private 正在刷新列表 As Boolean
    Private 版本号字体 As Font
    Private WithEvents 列宽调整计时器 As New System.Windows.Forms.Timer With {.Interval = 80}

    Private Sub 页面加载(sender As Object, e As EventArgs) Handles MyBase.Load
        UltraDetailListView1.AllowDrop = True
        UltraDetailListView1.AllowDragReorder = False
        UltraDetailListView1.DragSelectZoneRatio = 0.5F
        UltraDetailListView1.MultiSelect = False
        UltraDetailListView1.WordWrap = True
        For Each column In UltraDetailListView1.Columns
            column.WordWrapHeightFixed = False
            column.AllowLabelEdit = False
        Next
        For i = 0 To FFmpeg版本管理_v6.功能列表.Length - 1
            Dim feature = FFmpeg版本管理_v6.功能列表(i)
            Dim menu = 右键菜单.Items(i + 2)
            menu.ToggleCheckOnClick = False
            功能菜单.Add(feature, menu)
            AddHandler menu.Click, Sub() 切换功能分配(feature)
        Next
        页面已加载 = True
        更新版本号字体()
        AddHandler 界面主题_v6.主题已更改, AddressOf 刷新条目样式
        刷新列表()
    End Sub

    Private Sub 页面可见状态变化(sender As Object, e As EventArgs) Handles MyBase.VisibleChanged
        If 页面已加载 AndAlso Visible Then 刷新列表()
    End Sub

    Private Async Sub 刷新列表()
        扫描取消源?.Cancel()
        Dim source As New CancellationTokenSource
        扫描取消源 = source
        Try
            Dim selected = TryCast(UltraDetailListView1.SelectedItem?.Tag, FFmpeg版本条目_v6)?.文件夹路径
            Dim entries = Await Task.Run(Function() FFmpeg版本管理_v6.扫描Async(source.Token), source.Token)
            If IsDisposed OrElse Disposing OrElse source.IsCancellationRequested Then Return
            正在刷新列表 = True
            UltraDetailListView1.BeginUpdate()
            Try
                UltraDetailListView1.Items.Clear()
                For Each entry In entries
                    Dim item As New UltraDetailListView.ListItem With {.Tag = entry, .GroupName = entry.分组}
                    设置条目内容(item)
                    UltraDetailListView1.Items.Add(item)
                    If String.Equals(selected, entry.文件夹路径, StringComparison.OrdinalIgnoreCase) Then item.Selected = True
                Next
            Finally
                UltraDetailListView1.EndUpdate()
                正在刷新列表 = False
            End Try
            请求调整列宽()
        Catch ex As OperationCanceledException
        Catch ex As Exception
            If Not IsDisposed AndAlso Not Disposing Then ExMsgBox(Me, "扫描 FFmpeg 版本失败" & vbCrLf & ex.Message, MsgBoxStyle.Exclamation)
        Finally
            If ReferenceEquals(扫描取消源, source) Then 扫描取消源 = Nothing
            source.Dispose()
        End Try
    End Sub

    Private Sub 更新版本号字体() Handles UltraDetailListView1.FontChanged
        If Not 页面已加载 OrElse Disposing OrElse IsDisposed Then Return
        Dim 正文字体 = UltraDetailListView1.Font
        Using 旧字体 = 版本号字体
            版本号字体 = New Font(正文字体.FontFamily, 正文字体.SizeInPoints + 2.0F, 正文字体.Style Or FontStyle.Bold, GraphicsUnit.Point)
            刷新条目样式()
        End Using
    End Sub

    Private Sub 刷新条目样式()
        For Each item In UltraDetailListView1.Items
            设置条目内容(item)
        Next
        ' 保留原列表项和选择，重新挂接附加行并计算行高。
        UltraDetailListView1.RefreshItems()
    End Sub

    Private Sub 设置条目内容(item As UltraDetailListView.ListItem)
        Dim entry = DirectCast(item.Tag, FFmpeg版本条目_v6)
        Dim features = FFmpeg版本管理_v6.功能列表.Where(
            Function(feature) String.Equals(FFmpeg版本管理_v6.获取指定目录(feature, False), entry.文件夹路径, StringComparison.OrdinalIgnoreCase))
        item.SubItems.Clear()
        item.SubItems.Add(New UltraDetailListView.ListSubItem(entry.版本号, 版本号字体,
            获取当前主题前景色(If(entry.可用, Color.FromArgb(188, 218, 255), 界面配色_v6.错误文本色))))
        item.SubItems(0).ExtraLines.Add(New UltraDetailListView.TextLine(entry.文件夹路径, Nothing,
            获取当前主题前景色(Color.FromArgb(161, 176, 195))))
        item.SubItems.Add(创建分行子项(entry.包含组件))
        item.SubItems.Add(New UltraDetailListView.ListSubItem(If(entry.共享构建, "共享 (Shared)", "独立"), Nothing,
            获取当前主题前景色(If(entry.共享构建, Color.Khaki, Color.PaleTurquoise))))
        item.SubItems.Add(创建分行子项(features.Select(Function(feature) feature.ToString())))
    End Sub

    Private Shared Function 创建分行子项(lines As IEnumerable(Of String)) As UltraDetailListView.ListSubItem
        Dim cell As New UltraDetailListView.ListSubItem()
        For Each text As String In lines
            Dim color = 获取当前主题前景色(获取分行颜色(text))
            If cell.Text = "" Then
                cell.Text = text
                cell.ForeColor = color
            Else
                cell.ExtraLines.Add(New UltraDetailListView.TextLine(text, Nothing, color))
            End If
        Next
        Return cell
    End Function

    Private Shared Function 获取分行颜色(text As String) As Color
        Select Case text
            Case "ffmpeg", NameOf(FFmpeg功能_v6.主要编码任务) : Return Color.LightGreen
            Case "ffprobe", NameOf(FFmpeg功能_v6.媒体信息) : Return Color.LightSkyBlue
            Case "ffplay", NameOf(FFmpeg功能_v6.调试播放器) : Return Color.Plum
            Case NameOf(FFmpeg功能_v6.合并) : Return Color.PeachPuff
            Case NameOf(FFmpeg功能_v6.混流) : Return Color.Turquoise
            Case NameOf(FFmpeg功能_v6.抽流) : Return Color.LightSteelBlue
            Case NameOf(FFmpeg功能_v6.质量评测) : Return Color.Gold
            Case NameOf(FFmpeg功能_v6.比特率可视化) : Return Color.LightPink
            Case Else : Return Color.Silver
        End Select
    End Function

    Private Sub 列表右键(sender As Object, e As MouseEventArgs) Handles UltraDetailListView1.MouseUp
        If e.Button <> MouseButtons.Right Then Return
        Dim item = UltraDetailListView1.GetItemAt(e.X, e.Y)
        If item Is Nothing Then Return
        item.Selected = True
        更新菜单状态()
        右键菜单.Show(Cursor.Position.X, Cursor.Position.Y)
    End Sub

    Private Sub 更新菜单状态()
        Dim entry = TryCast(UltraDetailListView1.SelectedItem?.Tag, FFmpeg版本条目_v6)
        If entry Is Nothing Then Return
        For Each feature In FFmpeg版本管理_v6.功能列表
            Dim menu = 功能菜单(feature)
            menu.Checked = String.Equals(FFmpeg版本管理_v6.获取指定目录(feature, False), entry.文件夹路径, StringComparison.OrdinalIgnoreCase)
            Dim missing = FFmpeg版本管理_v6.获取所需组件(feature).Where(Function(x) Not entry.包含组件.Contains(x)).ToArray()
            Dim available = entry.可用 AndAlso missing.Length = 0
            ' 控件的说明项不响应点击。已经勾选的无效条目仍允许取消分配。
            menu.IsDescription = Not available AndAlso Not menu.Checked
            menu.Text = feature.ToString() & If(available OrElse menu.Checked, "", If(missing.Length > 0, "（缺少 " & String.Join("、", missing) & "）", "（不可用）"))
        Next
    End Sub

    Private Sub 切换功能分配(feature As FFmpeg功能_v6)
        Dim entry = TryCast(UltraDetailListView1.SelectedItem?.Tag, FFmpeg版本条目_v6)
        If entry Is Nothing Then Return
        Dim selected = String.Equals(FFmpeg版本管理_v6.获取指定目录(feature, False), entry.文件夹路径, StringComparison.OrdinalIgnoreCase)
        If Not selected AndAlso (Not entry.可用 OrElse Not FFmpeg版本管理_v6.获取所需组件(feature).All(Function(x) entry.包含组件.Contains(x))) Then Return
        FFmpeg版本管理_v6.设置功能目录(feature, If(selected, "", entry.文件夹路径))
        刷新条目样式()
        更新菜单状态()
        请求调整列宽()
        保存版本设置()
    End Sub

    Private Async Sub 添加版本(sender As Object, e As EventArgs) Handles MB_添加新FFmpeg.Click
        Using dialog As New FolderBrowserDialog With {.Description = "选择包含 ffmpeg、ffprobe 或 ffplay 的文件夹", .UseDescriptionForTitle = True}
            If dialog.ShowDialog(Me) <> DialogResult.OK Then Return
            If Await 添加路径Async({dialog.SelectedPath}) = 0 Then
                ExMsgBox(Me, "这个文件夹中没有 ffmpeg.exe、ffprobe.exe 或 ffplay.exe", MsgBoxStyle.Exclamation)
            End If
        End Using
    End Sub

    Private Async Function 添加路径Async(paths As IEnumerable(Of String)) As Task(Of Integer)
        Dim input = paths.ToArray()
        Dim directories = Await Task.Run(Function() FFmpeg版本管理_v6.识别自定义目录(input))
        If IsDisposed OrElse Disposing OrElse directories.Length = 0 Then Return 0
        For Each directory In directories
            FFmpeg版本管理_v6.添加自定义目录(directory)
        Next
        保存版本设置()
        刷新列表()
        Return directories.Length
    End Function

    Private Sub 列表拖入(sender As Object, e As DragEventArgs) Handles UltraDetailListView1.DragEnter, UltraDetailListView1.DragOver
        e.Effect = If(e.Data IsNot Nothing AndAlso e.Data.GetDataPresent(DataFormats.FileDrop) AndAlso
                      (e.AllowedEffect And DragDropEffects.Copy) <> 0, DragDropEffects.Copy, DragDropEffects.None)
    End Sub

    Private Async Sub 列表接收拖入(sender As Object, e As DragEventArgs) Handles UltraDetailListView1.DragDrop
        Dim paths = TryCast(e.Data?.GetData(DataFormats.FileDrop), String())
        If paths Is Nothing OrElse paths.Length = 0 Then Return
        Try
            Dim count = Await 添加路径Async(paths)
            If IsDisposed OrElse Disposing Then Return
            ExFloatingTip(UltraDetailListView1, If(count > 0, $"已识别 {count} 个 FFmpeg 目录", "未找到 ffmpeg.exe、ffprobe.exe 或 ffplay.exe"), 1800)
        Catch ex As Exception
            If Not IsDisposed AndAlso Not Disposing Then ExFloatingTip(UltraDetailListView1, "添加 FFmpeg 失败。" & ex.Message, 3000)
        End Try
    End Sub

    Private Sub 重置所用功能(sender As Object, e As EventArgs) Handles MB_重置选中项所用功能.Click
        Dim entry = TryCast(UltraDetailListView1.SelectedItem?.Tag, FFmpeg版本条目_v6)
        If entry Is Nothing Then Return
        If Not FFmpeg版本管理_v6.重置目录功能(entry.文件夹路径) Then Return
        刷新条目样式()
        更新菜单状态()
        请求调整列宽()
        保存版本设置()
    End Sub

    Private Sub 列表开始拖动(sender As Object, e As MouseEventArgs) Handles UltraDetailListView1.MouseDown
        Dim item = UltraDetailListView1.GetItemAt(e.X, e.Y)
        UltraDetailListView1.AllowDragReorder = e.Button = MouseButtons.Left AndAlso item?.GroupName = "自定义"
    End Sub

    Private Sub 列表排序完成(sender As Object, e As EventArgs) Handles UltraDetailListView1.ItemOrderChanged
        If 正在刷新列表 Then Return
        If UltraDetailListView1.SelectedItem?.GroupName <> "自定义" Then Return
        保存自定义排序()
    End Sub

    Private Sub 保存自定义排序()
        Dim directories = UltraDetailListView1.Items.Where(Function(item) item.GroupName = "自定义").
            Select(Function(item) DirectCast(item.Tag, FFmpeg版本条目_v6).文件夹路径).ToArray()
        If Not FFmpeg版本管理_v6.设置自定义目录顺序(directories) Then Return
        保存版本设置()
        ' 覆盖仍在扫描的旧顺序，避免扫描结果随后将刚调整的顺序还原。
        If 扫描取消源 IsNot Nothing Then 刷新列表()
    End Sub

    Private Sub 列表排序快捷键(sender As Object, e As KeyEventArgs) Handles UltraDetailListView1.KeyDown
        If e.Modifiers <> Keys.None Then Return
        Select Case e.KeyCode
            Case Keys.F3
                移动自定义项(-1)
            Case Keys.F4
                移动自定义项(1)
            Case Else
                Return
        End Select
        e.Handled = True
        e.SuppressKeyPress = True
    End Sub

    Private Sub 移动自定义项(direction As Integer)
        Dim item = UltraDetailListView1.SelectedItem
        If item Is Nothing OrElse item.GroupName <> "自定义" Then Return
        Dim customItems = UltraDetailListView1.Items.Where(Function(row) row.GroupName = "自定义").ToList()
        Dim target = customItems.IndexOf(item) + direction
        If target < 0 OrElse target >= customItems.Count Then Return
        Dim targetIndex = UltraDetailListView1.Items.IndexOf(customItems(target))
        UltraDetailListView1.BeginUpdate()
        Try
            UltraDetailListView1.Items.Remove(item)
            UltraDetailListView1.Items.Insert(targetIndex, item)
        Finally
            UltraDetailListView1.EndUpdate()
        End Try
        item.Selected = True
        UltraDetailListView1.EnsureVisible(UltraDetailListView1.SelectedIndex)
        保存自定义排序()
    End Sub

    Private Sub 移除版本(sender As Object, e As EventArgs) Handles MB_移除.Click
        Dim entry = TryCast(UltraDetailListView1.SelectedItem?.Tag, FFmpeg版本条目_v6)
        If entry Is Nothing OrElse entry.分组 <> "自定义" Then Return
        ' 只移除登记和分配，不操作磁盘上的程序文件。
        FFmpeg版本管理_v6.移除自定义目录(entry.文件夹路径)
        保存版本设置()
        刷新列表()
    End Sub

    Private Sub 保存版本设置()
        Try
            设置_v6.后台保存设置()
        Catch ex As Exception
            ExMsgBox(Me, "版本设置已在本次运行中生效，但写入设置文件失败。" & vbCrLf & ex.Message, MsgBoxStyle.Exclamation)
        End Try
    End Sub

    Private Sub 请求调整列宽() Handles UltraDetailListView1.SizeChanged, UltraDetailListView1.FontChanged, UltraDetailListView1.DpiChangedAfterParent, MyBase.Shown
        If IsDisposed OrElse Disposing Then Return
        列宽调整计时器.Stop()
        列宽调整计时器.Start()
    End Sub

    Private Sub 调整列宽(sender As Object, e As EventArgs) Handles 列宽调整计时器.Tick
        列宽调整计时器.Stop()
        If UltraDetailListView1.Columns.Count < 4 Then Return
        Dim dpi = D3D_D2DInterop.GetCurrentDpiScale(UltraDetailListView1)
        Dim total = 获取内容像素宽度(UltraDetailListView1) - CInt(18 * dpi)
        If total <= 0 Then Return
        Dim widths = {0, 测量列文本宽度("包含组件", dpi), 测量列文本宽度("共享 (Shared)", dpi), 测量列文本宽度("比特率可视化", dpi)}
        For Each item In UltraDetailListView1.Items
            For i = 1 To 3
                Dim cell = item.SubItems(i)
                widths(i) = Math.Max(widths(i), 测量列文本宽度(cell.Text, dpi))
                For Each line In cell.ExtraLines
                    widths(i) = Math.Max(widths(i), 测量列文本宽度(line.Text, dpi))
                Next
            Next
        Next
        Dim remaining = Math.Max(0, total - CInt(100 * dpi))
        Dim desired = widths.Sum()
        If desired > remaining AndAlso desired > 0 Then
            For i = 1 To 3
                widths(i) = Math.Max(1, CInt(Math.Floor(widths(i) * remaining / CDbl(desired))))
            Next
        End If
        widths(0) = Math.Max(1, total - widths.Sum())
        UltraDetailListView1.BeginUpdate()
        Try
            For i = 0 To 3
                If UltraDetailListView1.Columns(i).Width <> widths(i) Then UltraDetailListView1.Columns(i).Width = widths(i)
            Next
        Finally
            UltraDetailListView1.EndUpdate()
        End Try
    End Sub

    Private Function 测量列文本宽度(text As String, dpi As Single) As Integer
        Return D3D_TextInterop.MeasureText(text, UltraDetailListView1.Font, New Size(Integer.MaxValue, Integer.MaxValue),
                                         TextFormatFlags.NoPadding Or TextFormatFlags.SingleLine, dpi).Width + CInt(24 * dpi)
    End Function

    Private Sub 页面释放(sender As Object, e As EventArgs) Handles MyBase.Disposed
        RemoveHandler 界面主题_v6.主题已更改, AddressOf 刷新条目样式
        扫描取消源?.Cancel()
        版本号字体?.Dispose()
        列宽调整计时器.Dispose()
        右键菜单.Dispose()
    End Sub
End Class
