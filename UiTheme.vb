Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Runtime.InteropServices
Imports System.Windows.Forms

''' <summary>
''' 青春毛玻璃胶囊 UI 层：仅负责配色、背景、布局层级与交互反馈，不触碰存档 / 加密 / 物品 ID 逻辑。
''' </summary>
Friend Module UiTheme
    Private Const FamilyName As String = "Microsoft YaHei UI"
    Private Const HeaderX As Integer = 14
    Private Const HeaderY As Integer = 12
    Private Const HeaderH As Integer = 104
    Private Const StripY As Integer = 128
    Private Const StripH As Integer = 36
    Private Const BodyTop As Integer = 168
    Private Const BottomMargin As Integer = 14
    Private Const CardGap As Integer = 8
    Private Const Row0 As Integer = 32
    Private Const RowStep As Integer = 30
    Private Const FieldH As Integer = 28
    Private Const CardH4 As Integer = 164
    Private Const CardH2 As Integer = 104

    Private ReadOnly _states As New Dictionary(Of Form, UiState)()

    <DllImport("dwmapi.dll")>
    Private Function DwmSetWindowAttribute(hwnd As IntPtr, attr As Integer, ByRef value As Integer, size As Integer) As Integer
    End Function

    <DllImport("uxtheme.dll", CharSet:=CharSet.Unicode, SetLastError:=True)>
    Private Function SetWindowTheme(hwnd As IntPtr, pszSubAppName As String, pszSubIdList As String) As Integer
    End Function

    Public Sub Apply(form As Form)
        If _states.ContainsKey(form) Then Return
        Dim host = TryCast(form, DeS)
        If host Is Nothing Then Return
        Dim st As New UiState(host, UiPalette.Current())
        _states(form) = st

        host.SuspendLayout()
        host.AutoScaleMode = AutoScaleMode.None
        host.ClientSize = New Size(1040, 720)
        host.BackColor = st.Pal.WindowBg
        host.ForeColor = st.Pal.Label
        host.BackgroundImageLayout = ImageLayout.Stretch

        st.BaseFont = New Font(FamilyName, 10.0F, FontStyle.Regular, GraphicsUnit.Point)
        st.StrongFont = New Font(FamilyName, 10.0F, FontStyle.Bold, GraphicsUnit.Point)
        st.TitleFont = New Font(FamilyName, 10.5F, FontStyle.Bold, GraphicsUnit.Point)
        st.CaptionFont = New Font(FamilyName, 9.0F, FontStyle.Regular, GraphicsUnit.Point)
        st.TabFont = New Font(FamilyName, 10.0F, FontStyle.Regular, GraphicsUnit.Point)
        st.TabBoldFont = New Font(FamilyName, 10.0F, FontStyle.Bold, GraphicsUnit.Point)
        st.GridFont = New Font(FamilyName, 9.5F, FontStyle.Regular, GraphicsUnit.Point)
        st.GridBoldFont = New Font(FamilyName, 9.5F, FontStyle.Bold, GraphicsUnit.Point)
        host.Font = st.BaseFont

        BuildHeader(st)
        BuildCharacter(st)
        BuildEquipment(st)
        BuildInventory(st)
        BuildFlags(st)
        BuildStats(st)
        BuildTabStrips(st)
        StyleState(st)
        Try
            host.MinimumSize = host.Size
        Catch
        End Try
        Relayout(st)
        host.ResumeLayout(True)
        ApplyTitleBar(st)
        host.PerformLayout()

        AddHandler host.Shown, Sub(s, e) ApplyTitleBar(st)
        AddHandler host.Resize, Sub(s, e) Relayout(st)
        AddHandler Microsoft.Win32.SystemEvents.UserPreferenceChanged, AddressOf st.UserPreferenceChanged
        AddHandler host.FormClosed, AddressOf st.FormClosedHandler
    End Sub

    ' ------------------------------------------------------------------
    ' 青春云雾渐变背景
    ' ------------------------------------------------------------------
    Private Function BuildBackdrop(w As Integer, h As Integer, pal As UiPalette) As Bitmap
        Dim bmp As New Bitmap(Math.Max(1, w), Math.Max(1, h), Imaging.PixelFormat.Format32bppArgb)
        Using g As Graphics = Graphics.FromImage(bmp)
            g.SmoothingMode = SmoothingMode.AntiAlias
            g.PixelOffsetMode = PixelOffsetMode.HighQuality
            If pal.IsDark Then
                Using br As New LinearGradientBrush(New Rectangle(0, 0, w, h), Color.FromArgb(&HD, &H12, &H20), Color.FromArgb(&H15, &H1D, &H33), 35.0F)
                    Dim blend As New ColorBlend(3)
                    blend.Colors = New Color() {Color.FromArgb(&HD, &H12, &H20), Color.FromArgb(&H12, &H18, &H2C), Color.FromArgb(&H11, &H18, &H27)}
                    blend.Positions = New Single() {0.0F, 0.55F, 1.0F}
                    br.InterpolationColors = blend
                    g.FillRectangle(br, 0, 0, w, h)
                End Using
                DrawGlow(g, CInt(w * 0.86), CInt(h * 0.06), 310, Color.FromArgb(170, 38, 92, 220))
                DrawGlow(g, CInt(w * 0.1), CInt(h * 0.42), 330, Color.FromArgb(140, 92, 62, 230))
                DrawGlow(g, CInt(w * 0.9), CInt(h * 0.92), 280, Color.FromArgb(110, 20, 142, 182))
                DrawGlow(g, CInt(w * 0.3), CInt(h * 0.98), 240, Color.FromArgb(72, 130, 40, 120))
            Else
                Using br As New LinearGradientBrush(New Rectangle(0, 0, w, h), Color.FromArgb(&HF2, &HF6, &HFF), Color.FromArgb(&HEF, &HFA, &HF8), 35.0F)
                    Dim blend As New ColorBlend(3)
                    blend.Colors = New Color() {Color.FromArgb(&HF2, &HF6, &HFF), Color.FromArgb(&HF7, &HF2, &HFF), Color.FromArgb(&HEF, &HFA, &HF8)}
                    blend.Positions = New Single() {0.0F, 0.52F, 1.0F}
                    br.InterpolationColors = blend
                    g.FillRectangle(br, 0, 0, w, h)
                End Using
                DrawGlow(g, CInt(w * 0.87), CInt(h * 0.06), 300, Color.FromArgb(125, 150, 200, 255))
                DrawGlow(g, CInt(w * 0.1), CInt(h * 0.36), 310, Color.FromArgb(108, 178, 142, 255))
                DrawGlow(g, CInt(w * 0.9), CInt(h * 0.92), 280, Color.FromArgb(96, 110, 238, 208))
                DrawGlow(g, CInt(w * 0.28), CInt(h * 0.99), 230, Color.FromArgb(88, 255, 186, 150))
            End If
        End Using
        Return bmp
    End Function

    Private Sub DrawGlow(g As Graphics, cx As Integer, cy As Integer, r As Integer, center As Color)
        Try
            Using path As New GraphicsPath()
                path.AddEllipse(cx - r, cy - r, r * 2, r * 2)
                Using pgb As New PathGradientBrush(path)
                    pgb.CenterColor = center
                    Dim edge As Color = Color.FromArgb(0, center.R, center.G, center.B)
                    Dim colors(path.PointCount - 1) As Color
                    For i As Integer = 0 To colors.Length - 1
                        colors(i) = edge
                    Next
                    pgb.SurroundColors = colors
                    pgb.CenterPoint = New PointF(cx, cy)
                    g.FillPath(pgb, path)
                End Using
            End Using
        Catch
        End Try
    End Sub

    ' ------------------------------------------------------------------
    ' 构建：顶栏
    ' ------------------------------------------------------------------
    Private Sub BuildHeader(st As UiState)
        Dim h As New UiHeaderPanel(st.Pal)
        Dim host = st.Host
        st.Header = h
        host.Controls.Add(h)
        h.TabIndex = 0

        PutLabel(st, h, host.lblG1File, 18, 14, 82, 36, ContentAlignment.MiddleLeft, "label")
        PutField(st, h, host.txtDeSFolder, 104, 14, 780, 36, 0)
        PutButton(st, h, host.btnDeSBrowse, "secondary", 894, 14, 96, 36, 1)
        PutLabel(st, h, host.Label60, 18, 58, 62, 36, ContentAlignment.MiddleLeft, "label")
        PutField(st, h, host.nmbSaveNum, 84, 58, 82, 36, 2)
        PutLabel(st, h, host.Label25, 180, 58, 76, 36, ContentAlignment.MiddleLeft, "label")
        PutField(st, h, host.txtProfNum, 260, 58, 140, 36, 3)
        PutButton(st, h, host.btnDeSOpen, "secondary", 780, 58, 92, 36, 4)
        PutButton(st, h, host.btnDeSSave, "primary", 882, 58, 112, 36, 5)
    End Sub

    ' ------------------------------------------------------------------
    ' 构建：角色页
    ' ------------------------------------------------------------------
    Private Sub BuildCharacter(st As UiState)
        Dim h = st.Host
        Dim page = h.tabChar

        Dim profile = AddCard(st, page, "char.profile", "角色资料", 0, CardH4, "blue")
        PutLabel(st, profile, h.Label24, 16, Row0, 52, FieldH)
        PutField(st, profile, h.txtName, 70, Row0, 180, FieldH, 0)
        PutLabel(st, profile, h.Label28, 270, Row0, 52, FieldH)
        PutField(st, profile, h.cmbGender, 322, Row0, 116, FieldH, 1)

        PutLabel(st, profile, h.Label47, 16, Row0 + RowStep, 52, FieldH)
        PutField(st, profile, h.cmbStartClass, 70, Row0 + RowStep, 180, FieldH, 2)
        PutLabel(st, profile, h.Label33, 270, Row0 + RowStep, 52, FieldH)
        PutField(st, profile, h.cmbHairstyle, 322, Row0 + RowStep, 116, FieldH, 3)

        PutLabel(st, profile, h.Label58, 16, Row0 + RowStep * 2, 68, FieldH)
        PutField(st, profile, h.cmbLocations, 88, Row0 + RowStep * 2, 238, FieldH, 4)
        PutLabel(st, profile, h.Label57, 336, Row0 + RowStep * 2, 76, FieldH)
        PutField(st, profile, h.txtPhantomType, 416, Row0 + RowStep * 2, 68, FieldH, 5)

        PutLabel(st, profile, h.Label29, 16, Row0 + RowStep * 3, 52, FieldH)
        PutLabel(st, profile, h.Label30, 76, Row0 + RowStep * 3, 18, FieldH)
        PutField(st, profile, h.txtHairR, 96, Row0 + RowStep * 3, 64, FieldH, 6)
        PutLabel(st, profile, h.Label31, 180, Row0 + RowStep * 3, 18, FieldH)
        PutField(st, profile, h.txtHairG, 200, Row0 + RowStep * 3, 64, FieldH, 7)
        PutLabel(st, profile, h.Label32, 284, Row0 + RowStep * 3, 18, FieldH)
        PutField(st, profile, h.txtHairB, 304, Row0 + RowStep * 3, 64, FieldH, 8)

        Dim attrs = AddCard(st, page, "char.attrs", "属性", 1, CardH4, "teal")
        MakeLabel(st, attrs, "当前", 88, 10, 48, 18, ContentAlignment.MiddleLeft, "caption")
        MakeLabel(st, attrs, "上限", 160, 10, 48, 18, ContentAlignment.MiddleLeft, "caption")
        AddStatRow(st, attrs, h.Label16, h.txtCurrHP, h.txtMaxHP, Row0, 0, True)
        AddStatRow(st, attrs, h.Label10, h.txtCurrMP, h.txtMaxMP, Row0 + RowStep, 2, True)
        AddStatRow(st, attrs, h.Label15, h.txtCurrStam, h.txtMaxStam, Row0 + RowStep * 2, 4, True)
        AddStatRow(st, attrs, h.Label14, h.txtVit, Nothing, Row0 + RowStep * 3, 6, False)
        AddRightStatRow(st, attrs, h.Label13, h.txtInt, Row0, 7)
        AddRightStatRow(st, attrs, h.Label12, h.txtEnd, Row0 + RowStep, 8)
        AddRightStatRow(st, attrs, h.Label11, h.txtStr, Row0 + RowStep * 2, 9)

        Dim tend = AddCard(st, page, "char.tend", "世界倾向", 2, CardH4, "purple")
        h.Label7.Visible = False
        h.Label1.Text = "角色倾向"
        PutLabel(st, tend, h.Label1, 16, Row0, 118, FieldH, ContentAlignment.MiddleRight)
        PutField(st, tend, h.txtCharTendency, 142, Row0, 76, FieldH, 0)
        PutLabel(st, tend, h.Label8, 16, Row0 + RowStep, 118, FieldH, ContentAlignment.MiddleRight)
        PutField(st, tend, h.txtNexusTendency, 142, Row0 + RowStep, 76, FieldH, 1)
        PutLabel(st, tend, h.Label2, 16, Row0 + RowStep * 2, 118, FieldH, ContentAlignment.MiddleRight)
        PutField(st, tend, h.txtW1Tendency, 142, Row0 + RowStep * 2, 76, FieldH, 2)
        PutLabel(st, tend, h.Label3, 16, Row0 + RowStep * 3, 118, FieldH, ContentAlignment.MiddleRight)
        PutField(st, tend, h.txtW2Tendency, 142, Row0 + RowStep * 3, 76, FieldH, 3)
        PutLabel(st, tend, h.Label4, 236, Row0, 122, FieldH, ContentAlignment.MiddleRight)
        PutField(st, tend, h.txtW3Tendency, 366, Row0, 76, FieldH, 4)
        PutLabel(st, tend, h.Label5, 236, Row0 + RowStep, 122, FieldH, ContentAlignment.MiddleRight)
        PutField(st, tend, h.txtW4Tendency, 366, Row0 + RowStep, 76, FieldH, 5)
        PutLabel(st, tend, h.Label6, 236, Row0 + RowStep * 2, 122, FieldH, ContentAlignment.MiddleRight)
        PutField(st, tend, h.txtW5Tendency, 366, Row0 + RowStep * 2, 76, FieldH, 6)
        PutLabel(st, tend, h.Label36, 366, 10, 100, 18, ContentAlignment.MiddleLeft, "caption")

        Dim loc = AddCard(st, page, "char.loc", "位置", 3, CardH2, "blue")
        PutLabel(st, loc, h.Label26, 16, Row0, 40, FieldH)
        PutField(st, loc, h.txtWorld, 60, Row0, 60, FieldH, 0)
        PutLabel(st, loc, h.Label27, 128, Row0, 40, FieldH)
        PutField(st, loc, h.txtBlock, 172, Row0, 60, FieldH, 1)
        MakeLabel(st, loc, "当前区域", 252, Row0, 64, FieldH, ContentAlignment.MiddleLeft, "caption")
        PutLabel(st, loc, h.lblWorldName, 320, Row0, 150, FieldH, ContentAlignment.MiddleLeft, "strong")
        PutLabel(st, loc, h.Label9, 16, Row0 + RowStep, 16, FieldH)
        PutField(st, loc, h.txtXpos, 36, Row0 + RowStep, 72, FieldH, 2)
        PutLabel(st, loc, h.Label54, 120, Row0 + RowStep, 16, FieldH)
        PutField(st, loc, h.txtYpos, 140, Row0 + RowStep, 72, FieldH, 3)
        PutLabel(st, loc, h.Label55, 224, Row0 + RowStep, 16, FieldH)
        PutField(st, loc, h.txtZpos, 244, Row0 + RowStep, 72, FieldH, 4)
        PutLabel(st, loc, h.Label56, 328, Row0 + RowStep, 44, FieldH, ContentAlignment.MiddleRight)
        PutField(st, loc, h.txtRot, 378, Row0 + RowStep, 82, FieldH, 5)

        Dim other = AddCard(st, page, "char.other", "其他属性", 4, CardH4, "purple")
        PutLabel(st, other, h.Label20, 16, Row0, 80, FieldH, ContentAlignment.MiddleRight)
        PutField(st, other, h.txtDex, 104, Row0, 100, FieldH, 0)
        PutLabel(st, other, h.Label19, 16, Row0 + RowStep, 80, FieldH, ContentAlignment.MiddleRight)
        PutField(st, other, h.txtMagic, 104, Row0 + RowStep, 100, FieldH, 1)
        PutLabel(st, other, h.Label18, 16, Row0 + RowStep * 2, 80, FieldH, ContentAlignment.MiddleRight)
        PutField(st, other, h.txtFaith, 104, Row0 + RowStep * 2, 100, FieldH, 2)
        PutLabel(st, other, h.Label17, 16, Row0 + RowStep * 3, 80, FieldH, ContentAlignment.MiddleRight)
        PutField(st, other, h.txtLuck, 104, Row0 + RowStep * 3, 100, FieldH, 3)
        PutLabel(st, other, h.Label21, 246, Row0, 100, FieldH, ContentAlignment.MiddleRight)
        PutField(st, other, h.txtSouls, 354, Row0, 112, FieldH, 4)
        PutLabel(st, other, h.Label23, 246, Row0 + RowStep, 100, FieldH, ContentAlignment.MiddleRight)
        PutField(st, other, h.txtLevelsPurchased, 354, Row0 + RowStep, 112, FieldH, 5)
        PutLabel(st, other, h.Label50, 246, Row0 + RowStep * 2, 100, FieldH, ContentAlignment.MiddleRight)
        PutField(st, other, h.txtSpellSlots, 354, Row0 + RowStep * 2, 112, FieldH, 6)
        PutLabel(st, other, h.Label51, 246, Row0 + RowStep * 3, 100, FieldH, ContentAlignment.MiddleRight)
        PutField(st, other, h.txtMiracleSlots, 354, Row0 + RowStep * 3, 112, FieldH, 7)

        Dim tip = AddCard(st, page, "char.tip", "小贴士", 5, 86, "warm")
        Dim hint = MakeLabel(st, tip, "修改完成后点击右上角「保存」写入存档；修改前请务必备份整个存档目录。",
                             16, 32, 470, 44, ContentAlignment.TopLeft, "hint")
        hint.Name = "uiHintChar"

        Dim dock = AddCard(st, page, "char.dock", "", 6, 56, "blue")
        dock.Radius = 28
        PutLabel(st, dock, h.Label52, 18, 11, 30, FieldH, ContentAlignment.MiddleLeft, "label")
        PutField(st, dock, h.txtF1, 50, 11, 160, FieldH, 0)
        PutLabel(st, dock, h.Label53, 226, 11, 30, FieldH, ContentAlignment.MiddleLeft, "label")
        PutField(st, dock, h.txtF2, 258, 11, 160, FieldH, 1)
    End Sub

    Private Sub AddStatRow(st As UiState, parent As Control, lbl As Label, cur As TextBox, max As TextBox, y As Integer, tab As Integer, hasMax As Boolean)
        PutLabel(st, parent, lbl, 16, y, 64, FieldH, ContentAlignment.MiddleRight)
        PutField(st, parent, cur, 88, y, 64, FieldH, tab)
        If hasMax AndAlso max IsNot Nothing Then
            PutField(st, parent, max, 160, y, 64, FieldH, tab + 1)
        End If
    End Sub

    Private Sub AddRightStatRow(st As UiState, parent As Control, lbl As Label, txt As TextBox, y As Integer, tab As Integer)
        PutLabel(st, parent, lbl, 236, y, 92, FieldH, ContentAlignment.MiddleRight)
        PutField(st, parent, txt, 336, y, 112, FieldH, tab)
    End Sub

    ' ------------------------------------------------------------------
    ' 构建：装备页
    ' ------------------------------------------------------------------
    Private Sub BuildEquipment(st As UiState)
        Dim h = st.Host
        Dim page = h.TabEquipment

        Dim weapons = AddCard(st, page, "eq.weapons", "武器", 0, CardH4, "blue")
        AddComboRow(st, weapons, h.Label37, h.cmbLeftHand1, Row0, 0)
        AddComboRow(st, weapons, h.Label38, h.cmbRightHand1, Row0 + RowStep, 1)
        AddComboRow(st, weapons, h.Label40, h.cmbLeftHand2, Row0 + RowStep * 2, 2)
        AddComboRow(st, weapons, h.Label39, h.cmbRightHand2, Row0 + RowStep * 3, 3)

        Dim ammo = AddCard(st, page, "eq.ammo", "箭矢与弩箭", 1, CardH2, "warm")
        AddComboRow(st, ammo, h.Label42, h.cmbArrows, Row0, 0)
        AddComboRow(st, ammo, h.Label41, h.cmbBolts, Row0 + RowStep, 1)

        Dim armor = AddCard(st, page, "eq.armor", "防具", 2, CardH4, "teal")
        AddComboRow(st, armor, h.Label46, h.cmbHelmet, Row0, 0)
        AddComboRow(st, armor, h.Label45, h.cmbChest, Row0 + RowStep, 1)
        AddComboRow(st, armor, h.Label44, h.cmbGauntlets, Row0 + RowStep * 2, 2)
        AddComboRow(st, armor, h.Label43, h.cmbLeggings, Row0 + RowStep * 3, 3)

        Dim rings = AddCard(st, page, "eq.rings", "戒指", 3, CardH2, "purple")
        AddComboRow(st, rings, h.Label34, h.cmbRing1, Row0, 0)
        AddComboRow(st, rings, h.Label35, h.cmbRing2, Row0 + RowStep, 1)

        Dim quick = AddCard(st, page, "eq.quick", "快捷栏", 4, 140, "blue")
        h.Label48.Visible = False
        MakeLabel(st, quick, "槽位 1", 16, Row0, 76, FieldH, ContentAlignment.MiddleRight, "label")
        PutField(st, quick, h.cmbQuickSlot1, 100, Row0, 360, FieldH, 0)
        MakeLabel(st, quick, "槽位 2", 16, Row0 + RowStep, 76, FieldH, ContentAlignment.MiddleRight, "label")
        PutField(st, quick, h.cmbQuickSlot2, 100, Row0 + RowStep, 360, FieldH, 1)
        MakeLabel(st, quick, "槽位 3", 16, Row0 + RowStep * 2, 76, FieldH, ContentAlignment.MiddleRight, "label")
        PutField(st, quick, h.cmbQuickSlot3, 100, Row0 + RowStep * 2, 360, FieldH, 2)
        MakeLabel(st, quick, "槽位 4", 482, Row0, 80, FieldH, ContentAlignment.MiddleRight, "label")
        PutField(st, quick, h.cmbQuickSlot4, 570, Row0, 360, FieldH, 3)
        MakeLabel(st, quick, "槽位 5", 482, Row0 + RowStep, 80, FieldH, ContentAlignment.MiddleRight, "label")
        PutField(st, quick, h.cmbQuickSlot5, 570, Row0 + RowStep, 360, FieldH, 4)

        h.Label49.Visible = False
        h.cmbSpellSlot1.Visible = False
    End Sub

    Private Sub AddComboRow(st As UiState, parent As Control, lbl As Label, cmb As ComboBox, y As Integer, tab As Integer)
        PutLabel(st, parent, lbl, 16, y, 70, FieldH, ContentAlignment.MiddleRight)
        PutField(st, parent, cmb, 96, y, 370, FieldH, tab)
    End Sub

    ' ------------------------------------------------------------------
    ' 构建：物品页（每个子页加入毛玻璃外壳卡片）
    ' ------------------------------------------------------------------
    Private Sub BuildInventory(st As UiState)
        Dim h = st.Host
        Dim inv = h.TabInventory
        Dim nested = h.TabControl1
        st.Nested = nested
        st.NestedHost = inv
        inv.BackColor = st.Pal.WindowBg
        For Each tp As TabPage In nested.TabPages
            tp.BackColor = st.Pal.WindowBg
            tp.Padding = New Padding(8)
            Dim grid As DataGridView = Nothing
            For Each c As Control In tp.Controls
                Dim g = TryCast(c, DataGridView)
                If g IsNot Nothing Then grid = g
            Next
            If grid IsNot Nothing Then
                tp.Controls.Remove(grid)
                grid.BorderStyle = BorderStyle.None
                Dim shell As New UiCard(st.Pal, "", st.TitleFont)
                shell.Name = "uiInvShell"
                shell.Dock = DockStyle.Fill
                shell.Padding = New Padding(12)
                shell.BackColor = Color.Transparent
                tp.Controls.Add(shell)
                shell.Controls.Add(grid)
                grid.Dock = DockStyle.Fill
                st.Grids.Add(grid)
            End If
        Next
    End Sub

    ' ------------------------------------------------------------------
    ' 构建：旗标页
    ' ------------------------------------------------------------------
    Private Sub BuildFlags(st As UiState)
        Dim h = st.Host
        Dim page = h.tabFlags
        h.Label61.Visible = False
        h.Label62.Visible = False
        h.Label63.Visible = False

        h.chkEdWorking.Text = "工作中"
        h.chkEdHostile.Text = "敌对"
        h.chkEdDead.Text = "死亡"
        h.chkThomasFriendly.Text = "友好"
        h.chkThomasHostile.Text = "敌对"
        h.chkThomasDead.Text = "死亡"
        h.chkBoldwinFriendly.Text = "友好"
        h.chkBoldwinHostile.Text = "敌对"
        h.chkBoldwinDead.Text = "死亡"

        Dim world = AddCard(st, page, "flag.world", "世界状态", 0, 84, "blue")
        PutCheck(st, world, h.chkArchSealed, 16, 34, 360, 36, 0)

        Dim ed = AddCard(st, page, "flag.ed", "铁匠艾德", 1, 160, "warm")
        PutCheck(st, ed, h.chkEdWorking, 16, 34, 288, 36, 0)
        PutCheck(st, ed, h.chkEdHostile, 16, 72, 288, 36, 1)
        PutCheck(st, ed, h.chkEdDead, 16, 110, 288, 36, 2)

        Dim thomas = AddCard(st, page, "flag.thomas", "囤积者托马斯", 2, 160, "teal")
        PutCheck(st, thomas, h.chkThomasFriendly, 16, 34, 288, 36, 0)
        PutCheck(st, thomas, h.chkThomasHostile, 16, 72, 288, 36, 1)
        PutCheck(st, thomas, h.chkThomasDead, 16, 110, 288, 36, 2)

        Dim boldwin = AddCard(st, page, "flag.boldwin", "铁匠博德温", 3, 160, "purple")
        PutCheck(st, boldwin, h.chkBoldwinFriendly, 16, 34, 288, 36, 0)
        PutCheck(st, boldwin, h.chkBoldwinHostile, 16, 72, 288, 36, 1)
        PutCheck(st, boldwin, h.chkBoldwinDead, 16, 110, 288, 36, 2)

        Dim tip = AddCard(st, page, "flag.tip", "状态说明", 4, 92, "warm")
        Dim hint = MakeLabel(st, tip, "勾选表示对应状态已触发。修改完成后点击右上角「保存」写入存档；仅限离线 / 模拟器环境使用。",
                             16, 32, 970, 44, ContentAlignment.TopLeft, "hint")
        hint.Name = "uiHintFlags"
    End Sub

    ' ------------------------------------------------------------------
    ' 构建：统计页
    ' ------------------------------------------------------------------
    Private Sub BuildStats(st As UiState)
        Dim h = st.Host
        Dim page = h.tabStats

        Dim stats = AddCard(st, page, "stats.main", "存档统计", 0, CardH2, "blue")
        PutLabel(st, stats, h.Label22, 16, Row0, 96, FieldH, ContentAlignment.MiddleRight)
        PutField(st, stats, h.txtSoulMem, 120, Row0, 140, FieldH, 0)
        PutLabel(st, stats, h.Label59, 16, Row0 + RowStep, 96, FieldH, ContentAlignment.MiddleRight)
        PutField(st, stats, h.txtClearCount, 120, Row0 + RowStep, 140, FieldH, 1)

        Dim tips = AddCard(st, page, "stats.tips", "操作提示", 1, 260, "purple")
        Dim hint = MakeLabel(st, tips,
                  "1. 修改前请务必备份整个存档目录（含 PARAM.SFO 与 PARAM.PFD）。" & vbCrLf &
                  "2. 点击「浏览…」选择 RPCS3 存档目录，再点击「打开」。" & vbCrLf &
                  "3. 在「角色」「装备」「物品」「旗标」「统计」标签页中修改数据。" & vbCrLf &
                  "4. 点击右上角「保存」，直至出现「保存完成」提示。" & vbCrLf &
                  "5. 仅限离线 / 模拟器环境使用；联机使用修改后的存档可能导致封禁或角色损坏。",
                  16, 34, 470, 210, ContentAlignment.TopLeft, "hint")
        hint.Name = "uiHintStats"
    End Sub

    ' ------------------------------------------------------------------
    ' 构建：胶囊标签栏
    ' ------------------------------------------------------------------
    Private Sub BuildTabStrips(st As UiState)
        Dim h = st.Host
        st.TabCtrl = h.tabCtrl
        Dim mainStrip As New UiTabStrip(st.Pal, st.TabFont, st.TabBoldFont)
        For Each tp As TabPage In h.tabCtrl.TabPages
            mainStrip.Items.Add(tp.Text)
        Next
        h.Controls.Add(mainStrip)
        mainStrip.BringToFront()
        mainStrip.TabIndex = 1
        st.Strip = mainStrip
        AddHandler mainStrip.SelectionChanged, Sub(s, e)
                                                   If st.TabCtrl.SelectedIndex <> mainStrip.SelectedIndex Then
                                                       st.TabCtrl.SelectedIndex = mainStrip.SelectedIndex
                                                   End If
                                               End Sub
        AddHandler h.tabCtrl.SelectedIndexChanged, Sub(s, e)
                                                       mainStrip.SetSelectedSilently(st.TabCtrl.SelectedIndex)
                                                       If st.Host.IsHandleCreated Then
                                                           st.Host.BeginInvoke(New Action(Sub() Relayout(st)))
                                                       End If
                                                   End Sub

        Dim nestedStrip As New UiTabStrip(st.Pal, st.TabFont, st.TabBoldFont)
        For Each tp As TabPage In st.Nested.TabPages
            nestedStrip.Items.Add(tp.Text)
        Next
        st.NestedHost.Controls.Add(nestedStrip)
        nestedStrip.BringToFront()
        nestedStrip.TabIndex = 0
        st.NestedStrip = nestedStrip
        AddHandler nestedStrip.SelectionChanged, Sub(s, e)
                                                     If st.Nested.SelectedIndex <> nestedStrip.SelectedIndex Then
                                                         st.Nested.SelectedIndex = nestedStrip.SelectedIndex
                                                     End If
                                                 End Sub
        AddHandler st.Nested.SelectedIndexChanged, Sub(s, e) nestedStrip.SetSelectedSilently(st.Nested.SelectedIndex)
    End Sub

    ' ------------------------------------------------------------------
    ' 构建辅助
    ' ------------------------------------------------------------------
    Private Function AccentColors(st As UiState, kind As String) As Color()
        Select Case kind
            Case "teal"
                Return {st.Pal.Fresh1, st.Pal.Fresh2}
            Case "purple"
                Return {st.Pal.Purple1, st.Pal.Purple2}
            Case "warm"
                Return {st.Pal.Warm1, st.Pal.Warm2}
            Case Else
                Return {st.Pal.Primary1, st.Pal.Primary2}
        End Select
    End Function

    Private Function AddCard(st As UiState, page As TabPage, key As String, title As String, tabIndex As Integer, height As Integer, accentKind As String) As UiCard
        Dim cols = AccentColors(st, accentKind)
        Dim card As New UiCard(st.Pal, title, st.TitleFont, cols(0), cols(1))
        card.Name = "uiCard_" & key
        If String.IsNullOrEmpty(title) Then
            card.Radius = 28
        End If
        page.Controls.Add(card)
        card.TabIndex = tabIndex
        card.SetBounds(0, 0, 400, height)
        st.Cards(key) = card
        st.CardAccents(key) = accentKind
        Return card
    End Function

    Private Function BgFor(parent As Control, st As UiState) As Color
        Return Color.Transparent
    End Function

    Private Sub MoveTo(parent As Control, ctrl As Control)
        If ctrl.Parent IsNot parent Then
            parent.Controls.Add(ctrl)
        End If
    End Sub

    Private Sub PutLabel(st As UiState, parent As Control, lbl As Label, x As Integer, y As Integer, w As Integer, h As Integer,
                         Optional align As ContentAlignment = ContentAlignment.MiddleLeft,
                         Optional role As String = "label")
        MoveTo(parent, lbl)
        lbl.AutoSize = False
        lbl.UseMnemonic = False
        lbl.Tag = role
        lbl.Font = TagFont(st, role)
        lbl.ForeColor = If(role = "caption" OrElse role = "hint", st.Pal.SecondaryLabel, st.Pal.Label)
        lbl.BackColor = Color.Transparent
        lbl.TextAlign = align
        lbl.SetBounds(x, y, w, h)
    End Sub

    Private Function MakeLabel(st As UiState, parent As Control, text As String, x As Integer, y As Integer, w As Integer, h As Integer,
                               Optional align As ContentAlignment = ContentAlignment.MiddleLeft,
                               Optional role As String = "label") As Label
        Dim l As New Label()
        l.Text = text
        PutLabel(st, parent, l, x, y, w, h, align, role)
        Return l
    End Function

    Private Function TagFont(st As UiState, role As String) As Font
        If role = "caption" OrElse role = "hint" Then Return st.CaptionFont
        If role = "strong" Then Return st.StrongFont
        Return st.BaseFont
    End Function

    Private Function EnsureField(st As UiState, ctrl As Control) As UiFieldPanel
        Dim fp As UiFieldPanel = Nothing
        If st.Fields.TryGetValue(ctrl, fp) Then Return fp
        Dim oldParent As Control = ctrl.Parent
        If oldParent IsNot Nothing Then oldParent.Controls.Remove(ctrl)
        ctrl.Font = st.BaseFont
        fp = New UiFieldPanel(st.Pal, ctrl)
        fp.Name = "uiField_" & ctrl.Name
        st.Fields(ctrl) = fp
        If TypeOf ctrl Is ComboBox Then
            Dim cb = CType(ctrl, ComboBox)
            cb.DrawMode = DrawMode.OwnerDrawFixed
            AddHandler cb.DrawItem, Sub(s, e) DrawComboItem(st, CType(s, ComboBox), e)
        End If
        Return fp
    End Function

    Private Sub PutField(st As UiState, parent As Control, ctrl As Control, x As Integer, y As Integer, w As Integer, h As Integer, tabIndex As Integer)
        Dim fp = EnsureField(st, ctrl)
        If fp.Parent IsNot parent Then parent.Controls.Add(fp)
        fp.Visible = True
        fp.SetBounds(x, y, w, h)
        fp.TabIndex = tabIndex
    End Sub

    Private Sub PutCheck(st As UiState, parent As Control, chk As CheckBox, x As Integer, y As Integer, w As Integer, h As Integer, tabIndex As Integer)
        MoveTo(parent, chk)
        chk.AutoSize = False
        chk.UseVisualStyleBackColor = False
        chk.BackColor = Color.Transparent
        chk.ForeColor = st.Pal.Label
        chk.Font = st.BaseFont
        chk.Cursor = Cursors.Hand
        chk.SetBounds(x, y, w, h)
        chk.TabIndex = tabIndex
        Dim uic = TryCast(chk, UiCheck)
        If uic IsNot Nothing Then uic.SetPalette(st.Pal)
    End Sub

    Private Sub PutButton(st As UiState, parent As Control, btn As Button, role As String, x As Integer, y As Integer, w As Integer, h As Integer, tabIndex As Integer)
        MoveTo(parent, btn)
        st.Buttons(btn) = role
        StyleButton(st, btn, role)
        btn.SetBounds(x, y, w, h)
        btn.TabIndex = tabIndex
        Dim cap = TryCast(btn, UiCapsuleButton)
        If cap Is Nothing Then
            ApplyRoundedRegion(btn, 12)
        End If
    End Sub

    Private Sub StyleButton(st As UiState, btn As Button, role As String)
        Dim cap = TryCast(btn, UiCapsuleButton)
        If cap IsNot Nothing Then
            cap.SetStyleTokens(st.Pal, role, st.BaseFont, st.StrongFont)
            Return
        End If
        Dim pal = st.Pal
        btn.UseVisualStyleBackColor = False
        btn.FlatStyle = FlatStyle.Flat
        btn.FlatAppearance.BorderSize = 0
        btn.Cursor = Cursors.Hand
        btn.Font = st.BaseFont
        btn.BackColor = pal.ControlFill
        btn.ForeColor = pal.Label
        btn.FlatAppearance.MouseOverBackColor = pal.ControlHover
        btn.FlatAppearance.MouseDownBackColor = pal.ControlPressed
    End Sub

    Private Sub ApplyRoundedRegion(ctrl As Control, radius As Integer)
        Try
            If ctrl.Width < 2 OrElse ctrl.Height < 2 Then Return
            Using path = RoundedRectPath(New Rectangle(0, 0, ctrl.Width, ctrl.Height), radius)
                Dim old As Region = ctrl.Region
                ctrl.Region = New Region(path)
                If old IsNot Nothing Then old.Dispose()
            End Using
        Catch
        End Try
    End Sub

    Private Sub DrawComboItem(st As UiState, cb As ComboBox, e As DrawItemEventArgs)
        Dim pal = st.Pal
        Dim selected As Boolean = (e.State And DrawItemState.Selected) = DrawItemState.Selected
        Dim bg As Color = If(selected, pal.GridSelBg, pal.FieldBg)
        Dim fg As Color = If(selected, pal.GridSelText, pal.Label)
        Using br As New SolidBrush(bg)
            e.Graphics.FillRectangle(br, e.Bounds)
        End Using
        Dim text As String = If(e.Index >= 0, cb.GetItemText(cb.Items(e.Index)), cb.Text)
        Dim leftPad As Integer = 4
        Dim r As New Rectangle(e.Bounds.X + leftPad, e.Bounds.Y, Math.Max(1, e.Bounds.Width - leftPad - 6), e.Bounds.Height)
        TextRenderer.DrawText(e.Graphics, text, cb.Font, r, fg,
                              TextFormatFlags.VerticalCenter Or TextFormatFlags.Left Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPrefix)
    End Sub

    ' ------------------------------------------------------------------
    ' 主题样式应用 / 重新应用
    ' ------------------------------------------------------------------
    Private Sub ApplyBackdrops(st As UiState)
        Dim oldHost As Image = st.Host.BackgroundImage
        st.Backdrop = BuildBackdrop(st.Host.ClientSize.Width, st.Host.ClientSize.Height, st.Pal)
        st.Host.BackgroundImage = st.Backdrop
        st.Host.BackgroundImageLayout = ImageLayout.Stretch
        If oldHost IsNot Nothing AndAlso oldHost IsNot st.Backdrop Then oldHost.Dispose()

        Dim oldPage As Image = st.PageBackdrop
        st.PageBackdrop = BuildBackdrop(1012, 534, st.Pal)
        For Each tp As TabPage In st.TabCtrl.TabPages
            tp.BackgroundImage = st.PageBackdrop
            tp.BackgroundImageLayout = ImageLayout.Stretch
            tp.BackColor = st.Pal.WindowBg
        Next
        For Each tp As TabPage In st.Nested.TabPages
            tp.BackgroundImage = st.PageBackdrop
            tp.BackgroundImageLayout = ImageLayout.Stretch
            tp.BackColor = st.Pal.WindowBg
        Next
        If oldPage IsNot Nothing AndAlso oldPage IsNot st.PageBackdrop Then oldPage.Dispose()
    End Sub

    Private Sub StyleState(st As UiState)
        Dim pal = st.Pal
        Dim host = st.Host
        host.BackColor = pal.WindowBg
        host.ForeColor = pal.Label
        If st.TabCtrl IsNot Nothing AndAlso st.Nested IsNot Nothing Then
            ApplyBackdrops(st)
        End If
        If st.Header IsNot Nothing Then st.Header.SetPalette(pal)
        For Each kv In st.Cards
            kv.Value.SetPalette(pal)
            Dim kind As String = "blue"
            st.CardAccents.TryGetValue(kv.Key, kind)
            Dim cols = AccentColors(st, kind)
            kv.Value.SetAccent(cols(0), cols(1))
        Next
        For Each kv In st.Fields
            kv.Value.SetPalette(pal)
            kv.Value.Child.Font = st.BaseFont
            kv.Value.Child.ForeColor = pal.Label
        Next
        For Each kv In st.Buttons
            StyleButton(st, kv.Key, kv.Value)
        Next
        For Each c As Control In AllControls(host)
            Dim l = TryCast(c, Label)
            If l IsNot Nothing Then
                Dim role As String = TryCast(l.Tag, String)
                If role Is Nothing Then role = "label"
                l.Font = TagFont(st, role)
                l.ForeColor = If(role = "caption" OrElse role = "hint", pal.SecondaryLabel, pal.Label)
                l.BackColor = Color.Transparent
                l.Invalidate()
            Else
                Dim chk = TryCast(c, CheckBox)
                If chk IsNot Nothing Then
                    chk.Font = st.BaseFont
                    chk.ForeColor = pal.Label
                    chk.BackColor = Color.Transparent
                    Dim uic = TryCast(chk, UiCheck)
                    If uic IsNot Nothing Then uic.SetPalette(pal)
                End If
            End If
        Next
        For Each g In st.Grids
            StyleGrid(st, g)
        Next
        If st.Strip IsNot Nothing Then
            st.Strip.SetPalette(pal)
            st.Strip.SetFonts(st.TabFont, st.TabBoldFont)
        End If
        If st.NestedStrip IsNot Nothing Then
            st.NestedStrip.SetPalette(pal)
            st.NestedStrip.SetFonts(st.TabFont, st.TabBoldFont)
        End If
    End Sub

    Private Function AllControls(root As Control) As IEnumerable(Of Control)
        Dim list As New List(Of Control)
        Dim stack As New Stack(Of Control)
        For Each c As Control In root.Controls
            stack.Push(c)
        Next
        While stack.Count > 0
            Dim c = stack.Pop()
            list.Add(c)
            For Each ch As Control In c.Controls
                stack.Push(ch)
            Next
        End While
        Return list
    End Function

    Private Sub StyleGrid(st As UiState, g As DataGridView)
        Dim pal = st.Pal
        g.BackgroundColor = pal.GridBg
        g.BorderStyle = BorderStyle.None
        g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        g.GridColor = pal.GridLineColor
        g.EnableHeadersVisualStyles = False
        g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
        g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        g.ColumnHeadersHeight = 38
        g.ColumnHeadersDefaultCellStyle.BackColor = pal.GridHeaderBg
        g.ColumnHeadersDefaultCellStyle.ForeColor = pal.SecondaryLabel
        g.ColumnHeadersDefaultCellStyle.SelectionBackColor = pal.GridHeaderBg
        g.ColumnHeadersDefaultCellStyle.SelectionForeColor = pal.SecondaryLabel
        g.ColumnHeadersDefaultCellStyle.Font = st.GridBoldFont
        g.ColumnHeadersDefaultCellStyle.Padding = New Padding(6, 0, 6, 0)
        g.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
        g.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False
        g.RowHeadersVisible = True
        g.RowHeadersWidth = 36
        g.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
        g.RowHeadersDefaultCellStyle.BackColor = pal.GridHeaderBg
        g.RowHeadersDefaultCellStyle.ForeColor = pal.SecondaryLabel
        g.RowHeadersDefaultCellStyle.SelectionBackColor = pal.GridHeaderBg
        g.RowHeadersDefaultCellStyle.SelectionForeColor = pal.SecondaryLabel
        g.RowHeadersDefaultCellStyle.Font = st.GridFont
        g.DefaultCellStyle.BackColor = pal.GridBg
        g.DefaultCellStyle.ForeColor = pal.Label
        g.DefaultCellStyle.SelectionBackColor = pal.GridSelBg
        g.DefaultCellStyle.SelectionForeColor = pal.GridSelText
        g.DefaultCellStyle.Font = st.GridFont
        g.DefaultCellStyle.Padding = New Padding(6, 0, 6, 0)
        g.AlternatingRowsDefaultCellStyle.BackColor = pal.GridAltRow
        g.AlternatingRowsDefaultCellStyle.ForeColor = pal.Label
        g.AlternatingRowsDefaultCellStyle.SelectionBackColor = pal.GridSelBg
        g.AlternatingRowsDefaultCellStyle.SelectionForeColor = pal.GridSelText
        g.RowTemplate.Height = 34
        g.AllowUserToResizeRows = False
        Dim uig = TryCast(g, UiGrid)
        If uig IsNot Nothing Then uig.SetPalette(pal)
        If st.GridWired.Add(g) Then
            If g.Columns.Count > 0 Then
                Dim weights As New List(Of Single)
                For Each col As DataGridViewColumn In g.Columns
                    weights.Add(Math.Max(72.0F, CSng(If(col.Width > 0, col.Width, 100))))
                Next
                g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
                For i As Integer = 0 To g.Columns.Count - 1
                    g.Columns(i).FillWeight = weights(i)
                Next
            End If
            For Each col As DataGridViewColumn In g.Columns
                Dim cc = TryCast(col, DataGridViewComboBoxColumn)
                If cc IsNot Nothing Then cc.FlatStyle = FlatStyle.Flat
            Next
            AddHandler g.RowsAdded, Sub(s, e)
                                        UpdateGridScrollbars(st, g)
                                        ThemeGridChrome(st, g)
                                    End Sub
            AddHandler g.RowsRemoved, Sub(s, e) UpdateGridScrollbars(st, g)
            AddHandler g.Resize, Sub(s, e) UpdateGridScrollbars(st, g)
            AddHandler g.HandleCreated, Sub(s, e) ThemeGridChrome(st, g)
            AddHandler g.EditingControlShowing, Sub(s, e) StyleGridEditingControl(st, TryCast(e.Control, ComboBox))
            AddHandler g.CellEnter, Sub(s, e)
                                        If g.IsHandleCreated Then
                                            g.BeginInvoke(New Action(Sub() ThemeGridChrome(st, g)))
                                        End If
                                    End Sub
        End If
        UpdateGridScrollbars(st, g)
        ThemeGridChrome(st, g)
    End Sub

    Private Sub UpdateGridScrollbars(st As UiState, g As DataGridView)
        Try
            Dim rowsH As Integer = g.Rows.GetRowsHeight(DataGridViewElementStates.Visible)
            Dim need As Boolean = (rowsH + g.ColumnHeadersHeight) > g.ClientSize.Height
            g.ScrollBars = If(need, ScrollBars.Vertical, ScrollBars.None)
        Catch
        End Try
    End Sub

    Private Sub ThemeGridChrome(st As UiState, g As DataGridView)
        If Not g.IsHandleCreated Then Return
        Try
            Dim subName As String = If(st.Pal.IsDark, "DarkMode_Explorer", "Explorer")
            SetWindowTheme(g.Handle, subName, Nothing)
            For Each c As Control In g.Controls
                If TypeOf c Is VScrollBar OrElse TypeOf c Is HScrollBar Then
                    If c.IsHandleCreated Then SetWindowTheme(c.Handle, subName, Nothing)
                End If
            Next
            For Each c As Control In AllControls(g)
                Dim cb = TryCast(c, ComboBox)
                If cb IsNot Nothing Then StyleGridEditingControl(st, cb)
            Next
        Catch
        End Try
    End Sub

    Private Sub StyleGridEditingControl(st As UiState, cb As ComboBox)
        If cb Is Nothing Then Return
        Try
            cb.BackColor = st.Pal.FieldBg
            cb.ForeColor = st.Pal.Label
            cb.FlatStyle = FlatStyle.Flat
            cb.DrawMode = DrawMode.OwnerDrawFixed
            If st.GridComboWired.Add(cb) Then
                AddHandler cb.DrawItem, Sub(s, e) DrawComboItem(st, CType(s, ComboBox), e)
            End If
            If cb.IsHandleCreated Then
                SetWindowTheme(cb.Handle, If(st.Pal.IsDark, "DarkMode_Explorer", "Explorer"), Nothing)
            End If
        Catch
        End Try
    End Sub

    ' ------------------------------------------------------------------
    ' 响应式布局
    ' ------------------------------------------------------------------
    Private Sub Relayout(st As UiState)
        Dim host = st.Host
        If host.IsDisposed OrElse st.Header Is Nothing OrElse st.TabCtrl Is Nothing Then Return
        Dim W As Integer = host.ClientSize.Width
        Dim H As Integer = host.ClientSize.Height
        host.SuspendLayout()

        Dim hw As Integer = Math.Max(400, W - HeaderX * 2)
        st.Header.SetBounds(HeaderX, HeaderY, hw, HeaderH)
        st.Fields(host.txtDeSFolder).SetBounds(104, 14, Math.Max(160, hw - 104 - 18 - 96 - 10), 36)
        host.lblG1File.SetBounds(18, 14, 82, 36)
        host.btnDeSBrowse.SetBounds(hw - 18 - 96, 14, 96, 36)
        host.Label60.SetBounds(18, 58, 62, 36)
        st.Fields(host.nmbSaveNum).SetBounds(84, 58, 82, 36)
        host.Label25.SetBounds(180, 58, 76, 36)
        st.Fields(host.txtProfNum).SetBounds(260, 58, 140, 36)
        host.btnDeSOpen.SetBounds(hw - 18 - 112 - 10 - 92, 58, 92, 36)
        host.btnDeSSave.SetBounds(hw - 18 - 112, 58, 112, 36)

        st.Strip.SetBounds(HeaderX, StripY, W - HeaderX * 2, StripH)
        Dim areaW As Integer = W - HeaderX * 2
        Dim bodyH As Integer = Math.Max(300, H - BodyTop - BottomMargin)
        st.PageW = areaW
        st.PageH = bodyH - 4
        FitTabControl(st.TabCtrl, HeaderX, BodyTop, areaW, bodyH)

        LayoutCharacter(st)
        LayoutEquipment(st)
        LayoutInventory(st)
        LayoutFlags(st)
        LayoutStats(st)
        host.ResumeLayout(True)
        For Each kv In st.Fields
            kv.Value.SyncFocus()
        Next
    End Sub

    Private Sub FitTabControl(tab As TabControl, areaX As Integer, top As Integer, areaW As Integer, bodyH As Integer)
        tab.Appearance = TabAppearance.FlatButtons
        tab.SizeMode = TabSizeMode.Fixed
        tab.ItemSize = New Size(1, 1)
        tab.Multiline = False
        tab.SetBounds(areaX - 4, top, areaW + 8, bodyH + 8)
        Dim hidden As Integer = tab.DisplayRectangle.Top
        If hidden < 0 OrElse hidden > 48 Then hidden = 5
        tab.SetBounds(areaX - 4, top - hidden, areaW + 8, bodyH + hidden)
        Dim h2 As Integer = tab.DisplayRectangle.Top
        If h2 <= 0 OrElse h2 > 48 Then h2 = hidden
        Dim old As Region = tab.Region
        tab.Region = New Region(New Rectangle(4, h2, Math.Max(1, areaW), Math.Max(1, bodyH - 4)))
        If old IsNot Nothing Then old.Dispose()
    End Sub

    Private Sub LayoutCharacter(st As UiState)
        Dim page = st.Host.tabChar
        Dim pw As Integer = st.PageW
        Dim ph As Integer = st.PageH
        If pw < 300 OrElse ph < 300 Then Return
        Dim colW As Integer = (pw - CardGap) \ 2
        Dim leftX As Integer = 0
        Dim rightX As Integer = leftX + colW + CardGap
        st.Cards("char.profile").SetBounds(leftX, 0, colW, CardH4)
        st.Cards("char.attrs").SetBounds(leftX, CardH4 + CardGap, colW, CardH4)
        st.Cards("char.tip").SetBounds(leftX, (CardH4 + CardGap) * 2, colW, 86)
        st.Cards("char.tend").SetBounds(rightX, 0, colW, CardH4)
        st.Cards("char.loc").SetBounds(rightX, CardH4 + CardGap, colW, CardH2)
        st.Cards("char.other").SetBounds(rightX, CardH4 + CardGap + CardH2 + CardGap, colW, CardH4)
        Dim hint = FindByName(page, "uiHintChar")
        If hint IsNot Nothing Then hint.SetBounds(16, 32, Math.Max(100, colW - 32), 44)
        Dim dock = st.Cards("char.dock")
        dock.SetBounds(0, Math.Max(0, ph - 10 - 56), pw, 56)
        st.Host.Label52.SetBounds(18, 11, 30, FieldH)
        st.Fields(st.Host.txtF1).SetBounds(50, 11, 160, FieldH)
        st.Host.Label53.SetBounds(226, 11, 30, FieldH)
        st.Fields(st.Host.txtF2).SetBounds(258, 11, 160, FieldH)
    End Sub

    Private Sub LayoutEquipment(st As UiState)
        Dim page = st.Host.TabEquipment
        Dim pw As Integer = st.PageW
        Dim ph As Integer = st.PageH
        If pw < 300 OrElse ph < 200 Then Return
        Dim colW As Integer = (pw - CardGap) \ 2
        Dim leftX As Integer = 0
        Dim rightX As Integer = leftX + colW + CardGap
        st.Cards("eq.weapons").SetBounds(leftX, 0, colW, CardH4)
        st.Cards("eq.ammo").SetBounds(leftX, CardH4 + CardGap, colW, CardH2)
        st.Cards("eq.armor").SetBounds(rightX, 0, colW, CardH4)
        st.Cards("eq.rings").SetBounds(rightX, CardH4 + CardGap, colW, CardH2)
        st.Cards("eq.quick").SetBounds(0, CardH4 + CardGap + CardH2 + CardGap, pw, 140)
    End Sub

    Private Sub LayoutInventory(st As UiState)
        Dim page = st.NestedHost
        Dim pw As Integer = st.PageW
        Dim ph As Integer = st.PageH
        If pw < 300 OrElse ph < 150 Then Return
        st.NestedStrip.SetBounds(0, 4, pw, StripH)
        Dim bodyTop As Integer = 46
        Dim bodyH As Integer = Math.Max(120, ph - bodyTop - 8)
        FitTabControl(st.Nested, 0, bodyTop, pw, bodyH)
    End Sub

    Private Sub LayoutFlags(st As UiState)
        Dim page = st.Host.tabFlags
        Dim pw As Integer = st.PageW
        If pw < 400 Then Return
        st.Cards("flag.world").SetBounds(0, 0, pw, 84)
        Dim gap As Integer = 10
        Dim colW As Integer = (pw - gap * 2) \ 3
        Dim x1 As Integer = 0
        Dim x2 As Integer = x1 + colW + gap
        Dim x3 As Integer = x2 + colW + gap
        st.Cards("flag.ed").SetBounds(x1, 92, colW, 160)
        st.Cards("flag.thomas").SetBounds(x2, 92, colW, 160)
        st.Cards("flag.boldwin").SetBounds(x3, 92, pw - x3, 160)
        st.Cards("flag.tip").SetBounds(0, 264, pw, 92)
        Dim hint = FindByName(page, "uiHintFlags")
        If hint IsNot Nothing Then hint.SetBounds(16, 32, Math.Max(200, pw - 32), 44)
    End Sub

    Private Sub LayoutStats(st As UiState)
        Dim page = st.Host.tabStats
        Dim pw As Integer = st.PageW
        If pw < 400 Then Return
        Dim colW As Integer = (pw - CardGap) \ 2
        st.Cards("stats.main").SetBounds(0, 0, colW, CardH2)
        st.Cards("stats.tips").SetBounds(colW + CardGap, 0, colW, 260)
        Dim hint = FindByName(page, "uiHintStats")
        If hint IsNot Nothing Then hint.SetBounds(16, 34, Math.Max(100, colW - 32), 210)
    End Sub

    Private Function FindByName(root As Control, name As String) As Control
        Dim c = root.Controls.Find(name, True)
        If c.Length > 0 Then Return c(0)
        Return Nothing
    End Function

    Private Sub ApplyTitleBar(st As UiState)
        Try
            If st.Host.IsHandleCreated Then
                Dim v As Integer = If(st.Pal.IsDark, 1, 0)
                DwmSetWindowAttribute(st.Host.Handle, 20, v, 4)
                DwmSetWindowAttribute(st.Host.Handle, 19, v, 4)
            End If
        Catch
        End Try
    End Sub

    Friend Class UiState
        Public ReadOnly Host As DeS
        Public ReadOnly Form As Form
        Public Pal As UiPalette
        Public BaseFont, StrongFont, TitleFont, CaptionFont, TabFont, TabBoldFont, GridFont, GridBoldFont As Font
        Public Header As UiHeaderPanel
        Public Strip As UiTabStrip
        Public NestedStrip As UiTabStrip
        Public TabCtrl As TabControl
        Public Nested As TabControl
        Public NestedHost As TabPage
        Public Cards As New Dictionary(Of String, UiCard)
        Public CardAccents As New Dictionary(Of String, String)
        Public Fields As New Dictionary(Of Control, UiFieldPanel)
        Public Buttons As New Dictionary(Of Button, String)
        Public Grids As New List(Of DataGridView)
        Public GridWired As New HashSet(Of DataGridView)
        Public GridComboWired As New HashSet(Of Control)
        Public PageW As Integer = 1012
        Public PageH As Integer = 534
        Public Backdrop As Bitmap
        Public PageBackdrop As Bitmap

        Public Sub New(host As DeS, pal As UiPalette)
            Me.Host = host
            Me.Form = host
            Me.Pal = pal
        End Sub

        Public Sub UserPreferenceChanged(sender As Object, e As Microsoft.Win32.UserPreferenceChangedEventArgs)
            Try
                Dim cur = UiPalette.Current()
                If cur.IsDark = Pal.IsDark Then Return
                If Host.IsDisposed OrElse Not Host.IsHandleCreated Then Return
                Host.BeginInvoke(New Action(Sub()
                                                Pal = cur
                                                StyleState(Me)
                                                Relayout(Me)
                                                ApplyTitleBar(Me)
                                                Host.Invalidate(True)
                                            End Sub))
            Catch
            End Try
        End Sub

        Public Sub FormClosedHandler(sender As Object, e As FormClosedEventArgs)
            RemoveHandler Microsoft.Win32.SystemEvents.UserPreferenceChanged, AddressOf UserPreferenceChanged
            _states.Remove(Host)
        End Sub
    End Class
End Module
