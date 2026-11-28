Public Class frmAreaWiseReportDetails

    
    Private Sub frmAreaWiseReportDetails_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        GMod.DataSetRet("select distinct Areaname from Area order by Areaname", "area")
        cmbArea.DataSource = GMod.ds.Tables("area")
        cmbArea.DisplayMember = "Areaname"

    End Sub

    Private Sub btnShow_Click(sender As Object, e As EventArgs) Handles btnShow.Click
        If CheckBox1.Checked = False Then
            Dim sql As String
            sql = "Select AreaCode,Area,TRNo,TrDate,HatchDate,Code,CName,TrAmount,Bank_det,Pay_mode,bankdate,DD_No,Chick_type,Rate,Remarks,entrydate From AreaTrData where Area ='" & cmbArea.Text & "' and HatchDate between '" & DtpTrDateFrom.Value.ToLongDateString() & "' and '" & DtpTrDateTo.Value.ToLongDateString() & "' and session='" & GMod.Getsession(Now) & "' order by HatchDate"
            Dim r As New CrAreaWiseTrReport
            GMod.DataSetRet(sql, "drep")
            r.SetDataSource(GMod.ds.Tables("drep"))
            CrystalReportViewer1.ReportSource = r
        Else
            Dim sql1 As String
            sql1 = "Select AreaCode,Area,TRNo,TrDate,HatchDate,Code,CName,TrAmount,Bank_det,Pay_mode,bankdate,DD_No,Chick_type,Rate,Remarks,entrydate From AreaTrData where Area ='" & cmbArea.Text & "' and Chick_type ='" & cmbType.Text & "' and HatchDate between '" & DtpTrDateFrom.Value.ToLongDateString() & "' and '" & DtpTrDateTo.Value.ToLongDateString() & "' and session='" & GMod.Getsession(Now) & "' order by HatchDate"
            Dim r As New CrAreaWiseTrReport
            GMod.DataSetRet(sql1, "drep1")
            r.SetDataSource(GMod.ds.Tables("drep1"))
            CrystalReportViewer1.ReportSource = r
        End If
    End Sub
End Class