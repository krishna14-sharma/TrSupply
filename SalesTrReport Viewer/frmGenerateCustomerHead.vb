Public Class frmGenerateCustomerHead
    Dim sql As String
    Dim Code As String
    Private Sub btnShow_Click(sender As Object, e As EventArgs) Handles btnShow.Click
        Dim sql As String = " select * from [AreaCustomer] where AreaCode = '" & txtAreaCode.Text & "' and isnull(isCreated,0)=0"
        GMod.DataSetRet(sql, "newarea_customer")
        DataGridView1.DataSource = ds.Tables("newarea_customer")
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ' MsgBox(DataGridView1(2, 0).Value)

        sql = "select pan_no,account_code ,account_head_name from ACC_HEAD_PHHA_" + GMod.Getsession(Now) + " where trim(pan_no) ='" & DataGridView1(7, 0).Value.ToUpper.Trim & "'"
        GMod.DataSetRet(sql, "checkpan")
        ' MsgBox(GMod.ds.Tables("checkpan").Rows(0)(0))
        If GMod.ds.Tables("checkpan").Rows.Count > 0 Then
            ' MsgBox("PAN Already exists...")

            Dim result As DialogResult = MessageBox.Show("PAN Already exists... of Code:-" + GMod.ds.Tables("checkpan").Rows(0)(1) + " Name:- " + GMod.ds.Tables("checkpan").Rows(0)(2), "PAN CHECK", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning)
            If result = DialogResult.Cancel Then
                Exit Sub
                Me.Close()
            ElseIf result = Windows.Forms.DialogResult.OK Then

            ElseIf result = DialogResult.Yes Then

            End If

        End If


        GMod.DataSetRet("select isnull(max(right(account_code,4))+1,1) from ACC_HEAD_PHHA_" + GMod.Getsession(Now) + " where left(account_code,2)='" & txtAreaCode.Text & "' and group_name='CUSTOMER'", "nxt")
        Format(GMod.ds.Tables("nxt").Rows(0)(0), "0000")
        Code = txtAreaCode.Text.ToUpper + "CU" + Format(GMod.ds.Tables("nxt").Rows(0)(0), "0000")
        MsgBox(Code)
        sql = "insert into  ACC_HEAD_PHHA_" + GMod.Getsession(Now) & "(cmp_id,account_code,account_head_name,group_name,sub_group_name,"
        sql += "account_type,opening_dr,opening_cr,credit_days,credit_limit,address,city,state,phone,pan_no,rate_of_interest,interest_rule_id,remark1,remark2,Area_code,remark3)"
        sql += " values('PHHA','" & Code & "',"
        sql += "'" & DataGridView1(2, 0).Value.ToUpper.Trim.Replace("'", "") & "','CUSTOMER','-','" & DataGridView1(9, 0).Value.ToUpper.Trim & "',"
        sql += Val("") & ",0,'-','-','" & DataGridView1(3, 0).Value.ToUpper.Trim.Replace("'", "") & "',"
        sql += "'" & DataGridView1(6, 0).Value.ToUpper.Trim & "','" & DataGridView1(5, 0).Value.ToUpper.Trim & "','" & DataGridView1(4, 0).Value.ToUpper.Trim & "','" & DataGridView1(7, 0).Value.ToString & "'," & Val("") & ",'"
        sql += GMod.username & "','-','" & DataGridView1(8, 0).Value.ToUpper.Trim & "','" & txtAreaCode.Text & "','-')"
        GMod.SqlExecuteNonQuery(sql)

        sql = "update AreaCustomer set isCreated = 1 where id = '" & DataGridView1(1, 0).Value & "'"
        GMod.SqlExecuteNonQuery(sql)

        MsgBox("Head Created")

        Me.Close()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim i As Integer
        Try
            For i = 0 To DataGridView1.Rows.Count - 1
                ' MsgBox(DataGridView1(0, i).Value)
                If DataGridView1(0, i).Value = True Then
                    sql = "delete from AreaCustomer  where id = '" & DataGridView1(1, i).Value & "'"
                    GMod.SqlExecuteNonQuery(sql)
                End If
            Next
            MsgBox("Head Deleted...")
            btnShow_Click(sender, e)
        Catch ex As Exception

        End Try
    End Sub
End Class