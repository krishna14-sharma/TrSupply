Public Class frmHatchReport
    Dim sql As String
    Private Sub frmHatchReport_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        sql = "select distinct Chick_type from AreaDemandData order by Chick_type"
        GMod.DataSetRet(Sql, "prd1")

        cmbChickType.DataSource = GMod.ds.Tables("prd1")
        cmbChickType.DisplayMember = "Chick_type"
        'cmbcode.DataSource = GMod.ds.Tables("areafillhead")
        'cmbcode.DisplayMember = "prefix"


        'FILLING HATCHERYIES
        sql = "select Hatcheryies from Hatcheries where active=1"
        GMod.DataSetRet(Sql, "Hatcheryies")

        cmbhatchery.DataSource = GMod.ds.Tables("Hatcheryies")
        cmbhatchery.DisplayMember = "Hatcheryies"

    End Sub

    Private Sub btsave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btsave.Click
        Try

        
        If CheckBox1.Checked = False Then
            If cmbChickType.Text = "Broiler" Then
                sql = "select * from V_ScheduleRepo  where hatchery='" & cmbhatchery.Text & "' and hatch_date='" & dtHdatedate.Value.ToShortDateString & "' and productname in ('Broiler','Broiler(M)')"
            ElseIf cmbChickType.Text = "Broiler(M)" Then
                sql = "select * from V_ScheduleRepo  where hatchery='" & cmbhatchery.Text & "' and hatch_date='" & dtHdatedate.Value.ToShortDateString & "' and productname in ('Broiler','Broiler(M)')"
            ElseIf cmbChickType.Text = "Broiler(M )" Then
                sql = "select * from V_ScheduleRepo  where hatchery='" & cmbhatchery.Text & "' and hatch_date='" & dtHdatedate.Value.ToShortDateString & "' and productname in ('Broiler','Broiler(M)')"
            ElseIf cmbChickType.Text = "Layer" Then
                sql = "select * from V_ScheduleRepo  where hatchery='" & cmbhatchery.Text & "' and hatch_date='" & dtHdatedate.Value.ToShortDateString & "' and productname='" & cmbChickType.Text & "'"
            Else
                sql = "select * from V_ScheduleRepo  where hatchery='" & cmbhatchery.Text & "' and hatch_date='" & dtHdatedate.Value.ToShortDateString & "' and productname='" & cmbChickType.Text & "'"
            End If
            GMod.DataSetRet(sql, "hatrep")
        Else


            If cmbChickType.Text = "Broiler" Then
                sql = "select * from V_ScheduleRepo  where  hatch_date='" & dtHdatedate.Value.ToShortDateString & "' and productname in ('Broiler','Broiler(M)')"
            ElseIf cmbChickType.Text = "Broiler(M)" Then
                sql = "select * from V_ScheduleRepo  where  hatch_date='" & dtHdatedate.Value.ToShortDateString & "' and productname in ('Broiler','Broiler(M)')"
            ElseIf cmbChickType.Text = "Broiler(M )" Then
                sql = "select * from V_ScheduleRepo  where  hatch_date='" & dtHdatedate.Value.ToShortDateString & "' and productname in ('Broiler','Broiler(M)')"
            ElseIf cmbChickType.Text = "Layer" Then
                sql = "select * from V_ScheduleRepo  where  hatch_date='" & dtHdatedate.Value.ToShortDateString & "' and productname='" & cmbChickType.Text & "'"
            Else
                sql = "select * from V_ScheduleRepo  where  hatch_date='" & dtHdatedate.Value.ToShortDateString & "' and productname='" & cmbChickType.Text & "'"
            End If
            GMod.DataSetRet(sql, "hatrep")
            ' sql = "select * from V_ScheduleRepo  where hatch_date='" & dtHdatedate.Value.ToShortDateString & "' and productname='" & cmbChickType.Text & "'"
            'GMod.DataSetRet(sql, "hatrep")


        End If
        Dim cr As New CrRepSchedule
        cr.SetDataSource(GMod.ds.Tables("hatrep"))
        cr.SetParameterValue("hdate", dtHdatedate.Text)
        cr.SetParameterValue("ctype", cmbChickType.Text)
        cr.SetParameterValue("Note", txtNote.Text)
            CrystalReportViewer1.ReportSource = cr

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
End Class