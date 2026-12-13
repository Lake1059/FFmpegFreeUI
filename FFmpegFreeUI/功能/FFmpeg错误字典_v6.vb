' 来源：FFmpeg master e31778ac9ca14d76061f2bc23517a3e0824094e3（2026-12-13 核对），兼容 n8.1.4，另含旧版 CLI、系统及常见外部编码库的变体。
' | 分隔同义句，* 跨过文件名、流编号、数值等动态部分。每条建议应能单独显示在队列底部。
' 优先级：6 明确的硬件故障，5 明确原因，4 具体配置，3 组件故障，2 通用报错，1 退出摘要。
Friend Module FFmpeg错误字典_v6
    Friend Const NVENC接口过旧 As String = "NVIDIA 驱动版本过低。请更新显卡驱动，重启后再试。若显卡已停止更新，可换用兼容旧驱动的 FFmpeg 或软件编码。"
    Friend Const NVENC驱动要求 As String = "请核对 NVIDIA 驱动版本，安装满足当前 FFmpeg 要求的完整显卡驱动，或改用软件编码。"
    Friend Const NVENC库缺失 As String = "无法加载 NVIDIA 编码驱动库。请从 NVIDIA 官网安装或修复完整显卡驱动，重启后重试。"
    Friend Const NVENC设备不可用 As String = "没有可用的 NVENC 编码设备。请检查所选显卡是否支持该编码格式，用默认参数试转，或改用软件编码。"

    Friend ReadOnly 条目 As (优先级 As Integer, 句式 As String, 建议 As String)() = {
        (5, ' 系统、文件与资源（libavutil/error.c、fftools/ffmpeg_opt.c）
            "No space left on device|disk is full|Disk quota exceeded",
            "磁盘空间不足。请清理输出盘和临时目录所在盘，或改用空间更充足的输出位置。"),
        (5, "Permission denied|Access is denied|Read-only file system|Operation not permitted",
            "文件访问被拒绝。请关闭占用文件的程序，检查源文件是否可读，再试着输出到自己的视频文件夹。"),
        (5, "File name too long|Filename too long|path too long",
            "路径过长。请缩短文件名，并把素材和输出目录放到层级较浅的文件夹。"),
        (5, "File too large|File size limit exceeded",
            "文件超过写入上限。请检查输出大小限制和磁盘格式，超过 4 GB 的文件可改存到 NTFS 或 exFAT 盘。"),
        (5, "Is a directory|Not a directory",
            "文件和目录路径混用。请重新选择文件夹，并为输出填写文件名和扩展名。"),
        (5, "Error opening output*No such file or directory|Could not open*for writing*No such file",
            "找不到输出目录。请先创建目标文件夹，检查盘符，或重新选择已有的输出位置。"),
        (5, "same as Input #|cannot edit existing files in-place",
            "输出路径和源文件相同。请换一个文件名或目录，保留原文件。"),
        (5, "already exists. Exiting|Not overwriting - exiting|: File exists",
            "输出文件已存在。请换一个输出名称，确认旧文件不再需要后再考虑覆盖。"),
        (4, "No such file or directory|The system cannot find the file|The system cannot find the path",
            "找不到文件或目录。请按日志核对源文件、字幕和脚本的路径，检查移动盘或网络盘是否已连接。"),
        (5, "Too many open files|cannot open any more files",
            "打开的文件过多。请减少并行任务和同时输入的文件数量，再分批处理。"),
        (5, "Input/output error|I/O error|Data error (cyclic redundancy check)",
            "读写中断。请先把素材复制到本地磁盘，并改到本地目录输出，检查磁盘或网络连接是否稳定。"),
        (4, "Broken pipe|Pipe has been ended|Bad file descriptor",
            "数据管道已关闭。请查看接收数据的程序是否提前退出，若在推流请检查服务器端日志和连接。"),
        (4, "Cannot allocate memory|Out of memory|not enough memory|Failed to allocate memory|Could not (re)allocate memory|" &
            "Failed to allocate*buffer|Could not allocate*memory|Failed to allocate*packet",
            "内存或显存分配失败。请先降低并发数和编码线程数，关闭占用内存的程序，再降低分辨率试转。"),
        (4, "pthread_create() failed|Error initializing threading|Could not create thread|Failed to create thread",
            "无法创建处理线程。请减少并发任务数，降低编码器和滤镜的线程数后重试。"),
        (4, "Device or resource busy|device already in use|sharing violation",
            "设备或文件正在被占用。请关闭其他录制、播放或编码程序，再单独运行此任务。"),
        (5, "Argument list too long",
            "命令行过长。请缩短路径、减少一次输入的文件数量，或把复杂滤镜改用脚本文件。"),
        (5, ' 输入、网络和采集（libavformat、libavdevice）
            "moov atom not found|error reading header*moov",
            "MP4 或 MOV 缺少关键索引。请等待录制或下载完成，再换用完整原件。未正常结束的录制需要先修复。"),
        (4, "EBML header parsing failed|Invalid EBML number|invalid as first byte of an EBML number|File ended prematurely|" &
            "partial file|Truncating packet of size|Packet too small for header|Header missing|" &
            "Invalid data found when processing input header",
            "素材文件头损坏或内容不完整。请重新复制或下载原件，确认文件传输已完成并能播放到结尾。"),
        (3, "Invalid data found when processing input|Invalid file format|Error reading header|Could not find codec parameters|" &
            "Cannot determine format of input|could not find stream information|Could not find stream info|" &
            "could not find any stream",
            "无法识别素材。请用媒体信息查看实际格式和轨道，确认文件完整。裸流需指定正确的输入格式、尺寸或采样参数。"),
        (4, "Unknown input format|Demuxer not found|Requested input format*not known",
            "输入格式不可用。请清除强制输入格式以便自动识别，或改用包含对应解封装器的 FFmpeg。"),
        (4, "Could find no file with path|Could not find codec parameters for stream*unspecified size*image2|" &
            "Could not find file with path",
            "找不到图片序列。请核对文件名中的编号位数、扩展名和起始序号，例如 0001.png 对应 %04d.png。"),
        (4, "No files to concat|Filename * is unsafe|Unsafe file name|unknown keyword*ffconcat|Line *unknown keyword|" &
            "Impossible to open|Invalid data found when processing concat",
            "拼接清单无法读取。请核对清单格式和相对路径，使用 file 行列出可读的本地文件，并检查引号。"),
        (4, "not on whitelist|not on the whitelist|Protocol not found|Unsupported protocol|No URL Protocols are registered",
            "输入协议不可用。请核对网址前缀、路径中的冒号及 FFmpeg 的协议支持，先尝试使用可信的本地文件。"),
        (5, "HTTP error 401|HTTP error 403|Server returned 401|Server returned 403|401 Unauthorized|403 Forbidden",
            "服务器拒绝访问。请确认账号有权限，重新获取有效的媒体地址或登录凭据。"),
        (5, "HTTP error 404|Server returned 404|404 Not Found|HTTP error 410",
            "服务器找不到媒体。请更新已失效的网址，并检查播放列表引用的分片是否仍然存在。"),
        (5, "HTTP error 429|Server returned 429|429 Too Many Requests",
            "服务器限制了请求频率。请暂停一段时间，减少同时下载或推流的任务数。"),
        (4, "HTTP error 4|Server returned 4|400 Bad Request|RTSP*method*failed",
            "服务器无法接受请求。请重新核对媒体直链、协议、端口和登录信息。"),
        (4, "HTTP error 5|Server returned 5|Internal Server Error|Service Unavailable|Bad Gateway",
            "媒体服务器暂时不可用。请稍后重试，或换用可用的源站地址。"),
        (4, "Failed to resolve hostname|Name or service not known|No such host is known|Temporary failure in name resolution|" &
            "getaddrinfo failed",
            "无法解析主机名。请检查网址拼写、网络连接和 DNS 设置。"),
        (4, "Connection refused|Connection to*failed|Network is unreachable|No route to host|Connection timed out|" &
            "Operation timed out|Connection reset|Connection was closed|Software caused connection abort|" &
            "End of file while reading data",
            "网络连接失败或中断。请检查服务器、端口和网络，确认地址在播放器中可用后重试。"),
        (5, "Certificate verification failed|certificate verify failed|TLS handshake failed|Unable to negotiate TLS|" &
            "Error in the pull function|SSL handshake failed",
            "安全连接失败。请检查系统时间、服务器证书和域名，并更新 FFmpeg 或系统证书。"),
        (4, "Address already in use|Cannot assign requested address|bind failed",
            "监听地址或端口不可用。请检查本机地址，关闭占用该端口的程序或更换端口。"),
        (4, "Failed to open segment|Error when loading first segment|Failed to reload playlist|Unable to open key file|" &
            "Error opening key file",
            "播放列表分片或密钥读取失败。请检查播放列表内的相对地址、访问权限和链接有效期。"),
        (4, "Could not find*device with name|Could not enumerate*devices|Malformed dshow input string|Could not run graph|" &
            "Could not find output pin|Could not create capture graph",
            "采集设备不可用。请重新选择摄像头或麦克风，检查系统隐私权限并关闭其他采集程序。"),
        (4, "real-time buffer*too full|Circular buffer overrun",
            "实时输入缓冲区溢出。请降低采集帧率或分辨率，减少同时运行的任务，再适当增加输入缓冲区。"),
        (4, ' 命令行、时序与轨道映射（fftools/cmdutils.c、ffmpeg_opt.c、ffmpeg_mux_init.c）
            "-isync for input|Use of -isync requires|frame duplication too large",
            "多路输入的时间没有对齐。请检查同步参考文件编号和起始时间，先关闭手动同步与时间戳复制测试。"),
        (4, "Option -readrate is|Option -readrate_initial_burst is|Option -readrate_catchup is|stats_period *must be positive",
            "读取速度或进度间隔设置无效。请恢复默认值，进度间隔要大于零，追赶速度不能低于读取速度。"),
        (4, "drop_changed and reinit_filters both enabled|Directly using swscale dimensions/format options",
            "画面处理选项冲突。请取消重复的滤镜重置选项，在缩放和像素格式设置中指定输出规格。"),
        (4, "Could not determine norm|Unknown target:|Please prefix target with",
            "目标制式无效。请检查目标类型和 PAL、NTSC 等制式，普通视频转码可移除 -target 并直接选择编码和封装。"),
        (4, "Invalid format directive|Empty formatting directive|Missing closing brace in|Format directive*may only be used|" &
            "Syntax error in matrix|Parse error, at least 3 arguments",
            "自定义参数格式错误。请按原文检查花括号、分隔符和数值个数，或移除自定义格式后重试。"),
        (4, "Unknown group type|Invalid group type|Invalid stream group index|Invalid input stream group index|" &
            "Error parsing group specification|Error parsing program specification|Error parsing mapped group|Unknown group key|" &
            "Unknown program key|Failed to serialize group|Unsupported mapped group|Unexpected extra parameters when mapping",
            "节目或流组配置不完整。请先取消自定义分组，核对输入节目、轨道编号和目标容器的支持情况。"),
        (4, "Error setting up multiview decoding|Multiview decoding requested|Invalid view ID|Invalid view index|" &
            "Invalid view position|No views were selected|Too many view specifiers|View specifier given|Manually selecting views|" &
            "Too many views in video",
            "多视角选择无效。请先改用默认视角，核对解码器是否支持多视角，并避免同时使用两种视角选择方式。"),
        (4, "Error writing the SDP|Failed to open sdp file",
            "无法保存推流会话描述。请检查 SDP 文件目录是否可写，核对推流地址和输出轨道。"),
        (4, "Dolby Vision enabled, but received frame|Failed to parse mastering display|Failed to parse content light|" &
            "Invalid mastering display|Invalid content light|Invalid value *master-display|Dolby Vision metadata not found",
            "HDR 元数据缺失或格式错误。请确认源片包含所需的杜比视界或 HDR 信息，取消不匹配的强制元数据设置后重试。"),
        (5, "Unrecognized option '|Unknown option '|Option * not found.|Could not set non-existent option|Option '*not found",
            "当前 FFmpeg 不认识该选项。请检查原文中的参数拼写，先移除该自定义选项，确认所用版本支持它再添加。"),
        (4, "Missing argument for option|does not take an argument|Invalid option or argument|Missing argument for",
            "命令行参数缺值或多填了值。请检查原文中选项后的内容，带空格的路径需用英文双引号括起来。"),
        (5, "cannot be applied to*file|trying to apply an input option|is not a*option.",
            "参数位置不对。请把输入选项放在对应的 -i 之前，输出选项放在素材之后、输出文件名之前。"),
        (4, "Invalid duration|Invalid time duration|Invalid time specification|Invalid date specification|" &
            "Invalid chapter time offset|Invalid time base|Invalid timebase|Invalid time stamp",
            "时间参数无效。请检查剪辑时间，使用秒数或 时:分:秒.毫秒 格式，时间基可先恢复自动。"),
        (5, "-to value smaller than -ss|-t value must be non-negative|-sseof value must be negative",
            "剪辑区间不正确。请让出点晚于入点，时长填正数。相对文件末尾定位的 -sseof 要填负数。"),
        (4, "Value *out of range|is out of range|not within *range|Numerical result out of range|out of the allowed range|" &
            "must be within the range|Expected number for|Expected int64 for",
            "选项超出范围。请按原文给出的上下限填写数值，检查单位和小数点，或先恢复默认值。"),
        (4, "Unable to parse option value|Error setting option |Error setting options|Error parsing option '|" &
            "Invalid value*for option|Failed to set value|Invalid value*for param|bad value for '|bad option '|" &
            "Error parsing option *with value|Error applying encoder options|Error applying decoder options|" &
            "Error setting up codec context options",
            "参数值没有被接受。请在自定义参数中找到原文提到的选项，恢复默认值，检查允许的取值和单位后再填。"),
        (4, "Error reading the value for option|Error loading value for option|Invalid line found in the preset file|" &
            "Preset *could not be opened|File for preset*not found",
            "参数文件无法读取。请核对预设或脚本路径，检查编码和每行的选项格式。"),
        (4, "Invalid force_key_frames expression|Invalid keyframe time|Error processing forced keyframes",
            "强制关键帧设置无效。请先取消自定义关键帧表达式，改用按时间间隔设置关键帧。"),
        (4, "Invalid metadata type|Invalid metadata specifier|in metadata specifier|in metadata string|" &
            "while processing metadata maps|in chapter mapping|Invalid disposition specifier|" &
            "Error setting output stream dispositions|Multiple disposition specifiers",
            "章节、元数据或轨道标记设置有误。请恢复自动复制，核对映射的文件编号、轨道序号和键值对。"),
        (4, "Expected stream ID, got|Expected program ID, got|Expected stream group idx|Cannot combine multiple program|" &
            "Error parsing discard|Invalid stream specifier|Invalid stream index|Invalid file index|Invalid input file index|" &
            "Invalid output file index|Invalid output stream index|Invalid stream id|Trailing garbage after stream specifier|" &
            "Trailing garbage at the end of a stream specifier|Stream type specified multiple times|Invalid decoder index",
            "流选择器或编号无效。请在媒体信息中核对轨道，文件和轨道编号都从 0 开始，例如 0:a:0 是首个文件的首条音轨。"),
        (5, "matches no streams.|a disabled input stream|does not match any streams|does not match  any streams|" &
            "matches disabled streams|is disabled and cannot be mapped|Stream not found|Cannot map stream #",
            "没有匹配的轨道。请查看媒体信息，移除不存在的映射或启用被禁用的轨道。音轨可选时可用 -map 0:a?。"),
        (4, "Output file does not contain any stream|No streams to mux|does not contain any stream|" &
            "At least one output file must be specified|No output streams in the SDP",
            "没有可输出的内容。请确认填写了输出文件名，至少启用一条音频或视频轨，并检查流映射。"),
        (5, ' 滤镜、字幕和帧服务器（fftools/ffmpeg_filter.c、libavfilter、libavformat）
            "Filtering and streamcopy cannot be used together|Filtergraph*codec copy was selected|" &
            "Streamcopy requested for output stream fed from",
            "直接复制的轨道不能使用滤镜。要保留滤镜，请把对应轨道的编码方式从复制改为实际编码器，否则移除该滤镜。"),
        (5, "Simple and complex filtering cannot be used together|Both -filter and -filter_script set|" &
            "Simple filtergraph*exactly 1 input|A filtergraph has zero outputs|Transcoding graph has a cycle",
            "滤镜链结构冲突。请避免对同一轨道同时使用简单和复杂滤镜，多输入或多输出请合并到一个复杂滤镜图。"),
        (5, "No such filter:|Filter not found|filter not present, cannot",
            "找不到指定滤镜。请检查名称和分隔符，确认当前 FFmpeg 的 -filters 列表包含它，或先关闭该滤镜。"),
        (5, "No option name near|Error applying option*to filter|No option name found near|Unable to parse graph description|" &
            "Error parsing a filter description|Error parsing filterchain|Unable to parse filter description|" &
            "No filters specified in the graph|Error applying filter options|No such option:",
            "滤镜参数无法解析。请检查原文附近的选项名、等号、冒号和引号。引用 Windows 文件时尤其要检查盘符冒号的转义。"),
        (4, "Undefined constant or missing|Missing ')'|Missing '('|Too many args or invalid chars|Invalid chars|" &
            "Unknown function in|Failed to parse expression|Cannot parse expression|Error when evaluating|" &
            "Error evaluating expression|expression cannot be self-referencing|Invalid expression|Invalid syntax:",
            "表达式无法计算。请核对函数名、括号和变量，确认逗号已按滤镜语法转义，先用固定数值验证。"),
        (4, "Filter *has output*unconnected|not connected to a sink|Filtergraph has a*cannot connect it|" &
            "Only video and audio filters supported|Output with label|Invalid output link label|unconnected output|" &
            "not connected to any|not connected to a source|unlabelled output pad|Cannot find an unused|Error binding|" &
            "Mismatched '['|Bad (empty?) label|More input link labels|More output link labels|Not enough inputs specified|" &
            "Tried to connect|Error linking filters|Error connecting filters|Cannot find a matching stream|" &
            "Media type mismatch between",
            "滤镜输入输出没有正确连接。请核对方括号标签、轨道类型和输入数量，确保每个输出只使用一次，复用时先用 split 或 asplit。"),
        (6, "Impossible to convert between the formats*scale_cuda|scale_cuda*The input must have a hardware frame reference",
            "scale_cuda 与相邻滤镜的帧格式不兼容。请把缩放滤镜改为「默认 CPU scale」，可以保留 NVENC 硬件编码。若要用 GPU 缩放，请确保输入为 CUDA 帧，后续软件滤镜前需用 hwdownload 转回内存。"),
        (5, "Impossible to convert between the formats|A hardware device reference is required|" &
            "The input must have a hardware frame reference|Invalid output format*hwframe|hardware frames context is required|" &
            "hw_frames_ctx must|Mismatching AVCodecContext|Failed to transfer data to output frame|Failed to upload frame|" &
            "Failed to download frame|Invalid output format for hwframe download",
            "滤镜之间的帧格式不兼容。请先关闭硬件解码并使用软件滤镜。混用显卡和 CPU 滤镜时，需要在交界处下载或上传帧并指定兼容格式。"),
        (5, "Invalid too big or non positive size|Padded dimensions cannot be smaller|not within the padded area|Crop area|" &
            "Invalid apply_cropping value|Invalid crop|Error applying decoder cropping",
            "裁剪或填充尺寸无效。请检查裁剪区域没有超出画面，宽高大于零，填充后的画布不小于原图。"),
        (5, "Input link*parameters*do not match|Input link*do not match|Input frame sizes do not match|" &
            "First input link*do not match|inputs must have the same|Input video width*does not match",
            "多路输入规格不一致。请先统一各段的分辨率、像素宽高比和帧率，音频也要统一采样率和声道布局。"),
        (5, "Invalid color space|Unsupported input color|Unsupported output color|Unsupported input primaries|" &
            "Unsupported output primaries|Unsupported input transfer|Unsupported output transfer|Cannot select color|" &
            "no path between colorspaces|Invalid color range|Unable to parse option value*as color|Cannot find color",
            "色彩参数不兼容。请先恢复色彩管理的自动设置，核对素材色域、传递函数、矩阵和范围，再配置色彩转换。"),
        (4, "Cannot select channel layout|Cannot select sample rate|Cannot select alpha mode|could not choose their formats|" &
            "Failed to configure output pad|Failed to configure input pad|Query format failed|" &
            "The following filters could not choose",
            "滤镜无法确定输入输出格式。请先单独启用报错的滤镜，检查它要求的画面尺寸、像素格式或音频规格。"),
        (3, "Error configuring filter graph|Error configuring the *filter|Error initializing filter|Error creating filters|" &
            "Error reinitializing filters|Error while filtering|Error requesting a frame from the filtergraph|" &
            "Failed to inject frame into filter network|Failed to inject frame into filter graph|Error processing filtergraph|" &
            "Cannot create the buffer source|Error initializing complex filters",
            "滤镜处理失败。请从报错的滤镜开始逐个停用测试，检查输入规格是否在中途变化，以及硬件解码与滤镜是否兼容。"),
        (5, "Subtitle encoding currently only possible|Only text based subtitles are currently supported|" &
            "Only text-based subtitles are currently supported",
            "图片字幕不能直接转成文本字幕。请保留原字幕并选兼容容器，或先用 OCR 转为文本，也可将字幕烧录到画面。"),
        (4, "Could not create a libass track|Could not initialize libass|Failed to find subtitle codec|" &
            "Unable to locate subtitle stream|subtitles @*Unable to open|ass @*Unable to open|Parsed_subtitles_*Unable to open|" &
            "Parsed_ass_*Unable to open|Error decoding subtitles|Subtitle encoding failed|Subtitle packets must have a pts|" &
            "Invalid UTF-8 in decoded subtitles|Unable to recode subtitle",
            "字幕读取失败。请检查字幕文件和轨道编号，文本字幕先另存为 UTF-8。烧录字幕需要支持 libass 的 FFmpeg 和正确转义的路径。"),
        (4, "Could not load font|Cannot find a valid font|Could not load FreeType|impossible to find font|" &
            "impossible to init fontconfig|No font filename|Could not set font size|Both text and text file|" &
            "Either text, a valid file",
            "文字滤镜无法加载字体或内容。请指定存在的字体文件，检查路径转义，并在直接输入文本与读取文本文件之间二选一。"),
        (4, "Could not open VSScript|Could not open libvapoursynth-script|File size is larger than max_script_size|" &
            "Could not get VSAPI|Failed to initialize VSScript|Could not get script output node|Failed to create script instance|" &
            "Unsupported VS pixel format|VapourSynth script evaluation failed|Failed to parse script|Could not read script|" &
            "Non-constant input format not supported",
            "帧服务器脚本无法运行。请检查 VapourSynth、Python 和插件版本，用脚本编辑器验证脚本，确认已设置固定格式的视频输出。"),
        (4, "AviSynth script did not return a clip|AviSynth version is too old|unknown AviSynth|Avisynth open failure|" &
            "AviSynth script error|AviSynth error|Cannot load Avisynth",
            "AviSynth 脚本初始化失败。请检查 AviSynth+ 和插件位数，单独预览脚本，确保最后返回可用的视频片段。"),
        (5, ' 编解码参数（libavcodec/encode.c、libx264.c、libx265.c、libsvtav1.c 等）
            "Unknown encoder|Encoder not found|Automatic encoder selection failed|has no encoder|" &
            "Encoder *not found for output stream",
            "找不到编码器。请在编码器列表中改选当前 FFmpeg 支持的编码器，或换用包含所需编码器的构建。"),
        (5, "Unknown decoder|No such decoder|Decoder not found|Cannot find a decoder|no decoder found for|" &
            "Decoding requested, but no decoder|Decoder *not found for input stream",
            "缺少解码器。请先把解码方式改回自动，若仍失败，请换用支持源文件编码格式的 FFmpeg。"),
        (5, "is experimental but experimental codecs|is experimental and might|Experimental feature|if you want to use it",
            "所选功能属于实验性功能。请优先换用稳定的编解码器，确需使用时再按原文提示调整实验选项。"),
        (5, "width not divisible by|height not divisible by|dimensions not divisible by|width must be divisible|" &
            "height must be divisible|Picture width must be an integer multiple|Picture height must be an integer multiple|" &
            "must be a multiple of 2|width must be even|height must be even",
            "画面宽高不符合编码器要求。请把裁剪和缩放后的宽高调成原文所要求的倍数，常用 4:2:0 视频的宽高都要是偶数。"),
        (4, "Invalid frame size|Invalid picture size|Invalid video size|Invalid size '|dimensions not set|Invalid image size|" &
            "Invalid dimensions|Invalid video dimensions|Picture size*is invalid|Current resolution is unsupported|" &
            "exceeds the maximum resolution|Width *exceeds|Height *exceeds|Image size is too small|Hardware frames are smaller|" &
            "Resolution not supported|does not support resolution|Invalid canvas size",
            "画面尺寸不受支持。请先取消自定义缩放，或选用编码器支持的分辨率，确认宽高没有填反或超过硬件限制。"),
        (4, "Failed to generate a display matrix|Invalid aspect ratio|Invalid SAR:|Aspect ratio mismatch|" &
            "Invalid pixel aspect ratio|Invalid sample aspect ratio",
            "宽高比设置无效。请清除强制显示比例，先按原视频比例缩放，避免容器和编码器指定不同的宽高比。"),
        (4, "Demuxing timebase not available|Invalid framerate|Invalid maximum framerate|Invalid frame rate|" &
            "Error parsing framerate|Could not parse framerate|Current frame rate is unsupported|Invalid value*fps_mode|" &
            "One of -r/-fpsmax|Only one of -fpsmax|Could not choose an output time base|frame rate not supported",
            "帧率或同步设置冲突。请先保留源帧率，移除重复的 -r 和 -fpsmax 设置，指定固定帧率时选择恒定帧率模式。"),
        (5, "Specified pixel format*not supported|Unknown pixel format|Invalid pixel format|Invalid input pixel format|" &
            "Invalid video pixel format|Unsupported pixel format|Current pixel format is unsupported|" &
            "Frame size or pixel format does not match|cannot be mapped to a libx265|Packed RGB input|" &
            "pixel format is incompatible|Specified alpha mode|Alpha encoding was requested|does not support alpha layer|" &
            "Unsupported input format|Invalid output pixel format",
            "像素格式不兼容。请先选择自动格式，普通 SDR 视频可试 8 位 yuv420p。若要保留透明度或高位深，请选支持它的编码器。"),
        (5, "10 bit encode not supported|10 bit encoding not supported|10 bit not supported|10-bit encode not supported|" &
            "doesn't support 10bit|does not support a bit depth|does not support 4:4:4|YUV444P not supported|" &
            "4:4:4 encoding is not supported|AV1 High Profile not supported|YUV422P not supported",
            "硬件不支持当前位深或色度采样。请改用支持该规格的软件编码器，或在允许降低规格时选择 8 位 4:2:0。"),
        (5, "Invalid or incompatible profile|Current profile is unsupported|invalid profile|Error setting profile|" &
            "Error setting level|profile doesn't support|profile does not support|does not support profile|profile not supported|" &
            "Invalid level|invalid preset|invalid tune|Error setting preset|Error setting tune|" &
            "Current picture structure is unsupported",
            "编码档次、级别或预设不兼容。请将 Profile 和 Level 设为自动，恢复编码器默认预设，再逐项添加高级选项。"),
        (5, "ratecontrol method without setting bitrate|bit rate not set|bitrate is not set|bit_rate and rc_max_rate|" &
            "Invalid bitrate|Invalid bit rate|Unable to set the bitrate|bitrate not supported|bitrate too high|bitrate too low|" &
            "bitrate is too|Bitrate must be|bitrate is out of range|VBV buffer size*not set|Either both buffer size and max rate|" &
            "rc_max_rate*less than|bitrate tolerance too small",
            "码率配置无效。请核对单位，选用码率模式时填写目标码率，最大码率不要低于目标码率，并配套设置缓冲区。"),
        (4, "Selected ratecontrol mode is unsupported|VCM ratecontrol mode requested|Invalid rate control|" &
            "rate control mode is not supported|More than one of: { constant qscale|qmin and or qmax|Invalid crf:|" &
            "CRF/CQP is incompatible|invalid QP|Invalid quantizer|Error parsing rc_override|cannot read qpfile|" &
            "failed to build ROI map|Invalid ROI Data|Invalid AVRegionOfInterest|Unable to set the VBR",
            "质量控制参数冲突。请只选一种码率或质量模式，清除重复的 CRF、QP 或码率选项，并确认最小值不大于最大值。"),
        (5, "No stats file for second pass|Could not open stats file|Error opening stats file|Error reading log file|" &
            "Cannot write log file|Failed to get first pass stats|Failed to decode stats file|Invalid stats file size|" &
            "can't open stats file|2pass curve failed|ratecontrol_init: can't open|first pass had more frames|" &
            "more frames than first pass",
            "两遍编码统计文件缺失或不匹配。请检查统计文件目录可写，两遍使用同一素材、区间和滤镜，并从第一遍重新开始。"),
        (5, "Specified sample rate|Invalid sample rate|Unsupported sample rate|Unsupported sampling rate|" &
            "Unable to set the sample rate|Sample rate not supported|Sampling rate*not supported|sample_rate not set",
            "音频采样率不受支持。请恢复自动采样率，或试用 48000 Hz 或 44100 Hz，并检查编码器允许的范围。"),
        (5, "Specified sample format|Invalid sample format|Invalid audio sample format|Unsupported sample format|" &
            "Sample format*not supported|Unknown sample format|invalid sample_fmt",
            "音频采样格式不兼容。请取消强制采样格式，让 FFmpeg 按音频编码器要求自动转换。"),
        (5, "Specified channel layout|Unsupported channel layout|Invalid channel layout|Unknown channel layout|" &
            "Error parsing channel layout|Channel layout*not supported|Invalid channel count|Unsupported number of channels|" &
            "Invalid number of channels|Too many channels|Unable to set channel mode|Channel count changed|" &
            "Number of channels*does not match|channel layout not set|Channel layout change",
            "声道数或声道布局不匹配。请恢复自动布局，或先混音为双声道测试。需要保留环绕声时请选支持相应布局的编码器。"),
        (4, "Input contains (near) NaN|Invalid audio frame size|more samples than frame size|frame_size*was not respected|" &
            "Failed to initialize resampler|Cannot select sample format|Failed to initialize SwrContext",
            "音频帧或重采样异常。请先关闭音频增益和效果滤镜，恢复默认采样格式和帧长，再检查音轨是否损坏。"),
        (6, ' libavcodec/nvenc.c 的接口检查和驱动加载是两个不同的失败路径。
            "Driver does not support the required nvenc API|Required nvenc API version", NVENC接口过旧),
        (4, "minimum required Nvidia driver", NVENC驱动要求),
        (6, "Cannot load nvEncodeAPI|Cannot load libnvidia-encode|Cannot load NvEncodeAPICreateInstance|" &
            "Cannot load NvEncodeAPIGetMaxSupportedVersion|Cannot load function NvEncodeAPI", NVENC库缺失),
        (6, "cuArrayGetPlane not available, update your driver",
            "NVIDIA 驱动缺少读取 CUDA 图像所需的接口。请更新显卡驱动并重启，或先关闭硬件解码与 CUDA 滤镜。"),
        (6, "Missing support for cuarray frames|CUarrays with non-zero depth are not supported|Invalid CUarray pixel format",
            "当前 FFmpeg 无法处理这种 CUDA 帧。请换用支持 CUarray 的构建，或改用软件解码并移除 CUDA 滤镜。"),
        (6, "Static surface pool size exceeded|No decoder surfaces left",
            "硬件帧缓冲已用尽。请减少并发和前瞻帧数，在显存充足时可适当增加额外硬件帧数，或先改用软件解码。"),
        (6, "InitializeEncoder failed*Frame Dimension less than the minimum supported value",
            "画面尺寸低于 NVENC 支持的下限。请增大裁剪或缩放后的宽高，若需保留小尺寸，请改用软件编码。"),
        (6, "InitializeEncoder failed*Frame Dimension greater than|InitializeEncoder failed*exceeds maximum|" &
            "InitializeEncoder failed*exceeds the maximum",
            "画面超出 NVENC 支持的尺寸。请缩小输出分辨率，或换用支持原始尺寸的软件编码器。"),
        (6, "CUDA_ERROR_INSUFFICIENT_DRIVER|CUDA driver version is insufficient for CUDA runtime version|" &
            "CUDA_ERROR_SYSTEM_DRIVER_MISMATCH|CUDA_ERROR_COMPAT_NOT_SUPPORTED_ON_DEVICE|" &
            "Failed to query nvenc max version|NV_ENC_ERR_INVALID_VERSION|OpenEncodeSessionEx failed: invalid version|" &
            "Failed to create nvenc instance: invalid version",
            "NVIDIA 驱动接口与当前程序不兼容。请更新或重新安装完整显卡驱动并重启，仍失败时请换用与驱动匹配的 FFmpeg。"),
        (5, "Cannot load nvcuda|Cannot load libcuda|Cannot load cuvid|Cannot load nvcuvid|Cannot load libnvcuvid|" &
            "Could not dynamically load CUDA|Cannot init CUDA|CUDA_ERROR_NO_DEVICE|No CUDA capable devices found|" &
            "Could not load nvenc|CUDA_ERROR_SYSTEM_NOT_READY",
            "CUDA 设备或驱动库不可用。请确认系统能识别 NVIDIA 显卡，安装完整驱动并重启。没有对应显卡时请关闭 NVIDIA 硬件加速。"),
        (5, "No NVENC capable devices found|No capable devices found|Provided device doesn't support required NVENC|" &
            "No NVENC capable GPU|OpenEncodeSessionEx failed: unsupported device|OpenEncodeSessionEx failed: no encode device|" &
            "NV_ENC_ERR_NO_ENCODE_DEVICE|NV_ENC_ERR_UNSUPPORTED_DEVICE|does not support NVENC", NVENC设备不可用),
        (6, "CUDA_ERROR_INVALID_DEVICE|NV_ENC_ERR_INVALID_DEVICE|NV_ENC_ERR_INVALID_ENCODERDEVICE|" &
            "OpenEncodeSessionEx failed: invalid device|OpenEncodeSessionEx failed: invalid encoder device|" &
            "Requested GPU*but only*GPUs are available",
            "指定的 NVIDIA 显卡不可用。请把 GPU 编号改回自动，手动指定时从 0 开始，并确认解码、滤镜和编码使用同一块显卡。"),
        (6, "OpenEncodeSessionEx failed: out of memory|too many concurrent sessions|too many encode sessions|" &
            "NV_ENC_ERR_ENCODER_BUSY|NV_ENC_ERR_LOCK_BUSY|failed: encoder busy|failed!: encoder busy|failed: lock busy",
            "NVENC 编码会话或显存可能已用尽。请关闭录屏、直播和其他转码程序，把并发降到 1，再检查显存占用。"),
        (6, "CUDA_ERROR_OUT_OF_MEMORY|NV_ENC_ERR_OUT_OF_MEMORY|Too many registered CUDA frames|Failed to allocate CUDA|" &
            "CreateInputBuffer failed|CreateBitstreamBuffer failed|NV_ENC_ERR_NOT_ENOUGH_BUFFER|" &
            "InitializeEncoder failed: out of memory|EncodePicture failed!: out of memory",
            "NVIDIA 显存或帧缓冲区分配失败。请减少并发，降低前瞻帧数和分辨率，关闭占用显存的程序。"),
        (6, "InitializeEncoder failed: invalid param|InitializeEncoder failed: unsupported param|NV_ENC_ERR_INVALID_PARAM|" &
            "NV_ENC_ERR_UNSUPPORTED_PARAM|Cannot get the preset configuration|failed to reconfigure nvenc",
            "NVENC 拒绝当前参数。请先恢复默认预设，取消自定义 Profile、码率模式、B 帧和前瞻，再逐项启用。"),
        (6, "Using global_quality with nvenc is not supported",
            "NVENC 不支持 global_quality。请清除该参数，固定量化编码可选择 constqp 模式并设置 QP。"),
        (6, "Max B-frames * exceed|B frame reference mode is not supported|Invalid b_ref_mode value|" &
            "Unidirectional B-Frames not supported|Multiple reference frames are not supported by the device",
            "显卡不支持当前参考帧设置。请减少 B 帧，关闭 B 帧参考模式，把参考帧数量改回自动。"),
        (6, "RC lookahead not supported|Lookahead level not supported|Invalid lookahead level",
            "显卡不支持当前前瞻设置。请关闭 RC Lookahead，将前瞻级别恢复为自动后重试。"),
        (6, "Temporal AQ not supported|Weighted Prediction not supported|CABAC entropy coding not supported|" &
            "Temporal filtering not supported by the device|Invalid temporal filtering level|Intra refresh not supported by the device|" &
            "Constrained encoding not supported by the device|Multiview not supported by the device|" &
            "Interlaced encoding is not supported|Multiview encoding only works for Main profile content",
            "显卡不支持原文指出的高级编码功能。请关闭对应选项，先用默认预设验证，再逐项恢复需要的功能。"),
        (6, "Lossless encoding not supported|nvenc @*Codec not supported",
            "显卡不支持所选编码格式或无损模式。请关闭无损模式，改试 H.264 NVENC，或选择支持该格式的软件编码器。"),
        (6, "Error registering an input resource|Error mapping an input resource|Could not register an input HW frame|" &
            "Failed unmapping input resource|Failed unregistering unused input resource|NV_ENC_ERR_MAP_FAILED|" &
            "NV_ENC_ERR_RESOURCE_|SetIOCudaStreams failed|CUDA_ERROR_INVALID_CONTEXT|CUDA_ERROR_INVALID_HANDLE",
            "NVENC 无法读取显卡上的输入帧。请让解码、滤镜与编码使用同一显卡，先关闭硬件解码和显卡滤镜，再单独测试硬件编码。"),
        (6, "CUDA_ERROR_LAUNCH_TIMEOUT|CUDA_ERROR_ILLEGAL_ADDRESS|CUDA_ERROR_LAUNCH_FAILED|NV_ENC_ERR_DEVICE_NOT_EXIST|" &
            "EncodePicture failed!: device does not exist|CUDA_ERROR_DEVICE_UNAVAILABLE",
            "NVIDIA 设备中断或计算失败。请停止其他显卡任务后重启，单任务重试，若仍失败请更新显卡驱动或临时使用软件编码。"),
        (4, "InitializeEncoder failed|OpenEncodeSessionEx failed|EncodePicture failed|Failed to create nvenc|NV_ENC_ERR_|" &
            "CUDA_ERROR_|cuInit(*failed|cuvidCreateDecoder*failed|cuvid decode callback error|Failed locking nvenc input buffer|" &
            "Failed unlocking input buffer|Failed locking bitstream|Failed unlocking bitstream|Failed to lock bitstream|GetSequenceParams failed",
            "NVIDIA 硬件处理失败。请恢复 NVENC 预设，关闭额外硬件滤镜并降低并发，用软件编解码验证同一素材。"),
        (6, ' libavcodec/qsv.c、qsvenc.c 和 libavutil/hwcontext_qsv.c
            "MFX_ERR_DEVICE_LOST|MFX_ERR_DEVICE_FAILED|MFX_ERR_GPU_HANG|: device lost (-13)|: device failed (-17)|: GPU Hang (-21)",
            "Intel QSV 设备失去响应。请关闭其他硬件任务并重启，更新 Intel 显卡驱动，再用单任务测试。"),
        (6, "MFX_ERR_INVALID_VIDEO_PARAM|MFX_ERR_INCOMPATIBLE_VIDEO_PARAM|: invalid video parameters (|" &
            ": incompatible video parameters (|Current codec level is unsupported|Error initializing the encoder: unsupported|" &
            "Error querying encoder params: unsupported|Error querying (IOSurf) the encoding parameters: unsupported",
            "Intel QSV 不接受当前编码参数。请把档次和级别改为自动，关闭低功耗和前瞻，先用默认码率模式测试。"),
        (6, "MFX_ERR_MEMORY_ALLOC|MFX_ERR_NOT_ENOUGH_BUFFER|MFX_ERR_MORE_SURFACE|: memory allocation failed (|" &
            ": need bigger surface for output (|: failed to allocate memory (-4)|: insufficient input/output buffer (-5)",
            "Intel QSV 缓冲区不足。请降低并发和异步深度，减少前瞻帧数，再试较低分辨率。"),
        (5, "Error creating a MFX session|Error initializing a MFX session|Error initializing an MFX session|" &
            "Error querying a MFX session|Error querying an MFX session|Error creating a QSV device|Error initializing the MFX|" &
            "Error initializing an internal MFX|Error creating a MFX loader|Failed to create a MFX|Error creating a oneVPL|" &
            "Error creating a MFX configurations|Error querying mfx version|Error getting mfx config interface handle|" &
            "Error querying the session attributes|No supported child device type|MFX_ERR_|No extradata returned from libmfx",
            "Intel QSV 初始化失败。请确认 Intel 显卡已启用，安装匹配的 Intel 显卡驱动，重新选择设备或改用软件编解码。"),
        (4, "not supported by the QSV runtime|Low power mode is unsupported|This version of runtime doesn't support|" &
            "Dual GFX mode requires|Dual GFX mode supports|Not supported encoder for dual GFX|Current codec type is unsupported|" &
            "Error querying encoder params|Error querying IO surface|Error retrieving encoding parameters|Error calling GetVideoParam|" &
            "Error querying (IOSurf) the encoding parameters|Error synchronizing the operation|map frame to surface failed|" &
            "qsv @*Error initializing the encoder|Error during resetting",
            "QSV 无法使用当前配置。请关闭低功耗或双显卡模式，将预设恢复默认，再核对显卡支持的编码格式。"),
        (6, ' libavcodec/amfenc*.c、libavutil/hwcontext_amf.c
            "10-bit encoder is not supported by AMD GPU drivers versions lower than 23.30",
            "AMD 驱动过旧，当前 AMF 10 位编码要求驱动版本达到 23.30。请更新驱动，或在允许降低位深时选择 8 位编码。"),
        (6, "10-bit input video is not supported by AMF H264 encoder",
            "AMF H.264 不接受 10 位输入。请改用 8 位像素格式，需要保留 10 位时可选支持该位深的 HEVC 或 AV1 编码器。"),
        (6, "The Smart Access Video is not supported by AMF|av1_amf @*Invalid alignment mode",
            "当前 AMD 编码器不支持该设置。请关闭 Smart Access Video 双显卡协作，AV1 对齐模式恢复默认。"),
        (6, "amfrt*failed to open|amfrt*failed to find function|DLL libamfrt|AMFInit failed|AMFQueryVersion failed",
            "无法加载 AMD AMF 运行库。请确认使用 AMD 显卡，从 AMD 官网更新或修复完整显卡驱动并重启。"),
        (6, "Failed to create buffer for AMF context|AllocSurface() failed|CreateSurfaceFromDX11Native() failed|" &
            "CreateSurfaceFromDX9Native() failed|Duplicate(AMF_MEMORY_HOST) failed|QueryInterface(AMFSurface) failed|AMFSurface1->Map() failed",
            "AMF 无法分配或读取显存中的画面。请降低并发，先用软件解码搭配 AMD 硬件编码，检查显存余量。"),
        (5, "Failed to create derived AMF device|Failed to create  hardware device context (AMF)|SubmitInput() failed with error|" &
            "amf_copy_buffer() failed|AMF failed to initialise|AMF failed to initialize on|AMF via Vulkan is not supported|" &
            "AMF via D3D12 is not supported|AMF initialisation from a|AMF requires them, create the Vulkan device|" &
            "Failed to initialize AMF via Vulkan|DLL amfrt|AMF_NOT_SUPPORTED|AMF_NO_DEVICE|AMF_FAIL|CreateComponent(AMF|" &
            "CreateComponent(*failed with error|AMFVideoEncoder*failed|AMFEncoder*failed|encoder->Init() failed with error|" &
            "AMFVariantInit() failed|GetProperty(AMF_VIDEO_ENCODER_EXTRADATA) failed|QueryInterface(IID_AMFBuffer) failed|" &
            "h264_amf @*failed|hevc_amf @*failed|av1_amf @*failed|AMF*Init() failed|AMF*SetProperty() failed",
            "AMD AMF 不可用或参数不受支持。请检查 AMD 驱动和显卡编码能力，先恢复 AMF 默认参数，必要时改用软件编码。"),
        (5, ' libavcodec/d3d12va_encode.c、vulkan_encode.c 和 vaapi_encode.c
            "ID3D12Device3 interface is not supported|ID3D12VideoDevice3 interface is not supported|" &
            "Failed to create encoder heap|Failed to create d3d12 buffer|Failed to check encoder resource requirements support|" &
            "d3d12va @*Failed to create encoder|DXGI_ERROR_DEVICE_REMOVED|DXGI_ERROR_DEVICE_HUNG|DXGI_ERROR_DEVICE_RESET",
            "Direct3D 硬件编码设备不可用。请更新 Windows 和显卡驱动，核对显卡支持的编码格式，或试用对应厂商的编码器。"),
        (5, "- Codec configuration not supported|- GOP structure not supported|- Subregion layout mode not supported|" &
            "- Input format not supported|- Codec not supported|Requested intra refresh mode not supported by driver|" &
            "Encoding of *is not supported by this device|Pixel format *of input frames not supported!|" &
            "No usable encoding profile found|No usable encoding entrypoint found",
            "硬件编码器不支持当前规格。请把 GOP 和编码档次设为自动，取消帧内刷新，使用默认像素格式验证显卡的编码能力。"),
        (5, "- Rate control configuration not supported|- Rate control mode not supported|Failed to check rate control support|" &
            "Invalid RC buffer settings|Unsupported rate control mode *supported are|Invalid quality level *allowed range is",
            "硬件编码器不接受当前码率控制参数。请恢复默认模式，取消自定义缓冲区大小，并按原文范围设置质量级别。"),
        (5, "Invalid tile cols|Invalid tile rows|Invalid tile number|tiles which exceeds the AV1 maximum",
            "AV1 分块数量与分辨率不匹配。请将分块列数和行数设为自动，必要时降低输出尺寸。"),
        (4, "AV1 encode failed: error flags|Failed to create a new D3D12 bitstream buffer|Failed to query plane count for DXGI format|" &
            "Failed to initialise DPB image pool|vkGetDeviceQueue2 is unavailable|Failed to bind image memory|Failed to create submission semaphore",
            "图形设备无法处理当前视频帧。请检查驱动和显存，关闭硬件滤镜后重试，或切换硬件加速接口。"),
        (4, "Failed to create Direct3D device|Failed to create D3D11|Failed to create a D3D11|D3D11CreateDevice returned|" &
            "Failed to create DXGI|Failed to create a Direct3D|Failed to create D3D12|No VA display found|" &
            "Failed to initialise VAAPI|Failed to initialize VAAPI|Failed to create Vulkan|Cannot find a suitable Vulkan|" &
            "Failed to get number of OpenCL platforms",
            "图形加速接口初始化失败。请更新显卡驱动，改选设备支持的接口，或关闭硬件加速后重试。"),
        (4, "No device available for decoder|Hardware device setup failed for decoder|Failed setup for format|" &
            "Failed to get HW surface|Failed to get a hardware surface|Failed to create decoder|Failed to initialise decoder|" &
            "Hardware does not support|Failed to get pixel format|Failed to initialise decoding context",
            "硬件解码失败。请先关闭硬件解码测试，若正常再核对显卡支持的编码类型、位深和分辨率。"),
        (4, "Invalid hwaccel device|Invalid device specification|Requested GPU*but only|Invalid filter device|" &
            "Unrecognized hwaccel|Unrecognised hwaccel|Unknown device type|Only one filter device|named device already exists|" &
            "No such device|Invalid device index",
            "加速设备名称或编号不正确。请先选择自动设备，检查显卡编号从 0 开始，避免重复创建同名设备。"),
        (3, "Device creation failed|Encoding hardware device setup failed|Failed to create hardware device|" &
            "Failed to create a hardware device|Failed to initialise hardware frames context|Failed to create hardware frames|" &
            "Failed to create device|Error creating device|Failed to initialise HWFrames",
            "硬件设备初始化失败。请先用软件编解码验证素材，再逐项启用硬件解码、滤镜和编码，定位不兼容的环节。"),
        (5, ' 封装和写入（libavformat/mux.c、fftools/ffmpeg_mux*.c）
            "Unable to choose an output format|Unable to find a suitable output format|Requested output format*not known|" &
            "Unknown output format|Muxer not found",
            "无法确定封装格式。请给输出文件补上正确的扩展名，例如 .mp4 或 .mkv，并检查强制指定的格式是否可用。"),
        (5, "Could not find tag for codec|not currently supported in container|not supported in container|" &
            "is not supported by the muxer|muxer does not support*stream of type|muxer supports only|" &
            "Tag *incompatible with output codec|codec not currently supported|Only audio, video, and subtitles are supported|" &
            "Only VP8 or VP9 or AV1 video|Exactly one MP3 audio stream is required|only '-codec copy' supported|" &
            "Unsupported codec id in stream|codec not supported for",
            "输出容器不接受所选轨道。请按原文查看是哪条流，改用兼容容器如 MKV，或转换、移除不支持的音频、字幕或附件。"),
        (5, "does not contain a numeric pattern|Cannot write more than one file with the same name|Cannot write filename by pts|" &
            "Invalid segment filename template|Could not get frame filename|Invalid filename template|" &
            "Cannot write filename for frame",
            "连续输出需要编号。请把文件名改成类似 frame_%05d.png 的形式，若只想导出一张图片，请限制为一帧。"),
        (5, "muxer does not support non seekable output|muxer does not support non-seekable output|requires seekable output|" &
            "Unable to re-open *output file|Unable to re-open*second pass",
            "当前封装需要能回写文件。请先输出到本地普通文件，管道或直播请改用支持流式写入的封装。"),
        (4, "Too many packets buffered for output stream|Too many packets buffered|Too many packets buffered for input stream|" &
            "Too many buffers queued",
            "不同轨道的进度相差过大。请检查是否有空轨、偏移或很晚才开始的字幕，确认同步正常后再适当增加封装队列。"),
        (4, "non monotonically increasing dts|non-monotonically increasing dts|invalid, non monotonically|" &
            "Timestamps are unset in a packet|Can't write packet with unknown timestamp|pts * < dts *in stream|Invalid DTS|" &
            "Invalid timestamps|timestamp discontinuity|Non-monotonic DTS in output stream",
            "时间戳异常。请先移除强制时间戳和同步选项，检查拼接顺序。直接复制仍失败时，可尝试重新编码异常轨道。"),
        (5, "Bitstream filter not found|Unknown bitstream filter|Error parsing bitstream filter|" &
            "Error initializing bitstream filter|Error applying bitstream filter|Error flushing BSFs|" &
            "not supported by the bitstream filter|Error submitting a packet for filtering|Failed to send packet to filter|" &
            "Malformed AAC bitstream|Malformed H.264 bitstream|Malformed HEVC bitstream",
            "码流格式与封装不兼容。请先移除自定义码流滤镜，检查输入编码与目标容器，直接复制失败时可改用重新编码。"),
        (4, "Could not get size of the attachment|Could not open attachment file|Could not read all*attachment file|" &
            "Error reading attachment file|Attachment*too large|no 'filename' tag",
            "附件无法读取或写入。请检查字体等附件的路径、文件名和大小，临时移除附件以验证。"),
        (3, "Could not write header|Error initializing the muxer|Error initializing output stream codec parameters|" &
            "Error initializing the output stream codec parameters|Error exporting stream parameters|" &
            "Error setting up output sync queues",
            "写入封装头失败。请先只保留一条视频和一条音频，检查它们是否适合目标封装，再逐一加回字幕和附件。"),
        (3, "Error submitting a packet to the muxer|Error muxing a packet|Error writing trailer|Error closing file|" &
            "Error writing output|av_interleaved_write_frame():|av_write_frame():|Error writing packet|Error writing frame|" &
            "Failed to write packet|Failed to write frame|Error writing file|Error writing data|Could not write packet",
            "写入输出时中断。请检查磁盘剩余空间和连接，换一个本地输出目录。未正常写完的文件可能无法播放。"),
        (3, "Error opening output|Could not open file *for writing|Failed to open progress URL|Failed to open output|" &
            "Could not open output|Could not open file :|Error opening file for output",
            "无法创建输出。请检查目录是否存在、文件名是否合法，换一个未被占用的名称并确认目录可写。"),
        (3, ' 读写、编解码异常和通用退出信息（fftools/ffmpeg_{demux,dec,enc,sched}.c）
            "Error opening input|Error opening file |Cannot open file '|Cannot obtain size of file|Error reading file|" &
            "Could not open input|Failed to open input|Unable to open input|Error during demuxing|Error demuxing|" &
            "Error reading packet",
            "读取输入失败。请确认源文件和附加素材能单独打开，网络素材可先下载到本地，检查文件是否完整。"),
        (3, "Missing slice data partition|Truncated slice data partition|Slice overlaps with previous|Invalid NAL unit|Error splitting the input into NAL|No start code is found|non-existing PPS|PPS id out of range|" &
            "SPS id out of range|Invalid NALU|Error parsing NAL|decode_slice_header error|Could not find ref with POC|" &
            "Missing reference picture|no frame!|corrupt decoded frame|Packet corrupt|Invalid packet size|Invalid frame header|" &
            "Invalid syncword|Header damaged|Error while decoding MB|Invalid data in bitstream|Invalid residual|" &
            "Invalid slice header|Invalid frame marker|Invalid AAC|channel element*is not allocated|Input buffer exhausted|" &
            "Error parsing OBU|Invalid OBU|Invalid frame dimensions|Missing picture in access unit|overread end of atom|" &
            "Invalid PCM packet|Invalid number of samples|Invalid block size|invalid bitstream|CRC mismatch|" &
            "Invalid NAL unit size|Error parsing the packet header|Invalid packet data|invalid new backstep|Invalid audio packet|" &
            "Invalid data found when processing a packet|Invalid lacing size|Invalid block timecode|Invalid element size|" &
            "Invalid track number|Invalid track type|Invalid stream header|Invalid MPEG audio header|Invalid sync code|" &
            "Packet mismatch|Invalid data stream|Invalid extradata|Invalid data size|Broken frame|Broken packet|" &
            "Insufficient data for|Invalid start code|Invalid slice type|Corrupt frame|Corrupt input packet|Short read|" &
            "Unexpected end of file|Invalid Huffman code|Invalid VLC|overread by|Invalid bit depth in SPS|Error parsing SPS|" &
            "Error parsing PPS|Error parsing frame header|Error parsing sequence header|Invalid data in header|" &
            "Error parsing audio packet|Could not decode frame|Missing key frame|No valid frame found",
            "发现损坏或缺失的媒体数据。请检查源文件在报错位置能否播放，优先使用完整原件，或先用软件解码测试该片段。"),
        (3, "Error while opening decoder|Error opening decoder|Error initializing the decoder|Error initializing decoder|" &
            "Could not open decoder|Cannot initialize a standalone decoder|Failed to open decoder|Failed to init decoder",
            "解码器启动失败。请取消指定的解码器和高级参数，关闭硬件解码，用自动解码测试同一文件。"),
        (3, "Error while decoding|Error submitting*to decoder|Error processing packet in decoder|Decoding error:|" &
            "Error decoding frame|Error decoding packet|Failed to decode frame|Error sending packet to decoder|" &
            "Error receiving frame from decoder|Decode error rate|Error while processing the decoded data|Error getting frame:|" &
            "Error submitting a packet for decoding|Error retrieving a frame from the decoder|" &
            "Error getting reference codec parameters",
            "解码失败。请先关闭硬件解码，检查原片在报错处是否损坏。若只是一条轨道异常，可单独转换或排除它。"),
        (3, "Error while opening encoder|Error opening encoder|Error initializing output stream|Error initializing encoder|" &
            "Cannot open libx265 encoder|Error selecting an encoder|Error configuring encoder parameters|" &
            "Unable to open the encoder|Unable to initialize the encoder|Error opening codec|Failed to open encoder|" &
            "Failed to initialize encoder|Error initializing libsvtav1|Error initializing encoder context|" &
            "Error setting encoder parameters|Error building stream header|Cannot encode headers|Failed to set parameter:",
            "编码器启动失败。请先恢复编码器默认参数，取消强制像素格式、档次和码率限制。硬件编码失败时可试软件编码。"),
        (3, "Error encoding a frame|Error submitting*frame to the encoder|Error submitting the frame for encoding|" &
            "Error receiving a frame for encoding|Error flushing encoder|encoding failed|Unable to encode frame|" &
            "Error sending frame to encoder|Error getting output packet|Error getting an output packet from encoder|" &
            "Error sending a frame to encoder|Error during encoding|Failed to encode frame|Error receiving packet from encoder|" &
            "Error submitting frame|Failed to receive packet",
            "编码中途失败。请减少并发，检查素材分辨率或声道数是否中途变化，再用默认编码参数试转出错片段。"),
        (2, "Nothing was written into output file|Empty output stream|Output file is empty|Could not open encoder before EOF|" &
            "No packets were sent|No frames were encoded",
            "没有生成有效内容。请检查剪辑区间是否落在素材时长内，所选轨道是否有数据，以及滤镜是否丢弃了全部帧。"),
        (2, "Function not implemented|Not yet implemented in FFmpeg|Feature not implemented|not implemented for this|" &
            "Generic error in an external library|Internal bug, should not have happened|This is a bug, please report it|" &
            "Assertion *failed at",
            "所选功能或外部库运行失败。请先用默认预设复现，换用兼容的 FFmpeg 构建。若仍失败，请保留完整日志和版本信息。"),
        (2, "Resource temporarily unavailable|Cannot allocate resources|Failed to allocate|Failed to get buffer|" &
            "get_buffer() failed|get_encode_buffer() failed",
            "处理资源暂时不可用。请减少并发和线程数，检查内存与显存使用情况，单独重试这项任务。"),
        (2, "Invalid argument|Option not found|Error parsing encoder options|Error parsing options|" &
            "Error splitting the argument list|Error parsing global options|Failed to set option|Error parsing commandline|" &
            "Error parsing command line",
            "参数未被接受。请检查前面指出的选项，先去掉自定义参数，再逐项恢复并验证。"),
        (1, "Task finished with error code|Terminating thread with return code|Task finished with error:|" &
            "Terminating thread with error:|Conversion failed!|Conversion failed.|Unknown error occurred|Error number *occurred|" &
            "Error sending frames to consumers|Unable to send *packet to consumers|Error signalling EOF timestamp|" &
            "Error closing logfile|Error closing progress log|Error closing vstats file",
            "转换中断。请在日志中向上查看最早的具体报错，若只看到退出信息，请取消静默日志设置并用默认预设试转。")
    }
End Module
