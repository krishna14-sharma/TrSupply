Imports System.Data
Imports System.Data.SqlClient
Module GMod
    
    ' Public Connstr As String = "Data Source=192.168.0.130;Initial Catalog=PhxGroupERP;User ID=sa;pwd=Ph@hoenix#g;Connect Timeout=6000"
    Public Connstr As String = "Data Source=192.168.0.130,3759;Initial Catalog=PhxGroupERP;User ID=sa;pwd=Ph@hoenix#g;Connect Timeout=6000"

    Public SqlConn As New SqlConnection(Connstr)
   
    Public reader As SqlDataReader
    Public ds As New DataSet
  

    Public session As String
    Public Cmpid As String
    Public CmpName As String
    Public username As String
    Public ACC_HEAD As String
    Public VENTRY As String
    Public Voutype As String
    Public cust As String
    Public Vou_no As String
    Public Vou_Code As String
    Public role As String
    Public vat_type As String

    Public BrandName As String
    Public ItemName As String
    Public Type As String
    Public Location As String

    Public ClickVou_Type As String


    Public Sub DataSetRet(ByVal sql As String, ByVal tablename As String)
        Try
            ds.Tables(tablename).Clear()
            ds.Tables(tablename).Rows.Clear()
        Catch ex As Exception

        End Try

        Try
            'SqlConn.ConnectionString = Connstr
            Dim adp As New SqlDataAdapter(sql, Connstr)
            adp.Fill(ds, tablename)
            adp.Dispose()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            'frmserver.Show()
        End Try
    End Sub
    Public Function SqlExecuteNonQuery(ByVal sql As String) As String
        Dim retval As String = ""
        If SqlConn.State = ConnectionState.Closed Then
            SqlConn.ConnectionString = Connstr
            SqlConn.Open()
        End If

        Dim sqlcmd As New SqlCommand(sql, SqlConn)
        Try
            sqlcmd.ExecuteNonQuery()
            retval = "SUCCESS"
        Catch ex As Exception
            retval = ex.Message
        End Try
        sqlcmd.Dispose()
        If SqlConn.State = ConnectionState.Open Then SqlConn.Close()
        Return retval
    End Function
  
    'Public Function getsession(ByVal d As Date) As String
    '    If d.Month > 3 Then
    '        Return Format(d.Year Mod 100, "00") & Format((d.Year + 1) Mod 100, "00")
    '    Else
    '        Return Format((d.Year - 1) Mod 100, "00") & Format(d.Year Mod 100, "00")
    '    End If
    'End Function

    Public Function getTime() As String
        Dim systime As String
        systime = Now().ToShortTimeString
        Return systime
    End Function
    Public Function getDate() As String
        Dim sysdate As String
        sysdate = Now().ToShortDateString
        Return sysdate
    End Function
    Public Function EncryptionStr(ByVal strval As String, ByVal isencrypt As Boolean) As String
        Dim lenstr, i, t, addval As Integer
        Dim chr1, tmpstr As String
        tmpstr = ""
        lenstr = Len(strval)
        If isencrypt = True Then
            addval = 11
        Else
            addval = -11
        End If
        For i = 0 To lenstr - 1
            chr1 = strval.Substring(i, 1)
            t = Asc(chr1) + addval
            tmpstr = tmpstr + chr(t).ToString
        Next
        EncryptionStr = tmpstr
    End Function

    Public Function Getsession(ByVal statusdate As DateTime) As String
        Dim year, x As Integer
        Dim yearstrsuff, yearstrpfx As String
        If statusdate.Month > 3 Then
            year = statusdate.Year
            x = year + 1
            yearstrsuff = year.ToString.Substring(2, 2)
            yearstrpfx = x.ToString.Substring(2, 2)
            Return yearstrsuff & yearstrpfx
        Else
            year = statusdate.Year - 1
            x = year + 1
            yearstrsuff = year.ToString.Substring(2, 2)
            yearstrpfx = x.ToString.Substring(2, 2)
            Return yearstrsuff & yearstrpfx
        End If
    End Function

