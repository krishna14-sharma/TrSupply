Public Class FrmAreaWiseReport
    Dim isAuth As Integer
    Dim x As Integer
    Private Sub btnShow1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnShow1.Click

        If ComboBox1.Text = "ALL AREA" Then
          
            Dim sql As String = "Select isAuth,Area,AreaCode,TRNo,TrDate,HatchDate,entrydate,Code,CName, TrAmount,Bank_det,Pay_mode,bankdate,DD_No,Chick_type,Rate,Remarks from AreaTrData  where session='" & GMod.Getsession(Now) & "' and isAuth in ('" & isAuth & "','" & x & "')   and pay_mode in ('" & pay_mode & "') order by tridarea" 'Where TrDate='" & DtpTrDate.Text.ToString & "' "
            GMod.DataSetRet(sql, "allAreatr")
            dg.DataSource = ds.Tables("allAreatr")
        End If

        'SELECTED AREA
        'BY HATCH DATE

        If ComboBox1.Text = "SELECTED AREA" Then
            Dim sql As String = "Select isAuth,Area,AreaCode,TRNo,TrDate,HatchDate,entrydate,Code,CName, TrAmount,Bank_det,Pay_mode,bankdate,DD_No,Chick_type,Rate,Remarks from AreaTrData Where AreaCode='" & txtAreaCode.Text & "'  and session='" & GMod.Getsession(Now) & "' and isAuth in ('" & isAuth & "','" & x & "')  and pay_mode in ('" & pay_mode & "') order by tridarea "
            GMod.DataSetRet(sql, "SelectedArea")
            dg.DataSource = ds.Tables("SelectedArea")
        End If

        If ComboBox1.Text = "BY HATCH DATE" Then
            Dim sql As String = "Select isAuth,Area,AreaCode,TRNo,TrDate,HatchDate,entrydate,Code,CName, TrAmount,Bank_det,Pay_mode,bankdate,DD_No,Chick_type,Rate,Remarks from AreaTrData Where HatchDate='" & DtpTrDate.Text.ToString & "' and session='" & GMod.Getsession(Now) & "' and isAuth in ('" & isAuth & "','" & x & "')  and pay_mode in ('" & pay_mode & "') order by tridarea"
            GMod.DataSetRet(sql, "hatchdatetr")
            dg.DataSource = ds.Tables("hatchdatetr")
        End If

        'SELECT AREA AND HATCH DATE
        If ComboBox1.Text = "SELECT AREA AND HATCH DATE" Then
            Dim sql As String = "Select isAuth,Area,AreaCode,TRNo,TrDate,HatchDate,entrydate,Code,CName, TrAmount,Bank_det,Pay_mode,bankdate,DD_No,Chick_type,Rate,Remarks from AreaTrData Where AreaCode='" & txtAreaCode.Text & "' and HatchDate='" & DtpTrDate.Text.ToString & "' and session='" & GMod.Getsession(Now) & "' and isAuth in ('" & isAuth & "','" & x & "')  and pay_mode in ('" & pay_mode & "') order by tridarea "
            GMod.DataSetRet(sql, "areahatchdatetr")
            dg.DataSource = ds.Tables("areahatchdatetr")
        End If

        'TR NO BETWEEN
        If ComboBox1.Text = "TR NO BETWEEN" Then
            Dim sql As String = "Select isAuth,Area,AreaCode,TRNo,TrDate,HatchDate,entrydate,Code,CName, TrAmount,Bank_det,Pay_mode,bankdate,DD_No,Chick_type,Rate,Remarks from AreaTrData Where AreaCode='" & txtAreaCode.Text & "' and tridarea between '" & Val(tr1.Text) & "' and '" & Val(tr2.Text) & "' and session='" & GMod.Getsession(Now) & "' and isAuth in ('" & isAuth & "','" & x & "')  and pay_mode in ('" & pay_mode & "') order by tridarea "
            GMod.DataSetRet(sql, "areahatchdatetr")
            dg.DataSource = ds.Tables("areahatchdatetr")
        End If

        'ALL AREA-BANK DET
        'ALL AREA-TRANS TYPE
        'TR NO BETWEEN-BANK DET
        'TR NO BETWEEN-TRANS TYPE
        'ALL AREA-BANK DET-TRANSTYPE

        'ALL AREA-BANK DET
        If ComboBox1.Text = "ALL AREA-BANK DET" Then
            Dim sql As String = "Select isAuth,Area,AreaCode,TRNo,TrDate,HatchDate,entrydate,Code,CName, TrAmount,Bank_det,Pay_mode,bankdate,DD_No,Chick_type,Rate,Remarks from AreaTrData  where session='" & GMod.Getsession(Now) & "' and isAuth in ('" & isAuth & "','" & x & "')   and pay_mode in ('" & pay_mode & "') and bank_det = '" & cmbBank_det.Text & "'   order by tridarea" 'Where TrDate='" & DtpTrDate.Text.ToString & "' "
            GMod.DataSetRet(sql, "allAreatr")
            dg.DataSource = ds.Tables("allAreatr")
        End If
        'ALL AREA-TRANS TYPE
        If ComboBox1.Text = "ALL AREA-TRANS TYPE" Then
            Dim sql As String = "Select isAuth,Area,AreaCode,TRNo,TrDate,HatchDate,entrydate,Code,CName, TrAmount,Bank_det,Pay_mode,bankdate,DD_No,Chick_type,Rate,Remarks from AreaTrData  where session='" & GMod.Getsession(Now) & "' and isAuth in ('" & isAuth & "','" & x & "')   and pay_mode in ('" & pay_mode & "') and Pay_mode = '" & cmbPayMode.Text & "'   order by tridarea" 'Where TrDate='" & DtpTrDate.Text.ToString & "' "
            GMod.DataSetRet(sql, "allAreatr")
            dg.DataSource = ds.Tables("allAreatr")
        End If

        'R NO BETWEEN-TRANS TYPE
        If ComboBox1.Text = "'TR NO BETWEEN-BANK DET" Then
            Dim sql As String = "Select isAuth,Area,AreaCode,TRNo,TrDate,HatchDate,entrydate,Code,CName, TrAmount,Bank_det,Pay_mode,bankdate,DD_No,Chick_type,Rate,Remarks from AreaTrData Where AreaCode='" & txtAreaCode.Text & "' and tridarea between '" & Val(tr1.Text) & "' and '" & Val(tr2.Text) & "' and session='" & GMod.Getsession(Now) & "' and isAuth in ('" & isAuth & "','" & x & "')  and pay_mode in ('" & pay_mode & "') and bank_det = '" & cmbBank_det.Text & "'  order by tridarea "
            GMod.DataSetRet(sql, "areahatchdatetr")
            dg.DataSource = ds.Tables("areahatchdatetr")
        End If

        'TR NO BETWEEN-TRANS TYPE
        If ComboBox1.Text = "'TR NO BETWEEN-TRANS TYPE" Then
            Dim sql As String = "Select isAuth,Area,AreaCode,TRNo,TrDate,HatchDate,entrydate,Code,CName, TrAmount,Bank_det,Pay_mode,bankdate,DD_No,Chick_type,Rate,Remarks from AreaTrData Where AreaCode='" & txtAreaCode.Text & "' and tridarea between '" & Val(tr1.Text) & "' and '" & Val(tr2.Text) & "' and session='" & GMod.Getsession(Now) & "' and isAuth in ('" & isAuth & "','" & x & "')  and pay_mode in ('" & pay_mode & "') and Pay_mode = '" & cmbPayMode.Text & "'  order by tridarea "
            GMod.DataSetRet(sql, "areahatchdatetr")
            dg.DataSource = ds.Tables("areahatchdatetr")
        End If

        'ALL AREA-BANK DET-TRANSTYPE
        If ComboBox1.Text = "ALL AREA-BANK DET-TRANSTYPE" Then
            Dim sql As String = "Select isAuth,Area,AreaCode,TRNo,TrDate,HatchDate,entrydate,Code,CName, TrAmount,Bank_det,Pay_mode,bankdate,DD_No,Chick_type,Rate,Remarks from AreaTrData  where session='" & GMod.Getsession(Now) & "' and isAuth in ('" & isAuth & "','" & x & "')   and pay_mode in ('" & pay_mode & "') and bank_det = '" & cmbBank_det.Text & "'   and pay_mode = '" & cmbPayMode.Text & "'  order by tridarea" 'Where TrDate='" & DtpTrDate.Text.ToString & "' "
            GMod.DataSetRet(sql, "allAreatr")
            dg.DataSource = ds.Tables("allAreatr")
        End If
    End Sub

    Private Sub FrmAreaWiseReport_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        chkAll_CheckedChanged(sender, e)
        fillbankdet()
        transtype()
    End Sub

    Private Sub txtAreaCode_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

        'Dim sql As String = "Select * from AreaTrData where AreaCode='" & txtAreaCode.Text & "' "
        'God.DataSetRet(sql, "ar")
        'dg.DataSource = ds.Tables("ar")

    End Sub
    Dim i As Integer
    Dim sql As String
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        sql = "select Code,Cname,sum(TrAmount),bankdate from AreaTrData where session='" & GMod.Getsession(Now) & "'  and Pay_mode='CASH' and isAuth =0"
        sql &= " group by Code,Cname,bankdate having sum(TrAmount) >= 200000"
        GMod.DataSetRet(sql, "CHECKCASH")
        If GMod.ds.Tables("CHECKCASH").Rows.Count > 0 Then
            MsgBox("Error in cash desposite amount is greater than two lakh", MsgBoxStyle.OkOnly)
            Exit Sub
        End If


        For i = 0 To dg.Rows.Count - 1
            If dg(0, i).Value = 1 Then
                sql = "Update AreaTrData Set isAuth=1, AuthBy = '" & GMod.username & "' Where TrNo= '" & dg(4, i).Value & "' and session='" & GMod.Getsession(Now) & "'"
                GMod.SqlExecuteNonQuery(sql)
            End If
        Next
        MessageBox.Show("Authorised Successfully")

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click

        For i = 0 To dg.Rows.Count - 1
            If dg(0, i).Value = 1 Then
                sql = "Update AreaTrData Set isAuth=0,AuthBy ='' Where TrNo= '" & dg(4, i).Value & "' and isnull(isPosted,0)=0 and session='" & GMod.Getsession(Now) & "'"
                GMod.SqlExecuteNonQuery(sql)
            End If
        Next
        MessageBox.Show("UN-Authorised Successfully")

    End Sub

    Private Sub btnShow_Click(sender As Object, e As EventArgs) Handles btnShow1.Click

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        If ComboBox1.Text = "ALL AREA" Then
            Dim sql As String = "Select isAuth,Area,AreaCode,TRNo,TrDate,HatchDate,entrydate,Code,CName, TrAmount,Bank_det,Pay_mode,bankdate,DD_No,Chick_type,Rate,Remarks from AreaTrData  where isAuth=1 and session='" & GMod.Getsession(Now) & "' and isAuth in ('" & isAuth & "','" & x & "')  and pay_mode in ('" & pay_mode & "') order by tridarea" 'Where TrDate='" & DtpTrDate.Text.ToString & "' "
            GMod.DataSetRet(sql, "allAreatr")
            ' dg.DataSource = ds.Tables("allAreatr")

            Dim CRtR As New CrAreaWiseTrReport
            CRtR.SetDataSource(ds.Tables("allAreatr"))
            CrystalReportViewer1.ReportSource = CRtR
        End If

        'SELECTED AREA
        'BY HATCH DATE

        If ComboBox1.Text = "SELECTED AREA" Then
            Dim sql As String = "Select isAuth,Area,AreaCode,TRNo,TrDate,HatchDate,entrydate,Code,CName, TrAmount,Bank_det,Pay_mode,bankdate,DD_No,Chick_type,Rate,Remarks from AreaTrData Where AreaCode='" & txtAreaCode.Text & "' and isAuth=1  and session='" & GMod.Getsession(Now) & "' and isAuth in ('" & isAuth & "','" & x & "')  and pay_mode in ('" & pay_mode & "') order by tridarea "
            GMod.DataSetRet(sql, "SelectedArea")
            ' dg.DataSource = ds.Tables("SelectedArea")

            Dim CRtR As New CrAreaWiseTrReport
            CRtR.SetDataSource(ds.Tables("SelectedArea"))
            CrystalReportViewer1.ReportSource = CRtR
        End If

        If ComboBox1.Text = "BY HATCH DATE" Then
            Dim sql As String = "Select isAuth,Area,AreaCode,TRNo,TrDate,HatchDate,entrydate,Code,CName, TrAmount,Bank_det,Pay_mode,bankdate,DD_No,Chick_type,Rate,Remarks from AreaTrData Where HatchDate='" & DtpTrDate.Text.ToString & "' and isAuth=1 and session='" & GMod.Getsession(Now) & "' and isAuth in ('" & isAuth & "','" & x & "')  and pay_mode in ('" & pay_mode & "') order by tridarea"
            GMod.DataSetRet(sql, "hatchdatetr")
            'dg.DataSource = ds.Tables("hatchdatetr")

            Dim CRtR As New CrAreaWiseTrReport
            CRtR.SetDataSource(ds.Tables("hatchdatetr"))
            CrystalReportViewer1.ReportSource = CRtR
        End If

        'SELECT AREA AND HATCH DATE
        If ComboBox1.Text = "SELECT AREA AND HATCH DATE" Then
            Dim sql As String = "Select isAuth,Area,AreaCode,TRNo,TrDate,HatchDate,entrydate,Code,CName, TrAmount,Bank_det,Pay_mode,bankdate,DD_No,Chick_type,Rate,Remarks from AreaTrData Where AreaCode='" & txtAreaCode.Text & "' and HatchDate='" & DtpTrDate.Text.ToString & "'  and isAuth=1 and session='" & GMod.Getsession(Now) & "' and isAuth in ('" & isAuth & "','" & x & "')  and pay_mode in ('" & pay_mode & "') order by tridarea"
            GMod.DataSetRet(sql, "areahatchdatetr")
            'dg.DataSource = ds.Tables("areahatchdatetr")

            Dim CRtR As New CrAreaWiseTrReport
            CRtR.SetDataSource(ds.Tables("hatchdatetr"))
            CrystalReportViewer1.ReportSource = CRtR
        End If

        'TR NO BETWEEN
        If ComboBox1.Text = "TR NO BETWEEN" Then
            Dim sql As String = "Select isAuth,Area,AreaCode,TRNo,TrDate,HatchDate,entrydate,Code,CName, TrAmount,Bank_det,Pay_mode,bankdate,DD_No,Chick_type,Rate,Remarks from AreaTrData Where AreaCode='" & txtAreaCode.Text & "' and tridarea between '" & Val(tr1.Text) & "' and '" & Val(tr2.Text) & "' and session='" & GMod.Getsession(Now) & "' and isAuth in ('" & isAuth & "','" & x & "')  and pay_mode in ('" & pay_mode & "') order by tridarea "
            GMod.DataSetRet(sql, "areahatchdatetr")
            'dg.DataSource = ds.Tables("areahatchdatetr")
            Dim CRtR As New CrAreaWiseTrReport
            CRtR.SetDataSource(ds.Tables("areahatchdatetr"))
            CrystalReportViewer1.ReportSource = CRtR
        End If
    End Sub

    Private Sub RadioButton2_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton2.CheckedChanged
        CrystalReportViewer1.BringToFront()
    End Sub

    Private Sub ComboBox2_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox2.SelectedIndexChanged
        'ALL()
        'IS_AUT()
        'UN_AUTH()

        If ComboBox2.Text = "ALL" Then
            isAuth = 1
            x = 0
        End If

        If ComboBox2.Text = "IS_AUT" Then
            isAuth = 1
            x = 10
        End If

        If ComboBox2.Text = "UN_AUTH" Then
            isAuth = 0
            x = 10
        End If
    End Sub

    Private Sub ComboBox2_Leave(sender As Object, e As EventArgs) Handles ComboBox2.Leave
        If ComboBox2.Text = "ALL" Then
            isAuth = 1
            x = 0
        End If

        If ComboBox2.Text = "IS_AUT" Then
            isAuth = 1
            x = 10
        End If

        If ComboBox2.Text = "UN_AUTH" Then
            isAuth = 0
            x = 10
        End If
    End Sub
    Dim pay_mode As String = "NEFT','CHEQUE','RTGS','TRANSFER"
    Private Sub cnkCash_CheckedChanged(sender As Object, e As EventArgs) Handles chkCash.CheckedChanged
        If chkCash.Checked = True Then
            pay_mode = "CASH"
        Else
            pay_mode = "NEFT','CHEQUE','RTGS','TRANSFER"
        End If
    End Sub

    Private Sub chkAll_CheckedChanged(sender As Object, e As EventArgs) Handles chkAll.CheckedChanged
        If chkAll.Checked = True Then
            pay_mode = "NEFT','CHEQUE','RTGS','TRANSFER','CASH"
        Else
            pay_mode = "NEFT','CHEQUE','RTGS','TRANSFER"
        End If
    End Sub


    Sub fillbankdet()
        sql = " select distinct Bank_det from AreaTrData where session='" & GMod.Getsession(Now) & "'"
        GMod.DataSetRet(sql, "Bank_det")
        cmbBank_det.DataSource = ds.Tables("Bank_det")
        cmbBank_det.DisplayMember = "Bank_det"
    End Sub


    Sub transtype()
        sql = " select distinct Pay_mode from AreaTrData where session='" & GMod.Getsession(Now) & "'"
        GMod.DataSetRet(sql, "Pay_mode")
        cmbPayMode.DataSource = ds.Tables("Pay_mode")
        cmbPayMode.DisplayMember = "Pay_mode"
    End Sub
End Class
