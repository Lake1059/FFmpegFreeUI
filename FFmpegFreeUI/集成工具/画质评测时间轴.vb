Imports System.Globalization
Imports System.IO
Imports System.Threading

' 以 ffprobe 的呈现时间排序。只保留紧凑的包索引，不保留画面或整段探测日志。
Friend NotInheritable Class 评测时间轴
    Private Structure 视频包
        Public 时间 As Long
        Public 时长 As Long
        Public 大小 As Long
        Public 关键帧 As Boolean
    End Structure

    Private ReadOnly 包 As New List(Of 视频包)
    Private ReadOnly 关键帧 As New List(Of Long)
    Private 缺时间 As Boolean
    Private 规则时间单位 As Integer
    Private Const 长组 As Long = 360000000L
    ' 连续评测只读已有索引，不能因命中缓存而改变定位方式或强制分窗。
    Private 缓存索引 As 评测时间轴
    Private ReadOnly 局部切点 As New Dictionary(Of Long, (起 As Long, 止 As Long))
    Public ReadOnly 帧率 As Double
    Public ReadOnly 路径 As String
    Public ReadOnly Property 开头 As Long
        Get
            Return 包(0).时间
        End Get
    End Property
    Public ReadOnly Property 数量 As Integer
        Get
            Return 包.Count
        End Get
    End Property
    Public Property 时长 As Long
    Public Property 图片 As Boolean
    Public Property 可抽样 As Boolean = True
    Public ReadOnly Property 仅元数据 As Boolean
        Get
            Return 包.Count = 0
        End Get
    End Property

    ' 仅用于图表横坐标及内存预算；不能用估算值选帧或限制解码帧数。
    Public Function 估算帧号(us As Long) As Integer
        If us = Long.MaxValue OrElse 帧率 <= 0 Then Return 0
        Return CInt(Math.Min(Integer.MaxValue, Math.Ceiling(us / 1000000.0 * 帧率)))
    End Function

    Friend Shared Function 连续评测(file As String, rate As Double, duration As Long, cached As 评测时间轴) As 评测时间轴
        Return New 评测时间轴(file, rate) With {
            .可抽样 = False, .缓存索引 = cached,
            .时长 = If(duration > 0, duration, If(cached Is Nothing, Long.MaxValue, cached.时长))}
    End Function

    Public Sub New(file As String, rate As Double)
        路径 = file
        帧率 = rate
    End Sub

    Public Shared Async Function 探测Async(file As String, rate As Double, probe As String, token As CancellationToken, progress As IProgress(Of Long)) As Task(Of 评测时间轴)
        Dim timeline As New 评测时间轴(file, rate)
        Dim limit = Math.Min(Integer.MaxValue, Math.Max(1L, CLng(My.Computer.Info.AvailablePhysicalMemory) \ 512L))
        Await 比特率可视化数据核心.逐包读取视频Async(file, probe,
            Sub(p)
                If timeline.数量 >= limit Then Throw New InvalidOperationException("可用内存不足，无法继续读取视频包索引")
                timeline.添加(p)
            End Sub, token, progress).ConfigureAwait(False)
        timeline.完成()
        Return timeline
    End Function

    Friend Sub 添加(p As 比特率可视化数据核心.包信息)
        If p Is Nothing Then
            缺时间 = True
            Return
        End If
        If p.用解码时间 Then 缺时间 = True
        包.Add(New 视频包 With {.时间 = CLng(p.时间秒 * 1000000), .大小 = p.字节数, .关键帧 = p.关键帧,
                             .时长 = If(Double.IsFinite(p.时长秒), CLng(p.时长秒 * 1000000), 0L)})
    End Sub

    Friend Sub 完成()
        图片 = 数量 <= 1 AndAlso 是图片扩展名(路径)
        If 图片 AndAlso 数量 = 0 Then 包.Add(New 视频包 With {.关键帧 = True})
        If 数量 = 0 Then Throw New InvalidDataException("无法取得视频包的呈现时间")
        包.Sort(Function(a, b) a.时间.CompareTo(b.时间))
        Dim tick = If(帧率 > 0, 1000000.0 / 帧率, 0.0)
        可抽样 = Not 缺时间 AndAlso tick > 0
        Dim bytes As Long = 0
        Dim matchUs = 可抽样, matchMs = 可抽样
        For i = 0 To 数量 - 1
            Dim stamp = 相对时间(i)
            ' 在已有的排序遍历中原位换成前缀和。区间查询只做两次二分。
            Dim row = 包(i)
            bytes += row.大小
            row.大小 = bytes
            包(i) = row
            If 包(i).关键帧 Then 关键帧.Add(stamp)
            ' 容许毫秒容器的舍入，但不依平均帧率猜测变帧率素材的帧号。
            Dim expected = i * tick
            If Math.Abs(stamp - expected) > Math.Min(0.25 * tick, 1500) Then 可抽样 = False
            ' 仅当公式逐帧精确还原全部索引（含时间基舍入）时，才可在滤镜内核对时戳。
            If matchUs AndAlso stamp <> Math.Round(expected, MidpointRounding.AwayFromZero) Then matchUs = False
            If matchMs AndAlso stamp <> 1000 * Math.Round(i * (tick / 1000), MidpointRounding.AwayFromZero) Then matchMs = False
        Next
        规则时间单位 = If(matchUs, 1, If(matchMs, 1000, 0))
        Dim last = 包.Last()
        时长 = 相对时间(数量 - 1) + If(last.时长 > 0, last.时长, CLng(tick))
        If 图片 Then 时长 = 1000000
        If 时长 <= 0 Then Throw New InvalidDataException("有效视频时长未知")
    End Sub

    Friend Function 索引时间表达式(first As Integer) As String
        If 规则时间单位 = 0 OrElse Not 可抽样 Then Return ""
        ' 绝对时间过大时，秒与微秒互转未必能保持整数精度，仍逐帧读取原始时间戳。
        If Math.Abs(CDbl(开头)) + 时长 >= 2.0 ^ 51 Then Return ""
        Dim stepSize = (1000000.0 / 帧率 / 规则时间单位).ToString("R", CultureInfo.InvariantCulture)
        Return FormattableString.Invariant($"{开头}+round((n+{first})*{stepSize})*{规则时间单位}")
    End Function

    Public Function 相对时间(index As Integer) As Long
        Return If(index >= 数量, 时长, 包(index).时间 - 开头)
    End Function

    Public Function 下界(stamp As Long) As Integer
        Dim left = 0, right = 数量
        While left < right
            Dim mid = left + (right - left) \ 2
            If 相对时间(mid) < stamp Then
                left = mid + 1
            Else
                right = mid
            End If
        End While
        Return left
    End Function

    Public Function 码率(startUs As Long, endUs As Long) As Double
        If 缓存索引 IsNot Nothing Then Return 缓存索引.码率(startUs, endUs)
        If 仅元数据 OrElse 缺时间 OrElse endUs <= startUs OrElse endUs > 时长 OrElse startUs < 0 Then Return Double.NaN
        Dim first = 下界(startUs), last = 下界(endUs) - 1
        If last < first Then Return Double.NaN
        Dim total = 包(last).大小 - If(first = 0, 0L, 包(first - 1).大小)
        Return If(total > 0, total * 8000000.0 / (endUs - startUs), Double.NaN)
    End Function

    Public Function 上个关键帧(stamp As Long) As Long
        Dim i = 关键帧.BinarySearch(stamp)
        If i < 0 Then i = (Not i) - 1
        Return If(i < 0, 0L, 关键帧(i))
    End Function

    Private Function 索引切点(stamp As Long, ByRef bounds As (起 As Long, 止 As Long)) As Boolean
        If 缓存索引 IsNot Nothing Then Return 缓存索引.索引切点(stamp, bounds)
        If 缺时间 OrElse stamp < 0 OrElse stamp >= 时长 Then Return False
        Dim i = 关键帧.BinarySearch(stamp)
        If i < 0 Then i = (Not i) - 1
        If i < 0 Then Return False
        bounds = (关键帧(i), If(i + 1 < 关键帧.Count, 关键帧(i + 1), 时长))
        Return True
    End Function

    Public Function 自动切点(stamp As Long, head As Boolean) As Long
        Dim bounds As (起 As Long, 止 As Long)
        If Not 索引切点(stamp, bounds) AndAlso Not 局部切点.TryGetValue(stamp, bounds) Then Return stamp
        If bounds.止 - bounds.起 >= 长组 Then Return stamp
        Return If(head, bounds.止, bounds.起)
    End Function

    ' 每次定位只为一个时间戳取证，不能把分别在片头、片尾读到的关键帧当成相邻帧。
    Friend Async Function 补查切点Async(probe As String, offset As Long, stamp As Long, token As CancellationToken) As Task(Of Boolean)
        Dim bounds As (起 As Long, 止 As Long)
        If stamp >= 时长 OrElse 索引切点(stamp, bounds) OrElse 局部切点.ContainsKey(stamp) Then Return True
        Dim seek = stamp
        ' read_intervals 的右端不包含该时刻。给恰好 360 秒的关键帧留出余量，读到边界仍立即停止。
        Dim stopAt = ((offset + stamp + 长组 + 1000000L) / 1000000.0).ToString("0.######", CultureInfo.InvariantCulture)
        Do
            token.ThrowIfCancellationRequested()
            Dim start = ((offset + seek) / 1000000.0).ToString("0.######", CultureInfo.InvariantCulture)
            Dim scan As New 切点范围(stamp, offset)
            Await 比特率可视化数据核心.执行逐行探测Async(
                {"-v", "error", "-select_streams", "v:0", "-read_intervals", $"{start}%{stopAt}",
                 "-show_entries", "packet=pts_time,dts_time,flags", "-of", "compact=p=0:nk=1", 路径},
                AddressOf scan.读取, token, Nothing, Nothing, probe, Function() scan.结束).ConfigureAwait(False)
            If scan.取范围(时长, bounds) Then
                局部切点(stamp) = bounds
                Return True
            End If
            ' 索引定位过晚或没有返回包时，最多向前补查一次。
            If seek <> stamp OrElse seek <= 0 OrElse Not scan.缺前帧 Then Return False
            seek = Math.Max(0L, stamp - 长组)
        Loop
    End Function

    Friend NotInheritable Class 切点范围
        Private ReadOnly 切点, 偏移 As Long
        Private 前帧, 后帧, 最后时间 As Long
        Private 有前帧, 有后帧, 已够长, 异常 As Boolean

        Friend Sub New(stamp As Long, offset As Long)
            切点 = stamp
            偏移 = offset
            最后时间 = Long.MinValue
        End Sub

        Friend ReadOnly Property 缺前帧 As Boolean
            Get
                Return Not 有前帧 AndAlso Not 异常
            End Get
        End Property

        Friend ReadOnly Property 结束 As Boolean
            Get
                Return 有后帧 OrElse 已够长 OrElse 异常
            End Get
        End Property

        Friend Sub 读取(line As String)
            Dim a = line.IndexOf("|"c)
            If a < 1 Then Return
            Dim b = line.IndexOf("|"c, a + 1)
            If b < 0 OrElse b + 1 >= line.Length Then Return
            Dim key = line(b + 1) = "K"c
            Dim pts As Double
            If Not Double.TryParse(line.AsSpan(0, a), NumberStyles.Float, CultureInfo.InvariantCulture, pts) OrElse Not Double.IsFinite(pts) Then
                If key Then 异常 = True
                Return
            End If
            Dim us = CLng(pts * 1000000) - 偏移
            最后时间 = Math.Max(最后时间, us)
            If key Then
                If us <= 切点 Then
                    If 有前帧 AndAlso us < 前帧 Then 异常 = True
                    前帧 = us
                    有前帧 = True
                Else
                    后帧 = us
                    有后帧 = True
                End If
            End If
            ' B 帧的 PTS 可能提前越过边界，等解码时间也越过才提前结束。
            If 有前帧 AndAlso us >= Math.Max(切点, 前帧 + 长组) Then
                Dim dts As Double
                If Double.TryParse(line.AsSpan(a + 1, b - a - 1), NumberStyles.Float, CultureInfo.InvariantCulture, dts) AndAlso Double.IsFinite(dts) Then
                    已够长 = CLng(dts * 1000000) - 偏移 >= Math.Max(切点, 前帧 + 长组)
                End If
            End If
        End Sub

        Friend Function 取范围(duration As Long, ByRef bounds As (起 As Long, 止 As Long)) As Boolean
            If 异常 OrElse Not 有前帧 Then Return False
            If 已够长 Then
                bounds = (前帧, 前帧 + 长组)
            ElseIf 有后帧 Then
                bounds = (前帧, 后帧)
            ElseIf duration > 切点 AndAlso duration <= 切点 + 长组 AndAlso 最后时间 >= 切点 Then
                bounds = (前帧, duration)
            ElseIf 最后时间 - 前帧 >= 长组 AndAlso 最后时间 >= 切点 Then
                bounds = (前帧, 最后时间)
            Else
                Return False
            End If
            Return True
        End Function
    End Class

    Public Shared Function 公共区间(inputs As IEnumerable(Of 评测时间轴), first As Long?, last As Long?, edges As Boolean) As (StartUs As Long, EndUs As Long)
        Dim source = inputs.First()
        If source.图片 Then Return (0L, source.时长)
        Dim startUs = first.GetValueOrDefault(), endUs = Math.Min(last.GetValueOrDefault(Long.MaxValue), inputs.Min(Function(t) t.时长))
        If edges AndAlso source.时长 >= 1800000000L Then
            If Not first.HasValue Then startUs = inputs.Max(Function(t) t.自动切点(300000000L, True))
            If Not last.HasValue Then endUs = Math.Min(endUs, inputs.Min(Function(t) t.自动切点(source.时长 - 300000000L, False)))
        End If
        If endUs <= startUs OrElse (Not source.仅元数据 AndAlso source.下界(endUs) <= source.下界(startUs)) Then Throw New InvalidDataException("片头与片尾之间没有可评测的公共画面")
        Return (startUs, endUs)
    End Function
End Class
