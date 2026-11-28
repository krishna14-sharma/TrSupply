Public Class frmMDIViewe

    Private Sub AreaWiseTrWiseReportToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AreaWiseTrWiseReportToolStripMenuItem.Click
        Dim t As New FrmAreaWiseReport
        t.MdiParent = Me
        t.Show()
    End Sub

    Private Sub SupplyDataToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SupplyDataToolStripMenuItem.Click
        Dim t As New FormSupply
        t.Show()
    End Sub
End Class