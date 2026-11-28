Imports FireSharp.Config
Imports FireSharp.Response
Imports FireSharp.Interfaces

Imports System.Web.Script.Serialization
Imports System.IO
Imports System.ComponentModel
Imports System.Net

Public Class frmImagesFromFireBase

    Private fcon As New FirebaseConfig() With
       {
      .AuthSecret = "jNtNFT7UKGkipCtjQxpJEVcXccETbs3J0GXvvbyq",
      .BasePath = "https://phoenixsales-ca589-default-rtdb.firebaseio.com/"
    }

    Private client As IFirebaseClient

    Private Sub frmImagesFromFireBase_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            client = New FireSharp.FirebaseClient(fcon)
        Catch
            MessageBox.Show("there was a problem in the internet connection")
        End Try

        '

    End Sub
    Public Function ImageToBase64(image As Image)
        Using ms As New MemoryStream
            Dim Format As System.Drawing.Imaging.ImageFormat = Imaging.ImageFormat.Jpeg
            image.Save(ms, Format)

            Dim imageBtytes As Byte() = ms.ToArray()

            Dim base64String As String = Convert.ToBase64String(imageBtytes)

            Return base64String
        End Using
    End Function

    Public Function Base64ToImage(base64String As String)
        Dim imageBtytes As Byte() = Convert.FromBase64String(base64String)
        Dim ms As New MemoryStream(imageBtytes, 0, imageBtytes.Length)
        ms.Write(imageBtytes, 0, imageBtytes.Length)
        Dim image_1 As Image = System.Drawing.Image.FromStream(ms, True)
        Return image_1
    End Function

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim sql As String
        sql = "select * from Area_ImageFlutter where AreaCode = '" & TextBox1.Text & "'"

        GMod.DataSetRet(sql, "ImageFlutter")
        dgFlutter.DataSource = GMod.ds.Tables("ImageFlutter")



        'Dim res = client.Get("user_images/" + "-MPCv9ie2OVCdmWqLvmt")
        'Dim userImage As New UserImage
        'userImage = res.ResultAs(Of UserImage)()
        'Dim pb1 As New PictureBox
        'MessageBox.Show(userImage.url)
        'Dim url() As String = userImage.url.Split("?")
        'WebBrowser1.Navigate(userImage.url)


    End Sub

    Private Sub dgFlutter_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgFlutter.CellClick
        Try
            Dim i As Integer
            i = e.RowIndex
            dgFlutter(4, i).Value.ToString()

            Dim res = client.Get("user_images/" + dgFlutter(7, i).Value.ToString)
            Dim userImage As New UserImage
            userImage = res.ResultAs(Of UserImage)()
            Dim pb1 As New PictureBox
            'MessageBox.Show(userImage.url)
            Dim url() As String = userImage.url.Split("")
            WebBrowser1.Navigate(userImage.url)
        Catch ex As Exception

        End Try

    End Sub
End Class