Imports System.Globalization
Imports System.IO

' 本模块只处理未舍入、未经图表限幅的原始值。帧号相对于有效区间的第一帧。
Friend Module 画质评测统计
    Friend Enum 指标类型
        PSNR
        SSIM
        VMAF
        XPSNR
    End Enum

    Friend Structure 帧成绩
        Public 帧号 As Integer
        Public 值 As Double
        Public U As Double
        Public V As Double
        Public 有色度 As Boolean

        Public ReadOnly Property 分数 As Double
            Get
                Return If(有色度, (4 * 值 + U + V) / 6, 值)
            End Get
        End Property
    End Structure

    Friend Structure 统计结果
        Public 分数 As Double
        Public 误差 As Double?
        Public 全量 As Boolean
        Public 坏帧占比 As Double

        Public ReadOnly Property 坏帧过多 As Boolean
            Get
                Return 坏帧占比 > 0.3
            End Get
        End Property

        Public Function 可以停止(upper As Double) As Boolean
            Return 坏帧过多 OrElse 全量 OrElse (误差.HasValue AndAlso 误差.Value > 0 AndAlso 误差.Value < upper)
        End Function
    End Structure

    Private ReadOnly 文化 As CultureInfo = CultureInfo.InvariantCulture

    Private Function 数位(value As Double) As Integer
        Return If(value = 0, 0, CInt(Math.Floor(Math.Log10(Math.Abs(value)))))
    End Function

    Friend Function 取有效位(value As Double, digits As Integer, Optional 最多小数 As Integer = 5) As String
        If Double.IsPositiveInfinity(value) Then Return "∞"
        If Not Double.IsFinite(value) Then Return "不可用"
        Dim places = Math.Min(最多小数, digits - 1 - 数位(value))
        If places < 0 Then
            Dim unit = Math.Pow(10, -places)
            Return (Math.Round(value / unit, MidpointRounding.AwayFromZero) * unit).ToString("F0", 文化)
        End If
        Dim rounded = Math.Round(value, places, MidpointRounding.AwayFromZero)
        If rounded = 0 Then Return 0.0.ToString("F" & places, 文化)
        places = Math.Clamp(digits - 1 - 数位(rounded), 0, places)
        Return rounded.ToString("F" & places, 文化)
    End Function

    Friend Function 阈值文本(value As Double) As String
        If value = 0 Then Return "0"
        Dim places = 1 - 数位(value)
        If places >= 0 AndAlso places <= 15 Then
            Return Math.Round(value, places, MidpointRounding.AwayFromZero).ToString("0.###############", 文化)
        End If
        If places < 0 Then
            Dim stepSize = Math.Pow(10, -places)
            value = Math.Round(value / stepSize, MidpointRounding.AwayFromZero) * stepSize
        End If
        Return value.ToString("G2", 文化)
    End Function

    Friend Function 成绩文本(value As Double, Optional half As Double? = Nothing) As String
        If Not half.HasValue OrElse Not Double.IsFinite(value) OrElse Not Double.IsFinite(half.Value) OrElse
           half.Value <= 0 OrElse half.Value < Math.Pow(10, -4 + 数位(value)) Then Return 取有效位(value, 5)
        Dim errorText = 取有效位(half.Value, 2)
        If errorText.Contains("."c) Then errorText = errorText.TrimEnd("0"c).TrimEnd("."c)
        If errorText = "0" Then Return 取有效位(value, 5)
        Dim places = If(errorText.Contains("."c), errorText.Length - 1 - errorText.IndexOf("."c), 0)
        Return Math.Round(value, places, MidpointRounding.AwayFromZero).ToString("F" & places, 文化) & " ± " & errorText
    End Function

    Friend Function 是图片扩展名(file As String) As Boolean
        Dim ext = Path.GetExtension(file).ToLowerInvariant()
        Return {".png", ".jpg", ".jpeg", ".webp", ".bmp", ".avif", ".tif", ".tiff", ".heif", ".heic", ".gif", ".jxl", ".exr", ".jp2", ".j2k", ".ppm", ".pgm", ".tga", ".dpx", ".qoi", ".ico"}.Contains(ext)
    End Function

    Friend Function 大小文本(value As Double, image As Boolean) As String
        If Not Double.IsFinite(value) OrElse value < 0 Then Return "不可用"
        Dim units = If(image, {"B", "KiB", "MiB", "GiB", "TiB"}, {"bit/s", "kbit/s", "Mbit/s", "Gbit/s", "Tbit/s"})
        Dim stepSize = If(image, 1024, 1000)
        Dim i = 0
        While value >= stepSize AndAlso i < units.Length - 1
            value /= stepSize
            i += 1
        End While
        Return 取有效位(value, 5) & " " & units(i)
    End Function

    ' 各项共享固定的层和层内随机顺序，仅推进各自的抽样深度。短层在末轮自动取完。
    Friend NotInheritable Class 分层帧表
        Public ReadOnly 层宽 As Integer
        Public ReadOnly 总帧数 As Integer
        Private ReadOnly 顺序 As Integer()
        Private 首轮目标 As Integer()

        Public Sub New(count As Integer, fps As Double, vmafGoal As Double, seed As Integer)
            总帧数 = count
            Dim width = Math.Max(2, CInt(Math.Min(2 * fps, Math.Sqrt(count) * 0.1 * Math.Min(2, vmafGoal / 0.1))))
            ' 末层不能只剩一个未覆盖样本。长度为 1 的层直接视为普查。
            层宽 = width
            顺序 = Enumerable.Range(0, count).ToArray()
            Dim rng As New Random(seed)
            For offset = 0 To count - 1 Step width
                For i = Math.Min(count, offset + width) - 1 To offset + 1 Step -1
                    Dim j = rng.Next(offset, i + 1)
                    Dim tmp = 顺序(i)
                    顺序(i) = 顺序(j)
                    顺序(j) = tmp
                Next
            Next
        End Sub

        Public Function 新增目标(previous As Integer, depth As Integer) As Integer()
            ' 不同组共用同一份只读首轮目标。层与层不交叉，只需对本层抽出的帧排序。
            If previous = 0 AndAlso depth = 2 AndAlso 首轮目标 IsNot Nothing Then Return 首轮目标
            Dim perLayer = Math.Min(depth, 层宽) - previous
            If perLayer <= 0 Then Return Array.Empty(Of Integer)()
            Dim tail = Math.Max(0, Math.Min(depth, 总帧数 Mod 层宽) - previous)
            Dim result((总帧数 \ 层宽) * perLayer + tail - 1) As Integer
            Dim pos = 0
            For offset = 0 To 总帧数 - 1 Step 层宽
                Dim count = Math.Min(perLayer, 总帧数 - offset - previous)
                If count <= 0 Then Exit For
                Array.Copy(顺序, offset + previous, result, pos, count)
                If count > 1 Then Array.Sort(result, pos, count)
                pos += count
            Next
            If previous = 0 AndAlso depth = 2 Then 首轮目标 = result
            Return result
        End Function

        Public Function 补样深度(depth As Integer, half As Double?, goal As Double) As Integer
            If Not half.HasValue OrElse Not Double.IsFinite(half.Value) OrElse half.Value <= 0 Then Return Math.Min(层宽, depth * 2)
            Dim inverse = 1.0 / 层宽 + (0.85 * goal / half.Value) ^ 2 * (1.0 / depth - 1.0 / 层宽)
            Return Math.Min(层宽, Math.Max(depth + 1, CInt(Math.Ceiling(1 / inverse))))
        End Function
    End Class

    ' 用误差域中的一维或三维值做全局汇总。XPSNR 三通道共用同一批帧和截尾权重。
    Private Structure 误差向量
        Public Y, U, V As Double

        Public Sub 累加(sample As 误差向量, weight As Double)
            Y += sample.Y * weight
            U += sample.U * weight
            V += sample.V * weight
        End Sub
    End Structure

    Private Function 转换(row As 帧成绩, metric As 指标类型, pool As String) As 误差向量
        Select Case metric
            Case 指标类型.PSNR
                Return New 误差向量 With {.Y = 10.0 ^ (-row.值 / 10)}
            Case 指标类型.XPSNR
                Return New 误差向量 With {.Y = 10.0 ^ (-row.值 / 20), .U = 10.0 ^ (-row.U / 20), .V = 10.0 ^ (-row.V / 20)}
            Case 指标类型.VMAF
                If pool = "harmonic_mean" Then Return New 误差向量 With {.Y = 1 / (1 + row.值)}
        End Select
        Return New 误差向量 With {.Y = row.值}
    End Function

    Private Function 转分数(avg As 误差向量, metric As 指标类型, color As Boolean, pool As String) As Double
        Select Case metric
            Case 指标类型.PSNR
                Return -10 * Math.Log10(avg.Y)
            Case 指标类型.XPSNR
                Dim y = -20 * Math.Log10(avg.Y)
                If Not color Then Return y
                Return (4 * y - 20 * Math.Log10(avg.U) - 20 * Math.Log10(avg.V)) / 6
            Case 指标类型.VMAF
                If pool = "harmonic_mean" Then Return 1 / avg.Y - 1
        End Select
        Return avg.Y
    End Function

    ' 对同帧联合线性化后再算层内方差，保留亮度与色度的协方差。
    Private Function 线性值(x As 误差向量, avg As 误差向量, metric As 指标类型, color As Boolean) As Double
        Select Case metric
            Case 指标类型.PSNR
                Return -10 / Math.Log(10) * x.Y / avg.Y
            Case 指标类型.XPSNR
                Dim ratio = x.Y / avg.Y
                If color Then ratio = (4 * ratio + x.U / avg.U + x.V / avg.V) / 6
                Return -20 / Math.Log(10) * ratio
        End Select
        Return x.Y
    End Function

    Private Structure 层方差
        Public 数量 As Integer
        Public 均值, 平方和 As Double
        Public Sub 添加(x As Double)
            数量 += 1
            Dim delta = x - 均值
            均值 += delta / 数量
            平方和 += delta * (x - 均值)
        End Sub
    End Structure

    Friend Const 坏帧过多提示 As String = "坏帧过多"

    Friend Function 应剔除异常帧(enabled As Boolean, image As Boolean, duration As Long) As Boolean
        Return enabled AndAlso Not image AndAlso duration <> Long.MaxValue AndAlso duration >= 600000000L
    End Function

    Private Function 坏帧阈值(metric As 指标类型) As Double
        Select Case metric
            Case 指标类型.PSNR, 指标类型.XPSNR
                Return 20
            Case 指标类型.SSIM
                Return 0.5
            Case 指标类型.VMAF
                Return 30
            Case Else
                Throw New ArgumentOutOfRangeException(NameOf(metric))
        End Select
    End Function

    ' 按剔除前的总权重统计。末层可能更短，先合并分子，再除一次，避免 30% 边界累加误差。
    Private Function 计算坏帧占比(rows As List(Of 帧成绩), population As Integer, width As Integer, depth As Integer, threshold As Double) As Double
        Dim census = rows.Count = population
        Dim tail = If(census, 0, population Mod width), fullBad = 0, tailBad = 0
        For Each row In rows
            Dim score = row.分数
            If score >= threshold Then Continue For
            If Double.IsNaN(score) Then Throw New InvalidDataException("指标帧数据缺失")
            ' 全量模式可设置 SubSample，原帧号不一定连续。
            If census OrElse row.帧号 < population - tail Then
                fullBad += 1
            Else
                tailBad += 1
            End If
        Next
        If census Then Return fullBad / population
        Dim k = Math.Min(width, depth), tailK = Math.Max(1, Math.Min(tail, depth))
        Dim weighted = CDec(fullBad) * width * tailK + CDec(tailBad) * tail * k
        Return CDbl(weighted / (CDec(population) * k * tailK))
    End Function

    Friend Function 汇总成绩(rows As List(Of 帧成绩), metric As 指标类型, population As Integer, width As Integer,
                         depth As Integer, trim As Boolean, pool As String) As 统计结果
        If rows.Count = 0 OrElse rows.Count > population Then Throw New InvalidDataException("计分帧数异常")
        Dim census = rows.Count = population
        Dim threshold = If(trim, 坏帧阈值(metric), Double.NegativeInfinity)
        Dim result As New 统计结果 With {.分数 = Double.NaN, .全量 = census}
        If trim Then
            result.坏帧占比 = 计算坏帧占比(rows, population, width, depth, threshold)
            If result.坏帧过多 Then Return result
        End If
        Dim sorted = rows.ToArray()
        Dim cut = If(trim, population \ 20, 0)
        If cut > 0 OrElse result.坏帧占比 > 0 OrElse pool = "min" Then Array.Sort(sorted, Function(a, b) a.分数.CompareTo(b.分数))
        ' 最高 5% 按原区间总权重计算。低端只剔除严格低于本项阈值的帧，XPSNR 按加权帧分判断。
        Dim upper = population - cut
        Dim usable = upper - population * result.坏帧占比
        Dim mass As Double = 0
        Dim avg As New 误差向量()
        Dim low = -1, high = -1
        Dim color = sorted(0).有色度
        For i = 0 To sorted.Length - 1
            Dim row = sorted(i)
            If Double.IsNaN(row.分数) OrElse row.有色度 <> color Then Throw New InvalidDataException("指标帧数据缺失")
            Dim weight = 1.0
            If Not census Then
                Dim length = Math.Min(width, population - (row.帧号 \ width) * width)
                weight = length / Math.Min(length, depth)
            End If
            Dim used = If(row.分数 < threshold, 0.0, Math.Min(mass + weight, upper) - mass)
            If used > 0.0000001 Then
                If low < 0 Then low = i
                high = i
                avg.累加(转换(row, metric, pool), used / usable)
            End If
            mass += weight
        Next
        If Math.Abs(mass - population) > 0.001 Then Throw New InvalidDataException("分层样本权重与有效帧数不符")
        If low < 0 Then Throw New InvalidDataException("剔除后无有效计分帧")
        result.分数 = If(pool = "min", sorted(low).分数, 转分数(avg, metric, color, pool))
        If census OrElse Not Double.IsFinite(result.分数) Then Return result
        Dim groups((population - 1) \ width) As 层方差
        ' 被剔除的低分帧残差为零，仍计入原抽中数和有限总体校正。上端按截尾边界线性化。
        ' 有低分帧时按有效权重的比率估计居中，PSNR 和 XPSNR 仍在各自的误差域计算。
        Dim center = If(low > 0, 线性值(avg, avg, metric, color), 0.0)
        For i = 0 To sorted.Length - 1
            Dim value = 0.0
            If i >= low Then
                Dim x = 转换(sorted(Math.Min(i, high)), metric, pool)
                value = 线性值(x, avg, metric, color) - center
            End If
            groups(sorted(i).帧号 \ width).添加(value)
        Next
        Dim variance As Double = 0
        For i = 0 To groups.Length - 1
            Dim length = Math.Min(width, population - i * width)
            Dim k = groups(i).数量
            If k = length Then Continue For
            If k < 2 Then Return result
            variance += CDbl(length) * (length - k) * groups(i).平方和 / (k * (k - 1.0))
        Next
        ' 零方差可能只是首轮没有观察到变化，不能提前宣称误差为零。
        If variance > 0 AndAlso Double.IsFinite(variance) Then result.误差 = 2 * Math.Sqrt(variance) / usable
        Return result
    End Function
End Module
