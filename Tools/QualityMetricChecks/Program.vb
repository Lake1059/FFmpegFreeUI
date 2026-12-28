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
        检查(first Is plan.新增目标(0, 2) AndAlso first.SequenceEqual(first.OrderBy(Function(i) i)), "各组复用有序首轮目标")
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

        ' 四层各 10 帧，末层 3 帧。低于 0.5 的两帧权重共 10，最高的 2 份跨越末层的两个样本。
        Dim rows As New List(Of 帧成绩)
        For i = 0 To 9
            rows.Add(New 帧成绩 With {.帧号 = (i \ 2) * 10 + i Mod 2, .值 = (8 + i) / 20.0})
        Next
        Dim trimmed = 汇总成绩(rows, 指标类型.SSIM, 43, 10, 2, True, "")
        检查(接近(trimmed.坏帧占比, 10.0 / 43) AndAlso 接近(trimmed.分数, 19.55 / 31), "SSIM 保留 0.5 并截去上端的部分权重")
        检查(接近(trimmed.误差.Value, 2 * Math.Sqrt(0.15) / 31) AndAlso Not trimmed.可以停止(0.024) AndAlso
           trimmed.可以停止(0.025), "SSIM 按剔除后的分层 2SE 判停")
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
        Dim minimum = 汇总成绩(reversed, 指标类型.VMAF, 20, 20, 0, False, "min")
        检查(接近(minimum.分数, 0), "关闭剔除时 VMAF 最低分保留低于 30 的帧")
        检查Vmaf剔除()
        检查各项剔除()
        检查误差域剔除()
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

    Private Sub 检查各项剔除()
        For Each metric In {指标类型.PSNR, 指标类型.SSIM, 指标类型.XPSNR}
            Dim threshold = If(metric = 指标类型.SSIM, 0.5, 20.0)
            Dim middle = If(metric = 指标类型.SSIM, 0.8, 40.0)
            Dim peak = If(metric = 指标类型.SSIM, 1.0, Double.PositiveInfinity)
            Dim rows = Enumerable.Range(0, 20).Select(Function(i) New 帧成绩 With {
                .帧号 = i, .值 = If(i < 6, threshold - 0.000001, If(i = 6, threshold, If(i = 19, peak, middle)))}).ToList()
            Dim exact = 汇总成绩(rows, metric, 20, 20, 0, True, "")
            Dim expected As Double
            Select Case metric
                Case 指标类型.SSIM
                    expected = (0.5 + 12 * 0.8) / 13
                Case 指标类型.PSNR
                    expected = -10 * Math.Log10((0.01 + 12 * 0.0001) / 13)
                Case Else
                    expected = -20 * Math.Log10((0.1 + 12 * 0.01) / 13)
            End Select
            检查(exact.全量 AndAlso Not exact.坏帧过多 AndAlso exact.坏帧占比 = 0.3 AndAlso 接近(exact.分数, expected),
               $"{metric} 全量恰好 30% 时保留下限，只剔除最高 5% 和低于下限的帧")
            rows(7) = New 帧成绩 With {.帧号 = 7, .值 = threshold - 0.000001}
            Dim failed = 汇总成绩(rows, metric, 20, 20, 0, True, "")
            检查(failed.坏帧过多 AndAlso failed.坏帧占比 = 0.35 AndAlso failed.可以停止(0) AndAlso
               Double.IsNaN(failed.分数) AndAlso Not failed.误差.HasValue, $"{metric} 坏帧占 35% 时停止且不给分")
            Dim raw = 汇总成绩(rows, metric, 20, 20, 0, False, "")
            检查(raw.坏帧占比 = 0 AndAlso Double.IsFinite(raw.分数) AndAlso raw.分数 < exact.分数, $"{metric} 未勾选时保留原始低分")
            Dim uneven = Enumerable.Range(0, 10).Select(Function(i) New 帧成绩 With {
                .帧号 = (i \ 2) * 10 + i Mod 2, .值 = If(i < 3, threshold - 0.000001, middle)}).ToList()
            Dim sampled = 汇总成绩(uneven, metric, 43, 10, 2, True, "")
            检查(sampled.坏帧过多 AndAlso Not sampled.全量 AndAlso 接近(sampled.坏帧占比, 15.0 / 43),
               $"{metric} 抽样 3/10，按层加权后超过 30%")
        Next
    End Sub

    Private Sub 检查误差域剔除()
        ' 两层各 4 帧，每层抽 2 帧，第一帧剔除。其余三帧等权，按误差域比率的残差计算层内方差。
        Dim rows As New List(Of 帧成绩) From {
            New 帧成绩 With {.帧号 = 0, .值 = 19.999}, New 帧成绩 With {.帧号 = 1, .值 = 20},
            New 帧成绩 With {.帧号 = 4, .值 = 30}, New 帧成绩 With {.帧号 = 5, .值 = 40}}
        Dim p = 汇总成绩(rows, 指标类型.PSNR, 8, 4, 2, True, "")
        检查(p.坏帧占比 = 0.25 AndAlso 接近(p.分数, 24.31798275933005) AndAlso 接近(p.误差.Value, 3.521306610026367) AndAlso
           Not p.可以停止(3.52) AndAlso p.可以停止(3.53), "PSNR 低分剔除后在均方误差域汇总并计算 2SE")
        ' 首帧亮度 21，但加权分低于 20。次帧亮度 19，加权分恰为 20。
        Dim color As New List(Of 帧成绩) From {
            New 帧成绩 With {.帧号 = 0, .值 = 21, .U = 17, .V = 17, .有色度 = True},
            New 帧成绩 With {.帧号 = 1, .值 = 19, .U = 22, .V = 22, .有色度 = True},
            New 帧成绩 With {.帧号 = 4, .值 = 30, .U = 31, .V = 32, .有色度 = True},
            New 帧成绩 With {.帧号 = 5, .值 = 40, .U = 41, .V = 42, .有色度 = True}}
        Dim x = 汇总成绩(color, 指标类型.XPSNR, 8, 4, 2, True, "")
        检查(x.坏帧占比 = 0.25 AndAlso 接近(x.分数, 26.656854576940443) AndAlso 接近(x.误差.Value, 5.052233548604294) AndAlso
           Not x.可以停止(5.05) AndAlso x.可以停止(5.06), "XPSNR 按帧加权总分剔除，保留三通道的联合 2SE")
    End Sub

    Private Sub 检查Vmaf剔除()
        Dim rows As New List(Of 帧成绩)
        For i = 0 To 9
            rows.Add(New 帧成绩 With {.帧号 = (i \ 2) * 10 + i Mod 2, .值 = 10 * (i + 1)})
        Next
        ' 总权重 43。最高 2 份由 100 分的 1.5 份及 90 分的 0.5 份组成。10、20 分各去掉 5 份。
        Dim filtered = 汇总成绩(rows, 指标类型.VMAF, 43, 10, 2, True, "mean")
        Dim raw = 汇总成绩(rows, 指标类型.VMAF, 43, 10, 2, False, "mean")
        检查(接近(filtered.分数, 1740.0 / 31), "VMAF 保留 30 分并按有效权重汇总，低分帧不补成 30 分")
        检查(接近(filtered.误差.Value, 2 * Math.Sqrt(6000) / 31), "剔除后的 VMAF 2SE 含上端部分权重")
        检查(接近(raw.分数, 2085.0 / 43) AndAlso 接近(raw.误差.Value, 2 * Math.Sqrt(8075) / 43), "关闭剔除时原分数和 2SE 不变")
        检查(raw.可以停止(4.5) AndAlso Not filtered.可以停止(4.5), "VMAF 按剔除后的 2SE 独立补样")
        Dim subset = New List(Of 帧成绩) From {
            New 帧成绩 With {.帧号 = 0, .值 = 29.999}, New 帧成绩 With {.帧号 = 1, .值 = 30},
            New 帧成绩 With {.帧号 = 4, .值 = 60}, New 帧成绩 With {.帧号 = 5, .值 = 90}}
        Dim ratio = 汇总成绩(subset, 指标类型.VMAF, 8, 4, 2, True, "mean")
        检查(接近(ratio.分数, 60) AndAlso 接近(ratio.误差.Value, 20), "部分剔除时按有效权重估计层内方差")
        Dim all = Enumerable.Range(0, 20).Select(Function(i) New 帧成绩 With {
            .帧号 = i, .值 = If(i = 0, 5, If(i = 1, 30, If(i = 19, 100, 50)))}).ToList()
        Dim full = 汇总成绩(all, 指标类型.VMAF, 20, 20, 0, True, "mean")
        检查(full.全量 AndAlso Not full.误差.HasValue AndAlso 接近(full.分数, 880.0 / 18), "VMAF 全量与抽样使用同一剔除口径")
        检查(汇总成绩(all, 指标类型.VMAF, 20, 20, 0, True, "min").分数 = 30, "剔除后按剩余帧的最低分汇总")
        检查(接近(汇总成绩(all, 指标类型.VMAF, 20, 20, 0, True, "harmonic_mean").分数,
                  18 / (1.0 / 31 + 17.0 / 51) - 1), "剔除后按有效权重计算调和均值")
        检查(all(0).值 = 5 AndAlso all(19).值 = 100, "图表与后续补样仍可读取原始帧")
        Dim boundary = Enumerable.Range(0, 20).Select(Function(i) New 帧成绩 With {
            .帧号 = i, .值 = If(i < 6, 29.999, If(i = 6, 30, If(i = 19, 100, 70)))}).ToList()
        Dim exact = 汇总成绩(boundary, 指标类型.VMAF, 20, 20, 0, True, "mean")
        检查(Not exact.坏帧过多 AndAlso exact.坏帧占比 = 0.3 AndAlso 接近(exact.分数, 870.0 / 13),
           "剔除前正好 30% 的帧低于 30 分，仍计分并保留等于 30 的帧")
        boundary(7) = New 帧成绩 With {.帧号 = 7, .值 = 29.999}
        Dim failed = 汇总成绩(boundary, 指标类型.VMAF, 20, 20, 0, True, "mean")
        检查(failed.全量 AndAlso failed.坏帧过多 AndAlso failed.坏帧占比 = 0.35 AndAlso failed.可以停止(0) AndAlso
           Double.IsNaN(failed.分数) AndAlso Not failed.误差.HasValue, "35% 坏帧直接停止且不产生分数或 2SE")
        检查(Not 汇总成绩(boundary, 指标类型.VMAF, 20, 20, 0, False, "mean").坏帧过多 AndAlso
           Not 汇总成绩(boundary, 指标类型.PSNR, 20, 20, 0, True, "").坏帧过多, "关闭剔除或分数高于本项下限时不报错")
        Dim spaced = boundary.Select(Function(r) New 帧成绩 With {.帧号 = r.帧号 * 3, .值 = If(r.帧号 >= 13, 29, 70)}).ToList()
        检查(汇总成绩(spaced, 指标类型.VMAF, 20, 20, 0, True, "mean").坏帧占比 = 0.35, "VMAF SubSample 按实际计分帧统计坏帧")
        Dim weighted = rows.Select(Function(x, i) New 帧成绩 With {.帧号 = x.帧号, .值 = If(i < 3, 29, 70)}).ToList()
        Dim more = 汇总成绩(weighted, 指标类型.VMAF, 43, 10, 2, True, "mean")
        检查(more.坏帧过多 AndAlso Not more.全量 AndAlso 接近(more.坏帧占比, 15.0 / 43), "抽样 3/10，按层加权后超过 30%")
        Dim ten = Enumerable.Range(0, 10).Select(Function(i) New 帧成绩 With {.帧号 = i, .值 = If(i < 3, 29, 70)}).ToList()
        Dim equal = 汇总成绩(ten, 指标类型.VMAF, 41, 41, 10, True, "mean")
        检查(Not equal.坏帧过多 AndAlso equal.坏帧占比 = 0.3, "非整数权重下恰好 30% 不误报")
        Dim tail = rows.Select(Function(x, i) New 帧成绩 With {.帧号 = x.帧号, .值 = If(i < 2 OrElse i >= 8, 29, 70)}).ToList()
        Dim fewer = 汇总成绩(tail, 指标类型.VMAF, 42, 10, 2, True, "mean")
        检查(Not fewer.坏帧过多 AndAlso 接近(fewer.坏帧占比, 12.0 / 42), "抽样 4/10，短末层加权后不超过 30%")
        Dim bad = rows.Select(Function(x) New 帧成绩 With {.帧号 = x.帧号, .值 = 29}).ToList()
        Dim sampled = 汇总成绩(bad, 指标类型.VMAF, 43, 10, 2, True, "mean")
        检查(sampled.坏帧过多 AndAlso sampled.可以停止(1) AndAlso sampled.坏帧占比 = 1, "抽样全为坏帧时不再补样")
        检查(汇总成绩(bad, 指标类型.VMAF, bad.Count, bad.Count, 0, True, "mean").坏帧过多, "全量全为坏帧时显示坏帧过多")
        检查(应剔除异常帧(True, False, 600000000L) AndAlso Not 应剔除异常帧(False, False, 600000000L) AndAlso
           Not 应剔除异常帧(True, False, 599999999L) AndAlso Not 应剔除异常帧(True, False, Long.MaxValue) AndAlso
           Not 应剔除异常帧(True, True, 600000000L), "原片时长已知且满 10 分钟的已勾选视频才启用剔除")
    End Sub
End Module
