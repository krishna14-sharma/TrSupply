Public Class frmExpenseReport
    Dim sql As String
    Private Sub btnShow1_Click(sender As Object, e As EventArgs) Handles btnShow1.Click
        CrystalReportViewer1.Visible = False
        dg.Visible = True
        If ComboBox1.Text = "ALL AREA" Then
            sql = "select Area,ExpNo,ExpDate,ExpenseType,ExpenseAmount, ExpenseAmount as PassedAmount ,Remarks,isEmailed AS isAuth ,isPosted from AreaExpenseData where session = '" & GMod.Getsession(Now) & "'  order by areacode,id"
            GMod.DataSetRet(sql, "Exp_allAreapost1")
            dg.DataSource = ds.Tables("Exp_allAreapost1")
        End If

        If ComboBox1.Text = "SELECTED AREA" Then
            sql = "select Area,ExpNo,ExpDate,ExpenseType,ExpenseAmount, ExpenseAmount as PassedAmount,Remarks,isEmailed AS isAuth ,isPosted from AreaExpenseData where session = '" & GMod.Getsession(Now) & "' and AreaCode='" & txtAreaCode.Text & "'"
            GMod.DataSetRet(sql, "Exp_allAreapost2")
            dg.DataSource = ds.Tables("Exp_allAreapost2")
        End If

        If ComboBox1.Text = "BY EXPENSE DATE" Then
            ' sql = "select AreaCode,Area,ExpNo, convert(varchar, ExpDate, 3) ExpDate,ExpenseType,ExpenseAmount, ExpenseAmount as PassedAmount,Remarks,isEmailed AS isAuth ,isPosted from AreaExpenseData where session = '" & GMod.Getsession(Now) & "' and AreaCode='" & txtAreaCode.Text & "'  and ExpDate between '" & DtpTrDate.Value.ToShortDateString & "' and '" & dtTo.Value.ToShortDateString & "'"
            sql = "select AreaCode,Area,ExpNo, convert(varchar, ExpDate,103) ExpDate,ExpenseType,ExpenseAmount, PassedAmount = CASE PassedAmount When isnull(PassedAmount,0)  then PassedAmount else ExpenseAmount End  ,Remarks,isEmailed ,isPosted from AreaExpenseData where session = '" & GMod.Getsession(Now) & "' and AreaCode='" & txtAreaCode.Text & "'  and ExpDate between '" & DtpTrDate.Value.ToShortDateString & "' and '" & dtTo.Value.ToShortDateString & "'"

            GMod.DataSetRet(sql, "Exp_allAreapost3")
            dg.DataSource = ds.Tables("Exp_allAreapost3")

        End If

    End Sub
    Dim i As Integer
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        'Authrosied button
        For i = 0 To dg.Rows.Count - 1
            If dg(0, i).Value = 1 Then
                sql = "Update AreaExpenseData Set isEmailed=1, AuthBy = '" & GMod.username & "',PassedAmount='" & dg(7, i).Value & "' Where ExpNo= '" & dg(3, i).Value & "' and session='" & GMod.Getsession(Now) & "' and isnull(isEmailed,0)=0"
                GMod.SqlExecuteNonQuery(sql)
            End If
        Next
        MessageBox.Show("Authorised Successfully")
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        'Un authrised button
        'isnull(isPosted,0)=0
        For i = 0 To dg.Rows.Count - 1
            If dg(0, i).Value = 1 Then
                sql = "Update AreaExpenseData Set isEmailed=0, PassedAmount =null, AuthBy = '" & GMod.username & "' Where ExpNo= '" & dg(3, i).Value & "' and session='" & GMod.Getsession(Now) & "' and isnull(isPosted,0)=0"
                GMod.SqlExecuteNonQuery(sql)
            End If
        Next
        MessageBox.Show("UnAuthorised Successfully")
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        CrystalReportViewer1.Visible = True
        dg.Visible = False
        If ComboBox1.Text = "BY EXPENSE DATE" Then

            If txtAreaCode.Text = "" Then
                MsgBox("Please selct area")
                Exit Sub
            End If
            sql = "select AreaCode,Area,ExpNo,ExpDate,ExpenseType,ExpenseAmount,Remarks,isEmailed ,isPosted,PassedAmount from AreaExpenseData where session = '" & GMod.Getsession(Now) & "' and AreaCode='" & txtAreaCode.Text & "'  and ExpDate between '" & DtpTrDate.Value.ToShortDateString & "' and '" & dtTo.Value.ToShortDateString & "'  and isEmailed=1 order by ExpenseType,ExpDate"
            GMod.DataSetRet(sql, "Exp_print")
            ' dg.DataSource = ds.Tables("Exp_allArea")

            'Sum(cast(ExpenseAmount as numeric(18,2))) exp1
            sql = "select Sum(cast(ExpenseAmount as numeric(18,2))) exp1 from AreaExpenseData where session = '" & GMod.Getsession(Now) & "' and AreaCode='" & txtAreaCode.Text & "'  and ExpDate between '" & DtpTrDate.Value.ToShortDateString & "' and '" & dtTo.Value.ToShortDateString & "' and isEmailed=1"
            GMod.DataSetRet(sql, "Exp_sum")

            sql = "select Sum(cast(PassedAmount as numeric(18,2))) exp_passed from AreaExpenseData where session = '" & GMod.Getsession(Now) & "' and AreaCode='" & txtAreaCode.Text & "'  and ExpDate between '" & DtpTrDate.Value.ToShortDateString & "' and '" & dtTo.Value.ToShortDateString & "' and isEmailed=1"
            GMod.DataSetRet(sql, "exp_passed")

            Dim r As New CrExpreport

            r.SetDataSource(GMod.ds.Tables("Exp_print"))
            r.SetParameterValue("p", "Date From" & DtpTrDate.Text & " To " & dtTo.Text)
            r.SetParameterValue("p1", ds.Tables("Exp_sum").Rows(0)(0))
            r.SetParameterValue("p2", ds.Tables("exp_passed").Rows(0)(0))
            CrystalReportViewer1.ReportSource = r


        End If
    End Sub

    Private Sub frmExpenseReport_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        'select all button
        For i = 0 To dg.Rows.Count - 1
            dg(0, i).Value = 1
        Next
    End Sub
End Class