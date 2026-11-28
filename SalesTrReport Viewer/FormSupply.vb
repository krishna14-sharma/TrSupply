Public Class FormSupply
    Dim sql As String
    Dim i As Integer
    Private Sub txtAreaCode_TextChanged(sender As Object, e As EventArgs)
        'sql = "Select Area,DMNo, DMDate,HatchDate,Code,CName,Chick_type,Rate,TotalChicks,Mortality,Hatchries,Remarks,isAuth From AreaDMData where AreaCode ='" & txtAreaCode.Text & "'" 'd HatchDate between '" & DtpTrDateFrom.Value.ToShortDateString & "' and '" & DtpTrDateTo.Value.ToShortDateString & "' order by HatchDate"

        ' sql = "Select * from AreaDMData where AreaCode='" & txtAreaCode.Text & "' "
        'GMod.DataSetRet(sql, "supply")
        'dg.DataSource = ds.Tables("supply")
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        For i = 0 To dg.Rows.Count - 1
            If dg(0, i).Value = 1 Then
                sql = "Update AreaDMData Set isAuth=1 Where DMNo= '" & dg(2, i).Value & "'"
                GMod.SqlExecuteNonQuery(Sql)
            End If
        Next
        MessageBox.Show("Authorised Successfully")

    End Sub

    Private Sub btnShow_Click(sender As Object, e As EventArgs) Handles btnShow.Click
        Dim birdCategory As String = ""

        If cmbChicksType.Text = "Broiler" OrElse cmbChicksType.Text = "Broiler(M)" Then
            birdCategory = "'Broiler','Broiler(M)'"

        ElseIf cmbChicksType.Text = "Layer" Then
            birdCategory = "'Layer'"
        Else
            birdCategory = "'Cockrel'"
        End If


        If ComboBox1.Text = "ALL AREA" Then
            ' Dim sql As String = "Select isAuth,Area,AreaCode,TRNo,convert(varchar,TrDate,103) TrDate,convert(varchar,HatchDate,103) HatchDate,convert(varchar,entrydate,103) entrydate,Code,CName, TrAmount,Bank_det,Pay_mode,bankdate,DD_No,Chick_type,Rate,Remarks,Pay_type from AreaTrData where isAuth=1 and isnull(isPosted,0)=0 and pay_mode <>'CASH'" 'Where TrDate='" & DtpTrDate.Text.ToString & "' "
            sql = "Select Area,DMNo, DMDate, convert(varchar,HatchDate,103) HatchDate,Code,CName,Chick_type,Rate,TotalChicks,Mortality,Hatchries,Remarks,isAuth,HatchDate From AreaDMData where Chick_type in (" & birdCategory & ") and session='" & GMod.Getsession(Now) & "'  and isnull(isAuth,0)=0 order by dmidarea"
            GMod.DataSetRet(sql, "allAreadm")
            dg.DataSource = ds.Tables("allAreadm")
        End If

        'SELECTED AREA
        'BY HATCH DATE

        If ComboBox1.Text = "SELECTED AREA" Then
            ' Dim sql As String = "Select isAuth,Area,AreaCode,TRNo,TrDate, convert(varchar,HatchDate,103) HatchDate,entrydate,Code,CName, TrAmount,Bank_det,Pay_mode,bankdate,DD_No,Chick_type,Rate,Remarks,Pay_type from AreaTrData Where AreaCode='" & txtAreaCode.Text & "' and isAuth=1 and isnull(isPosted,0)=0"
            sql = "Select Area,DMNo, DMDate, convert(varchar,HatchDate,103) HatchDate,Code,CName,Chick_type,Rate,TotalChicks,Mortality,Hatchries,Remarks,isAuth From AreaDMData where  AreaCode = '" & txtAreaCode.Text & "' and Chick_type in (" & birdCategory & ") and session='" & GMod.Getsession(Now) & "'  and isnull(isAuth,0)=0 order by dmidarea"
            GMod.DataSetRet(sql, "SelectedAreadm")
            dg.DataSource = ds.Tables("SelectedAreadm")
        End If

        If ComboBox1.Text = "BY HATCH DATE" Then
            ' Dim sql As String = "Select isAuth,Area,AreaCode,TRNo,TrDate, convert(varchar,HatchDate,103) HatchDate,entrydate,Code,CName, TrAmount,Bank_det,Pay_mode,bankdate,DD_No,Chick_type,Rate,Remarks,Pay_type from AreaTrData Where HatchDate='" & DtpTrDate.Text.ToString & "' and isAuth=1 and isnull(isPosted,0) =0"
            'sql = "Select Area,DMNo, DMDate, convert(varchar,HatchDate,103) HatchDate,Code,CName,Chick_type,Rate,TotalChicks,Mortality,Hatchries,Remarks,isAuth From AreaDMData where isAuth=1 and isnull(isPosted,0)=0 "
            sql = "Select Area,DMNo, DMDate, convert(varchar,HatchDate,103) HatchDate,Code,CName,Chick_type,Rate,TotalChicks,"
            sql &= " Mortality,Hatchries,Remarks,isAuth,HatchDate From AreaDMData where HatchDate "
            sql &= " between '" & DtpTrDate.Value.ToShortDateString & "' and '" & dthdate.Value.ToShortDateString & "' and "
            sql &= "  Chick_type in (" & birdCategory & ") and session='" & GMod.Getsession(Now) & "' and isnull(isAuth,0)=" & isAuth & "  and Hatchries = '" & CmbHatchries.Text & "' order by dmidarea"
            GMod.DataSetRet(sql, "hatchdatedm")
            dg.DataSource = ds.Tables("hatchdatedm")
        End If

        If ComboBox1.Text = "SELECT AREA AND HATCH DATE" Then
            sql = "Select Area,DMNo, DMDate, convert(varchar,HatchDate,103) HatchDate,Code,CName,Chick_type,Rate,TotalChicks,"
            sql &= " Mortality,Hatchries,Remarks,isAuth,HatchDate From AreaDMData where HatchDate between '" & DtpTrDate.Value.ToShortDateString & "' "
            sql &= " and '" & dthdate.Value.ToShortDateString & "' and Chick_type in (" & birdCategory & ") and AreaCode = '" & txtAreaCode.Text & "' "
            sql &= " and session='" & GMod.Getsession(Now) & "' and isnull(isAuth,0)=0 and Hatchries = '" & CmbHatchries.Text & "' order by dmidarea"
            GMod.DataSetRet(sql, "areahatchdatedm")
            dg.DataSource = ds.Tables("areahatchdatedm")
        End If

        'DM BETWEEN
        If ComboBox1.Text = "DM BETWEEN" Then
            sql = "Select Area,DMNo, DMDate, convert(varchar,HatchDate,103) HatchDate,Code,CName,Chick_type,Rate,TotalChicks,Mortality,Hatchries,Remarks,isAuth,HatchDate From AreaDMData where dmidarea between '" & Val(dm1.Text) & "' and '" & Val(dm2.Text) & "' and Chick_type in (" & birdCategory & ") and AreaCode = '" & txtAreaCode.Text & "' and session='" & GMod.Getsession(Now) & "'  and isnull(isAuth,0)=0 order by dmidarea"
            GMod.DataSetRet(sql, "areahatchdatedm")
            dg.DataSource = ds.Tables("areahatchdatedm")
        End If

    End Sub
    Private Sub RadioButton1_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton1.CheckedChanged
        CrystalReportViewer1.BringToFront()
    End Sub
    Dim isAuth As Integer = 1
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim birdCategory As String = ""

        If cmbChicksType.Text = "Broiler" OrElse cmbChicksType.Text = "Broiler(M)" Then
            birdCategory = "'Broiler','Broiler(M)'"

        ElseIf cmbChicksType.Text = "Layer" Then
            birdCategory = "'Layer'"
        Else
            birdCategory = "'Cockrel'"
        End If


        If ComboBox1.Text = "ALL AREA" Then
            ' Dim sql As String = "Select isAuth,Area,AreaCode,TRNo,convert(varchar,TrDate,103) TrDate,convert(varchar,HatchDate,103) HatchDate,convert(varchar,entrydate,103) entrydate,Code,CName, TrAmount,Bank_det,Pay_mode,bankdate,DD_No,Chick_type,Rate,Remarks,Pay_type from AreaTrData where isAuth=1 and isnull(isPosted,0)=0 and pay_mode <>'CASH'" 'Where TrDate='" & DtpTrDate.Text.ToString & "' "
            sql = "Select Area,DMNo, DMDate, convert(varchar,HatchDate,103) HatchDate,Code,CName,Chick_type,Rate,TotalChicks,Mortality,Hatchries,Remarks,isAuth,HatchDate From AreaDMData where Chick_type in (" & birdCategory & ") and session='" & GMod.Getsession(Now) & "' order by dmidarea"
            GMod.DataSetRet(sql, "allAreadm")
            ' dg.DataSource = ds.Tables("allAreadm")
            Dim Crrep As New CrSupplyReport1
            Crrep.SetDataSource(ds.Tables("allAreadm"))
            CrystalReportViewer1.ReportSource = Crrep

        End If

        'SELECTED AREA
        'BY HATCH DATE

        If ComboBox1.Text = "SELECTED AREA" Then
            ' Dim sql As String = "Select isAuth,Area,AreaCode,TRNo,TrDate, convert(varchar,HatchDate,103) HatchDate,entrydate,Code,CName, TrAmount,Bank_det,Pay_mode,bankdate,DD_No,Chick_type,Rate,Remarks,Pay_type from AreaTrData Where AreaCode='" & txtAreaCode.Text & "' and isAuth=1 and isnull(isPosted,0)=0"
            sql = "Select Area,DMNo, DMDate, convert(varchar,HatchDate,103) HatchDate,Code,CName,Chick_type,Rate, TotalChicks,Mortality,Hatchries,Remarks,isAuth From AreaDMData where  AreaCode = '" & txtAreaCode.Text & "' and Chick_type in (" & birdCategory & ") and session='" & GMod.Getsession(Now) & "' order by dmidarea"
            GMod.DataSetRet(sql, "SelectedAreadm")
            ' dg.DataSource = ds.Tables("SelectedAreadm")
            Dim Crrep As New CrSupplyReport1
            Crrep.SetDataSource(ds.Tables("SelectedAreadm"))
            CrystalReportViewer1.ReportSource = Crrep
        End If

        If ComboBox1.Text = "BY HATCH DATE" Then
            ' Dim sql As String = "Select isAuth,Area,AreaCode,TRNo,TrDate, convert(varchar,HatchDate,103) HatchDate,entrydate,Code,CName, TrAmount,Bank_det,Pay_mode,bankdate,DD_No,Chick_type,Rate,Remarks,Pay_type from AreaTrData Where HatchDate='" & DtpTrDate.Text.ToString & "' and isAuth=1 and isnull(isPosted,0) =0"
            'sql = "Select Area,DMNo, DMDate, convert(varchar,HatchDate,103) HatchDate,Code,CName,Chick_type,Rate,TotalChicks,Mortality,Hatchries,Remarks,isAuth From AreaDMData where isAuth=1 and isnull(isPosted,0)=0 "
            sql = "Select Area,DMNo, DMDate, convert(varchar,HatchDate,103) HatchDate,Code,CName,Chick_type,Rate,TotalChicks,"
            sql &= " Mortality,Hatchries,Remarks,isAuth,HatchDate From AreaDMData where HatchDate "
            sql &= " between '" & DtpTrDate.Value.ToShortDateString & "' and '" & dthdate.Value.ToShortDateString & "' and "
            sql &= "  Chick_type in (" & birdCategory & ") and session='" & GMod.Getsession(Now) & "' and isnull(isAuth,0)=" & isAuth & "  and Hatchries = '" & CmbHatchries.Text & "' order by Area,dmidarea"

            GMod.DataSetRet(sql, "hatchdatedm")
            'dg.DataSource = ds.Tables("hatchdatedm")
            Dim Crrep As New CrSupplyReport1
            Crrep.SetDataSource(ds.Tables("hatchdatedm"))
            CrystalReportViewer1.ReportSource = Crrep

        End If


        If ComboBox1.Text = "SELECT AREA AND HATCH DATE" Then
            sql = "Select Area,DMNo, DMDate, convert(varchar,HatchDate,103) HatchDate,Code,CName,Chick_type,Rate,TotalChicks,Mortality,Hatchries,"
            sql &= " Remarks,isAuth,HatchDate From AreaDMData where HatchDate "
            sql &= " between '" & DtpTrDate.Value.ToShortDateString & "' and '" & dthdate.Value.ToShortDateString & "'"
            sql &= " and Chick_type in (" & birdCategory & ") and AreaCode = '" & txtAreaCode.Text & "' and session='" & GMod.Getsession(Now) & "'  and Hatchries= '" & CmbHatchries.Text & "' order by dmidarea"
            GMod.DataSetRet(sql, "areahatchdatedm")
            ' dg.DataSource = ds.Tables("areahatchdatedm")

            Dim Crrep As New CrSupplyReport1
            Crrep.SetDataSource(ds.Tables("areahatchdatedm"))
            CrystalReportViewer1.ReportSource = Crrep

        End If


        'DM BETWEEN
        If ComboBox1.Text = "DM BETWEEN" Then
            sql = "Select Area,DMNo, DMDate, convert(varchar,HatchDate,103) HatchDate,Code,CName,Chick_type,Rate,TotalChicks,Mortality,Hatchries,Remarks,isAuth,HatchDate From AreaDMData where dmidarea between '" & Val(dm1.Text) & "' and '" & Val(dm2.Text) & "' and Chick_type in (" & birdCategory & ") and AreaCode = '" & txtAreaCode.Text & "' and session='" & GMod.Getsession(Now) & "' order by dmidarea"
            GMod.DataSetRet(sql, "areahatchdatedm")

            Dim Crrep As New CrSupplyReport1
            Crrep.SetDataSource(ds.Tables("areahatchdatedm"))
            CrystalReportViewer1.ReportSource = Crrep


        End If
    End Sub

    Private Sub FormSupply_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'CmbHatchries
        sql = "select distinct Hatchries from AreaDMData where session='" & GMod.Getsession(Now) & "'"
        GMod.DataSetRet(sql, "Hatchries")
        CmbHatchries.DataSource = ds.Tables("Hatchries")
        CmbHatchries.DisplayMember = "Hatchries"
    End Sub

    Private Sub ChkIsAuth_CheckedChanged(sender As Object, e As EventArgs) Handles ChkIsAuth.CheckedChanged
        If ChkIsAuth.Checked = True Then
            isAuth = 1
        ElseIf ChkIsAuth.Checked = False Then
            isAuth = 0
        End If
    End Sub
End Class