End Module


'=====================================================================================
'  UI THEME ENGINE
'  -----------------------------------------------------------------------------------
'  Gives every screen in the application a consistent, modern look without changing
'  any business logic:
'    * AppTheme              - colour palette and fonts (change colours here only)
'    * ThemedForm            - base class for all forms; applies the theme on Load
'    * ThemeManager          - styles labels, buttons, grids, inputs, menus, etc.
'    * ModernToolStripRenderer - flat renderer for MenuStrip / StatusStrip / ToolStrip
'
'  Every form now "Inherits ThemedForm" (in its .Designer.vb). To opt a single form
'  out, change it back to "Inherits System.Windows.Forms.Form".
'=====================================================================================

Public NotInheritable Class AppTheme
    Private Sub New()
    End Sub

    ' ---- Brand / chrome ----
    Public Shared ReadOnly Navy As Color = Color.FromArgb(20, 33, 61)
    Public Shared ReadOnly NavyLight As Color = Color.FromArgb(33, 50, 86)
    Public Shared ReadOnly NavyActive As Color = Color.FromArgb(44, 66, 112)
    Public Shared ReadOnly Amber As Color = Color.FromArgb(245, 158, 11)

    ' ---- Actions ----
    Public Shared ReadOnly Accent As Color = Color.FromArgb(37, 99, 235)
    Public Shared ReadOnly AccentHover As Color = Color.FromArgb(29, 78, 216)
    Public Shared ReadOnly AccentPressed As Color = Color.FromArgb(30, 64, 175)
    Public Shared ReadOnly Success As Color = Color.FromArgb(22, 163, 74)
    Public Shared ReadOnly SuccessHover As Color = Color.FromArgb(21, 128, 61)
    Public Shared ReadOnly SuccessPressed As Color = Color.FromArgb(22, 101, 52)
    Public Shared ReadOnly Danger As Color = Color.FromArgb(220, 38, 38)
    Public Shared ReadOnly DangerHover As Color = Color.FromArgb(185, 28, 28)
    Public Shared ReadOnly DangerPressed As Color = Color.FromArgb(153, 27, 27)

    ' ---- Surfaces & text ----
    Public Shared ReadOnly Surface As Color = Color.FromArgb(243, 245, 249)
    Public Shared ReadOnly Card As Color = Color.White
    Public Shared ReadOnly Border As Color = Color.FromArgb(209, 216, 227)
    Public Shared ReadOnly TextPrimary As Color = Color.FromArgb(30, 41, 59)
    Public Shared ReadOnly TextMuted As Color = Color.FromArgb(100, 116, 139)
    Public Shared ReadOnly TextOnDark As Color = Color.FromArgb(203, 213, 225)

    ' ---- Grid ----
    Public Shared ReadOnly GridHeader As Color = Color.FromArgb(30, 47, 82)
    Public Shared ReadOnly GridAltRow As Color = Color.FromArgb(246, 248, 252)
    Public Shared ReadOnly GridSelection As Color = Color.FromArgb(219, 234, 254)
    Public Shared ReadOnly GridLine As Color = Color.FromArgb(226, 232, 240)

    ' ---- Fonts ----
    Public Const FontRegular As String = "Segoe UI"
    Public Const FontSemibold As String = "Segoe UI Semibold"

    Public Shared Function UiFont(ByVal size As Single, Optional ByVal style As FontStyle = FontStyle.Regular) As Font
        Return New Font(FontRegular, size, style, GraphicsUnit.Point)
    End Function

    Public Shared Function UiSemibold(ByVal size As Single) As Font
        Return New Font(FontSemibold, size, FontStyle.Regular, GraphicsUnit.Point)
    End Function
End Class


