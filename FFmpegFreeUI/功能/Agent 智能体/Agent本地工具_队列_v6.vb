Imports System.Text.Json

Partial Public Class AgentLocalTools
    Private Class QueueTargetResolution
        Public Property RequestedAll As Boolean = False
        Public Property UsedDefaultAll As Boolean = False
        Public Property HasSpecificSelectors As Boolean = False
        Public Property Tasks As New List(Of 编码任务_v6)
        Public Property MissingIds As New List(Of String)
        Public Property MissingIndexes As New List(Of Integer)
        Public Property Errors As New List(Of String)
        Public Property IndexById As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase)
    End Class

    Private Shared Sub AddQueueDiagnostics(payload As Dictionary(Of String, Object), resolution As QueueTargetResolution)
        If resolution.MissingIds.Count > 0 Then payload("missing_ids") = resolution.MissingIds
        If resolution.MissingIndexes.Count > 0 Then payload("missing_indexes") = resolution.MissingIndexes
        If resolution.Errors.Count > 0 Then payload("errors") = resolution.Errors
    End Sub

    Private Shared Function GetQueueSummary(args As JsonElement) As String
        ' 单独查询开关时不枚举队列，也不返回任务路径。
        If String.Equals(Agent通用工具_v6.GetJsonString(args, "target").Trim(), "recovery", StringComparison.OrdinalIgnoreCase) Then
            Return JsonSerializer.Serialize(New With {.auto_recovery_enabled = 设置_v6.实例对象.启用编码队列自恢复}, ToolJsonOptions)
        End If
        Dim snapshot = 编码队列_v6.获取队列快照()
        Dim resolution = ResolveQueueTarget(args, snapshot, True)
        Dim includeCommands = Agent通用工具_v6.GetJsonBoolean(args, "include_commands", False)
        Dim includePresetJson = Agent通用工具_v6.GetJsonBoolean(args, "include_preset_json", False)
        Dim includePerformance = Agent通用工具_v6.GetJsonBoolean(args, "include_performance", True)
        Dim detail = Agent通用工具_v6.GetJsonBoolean(args, "detail", resolution.HasSpecificSelectors OrElse includeCommands OrElse includePresetJson)
        Dim offset = Math.Max(Agent通用工具_v6.GetJsonInteger(args, "offset", 0), 0)
        Dim limit = Math.Max(Agent通用工具_v6.GetJsonInteger(args, "limit", 0), 0)
        Dim selectedCountBeforePaging = resolution.Tasks.Count
        If offset > 0 Then resolution.Tasks = resolution.Tasks.Skip(offset).ToList()
        If limit > 0 Then resolution.Tasks = resolution.Tasks.Take(Math.Min(limit, 5000)).ToList()

        Dim items = resolution.Tasks.
            Select(Function(t) BuildQueueTaskPayload(t, QueueIndexOf(snapshot, t.ID, resolution.IndexById), detail, includeCommands, includePresetJson, includePerformance)).
            ToList()

        If Not HasQueueQueryArguments(args) AndAlso resolution.Errors.Count = 0 Then
            Return JsonSerializer.Serialize(items, ToolJsonOptions)
        End If

        Dim payload As New Dictionary(Of String, Object) From {
            {"queue_count", snapshot.Count},
            {"auto_recovery_enabled", 设置_v6.实例对象.启用编码队列自恢复},
            {"returned_count", items.Count},
            {"offset", offset},
            {"limit", limit},
            {"has_more", offset + items.Count < selectedCountBeforePaging},
            {"target_all", resolution.RequestedAll},
            {"used_default_all", resolution.UsedDefaultAll},
            {"tasks", items}
        }
        AddQueueDiagnostics(payload, resolution)
        Return JsonSerializer.Serialize(payload, ToolJsonOptions)
    End Function

    Private Shared Function ControlQueueTasks(args As JsonElement) As String
        Dim action = NormalizeQueueAction(Agent通用工具_v6.GetJsonString(args, "action"))
        If action = "" Then
            Return JsonSerializer.Serialize(New Dictionary(Of String, Object) From {
                {"success", False},
                {"error", "未知或缺少 action。可用：start、pause、resume、stop、remove、reset"}
            }, JsonSO)
        End If

        Dim snapshotBefore = 编码队列_v6.获取队列快照()
        Dim resolution = ResolveQueueTarget(args, snapshotBefore, False)
        Dim detail = Agent通用工具_v6.GetJsonBoolean(args, "detail", False)
        If resolution.MissingIds.Count > 0 OrElse resolution.MissingIndexes.Count > 0 Then
            resolution.Errors.Add("部分目标不存在，未执行队列修改；请确认全部目标后重试")
        End If
        If action = "start" AndAlso (resolution.RequestedAll OrElse resolution.Tasks.Count <> 1) Then
            resolution.Errors.Add("start 单次调用只能启动一个指定任务，不支持 target=all；请用 id 或 index 指定一个任务，多任务需分别调用")
        End If
        Dim ids = resolution.Tasks.Select(Function(t) t.ID).ToList()
        Dim beforeItems = resolution.Tasks.
            Select(Function(t) BuildQueueTaskPayload(t, QueueIndexOf(snapshotBefore, t.ID, resolution.IndexById), detail, False, False, False)).
            ToList()
        Dim eligibleCount = resolution.Tasks.Where(Function(t) IsQueueActionAvailable(t, action)).Count()

        If resolution.Errors.Count = 0 AndAlso ids.Count > 0 Then
            ApplyQueueAction(action, ids, resolution.RequestedAll)
        End If

        Dim snapshotAfter = 编码队列_v6.获取队列快照()
        Dim afterIndex As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase)
        For i = 0 To snapshotAfter.Count - 1
            afterIndex(snapshotAfter(i).ID) = i + 1
        Next
        Dim afterItems As New List(Of Dictionary(Of String, Object))
        Dim afterById = snapshotAfter.ToDictionary(Function(t) t.ID, StringComparer.OrdinalIgnoreCase)
        For Each id In ids
            Dim task As 编码任务_v6 = Nothing
            If Not afterById.TryGetValue(id, task) Then
                afterItems.Add(New Dictionary(Of String, Object) From {
                    {"id", id},
                    {"removed", True}
                })
            Else
                afterItems.Add(BuildQueueTaskPayload(task, QueueIndexOf(snapshotAfter, id, afterIndex), detail, False, False, False))
            End If
        Next

        Dim payload As New Dictionary(Of String, Object) From {
            {"success", resolution.Errors.Count = 0},
            {"action", action},
            {"action_text", QueueActionDisplayName(action)},
            {"target_all", resolution.RequestedAll},
            {"requested_count", ids.Count},
            {"eligible_count", eligibleCount},
            {"queue_count_before", snapshotBefore.Count},
            {"queue_count_after", snapshotAfter.Count},
            {"matched_ids", ids},
            {"before", beforeItems},
            {"after", afterItems},
            {"message", BuildQueueActionMessage(action, ids.Count, eligibleCount, resolution.Errors)}
        }
        AddQueueDiagnostics(payload, resolution)
        Return JsonSerializer.Serialize(payload, ToolJsonOptions)
    End Function

    Private Shared Function ResolveQueueTarget(args As JsonElement, snapshot As List(Of 编码任务_v6), defaultAll As Boolean) As QueueTargetResolution
        Dim result As New QueueTargetResolution
        If snapshot IsNot Nothing Then
            For i = 0 To snapshot.Count - 1
                If snapshot(i) IsNot Nothing Then result.IndexById(snapshot(i).ID) = i + 1
            Next
        End If
        Dim byId = snapshot.ToDictionary(Function(t) t.ID, StringComparer.OrdinalIgnoreCase)
        Dim target = Agent通用工具_v6.GetJsonString(args, "target").Trim().ToLowerInvariant()
        Dim requestedIds As New List(Of String)
        Dim requestedIndexes As New List(Of Integer)
        Dim seen As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)

        Dim singleId = Agent通用工具_v6.GetJsonString(args, "id").Trim()
        If singleId <> "" Then requestedIds.Add(singleId)
        requestedIds.AddRange(Agent通用工具_v6.GetJsonStringArray(args, "ids"))

        If HasJsonProperty(args, "index") Then requestedIndexes.Add(Agent通用工具_v6.GetJsonInteger(args, "index", 0))
        requestedIndexes.AddRange(GetJsonIntegerArray(args, "indexes"))

        result.HasSpecificSelectors = requestedIds.Count > 0 OrElse requestedIndexes.Count > 0

        Select Case target
            Case "", "specified", "指定"
            Case "all", "*", "全部", "所有"
                result.RequestedAll = True
            Case Else
                result.Errors.Add("未知 target：" & target)
        End Select

        Dim addTask =
            Sub(task As 编码任务_v6)
                If task Is Nothing OrElse seen.Contains(task.ID) Then Exit Sub
                seen.Add(task.ID)
                result.Tasks.Add(task)
            End Sub

        If result.RequestedAll AndAlso result.HasSpecificSelectors Then
            result.Errors.Add("target=all 不能与指定 id 或 index 同时使用")
            Return result
        End If
        If result.RequestedAll Then
            For Each task In snapshot
                addTask(task)
            Next
            Return result
        End If

        For Each id In requestedIds
            Dim task As 编码任务_v6 = Nothing
            If Not byId.TryGetValue(id, task) Then
                If Not result.MissingIds.Contains(id, StringComparer.OrdinalIgnoreCase) Then result.MissingIds.Add(id)
            Else
                addTask(task)
            End If
        Next

        For Each index In requestedIndexes
            If index <= 0 OrElse index > snapshot.Count Then
                If Not result.MissingIndexes.Contains(index) Then result.MissingIndexes.Add(index)
            Else
                addTask(snapshot(index - 1))
            End If
        Next

        If result.Tasks.Count = 0 AndAlso requestedIds.Count = 0 AndAlso requestedIndexes.Count = 0 Then
            If defaultAll Then
                result.RequestedAll = True
                result.UsedDefaultAll = True
                For Each task In snapshot
                    addTask(task)
                Next
            Else
                result.Errors.Add("缺少目标：请传 id/ids/index/indexes 或 target=all")
            End If
        End If

        Return result
    End Function

    Private Shared Function BuildQueueTaskPayload(task As 编码任务_v6,
                                                  index As Integer,
                                                  detail As Boolean,
                                                  includeCommands As Boolean,
                                                  includePresetJson As Boolean,
                                                  includePerformance As Boolean) As Dictionary(Of String, Object)
        Dim item = BuildQueueTaskSummary(task, index)
        If task Is Nothing Then Return item
        If task.恢复进程仍在运行 OrElse detail Then item("recovered_process_running") = task.恢复进程仍在运行
        If includePerformance Then item("performance") = 任务性能统计_v6.获取快照(task)
        If Not detail AndAlso Not includeCommands AndAlso Not includePresetJson Then Return item

        item("status_code") = CInt(task.状态)
        item("task_type") = If(task.预设数据 Is Nothing, "command_line", "preset")
        item("command_line_task") = task.预设数据 Is Nothing
        item("allow_auto_start") = task.允许自动启动
        item("can_start") = task.状态 = 编码任务状态_v6.未处理
        item("can_pause") = IsQueueActionAvailable(task, "pause")
        item("can_resume") = task.状态 = 编码任务状态_v6.已暂停
        item("can_stop") = task.可停止 OrElse task.可自动开始
        item("can_remove") = task.可移除
        item("can_reset") = task.可重置
        item("can_sort") = task.可排序
        Dim elapsed = task.总耗时.TotalSeconds
        item("elapsed_seconds") = Math.Round(elapsed, 3)
        item("elapsed_text") = 编码进度_v6.格式化秒(elapsed)
        item("input_size_bytes") = task.输入文件大小
        item("media_duration_seconds") = task.媒体总时长
        item("current_step_index") = task.当前步骤索引 + 1
        item("step_count") = task.步骤.Count
        item("current_step") = If(task.当前步骤 Is Nothing, Nothing, BuildQueueStepPayload(task.当前步骤, task.当前步骤索引 + 1, False, task.FFmpeg功能))
        item("steps") = task.步骤.Select(Function(s, i) BuildQueueStepPayload(s, i + 1, includeCommands, task.FFmpeg功能)).ToList()
        item("progress_detail") = BuildQueueProgressPayload(task.进度)
        item("process") = New Dictionary(Of String, Object) From {
            {"id", task.当前进程ID},
            {"name", task.当前进程名称}
        }
        If includeCommands Then
            item("commands") = BuildQueueCommandPayload(task)
            item("command_preview_text") = 编码队列_v6.获取任务实际命令行文本(task)
            item("actual_command_text") = 编码队列_v6.获取任务执行命令行文本(task)
        End If
        If includePresetJson Then item("preset_json") = If(task.预设数据 Is Nothing, "", JsonSerializer.Serialize(task.预设数据, ToolJsonOptions))
        Return item
    End Function

    Private Shared Function BuildQueueTaskSummary(task As 编码任务_v6, index As Integer) As Dictionary(Of String, Object)
        If task Is Nothing Then Return New Dictionary(Of String, Object)
        Return New Dictionary(Of String, Object) From {
            {"index", index},
            {"id", task.ID},
            {"name", task.任务名称},
            {"input", task.输入文件},
            {"output", task.输出文件},
            {"status", task.状态.ToString()},
            {"progress", If(task.进度 Is Nothing, "", task.进度.进度文本)}
        }
    End Function

    Private Shared Function BuildQueueProgressPayload(progress As 编码进度_v6) As Dictionary(Of String, Object)
        If progress Is Nothing Then Return New Dictionary(Of String, Object)
        Return New Dictionary(Of String, Object) From {
            {"stage", progress.当前阶段},
            {"total_seconds", Math.Round(progress.总时长.TotalSeconds, 3)},
            {"current_seconds", Math.Round(progress.当前时间.TotalSeconds, 3)},
            {"percent", Math.Round(progress.百分比, 4)},
            {"text", progress.进度文本},
            {"speed", progress.效率文本},
            {"output_size_text", progress.输出大小文本},
            {"output_size_kb", progress.输出大小KB},
            {"quality", progress.质量文本},
            {"bitrate", progress.比特率文本},
            {"eta_text", progress.时间文本}
        }
    End Function

    Private Shared Function BuildQueueStepPayload(stepItem As 编码步骤_v6, index As Integer, includeCommand As Boolean, feature As FFmpeg功能_v6) As Dictionary(Of String, Object)
        If stepItem Is Nothing Then Return New Dictionary(Of String, Object)
        Dim item As New Dictionary(Of String, Object) From {
            {"index", index},
            {"name", stepItem.显示名称},
            {"stage", stepItem.阶段.ToString()},
            {"status", stepItem.状态.ToString()},
            {"status_code", CInt(stepItem.状态)},
            {"description", stepItem.说明},
            {"requires_media_duration", stepItem.需要媒体总时长}
        }
        If includeCommand Then
            item("process") = 预设管理_v6.获取命令行进程名(stepItem.阶段, feature)
            item("arguments") = stepItem.命令行
            item("command_line") = 预设管理_v6.获取命令行进程名(stepItem.阶段, feature) & " " & stepItem.命令行
            If Not String.IsNullOrWhiteSpace(stepItem.实际执行文件名) Then
                item("actual_process") = stepItem.实际执行文件名
                item("actual_arguments") = stepItem.实际执行参数
                item("actual_command_line") = 格式化Agent进程文件名(stepItem.实际执行文件名) & If(String.IsNullOrWhiteSpace(stepItem.实际执行参数), "", " " & stepItem.实际执行参数)
            End If
        End If
        Return item
    End Function

    Private Shared Function BuildQueueCommandPayload(task As 编码任务_v6) As List(Of Dictionary(Of String, Object))
        Dim result As New List(Of Dictionary(Of String, Object))
        Try
            If task.步骤 IsNot Nothing AndAlso task.步骤.Count > 0 Then
                For i = 0 To task.步骤.Count - 1
                    Dim stepItem = task.步骤(i)
                    result.Add(BuildQueueCommandItem(i + 1, stepItem.阶段, stepItem.显示名称, stepItem.命令行, stepItem.实际执行文件名, stepItem.实际执行参数, task.FFmpeg功能))
                Next
            ElseIf task.预设数据 IsNot Nothing Then
                Dim output = If(task.输出文件 <> "", task.输出文件, 编码队列_v6.计算输出位置_v6(task.输入文件, task.预设数据))
                Dim generated = 预设管理_v6.生成阶段化命令行(task.预设数据, task.输入文件, output, 帧服务器脚本后缀:=task.ID)
                For i = 0 To generated.Count - 1
                    Dim command = generated(i)
                    result.Add(BuildQueueCommandItem(i + 1, command.阶段, command.阶段.ToString(), command.命令行, feature:=task.FFmpeg功能))
                Next
            ElseIf task.命令行 <> "" Then
                result.Add(BuildQueueCommandItem(1, 预设数据_v6.命令行阶段.普通单次, "命令行", task.命令行, feature:=task.FFmpeg功能))
            End If
        Catch ex As Exception
            result.Add(New Dictionary(Of String, Object) From {{"error", ex.Message}})
        End Try
        Return result
    End Function

    Private Shared Function BuildQueueCommandItem(index As Integer,
                                                  stage As 预设数据_v6.命令行阶段,
                                                  displayName As String,
                                                  arguments As String,
                                                  Optional actualProcess As String = "",
                                                  Optional actualArguments As String = "",
                                                  Optional feature As FFmpeg功能_v6 = FFmpeg功能_v6.主要编码任务) As Dictionary(Of String, Object)
        Dim processName = 预设管理_v6.获取命令行进程名(stage, feature)
        Dim item As New Dictionary(Of String, Object) From {
            {"index", index},
            {"stage", stage.ToString()},
            {"name", displayName},
            {"process", processName},
            {"arguments", arguments},
            {"command_line", processName & " " & arguments}
        }
        If Not String.IsNullOrWhiteSpace(actualProcess) Then
            item("actual_process") = actualProcess
            item("actual_arguments") = actualArguments
            item("actual_command_line") = 格式化Agent进程文件名(actualProcess) & If(String.IsNullOrWhiteSpace(actualArguments), "", " " & actualArguments)
        End If
        Return item
    End Function

    Private Shared Function 格式化Agent进程文件名(value As String) As String
        Dim processName = If(value, "").Trim()
        If processName = "" Then processName = "ffmpeg"
        If processName.Any(Function(c) Char.IsWhiteSpace(c)) AndAlso Not (processName.StartsWith("""c", StringComparison.Ordinal) AndAlso processName.EndsWith("""c", StringComparison.Ordinal)) Then
            Return """" & processName & """"
        End If
        Return processName
    End Function

    Private Shared Sub ApplyQueueAction(action As String, ids As List(Of String), requestedAll As Boolean)
        Select Case action
            Case "start"
                编码队列_v6.开始任务(ids)
            Case "pause"
                编码队列_v6.取消自动开始任务(ids)
                编码队列_v6.暂停任务(ids)
            Case "resume"
                编码队列_v6.恢复任务(ids)
            Case "stop"
                If requestedAll Then
                    编码队列_v6.停止所有进行中任务()
                Else
                    编码队列_v6.取消自动开始任务(ids)
                    编码队列_v6.停止任务(ids)
                End If
            Case "remove"
                编码队列_v6.移除任务(ids)
            Case "reset"
                编码队列_v6.重置任务(ids)
        End Select
    End Sub

    Private Shared Function IsQueueActionAvailable(task As 编码任务_v6, action As String) As Boolean
        If task Is Nothing Then Return False
        Select Case action
            Case "start"
                Return task.状态 = 编码任务状态_v6.未处理
            Case "pause"
                Return task.状态 = 编码任务状态_v6.正在处理 OrElse (task.状态 = 编码任务状态_v6.未处理 AndAlso task.允许自动启动)
            Case "resume"
                Return task.状态 = 编码任务状态_v6.已暂停
            Case "stop"
                Return task.可停止 OrElse task.可自动开始
            Case "remove"
                Return task.可移除
            Case "reset"
                Return task.可重置
            Case Else
                Return False
        End Select
    End Function

    Private Shared Function NormalizeQueueAction(value As String) As String
        Select Case If(value, "").Trim().ToLowerInvariant()
            Case "start", "run", "begin", "开始", "启动"
                Return "start"
            Case "pause", "暂停"
                Return "pause"
            Case "resume", "continue", "恢复", "继续"
                Return "resume"
            Case "stop", "cancel", "terminate", "停止", "终止", "取消"
                Return "stop"
            Case "remove", "delete", "移除", "删除"
                Return "remove"
            Case "reset", "restartable", "重置"
                Return "reset"
            Case Else
                Return ""
        End Select
    End Function

    Private Shared Function QueueActionDisplayName(action As String) As String
        Select Case action
            Case "start" : Return "开始"
            Case "pause" : Return "暂停"
            Case "resume" : Return "恢复"
            Case "stop" : Return "停止"
            Case "remove" : Return "移除"
            Case "reset" : Return "重置"
            Case Else : Return action
        End Select
    End Function

    Private Shared Function BuildQueueActionMessage(action As String, requestedCount As Integer, eligibleCount As Integer, errors As List(Of String)) As String
        If errors IsNot Nothing AndAlso errors.Count > 0 Then Return "队列控制未执行：" & String.Join("；", errors)
        Return $"已请求{QueueActionDisplayName(action)} {requestedCount} 个任务，其中当前可执行 {eligibleCount} 个。"
    End Function

    Private Shared Function QueueIndexOf(snapshot As List(Of 编码任务_v6), id As String, Optional indexById As Dictionary(Of String, Integer) = Nothing) As Integer
        If snapshot Is Nothing OrElse String.IsNullOrWhiteSpace(id) Then Return 0
        If indexById IsNot Nothing Then
            Dim index As Integer
            If indexById.TryGetValue(id, index) Then Return index
            Return 0
        End If
        For i = 0 To snapshot.Count - 1
            If String.Equals(snapshot(i).ID, id, StringComparison.OrdinalIgnoreCase) Then Return i + 1
        Next
        Return 0
    End Function

    Private Shared Function HasQueueQueryArguments(args As JsonElement) As Boolean
        Return HasJsonProperty(args, "id", "ids", "index", "indexes", "target", "detail", "include_commands", "include_preset_json", "offset", "limit")
    End Function

    Private Shared Function HasJsonProperty(root As JsonElement, ParamArray names As String()) As Boolean
        If root.ValueKind <> JsonValueKind.Object Then Return False
        Dim value As JsonElement
        For Each name In names
            If root.TryGetProperty(name, value) Then Return True
        Next
        Return False
    End Function

    Private Shared Function GetJsonIntegerArray(root As JsonElement, name As String) As List(Of Integer)
        Dim result As New List(Of Integer)
        Dim value As JsonElement
        If root.ValueKind <> JsonValueKind.Object OrElse Not root.TryGetProperty(name, value) OrElse value.ValueKind <> JsonValueKind.Array Then Return result

        For Each item In value.EnumerateArray()
            Dim n As Integer
            If item.ValueKind = JsonValueKind.Number AndAlso item.TryGetInt32(n) Then
                If Not result.Contains(n) Then result.Add(n)
            ElseIf item.ValueKind = JsonValueKind.String AndAlso Integer.TryParse(item.GetString(), n) Then
                If Not result.Contains(n) Then result.Add(n)
            End If
        Next
        Return result
    End Function
End Class
