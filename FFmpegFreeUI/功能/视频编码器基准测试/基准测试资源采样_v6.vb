Imports System.ComponentModel
Imports System.Runtime.InteropServices
Imports System.Threading

Friend NotInheritable Class 基准测试资源采样_v6
    Friend CPU As 占用统计
    Friend RAM As 占用统计
    Friend GPU As 占用统计

    Friend Async Function 采样Async(进程 As Process, 停止信号 As CancellationToken) As Task(Of 基准测试资源采样_v6)
        Dim 上次CPU时间 As TimeSpan? = Nothing
        Dim 上次采样时间 As Long
        Dim 首次采样 = True
        Using GPU计数器 As New 进程GPU计数器(进程.Id),
              定时器 As New PeriodicTimer(TimeSpan.FromMilliseconds(500))
            Try
                Do
                    If 停止信号.IsCancellationRequested Then Exit Do
                    进程.Refresh()
                    Try
                        Dim CPU时间 = 进程.TotalProcessorTime
                        Dim 采样时间 = Stopwatch.GetTimestamp()
                        If 上次CPU时间.HasValue Then
                            Dim 间隔 = Stopwatch.GetElapsedTime(上次采样时间, 采样时间).TotalSeconds
                            If 间隔 > 0 Then
                                Dim 占用 = (CPU时间 - 上次CPU时间.Value).TotalSeconds / (间隔 * Environment.ProcessorCount) * 100
                                CPU.添加(Math.Clamp(占用, 0, 100))
                            End If
                        End If
                        上次CPU时间 = CPU时间
                        上次采样时间 = 采样时间
                    Catch ex As Exception When TypeOf ex Is InvalidOperationException OrElse TypeOf ex Is Win32Exception
                        上次CPU时间 = Nothing
                    End Try
                    Try
                        Dim 工作集 = 进程.WorkingSet64
                        If 工作集 > 0 Then RAM.添加(工作集)
                    Catch ex As Exception When TypeOf ex Is InvalidOperationException OrElse TypeOf ex Is Win32Exception
                        ' 进程可能已退出，不把缺失的工作集记为零。
                    End Try
                    Dim GPU占用 = GPU计数器.读取占用()
                    ' 速率计数器需要两个时间点，第一次读取仅建立基线。
                    If Not 首次采样 AndAlso GPU占用.HasValue Then GPU.添加(GPU占用.Value)
                    首次采样 = False
                Loop While Await 定时器.WaitForNextTickAsync(停止信号).ConfigureAwait(False)
            Catch ex As OperationCanceledException When 停止信号.IsCancellationRequested
            End Try
        End Using
        Return Me
    End Function

    Friend Structure 占用统计
        Private 样本数 As Integer
        Private 合计 As Double
        Friend 最低值 As Double
        Friend 最高值 As Double

        Friend ReadOnly Property 综合占用 As Double?
            Get
                If 样本数 = 0 Then Return Nothing
                Return 合计 / 样本数
            End Get
        End Property

        Friend Sub 添加(值 As Double)
            最低值 = If(样本数 = 0, 值, Math.Min(最低值, 值))
            最高值 = If(样本数 = 0, 值, Math.Max(最高值, 值))
            合计 += 值
            样本数 += 1
        End Sub
    End Structure

    Private NotInheritable Class 进程GPU计数器
        Implements IDisposable

        Private Const PDH_FMT_DOUBLE As UInteger = &H200UI
        Private Const PDH_MORE_DATA As UInteger = &H800007D2UI
        Private ReadOnly 实例前缀 As String
        Private 查询 As IntPtr
        Private 计数器 As IntPtr

        Friend Sub New(进程ID As Integer)
            实例前缀 = $"pid_{进程ID}_"
            ' 使用英文计数器路径，以兼容不同语言的 Windows。
            If PdhOpenQuery(Nothing, UIntPtr.Zero, 查询) <> 0UI Then Return
            If PdhAddEnglishCounter(查询, "\GPU Engine(*)\Utilization Percentage", UIntPtr.Zero, 计数器) <> 0UI Then Dispose()
        End Sub

        Friend Function 读取占用() As Double?
            If 计数器 = IntPtr.Zero OrElse PdhCollectQueryData(查询) <> 0UI Then Return Nothing
            Dim 缓冲区大小 As UInteger
            Dim 实例数 As UInteger
            If PdhGetFormattedCounterArray(计数器, PDH_FMT_DOUBLE, 缓冲区大小, 实例数, IntPtr.Zero) <> PDH_MORE_DATA Then Return Nothing

            Dim 缓冲区 = Marshal.AllocHGlobal(CInt(缓冲区大小))
            Try
                If PdhGetFormattedCounterArray(计数器, PDH_FMT_DOUBLE, 缓冲区大小, 实例数, 缓冲区) <> 0UI Then Return Nothing
                Dim 实例大小 = Marshal.SizeOf(Of 计数器实例)()
                Dim 有效实例 = False
                Dim 匹配进程 = False
                Dim 最高引擎占用 As Double? = Nothing
                For i As Integer = 0 To CInt(实例数) - 1
                    Dim 项 = Marshal.PtrToStructure(Of 计数器实例)(IntPtr.Add(缓冲区, i * 实例大小))
                    Dim 匹配 = Marshal.PtrToStringUni(项.名称)?.StartsWith(实例前缀, StringComparison.Ordinal) = True
                    If 匹配 Then 匹配进程 = True
                    ' PDH_CSTATUS_VALID_DATA (0) 和 PDH_CSTATUS_NEW_DATA (1)。
                    If 项.数据.状态 > 1UI OrElse Not Double.IsFinite(项.数据.值) Then Continue For
                    有效实例 = True
                    If Not 匹配 Then Continue For
                    ' 并行引擎不能相加；以该进程最忙的引擎作为 GPU 占用。
                    最高引擎占用 = Math.Max(最高引擎占用.GetValueOrDefault(), Math.Clamp(项.数据.值, 0, 100))
                Next
                If 有效实例 AndAlso Not 匹配进程 Then Return 0.0
                Return 最高引擎占用
            Finally
                Marshal.FreeHGlobal(缓冲区)
            End Try
        End Function

        Public Sub Dispose() Implements IDisposable.Dispose
            If 查询 = IntPtr.Zero Then Return
            PdhCloseQuery(查询)
            查询 = IntPtr.Zero
            计数器 = IntPtr.Zero
        End Sub

        <StructLayout(LayoutKind.Sequential)>
        Private Structure 计数器数据
            Public 状态 As UInteger
            Public 值 As Double
        End Structure

        <StructLayout(LayoutKind.Sequential)>
        Private Structure 计数器实例
            Public 名称 As IntPtr
            Public 数据 As 计数器数据
        End Structure

        <DllImport("pdh.dll", CharSet:=CharSet.Unicode)>
        Private Shared Function PdhOpenQuery(数据源 As String, 用户数据 As UIntPtr, ByRef 查询 As IntPtr) As UInteger
        End Function

        <DllImport("pdh.dll", CharSet:=CharSet.Unicode)>
        Private Shared Function PdhAddEnglishCounter(查询 As IntPtr, 路径 As String, 用户数据 As UIntPtr, ByRef 计数器 As IntPtr) As UInteger
        End Function

        <DllImport("pdh.dll")>
        Private Shared Function PdhCollectQueryData(查询 As IntPtr) As UInteger
        End Function

        <DllImport("pdh.dll", CharSet:=CharSet.Unicode)>
        Private Shared Function PdhGetFormattedCounterArray(计数器 As IntPtr, 格式 As UInteger, ByRef 缓冲区大小 As UInteger,
                                                            ByRef 实例数 As UInteger, 缓冲区 As IntPtr) As UInteger
        End Function

        <DllImport("pdh.dll")>
        Private Shared Function PdhCloseQuery(查询 As IntPtr) As UInteger
        End Function
    End Class
End Class
