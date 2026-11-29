Imports System.IO
Imports System.Net.Http
Imports System.Net.Http.Json
Imports System.Text.Json.Serialization
Imports System.Text.RegularExpressions
Imports LakeUI

Friend NotInheritable Class 网络功能_v6_FFmpegFull下载
    Private Const GitHub仓库 As String = "Dominic485649/ffmpeg-full"
    Private Const 枫源资产地址 As String = "https://fyhub.cn/api/public/v1/projects/ffmpeg-full/assets"
    Private Shared ReadOnly GitHub客户端 As HttpClient = 创建GitHub客户端()

    Private Sub New()
    End Sub

    Friend Shared Async Function 下载Async(服务器 As Integer, 下载目录 As String, 更新状态 As Action(Of String)) As Task
        Dim 文件名 As String
        Dim 文件长度 As Long
        Dim 摘要 As String
        Dim 下载地址 As Uri = Nothing
        Dim 镜像资源 As 网络功能.国内镜像源AssetInfo = Nothing

        更新状态?.Invoke("正在获取安装包信息…")
        Select Case 服务器
            Case 0, 1
                Dim 发布 As GitHub发布
                Using cts = 网络功能_v6_通用.创建联网请求取消源()
                    发布 = Await GitHub客户端.GetFromJsonAsync(Of GitHub发布)($"https://api.github.com/repos/{GitHub仓库}/releases/latest", cts.Token)
                End Using
                Dim 附件 = 选择GitHub安装包(发布)
                文件名 = 附件.Name
                文件长度 = 附件.Size
                摘要 = If(附件.Digest?.StartsWith("sha256:", StringComparison.OrdinalIgnoreCase) = True, 附件.Digest.Substring(7), Nothing)
                下载地址 = 检查HTTPS下载地址(网络功能_v6_更新源.应用GitHub代理(附件.DownloadUrl, 服务器))
            Case 2
                Dim 列表 As 网络功能.国内镜像源数据结构
                Using cts = 网络功能_v6_通用.创建联网请求取消源()
                    列表 = Await SRV_JsonSever.GetJsonAsync(Of 网络功能.国内镜像源数据结构)(枫源资产地址, JsonSO, cts.Token)
                End Using
                镜像资源 = 选择枫源安装包(列表)
                文件名 = 镜像资源.FileName
                文件长度 = 镜像资源.SizeBytes
                摘要 = 镜像资源.DigestSha256
            Case Else
                Throw New InvalidOperationException("当前更新服务器不提供 FFmpeg-Full。请在「软件设置 → 更新选项 → 更新服务器」切换到 GitHub 或枫源镜像。")
        End Select

        If 文件长度 <= 0 OrElse Not Regex.IsMatch(If(摘要, ""), "\A[0-9a-fA-F]{64}\z") Then
            Throw New InvalidDataException("服务器未提供有效的安装包大小或 SHA-256。")
        End If

        Dim 保存路径 = Path.Combine(下载目录, 文件名)
        Dim 已有文件 As New FileInfo(保存路径)
        If 已有文件.Exists Then
            If 已有文件.Length = 文件长度 AndAlso
               String.Equals(Await Task.Run(Function() 网络功能_v6_通用.计算文件SHA256(保存路径)), 摘要, StringComparison.OrdinalIgnoreCase) Then Return
            Throw New IOException($"下载目录中已有同名文件「{文件名}」，且未通过校验。请移走该文件后再试。")
        End If

        Dim 授权Token As String = Nothing
        If 镜像资源 IsNot Nothing Then
            更新状态?.Invoke("正在获取枫源下载授权…")
            Using cts = 网络功能_v6_通用.创建联网请求取消源()
                Dim 授权 = Await 网络功能_v6_更新源.获取国内镜像源下载授权Async(镜像资源.AssetId, cts.Token)
                下载地址 = 检查HTTPS下载地址(授权.DownloadUrl)
                授权Token = 授权.DownloadToken
            End Using
        End If

        Await 保存安装包Async(保存路径, 下载地址, 文件长度, 摘要, 更新状态, 授权Token)
    End Function

    Private Shared Function 创建GitHub客户端() As HttpClient
        Dim 客户端 As New HttpClient()
        客户端.DefaultRequestHeaders.UserAgent.ParseAdd("ReleaseDownloader/1.0")
        Return 客户端
    End Function

    Private Shared Function 选择GitHub安装包(发布 As GitHub发布) As GitHub附件
        Dim 附件 = 发布?.Assets?.FirstOrDefault(Function(资源) 是安装包文件名(资源?.Name))
        If 附件 Is Nothing Then Throw New InvalidOperationException("GitHub 最新正式版中没有 FFmpeg-Full 安装包。")
        Dim 地址 = 检查HTTPS下载地址(附件.DownloadUrl)
        If Not 地址.IsDefaultPort OrElse 地址.Host <> "github.com" OrElse
           Not 地址.AbsolutePath.StartsWith($"/{GitHub仓库}/releases/download/", StringComparison.OrdinalIgnoreCase) Then
            Throw New InvalidDataException("安装包下载链接不属于指定的 GitHub 仓库。")
        End If
        Return 附件
    End Function

    Private Shared Function 选择枫源安装包(列表 As 网络功能.国内镜像源数据结构) As 网络功能.国内镜像源AssetInfo
        If Not 网络功能_v6_更新源.国内镜像源数据有效(列表) Then Throw New InvalidOperationException("枫源未返回 FFmpeg-Full 安装包列表。")

        Dim 最新 As 网络功能.国内镜像源AssetInfo = Nothing
        For Each 资源 In 列表.Data.Assets
            If 资源 Is Nothing OrElse Not 资源.Available OrElse 资源.Prerelease OrElse
               String.IsNullOrWhiteSpace(资源.AssetId) OrElse String.IsNullOrWhiteSpace(资源.Version) OrElse
               Not 是安装包文件名(资源.FileName) Then Continue For
            If 最新 Is Nothing OrElse 版本号.CompareVersion(资源.Version, 最新.Version) > 0 Then 最新 = 资源
        Next
        If 最新 Is Nothing Then Throw New InvalidOperationException("枫源没有可下载的 FFmpeg-Full 正式版安装包。")
        Return 最新
    End Function

    Private Shared Function 是安装包文件名(文件名 As String) As Boolean
        Return 文件名 IsNot Nothing AndAlso 文件名.StartsWith("ffmpeg-full-", StringComparison.OrdinalIgnoreCase) AndAlso
               文件名.EndsWith("-setup.exe", StringComparison.OrdinalIgnoreCase) AndAlso 文件名.IndexOfAny(Path.GetInvalidFileNameChars()) < 0
    End Function

    Private Shared Function 检查HTTPS下载地址(下载地址 As String) As Uri
        Dim 地址 As Uri = Nothing
        If Not Uri.TryCreate(下载地址, UriKind.Absolute, 地址) OrElse 地址.Scheme <> Uri.UriSchemeHttps OrElse
           地址.UserInfo.Length <> 0 Then Throw New InvalidDataException("服务器未提供有效的 HTTPS 下载链接。")
        Return 地址
    End Function

    Private Shared Async Function 保存安装包Async(保存路径 As String, 下载地址 As Uri, 文件长度 As Long, 摘要 As String,
                                                      更新状态 As Action(Of String), 授权Token As String) As Task
        Dim 临时目录 = Path.Combine(Path.GetDirectoryName(保存路径), ".ffmpeg-full-" & Guid.NewGuid().ToString("N"))
        Directory.CreateDirectory(临时目录)
        Try
            Dim 临时路径 = Path.Combine(临时目录, Path.GetFileName(保存路径))
            更新状态?.Invoke("正在下载安装包…")
            Using 下载器 = 网络功能_v6_通用.创建下载器(下载地址.AbsoluteUri, 临时路径, 1, 1, 授权Token)
                下载器.ExpectedLength = 文件长度
                下载器.ExpectedSha256 = 摘要
                Dim 下载错误 As String = Nothing
                网络功能_v6_通用.绑定下载进度事件(下载器, 更新状态, Sub(消息) 下载错误 = 消息)
                Await 网络功能_v6_通用.启动下载并监控Async(下载器)
                If 下载器.State <> DownloadState.Completed Then
                    Throw New IOException(If(下载错误, "下载未完成或安装包未通过校验。"))
                End If
            End Using
            File.Move(临时路径, 保存路径)
        Finally
            Try
                Directory.Delete(临时目录, True)
            Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is UnauthorizedAccessException
                Debug.WriteLine("未能清理 FFmpeg-Full 临时目录：" & ex.Message)
            End Try
        End Try
    End Function

    Private Class GitHub发布
        Public Property Assets As GitHub附件()
    End Class

    Private Class GitHub附件
        Public Property Name As String
        Public Property Size As Long
        Public Property Digest As String

        <JsonPropertyName("browser_download_url")>
        Public Property DownloadUrl As String
    End Class
End Class
