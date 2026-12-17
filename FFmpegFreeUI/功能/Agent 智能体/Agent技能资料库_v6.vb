Imports System.Text
Imports System.Text.Json

Partial Public NotInheritable Class Agent技能资料库_v6
    Private Sub New()
    End Sub

    Private Const 资料库说明 As String = "3FUI 操作、起始页、内置编码器、队列自恢复、工具权限与编码建议。"
    Private Shared ReadOnly 资料Json选项 As New JsonSerializerOptions(JsonSO) With {.WriteIndented = False, .IgnoreReadOnlyProperties = True}

    ' 索引、入口导航和读取共用注册表。列出技能时不加载正文或初始化编码器数据库。
    Private Shared ReadOnly 内置章节 As (名称 As String, 标题 As String, 说明 As String, 读取 As Func(Of String))() = {
        ("environment-workflow", "环境与工作流", "本机版本、界面、参数到入队、FFmpeg 版本管理。", AddressOf 环境与工作流),
        ("home-links", "起始页 · 链接和文档", "项目、官网、社群、教程和活动原文。", Function() Form_v6_起始页面.链接和文档Markdown),
        ("home-ecosystem", "起始页 · 3F 生态合集", "相关软件和社区项目原文。", Function() Form_v6_起始页面.生态合集Markdown),
        ("home-news", "起始页 · 动态剧场", "随本版发布的更新记录与动态，不代表云端最新版本。", Function() Form_v6_起始页面.动态剧场Markdown),
        ("permissions-network", "权限与联网", "权限等级、联网模式、本地文件和命令边界。", AddressOf 权限与联网),
        ("agent-tools", "Agent 工具", "按场景选工具、询问用户、搜索和分页。", AddressOf Agent工具说明),
        ("parameter-panel", "参数面板", "字段、控件、补丁、输出命名和多轨决策。", AddressOf 参数面板),
        ("encoders", "内置编码器数据库", "视频、图片和音频索引。用 encoders/<名称或音频私有ID> 查参数详情。", AddressOf 编码器索引),
        ("command-generation", "命令生成", "阶段、剪辑、附件、字幕和自定义参数。", AddressOf 命令生成),
        ("filters-streams", "滤镜与流控制", "排序、内置滤镜、filter_complex 和流映射。", AddressOf 滤镜与流控制),
        ("queue-recovery", "编码队列自恢复", "开关、断电恢复、缓存、旧进程与重跑限制。", AddressOf 队列自恢复),
        ("queue-integrated-tools", "队列与集成工具", "查询、控制、预设同步、调度、合并与混流。", AddressOf 队列与集成工具),
        ("stream-extraction", "抽流工具", "单文件多流选择、输出命名和避免重复执行。", AddressOf 抽流工具),
        ("presets-files", "预设与文件", "预设来源、保存、准备文件和对话附件。", AddressOf 预设与文件上下文),
        ("recommendations", "推荐策略", "开发者建议的位深、编码器和质量起点。", AddressOf 推荐策略),
        ("dolby-vision", "杜比视界编码", "Profile 分流、参数、P7 转单轨 8.1 与校验。", AddressOf 杜比视界编码)
    }

    <CodeAnalysis.SuppressMessage("Performance", "CA1861:不要将常量数组作为参数", Justification:="<挂起>")>
    Public Shared Function 列出技能(Optional offset As Integer = 0, Optional limit As Integer = 10) As String
        Dim references As New List(Of Dictionary(Of String, Object)) From {引用("SKILL.md", "入口说明", "阅读规则和章节导航。")}
        For Each 章节 In 内置章节
            references.Add(引用($"references/{章节.名称}.md", 章节.标题, 章节.说明))
        Next
        Dim skills As New List(Of Dictionary(Of String, Object)) From {
            New Dictionary(Of String, Object) From {
                {"name", "ffmpegfreeui"}, {"source", "builtin"},
                {"aliases", New String() {"3fui", "ffmpeg-free-ui", "ffmpegfreeui"}},
                {"description", 资料库说明}, {"usage", "按需读取相关章节，实时状态以工具为准。"},
                {"references", references}
            }}
        Dim errors As New List(Of String)
        skills.AddRange(获取用户技能元数据(errors))
        offset = Math.Max(0, offset)
        limit = Math.Clamp(limit, 1, 10)
        Dim page = skills.Skip(offset).Take(limit).ToList()
        Dim hasMore = CLng(offset) + page.Count < skills.Count
        Dim payload As New Dictionary(Of String, Object) From {
            {"skills", page},
            {"total", skills.Count},
            {"has_more", hasMore},
            {"next_offset", If(hasMore, CObj(offset + page.Count), Nothing)},
            {"errors", errors.Take(10).ToList()}
        }
        ' JSON 本身也必须落在工具上下文预算内，不能截成无法解析的半个索引。
        While page.Count > 1 AndAlso JsonSerializer.Serialize(payload, 资料Json选项).Length > 12000
            page.RemoveAt(page.Count - 1)
            payload("has_more") = True
            payload("next_offset") = offset + page.Count
        End While
        Return JsonSerializer.Serialize(payload, 资料Json选项)
    End Function

    Public Shared Function 读取资料(skillName As String, referenceName As String,
                                  Optional startLine As Integer = 1, Optional lineCount As Integer = 100,
                                  Optional startColumn As Integer = 1) As String
        If Not 是3FUISkill(skillName) Then Return 读取用户技能(skillName, referenceName, startLine, lineCount, startColumn)
        Return 分页技能文本(读取内置资料(referenceName), startLine, lineCount, startColumn)
    End Function

    Private Shared Function 读取内置资料(referenceName As String) As String

        Dim key = 规范化引用名(referenceName)
        Select Case key
            Case "", "skill", "overview"
                Return Skill说明()
            Case "tools"
                key = "agent-tools"
            Case "dolbyvision", "dovi"
                key = "dolby-vision"
        End Select
        If key.StartsWith("encoders/", StringComparison.Ordinal) Then Return 编码器详情(key.Substring("encoders/".Length))
        For Each 章节 In 内置章节
            If 章节.名称 = key Then Return 章节.读取.Invoke()
        Next
        Return "未知 reference：" & If(referenceName, "") & "。请先调用 list_agent_skills 查看可用 reference。"
    End Function

    Private Shared Function 引用(key As String, title As String, description As String) As Dictionary(Of String, Object)
        Return New Dictionary(Of String, Object) From {
            {"reference", key},
            {"title", title},
            {"description", description}
        }
    End Function

    Private Shared Function 是3FUISkill(value As String) As Boolean
        Select Case If(value, "").Trim().ToLowerInvariant()
            Case "", "ffmpegfreeui", "ffmpeg-free-ui", "3fui"
                Return True
            Case Else
                Return False
        End Select
    End Function

    Private Shared Function 规范化引用名(value As String) As String
        Dim text = If(value, "").Trim().ToLowerInvariant().Replace("\"c, "/"c).TrimStart("/"c)
        If text.StartsWith("references/", StringComparison.Ordinal) Then text = text.Substring("references/".Length)
        If text.EndsWith(".md", StringComparison.Ordinal) Then text = text.Substring(0, text.Length - 3)
        ' 下划线是编码器名称的一部分，例如 av1_nvenc。
        If text.StartsWith("encoders/", StringComparison.Ordinal) Then Return text
        Return text.Replace("_"c, "-"c)
    End Function

    Private Shared Function Skill说明() As String
        Dim sb As New StringBuilder($"---
name: ffmpegfreeui
description: {资料库说明}
---

用 `read_agent_skill_reference` 按需读下列短名或 `references/短名.md`。`list_agent_skills` 也列出 `custom/...` 用户技能，分页用 `next_offset`。正文未完时按提示续读 `start_line` 和 `start_column`。
操作前查状态，只改用户指定内容，操作后核实结果。

")
        For Each 章节 In 内置章节
            sb.AppendLine($"- `{章节.名称}` {章节.标题}。{章节.说明}")
        Next
        Return sb.ToString()
    End Function

    Private Shared Function 环境与工作流() As String
        Return $"# 3FUI 环境与工作流

当前 FFmpegFreeUI 版本 {版本号.获取自身版本号()}，运行于 {Runtime.InteropServices.RuntimeInformation.FrameworkDescription}，使用 Visual Basic、WinForms 和 LakeUI。Agent 在应用内运行，聊天支持基础 Markdown、简单表格、代码块、链接和图片。全局缩放入口为设置 → LakeUI 视觉体验 → 界面放大倍率。起始页三个 `home-*` 章节与控件共用原文，无需切换页面或联网。动态中的版本和宣传文案仅供参考。

参数面板生成 `预设数据_v6`，由 `预设管理_v6` 生成总览和命令。文件可直接拖入队列或从准备文件页提交。入队后任务保留当时的预设，修改面板不会自动同步。部分页面首次显示后才初始化，控件缺失时可用 `get_ui_tabs` 定位，`switch_ui_tab` 切换后复查。

## FFmpeg 版本管理

在设置的「FFmpeg 版本管理」选中目录，右键按功能分配。显式分配即使失效也保留路径。未分配的其他功能优先复用主要编码目录内存在的组件。没有版本分配时还兼容转译辅助的进程覆盖，最终可由 Windows 查找。队列按任务所属功能解析组件。验证编码器时要核对对应构建，不能仅凭 PATH 中的版本判断。"
    End Function

    Private Shared Function 编码器索引() As String
        Dim sb As New StringBuilder("# 内置编码器数据库

读取 `encoders/<键>` 查看参数、候选值、默认值和支持说明，例如 `encoders/av1_nvenc`、`encoders/png`、`encoders/aac.fdk.he`。数据库反映面板配置，不能证明本机 FFmpeg、驱动或硬件支持。自定义项和当前候选用 `get_parameter_field_info` 查询。

## 视频与图片（键为面板名称）
")
        For Each 分类 In 视频编码器数据库_v6.全部分类
            Dim names = 分类.编码器名称列表.Where(Function(name) 视频编码器数据库_v6.全部编码器.ContainsKey(name)).ToList()
            If names.Count > 0 Then sb.AppendLine($"- {分类.类型} / {分类.名称}：{String.Join("、", names)}。{分类.描述}")
        Next
        sb.AppendLine().AppendLine("## 音频（键为预设私有 ID，另列显示名称和命令行名）")
        For Each item In 音频编码器数据库_v6.全部编码器
            sb.AppendLine($"- `{item.私有ID}` {item.显示名称} → {item.命令行编码器名}")
        Next
        Return sb.ToString()
    End Function

    Private Shared Function 编码器详情(key As String) As String
        ' 只查内置索引。获取编码器数据会为任意未知视频名称合成自定义项。
        Dim video As 视频编码器数据库_v6.视频编码器数据 = Nothing
        If 视频编码器数据库_v6.全部编码器.TryGetValue(key, video) Then Return JsonSerializer.Serialize(video, 资料Json选项)
        Dim audio = 音频编码器数据库_v6.获取编码器数据(key)
        If audio IsNot Nothing Then Return JsonSerializer.Serialize(audio, 资料Json选项)

        ' 同一个 FFmpeg 名可能对应不同面板预设，保留所有候选供模型选择。
        Dim keys = 视频编码器数据库_v6.全部编码器.Values.
            Where(Function(item) String.Equals(item.命令行编码器名, key, StringComparison.OrdinalIgnoreCase)).
            Select(Function(item) item.名称).
            Concat(音频编码器数据库_v6.全部编码器.
                Where(Function(item) String.Equals(item.命令行编码器名, key, StringComparison.OrdinalIgnoreCase) OrElse
                                     String.Equals(item.显示名称, key, StringComparison.OrdinalIgnoreCase)).
                Select(Function(item) item.私有ID)).ToList()
        If keys.Count = 1 Then Return 编码器详情(keys(0))
        If keys.Count > 1 Then Return "匹配多个内置选项，请按用途读取 " & String.Join("、", keys.Select(Function(name) "encoders/" & name))
        Return "未找到内置编码器。请读取 encoders，按视频/图片名称或音频私有 ID 查询。"
    End Function

    Private Shared Function 权限与联网() As String
        Return "# 权限与联网

权限逐级增加。以本轮提供的工具为准，权限不足时说明所需级别，不绕过限制。

- 安全区域可查内置资料（含起始页、编码器）、读取 `Agent/Skills` 用户技能，读写参数面板。读取技能不授予任意文件访问权。
- 环境访问增加队列和自恢复状态、页面、控件、准备文件、集成工具、硬件概况及预设操作。页面中的文件路径只用于对应功能。
- 系统访问增加本地文件、图片信息、PowerShell 和 Windows 程序。仅访问任务所需内容。删除、覆盖、批量修改、停止进程、安装或下载执行等高风险操作须用户明确确认。

## 联网模式

禁用联网时不发起网络请求。端点联网使用模型端点的原生搜索。本地联网由 3FUI 发起 HTTP 请求，`web_search` 必填 `engine_url`，传完整搜索 URL 或用 `{query}` 占位。`fetch_url` 读取内容，`http_request` 还返回状态码和响应头。默认使用系统代理，可用 `use_proxy=false` 直连。发送私密信息或有副作用的请求前先确认授权。时效性信息注明来源和不确定性。

## 命令执行

优先用 `run_windows_executable` 的 `arguments` 数组逐项传参。`run_powershell` 优先使用 pwsh，失败时回退 Windows PowerShell，变量与工作目录在本轮复用，结束、超时或终止时关闭。首次先检查 `$PSVersionTable.PSVersion.ToString()` 和 `$PSVersionTable.PSEdition`。脚本显式使用 UTF-8，包括控制台输入输出、`$OutputEncoding` 和文件 cmdlet 的 `-Encoding UTF8`。检查退出码、超时、输出和实际效果。"
    End Function

    Private Shared Function Agent工具说明() As String
        Return "# Agent 工具选择

参数、必填项及默认值见本轮工具定义，权限与联网方式见 `permissions-network`。以下短名用 `read_agent_skill_reference` 读取。

- 起始页原文分别见 `home-links`、`home-ecosystem`、`home-news`。`encoders` 列出内置库，`encoders/<键>` 返回单项 JSON，无需改动面板。
- 参数修改见 `parameter-panel`。用 `get_parameter_field_info` 查字段，用 `get_parameter_panel_controls` 定位界面文案。`get_system_hardware` 仅提供处理器、内存和显卡概况。
- 预设、准备文件与附件见 `presets-files`。队列和集成工具见 `queue-integrated-tools`，中断恢复见 `queue-recovery`，批量抽流见 `stream-extraction`。页面定位与切换见 `environment-workflow`。

## 询问用户

`ask_user` 适用于影响结果的选择。`options` 至少两项，`id` 和单行 `label` 各自唯一非空。建议最多 6 个按钮，每个 8 字内，`question` 600 字内，取舍放正文或 `description`。这些长度仅为建议。

询问会暂停本轮，跳过同批后续工具。问题随会话保存，无超时，稍后可重开。只有 `selected` 可采用 `option_id`。取消选择或 `unavailable` 不代表同意。用户补充文字或附件后按新信息判断，不重复弹窗。

## 系统文件工具

- `list_directory` 列目录，`search_local_files` 按通配符或相对路径 glob 找文件，`search_local_text` 支持正则、大小写和上下文。搜索不跟随链接，文本搜索跳过二进制、不可解码及大于 8 MiB 的文件。
- 列举和搜索均有返回大小限制。保持条件不变，用 `next_offset` 续查。搜索的 `stop_reason` 为 `page_limit` 时可翻页，超时或扫描达到上限时缩小范围。
- `read_local_text_file` 按行读取，`apply_local_text_patch` 精确替换并保留编码，默认要求唯一匹配。`write_local_text_file` 原子写入。`get_image_info` 仅返回元数据。
- `create_directory`、`copy_local_file`、`move_local_path` 分别创建目录、复制文件和移动路径。`delete_local_path` 需要 `confirm=true`，优先移入回收站。"
    End Function

    Private Shared Function 参数面板() As String
        Return "# 参数面板

## 查询和修改

1. `get_parameter_panel_state` 默认仅返回 `overview`。用 `include_command_preview=true` 查看命令，`include_preset_json=true` 查看完整 `预设数据_v6`。可关闭总览，至少保留一种视图。未返回的内容不能视为空配置。
2. `get_parameter_field_info` 按 `fields` 精查或 `query` 模糊查字段、枚举、单位和候选值，`include_current_values=true` 带当前值。跨分类查询内置编码器用 `encoders`。`音频参数_编码器_代号` 填私有 ID，同一命令行名可能对应多个选项。
3. `apply_parameter_panel_patch` 优先传 `changes`，键为预设顶层属性名。枚举可用名称或数值。整套应用才传 `preset_json`。核对 `requested_changes`、`effective_changed_fields` 和默认返回的 `command_preview`，必要时查规范化后的字段。不会修改已入队任务。

`get_parameter_panel_controls` 查询用户可见控件和说明，常见前缀有 `MCB_` 下拉框、`MCK_` 复选框、`MTB_` 文本框、`MB_` 按钮、`HCL_` 说明、`MDV_` Markdown。

## 输出与路径

输出容器后缀必须带点号，例如 `.mp4`。输出位置为空或无效表示默认输入文件原目录。`输出位置_保留子文件夹结构起始点` 只有在 `输出位置` 是已存在的自定义目录时生效；选择默认原目录或路径不存在时会被清空。保存预设时它属于额外保存输出位置，调用保存工具时需要 `save_output_location=true`。

`输出_自动命名选项` 中，默认 `附加_递增时间戳` 会替换文件名结尾已有的 `_yyyy.MM.dd-HH.mm.ss`。`附加_2位结尾序号` 和 `附加_3位结尾序号` 始终从 `01` 或 `001` 开始递增，判断已占用序号时只检查相同输出后缀，不自带空格或下划线；需要分隔符就写入 `输出命名_结尾文本`。

视频帧服务器脚本字段可保存绝对路径或相对路径。相对路径按 `Application.StartupPath` 解析；界面快捷列表来自程序目录下的 AviSynth 和 VapourSynth 目录，并优先保存为相对路径。

## 多轨任务决策

先区分 `一个文件内有多个流` 和 `多个文件要合成一个输出`：

| 用户目标 | 首选方式 | 判断依据 |
| --- | --- | --- |
| 同一个输入文件选择某个视频/音频/字幕流并重新编码，或保留同文件的其他流 | 参数面板的流控制 | 只有一个主输入，目标是选流、编码、滤镜、保留或排除其他流 |
| 多个输入文件的音视频/字幕流放进同一个容器，尽量不重新编码 | 集成工具的混流 `mux` | 每个文件分别选择要带入的视频、音频和字幕流，并可选择章节、元数据；输出通常使用 `-c copy` |
| 多个文件首尾连接成连续内容 | 集成工具的合并 `merge` | 目标是时间上的串接，不是把多条轨并存于同一容器 |
| 一个文件的多条流拆成多个独立文件 | 集成工具的抽流 `extract` | 目标是导出，不是编码到一个输出 |

### 流控制字段

流控制字段属于当前参数面板，不是混流配置：

- `流控制_将视频参数应用于指定流`、`流控制_将音频参数应用于指定流`、`流控制_将字幕参数应用于指定流`：多个值用英文逗号分隔；可写 `0:v:0`、`0:a:1`、`0:s:0`，省略完整前缀的数字会按对应类型补成第一个输入的流序号。
- `流控制_启用保留其他视频流`、`流控制_启用保留其他音频流`、`流控制_启用保留其他字幕流`：保留同一输入中未作为主处理流的其他流，生成显式 `-map`，通常配合复制流。
- 视频或音频没有指定流，但设置了对应编码器、滤镜或附加参数时，系统默认处理 `0:v:0` 或 `0:a:0`；不要为了默认主流重复写选择器。
- 字幕操作可选择复制、`mov_text`、`srt`、`ass` 或 `ssa`；容器不兼容时应以命令预览为准。自动混流 SRT/ASS/SSA 只适用于预设的字幕输入逻辑，不等同于多个媒体文件的 mux。

修改后核对命令预览中的 `-map`，尤其检查合并或混流所需的流和容器兼容性。目标不清时先询问。"
    End Function

    Private Shared Function 命令生成() As String
        Return "# 命令生成

## 生成链路

命令行统一由 `预设数据_v6` 生成。`生成命令行展示文本` 会调用 `生成阶段化命令行`。真正执行、队列任务、参数预览都走同一套 `预设管理_v6` 逻辑。不要把模型自己拼出的 ffmpeg 命令当作 3FUI 实际命令；需要真实命令时读参数面板预览或队列命令。

自定义参数_完全自己写 非空时，会跳过所有常规拼装，只替换通配符并规范换行。普通自定义参数按位置插入到命令各阶段，不会自动理解用户意图之外的复杂图结构。

## 阶段化命令

掐头去尾或剔除中间且没有媒体总时长时，先生成 ffprobe 获取时长阶段。质量控制方式为 TPE、基础比特率有效、视频不是图片、视频不是复制或禁用时，生成二次编码两阶段；否则生成普通单次。二次编码第一遍或声明丢弃输出时，输出目标为 `-f null NUL`。

命令拼装顺序为：自定义开头参数、`-hide_banner -y`、剪辑输入前参数、解码参数、主输入、帧服务器输入或 `-i` 输入文件、自定义之前参数、章节/附件/字幕等额外输入、剪辑输出前参数、滤镜图和映射、编码参数、元数据章节附件片段、自定义视频参数、自定义音频参数、自定义之后参数、输出目标或 `-f null NUL`、自定义最后参数。

## 剪辑

粗剪把 `-ss/-to` 放在输入前。精剪从头解码把定位参数放在输出前。精剪空降解码会先输入前粗定位，再输出前精定位。掐头去尾保留入点到出点的中间区间；剔除中间通过 `select/aselect` 保留两侧并重置时间戳；两者如果不知道媒体总时长，都会触发前置 ffprobe 阶段。

## 编码与附加片段

视频和音频编码器来自数据库。禁用会生成 `-vn` 或 `-an`。复制流遇到来自滤镜的输出时，不会再对滤镜输出写复制编码。视频附加参数按输出流选择器写入预设、profile、场景优化、图片质量、`-r`、`-pix_fmt`、色彩元数据、`-gpu`、`-threads` 和质量参数。音频附加参数会写入比特率、第一组质量参数、第二组质量参数、采样格式和采样率。

CRF、CQP、VBR、CBR、TPE 分支不同。NVENC 的 CQP/VBR/CBR 和 AMF 的 CQP 会按编码器自动补 `-rc`，除非进阶参数已显式写入 `-rc`。AMF CQP 的 `-qp_i/-qp_p` 属于进阶质量控制参数，不使用全局 `-qp`。

元数据、章节、自动混流字幕、附件会插入额外输入和输出前参数。常规附件只支持 MKV 系，封面图支持 MP4/MOV/MKV 系。字幕会按容器选择 copy、mov_text、webvtt 等兼容编码。

自定义参数通配符支持 `<InputFile>`、`<OutputFile>`、`<InputFileWithOutExtension>`、`<InputFilePath>`、`<InputFileName>`、`<InputFileNameWithOutExtension>`，以及滤镜路径转义用的 `<\InputFileWithOutExtension>`、`<\InputFilePath>`。转译模式会先转换真实路径，占位符本身不自动加引号。"
    End Function

    Private Shared Function 滤镜与流控制() As String
        Return "# 滤镜与流控制

## 滤镜排序系统

内置滤镜由对应 `预设数据_v6` 字段是否启用自动同步到 `滤镜排序系统`。排序系统按视频链和音频链分开生成，顺序决定滤镜链顺序。修改 `滤镜排序系统` 必须传完整排序列表，不是增量追加。删除内置滤镜会按用户在排序页删除一样，清空对应参数页字段。

旧的 `自定义参数_视频滤镜` 和 `自定义参数_音频滤镜` 会迁移为排序系统里的自定义视频/音频滤镜。Agent 修改滤镜时要优先用 `get_parameter_panel_state` 的 `include_preset_json=true` 读取当前完整预设，保留无关排序项，只调整用户要求的项目。

## filter 与 filter_complex

简单线性滤镜可生成 `-filter:v` 或 `-filter:a`。当滤镜片段包含标签、分号、完整图结构或需要跨流连接时，会生成 `-filter_complex`。不要仅凭用户说了某个滤镜名就假设命令形式；以预设生成的 command_preview 或队列命令为准。

内置视频滤镜通常围绕画面帧、分辨率、抽帧、简易插帧、NVIDIA Vulkan FRUC、动态模糊、超分、降噪、锐化、胶片颗粒、平滑断层、扫描方式、画面翻转、烧录字幕、像素格式预先转换、色彩转换、调色等字段同步。NV FRUC 使用 `视频参数_NV_FRUC_目标帧率`、`视频参数_NV_FRUC_质量和速度`、`视频参数_NV_FRUC_网格大小`，只同步一个 `NV_FRUC` 排序项并生成 `fruc_vulkan=fps=...:perf=...:grid=...`。所需的 `-init_hw_device vulkan`、`hwupload`、`hwdownload` 由用户在解码参数页和滤镜排序页自行设置；FRUC 页面不得自动添加、删除或覆盖这些设置，也不得自动添加 format 滤镜。

## 流控制

流控制为空但存在编码器、滤镜或附加参数时，默认映射 `0:v:0` 或 `0:a:0`。保留其他视频、音频、字幕流会额外生成 `-map 0:类型?` 并复制保留流。指定流列表可以写完整选择器如 `0:v:0`，也可以只写序号，内部会规范化。

复制编码与滤镜输出要特别注意：如果视频流来自滤镜图输出，不能再简单复制原流。保留流和主处理流是两套逻辑，修改映射前应读当前参数面板或队列命令确认。

烧录字幕需要可用字幕来源。若缺少必要来源设置，内置 subtitles/ass 滤镜不会写入命令。涉及字幕、章节、附件、元数据或封面图时，建议读命令预览验证输入序号和输出流序号。"
    End Function

    Private Shared Function 队列自恢复() As String
        Return "# 编码队列自恢复

设置 → 编码队列自恢复，默认启用，建议保持开启。环境访问下用 `get_queue_summary(target=recovery)` 单独查开关 `auto_recovery_enabled`，空队列也可查询。Agent 没有切换开关的专用工具。

- 启用时在程序目录维护 `QueueTasks.json` 和 `QueueTasks.json.bak`。v3 队列日志用检查点和压缩增量保存任务、顺序、预设、命令与步骤、状态和耗时等，相同预设去重。变动通常合并约 500 毫秒再写，突然断电或强杀可能丢失最近变动。任务日志可在本次运行的队列界面查看，Agent 无日志读取工具，日志不随队列保存。
- 启动时自动读取，忽略未提交的尾部增量，必要时比较备份并修复副本。请保证目录可写、磁盘稳定。出现读取错误先保留两份文件及 `.corrupt-*` 归档，不要当普通 JSON 编辑，也不要用关闭开关来排错。
- 禁用会停止保存并尝试删除主文件、备份和旧的 `QueuePendingTasks_v6.json`，内存中的队列保留。禁用状态下启动也会清理缓存，不恢复队列。重新启用从当时的队列重建副本。

## 重启后如何判断任务

恢复的是队列状态，不支持从中断帧续编码。先按任务 ID 查询 `get_queue_summary`。

- 原来正在处理或已暂停的任务按 PID 和进程启动时间核对身份。匹配且存活时 `recovered_process_running=true`，可按状态暂停、恢复或停止。无法重连标准输入输出，进度可能停留在上次保存值，避免重复启动。
- 进程不存在、身份不符或被监视的旧进程退出时，任务标为「已停止」。这不能证明输出成功或失败。旧进程退出后监视器会请求自动调度，符合条件的其他任务可能开始。恢复队列本身不会重跑中断任务。
- `resume` 仅适用于已暂停的进程。需要重跑时先核实输出文件和覆盖风险，经用户确认再对可重置任务 `reset`，复查状态后按需 `start`，从头执行。"
    End Function

    Private Shared Function 队列与集成工具() As String
        Return "# 队列与集成工具

## 编码队列

`get_queue_summary` 无参返回摘要数组。`target=recovery` 仅返回自恢复开关。用 `id/ids`、从 1 开始的 `index/indexes` 或 `target=all` 选任务，优先用稳定 ID。大队列用 `offset/limit` 分页。`detail=true` 查看步骤和可执行操作，`include_performance=false` 可省略性能。`missing_ids`、`missing_indexes`、`errors` 仅非空时返回。

`include_commands=true` 提供 `commands`、`command_preview_text` 和 `actual_command_text`。有实际执行记录时看步骤的 `actual_process`、`actual_arguments`，否则执行文本可能按当前版本分配和转译设置推算。重启不保留实际进程路径、转译后的参数或任务输出日志。断电、旧进程和开关见 `queue-recovery`。

`control_queue_tasks` 的 `start` 单次只启动一个指定任务，不立即补满并发。`pause/resume/stop/remove/reset` 可指定多个或全部，暂停或停止也会取消目标未处理任务的自动启动。停止或移除全部须用户明确要求。检查 `eligible_count`、`before` 和 `after`。

自动调度只启动允许自动开始的未处理任务。空闲时入队从新任务处扫描，参与调度的任务自然结束（含失败）从其位置扫描，监视到旧进程退出从队首扫描。有空位时回绕，停止清理占位时等清理完再继续。

## 修改队列预设

先用 `include_preset_json=true` 读目标快照。以下两种操作都必须指定 ID 或序号，不接受 `target=all`，目标缺失则整批不改。仅更新尚未开始的未处理预设任务。核实 `updated_count`、跳过数量和 `effective_changed_fields`。

- `patch_queue_task_presets` 传非空 `changes`，只改指定顶层字段，保留各任务其余设置，不改面板。数组和对象须传完整值，删除排序中的内置滤镜会清空对应参数。
- `sync_parameter_panel_to_queue` 用当前面板完整覆盖快照，仅在用户明确要求同步时使用。

## 集成工具

先 `get_integrated_tool_state`，再 `configure_integrated_tool` 和 `run_integrated_tool`。合并和混流入队，抽流直接执行。质量评测和字幕生成未开放操作工具。

- 合并 `merge` 用 `files` 路径数组按顺序拼接。合并和混流可传 `output` 及 `mode`（replace、append、clear）。
- 混流 `mux` 的 `files` 可传对象数组，每项含 `path`，可选 `video`、`audio`、`subtitle` 文本及 `chapters`、`metadata` 布尔值。`default_video`、`default_audio`、`default_subtitle` 使用状态中的 `文件索引:类型:流索引`，省略会保留原选择。
- 抽流 `extract` 一次运行提取所有勾选流，详见 `stream-extraction`。"
    End Function

    Private Shared Function 抽流工具() As String
        Return "# 抽流工具

## 页面能力

抽流页一次只处理一个输入媒体文件，但可在该文件中同时勾选多个视频、音频、字幕和附件流。一次 `run_integrated_tool(tool=extract)` 就会按当前勾选项批量提取全部流；页面会逐项完成提取并在成功结果的 `outputs` 中返回每个实际输出路径。不要为同一个文件的每条流分别调用运行工具，否则已保留的选择会再次被提取，造成重复输出。

## 标准流程

1. 调用 `get_integrated_tool_state(tool=extract)`，读取当前文件、输出位置、运行状态和可选流。每条流含全局索引、类型序号、编码、语言、标题、附件信息、推荐扩展名及完整 `ffprobe` 信息。
2. 调用一次 `configure_integrated_tool(tool=extract)`，在 payload 中传入目标 `file`、可选的 `output_location`，以及包含全部目标流的 `selected_streams`。
3. 必要时再次读取状态，确认当前文件和所有目标流的 `selected` 均为 true（表示复选框已勾选）。`page_status` 提供读取状态或错误信息。
4. 只调用一次 `run_integrated_tool(tool=extract)`，等待该次批量运行完成后再报告结果。

处理另一个输入文件时，才为该文件重复上述流程。运行中不要重新配置或再次运行；结果为失败、取消或 `success` 不为 true 时，不得宣称已完成。

## 选择与输出

`selected_streams` 的每项可用全局索引，或 `v/a/s/t:序号`（分别为视频、音频、字幕、附件）。索引来自状态中的实际媒体流，不包含说明行。传入该字段会以完整列表替换当前勾选；仅修改当前文件的勾选或输出位置时省略 `file`，省略 `selected_streams` 会保留已有勾选，显式空数组取消全部勾选。传入 `file` 会重新读取文件并重置勾选，需要同时传入全部目标流。

状态中流的 `selected` 字段和运行工具均使用复选框勾选状态，与列表行的高亮选中状态无关。

默认 `force_auto_name=true`，所有选中流均自动命名，适用于多流批量提取。只选一个流且需要手动指定文件名时，才将其设为 false。输出默认在源文件目录，也可通过 `output_location` 指定已有目录。成功后以返回的 `outputs` 作为实际写出的文件路径；不要根据推测的文件名报告结果。"
    End Function

    Private Shared Function 预设与文件上下文() As String
        Return "# 预设与文件上下文

## 参数预设

预设来源包括 `用户自定义`、`从社区下载`、`开发者内置`。用户自定义和社区下载是文件预设，目录分别为 `Preset_v6\User` 和 `Preset_v6\Community`。开发者内置数据写死在类中。

可用工具包括 `list_parameter_presets`、`read_parameter_preset`、`apply_parameter_preset`、`save_parameter_preset`。开发者内置只允许读取和应用，不能覆盖、保存或删除。保存只允许用户自定义和社区来源；当前没有删除预设工具。

读取预设会返回 JSON、备注、总览和命令行预览。应用预设只是加载到当前参数面板，应用后仍应读参数面板验证。保存预设可传 `preset_json`，也可不传而保存当前参数面板。`save_output_location=true` 会保存计算机名称、输出位置和保留子文件夹结构起始点；`false` 会清空这些输出位置字段；不传则沿用预设管理页额外保存输出位置勾选状态。

## 准备文件页

`get_prepare_files`、`set_prepare_files`、`submit_prepare_files_to_queue` 操作的是准备文件页，不是 Agent 对话框待提交文件列表。准备文件页的文件会按当前参数面板设置加入编码队列。`set_prepare_files` 支持 append、replace、clear；配置前要确认用户是想追加还是替换。

文件直接拖入编码队列和准备文件入队一样，都会用当前参数面板为每个文件生成任务。任务生成后持有独立预设副本，不会随面板后续修改自动改变。

## 对话附件与本地文件

Agent 对话框待提交文件会在用户下一条消息中只转为文件或文件夹路径，不内嵌文本和 base64。系统访问权限下的 `read_local_text_file`、`write_local_text_file`、`apply_local_text_patch`、`list_directory`、`get_image_info` 等工具是读取或修改这些路径的入口；不能默认读取用户没有明确要求的文件。

处理路径时区分三类：参数面板输出位置、准备文件页路径、系统访问文件路径。参数面板输出位置为空或无效代表默认原目录；准备文件页路径会影响入队；系统访问路径用于读取和诊断。不要混用这些概念。"
    End Function

    Private Shared Function 推荐策略() As String
        Return "# 推荐策略

以下是 3FUI 开发者的试编码起点。先核对 `encoders/<键>` 的像素格式、可用性和质量选项，再按片源、目标设备和体积要求调整。用代表性片段对比细节、噪点、体积和速度，不保证固定参数能达到视觉无损。

- 兼容时优先 10bit，NVENC 可考虑 `p010le`，CPU 编码可考虑 `yuv420p10le`。H.264、老设备及发布平台须先确认支持范围。
- NVENC 的 RTX 50 系标准和 UHQ 质量参考见 `encoders/av1_nvenc`、`encoders/hevc_nvenc` 的 `视觉体积均衡点`。AV1 高细节场景可试 CQ 32~34。请核对具体显卡的编码能力，不能由解码支持推断。
- `libx265` 常规 CRF 24、medium，重质量可试 CRF 18~20 和 slow。`libx264` 可从 CRF 23、slower 开始，复杂细节试 18~22。

复现其他 GUI 的效果时，先比较构建、编码器版本、滤镜和实际参数，信息不足时说明无法保证等价。"
    End Function

    Private Shared Function 杜比视界编码() As String
        Return "# 杜比视界编码

适用范围：用 FFmpeg 重编码已有逐帧 Dolby Vision RPU 的视频。以下示例使用 `libx265`、`libsvtav1`、`libaom-av1`。先用对应功能分配的 FFmpeg 运行 `-h encoder=编码器名` 确认本机构建有 `-dolbyvision` 选项。只设置 HDR 色彩标签不会生成 RPU；普通 HDR10 输入没有 DV 动态元数据时，不能靠 `-dolbyvision 1` 创造正确的场景元数据。

## 先读取输入 Profile 和信号

```text
ffprobe -v error -select_streams V -show_streams -of json INPUT.mkv
ffprobe -v error -show_stream_groups -of json INPUT.mkv
ffprobe -v error -select_streams v:0 -read_intervals ""%+#1"" -show_frames -show_entries frame=side_data_list -of json INPUT.mkv
```

读取 `dv_profile`、`dv_bl_signal_compatibility_id`、`rpu_present_flag`、`el_present_flag`、分辨率、像素格式、帧率、时长和 `color_primaries/color_transfer/color_space/color_range`。stream group 和视频流数用来判断 BL/EL 是分离流还是同一 HEVC 多层流；stream group 为空不等于无 DV。

从 stream/frame 的 `Mastering display metadata` 读取色域坐标和最大/最小亮度，从 `Content light level metadata` 读取 MaxCLL/MaxFALL。它们是 HDR10 静态元数据，不是 RPU。若目标为 P8.1/x265 而 mastering display 缺失，不能满足 x265 要求；先取得可信的母版数据，不能用通用值冒填。x265 `master-display` 的 x/y 单位为 1/50000，亮度单位为 0.0001 cd/m²；将 ffprobe 有理数转为小数后，x/y 乘 50000、亮度乘 10000。`max-cll=MaxCLL,MaxFALL` 的单位是 cd/m²。若源文件没有有效数据，不从片名、网站或另一部片猜值；Profile 8.1 下 x265 会自动发射 CLL SEI，缺失时值可能为 0/0，不能把它解释成实测峰值。

## 按 Profile 选择路径

| 输入 Profile | 基础层兼容类型 | 编码/转换路径与边界 |
| --- | --- | --- |
| 5 | 非 HDR10 兼容 | x265 文档列出 Profile 5 输出支持；保留同一 RPU/profile 与基础画面信号时可尝试同 Profile 重编码。要转 8.1，`dovi_tool -m 3` 转的是 RPU；它不转换像素，只有基础视频本身符合目标 HDR10 信号时才可注入为 P8.1。 |
| 7（MEL/FEL） | HDR10 BL + EL/RPU | 不能由 x265 输出双层 P7。提取 BL 与 EL/RPU，把 RPU 转为 P8.1 后注入 BL；FEL 的增强残差不进入单层 P8.1，画面会有相应信息损失。步骤见下节。 |
| 8.1 | HDR10 兼容，常见兼容 ID 1 | 可用 x265 同 Profile 重编码。必须给 VBV 和源片 `master-display`；RPU 与源帧一一对应。 |
| 8.2 | SDR 兼容，常见兼容 ID 2 | x265 文档列出支持。保持 SDR 基础层与 SDR 色彩标记；不要套用 P8.1 的 PQ、HDR10 mastering display 或 MaxCLL。 |
| 8.4 | HLG 兼容，常见兼容 ID 4 | x265 文档列出支持。保持 HLG 基础层及 HLG 色彩标记；不要把 HLG 标成 PQ/HDR10。 |
| 10（AV1） | 由兼容 ID 指示基础层类型 | 用 `libsvtav1` 或 `libaom-av1` 输出 AV1 DV 元数据；不适用 x265。输入 RPU 必须和目标 AV1 基础层兼容，不能只把 HEVC 的 Profile 数字改成 10。 |
| P8.0、P4/P6/P9 或未知 Profile | 不推断 | P8.0 不在 x265 文档列出的 5/8.1/8.2/8.4 输出列表内；其他 Profile 也不套用下方模板或只改 Profile 字段，先依据对应格式文档确认 RPU 与基础层的适配方式。 |

判断 8.1/8.2/8.4 时同时看 `dv_profile=8` 和兼容 ID。

`dovi_tool` 当前公开文档列出的 RPU 转换模式：`-m 1` 转 MEL 兼容，`-m 2` 转 P8.1 并移除 P7 FEL 的 luma/chroma mapping，`-m 3` 将 P5 RPU 转 P8.1，`-m 4` 转 P8.4，`-m 5` 转 P8.1 并保留 mapping。它们只处理 RPU，不会把 SDR 变 HDR、把 HLG 变 PQ 或修复不兼容的基础视频。版本间选项可能变化；按已安装版本的 `dovi_tool --help` 与对应 README 确认模式，不能盲目照抄另一版工具参数。

## 编码参数及含义

下列示例以 P8.1 为输入，分别输出 HEVC P8.1 或 AV1 P10。P5、P8.2、P8.4 应沿用各自基础层色彩与相应 RPU；不要把 P8.1 的 HDR10 静态参数强加给它们。滤镜/剪辑若改变帧数、顺序、画面区域或色彩变换，原 RPU 可能不再适配；除非同步编辑/重建 RPU，否则保持逐帧与画面对应。`-map 0:v:0 -an` 仅映射视频，音频/字幕按目标另行映射。

```text
# P8.1 HEVC；占位符从本片静态 HDR 元数据及目标码率约束填写
ffmpeg -i INPUT_P8_1.mkv -map 0:v:0 -an -c:v libx265 -preset slow -crf 18 -pix_fmt yuv420p10le -dolbyvision 1 -x265-params ""vbv-maxrate=MAXRATE_KBPS:vbv-bufsize=BUFSIZE_KBITS:master-display=G(GX,GY)B(BX,BY)R(RX,RY)WP(WPX,WPY)L(MAX_LUMA,MIN_LUMA)"" OUTPUT.mkv

# AV1 Profile 10
ffmpeg -i INPUT_P8_1.mkv -map 0:v:0 -an -c:v libsvtav1 -preset 6 -crf 34 -pix_fmt yuv420p10le -dolbyvision 1 OUTPUT.mkv
ffmpeg -i INPUT_P8_1.mkv -map 0:v:0 -an -c:v libaom-av1 -cpu-used 5 -crf 30 -b:v 0 -pix_fmt yuv420p10le -dolbyvision 1 OUTPUT.mkv
```

逐项规则：

- `-x265-params`：冒号分隔的 x265 原生参数。不要把 CLI 专用 `dolby-vision-rpu` 当作 FFmpeg libx265 参数；不能用 `dolby-vision-profile` 单独将错误 RPU 变成正确 Profile。输出 Profile 由受支持的 x265 Profile、输入 RPU 和基础层信号共同决定。
- `-dolbyvision 1`：FFmpeg 编码器的 RPU 编码开关，显式设置为 1（或者 true），不依赖默认 `auto`。它编码输入帧已有的 DV 元数据，不从 HDR10 画面创作新的逐场景 RPU。
- `vbv-maxrate` / `vbv-bufsize`：x265 VBV 峰值码率（kbit/s）和缓冲区大小（kbit）。启用 x265 DV/HRD 时两者必须同时给出。maxrate 来自目标分发峰值码率；bufsize 通常按 maxrate × 缓冲秒数换算。不能使用固定样片值作为所有输出的通用限制。
- `master-display`：写入 SMPTE ST 2086 mastering-display 元数据。x265 P8.1 要求该参数；G/B/R、白点和最大/最小亮度必须来自当前片源。坐标按 1/50000、亮度按 0.0001 cd/m² 表示，模板内占位符需先换算为整数。
- `max-cll`：有可靠的 `Content light level metadata` 时，在 `-x265-params` 的值末尾追加 `:max-cll=MaxCLL,MaxFALL`，缺失时省略。P8.1 x265 仍会发射 CLL SEI，未指定时的 0/0 表示未提供有效测量。

Profile 8.1 x265 输出应探测为 `dv_profile=8`、兼容 ID 1；Profile 8.2/8.4 分别预期兼容 ID 2/4。AV1 应探测为 Profile 10。所有情形都应有 `rpu_present_flag=1`、`el_present_flag=0`。兼容 ID 必须按目标播放器和实际码流再核对；设备需要支持对应 codec/Profile 才能播放 DV。

## Profile 7 分层转单轨 8.1

P7 的 BL 是可独立解码的 HDR10 基础画面，EL 携带 RPU 和可能存在的 FEL 残差。先判断文件结构：同一条 HEVC 多层流先用 `ffmpeg -h bsf=dovi_split` 确认支持拆分。BL/EL 分属独立流时按 ffprobe 的绝对 stream index 分别提取。`mode=bl` 仅保留 BL，`mode=el_rpu` 输出 EL 与 RPU。`-c:v copy -f hevc` 是无损拆成裸 HEVC，不做编码。

```text
# 同一条 HEVC 多层流
ffmpeg -i INPUT.mkv -map 0:VIDEO_STREAM_INDEX -c:v copy -bsf:v dovi_split=mode=bl -f hevc bl.hevc
ffmpeg -i INPUT.mkv -map 0:VIDEO_STREAM_INDEX -c:v copy -bsf:v dovi_split=mode=el_rpu -f hevc el.hevc
# BL/EL 分属独立流时改成各自绝对 stream index
ffmpeg -i INPUT.mkv -map 0:BL_STREAM_INDEX -c:v copy -f hevc bl.hevc
ffmpeg -i INPUT.mkv -map 0:EL_STREAM_INDEX -c:v copy -f hevc el.hevc

dovi_tool -m 2 extract-rpu -i el.hevc -o rpu_p81.bin
dovi_tool info -s -i rpu_p81.bin
dovi_tool inject-rpu -i bl.hevc --rpu-in rpu_p81.bin -o bl_rpu.hevc
mkvmerge -o INPUT_P8_1.mkv --default-duration 0:SOURCE_FRAME_RATEfps bl_rpu.hevc
```

`-m 2` 将 P7 RPU 转成 P8.1 兼容形式并移除 FEL mapping；FEL 还原所需的信息不再完整。`inject-rpu` 只接受裸 HEVC，且 RPU 帧数/顺序必须与 BL 一致。裸 HEVC 没有容器时间戳，所以 `mkvmerge --default-duration` 中 `0` 是视频轨编号，帧率用 ffprobe 读到的精确恒定帧率（含分数）。VFR、BL/EL 帧数不等或时间线不一致时，不可直接套用此重建方式；不要用 `setts` 伪造时间戳绕过。使用前检查本机 `dovi_tool` 和 `mkvmerge` 是否可用。

## 输出核验

对输出运行 `ffprobe -v error -select_streams v:0 -show_streams -of json OUTPUT.mkv`，核对 `dv_profile`、兼容 ID、RPU/EL flags、色彩标记与预期基础层类型。HEVC 可用 `dovi_tool extract-rpu` 抽查 Profile/帧数；AV1 可运行 `ffmpeg -loglevel verbose -i OUTPUT.mkv -map 0:v:0 -c copy -bsf:v trace_headers -f null NUL`，检查 ITU-T T.35 元数据。仅凭类型和国家码无法确认 DV。容器配置记录只证明码流声明了 DV，不能单独证明每帧 RPU 正常；还要核对帧数、帧率、时长、RPU 顺序和 BL 兼容类型。

## 公开依据

- [x265 CLI documentation](https://x265.readthedocs.io/en/master/cli.html)：x265 支持的 Dolby Vision 输出 Profile，以及 `master-display`、`max-cll`、VBV 和 CLI-only RPU 参数说明。
- [FFmpeg libx265](https://github.com/FFmpeg/FFmpeg/blob/master/libavcodec/libx265.c)、[libsvtav1](https://github.com/FFmpeg/FFmpeg/blob/master/libavcodec/libsvtav1.c)、[libaom-av1](https://github.com/FFmpeg/FFmpeg/blob/master/libavcodec/libaomenc.c)：三个 FFmpeg 编码器的 `-dolbyvision` 选项定义；本机仍应以 `ffmpeg -h encoder=...` 为准。
- [FFmpeg dovi_split](https://ffmpeg.org/ffmpeg-bitstream-filters.html#dovi_005fsplit) 说明 P7 多层 HEVC 拆分模式。
- [dovi_tool README](https://github.com/quietvoid/dovi_tool/blob/main/README.md)：RPU 分析与 Profile 转换模式。工具版本可能改变命令选项，使用时按安装版本文档核对。
"
    End Function
End Class
