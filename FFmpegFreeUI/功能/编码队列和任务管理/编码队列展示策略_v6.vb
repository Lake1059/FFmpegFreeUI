Imports System.IO
Imports LakeUI

Public Interface I编码队列展示策略_v6
    Sub 应用(task As 编码任务_v6, item As UltraDetailListView.ListItem)
End Interface

Public Class 旧版兼容编码队列展示策略_v6
    Implements I编码队列展示策略_v6

    Private Shared ReadOnly 预估大小警告色 As Color = Color.FromArgb(224, 198, 180, 72)

    Private ReadOnly 提交查询 As Action(Of 完成文件查询)

    Public Sub New()
    End Sub

    Friend Sub New(提交查询 As Action(Of 完成文件查询))
        Me.提交查询 = 提交查询
    End Sub

    Public Sub 应用(task As 编码任务_v6, item As UltraDetailListView.ListItem) Implements I编码队列展示策略_v6.应用
        If task Is Nothing OrElse item Is Nothing Then Exit Sub
        确保子项数量(item, 8)

        item.SubItems(0).Text = If(String.IsNullOrWhiteSpace(task.任务名称), Path.GetFileName(task.输入文件), task.任务名称)
        item.SubItems(1).Text = 状态文本(task.状态)
        item.SubItems(2).Text = task.进度.进度文本
        item.SubItems(3).Text = task.进度.效率文本
        item.SubItems(4).Text = task.进度.输出大小文本
        item.SubItems(5).Text = task.进度.质量文本
        item.SubItems(6).Text = task.进度.比特率文本
        item.SubItems(7).Text = 默认时间文本(task)
        If task.恢复进程仍在运行 Then
            item.SubItems(2).Text = ""
            item.SubItems(3).Text = ""
            item.SubItems(4).Text = If(task.恢复输出大小KB > 0, 编码进度_v6.格式化大小KB(task.恢复输出大小KB) & " 断开", "断开")
            item.SubItems(5).Text = ""
            item.SubItems(6).Text = ""
            item.SubItems(7).Text = 编码进度_v6.格式化秒(task.总耗时.TotalSeconds) & " 断开"
        End If

        If task.状态 <> 编码任务状态_v6.已完成 Then item.SubItems(4).Tag = Nothing
        Dim rowColor = 状态颜色(task.状态)
        设置整行颜色(item, rowColor)

        Select Case task.状态
            Case 编码任务状态_v6.正在处理, 编码任务状态_v6.已暂停
                设置进行中大小颜色(task, item)

            Case 编码任务状态_v6.已完成
                item.SubItems(2).Text = "100%"
                设置完成输出大小(task, item)
                item.SubItems(5).Text = ""
                item.SubItems(7).Text = "耗时 " & 格式化旧版耗时(task.总耗时)

            Case 编码任务状态_v6.已停止, 编码任务状态_v6.错误
                item.SubItems(5).Text = ""
        End Select

        应用底部日志行(task, item)
    End Sub

    Private Shared Sub 确保子项数量(item As UltraDetailListView.ListItem, count As Integer)
        While item.SubItems.Count < count
            item.SubItems.Add(New UltraDetailListView.ListSubItem())
        End While
    End Sub

    Private Shared Sub 设置整行颜色(item As UltraDetailListView.ListItem, color As Color)
        For Each subItem In item.SubItems
            subItem.ForeColor = color
        Next
    End Sub

    Private Shared Function 状态文本(status As 编码任务状态_v6) As String
        Select Case status
            Case 编码任务状态_v6.未处理 : Return "未处理"
            Case 编码任务状态_v6.正在处理 : Return "正在处理"
            Case 编码任务状态_v6.已暂停 : Return "已暂停"
            Case 编码任务状态_v6.已完成 : Return "已完成"
            Case 编码任务状态_v6.已停止 : Return "已停止"
            Case 编码任务状态_v6.错误 : Return "错误"
            Case Else : Return status.ToString()
        End Select
    End Function

    Private Shared Function 状态颜色(status As 编码任务状态_v6) As Color
        If 界面主题_v6.当前为浅色模式 Then
            Select Case status
                Case 编码任务状态_v6.正在处理, 编码任务状态_v6.已完成 : Return Color.FromArgb(0, 122, 0)
                Case 编码任务状态_v6.已暂停 : Return Color.FromArgb(155, 96, 0)
                Case 编码任务状态_v6.已停止, 编码任务状态_v6.错误 : Return Color.FromArgb(190, 32, 40)
                Case Else : Return Color.Black
            End Select
        End If
        Select Case status
            Case 编码任务状态_v6.未处理 : Return Color.Silver
            Case 编码任务状态_v6.正在处理 : Return Color.YellowGreen
            Case 编码任务状态_v6.已暂停 : Return Color.Goldenrod
            Case 编码任务状态_v6.已完成 : Return Color.FromArgb(210, 132, 184, 72)
            Case 编码任务状态_v6.已停止, 编码任务状态_v6.错误 : Return 界面配色_v6.错误文本色
            Case Else : Return Color.Silver
        End Select
    End Function

    Private Shared Function 默认时间文本(task As 编码任务_v6) As String
        If task.状态 = 编码任务状态_v6.未处理 Then Return ""
        Dim elapsedText = 编码进度_v6.格式化秒(task.总耗时.TotalSeconds)
        If task.状态 = 编码任务状态_v6.正在处理 AndAlso task.进度.时间文本 <> "" Then Return $"{task.进度.时间文本} - {elapsedText}"
        Return elapsedText
    End Function

    ' 每个大小单元格只保留本次执行的查询。重置会替换进度对象，即使重跑时文件名相同也能区分。
    Friend NotInheritable Class 完成文件查询
        Public ReadOnly 任务 As 编码任务_v6
        Private ReadOnly 进度 As 编码进度_v6
        Private ReadOnly 输入路径 As String
        Private ReadOnly 输出路径 As String
        Public Property 大小 As (输入 As Long, 输出 As Long?)

        Public Sub New(task As 编码任务_v6)
            任务 = task
            进度 = task.进度
            输入路径 = task.输入文件
            输出路径 = task.输出文件
        End Sub

        Public Function 仍适用(task As 编码任务_v6) As Boolean
            Return task Is 任务 AndAlso task.状态 = 编码任务状态_v6.已完成 AndAlso task.进度 Is 进度 AndAlso
                   task.输入文件 = 输入路径 AndAlso task.输出文件 = 输出路径
        End Function

        Public Function 读取大小() As (输入 As Long, 输出 As Long?)
            Dim outputSize = 文件长度(输出路径)
            Return (If(outputSize.HasValue, 文件长度(输入路径).GetValueOrDefault(), 0L), outputSize)
        End Function

        Public Sub 回填大小(item As UltraDetailListView.ListItem)
            If item.SubItems(4).Tag IsNot Me Then Return
            ' 直接改变已挂载的 Text 会逐个触发全表缓存失效。只替换大小单元格，由控件一次性重新关联。
            Dim cell As New UltraDetailListView.ListSubItem With {.Tag = Me, .ForeColor = 状态颜色(编码任务状态_v6.已完成)}
            填写大小(任务, cell, 大小)
            item.SubItems(4) = cell
        End Sub

        Private Shared Function 文件长度(path As String) As Long?
            If String.IsNullOrWhiteSpace(path) Then Return Nothing
            Try
                Dim file As New FileInfo(path)
                If file.Exists Then Return file.Length
            Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is UnauthorizedAccessException OrElse
                                       TypeOf ex Is ArgumentException OrElse TypeOf ex Is NotSupportedException OrElse
                                       TypeOf ex Is System.Security.SecurityException
                ' 离线、无权访问或已删除的文件沿用进度中的大小。
            End Try
            Return Nothing
        End Function
    End Class

    Private Sub 设置完成输出大小(task As 编码任务_v6, item As UltraDetailListView.ListItem)
        Dim query = TryCast(item.SubItems(4).Tag, 完成文件查询)
        If query Is Nothing OrElse Not query.仍适用(task) Then
            query = New 完成文件查询(task)
            If 提交查询 Is Nothing Then
                query.大小 = query.读取大小()
            Else
                item.SubItems(4).Tag = query
                提交查询(query)
            End If
        End If
        填写大小(task, item.SubItems(4), query.大小)
    End Sub

    Private Shared Sub 填写大小(task As 编码任务_v6, cell As UltraDetailListView.ListSubItem, size As (输入 As Long, 输出 As Long?))
        If size.输出.HasValue Then
            Dim outputSize = size.输出.Value
            Dim inputSize = size.输入
            Dim sizeText = 编码进度_v6.格式化大小KB(CLng(outputSize / 1024))
            If inputSize > 0 Then
                Dim ratio = outputSize / inputSize
                cell.Text = $"{sizeText} ({ratio * 100:F0}%)"
            Else
                cell.Text = sizeText
            End If
            Dim comparisonInputSize = If(inputSize > 0, inputSize, task.输入文件大小)
            If 输出大小超过输入(comparisonInputSize, outputSize) Then cell.ForeColor = 状态颜色(编码任务状态_v6.错误)
            Exit Sub
        End If

        If task.进度.输出大小KB > 0 Then
            cell.Text = 编码进度_v6.格式化大小KB(task.进度.输出大小KB)
            If 输出大小超过输入(task.输入文件大小, CDbl(task.进度.输出大小KB) * 1024.0R) Then cell.ForeColor = 状态颜色(编码任务状态_v6.错误)
        Else
            cell.Text = ""
        End If
    End Sub

    Private Shared Sub 设置进行中大小颜色(task As 编码任务_v6, item As UltraDetailListView.ListItem)
        If 输出大小超过输入(task.输入文件大小, CDbl(task.进度.输出大小KB) * 1024.0R) Then
            item.SubItems(4).ForeColor = 状态颜色(编码任务状态_v6.错误)
        ElseIf 预估输出大小过大(task) Then
            item.SubItems(4).ForeColor = If(界面主题_v6.当前为浅色模式, 状态颜色(编码任务状态_v6.已暂停), 预估大小警告色)
        End If
    End Sub

    Private Shared Function 输出大小超过输入(inputSize As Long, outputSizeBytes As Double) As Boolean
        Return inputSize > 0 AndAlso outputSizeBytes > CDbl(inputSize)
    End Function

    Private Shared Function 预估输出大小过大(task As 编码任务_v6) As Boolean
        If task.输入文件大小 <= 0 OrElse task.进度.输出大小KB <= 0 Then Return False
        Dim percent = task.进度.百分比
        If percent <= 0 OrElse percent >= 1 OrElse Double.IsNaN(percent) OrElse Double.IsInfinity(percent) Then Return False

        ' Compare in bytes without rounding the displayed estimate first.
        Return 输出大小超过输入(task.输入文件大小, CDbl(task.进度.输出大小KB) * 1024.0R / percent)
    End Function

    Private Shared Sub 应用底部日志行(task As 编码任务_v6, item As UltraDetailListView.ListItem)
        item.BottomLines.Clear()
        If task.恢复进程仍在运行 Then
            item.BottomLines.Add(New UltraDetailListView.TextLine("任务还在运行，请耐心等待完成，系统不允许重连进程", Nothing, 状态颜色(task.状态)))
            Return
        End If
        If 设置_v6.实例对象.编码队列显示最新日志行 <> 0 Then Exit Sub
        If Not 应显示底部日志(task.状态) Then Exit Sub
        Dim log = task.读取底部日志()
        If String.IsNullOrWhiteSpace(log.文本) Then Exit Sub

        Dim text = log.文本.Replace(vbCr, " ").Replace(vbLf, " ").Trim()
        If text = "" Then Exit Sub
        Dim color As Color = If(log.是否错误,
                                状态颜色(编码任务状态_v6.错误),
                                If(界面主题_v6.当前为浅色模式, Color.Black, Color.FromArgb(150, 220, 220, 220)))
        item.BottomLines.Add(New UltraDetailListView.TextLine(text, Nothing, color))
    End Sub

    Private Shared Function 应显示底部日志(status As 编码任务状态_v6) As Boolean
        Return status = 编码任务状态_v6.正在处理 OrElse
               status = 编码任务状态_v6.已暂停 OrElse
               status = 编码任务状态_v6.错误
    End Function

    Private Shared Function 格式化旧版耗时(elapsed As TimeSpan) As String
        Dim parts As New List(Of String)
        If elapsed.Days > 0 Then parts.Add($"{elapsed.Days} 天")
        If elapsed.Hours > 0 OrElse elapsed.Days > 0 Then parts.Add($"{elapsed.Hours} 时")
        If elapsed.Minutes > 0 OrElse elapsed.Hours > 0 OrElse elapsed.Days > 0 Then parts.Add($"{elapsed.Minutes} 分")
        parts.Add($"{elapsed.Seconds} 秒")
        Return String.Join(" ", parts)
    End Function
End Class
