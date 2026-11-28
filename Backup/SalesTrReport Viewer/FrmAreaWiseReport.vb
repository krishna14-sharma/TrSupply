Public Class FrmAreaWiseReport

    Private Sub btnShow_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnShow.Click, Button1.Click

        Dim sql As String = "Select * from TrData where TrDate='" & DtpTrDate.Text.ToString & "' "
        GMod.DataSetRet(sql, "ar")
        dg.DataSource = ds.Tables("ar")

    End Sub

    Private Sub FrmAreaWiseReport_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub txtAreaCode_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtAreaCode.TextChanged

        Dim sql As String = "Select * from TrData where AreaCode='" & txtAreaCode.Text & "' "
        GMod.DataSetRet(sql, "ar")
        dg.DataSource = ds.Tables("ar")

    End Sub
End Class
