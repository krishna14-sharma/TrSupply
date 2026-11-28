Imports System.Data.SqlClient
Public Class frmDMPosting
    Dim sql As String
    Private Sub btnShow_Click(sender As Object, e As EventArgs) Handles btnShow.Click
        Try

            If ComboBox1.Text = "ALL AREA" Then
                sql = "Select Area,DMNo, DMDate, convert(varchar,HatchDate,103) HatchDate,Code,CName,Chick_type,Rate,TotalChicks,Mortality,Hatchries,Remarks,isAuth,HatchDate From AreaDMData where isAuth=1 and isnull(isPosted,0)=0 and Chick_type='" & cmbChicksType.Text & "' and session='" & GMod.Getsession(Now) & "' order by dmidarea"
                GMod.DataSetRet(sql, "allArea")
                dg.DataSource = ds.Tables("allAreaDmposting")
            End If

            'SELECTED AREA
            'BY HATCH DATE

            If ComboBox1.Text = "SELECTED AREA" Then
                sql = "Select Area,DMNo, DMDate, convert(varchar,HatchDate,103) HatchDate,Code,CName,Chick_type,Rate,TotalChicks,Mortality,Hatchries,Remarks,isAuth,HatchDate From AreaDMData where isAuth=1 and isnull(isPosted,0)=0  and AreaCode = '" & txtAreaCode.Text & "' and Chick_type='" & cmbChicksType.Text & "' and session='" & GMod.Getsession(Now) & "' order by dmidarea"
                GMod.DataSetRet(sql, "selectedAreaDmposting")
                dg.DataSource = ds.Tables("selectedAreaDmposting")
            End If

            If ComboBox1.Text = "BY HATCH DATE" Then
                sql = "Select Area,DMNo, DMDate, convert(varchar,HatchDate,103) HatchDate,Code,CName,Chick_type,Rate,TotalChicks,"
                sql &= " Mortality,Hatchries,Remarks,isAuth,HatchDate From AreaDMData where isAuth=1 and isnull(isPosted,0)=0 "
                sql &= " and HatchDate between '" & DtpTrDate.Value.ToShortDateString & "' and '" & dthdate.Value.ToShortDateString & "' and "
                sql &= "  Chick_type='" & cmbChicksType.Text & "' and session='" & GMod.Getsession(Now) & "' and Hatchries = '" & CmbHatchries.Text & "' order by dmidarea"
                GMod.DataSetRet(sql, "hdateDmposting")
                dg.DataSource = ds.Tables("hdateDmposting")
            End If


            If ComboBox1.Text = "SELECT AREA AND HATCH DATE" Then
                sql = "Select Area,DMNo, DMDate, convert(varchar,HatchDate,103) HatchDate,Code,CName,Chick_type,Rate,"
                sql &= " TotalChicks,Mortality,Hatchries,Remarks,isAuth,HatchDate From AreaDMData where isAuth=1 and "
                sql &= " isnull(isPosted,0)=0 and HatchDate between '" & DtpTrDate.Value.ToShortDateString & "' and '" & dthdate.Value.ToShortDateString & "' "
                sql &= " and Chick_type='" & cmbChicksType.Text & "' and AreaCode = '" & txtAreaCode.Text & "' and session='" & GMod.Getsession(Now) & "' and Hatchries = '" & CmbHatchries.Text & "' order by dmidarea"
                GMod.DataSetRet(sql, "areahdateDmposting")
                dg.DataSource = ds.Tables("areahdateDmposting")

            End If

        Catch ex As Exception

        End Try
    End Sub
    Dim tablename As String
    Dim headtable As String

    Private Sub frmDMPosting_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        Try
            GMod.SqlConn.Close()
        Catch ex As Exception
            MessageBox.Show("Connection open errpo")
        End Try
    End Sub
    Private Sub frmDMPosting_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Try
            GMod.SqlConn.Open()
        Catch ex As Exception
            MessageBox.Show("Connection open errpo")
        End Try


        Try
            sql = "select distinct Hatchries from AreaDMData where session='" & GMod.Getsession(Now) & "'"
            GMod.DataSetRet(sql, "Hatchries")
            CmbHatchries.DataSource = ds.Tables("Hatchries")
            CmbHatchries.DisplayMember = "Hatchries"
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try


        tablename = "VENTRY" & "_" & "PHHA" & "_" & GMod.Getsession(Now)
        sql = "select vtype from Vtype where cmp_id='PHHA'  and session='" & GMod.Getsession(Now) & "' and vtype like '%SALE%'"
        GMod.DataSetRet(sql, "CRVT")
        cmbVoucherType.DataSource = GMod.ds.Tables("CRVT")
        cmbVoucherType.DisplayMember = "vtype"
        headtable = "ACC_HEAD" & "_" & "PHHA" & "_" & GMod.Getsession(Now)
        sql = " select * from " & headtable & " where cmp_id='PHHA' and group_name='SALE'"
        GMod.DataSetRet(sql, "aclistcr")
        cmbBankCode.DataSource = GMod.ds.Tables("aclistcr")
        cmbBankCode.DisplayMember = "account_code"
        cmbbankHead.DataSource = GMod.ds.Tables("aclistcr")
        cmbbankHead.DisplayMember = "account_head_name"
    End Sub
    Dim i As Integer
    Dim Narration, vou_date, tablenameacc As String
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        tablename = "VENTRY" & "_" & "PHHA" & "_" & GMod.Getsession(Now)
        tablenameacc = " ACC_HEAD" & "_" & "PHHA" & "_" & GMod.Getsession(Now)
        'BY  #TR NO. 002# DT. 02/Apr/19# Cash#SHEETAL#ADVANCE PAYMENT
        Dim amt As Double
        Dim billchicks As Integer
        Dim freechicks As Integer
        Dim layerFlag As Boolean
        Dim freeChicksPer As Integer = 0
        Dim neccAmount As Integer = 0
        Dim counter As Integer = 0
        Dim vouno, getvouno As Integer
        Dim tcsamount As Double = 0
        Dim tcsper As Double = 0
        Dim TcsCode As String = ""
        Dim TcsHead As String = ""
        Dim Mortality As String
        Dim tcsamountontax As Double = 0
        Dim DMNo() As String
        Dim isPAN As Boolean = False

        sql = "SELECT isnull(max(cast(vou_no as numeric(18,0))),0) + 1 FROM " & tablename & " where vou_type = '" & cmbVoucherType.Text & "'"
        GMod.DataSetRet(sql, "vnor")
        getvouno = CInt(ds.Tables("vnor").Rows(0)(0).ToString)

        'GMod.SqlConn.Open()
        Try
            Dim sqltrans As SqlTransaction
            For i = 0 To dg.Rows.Count - 1
                If dg(0, i).Value = 1 Then
                    'Genetraing Voucher No
                    ' GMod.VENTRY

                    Try
                        vouno = getvouno + counter

                        sqltrans = GMod.SqlConn.BeginTransaction()
                        'MsgBox(vouno)
                        If dg(7, i).Value.ToString.ToUpper = "LAYER" Then
                            layerFlag = True
                            Mortality = Val(dg(10, i).Value.ToString)
                            freeChicksPer = 5
                            freechicks = Val(dg(9, i).Value.ToString) * (5 / 105)
                            billchicks = (Val(dg(9, i).Value.ToString) - freechicks)
                            amt = Math.Round(billchicks * Val(dg(8, i).Value.ToString), 0)
                            neccAmount = 0
                        ElseIf dg(7, i).Value.ToString.ToUpper = "BROILER" Or dg(7, i).Value.ToString = "Broiler(M)" Then
                            'layerFlag = False
                            'freeChicksPer = 2
                            'freechicks = (Val(dg(9, i).Value.ToString) + Val(dg(10, i).Value.ToString)) * (2 / 102)
                            'billchicks = ((Val(dg(9, i).Value.ToString) + +Val(dg(10, i).Value.ToString)) - freechicks)
                            'amt = Math.Round(billchicks * Val(dg(8, i).Value.ToString), 0)
                            'neccAmount = 0
                            layerFlag = False
                            Mortality = Val(dg(10, i).Value.ToString)
                            freeChicksPer = 2
                            freechicks = Val(dg(9, i).Value.ToString) * (2 / 102)
                            billchicks = (Val(dg(9, i).Value.ToString) - freechicks)
                            amt = Math.Round(billchicks * Val(dg(8, i).Value.ToString), 0)
                            neccAmount = 0

                        Else
                            layerFlag = False
                            Mortality = Val(dg(10, i).Value.ToString)
                            freeChicksPer = 0
                            freechicks = 0
                            billchicks = Val(dg(9, i).Value.ToString)
                            amt = Math.Round(billchicks * Val(dg(8, i).Value.ToString), 0)
                            neccAmount = 0
                        End If

                        'MessageBox.Show(billchicks)
                        'MessageBox.Show(freechicks)
                        'MessageBox.Show(amt)
                        '----  TCS Calculation --------------------------------------------------------------------------------------------------
                        'sql = "select pan_no from " & tablenameacc & " where account_code = '" & dg(5, i).Value & "'"
                        'GMod.DataSetRet(sql, "pancheck")
                        'If ds.Tables("pancheck").Rows(0)(0).ToString.Length <= 0 Then
                        '    tcsper = 1
                        '    TcsCode = "**TS0002"
                        '    TcsHead = "TCS(1.0%) ON SALE PAYABLE"
                        '    isPAN = False
                        'ElseIf ds.Tables("pancheck").Rows(0)(0).ToString.Length >= 10 Then
                        '    tcsper = 0.1
                        '    TcsCode = "**TS0001"
                        '    TcsHead = "TCS(0.1%) ON SALE PAYABLE"
                        '    isPAN = True
                        'End If

                        'sql = "select isnull(sum(dramt),0) dramt from " & tablename & " where Acc_head_code ='" & dg(5, i).Value & "'"
                        'GMod.DataSetRet(sql, "tcscheck")
                        'If Val(ds.Tables("tcscheck").Rows(0)(0)) + amt >= 5000000 Then
                        '    tcsamount = Math.Ceiling(amt * (tcsper / 100))
                        'Else
                        '    tcsamount = 0
                        'End If

                        ''sql = "select isnull(sum(dramt),0) dramt from " & tablename & " where pan_no ='" & GMod.ds.Tables("pancheck").Rows(0)(0) & "'"
                        'If isPAN = True Then
                        '    sql = "select isnull(sum(dramt),0) from " & tablename & " where Acc_head_code in (select account_code from " & tablenameacc & "  where pan_no='" & GMod.ds.Tables("pancheck").Rows(0)(0) & "')"
                        '    GMod.DataSetRet(sql, "tcscheckpan")
                        '    If Val(ds.Tables("tcscheckpan").Rows(0)(0)) + amt >= 5000000 Then
                        '        tcsamount = Math.Ceiling(amt * (tcsper / 100))
                        '    Else
                        '        tcsamount = 0
                        '    End If
                        'End If
                        '----------------------------------------------------------------------------------------------------------------------
                        DMNo = dg(2, i).Value.ToString.Split("/")
                        Narration = "Being Sale of " & dg(7, i).Value & " Hatch Date " & dg(4, i).Value & " Inv " & vouno & " Qty " & billchicks & " + " & freechicks.ToString & " @ " & dg(8, i).Value & " TM " & Mortality & "  by dmno " & DMNo(1) & "/" & DMNo(2)
                        'Customer Dr
                        sql = "insert into " & tablename & "(Cmp_id, Uname, Entry_id, Vou_no, Vou_type, Vou_date, Acc_head_code, "
                        sql &= "Acc_head, dramt, cramt, Pay_mode, Cheque_no, Narration, Group_name) values("
                        sql &= "'PHHA',"
                        sql &= "'" & GMod.username & "',"
                        sql &= "'0',"
                        sql &= "'" & vouno & "',"
                        sql &= "'" & cmbVoucherType.Text & "',"
                        sql &= "'" & dtpPostingDate.Value.ToShortDateString & "',"
                        sql &= "'" & dg(5, i).Value & "',"
                        sql &= "'" & dg(6, i).Value & "',"
                        sql &= "'" & amt & "',"
                        sql &= "'0',"
                        sql &= "'-',"
                        sql &= "'-',"
                        sql &= "'" & Narration.ToUpper & "',"
                        sql &= "'CUSTOMER')"
                        Dim cmd1 As New SqlCommand(sql, GMod.SqlConn, sqltrans)
                        cmd1.ExecuteNonQuery()


                        'Tcs Amount CR
                        'If tcsamount > 0 Then
                        '    'Customer Debit With Tcs Amount
                        '    sql = "insert into " & tablename & "(Cmp_id, Uname, Entry_id, Vou_no, Vou_type, Vou_date, Acc_head_code, "
                        '    sql &= "Acc_head, dramt, cramt, Pay_mode, Cheque_no, Narration, Group_name) values("
                        '    sql &= "'PHHA',"
                        '    sql &= "'" & GMod.username & "',"
                        '    sql &= "'0',"
                        '    sql &= "'" & vouno & "',"
                        '    sql &= "'" & cmbVoucherType.Text & "',"
                        '    sql &= "'" & dtpPostingDate.Value.ToShortDateString & "',"
                        '    sql &= "'" & dg(5, i).Value & "',"
                        '    sql &= "'" & dg(6, i).Value & "',"
                        '    sql &= "'" & tcsamount & "',"
                        '    sql &= "'0',"
                        '    sql &= "'-',"
                        '    sql &= "'-',"
                        '    sql &= "'" & Narration.ToUpper & "',"
                        '    sql &= "'CUSTOMER')"
                        '    Dim cmdTcstoCustomer As New SqlCommand(sql, GMod.SqlConn, sqltrans)
                        '    cmdTcstoCustomer.ExecuteNonQuery()

                        '    sql = "insert into " & tablename & "(Cmp_id, Uname, Entry_id, Vou_no, Vou_type, Vou_date, Acc_head_code, "
                        '    sql &= "Acc_head, cramt, dramt, Pay_mode, Cheque_no, Narration, Group_name) values("
                        '    sql &= "'PHHA',"
                        '    sql &= "'" & GMod.username & "',"
                        '    sql &= "'0',"
                        '    sql &= "'" & vouno & "',"
                        '    sql &= "'" & cmbVoucherType.Text & "',"
                        '    sql &= "'" & dtpPostingDate.Value.ToShortDateString & "',"
                        '    sql &= "'" & TcsCode & "',"
                        '    sql &= "'" & TcsHead & "',"
                        '    sql &= "'" & tcsamount & "',"
                        '    sql &= "'0',"
                        '    sql &= "'-',"
                        '    sql &= "'-',"
                        '    sql &= "'" & Narration.ToUpper & "',"
                        '    sql &= "'TCS')"
                        '    Dim cmdtcs As New SqlCommand(sql, GMod.SqlConn, sqltrans)
                        '    cmdtcs.ExecuteNonQuery()
                        'End If


                        'Sale Cr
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
                        sql &= "'" & amt - neccAmount & "',"
                        sql &= "'0',"
                        sql &= "'-',"
                        sql &= "'-',"
                        sql &= "'" & Narration.ToUpper & "',"
                        sql &= "'SALE')"
                        Dim cmd2 As New SqlCommand(sql, GMod.SqlConn, sqltrans)
                        cmd2.ExecuteNonQuery()

                        'NECC Amout Credit and Printdata
                        '**EX0012	N.E.C.C FARMER CONTRIBUTION
                        If layerFlag = True Then
                            sql = "insert into " & tablename & "(Cmp_id, Uname, Entry_id, Vou_no, Vou_type, Vou_date, Acc_head_code, "
                            sql &= "Acc_head, cramt, dramt, Pay_mode, Cheque_no, Narration, Group_name) values("
                            sql &= "'PHHA',"
                            sql &= "'" & GMod.username & "',"
                            sql &= "'0',"
                            sql &= "'" & vouno & "',"
                            sql &= "'" & cmbVoucherType.Text & "',"
                            sql &= "'" & dtpPostingDate.Value.ToShortDateString & "',"
                            sql &= "'**EX0012',"
                            sql &= "'N.E.C.C FARMER CONTRIBUTION',"
                            sql &= "'" & neccAmount & "',"
                            sql &= "'0',"
                            sql &= "'-',"
                            sql &= "'-',"
                            sql &= "'" & Narration.ToUpper & "',"
                            sql &= "'EXPENSES')"
                            '  Dim cmdNeccCr As New SqlCommand(sql, GMod.SqlConn, sqltrans)
                            ' cmdNeccCr.ExecuteNonQuery()

                            sql = "insert into PrintData (Vou_type, Vou_no, AccCode, AccName, Station, ProductName," _
                                       & "Qty, Rate, Amount, DiscountRate, DiscountAmount, " _
                                       & "NeccRate, NeccAmount, FreePer, FreeQty, HatchDate," _
                                       & "BillNo, BillDate, Cmp_id, Session,type,PrdUnit,Mortality,tcs_head, tcs_per, tcs_amt) VALUES ("
                            sql &= "'" & cmbVoucherType.Text & "',"
                            sql &= "'" & vouno & "',"
                            sql &= "'" & cmbBankCode.Text & "',"
                            sql &= "'" & cmbbankHead.Text & "',"
                            sql &= "'" & dg(1, i).Value & "',"
                            sql &= "'N.E.E.C AMOUNT',"
                            sql &= "'" & billchicks & "',"
                            sql &= "'" & dg(8, i).Value & "',"
                            sql &= "'" & amt & "',"
                            sql &= "'" & Val("") & "',"
                            sql &= "'" & Val("") & "',"
                            sql &= "'1',"
                            sql &= "'" & neccAmount & "',"
                            sql &= "'0',"
                            sql &= "'0',"
                            sql &= "'" & CDate(dg(14, i).Value.ToString) & "',"
                            sql &= "'" & vouno & "',"
                            sql &= "'" & dtpPostingDate.Value.ToShortDateString & "',"
                            sql &= "'PHHA',"
                            sql &= "'" & GMod.Getsession(Now) & "',"
                            sql &= "'V',"
                            sql &= "'" & dg(11, i).Value & "',"
                            sql &= "'" & dg(10, i).Value & "',"
                            sql &= "'" & dg(12, i).Value & "',"
                            sql &= "'0',"
                            sql &= "'0' )"
                            ' Dim cmdNecc1 As New SqlCommand(sql, GMod.SqlConn, sqltrans)
                            'cmdNecc1.ExecuteNonQuery()
                        End If

                        'Inserting product for PRINT DATA
                        sql = "insert into PrintData (Vou_type, Vou_no, AccCode, AccName, Station, ProductName," _
                                       & "Qty, Rate, Amount, DiscountRate, DiscountAmount, " _
                                       & "NeccRate, NeccAmount, FreePer, FreeQty, HatchDate," _
                                       & "BillNo, BillDate, Cmp_id, Session,type,PrdUnit,Mortality,tcs_head, tcs_per, tcs_amt) VALUES ("
                        sql &= "'" & cmbVoucherType.Text & "',"
                        sql &= "'" & vouno & "',"
                        sql &= "'" & dg(5, i).Value & "',"
                        sql &= "'" & dg(6, i).Value & "',"
                        sql &= "'" & dg(1, i).Value & "',"
                        sql &= "'" & dg(7, i).Value.ToString.ToUpper & " CHICKS',"
                        sql &= "'" & billchicks & "',"
                        sql &= "'" & dg(8, i).Value & "',"
                        sql &= "'" & amt & "',"
                        sql &= "'" & Val("") & "',"
                        sql &= "'" & Val("") & "',"
                        ' sql &= "'1',"
                        sql &= "'0',"
                        sql &= "'" & neccAmount & "',"
                        sql &= "'" & freeChicksPer & "',"
                        sql &= "'" & freechicks & "',"
                        sql &= "'" & CDate(dg(14, i).Value.ToString) & "',"
                        sql &= "'" & vouno & "',"
                        sql &= "'" & dtpPostingDate.Value.ToShortDateString & "',"
                        sql &= "'PHHA',"
                        sql &= "'" & GMod.Getsession(Now) & "',"
                        sql &= "'P',"
                        sql &= "'" & dg(11, i).Value & "',"
                        sql &= "'" & dg(10, i).Value & "',"
                        sql &= "'" & dg(12, i).Value & "',"
                        sql &= "'" & tcsper & "',"
                        sql &= "'" & tcsamount & "' )"
                        Dim cmd3 As New SqlCommand(sql, GMod.SqlConn, sqltrans)
                        cmd3.ExecuteNonQuery()


                        sql = "Update AreaDMData Set isPosted=1  Where DMNo= '" & dg(2, i).Value & "'"
                        Dim cmd4 As New SqlCommand(sql, GMod.SqlConn, sqltrans)
                        cmd4.ExecuteNonQuery()

                        amt = 0
                        billchicks = 0
                        freechicks = 0
                        neccAmount = 0
                        layerFlag = False
                        freeChicksPer = 0
                        tcsper = 0
                        tcsamount = 0
                        MessageBox.Show("Invoice No" & vouno.ToString)
                        counter = counter + 1
                        sqltrans.Commit()
                    Catch ex As Exception
                        sqltrans.Rollback()
                    End Try
                    sqltrans.Dispose()
                End If
            Next
            ' GMod.SqlConn.Close()
            vouno = 0
            counter = 0
            getvouno = 0
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            getvouno = 0
            Try

            Catch ex1 As Exception
                MessageBox.Show(ex1.Message)
            End Try

            'sqltrans.Dispose()
        End Try
        '  sqltrans.Rollback()

        getvouno = 0
        ' MessageBox.Show(vouno)
        MessageBox.Show("Posted to Accounts Successfully ")
        btnShow_Click(sender, e)
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Try
            If ComboBox1.Text = "ALL AREA" Then
                sql = "Select Area,DMNo, DMDate, convert(varchar,HatchDate,103) HatchDate,Code,CName,Chick_type,Rate,TotalChicks,Mortality,Hatchries,Remarks,isAuth,HatchDate From AreaDMData where isAuth=1 and isnull(isPosted,0)=1 and Chick_type='" & cmbChicksType.Text & "'  order by dmidarea"
                GMod.DataSetRet(sql, "allArea")
                Dim cr As New CrSupplyReport1
                cr.SetDataSource(ds.Tables("allArea"))
                CrystalReportViewer1.ReportSource = cr
            End If

            'SELECTED AREA
            'BY HATCH DATE

            If ComboBox1.Text = "SELECTED AREA" Then
                sql = "Select Area,DMNo, DMDate, convert(varchar,HatchDate,103) HatchDate,Code,CName,Chick_type,Rate,TotalChicks,Mortality,Hatchries,Remarks,isAuth,HatchDate From AreaDMData where isAuth=1 and isnull(isPosted,0)=1  and AreaCode = '" & txtAreaCode.Text & "' and Chick_type='" & cmbChicksType.Text & "'  order by dmidarea"
                GMod.DataSetRet(sql, "allArea")
                Dim cr As New CrSupplyReport1
                cr.SetDataSource(ds.Tables("allArea"))
                CrystalReportViewer1.ReportSource = cr
            End If

            If ComboBox1.Text = "BY HATCH DATE" Then
                sql = "Select Area,DMNo, DMDate, convert(varchar,HatchDate,103) HatchDate,Code,CName,Chick_type,Rate,TotalChicks,Mortality,Hatchries,Remarks,isAuth,HatchDate From AreaDMData where isAuth=1 and isnull(isPosted,0)=1  and HatchDate between '" & DtpTrDate.Value.ToShortDateString & "' and '" & dthdate.Value.ToShortDateString & "' and Chick_type='" & cmbChicksType.Text & "'  order by dmidarea"
                GMod.DataSetRet(sql, "allArea")
                Dim cr As New CrSupplyReport1
                cr.SetDataSource(ds.Tables("allArea"))
                CrystalReportViewer1.ReportSource = cr
            End If



            If ComboBox1.Text = "SELECT AREA AND HATCH DATE" Then
                sql = "Select Area,DMNo, DMDate, convert(varchar,HatchDate,103) HatchDate,Code,CName,Chick_type,Rate,TotalChicks,Mortality,Hatchries,Remarks,isAuth,HatchDate From AreaDMData where isAuth=1 and isnull(isPosted,0)=1 and HatchDate between '" & DtpTrDate.Value.ToShortDateString & "' and '" & dthdate.Value.ToShortDateString & "' and Chick_type='" & cmbChicksType.Text & "' and AreaCode = '" & txtAreaCode.Text & "'  order by dmidarea"
                GMod.DataSetRet(sql, "allArea")
                Dim cr As New CrystalReport2
                cr.SetDataSource(ds.Tables("allArea"))
                CrystalReportViewer1.ReportSource = cr

            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub RadioButton1_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton1.CheckedChanged
        ' RadioButton1.Checked = True
        If RadioButton1.Checked = True Then
            CrystalReportViewer1.BringToFront()
        End If
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim tablename As String = "VENTRY_PHHA_" & GMod.Getsession(Now)

        Dim getvouno As Integer = 0
        Dim counter As Integer = 0
        Dim voucherList As String = ""

        '---------------- GET NEXT VOUCHER ----------------'
        Dim sqlGetVou As String = "SELECT ISNULL(MAX(CAST(vou_no AS NUMERIC(18,0))),0)+1 FROM " & tablename & " WHERE vou_type=@type"

        If GMod.SqlConn.State = ConnectionState.Closed Then
            GMod.SqlConn.Open()
        End If

        Dim cmdGet As New SqlCommand(sqlGetVou, GMod.SqlConn)
        cmdGet.Parameters.AddWithValue("@type", cmbVoucherType.Text)
        getvouno = Convert.ToInt32(cmdGet.ExecuteScalar())

        '---------------- START TRANSACTION ----------------'
        Dim trans As SqlTransaction = GMod.SqlConn.BeginTransaction()

        Try
            For i As Integer = 0 To dg.Rows.Count - 1

                If Convert.ToInt32(dg(0, i).Value) <> 1 Then Continue For

                Dim vouno As Integer = getvouno + counter

                '---------------- SAFE VALUES ----------------'
                Dim qty As Integer = If(IsDBNull(dg(9, i).Value), 0, Val(dg(9, i).Value))
                Dim rate As Integer = If(IsDBNull(dg(8, i).Value), 0, Val(dg(8, i).Value))
                Dim mortality As Integer = If(IsDBNull(dg(10, i).Value), 0, Val(dg(10, i).Value))
                Dim category As String = dg(7, i).Value.ToString().ToUpper()

                Dim freeChicks As Integer = 0
                Dim billChicks As Integer = 0
                Dim freePer As Integer = 0
                Dim amt As Double = 0
                Dim neccAmount As Double = 0

                '---------------- BUSINESS LOGIC ----------------'
                If category = "LAYER" Then
                    freePer = 5
                    freeChicks = qty * (5.0 / 105.0)
                ElseIf category = "BROILER" Or category = "BROILER(M)" Then
                    freePer = 2
                    freeChicks = qty * (2.0 / 102.0)
                Else
                    freePer = 0
                    freeChicks = 0
                End If

                billChicks = qty - freeChicks
                amt = Math.Round(billChicks * rate, 0)

                '---------------- DM SPLIT SAFE ----------------'
                Dim dmNoText As String = ""
                If Not IsDBNull(dg(2, i).Value) Then
                    Dim parts() As String = dg(2, i).Value.ToString().Split("/"c)
                    If parts.Length >= 3 Then
                        dmNoText = parts(1) & "/" & parts(2)
                    End If
                End If

                '---------------- NARRATION ----------------'
                Dim narration As String = "Being Sale of " & category &
                    " Hatch Date " & dg(4, i).Value &
                    " Inv " & vouno &
                    " Qty " & billChicks & " + " & freeChicks &
                    " @ " & rate &
                    " TM " & mortality &
                    " by dmno " & dmNoText

                '================ CUSTOMER DR ================='
                Dim sqlDr As String = "INSERT INTO " & tablename &
                    "(Cmp_id,Uname,Entry_id,Vou_no,Vou_type,Vou_date,Acc_head_code,Acc_head,dramt,cramt,Pay_mode,Cheque_no,Narration,Group_name) " &
                    "VALUES ('PHHA',@user,0,@vou,@type,@date,@code,@head,@dr,0,'-','-',@nar,'CUSTOMER')"

                Dim cmdDr As New SqlCommand(sqlDr, GMod.SqlConn, trans)
                cmdDr.Parameters.AddWithValue("@user", GMod.username)
                cmdDr.Parameters.AddWithValue("@vou", vouno)
                cmdDr.Parameters.AddWithValue("@type", cmbVoucherType.Text)
                cmdDr.Parameters.AddWithValue("@date", dtpPostingDate.Value.ToString("yyyy-MM-dd"))
                cmdDr.Parameters.AddWithValue("@code", dg(5, i).Value)
                cmdDr.Parameters.AddWithValue("@head", dg(6, i).Value)
                cmdDr.Parameters.AddWithValue("@dr", amt)
                cmdDr.Parameters.AddWithValue("@nar", narration.ToUpper())
                cmdDr.ExecuteNonQuery()

                '================ SALE CR ================='
                Dim sqlCr As String = "INSERT INTO " & tablename &
                    "(Cmp_id,Uname,Entry_id,Vou_no,Vou_type,Vou_date,Acc_head_code,Acc_head,cramt,dramt,Pay_mode,Cheque_no,Narration,Group_name) " &
                    "VALUES ('PHHA',@user,0,@vou,@type,@date,@code,@head,@cr,0,'-','-',@nar,'SALE')"

                Dim cmdCr As New SqlCommand(sqlCr, GMod.SqlConn, trans)
                cmdCr.Parameters.AddWithValue("@user", GMod.username)
                cmdCr.Parameters.AddWithValue("@vou", vouno)
                cmdCr.Parameters.AddWithValue("@type", cmbVoucherType.Text)
                cmdCr.Parameters.AddWithValue("@date", dtpPostingDate.Value.ToString("yyyy-MM-dd"))
                cmdCr.Parameters.AddWithValue("@code", cmbBankCode.Text)
                cmdCr.Parameters.AddWithValue("@head", cmbbankHead.Text)
                cmdCr.Parameters.AddWithValue("@cr", amt)
                cmdCr.Parameters.AddWithValue("@nar", narration.ToUpper())
                cmdCr.ExecuteNonQuery()

                '================ PRINT DATA (PRODUCT) ================='
                Dim sqlPrint As String = "INSERT INTO PrintData " &
                "(Vou_type,Vou_no,AccCode,AccName,Station,ProductName," &
                "Qty,Rate,Amount,DiscountRate,DiscountAmount," &
                "NeccRate,NeccAmount,FreePer,FreeQty,HatchDate," &
                "BillNo,BillDate,Cmp_id,Session,type,PrdUnit,Mortality,tcs_head,tcs_per,tcs_amt,entry_date) " &
                "VALUES (@type,@vou,@code,@head,@station,@product," &
                "@qty,@rate,@amt,0,0,0,0,@freeper,@freeqty,@hatch," &
                "@billno,@billdate,'PHHA',@session,'P',@unit,@mortality,'',0,0,@entrydate)"

                Dim cmdPrint As New SqlCommand(sqlPrint, GMod.SqlConn, trans)
                cmdPrint.Parameters.AddWithValue("@type", cmbVoucherType.Text)
                cmdPrint.Parameters.AddWithValue("@vou", vouno)
                cmdPrint.Parameters.AddWithValue("@code", dg(5, i).Value)
                cmdPrint.Parameters.AddWithValue("@head", dg(6, i).Value)
                cmdPrint.Parameters.AddWithValue("@station", dg(1, i).Value)
                cmdPrint.Parameters.AddWithValue("@product", category & " CHICKS")
                cmdPrint.Parameters.AddWithValue("@qty", billChicks)
                cmdPrint.Parameters.AddWithValue("@rate", rate)
                cmdPrint.Parameters.AddWithValue("@amt", amt)
                cmdPrint.Parameters.AddWithValue("@freeper", freePer)
                cmdPrint.Parameters.AddWithValue("@freeqty", freeChicks)
                cmdPrint.Parameters.AddWithValue("@hatch", CDate(dg(14, i).Value))
                cmdPrint.Parameters.AddWithValue("@billno", vouno)
                cmdPrint.Parameters.AddWithValue("@billdate", dtpPostingDate.Value.ToString("yyyy-MM-dd"))
                cmdPrint.Parameters.AddWithValue("@session", GMod.Getsession(Now))
                cmdPrint.Parameters.AddWithValue("@unit", dg(11, i).Value)
                cmdPrint.Parameters.AddWithValue("@mortality", mortality)
                cmdPrint.Parameters.AddWithValue("@entrydate", Now.Date)
                cmdPrint.ExecuteNonQuery()

                '================ NECC (ONLY LAYER) ================='
                If category = "LAYER" Then
                    Dim sqlNecc As String = "INSERT INTO PrintData " &
                    "(Vou_type,Vou_no,AccCode,AccName,Station,ProductName," &
                    "Qty,Rate,Amount,DiscountRate,DiscountAmount," &
                    "NeccRate,NeccAmount,FreePer,FreeQty,HatchDate," &
                    "BillNo,BillDate,Cmp_id,Session,type,PrdUnit,Mortality,tcs_head,tcs_per,tcs_amt,entry_date) " &
                    "VALUES (@type,@vou,@code,@head,@station,'N.E.C.C AMOUNT'," &
                    "@qty,@rate,@amt,0,0,1,@necc,0,0,@hatch," &
                    "@billno,@billdate,'PHHA',@session,'V',@unit,@mortality,'',0,0,@entrydate)"

                    Dim cmdNecc As New SqlCommand(sqlNecc, GMod.SqlConn, trans)
                    cmdNecc.Parameters.AddWithValue("@type", cmbVoucherType.Text)
                    cmdNecc.Parameters.AddWithValue("@vou", vouno)
                    cmdNecc.Parameters.AddWithValue("@code", cmbBankCode.Text)
                    cmdNecc.Parameters.AddWithValue("@head", cmbbankHead.Text)
                    cmdNecc.Parameters.AddWithValue("@station", dg(1, i).Value)
                    cmdNecc.Parameters.AddWithValue("@qty", billChicks)
                    cmdNecc.Parameters.AddWithValue("@rate", rate)
                    cmdNecc.Parameters.AddWithValue("@amt", amt)
                    cmdNecc.Parameters.AddWithValue("@necc", neccAmount)
                    cmdNecc.Parameters.AddWithValue("@hatch", CDate(dg(14, i).Value))
                    cmdNecc.Parameters.AddWithValue("@billno", vouno)
                    cmdNecc.Parameters.AddWithValue("@billdate", dtpPostingDate.Value.ToString("yyyy-MM-dd"))
                    cmdNecc.Parameters.AddWithValue("@session", GMod.Getsession(Now))
                    cmdNecc.Parameters.AddWithValue("@unit", dg(11, i).Value)
                    cmdNecc.Parameters.AddWithValue("@mortality", mortality)
                    cmdNecc.Parameters.AddWithValue("@entrydate", Now.Date)
                    cmdNecc.ExecuteNonQuery()
                End If

                '================ UPDATE DM ================='
                Dim cmdUpd As New SqlCommand("UPDATE AreaDMData SET isPosted=1 WHERE DMNo=@dm", GMod.SqlConn, trans)
                cmdUpd.Parameters.AddWithValue("@dm", dg(2, i).Value)
                cmdUpd.ExecuteNonQuery()

                voucherList &= vouno.ToString() & ", "
                counter += 1

            Next

            trans.Commit()

            If GMod.SqlConn.State = ConnectionState.Open Then
                GMod.SqlConn.Close()
            End If

            If voucherList <> "" Then
                voucherList = voucherList.Substring(0, voucherList.Length - 2)
            End If

            MessageBox.Show("✅ Posted Successfully" & vbCrLf & "Voucher No(s): " & voucherList)

            btnShow_Click(sender, e)

        Catch ex As Exception
            trans.Rollback()
            MessageBox.Show("❌ Error: " & ex.Message)
        End Try
    End Sub
End Class