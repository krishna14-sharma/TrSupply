Imports System.Data.Sql
Imports System.Data.SqlClient

Public Class Form1

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Dim cn As SqlConnection
            cn = New SqlConnection
            cn.ConnectionString = GMod.Connstr
            cn.Open()
            Dim cmd As New System.Data.SqlClient.SqlCommand("select Img From Area_image")

            cmd.Connection = cn
            cmd.CommandType = CommandType.Text
            Dim ImgStream As New IO.MemoryStream(CType(cmd.ExecuteScalar, Byte()))
            PictureBox1.Image = Image.FromStream(ImgStream)
            ImgStream.Dispose()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try

       


    End Sub
End Class