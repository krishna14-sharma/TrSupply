Public Class frmSearchTrbyVoucher
    Dim sql As String
    Private Sub frmSearchTrbyVoucher_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        sql = "select distinct vou_type from AreaTrData"
        GMod.DataSetRet(sql, "v_type")

        cmbVoucherType.DataSource = GMod.ds.Tables("v_type")
        cmbVoucherType.DisplayMember = "Vou_type"
    End Sub

    Private Sub btnShow_Click(sender As Object, e As EventArgs) Handles btnShow.Click
        sql = "Select isPosted,isAuth,Area,AreaCode,TRNo,convert(varchar,TrDate,103) TrDate,convert(varchar,HatchDate,103) HatchDate,convert(varchar,entrydate,103) entrydate,Code,CName, TrAmount,Bank_det,Pay_mode,bankdate,DD_No,Chick_type,Rate,Remarks,Pay_type from AreaTrData where session='" & GMod.Getsession(Now) & "' and vou_type ='" & cmbVoucherType.Text & "' and cast(vou_no as bigint) between " & TextBox1.Text & " and " & TextBox2.Text
        GMod.DataSetRet(sql, "voucerdata")
        dg.DataSource = GMod.ds.Tables("voucerdata")
    End Sub
End Class