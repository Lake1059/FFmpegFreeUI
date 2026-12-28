Imports System.Text.Json.Serialization

' 仅保存页面状态和最终成绩，不引用运行中的评分项、逐帧数据或日志。
Public NotInheritable Class 质量评测设置
    Public Property 原视频 As String = ""
    Public Property 掐头去尾 As Boolean
    Public Property 片头 As String = ""
    Public Property 片尾 As String = ""
    Public Property 去极值 As Boolean
    Public Property 指标 As New Dictionary(Of String, 指标设置)
    Public Property 模型 As String = "AUTO"
    Public Property 使用Cuda As Boolean
    Public Property 汇总方式 As String = "mean"
    Public Property 抽帧间隔 As String = "1"
    Public Property 对比文件 As New List(Of 文件设置)

    Public NotInheritable Class 指标设置
        Public Property 抽样 As Boolean
        Public Property 常规 As Boolean
        Public Property 阈值 As String
    End Class

    Public NotInheritable Class 文件设置
        Public Property 路径 As String
        Public Property 体积或码率 As String
        Public Property 选中 As Boolean
        Public Property 成绩 As New Dictionary(Of String, 最终成绩)
    End Class

    ' 完全相同的画面可能得到正无穷，不能让它导致整个 Settings.json 写入失败。
    <JsonNumberHandling(JsonNumberHandling.AllowNamedFloatingPointLiterals)>
    Public NotInheritable Class 最终成绩
        Public Property 分数 As Double?
        Public Property 状态 As String
        <JsonIgnore(Condition:=JsonIgnoreCondition.WhenWritingNull)>
        Public Property 坏帧占比 As Double?
        Public Property 误差 As Double?
        Public Property 抽样 As Boolean
        Public Property 已处理帧数 As Integer
        Public Property 总帧数 As Integer
        Public Property 帧间隔 As Integer = 1
        Public Property 实际模型 As String
    End Class
End Class
