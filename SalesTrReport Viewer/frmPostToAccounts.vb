Imports System.Data
Imports System.Data.SqlClient
Public Class frmposttoaccounts


    Private Sub btnshow_click(sender As Object, e As EventArgs) Handles btnShow.Click

        If ComboBox1.Text = "all area".ToUpper Then
            Dim sql As String = "select isauth,area,areacode,trno,convert(varchar,trdate,103) trdate,convert(varchar,hatchdate,103) hatchdate,convert(varchar,entrydate,103) entrydate,code,cname, tramount,bank_det,pay_mode,bankdate,dd_no,chick_type,rate,remarks,pay_type from areatrdata where isauth=1 and isnull(isposted,0)=0  and session='" & GMod.Getsession(Now) & "'  and pay_mode<>'cash' order by areacode, tridarea "    'where trdate='" & dtptrdate.text.tostring & "' "
            GMod.DataSetRet(sql, "allareatrposting")
            dg.DataSource = ds.Tables("allareatrposting")
        End If

        'selected area
        'by hatch date

        If ComboBox1.Text = "selected area".ToUpper Then
            Dim sql As String = "select isauth,area,areacode,trno,trdate,hatchdate,entrydate,code,cname, tramount,bank_det,pay_mode,bankdate,dd_no,chick_type,rate,remarks,pay_type from areatrdata where areacode='" & txtAreaCode.Text & "' and isauth=1 and isnull(isposted,0)=0 and session='" & GMod.Getsession(Now) & "'  and pay_mode<>'cash' order by areacode, tridarea "
            GMod.DataSetRet(sql, "selectedareatrposting")
            dg.DataSource = ds.Tables("selectedareatrposting")
        End If

        If ComboBox1.Text = "by hatch date".ToUpper Then
            Dim sql As String = "select isauth,area,areacode,trno,trdate,hatchdate,entrydate,code,cname, tramount,bank_det,pay_mode,bankdate,dd_no,chick_type,rate,remarks,pay_type from areatrdata where hatchdate='" & DtpTrDate.Text.ToString & "' and isauth=1 and isnull(isposted,0) =0 and session='" & GMod.Getsession(Now) & "'  and pay_mode<>'cash' order by areacode, tridarea "
            GMod.DataSetRet(sql, "hatchdatrposting")
            dg.DataSource = ds.Tables("hatchdatrposting")
        End If


    End Sub
    Dim i As Integer
    Dim sql, narration, vou_date As String
    Private Sub button1_click(sender As Object, e As EventArgs) Handles Button1.Click
        tablename = "ventry" & "_" & "phha" & "_" & GMod.Getsession(Now)
        'by  #tr no. 002# dt. 02/apr/19# cash#sheetal#advance payment
        Dim vouno, getvouno As Integer
        sql = "select isnull(max(cast(vou_no as numeric(18,0))),0) + 1 from " & tablename & " where vou_type = '" & cmbVoucherType.Text & "'"
        GMod.DataSetRet(sql, "vnor")
        getvouno = CInt(ds.Tables("vnor").Rows(0)(0).ToString)
        Dim counter As Integer = 0

        Try
            For i = 0 To dg.Rows.Count - 1
                If dg(0, i).Value = 1 Then
                    'genetraing voucher no
                    ' gmod.ventry
                    vouno = getvouno + counter
                    'dim dd() as string
                    'dd = dg(7, i).value.tostring().split("/")
                    'vou_date = dd(1) & "/" & dd(0) & "/" & dd(2)

                    narration = "by tr no " & dg(4, i).Value & " dt." & dg(5, i).Value & " # ht dt" & dg(6, i).Value & " # " & dg(11, i).Value & " # " & dg(12, i).Value & "#  dt." & dg(13, i).Value & dg(14, i).Value & "#" & dg(15, i).Value

                    sql = "insert into " & tablename & "(cmp_id, uname, entry_id, vou_no, vou_type, vou_date, acc_head_code, "
                    sql &= "acc_head, dramt, cramt, pay_mode, cheque_no, narration, group_name) values("
                    sql &= "'phha',"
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
                    sql &= "'" & dg(14, i).Value & "',"
                    sql &= "'" & narration & "',"
                    sql &= "'customer')"
                    GMod.SqlExecuteNonQuery(sql)

                    sql = "insert into " & tablename & "(cmp_id, uname, entry_id, vou_no, vou_type, vou_date, acc_head_code, "
                    sql &= "acc_head, cramt, dramt, pay_mode, cheque_no, narration, group_name) values("
                    sql &= "'phha',"
                    sql &= "'" & GMod.username & "',"
                    sql &= "'0',"
                    sql &= "'" & vouno & "',"
                    sql &= "'" & cmbVoucherType.Text & "',"
                    sql &= "'" & dtpPostingDate.Value.ToShortDateString & "',"
                    sql &= "'" & cmbBankCode.Text & "',"
                    sql &= "'" & cmbbankHead.Text & "',"
                    sql &= "'0',"
                    sql &= "'" & dg(10, i).Value & "',"
                    sql &= "'-',"
                    sql &= "'" & dg(14, i).Value & "',"
                    sql &= "'" & narration & "',"
                    sql &= "'-')"
                    GMod.SqlExecuteNonQuery(sql)

                    MessageBox.Show(vouno)
                    counter = counter + 1
                    sql = "update areatrdata set isposted=1 , vou_no= '" & vouno & "',vou_type = '" & cmbVoucherType.Text & "' where trno= '" & dg(4, i).Value & "'"
                    GMod.SqlExecuteNonQuery(sql)
                End If
            Next
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
        btnshow_click(sender, e)
        vouno = 0
        counter = 0
        getvouno = 0
        MessageBox.Show("posted to accounts successfully ")
    End Sub
    Dim tablename, vouno As String
    Dim headtable As String

    Private Sub frmposttoaccounts_load(sender As Object, e As EventArgs) Handles MyBase.Load

        tablename = "ventry" & "_" & "phha" & "_" & GMod.Getsession(Now)
        sql = "select vtype from vtype where cmp_id='phha'  and (vtype like '%cr voucher%'  or  vtype like '%receipt%' or  vtype like '%freceipt%') and vtype not like 'sale cr'  and session = '" & GMod.Getsession(Now) & "'"
        GMod.DataSetRet(sql, "crvt")
        cmbVoucherType.DataSource = GMod.ds.Tables("crvt")
        cmbVoucherType.DisplayMember = "vtype"

        headtable = "acc_head" & "_" & "phha" & "_" & GMod.Getsession(Now)

        sql = " select * from " & headtable & " where cmp_id='phha' and group_name='bank' and credit_days = 9 "
        GMod.DataSetRet(sql, "aclistcr")

        cmbBankCode.DataSource = GMod.ds.Tables("aclistcr")
        cmbBankCode.DisplayMember = "account_code"

        cmbbankHead.DataSource = GMod.ds.Tables("aclistcr")
        cmbbankHead.DisplayMember = "account_head_name"




    End Sub

    Private Sub datetimepicker1_valuechanged(sender As Object, e As EventArgs) Handles dtpPostingDate.ValueChanged

    End Sub
    Private Sub label4_click(sender As Object, e As EventArgs) Handles Label4.Click

    End Sub

    Private Sub radiobutton2_checkedchanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub radiobutton1_checkedchanged(sender As Object, e As EventArgs) Handles RadioButton1.CheckedChanged
        If RadioButton1.Checked = True Then
            CrystalReportViewer1.BringToFront()
        End If
    End Sub

    Private Sub button2_click(sender As Object, e As EventArgs) Handles Button2.Click
        If ComboBox1.Text = "all area".ToUpper Then
            Dim sql As String = "select isauth,area,areacode,trno,convert(varchar,trdate,103) trdate,convert(varchar,hatchdate,103) hatchdate,convert(varchar,entrydate,103) entrydate,code,cname, tramount,bank_det,pay_mode,bankdate,dd_no,chick_type,rate,remarks,pay_type from areatrdata where isauth=1 and isnull(isposted,0)=0   and pay_mode<>'cash' order by tridarea" 'where trdate='" & dtptrdate.text.tostring & "' "
            GMod.DataSetRet(sql, "allarea")
            Dim cr As New CrAreaWiseTrReport
            cr.SetDataSource(ds.Tables("allarea"))
            CrystalReportViewer1.ReportSource = cr
        End If

        'selected area
        'by hatch date

        If ComboBox1.Text = "selected area".ToUpper Then
            Dim sql As String = "select isauth,area,areacode,trno,trdate,hatchdate,entrydate,code,cname, tramount,bank_det,pay_mode,bankdate,dd_no,chick_type,rate,remarks,pay_type from areatrdata where areacode='" & txtAreaCode.Text & "' and isauth=1 and isnull(isposted,0)=0  and pay_mode<>'cash' order by tridarea"
            GMod.DataSetRet(sql, "allarea")
            Dim cr As New CrAreaWiseTrReport
            cr.SetDataSource(ds.Tables("allarea"))
            CrystalReportViewer1.ReportSource = cr
        End If

        If ComboBox1.Text = "by hatch date".ToUpper Then
            Dim sql As String = "select isauth,area,areacode,trno,trdate,hatchdate,entrydate,code,cname, tramount,bank_det,pay_mode,bankdate,dd_no,chick_type,rate,remarks,pay_type from areatrdata where hatchdate='" & DtpTrDate.Text.ToString & "' and isauth=1 and isnull(isposted,0) =0 and pay_mode<>'cash'  order by tridarea"
            GMod.DataSetRet(sql, "allarea")
            Dim cr As New CrAreaWiseTrReport
            cr.SetDataSource(ds.Tables("allarea"))
            CrystalReportViewer1.ReportSource = cr
        End If

        'area and hatch date

        If ComboBox1.Text = "area and hatch date" Then
            Dim sql As String = "select isauth,area,areacode,trno,trdate,hatchdate,entrydate,code,cname, tramount,bank_det,pay_mode,bankdate,dd_no,chick_type,rate,remarks,pay_type from areatrdata where hatchdate='" & DtpTrDate.Text.ToString & "' and isauth=1 and isnull(isposted,0) =0 and areacode='" & txtAreaCode.Text & "'  and pay_mode<>'cash' order by tridarea"
            GMod.DataSetRet(sql, "hatchdatrposting")
            ' dg.datasource = ds.tables("hatchdatrposting")
            Dim cr As New CrAreaWiseTrReport
            cr.SetDataSource(ds.Tables("allarea"))
            CrystalReportViewer1.ReportSource = cr
        End If
    End Sub



    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        tablename = "ventry_phha_" & GMod.Getsession(Now)

        Dim vouno, getvouno As Integer
        Dim counter As Integer = 0
        Dim voucherList As String = ""

        '---------------- GET NEXT VOUCHER ----------------'
        sql = "select isnull(max(cast(vou_no as numeric(18,0))),0) + 1 from " & tablename & " where vou_type = @type"

        If GMod.SqlConn.State = ConnectionState.Closed Then
            GMod.SqlConn.Open()
        End If
        Dim cmdGet As New SqlCommand(sql, GMod.SqlConn)
        cmdGet.Parameters.AddWithValue("@type", cmbVoucherType.Text)
        getvouno = Convert.ToInt32(cmdGet.ExecuteScalar())

        '---------------- START TRANSACTION ----------------'
        Dim trans As SqlTransaction = GMod.SqlConn.BeginTransaction()
        Try
            For i = 0 To dg.Rows.Count - 1
                If dg(0, i).Value = 1 Then
                    vouno = getvouno + counter
                    narration = "by tr no " & dg(4, i).Value & _
                                " dt." & dg(5, i).Value & _
                                " # ht dt" & dg(6, i).Value & _
                                " # " & dg(11, i).Value & _
                                " # " & dg(12, i).Value & _
                                "# dt." & dg(13, i).Value & dg(14, i).Value & _
                                "#" & dg(15, i).Value
                    '---------------- INSERT DR ----------------'
                    Dim cmdDr As New SqlCommand("insert into " & tablename & " " & _
                        "(cmp_id, uname, entry_id, vou_no, vou_type, vou_date, acc_head_code, acc_head, dramt, cramt, pay_mode, cheque_no, narration, group_name) " & _
                        "values('phha',@user,'0',@vou,@type,@date,@code,@head,'0',@amt,'-','-',@nar,'customer')", GMod.SqlConn, trans)

                    cmdDr.Parameters.AddWithValue("@user", GMod.username)
                    cmdDr.Parameters.AddWithValue("@vou", vouno)
                    cmdDr.Parameters.AddWithValue("@type", cmbVoucherType.Text)
                    cmdDr.Parameters.AddWithValue("@date", dtpPostingDate.Value.ToString("yyyy-MM-dd"))
                    cmdDr.Parameters.AddWithValue("@code", dg(8, i).Value)
                    cmdDr.Parameters.AddWithValue("@head", dg(9, i).Value)
                    cmdDr.Parameters.AddWithValue("@amt", dg(10, i).Value)
                    cmdDr.Parameters.AddWithValue("@nar", narration)
                    cmdDr.ExecuteNonQuery()

                    '---------------- INSERT CR ----------------'
                    Dim cmdCr As New SqlCommand("insert into " & tablename & " " & _
                        "(cmp_id, uname, entry_id, vou_no, vou_type, vou_date, acc_head_code, acc_head, cramt, dramt, pay_mode, cheque_no, narration, group_name) " & _
                        "values('phha',@user,'0',@vou,@type,@date,@code,@head,'0',@amt,'-','-',@nar,'-')", GMod.SqlConn, trans)
                    cmdCr.Parameters.AddWithValue("@user", GMod.username)
                    cmdCr.Parameters.AddWithValue("@vou", vouno)
                    cmdCr.Parameters.AddWithValue("@type", cmbVoucherType.Text)
                    cmdCr.Parameters.AddWithValue("@date", dtpPostingDate.Value.ToString("yyyy-MM-dd"))
                    cmdCr.Parameters.AddWithValue("@code", cmbBankCode.Text)
                    cmdCr.Parameters.AddWithValue("@head", cmbbankHead.Text)
                    cmdCr.Parameters.AddWithValue("@amt", dg(10, i).Value)
                    cmdCr.Parameters.AddWithValue("@nar", narration)
                    cmdCr.ExecuteNonQuery()

                    '---------------- UPDATE ----------------'
                    Dim cmdUpd As New SqlCommand("update areatrdata set isposted=1, vou_no=@vou, vou_type=@type where trno=@trno", GMod.SqlConn, trans)

                    cmdUpd.Parameters.AddWithValue("@vou", vouno)
                    cmdUpd.Parameters.AddWithValue("@type", cmbVoucherType.Text)
                    cmdUpd.Parameters.AddWithValue("@trno", dg(4, i).Value)
                    cmdUpd.ExecuteNonQuery()

                    '---------------- STORE VOUCHER ----------------'
                    voucherList &= vouno.ToString() & ", "

                    counter = counter + 1
                End If
            Next

            '---------------- COMMIT ----------------'
            trans.Commit()
            GMod.SqlConn.Close()
            'Remove last comma
            If voucherList <> "" Then
                voucherList = voucherList.Substring(0, voucherList.Length - 2)
            End If

            MessageBox.Show("Posted Successfully" & vbCrLf & "Voucher No(s): " & voucherList)

        Catch ex As Exception
            trans.Rollback()
            If GMod.SqlConn.State = ConnectionState.Open Then
                GMod.SqlConn.Close()
            End If
            MessageBox.Show("Error: " & ex.Message)
        End Try

        btnshow_click(sender, e)

        vouno = 0
        counter = 0
        getvouno = 0
    End Sub
End Class