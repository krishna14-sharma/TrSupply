Public Class frmExpensesPostToAccounts
    Dim Sql As String
    Private Sub btnShow1_Click(sender As Object, e As EventArgs) Handles btnShow1.Click
        CrystalReportViewer1.Visible = False
        dg.Visible = True
        If ComboBox1.Text = "ALL AREA" Then
            Sql = "select Area,ExpNo,ExpDate,ExpenseType,ExpenseAmount, PassedAmount ,Remarks,isEmailed AS isAuth ,isPosted from AreaExpenseData where session = '" & GMod.Getsession(Now) & "' and isnull(isEmailed,0)=1 and  isnull(isPosted,0)=0 order by areacode,id"
            GMod.DataSetRet(Sql, "Exp_allAreapost1")
            dg.DataSource = ds.Tables("Exp_allAreapost1")
        End If

        If ComboBox1.Text = "SELECTED AREA" Then
            Sql = "select Area,ExpNo,ExpDate,ExpenseType,ExpenseAmount, PassedAmount,Remarks,isEmailed AS isAuth ,isPosted from AreaExpenseData where session = '" & GMod.Getsession(Now) & "' and AreaCode='" & txtAreaCode.Text & "' and isnull(isEmailed,0)=1 and  isnull(isPosted,0)=0"
            GMod.DataSetRet(Sql, "Exp_allAreapost2")
            dg.DataSource = ds.Tables("Exp_allAreapost2")
        End If

        If ComboBox1.Text = "BY EXPENSE DATE" Then
            Sql = "select AreaCode,Area,ExpNo,  ExpDate,ExpenseType,ExpenseAmount, PassedAmount,Remarks,isEmailed AS isAuth ,isPosted from AreaExpenseData where session = '" & GMod.Getsession(Now) & "' and AreaCode='" & txtAreaCode.Text & "'  and ExpDate between '" & DtpTrDate.Value.ToShortDateString & "' and '" & dtTo.Value.ToShortDateString & "' and isnull(isEmailed,0)=1  and  isnull(isPosted,0)=0  order by ExpenseType,ExpDate"
            GMod.DataSetRet(Sql, "Exp_allAreapost3")
            dg.DataSource = ds.Tables("Exp_allAreapost3")

        End If
    End Sub
    Dim tablename, vouno As String
    Dim headtable As String
    Dim Narration, vou_date, narration1 As String
    Private Sub frmExpensesPostToAccounts_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        tablename = "VENTRY" & "_" & "PHHA" & "_" & GMod.Getsession(Now)
        Sql = "select vtype from Vtype where cmp_id='PHHA'  and (vtype like '%JOURNAL%') and vtype not like '%SALARY%'  and session = '" & GMod.Getsession(Now) & "'"
        GMod.DataSetRet(Sql, "CRVT_exps")
        cmbVoucherType.DataSource = GMod.ds.Tables("CRVT_exps")
        cmbVoucherType.DisplayMember = "vtype"

        headtable = "ACC_HEAD" & "_" & "PHHA" & "_" & GMod.Getsession(Now)

        Sql = " select * from " & headtable & " where cmp_id='PHHA' and group_name='IMPREST' "
        GMod.DataSetRet(Sql, "aclistexps")

        cmbBankCode.DataSource = GMod.ds.Tables("aclistexps")
        cmbBankCode.DisplayMember = "account_code"

        cmbbankHead.DataSource = GMod.ds.Tables("aclistexps")
        cmbbankHead.DisplayMember = "account_head_name"
    End Sub
    Dim cr As Double
    Dim i As Integer
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        'narration1 = ""
        cr = 0
        Try
            For i = 0 To dg.Rows.Count - 1
                If dg(0, i).Value = 1 Then
                    'narration1 = narration1 & "By TR NO " & dg(4, i).Value & " Dt." & dg(5, i).Value & " # Ht Dt" & dg(6, i).Value & " # " & dg(11, i).Value & " # " & dg(12, i).Value & "#  Dt." & dg(13, i).Value & dg(14, i).Value & "#" & dg(15, i).Value
                    cr = cr + Val(dg(6, i).Value.ToString)
                    Label6.Text = cr.ToString
                End If
            Next
        Catch ex As Exception

        End Try
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        tablename = "VENTRY" & "_" & "PHHA" & "_" & GMod.Getsession(Now)
        'BY  #TR NO. 002# DT. 02/Apr/19# Cash#SHEETAL#ADVANCE PAYMENT
        Dim vouno, getvouno As Integer
        Sql = "SELECT isnull(max(cast(vou_no as numeric(18,0))),0) + 1 FROM " & tablename & " where vou_type = '" & cmbVoucherType.Text & "'"
        GMod.DataSetRet(Sql, "vnor_exps")
        getvouno = CInt(ds.Tables("vnor_exps").Rows(0)(0).ToString)
        Dim counter As Integer = 0

        If Val(Label6.Text) = 0 Then
            MsgBox("Please caluate the amount")
            '  Button4_Click(sender, e)
            Exit Sub
        End If

        Try
            For i = 0 To dg.Rows.Count - 1
                If dg(0, i).Value = 1 Then
                    'Genetraing Voucher No
                    ' GMod.VENTRY
                    vouno = getvouno + counter
                    'Dim dd() As String
                    'dd = dg(7, i).Value.ToString().Split("/")
                    'vou_date = dd(1) & "/" & dd(0) & "/" & dd(2)

                    dt1.Value = dg(4, i).Value
                    Sql = "select ExpCode,ExpHead from [dbo].[Area_Exp_Head_Config] where AreaCode='" & dg(1, i).Value & "' and ExpType='" & dg(5, i).Value & "'"
                    GMod.DataSetRet(Sql, "exp_head_code")

                    ' MsgBox(ds.Tables("exp_head_code").Rows(0)(0).ToString())  'Code

                    ' MsgBox(ds.Tables("exp_head_code").Rows(0)(1).ToString())  'Head

                    Narration = "Being " & dg(5, i).Value & " Inccurred by " & cmbbankHead.Text & " OF Area " & dg(2, i).Value & " for the month of " & dt1.Value.ToString("MMMM") & "-" & dt1.Value.Year

                    Sql = "insert into " & tablename & "(Cmp_id, Uname, Entry_id, Vou_no, Vou_type, Vou_date, Acc_head_code, "
                    Sql &= "Acc_head, dramt, cramt, Pay_mode, Cheque_no, Narration, Group_name) values("
                    Sql &= "'PHHA',"
                    Sql &= "'" & GMod.username & "',"
                    Sql &= "'0',"
                    Sql &= "'" & vouno & "',"
                    Sql &= "'" & cmbVoucherType.Text & "',"
                    Sql &= "'" & dtpPostingDate.Value.ToShortDateString & "',"
                    Sql &= "'" & ds.Tables("exp_head_code").Rows(0)(0).ToString() & "',"
                    Sql &= "'" & ds.Tables("exp_head_code").Rows(0)(1).ToString() & "',"
                    Sql &= "'" & Val(dg(7, i).Value) & "',"
                    Sql &= "'0',"
                    Sql &= "'-',"
                    Sql &= "'-',"
                    Sql &= "'" & Narration.ToUpper & "',"
                    Sql &= "'-')"
                    GMod.SqlExecuteNonQuery(Sql)

                    Sql = "Update [dbo].[AreaExpenseData] Set isPosted=1 , vou_no= '" & vouno & "',vou_type = '" & cmbVoucherType.Text & "'  Where ExpNo= '" & dg(3, i).Value & "'"
                    GMod.SqlExecuteNonQuery(Sql)
                    Narration = ""

                End If
            Next
            narration1 = "Being exps incured by " & cmbbankHead.Text & "  OF Area  " & dg(2, 0).Value & " for the month of " & dt1.Value.ToString("MMMM") & "-" & dt1.Value.Year

            Sql = "insert into " & tablename & "(Cmp_id, Uname, Entry_id, Vou_no, Vou_type, Vou_date, Acc_head_code, "
            Sql &= "Acc_head, cramt, dramt, Pay_mode, Cheque_no, Narration, Group_name) values("
            Sql &= "'PHHA',"
            Sql &= "'" & GMod.username & "',"
            Sql &= "'0',"
            Sql &= "'" & vouno & "',"
            Sql &= "'" & cmbVoucherType.Text & "',"
            Sql &= "'" & dtpPostingDate.Value.ToShortDateString & "',"
            Sql &= "'" & cmbBankCode.Text & "',"
            Sql &= "'" & cmbbankHead.Text & "',"
            Sql &= "'" & cr & "',"
            Sql &= "'0',"
            Sql &= "'-',"
            Sql &= "'-',"
            Sql &= "'" & narration1.ToUpper & "',"
            Sql &= "'-')"
            GMod.SqlExecuteNonQuery(Sql)

            MessageBox.Show(vouno)
            counter = counter + 1
            cr = 0
            narration1 = ""
            Narration = ""
            Label5.Text = cr.ToString
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
        ' btnShow_Click(sender, e)
        vouno = 0
        counter = 0
        getvouno = 0
        MessageBox.Show("Posted to Accounts Successfully ")
    End Sub

   
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        For i = 0 To dg.Rows.Count - 1
            dg(0, i).Value = 1
        Next
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        'print 
        CrystalReportViewer1.Visible = True
        dg.Visible = False
        If ComboBox1.Text = "BY EXPENSE DATE" Then

            If txtAreaCode.Text = "" Then
                MsgBox("Please selct area")
                Exit Sub
            End If
            Sql = "select AreaCode,Area,ExpNo,ExpDate,ExpenseType,ExpenseAmount,Remarks,isEmailed ,isPosted,PassedAmount from AreaExpenseData where session = '" & GMod.Getsession(Now) & "' and AreaCode='" & txtAreaCode.Text & "'  and ExpDate between '" & DtpTrDate.Value.ToShortDateString & "' and '" & dtTo.Value.ToShortDateString & "'  and isnull(isEmailed,0)=1 and  isnull(isPosted,0)=0  order by ExpenseType,ExpDate"
            GMod.DataSetRet(Sql, "Exp_print")
            ' dg.DataSource = ds.Tables("Exp_allArea")

            'Sum(cast(ExpenseAmount as numeric(18,2))) exp1
            Sql = "select Sum(cast(ExpenseAmount as numeric(18,2))) exp1 from AreaExpenseData where session = '" & GMod.Getsession(Now) & "' and AreaCode='" & txtAreaCode.Text & "'  and ExpDate between '" & DtpTrDate.Value.ToShortDateString & "' and '" & dtTo.Value.ToShortDateString & "' and isnull(isEmailed,0)=1  and  isnull(isPosted,0)=0"
            GMod.DataSetRet(Sql, "Exp_sum")

            Sql = "select Sum(cast(PassedAmount as numeric(18,2))) exp_passed from AreaExpenseData where session = '" & GMod.Getsession(Now) & "' and AreaCode='" & txtAreaCode.Text & "'  and ExpDate between '" & DtpTrDate.Value.ToShortDateString & "' and '" & dtTo.Value.ToShortDateString & "' and isnull(isEmailed,0)=1 and  isnull(isPosted,0)=0"
            GMod.DataSetRet(Sql, "exp_passed")


            Dim r As New CrExpreport

            r.SetDataSource(GMod.ds.Tables("Exp_print"))
            r.SetParameterValue("p", "Date From" & DtpTrDate.Text & " To " & dtTo.Text)
            r.SetParameterValue("p1", ds.Tables("Exp_sum").Rows(0)(0))
            r.SetParameterValue("p2", ds.Tables("exp_passed").Rows(0)(0))
            CrystalReportViewer1.ReportSource = r


        End If
    End Sub
End Class