''' <summary>Base class for every form. Applies the application theme just before the form is shown.</summary>
Public Class ThemedForm
    Inherits Form

    Private _themeApplied As Boolean = False

    Protected Overrides Sub OnLoad(ByVal e As EventArgs)
        If Not IsDesignTime() AndAlso Not _themeApplied Then
            _themeApplied = True
            Try
                ThemeManager.ApplyTheme(Me)
            Catch
                ' Styling must never stop a screen from opening.
            End Try
        End If
        MyBase.OnLoad(e)
    End Sub

    Private Function IsDesignTime() As Boolean
        If System.ComponentModel.LicenseManager.UsageMode = System.ComponentModel.LicenseUsageMode.Designtime Then Return True
        Return Me.Site IsNot Nothing AndAlso Me.Site.DesignMode
    End Function
End Class


Public Module ThemeManager

    Private Enum ButtonKind
        Primary
        Success
        Danger
        Secondary
    End Enum

    ' Controls already styled (weak references, so closed forms are collected normally).
    Private ReadOnly _styled As New System.Runtime.CompilerServices.ConditionalWeakTable(Of Control, Object)
    Private ReadOnly _buttonKinds As New System.Runtime.CompilerServices.ConditionalWeakTable(Of Button, Object)

    ''' <summary>Applies the theme to a form and everything on it.</summary>
    Public Sub ApplyTheme(ByVal frm As Form)
        If frm Is Nothing Then Exit Sub
        frm.SuspendLayout()
        Try
            If Not frm.IsMdiContainer Then
                frm.BackColor = AppTheme.Surface
            End If
            frm.ForeColor = AppTheme.TextPrimary
            ' Note: the form's own Font is intentionally NOT changed (AutoScaleMode.Font would
            ' rescale every control). Fonts are modernised control-by-control instead.
            StyleChildren(frm)
            HookContainer(frm)
        Finally
            frm.ResumeLayout(True)
        End Try
    End Sub

    ''' <summary>Styles a single control (and its children). Safe to call more than once.</summary>
    Public Sub StyleControl(ByVal c As Control)
        If c Is Nothing Then Exit Sub
        Dim dummy As Object = Nothing
        If _styled.TryGetValue(c, dummy) Then Exit Sub

        ' Children first: they capture their current (inherited) fonts before a parent changes.
        If IsContainer(c) Then StyleChildren(c)

        Try
            If TypeOf c Is DataGridView Then
                StyleGrid(DirectCast(c, DataGridView))
            ElseIf TypeOf c Is Button Then
                StyleButton(DirectCast(c, Button))
            ElseIf TypeOf c Is Label Then
                StyleLabel(DirectCast(c, Label))
            ElseIf TypeOf c Is TextBox Then
                Dim t As TextBox = DirectCast(c, TextBox)
                If t.BorderStyle = BorderStyle.Fixed3D Then t.BorderStyle = BorderStyle.FixedSingle
                If Not t.ReadOnly AndAlso t.Enabled Then t.BackColor = AppTheme.Card
                t.ForeColor = AppTheme.TextPrimary
                t.Font = Modernize(t.Font)
            ElseIf TypeOf c Is ComboBox Then
                Dim cb As ComboBox = DirectCast(c, ComboBox)
                cb.FlatStyle = FlatStyle.Flat
                cb.BackColor = AppTheme.Card
                cb.ForeColor = AppTheme.TextPrimary
                cb.Font = Modernize(cb.Font)
            ElseIf TypeOf c Is DateTimePicker Then
                Dim d As DateTimePicker = DirectCast(c, DateTimePicker)
                d.Font = Modernize(d.Font)
                d.CalendarFont = Modernize(d.CalendarFont)
                d.CalendarTitleBackColor = AppTheme.Navy
                d.CalendarTitleForeColor = Color.White
                d.CalendarTrailingForeColor = AppTheme.TextMuted
            ElseIf TypeOf c Is CheckBox OrElse TypeOf c Is RadioButton Then
                If IsDefaultTextColor(c.ForeColor) Then
                    c.ForeColor = AppTheme.TextPrimary
                ElseIf c.ForeColor.ToArgb() = Color.Red.ToArgb() Then
                    c.ForeColor = AppTheme.Danger
                Else
                    c.ForeColor = AppTheme.Accent
                End If
                c.Font = Modernize(c.Font)
                c.Cursor = Cursors.Hand
            ElseIf TypeOf c Is GroupBox Then
                c.ForeColor = AppTheme.Accent
                c.Font = Modernize(c.Font, True)
            ElseIf TypeOf c Is ListBox Then
                Dim lb As ListBox = DirectCast(c, ListBox)
                lb.BorderStyle = BorderStyle.FixedSingle
                lb.BackColor = AppTheme.Card
                lb.ForeColor = AppTheme.TextPrimary
                lb.Font = Modernize(lb.Font)
            ElseIf TypeOf c Is NumericUpDown Then
                c.Font = Modernize(c.Font)
            ElseIf TypeOf c Is ToolStrip Then
                StyleToolStrip(DirectCast(c, ToolStrip))
            ElseIf TypeOf c Is Panel Then
                Dim p As Panel = DirectCast(c, Panel)
                If p.BorderStyle = BorderStyle.Fixed3D Then p.BorderStyle = BorderStyle.FixedSingle
            ElseIf c.GetType().Name = "CrystalReportViewer" Then
                c.BackColor = AppTheme.Surface
            End If
        Catch
            ' Never let a cosmetic change break a screen.
        End Try

        _styled.Add(c, Nothing)
        If IsContainer(c) Then HookContainer(c)
    End Sub

    Private Sub StyleChildren(ByVal parent As Control)
        For Each child As Control In parent.Controls
            StyleControl(child)
        Next
    End Sub

    ''' <summary>Only walk into plain layout containers - never into third-party controls
    ''' (Crystal viewer, WebBrowser, grids) whose internals manage their own look.</summary>
    Private Function IsContainer(ByVal c As Control) As Boolean
        Return TypeOf c Is Form OrElse TypeOf c Is Panel OrElse TypeOf c Is GroupBox _
            OrElse TypeOf c Is SplitContainer OrElse TypeOf c Is TabControl
    End Function

    Private Sub HookContainer(ByVal c As Control)
        RemoveHandler c.ControlAdded, AddressOf OnControlAdded
        AddHandler c.ControlAdded, AddressOf OnControlAdded
    End Sub

    Private Sub OnControlAdded(ByVal sender As Object, ByVal e As ControlEventArgs)
        StyleControl(e.Control)
    End Sub

    ' ------------------------------------------------------------------ Fonts
    Public Function Modernize(ByVal f As Font, Optional ByVal forceSemibold As Boolean = False) As Font
        If f Is Nothing Then Return f
        Dim fam As String = f.FontFamily.Name.ToLowerInvariant()
        ' Leave symbol and monospaced fonts alone.
        If fam.Contains("wingding") OrElse fam.Contains("webding") OrElse fam.Contains("symbol") _
           OrElse fam.Contains("marlett") OrElse fam.Contains("mdl2") OrElse fam.Contains("courier") _
           OrElse fam.Contains("consolas") Then Return f

        Dim semibold As Boolean = forceSemibold OrElse f.Bold
        Dim style As FontStyle = f.Style And Not FontStyle.Bold
        Return New Font(If(semibold, AppTheme.FontSemibold, AppTheme.FontRegular), f.SizeInPoints, style, GraphicsUnit.Point)
    End Function

    ' ------------------------------------------------------------------ Labels
    Private Sub StyleLabel(ByVal l As Label)
        Dim isRed As Boolean = (l.ForeColor.ToArgb() = Color.Red.ToArgb())

        If IsHeaderLabel(l) Then
            ' Page title banners (formerly DarkSeaGreen / Turquoise / LightYellow strips)
            l.BackColor = AppTheme.Navy
            l.ForeColor = Color.White
            l.Font = FitFontToHeight(Modernize(l.Font, True), l.Height)
            If l.Padding.Left < 12 Then l.Padding = New Padding(12, 0, 12, 0)
            If l.BorderStyle <> BorderStyle.None Then l.BorderStyle = BorderStyle.None
            Return
        End If

        If isRed Then
            l.ForeColor = AppTheme.Danger
        ElseIf IsDefaultTextColor(l.ForeColor) Then
            l.ForeColor = AppTheme.TextPrimary
        End If
        If l.BorderStyle = BorderStyle.Fixed3D Then l.BorderStyle = BorderStyle.FixedSingle
        l.Font = Modernize(l.Font)
    End Sub

    ''' <summary>Shrinks a font until its line height fits inside a fixed-height strip.</summary>
    Private Function FitFontToHeight(ByVal f As Font, ByVal height As Integer) As Font
        Dim size As Single = f.SizeInPoints
        Dim result As Font = f
        While result.Height > height - 4 AndAlso size > 9.0!
            size -= 0.5!
            result = New Font(f.FontFamily, size, f.Style, GraphicsUnit.Point)
        End While
        Return result
    End Function

    Private Function IsHeaderLabel(ByVal l As Label) As Boolean
        If l.Dock = DockStyle.Top Then Return True
        If l.AutoSize Then Return False
        Dim bc As Color = l.BackColor
        If bc.IsEmpty OrElse bc = Color.Transparent Then Return False
        If bc.IsSystemColor Then Return False
        Dim argb As Integer = bc.ToArgb()
        If argb = Color.White.ToArgb() OrElse argb = AppTheme.Surface.ToArgb() Then Return False
        ' Coloured, fixed-size label wide enough to be a title strip
        Return l.Width >= 250
    End Function

    Private Function IsDefaultTextColor(ByVal c As Color) As Boolean
        If c.IsSystemColor Then Return True
        Dim a As Integer = c.ToArgb()
        Return a = Color.Black.ToArgb() OrElse a = SystemColors.ControlText.ToArgb() OrElse a = SystemColors.WindowText.ToArgb()
    End Function

    ' ------------------------------------------------------------------ Buttons
    Private Function ClassifyButton(ByVal b As Button) As ButtonKind
        Dim t As String = b.Text.Replace("&", "").Trim().ToUpperInvariant()
        If t.Contains("DELETE") OrElse t.Contains("REMOVE") OrElse t.Contains("UN-AUTH") OrElse t.Contains("UNAUTH") _
           OrElse t = "CANCEL" OrElse t = "EXIT" OrElse t = "CLOSE" Then Return ButtonKind.Danger
        If t.StartsWith("POST") OrElse t.StartsWith("AUTH") OrElse t.StartsWith("SAVE") OrElse t.StartsWith("UPDATE") _
           OrElse t.StartsWith("CREATE") OrElse t.StartsWith("SEND") OrElse t.StartsWith("APPROVE") Then Return ButtonKind.Success
        If t.StartsWith("PRINT") OrElse t.StartsWith("SELECT ALL") OrElse t.StartsWith("CLEAR") OrElse t.StartsWith("RESET") _
           OrElse t.StartsWith("EXPORT") OrElse t.StartsWith("BROWSE") Then Return ButtonKind.Secondary
        If b.ForeColor.ToArgb() = Color.Red.ToArgb() Then Return ButtonKind.Danger
        Return ButtonKind.Primary
    End Function

    Public Sub StyleButton(ByVal b As Button)
        Dim kind As ButtonKind = ClassifyButton(b)
        b.FlatStyle = FlatStyle.Flat
        b.UseVisualStyleBackColor = False
        b.Cursor = Cursors.Hand
        b.Font = Modernize(b.Font, True)
        Dim existing As Object = Nothing
        If Not _buttonKinds.TryGetValue(b, existing) Then
            _buttonKinds.Add(b, kind)
            AddHandler b.EnabledChanged, AddressOf Button_EnabledChanged
        End If
        ApplyButtonState(b, kind)
    End Sub

    Private Sub Button_EnabledChanged(ByVal sender As Object, ByVal e As EventArgs)
        Dim b As Button = DirectCast(sender, Button)
        Dim kind As Object = Nothing
        If _buttonKinds.TryGetValue(b, kind) Then ApplyButtonState(b, DirectCast(kind, ButtonKind))
    End Sub

    Private Sub ApplyButtonState(ByVal b As Button, ByVal kind As ButtonKind)
        b.FlatAppearance.BorderSize = 0
        If Not b.Enabled Then
            ' Muted look while disabled
            SetButtonColors(b, AppTheme.GridLine, AppTheme.GridLine, AppTheme.GridLine, AppTheme.TextMuted)
            Return
        End If
        Select Case kind
            Case ButtonKind.Success
                SetButtonColors(b, AppTheme.Success, AppTheme.SuccessHover, AppTheme.SuccessPressed, Color.White)
            Case ButtonKind.Danger
                SetButtonColors(b, AppTheme.Danger, AppTheme.DangerHover, AppTheme.DangerPressed, Color.White)
            Case ButtonKind.Secondary
                SetButtonColors(b, AppTheme.Card, AppTheme.GridSelection, AppTheme.Border, AppTheme.TextPrimary)
                b.FlatAppearance.BorderSize = 1
                b.FlatAppearance.BorderColor = AppTheme.Border
            Case Else
                SetButtonColors(b, AppTheme.Accent, AppTheme.AccentHover, AppTheme.AccentPressed, Color.White)
        End Select
    End Sub

    Private Sub SetButtonColors(ByVal b As Button, ByVal normal As Color, ByVal hover As Color, ByVal pressed As Color, ByVal fore As Color)
        b.BackColor = normal
        b.ForeColor = fore
        b.FlatAppearance.MouseOverBackColor = hover
        b.FlatAppearance.MouseDownBackColor = pressed
    End Sub

    ' ------------------------------------------------------------------ Grids
    Public Sub StyleGrid(ByVal g As DataGridView)
        g.BorderStyle = BorderStyle.None
        g.BackgroundColor = AppTheme.Card
        g.GridColor = AppTheme.GridLine
        g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        g.EnableHeadersVisualStyles = False

        ' Column headers
        g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
        With g.ColumnHeadersDefaultCellStyle
            .BackColor = AppTheme.GridHeader
            .ForeColor = Color.White
            .SelectionBackColor = AppTheme.GridHeader
            .SelectionForeColor = Color.White
            .Font = AppTheme.UiSemibold(Math.Max(9.0!, FontSize(g.ColumnHeadersDefaultCellStyle.Font, 9.0!)))
            .Padding = New Padding(4, 0, 4, 0)
        End With
        If g.ColumnHeadersHeightSizeMode <> DataGridViewColumnHeadersHeightSizeMode.AutoSize Then
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
            If g.ColumnHeadersHeight < 34 Then g.ColumnHeadersHeight = 34
        End If

        ' Row headers
        g.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
        With g.RowHeadersDefaultCellStyle
            .BackColor = AppTheme.Surface
            .ForeColor = AppTheme.TextMuted
            .SelectionBackColor = AppTheme.GridSelection
            .SelectionForeColor = AppTheme.TextPrimary
        End With

        ' Cells
        With g.DefaultCellStyle
            .BackColor = AppTheme.Card
            .ForeColor = AppTheme.TextPrimary
            .SelectionBackColor = AppTheme.GridSelection
            .SelectionForeColor = AppTheme.TextPrimary
            .Font = AppTheme.UiFont(Math.Max(9.0!, FontSize(g.DefaultCellStyle.Font, 9.0!)))
            .Padding = New Padding(2, 0, 2, 0)
        End With
        g.AlternatingRowsDefaultCellStyle.BackColor = AppTheme.GridAltRow
        g.AlternatingRowsDefaultCellStyle.SelectionBackColor = AppTheme.GridSelection
        g.AlternatingRowsDefaultCellStyle.SelectionForeColor = AppTheme.TextPrimary
        If g.RowTemplate.Height < 28 Then g.RowTemplate.Height = 28

        ' Per-column fonts set in the designer
        For Each col As DataGridViewColumn In g.Columns
            If col.HasDefaultCellStyle AndAlso col.DefaultCellStyle.Font IsNot Nothing Then
                col.DefaultCellStyle.Font = Modernize(col.DefaultCellStyle.Font)
            End If
        Next

        ' Smoother scrolling
        Try
            Dim pi As System.Reflection.PropertyInfo = GetType(DataGridView).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.Instance Or System.Reflection.BindingFlags.NonPublic)
            If pi IsNot Nothing Then pi.SetValue(g, True, Nothing)
        Catch
        End Try
    End Sub

    Private Function FontSize(ByVal f As Font, ByVal fallback As Single) As Single
        If f Is Nothing Then Return fallback
        Return f.SizeInPoints
    End Function

    ' ------------------------------------------------------------------ Menus / tool strips
    Public Sub StyleToolStrip(ByVal ts As ToolStrip)
        ts.RenderMode = ToolStripRenderMode.Professional
        ts.Renderer = New ModernToolStripRenderer()
        If TypeOf ts Is MenuStrip Then
            ts.BackColor = AppTheme.Navy
            ts.ForeColor = Color.White
        ElseIf TypeOf ts Is StatusStrip Then
            ts.BackColor = AppTheme.Card
            ts.ForeColor = AppTheme.TextMuted
        End If
        ts.Font = AppTheme.UiFont(9.75!)
        For Each it As ToolStripItem In ts.Items
            StyleToolStripItem(it)
        Next
    End Sub

    Private Sub StyleToolStripItem(ByVal it As ToolStripItem)
        it.Font = If(it.IsOnDropDown, AppTheme.UiFont(10.0!), AppTheme.UiSemibold(10.0!))
        Dim mi As ToolStripMenuItem = TryCast(it, ToolStripMenuItem)
        If mi IsNot Nothing Then
            mi.Padding = New Padding(8, 4, 8, 4)
            For Each child As ToolStripItem In mi.DropDownItems
                StyleToolStripItem(child)
            Next
        End If
    End Sub
