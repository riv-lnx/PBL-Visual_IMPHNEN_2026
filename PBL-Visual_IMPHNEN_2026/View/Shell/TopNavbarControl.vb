Imports System.Drawing.Drawing2D

''' <summary>
''' Top Navigation Bar bergaya website modern untuk peran dengan menu ringkas (Mahasiswa &amp; Dosen).
''' Menampilkan logo + merek di kiri, menu horizontal pill di tengah-kiri,
''' serta badge periode akademik, profil pengguna, dan tombol Keluar di kanan.
''' </summary>
Public Class TopNavbarControl
    Inherits UserControl

    Public Event MenuSelected(key As String)
    Public Event LogoutRequested()

    Private ReadOnly _navButtons As New List(Of TopNavPillButton)()
    Private _activeKey As String = ""
    Private _navPreferredWidth As Integer = 120

    Private picLogo As PictureBox
    Private lblBrand As Label
    Private lblPortalSub As Label
    Private pnlNavHost As Panel
    Private pnlPeriodBadge As RoundedPanel
    Private lblPeriod As Label
    Private pnlDivider As Panel
    Private avatarUser As AvatarCircle
    Private lblUserName As Label
    Private lblUserRole As Label
    Private btnLogout As RoundedButton
    Private lineBottom As Panel

    Public Sub New()
        SetStyle(ControlStyles.OptimizedDoubleBuffer Or ControlStyles.AllPaintingInWmPaint Or ControlStyles.ResizeRedraw, True)
        DoubleBuffered = True
        BackColor = Color.White
        Font = New Font("Segoe UI", 9.5F, FontStyle.Regular)

        InitializeLayout()
        Height = 68
        LayoutControls()
    End Sub

    Private Sub InitializeLayout()
        SuspendLayout()

        ' === KIRI: LOGO & BRAND ===
        picLogo = New PictureBox With {
            .Size = New Size(38, 38),
            .Location = New Point(28, 15),
            .SizeMode = PictureBoxSizeMode.Zoom,
            .BackColor = Color.Transparent,
            .Cursor = Cursors.Hand,
            .Image = AppLogoHelper.GetLogoImage()
        }
        AddHandler picLogo.Click, Sub() RaiseEvent MenuSelected("dasbor")

        lblBrand = New Label With {
            .AutoSize = True,
            .Text = "EDOM PNJ",
            .Font = New Font("Segoe UI", 11.5F, FontStyle.Bold),
            .ForeColor = AppTheme.Dark,
            .Location = New Point(74, 14),
            .Cursor = Cursors.Hand,
            .UseMnemonic = False
        }
        AddHandler lblBrand.Click, Sub() RaiseEvent MenuSelected("dasbor")

        lblPortalSub = New Label With {
            .AutoSize = True,
            .Text = "Portal Akademik",
            .Font = New Font("Segoe UI", 7.75F, FontStyle.Regular),
            .ForeColor = AppTheme.TextSecondary,
            .Location = New Point(75, 36),
            .Cursor = Cursors.Hand,
            .UseMnemonic = False
        }
        AddHandler lblPortalSub.Click, Sub() RaiseEvent MenuSelected("dasbor")

        ' === TENGAH-KIRI: NAVIGASI HORIZONTAL ===
        pnlNavHost = New Panel With {
            .BackColor = Color.Transparent,
            .Height = 67,
            .Location = New Point(220, 0)
        }

        ' === KANAN: PERIODE, PROFIL, LOGOUT ===
        pnlPeriodBadge = New RoundedPanel With {
            .BackColor = Color.FromArgb(238, 245, 255),
            .BorderColor = Color.FromArgb(191, 219, 254),
            .BorderThickness = 1,
            .CornerRadius = 15,
            .ShowShadow = False,
            .Size = New Size(190, 32)
        }
        lblPeriod = New Label With {
            .Dock = DockStyle.Fill,
            .Font = New Font("Segoe UI", 8.25F, FontStyle.Bold),
            .ForeColor = AppTheme.Primary,
            .TextAlign = ContentAlignment.MiddleCenter,
            .Text = "Belum Ada Periode",
            .UseMnemonic = False
        }
        pnlPeriodBadge.Controls.Add(lblPeriod)

        pnlDivider = New Panel With {
            .BackColor = Color.FromArgb(226, 232, 240),
            .Size = New Size(1, 28)
        }

        avatarUser = New AvatarCircle With {
            .Size = New Size(36, 36),
            .BackColor = AppTheme.Primary,
            .ForeColor = Color.White,
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold),
            .Initials = "US"
        }

        lblUserName = New Label With {
            .AutoSize = True,
            .Font = New Font("Segoe UI", 8.75F, FontStyle.Bold),
            .ForeColor = AppTheme.TextDark,
            .Text = "Pengguna",
            .UseMnemonic = False
        }

        lblUserRole = New Label With {
            .AutoSize = True,
            .Font = New Font("Segoe UI", 7.75F, FontStyle.Regular),
            .ForeColor = AppTheme.TextSecondary,
            .Text = "Mahasiswa",
            .UseMnemonic = False
        }

        btnLogout = New RoundedButton With {
            .Text = "Keluar",
            .Icon = IconKind.Power,
            .Size = New Size(94, 34),
            .CornerRadius = 8,
            .BackColor = Color.White,
            .ForeColor = Color.FromArgb(185, 28, 28),
            .BorderColor = Color.FromArgb(254, 202, 202),
            .BorderThickness = 1,
            .ShowShadow = False,
            .Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        }
        AddHandler btnLogout.Click, Sub() RaiseEvent LogoutRequested()

        lineBottom = New Panel With {
            .Dock = DockStyle.Bottom,
            .Height = 1,
            .BackColor = Color.FromArgb(226, 232, 240)
        }

        Controls.AddRange(New Control() {
            picLogo, lblBrand, lblPortalSub,
            pnlNavHost,
            pnlPeriodBadge, pnlDivider, avatarUser, lblUserName, lblUserRole, btnLogout,
            lineBottom
        })

        ResumeLayout(True)
    End Sub

    Public Sub LoadMenu(items As IEnumerable(Of MenuItemInfo))
        pnlNavHost.SuspendLayout()
        For Each old In _navButtons
            pnlNavHost.Controls.Remove(old)
            old.Dispose()
        Next
        _navButtons.Clear()

        Dim curX As Integer = 0
        For Each item In items
            Dim btn As New TopNavPillButton With {
                .Text = item.Text,
                .Icon = item.Icon,
                .Tag = item.Key,
                .Height = 67
            }
            btn.Width = btn.ComputePreferredWidth()
            btn.Location = New Point(curX, 0)
            AddHandler btn.Click, AddressOf NavButton_Click
            pnlNavHost.Controls.Add(btn)
            _navButtons.Add(btn)
            curX += btn.Width + 6
        Next

        _navPreferredWidth = Math.Max(120, curX)
        pnlNavHost.Width = _navPreferredWidth
        pnlNavHost.ResumeLayout()
        SetActive(_activeKey)
        LayoutControls()
    End Sub

    Public Sub SetActive(key As String)
        _activeKey = If(key, "")
        For Each btn In _navButtons
            btn.IsActive = (CStr(btn.Tag) = _activeKey)
        Next
    End Sub

    Public Sub RefreshUser()
        avatarUser.Initials = AppSession.UserInitials
        Dim fullName As String = If(String.IsNullOrWhiteSpace(AppSession.UserName), "Pengguna", AppSession.UserName)
        If fullName.Length > 24 Then fullName = fullName.Substring(0, 22) & "…"
        lblUserName.Text = fullName
        lblUserRole.Text = AppSession.RoleText

        lblPortalSub.Text = If(AppSession.Role = UserRole.Dosen, "Portal Dosen", "Portal Mahasiswa")

        Dim periodText As String = If(String.IsNullOrWhiteSpace(AppSession.AcademicPeriod), "Belum Ada Periode", AppSession.AcademicPeriod)
        lblPeriod.Text = periodText
        Dim pSz = TextRenderer.MeasureText(periodText, lblPeriod.Font)
        pnlPeriodBadge.Width = Math.Max(136, Math.Min(230, pSz.Width + 26))

        LayoutControls()
    End Sub

    Protected Overrides Sub OnResize(e As EventArgs)
        MyBase.OnResize(e)
        LayoutControls()
    End Sub

    Private Sub LayoutControls()
        If ClientSize.Width <= 0 Then Return
        If picLogo Is Nothing OrElse lblBrand Is Nothing OrElse lblPortalSub Is Nothing OrElse
           pnlNavHost Is Nothing OrElse pnlPeriodBadge Is Nothing OrElse pnlDivider Is Nothing OrElse
           avatarUser Is Nothing OrElse lblUserName Is Nothing OrElse lblUserRole Is Nothing OrElse
           btnLogout Is Nothing Then Return

        Dim w As Integer = ClientSize.Width
        Dim maxWebW As Integer = 1320
        Dim sidePad As Integer = If(w > maxWebW + 56, (w - maxWebW) \ 2, 28)

        ' Kiri: Logo + Brand
        picLogo.Location = New Point(sidePad, 15)
        lblBrand.Location = New Point(picLogo.Right + 10, 14)
        lblPortalSub.Location = New Point(picLogo.Right + 11, 36)

        ' Kanan -> susun dari kanan ke kiri agar tidak pernah tumpang tindih
        Dim rightEdge As Integer = w - sidePad

        btnLogout.Location = New Point(rightEdge - btnLogout.Width, 17)

        Dim nameW As Integer = Math.Max(lblUserName.PreferredWidth, lblUserRole.PreferredWidth)
        nameW = Math.Min(170, Math.Max(70, nameW))
        Dim userTextX As Integer = btnLogout.Left - 16 - nameW
        lblUserName.AutoSize = False
        lblUserName.AutoEllipsis = True
        lblUserName.Size = New Size(nameW, 18)
        lblUserName.Location = New Point(userTextX, 17)
        lblUserRole.AutoSize = False
        lblUserRole.AutoEllipsis = True
        lblUserRole.Size = New Size(nameW, 16)
        lblUserRole.Location = New Point(userTextX, 35)
        avatarUser.Location = New Point(userTextX - 10 - avatarUser.Width, 16)

        pnlDivider.Location = New Point(avatarUser.Left - 14, 20)
        pnlPeriodBadge.Location = New Point(pnlDivider.Left - 14 - pnlPeriodBadge.Width, 18)

        ' Tengah-kiri: Navigasi Horizontal
        Dim navStartX As Integer = Math.Max(lblBrand.Right, lblPortalSub.Right) + 34
        ' Sembunyikan badge periode secara elegan hanya bila layar sangat sempit
        pnlPeriodBadge.Visible = (pnlPeriodBadge.Left > navStartX + 160)
        pnlDivider.Visible = pnlPeriodBadge.Visible

        Dim navRightBound As Integer = If(pnlPeriodBadge.Visible, pnlPeriodBadge.Left, avatarUser.Left)
        Dim navMaxW As Integer = Math.Max(100, navRightBound - navStartX - 16)
        pnlNavHost.Location = New Point(navStartX, 0)
        pnlNavHost.Width = Math.Min(_navPreferredWidth, navMaxW)
    End Sub

    Private Sub NavButton_Click(sender As Object, e As EventArgs)
        Dim btn = TryCast(sender, TopNavPillButton)
        If btn IsNot Nothing Then
            RaiseEvent MenuSelected(CStr(btn.Tag))
        End If
    End Sub

    ''' <summary>
    ''' Tombol menu horizontal bergaya web navbar modern dengan ikon, hover pill lembut,
    ''' dan indikator garis aktif biru navy di bagian bawah.
    ''' </summary>
    Private Class TopNavPillButton
        Inherits Control

        Private _isActive As Boolean = False
        Private _isHovered As Boolean = False

        Public Property Icon As IconKind = IconKind.None

        Public Property IsActive As Boolean
            Get
                Return _isActive
            End Get
            Set(value As Boolean)
                If _isActive <> value Then
                    _isActive = value
                    Invalidate()
                End If
            End Set
        End Property

        Public Sub New()
            SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.UserPaint Or
                     ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw Or
                     ControlStyles.SupportsTransparentBackColor, True)
            DoubleBuffered = True
            Cursor = Cursors.Hand
            BackColor = Color.White
            Font = New Font("Segoe UI", 9.25F, FontStyle.Regular)
        End Sub

        Public Function ComputePreferredWidth() As Integer
            Using fBold As New Font("Segoe UI", 9.25F, FontStyle.Bold)
                Dim txtW As Integer = TextRenderer.MeasureText(Text, fBold).Width
                Dim iconW As Integer = If(Icon <> IconKind.None, 22, 0)
                Return txtW + iconW + 30
            End Using
        End Function

        Protected Overrides Sub OnMouseEnter(e As EventArgs)
            MyBase.OnMouseEnter(e)
            _isHovered = True
            Invalidate()
        End Sub

        Protected Overrides Sub OnMouseLeave(e As EventArgs)
            MyBase.OnMouseLeave(e)
            _isHovered = False
            Invalidate()
        End Sub

        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            Dim g = e.Graphics
            g.Clear(Color.White)
            RoundedHelper.HighQuality(g)

            Dim pillRect As New Rectangle(2, 14, Width - 4, Height - 28)

            If _isActive Then
                Using brBg As New SolidBrush(Color.FromArgb(238, 245, 255))
                    Using p = RoundedHelper.RoundedRectPath(pillRect, 8)
                        g.FillPath(brBg, p)
                    End Using
                End Using
                ' Garis indikator aktif di bagian bawah navbar
                Using brBar As New SolidBrush(AppTheme.Primary)
                    g.FillRectangle(brBar, 12, Height - 3, Width - 24, 3)
                End Using
            ElseIf _isHovered Then
                Using brHov As New SolidBrush(Color.FromArgb(241, 245, 249))
                    Using p = RoundedHelper.RoundedRectPath(pillRect, 8)
                        g.FillPath(brHov, p)
                    End Using
                End Using
            End If

            Dim fg As Color = If(_isActive, AppTheme.Primary, If(_isHovered, AppTheme.Dark, Color.FromArgb(71, 85, 105)))
            Using txtFont As New Font("Segoe UI", 9.25F, If(_isActive, FontStyle.Bold, FontStyle.Regular))
                Dim txtSz = TextRenderer.MeasureText(g, Text, txtFont, pillRect.Size, TextFormatFlags.NoPadding)
                Dim hasIcon As Boolean = (Icon <> IconKind.None)
                Dim glyph As String = If(hasIcon, IconHelper.GetGlyph(Icon), "")
                Dim iconFont As Font = IconHelper.GetFont(10.0F)
                Dim iconW As Integer = If(hasIcon, TextRenderer.MeasureText(g, glyph, iconFont, pillRect.Size, TextFormatFlags.NoPadding).Width, 0)
                Dim gap As Integer = If(hasIcon, 7, 0)
                Dim totalW As Integer = iconW + gap + txtSz.Width
                Dim sx As Integer = pillRect.X + Math.Max(6, (pillRect.Width - totalW) \ 2)

                If hasIcon Then
                    TextRenderer.DrawText(g, glyph, iconFont,
                                          New Rectangle(sx, pillRect.Y + 1, iconW, pillRect.Height),
                                          fg, TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPadding)
                End If

                TextRenderer.DrawText(g, Text, txtFont,
                                      New Rectangle(sx + iconW + gap, pillRect.Y, txtSz.Width + 6, pillRect.Height),
                                      fg, TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPadding Or TextFormatFlags.NoPrefix)
            End Using
        End Sub
    End Class

End Class
