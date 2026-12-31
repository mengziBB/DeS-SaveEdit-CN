Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Runtime.InteropServices
Imports System.Windows.Forms
Imports Microsoft.Win32

''' <summary>
''' 青春毛玻璃胶囊设计令牌（浅色 / 深色）。
''' </summary>
Friend Class UiPalette
    Public IsDark As Boolean

    ' 基础语义色（旧布局/表格/文本复用）
    Public WindowBg As Color
    Public HeaderBg As Color
    Public CardBg As Color
    Public CardBorder As Color
    Public FieldBg As Color
    Public FieldBorder As Color
    Public FieldFocus As Color
    Public Label As Color
    Public SecondaryLabel As Color
    Public TertiaryLabel As Color
    Public Separator As Color
    Public Accent As Color
    Public AccentFill As Color
    Public AccentFillHover As Color
    Public AccentFillPressed As Color
    Public AccentText As Color
    Public ControlFill As Color
    Public ControlHover As Color
    Public ControlPressed As Color
    Public SelectionBg As Color
    Public SelectionText As Color
    Public GridLine As Color
    Public AltRow As Color
    Public DisabledText As Color

    ' 玻璃材质
    Public GlassTop As Color
    Public GlassBottom As Color
    Public GlassHoverTop As Color
    Public GlassHoverBottom As Color
    Public GlassBorderTop As Color
    Public GlassBorderBottom As Color
    Public GlassShadow As Color
    Public HeaderTop As Color
    Public HeaderBottom As Color
    Public HeaderBorderTop As Color
    Public HeaderBorderBottom As Color
    Public HeaderShadow As Color
    Public CardTop As Color
    Public CardBottom As Color
    Public CardBorderTop As Color
    Public CardBorderBottom As Color
    Public CardShadow As Color
    Public FieldTop As Color
    Public FieldBottom As Color
    Public FieldBorderTop As Color
    Public FieldBorderBottom As Color

    ' 活力功能色
    Public Primary1 As Color
    Public Primary2 As Color
    Public PrimaryHover1 As Color
    Public PrimaryHover2 As Color
    Public PrimaryPressed1 As Color
    Public PrimaryPressed2 As Color
    Public PrimaryText As Color
    Public Fresh1 As Color
    Public Fresh2 As Color
    Public FreshHover1 As Color
    Public FreshHover2 As Color
    Public Purple1 As Color
    Public Purple2 As Color
    Public Warm1 As Color
    Public Warm2 As Color
    Public WarmText As Color
    Public WarmGlassTop As Color
    Public WarmGlassBottom As Color

    ' 表格
    Public GridBg As Color
    Public GridHeaderBg As Color
    Public GridAltRow As Color
    Public GridLineColor As Color
    Public GridSelBg As Color
    Public GridSelText As Color

    Private Shared Function C(r As Integer, g As Integer, b As Integer) As Color
        Return Color.FromArgb(r, g, b)
    End Function

    Private Shared Function A(alpha As Integer, r As Integer, g As Integer, b As Integer) As Color
        Return Color.FromArgb(alpha, r, g, b)
    End Function

    Public Shared Function Current() As UiPalette
        Dim forced As String = Environment.GetEnvironmentVariable("DES_UI_THEME")
        If String.Equals(forced, "dark", StringComparison.OrdinalIgnoreCase) Then Return CreateDark()
        If String.Equals(forced, "light", StringComparison.OrdinalIgnoreCase) Then Return CreateLight()
        Dim dark As Boolean = False
        Try
            Using k = Registry.CurrentUser.OpenSubKey("Software\Microsoft\Windows\CurrentVersion\Themes\Personalize")
                If k IsNot Nothing Then
                    Dim v = k.GetValue("AppsUseLightTheme")
                    If v IsNot Nothing Then
                        dark = (Convert.ToInt32(v) = 0)
                    End If
                End If
            End Using
        Catch
            dark = False
        End Try
        If dark Then Return CreateDark()
        Return CreateLight()
    End Function

    Public Shared Function CreateLight() As UiPalette
        Return New UiPalette With {
            .IsDark = False,
            .WindowBg = C(&HF2, &HF6, &HFF),
            .HeaderBg = C(255, 255, 255),
            .CardBg = C(255, 255, 255),
            .CardBorder = C(&HC9, &HD6, &HE8),
            .FieldBg = C(&HF8, &HFB, &HFF),
            .FieldBorder = C(&HC9, &HD6, &HE8),
            .FieldFocus = C(&H3B, &H9B, &HFF),
            .Label = C(&H10, &H23, &H3F),
            .SecondaryLabel = C(&H4A, &H60, &H80),
            .TertiaryLabel = C(&H7C, &H93, &HB3),
            .Separator = C(&HD6, &HE2, &HF2),
            .Accent = C(&H3B, &H9B, &HFF),
            .AccentFill = C(&H22, &H72, &HFF),
            .AccentFillHover = C(&H3B, &H9B, &HFF),
            .AccentFillPressed = C(&H1A, &H5B, &HE0),
            .AccentText = C(&H16, &H68, &HD8),
            .ControlFill = C(&HEA, &HF3, &HFF),
            .ControlHover = C(&HDD, &HEB, &HFF),
            .ControlPressed = C(&HCF, &HE2, &HFF),
            .SelectionBg = C(&HD9, &HEC, &HFF),
            .SelectionText = C(&H10, &H23, &H3F),
            .GridLine = C(&HE3, &HEC, &HF8),
            .AltRow = C(&HF7, &HFA, &HFF),
            .DisabledText = C(&H8C, &HA2, &HBF),
            .GlassTop = A(235, 255, 255, 255),
            .GlassBottom = A(199, 255, 255, 255),
            .GlassHoverTop = A(245, 255, 255, 255),
            .GlassHoverBottom = A(224, 232, 244, 255),
            .GlassBorderTop = A(245, 255, 255, 255),
            .GlassBorderBottom = C(&HC9, &HD6, &HE8),
            .GlassShadow = A(34, 70, 110, 170),
            .HeaderTop = A(235, 255, 255, 255),
            .HeaderBottom = A(196, 244, 249, 255),
            .HeaderBorderTop = A(250, 255, 255, 255),
            .HeaderBorderBottom = C(&HC9, &HD6, &HE8),
            .HeaderShadow = A(38, 70, 110, 170),
            .CardTop = A(230, 255, 255, 255),
            .CardBottom = A(190, 244, 249, 255),
            .CardBorderTop = A(250, 255, 255, 255),
            .CardBorderBottom = C(&HC9, &HD6, &HE8),
            .CardShadow = A(32, 80, 120, 180),
            .FieldTop = C(255, 255, 255),
            .FieldBottom = C(&HEE, &HF5, &HFF),
            .FieldBorderTop = C(255, 255, 255),
            .FieldBorderBottom = C(&HB4, &HC8, &HE2),
            .Primary1 = C(&H3B, &H9B, &HFF),
            .Primary2 = C(&H1F, &H63, &HF0),
            .PrimaryHover1 = C(&H4F, &HA8, &HFF),
            .PrimaryHover2 = C(&H2B, &H70, &HFF),
            .PrimaryPressed1 = C(&H2F, &H88, &HF5),
            .PrimaryPressed2 = C(&H18, &H52, &HCC),
            .PrimaryText = C(255, 255, 255),
            .Fresh1 = C(&H12, &HB8, &HA0),
            .Fresh2 = C(&H0B, &H8A, &HD6),
            .FreshHover1 = C(&H22, &HC9, &HB2),
            .FreshHover2 = C(&H17, &H98, &HE0),
            .Purple1 = C(&H9B, &H7B, &HFF),
            .Purple2 = C(&H6C, &H63, &HFF),
            .Warm1 = C(&HFF, &H9F, &H43),
            .Warm2 = C(&HFF, &H6B, &H6B),
            .WarmText = C(&H8A, &H3E, &H12),
            .WarmGlassTop = C(&HFF, &HF3, &HE6),
            .WarmGlassBottom = C(&HFF, &HE4, &HD6),
            .GridBg = C(&HFB, &HFD, &HFF),
            .GridHeaderBg = C(&HEA, &HF3, &HFF),
            .GridAltRow = C(&HF5, &HF9, &HFF),
            .GridLineColor = C(&HE3, &HEC, &HF8),
            .GridSelBg = C(&HD9, &HEC, &HFF),
            .GridSelText = C(&H10, &H23, &H3F)
        }
    End Function

    Public Shared Function CreateDark() As UiPalette
        Return New UiPalette With {
            .IsDark = True,
            .WindowBg = C(&HD, &H12, &H20),
            .HeaderBg = C(&H17, &H20, &H33),
            .CardBg = C(&H1B, &H25, &H38),
            .CardBorder = C(&H3A, &H4A, &H66),
            .FieldBg = C(&H1A, &H24, &H37),
            .FieldBorder = C(&H3A, &H4A, &H66),
            .FieldFocus = C(&H5C, &HB8, &HFF),
            .Label = C(&HF4, &HF8, &HFF),
            .SecondaryLabel = C(&HAF, &HC3, &HE0),
            .TertiaryLabel = C(&H7E, &H93, &HB3),
            .Separator = C(&H2E, &H3D, &H57),
            .Accent = C(&H5C, &HB8, &HFF),
            .AccentFill = C(&H22, &H72, &HFF),
            .AccentFillHover = C(&H3B, &H9B, &HFF),
            .AccentFillPressed = C(&H1A, &H5B, &HE0),
            .AccentText = C(&H7C, &HC4, &HFF),
            .ControlFill = C(&H24, &H34, &H4F),
            .ControlHover = C(&H2F, &H43, &H63),
            .ControlPressed = C(&H3A, &H4F, &H73),
            .SelectionBg = C(&H1D, &H3B, &H66),
            .SelectionText = C(255, 255, 255),
            .GridLine = C(&H2A, &H36, &H50),
            .AltRow = C(&H1B, &H24, &H38),
            .DisabledText = C(&H5E, &H70, &H8C),
            .GlassTop = A(184, 36, 48, 68),
            .GlassBottom = A(158, 20, 27, 41),
            .GlassHoverTop = A(200, 50, 66, 94),
            .GlassHoverBottom = A(176, 32, 44, 68),
            .GlassBorderTop = A(82, 255, 255, 255),
            .GlassBorderBottom = A(20, 255, 255, 255),
            .GlassShadow = A(90, 0, 0, 0),
            .HeaderTop = A(184, 36, 48, 68),
            .HeaderBottom = A(152, 20, 28, 44),
            .HeaderBorderTop = A(86, 255, 255, 255),
            .HeaderBorderBottom = A(22, 255, 255, 255),
            .HeaderShadow = A(96, 0, 0, 0),
            .CardTop = A(200, 36, 48, 68),
            .CardBottom = A(168, 20, 27, 41),
            .CardBorderTop = A(90, 255, 255, 255),
            .CardBorderBottom = A(22, 255, 255, 255),
            .CardShadow = A(96, 0, 0, 0),
            .FieldTop = C(&H26, &H35, &H50),
            .FieldBottom = C(&H17, &H20, &H33),
            .FieldBorderTop = C(&H4C, &H62, &H88),
            .FieldBorderBottom = C(&H2C, &H3D, &H5C),
            .Primary1 = C(&H3B, &H9B, &HFF),
            .Primary2 = C(&H1F, &H63, &HF0),
            .PrimaryHover1 = C(&H59, &HAB, &HFF),
            .PrimaryHover2 = C(&H2E, &H7B, &HFF),
            .PrimaryPressed1 = C(&H2F, &H88, &HF5),
            .PrimaryPressed2 = C(&H1A, &H5B, &HE0),
            .PrimaryText = C(255, 255, 255),
            .Fresh1 = C(&H16, &HC7, &HAE),
            .Fresh2 = C(&H15, &H9F, &HD8),
            .FreshHover1 = C(&H2A, &HD4, &HBB),
            .FreshHover2 = C(&H1F, &HB0, &HE8),
            .Purple1 = C(&HA9, &H8B, &HFF),
            .Purple2 = C(&H6C, &H63, &HFF),
            .Warm1 = C(&HFF, &HAD, &H5C),
            .Warm2 = C(&HFF, &H7B, &H7B),
            .WarmText = C(&HFF, &HD2, &HB0),
            .WarmGlassTop = A(190, 74, 48, 30),
            .WarmGlassBottom = A(160, 52, 34, 24),
            .GridBg = C(&H15, &H1D, &H2E),
            .GridHeaderBg = C(&H20, &H2C, &H44),
            .GridAltRow = C(&H1A, &H23, &H35),
            .GridLineColor = C(&H2A, &H36, &H50),
            .GridSelBg = C(&H1D, &H3B, &H66),
            .GridSelText = C(255, 255, 255)
        }
    End Function
End Class

Friend Module UiDraw
    Public Function RoundedRectPath(r As Rectangle, radius As Integer) As GraphicsPath
        Dim path As New GraphicsPath()
        Dim d As Integer = Math.Max(1, radius * 2)
        If d > r.Width Then d = r.Width
        If d > r.Height Then d = r.Height
        If d <= 1 Then
            path.AddRectangle(r)
            Return path
        End If
        path.AddArc(r.X, r.Y, d, d, 180, 90)
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90)
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90)
        path.AddArc(r.X, r.Bottom - d, d, d, 90, 90)
        path.CloseFigure()
        Return path
    End Function

    Public Sub FillRounded(g As Graphics, brush As Brush, r As Rectangle, radius As Integer)
        Using path = RoundedRectPath(r, radius)
            g.FillPath(brush, path)
        End Using
    End Sub

    Public Sub DrawRounded(g As Graphics, pen As Pen, r As Rectangle, radius As Integer)
        Using path = RoundedRectPath(r, radius)
            g.DrawPath(pen, path)
        End Using
    End Sub

    Public Function Shrink(r As Rectangle, n As Integer) As Rectangle
        Return New Rectangle(r.X + n, r.Y + n, Math.Max(0, r.Width - n * 2), Math.Max(0, r.Height - n * 2))
    End Function

    Public Sub FillTopGloss(g As Graphics, r As Rectangle, radius As Integer)
        Using path = RoundedRectPath(r, radius)
            Dim state As GraphicsState = g.Save()
            g.SetClip(path, CombineMode.Intersect)
            Dim h As Integer = Math.Max(1, r.Height \ 2)
            Using br As New LinearGradientBrush(New Rectangle(r.X, r.Y, 1, h + 1), Color.FromArgb(110, 255, 255, 255), Color.FromArgb(0, 255, 255, 255), LinearGradientMode.Vertical)
                g.FillRectangle(br, New Rectangle(r.X, r.Y, r.Width, h))
            End Using
            g.Restore(state)
        End Using
    End Sub

    Public Sub FillGlass(g As Graphics, r As Rectangle, radius As Integer, top As Color, bottom As Color,
                         borderTop As Color, borderBottom As Color, shadow As Color, shadowOffset As Integer)
        If shadow.A > 0 Then
            Using sb As New SolidBrush(shadow)
                FillRounded(g, sb, New Rectangle(r.X + 1, r.Y + shadowOffset, r.Width, r.Height), radius)
            End Using
        End If
        Using br As New LinearGradientBrush(New Rectangle(r.X, r.Y, 1, Math.Max(1, r.Height)), top, bottom, LinearGradientMode.Vertical)
            FillRounded(g, br, r, radius)
        End Using
        FillTopGloss(g, r, radius)
        Using bbr As New LinearGradientBrush(New Rectangle(r.X, r.Y, 1, Math.Max(1, r.Height)), borderTop, borderBottom, LinearGradientMode.Vertical)
            Using p As New Pen(bbr, 1.3F)
                DrawRounded(g, p, r, radius)
            End Using
        End Using
    End Sub
End Module

''' <summary>
''' 顶部漂浮毛玻璃胶囊工具栏。
''' </summary>
Friend Class UiHeaderPanel
    Inherits Panel
    Public Palette As UiPalette

    Public Sub New(pal As UiPalette)
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw Or ControlStyles.SupportsTransparentBackColor, True)
        Palette = pal
        BackColor = Color.Transparent
        TabStop = False
    End Sub

    Public Sub SetPalette(pal As UiPalette)
        Palette = pal
        Invalidate()
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        Dim r As New Rectangle(1, 1, Width - 3, Height - 8)
        If r.Width <= 4 OrElse r.Height <= 4 Then Return
        Dim rad As Integer = Math.Min(26, r.Height \ 2)
        FillGlass(g, r, rad, Palette.HeaderTop, Palette.HeaderBottom, Palette.HeaderBorderTop, Palette.HeaderBorderBottom, Palette.HeaderShadow, 4)
    End Sub
