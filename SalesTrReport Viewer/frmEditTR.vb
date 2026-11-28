Public Class frmEditTR

    Private Sub btnShow1_Click(sender As Object, e As EventArgs) Handles btnShow1.Click
        If ComboBox1.Text = "ALL AREA" Then
            Dim sql As String = "Select isAuth,Area,AreaCode,TRNo,TrDate,HatchDate,entrydate,Code,CName, TrAmount,Bank_det,Pay_mode,bankdate,DD_No,Chick_type,Rate,Remarks,Pay_type,id from AreaTrData where session='" & GMod.Getsession(Now) & "' and isnull(isposted,0)=0" 'Where TrDate='" & DtpTrDate.Text.ToString & "' "
            GMod.DataSetRet(sql, "allAreaeditdatatr")
            dg.DataSource = ds.Tables("allAreaeditdatatr")
        End If

        'SELECTED AREA
        'BY HATCH DATE

        If ComboBox1.Text = "SELECTED AREA" Then
            Dim sql As String = "Select isAuth,Area,AreaCode,TRNo,TrDate,HatchDate,entrydate,Code,CName, TrAmount,Bank_det,Pay_mode,bankdate,DD_No,Chick_type,Rate,Remarks,Pay_type,id from AreaTrData Where AreaCode='" & txtAreaCode.Text & "' and session='" & GMod.Getsession(Now) & "' and isnull(isposted,0)=0"
            GMod.DataSetRet(sql, "selectedAreaeditdatatr")
            dg.DataSource = ds.Tables("selectedAreaeditdatatr")
        End If

        If ComboBox1.Text = "BY HATCH DATE" Then
            Dim sql As String = "Select isAuth,Area,AreaCode,TRNo,TrDate,HatchDate,entrydate,Code,CName, TrAmount,Bank_det,Pay_mode,bankdate,DD_No,Chick_type,Rate,Remarks,Pay_type,id from AreaTrData Where HatchDate='" & DtpTrDate.Text.ToString & "' and session='" & GMod.Getsession(Now) & "' and isnull(isposted,0)=0"
            GMod.DataSetRet(sql, "hdateeitdatatr")
            dg.DataSource = ds.Tables("hdateeitdatatr")
        End If
        Button3.Enabled = False
        Button2.Enabled = False
        fillCustomer()
    End Sub

    Private Sub dg_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dg.CellContentClick

    End Sub

    Private Sub dg_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dg.CellDoubleClick
        Try
            Dim i As Integer
            i = e.RowIndex
            lblTrno.Text = dg(4, i).Value.ToString
            dtTrDate.Value = CDate(dg(5, i).Value.ToString)
            dtHatchDate.Value = CDate(dg(6, i).Value.ToString)
            cmbCode.Text = dg(8, i).Value.ToString
            txtTrAmount.Text = dg(10, i).Value.ToString
            txtBankDet.Text = dg(11, i).Value.ToString
            cmbPayMode.Text = dg(12, i).Value.ToString
            dtBankDate.Value = CDate(dg(13, i).Value.ToString)
            txtDDNo.Text = dg(14, i).Value.ToString
            cmbChicksType.Text = dg(15, i).Value.ToString
            txtRate.Text = dg(16, i).Value.ToString
            txtRemarks.Text = dg(17, i).Value.ToString
            cmbPaytype.Text = dg(18, i).Value.ToString
            lblID.Text = dg(19, i).Value.ToString
            Button2.Enabled = True
            Button3.Enabled = True
            'MsgBox(DtpTrDate.Value.ToShortDateString)
            'cmbCode.Text = dg(5, i).Value.ToString
        Catch ex As Exception
            MsgBox(ex.Message.ToString)
        End Try
       
    End Sub

    Private Sub frmEditTR_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        fillCustomer()
        Button2.Enabled = False
        Button3.Enabled = False
    End Sub
    Dim sql, headtable As String

    Public Sub fillCustomer()
        headtable = "ACC_HEAD" & "_" & "PHHA" & "_" & GMod.Getsession(Now)

        sql = " select * from " & headtable & " where cmp_id='PHHA' and group_name='CUSTOMER' "
        ' and  left(account_code,2) ='" & txtAreaCode.Text & "'"
        GMod.DataSetRet(sql, "aclistcr")

        cmbCode.DataSource = GMod.ds.Tables("aclistcr")
        cmbCode.DisplayMember = "account_code"

        cmbCustomer.DataSource = GMod.ds.Tables("aclistcr")
        cmbCustomer.DisplayMember = "account_head_name"
    End Sub

    Private Sub txtAreaCode_TextChanged(sender As Object, e As EventArgs) Handles txtAreaCode.TextChanged

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Try
            If txtTrAmount.Text = "" Then
                MessageBox.Show("Please Select a TR")
                Exit Sub
            End If

            If txtRate.Text = "" Then
                MessageBox.Show("Please Select a TR")
                Exit Sub
            End If

            sql = "update [dbo].[AreaTrData] set "
            sql &= "HatchDate='" & dtHatchDate.Value.ToShortDateString & "',"
            sql &= "TrDate='" & dtTrDate.Value.ToShortDateString & "',"
            sql &= "Code='" & cmbCode.Text & "',"
            sql &= "CName='" & cmbCustomer.Text & "',"
            sql &= "Pay_mode='" & cmbPayMode.Text & "',"
            sql &= "DD_No='" & txtDDNo.Text & "',"

            sql &= "Bank_det='" & txtBankDet.Text & "',"
            sql &= "Pay_type='" & cmbPaytype.Text & "',"
            sql &= "Chick_type='" & cmbChicksType.Text & "',"
            sql &= "Rate='" & Val(txtRate.Text) & "',"

            sql &= "TrAmount='" & Val(txtTrAmount.Text) & "',"
            sql &= "Remarks='" & txtRemarks.Text & "',"
            sql &= "bankdate='" & dtBankDate.Value.ToShortDateString & "' "
            sql &= "where id='" & lblID.Text & "' "
            Button2.Enabled = False
            MessageBox.Show(GMod.SqlExecuteNonQuery(sql))

            txtDDNo.Text = ""
            txtTrAmount.Text = ""
            txtRate.Text = ""
            txtRemarks.Text = ""
            txtDDNo.Text = ""
            lblID.Text = "0"

        Catch ex As Exception

        End Try
    End Sub
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Try
            If txtTrAmount.Text = "" Then
                MessageBox.Show("Please Select a TR")
                Exit Sub
            End If

            If txtRate.Text = "" Then
                MessageBox.Show("Please Select a TR")
                Exit Sub
            End If

            sql = "update [dbo].[AreaTrData] set "
            sql &= "HatchDate='" & dtHatchDate.Value.ToShortDateString & "',"
            sql &= "TrDate='" & dtTrDate.Value.ToShortDateString & "',"
            sql &= "Code='CANCELLED',"
            sql &= "CName='CANCELLED',"
            sql &= "Pay_mode='-',"
            sql &= "DD_No='CANCELLED',"

            sql &= "Bank_det='CANCELLED',"
            sql &= "Pay_type='CANCELLED',"
            sql &= "Chick_type='CANCELLED',"
            sql &= "Rate='0',"

            sql &= "TrAmount='0',"
            sql &= "Remarks='CANCELLED BY HEAD OFFICE',"
            sql &= "bankdate='" & dtBankDate.Value.ToShortDateString & "' "
            sql &= "where id='" & lblID.Text & "' "
            Button3.Enabled = False
            Button2.Enabled = False
            MessageBox.Show(GMod.SqlExecuteNonQuery(sql))

            txtDDNo.Text = ""
            txtTrAmount.Text = ""
            txtRate.Text = ""
            txtRemarks.Text = ""
            txtDDNo.Text = ""


        Catch ex As Exception

        End Try
    End Sub
End Class