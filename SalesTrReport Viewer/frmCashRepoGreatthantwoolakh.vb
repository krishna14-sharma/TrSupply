Public Class frmCashRepoGreatthantwoolakh

    Dim i As Integer
    Dim sql As String
    Private Sub frmCashRepoGreatthantwoolakh_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        sql = "select Code,Cname,sum(TrAmount) TrAmount ,bankdate from AreaTrData where session='" & GMod.Getsession(Now) & "'  and Pay_mode='CASH' and isAuth =0"
        Sql &= " group by Code,Cname,bankdate having sum(TrAmount) >= 200000"
        GMod.DataSetRet(sql, "CHECKCASH1")
        DataGridView1.DataSource = GMod.ds.Tables("CHECKCASH1")
    End Sub
End Class