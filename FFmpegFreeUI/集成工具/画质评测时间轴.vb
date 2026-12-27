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

    Public Sub 添加切点关键帧(stamp As Long)
        Dim index = 关键帧.BinarySearch(stamp)
        If index < 0 Then 关键帧.Insert(Not index, stamp)
    End Sub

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
        For i = 0 To 数量 - 1
            Dim stamp = 相对时间(i)
            If 包(i).关键帧 Then 关键帧.Add(stamp)
            ' 容许毫秒容器的舍入，但不依平均帧率猜测变帧率素材的帧号。
            If Math.Abs(stamp - i * tick) > Math.Min(0.25 * tick, 1500) Then 可抽样 = False
        Next
        Dim last = 包.Last()
        时长 = 相对时间(数量 - 1) + If(last.时长 > 0, last.时长, CLng(tick))
        If 图片 Then 时长 = 1000000
        If 时长 <= 0 Then Throw New InvalidDataException("有效视频时长未知")
    End Sub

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
        If 缺时间 OrElse endUs <= startUs Then Return Double.NaN
        Dim total As Long = 0
        For i = 下界(startUs) To 下界(endUs) - 1
            total += 包(i).大小
        Next
        Return total * 8000000.0 / (endUs - startUs)
    End Function

    Public Function 上个关键帧(stamp As Long) As Long
        Dim i = 关键帧.BinarySearch(stamp)
        If i < 0 Then i = (Not i) - 1
        Return If(i < 0, 0L, 关键帧(i))
    End Function

    Public Function 自动切点(stamp As Long, head As Boolean) As Long
        Dim i = 关键帧.BinarySearch(stamp)
        If i < 0 Then i = (Not i) - 1
        If i < 0 Then Return stamp
        Dim tail = If(i + 1 < 关键帧.Count, 关键帧(i + 1), 时长)
        If tail - 关键帧(i) >= 360000000 Then Return stamp
        Return If(head, tail, 关键帧(i))
    End Function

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