End Class

''' <summary>
''' 大圆角毛玻璃分区卡片，带活力渐变胶囊标记。
''' </summary>
Friend Class UiCard
    Inherits Panel
    Public Palette As UiPalette
    Public Title As String
    Public TitleFont As Font
    Public Accent1 As Color
    Public Accent2 As Color
    Public IsDock As Boolean
    Public Radius As Integer = 20

    Public Sub New(pal As UiPalette, title As String, titleFont As Font, Optional accent1 As Color = Nothing, Optional accent2 As Color = Nothing)
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw Or ControlStyles.SupportsTransparentBackColor, True)
        Palette = pal
        Me.Title = title
        Me.TitleFont = titleFont
        Me.Accent1 = If(accent1.IsEmpty, pal.Primary1, accent1)
        Me.Accent2 = If(accent2.IsEmpty, pal.Primary2, accent2)
        BackColor = Color.Transparent
        TabStop = False
    End Sub

    Public Sub SetPalette(pal As UiPalette)
        Palette = pal
        Invalidate()
    End Sub

    Public Sub SetAccent(c1 As Color, c2 As Color)
        Accent1 = c1
        Accent2 = c2
        Invalidate()
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        If Width <= 8 OrElse Height <= 10 Then Return
        Dim r As New Rectangle(1, 1, Width - 3, Height - 8)
        Dim rad As Integer = Math.Min(Me.Radius, Math.Max(4, r.Height \ 2))
        FillGlass(g, r, rad, Palette.CardTop, Palette.CardBottom, Palette.CardBorderTop, Palette.CardBorderBottom, Palette.CardShadow, 3)
        If Not String.IsNullOrEmpty(Title) Then
            Dim pill As New Rectangle(16, 12, 8, 18)
            Using br As New LinearGradientBrush(New Rectangle(pill.X, pill.Y, 1, pill.Height), Accent1, Accent2, LinearGradientMode.Vertical)
                FillRounded(g, br, pill, 4)
            End Using
            FillTopGloss(g, pill, 4)
            TextRenderer.DrawText(g, Title, TitleFont, New Point(32, 10), Palette.Label,
                                  TextFormatFlags.NoPadding Or TextFormatFlags.NoPrefix)
        End If
    End Sub
End Class

''' <summary>
''' 胶囊形输入容器（圆角为高度一半），带渐变高光描边与聚焦光晕。
''' </summary>
Friend Class UiFieldPanel
    Inherits Panel
    <DllImport("uxtheme.dll", CharSet:=CharSet.Unicode, SetLastError:=True)>
    Private Shared Function SetWindowTheme(hwnd As IntPtr, pszSubAppName As String, pszSubIdList As String) As Integer
    End Function

    Public Palette As UiPalette
    Public ReadOnly Child As Control
    Private _focused As Boolean
    Private _arrow As UiChevron
    Private _spinner As UiSpinner
    Private _mask As UiRingMask

    Public Sub New(pal As UiPalette, child As Control)
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw Or ControlStyles.SupportsTransparentBackColor, True)
        Palette = pal
        Me.Child = child
        BackColor = Color.Transparent
        TabStop = False
        Me.Controls.Add(child)
        AddHandler child.Enter, AddressOf HandleFocus
        AddHandler child.GotFocus, AddressOf HandleFocus
        AddHandler child.Leave, AddressOf HandleBlur
        AddHandler child.LostFocus, AddressOf HandleBlur
        AddHandler child.HandleCreated, Sub(s, e) ApplyChildStyle()
        If TypeOf child Is ComboBox Then
            _mask = New UiRingMask(pal.FieldBg)
            Me.Controls.Add(_mask)
            _arrow = New UiChevron(pal)
            Me.Controls.Add(_arrow)
            _arrow.BringToFront()
            AddHandler _arrow.ToggleRequested, Sub(s, e) ToggleCombo()
        ElseIf TypeOf child Is NumericUpDown Then
            _spinner = New UiSpinner(pal, CType(child, NumericUpDown))
            Me.Controls.Add(_spinner)
            _spinner.BringToFront()
        End If
        ApplyChildStyle()
        UpdateRegion()
    End Sub

    Private Sub ToggleCombo()
        Dim cb = TryCast(Child, ComboBox)
        If cb Is Nothing Then Return
        Try
            cb.Focus()
            cb.DroppedDown = Not cb.DroppedDown
        Catch
        End Try
    End Sub

    Private Sub HandleFocus(sender As Object, e As EventArgs)
        If Not _focused Then
            _focused = True
            Invalidate()
        End If
    End Sub

    Private Sub HandleBlur(sender As Object, e As EventArgs)
        If _focused Then
            _focused = False
            Invalidate()
        End If
    End Sub

    Public Sub ApplyChildStyle()
        Child.BackColor = Palette.FieldBg
        Child.ForeColor = Palette.Label
        Select Case True
            Case TypeOf Child Is TextBox
                CType(Child, TextBox).BorderStyle = BorderStyle.None
            Case TypeOf Child Is ComboBox
                Dim cb = CType(Child, ComboBox)
                cb.FlatStyle = FlatStyle.Flat
                If cb.IsHandleCreated Then
                    Try
                        SetWindowTheme(cb.Handle, If(Palette.IsDark, "DarkMode_Explorer", "Explorer"), Nothing)
                    Catch
                    End Try
                End If
            Case TypeOf Child Is NumericUpDown
                CType(Child, NumericUpDown).BorderStyle = BorderStyle.None
        End Select
    End Sub

    Public Sub SetPalette(pal As UiPalette)
        Palette = pal
        ApplyChildStyle()
        If _arrow IsNot Nothing Then _arrow.SetPalette(pal)
        If _spinner IsNot Nothing Then _spinner.SetPalette(pal)
        If _mask IsNot Nothing Then _mask.SetFill(pal.FieldBg)
        Invalidate()
    End Sub

    Public Sub SyncFocus()
        Dim f As Boolean = Child.Focused
        If Not f Then
            Try
                f = Child.ContainsFocus
            Catch
            End Try
        End If
        If _focused <> f Then
            _focused = f
            Invalidate()
        End If
    End Sub

    Public Sub ArrangeChild()
        If Child Is Nothing Then Return
        Dim padL As Integer = 11
        Dim padR As Integer = 10
        Dim innerW As Integer = Math.Max(10, Width - padL - padR)
        Select Case True
            Case TypeOf Child Is TextBox
                Dim tb = CType(Child, TextBox)
                tb.AutoSize = False
                Dim h As Integer = Math.Min(24, Math.Max(16, Height - 8))
                tb.SetBounds(padL, Math.Max(1, (Height - h) \ 2), innerW, h)
            Case TypeOf Child Is NumericUpDown
                Dim nu = CType(Child, NumericUpDown)
                Dim h As Integer = Math.Min(24, Math.Max(16, Height - 8))
                nu.SetBounds(padL - 2, Math.Max(1, (Height - h) \ 2), Math.Max(10, Width - (padL - 2) - 4), h)
                If _spinner IsNot Nothing Then _spinner.SetBounds(Width - 32, 2, 26, Math.Max(12, Height - 4))
            Case TypeOf Child Is ComboBox
                Dim cb = CType(Child, ComboBox)
                Dim h As Integer = Math.Min(Height - 6, Math.Max(20, cb.Height))
                cb.SetBounds(padL - 2, Math.Max(1, (Height - h) \ 2), Math.Max(10, Width - (padL - 2) - 6), h)
                If _mask IsNot Nothing Then
                    _mask.Bounds = cb.Bounds
                    _mask.RefreshRing(2)
                    _mask.BringToFront()
                End If
                If _arrow IsNot Nothing Then
                    _arrow.SetBounds(Width - 32, 2, 26, Math.Max(12, Height - 4))
                    _arrow.BringToFront()
                End If
        End Select
        UpdateRegion()
    End Sub

    Private Sub UpdateRegion()
        Try
            If Width > 2 AndAlso Height > 2 Then
                Using path = RoundedRectPath(New Rectangle(0, 0, Width, Height), Height \ 2)
                    Dim old As Region = Me.Region
                    Me.Region = New Region(path)
                    If old IsNot Nothing Then old.Dispose()
                End Using
            End If
        Catch
        End Try
    End Sub

    Protected Overrides Sub OnResize(e As EventArgs)
        MyBase.OnResize(e)
        ArrangeChild()
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        If Width <= 2 OrElse Height <= 2 Then Return
        Dim r As New Rectangle(0, 0, Width - 1, Height - 1)
        Dim rad As Integer = Height \ 2
        Using br As New LinearGradientBrush(New Rectangle(r.X, r.Y, 1, Math.Max(1, r.Height)), Palette.FieldTop, Palette.FieldBottom, LinearGradientMode.Vertical)
            FillRounded(g, br, r, rad)
        End Using
        If _focused Then
            Using p As New Pen(Palette.FieldFocus, 2.0F)
                DrawRounded(g, p, Shrink(r, 1), rad - 1)
            End Using
            Using p As New Pen(Color.FromArgb(120, 255, 255, 255), 1.0F)
                DrawRounded(g, p, Shrink(r, 3), rad - 3)
            End Using
        Else
            Using bbr As New LinearGradientBrush(New Rectangle(r.X, r.Y, 1, Math.Max(1, r.Height)), Palette.FieldBorderTop, Palette.FieldBorderBottom, LinearGradientMode.Vertical)
                Using p As New Pen(bbr, 1.2F)
                    DrawRounded(g, p, r, rad)
                End Using
            End Using
        End If
    End Sub
