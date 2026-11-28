Public Class frmViewUploadedPhoto
    Dim query As String
    Private Sub btnShow_Click(sender As Object, e As EventArgs) Handles btnShow.Click

        query = "select * from dbo.Area_Image"
        GMod.DataSetRet(query, "image")
        Dim cr As New CrystalReport1
        cr.SetDataSource(GMod.ds.Tables("image"))
        CrystalReportViewer1.ReportSource = cr

    End Sub
End Class