End Module


''' <summary>Flat, modern colours for menus, drop-downs, tool bars and status bars.</summary>
Public Class ModernToolStripRenderer
    Inherits ToolStripProfessionalRenderer

    Public Sub New()
        MyBase.New(New ModernColorTable())
        Me.RoundedEdges = False
    End Sub

    Protected Overrides Sub OnRenderToolStripBackground(ByVal e As ToolStripRenderEventArgs)
        If TypeOf e.ToolStrip Is ToolStripDropDown Then
            MyBase.OnRenderToolStripBackground(e)
            Return
        End If
        Dim back As Color = If(TypeOf e.ToolStrip Is MenuStrip, AppTheme.Navy, AppTheme.Card)
        Using br As New SolidBrush(back)
            e.Graphics.FillRectangle(br, e.AffectedBounds)
        End Using
        If TypeOf e.ToolStrip Is StatusStrip Then
            Using p As New Pen(AppTheme.Border)
                e.Graphics.DrawLine(p, 0, 0, e.ToolStrip.Width, 0)
            End Using
        End If
    End Sub

    Protected Overrides Sub OnRenderToolStripBorder(ByVal e As ToolStripRenderEventArgs)
        If TypeOf e.ToolStrip Is ToolStripDropDown Then
            Using p As New Pen(AppTheme.Border)
                Dim r As Rectangle = e.AffectedBounds
                e.Graphics.DrawRectangle(p, 0, 0, r.Width - 1, r.Height - 1)
            End Using
        End If
        ' Menu bar / status bar: no 3D border.
    End Sub

    Protected Overrides Sub OnRenderMenuItemBackground(ByVal e As ToolStripItemRenderEventArgs)
        Dim r As New Rectangle(Point.Empty, e.Item.Size)
        If e.Item.IsOnDropDown Then
            If e.Item.Selected AndAlso e.Item.Enabled Then
                r.Inflate(-3, -1)
                Using br As New SolidBrush(AppTheme.GridSelection)
                    e.Graphics.FillRectangle(br, r)
                End Using
            End If
        ElseIf e.Item.Selected OrElse e.Item.Pressed Then
            Using br As New SolidBrush(AppTheme.NavyActive)
                e.Graphics.FillRectangle(br, r)
            End Using
            Using br As New SolidBrush(AppTheme.Amber)
                e.Graphics.FillRectangle(br, 0, r.Height - 3, r.Width, 3)
            End Using
        End If
    End Sub

    Protected Overrides Sub OnRenderItemText(ByVal e As ToolStripItemTextRenderEventArgs)
        If e.Item.IsOnDropDown Then
            e.TextColor = If(e.Item.Enabled, AppTheme.TextPrimary, AppTheme.TextMuted)
        ElseIf TypeOf e.ToolStrip Is MenuStrip Then
            e.TextColor = Color.White
        ElseIf TypeOf e.ToolStrip Is StatusStrip Then
            e.TextColor = AppTheme.TextMuted
        Else
            e.TextColor = AppTheme.TextPrimary
        End If
        MyBase.OnRenderItemText(e)
    End Sub

    Protected Overrides Sub OnRenderArrow(ByVal e As ToolStripArrowRenderEventArgs)
        e.ArrowColor = If(e.Item IsNot Nothing AndAlso e.Item.IsOnDropDown, AppTheme.TextMuted, Color.White)
        MyBase.OnRenderArrow(e)
    End Sub

    Protected Overrides Sub OnRenderSeparator(ByVal e As ToolStripSeparatorRenderEventArgs)
        Dim r As Rectangle = e.Item.ContentRectangle
        Using p As New Pen(AppTheme.Border)
            If e.Vertical Then
                e.Graphics.DrawLine(p, r.Width \ 2, r.Top + 4, r.Width \ 2, r.Bottom - 4)
            Else
                e.Graphics.DrawLine(p, r.Left + 4, r.Height \ 2, r.Right - 4, r.Height \ 2)
            End If
        End Using
    End Sub
End Class


Public Class ModernColorTable
    Inherits ProfessionalColorTable

    Public Overrides ReadOnly Property ToolStripDropDownBackground As Color
        Get
            Return AppTheme.Card
        End Get
    End Property
    Public Overrides ReadOnly Property ImageMarginGradientBegin As Color
        Get
            Return AppTheme.Card
        End Get
    End Property
    Public Overrides ReadOnly Property ImageMarginGradientMiddle As Color
        Get
            Return AppTheme.Card
        End Get
    End Property
    Public Overrides ReadOnly Property ImageMarginGradientEnd As Color
        Get
            Return AppTheme.Card
        End Get
    End Property
    Public Overrides ReadOnly Property MenuBorder As Color
        Get
            Return AppTheme.Border
        End Get
    End Property
    Public Overrides ReadOnly Property MenuItemBorder As Color
        Get
            Return AppTheme.GridSelection
        End Get
    End Property
    Public Overrides ReadOnly Property MenuItemSelected As Color
        Get
            Return AppTheme.GridSelection
        End Get
    End Property
    Public Overrides ReadOnly Property MenuStripGradientBegin As Color
        Get
            Return AppTheme.Navy
        End Get
    End Property
    Public Overrides ReadOnly Property MenuStripGradientEnd As Color
        Get
            Return AppTheme.Navy
        End Get
    End Property
    Public Overrides ReadOnly Property SeparatorDark As Color
        Get
            Return AppTheme.Border
        End Get
    End Property
    Public Overrides ReadOnly Property SeparatorLight As Color
        Get
            Return AppTheme.Card
        End Get
    End Property
    Public Overrides ReadOnly Property StatusStripGradientBegin As Color
        Get
            Return AppTheme.Card
        End Get
    End Property
    Public Overrides ReadOnly Property StatusStripGradientEnd As Color
        Get
            Return AppTheme.Card
        End Get
    End Property
    Public Overrides ReadOnly Property CheckBackground As Color
        Get
            Return AppTheme.GridSelection
        End Get
    End Property
End Class