End Class

''' <summary>
''' 胶囊形筛选标签栏（选中为活力蓝渐变胶囊，未选中为毛玻璃胶囊）。
''' </summary>
Friend Class UiTabStrip
    Inherits Control
    Public Palette As UiPalette
    Public Items As New List(Of String)
    Public Event SelectionChanged As EventHandler
    Private _selected As Integer = 0
    Private _hover As Integer = -1
    Private _rects As New List(Of Rectangle)
    Private _fontReg As Font
    Private _fontBold As Font

    Public Sub New(pal As UiPalette, regular As Font, bold As Font)
        Palette = pal
        _fontReg = regular
        _fontBold = bold
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw Or ControlStyles.Selectable Or ControlStyles.SupportsTransparentBackColor, True)
        TabStop = True
        BackColor = Color.Transparent
        AccessibleName = "页面标签"
        Cursor = Cursors.Default
    End Sub

    Public Property SelectedIndex As Integer
        Get
            Return _selected
        End Get
        Set(value As Integer)
            If value < 0 OrElse value >= Items.Count Then Return
            If _selected = value Then Return
            _selected = value
            Invalidate()
        End Set
    End Property

    Public Sub SetSelectedSilently(index As Integer)
        If index >= 0 AndAlso index < Items.Count Then
            _selected = index
            Invalidate()
        End If
    End Sub

    Public Sub SetPalette(pal As UiPalette)
        Palette = pal
        Invalidate()
    End Sub

    Public Sub SetFonts(regular As Font, bold As Font)
        _fontReg = regular
        _fontBold = bold
        Invalidate()
    End Sub

    Protected Overrides Function IsInputKey(keyData As Keys) As Boolean
        Select Case keyData And Keys.KeyCode
            Case Keys.Left, Keys.Right, Keys.Home, Keys.End, Keys.Enter, Keys.Space
                Return True
        End Select
        Return MyBase.IsInputKey(keyData)
    End Function

    Protected Overrides Sub OnKeyDown(e As KeyEventArgs)
        Dim ni As Integer = _selected
        Select Case e.KeyCode
            Case Keys.Left
                ni = Math.Max(0, _selected - 1)
            Case Keys.Right
                ni = Math.Min(Items.Count - 1, _selected + 1)
            Case Keys.Home
                ni = 0
            Case Keys.End
                ni = Math.Max(0, Items.Count - 1)
        End Select
        If ni <> _selected AndAlso Items.Count > 0 Then
            _selected = ni
            Invalidate()
            RaiseEvent SelectionChanged(Me, EventArgs.Empty)
            e.Handled = True
        End If
        MyBase.OnKeyDown(e)
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        _rects.Clear()
        Dim x As Integer = 0
        Dim h As Integer = Math.Max(24, Height - 4)
        For i As Integer = 0 To Items.Count - 1
            Dim tw As Integer = Math.Max(TextRenderer.MeasureText(Items(i), _fontReg).Width,
                                         TextRenderer.MeasureText(Items(i), _fontBold).Width)
            Dim w As Integer = Math.Max(74, tw + 34)
            Dim r As New Rectangle(x, 2, w, h)
            Dim rad As Integer = h \ 2
            _rects.Add(r)
            If i = _selected Then
                Using sh As New SolidBrush(Color.FromArgb(52, 34, 114, 255))
                    FillRounded(g, sh, New Rectangle(r.X + 1, r.Y + 2, r.Width, r.Height), rad)
                End Using
                Using br As New LinearGradientBrush(New Rectangle(r.X, r.Y, 1, Math.Max(1, r.Height)), Palette.Primary1, Palette.Primary2, LinearGradientMode.Vertical)
                    FillRounded(g, br, r, rad)
                End Using
                FillTopGloss(g, r, rad)
                Using hl As New Pen(Color.FromArgb(150, 255, 255, 255), 1.0F)
                    DrawRounded(g, hl, r, rad)
                End Using
                If Focused Then
                    Using fp As New Pen(Color.FromArgb(220, 255, 255, 255), 2.0F)
                        DrawRounded(g, fp, Shrink(r, 2), Math.Max(1, rad - 2))
                    End Using
                End If
                Dim f As Font = _fontBold
                Dim tr As New Rectangle(r.X, r.Y, r.Width, r.Height)
                TextRenderer.DrawText(g, Items(i), f, New Rectangle(tr.X, tr.Y + 1, tr.Width, tr.Height), Color.FromArgb(95, 10, 40, 100),
                                      TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPrefix Or TextFormatFlags.NoPadding)
                TextRenderer.DrawText(g, Items(i), f, tr, Palette.PrimaryText,
                                      TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPrefix Or TextFormatFlags.NoPadding)
            Else
                Dim hov As Boolean = (i = _hover)
                Using br As New LinearGradientBrush(New Rectangle(r.X, r.Y, 1, Math.Max(1, r.Height)),
                                                    If(hov, Palette.GlassHoverTop, Palette.GlassTop),
                                                    If(hov, Palette.GlassHoverBottom, Palette.GlassBottom), LinearGradientMode.Vertical)
                    FillRounded(g, br, r, rad)
                End Using
                Using bbr As New LinearGradientBrush(New Rectangle(r.X, r.Y, 1, Math.Max(1, r.Height)),
                                                     If(hov, Palette.FieldFocus, Palette.GlassBorderTop),
                                                     If(hov, Palette.FieldFocus, Palette.GlassBorderBottom), LinearGradientMode.Vertical)
                    Using p As New Pen(bbr, 1.2F)
                        DrawRounded(g, p, r, rad)
                    End Using
                End Using
                Dim col As Color = If(hov, Palette.Label, Palette.SecondaryLabel)
                TextRenderer.DrawText(g, Items(i), _fontReg, r, col,
                                      TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPrefix Or TextFormatFlags.NoPadding)
            End If
            x += w + 6
        Next
    End Sub

    Private Function HitTest(pt As Point) As Integer
        For i As Integer = 0 To _rects.Count - 1
            If _rects(i).Contains(pt) Then Return i
        Next
        Return -1
    End Function

    Protected Overrides Sub OnMouseMove(e As MouseEventArgs)
        Dim h As Integer = HitTest(e.Location)
        If h <> _hover Then
            _hover = h
            Cursor = If(h >= 0, Cursors.Hand, Cursors.Default)
            Invalidate()
        End If
        MyBase.OnMouseMove(e)
    End Sub

    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        If _hover <> -1 Then
            _hover = -1
            Cursor = Cursors.Default
            Invalidate()
        End If
        MyBase.OnMouseLeave(e)
    End Sub

    Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
        If e.Button = MouseButtons.Left Then
            Dim h As Integer = HitTest(e.Location)
            If h >= 0 Then
                Focus()
                If h <> _selected Then
                    _selected = h
                    Invalidate()
                    RaiseEvent SelectionChanged(Me, EventArgs.Empty)
                End If
            End If
        End If
        MyBase.OnMouseDown(e)
    End Sub

    Protected Overrides Sub OnGotFocus(e As EventArgs)
        MyBase.OnGotFocus(e)
        Invalidate()
    End Sub

    Protected Overrides Sub OnLostFocus(e As EventArgs)
        MyBase.OnLostFocus(e)
        Invalidate()
    End Sub
End Class

''' <summary>
''' 覆盖 ComboBox 原生浅色边框的 2px 遮罩环。
''' </summary>
Friend Class UiRingMask
    Inherits Control
    Public Fill As Color

    Public Sub New(fill As Color)
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
        Fill = fill
        BackColor = fill
        TabStop = False
        Enabled = False
    End Sub

    Public Sub SetFill(c As Color)
        Fill = c
        BackColor = c
        Invalidate()
    End Sub

    Public Sub RefreshRing(thickness As Integer)
        Try
            Dim old As Region = Me.Region
            Dim reg As New Region(New Rectangle(0, 0, Width, Height))
            reg.Exclude(New Rectangle(thickness, thickness, Math.Max(0, Width - thickness * 2), Math.Max(0, Height - thickness * 2)))
            Me.Region = reg
            If old IsNot Nothing Then old.Dispose()
        Catch
        End Try
        Invalidate()
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        e.Graphics.Clear(Fill)
    End Sub
