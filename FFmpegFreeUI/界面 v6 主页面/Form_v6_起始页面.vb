Imports LakeUI

Public Class Form_v6_起始页面

    Private Sub MarkDownViewer_LinkClicked(sender As Object, e As LakeUI.LinkClickedEventArgs) Handles MarkDownViewer1.LinkClicked, MarkDownViewer2.LinkClicked, MarkDownViewer3.LinkClicked
        Process.Start(New ProcessStartInfo With {.FileName = e.LinkText, .UseShellExecute = True})
    End Sub

    Private Sub Form_v6_起始页面_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.MarkDownViewer1.Text = "
> 不要相信 AI 的建议！编码是纯主观的，业务能力差的模型的回答一律视为全错，不容异议
- [3FUI GitHub 仓库](https://github.com/Lake1059/FFmpegFreeUI)
- 官网 [ffmpegfreeui.top](https://ffmpegfreeui.top)<br>此为长域名，短域名将于 2028 年废弃
- [3FUI 开发者主页](https://space.bilibili.com/319785096) (哔哩哔哩)<br>唯一动态发布地，无其他流媒体账号
- 爱发电 [ifdian.net](https://afdian.com/a/1059Studio)<br>购买 SP 支持者包请前往电铺页面
- 加入 [Q主群](https://qm.qq.com/q/fiauAsddG8) 与开发者和核心成员探讨<br>另有 [Q分群](https://qm.qq.com/q/nKoapm6KyW) 可供长期潜水<br>群内有自编译完整版 FFmpeg 提供

> 3FUI 的教程均由核心成员或热心用户编写，如果你也编写了自己的教程，欢迎向我投稿
- [知乎 终末诗的教程](https://zhuanlan.zhihu.com/p/2053530841180009271)
- [ARXChem 的博客教程](https://www1.arxchem.top/docs/1)

> 3FUI 由 [LakeUI](https://github.com/Lake1059/LakeUI) 提供现代化呈现<br>采用全量 DirectX 11 & 12 绘制让 WinForms 这个传统的框架再次伟大

### 新图标征集活动
为了提高 3FUI 的辨识度，特此举办图标征集活动，即日起至二周年时刻，期限一年，最终结果由群内成员初审 + 开发者本人最终决定，**最终被采纳者** 和 **未采纳但优秀作品者** 可直接获得 SP 支持者包和金钱奖励（不确定有多少，取决于我富裕程度），参与既表示同意此条款：创作者继续拥有作品的版权但无权撤回给 3FUI 的使用授权，图标还将被用于 3FUI 商业宣传用途以及其他所有人的非商业用途。
图标设计有以下两条赛道，虽然原则上只会采纳一个但如遇质量足够高会同时采纳：
- 专业软件方向：像是 Adobe、各大 MC 启动器、WinUI 等风格
- 二次元方向：像是各大二游的助手软件
设计要求如下：
- 必须带透明通道，必须是正方形
- 最终交付分辨率至少 128 像素边长的 PNG 或 SVG 矢量图
- 在 Windows 100% 缩放的桌面图标尺寸下必须细节清晰
投稿方式：
- 直接加主群发到群文件的【新图标征集】文件夹
- 在B站发动态 @湖边的稻草

"

        Me.MarkDownViewer2.Text = "
#### [FFF.Player / 3FP](https://github.com/Lake1059/FFF_Project) 播放器
超绝推荐，全球顶级 T0 色彩精准，全自研管线，全 GPU 渲染链路 + 真实高亮 HDR 支持，可独占直通，歌词字幕弹幕 + 全景

#### [FFF.Recorder / 3FR](https://github.com/Lake1059/FFF_Project) 录制器
日常高规格录制平替，将常规录屏软件的简单快速和近似 OBS 的专业控制进行了融合

> 下列产品来自社区
> 遇到问题请向对应的开发者反馈

#### [3FCompare / 3FC](https://github.com/luoye-cpu/3FCompare) 盯帧对比工具
**作者：luoye-cpu**   NVIDIA ICAT 的上位替代，全编码支持 + 更好的同步和色彩

#### [VS Player / VSP](https://github.com/user-Wing/VS-Renderer-GUI) 3FP 社区版
**作者：user-Wing**   3FP 主流技术栈版，另一种发展方向的 3FP，小功能更多

#### [VideoEnhancer on 3FUI](https://github.com/user-Wing/VS-Renderer-GUI) AI 超分补帧
**作者：user-Wing**   将市面主流的超分和补帧模型接入 3FUI
"

        Me.MarkDownViewer3.Text =
"
#### 2026-12-14
劳大，把起始页改成这么复古的风格真的好吗，怎么长得跟史前论坛一样
> 那软件更新板块不还是原来的风格嘛，我故意保留了这一部分，这样你才知道是升级了而不是被夺舍了，并且以后每周我都可以用这个水更新了 (bushi)
-----
#### 2026-12-12
发现了 [NagatoAsa/ffmpegfreeui-rs](https://github.com/NagatoAsa/ffmpegfreeui-rs) 使用 Rust 重写的 3FUI 跨平台独立项目
> 那你能用 Rust 重写 Rust 嘛~
-----
#### 2026-12-12
发现了 [nas200-timmy/linux-3fui-wedui](https://github.com/nas200-timmy/linux-3fui-wedui) 3FUI 的 Linux / 网页移植版
> 别问了我真的买不起 NAS
-----
#### 2026-12-12
发现了 [Cloud-FeiYang/Suzu](https://github.com/Cloud-FeiYang/Suzu) 让 Adobe Premiere Pro 使用 3FUI 导出
> 不知道 Adobe 看了是什么心情
-----
#### 2026-12
内部成员发布 [luoye-cpu/ffmpegfreeui-vmafx](https://github.com/luoye-cpu/ffmpegfreeui-vmafx) 将 VMAFx 评测加入 3FUI
> 戈门！
-----
#### 2026-12
内部成员发布 [CialloKing/FFmpeg-Command-Forge](https://github.com/CialloKing/FFmpeg-Command-Forge) 3FUI 的 网页端离线命令行生成器
> 要不你把任务管理也做了吧
-----
#### 2026-8
内部成员发布 [maxzrb/VideoEnhancer](https://github.com/maxzrb/VideoEnhancer) 作为 3FUI 插件的超分和补帧工具
> 有一种我软件被强兼了的感觉
"
    End Sub

    Private Sub Form_v6_起始页面_SizeChanged(sender As Object, e As EventArgs) Handles Me.SizeChanged
        Dim a = (Me.MP_1.Width - Me.MP_1.Padding.Left * 2 - Me.ModernPanel7.Width - Me.ModernPanel8.Width) / 3
        Me.ModernPanel4.Width = a
        Me.MP_动态栏.Width = a
    End Sub

    Private Sub MCB_清理内存_SelectedIndexChanged(sender As Object, e As EventArgs) Handles MCB_清理内存.SelectedIndexChanged
        Select Case MCB_清理内存.SelectedIndex
            Case 0
                GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced, True, True)
                GC.WaitForPendingFinalizers()
            Case 1
                EmptyWorkingSet(Process.GetCurrentProcess.Handle)
            Case 2
                CleanupD2DResources(D3DCacheCleanupLevel.TrimToBudget, Me)
            Case 3
                CleanupD2DResources(D3DCacheCleanupLevel.ReleaseAllCaches, Me)
            Case 4
                CleanupD2DResources(D3DCacheCleanupLevel.ReleaseEverything, Me)
        End Select
        MCB_清理内存.SelectedIndex = -1
    End Sub

    Private Sub MB_软件本体更新_Click(sender As Object, e As EventArgs)
        If ExOverlayMsgBox(FormMain_v6, $"强制检查本体更新？{If(网络功能.检查软件本体更新最后一次错误 <> "", vbCrLf & vbCrLf & "最后的错误信息：" & 网络功能.检查软件本体更新最后一次错误, "")}", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
            网络功能.检查软件本体更新()
        End If
    End Sub

    Private Sub MB_更新器更新_Click(sender As Object, e As EventArgs)
        If ExOverlayMsgBox(FormMain_v6, $"强制检查更新器更新？{If(网络功能.检查更新器更新最后一次错误 <> "", vbCrLf & vbCrLf & "最后的错误信息：" & 网络功能.检查更新器更新最后一次错误, "")}", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
            网络功能.检查更新器更新(True)
        End If
    End Sub


    <CodeAnalysis.SuppressMessage("Performance", "CA1861:不要将常量数组作为参数", Justification:="<挂起>")>
    Private Sub MB_3FP极简本地播放器_Click(sender As Object, e As EventArgs)
        Select Case ExOverlayMsgBox(FormMain_v6, "
3FP 不是市面上常见的套壳播放器，采用自主 D3D11 渲染引擎，由 avcodec 等 dll 解码后直接送到自己的渲染逻辑中，没有任何第三方插手，全 GPU 渲染链路 + 真实高亮 HDR 支持，占用极低，功能极简，可完全取代普通人的日常本地播放需求，也支持单独的音频和图片。同时色彩超级精准，达到全球T0梯队。

私有协议：3FP 作为 3FUI 的全新可视化剪辑区间交互软件，当 3FP 切换至剪辑区间模式时键盘方向键变为帧级精确操作以及提供帧级时间戳显示，可一键送入 3FUI 的参数面板。

过老的 Win10 版本不兼容，强烈推荐 Windows 10 22H2+
界面仿 PotPlayer 设计，更易于上手，但功能有较大差别
理论上支持 ffmpeg 的全部编码，工程上需要逐步适配
使用 WASAPI 音频输出，支持独占模式以提供最佳音质
支持播放列表，可用于大屏幕的音乐播放，支持 LRC 滚动歌词
支持 SRT / ASS / SSA / SUP / MKS 字幕
支持 MKA 外挂音轨
支持哔哩哔哩规范的弹幕
支持 360° 全景视频，自由控制镜头角度和视野角度
自由切换 HDR\原始SDR\映射SDR，适配不同观看需求
HDR 映射 SDR 可调整参考亮度以适配不同制作水平的片源", {"立即下载", "前往仓库查看", "现在不"}, "获取 FFF.Player / 3FP")
            Case 0
                Process.Start(New ProcessStartInfo With {.FileName = "https://github.com/Lake1059/FFF_Project/releases", .UseShellExecute = True})
            Case 1
                Process.Start(New ProcessStartInfo With {.FileName = "https://github.com/Lake1059/FFF_Project", .UseShellExecute = True})
        End Select
    End Sub

    <CodeAnalysis.SuppressMessage("Performance", "CA1861:不要将常量数组作为参数", Justification:="<挂起>")>
    Private Sub MB_3FR单源录制器_Click(sender As Object, e As EventArgs)
        Select Case ExOverlayMsgBox(FormMain_v6, "
3FR 是一款简单明确的单源录屏软件，它不对标市面上任何产品，而是一条全新的赛道：3FR 将常规录屏软件的简单快速和近似 OBS 的专业控制进行了融合，可谓是又简单又专业。

最低系统要求 Windows 10 1803，推荐 Windows 10 2004+
只使用 WGC 进行窗口捕获 + 显示器捕获，反作弊安全
收录 AV1/HEVC/AVC 的软件编码器和红绿蓝三家硬件编码器
自由使用 CRF/CQ/QP/自定义参数 来进行质量控制
支持 CFR/VFR 自由切换
支持 420/422/444 采样，支持 8bit/10bit
支持 HDR PQ，可调节 SDR 亮度和 HDR 最大亮度
音频收录 AAC/NMR/FDK，无损支持 WAV 24bit/32bit 和 FLAC
MKV 直出，无混流合成步骤，被中断仍可正常播放", {"立即下载", "前往仓库查看", "现在不"}, "获取 FFF.Recorder / 3FR")
            Case 0
                Process.Start(New ProcessStartInfo With {.FileName = "https://github.com/Lake1059/FFF_Project/releases", .UseShellExecute = True})
            Case 1
                Process.Start(New ProcessStartInfo With {.FileName = "https://github.com/Lake1059/FFF_Project", .UseShellExecute = True})
        End Select
    End Sub

End Class
