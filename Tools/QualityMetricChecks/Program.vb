' dotnet run --project Tools\QualityMetricChecks
' 直接使用应用的统计模块，固定种子和输入，不启动 FFmpeg 或窗口。
Module Program
    Private Sub 检查(condition As Boolean, name As String)
        If Not condition Then Throw New InvalidOperationException(name)
        Console.WriteLine("通过  " & name)
    End Sub

    Private Function 接近(actual As Double, expected As Double) As Boolean
        Return Math.Abs(actual - expected) < 0.0000000001
    End Function

    Sub Main()
        检查(成绩文本(93.40123, 0.12) = "93.40 ± 0.12", "估计值末位与实际 2SE 对齐")
        检查(成绩文本(0.9876543, 0.0000836) = "0.98765 ± 0.00008", "估计值和误差最多五位小数")
        检查(成绩文本(93.45678, 0.001) = "93.457 ± 0.001", "正好达到第五位单位仍显示误差")
        检查(成绩文本(93.45678, 0.00012) = "93.457", "精度超过五位有效数字后省略误差")
        检查(成绩文本(99.9996) = "100.00" AndAlso 成绩文本(0.999996) = "1.0000", "跨数量级舍入保留五位有效数字")
        检查(成绩文本(Double.PositiveInfinity) = "∞", "无穷分数")
        检查(阈值文本(0.125) = "0.13" AndAlso 阈值文本(0.00125) = "0.0013", "阈值中点四舍五入")
        检查(大小文本(2000000, False) = "2.0000 Mbit/s" AndAlso 大小文本(4096, True) = "4.0000 KiB", "码率和体积的单位")

        Dim plan As New 分层帧表(10003, 30, 0.1, 42)
        Dim first = plan.新增目标(0, 2)
        Dim depth = plan.补样深度(2, 0.15, 0.1)
        Dim more = plan.新增目标(2, depth)
        检查(depth > 2 AndAlso Not first.Intersect(more).Any(), "只补未评帧")
        检查(first.Concat(more).Concat(plan.新增目标(depth, plan.层宽)).OrderBy(Function(i) i).
            SequenceEqual(Enumerable.Range(0, plan.总帧数)), "取完各层覆盖所有帧且无重复")
        Dim a As New 统计结果 With {.误差 = 0.1}
        检查(Not a.可以停止(0.1) AndAlso a.可以停止(0.2), "相同实测误差按各自阈值独立判停")
        a.误差 = 0.09999
        检查(a.可以停止(0.1), "按未舍入误差判停")
        a.误差 = 0
        检查(Not a.可以停止(0.1), "未普查时不能据零方差提前判停")

        ' 四层各 10 帧，末层 3 帧。各取两帧，按分数 0…9 排序，截去两端各 2 帧的权重。
        Dim rows As New List(Of 帧成绩)
        For i = 0 To 9
            rows.Add(New 帧成绩 With {.帧号 = (i \ 2) * 10 + i Mod 2, .值 = i})
        Next
        Dim trimmed = 汇总成绩(rows, 指标类型.VMAF, 43, 10, 2, True, "mean")
        检查(接近(trimmed.分数, 148.0 / 39), "按全局权重截尾并保留跨边界的部分权重")
        ' 两层各 4 帧，每层抽 2 帧。层内样本方差均为 2，有限总体修正后总体均值的方差为 1/4。
        Dim twoGroups As New List(Of 帧成绩) From {
            New 帧成绩 With {.帧号 = 0, .值 = 80}, New 帧成绩 With {.帧号 = 2, .值 = 82},
            New 帧成绩 With {.帧号 = 4, .值 = 90}, New 帧成绩 With {.帧号 = 7, .值 = 92}}
        Dim estimate = 汇总成绩(twoGroups, 指标类型.VMAF, 8, 4, 2, False, "mean")
        检查(接近(estimate.分数, 86) AndAlso estimate.误差.HasValue AndAlso 接近(estimate.误差.Value, 1), "分层抽样的有限总体修正与 2SE")
        检查(Not estimate.可以停止(1) AndAlso estimate.可以停止(1.1), "2SE 必须严格小于上限才提前停止")

        Dim flat = rows.Select(Function(r) New 帧成绩 With {.帧号 = r.帧号, .值 = 90}).ToList()
        Dim partialResult = 汇总成绩(flat, 指标类型.VMAF, 43, 10, 2, False, "mean")
        检查(Not partialResult.误差.HasValue AndAlso Not partialResult.可以停止(1), "首轮各层内均无变化时继续补样")
        Dim full = Enumerable.Range(0, 10).Select(Function(i) New 帧成绩 With {.帧号 = i, .值 = i}).ToList()
        Dim census = 汇总成绩(full, 指标类型.VMAF, full.Count, full.Count, 0, False, "mean")
        检查(census.可以停止(0) AndAlso Not census.误差.HasValue AndAlso 接近(census.分数, 4.5), "普查不再显示误差")

        ' 普通 VMAF 可以恢复非 mean 的 Pooling。min 取截尾后的最低分，调和均值按 (分数 + 1) 计算。
        Dim reversed = Enumerable.Range(0, 20).Select(Function(i) New 帧成绩 With {.帧号 = i, .值 = 19 - i}).ToList()
        Dim minimum = 汇总成绩(reversed, 指标类型.VMAF, 20, 20, 0, True, "min")
        检查(接近(minimum.分数, 1), "VMAF 最低分汇总在两侧截尾后执行")
        Dim harmonic = 汇总成绩(full.Take(2).ToList(), 指标类型.VMAF, 2, 2, 0, False, "harmonic_mean")
        检查(接近(harmonic.分数, 1.0 / 3), "VMAF 调和平均可处理零分")

        Dim ps = Enumerable.Range(0, 4).Select(Function(i) New 帧成绩 With {.帧号 = i, .值 = 20 + 10 * i}).ToList()
        Dim p = 汇总成绩(ps, 指标类型.PSNR, 8, 8, 4, False, "")
        检查(接近(p.分数, -10 * Math.Log10((0.01 + 0.001 + 0.0001 + 0.00001) / 4)), "PSNR 在均方误差域汇总")
        Dim color = Enumerable.Range(0, 4).Select(Function(i) New 帧成绩 With {
            .帧号 = i, .值 = 20 + 4 * i, .U = 18 + 2 * i, .V = 16 + 2 * i, .有色度 = True}).ToList()
        Dim x = 汇总成绩(color, 指标类型.XPSNR, 8, 8, 4, False, "")
        检查(接近(x.分数, 23.159128988922756), "XPSNR 先汇总三通道，再按 4:1:1 加权")
        检查(x.误差.HasValue AndAlso 接近(x.误差.Value, 2.9456285156761854), "XPSNR 加权总分的联合 2SE")
    End Sub
End Module
