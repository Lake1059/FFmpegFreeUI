Imports System.Globalization
Imports LakeUI

Public Class Form_v6_集成工具_质量评测图表

    Private Shared 当前窗体 As Form_v6_集成工具_质量评测图表 = Nothing

    Public Class 图表序列数据
        Public Property 每帧数据 As New List(Of Double)
        Public Property 每帧帧号 As New List(Of Integer)
        Public Property 评测帧率 As Double
        Public Property 评测起始秒数 As Double
    End Class

    Private 数据提供器 As Func(Of String, Dictionary(Of String, 图表序列数据)) = Nothing
    Private 分数提供器 As Func(Of String, Dictionary(Of String, String)) = Nothing
    Private 已设置坐标指标 As String = ""
    Private Shared ReadOnly 浅色系列颜色表 As Color() = {
        Color.FromArgb(0, 94, 184), Color.FromArgb(194, 32, 48),
        Color.FromArgb(176, 80, 0), Color.FromArgb(132, 102, 0),
        Color.FromArgb(0, 122, 0), Color.FromArgb(0, 118, 130),
        Color.FromArgb(63, 77, 199), Color.FromArgb(137, 42, 176)
    }

    Private Shared ReadOnly 系列颜色表 As Color() = {
        Color.FromArgb(230, 230, 230),
        Color.FromArgb(230, 86, 86),
        Color.FromArgb(232, 144, 63),
        Color.FromArgb(222, 196, 68),
        Color.FromArgb(99, 197, 95),
        Color.FromArgb(70, 202, 196),
        Color.FromArgb(88, 139, 232),
        Color.FromArgb(170, 103, 224)
    }

    Public Shared Sub 显示(owner As Form, dataProvider As Func(Of String, Dictionary(Of String, 图表序列数据)), scoreProvider As Func(Of String, Dictionary(Of String, String)))
        If 当前窗体 Is Nothing OrElse 当前窗体.IsDisposed Then
            当前窗体 = New Form_v6_集成工具_质量评测图表()
        End If

        界面主题_v6.应用当前主题到窗体(当前窗体)
        当前窗体.设置数据源(dataProvider, scoreProvider)
        当前窗体.刷新图表()
        当前窗体.显示到主窗口中心()
    End Sub

    Public Shared Sub 刷新当前图表()
        If 当前窗体 Is Nothing OrElse 当前窗体.IsDisposed Then Exit Sub
        当前窗体.刷新图表()
    End Sub

    Public Shared Sub 关闭当前图表()
        If 当前窗体 Is Nothing OrElse 当前窗体.IsDisposed Then Exit Sub
        当前窗体.Close()
    End Sub

    Private Sub Form_v6_集成工具_质量评测图表_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        AddHandler 界面主题_v6.主题已更改, AddressOf 刷新图表
        Try
            Icon = FormMain_v6.Icon
        Catch
        End Try

        If FormMain_v6.ThisIsYourWindow1.AttachedForms.Count > 0 Then
            Try
                ModernPanel1.BackColor = Color.Transparent
                ModernPanel1.BackColor1 = Color.Transparent
                弹出窗口布局_v6.附加窗口样式(FormMain_v6.ThisIsYourWindow1, Me, ModernPanel1)
            Catch
            End Try
        End If
    End Sub

    Private Sub 窗体关闭(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        RemoveHandler 界面主题_v6.主题已更改, AddressOf 刷新图表
    End Sub

    Private Sub 设置数据源(dataProvider As Func(Of String, Dictionary(Of String, 图表序列数据)), scoreProvider As Func(Of String, Dictionary(Of String, String)))
        数据提供器 = dataProvider
        分数提供器 = scoreProvider
        If Ultra2DChart1 IsNot Nothing Then
            Ultra2DChart1.LineHoverTooltipFormatter = AddressOf 格式化帧提示
        End If
    End Sub

    Private Function 格式化帧提示(series As Ultra2DChart.ChartSeries, categoryIndex As Integer, value As Double) As String
        Dim data = TryCast(series.Tag, 图表序列数据)
        If data Is Nothing OrElse categoryIndex < 0 OrElse categoryIndex >= series.Points.Count Then Return Nothing
        Dim frameNumber = CInt(series.Points(categoryIndex).Tag)
        Dim timestamp = 格式化帧时间戳(frameNumber, data.评测帧率, data.评测起始秒数)
        Dim scoreFormat = If(String.Equals(获取当前指标(), "SSIM", StringComparison.OrdinalIgnoreCase), "0.00000000", "0.000")
        Return $"文件：{series.Name}{vbLf}第 {frameNumber + 1} 帧 - 时间戳：{timestamp}{vbLf}评测分数：{value.ToString(scoreFormat, CultureInfo.InvariantCulture)}"
    End Function

    Private Shared Function 格式化帧时间戳(frameNumber As Integer, frameRate As Double, startSeconds As Double) As String
        If Not Double.IsFinite(frameRate) OrElse frameRate <= 0 OrElse Not Double.IsFinite(startSeconds) Then Return "未知"
        Dim seconds = Math.Max(0, startSeconds) + Math.Max(0, frameNumber) / frameRate
        If Not Double.IsFinite(seconds) OrElse seconds >= TimeSpan.MaxValue.TotalSeconds Then Return "未知"
        Dim timestamp = TimeSpan.FromMilliseconds(Math.Round(seconds * 1000, MidpointRounding.AwayFromZero))
        Return $"{CLng(Math.Floor(timestamp.TotalHours)):00}:{timestamp.Minutes:00}:{timestamp.Seconds:00}.{timestamp.Milliseconds:000}"
    End Function

    Private Sub 显示到主窗口中心()
        Dim basis As Form = FormMain_v6
        If basis Is Nothing OrElse basis.IsDisposed Then basis = Owner

        If Visible Then
            Focus()
        ElseIf basis IsNot Nothing AndAlso Not basis.IsDisposed Then
            Show(basis)
        Else
            Show()
        End If

        Dim basisBounds As Rectangle
        If basis IsNot Nothing AndAlso Not basis.IsDisposed AndAlso basis.Visible Then
            basisBounds = basis.Bounds
        Else
            basisBounds = Screen.FromControl(Me).WorkingArea
        End If

        Dim targetLeft = basisBounds.Left + (basisBounds.Width - Width) \ 2
        Dim targetTop = basisBounds.Top + (basisBounds.Height - Height) \ 2
        Dim workArea = Screen.FromRectangle(New Rectangle(targetLeft, targetTop, Width, Height)).WorkingArea

        Left = Math.Max(workArea.Left, Math.Min(targetLeft, workArea.Right - Width))
        Top = Math.Max(workArea.Top, Math.Min(targetTop, workArea.Bottom - Height))
    End Sub

    Private Sub MCB_指标选择_SelectedIndexChanged(sender As Object, e As EventArgs) Handles MCB_指标选择.SelectedIndexChanged
        刷新图表()
    End Sub

    Private Sub 刷新图表()
        If Ultra2DChart1 Is Nothing OrElse Ultra2DChart1.IsDisposed Then Exit Sub
        Dim metric = 获取当前指标()
        Dim seriesData = If(数据提供器?.Invoke(metric), New Dictionary(Of String, 图表序列数据)(StringComparer.CurrentCultureIgnoreCase))

        Ultra2DChart1.BeginUpdate()
        Try
            Ultra2DChart1.ClearData()
            Ultra2DChart1.XAxisTitle = "帧"
            Ultra2DChart1.YAxisTitle = ""
            If Not String.Equals(已设置坐标指标, metric, StringComparison.OrdinalIgnoreCase) Then
                设置坐标范围(metric)
                已设置坐标指标 = metric
            End If

            ' 按实际帧号合并分类；不同子采样间隔的成绩仍在同一帧上对齐。
            Dim frameNumbers = seriesData.Values.Where(Function(data) data IsNot Nothing).
                SelectMany(Function(data) data.每帧帧号).Distinct().OrderBy(Function(i) i).ToArray()
            Dim categoryIndices = frameNumbers.Select(Function(frame, index) (Frame:=frame, Index:=index)).
                ToDictionary(Function(pair) pair.Frame, Function(pair) pair.Index)
            Ultra2DChart1.SetCategories(frameNumbers.Select(Function(i) (i + 1).ToString(CultureInfo.InvariantCulture)).ToArray())

            Dim seriesIndex = 0
            For Each entry In seriesData
                If entry.Value Is Nothing Then Continue For
                Dim values = Enumerable.Repeat(Double.NaN, frameNumbers.Length).ToArray()
                For i = 0 To Math.Min(entry.Value.每帧数据.Count, entry.Value.每帧帧号.Count) - 1
                    values(categoryIndices(entry.Value.每帧帧号(i))) = 转换图表值(entry.Value.每帧数据(i))
                Next
                Dim series = Ultra2DChart1.AddSeries(entry.Key, Ultra2DChart.ChartSeriesTypeEnum.Line, values)
                series.Tag = entry.Value
                series.ConnectMissingValues = True
                For i = 0 To frameNumbers.Length - 1
                    series.Points(i).Tag = frameNumbers(i)
                Next
                series.Color = 获取系列颜色(seriesIndex)
                series.LineThickness = If(界面主题_v6.当前为浅色模式, 2.0F, 1.0F)
                series.MarkerShape = Ultra2DChart.MarkerShapeEnum.None
                series.ShowValueLabels = Ultra2DChart.SeriesValueLabelModeEnum.Hide
                seriesIndex += 1
            Next
        Finally
            Ultra2DChart1.EndUpdate()
            更新状态(metric, seriesData)
            Ultra2DChart1.RefreshChart()
        End Try
    End Sub

    Private Sub 设置坐标范围(metric As String)
        If String.Equals(metric, "SSIM", StringComparison.OrdinalIgnoreCase) Then
            Ultra2DChart1.YAxisRangeMode = Ultra2DChart.AxisRangeModeEnum.Auto
            Ultra2DChart1.YAxisIncludeZero = False
        ElseIf String.Equals(metric, "VMAF", StringComparison.OrdinalIgnoreCase) Then
            Ultra2DChart1.YAxisRangeMode = Ultra2DChart.AxisRangeModeEnum.Fixed
            Ultra2DChart1.YAxisMinimum = 0
            Ultra2DChart1.YAxisMaximum = 100
        Else
            Ultra2DChart1.YAxisRangeMode = Ultra2DChart.AxisRangeModeEnum.Auto
        End If
    End Sub

    Private Sub 更新状态(metric As String, seriesData As Dictionary(Of String, 图表序列数据))
        If HtmlColorLabel1 Is Nothing OrElse HtmlColorLabel1.IsDisposed Then Exit Sub
        If seriesData Is Nothing OrElse seriesData.Count = 0 Then
            HtmlColorLabel1.Text = "暂无帧级数据"
            Exit Sub
        End If

        Dim scores = If(分数提供器?.Invoke(metric), New Dictionary(Of String, String)(StringComparer.CurrentCultureIgnoreCase))
        Dim parts As New List(Of String)
        Dim index = 0
        For Each entry In seriesData
            Dim scoreText As String = Nothing
            If Not scores.TryGetValue(entry.Key, scoreText) OrElse String.IsNullOrWhiteSpace(scoreText) Then
                scoreText = 格式化最后图表值(metric, entry.Value?.每帧数据)
            End If

            If Not String.IsNullOrWhiteSpace(scoreText) Then
                Dim color = 获取系列颜色(index)
                parts.Add($"<span style=""color:{颜色转Html(color)}"">{转义Html文本(scoreText)}</span>")
            End If
            index += 1
        Next

        HtmlColorLabel1.Text = If(parts.Count = 0, "暂无帧级数据", String.Join("    ", parts))
    End Sub

    Private Function 获取系列颜色(index As Integer) As Color
        Dim palette = If(界面主题_v6.当前为浅色模式, 浅色系列颜色表, 系列颜色表)
        Return palette(Math.Abs(index) Mod palette.Length)
    End Function

    Private Shared Function 颜色转Html(color As Color) As String
        Return $"#{color.R:X2}{color.G:X2}{color.B:X2}"
    End Function

    Private Shared Function 转义Html文本(text As String) As String
        Return System.Net.WebUtility.HtmlEncode(If(text, ""))
    End Function

    Private Shared Function 格式化最后图表值(metric As String, values As List(Of Double)) As String
        If values Is Nothing OrElse values.Count = 0 Then Return ""
        For i = values.Count - 1 To 0 Step -1
            Dim value = values(i)
            If Double.IsNaN(value) OrElse Double.IsInfinity(value) Then Continue For
            If String.Equals(metric, "SSIM", StringComparison.OrdinalIgnoreCase) Then
                Return value.ToString("0.00000000", CultureInfo.InvariantCulture)
            End If
            Return value.ToString("0.000", CultureInfo.InvariantCulture)
        Next
        Return ""
    End Function

    Private Function 获取当前指标() As String
        If MCB_指标选择 IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(MCB_指标选择.Text) Then Return MCB_指标选择.Text.Trim()
        If MCB_指标选择 IsNot Nothing AndAlso MCB_指标选择.SelectedItem IsNot Nothing Then Return MCB_指标选择.SelectedItem.ToString()
        Return "PSNR"
    End Function

    Private Shared Function 转换图表值(value As Double) As Double
        If Double.IsNaN(value) OrElse Double.IsInfinity(value) Then Return Double.NaN
        Return value
    End Function

End Class