End Class

''' <summary>
''' 自绘毛玻璃胶囊复选框：选中为薄荷-湖蓝渐变胶囊方块 + 白色对勾。
''' </summary>
Friend Class UiCheck
    Inherits CheckBox
    Public Palette As UiPalette
    Private _hover As Boolean

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw Or ControlStyles.SupportsTransparentBackColor, True)
        BackColor = Color.Transparent
    End Sub

    Public Sub SetPalette(pal As UiPalette)
        Palette = pal
        Invalidate()
    End Sub

    Protected Overrides Sub OnMouseEnter(e As EventArgs)
        _hover = True
        Invalidate()
        MyBase.OnMouseEnter(e)
    End Sub

    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        _hover = False
        Invalidate()
        MyBase.OnMouseLeave(e)
    End Sub

    Protected Overrides Sub OnCheckedChanged(e As EventArgs)
        MyBase.OnCheckedChanged(e)
        Invalidate()
    End Sub

    Protected Overrides Sub OnGotFocus(e As EventArgs)
        MyBase.OnGotFocus(e)
        Invalidate()
    End Sub

    Protected Overrides Sub OnLostFocus(e As EventArgs)
        MyBase.OnLostFocus(e)
        Invalidate()
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        If Palette Is Nothing Then
            MyBase.OnPaint(e)
            Return
        End If
        Dim g As Graphics = e.Graphics
        MyBase.OnPaintBackground(e)
        g.SmoothingMode = SmoothingMode.AntiAlias
        If _hover Then
            Using br As New SolidBrush(Color.FromArgb(If(Palette.IsDark, 80, 110), Palette.ControlHover))
                FillRounded(g, br, New Rectangle(0, 2, Width - 1, Height - 4), Math.Min(14, (Height - 4) \ 2))
            End Using
        End If
        Dim box As Integer = 18
        Dim bx As Integer = 6
        Dim by As Integer = Math.Max(1, (Height - box) \ 2)
        Dim brRect As New Rectangle(bx, by, box, box)
        If Checked Then
            Using sh As New SolidBrush(Color.FromArgb(60, 14, 120, 150))
                FillRounded(g, sh, New Rectangle(brRect.X, brRect.Y + 1, brRect.Width, brRect.Height), 6)
            End Using
            Using br As New LinearGradientBrush(New Rectangle(brRect.X, brRect.Y, 1, brRect.Height), Palette.Fresh1, Palette.Fresh2, LinearGradientMode.Vertical)
                FillRounded(g, br, brRect, 6)
            End Using
            FillTopGloss(g, brRect, 6)
            Using ps As New Pen(Color.FromArgb(90, 0, 60, 80), 2.4F)
                ps.StartCap = LineCap.Round
                ps.EndCap = LineCap.Round
                ps.LineJoin = LineJoin.Round
                g.DrawLines(ps, New Point() {
                    New Point(bx + 4, by + 10),
                    New Point(bx + 8, by + 14),
                    New Point(bx + 15, by + 6)
                })
            End Using
            Using p As New Pen(Color.White, 2.4F)
                p.StartCap = LineCap.Round
                p.EndCap = LineCap.Round
                p.LineJoin = LineJoin.Round
                g.DrawLines(p, New Point() {
                    New Point(bx + 4, by + 9),
                    New Point(bx + 8, by + 13),
                    New Point(bx + 14, by + 5)
                })
            End Using
        Else
            Using br As New LinearGradientBrush(New Rectangle(brRect.X, brRect.Y, 1, brRect.Height), Palette.FieldTop, Palette.FieldBottom, LinearGradientMode.Vertical)
                FillRounded(g, br, brRect, 6)
            End Using
            Using p As New Pen(Color.FromArgb(175, Palette.SecondaryLabel), 1.5F)
                DrawRounded(g, p, brRect, 6)
            End Using
        End If
        If Focused Then
            Using fp As New Pen(Palette.FieldFocus, 2.0F)
                DrawRounded(g, fp, New Rectangle(brRect.X - 2, brRect.Y - 2, brRect.Width + 4, brRect.Height + 4), 7)
            End Using
        End If
        Dim textX As Integer = bx + box + 10
        Dim tr As New Rectangle(textX, 0, Math.Max(1, Width - textX - 4), Height)
        TextRenderer.DrawText(g, Text, Font, tr, ForeColor,
                              TextFormatFlags.VerticalCenter Or TextFormatFlags.Left Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPrefix)
    End Sub
End Class

''' <summary>
''' 自绘胶囊按钮：主按钮为冰蓝双色渐变，次级按钮为毛玻璃胶囊，支持悬停/按压缩放回弹。
''' </summary>
Friend Class UiCapsuleButton
    Inherits Button
    Public Palette As UiPalette
    Public Role As String = "secondary"
    Private _hover As Boolean
    Private _pressed As Boolean
    Private _scale As Single = 1.0F
    Private WithEvents _timer As New Timer()
    Private _baseFont As Font
    Private _strongFont As Font

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw Or ControlStyles.SupportsTransparentBackColor, True)
        BackColor = Color.Transparent
        FlatStyle = FlatStyle.Flat
        FlatAppearance.BorderSize = 0
        UseVisualStyleBackColor = False
        Cursor = Cursors.Hand
        _timer.Interval = 14
    End Sub

    Public Sub SetStyleTokens(pal As UiPalette, buttonRole As String, baseFont As Font, strongFont As Font)
        Palette = pal
        Role = buttonRole
        _baseFont = baseFont
        _strongFont = strongFont
        Font = If(buttonRole = "primary" OrElse buttonRole = "warm", strongFont, baseFont)
        Invalidate()
    End Sub

    Private Sub UpdateRegionShape()
        Try
            If Width > 2 AndAlso Height > 2 Then
                Using path = RoundedRectPath(New Rectangle(0, 0, Width, Height), Height \ 2)
                    Dim old As Region = Me.Region
                    Me.Region = New Region(path)
                    If old IsNot Nothing Then old.Dispose()
                End Using
            End If
        Catch
        End Try
    End Sub

    Protected Overrides Sub OnResize(e As EventArgs)
        MyBase.OnResize(e)
        UpdateRegionShape()
    End Sub

    Protected Overrides Sub OnMouseEnter(e As EventArgs)
        _hover = True
        Invalidate()
        MyBase.OnMouseEnter(e)
    End Sub

    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        _hover = False
        If _pressed Then
            _pressed = False
            StartRebound()
        End If
        Invalidate()
        MyBase.OnMouseLeave(e)
    End Sub

    Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
        If e.Button = MouseButtons.Left Then
            _pressed = True
            If SystemInformation.UIEffectsEnabled Then
                _scale = 0.95F
            End If
            Invalidate()
        End If
        MyBase.OnMouseDown(e)
    End Sub

    Protected Overrides Sub OnMouseUp(e As MouseEventArgs)
        If _pressed Then
            _pressed = False
            StartRebound()
        End If
        Invalidate()
        MyBase.OnMouseUp(e)
    End Sub

    Private Sub StartRebound()
        If Not SystemInformation.UIEffectsEnabled Then
            _scale = 1.0F
            Return
        End If
        _timer.Stop()
        _timer.Start()
    End Sub

    Private Sub TimerTick(sender As Object, e As EventArgs) Handles _timer.Tick
        _scale += 0.025F
        If _scale >= 1.0F Then
            _scale = 1.0F
            _timer.Stop()
        End If
        Invalidate()
    End Sub

    Protected Overrides Sub OnEnabledChanged(e As EventArgs)
        MyBase.OnEnabledChanged(e)
        Invalidate()
    End Sub

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing Then
            _timer.Stop()
            _timer.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        If Palette Is Nothing Then
            MyBase.OnPaint(e)
            Return
        End If
        Dim g As Graphics = e.Graphics
        MyBase.OnPaintBackground(e)
        g.SmoothingMode = SmoothingMode.AntiAlias
        If Width <= 4 OrElse Height <= 4 Then Return
        Dim full As New Rectangle(1, 1, Width - 2, Height - 5)
        If _scale < 0.999F Then
            Dim nw As Integer = Math.Max(2, CInt(full.Width * _scale))
            Dim nh As Integer = Math.Max(2, CInt(full.Height * _scale))
            full = New Rectangle(full.X + (full.Width - nw) \ 2, full.Y + (full.Height - nh) \ 2, nw, nh)
        End If
        Dim rad As Integer = full.Height \ 2
        Dim enabled As Boolean = Me.Enabled
        Select Case Role
            Case "primary"
                Dim c1 As Color = If(_pressed, Palette.PrimaryPressed1, If(_hover, Palette.PrimaryHover1, Palette.Primary1))
                Dim c2 As Color = If(_pressed, Palette.PrimaryPressed2, If(_hover, Palette.PrimaryHover2, Palette.Primary2))
                If Not enabled Then
                    c1 = Color.FromArgb(150, c1)
                    c2 = Color.FromArgb(150, c2)
                End If
                Using sh As New SolidBrush(Color.FromArgb(If(_hover, 96, 64), 34, 114, 255))
                    FillRounded(g, sh, New Rectangle(full.X + 1, full.Y + 3, full.Width, full.Height), rad)
                End Using
                Using br As New LinearGradientBrush(New Rectangle(full.X, full.Y, 1, Math.Max(1, full.Height)), c1, c2, LinearGradientMode.Vertical)
                    FillRounded(g, br, full, rad)
                End Using
                FillTopGloss(g, full, rad)
                Using hl As New Pen(Color.FromArgb(190, 255, 255, 255), 1.2F)
                    DrawRounded(g, hl, full, rad)
                End Using
                DrawButtonText(g, full, Palette.PrimaryText, True)
            Case "warm"
                Dim c1 As Color = If(_pressed, Palette.WarmGlassBottom, Palette.WarmGlassTop)
                Dim c2 As Color = If(_pressed, Palette.WarmGlassTop, Palette.WarmGlassBottom)
                Using sh As New SolidBrush(Color.FromArgb(46, 255, 120, 70))
                    FillRounded(g, sh, New Rectangle(full.X + 1, full.Y + 3, full.Width, full.Height), rad)
                End Using
                Using br As New LinearGradientBrush(New Rectangle(full.X, full.Y, 1, Math.Max(1, full.Height)), c1, c2, LinearGradientMode.Vertical)
                    FillRounded(g, br, full, rad)
                End Using
                FillTopGloss(g, full, rad)
                Using bbr As New LinearGradientBrush(New Rectangle(full.X, full.Y, 1, Math.Max(1, full.Height)), Palette.Warm1, Palette.Warm2, LinearGradientMode.Vertical)
                    Using p As New Pen(bbr, If(_hover, 1.8F, 1.3F))
                        DrawRounded(g, p, full, rad)
                    End Using
                End Using
                DrawSparkle(g, full, 17, 8, Palette.Warm1, Palette.Warm2)
                DrawButtonText(g, full, Palette.WarmText, True, 12)
            Case Else
                Using sh As New SolidBrush(If(_hover, Color.FromArgb(52, 60, 120, 200), Palette.GlassShadow))
                    FillRounded(g, sh, New Rectangle(full.X + 1, full.Y + 3, full.Width, full.Height), rad)
                End Using
                Using br As New LinearGradientBrush(New Rectangle(full.X, full.Y, 1, Math.Max(1, full.Height)),
                                                    If(_hover, Palette.GlassHoverTop, Palette.GlassTop),
                                                    If(_hover, Palette.GlassHoverBottom, Palette.GlassBottom), LinearGradientMode.Vertical)
                    FillRounded(g, br, full, rad)
                End Using
                FillTopGloss(g, full, rad)
                Using bbr As New LinearGradientBrush(New Rectangle(full.X, full.Y, 1, Math.Max(1, full.Height)),
                                                     If(_hover, Palette.FieldFocus, Palette.GlassBorderTop),
                                                     If(_hover, Palette.FieldFocus, Palette.GlassBorderBottom), LinearGradientMode.Vertical)
                    Using p As New Pen(bbr, If(_hover, 1.8F, 1.3F))
                        DrawRounded(g, p, full, rad)
                    End Using
                End Using
                DrawButtonText(g, full, Palette.AccentText, False)
        End Select
        If Focused AndAlso enabled Then
            Using fp As New Pen(If(Role = "primary", Color.FromArgb(220, 255, 255, 255), Palette.FieldFocus), 2.0F)
                DrawRounded(g, fp, Shrink(full, 2), Math.Max(1, rad - 2))
            End Using
        End If
    End Sub

    Private Sub DrawButtonText(g As Graphics, r As Rectangle, color As Color, bold As Boolean, Optional rightPad As Integer = 0)
        Dim f As Font = If(bold, _strongFont, _baseFont)
        If f Is Nothing Then f = Me.Font
        Dim tr As New Rectangle(r.X + rightPad, r.Y, Math.Max(1, r.Width - rightPad), r.Height)
        If Role = "primary" Then
            TextRenderer.DrawText(g, Text, f, New Rectangle(tr.X, tr.Y + 1, tr.Width, tr.Height), Color.FromArgb(110, 10, 40, 100),
                                  TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPrefix Or TextFormatFlags.NoPadding)
        End If
        TextRenderer.DrawText(g, Text, f, tr, color,
                              TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPrefix Or TextFormatFlags.NoPadding)
    End Sub

    Private Sub DrawSparkle(g As Graphics, r As Rectangle, size As Integer, leftOffset As Integer, c1 As Color, c2 As Color)
        Dim textSize As Size = TextRenderer.MeasureText(Text, _strongFont)
        Dim cx As Integer = r.X + (r.Width - textSize.Width) \ 2 - leftOffset
        Dim cy As Integer = r.Y + r.Height \ 2
        Dim rr As Single = size / 2.0F
        Dim pts() As PointF = {
            New PointF(cx, cy - rr),
            New PointF(cx + rr * 0.28F, cy - rr * 0.28F),
            New PointF(cx + rr, cy),
            New PointF(cx + rr * 0.28F, cy + rr * 0.28F),
            New PointF(cx, cy + rr),
            New PointF(cx - rr * 0.28F, cy + rr * 0.28F),
            New PointF(cx - rr, cy),
            New PointF(cx - rr * 0.28F, cy - rr * 0.28F)
        }
        Using br As New LinearGradientBrush(New Rectangle(cx - size, cy - size, size * 2, size * 2), c1, c2, LinearGradientMode.Vertical)
            g.FillPolygon(br, pts)
        End Using
    End Sub
