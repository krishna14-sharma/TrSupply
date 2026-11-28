Public Class frmDemandEntryReport

    Private Sub frmDemandEntryReport_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        GMod.DataSetRet("select distinct Areaname from Area order by Areaname", "area")
        cmbArea.DataSource = GMod.ds.Tables("area")
        cmbArea.DisplayMember = "Areaname"

    End Sub

    Private Sub btnShow_Click(sender As Object, e As EventArgs) Handles btnShow.Click

        If CheckBox1.Checked = False Then

            Dim sql As String

            If CheckBoxAllArea.Checked = False Then
                sql = "select AreaCode, Area,DMNo DemandNo, HatchDate,Code,CName,Chick_type,TotalChicks DemandQty, Mortality Rate , Remarks from AreaDemandData where Area ='" & cmbArea.Text & "' and HatchDate between '" & DtpTrDateFrom.Value.ToShortDateString & "' and '" & DtpTrDateTo.Value.ToShortDateString() & "' order by HatchDate"
            Else
                sql = "select AreaCode, Area,DMNo DemandNo, HatchDate,Code,CName,Chick_type,TotalChicks DemandQty, Mortality Rate , Remarks from AreaDemandData where HatchDate between '" & DtpTrDateFrom.Value.ToShortDateString & "' and '" & DtpTrDateTo.Value.ToShortDateString() & "' order by HatchDate"
            End If

            ' Dim r As New CrDemandEntryReport
            GMod.DataSetRet(sql, "drep")
            '.SetDataSource(GMod.ds.Tables("drep"))
            DataGridView1.DataSource = GMod.ds.Tables("drep")
            'CrystalReportViewer1.ReportSource = r

        Else

            Dim sql1 As String
            sql1 = "select AreaCode, Area,DMNo DemandNo, HatchDate,Code,CName,Chick_type,TotalChicks DemandQty, Mortality Rate , Remarks from AreaDemandData where Area ='" & cmbArea.Text & "' and Chick_type ='" & cmbType.Text & "' and HatchDate between '" & DtpTrDateFrom.Value.ToLongDateString() & "' and '" & DtpTrDateTo.Value.ToLongDateString() & "' order by HatchDate"
            ' Dim r As New CrDemandEntryReport
            GMod.DataSetRet(sql1, "drep1")
            '.SetDataSource(GMod.ds.Tables("drep"))
            DataGridView1.DataSource = GMod.ds.Tables("drep1")
            'CrystalReportViewer1.ReportSource = r

        End If

    End Sub
End Class