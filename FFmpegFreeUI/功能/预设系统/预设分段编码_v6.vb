Imports System.Globalization
Imports F = FFmpegFreeUI.预设数据_v6.滤镜排序单片结构.标识符枚举

Partial Public Class 预设管理_v6
    Friend Shared Function 分段冲突(a As 预设数据_v6) As String
        If a.视频参数_分段分钟 = 0 Then Return ""
        初始化空集合(a)
        If a.剪辑区间_方法 <> 预设数据_v6.剪辑方法.未知 OrElse Not String.IsNullOrWhiteSpace(a.剪辑区间_入点) OrElse Not String.IsNullOrWhiteSpace(a.剪辑区间_出点) Then Return "分段编码不能同时设置剪辑区间，请关闭分段编码或清空剪辑区间。"
        If Not 分段分钟.Contains(a.视频参数_分段分钟) OrElse Not 分段最低分钟.Contains(a.视频参数_分段最低分钟) Then Return "无效的分段时长或输入要求。"
        If a.输出_输出文件参数使用方法 <> 预设数据_v6.输出文件参数使用方法.正常使用 OrElse a.视频参数_视频帧服务器_使用AviSynth OrElse a.视频参数_视频帧服务器_使用VapourSynth OrElse a.视频参数_比特率_控制方式 = 预设数据_v6.视频全局质量控制方式.TPE Then Return "分段编码仅支持标准单次编码，不支持帧服务器、二次编码或特殊输出。"
        If {a.自定义参数_完全自己写, a.自定义参数_开头参数, a.自定义参数_之前参数, a.自定义参数_之后参数, a.自定义参数_最后参数}.Any(Function(s) Not String.IsNullOrWhiteSpace(s)) Then Return "分段编码不支持完全自写命令或在指定位置插入参数，请使用质量控制或音视频流参数。"
        For Each 参数 In {a.视频参数_质量控制_进阶参数集, a.自定义参数_视频参数, a.自定义参数_音频参数}
            Dim 冲突 = System.Text.RegularExpressions.Regex.Match(If(参数, ""), "(?:^|\s)(-[a-zA-Z0-9_]+)(?=[:=\s]|$)")
            While 冲突.Success
                Select Case 冲突.Groups(1).Value.ToLowerInvariant()
                    Case "-i", "-ss", "-sseof", "-to", "-t", "-itsoffset", "-itsscale", "-copyts", "-r", "-fpsmax", "-fps_mode", "-vsync", "-frames", "-vframes", "-aframes", "-shortest", "-pass", "-passlogfile", "-map", "-filter", "-filter_complex", "-vf", "-af", "-lavfi", "-vn", "-an", "-c", "-codec", "-vcodec", "-acodec", "-f", "-enc_time_base", "-video_track_timescale", "-bsf", "-timestamp"
                        Return $"分段编码不能在质量或流参数中覆盖输入输出、时间轴或滤镜：{冲突.Groups(1).Value}。"
                End Select
                冲突 = 冲突.NextMatch()
            End While
        Next
        If 已设置(a.自定义参数_视频滤镜, a.自定义参数_音频滤镜, a.视频参数_烧录字幕_自己写滤镜取代所有设置) Then Return "分段编码暂不支持自定义滤镜，请使用内置滤镜。"
        Dim codec = 视频编码器数据库_v6.获取编码器数据(a.视频参数_编码器_具体编码)
        If codec Is Nothing OrElse codec.是否禁用 OrElse codec.是否复制流 OrElse a.视频参数_编码器_类型 = 预设数据_v6.视频编码器类型.图片 OrElse a.流控制_启用保留其他视频流 OrElse a.流控制_将视频参数应用于指定流.Length > 0 Then Return "分段编码需要重编码第一路视频，不能复制、禁用或指定其他视频流。"
        If a.视频参数_帧速率 <> "" OrElse a.视频参数_帧速率模式 <> "" Then Return "分段编码需要保留原始帧率和时间轴。"
        For Each item In a.滤镜排序系统
            If item.是自定义滤镜 OrElse item.滤镜标识符 = F.自定义视频滤镜 OrElse item.滤镜标识符 = F.自定义音频滤镜 Then Return "分段编码暂不支持自定义滤镜，请使用内置滤镜。"
            ' 视频只放行可逐帧独立处理的内置滤镜；音频在合并阶段一次处理。
            Select Case item.滤镜标识符
                Case F.裁剪, F.缩放, F.锐化, F.画面翻转, F.色彩转换, F.调色, F.像素格式预先转换
                    If item.滤镜目标流类型 = 预设数据_v6.滤镜排序单片结构.流类型.视频 Then Continue For
                Case F.音频响度标准化, F.音频格式转换, F.音频重采样
                    If item.滤镜目标流类型 = 预设数据_v6.滤镜排序单片结构.流类型.音频 Then Continue For
            End Select
            Return $"滤镜「{获取滤镜显示名称(item.滤镜标识符)}」不支持直接分段编码，请移除此滤镜或关闭分段编码。"
        Next
        Return ""
    End Function

    Friend Shared Function 分段探测参数(输入 As String) As String
        Return $"-v error -select_streams v:0 -show_entries packet=pts_time:stream=r_frame_rate:format=start_time,duration -of default=nw=1 {Q(应用转译模式路径(输入))}"
    End Function

    Friend Shared Function 视频分段命令(a As 预设数据_v6, 输入 As String, 目标 As String, 起点 As String, 帧数 As String, 帧率 As String, 时间基 As String) As String
        ' 从目标帧前半帧寻址，再将本段时间戳归零，避免 CFR 同步补帧。
        Dim filters As New List(Of String) From {"setpts=PTS-STARTPTS"}
        For Each item In a.滤镜排序系统
            If item.滤镜目标流类型 <> 预设数据_v6.滤镜排序单片结构.流类型.视频 Then Continue For
            AddRaw(filters, 清理线性滤镜片段(获取滤镜片段(a, item, 输入, 目标)))
        Next
        Dim args = 生成编码参数(a, 预设数据_v6.命令行阶段.普通单次, New List(Of String) From {"v:0"}, Nothing, True, False, True, False, 输入, 目标, 仅视频:=True)
        Return $"-hide_banner -y -xerror -ss {起点} {生成解码参数(a)} -i {Q(应用转译模式路径(输入))} -map 0:v:0 -an -sn -dn -map_chapters -1 -vf {Q(String.Join(",", filters))} {args} -r {帧率} -frames:v {帧数} -video_track_timescale {时间基} {Q(应用转译模式路径(目标))}"
    End Function
End Class
