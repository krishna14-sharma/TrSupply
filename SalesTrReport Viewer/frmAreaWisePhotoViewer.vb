Imports System.Data.SqlClient
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports CrystalDecisions.Web
Imports CrystalDecisions.ReportSource
Imports CrystalDecisions.CrystalReports
Imports System.IO
Imports System.Net
Imports System.Net.Mail
Public Class frmAreaWisePhotoViewer
    Dim sql As String
    Public email_id As String = ""
    Private Sub btnShow_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnShow.Click

        'select AreaEmailid from UserForApp where AreaCode = 'RP'
        sql = "Select distinct AreaCode From AreaTrData" ' where prefix ='CH'"
        GMod.DataSetRet(sql, "Areacode")
        'For k As Integer = 0 To GMod.ds.Tables("Areacode").Rows.Count - 1
        email_id = ""
        sql = "select AreaEmailId from UserForApp where AreaCode ='" & txtAreaCode.Text & "' and UserType='Sales'"
        GMod.DataSetRet(sql, "AreaEmailId")
        For z As Integer = 0 To GMod.ds.Tables("AreaEmailId").Rows.Count - 1
            If GMod.ds.Tables("AreaEmailId").Rows.Count > 0 Then
                email_id = email_id & GMod.ds.Tables("AreaEmailId").Rows(0)(0) & ","
            Else
                Exit Sub
            End If
        Next
        'MessageBox.Show(email_id)
        email_id = email_id + "phoenixhatchries@phoenixgrp.co.in"
        sql = "	select * from dbo.View_TrPrint where AreaCode ='" & txtAreaCode.Text & "' and isnull(isEmailed,0) = 0  and HatchDate between '" & DtpTrDate.Value.ToShortDateString & "' and '" & dthdate.Value.ToShortDateString & "'"
        GMod.DataSetRet(sql, "ViewTr")
        If GMod.ds.Tables("ViewTr").Rows.Count > 0 Then
            For i As Integer = 0 To GMod.ds.Tables("ViewTr").Rows.Count - 1
                Try
                    sql = "	select * from View_TrPrint Where Code= '" & GMod.ds.Tables("ViewTr").Rows(i)("Code") & "' and TRNo = '" & GMod.ds.Tables("ViewTr").Rows(i)("TRNo") & "'"
                    GMod.DataSetRet(sql, "WorkOrderShow")
                    Dim r As New Cr_VireTr
                    r.SetDataSource(GMod.ds.Tables("WorkOrderShow"))
                    CrPhotoViewer.ReportSource = r
                    ' MessageBox.Show("Ok...")
                    Try
                        'creating pdf
                        Dim str1 As String
                        str1 = GMod.ds.Tables("ViewTr").Rows(i)("Code")
                        Dim CrExportOptions As ExportOptions
                        Dim CrDiskFileDestinationOptions As New  _
                        DiskFileDestinationOptions()
                        Dim CrFormatTypeOptions As New PdfRtfWordFormatOptions()
                        CrDiskFileDestinationOptions.DiskFileName = System.Environment.CurrentDirectory & "\reports\" & GMod.session & "\" & str1 & ".pdf"
                        CrExportOptions = r.ExportOptions
                        With CrExportOptions
                            .ExportDestinationType = ExportDestinationType.DiskFile
                            .ExportFormatType = ExportFormatType.PortableDocFormat
                            .DestinationOptions = CrDiskFileDestinationOptions
                            .FormatOptions = CrFormatTypeOptions
                        End With
                        r.Export()
                        Dim ii As Integer
                        ''Loop for Time Delay..
                        ' For ii = 0 To 1000

                        ' Next
                        sendmail(str1)
                        'For j As Double = 0 To 100000

                        ' Next
                        '  MsgBox("Successfully Sent..")

                        sql = "	Update View_TrPrint  set isEmailed = 1 Where Code= '" & GMod.ds.Tables("ViewTr").Rows(i)("Code") & "' and TRNo = '" & GMod.ds.Tables("ViewTr").Rows(i)("TRNo") & "'"
                        GMod.SqlExecuteNonQuery(sql)

                    Catch ex As Exception
                        MsgBox(ex.ToString)
                    End Try

                Catch ex As Exception

                End Try
            Next
        Else

        End If

    End Sub
    Dim mail As MailMessage
    Private Sub sendmail(ByVal sid As String)

        Dim SmtpServer As New SmtpClient()
        SmtpServer.Credentials = New Net.NetworkCredential("phoenixhatchries@phoenixgrp.co.in", "ph#tr@dm")
        SmtpServer.Port = 587
        SmtpServer.Host = "smtp.gmail.com"
        SmtpServer.EnableSsl = True

        mail = New MailMessage()
        Dim email_add As String = ""
        Dim i As Integer
        Try
            mail.From = New MailAddress("phoenixhatchries@phoenixgrp.co.in", " PHOENIX HATCHRIES ", System.Text.Encoding.UTF8)
            'email_add += "krishnasharma14@gmail.com"
            'MsgBox(email_add)

            'email_add = "krishnasharma14@gmail.com"
            'If MessageBox.Show(email_add, "EMAIL id", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.Yes Then
            mail.To.Add(email_id)
            ' mail.Bcc.Add("gdubey@phoenixgrp.co.in,naresh@phoenixgrp.co.in")
            mail.Subject = sid & " TEMPORARY RECEIPT"
            mail.Body = "Download the attachments. Note: This is a system generated e-mail, please do not reply to it."
            '-----------------------
            listbox(sid)
            ''Dim str As String = "D:\projects\FaxToEmail\FaxToEmail\bin\Debug\fax_image\(*.jpg)|*.jpg"
            If ListBox1.Items.Count <> 0 Then
                For i = 0 To ListBox1.Items.Count - 1
                    mail.Attachments.Add(New Attachment(ListBox1.Items.Item(i)))
                    Dim F As Integer = FreeFile()
                    FileClose(F)
                Next
            Else
                Exit Sub
            End If
            ' mail.DeliveryNotificationOptions = DeliveryNotificationOptions.OnFailure
            'mail.ReplyTo = New MailAddress("krishnasharma14@gmail.com")
            SmtpServer.Send(mail)
            mail.Dispose()
            ' MsgBox("Successfully Sent..")
            'Else
            'MessageBox.Show("Email Send Cancel...")
            ' End If
        Catch ex As Exception
            'MsgBox(ex.ToString())
            ' txtAreaCode.Text = ex.Message.ToString
            MsgBox(ex.ToString)
            ListBox1.Items.Clear()
        End Try

    End Sub
    Sub listbox(ByVal lsid As String)

        ListBox1.Items.Clear()
        ' Dim folderInfo As New IO.DirectoryInfo("D:\projects\FaxToEmail\FaxToEmail\bin\Debug\fax_image")
        Dim folderInfo As New IO.DirectoryInfo(System.Environment.CurrentDirectory & "\reports\" & GMod.session)
        Dim arrFilesInFolder() As IO.FileInfo
        Dim fileInFolder As IO.FileInfo
        arrFilesInFolder = folderInfo.GetFiles(lsid & ".pdf")
        For Each fileInFolder In arrFilesInFolder
            '  ListBox1.Items.Add("D:\projects\FaxToEmail\FaxToEmail\bin\Debug\fax_image\" & fileInFolder.Name)
            ListBox1.Items.Add(System.Environment.CurrentDirectory & "\reports\" & GMod.session & "\" & fileInFolder.Name)
        Next

    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick

        btnShow_Click(sender, e)

    End Sub

    Private Sub frmAreaWisePhotoViewer_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Timer1.Start()

    End Sub
End Class