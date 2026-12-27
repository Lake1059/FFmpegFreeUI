Imports System.ComponentModel
Imports System.Runtime.InteropServices

Friend NotInheritable Class 物理核心_v6
    ' SYSTEM_CPU_SET_INFORMATION 是变长记录；同组同 CoreIndex 的线程属于同一物理核心。
    <StructLayout(LayoutKind.Sequential)>
    Private Structure CpuSetHeader
        Public Size As Integer
        Public Kind As Integer
        Public Id As UInteger
        Public Group As UShort
        Public LogicalIndex As Byte
        Public CoreIndex As Byte
    End Structure

    <DllImport("kernel32.dll", SetLastError:=True)>
    Private Shared Function GetSystemCpuSetInformation(buffer As IntPtr, length As Integer, ByRef required As Integer, process As IntPtr, flags As UInteger) As Boolean
    End Function

    <DllImport("kernel32.dll", SetLastError:=True)>
    Private Shared Function SetProcessDefaultCpuSets(process As IntPtr, ids As UInteger(), count As Integer) As Boolean
    End Function

    Private Shared ReadOnly 核心 As CpuSetHeader()() = 枚举核心()
    Private Shared ReadOnly 单组 As Boolean = 核心.All(Function(group) group(0).Group = 0)
    Public Shared ReadOnly Property 数量 As Integer = 核心.Length

    Private Shared Function 枚举核心() As CpuSetHeader()()
        Dim size As Integer
        GetSystemCpuSetInformation(IntPtr.Zero, 0, size, IntPtr.Zero, 0)
        If size <= 0 Then Return Array.Empty(Of CpuSetHeader())()
        Dim buffer = Marshal.AllocHGlobal(size)
        Try
            Dim used As Integer
            If Not GetSystemCpuSetInformation(buffer, size, used, IntPtr.Zero, 0) Then Return Array.Empty(Of CpuSetHeader())()
            Dim records As New List(Of CpuSetHeader)
            Dim offset = 0
            While offset <= used - Marshal.SizeOf(Of CpuSetHeader)()
                Dim item = Marshal.PtrToStructure(Of CpuSetHeader)(buffer + offset)
                If item.Size < Marshal.SizeOf(Of CpuSetHeader)() OrElse item.Size > used - offset Then Exit While
                If item.Kind = 0 Then records.Add(item)
                offset += item.Size
            End While
            Return records.OrderBy(Function(x) x.Group).ThenBy(Function(x) x.CoreIndex).
                GroupBy(Function(x) (x.Group, x.CoreIndex)).Select(Function(g) g.ToArray()).ToArray()
        Finally
            Marshal.FreeHGlobal(buffer)
        End Try
    End Function

    ' 监控器按处理器组顺序连续排列逻辑线程，不按每组固定 64 个编号。
    Public Shared Function 获取监控分组() As Integer()
        Return 核心.SelectMany(Function(group, index) group.Select(Function(t) (t.Group, t.LogicalIndex, 物理编号:=index))).
            OrderBy(Function(t) t.Group).ThenBy(Function(t) t.LogicalIndex).Select(Function(t) t.物理编号).ToArray()
    End Function

    Public Shared Sub 应用(target As Process, selected As Integer())
        Dim threads = selected.Where(Function(i) i >= 0 AndAlso i < 数量).SelectMany(Function(i) 核心(i)).ToArray()
        If threads.Length = 0 Then Return
        If 单组 AndAlso IntPtr.Size = 8 Then
            Dim mask As Long = 0
            For Each item In threads
                mask = mask Or (1L << item.LogicalIndex)
            Next
            target.ProcessorAffinity = New IntPtr(mask)
        Else
            ' 多处理器组不能共用一个指针宽度的掩码。
            Dim ids = threads.Select(Function(x) x.Id).ToArray()
            If Not SetProcessDefaultCpuSets(target.Handle, ids, ids.Length) Then Throw New Win32Exception(Marshal.GetLastWin32Error())
        End If
    End Sub
End Class
