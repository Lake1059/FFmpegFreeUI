Imports System.Globalization
Imports System.IO
Imports System.Reflection
Imports System.Text
Imports System.Text.Json
Imports System.Text.RegularExpressions
Imports System.Threading
Imports LakeUI
Imports FFmpegFreeUI.画质评测引擎

Public Class Form_v6_集成工具_质量评测

    Private Const 文件列 As Integer = 0
    Private Const 码率列 As Integer = 1
    Private Const PSNR列 As Integer = 2
    Private Const SSIM列 As Integer = 3
    Private Const VMAF列 As Integer = 4
    Private Const XPSNR列 As Integer = 5
    Private Const Vmaf检查结果提示最大宽度 As Integer = 520
    Private Const Vmaf非Hdr源错误 As String = "HDR模型但是是非HDR源"
    Private Const Vmaf奇数边错误 As String = "存在奇数边，且原视频宽、高不是所有对比视频对应宽、高的整数倍"

    Private 取消令牌源 As CancellationTokenSource = Nothing
    Private 正在评测 As Boolean = False
    Private 最后动态图表刷新Tick As Long = 0
    Private ReadOnly 评测记录锁 As New Object()
    Private 当前评测记录 As StringBuilder = Nothing
    Private 最后评测记录 As String = ""
    Private 正在选择本地模型 As Boolean = False
    Private 正在刷新Vmaf模型列表 As Boolean = False
    Private 可用Vmaf模型 As New List(Of VmafModelDisplayItem)()
    Private 本轮Vmaf模型 As VmafModelDisplayItem
    Private 本轮Vmaf说明 As String = ""
    Private 本轮Vmaf错误 As String = ""

    Private Enum 覆盖已有成绩决策
        取消任务
        覆盖
        不覆盖
    End Enum

    Private Shared ReadOnly 全部指标 As 指标类型() = {指标类型.PSNR, 指标类型.SSIM, 指标类型.VMAF, 指标类型.XPSNR}
    Private Shared ReadOnly Vmaf术语说明 As String = $"{vbCrLf}{vbCrLf}术语解释：HFR = 高帧率，用于约 50/60 fps、约为常见 24/30 fps 两倍的内容。H = 观看距离，测量方法是画面高度的倍数，会随着实际设备的画面在真实世界的物理高度而变化，数字越大距离越远。"
    Private Shared ReadOnly Vmaf模型描述 As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase) From {
        {"vmaf_v1.0.16_3d0h", "标准 3H 观看距离，默认场景" & Vmaf术语说明},
        {"vmaf_v1.0.16_5d0h", "较远 5H 观看距离，适用于移动端场景" & Vmaf术语说明},
        {"vmaf_v1.0.16_1d5h_2160", "4K 分辨率 + 1.5H 盯帧级观看距离" & Vmaf术语说明},
        {"vmaf_v1.0.16_3d0h_2160", "4K 分辨率 + 3H 消费级观看距离" & Vmaf术语说明},
        {"vmaf_v1.0.16_hfr_3d0h", "高帧率 + 3H 观看距离" & Vmaf术语说明},
        {"vmaf_v1.0.16_hfr_5d0h", "高帧率 + 5H 观看距离，适用于移动端场景" & Vmaf术语说明},
        {"vmaf_v1.0.16_hfr_1d5h_2160", "4K 分辨率 + 高帧率 + 1.5H 盯帧级观看距离" & Vmaf术语说明},
        {"vmaf_v1.0.16_hfr_3d0h_2160", "4K 分辨率 + 高帧率 + 3H 消费级观看距离" & Vmaf术语说明}
    }
    Private Shared ReadOnly 官方HdrVmaf模型 As String() = {
        "hdr_vmaf_v1.1.8_3d0h",
        "hdr_vmaf_v1.1.8_5d0h",
        "hdr_vmaf_v1.1.8_1d5h_2160",
        "hdr_vmaf_v1.1.8_3d0h_2160",
        "hdr_vmaf_v1.1.8_hfr_3d0h",
        "hdr_vmaf_v1.1.8_hfr_5d0h",
        "hdr_vmaf_v1.1.8_hfr_1d5h_2160",
        "hdr_vmaf_v1.1.8_hfr_3d0h_2160"
    }
    Private Shared ReadOnly Vmaf简介白名单 As New HashSet(Of String)(
        Vmaf模型描述.Keys.Concat(官方HdrVmaf模型).
            Concat({"vmaf_v0.6.1neg", "vmaf_4k_v0.6.1neg"}), StringComparer.OrdinalIgnoreCase)
    Private Class 评测文件数据
        Public Property 文件路径 As String = ""
        Public Property 体积或码率 As String = ""
        Public Property 状态 As String = "未评测"
        Public Property 指标结果 As New Dictionary(Of 指标类型, 指标结果数据)
        Public Property 最近错误 As String = ""
    End Class

    Private Class Vmaf模型查询结果
        Public Property 模型 As New List(Of String)()
        Public Property 支持Cuda As Boolean = False
        Public Property 错误信息 As String = ""
    End Class

    Private Class 图表条目
        Public Property 文件名 As String = ""
        Public Property 序列 As New Form_v6_集成工具_质量评测图表.图表序列数据
        Public Property 成功 As Boolean = False
        Public Property 误差 As Double?
        Public Property 汇总值 As Double = Double.NaN
    End Class

#Region "页面设置"

    Private 评测设置已加载 As Boolean
    Private WithEvents 评测同步计时器 As New System.Windows.Forms.Timer With {.Interval = 600}

    Private Sub 安排同步评测设置() Handles MTB_原视频文件路径.TextChanged, MTB_片头时间戳.TextChanged, MTB_片尾时间戳.TextChanged,
            MTB_2SE_PSNR.TextChanged, MTB_2SE_SSIM.TextChanged, MTB_2SE_VMAF.TextChanged, MTB_2SE_XPSNR.TextChanged,
            MCB_掐头去尾.CheckedChanged, MCB_去极值.CheckedChanged, MCB_Pooling.TextChanged, MCB_SubSample.TextChanged,
            MCB_模型选择.SelectedIndexChanged, UltraDetailListView1.ItemOrderChanged, UltraDetailListView1.SelectedIndexChanged
        If Not 评测设置已加载 OrElse 正在同步选项 OrElse IsDisposed OrElse Disposing Then Return
        评测同步计时器.Stop()
        评测同步计时器.Start()
    End Sub

    Friend Sub 收集评测设置() Handles 评测同步计时器.Tick
        If Not 评测设置已加载 OrElse IsDisposed Then Return
        评测同步计时器.Stop()
        Dim locked = 抽样项目.Contains(指标类型.VMAF)
        Dim state As New 质量评测设置 With {
            .原视频 = MTB_原视频文件路径.Text, .掐头去尾 = MCB_掐头去尾.Checked, .去极值 = MCB_去极值.Checked,
            .片头 = MTB_片头时间戳.Text, .片尾 = MTB_片尾时间戳.Text,
            .模型 = MCB_模型选择.SelectedModelValue, .使用Cuda = MCB_模型选择.SelectedUsesCuda,
            .汇总方式 = If(locked, 上次汇总方式, MCB_Pooling.Text), .抽帧间隔 = If(locked, 上次抽帧间隔, MCB_SubSample.Text)}
        For Each metric In 全部指标
            state.指标(metric.ToString()) = New 质量评测设置.指标设置 With {
                .抽样 = 抽样项目.Contains(metric), .常规 = 指标复选框(metric).Checked, .阈值 = 阈值框(metric).Text}
        Next
        For Each item In UltraDetailListView1.Items
            Dim data = 获取项数据(item)
            Dim row As New 质量评测设置.文件设置 With {.路径 = data.文件路径, .体积或码率 = data.体积或码率, .选中 = item.Selected}
            For Each entry In data.指标结果
                Dim result = entry.Value
                SyncLock result.数据锁
                    If Not result.成功 Then
                        If Not String.IsNullOrEmpty(result.错误信息) Then
                            row.成绩(entry.Key.ToString()) = New 质量评测设置.最终成绩 With {
                                .状态 = 获取指标文本(entry.Key, result, "失败"), .坏帧占比 = result.坏帧占比, .抽样 = result.抽样,
                                .已处理帧数 = result.已处理帧数, .总帧数 = result.总帧数, .帧间隔 = result.帧间隔, .实际模型 = result.实际模型}
                        End If
                        Continue For
                    End If
                    row.成绩(entry.Key.ToString()) = New 质量评测设置.最终成绩 With {
                        .分数 = result.汇总值, .误差 = result.误差, .抽样 = result.抽样, .实际模型 = result.实际模型,
                        .已处理帧数 = result.已处理帧数, .总帧数 = result.总帧数, .帧间隔 = result.帧间隔}
                End SyncLock
            Next
            state.对比文件.Add(row)
        Next
        设置_v6.实例对象.质量评测 = state
    End Sub

    Private Sub 恢复评测设置()
        Dim state = 设置_v6.实例对象.质量评测
        If state Is Nothing Then Return
        MTB_原视频文件路径.Text = state.原视频
        MTB_片头时间戳.Text = state.片头
        MTB_片尾时间戳.Text = state.片尾
        MCB_掐头去尾.Checked = state.掐头去尾
        MCB_去极值.Checked = state.去极值
        For Each metric In 全部指标
            Dim saved As 质量评测设置.指标设置 = Nothing
            If state.指标 Is Nothing OrElse Not state.指标.TryGetValue(metric.ToString(), saved) OrElse saved Is Nothing Then Continue For
            If saved.抽样 Then
                抽样项目.Add(metric)
            Else
                抽样项目.Remove(metric)
            End If
            指标复选框(metric).Checked = saved.常规 AndAlso Not saved.抽样
            If saved.阈值 IsNot Nothing Then 阈值框(metric).Text = saved.阈值
        Next
        上次汇总方式 = If(state.汇总方式, "mean")
        上次抽帧间隔 = If(state.抽帧间隔, "1")
        MCB_Pooling.Text = 上次汇总方式
        MCB_SubSample.Text = 上次抽帧间隔
        恢复模型选择(state)
        If state.对比文件 Is Nothing Then Return
        UltraDetailListView1.BeginUpdate()
        Try
            For Each row In state.对比文件
                If row Is Nothing OrElse String.IsNullOrWhiteSpace(row.路径) Then Continue For
                ' 恢复成绩不依赖原文件仍在线，实际评测时再检查文件。
                Dim data As New 评测文件数据 With {.文件路径 = row.路径, .体积或码率 = If(row.体积或码率, "")}
                Dim item = 创建文件项(data)
                For Each metric In 全部指标
                    Dim score As 质量评测设置.最终成绩 = Nothing
                    If row.成绩 Is Nothing OrElse Not row.成绩.TryGetValue(metric.ToString(), score) OrElse score Is Nothing Then Continue For
                    If Not score.分数.HasValue Then
                        ' 只恢复列表短状态，不保存 FFmpeg 错误输出。
                        Dim reason = score.状态
                        Select Case reason
                            Case "非HDR" : reason = Vmaf非Hdr源错误
                            Case "ERROR" : reason = Vmaf奇数边错误
                            Case "已取消", "对齐失败", "失败", 坏帧过多提示
                            Case Else : Continue For
                        End Select
                        data.指标结果(metric) = New 指标结果数据 With {
                            .错误信息 = reason, .坏帧占比 = score.坏帧占比, .抽样 = score.抽样,
                            .已处理帧数 = score.已处理帧数, .总帧数 = score.总帧数, .帧间隔 = Math.Max(1, score.帧间隔),
                            .实际模型 = If(score.实际模型, "")}
                        恢复指标文本(item, metric)
                        Continue For
                    End If
                    If Double.IsNaN(score.分数.Value) Then Continue For
                    data.指标结果(metric) = New 指标结果数据 With {
                        .成功 = True, .汇总值 = score.分数.Value, .误差 = score.误差, .抽样 = score.抽样, .实际模型 = If(score.实际模型, ""),
                        .已处理帧数 = score.已处理帧数, .总帧数 = score.总帧数, .帧间隔 = Math.Max(1, score.帧间隔)}
                    data.状态 = "完成"
                    恢复指标文本(item, metric)
                Next
                If data.指标结果.Values.Any(Function(r) Not r.成功) Then
                    data.状态 = If(data.指标结果.Values.Any(Function(r) r.错误信息 = "已取消"), "已取消", If(data.状态 = "完成", "部分失败", "失败"))
                End If
                item.Selected = row.选中
                UltraDetailListView1.Items.Add(item)
            Next
        Finally
            UltraDetailListView1.EndUpdate()
        End Try
        刷新全部评分颜色()
    End Sub

    Private Sub 恢复模型选择(state As 质量评测设置)
        Dim name = state.模型
        If String.IsNullOrWhiteSpace(name) Then Return
        Dim index = MCB_模型选择.FindModelIndex(name, state.使用Cuda)
        If index >= 0 Then
            MCB_模型选择.SelectedIndex = index
        ElseIf name.EndsWith(".json", StringComparison.OrdinalIgnoreCase) Then
            ' 离线模型仍保留路径，开始评测时由参数验证提示，不能静默换成 AUTO。
            选中本地Vmaf模型(name)
        Else
            ' 首次扫描前仅恢复显示，不能把上次检测到的模型当作本次已安装。
            Dim model = 解析Vmaf模型显示项(name)
            If model Is Nothing OrElse model.IsNonNeg Then model = New VmafModelDisplayItem With {.ModelValue = name, .IsOtherModel = True}
            model.UseCuda = state.使用Cuda
            model.IsRuntimeDetected = False
            MCB_模型选择.AddDisplayItem(model)
        End If
    End Sub

#End Region

