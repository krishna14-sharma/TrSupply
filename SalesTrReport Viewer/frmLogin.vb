Imports System.Runtime.InteropServices

Public Class frmLogin
    Dim Sql As String

    ' ---- Borderless window: drop shadow + drag-to-move ----
    <DllImport("user32.dll")> _
    Private Shared Function ReleaseCapture() As Boolean
    End Function
    <DllImport("user32.dll")> _
    Private Shared Function SendMessage(ByVal hWnd As IntPtr, ByVal msg As Integer, ByVal wParam As Integer, ByVal lParam As Integer) As IntPtr
    End Function
    Private Const WM_NCLBUTTONDOWN As Integer = &HA1
    Private Const HTCAPTION As Integer = 2
    Private Const CS_DROPSHADOW As Integer = &H20000

    Protected Overrides ReadOnly Property CreateParams As CreateParams
        Get
            Dim cp As CreateParams = MyBase.CreateParams
            cp.ClassStyle = cp.ClassStyle Or CS_DROPSHADOW
            Return cp
        End Get
    End Property

    Private Sub DragWindow(ByVal sender As Object, ByVal e As MouseEventArgs) Handles MyBase.MouseDown, pnlBrand.MouseDown, PictureBox1.MouseDown, Label1.MouseDown, lblBrandSub.MouseDown, lblWelcome.MouseDown, lblSignIn.MouseDown
        If e.Button = MouseButtons.Left Then
            ReleaseCapture()
            SendMessage(Me.Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0)
        End If
    End Sub

    Protected Overrides Sub OnPaint(ByVal e As PaintEventArgs)
        MyBase.OnPaint(e)
        ' Thin outline around the borderless window
        Using p As New Pen(AppTheme.Border)
            e.Graphics.DrawRectangle(p, 0, 0, Me.ClientSize.Width - 1, Me.ClientSize.Height - 1)
        End Using
    End Sub

    ' ---- Sign in ----
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        lblError.Text = ""
        If txtUserName.Text.Trim() = "" Then
            ShowError("Please enter your user name.", txtUserName)
            Exit Sub
        End If
        If textPassword.Text = "" Then
            ShowError("Please enter your password.", textPassword)
            Exit Sub
        End If

        Sql = "Select * from UserForApp where UserNAme = '" & SqlSafe(txtUserName.Text) & "' and Password ='" & SqlSafe(textPassword.Text) & "'"

        Dim oldText As String = Button1.Text
        Button1.Enabled = False
        Button1.Text = "SIGNING IN..."
        Me.Cursor = Cursors.WaitCursor
        Application.DoEvents()
        Try
            GMod.DataSetRet(Sql, "LoginTrdata")
        Finally
            Me.Cursor = Cursors.Default
            Button1.Text = oldText
            Button1.Enabled = True
        End Try

        If GMod.ds.Tables.Contains("LoginTrdata") AndAlso GMod.ds.Tables("LoginTrdata").Rows.Count > 0 Then
            GMod.username = txtUserName.Text
            Dim t As New FrmMDI
            t.Show()
            Me.Hide()
        Else
            ShowError("Invalid user name or password.", textPassword)
            textPassword.SelectAll()
        End If
    End Sub

    Private Sub ShowError(ByVal msg As String, ByVal focusTo As Control)
        lblError.Text = msg
        focusTo.Focus()
    End Sub

    ' Escapes single quotes so names / passwords containing ' work and cannot alter the query.
    Private Function SqlSafe(ByVal value As String) As String
        Return value.Replace("'", "''")
    End Function

    Private Sub frmLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.ActiveControl = txtUserName
    End Sub

    ' ---- Small UI touches ----
    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub btnClose_MouseEnter(sender As Object, e As EventArgs) Handles btnClose.MouseEnter
        btnClose.ForeColor = Color.White
    End Sub

    Private Sub btnClose_MouseLeave(sender As Object, e As EventArgs) Handles btnClose.MouseLeave
        btnClose.ForeColor = AppTheme.TextMuted
    End Sub

    Private Sub chkShowPassword_CheckedChanged(sender As Object, e As EventArgs) Handles chkShowPassword.CheckedChanged
        textPassword.PasswordChar = If(chkShowPassword.Checked, ControlChars.NullChar, ChrW(9679))
    End Sub

    Private Sub Input_Enter(sender As Object, e As EventArgs) Handles txtUserName.Enter, textPassword.Enter
        If sender Is txtUserName Then pnlUserLine.BackColor = AppTheme.Accent Else pnlPassLine.BackColor = AppTheme.Accent
    End Sub

    Private Sub Input_Leave(sender As Object, e As EventArgs) Handles txtUserName.Leave, textPassword.Leave
        If sender Is txtUserName Then pnlUserLine.BackColor = AppTheme.Border Else pnlPassLine.BackColor = AppTheme.Border
    End Sub

    Private Sub Input_TextChanged(sender As Object, e As EventArgs) Handles txtUserName.TextChanged, textPassword.TextChanged
        If lblError.Text <> "" Then lblError.Text = ""
    End Sub
End Class
