Imports System.Threading
Imports LakeUI
Imports Vortice.DXGI

Friend NotInheritable Class 视频编码器基准测试_v6
    Private Const 停止选项 As String = "停止"
    Private Const 测试秒数 As Integer = 10
    Private Shared ReadOnly 分辨率列表 As New Dictionary(Of String, String)(StringComparer.Ordinal) From {
        {"720P", "1280x720"}, {"900P", "1600x900"}, {"1080P", "1920x1080"},
        {"1440P", "2560x1440"}, {"2160P", "3840x2160"}, {"4320P", "7680x4320"}
    }

    Private ReadOnly 页面 As Form_v6_参数面板_视频编码器
    Private ReadOnly 下拉框 As ModernComboBox
    Private 当前测试 As CancellationTokenSource

    Friend Sub New(页面 As Form_v6_参数面板_视频编码器)
        Me.页面 = 页面
        下拉框 = 页面.MCB_选择分辨率以开始测试
        AddHandler 下拉框.SelectedIndexChanged, AddressOf 选择测试分辨率
        AddHandler 下拉框.Disposed, Sub(sender, e) 停止()
    End Sub

    Friend Sub 停止()
        当前测试?.Cancel()
    End Sub

    Private Sub 选择测试分辨率(sender As Object, e As EventArgs)
        If 下拉框.SelectedIndex < 0 Then Return
        Dim 选项 = 下拉框.Text
        Dim 尺寸 As String = Nothing
        If 当前测试 Is Nothing AndAlso 分辨率列表.TryGetValue(选项, 尺寸) Then 下拉框.WaterText = 选项
        下拉框.Text = ""
        If 选项 = 停止选项 Then
            停止()
            Return
        End If
        If 尺寸 Is Nothing Then Return

        Dim 主窗口 = FormMain_v6
        ' 等待下拉框的选中事件和关闭消息返回，再进入主窗口的模态对话框。
        If 主窗口.IsHandleCreated AndAlso Not 主窗口.Disposing Then
            主窗口.BeginInvoke(Sub() 确认并运行测试(主窗口, 选项, 尺寸))
        End If
    End Sub

    Private Async Sub 确认并运行测试(主窗口 As FormMain_v6, 选项 As String, 尺寸 As String)
        If 主窗口.IsDisposed OrElse 主窗口.Disposing OrElse 下拉框.IsDisposed OrElse 当前测试 IsNot Nothing Then Return

        Dim 评价 = 页面.HCL_基准测试结果评价
        Dim 详情 = 页面.HCL_基准测试详情
        Dim 测试错误 As String = Nothing
        Using 停止信号 As New CancellationTokenSource
            当前测试 = 停止信号
            Try
                If ExOverlayMsgBox(主窗口, $"确认使用当前视频参数测试 {选项}？", MsgBoxStyle.YesNo Or MsgBoxStyle.Question) <> MsgBoxResult.Yes Then Return
                If 停止信号.IsCancellationRequested Then Return

                下拉框.Items.Insert(0, 停止选项)
                评价.Text = "正在测试…  |  等待进度…"
                评价.Visible = True
                详情.Visible = False

                Dim 预设 = 预设管理_v6.从面板创建预设(页面.所属参数面板对象)
                Dim 命令 = 生成测试命令(预设, 尺寸)
                Dim 启动信息 = 编码任务_v6.创建媒体进程启动信息(设置_v6.获取FFmpeg进程文件名(), 命令, 重定向输入:=False)
                Dim 测试计时 As IProgress(Of Double) = New Progress(Of Double)(
                    Sub(秒数)
                        If Not 下拉框.IsDisposed AndAlso 当前测试 Is 停止信号 Then
                            评价.Text = $"正在测试…  |  持续 {秒数:F1} 秒"
                        End If
                    End Sub)
                Dim 结果 = Await Task.Run(Function() 执行测试Async(启动信息, 停止信号.Token, 测试计时))
                If 下拉框.IsDisposed Then Return

                评价.Text = $"{获取结果评价(结果.平均帧数)}"
                详情.Text = $"总编码帧数 {结果.总帧数} | 最低帧数 {结果.最低帧数:F1} | 最高帧数 {结果.最高帧数:F1} | 平均帧数 {结果.平均帧数:F1}<br>{格式化资源占用(结果.资源)}"
                详情.Visible = True
            Catch ex As Exception
                测试错误 = ex.Message
            Finally
                当前测试 = Nothing
                If Not 下拉框.IsDisposed Then 下拉框.Items.Remove(停止选项)
            End Try
        End Using
        If 测试错误 IsNot Nothing AndAlso Not 下拉框.IsDisposed AndAlso Not 主窗口.IsDisposed AndAlso Not 主窗口.Disposing Then
            评价.Text = "基准测试失败"
            ExOverlayMsgBox(主窗口, 测试错误, MsgBoxStyle.Critical, "基准测试失败")
        End If
    End Sub

    Friend Shared Function 生成测试命令(预设 As 预设数据_v6, 尺寸 As String) As String
        Dim 编码器 = 视频编码器数据库_v6.获取编码器数据(预设.视频参数_编码器_具体编码)
        If 编码器 Is Nothing OrElse 编码器.是否复制流 OrElse 编码器.是否禁用 Then
            Throw New InvalidOperationException("请选择要测试的图片或视频编码器。")
        End If

        ' testsrc2 只有一条输入视频流，并且需要持续生成画面直到测试结束。
        预设.流控制_将视频参数应用于指定流 = {"0:v:0"}
        预设.流控制_启用保留其他视频流 = False
        预设.输出_输出文件参数使用方法 = 预设数据_v6.输出文件参数使用方法.声明丢弃输出
        预设.输出_MP4索引前置 = False
        预设.剪辑区间_方法 = 预设数据_v6.剪辑方法.未知
        Dim 视频源 = $"testsrc2=size={尺寸}:rate=30"
        Return 预设管理_v6.生成命令行(预设, 视频源, "NUL", 基准测试视频源:=视频源).命令行
    End Function

    Friend Shared Async Function 执行测试Async(启动信息 As ProcessStartInfo, 停止信号 As CancellationToken,
                                           Optional 测试计时 As IProgress(Of Double) = Nothing) As Task(Of 测试结果)
        If 停止信号.IsCancellationRequested Then Return New 测试结果()
        Using 进程 As New Process With {.StartInfo = 启动信息},
              结束信号 = CancellationTokenSource.CreateLinkedTokenSource(停止信号)
            进程.Start()
            Dim 资源采样 = New 基准测试资源采样_v6
            Dim 资源采样任务 As Task(Of 基准测试资源采样_v6) = Nothing
            Try
                资源采样任务 = 资源采样.采样Async(进程, 结束信号.Token)
                Using 结束时强制停止 = 结束信号.Token.Register(Sub() 强制停止进程(进程))
                    Dim 错误输出 = 进程.StandardError.ReadToEndAsync()
                    Dim 计时 As New Stopwatch
                    Dim 首次帧数 As Long
                    Dim 样本 As New List(Of (秒数 As Double, 累计帧数 As Long))
                    While Not 结束信号.IsCancellationRequested
                        Dim 行 = Await 进程.StandardOutput.ReadLineAsync().ConfigureAwait(False)
                        If 行 Is Nothing OrElse 结束信号.IsCancellationRequested Then Exit While
                        Dim 帧数 As Long
                        If Not 编码进度_v6.尝试读取Progress帧数(行, 帧数) Then Continue While
                        If Not 计时.IsRunning Then
                            首次帧数 = 帧数
                            计时.Start()
                            结束信号.CancelAfter(TimeSpan.FromSeconds(测试秒数))
                        End If
                        Dim 秒数 = 计时.Elapsed.TotalSeconds
                        If 秒数 >= 测试秒数 Then Exit While
                        样本.Add((秒数, Math.Max(0L, 帧数 - 首次帧数)))
                        测试计时?.Report(秒数)
                    End While
                    计时.Stop()
                    Dim 测试时长 = Math.Min(测试秒数, 计时.Elapsed.TotalSeconds)
                    Dim 用户已取消 = 停止信号.IsCancellationRequested
                    结束信号.Cancel()
                    If 结束信号.IsCancellationRequested OrElse 测试时长 >= 测试秒数 Then 强制停止进程(进程)
                    Await 进程.WaitForExitAsync().ConfigureAwait(False)
                    Dim 资源结果 = Await 资源采样任务.ConfigureAwait(False)
                    Dim 错误日志 = Await 错误输出.ConfigureAwait(False)
                    If Not 用户已取消 AndAlso 测试时长 < 测试秒数 AndAlso
                       (进程.ExitCode <> 0 OrElse 样本.Count = 0) Then
                        Throw New InvalidOperationException(If(String.IsNullOrWhiteSpace(错误日志),
                            $"FFmpeg 未返回可用的编码进度（退出代码 {进程.ExitCode}）。", 错误日志.Trim()))
                    End If
                    Return 汇总帧数(样本, 测试时长, 资源结果)
                End Using
            Finally
                结束信号.Cancel()
                强制停止进程(进程)
            End Try
        End Using
    End Function

    Private Shared Sub 强制停止进程(进程 As Process)
        Try
            If Not 进程.HasExited Then 进程.Kill(entireProcessTree:=True)
        Catch ex As InvalidOperationException
            ' FFmpeg 可能在检查后自行结束。
        Catch ex As ComponentModel.Win32Exception When 进程.HasExited
        End Try
    End Sub

    Private Shared Function 汇总帧数(样本 As List(Of (秒数 As Double, 累计帧数 As Long)), 时长 As Double, 资源 As 基准测试资源采样_v6) As 测试结果
        If 样本.Count = 0 OrElse 时长 <= 0 Then Return New 测试结果 With {.资源 = 资源}
        Dim 总帧数 = 样本.Last().累计帧数
        Dim 每秒帧数 As New List(Of Double)
        Dim 上秒帧数 As Long = 0
        Dim 当前帧数 As Long = 0
        Dim 样本索引 = 0
        For 秒 As Integer = 1 To CInt(Math.Floor(时长))
            While 样本索引 < 样本.Count AndAlso 样本(样本索引).秒数 <= 秒
                当前帧数 = 样本(样本索引).累计帧数
                样本索引 += 1
            End While
            每秒帧数.Add(当前帧数 - 上秒帧数)
            上秒帧数 = 当前帧数
        Next
        Dim 平均帧数 = 总帧数 / 时长
        If 每秒帧数.Count = 0 Then 每秒帧数.Add(平均帧数)
        Return New 测试结果 With {
            .总帧数 = 总帧数, .最低帧数 = 每秒帧数.Min(), .最高帧数 = 每秒帧数.Max(), .平均帧数 = 平均帧数, .时长秒数 = 时长, .资源 = 资源
        }
    End Function

    Private Shared Function 格式化资源占用(资源 As 基准测试资源采样_v6) As String
        Return String.Join("<br>",
            格式化资源行("CPU", 资源.CPU, "{0:F1}%"),
            格式化资源行("RAM", 资源.RAM),
            格式化资源行("GPU", 资源.GPU, "{0:F1}%"))
    End Function

    Private Shared Function 格式化资源行(名称 As String, 统计 As 基准测试资源采样_v6.占用统计, 格式 As String) As String
        Dim 综合 = 统计.综合占用
        If Not 综合.HasValue Then Return $"{名称} 综合占用 N/A | 最低值 N/A | 最高值 N/A"
        Dim 格式化 = Function(值 As Double) String.Format(Globalization.CultureInfo.InvariantCulture, 格式, 值)
        Return $"{名称} 综合占用 {格式化(综合.Value)} | 最低值 {格式化(统计.最低值)} | 最高值 {格式化(统计.最高值)}"
    End Function

    Private Shared Function 格式化资源行(名称 As String, 统计 As 基准测试资源采样_v6.占用统计) As String
        Dim 综合 = 统计.综合占用
        If Not 综合.HasValue Then Return $"{名称} 综合占用 N/A | 最低值 N/A | 最高值 N/A"
        Return $"{名称} 综合占用 {Form_v6_性能监控.格式化字节(CULng(综合.Value))} | 最低值 {Form_v6_性能监控.格式化字节(CULng(统计.最低值))} | 最高值 {Form_v6_性能监控.格式化字节(CULng(统计.最高值))}"
    End Function
    Private Shared Function 获取结果评价(每秒编码帧数 As Double) As String
        Select Case 每秒编码帧数
            Case <= 1
                Return $"<span style=""color:IndianRed"">等到宇宙热寂，没有使用价值</span>"
            Case <= 2
                Return $"<span style=""color:IndianRed"">等到太阳熄灭，没有使用价值</span>"
            Case <= 3
                Return $"<span style=""color:IndianRed"">等到天荒地老，没有使用价值</span>"
            Case <= 10
                Return $"<span style=""color:IndianRed"">很慢，考虑睡觉加速时间流逝</span>"
            Case <= 20
                Return $"<span style=""color:Orange"">较慢，建议合理安排时间</span>"
            Case <= 40
                Return $"<span style=""color:White"">中等，适合日常规模的任务</span>"
            Case <= 60
                Return $"<span style=""color:CornflowerBlue"">较快，适合日常小规模的任务</span>"
            Case > 60
                Return $"<span style=""color:YellowGreen"">很快，适合大规模的任务</span>"
            Case Else
                Return $"??? 这里还能有意外情况我也是服了喵 ???"
        End Select
    End Function

    Friend Shared Function 获取当前配置显示() As String
        Dim CPU = Agent工具封装_v6.获取处理器名称()
        Dim 内存 = Form_v6_性能监控.格式化字节(Agent工具封装_v6.获取总物理内存字节数())
        Dim 配置 As New List(Of String) From {硬件名称着色(CPU, "MediumPurple"), 内存}
        Try
            Dim LakeUI显卡 = GpuMonitor.GetGpus()
            For Each 适配器 In Form_v6_参数面板_解码参数.枚举DXGI适配器()
                If (适配器.Flags And (AdapterFlags.Software Or AdapterFlags.Remote)) <> 0 Then Continue For
                Select Case 适配器.VendorId
                    Case 0, &H1414, &H15AD, &H1AF4, &H80EE, &H1234, &H1B36
                        Continue For
                End Select
                Dim 名称 = 适配器.Description.Trim(ChrW(0), " "c)
                Dim 监控适配器 = LakeUI显卡.FirstOrDefault(Function(gpu) String.Equals(gpu.Name, 名称, StringComparison.OrdinalIgnoreCase))
                If 监控适配器 IsNot Nothing Then 名称 = 监控适配器.Name
                If String.IsNullOrWhiteSpace(名称) OrElse 名称.Contains("virtual", StringComparison.OrdinalIgnoreCase) OrElse
                   名称.Contains("remote", StringComparison.OrdinalIgnoreCase) Then Continue For
                Select Case 适配器.VendorId
                    Case &H10DE : 配置.Add(硬件名称着色(名称, "YellowGreen"))
                    Case &H1002, &H1022 : 配置.Add(硬件名称着色(名称, "IndianRed"))
                    Case &H8086 : 配置.Add(硬件名称着色(名称, "CornflowerBlue"))
                    Case Else : 配置.Add(硬件名称着色(名称, Nothing))
                End Select
            Next
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine(ex.Message)
        End Try
        Return String.Join(" | ", 配置)
    End Function

    Private Shared Function 硬件名称着色(名称 As String, 颜色 As String) As String
        Dim 文本 = Net.WebUtility.HtmlEncode(名称)
        Return If(颜色 Is Nothing, 文本, $"<span style=""color:{颜色}"">{文本}</span>")
    End Function

    Friend Structure 测试结果
        Public 总帧数 As Long
        Public 最低帧数 As Double
        Public 最高帧数 As Double
        Public 平均帧数 As Double
        Public 时长秒数 As Double
        Public 资源 As 基准测试资源采样_v6
    End Structure
End Class
