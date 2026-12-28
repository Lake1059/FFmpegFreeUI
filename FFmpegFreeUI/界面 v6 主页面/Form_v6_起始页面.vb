Imports LakeUI

Public Class Form_v6_起始页面

    Private Sub MarkDownViewer_LinkClicked(sender As Object, e As LakeUI.LinkClickedEventArgs) Handles MarkDownViewer1.LinkClicked, MarkDownViewer2.LinkClicked, MarkDownViewer3.LinkClicked
        Process.Start(New ProcessStartInfo With {.FileName = e.LinkText, .UseShellExecute = True})
    End Sub

    Private Sub Form_v6_起始页面_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        MarkDownViewer1.Text = 链接和文档Markdown
        MarkDownViewer2.Text = 生态合集Markdown
        MarkDownViewer3.Text = 动态剧场Markdown
    End Sub

    ' 起始页与 Agent 共用原文，读取资料不依赖控件是否已加载。
    Friend Const 链接和文档Markdown As String = "
> 不要相信 AI 的建议！编码是纯主观的，业务能力差的模型回答一律视为全错，不容异议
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

    Friend Const 生态合集Markdown As String = "
#### [FFF.Player / 3FP](https://github.com/Lake1059/FFF_Project) 播放器
超绝推荐，全球顶级 T0 色彩精准，全自研管线，全 GPU 渲染链路 + 真实高亮 HDR 支持，可独占直通，歌词字幕弹幕 + 全景

+ 可能是首款 DX12 播放器
+ 可自行更换 ffmpeg 组件使用
+ 单文件发行极致轻量、免费、无广告

#### [FFF.Recorder / 3FR](https://github.com/Lake1059/FFF_Project) 录制器
日常高规格录制平替，将常规录屏软件的简单快速和近似 OBS 的专业控制进行了融合

> 下列产品来自社区
> 遇到问题请向对应的开发者反馈

#### [3FCompare / 3FC](https://github.com/luoye-cpu/3FCompare) 盯帧对比工具
**作者：luoye-cpu**   NVIDIA ICAT 的上位替代，全编码支持 + 更好的同步和色彩

#### [VS Player / VSP](https://github.com/user-Wing/VS-Renderer-GUI) 3FP 社区版
**作者：user-Wing**   3FP 主流技术栈版，另一种发展方向的 3FP，小功能更多

#### [VideoEnhancer on 3FUI](https://github.com/maxzrb/VideoEnhancer) AI 超分补帧
**作者：user-Wing**   将市面主流的超分和补帧模型接入 3FUI
"

    Friend Const 动态剧场Markdown As String = "
