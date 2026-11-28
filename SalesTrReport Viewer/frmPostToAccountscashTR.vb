Public Class frmPostToAccountsCashTR


    Private Sub btnShow_Click(sender As Object, e As EventArgs) Handles btnShow.Click

        If ComboBox1.Text = "ALL AREA" Then
            Dim sql As String = "Select isAuth,Area,AreaCode,TRNo,convert(varchar,TrDate,103) TrDate,convert(varchar,HatchDate,103) HatchDate,convert(varchar,entrydate,103) entrydate,Code,CName, TrAmount,Bank_det,Pay_mode,bankdate,DD_No,Chick_type,Rate,Remarks,Pay_type from AreaTrData where isAuth=1 and isnull(isPosted,0)=0  and session='" & GMod.Getsession(Now) & "' and Pay_mode='CASH'  order by areacode, tridarea" 'Where TrDate='" & DtpTrDate.Text.ToString & "' "
            GMod.DataSetRet(sql, "allAreatrposting")
            dg.DataSource = ds.Tables("allArea")
        End If

        'SELECTED AREA
        'BY HATCH DATE

        If ComboBox1.Text = "SELECTED AREA" Then
            Dim sql As String = "Select isAuth,Area,AreaCode,TRNo,TrDate,HatchDate,entrydate,Code,CName, TrAmount,Bank_det,Pay_mode,bankdate,DD_No,Chick_type,Rate,Remarks,Pay_type from AreaTrData Where AreaCode='" & txtAreaCode.Text & "' and isAuth=1 and isnull(isPosted,0)=0 and session='" & GMod.Getsession(Now) & "'  and Pay_mode='CASH'  order by areacode, tridarea"
            GMod.DataSetRet(sql, "selectedAreatrposting")
            dg.DataSource = ds.Tables("selectedAreatrposting")
        End If

        If ComboBox1.Text = "BY HATCH DATE" Then
            Dim sql As String = "Select isAuth,Area,AreaCode,TRNo,TrDate,HatchDate,entrydate,Code,CName, TrAmount,Bank_det,Pay_mode,bankdate,DD_No,Chick_type,Rate,Remarks,Pay_type from AreaTrData Where HatchDate='" & DtpTrDate.Text.ToString & "' and isAuth=1 and isnull(isPosted,0) =0 and session='" & GMod.Getsession(Now) & "'  and Pay_mode='CASH'  order by areacode, tridarea"
            GMod.DataSetRet(sql, "hatchdatrposting")
            dg.DataSource = ds.Tables("hatchdatrposting")
        End If


    End Sub
    Dim i As Integer
    Dim sql, Narration, vou_date, narration1 As String
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        tablename = "VENTRY" & "_" & "PHHA" & "_" & GMod.Getsession(Now)
        'BY  #TR NO. 002# DT. 02/Apr/19# Cash#SHEETAL#ADVANCE PAYMENT
        Dim vouno, getvouno As Integer
        sql = "SELECT isnull(max(cast(vou_no as numeric(18,0))),0) + 1 FROM " & tablename & " where vou_type = '" & cmbVoucherType.Text & "'"
        GMod.DataSetRet(sql, "vnor")
        getvouno = CInt(ds.Tables("vnor").Rows(0)(0).ToString)
        Dim counter As Integer = 0

        Try
            For i = 0 To dg.Rows.Count - 1
                If dg(0, i).Value = 1 Then
                    'Genetraing Voucher No
                    ' GMod.VENTRY 
                    vouno = getvouno + counter
                    'Dim dd() As String
                    'dd = dg(7, i).Value.ToString().Split("/")
                    'vou_date = dd(1) & "/" & dd(0) & "/" & dd(2)

                    Narration = "By TR NO " & dg(4, i).Value & " Dt." & dg(5, i).Value & " # Ht Dt" & dg(6, i).Value & " # " & dg(11, i).Value & " # " & dg(12, i).Value & "#  Dt." & dg(13, i).Value & dg(14, i).Value & "#" & dg(15, i).Value

                    sql = "insert into " & tablename & "(Cmp_id, Uname, Entry_id, Vou_no, Vou_type, Vou_date, Acc_head_code, "
                    sql &= "Acc_head, dramt, cramt, Pay_mode, Cheque_no, Narration, Group_name) values("
                    sql &= "'PHHA',"
                    sql &= "'" & GMod.username & "',"
                    sql &= "'0',"
                    sql &= "'" & vouno & "',"
                    sql &= "'" & cmbVoucherType.Text & "',"
                    sql &= "'" & dtpPostingDate.Value.ToShortDateString & "',"
                    sql &= "'" & dg(8, i).Value & "',"
                    sql &= "'" & dg(9, i).Value & "',"
                    sql &= "'0',"
                    sql &= "'" & dg(10, i).Value & "',"
                    sql &= "'-',"
                    sql &= "'-',"
                    sql &= "'" & Narration & "',"
                    sql &= "'CUSTOMER')"
                    GMod.SqlExecuteNonQuery(sql)

                    sql = "Update AreaTrData Set isPosted=1 , vou_no= '" & vouno & "',vou_type = '" & cmbVoucherType.Text & "' Where TrNo= '" & dg(4, i).Value & "'"
                    GMod.SqlExecuteNonQuery(sql)
                    Narration = ""

                End If
            Next

            sql = "insert into " & tablename & "(Cmp_id, Uname, Entry_id, Vou_no, Vou_type, Vou_date, Acc_head_code, "
            sql &= "Acc_head, cramt, dramt, Pay_mode, Cheque_no, Narration, Group_name) values("
            sql &= "'PHHA',"
            sql &= "'" & GMod.username & "',"
            sql &= "'0',"
            sql &= "'" & vouno & "',"
            sql &= "'" & cmbVoucherType.Text & "',"
            sql &= "'" & dtpPostingDate.Value.ToShortDateString & "',"
            sql &= "'" & cmbBankCode.Text & "',"
            sql &= "'" & cmbbankHead.Text & "',"
            sql &= "'0',"
            sql &= "'" & cr & "',"
            sql &= "'-',"
            sql &= "'-',"
            sql &= "'" & narration1 & "',"
            sql &= "'-')"
            GMod.SqlExecuteNonQuery(sql)

            MessageBox.Show(vouno)
            counter = counter + 1
            cr = 0
            narration1 = ""
            Label5.Text = cr.ToString
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
        btnShow_Click(sender, e)
        vouno = 0
        counter = 0
        getvouno = 0
        MessageBox.Show("Posted to Accounts Successfully ")
    End Sub
    Dim tablename, vouno As String
    Dim headtable As String

    Private Sub frmPostToAccounts_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        tablename = "VENTRY" & "_" & "PHHA" & "_" & GMod.Getsession(Now)
        sql = "select vtype from Vtype where cmp_id='PHHA'  and (vtype like '%BANK TRANS%'  or  vtype like '%RECEIPT%' or  vtype like '%FRECEIPT%') and vtype not like 'sale CR'  and session = '" & GMod.Getsession(Now) & "'"
        GMod.DataSetRet(sql, "CRVT")
        cmbVoucherType.DataSource = GMod.ds.Tables("CRVT")
        cmbVoucherType.DisplayMember = "vtype"

        headtable = "ACC_HEAD" & "_" & "PHHA" & "_" & GMod.Getsession(Now)

        sql = " select * from " & headtable & " where cmp_id='PHHA' and group_name='BANK' and credit_days = 9 "
        GMod.DataSetRet(sql, "aclistcr")

        cmbBankCode.DataSource = GMod.ds.Tables("aclistcr")
        cmbBankCode.DisplayMember = "account_code"

        cmbbankHead.DataSource = GMod.ds.Tables("aclistcr")
        cmbbankHead.DisplayMember = "account_head_name"


    End Sub
    Private Sub RadioButton1_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton1.CheckedChanged
        If RadioButton1.Checked = True Then
            CrystalReportViewer1.BringToFront()
        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If ComboBox1.Text = "ALL AREA" Then
            Dim sql As String = "Select isAuth,Area,AreaCode,TRNo,convert(varchar,TrDate,103) TrDate,convert(varchar,HatchDate,103) HatchDate,convert(varchar,entrydate,103) entrydate,Code,CName, TrAmount,Bank_det,Pay_mode,bankdate,DD_No,Chick_type,Rate,Remarks,Pay_type from AreaTrData where isAuth=1 and isnull(isPosted,0)=0 and Pay_mode='CASH' order by tridarea" 'Where TrDate='" & DtpTrDate.Text.ToString & "' "
            GMod.DataSetRet(sql, "allArea")
            Dim cr As New CrAreaWiseTrReport
            cr.SetDataSource(ds.Tables("allArea"))
            CrystalReportViewer1.ReportSource = cr
        End If

        'SELECTED AREA
        'BY HATCH DATE

        If ComboBox1.Text = "SELECTED AREA" Then
            Dim sql As String = "Select isAuth,Area,AreaCode,TRNo,TrDate,HatchDate,entrydate,Code,CName, TrAmount,Bank_det,Pay_mode,bankdate,DD_No,Chick_type,Rate,Remarks,Pay_type from AreaTrData Where AreaCode='" & txtAreaCode.Text & "' and isAuth=1 and isnull(isPosted,0)=0 and Pay_mode='CASH' order by tridarea"
            GMod.DataSetRet(sql, "allArea")
            Dim cr As New CrAreaWiseTrReport
            cr.SetDataSource(ds.Tables("allArea"))
            CrystalReportViewer1.ReportSource = cr
        End If

        If ComboBox1.Text = "BY HATCH DATE" Then
            Dim sql As String = "Select isAuth,Area,AreaCode,TRNo,TrDate,HatchDate,entrydate,Code,CName, TrAmount,Bank_det,Pay_mode,bankdate,DD_No,Chick_type,Rate,Remarks,Pay_type from AreaTrData Where HatchDate='" & DtpTrDate.Text.ToString & "' and isAuth=1 and isnull(isPosted,0) =0 and Pay_mode='CASH' order by tridarea"
            GMod.DataSetRet(sql, "allArea")
            Dim cr As New CrAreaWiseTrReport
            cr.SetDataSource(ds.Tables("allArea"))
            CrystalReportViewer1.ReportSource = cr
        End If

        'AREA AND HATCH DATE

        If ComboBox1.Text = "AREA AND HATCH DATE" Then
            Dim sql As String = "Select isAuth,Area,AreaCode,TRNo,TrDate,HatchDate,entrydate,Code,CName, TrAmount,Bank_det,Pay_mode,bankdate,DD_No,Chick_type,Rate,Remarks,Pay_type from AreaTrData Where HatchDate='" & DtpTrDate.Text.ToString & "' and isAuth=1 and isnull(isPosted,0) =0 AND AreaCode='" & txtAreaCode.Text & "' order by tridarea"
            GMod.DataSetRet(sql, "hatchdatrposting")
            ' dg.DataSource = ds.Tables("hatchdatrposting")
            Dim cr As New CrAreaWiseTrReport
            cr.SetDataSource(ds.Tables("allArea"))
            CrystalReportViewer1.ReportSource = cr
        End If
    End Sub
    Dim cr As Double = 0

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        narration1 = ""
        cr = 0
        Try
            For i = 0 To dg.Rows.Count - 1
                If dg(0, i).Value = 1 Then
                    narration1 = narration1 & "By TR NO " & dg(4, i).Value & " Dt." & dg(5, i).Value & " # Ht Dt" & dg(6, i).Value & " # " & dg(11, i).Value & " # " & dg(12, i).Value & "#  Dt." & dg(13, i).Value & dg(14, i).Value & "#" & dg(15, i).Value
                    cr = cr + Val(dg(10, i).Value.ToString)
                    Label5.Text = cr.ToString
                End If
            Next
        Catch ex As Exception

        End Try
        Button4.Enabled = True
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Dim vouno As Integer = 0
        Try
            Using conn As New SqlClient.SqlConnection(GMod.Connstr)

                conn.Open()

                Using tran As SqlClient.SqlTransaction = conn.BeginTransaction()

                    Dim tablename As String = "VENTRY_PHHA_" & GMod.Getsession(Now)
                    Dim hasData As Boolean = False

                    '=============================
                    ' GET NEXT VOUCHER NO
                    '=============================
                    Dim sql As String =
                        "SELECT ISNULL(MAX(CAST(vou_no AS NUMERIC(18,0))),0)+1 " &
                        "FROM " & tablename & " WITH (UPDLOCK,HOLDLOCK) " &
                        "WHERE vou_type=@vou_type"

                    Using cmdVou As New SqlClient.SqlCommand(sql, conn, tran)
                        cmdVou.Parameters.AddWithValue("@vou_type", cmbVoucherType.Text)
                        Dim obj = cmdVou.ExecuteScalar()
                        If obj IsNot Nothing AndAlso obj IsNot DBNull.Value Then
                            vouno = Convert.ToInt32(obj)
                        Else
                            vouno = 1
                        End If
                    End Using
                    '=============================
                    ' LOOP GRID
                    '=============================
                    For i As Integer = 0 To dg.Rows.Count - 1

                        If dg.Rows(i).Cells(0).Value IsNot Nothing AndAlso
                           Convert.ToInt32(dg.Rows(i).Cells(0).Value) = 1 Then

                            hasData = True

                            Dim trNo As String = If(dg.Rows(i).Cells(4).Value, "").ToString()
                            Dim trDate As String = If(dg.Rows(i).Cells(5).Value, "").ToString()
                            Dim htDate As String = If(dg.Rows(i).Cells(6).Value, "").ToString()
                            Dim accCode As String = If(dg.Rows(i).Cells(8).Value, "").ToString()
                            Dim accHead As String = If(dg.Rows(i).Cells(9).Value, "").ToString()

                            Dim crAmt As Decimal = 0
                            If dg.Rows(i).Cells(10).Value IsNot Nothing AndAlso
                               dg.Rows(i).Cells(10).Value.ToString() <> "" Then
                                Decimal.TryParse(dg.Rows(i).Cells(10).Value.ToString(), crAmt)
                            End If


                            Dim val11 As String = If(dg.Rows(i).Cells(11).Value, "").ToString()
                            Dim val12 As String = If(dg.Rows(i).Cells(12).Value, "").ToString()
                            Dim val13 As String = If(dg.Rows(i).Cells(13).Value, "").ToString()
                            Dim val14 As String = If(dg.Rows(i).Cells(14).Value, "").ToString()
                            Dim val15 As String = If(dg.Rows(i).Cells(15).Value, "").ToString()

                            Dim narration As String =
                                "By TR NO " & trNo &
                                " Dt." & trDate &
                                " # Ht Dt " & htDate &
                                " # " & val11 &
                                " # " & val12 &
                                " # Dt." & val13 &
                                " " & val14 &
                                " # " & val15

                            '=============================
                            ' INSERT CUSTOMER ENTRY
                            '=============================
                            sql = "INSERT INTO " & tablename &
                                  "(Cmp_id,Uname,Entry_id,Vou_no,Vou_type,Vou_date," &
                                  "Acc_head_code,Acc_head,dramt,cramt,Pay_mode,Cheque_no,Narration,Group_name) " &
                                  "VALUES " &
                                  "(@Cmp_id,@Uname,@Entry_id,@Vou_no,@Vou_type,@Vou_date," &
                                  "@Acc_head_code,@Acc_head,@dramt,@cramt,@Pay_mode,@Cheque_no,@Narration,@Group_name)"

                            Using cmdInsert As New SqlClient.SqlCommand(sql, conn, tran)

                                cmdInsert.Parameters.AddWithValue("@Cmp_id", "PHHA")
                                cmdInsert.Parameters.AddWithValue("@Uname", GMod.username)
                                cmdInsert.Parameters.AddWithValue("@Entry_id", 0)
                                cmdInsert.Parameters.AddWithValue("@Vou_no", vouno)
                                cmdInsert.Parameters.AddWithValue("@Vou_type", cmbVoucherType.Text)
                                cmdInsert.Parameters.AddWithValue("@Vou_date", dtpPostingDate.Value.Date)
                                cmdInsert.Parameters.AddWithValue("@Acc_head_code", accCode)
                                cmdInsert.Parameters.AddWithValue("@Acc_head", accHead)
                                cmdInsert.Parameters.AddWithValue("@dramt", 0)
                                cmdInsert.Parameters.AddWithValue("@cramt", crAmt)
                                cmdInsert.Parameters.AddWithValue("@Pay_mode", "-")
                                cmdInsert.Parameters.AddWithValue("@Cheque_no", "-")
                                cmdInsert.Parameters.AddWithValue("@Narration", narration)
                                cmdInsert.Parameters.AddWithValue("@Group_name", "CUSTOMER")
                                cmdInsert.ExecuteNonQuery()

                            End Using

                            '=============================
                            ' UPDATE AREATRDATA
                            '=============================
                            sql = "UPDATE AreaTrData SET " & "isPosted=1," & "vou_no=@vou_no," & "vou_type=@vou_type " & "WHERE TrNo=@TrNo"
                            Using cmdUpdate As New SqlClient.SqlCommand(sql, conn, tran)
                                cmdUpdate.Parameters.AddWithValue("@vou_no", vouno)
                                cmdUpdate.Parameters.AddWithValue("@vou_type", cmbVoucherType.Text)
                                cmdUpdate.Parameters.AddWithValue("@TrNo", trNo)
                                cmdUpdate.ExecuteNonQuery()
                            End Using
                        End If
                    Next
                    '=============================
                    ' BANK ENTRY
                    '=============================
                    If hasData Then
                        sql = "INSERT INTO " & tablename &
                              "(Cmp_id,Uname,Entry_id,Vou_no,Vou_type,Vou_date," &
                              "Acc_head_code,Acc_head,cramt,dramt,Pay_mode,Cheque_no,Narration,Group_name) " &
                              "VALUES " &
                              "(@Cmp_id,@Uname,@Entry_id,@Vou_no,@Vou_type,@Vou_date," &
                              "@Acc_head_code,@Acc_head,@cramt,@dramt,@Pay_mode,@Cheque_no,@Narration,@Group_name)"

                        Using cmdBank As New SqlClient.SqlCommand(sql, conn, tran)
                            cmdBank.Parameters.AddWithValue("@Cmp_id", "PHHA")
                            cmdBank.Parameters.AddWithValue("@Uname", GMod.username)
                            cmdBank.Parameters.AddWithValue("@Entry_id", 0)
                            cmdBank.Parameters.AddWithValue("@Vou_no", vouno)
                            cmdBank.Parameters.AddWithValue("@Vou_type", cmbVoucherType.Text)
                            cmdBank.Parameters.AddWithValue("@Vou_date", dtpPostingDate.Value.Date)
                            cmdBank.Parameters.AddWithValue("@Acc_head_code", cmbBankCode.Text)
                            cmdBank.Parameters.AddWithValue("@Acc_head", cmbbankHead.Text)
                            cmdBank.Parameters.AddWithValue("@cramt", 0)
                            cmdBank.Parameters.AddWithValue("@dramt", cr)
                            cmdBank.Parameters.AddWithValue("@Pay_mode", "-")
                            cmdBank.Parameters.AddWithValue("@Cheque_no", "-")
                            cmdBank.Parameters.AddWithValue("@Narration", narration1)
                            cmdBank.Parameters.AddWithValue("@Group_name", "BANK")
                            cmdBank.ExecuteNonQuery()
                        End Using
                    End If
                    tran.Commit()
                End Using
            End Using
            MessageBox.Show("Posted Successfully. Voucher No : " & vouno)
            cr = 0
            vouno = 0
            narration1 = ""
            Label5.Text = "0"
        Catch ex As Exception
            MessageBox.Show(
                "Error : " & ex.Message &
                vbCrLf & vbCrLf &
                ex.StackTrace,
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)
        End Try
        Button4.Enabled = False
        btnShow_Click(sender, e)
    End Sub
End Class