#Region "评测选项与抽样状态"

    Private 指标复选框 As ModernCheckBox()
    Private 阈值框 As ModernTextBox()
    Private 横线 As ExcellentProgressBar()
    Private ReadOnly 抽样项目 As New HashSet(Of 指标类型) From {指标类型.SSIM, 指标类型.VMAF, 指标类型.XPSNR}
    Private 指标提示窗 As FloatingToolTipForm
    Private 正在同步选项 As Boolean = True
    Private 上次汇总方式 As String = "mean"
    Private 上次抽帧间隔 As String = "1"

    Private Sub 显示选项说明(sender As Object, e As MouseEventArgs) Handles HCL_评测项目和掐头去尾说明.请求提示, HCL_极值说明.请求提示
        Dim label = DirectCast(sender, HtmlColorLabel)
        显示评测提示(label, label.ToolTipText, label.PointToScreen(New Point(0, e.Y)), FloatingToolTipSide.Left)
    End Sub

    Private Sub 隐藏选项说明() Handles HCL_评测项目和掐头去尾说明.MouseLeave, HCL_极值说明.MouseLeave
        指标提示窗?.Hide()
    End Sub

    Private Sub 初始化评测选项()
        ' 按指标类型的枚举顺序关联设计器控件。对勾表示全量，横线表示抽样。
        指标复选框 = {MCB_PSNR, MCB_SSIM, MCB_VMAF, MCB_XPSNR}
        阈值框 = {MTB_2SE_PSNR, MTB_2SE_SSIM, MTB_2SE_VMAF, MTB_2SE_XPSNR}
        横线 = {EPB_抽样_PSNR, EPB_抽样_SSIM, EPB_抽样_VMAF, EPB_抽样_XPSNR}
        恢复评测设置()
        For Each metric In 全部指标
            Dim current = metric
            Dim box = 指标复选框(current)
            Dim input = 阈值框(current)
            AddHandler box.CheckedChanged, Sub() 切换评测状态(current)
            AddHandler box.MouseMove, Sub(sender, e) 显示指标说明(current, box.PointToScreen(e.Location))
            AddHandler box.MouseLeave, Sub() 指标提示窗?.Hide()
            AddHandler input.Leave, Sub() 整理阈值(input)
            更新指标外观(current, False)
        Next
        刷新Vmaf附加状态()
        正在同步选项 = False
        评测设置已加载 = True
    End Sub

    Private Sub 更新掐头去尾提示() Handles MCB_掐头去尾.CheckedChanged
        MTB_片头时间戳.WaterText = If(MCB_掐头去尾.Checked, "留空自动判断起点", "留空则从头评测")
        MTB_片尾时间戳.WaterText = If(MCB_掐头去尾.Checked, "留空自动判断终点", "留空则评至共同终点")
    End Sub

    Private Sub 刷新评测配色() Handles Me.Shown
        For Each metric In 全部指标
            更新指标配色(metric)
        Next
    End Sub

    Private Sub 更新指标配色(metric As 指标类型)
        Dim box = 指标复选框(metric)
        Dim sample = 抽样项目.Contains(metric)
        ' 横线时 Checked 为 False。保持动画两端同色，直至下一次关闭才恢复未选底色。
        box.BoxUncheckedBackColor = If(sample OrElse box.Checked, box.BoxCheckedBackColor, MCB_掐头去尾.BoxUncheckedBackColor)
        横线(metric).BackColor1 = box.BoxCheckedBackColor
        横线(metric).FillColor = box.CheckMarkColor
        Dim normal = MTB_片头时间戳.ForeColor
        阈值框(metric).ForeColor = If(sample, normal, Color.FromArgb(128, normal))
    End Sub

    Private Sub 更新指标外观(metric As 指标类型, animate As Boolean)
        Dim sample = 抽样项目.Contains(metric)
        Dim mark = 横线(metric)
        更新指标配色(metric)
        阈值框(metric).Enabled = sample
        mark.Visible = sample
        mark.AnimationDuration = If(sample AndAlso animate, 指标复选框(metric).AnimationDuration, 0)
        mark.Value = If(sample, mark.Maximum, mark.Minimum)
    End Sub

    Private Sub 切换评测状态(metric As 指标类型)
        If 正在同步选项 OrElse 正在评测 Then Return
        Dim box = 指标复选框(metric)
        正在同步选项 = True
        Try
            If 抽样项目.Remove(metric) Then
                box.Checked = True
                If metric = 指标类型.VMAF Then
                    MCB_Pooling.Text = 上次汇总方式
                    MCB_SubSample.Text = 上次抽帧间隔
                End If
            ElseIf box.Checked Then
                If metric = 指标类型.VMAF Then
                    上次汇总方式 = 获取下拉框文本(MCB_Pooling, "mean")
                    上次抽帧间隔 = 获取下拉框文本(MCB_SubSample, "1")
                End If
                抽样项目.Add(metric)
                box.Checked = False
            End If
            更新指标外观(metric, True)
            If metric = 指标类型.VMAF Then 刷新Vmaf附加状态()
            If 指标提示窗 IsNot Nothing AndAlso 指标提示窗.Visible Then 显示指标说明(metric, Cursor.Position)
        Finally
            正在同步选项 = False
        End Try
        安排同步评测设置()
    End Sub

    Private Sub 刷新Vmaf附加状态()
        Dim locked = 抽样项目.Contains(指标类型.VMAF)
        If locked Then
            MCB_Pooling.SelectedIndex = 0
            MCB_SubSample.SelectedIndex = 0
        End If
        MCB_Pooling.Enabled = Not locked AndAlso Not 正在评测
        MCB_SubSample.Enabled = MCB_Pooling.Enabled
    End Sub

    Private Shared Function 整理阈值(input As ModernTextBox) As Boolean
        Dim value As Double
        If Not Double.TryParse(input.Text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, value) OrElse
            Not Double.IsFinite(value) OrElse value < 0 Then Return False
        Dim formatted = 阈值文本(value)
        If Not Double.TryParse(formatted, NumberStyles.Float, CultureInfo.InvariantCulture, value) OrElse Not Double.IsFinite(value) Then Return False
        input.Text = formatted
        Return True
    End Function

    Private Sub 显示指标说明(metric As 指标类型, position As Point)
        If 正在评测 OrElse IsDisposed Then Return
        Dim message As String
        If 抽样项目.Contains(metric) Then
            message = $"{metric}：自适应抽样。2SE 上限填 0 则逐帧计分。点击切换为常规评测。"
        ElseIf 指标复选框(metric).Checked Then
            Dim stride = If(metric = 指标类型.VMAF, 获取Vmaf帧间隔(获取下拉框文本(MCB_SubSample, "1")), 1)
            message = If(stride > 1, $"{metric}：每 {stride} 帧计 1 帧。", $"{metric}：逐帧评测。") & "点击关闭。"
        Else
            message = $"{metric}：已关闭。点击启用自适应抽样。"
        End If
        显示评测提示(HtmlColorLabel9, message, position, FloatingToolTipSide.Right)
    End Sub

    Private Sub 显示评测提示(label As HtmlColorLabel, message As String, position As Point, side As FloatingToolTipSide)
        If 正在评测 OrElse IsDisposed OrElse String.IsNullOrEmpty(message) Then Return
        If 指标提示窗 Is Nothing OrElse 指标提示窗.IsDisposed Then 指标提示窗 = New FloatingToolTipForm(Me)
        Dim style As New FloatingToolTipStyle With {
            .Font = label.Font, .BackColor = label.ToolTipBackColor, .ForeColor = label.ToolTipForeColor,
            .BorderColor = label.ToolTipBorderColor, .BorderSize = label.ToolTipBorderSize,
            .BorderRadius = label.ToolTipBorderRadius, .Padding = label.ToolTipPadding, .MaxWidth = label.ToolTipMaxWidth}
        Dim gap = Math.Max(1, CInt(label.ToolTipGap * 获取Dpi比例()))
        position.Offset(gap, gap)
        指标提示窗.ShowTip(message, position, style, gap * 2, side)
    End Sub