End Class

''' <summary>
''' 输入框右侧的自绘下拉箭头。
''' </summary>
Friend Class UiChevron
    Inherits Control
    Public Palette As UiPalette
    Private _hover As Boolean
    Public Event ToggleRequested As EventHandler

    Public Sub New(pal As UiPalette)
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
        Palette = pal
        BackColor = pal.FieldBg
        Cursor = Cursors.Hand
        TabStop = False
    End Sub

    Public Sub SetPalette(pal As UiPalette)
        Palette = pal
        BackColor = pal.FieldBg
        Invalidate()
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g = e.Graphics
        g.Clear(Palette.FieldBg)
        g.SmoothingMode = SmoothingMode.AntiAlias
        Dim cx As Integer = Width \ 2
        Dim cy As Integer = Height \ 2
        Dim col As Color = If(_hover, Palette.Accent, Palette.SecondaryLabel)
        Using p As New Pen(col, 1.9F)
            p.StartCap = LineCap.Round
            p.EndCap = LineCap.Round
            p.LineJoin = LineJoin.Round
            g.DrawLines(p, New Point() {
                New Point(cx - 4, cy - 2),
                New Point(cx, cy + 3),
                New Point(cx + 4, cy - 2)
            })
        End Using
    End Sub

    Protected Overrides Sub OnMouseEnter(e As EventArgs)
        _hover = True
        Invalidate()
        MyBase.OnMouseEnter(e)
    End Sub

    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        _hover = False
        Invalidate()
        MyBase.OnMouseLeave(e)
    End Sub

    Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
        If e.Button = MouseButtons.Left Then
            RaiseEvent ToggleRequested(Me, EventArgs.Empty)
        End If
        MyBase.OnMouseDown(e)
    End Sub
End Class

''' <summary>
''' 数字输入框右侧的自绘上下步进胶囊按钮。
''' </summary>
Friend Class UiSpinner
    Inherits Control
    Public Palette As UiPalette
    Private ReadOnly _host As NumericUpDown
    Private _hoverPart As Integer = 0

    Public Sub New(pal As UiPalette, host As NumericUpDown)
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
        Palette = pal
        _host = host
        BackColor = pal.FieldBg
        Cursor = Cursors.Hand
        TabStop = False
    End Sub

    Public Sub SetPalette(pal As UiPalette)
        Palette = pal
        BackColor = pal.FieldBg
        Invalidate()
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g = e.Graphics
        g.Clear(Palette.FieldBg)
        g.SmoothingMode = SmoothingMode.AntiAlias
        Dim cx As Integer = Width \ 2
        Dim mid As Integer = Height \ 2
        Dim colUp As Color = If(_hoverPart = 1, Palette.Accent, Palette.SecondaryLabel)
        Dim colDown As Color = If(_hoverPart = 2, Palette.Accent, Palette.SecondaryLabel)
        Using p As New Pen(colUp, 1.7F)
            p.StartCap = LineCap.Round
            p.EndCap = LineCap.Round
            p.LineJoin = LineJoin.Round
            g.DrawLines(p, New Point() {
                New Point(cx - 3, mid - 2),
                New Point(cx, mid - 6),
                New Point(cx + 3, mid - 2)
            })
        End Using
        Using p As New Pen(colDown, 1.7F)
            p.StartCap = LineCap.Round
            p.EndCap = LineCap.Round
            p.LineJoin = LineJoin.Round
            g.DrawLines(p, New Point() {
                New Point(cx - 3, mid + 2),
                New Point(cx, mid + 6),
                New Point(cx + 3, mid + 2)
            })
        End Using
    End Sub

    Private Function HitPart(pt As Point) As Integer
        Return If(pt.Y < Height \ 2, 1, 2)
    End Function

    Protected Overrides Sub OnMouseMove(e As MouseEventArgs)
        Dim hp As Integer = HitPart(e.Location)
        If hp <> _hoverPart Then
            _hoverPart = hp
            Invalidate()
        End If
        MyBase.OnMouseMove(e)
    End Sub

    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        If _hoverPart <> 0 Then
            _hoverPart = 0
            Invalidate()
        End If
        MyBase.OnMouseLeave(e)
    End Sub

    Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
        If e.Button = MouseButtons.Left Then
            Try
                Dim delta As Decimal = If(HitPart(e.Location) = 1, _host.Increment, -_host.Increment)
                Dim v As Decimal = _host.Value + delta
                If v < _host.Minimum Then v = _host.Minimum
                If v > _host.Maximum Then v = _host.Maximum
                _host.Value = v
            Catch
            End Try
        End If
        MyBase.OnMouseDown(e)
    End Sub
