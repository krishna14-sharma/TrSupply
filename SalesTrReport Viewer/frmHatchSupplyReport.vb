Public Class frmHatchSupplyReport

    Private Sub frmHatchSupplyReport_Load(sender As Object, e As EventArgs) Handles MyBase.Load


    End Sub

    Private Sub btnShow_Click(sender As Object, e As EventArgs) Handles btnShow.Click

        If CheckBox1.Checked = False Then

            Dim sql As String
            sql = "Select Hatch_Date,HatcheryName,Delevery_Area_Name,VehicleNo,CName,Chick_type,qty,NoofBox From Area_Hatchery_Entry where  Hatch_Date between '" & Convert.ToDateTime(DtpTrDateFrom.Value.ToLongDateString()) & "' and '" & Convert.ToDateTime(DtpTrDateTo.Value.ToLongDateString()) & "' order by Hatch_Date"
            Dim r As New CrHatchSupplyReport
            GMod.DataSetRet(sql, "drep")
            r.SetDataSource(GMod.ds.Tables("drep"))
            CrystalReportViewer1.ReportSource = r

        Else

            Dim sql1 As String
            sql1 = "Select Hatch_Date,HatcheryName,Delevery_Area_Name,VehicleNo,CName,Chick_type, qty, NoofBox From Area_Hatchery_Entry where Chick_type ='" & cmbType.Text & "' and Hatch_Date between '" & Convert.ToDateTime(DtpTrDateFrom.Value.ToLongDateString()) & "' and '" & Convert.ToDateTime(DtpTrDateTo.Value.ToLongDateString()) & "' order by Hatch_Date"
            Dim r As New CrHatchSupplyReport
            GMod.DataSetRet(sql1, "drep1")
            r.SetDataSource(GMod.ds.Tables("drep1"))
            CrystalReportViewer1.ReportSource = r

        End If

    End Sub
End Class