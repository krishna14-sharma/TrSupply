Public Class FrmMDI

    Private Sub AreaWiseTrWiseReportToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AreaWiseTrWiseReportToolStripMenuItem.Click
        Dim t As New FrmAreaWiseReport
        t.MdiParent = Me
        t.Show()
    End Sub

    Private Sub ViewPhotoToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ViewPhotoToolStripMenuItem.Click
        Dim t As New frmAreaWisePhotoViewer
        t.MdiParent = Me
        t.Show()

    End Sub

    Private Sub SupplyDataToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SupplyDataToolStripMenuItem.Click
        Dim t As New FormSupply
        t.Show()
    End Sub

    Private Sub PostToAccountsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PostToAccountsToolStripMenuItem.Click
        Dim tfrmObjPosttoAcc As New frmPostToAccounts
        tfrmObjPosttoAcc.MdiParent = Me
        tfrmObjPosttoAcc.Show()
    End Sub

    Private Sub ViewUplodadPhotoToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ViewUplodadPhotoToolStripMenuItem.Click
        Dim t As New frmViewUploadedPhoto
        t.Show()
    End Sub

    Private Sub AreaWiseTrReportsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AreaWiseTrReportsToolStripMenuItem.Click
        Dim t As New frmAreaWiseReportDetails
        t.MdiParent = Me
        t.Show()
    End Sub

    Private Sub AreaWiseSupplyReportToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AreaWiseSupplyReportToolStripMenuItem.Click
        Dim t As New frmSupplyReportDetails
        t.MdiParent = Me
        t.Show()
    End Sub

    Private Sub DemandEntryReportToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DemandEntryReportToolStripMenuItem.Click
        Dim t As New frmDemandEntryReport
        t.MdiParent = Me
        t.Show()
    End Sub

    Private Sub HatchSupplyReportToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles HatchSupplyReportToolStripMenuItem.Click
        Dim t As New frmHatchSupplyReport
        t.MdiParent = Me
        t.Show()
    End Sub

    Private Sub ScheduleRateReportToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ScheduleRateReportToolStripMenuItem.Click
        Dim t As New frmScheduleRateReport
        t.MdiParent = Me
        t.Show()
    End Sub

    Private Sub TREditToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles TREditToolStripMenuItem.Click
        Dim t As New frmEditTR
        t.MdiParent = Me
        t.Show()
    End Sub

    Private Sub FrmMDI_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Application.Exit()
    End Sub
    Private Sub EditSupplyToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles EditSupplyToolStripMenuItem.Click
        Dim t As New frmEditSupply
        t.MdiParent = Me
        t.Show()
    End Sub

    Private Sub DMPostToAccountsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DMPostToAccountsToolStripMenuItem.Click
        Dim t As New frmDMPosting
        t.MdiParent = Me
        t.Show()
    End Sub


    Private Sub ShowImagesToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ShowImagesToolStripMenuItem.Click
        Dim t As New frmViewUploadedPhoto
        t.ShowDialog()
    End Sub

    Private Sub UserImagesToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles UserImagesToolStripMenuItem.Click
        Dim t As New frmImagesFromFireBase
        t.ShowDialog()
    End Sub

    Private Sub CashTRPostToAccountsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CashTRPostToAccountsToolStripMenuItem.Click
        Dim t As New frmPostToAccountsCashTR
        t.ShowDialog()
    End Sub
    Private Sub SearchTRByVoucherNumberToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SearchTRByVoucherNumberToolStripMenuItem.Click
        Dim t As New frmSearchTrbyVoucher
        t.ShowDialog()
    End Sub

    Private Sub ExpenseReportToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExpenseReportToolStripMenuItem.Click
        Dim t As New frmExpenseReport
        t.ShowDialog()
    End Sub

    Private Sub ExpensesDataPosstToAccountsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExpensesDataPosstToAccountsToolStripMenuItem.Click
        Dim t As New frmExpensesPostToAccounts
        t.ShowDialog()
    End Sub

    Private Sub EditExpenseToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles EditExpenseToolStripMenuItem.Click
        Dim t As New frmExpenses1
        t.ShowDialog()
    End Sub

    Private Sub GenerateCustomerHeadToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles GenerateCustomerHeadToolStripMenuItem1.Click
        Dim t As New frmGenerateCustomerHead
        t.ShowDialog()
    End Sub

    Private Sub DailyTRReprortToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DailyTRReprortToolStripMenuItem.Click
        Dim t As New frmDailyTrReport
        t.ShowDialog()
    End Sub

    Private Sub CashReport200000ToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CashReport200000ToolStripMenuItem.Click
        Dim t As New frmCashRepoGreatthantwoolakh
        t.ShowDialog()
    End Sub

    Private Sub EditDemadDataToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles EditDemadDataToolStripMenuItem.Click
        Dim t As New frmEditDemandData
        t.ShowDialog()
    End Sub

    Private Sub DailySchedulrReportToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DailySchedulrReportToolStripMenuItem.Click
        Dim t As New frmHatchReport
        t.ShowDialog()
    End Sub

    Private Sub DailyScheduleReportWithBalanceToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DailyScheduleReportWithBalanceToolStripMenuItem.Click
        Dim t As New frmHatchReportWihtBalance
        t.ShowDialog()
    End Sub

    Private Sub GenerateCustomerHeadToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles GenerateCustomerHeadToolStripMenuItem.Click

    End Sub

    '=====================================================================================
    '  MODERN SHELL: sidebar navigation (built from MenuStrip1), header, status bar, dashboard
    '  The original MenuStrip1 is kept (hidden) - every sidebar button simply calls
    '  PerformClick() on the matching menu item, so all existing handlers above still run.
    '=====================================================================================

    Private Class NavSection
        Public Header As Button
        Public Items As New List(Of Button)
        Public Collapsed As Boolean
    End Class

    Private ReadOnly _sections As New List(Of NavSection)
    Private _autoCollapsed As Boolean = False
    Private _activeNav As Button
    Private _mdiClient As MdiClient

    Private Const EM_SETCUEBANNER As Integer = &H1501
    <System.Runtime.InteropServices.DllImport("user32.dll", CharSet:=System.Runtime.InteropServices.CharSet.Unicode)> _
    Private Shared Function SendMessage(ByVal hWnd As IntPtr, ByVal msg As Integer, ByVal wParam As Integer, ByVal lParam As String) As IntPtr
    End Function

    Private Sub FrmMDI_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            ' Header / status bar text
            Dim user As String = If(String.IsNullOrEmpty(GMod.username), "User", GMod.username)
            lblUserName.Text = user
            tsslUser.Text = "User: " & user
            tsslServer.Text = "Server: " & ServerName()
            UpdateClock()
            tmrClock.Start()

            ' Status bar look
            ThemeManager.StyleToolStrip(StatusStrip1)
            For Each it As ToolStripItem In StatusStrip1.Items
                it.Font = AppTheme.UiFont(8.75!)
                it.Padding = New Padding(10, 0, 10, 0)
            Next

            ' MDI work area
            For Each c As Control In Me.Controls
                If TypeOf c Is MdiClient Then
                    _mdiClient = DirectCast(c, MdiClient)
                    _mdiClient.BackColor = AppTheme.Surface
                    RemoveClientEdge(_mdiClient)
                    AddHandler _mdiClient.Paint, AddressOf MdiClient_Paint
                    AddHandler _mdiClient.Resize, Sub(s, a) _mdiClient.Invalidate()
                End If
            Next

            BuildSidebar()
            SendMessage(txtNavSearch.Handle, EM_SETCUEBANNER, 1, "Search menu...")
        Catch ex As Exception
            ' The shell must always open, even if a cosmetic step fails.
        End Try
    End Sub

    <System.Runtime.InteropServices.DllImport("user32.dll")> _
    Private Shared Function GetWindowLong(ByVal hWnd As IntPtr, ByVal nIndex As Integer) As Integer
    End Function
    <System.Runtime.InteropServices.DllImport("user32.dll")> _
    Private Shared Function SetWindowLong(ByVal hWnd As IntPtr, ByVal nIndex As Integer, ByVal dwNewLong As Integer) As Integer
    End Function
    <System.Runtime.InteropServices.DllImport("user32.dll")> _
    Private Shared Function SetWindowPos(ByVal hWnd As IntPtr, ByVal hWndInsertAfter As IntPtr, ByVal x As Integer, ByVal y As Integer, ByVal cx As Integer, ByVal cy As Integer, ByVal flags As Integer) As Boolean
    End Function

    ''' <summary>Removes the sunken 3D border Windows draws around the MDI work area.</summary>
    Private Sub RemoveClientEdge(ByVal c As MdiClient)
        Try
            Const GWL_EXSTYLE As Integer = -20
            Const WS_EX_CLIENTEDGE As Integer = &H200
            Const SWP_FLAGS As Integer = &H1 Or &H2 Or &H4 Or &H10 Or &H20 ' NOSIZE|NOMOVE|NOZORDER|NOACTIVATE|FRAMECHANGED
            Dim ex As Integer = GetWindowLong(c.Handle, GWL_EXSTYLE)
            SetWindowLong(c.Handle, GWL_EXSTYLE, ex And Not WS_EX_CLIENTEDGE)
            SetWindowPos(c.Handle, IntPtr.Zero, 0, 0, 0, 0, SWP_FLAGS)
        Catch
        End Try
    End Sub

    Private Function ServerName() As String
        Try
            Dim b As New SqlClient.SqlConnectionStringBuilder(GMod.Connstr)
            Return b.DataSource & " / " & b.InitialCatalog
        Catch
            Return "-"
        End Try
    End Function

    ' ---------------------------------------------------------------- Sidebar
    Private Sub BuildSidebar()
        pnlNav.SuspendLayout()
        pnlNav.Controls.Clear()
        _sections.Clear()

        Dim ordered As New List(Of Control)
        For Each top As ToolStripItem In MenuStrip1.Items
            Dim topMenu As ToolStripMenuItem = TryCast(top, ToolStripMenuItem)
            If topMenu Is Nothing OrElse Not topMenu.Available Then Continue For

            Dim sec As New NavSection()
            sec.Header = MakeSectionHeader(topMenu.Text)
            sec.Header.Tag = sec
            ordered.Add(sec.Header)

            For Each child As ToolStripItem In topMenu.DropDownItems
                Dim mi As ToolStripMenuItem = TryCast(child, ToolStripMenuItem)
                If mi Is Nothing OrElse Not mi.Available Then Continue For
                Dim b As Button = MakeNavButton(mi)
                sec.Items.Add(b)
                ordered.Add(b)
            Next
            _sections.Add(sec)
        Next

        ' Dock=Top stacks in reverse order of addition
        For i As Integer = ordered.Count - 1 To 0 Step -1
            pnlNav.Controls.Add(ordered(i))
        Next

        ' Accordion: start with only the first section open
        For i As Integer = 0 To _sections.Count - 1
            SetSectionCollapsed(_sections(i), i > 0)
        Next
        pnlNav.ResumeLayout(True)
    End Sub

    Private Sub SetSectionCollapsed(ByVal sec As NavSection, ByVal collapsed As Boolean)
        sec.Collapsed = collapsed
        Dim name As String = sec.Header.Text.Substring(4)
        sec.Header.Text = If(collapsed, "▸   ", "▾   ") & name
        sec.Header.ForeColor = If(collapsed, Color.FromArgb(148, 163, 184), Color.White)
        For Each b As Button In sec.Items
            b.Visible = Not collapsed
        Next
    End Sub

    Private Function MakeSectionHeader(ByVal text As String) As Button
        Dim b As New Button()
        b.Text = "▾   " & text.ToUpperInvariant()
        b.Dock = DockStyle.Top
        b.Height = 38
        b.FlatStyle = FlatStyle.Flat
        b.FlatAppearance.BorderSize = 0
        b.FlatAppearance.MouseOverBackColor = AppTheme.Navy
        b.FlatAppearance.MouseDownBackColor = AppTheme.Navy
        b.BackColor = AppTheme.Navy
        b.ForeColor = Color.FromArgb(148, 163, 184)
        b.Font = AppTheme.UiSemibold(8.25!)
        b.TextAlign = ContentAlignment.BottomLeft
        b.Padding = New Padding(14, 0, 0, 4)
        b.Cursor = Cursors.Hand
        b.TabStop = False
        AddHandler b.Click, AddressOf SectionHeader_Click
        Return b
    End Function

    Private Function MakeNavButton(ByVal mi As ToolStripMenuItem) As Button
        Dim b As New Button()
        b.Text = mi.Text
        b.Tag = mi
        b.Dock = DockStyle.Top
        b.Height = 36
        b.FlatStyle = FlatStyle.Flat
        b.FlatAppearance.BorderSize = 0
        b.FlatAppearance.MouseOverBackColor = AppTheme.NavyLight
        b.FlatAppearance.MouseDownBackColor = AppTheme.NavyActive
        b.BackColor = AppTheme.Navy
        b.ForeColor = AppTheme.TextOnDark
        b.Font = AppTheme.UiFont(9.75!)
        b.TextAlign = ContentAlignment.MiddleLeft
        b.Padding = New Padding(30, 0, 8, 0)
        b.Cursor = Cursors.Hand
        b.TabStop = False
        b.Enabled = mi.Enabled
        AddHandler b.Click, AddressOf NavButton_Click
        AddHandler b.Paint, AddressOf NavButton_Paint
        Return b
    End Function

    Private Sub NavButton_Click(ByVal sender As Object, ByVal e As EventArgs)
        Dim b As Button = DirectCast(sender, Button)
        Dim mi As ToolStripMenuItem = DirectCast(b.Tag, ToolStripMenuItem)
        SetActiveNav(b)
        tsslStatus.Text = "Opening " & mi.Text & "..."
        Application.DoEvents()
        Try
            mi.PerformClick()
        Finally
            tsslStatus.Text = "Ready"
        End Try
    End Sub

    Private Sub SetActiveNav(ByVal b As Button)
        If _activeNav IsNot Nothing Then
            _activeNav.BackColor = AppTheme.Navy
            _activeNav.ForeColor = AppTheme.TextOnDark
            _activeNav.Font = AppTheme.UiFont(9.75!)
            _activeNav.Invalidate()
        End If
        _activeNav = b
        If b IsNot Nothing Then
            b.BackColor = AppTheme.NavyActive
            b.ForeColor = Color.White
            b.Font = AppTheme.UiSemibold(9.75!)
            b.Invalidate()
        End If
    End Sub

    Private Sub NavButton_Paint(ByVal sender As Object, ByVal e As PaintEventArgs)
        If sender Is _activeNav Then
            Using br As New SolidBrush(AppTheme.Amber)
                e.Graphics.FillRectangle(br, 0, 6, 4, DirectCast(sender, Control).Height - 12)
            End Using
        End If
    End Sub

    Private Sub SectionHeader_Click(ByVal sender As Object, ByVal e As EventArgs)
        If txtNavSearch.Text.Trim() <> "" Then Exit Sub
        Dim sec As NavSection = DirectCast(DirectCast(sender, Button).Tag, NavSection)
        Dim open As Boolean = sec.Collapsed
        pnlNav.SuspendLayout()
        ' Accordion: opening one section closes the others
        For Each other As NavSection In _sections
            SetSectionCollapsed(other, Not (open AndAlso other Is sec))
        Next
        pnlNav.ResumeLayout(True)
        pnlNav.ScrollControlIntoView(sec.Header)
    End Sub

    Private Sub txtNavSearch_TextChanged(sender As Object, e As EventArgs) Handles txtNavSearch.TextChanged
        Dim q As String = txtNavSearch.Text.Trim().ToLowerInvariant()
        pnlNav.SuspendLayout()
        For Each sec As NavSection In _sections
            Dim any As Boolean = False
            For Each b As Button In sec.Items
                Dim show As Boolean
                If q = "" Then
                    show = Not sec.Collapsed
                Else
                    show = b.Text.ToLowerInvariant().Contains(q) OrElse sec.Header.Text.ToLowerInvariant().Contains(q)
                End If
                b.Visible = show
                If show Then any = True
            Next
            sec.Header.Visible = (q = "") OrElse any
        Next
        pnlNav.ResumeLayout(True)
    End Sub

    Private Sub txtNavSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtNavSearch.KeyDown
        If e.KeyCode = Keys.Escape Then
            txtNavSearch.Clear()
            e.SuppressKeyPress = True
        ElseIf e.KeyCode = Keys.Enter Then
            ' Open the first visible match
            For Each sec As NavSection In _sections
                For Each b As Button In sec.Items
                    If b.Visible AndAlso b.Enabled Then
                        e.SuppressKeyPress = True
                        b.PerformClick()
                        Exit Sub
                    End If
                Next
            Next
        End If
    End Sub

    ' ---------------------------------------------------------------- Header
    Private Sub FrmMDI_MdiChildActivate(sender As Object, e As EventArgs) Handles Me.MdiChildActivate
        ' Run after the activation/close has completed so the child count is up to date.
        If Me.IsHandleCreated Then Me.BeginInvoke(New MethodInvoker(AddressOf UpdateHeader))
    End Sub

    Private Sub UpdateHeader()
        If Me.IsDisposed Then Exit Sub
        If Me.ActiveMdiChild Is Nothing Then
            lblPageTitle.Text = "Dashboard"
            lblPageSub.Text = "Online TR Reporting && Authorisation System"
        Else
            lblPageTitle.Text = Me.ActiveMdiChild.Text
            lblPageSub.Text = OpenChildCount().ToString() & " window(s) open"
        End If
        AutoFitSidebar()
        If _mdiClient IsNot Nothing Then _mdiClient.Invalidate()
    End Sub

    Private Function OpenChildCount() As Integer
        Dim n As Integer = 0
        For Each f As Form In Me.MdiChildren
            If Not f.IsDisposed AndAlso f.Visible Then n += 1
        Next
        Return n
    End Function

    ' ---------------------------------------------------------------- Sidebar show / hide
    Private Sub btnMenuToggle_Click(sender As Object, e As EventArgs) Handles btnMenuToggle.Click
        _autoCollapsed = False
        pnlSidebar.Visible = Not pnlSidebar.Visible
    End Sub

    ''' <summary>Screens were designed for the full window width. If one is wider than the
    ''' space left beside the sidebar, hide the sidebar automatically (the ☰ button brings it back).</summary>
    Private Sub AutoFitSidebar()
        If _mdiClient Is Nothing Then Exit Sub
        Dim child As Form = Me.ActiveMdiChild
        If child Is Nothing Then
            If _autoCollapsed Then
                pnlSidebar.Visible = True
                _autoCollapsed = False
            End If
            Exit Sub
        End If
        If pnlSidebar.Visible AndAlso child.WindowState <> FormWindowState.Minimized _
           AndAlso child.Width > _mdiClient.ClientSize.Width Then
            pnlSidebar.Visible = False
            _autoCollapsed = True
        End If
    End Sub

    Private Sub btnCascade_Click(sender As Object, e As EventArgs) Handles btnCascade.Click
        Me.LayoutMdi(MdiLayout.Cascade)
    End Sub

    Private Sub btnTile_Click(sender As Object, e As EventArgs) Handles btnTile.Click
        Me.LayoutMdi(MdiLayout.TileVertical)
    End Sub

    Private Sub btnCloseAll_Click(sender As Object, e As EventArgs) Handles btnCloseAll.Click
        For Each f As Form In Me.MdiChildren
            f.Close()
        Next
        SetActiveNav(Nothing)
    End Sub

    Private Sub pnlHeader_Paint(sender As Object, e As PaintEventArgs) Handles pnlHeader.Paint
        Using p As New Pen(AppTheme.Border)
            e.Graphics.DrawLine(p, 0, pnlHeader.Height - 1, pnlHeader.Width, pnlHeader.Height - 1)
        End Using
    End Sub

    Private Sub pnlAvatar_Paint(sender As Object, e As PaintEventArgs) Handles pnlAvatar.Paint
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
        g.TextRenderingHint = Drawing.Text.TextRenderingHint.ClearTypeGridFit
        Dim r As New Rectangle(0, 0, pnlAvatar.Width - 1, pnlAvatar.Height - 1)
        Using br As New SolidBrush(AppTheme.Accent)
            g.FillEllipse(br, r)
        End Using
        Using f As Font = AppTheme.UiSemibold(11.0!)
            TextRenderer.DrawText(g, Initials(lblUserName.Text), f, r, Color.White, TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)
        End Using
    End Sub

    Private Function Initials(ByVal name As String) As String
        Dim parts As String() = name.Split(New Char() {" "c, "."c, "_"c}, StringSplitOptions.RemoveEmptyEntries)
        If parts.Length = 0 Then Return "?"
        If parts.Length = 1 Then Return parts(0).Substring(0, Math.Min(2, parts(0).Length)).ToUpperInvariant()
        Return (parts(0).Substring(0, 1) & parts(1).Substring(0, 1)).ToUpperInvariant()
    End Function

    ' ---------------------------------------------------------------- Status bar clock
    Private Sub tmrClock_Tick(sender As Object, e As EventArgs) Handles tmrClock.Tick
        UpdateClock()
    End Sub

    Private Sub UpdateClock()
        tsslClock.Text = DateTime.Now.ToString("dd-MMM-yyyy  hh:mm tt")
        lblToday.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy")
    End Sub

    ' ---------------------------------------------------------------- Dashboard (MDI background)
    Private Sub MdiClient_Paint(ByVal sender As Object, ByVal e As PaintEventArgs)
        If OpenChildCount() > 0 Then Exit Sub
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
        g.TextRenderingHint = Drawing.Text.TextRenderingHint.ClearTypeGridFit

        Dim client As Rectangle = _mdiClient.ClientRectangle
        Dim cardW As Integer = Math.Min(860, client.Width - 64)
        If cardW < 300 Then Exit Sub
        Dim card As New Rectangle(32, 32, cardW, 230)

        ' Card with soft shadow
        Using sh As Drawing2D.GraphicsPath = RoundRect(New Rectangle(card.X, card.Y + 3, card.Width, card.Height), 12)
            Using br As New SolidBrush(Color.FromArgb(18, 15, 23, 42))
                g.FillPath(br, sh)
            End Using
        End Using
        Using path As Drawing2D.GraphicsPath = RoundRect(card, 12)
            Using br As New SolidBrush(Color.White)
                g.FillPath(br, path)
            End Using
            Using p As New Pen(AppTheme.Border)
                g.DrawPath(p, path)
            End Using
        End Using

        ' Amber accent
        Using br As New SolidBrush(AppTheme.Amber)
            g.FillRectangle(br, card.X + 32, card.Y + 34, 40, 4)
        End Using

        Dim user As String = If(String.IsNullOrEmpty(GMod.username), "", ", " & GMod.username)
        Using fTitle As Font = AppTheme.UiSemibold(20.0!), fBody As Font = AppTheme.UiFont(10.5!), fSmall As Font = AppTheme.UiFont(9.0!)
            TextRenderer.DrawText(g, Greeting() & user, fTitle, New Point(card.X + 28, card.Y + 48), AppTheme.Navy)
            TextRenderer.DrawText(g, "Select a module from the menu on the left to get started.", fBody, New Point(card.X + 32, card.Y + 96), AppTheme.TextMuted)
            TextRenderer.DrawText(g, "Tip: type in the search box above the menu and press Enter to open a screen quickly.", fSmall, New Point(card.X + 32, card.Y + 124), AppTheme.TextMuted)
            TextRenderer.DrawText(g, DateTime.Now.ToString("dddd, dd MMMM yyyy"), fSmall, New Point(card.X + 32, card.Y + 182), AppTheme.Accent)
        End Using

        ' Mascot image on the right of the card
        Dim img As Image = picLogo.Image
        If img IsNot Nothing AndAlso cardW > 620 Then
            g.InterpolationMode = Drawing2D.InterpolationMode.HighQualityBicubic
            g.DrawImage(img, New Rectangle(card.Right - 220, card.Y + 15, 200, 200))
        End If
    End Sub

    Private Function Greeting() As String
        Dim h As Integer = DateTime.Now.Hour
        If h < 12 Then Return "Good morning"
        If h < 17 Then Return "Good afternoon"
        Return "Good evening"
    End Function

    Private Function RoundRect(ByVal r As Rectangle, ByVal radius As Integer) As Drawing2D.GraphicsPath
        Dim d As Integer = radius * 2
        Dim p As New Drawing2D.GraphicsPath()
        p.AddArc(r.X, r.Y, d, d, 180, 90)
        p.AddArc(r.Right - d, r.Y, d, d, 270, 90)
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90)
        p.AddArc(r.X, r.Bottom - d, d, d, 90, 90)
        p.CloseFigure()
        Return p
    End Function
End Class
