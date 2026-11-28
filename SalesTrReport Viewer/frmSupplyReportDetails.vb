Public Class frmSupplyReportDetails

    Private Sub frmSupplyReportDetails_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        GMod.DataSetRet("select distinct Areaname from Area order by Areaname", "area")
        cmbArea.DataSource = GMod.ds.Tables("area")
        cmbArea.DisplayMember = "Areaname"
    End Sub

    Private Sub btnShow_Click(sender As Object, e As EventArgs) Handles btnShow.Click
        If CheckBox1.Checked = False Then
            Dim sql As String
            sql = "Select Area,DMNo, DMDate,HatchDate,Code,CName,Chick_type,Rate,TotalChicks,Mortality,Hatchries,Remarks From AreaDMData where Area ='" & cmbArea.Text & "' and HatchDate between '" & DtpTrDateFrom.Value.ToShortDateString & "' and '" & DtpTrDateTo.Value.ToShortDateString & "' and session='" & GMod.Getsession(Now) & "' order by HatchDate"
            GMod.DataSetRet(sql, "drep")
            dg.DataSource = GMod.ds.Tables("drep")
        Else
            Dim sql1 As String
            sql1 = "Select Area,DMNo,DMDate, HatchDate,Code,CName,Chick_type,Rate,TotalChicks,Mortality,Hatchries,Remarks From AreaDMData where Area ='" & cmbArea.Text & "' and Chick_type ='" & cmbType.Text & "' and HatchDate between '" & DtpTrDateFrom.Value.ToShortDateString & "' and '" & DtpTrDateTo.Value.ToShortDateString & "' and session='" & GMod.Getsession(Now) & "' order by HatchDate"
            Dim r As New CrSupplyReport1
            GMod.DataSetRet(sql1, "drep1")
            dg.DataSource = GMod.ds.Tables("drep")
        End If
    End Sub
End Class