#End Region

    Private Sub Form_v6_集成工具_质量评测_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        可用Vmaf模型 = 构建Vmaf模型显示项(Nothing, False)
        MCB_模型选择.ReplaceDisplayItems(可用Vmaf模型)
        绑定路径下拉框拖拽(MCB_模型选择, 路径下拉框拖拽模式.文件路径,
                         Sub(combo, path) 添加本地Vmaf模型(path))
        初始化评测选项()
        更新Vmaf模型提示()
        调整列宽()
        调整底部按钮布局()
        AddHandler 界面主题_v6.主题已更改, AddressOf 刷新全部评分颜色
        AddHandler 界面主题_v6.主题已更改, AddressOf 刷新评测配色
    End Sub

    Private Sub 质量评测关闭(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        评测同步计时器.Dispose()
        指标提示窗?.Dispose()
        RemoveHandler 界面主题_v6.主题已更改, AddressOf 刷新全部评分颜色
        RemoveHandler 界面主题_v6.主题已更改, AddressOf 刷新评测配色
    End Sub

    Public Async Function 刷新Vmaf模型列表Async(Optional 检查其他模型 As Boolean = False) As Task
        If 正在刷新Vmaf模型列表 OrElse 正在评测 OrElse IsDisposed Then Return
        正在刷新Vmaf模型列表 = True
        MCB_模型选择.Enabled = False
        MB_刷新VMAF模型.Enabled = False
        Try
            Dim query = Await 获取FFmpegVmaf模型列表Async()
            If IsDisposed Then Return
            If query.错误信息 <> "" Then
                If 检查其他模型 Then ExFloatingTip(MCB_模型选择, $"检查其他 VMAF 模型失败：{query.错误信息}", 3000)
                Return
            End If

            Dim previousModel = MCB_模型选择.SelectedModelValue
            Dim previousCuda = MCB_模型选择.SelectedUsesCuda
            Dim displayItems = 构建Vmaf模型显示项(query.模型, query.支持Cuda)
            可用Vmaf模型 = displayItems.ToList()
            Dim otherCount = 0
            If 检查其他模型 OrElse MCB_模型选择.SelectedModel?.IsOtherModel Then
                For Each model In 获取其他Vmaf候选模型(query.模型, displayItems)
                    If Not 检查其他模型 AndAlso Not String.Equals(model, previousModel, StringComparison.OrdinalIgnoreCase) Then Continue For
                    If IsDisposed Then Return
                    If Not Await 验证其他Vmaf模型Async(model) Then Continue For
                    displayItems.Add(New VmafModelDisplayItem With {
                        .ModelValue = model,
                        .IsOtherModel = True,
                        .IsHdr = model.StartsWith("hdr_", StringComparison.OrdinalIgnoreCase)
                    })
                    otherCount += 1
                Next
                If IsDisposed Then Return
            End If

            保留本地Vmaf模型(displayItems, MCB_模型选择.SelectedModel)
            MCB_模型选择.ReplaceDisplayItems(displayItems)
            更新Vmaf模型提示()
            Dim previousIndex = MCB_模型选择.FindModelIndex(previousModel, previousCuda)
            MCB_模型选择.SelectedIndex = If(previousIndex >= 0, previousIndex, MCB_模型选择.FirstModelIndex)
            If 检查其他模型 Then
                显示Vmaf模型检查结果提示(If(otherCount > 0,
                                  $"已找到 {otherCount} 个其他 VMAF 模型，已添加到检查入口下方",
                                  "未检测到可用的其他 VMAF 模型"))
            End If
        Catch ex As Exception When 检查其他模型
            If Not IsDisposed Then ExFloatingTip(MCB_模型选择, $"检查其他 VMAF 模型失败：{ex.Message}", 3000)
        Finally
            正在刷新Vmaf模型列表 = False
            If Not IsDisposed Then
                MCB_模型选择.Enabled = Not 正在评测
                MB_刷新VMAF模型.Enabled = Not 正在评测
            End If
        End Try
    End Function

    Private Sub 显示Vmaf模型检查结果提示(message As String)
        Dim tip As Form = Nothing
        Try
            Dim flags = BindingFlags.Instance Or BindingFlags.Public Or BindingFlags.NonPublic
            Dim theme = DirectCast(GetType(Object).GetMethod("MemberwiseClone", BindingFlags.Instance Or BindingFlags.NonPublic).
                                  Invoke(ExFloatingTipTheme.Current, Nothing), ExFloatingTipTheme)
            theme.MaxWidth = Math.Max(theme.MaxWidth, Vmaf检查结果提示最大宽度)

            ' LakeUI 5.117 的快捷函数仅支持全局主题，单独创建实例以保持其他提示不变。
            Dim tipType = GetType(ExFloatingTipTheme).Assembly.GetType("LakeUI.ExFloatingTipForm", True)
            tip = DirectCast(Activator.CreateInstance(tipType, flags, Nothing,
                             New Object() {message, theme, MCB_模型选择, 3000}, CultureInfo.InvariantCulture), Form)
            tipType.GetMethod("ShowFloating", flags).Invoke(tip, Nothing)
        Catch
            tip?.Dispose()
            ExFloatingTip(MCB_模型选择, message, 3000)
        End Try
    End Sub

    Private Shared Function 获取其他Vmaf候选模型(models As IEnumerable(Of String), listedItems As IEnumerable(Of VmafModelDisplayItem)) As List(Of String)
        Dim listed = New HashSet(Of String)(If(listedItems, Enumerable.Empty(Of VmafModelDisplayItem)()).
                                           Where(Function(item) item IsNot Nothing).
                                           Select(Function(item) item.ModelValue), StringComparer.OrdinalIgnoreCase)
        Return If(models, Enumerable.Empty(Of String)()).Select(Function(model) If(model, "").Trim()).
            Where(Function(model) model <> "" AndAlso Not listed.Contains(model)).
            Distinct(StringComparer.OrdinalIgnoreCase).
            OrderBy(Function(model) model, StringComparer.OrdinalIgnoreCase).ToList()
    End Function

    Private Shared Async Function 验证其他Vmaf模型Async(model As String) As Task(Of Boolean)
        ' 二进制中的名称可能只是残留字符串；用合成画面确认普通 libvmaf 能实际加载，不读取用户视频。
        Dim arguments = $"-nostdin -hide_banner -v error -f lavfi -i color=c=gray:s=192x192:r=1:d=1 -filter_complex ""[0:v]split=2[dist][ref];[dist][ref]libvmaf=model=version={model}:n_threads=1"" -frames:v 1 -f null -"
        Try
            Dim result = Await 运行FFmpeg模型查询Async(获取FFmpeg文件名(), arguments, TimeSpan.FromSeconds(10))
            Return result.ExitCode = 0
        Catch
            Return False
        End Try
    End Function

    Private Shared Sub 保留本地Vmaf模型(items As List(Of VmafModelDisplayItem), previousItem As VmafModelDisplayItem)
        ' 仅本地文件不依赖本轮运行库扫描；已消失的内置模型或 CUDA 项不能沿用旧检测状态。
        If previousItem Is Nothing OrElse Not previousItem.IsLocal Then Return
        If Not items.Any(Function(x) String.Equals(x.ModelValue, previousItem.ModelValue, StringComparison.OrdinalIgnoreCase) AndAlso
                         x.UseCuda = previousItem.UseCuda) Then items.Add(previousItem)
    End Sub

    Private Sub 更新Vmaf模型提示()
        MCB_模型选择.ItemToolTips.Clear()
        For Each group In MCB_模型选择.Models.GroupBy(Function(model) model.DisplayText)
            Dim descriptions = group.Select(AddressOf 获取Vmaf模型说明).ToList()
            ' 提示按显示文本索引；混有非白名单的同名项时不共用简介。
            If descriptions.Any(Function(value) String.IsNullOrWhiteSpace(value)) Then Continue For
            MCB_模型选择.ItemToolTips.Add(group.Key, String.Join(vbCrLf, descriptions.Distinct()))
        Next
    End Sub

    Private Shared Function 获取Vmaf模型说明(model As VmafModelDisplayItem) As String
        If model Is Nothing OrElse model.IsCheckOtherModels OrElse model.IsOtherModel OrElse model.IsLocal Then Return ""
        If model.IsAuto Then Return "按原视频 PQ/HLG 标记优先选择运行库已检测到的 HDR 模型，缺少时回退 SDR 并警告；按分辨率选择 V1，≥48 fps 优先 HFR，同档没有 V1 时回退 V0 NEG。"
        If Not Vmaf简介白名单.Contains(model.ModelValue) Then Return ""
        If 获取Vmaf主版本(model.ModelValue) = 0 Then Return "旧模型，不推荐"
        Dim description = ""
        If model.IsHdr Then
            ' 仅复用相同分类的 SDR 提示文案，不改变实际评测模型。
            Dim descriptionKey = Regex.Replace(model.ModelValue.Substring(4), "^vmaf_v\d+\.\d+\.\d+", "vmaf_v1.0.16", RegexOptions.IgnoreCase Or RegexOptions.CultureInvariant)
            If Vmaf模型描述.TryGetValue(descriptionKey, description) Then Return description.Replace(Vmaf术语说明, "，支持 HDR" & Vmaf术语说明, StringComparison.Ordinal)
            Return "支持 HDR" & Vmaf术语说明
        End If
        Vmaf模型描述.TryGetValue(model.ModelValue, description)
        Return description
    End Function

    Private Shared Sub 检查Vmaf模型可用性(model As VmafModelDisplayItem)
        If model Is Nothing OrElse model.IsAuto OrElse model.IsLocal Then Return
        If model.IsRuntimeDetected Then Return
        If model.IsHdr Then Throw New InvalidOperationException($"当前 FFmpeg 运行库未检测到模型 {model.ModelValue}。此选项来自官方 HDR 模型目录，不代表当前引擎已经支持。请更新具备新 HDR 模型及完整颜色信息传递能力的 FFmpeg/libvmaf 后刷新，或浏览兼容的本地 JSON 模型。")
        Throw New InvalidOperationException($"当前 FFmpeg 运行库未检测到模型 {model.ModelValue}。请刷新模型列表或浏览兼容的本地 JSON 模型；目录可见不代表当前引擎已经支持。")
    End Sub

    Private Async Sub MB_刷新VMAF模型_Click(sender As Object, e As EventArgs) Handles MB_刷新VMAF模型.Click
        Await 刷新Vmaf模型列表Async(True)
    End Sub

    Private Shared Async Function 获取FFmpegVmaf模型列表Async() As Task(Of Vmaf模型查询结果)
        Dim result As New Vmaf模型查询结果()
        Try
            Dim ffmpeg = 获取FFmpeg文件名()
            Dim ffmpegPath = 解析可执行文件实际路径(ffmpeg)

            ' 滤镜能力只需一次 -filters 查询；模型字符串扫描与该查询并行执行。
            ' 这样既避免短命进程 MainModule 的时序竞争，也避免连续启动两个 -h 查询增加刷新延迟。
            Dim filtersTask = 运行FFmpeg模型查询Async(ffmpeg, "-hide_banner -filters", TimeSpan.FromSeconds(10))
            Dim binaryModelsTask As Task(Of List(Of String))
            If ffmpegPath <> "" Then
                binaryModelsTask = Task.Run(Function() 从FFmpeg运行库提取Vmaf模型列表(ffmpegPath))
            Else
                binaryModelsTask = Task.FromResult(New List(Of String)())
            End If

            Dim filtersResult = Await filtersTask
            Dim binaryModels = Await binaryModelsTask
            If filtersResult.ExitCode <> 0 Then
                result.错误信息 = $"FFmpeg 滤镜查询失败（退出码 {filtersResult.ExitCode}）"
                Return result
            End If
            If Not FFmpeg滤镜列表包含(filtersResult.Output, "libvmaf") Then
                result.错误信息 = "当前 FFmpeg 不支持 libvmaf 滤镜"
                Return result
            End If
            If ffmpegPath = "" Then result.错误信息 = "无法定位当前 FFmpeg 的实际文件，不能检查内置模型"

            result.模型 = binaryModels
            result.支持Cuda = FFmpeg滤镜列表包含(filtersResult.Output, "libvmaf_cuda")
            Return result
        Catch ex As Exception
            result.错误信息 = ex.Message
            Return result
        End Try
    End Function

    Private Shared Function FFmpeg滤镜列表包含(output As String, filterName As String) As Boolean
        If String.IsNullOrWhiteSpace(output) OrElse String.IsNullOrWhiteSpace(filterName) Then Return False
        Return Regex.IsMatch(output,
                             $"^\s*\S+\s+{Regex.Escape(filterName)}\s+",
                             RegexOptions.IgnoreCase Or RegexOptions.Multiline Or RegexOptions.CultureInvariant)
    End Function

    Private Shared Function 构建Vmaf模型显示项(models As IEnumerable(Of String), cudaAvailable As Boolean) As List(Of VmafModelDisplayItem)
        Dim baseItems As New List(Of VmafModelDisplayItem)()
        Dim seen As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        If models IsNot Nothing Then
            For Each model In models
                Dim raw = If(model, "").Trim()
                If raw = "" OrElse Not seen.Add(raw) Then Continue For
                Dim item = 解析Vmaf模型显示项(raw)
                ' 非 NEG 模型仅在手动检查通过后，作为其他模型按原名显示。
                If item IsNot Nothing AndAlso Not item.IsNonNeg Then baseItems.Add(item)
            Next
        End If

        ' 官方目录与运行库扫描分开：旧 FFmpeg 也显示 HDR 胶囊，但不能把目录项当成已安装模型。
        For Each model In 官方HdrVmaf模型
            If Not seen.Add(model) Then Continue For
            Dim item = 解析Vmaf模型显示项(model)
            item.IsRuntimeDetected = False
            baseItems.Add(item)
        Next
        baseItems.Sort(AddressOf 比较Vmaf模型显示顺序)

        Dim result As New List(Of VmafModelDisplayItem)()
        For Each item In baseItems
            result.Add(item)

            ' V1 的 CAMBI/SpEED 等特征尚无 CUDA 实现；仅为受支持的 V0 NEG 提供 CUDA 项。
            If Not item.IsHdr AndAlso 获取Vmaf主版本(item.ModelValue) = 0 AndAlso cudaAvailable Then
                result.Add(New VmafModelDisplayItem With {
                    .ModelValue = item.ModelValue,
                    .VersionLabel = item.VersionLabel,
                    .Is4K = item.Is4K,
                    .ViewingDistanceLabel = item.ViewingDistanceLabel,
                    .IsHfr = item.IsHfr,
                    .IsRuntimeDetected = item.IsRuntimeDetected,
                    .UseCuda = True
                })
            End If
        Next
        Return result
    End Function

    Private Shared Function 解析Vmaf模型显示项(model As String) As VmafModelDisplayItem
        Dim raw = If(model, "").Trim()
        If raw = "" Then Return Nothing
        Dim lower = raw.ToLowerInvariant()

        ' float 与 bootstrap(b) 模型属于兼容/研究分支，不进入面向普通用户的模型列表。
        Dim modelName = If(lower.StartsWith("hdr_", StringComparison.Ordinal), lower.Substring(4), lower)
        If modelName.StartsWith("vmaf_float_", StringComparison.Ordinal) OrElse
           Regex.IsMatch(modelName, "^vmaf_(?:float_)?b_", RegexOptions.CultureInvariant) Then Return Nothing

        Dim versionMatch = Regex.Match(lower,
                                       "(?:^|_)v(?<major>\d+)\.(?<minor>\d+)\.(?<patch>\d+)(?<neg>neg)?(?:_|$)",
                                       RegexOptions.CultureInvariant)
        If Not versionMatch.Success Then Return Nothing

        Dim major As Integer
        If Not Integer.TryParse(versionMatch.Groups("major").Value, NumberStyles.None, CultureInfo.InvariantCulture, major) Then Return Nothing
        Dim distanceMatch = Regex.Match(lower,
                                        "(?:^|_)(?<whole>\d+)d(?<fraction>\d+)h(?:_|$)",
                                        RegexOptions.CultureInvariant)

        Return New VmafModelDisplayItem With {
            .ModelValue = raw,
            .VersionLabel = $"V{major.ToString(CultureInfo.InvariantCulture)}",
            .Is4K = lower.Contains("_4k_", StringComparison.Ordinal) OrElse
                    lower.Contains("_2160", StringComparison.Ordinal),
            .ViewingDistanceLabel = If(distanceMatch.Success, 格式化Vmaf观看距离(distanceMatch), ""),
            .IsHfr = lower.Contains("_hfr_", StringComparison.Ordinal),
            .IsHdr = lower.StartsWith("hdr_vmaf_", StringComparison.Ordinal),
            .IsNonNeg = major = 0 AndAlso Not versionMatch.Groups("neg").Success
        }
    End Function

    Private Shared Function 格式化Vmaf观看距离(distanceMatch As Match) As String
        Dim whole = distanceMatch.Groups("whole").Value
        Dim fraction = distanceMatch.Groups("fraction").Value.TrimEnd("0"c)
        If fraction = "" Then Return whole & "H"
        Return whole & "." & fraction & "H"
    End Function

    Private Shared Function 获取Vmaf主版本(model As String) As Integer
        Dim match = Regex.Match(If(model, ""), "(?:^|_)v(?<major>\d+)\.", RegexOptions.IgnoreCase Or RegexOptions.CultureInvariant)
        Dim value As Integer
        If match.Success AndAlso Integer.TryParse(match.Groups("major").Value, NumberStyles.None, CultureInfo.InvariantCulture, value) Then Return value
        Return -1
    End Function

    Private Shared Function 比较Vmaf模型显示顺序(left As VmafModelDisplayItem, right As VmafModelDisplayItem) As Integer
        Dim versionCompare = 获取Vmaf主版本(right.ModelValue).CompareTo(获取Vmaf主版本(left.ModelValue))
        If versionCompare <> 0 Then Return versionCompare

        Dim hdrCompare = left.IsHdr.CompareTo(right.IsHdr)
        If hdrCompare <> 0 Then Return hdrCompare

        Dim hfrCompare = left.IsHfr.CompareTo(right.IsHfr)
        If hfrCompare <> 0 Then Return hfrCompare

        Dim resolutionCompare = left.Is4K.CompareTo(right.Is4K)
        If resolutionCompare <> 0 Then Return resolutionCompare

        Dim distanceCompare = StringComparer.OrdinalIgnoreCase.Compare(left.ViewingDistanceLabel, right.ViewingDistanceLabel)
        If distanceCompare <> 0 Then Return distanceCompare

        Return StringComparer.OrdinalIgnoreCase.Compare(left.ModelValue, right.ModelValue)
    End Function

    Private Shared Function 解析AutoVmaf模型(items As IEnumerable(Of VmafModelDisplayItem), width As Integer, height As Integer, fps As Double, ByRef note As String, Optional isHdr As Boolean = False) As VmafModelDisplayItem
        If width <= 0 OrElse height <= 0 Then Throw New InvalidOperationException("无法读取原视频尺寸，不能自动选择 VMAF 模型。请检查原视频或手动选择模型。")
        Dim is4K = Math.Max(width, height) > 2560 OrElse Math.Min(width, height) > 1440
        Dim highFrameRate = Double.IsFinite(fps) AndAlso fps >= 48
        Dim candidates = If(items, Enumerable.Empty(Of VmafModelDisplayItem)()).
            Where(Function(x) Not x.IsAuto AndAlso Not x.IsLocal AndAlso Not x.IsCheckOtherModels AndAlso Not x.IsOtherModel AndAlso Not x.IsNonNeg AndAlso Not x.UseCuda AndAlso x.IsRuntimeDetected AndAlso x.Is4K = is4K).ToList()
        Dim selected As VmafModelDisplayItem = Nothing
        If isHdr Then selected = 选择同档Vmaf模型(candidates.Where(Function(x) x.IsHdr), is4K, highFrameRate)
        If selected Is Nothing Then selected = 选择同档Vmaf模型(candidates.Where(Function(x) Not x.IsHdr), is4K, highFrameRate)
        If selected Is Nothing Then Throw New InvalidOperationException($"未找到{If(is4K, "4K", "非4K")}档适用的 V1 或 V0 NEG 模型。请刷新模型列表、更新 FFmpeg 或手动选择模型。")
        note = $"AUTO → {selected.DisplayText}（{selected.ModelValue}）"
        If isHdr AndAlso Not selected.IsHdr Then note &= "；警告：原视频为 HDR，但缺少同档 HDR 模型，已回退 SDR；分数不代表经过 HDR 校准的感知质量，建议更新 FFmpeg 后使用 HDR 模型"
        If 获取Vmaf主版本(selected.ModelValue) = 0 Then note &= "；同分辨率缺少适用 V1，已回退 V0 NEG"
        If highFrameRate AndAlso Not selected.IsHfr Then note &= "；缺少匹配的 HFR 模型，使用普通模型"
        If Not Double.IsFinite(fps) OrElse fps <= 0 Then note &= "；无法读取帧率，使用普通模型"
        If Double.IsFinite(fps) AndAlso fps > 60 Then note &= "；HFR 比普通版更合理，但已超出其明确的约 50/60 fps 校准区间，结果仅供参考。"
        Return selected
    End Function

    Private Shared Function 选择同档Vmaf模型(candidates As IEnumerable(Of VmafModelDisplayItem), is4K As Boolean, highFrameRate As Boolean) As VmafModelDisplayItem
        Dim selected = candidates.Where(Function(x) 获取Vmaf主版本(x.ModelValue) = 1 AndAlso (highFrameRate OrElse Not x.IsHfr)).
            OrderByDescending(Function(x) highFrameRate AndAlso x.IsHfr).
            ThenBy(Function(x) If(x.ViewingDistanceLabel = If(is4K, "1.5H", "3H"), 0, 1)).
            ThenByDescending(Function(x) Version.Parse(Regex.Match(x.ModelValue, "\d+\.\d+\.\d+").Value)).
            ThenBy(Function(x) x.ModelValue, StringComparer.OrdinalIgnoreCase).FirstOrDefault()
        If selected IsNot Nothing Then Return selected
        Return candidates.Where(Function(x) 获取Vmaf主版本(x.ModelValue) = 0 AndAlso x.ModelValue.Contains("neg", StringComparison.OrdinalIgnoreCase)).
            OrderByDescending(Function(x) Version.Parse(Regex.Match(x.ModelValue, "\d+\.\d+\.\d+").Value)).FirstOrDefault()
    End Function

    Private Shared Function 是Hdr视频(info As 视频流信息) As Boolean
        Select Case 清理色彩值(info?.色彩传递)
            Case "smpte2084", "arib-std-b67", "pq", "hlg"
                Return True
            Case Else
                Return False
        End Select
    End Function

    Private Shared Function 有视频尺寸(info As 视频流信息) As Boolean
        Return info IsNot Nothing AndAlso info.宽度 > 0 AndAlso info.高度 > 0
    End Function

    Private Shared Function 是已探测非Hdr源(info As 视频流信息) As Boolean
        Return 有视频尺寸(info) AndAlso Not 是Hdr视频(info)
    End Function

    Private Shared Function 从FFmpeg运行库提取Vmaf模型列表(ffmpegPath As String) As List(Of String)
        Dim result As New List(Of String)()
        If String.IsNullOrWhiteSpace(ffmpegPath) OrElse Not File.Exists(ffmpegPath) Then Return result

        Dim files As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase) From {ffmpegPath}
        Try
            Dim directory = Path.GetDirectoryName(ffmpegPath)
            If String.IsNullOrWhiteSpace(directory) Then Return result
            For Each pattern In {"avfilter*.dll", "libavfilter*.dll", "libvmaf*.dll"}
                For Each file In System.IO.Directory.EnumerateFiles(directory, pattern, SearchOption.TopDirectoryOnly)
                    files.Add(file)
                Next
            Next
        Catch
        End Try

        For Each file In files
            Try
                Dim info As New FileInfo(file)
                If info.Length <= 0 OrElse info.Length > 256L * 1024L * 1024L Then Continue For
                Dim content = Encoding.ASCII.GetString(System.IO.File.ReadAllBytes(file))
                For Each modelMatch As Match In Regex.Matches(
                    content,
                    "(?<![A-Za-z0-9_])(?<value>(?:hdr_)?vmaf_[A-Za-z0-9_]*v\d+\.\d+\.\d+[A-Za-z0-9]*(?:_[A-Za-z0-9]+)*)",
                    RegexOptions.IgnoreCase Or RegexOptions.CultureInvariant)
                    Dim model = modelMatch.Groups("value").Value
                    If Not result.Contains(model, StringComparer.OrdinalIgnoreCase) Then result.Add(model)
                Next
            Catch
            End Try
        Next

        result.Sort(StringComparer.OrdinalIgnoreCase)
        Return result
    End Function

    Private Shared Async Function 运行FFmpeg模型查询Async(ffmpeg As String, arguments As String, timeoutValue As TimeSpan) As Task(Of 进程运行结果)
        Using process As New Process(), timeout As New CancellationTokenSource(timeoutValue)
            process.StartInfo.FileName = ffmpeg
            process.StartInfo.Arguments = arguments
            process.StartInfo.UseShellExecute = False
            process.StartInfo.RedirectStandardOutput = True
            process.StartInfo.RedirectStandardError = True
            process.StartInfo.StandardOutputEncoding = Encoding.UTF8
            process.StartInfo.StandardErrorEncoding = Encoding.UTF8
            process.StartInfo.CreateNoWindow = True

            Using registration = timeout.Token.Register(Sub()
                                                            Try
                                                                If Not process.HasExited Then process.Kill()
                                                            Catch
                                                            End Try
                                                        End Sub)
                process.Start()
                Dim stdoutTask = process.StandardOutput.ReadToEndAsync(timeout.Token)
                Dim stderrTask = process.StandardError.ReadToEndAsync(timeout.Token)
                Await process.WaitForExitAsync(timeout.Token)
                Dim stdout = Await stdoutTask
                Dim stderr = Await stderrTask
                Return New 进程运行结果 With {.ExitCode = process.ExitCode, .Output = stdout & vbCrLf & stderr}
            End Using
        End Using
    End Function

    Private Shared Function 解析FFmpegVmaf模型列表(output As String) As List(Of String)
        Dim result As New List(Of String)()
        Dim optionMatch = Regex.Match(
            If(output, ""),
            "^\s*model\s+<string>.*?\(default\s+""(?<value>[^""]+)""\)",
            RegexOptions.IgnoreCase Or RegexOptions.Multiline Or RegexOptions.CultureInvariant)
        If Not optionMatch.Success Then Return result

        For Each versionMatch As Match In Regex.Matches(
            optionMatch.Groups("value").Value,
            "(?:^|\|)version=(?<value>[^:|]+)",
            RegexOptions.IgnoreCase Or RegexOptions.CultureInvariant)
            Dim model = versionMatch.Groups("value").Value.Trim()
            If model <> "" AndAlso Not result.Contains(model, StringComparer.OrdinalIgnoreCase) Then result.Add(model)
        Next
        Return result
    End Function

    Private Async Sub MCB_模型选择_CheckOtherModelsRequested(sender As Object, e As EventArgs) Handles MCB_模型选择.CheckOtherModelsRequested
        If 正在选择本地模型 Then Return
        Await 刷新Vmaf模型列表Async(True)
    End Sub

    Private Sub MCB_模型选择_BrowseRequested(sender As Object, e As EventArgs) Handles MCB_模型选择.BrowseRequested
        If 正在选择本地模型 OrElse 正在刷新Vmaf模型列表 Then Exit Sub
        选择本地Vmaf模型()
    End Sub

    Private Sub 选择本地Vmaf模型()
        正在选择本地模型 = True
        Try
            Using dialog As New OpenFileDialog With {.Multiselect = False, .Filter = "VMAF 模型 JSON 文件|*.json|所有文件|*.*"}
                If dialog.ShowDialog(Me) = DialogResult.OK Then
                    添加本地Vmaf模型(dialog.FileName)
                End If
            End Using
        Finally
            正在选择本地模型 = False
        End Try
    End Sub

    Private Sub 添加本地Vmaf模型(path As String)
        Dim modelPath = If(path, "").Trim()
        If Not 是否有效本地Vmaf模型(modelPath) Then
            选中首个Vmaf模型()
            ExFloatingTip(MCB_模型选择, "请选择 VMAF 模型 JSON 文件", 1800)
            Exit Sub
        End If

        选中本地Vmaf模型(modelPath)
    End Sub

    Private Sub 选中本地Vmaf模型(modelPath As String)
        MCB_模型选择.AddDisplayItem(New VmafModelDisplayItem With {
            .ModelValue = modelPath,
            .IsLocal = True,
            .IsHdr = System.IO.Path.GetFileName(modelPath).StartsWith("hdr_vmaf_", StringComparison.OrdinalIgnoreCase)
        })
    End Sub

    Private Sub 选中首个Vmaf模型()
        If MCB_模型选择.FirstModelIndex >= 0 Then
            MCB_模型选择.SelectedIndex = MCB_模型选择.FirstModelIndex
        Else
            MCB_模型选择.SelectedIndex = -1
            MCB_模型选择.Text = ""
            清空Vmaf附加选项()
        End If
    End Sub

    Private Shared Function 是否有效本地Vmaf模型(path As String) As Boolean
        Return Not String.IsNullOrWhiteSpace(path) AndAlso
               String.Equals(System.IO.Path.GetExtension(path), ".json", StringComparison.OrdinalIgnoreCase) AndAlso
               File.Exists(path)
    End Function

    Private Sub 清空Vmaf附加选项()
        MCB_Pooling.SelectedIndex = If(MCB_Pooling.Items.Count > 0, 0, -1)
        MCB_SubSample.SelectedIndex = If(MCB_SubSample.Items.Count > 0, 0, -1)
    End Sub

    Private Sub 文件拖入事件(sender As Object, e As DragEventArgs) Handles MyBase.DragEnter, ModernPanel1.DragEnter, Panel1.DragEnter,
            MTB_原视频文件路径.DragEnter, UltraDetailListView1.DragEnter, Panel6.DragEnter
        e.Effect = If(获取拖入文件(e).Count > 0, DragDropEffects.Copy, DragDropEffects.None)
    End Sub

    Private Sub 文件放下事件(sender As Object, e As DragEventArgs) Handles MyBase.DragDrop, ModernPanel1.DragDrop, Panel1.DragDrop,
            MTB_原视频文件路径.DragDrop, UltraDetailListView1.DragDrop, Panel6.DragDrop
        If 正在评测 Then Return
        Dim files = 获取拖入文件(e)
        If files.Count = 0 Then Exit Sub
        If sender Is Panel1 OrElse sender Is MTB_原视频文件路径 Then
            MTB_原视频文件路径.Text = files(0)
        Else
            添加文件(files)
        End If
    End Sub

    Private Function 获取拖入文件(e As DragEventArgs) As List(Of String)
        If e Is Nothing OrElse e.Data Is Nothing OrElse Not e.Data.GetDataPresent(DataFormats.FileDrop) Then Return New List(Of String)
        Dim paths = TryCast(e.Data.GetData(DataFormats.FileDrop), String())
        If paths Is Nothing Then Return New List(Of String)
        Return 展开文件路径(paths)
    End Function

    Private Function 展开文件路径(paths As IEnumerable(Of String)) As List(Of String)
        Dim result As New List(Of String)
        If paths Is Nothing Then Return result

        For Each raw In paths
            If String.IsNullOrWhiteSpace(raw) Then Continue For
            Try
                If Directory.Exists(raw) Then
                    result.AddRange(Directory.GetFiles(raw, "*", SearchOption.TopDirectoryOnly).OrderBy(Function(x) x, StringComparer.CurrentCultureIgnoreCase))
                ElseIf File.Exists(raw) Then
                    result.Add(raw)
                End If
            Catch ex As Exception
                ExFloatingTip(UltraDetailListView1, $"读取路径失败：{ex.Message}", 2200)
            End Try
        Next

        Return result
    End Function

    Private Sub 添加文件(files As IEnumerable(Of String))
        If files Is Nothing Then Exit Sub
        Dim fileList = files.Where(Function(x) Not String.IsNullOrWhiteSpace(x) AndAlso File.Exists(x)).ToList()
        If fileList.Count = 0 Then Exit Sub

        Dim existingPaths = New HashSet(Of String)(
            UltraDetailListView1.Items.Select(Function(item) 获取项数据(item).文件路径),
            StringComparer.OrdinalIgnoreCase)
        UltraDetailListView1.BeginUpdate()
        Try
            For Each file In fileList
                If Not existingPaths.Add(file) Then Continue For
                Dim data As New 评测文件数据 With {.文件路径 = file}
                If 是图片扩展名(file) Then data.体积或码率 = 大小文本(New FileInfo(file).Length, True)
                UltraDetailListView1.Items.Add(创建文件项(data))
            Next
        Finally
            UltraDetailListView1.EndUpdate()
        End Try

        安排同步评测设置()
        If UltraDetailListView1.Items.Count > 0 Then UltraDetailListView1.SelectedIndex = UltraDetailListView1.Items.Count - 1
        调整列宽()
        刷新图表()
    End Sub

    Private Function 创建文件项(data As 评测文件数据) As UltraDetailListView.ListItem
        Return New UltraDetailListView.ListItem(
            New UltraDetailListView.ListSubItem(Path.GetFileName(data.文件路径)),
            New UltraDetailListView.ListSubItem(If(data.体积或码率 = "", "—", data.体积或码率)),
            New UltraDetailListView.ListSubItem("未评测"),
            New UltraDetailListView.ListSubItem("未评测"),
            New UltraDetailListView.ListSubItem("未评测"),
            New UltraDetailListView.ListSubItem("未评测")
        ) With {.Tag = data}
    End Function

    Private Function 获取项数据(item As UltraDetailListView.ListItem) As 评测文件数据
        If item Is Nothing Then Return New 评测文件数据()
        Dim data = TryCast(item.Tag, 评测文件数据)
        If data IsNot Nothing Then Return data
        data = New 评测文件数据 With {.文件路径 = If(item.SubItems.Count > 文件列, item.SubItems(文件列).Text, "")}
        item.Tag = data
        Return data
    End Function

    Private Sub MB_选择原视频_Click(sender As Object, e As EventArgs) Handles MB_选择原视频.Click
        Using d As New OpenFileDialog With {.Multiselect = False, .Filter = "所有文件|*.*"}
            If d.ShowDialog(Me) = DialogResult.OK Then MTB_原视频文件路径.Text = d.FileName
        End Using
    End Sub

    Private Sub MB_添加对比视频_Click(sender As Object, e As EventArgs) Handles MB_添加对比视频.Click
        Using d As New OpenFileDialog With {.Multiselect = True, .Filter = "所有文件|*.*"}
            If d.ShowDialog(Me) = DialogResult.OK Then 添加文件(d.FileNames)
        End Using
    End Sub

    Private Async Sub MB_开始评测_Click(sender As Object, e As EventArgs) Handles MB_开始评测.Click
        If 正在评测 Then
            取消当前评测()
            Exit Sub
        End If
        Dim metrics = 全部指标.Where(Function(metric) 指标复选框(metric).Checked OrElse 抽样项目.Contains(metric)).ToList()
        If Not 验证评测参数(metrics) OrElse 正在刷新Vmaf模型列表 Then Return

        Dim itemsToRun = 获取待评测项()
        Dim overwriteDecision = 获取覆盖已有成绩决策(itemsToRun, metrics)
        If overwriteDecision = 覆盖已有成绩决策.取消任务 Then Exit Sub

        开始新的评测记录(metrics, itemsToRun)
        正在评测 = True
        取消令牌源 = New CancellationTokenSource()
        设置运行状态(True)
        Dim runStatus = "完成"
        Try
            Await 开始评测Async(取消令牌源.Token, metrics, itemsToRun, overwriteDecision)
            If itemsToRun.Any(Function(item) 获取项数据(item).状态 <> "完成") Then
                runStatus = If(itemsToRun.All(Function(item) 获取项数据(item).状态 = "失败"), "失败", "部分失败")
            End If
        Catch ex As OperationCanceledException
            runStatus = "已取消"
            追加评测记录("评测已取消")
            标记未完成项为已取消(metrics)
            刷新全部评分颜色()
        Catch ex As Exception
            runStatus = "失败"
            For Each item In itemsToRun
                If 获取项数据(item).状态 = "等待" OrElse 获取项数据(item).状态 = "处理中" Then
                    标记文件失败(item, metrics, overwriteDecision = 覆盖已有成绩决策.覆盖, ex.Message)
                End If
            Next
            ExFloatingTip(MB_开始评测, ex.Message, 2800)
            追加评测记录($"评测异常：{ex.Message}")
        Finally
            结束当前评测记录(runStatus, metrics, itemsToRun)
            取消令牌源?.Dispose()
            取消令牌源 = Nothing
            正在评测 = False
            设置运行状态(False)
            安排同步评测设置()
            调整列宽()
            刷新图表()
        End Try
    End Sub

    Private Function 验证评测参数(metrics As List(Of 指标类型)) As Boolean
        If String.IsNullOrWhiteSpace(MTB_原视频文件路径.Text) Then
            ExFloatingTip(MTB_原视频文件路径, "请先选择原视频", 1800)
            Return False
        End If
        If Not File.Exists(MTB_原视频文件路径.Text.Trim()) Then
            ExFloatingTip(MTB_原视频文件路径, "原视频文件不存在", 1800)
            Return False
        End If
        If UltraDetailListView1.Items.Count = 0 Then
            ExFloatingTip(UltraDetailListView1, "请先添加对比文件", 1800)
            Return False
        End If
        If metrics.Count = 0 Then
            ExFloatingTip(Panel3, "请至少选择一个评测项目", 1800)
            Return False
        End If
        If metrics.Contains(指标类型.VMAF) Then
            Dim selectedModel = MCB_模型选择.SelectedModelValue
            If selectedModel.EndsWith(".json", StringComparison.OrdinalIgnoreCase) AndAlso Not 是否有效本地Vmaf模型(selectedModel) Then
                ExFloatingTip(MCB_模型选择, "本地 VMAF 模型文件不存在或不是 JSON 文件", 2200)
                Return False
            End If
        End If
        For Each item In UltraDetailListView1.Items
            Dim pathValue = 获取项数据(item).文件路径
            If Not File.Exists(pathValue) Then
                ExFloatingTip(UltraDetailListView1, $"文件不存在：{pathValue}", 2600)
                Return False
            End If
        Next
        If Not 验证时间文本(MTB_片头时间戳.Text, "片头时间戳", MTB_片头时间戳) Then Return False
        If Not 验证时间文本(MTB_片尾时间戳.Text, "片尾时间戳", MTB_片尾时间戳) Then Return False
        If MTB_片尾时间戳.Text.Trim() <> "" AndAlso 解析秒数(MTB_片尾时间戳.Text) <= 解析秒数(MTB_片头时间戳.Text) Then
            ExFloatingTip(MTB_片尾时间戳, "片尾时间戳必须晚于片头时间戳", 2000)
            Return False
        End If
        For Each metric In 抽样项目
            If Not 整理阈值(阈值框(metric)) Then
                ExFloatingTip(阈值框(metric), "2SE 上限必须是非负数，0 表示逐帧评测", 2000)
                Return False
            End If
        Next
        Return True
    End Function

    Private Function 验证时间文本(value As String, label As String, target As Control) As Boolean
        Dim text = If(value, "").Trim()
        If text = "" Then Return True
        Dim seconds As Decimal
        If 尝试解析时间秒数(text, seconds) Then Return True
        ExFloatingTip(target, $"{label}格式无效，可填写秒数、分:秒 或 时:分:秒", 2200)
        Return False
    End Function

    Private Function 获取评测起始索引() As Integer
        If UltraDetailListView1.SelectedItems.Count = 0 Then Return 0

        For i = 0 To UltraDetailListView1.Items.Count - 1
            For Each selectedItem In UltraDetailListView1.SelectedItems
                If Object.ReferenceEquals(selectedItem, UltraDetailListView1.Items(i)) Then Return i
            Next
        Next
        Return 0
    End Function

    Private Function 获取待评测项() As List(Of UltraDetailListView.ListItem)
        Dim result As New List(Of UltraDetailListView.ListItem)
        If UltraDetailListView1.Items.Count = 0 Then Return result

        For i = 获取评测起始索引() To UltraDetailListView1.Items.Count - 1
            result.Add(UltraDetailListView1.Items(i))
        Next
        Return result
    End Function

    Private Shared Function 指标已有成绩(data As 评测文件数据, metric As 指标类型) As Boolean
        If data Is Nothing Then Return False
        Dim result As 指标结果数据 = Nothing
        Return data.指标结果.TryGetValue(metric, result) AndAlso result IsNot Nothing AndAlso result.成功
    End Function

    <CodeAnalysis.SuppressMessage("Performance", "CA1861:不要将常量数组作为参数", Justification:="<挂起>")>
    Private Function 获取覆盖已有成绩决策(items As List(Of UltraDetailListView.ListItem), metrics As List(Of 指标类型)) As 覆盖已有成绩决策
        Dim overwriteCount As Integer = 0
        获取即将覆盖成绩签名(items, metrics, overwriteCount)
        If overwriteCount = 0 Then Return 覆盖已有成绩决策.覆盖

        Dim result = ExFloatingBox(
            MB_开始评测,
            $"检测到 {overwriteCount} 个已勾选项目已经有成绩。请选择是否覆盖已有对应成绩；点其他地方将取消本次任务。",
            {"确认覆盖", "不覆盖"},
            MsgBoxStyle.Question,
            1)
        Select Case result
            Case 0
                Return 覆盖已有成绩决策.覆盖
            Case 1
                Return 覆盖已有成绩决策.不覆盖
            Case Else
                Return 覆盖已有成绩决策.取消任务
        End Select
    End Function

    Private Function 获取即将覆盖成绩签名(items As IEnumerable(Of UltraDetailListView.ListItem), metrics As IEnumerable(Of 指标类型), ByRef overwriteCount As Integer) As String
        overwriteCount = 0
        Dim result As New List(Of String)
        If items Is Nothing OrElse metrics Is Nothing Then Return ""

        Dim metricList = metrics.ToList()
        For Each item In items
            Dim data = 获取项数据(item)
            For Each metric In metricList
                If Not 指标已有成绩(data, metric) Then Continue For
                result.Add($"{data.文件路径}{vbTab}{metric}")
                overwriteCount += 1
            Next
        Next

        Return String.Join(vbLf, result)
    End Function

    Private Sub 开始新的评测记录(metrics As IEnumerable(Of 指标类型), items As IEnumerable(Of UltraDetailListView.ListItem))
        Dim sb As New StringBuilder()
        sb.AppendLine("3FUI 质量评测记录")
        sb.AppendLine($"开始时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss}")
        sb.AppendLine($"原视频：{MTB_原视频文件路径.Text.Trim()}")
        sb.AppendLine($"评测项目：{String.Join(", ", metrics.Select(Function(metric) 获取指标名称(metric)))}")
        For Each metric In metrics
            If 抽样项目.Contains(metric) Then sb.AppendLine($"{metric} 2SE 上限：{阈值框(metric).Text}")
        Next
        sb.AppendLine($"掐头去尾：{If(MCB_掐头去尾.Checked, "开启", "关闭")}，{MCB_去极值.Text}：{If(MCB_去极值.Checked, "开启", "关闭")}")
        If metrics.Contains(指标类型.VMAF) Then
            sb.AppendLine($"VMAF 汇总方式：{获取下拉框文本(MCB_Pooling, "mean")}，SubSample：{获取下拉框文本(MCB_SubSample, "1")}")
        End If
        sb.AppendLine("待评测文件：")
        For Each item In items
            sb.AppendLine($"  {获取项数据(item).文件路径}")
        Next
        sb.AppendLine()

        SyncLock 评测记录锁
            当前评测记录 = sb
            最后评测记录 = ""
        End SyncLock
    End Sub

    Private Sub 追加评测记录(text As String)
        SyncLock 评测记录锁
            If 当前评测记录 Is Nothing Then Exit Sub
            当前评测记录.AppendLine(text)
        End SyncLock
    End Sub

    Private Sub 追加最终成绩记录(metrics As IEnumerable(Of 指标类型), items As IEnumerable(Of UltraDetailListView.ListItem))
        追加评测记录("")
        追加评测记录("最终成绩")
        For Each item In items
            Dim data = 获取项数据(item)
            追加评测记录($"文件：{data.文件路径}")
            追加评测记录($"码率/体积：{data.体积或码率}")
            追加评测记录($"状态：{data.状态}")
            For Each metric In metrics
                Dim result As 指标结果数据 = Nothing
                data.指标结果.TryGetValue(metric, result)
                追加评测记录($"  {获取指标名称(metric)}：{格式化指标记录(metric, result)}")
            Next
        Next
    End Sub

    Private Sub 结束当前评测记录(status As String, metrics As IEnumerable(Of 指标类型), items As IEnumerable(Of UltraDetailListView.ListItem))
        If 当前评测记录 Is Nothing Then Exit Sub
        追加评测记录("")
        追加评测记录($"结束时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss}")
        追加评测记录($"结束状态：{status}")
        追加最终成绩记录(metrics, items)
        SyncLock 评测记录锁
            最后评测记录 = 当前评测记录.ToString()
            当前评测记录 = Nothing
        End SyncLock
    End Sub

    Private Async Function 开始评测Async(token As CancellationToken, metrics As List(Of 指标类型), itemsToRun As List(Of UltraDetailListView.ListItem), overwriteDecision As 覆盖已有成绩决策) As Task
        Dim reference = MTB_原视频文件路径.Text.Trim()
        Dim referenceInfo = Await 获取视频流信息Async(reference, token)
        本轮Vmaf模型 = Nothing
        本轮Vmaf说明 = ""
        本轮Vmaf错误 = ""
        If metrics.Contains(指标类型.VMAF) Then
            Try
                token.ThrowIfCancellationRequested()
                本轮Vmaf模型 = MCB_模型选择.SelectedModel
                If 本轮Vmaf模型 Is Nothing Then Throw New InvalidOperationException("请选择 VMAF 模型。")
                If 本轮Vmaf模型.IsAuto Then
                    本轮Vmaf模型 = 解析AutoVmaf模型(可用Vmaf模型, referenceInfo.宽度, referenceInfo.高度, 解析帧率值(referenceInfo.帧率), 本轮Vmaf说明, 是Hdr视频(referenceInfo))
                Else
                    本轮Vmaf说明 = $"手动模型：{本轮Vmaf模型.ModelValue}{If(本轮Vmaf模型.UseCuda, " · CUDA", "") }"
                    If 解析帧率值(referenceInfo.帧率) > 60 Then 本轮Vmaf说明 &= "；HFR 比普通版更合理，但已超出其明确的约 50/60 fps 校准区间，结果仅供参考。"
                End If
                检查Vmaf模型可用性(本轮Vmaf模型)
            Catch ex As OperationCanceledException When token.IsCancellationRequested
                Throw
            Catch ex As Exception
                本轮Vmaf错误 = $"VMAF 模型准备失败：{ex.Message}"
                本轮Vmaf说明 = 本轮Vmaf错误
            End Try
            追加评测记录(本轮Vmaf说明)
        End If
        Dim overwriteExisting = overwriteDecision = 覆盖已有成绩决策.覆盖

        For Each item In itemsToRun
            Dim data = 获取项数据(item)
            data.状态 = "等待"
            data.最近错误 = ""
            For Each metric In metrics
                If overwriteExisting OrElse Not 指标已有成绩(data, metric) Then 设置指标文本(item, metric, "等待")
            Next
        Next
        刷新全部评分颜色()

        Await 评测候选Async(reference, referenceInfo, itemsToRun, metrics, overwriteExisting, token)
    End Function

