Imports LakeUI

Public Class Form_v6_设置_编码队列自恢复
    Private Sub MCB_编码队列自恢复机制_SelectedIndexChanged(sender As Object, e As EventArgs) Handles MCB_编码队列自恢复机制.SelectedIndexChanged
        Dim index = MCB_编码队列自恢复机制.SelectedIndex
        If index < 0 OrElse index > 1 Then Return
        Dim 启用 = (index = 0)
        If 设置_v6.实例对象.启用编码队列自恢复 = 启用 Then Return

        Try
            编码队列_v6.应用自恢复设置(启用)
        Catch ex As IO.IOException
            ExMsgBox(Me, "已关闭编码队列自恢复，但部分缓存文件未能删除。" & vbCrLf & ex.Message, MsgBoxStyle.Exclamation)
        Finally
            设置_v6.退出时保存设置()
        End Try
    End Sub
End Class
