Public Class Form_v6_设置_功能设定
    Friend Sub 加载功能设定()
        With 设置_v6.实例对象
            MCB_有任务时系统状态.SelectedIndex = .有任务时系统保持状态选项
            MCB_提示音.Checked = .启用提示音
            ETB_自动开始任务数量.Value = .自动开始任务数量
            MCB_任务名称混淆.SelectedIndex = .混淆任务名称
            MCB_自动删除报废MP4到回收站.Checked = .自动删除报废MP4到回收站
            MCB_在任务底部显示最新日志.Checked = .在任务底部显示最新日志
            MCB_进度日志保留等级.SelectedIndex = Math.Clamp(.进度日志保留等级, 0, 3)
            MCB_在日志窗口显示性能计数器.Checked = .在日志窗口显示性能计数器
            MCB_编码队列刷新速度.SelectedIndex = Math.Clamp(.编码队列刷新速度, 0, 4)
        End With
    End Sub

    Private Sub 自动开始数量变化(sender As Object, e As EventArgs) Handles ETB_自动开始任务数量.ValueChanged
        设置_v6.设置自动开始任务数量(CInt(ETB_自动开始任务数量.Value))
    End Sub

    Private Sub 系统状态变化(sender As Object, e As EventArgs) Handles MCB_有任务时系统状态.SelectedIndexChanged
        设置_v6.实例对象.有任务时系统保持状态选项 = MCB_有任务时系统状态.SelectedIndex
    End Sub

    Private Sub 提示音变化(sender As Object, e As EventArgs) Handles MCB_提示音.CheckedChanged
        设置_v6.实例对象.启用提示音 = MCB_提示音.Checked
    End Sub

    Private Sub 名称混淆变化(sender As Object, e As EventArgs) Handles MCB_任务名称混淆.SelectedIndexChanged
        设置_v6.实例对象.混淆任务名称 = MCB_任务名称混淆.SelectedIndex
    End Sub

    Private Sub 报废清理变化(sender As Object, e As EventArgs) Handles MCB_自动删除报废MP4到回收站.CheckedChanged
        设置_v6.实例对象.自动删除报废MP4到回收站 = MCB_自动删除报废MP4到回收站.Checked
    End Sub

    Private Sub 最新日志变化(sender As Object, e As EventArgs) Handles MCB_在任务底部显示最新日志.CheckedChanged
        设置_v6.设置队列最新日志(MCB_在任务底部显示最新日志.Checked)
    End Sub

    Private Sub 保留等级变化(sender As Object, e As EventArgs) Handles MCB_进度日志保留等级.SelectedIndexChanged
        设置_v6.设置进度日志保留等级(MCB_进度日志保留等级.SelectedIndex)
    End Sub

    Private Sub 性能计数器变化(sender As Object, e As EventArgs) Handles MCB_在日志窗口显示性能计数器.CheckedChanged
        设置_v6.设置任务日志性能计数器(MCB_在日志窗口显示性能计数器.Checked)
    End Sub

    Private Sub 刷新速度变化(sender As Object, e As EventArgs) Handles MCB_编码队列刷新速度.SelectedIndexChanged
        设置_v6.实例对象.编码队列刷新速度 = MCB_编码队列刷新速度.SelectedIndex
    End Sub
End Class
