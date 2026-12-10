Imports LakeUI

Friend Module 弹出窗口布局_v6
    Private ReadOnly 已绑定窗口 As New HashSet(Of Form)

    Friend Sub 附加窗口样式(窗口样式 As ThisIsYourWindow, 窗口 As Form, 内容面板 As Control)
        If Not 窗口.TopLevel OrElse 内容面板.Parent IsNot 窗口 OrElse 已绑定窗口.Contains(窗口) Then Return

        窗口样式.Attach(窗口)
        已绑定窗口.Add(窗口)
        Dim 原始面板内边距 = 内容面板.Padding
        内容面板.Dock = DockStyle.None
        内容面板.Anchor = AnchorStyles.Top Or AnchorStyles.Left

        Dim 同步内容区域 As EventHandler =
            Sub(sender, e)
                If 窗口.Disposing OrElse 窗口.IsDisposed OrElse 内容面板.IsDisposed Then Return

                Dim 圆角额外底部预留 = 获取圆角额外底部预留(窗口)
                内容面板.Bounds = 窗口.DisplayRectangle
                内容面板.Padding = New Padding(
                    原始面板内边距.Left,
                    原始面板内边距.Top,
                    原始面板内边距.Right,
                    Math.Max(0, 原始面板内边距.Bottom - 圆角额外底部预留))
            End Sub
        AddHandler 窗口.Resize, 同步内容区域
        AddHandler 窗口.PaddingChanged, 同步内容区域

        Dim 清理布局处理器 As EventHandler = Nothing
        清理布局处理器 =
            Sub(sender, e)
                RemoveHandler 窗口.Resize, 同步内容区域
                RemoveHandler 窗口.PaddingChanged, 同步内容区域
                RemoveHandler 窗口.Disposed, 清理布局处理器
                已绑定窗口.Remove(窗口)
            End Sub
        AddHandler 窗口.Disposed, 清理布局处理器

        同步内容区域(窗口, EventArgs.Empty)
    End Sub

    Private Function 获取圆角额外底部预留(窗口 As Form) As Integer
        Dim 窗口样式 As ThisIsYourWindow = Nothing
        If 窗口.TopLevel AndAlso ThisIsYourWindow.TryGetAttached(窗口, 窗口样式) Then
            Return 窗口样式.GetRoundedBottomExtraInset(窗口)
        End If
        Return 0
    End Function
End Module