#Region "准备评测任务与更新进度"

    Private Function 准备评分项(pair As 候选任务, metric As 指标类型, oddAllowed As Boolean) As 评分项
        Dim job As New 评分项 With {.文件 = pair, .类型 = metric}
        Dim result = job.结果
        Dim primary = If(metric = 指标类型.XPSNR, pair.参考, pair.对比)
        result.评测帧率 = primary.帧率
        result.原始首帧号 = If(metric = 指标类型.XPSNR, pair.参考首帧, pair.对比首帧)
        result.评测起始秒数 = If(pair.同步, primary.相对时间(result.原始首帧号), pair.起点) / 1000000.0
        If 抽样项目.Contains(metric) AndAlso Not primary.图片 Then
            job.上限 = Double.Parse(阈值框(metric).Text, CultureInfo.InvariantCulture)
            If job.抽样 AndAlso Not pair.同步 Then result.错误信息 = "无法对齐抽样帧，请检查帧率和时间戳，或将 2SE 上限设为 0"
        End If
        If metric = 指标类型.VMAF Then
            job.Pool = 获取下拉框文本(MCB_Pooling, "mean")
            result.帧间隔 = 获取Vmaf帧间隔(获取下拉框文本(MCB_SubSample, "1"))
            result.实际模型 = If(本轮Vmaf模型?.IsAuto = False, 本轮Vmaf模型.ModelValue, "")
            result.模型说明 = 本轮Vmaf说明
            If 本轮Vmaf错误 <> "" Then
                result.错误信息 = 本轮Vmaf错误
            ElseIf Not 有视频尺寸(pair.参考信息) OrElse Not 有视频尺寸(pair.对比信息) Then
                result.错误信息 = "无法读取原视频或对比视频的尺寸，不能进行 VMAF 对齐"
            ElseIf Not oddAllowed AndAlso (有奇数边(pair.参考信息) OrElse 有奇数边(pair.对比信息)) Then
                result.错误信息 = Vmaf奇数边错误
            ElseIf 本轮Vmaf模型.IsHdr AndAlso (是已探测非Hdr源(pair.参考信息) OrElse 是已探测非Hdr源(pair.对比信息)) Then
                result.错误信息 = Vmaf非Hdr源错误
            End If
        End If
        Return job
    End Function

    Private Shared Function 可按帧配对(pair As 候选任务) As Boolean
        Dim a = pair.参考, b = pair.对比
        If a.图片 AndAlso b.图片 Then Return True
        If Not a.可抽样 OrElse Not b.可抽样 OrElse b.下界(pair.终点) - pair.对比首帧 <> pair.帧数 Then Return False
        Dim tolerance = Math.Min(1500, 250000 / Math.Max(a.帧率, b.帧率))
        For i = 0 To pair.帧数 - 1
            If Math.Abs(a.相对时间(i + pair.参考首帧) - b.相对时间(i + pair.对比首帧)) > tolerance Then Return False
        Next
        Return True
    End Function

    ' 时间轴在完成后只读。限制缓存规模，不把逐包索引写进设置文件。
    Private ReadOnly 时间轴缓存 As New List(Of (轴 As 评测时间轴, 长度 As Long, 修改时间 As DateTime, 探测器 As String))

    Private Async Function 读取时间轴Async(file As String, info As 视频流信息, scan As Boolean, probe As String, token As CancellationToken,
                                     stage As String, cells As List(Of (项 As UltraDetailListView.ListItem, 指标 As 指标类型))) As Task(Of 评测时间轴)
        token.ThrowIfCancellationRequested()
        Dim rate = 解析帧率值(info.帧率)
        Dim index = 时间轴缓存.FindIndex(Function(c) String.Equals(c.轴.路径, file, StringComparison.OrdinalIgnoreCase))
        If Not scan AndAlso index < 0 Then Return 评测时间轴.连续评测(file, rate, info.时长, Nothing)
        Dim source As New FileInfo(file)
        Dim length = source.Length, modified = source.LastWriteTimeUtc
        If index >= 0 Then
            Dim cached = 时间轴缓存(index)
            时间轴缓存.RemoveAt(index)
            If cached.长度 = length AndAlso cached.修改时间 = modified AndAlso cached.探测器 = probe AndAlso cached.轴.帧率.Equals(rate) Then
                时间轴缓存.Add(cached)
                追加评测记录($"复用{stage}时间轴：{file}，{cached.轴.数量} 个视频包")
                Return If(scan, cached.轴, 评测时间轴.连续评测(file, rate, info.时长, cached.轴))
            End If
        End If
        If Not scan Then Return 评测时间轴.连续评测(file, rate, info.时长, Nothing)
        Dim active = True, lastText = ""
        Dim update As Action(Of Long) =
            Sub(position)
                If Not active OrElse token.IsCancellationRequested OrElse IsDisposed Then Return
                Dim text = If(position >= 0 AndAlso length > 0, $"{stage} {Math.Min(99.9, 100.0 * position / length):F1}%", $"扫描{stage}")
                If text = lastText Then Return
                lastText = text
                For Each cell In cells
                    设置指标文本(cell.项, cell.指标, text)
                Next
                刷新列表项显示()
            End Sub
        update(-1)
        Dim timer = Stopwatch.StartNew()
        Dim axis As 评测时间轴
        Try
            axis = Await 评测时间轴.探测Async(file, rate, probe, token, New Progress(Of Long)(update))
        Finally
            active = False
        End Try
        token.ThrowIfCancellationRequested()
        追加评测记录($"扫描{stage}时间轴：{file}，{axis.数量} 个视频包，耗时 {timer.Elapsed.TotalSeconds:F1} 秒")
        source.Refresh()
        If Not source.Exists OrElse source.Length <> length OrElse source.LastWriteTimeUtc <> modified Then Throw New IOException("扫描期间文件已发生变化，请重新评测")
        If axis.数量 <= 1000000 Then
            While 时间轴缓存.Count >= 8 OrElse 时间轴缓存.Sum(Function(c) c.轴.数量) + axis.数量 > 1000000
                时间轴缓存.RemoveAt(0)
            End While
            时间轴缓存.Add((axis, length, modified, probe))
        End If
        Return axis
    End Function

    Private Async Function 探测切点Async(axis As 评测时间轴, offset As Long, stamp As Long, probe As String, token As CancellationToken) As Task
        Try
            If Await axis.补查切点Async(probe, offset, stamp, token) Then Return
        Catch ex As Exception When Not TypeOf ex Is OperationCanceledException
            追加评测记录($"{axis.路径}：{ex.Message}")
        End Try
        token.ThrowIfCancellationRequested()
        追加评测记录($"{axis.路径}：无法确认关键帧组边界，沿用预定切点 {stamp / 1000000.0} 秒。")
    End Function

    Private Async Function 评测候选Async(reference As String, info As 视频流信息, items As List(Of UltraDetailListView.ListItem),
                                   metrics As List(Of 指标类型), overwrite As Boolean, token As CancellationToken) As Task
        Dim probe = 获取FFprobe文件名()
        Dim pending As New List(Of (项 As UltraDetailListView.ListItem, 指标 As 指标类型))
        For Each item In items
            Dim data = 获取项数据(item)
            For Each metric In metrics
                If overwrite OrElse Not 指标已有成绩(data, metric) Then pending.Add((item, metric))
            Next
        Next
        If pending.Count = 0 Then Return
        Dim sampling = metrics.Where(Function(m) 抽样项目.Contains(m) AndAlso
            Double.Parse(阈值框(m).Text, CultureInfo.InvariantCulture) > 0).ToHashSet()
        Dim scan = 是图片扩展名(reference) OrElse pending.Any(Function(c) sampling.Contains(c.指标))
        If Not scan Then 追加评测记录("常规连续评测：不新建逐包索引。")
        Dim src = Await 读取时间轴Async(reference, info, scan, probe, token, "原片", pending)
        For Each cell In pending
            设置指标文本(cell.项, cell.指标, "等待")
        Next
        Dim pairs As New List(Of 候选任务)
        Dim 列表项 As New Dictionary(Of 候选任务, UltraDetailListView.ListItem)
        For Each item In items
            token.ThrowIfCancellationRequested()
            Dim data = 获取项数据(item)
            If Not overwrite AndAlso metrics.All(Function(m) 指标已有成绩(data, m)) Then
                data.状态 = "完成"
                Continue For
            End If
            Try
                Dim sameFile = String.Equals(Path.GetFullPath(reference), Path.GetFullPath(data.文件路径), StringComparison.OrdinalIgnoreCase)
                Dim other = If(sameFile, info, Await 获取视频流信息Async(data.文件路径, token))
                Dim cells = pending.Where(Function(c) c.项 Is item).ToList()
                Dim scanFile = src.图片 OrElse cells.Any(Function(c) sampling.Contains(c.指标))
                If Not scanFile AndAlso 是图片扩展名(data.文件路径) Then Throw New InvalidDataException("图片与视频不能共用评测区间")
                Dim dst = If(sameFile, src, Await 读取时间轴Async(data.文件路径, other, scanFile, probe, token, "对比", cells))
                For Each cell In cells
                    设置指标文本(item, cell.指标, "已就绪")
                Next
                刷新列表项显示()
                If src.图片 <> dst.图片 Then Throw New InvalidDataException("图片与视频不能共用评测区间")
                Dim pair As New 候选任务 With {.参考 = src, .对比 = dst, .参考信息 = info, .对比信息 = other}
                pairs.Add(pair)
                列表项.Add(pair, item)
            Catch ex As Exception When Not TypeOf ex Is OperationCanceledException
                标记文件失败(item, metrics, overwrite, ex.Message)
            End Try
        Next
        If pairs.Count = 0 Then Return
        Dim oddAllowed = 有视频尺寸(info) AndAlso pairs.All(Function(p) 有视频尺寸(p.对比信息) AndAlso
            info.宽度 Mod p.对比信息.宽度 = 0 AndAlso info.高度 Mod p.对比信息.高度 = 0)
        Dim first As Long? = Nothing, last As Long? = Nothing
        If MTB_片头时间戳.Text.Trim() <> "" Then first = CLng(Decimal.Ceiling(解析秒数(MTB_片头时间戳.Text) * 1000000D))
        If MTB_片尾时间戳.Text.Trim() <> "" Then last = CLng(Decimal.Ceiling(解析秒数(MTB_片尾时间戳.Text) * 1000000D))
        Dim axes = pairs.Select(Function(p) p.对比).Prepend(src).Distinct().ToArray()
        Dim autoTrim = MCB_掐头去尾.Checked AndAlso src.时长 <> Long.MaxValue AndAlso src.时长 >= 1800000000L
        If autoTrim AndAlso (Not first.HasValue OrElse Not last.HasValue) Then
            For Each axis In axes
                Dim offset = If(axis Is src, info.开头, pairs.First(Function(p) p.对比 Is axis).对比信息.开头)
                If Not first.HasValue Then Await 探测切点Async(axis, offset, 300000000L, probe, token)
                If Not last.HasValue Then Await 探测切点Async(axis, offset, src.时长 - 300000000L, probe, token)
            Next
        End If
        Dim bounds = 评测时间轴.公共区间(axes, first, last, autoTrim)
        Dim start = If(scan, src.下界(bounds.StartUs), src.估算帧号(bounds.StartUs))
        Dim count = If(scan, src.下界(bounds.EndUs) - start, Math.Max(0, src.估算帧号(bounds.EndUs) - start))
        Dim trim = 应剔除异常帧(MCB_去极值.Checked, src.图片, src.时长)
        Dim seed = Random.Shared.Next()
        Dim plan As 分层帧表 = Nothing
        Dim goal = If(抽样项目.Contains(指标类型.VMAF), Double.Parse(阈值框(指标类型.VMAF).Text, CultureInfo.InvariantCulture), 0.1)
        Dim endText = If(bounds.EndUs = Long.MaxValue, "EOF", (bounds.EndUs / 1000000.0).ToString(CultureInfo.InvariantCulture))
        追加评测记录($"有效区间 [{bounds.StartUs / 1000000.0}, {endText}) 秒，{MCB_去极值.Text}：{If(trim, "是", "否")}")
        If scan Then 追加评测记录($"{count} 帧，随机种子={seed}")
        For Each pair In pairs
            Dim item = 列表项(pair), data = 获取项数据(item)
            pair.参考首帧 = start
            pair.起点 = bounds.StartUs
            pair.对比首帧 = If(pair.对比.仅元数据, pair.对比.估算帧号(bounds.StartUs), pair.对比.下界(bounds.StartUs))
            pair.帧数 = count
            pair.终点 = bounds.EndUs
            pair.截尾 = trim
            pair.同步 = scan AndAlso 可按帧配对(pair)
            data.状态 = "处理中"
            If src.图片 Then
                data.体积或码率 = 大小文本(New FileInfo(data.文件路径).Length, True)
            Else
                ' 原始视频包只按公共区间统计一次。评分输出包、跨组重读和邻帧均不计入。
                Dim rate = pair.对比.码率(bounds.StartUs, bounds.EndUs)
                data.体积或码率 = 大小文本(If(Double.IsFinite(rate), rate, pair.对比信息.码率), False)
            End If
            item.SubItems(码率列).Text = data.体积或码率
            For Each metric In metrics
                If Not overwrite AndAlso 指标已有成绩(data, metric) Then Continue For
                Dim job = 准备评分项(pair, metric, oddAllowed)
                If job.抽样 AndAlso job.待处理 AndAlso plan Is Nothing Then plan = New 分层帧表(count, src.帧率, If(goal > 0, goal, 0.1), seed)
                pair.分层 = plan
                pair.项目.Add(job)
                data.指标结果(metric) = job.结果
                反映进度(item, job)
            Next
        Next
        调整列宽()
        刷新列表项显示()
        Dim lastRefresh As Long = 0
        Dim progress As New Progress(Of 评分项)(Sub(job)
                                                 If IsDisposed OrElse token.IsCancellationRequested OrElse 取消令牌源 Is Nothing OrElse 取消令牌源.Token <> token Then Return
                                                 反映进度(列表项(job.文件), job)
                                                 If Not job.待处理 Then 安排同步评测设置()
                                                 If Environment.TickCount64 - lastRefresh < 150 Then Return
                                                 lastRefresh = Environment.TickCount64
                                                 刷新列表项显示()
                                                 请求动态图表刷新()
                                             End Sub)
        Dim exe = 获取FFmpeg文件名()
        Dim fullPath = 解析可执行文件实际路径(exe)
        Dim engine As New 画质评测引擎(If(fullPath = "", exe, fullPath), 本轮Vmaf模型, AddressOf 追加评测记录, progress)
        Try
            Await Task.Run(Function() engine.调度Async(pairs, token), token)
        Finally
            For Each job In pairs.SelectMany(Function(pair) pair.项目)
                job.结果.预览帧 = Nothing
            Next
        End Try
        For Each pair In pairs
            Dim item = 列表项(pair), data = 获取项数据(item)
            For Each job In pair.项目
                反映进度(item, job)
            Next
            data.状态 = If(pair.项目.All(Function(j) j.结果.成功), "完成", If(pair.项目.Any(Function(j) j.结果.成功), "部分失败", "失败"))
        Next
        刷新全部评分颜色()
    End Function

    Private Sub 标记文件失败(item As UltraDetailListView.ListItem, metrics As List(Of 指标类型), overwrite As Boolean, message As String)
        Dim data = 获取项数据(item)
        data.状态 = "失败"
        data.最近错误 = message
        For Each metric In metrics
            If Not overwrite AndAlso 指标已有成绩(data, metric) Then Continue For
            data.指标结果(metric) = New 指标结果数据 With {.错误信息 = message}
            设置指标文本(item, metric, "失败")
        Next
        追加评测记录($"{data.文件路径}：{message}")
    End Sub

    Private Sub 反映进度(item As UltraDetailListView.ListItem, job As 评分项)
        If Not job.待处理 Then
            If Not job.结果.成功 Then 获取项数据(item).最近错误 = job.结果.错误信息
            设置指标文本(item, job.类型, 获取指标文本(job.类型, job.结果, "失败"))
        Else
            设置指标文本(item, job.类型, If(job.进度帧数 > 0, $"帧 {job.进度帧数}", "处理中"))
        End If
    End Sub

