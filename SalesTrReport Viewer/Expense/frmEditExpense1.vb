Public Class frmExpenses1
    Dim sql As String
    Private Sub btnShow1_Click(sender As Object, e As EventArgs) Handles btnShow1.Click
        If ComboBox1.Text = "ALL AREA" Then
            sql = "select Area,ExpNo,ExpDate,ExpenseType,ExpenseAmount,Remarks,isEmailed AS isAuth ,isPosted from AreaExpenseData where session = '" & GMod.Getsession(Now) & "' order by areacode,id"
            GMod.DataSetRet(sql, "Exp_allArea")
            ' dg.DataSource = ds.Tables("Exp_allArea")
        End If

        If ComboBox1.Text = "SELECTED AREA" Then
            sql = "select Area,ExpNo,ExpDate,ExpenseType,ExpenseAmount,Remarks,isEmailed AS isAuth ,isPosted from AreaExpenseData where session = '" & GMod.Getsession(Now) & "' and AreaCode='" & txtAreaCode.Text & "'"
            GMod.DataSetRet(sql, "Exp_allArea")
            'dg.DataSource = ds.Tables("Exp_allArea")
        End If

        If ComboBox1.Text = "BY EXPENSE DATE" Then
            sql = "select Area,ExpNo,ExpDate,ExpenseType,ExpenseAmount,Remarks,isEmailed AS isAuth ,isPosted,id from AreaExpenseData where session = '" & GMod.Getsession(Now) & "' and AreaCode='" & txtAreaCode.Text & "'  and ExpDate between '" & DtpTrDate.Value.ToShortDateString & "' and '" & dtTo.Value.ToShortDateString & "' and isnull(isPosted,0) = 0 "
            GMod.DataSetRet(sql, "Exp_allArea")
            dg.DataSource = ds.Tables("Exp_allArea")

        End If

    End Sub
    Dim i As Integer
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        For i = 0 To dg.Rows.Count - 1
            If dg(0, i).Value = 1 Then
                sql = "Update AreaExpenseData Set isEmailed=1, AuthBy = '" & GMod.username & "' Where ExpNo= '" & dg(2, i).Value & "' and session='" & GMod.Getsession(Now) & "'"
                GMod.SqlExecuteNonQuery(sql)
            End If
        Next
        MessageBox.Show("Authorised Successfully")
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        'isnull(isPosted,0)=0
        For i = 0 To dg.Rows.Count - 1
            If dg(0, i).Value = 1 Then
                sql = "Update AreaExpenseData Set isEmailed=0, AuthBy = '" & GMod.username & "' Where ExpNo= '" & dg(2, i).Value & "' and session='" & GMod.Getsession(Now) & "' and isnull(isPosted,0)=0"
                GMod.SqlExecuteNonQuery(sql)
            End If
        Next
        MessageBox.Show("UnAuthorised Successfully")
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        CrystalReportViewer1.Visible = True
        If ComboBox1.Text = "BY EXPENSE DATE" Then

            If txtAreaCode.Text = "" Then
                MsgBox("Please selct area")
                Exit Sub
            End If
            sql = "select Area,ExpNo,ExpDate,ExpenseType,ExpenseAmount,Remarks,isEmailed AS isAuth ,isPosted,PassedAmount from AreaExpenseData where session = '" & GMod.Getsession(Now) & "' and AreaCode='" & txtAreaCode.Text & "'  and ExpDate between '" & DtpTrDate.Value.ToShortDateString & "' and '" & dtTo.Value.ToShortDateString & "'"
            GMod.DataSetRet(sql, "Exp_print")
            ' dg.DataSource = ds.Tables("Exp_allArea")

            'Sum(cast(ExpenseAmount as numeric(18,2))) exp1
            sql = "select Sum(cast(ExpenseAmount as numeric(18,2))) exp1 from AreaExpenseData where session = '" & GMod.Getsession(Now) & "' and AreaCode='" & txtAreaCode.Text & "'  and ExpDate between '" & DtpTrDate.Value.ToShortDateString & "' and '" & dtTo.Value.ToShortDateString & "'"
            GMod.DataSetRet(sql, "Exp_sum")
            Dim r As New CrExpreport

            r.SetDataSource(GMod.ds.Tables("Exp_print"))
            r.SetParameterValue("p", "Date From" & DtpTrDate.Text & " To " & dtTo.Text)
            r.SetParameterValue("p1", ds.Tables("Exp_sum").Rows(0)(0))
            CrystalReportViewer1.ReportSource = r


        End If
    End Sub

    Private Sub frmExpenseReport_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        sql = "select * from Area_Expenses_Master"
        GMod.DataSetRet(sql, "Area_Expenses_Master_edting")
        cmbExptype.DataSource = GMod.ds.Tables("Area_Expenses_Master_edting")
        cmbExptype.DisplayMember = "Expense_head"
    End Sub

    Private Sub dg_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dg.CellContentClick
        Try
            Dim i As Integer
            i = e.RowIndex
            lblexpno.Text = dg(2, i).Value.ToString
            cmbExptype.Text = dg(4, i).Value.ToString
            txtExpAmount.Text = dg(5, i).Value.ToString
            txtRemarks.Text = dg(6, i).Value.ToString
            lblid.Text = dg(9, i).Value.ToString
            Button2.Enabled = True
            Button3.Enabled = True
        Catch ex As Exception

        End Try
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        If cmbExptype.Text = "" Then
            MsgBox("Select Expense Type")
            Exit Sub
        End If

        If txtExpAmount.Text = "" Then
            MsgBox("Enter Expense Amount")
            Exit Sub
        End If

        If txtRemarks.Text = "" Then
            MsgBox("Enter remarks")
            Exit Sub
        End If

        sql = "update [AreaExpenseData] set ExpenseType='" & cmbExptype.Text & "',ExpenseAmount='" & txtExpAmount.Text & "', Remarks ='" & txtRemarks.Text & "' where id = '" & lblid.Text & "'"
        MsgBox(GMod.SqlExecuteNonQuery(sql))

        cmbExptype.Text = ""
        txtExpAmount.Text = ""
        txtRemarks.Text = ""

        lblexpno.Text = "-"
        lblid.Text = "-"
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Dim result As DialogResult = MessageBox.Show("Are you sure? want to delete", "Delete", MessageBoxButtons.YesNoCancel)
        If result = DialogResult.Cancel Then
            MessageBox.Show("Cancel pressed")
        ElseIf result = DialogResult.No Then
            MessageBox.Show("No pressed")
        ElseIf result = DialogResult.Yes Then
            ' MessageBox.Show("Yes pressed")
            sql = "delete from AreaExpenseData where id = '" & lblid.Text & "'"
            MsgBox(GMod.SqlExecuteNonQuery(sql))
        End If

        cmbExptype.Text = ""
        txtExpAmount.Text = ""
        txtRemarks.Text = ""

        lblexpno.Text = "-"
        lblid.Text = "-"
    End Sub
End Class