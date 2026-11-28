Public Class FrmMDI

    Private Sub AreaWiseTrWiseReportToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AreaWiseTrWiseReportToolStripMenuItem.Click
        Dim t As New FrmAreaWiseReport
        t.ShowDialog()
    End Sub
End Class