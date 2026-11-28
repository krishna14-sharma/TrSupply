Public Class frmHatchReportWihtBalance
    Dim sql, query As String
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
        Dim birdCategory As String = ""

        If cmbChickType.Text = "Broiler" OrElse cmbChickType.Text = "Broiler(M)" Then
            birdCategory = "'Broiler','Broiler(M)'"

        ElseIf cmbChickType.Text = "Layer" Then
            birdCategory = "'Layer'"
        Else
            birdCategory = "'Cockrel'"
        End If


        Try
            If CheckBox1.Checked = False Then
                'sql = "select Hatchery ,  Hatch_Date, Cust_Code, [Cust_Name],   Areaname as productname ,  QtyNet,Qty2Per , Rate, CircularRate, CircularRate- Rate as Diff, [Comprate], dr,cr from V_ScheduleRepo  where hatchery='" & cmbhatchery.Text & "' and hatch_date='" & dtHdatedate.Value.ToShortDateString & "' and productname in (" & birdCategory & ")"
                'GMod.DataSetRet(sql, "hatrep")

                query = "select Hatchery , convert(nvarchar(10), Hatch_DAte, 103) Hatch_Date, Cust_Code, [Cust_Name], Areaname,  QtyNet+Qty2Per Qty, Rate, CircularRate, CircularRate- Rate as Diff, [Comprate], dr,cr,Productname from V_ScheduleRepo where hatchery='" & cmbhatchery.Text & "' and hatch_date='" & dtHdatedate.Value.ToShortDateString & "' and productname in (" & birdCategory & ") order by Hatchery,Cust_Code"
                GMod.DataSetRet(query, "hatrepg")

            Else
                'sql = "select Hatchery ,  Hatch_Date, Cust_Code, [Cust_Name],   Areaname as productname ,  QtyNet,Qty2Per , Rate, CircularRate, CircularRate- Rate as Diff, [Comprate], dr,cr from V_ScheduleRepo  where hatch_date='" & dtHdatedate.Value.ToShortDateString & "' and productname in (" & birdCategory & ")"
                'GMod.DataSetRet(sql, "hatrep")

                query = "select Hatchery , convert(nvarchar(10), Hatch_DAte, 103) Hatch_Date, Cust_Code, [Cust_Name],  Areaname ,  QtyNet+Qty2Per Qty , Rate, CircularRate, CircularRate- Rate as Diff, [Comprate], dr,cr ,Productname from V_ScheduleRepo where hatch_date='" & dtHdatedate.Value.ToShortDateString & "' and productname in (" & birdCategory & ") order by Hatchery,Cust_Code"
                GMod.DataSetRet(query, "hatrepg")
            End If

            Dim cr As New CrRepSheduleDrCr
            cr.SetDataSource(GMod.ds.Tables("hatrep"))
            cr.SetParameterValue("hdate", dtHdatedate.Text)
            cr.SetParameterValue("ctype", cmbChickType.Text)
            CrystalReportViewer1.ReportSource = cr

            DataGridView1.DataSource = GMod.ds.Tables("hatrepg")
            For i As Integer = 0 To DataGridView1.Rows.Count - 1
                'Skip the last empty row
                If DataGridView1.Rows(i).IsNewRow Then Continue For
                If Val(DataGridView1.Rows(i).Cells("Cust_Code").Value.ToString().Length) > 0 Then
                    Try
                        sql = "select q.account_code,q.acname," _
                             & " DrAmt = case when  ((isnull(p.dramt,0) + q.odr) - (isnull(p.cramt,0) + q.ocr))  > 0 then  (isnull(p.dramt,0) + q.odr) - (isnull(p.cramt,0) + q.ocr) else 0 end, " _
                             & " CrAmt = case when  ((isnull(p.dramt,0) + q.odr) - (isnull(p.cramt,0) + q.ocr))  < 0 then  abs((isnull(p.dramt,0) + q.odr) - (isnull(p.cramt,0) + q.ocr)) else 0 end," _
                             & " q.group_name," _
                             & " isnull(p.dramt,0) + isnull(q.odr,0) d , isnull(p.cramt,0) + q.ocr c , isnull(q.odr,0) odr , q.ocr " _
                             & " from (" _
                             & " select isnull(sum(dramt),0) dramt ,isnull(sum(cramt),0) cramt,acc_head_code" _
                             & " from VENTRY_PHHA_" & GMod.Getsession(Now.ToString) & " " _
                             & " where vou_date<='" & Now.ToString & "' and Pay_mode<>'-' AND acc_head_code = '" & DataGridView1.Rows(i).Cells("Cust_Code").Value & "'" _
                             & " group by acc_head_code ) p " _
                             & " Right Join " _
                             & " ( select account_code,account_head_name acname ,group_name, isnull(opening_dr,0) odr  , " _
                             & " isnull(opening_cr,0) ocr from ACC_HEAD_PHHA_" & GMod.Getsession(Now.ToString) & "  where group_name not in (select GroupNameConcealed from GroupNameConcealed where Cmp_id ='" & GMod.Cmpid & "')  AND account_code='" & DataGridView1.Rows(i).Cells("Cust_Code").Value.ToString() & "') q " _
                             & " on p.acc_head_code=q.account_code  " _
                             & " where ((isnull(p.dramt,0) + q.odr) <> (isnull(p.cramt,0) + q.ocr)) "

                        GMod.DataSetRet(sql, "CUSTBAL")
                        'MsgBox(GMod.ds.Tables("CUSTBAL").Rows(0)("CrAmt"))
                        If GMod.ds.Tables("CUSTBAL").Rows.Count > 0 Then
                            DataGridView1.Rows(i).Cells("CR").Value = GMod.ds.Tables("CUSTBAL").Rows(0)("CrAmt")
                            DataGridView1.Rows(i).Cells("Dr").Value = GMod.ds.Tables("CUSTBAL").Rows(0)("DrAmt")
                        Else
                            DataGridView1.Rows(i).Cells("CR").Value = "0"
                            DataGridView1.Rows(i).Cells("Dr").Value = "0"
                        End If
                    Catch ex As Exception
                        DataGridView1.Rows(i).Cells("CR").Value = "0"
                        DataGridView1.Rows(i).Cells("Dr").Value = "0"
                    End Try

                End If
            Next
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub RadioButton1_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton1.CheckedChanged
        If RadioButton1.Checked = True Then
            CrystalReportViewer1.Visible = True
            DataGridView1.Visible = False

        End If
    End Sub

    Private Sub RadioButton2_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton2.CheckedChanged
        If RadioButton2.Checked = True Then
            CrystalReportViewer1.Visible = False
            DataGridView1.Visible = True

        End If
    End Sub
End Class