#End Region

    Private Sub 请求动态图表刷新()
        Dim nowTicks = Environment.TickCount64
        If nowTicks - 最后动态图表刷新Tick < 700 Then Exit Sub
        最后动态图表刷新Tick = nowTicks
        刷新图表()
    End Sub

    Private Shared Function 获取Vmaf帧间隔(subsample As String) As Integer
        Dim value As Integer
        If Integer.TryParse(If(subsample, "").Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, value) AndAlso value > 0 Then Return value
        Return 1
    End Function

    Private Shared Function 读取探测数值(obj As JsonElement, key As String) As Double
        Dim field As JsonElement, value As Double
        If obj.TryGetProperty(key, field) AndAlso Double.TryParse(field.ToString(), NumberStyles.Float, CultureInfo.InvariantCulture, value) AndAlso Double.IsFinite(value) Then Return value
        Return 0
    End Function

    Private Async Function 获取视频流信息Async(file As String, token As CancellationToken) As Task(Of 视频流信息)
        Dim result As New 视频流信息()
        If String.IsNullOrWhiteSpace(file) Then Return result
        Try
            Dim args = $"-v error -select_streams v:0 -show_entries stream=width,height,pix_fmt,avg_frame_rate,r_frame_rate,color_range,color_space,color_primaries,color_transfer,chroma_location,duration,start_time,bit_rate:stream_tags=BPS,BPS-eng:format=duration -of json {引用参数(file)}"
            Dim probeResult = Await 运行FFprobeAsync(args, token)
            If probeResult.ExitCode <> 0 OrElse String.IsNullOrWhiteSpace(probeResult.Output) Then Return result

            Using doc = JsonDocument.Parse(probeResult.Output)
                Dim streams As JsonElement
                If Not doc.RootElement.TryGetProperty("streams", streams) OrElse streams.ValueKind <> JsonValueKind.Array OrElse streams.GetArrayLength() = 0 Then Return result

                Dim stream = streams.EnumerateArray().First()
                Dim seconds = 读取探测数值(stream, "duration")
                Dim container, tags As JsonElement
                If seconds <= 0 AndAlso doc.RootElement.TryGetProperty("format", container) Then seconds = 读取探测数值(container, "duration")
                If seconds > 0 Then result.时长 = CLng(seconds * 1000000)
                result.开头 = CLng(读取探测数值(stream, "start_time") * 1000000)
                result.码率 = 读取探测数值(stream, "bit_rate")
                If result.码率 <= 0 AndAlso stream.TryGetProperty("tags", tags) Then result.码率 = Math.Max(读取探测数值(tags, "BPS"), 读取探测数值(tags, "BPS-eng"))
                If result.码率 <= 0 Then result.码率 = Double.NaN
                Dim width As JsonElement
                If stream.TryGetProperty("width", width) AndAlso width.ValueKind = JsonValueKind.Number Then width.TryGetInt32(result.宽度)
                Dim height As JsonElement
                If stream.TryGetProperty("height", height) AndAlso height.ValueKind = JsonValueKind.Number Then height.TryGetInt32(result.高度)
                Dim pixFmt As JsonElement
                If stream.TryGetProperty("pix_fmt", pixFmt) AndAlso pixFmt.ValueKind = JsonValueKind.String Then result.像素格式 = 清理像素格式(pixFmt.GetString())
                Dim avgFrameRate As JsonElement
                If stream.TryGetProperty("avg_frame_rate", avgFrameRate) AndAlso avgFrameRate.ValueKind = JsonValueKind.String Then result.帧率 = 清理帧率(avgFrameRate.GetString())
                If String.IsNullOrWhiteSpace(result.帧率) Then
                    Dim rFrameRate As JsonElement
                    If stream.TryGetProperty("r_frame_rate", rFrameRate) AndAlso rFrameRate.ValueKind = JsonValueKind.String Then result.帧率 = 清理帧率(rFrameRate.GetString())
                End If
                Dim colorRange As JsonElement
                If stream.TryGetProperty("color_range", colorRange) AndAlso colorRange.ValueKind = JsonValueKind.String Then result.色彩范围 = 清理色彩值(colorRange.GetString())
                Dim colorSpace As JsonElement
                If stream.TryGetProperty("color_space", colorSpace) AndAlso colorSpace.ValueKind = JsonValueKind.String Then result.色彩矩阵 = 清理色彩值(colorSpace.GetString())
                Dim colorPrimaries As JsonElement
                If stream.TryGetProperty("color_primaries", colorPrimaries) AndAlso colorPrimaries.ValueKind = JsonValueKind.String Then result.色彩原色 = 清理色彩值(colorPrimaries.GetString())
                Dim colorTransfer As JsonElement
                If stream.TryGetProperty("color_transfer", colorTransfer) AndAlso colorTransfer.ValueKind = JsonValueKind.String Then result.色彩传递 = 清理色彩值(colorTransfer.GetString())
                Dim chromaLocation As JsonElement
                If stream.TryGetProperty("chroma_location", chromaLocation) AndAlso chromaLocation.ValueKind = JsonValueKind.String Then result.色度位置 = 清理色彩值(chromaLocation.GetString())
            End Using
        Catch ex As OperationCanceledException
            Throw
        Catch
        End Try
        Return result
    End Function

    Private Async Function 运行FFprobeAsync(arguments As String, token As CancellationToken) As Task(Of 进程运行结果)
        Using process As New Process()
            process.StartInfo.FileName = 获取FFprobe文件名()
            process.StartInfo.Arguments = arguments
            process.StartInfo.UseShellExecute = False
            process.StartInfo.RedirectStandardOutput = True
            process.StartInfo.RedirectStandardError = True
            process.StartInfo.StandardOutputEncoding = Encoding.UTF8
            process.StartInfo.StandardErrorEncoding = Encoding.UTF8
            process.StartInfo.CreateNoWindow = True

            token.ThrowIfCancellationRequested()
            process.Start()
            Using registration = token.Register(Sub() 终止工作进程(process))
                Dim stdoutTask = process.StandardOutput.ReadToEndAsync()
                Dim stderrTask = process.StandardError.ReadToEndAsync()
                Await process.WaitForExitAsync().ConfigureAwait(False)
                Dim stdout = Await stdoutTask.ConfigureAwait(False)
                Dim stderr = Await stderrTask.ConfigureAwait(False)
                token.ThrowIfCancellationRequested()
                Return New 进程运行结果 With {.ExitCode = process.ExitCode, .Output = stdout & vbCrLf & stderr}
            End Using
        End Using
    End Function

    Private Shared Function 获取FFprobe文件名() As String
        Return 设置_v6.获取FFprobe进程文件名(FFmpeg功能_v6.质量评测)
    End Function

    Private Shared Function 查找可执行文件(fileName As String) As String
        Dim name = If(fileName, "").Trim()
        If name = "" Then Return ""

        Dim searchDirs As New List(Of String)
        If Not String.IsNullOrWhiteSpace(Application.StartupPath) Then searchDirs.Add(Application.StartupPath)
        searchDirs.Add(Environment.CurrentDirectory)

        Dim pathValue = Environment.GetEnvironmentVariable("PATH")
        If Not String.IsNullOrWhiteSpace(pathValue) Then
            searchDirs.AddRange(pathValue.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries))
        End If

        For Each rawDir In searchDirs
            Dim dir = If(rawDir, "").Trim().Trim(""""c)
            If dir = "" Then Continue For
            Try
                Dim candidate = Path.Combine(dir, name)
                If File.Exists(candidate) Then Return candidate
            Catch
            End Try
        Next

        Return ""
    End Function

    Private Shared Function 解析秒数(value As String) As Decimal
        Dim seconds As Decimal
        Return If(尝试解析时间秒数(value, seconds), seconds, 0D)
    End Function

    Private Shared Function 尝试解析时间秒数(text As String, ByRef seconds As Decimal) As Boolean
        Dim maxSeconds = Long.MaxValue / 1000000D
        seconds = 0D
        text = If(text, "").Trim()
        If text = "" Then Return False

        Dim parts = text.Split(":"c)
        If parts.Length > 3 Then Return False
        ' 直接解析十进制秒数，避免二进制浮点误差使取整后的截止点跳过边界帧。
        For Each part In parts
            Dim value As Decimal
            If Not Decimal.TryParse(part, NumberStyles.Float, CultureInfo.InvariantCulture, value) OrElse value < 0 OrElse value > maxSeconds Then Return False
            seconds = seconds * 60D + value
            If seconds > maxSeconds Then Return False
        Next
        Return True
    End Function

    Private Shared Function 解析帧率值(value As String) As Double
        Dim text = If(value, "").Trim()
        If text = "" OrElse text = "0/0" OrElse text.Equals("N/A", StringComparison.OrdinalIgnoreCase) Then Return 0
        Dim m = Regex.Match(text, "^(?<num>\d+(?:\.\d+)?)/(?<den>\d+(?:\.\d+)?)$", RegexOptions.CultureInvariant)
        If m.Success Then
            Dim num As Double
            Dim den As Double
            If Double.TryParse(m.Groups("num").Value, NumberStyles.Float, CultureInfo.InvariantCulture, num) AndAlso
               Double.TryParse(m.Groups("den").Value, NumberStyles.Float, CultureInfo.InvariantCulture, den) AndAlso den <> 0 Then
                Return num / den
            End If
        End If
        Dim result As Double
        If Double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, result) Then Return result
        Return 0
    End Function

    Private Shared Function 清理帧率(value As String) As String
        Dim text = If(value, "").Trim()
        If text = "" OrElse text = "0/0" OrElse text = "N/A" Then Return ""
        If Regex.IsMatch(text, "^\d+/\d+$", RegexOptions.CultureInvariant) Then Return text
        If Regex.IsMatch(text, "^\d+(?:\.\d+)?$", RegexOptions.CultureInvariant) Then Return text
        Return ""
    End Function

    Private Shared Function 清理色彩值(value As String) As String
        Dim text = If(value, "").Trim().ToLowerInvariant()
        If text = "" OrElse text = "unknown" OrElse text = "unspecified" OrElse text = "reserved" Then Return ""
        If Not Regex.IsMatch(text, "^[a-z0-9_\-]+$", RegexOptions.CultureInvariant) Then Return ""
        Return text
    End Function

    Private Function 获取下拉框文本(combo As ModernComboBox, fallback As String) As String
        If combo Is Nothing Then Return fallback
        If Not String.IsNullOrWhiteSpace(combo.Text) Then Return combo.Text.Trim()
        If combo.SelectedItem IsNot Nothing Then Return combo.SelectedItem
        Return fallback
    End Function

    Private Shared Function 获取FFmpeg文件名() As String
        Return 设置_v6.获取FFmpeg进程文件名(FFmpeg功能_v6.质量评测)
    End Function

    Private Shared Function 解析可执行文件实际路径(fileName As String) As String
        Dim value = If(fileName, "").Trim().Trim(ChrW(34))
        If value = "" Then Return ""

        Try
            Dim hasDirectoryPart = value.IndexOf(Path.DirectorySeparatorChar) >= 0 OrElse
                                   value.IndexOf(Path.AltDirectorySeparatorChar) >= 0
            If Path.IsPathRooted(value) OrElse hasDirectoryPart Then
                Dim fullPath = Path.GetFullPath(value)
                If File.Exists(fullPath) Then Return fullPath
                If Path.GetExtension(fullPath) = "" AndAlso File.Exists(fullPath & ".exe") Then Return fullPath & ".exe"
                Return ""
            End If

            Return 查找可执行文件(If(Path.GetExtension(value) = "", value & ".exe", value))
        Catch
        End Try

        Return ""
    End Function

    Private Sub 设置运行状态(running As Boolean)
        If running Then 指标提示窗?.Hide()
        For Each metric In 全部指标
            指标复选框(metric).Enabled = Not running
            阈值框(metric).Enabled = Not running AndAlso 抽样项目.Contains(metric)
        Next
        MCB_掐头去尾.Enabled = Not running
        MCB_去极值.Enabled = Not running
        MTB_片头时间戳.Enabled = Not running
        MTB_片尾时间戳.Enabled = Not running
        MB_添加对比视频.Enabled = Not running
        MTB_原视频文件路径.ReadOnly = running
        刷新Vmaf附加状态()
        MCB_模型选择.Enabled = Not running AndAlso Not 正在刷新Vmaf模型列表
        MB_刷新VMAF模型.Enabled = Not running AndAlso Not 正在刷新Vmaf模型列表
        MB_开始评测.Text = If(running, "取消评测", "开始评测")
        MB_开始评测.ForeColor = If(running, Color.IndianRed, 界面主题_v6.获取当前主题前景色(Color.YellowGreen))
        MB_选择原视频.Enabled = Not running
        MB_移除选中文件.Enabled = Not running
        MB_移除全部文件.Enabled = Not running
        MB_清除选中记录.Enabled = Not running
        MB_清除全部记录.Enabled = Not running
        MB_导出记录.Enabled = Not running
        UltraDetailListView1.AllowDragReorder = Not running
    End Sub

    Private Sub 取消当前评测()
        取消令牌源?.Cancel()
    End Sub

    Private Sub 标记未完成项为已取消(metrics As IEnumerable(Of 指标类型))
        Dim metricList = If(metrics, Enumerable.Empty(Of 指标类型)()).ToList()
        For Each item In UltraDetailListView1.Items
            Dim data = 获取项数据(item)
            If data.状态 = "处理中" Then
                data.状态 = "已取消"
                data.最近错误 = "已取消"
                For Each metric In metricList
                    Dim result As 指标结果数据 = Nothing
                    If data.指标结果.TryGetValue(metric, result) AndAlso result IsNot Nothing Then
                        If Not result.成功 AndAlso String.IsNullOrWhiteSpace(result.错误信息) Then result.错误信息 = "已取消"
                        设置指标文本(item, metric, 获取指标文本(metric, result, "已取消"))
                    Else
                        设置指标文本(item, metric, "已取消")
                    End If
                Next
            ElseIf data.状态 = "等待" Then
                data.状态 = If(data.指标结果.Values.Any(Function(x) x.成功), "完成", "未评测")
                For Each metric In metricList
                    恢复指标文本(item, metric)
                Next
            End If
        Next
    End Sub

    Private Sub 设置指标文本(item As UltraDetailListView.ListItem, metric As 指标类型, text As String)
        If item Is Nothing Then Exit Sub
        Dim index = 获取指标列(metric)
        If item.SubItems.Count > index Then
            item.SubItems(index).Text = text
            item.SubItems(index).ForeColor = Color.Empty
        End If
    End Sub

    Private Sub 恢复指标文本(item As UltraDetailListView.ListItem, metric As 指标类型)
        Dim data = 获取项数据(item)
        Dim result As 指标结果数据 = Nothing
        data.指标结果.TryGetValue(metric, result)
        设置指标文本(item, metric, 获取指标文本(metric, result, "未评测"))
    End Sub

    Private Shared Function 获取指标文本(metric As 指标类型, result As 指标结果数据, fallback As String, Optional 用于日志 As Boolean = False) As String
        If result Is Nothing Then Return fallback
        If result.成功 Then Return 成绩文本(result.汇总值, result.误差)
        If If(result.错误信息, "").Contains("对齐") Then Return "对齐失败"
        If result.错误信息 = "已取消" Then Return "已取消"
        If result.错误信息 = 坏帧过多提示 Then Return 坏帧过多提示
        If metric = 指标类型.VMAF Then
            If String.Equals(result.错误信息, Vmaf非Hdr源错误, StringComparison.Ordinal) Then Return "非HDR"
            If Not 用于日志 AndAlso String.Equals(result.错误信息, Vmaf奇数边错误, StringComparison.Ordinal) Then Return "ERROR"
        End If
        Return If(String.IsNullOrWhiteSpace(result.错误信息), fallback, "失败")
    End Function

    Private Shared Function 格式化指标记录(metric As 指标类型, result As 指标结果数据, Optional fallback As String = "未评测") As String
        If result IsNot Nothing AndAlso Not result.成功 AndAlso Not String.IsNullOrWhiteSpace(result.错误信息) Then
            If result.错误信息 = 坏帧过多提示 Then
                If Not result.坏帧占比.HasValue Then Return 坏帧过多提示
                Dim percent = (result.坏帧占比.Value * 100).ToString("0.#####", CultureInfo.InvariantCulture)
                Dim rate = If(percent = "30", "超过 30% 且不足 30.00001%", percent & "%")
                Dim mode = If(result.抽样, $"，抽样估计 {result.已处理帧数}/{result.总帧数} 帧",
                              If(result.帧间隔 > 1, $"，SubSample {result.帧间隔}", ""))
                Return $"{坏帧过多提示}（坏帧占比 {rate}{mode}）"
            End If
            Return $"{获取指标文本(metric, result, "失败", 用于日志:=True)}，{result.错误信息}"
        End If
        Dim text = 获取指标文本(metric, result, fallback, 用于日志:=True)
        If result IsNot Nothing AndAlso result.成功 Then
            If result.抽样 Then
                text &= $"（抽样 {result.已处理帧数}/{result.总帧数} 帧）"
            ElseIf result.帧间隔 > 1 Then
                text &= $"（SubSample {result.帧间隔}，{result.已处理帧数} 帧）"
            End If
        End If
        Return text
    End Function

    Private Sub 刷新全部评分颜色()
        For Each metric In 全部指标
            刷新评分颜色(metric, False)
        Next
        刷新列表项显示()
    End Sub

    Private Sub 刷新评分颜色(metric As 指标类型, Optional refreshList As Boolean = True)
        Dim index = 获取指标列(metric)
        Dim scoredItems As New List(Of (Item As UltraDetailListView.ListItem, Value As Double))

        For Each item In UltraDetailListView1.Items
            If item.SubItems.Count <= index Then Continue For
            item.SubItems(index).ForeColor = Color.Empty

            Dim data = 获取项数据(item)
            Dim result As 指标结果数据 = Nothing
            If Not data.指标结果.TryGetValue(metric, result) OrElse Not result.成功 Then Continue For

            Dim value As Double
            SyncLock result.数据锁
                value = result.汇总值
            End SyncLock
            If Double.IsNaN(value) Then Continue For
            scoredItems.Add((item, value))
        Next

        If scoredItems.Count = 1 Then
            scoredItems(0).Item.SubItems(index).ForeColor = 界面主题_v6.获取当前主题前景色(Color.YellowGreen)
        ElseIf scoredItems.Count > 1 Then
            Dim minValue = scoredItems.Min(Function(x) x.Value)
            Dim maxValue = scoredItems.Max(Function(x) x.Value)

            For Each entry In scoredItems
                Dim color As Color
                If entry.Value.Equals(maxValue) Then
                    color = 界面主题_v6.获取当前主题前景色(Color.YellowGreen)
                ElseIf entry.Value.Equals(minValue) Then
                    color = Color.IndianRed
                Else
                    color = 获取评分渐变颜色(entry.Value, minValue, maxValue)
                End If
                entry.Item.SubItems(index).ForeColor = color
            Next
        End If

        If refreshList Then 刷新列表项显示()
    End Sub

    Private Shared Function 获取评分渐变颜色(value As Double, minValue As Double, maxValue As Double) As Color
        If Double.IsInfinity(value) Then Return 界面主题_v6.获取当前主题前景色(Color.YellowGreen)
        If Double.IsInfinity(minValue) OrElse Double.IsInfinity(maxValue) OrElse maxValue <= minValue Then Return Color.Silver
        Dim ratio = Math.Max(0.0, Math.Min(1.0, (value - minValue) / (maxValue - minValue)))
        Dim best = 界面主题_v6.获取当前主题前景色(Color.YellowGreen)
        Dim r = CInt(205 + (best.R - 205) * ratio)
        Dim g = CInt(92 + (best.G - 92) * ratio)
        Dim b = CInt(92 + (best.B - 92) * ratio)
        Return Color.FromArgb(r, g, b)
    End Function

    Private Shared Function 获取指标列(metric As 指标类型) As Integer
        Select Case metric
            Case 指标类型.PSNR
                Return PSNR列
            Case 指标类型.SSIM
                Return SSIM列
            Case 指标类型.VMAF
                Return VMAF列
            Case 指标类型.XPSNR
                Return XPSNR列
            Case Else
                Return PSNR列
        End Select
    End Function

    Private Shared Function 获取指标名称(metric As 指标类型) As String
        Return metric.ToString()
    End Function

    Private Sub 刷新列表项显示()
        Try
            UltraDetailListView1.RefreshItems()
        Catch
            UltraDetailListView1.Invalidate()
        End Try
    End Sub

    Private Sub 刷新列表布局和图表()
        安排同步评测设置()
        刷新全部评分颜色()
        调整列宽()
        刷新图表()
    End Sub

    Private Sub MB_导出记录_Click(sender As Object, e As EventArgs) Handles MB_导出记录.Click
        If 正在评测 Then
            ExFloatingTip(MB_导出记录, "评测结束后才能导出记录", 1800)
            Exit Sub
        End If
        Dim report = 生成当前列表导出记录()
        If String.IsNullOrWhiteSpace(report) Then report = 最后评测记录
        If String.IsNullOrWhiteSpace(report) Then
            ExFloatingTip(MB_导出记录, "当前文件列表没有可导出的记录", 1800)
            Exit Sub
        End If

        Using d As New SaveFileDialog With {
            .Filter = "文本文档|*.txt|所有文件|*.*",
            .FileName = $"quality_report_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
        }
            If d.ShowDialog(Me) <> DialogResult.OK Then Exit Sub
            File.WriteAllText(d.FileName, report, New UTF8Encoding(False))
            最后评测记录 = report
            ExFloatingTip(MB_导出记录, "已导出记录", 1200)
        End Using
    End Sub

    Private Function 生成当前列表导出记录() As String
        If UltraDetailListView1 Is Nothing OrElse UltraDetailListView1.Items.Count = 0 Then Return ""
        Dim sb As New StringBuilder()
        sb.AppendLine("3FUI 质量评测记录")
        sb.AppendLine($"导出时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss}")
        sb.AppendLine($"原视频：{MTB_原视频文件路径.Text.Trim()}")
        sb.AppendLine("当前文件列表：")
        For Each item In UltraDetailListView1.Items
            Dim data = 获取项数据(item)
            sb.AppendLine($"文件：{data.文件路径}")
            sb.AppendLine($"状态：{data.状态}")
            sb.AppendLine($"码率/体积：{data.体积或码率}")
            For Each metric In 全部指标
                Dim result As 指标结果数据 = Nothing
                data.指标结果.TryGetValue(metric, result)
                sb.AppendLine($"  {获取指标名称(metric)}：{格式化指标记录(metric, result)}")
                If result IsNot Nothing AndAlso metric = 指标类型.VMAF Then
                    If result.实际模型 <> "" Then sb.AppendLine($"  实际模型：{result.实际模型}")
                    If result.模型说明 <> "" Then sb.AppendLine($"  模型说明：{result.模型说明}")
                End If
            Next
            sb.AppendLine()
        Next
        Return sb.ToString()
    End Function

    Private Sub MB_清除选中记录_Click(sender As Object, e As EventArgs) Handles MB_清除选中记录.Click
        For Each item In UltraDetailListView1.SelectedItems
            清除记录(item)
        Next
        刷新列表布局和图表()
    End Sub

    Private Sub MB_清除全部记录_Click(sender As Object, e As EventArgs) Handles MB_清除全部记录.Click
        For Each item In UltraDetailListView1.Items
            清除记录(item)
        Next
        刷新列表布局和图表()
    End Sub

    Private Sub 清除记录(item As UltraDetailListView.ListItem)
        Dim data = 获取项数据(item)
        data.状态 = "未评测"
        data.最近错误 = ""
        data.指标结果.Clear()
        If Not 是图片扩展名(data.文件路径) Then
            data.体积或码率 = ""
            item.SubItems(码率列).Text = "—"
        End If
        For Each metric In 全部指标
            设置指标文本(item, metric, "未评测")
        Next
    End Sub

    Private Sub MB_移除选中文件_Click(sender As Object, e As EventArgs) Handles MB_移除选中文件.Click
        移除选中项()
    End Sub

    Private Sub MB_移除全部文件_Click(sender As Object, e As EventArgs) Handles MB_移除全部文件.Click
        If UltraDetailListView1.Items.Count = 0 Then Exit Sub
        UltraDetailListView1.Items.Clear()
        刷新列表布局和图表()
    End Sub

    Private Sub 移除选中项()
        Dim selected = UltraDetailListView1.SelectedItems
        If selected.Count = 0 Then Exit Sub
        UltraDetailListView1.BeginUpdate()
        Try
            For Each item In selected.ToArray()
                UltraDetailListView1.Items.Remove(item)
            Next
        Finally
            UltraDetailListView1.EndUpdate()
        End Try
        刷新列表布局和图表()
    End Sub

    Private Sub UltraDetailListView1_KeyDown(sender As Object, e As KeyEventArgs) Handles UltraDetailListView1.KeyDown
        If e.KeyCode = Keys.Delete AndAlso Not 正在评测 Then
            移除选中项()
            e.Handled = True
        End If
    End Sub

    Private Sub UltraDetailListView1_ItemDoubleClick(sender As Object, e As UltraDetailListView.ListItemEventArgs) Handles UltraDetailListView1.ItemDoubleClick
        复制鼠标位置分数(e)
    End Sub

    Private Sub 复制鼠标位置分数(e As UltraDetailListView.ListItemEventArgs)
        Dim item = If(e?.Item, UltraDetailListView1.SelectedItem)
        If item Is Nothing Then Exit Sub
        If e.ColumnIndex = 码率列 Then
            Dim text = item.SubItems(码率列).Text
            If text <> "" AndAlso text <> "—" Then
                Try
                    Clipboard.SetText(text)
                    ExFloatingTip(UltraDetailListView1, $"已复制：{text}", 1200)
                Catch ex As Exception
                    ExFloatingTip(UltraDetailListView1, ex.Message, 1800)
                End Try
            End If
            Return
        End If

        Dim metric As 指标类型
        If Not 尝试获取指标列类型(e.ColumnIndex, metric) Then Exit Sub

        Dim result As 指标结果数据 = Nothing
        If Not 获取项数据(item).指标结果.TryGetValue(metric, result) OrElse result Is Nothing OrElse Not result.成功 Then
            ExFloatingTip(UltraDetailListView1, "此位置没有可复制的分数", 1200)
            Exit Sub
        End If

        Dim scoreText = 成绩文本(result.汇总值, result.误差)
        If String.IsNullOrWhiteSpace(scoreText) Then
            ExFloatingTip(UltraDetailListView1, "此位置没有可复制的分数", 1200)
            Exit Sub
        End If

        Try
            Clipboard.SetText(scoreText)
            ExFloatingTip(UltraDetailListView1, $"已复制{获取指标名称(metric)}分数：{scoreText}", 1200)
        Catch ex As Exception
            ExFloatingTip(UltraDetailListView1, $"复制失败：{ex.Message}", 1800)
        End Try
    End Sub

    Private Shared Function 尝试获取指标列类型(columnIndex As Integer, ByRef metric As 指标类型) As Boolean
        Select Case columnIndex
            Case PSNR列
                metric = 指标类型.PSNR
            Case SSIM列
                metric = 指标类型.SSIM
            Case VMAF列
                metric = 指标类型.VMAF
            Case XPSNR列
                metric = 指标类型.XPSNR
            Case Else
                Return False
        End Select
        Return True
    End Function

    Private Sub UltraDetailListView1_ItemOrderChanged(sender As Object, e As EventArgs) Handles UltraDetailListView1.ItemOrderChanged
        调整列宽()
        刷新图表()
    End Sub

    Private Sub UltraDetailListView1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles UltraDetailListView1.SelectedIndexChanged
        刷新图表()
    End Sub

    Private Sub 调整底部按钮布局() Handles Panel6.SizeChanged
        If Panel6 Is Nothing Then Exit Sub

        Dim buttons As Control() = {
            MB_开始评测,
            MB_清除选中记录,
            MB_清除全部记录,
            MB_移除选中文件,
            MB_移除全部文件,
            MB_导出记录,
            MB_图表窗口
        }
        Dim gaps As Control() = {
            JustEmptyControl6,
            JustEmptyControl3,
            JustEmptyControl4,
            JustEmptyControl7,
            JustEmptyControl8,
            JustEmptyControl9
        }
        If buttons.Any(Function(button) button Is Nothing) Then Exit Sub

        Panel6.SuspendLayout()
        Try
            Dim gapWidth = gaps.Where(Function(gap) gap IsNot Nothing).Sum(Function(gap) gap.Width)
            Dim available = Math.Max(0, 获取内容像素宽度(Panel6) - gapWidth)
            Dim baseWidth = available \ buttons.Length
            Dim remainder = available Mod buttons.Length

            For i = 0 To buttons.Length - 1
                buttons(i).Width = baseWidth + If(i < remainder, 1, 0)
            Next
        Finally
            Panel6.ResumeLayout()
        End Try
    End Sub

    Private Sub 调整列宽() Handles UltraDetailListView1.SizeChanged
        If UltraDetailListView1.Columns.Count <= XPSNR列 OrElse UltraDetailListView1.DeviceLayout.ClientSize.Width <= 0 Then Exit Sub
        Dim scale = 获取Dpi比例()
        Dim available = 获取内容像素宽度(UltraDetailListView1) - CInt(30 * scale)
        If available <= 280 Then Exit Sub

        Dim scoreMin = CInt(80 * scale)
        Dim scoreMax = CInt(210 * scale)
        Dim sizeWidth = 限制宽度(测量列宽(码率列), CInt(96 * scale), CInt(180 * scale))
        UltraDetailListView1.Columns(码率列).Width = sizeWidth
        available -= sizeWidth
        Dim scoreWidths = 全部指标.ToDictionary(
            Function(metric) metric,
            Function(metric) 限制宽度(测量列宽(获取指标列(metric)), scoreMin, scoreMax))
        Dim fileWidth = Math.Max(CInt(180 * scale), available - scoreWidths.Values.Sum())

        UltraDetailListView1.Columns(文件列).Width = fileWidth
        For Each metric In 全部指标
            UltraDetailListView1.Columns(获取指标列(metric)).Width = scoreWidths(metric)
        Next
    End Sub

    Private Function 测量列宽(columnIndex As Integer) As Integer
        Dim maxWidth = TextRenderer.MeasureText(UltraDetailListView1.Columns(columnIndex).Text, UltraDetailListView1.Font).Width + CInt(36 * 获取Dpi比例())
        For Each item In UltraDetailListView1.Items
            If item.SubItems.Count <= columnIndex Then Continue For
            Dim width = TextRenderer.MeasureText(item.SubItems(columnIndex).Text, UltraDetailListView1.Font).Width + CInt(36 * 获取Dpi比例())
            If width > maxWidth Then maxWidth = width
        Next
        Return maxWidth
    End Function

    Private Shared Function 限制宽度(value As Integer, min As Integer, max As Integer) As Integer
        Return Math.Max(min, Math.Min(max, value))
    End Function

    Private Function 获取Dpi比例() As Single
        Return LakeUI.D3D_D2DInterop.GetCurrentDpiScale(UltraDetailListView1)
    End Function

    Private Sub MB_图表窗口_Click(sender As Object, e As EventArgs) Handles MB_图表窗口.Click
        显示图表窗口()
    End Sub

    Private Sub 显示图表窗口()
        Form_v6_集成工具_质量评测图表.显示(Me, AddressOf 获取图表序列, AddressOf 获取图表分数文本)
    End Sub

    Private Sub 刷新图表()
        Form_v6_集成工具_质量评测图表.刷新当前图表()
    End Sub

    Private Function 获取图表序列(metricName As String) As Dictionary(Of String, Form_v6_集成工具_质量评测图表.图表序列数据)
        Dim result As New Dictionary(Of String, Form_v6_集成工具_质量评测图表.图表序列数据)(StringComparer.CurrentCultureIgnoreCase)
        For Each entry In 获取图表条目(解析图表指标(metricName))
            If entry.序列.每帧数据.Count = 0 Then Continue For
            result(entry.文件名) = entry.序列
        Next
        Return result
    End Function

    Private Function 获取图表分数文本(metricName As String) As Dictionary(Of String, String)
        Dim metric = 解析图表指标(metricName)
        Dim result As New Dictionary(Of String, String)(StringComparer.CurrentCultureIgnoreCase)
        For Each entry In 获取图表条目(metric, False)
            If Not entry.成功 Then Continue For
            result(entry.文件名) = 成绩文本(entry.汇总值, entry.误差)
        Next
        Return result
    End Function

    Private Function 获取图表条目(metric As 指标类型, Optional includeSeries As Boolean = True) As List(Of 图表条目)
        Dim result As New List(Of 图表条目)
        Dim nameCounts As New Dictionary(Of String, Integer)(StringComparer.CurrentCultureIgnoreCase)
        For Each item In UltraDetailListView1.Items
            Dim data = 获取项数据(item)
            Dim metricResult As 指标结果数据 = Nothing
            If Not data.指标结果.TryGetValue(metric, metricResult) Then Continue For
            Dim entry As New 图表条目 With {.文件名 = 获取唯一图表文件名(data.文件路径, nameCounts)}
            SyncLock metricResult.数据锁
                If includeSeries Then
                    entry.序列.原始首帧号 = metricResult.原始首帧号
                    entry.序列.评测帧率 = metricResult.评测帧率
                    entry.序列.评测起始秒数 = metricResult.评测起始秒数
                    If metricResult.预览帧 IsNot Nothing AndAlso String.IsNullOrEmpty(metricResult.错误信息) Then
                        ' 运行中限制预览点数。最终发布完整序列，预览不参与汇总或停止判断。
                        Dim rows = metricResult.预览帧
                        Dim stride = Math.Max(1, (rows.Count + 8191) \ 8192)
                        For i = 0 To rows.Count - 1 Step stride
                            entry.序列.每帧帧号.Add(rows(i).帧号)
                            entry.序列.每帧数据.Add(规范化FFMetrics帧值(metric, rows(i).分数))
                        Next
                    Else
                        entry.序列.每帧数据 = metricResult.每帧数据
                        entry.序列.每帧帧号 = If(metricResult.每帧帧号.Count = metricResult.每帧数据.Count,
                                              metricResult.每帧帧号,
                                              Enumerable.Range(0, metricResult.每帧数据.Count).Select(Function(i) i * metricResult.帧间隔).ToList())
                    End If
                End If
                entry.成功 = metricResult.成功
                entry.汇总值 = metricResult.汇总值
                entry.误差 = metricResult.误差
            End SyncLock
            result.Add(entry)
        Next
        Return result
    End Function

    Private Shared Function 获取唯一图表文件名(filePath As String, nameCounts As Dictionary(Of String, Integer)) As String
        Dim name = Path.GetFileName(filePath)
        If String.IsNullOrWhiteSpace(name) Then name = If(filePath, "")
        If String.IsNullOrWhiteSpace(name) Then name = "未命名文件"

        Dim count As Integer
        nameCounts.TryGetValue(name, count)
        count += 1
        nameCounts(name) = count
        If count = 1 Then Return name
        Return $"{name} #{count}"
    End Function

    Private Shared Function 解析图表指标(metricName As String) As 指标类型
        Dim name = If(metricName, "").Trim()
        For Each metric In 全部指标
            If String.Equals(name, 获取指标名称(metric), StringComparison.OrdinalIgnoreCase) Then Return metric
        Next
        Return 指标类型.PSNR
    End Function

    Private Shared Function 引用参数(value As String) As String
        Return $"""{If(value, "").Replace("""", "\""")}"""
    End Function

    Private Sub Form_v6_集成工具_质量评测_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        取消当前评测()
        Form_v6_集成工具_质量评测图表.关闭当前图表()
    End Sub

End Class

' 使用 HtmlColorLabel 的说明图标，但让整块区域触发左侧提示，不再触发基类的右侧提示。
<System.ComponentModel.DesignerCategory("")>
Public NotInheritable Class 评测说明标签
    Inherits HtmlColorLabel

    Public Event 请求提示 As MouseEventHandler

    Protected Overrides Sub OnMouseMove(e As MouseEventArgs)
        RaiseEvent 请求提示(Me, e)
    End Sub
End Class
