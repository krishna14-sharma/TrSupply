Public Class frmScheduleRateReport

    Private Sub frmScheduleRateReport_Load(sender As Object, e As EventArgs) Handles MyBase.Load

       

    End Sub
    Private Sub btnShow_Click_1(sender As Object, e As EventArgs) Handles btnShow.Click

        If CheckBox1.Checked = True Then

            Dim sql As String
            sql = "Select Hatch_Date,Area,ChickType,Rate From Chicks_Rate where state='S' and  ChickType ='" & cmbType.Text & "' and Hatch_Date ='" & DtpTrDateFrom.Value.ToLongDateString() & "' order by Hatch_Date"
            'Dim r As New CrScheduleRate
            'GMod.DataSetRet(sql, "drep")
            'r.SetDataSource(GMod.ds.Tables("drep"))
            'CrystalReportViewer1.ReportSource = r

        Else

            Dim sql1 As String
            sql1 = "Select Hatch_Date,State,ChickType,Rate From Chicks_Rate where NOT State='S' and ChickType ='" & cmbType.Text & "' and Hatch_Date ='" & DtpTrDateFrom.Value.ToLongDateString() & "' order by Hatch_Date"
            'Dim r As New CrScheduleRate
            'GMod.DataSetRet(sql1, "drep1")
            'r.SetDataSource(GMod.ds.Tables("drep1"))
            'CrystalReportViewer1.ReportSource = r

        End If

    End Sub
End Class