Public Class frmEditSupply

    Private Sub frmEditSupply_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        GMod.DataSetRet("select distinct Areaname,prefix from Area order by Areaname", "area")
        cmbArea.DataSource = GMod.ds.Tables("area")
        cmbArea.DisplayMember = "Areaname"

        cmbArePrefix.DataSource = GMod.ds.Tables("area")
        cmbArePrefix.DisplayMember = "prefix"


        GMod.DataSetRet("select * from [dbo].[Hatcheries]", "hatchery")
        cmbHatchery.DataSource = GMod.ds.Tables("hatchery")
        cmbHatchery.DisplayMember = "Hatcheryies"
        Button2.Enabled = False
        Button3.Enabled = False

    End Sub

    Private Sub btnShow_Click(sender As Object, e As EventArgs) Handles btnShow.Click
        If CheckBox1.Checked = False Then
            Dim sql As String
            sql = "Select Area,DMNo, DMDate,HatchDate,Code,CName,Chick_type,Rate,TotalChicks,Mortality,Hatchries,Remarks,id From AreaDMData where Area ='" & cmbArea.Text & "' and HatchDate between '" & DtpTrDateFrom.Value.ToShortDateString & "' and '" & DtpTrDateTo.Value.ToShortDateString & "' and session='" & GMod.Getsession(Now) & "'  and isnull(isposted,0)=0 order by HatchDate"
            GMod.DataSetRet(sql, "drep")
            dg.DataSource = GMod.ds.Tables("drep")
        Else
            Dim sql1 As String
            sql1 = "Select Area,DMNo,DMDate, HatchDate,Code,CName,Chick_type,Rate,TotalChicks,Mortality,Hatchries,Remarks,id From AreaDMData where Area ='" & cmbArea.Text & "' and Chick_type ='" & cmbType.Text & "' and HatchDate between '" & DtpTrDateFrom.Value.ToShortDateString & "' and '" & DtpTrDateTo.Value.ToShortDateString & "' and session='" & GMod.Getsession(Now) & "' and isnull(isposted,0)=0 order by HatchDate"
            Dim r As New CrSupplyReport1
            GMod.DataSetRet(sql1, "drep1")
            dg.DataSource = GMod.ds.Tables("drep1")
        End If
        fillCustomer()
    End Sub

    Private Sub dg_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dg.CellContentClick

    End Sub

    Private Sub dg_CellContentDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dg.CellContentDoubleClick
        Try
            Dim i As Integer
            i = e.RowIndex
            lblTrno.Text = dg(2, i).Value.ToString
            dtTrDate.Value = CDate(dg(3, i).Value.ToString)
            dtHatchDate.Value = CDate(dg(4, i).Value.ToString)
            cmbCode.Text = dg(5, i).Value.ToString

            txtTotalChicks.Text = dg(9, i).Value.ToString
            txtRate.Text = dg(8, i).Value.ToString
            txtMortality.Text = dg(10, i).Value.ToString

            cmbChicksType.Text = dg(7, i).Value.ToString
            cmbHatchery.Text = dg(11, i).Value.ToString
            txtRemarks.Text = dg(12, i).Value.ToString

            lblID.Text = dg(13, i).Value.ToString

            Button2.Enabled = True
            Button3.Enabled = True
        Catch ex As Exception

        End Try
    End Sub
    Dim sql, headtable As String
    Public Sub fillCustomer()
        headtable = "ACC_HEAD" & "_" & "PHHA" & "_" & GMod.Getsession(Now)

        sql = " select * from " & headtable & " where cmp_id='PHHA' and group_name='CUSTOMER'  and  left(account_code,2) ='" & cmbArePrefix.Text & "'"
        GMod.DataSetRet(sql, "aclistcr")

        cmbCode.DataSource = GMod.ds.Tables("aclistcr")
        cmbCode.DisplayMember = "account_code"

        cmbCustomer.DataSource = GMod.ds.Tables("aclistcr")
        cmbCustomer.DisplayMember = "account_head_name"
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Try

            If txtTotalChicks.Text = "" Then
                MessageBox.Show("Please Select a TR")
                Exit Sub
            End If

            If txtRate.Text = "" Then
                MessageBox.Show("Please Select a TR")
                Exit Sub
            End If

            sql = "update  [dbo].[AreaDMData] set "
            sql &= "HatchDate='" & dtHatchDate.Value.ToShortDateString & "',"
            sql &= "Code='" & cmbCode.Text & "',"
            sql &= "CName='" & cmbCustomer.Text & "',"
            

            sql &= "Chick_type='" & cmbChicksType.Text & "',"
            sql &= "Rate='" & Val(txtRate.Text) & "',"

            sql &= "TotalChicks='" & Val(txtTotalChicks.Text) & "',"
            sql &= "Remarks='" & txtRemarks.Text & "',"
            sql &= "Mortality='" & Val(txtMortality.Text) & "', "
            'Hatchries
            sql &= "Hatchries='" & cmbHatchery.Text & "' "
            sql &= "where id='" & lblID.Text & "'"
            Button2.Enabled = False
            MessageBox.Show(GMod.SqlExecuteNonQuery(sql))
            Button2.Enabled = False
            Button3.Enabled = False

            txtTotalChicks.Text = ""
            txtRate.Text = ""
            txtMortality.Text = ""
            lblID.Text = "0"


        Catch ex As Exception

        End Try
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Try

            If txtTotalChicks.Text = "" Then
                MessageBox.Show("Please Select a TR")
                Exit Sub
            End If

            If txtRate.Text = "" Then
                MessageBox.Show("Please Select a TR")
                Exit Sub
            End If

            sql = "update  [dbo].[AreaDMData] set "
            sql &= "HatchDate='" & dtHatchDate.Value.ToShortDateString & "',"
            sql &= "Code='CANCELLED',"
            sql &= "CName='CANCELLED',"


            sql &= "Chick_type='" & cmbChicksType.Text & "',"
            sql &= "Rate='" & Val("") & "',"

            sql &= "TotalChicks='" & Val("") & "',"
            sql &= "Remarks='CANCELLED BY HO',"
            sql &= "Mortality='" & Val("") & "', "
            'Hatchries
            sql &= "Hatchries='" & cmbHatchery.Text & "' "
            sql &= "where id='" & lblID.Text & "'"

            Button2.Enabled = False
            MessageBox.Show(GMod.SqlExecuteNonQuery(sql))
            Button2.Enabled = False
            Button3.Enabled = False

            txtTotalChicks.Text = ""
            txtRate.Text = ""
            txtMortality.Text = ""
            lblID.Text = "0"


        Catch ex As Exception

        End Try
    End Sub
End Class