End Class

''' <summary>
''' 毛玻璃青春风格 DataGridView：自绘下拉按钮 + 滚动边缘渐变柔化。
''' </summary>
Friend Class UiGrid
    Inherits DataGridView
    Public Palette As UiPalette

    Public Sub New()
        MyBase.New()
        AddHandler Me.CellPainting, AddressOf HandleCellPainting
    End Sub

    Public Sub SetPalette(pal As UiPalette)
        Palette = pal
        Invalidate()
    End Sub

    Private Sub HandleCellPainting(sender As Object, e As DataGridViewCellPaintingEventArgs)
        e.Paint(e.ClipBounds, DataGridViewPaintParts.All)
        e.Handled = True
        If Palette Is Nothing OrElse e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Return
        Try
            Dim cell As DataGridViewCell = Nothing
            If e.RowIndex < Me.RowCount AndAlso e.ColumnIndex < Me.ColumnCount Then
                cell = Me.Rows(e.RowIndex).Cells(e.ColumnIndex)
            End If
            If TypeOf cell Is DataGridViewComboBoxCell Then
                Dim br As New Rectangle(e.CellBounds.Right - 24, e.CellBounds.Top + 1, 18, 20)
                Dim gb As Graphics = e.Graphics
                Dim stb As GraphicsState = gb.Save()
                gb.SmoothingMode = SmoothingMode.AntiAlias
                gb.SetClip(e.ClipBounds)
                Using sh As New SolidBrush(Color.FromArgb(26, 60, 120, 180))
                    FillRounded(gb, sh, New Rectangle(br.X, br.Y + 1, br.Width, br.Height), 6)
                End Using
                Using path = RoundedRectPath(br, 6)
                    Using b As New LinearGradientBrush(New Rectangle(br.X, br.Y, 1, br.Height), Palette.FieldTop, Palette.FieldBottom, LinearGradientMode.Vertical)
                        gb.FillPath(b, path)
                    End Using
                    Using p As New Pen(Palette.FieldBorder, 1.0F)
                        gb.DrawPath(p, path)
                    End Using
                End Using
                Dim cx As Integer = br.X + br.Width \ 2
                Dim cy As Integer = br.Y + br.Height \ 2
                Using p As New Pen(Palette.AccentText, 1.6F)
                    p.StartCap = LineCap.Round
                    p.EndCap = LineCap.Round
                    p.LineJoin = LineJoin.Round
                    gb.DrawLines(p, New Point() {
                        New Point(cx - 3, cy - 2),
                        New Point(cx, cy + 2),
                        New Point(cx + 3, cy - 2)
                    })
                End Using
                gb.Restore(stb)
            End If
            Dim first As Integer = Me.FirstDisplayedScrollingRowIndex
            If first < 0 Then Return
            Dim visible As Integer = Me.DisplayedRowCount(False)
            If visible <= 0 Then Return
            Dim last As Integer = first + visible - 1
            If last >= Me.RowCount Then last = Me.RowCount - 1
            Dim band As Integer = 24
            Dim g As Graphics = e.Graphics
            Dim state As GraphicsState = g.Save()
            g.SetClip(e.ClipBounds)
            If first > 0 AndAlso e.RowIndex = first Then
                Dim top As Integer = Me.ColumnHeadersHeight
                Dim rect As New Rectangle(0, top, Math.Max(1, Me.ClientSize.Width), band)
                Using br As New LinearGradientBrush(New Rectangle(0, top, 1, band), Palette.GridBg, Color.FromArgb(0, Palette.GridBg), LinearGradientMode.Vertical)
                    g.FillRectangle(br, rect)
                End Using
            End If
            If last < Me.RowCount - 1 AndAlso e.RowIndex = last Then
                Dim bottom As Integer = Me.ClientSize.Height
                Dim rect As New Rectangle(0, bottom - band, Math.Max(1, Me.ClientSize.Width), band)
                Using br As New LinearGradientBrush(New Rectangle(0, bottom - band, 1, band), Color.FromArgb(0, Palette.GridBg), Palette.GridBg, LinearGradientMode.Vertical)
                    g.FillRectangle(br, rect)
                End Using
            End If
            g.Restore(state)
        Catch
        End Try
    End Sub
End Class
