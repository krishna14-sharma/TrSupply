Public Class frmDailyTrReport

    Private Sub btnShow1_Click(sender As Object, e As EventArgs) Handles btnShow1.Click
        Dim sql As String = "Select isAuth,Area,AreaCode,TRNo,TrDate,HatchDate,entrydate,Code,CName, TrAmount,Bank_det,Pay_mode,bankdate,DD_No,Chick_type,Rate,Remarks from AreaTrData  where  session='" & GMod.Getsession(Now) & "'  and TrDate='" & DtpTrDate.Text.ToString & "'"
        GMod.DataSetRet(sql, "allAreatr")
        ' dg.DataSource = ds.Tables("allAreatr")

        Dim CRtR As New CrDailyTrReport
        CRtR.SetDataSource(ds.Tables("allAreatr"))
        CrystalReportViewer1.ReportSource = CRtR
    End Sub
End Class