#### 2026/12/28   v6.6.17
再见 2026！作为今年的最后一个更新也有非常值得一看的内容：由社区提供的更好的质量评测已实装，现在你能根据自己的情况选择更加合适的评测方案；重做了部分设置交互，在性能监控页的处理器视图中有一个隐藏操作，另外 LakeUI 也重新调整了状态面板控件的呈现。让我们共同期待 2027 年的船新内容！
-----
#### 2026/12/25   [全新官网](https://ffmpegfreeui.top/) 现已上线
大肥鱼累计吃掉了3亿token喵~
-----
#### 2026/12   AOM 已发布 [SVT-AV2](https://github.com/AOMediaCodec/SVT-AV2)
目前 ffmpeg 尚未提供支持，但此次新编码的推进速度远超历史，也许我们能够在 2027 年内方便地用上~
-----
#### 2026/12/23   v6.6.13
LakeUI 修正了一些绘制质量问题，同步了 DX11 和 DX12 的视觉质量，3FUI 也对全局缩放进行了一些瑕疵修正。全体起立！分段编码 & 断点续编 现已加入免费豪华套餐，仅支持标准编码任务，不支持剪辑区间和部分滤镜，同时修补了一些联合逻辑故障。现在参数总览页面的文本呈现已经上色，color is all your need！还有 One more thing~，现在 Agent 设置已改为多端点切换。
-----
#### 2026/12/17   v6.6.11
LakeUI 现在拥有全局界面缩放功能，可以像主流游戏引擎和 Web 那样随时放大界面，更加适合超高分屏，厉不厉害你A哥。Amazing~，3FUI 现在提供 FFmpeg 版本管理功能以便你可以随时切换 ffmpeg，还可以给每个编码功能选择不一样的版本，Only 3FUI can do！现在你终于可以选择关闭编码队列自恢复机制，但是我非常不建议这么做，你不是赌神
-----
#### 2026/12/13   v6.6.9
6.3 Astra 的实力你是知道的，一上任就为我们带来综合性能提升超百倍的全新队列自恢复机制，整理了 ffmpeg 上千条错误对应的解决办法来方便新手，还有帧率更高的平滑滚动能更好地利用 GPU 性能，并且让新的渲染后端在设计器中的性能又恢复到了原生水平；其实一开始我的钱包是拒绝的，但是我试了一下之后，哇~，爆率真的很高，还送意外惊喜
-----
#### 2026/12/13
劳大，把起始页改成这么复古的风格真的好吗，怎么长得跟史前论坛一样
> MAN~，那软件更新板块不还是原来的风格嘛，我故意保留了这一部分，这样你才知道是升级了而不是被夺舍了，并且以后每周我都可以用这个水更新了 (bushi)
-----
#### 2026/12/12
发现了 [NagatoAsa/ffmpegfreeui-rs](https://github.com/NagatoAsa/ffmpegfreeui-rs) 使用 Rust 重写的 3FUI 跨平台独立项目
> 那你能用 Rust 重写 Rust 嘛~
-----
#### 2026/12/12
发现了 [nas200-timmy/linux-3fui-wedui](https://github.com/nas200-timmy/linux-3fui-wedui) 3FUI 的 Linux / 网页移植版
> 别问了我真的买不起 NAS
-----
#### 2026/12/12
发现了 [Cloud-FeiYang/Suzu](https://github.com/Cloud-FeiYang/Suzu) 让 Adobe Premiere Pro 使用 3FUI 导出
> 不知道 Adobe 看了是什么心情
-----
#### 2026/12
内部成员发布 [luoye-cpu/ffmpegfreeui-vmafx](https://github.com/luoye-cpu/ffmpegfreeui-vmafx) 将 VMAFx GPU 评测加入 3FUI
> 戈门的冲浪速度总是那么超前
-----
#### 2026/12
内部成员发布 [CialloKing/FFmpeg-Command-Forge](https://github.com/CialloKing/FFmpeg-Command-Forge) 3FUI 的 网页端离线命令行生成器
> 要不你把任务管理也做了吧
-----
#### 2026/8
内部成员发布 [maxzrb/VideoEnhancer](https://github.com/maxzrb/VideoEnhancer) 作为 3FUI 插件的超分和补帧工具
> 有一种我软件被强兼了的感觉
"

    Private Sub 起始页布局(sender As Object, e As LayoutEventArgs) Handles MP_1.Layout
        Dim 可用宽度 = MP_1.DisplayRectangle.Width - ModernPanel7.DeviceLayout.Width - ModernPanel8.DeviceLayout.Width
        Dim 栏宽 = Math.Max(0, 可用宽度 \ 3)
        ModernPanel4.DeviceLayout.Width = 栏宽
        MP_动态栏.DeviceLayout.Width = 栏宽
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
                CleanupD2DResources(D3DCacheCleanupLevel.ReleaseRenderTargets, invalidateAfterCleanup:=True)
        End Select
        MCB_清理内存.SelectedIndex = -1
    End Sub

    Private Sub MB_软件本体更新_Click(sender As Object, e As EventArgs) Handles MB_软件本体更新.Click
        If ExOverlayMsgBox(FormMain_v6, $"强制检查本体更新？{If(网络功能.检查软件本体更新最后一次错误 <> "", vbCrLf & vbCrLf & "最后的错误信息：" & 网络功能.检查软件本体更新最后一次错误, "")}", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
            网络功能.检查软件本体更新()
        End If
    End Sub

    Private Sub MB_更新器更新_Click(sender As Object, e As EventArgs) Handles MB_更新器更新.Click
        If ExOverlayMsgBox(FormMain_v6, $"强制检查更新器更新？{If(网络功能.检查更新器更新最后一次错误 <> "", vbCrLf & vbCrLf & "最后的错误信息：" & 网络功能.检查更新器更新最后一次错误, "")}", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
            网络功能.检查更新器更新(True)
        End If
    End Sub

End Class
