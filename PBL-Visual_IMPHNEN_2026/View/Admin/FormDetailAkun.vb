Imports System.Drawing.Drawing2D
Imports System.Runtime.InteropServices

''' <summary>
''' Dialog modal modern untuk menampilkan detail lengkap akun Mahasiswa atau Dosen
''' mengikuti desain bersih Gambar 2 (header dengan tombol silang kanan atas,
''' card putih berlabel rapi, pill status, serta tampilan password dengan salin/reset).
''' </summary>
Public Class FormDetailAkun
    Inherits Form

    <DllImport("user32.dll")>
    Private Shared Function ReleaseCapture() As Boolean
    End Function

    <DllImport("user32.dll")>
    Private Shared Function SendMessage(hWnd As IntPtr, msg As Integer, wParam As Integer, lParam As Integer) As IntPtr
    End Function

    Private Const WM_NCLBUTTONDOWN As Integer = &HA1
    Private Const HTCAPTION As Integer = 2

    Private ReadOnly _akunId As Long
    Private ReadOnly _isMahasiswa As Boolean
    Private _plainPassword As String = ""
    Private _isHashedOnly As Boolean = False
    Private _passwordVisible As Boolean = False

    Private _lblPasswordValue As Label
    Private _btnTogglePass As RoundedButton
    Private _btnCopyPass As RoundedButton
    Private _btnResetPass As RoundedButton
    Private Shared ReadOnly _fontHashedInfo As New Font("Segoe UI", 8.5F, FontStyle.Italic)
    Private Shared ReadOnly _fontPlainPass As New Font("Consolas", 10.0F, FontStyle.Bold)

    Public Sub New(m As MahasiswaDetailModel)
        If m Is Nothing Then Throw New ArgumentNullException(NameOf(m))
        _akunId = m.AkunId
        _isMahasiswa = True
        LoadPasswordInfo()

        BuildShell("Detail Akun Mahasiswa", "Sistem EDOM PNJ • Kelola Data & Akun Terdaftar", 640, 560)
        BuildMahasiswaBody(m)
    End Sub

    Public Sub New(d As DosenDetailModel)
        If d Is Nothing Then Throw New ArgumentNullException(NameOf(d))
        _akunId = d.AkunId
        _isMahasiswa = False
        LoadPasswordInfo()

        BuildShell("Detail Akun Dosen", "Sistem EDOM PNJ • Kelola Data & Akun Terdaftar", 620, 495)
        BuildDosenBody(d)
    End Sub

    Private Sub LoadPasswordInfo()
        ' 1. Cek cache sesi terlebih dahulu (untuk akun yang baru dibuat/diubah/direset di sesi ini)
        Dim cached As String = PasswordHelper.GetCachedSessionPassword(_akunId)
        If Not String.IsNullOrEmpty(cached) Then
            _plainPassword = cached
            _isHashedOnly = False
            Return
        End If

        ' 2. Baca kolom password dari database
        Try
            Dim dt = AkunModel.GetById(_akunId)
            If dt.Rows.Count > 0 AndAlso dt.Rows(0)("password") IsNot DBNull.Value Then
                Dim dbPass As String = dt.Rows(0)("password").ToString()
                If dbPass.StartsWith("$2") Then
                    _plainPassword = ""
                    _isHashedOnly = True
                Else
                    _plainPassword = dbPass
                    _isHashedOnly = False
                End If
            End If
        Catch
            _plainPassword = ""
            _isHashedOnly = True
        End Try
    End Sub

    Private _pnlBody As Panel

    Private Sub BuildShell(judul As String, subjudul As String, formWidth As Integer, formHeight As Integer)
        FormBorderStyle = FormBorderStyle.None
        StartPosition = FormStartPosition.CenterParent
        ShowInTaskbar = False
        KeyPreview = True
        BackColor = Color.White
        Dim screenArea = Screen.FromControl(Me).WorkingArea
        Dim safeW As Integer = Math.Min(screenArea.Width - 24, RoundedHelper.Px(Me, formWidth))
        Dim safeH As Integer = Math.Min(screenArea.Height - 24, RoundedHelper.Px(Me, formHeight))
        ClientSize = New Size(safeW, safeH)
        Font = New Font("Segoe UI", 9.25F)
        Padding = New Padding(1)
        DoubleBuffered = True

        Dim innerW As Integer = safeW - 2

        ' Header
        Dim pnlHeader As New Panel() With {
            .Size = New Size(innerW, RoundedHelper.Px(Me, 72)),
            .Dock = DockStyle.Top,
            .BackColor = Color.White
        }
        AddHandler pnlHeader.MouseDown, AddressOf Header_MouseDown

        Dim accentBar As New Panel() With {
            .BackColor = AppTheme.Primary,
            .Location = New Point(22, 16),
            .Size = New Size(4, 36)
        }
        RoundedHelper.ApplyRegion(accentBar, 2)

        Dim lblJudul As New Label() With {
            .Text = judul,
            .Font = New Font("Segoe UI", 13.5F, FontStyle.Bold),
            .ForeColor = AppTheme.Dark,
            .AutoSize = True,
            .Location = New Point(36, 13)
        }
        AddHandler lblJudul.MouseDown, AddressOf Header_MouseDown

        Dim lblSub As New Label() With {
            .Text = subjudul,
            .Font = New Font("Segoe UI", 8.5F),
            .ForeColor = AppTheme.TextSecondary,
            .AutoSize = True,
            .Location = New Point(37, 38)
        }
        AddHandler lblSub.MouseDown, AddressOf Header_MouseDown

        Dim btnClose As New Button() With {
            .Text = "✕",
            .Font = New Font("Segoe UI", 11.0F, FontStyle.Bold),
            .ForeColor = AppTheme.Danger,
            .BackColor = Color.White,
            .FlatStyle = FlatStyle.Flat,
            .Size = New Size(34, 34),
            .Location = New Point(innerW - 50, 17),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Right,
            .Cursor = Cursors.Hand,
            .TabStop = False
        }
        btnClose.FlatAppearance.BorderSize = 0
        btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(254, 226, 226)
        AddHandler btnClose.Click, Sub()
                                       DialogResult = DialogResult.Cancel
                                       Close()
                                   End Sub

        Dim lineHeader As New Panel() With {
            .Dock = DockStyle.Bottom,
            .Height = 1,
            .BackColor = Color.FromArgb(226, 232, 240)
        }

        pnlHeader.Controls.Add(btnClose)
        pnlHeader.Controls.Add(lblSub)
        pnlHeader.Controls.Add(lblJudul)
        pnlHeader.Controls.Add(accentBar)
        pnlHeader.Controls.Add(lineHeader)
        FormHelper.LayoutModalHeader(pnlHeader, accentBar, lblJudul, lblSub, btnClose)
        AddHandler pnlHeader.Resize, Sub() FormHelper.LayoutModalHeader(pnlHeader, accentBar, lblJudul, lblSub, btnClose)

        ' Body container (AutoScroll agar aman di layar 1366x768 pada DPI 150%)
        _pnlBody = New Panel() With {
            .Dock = DockStyle.Fill,
            .AutoScroll = True,
            .BackColor = Color.FromArgb(244, 246, 250),
            .Padding = New Padding(RoundedHelper.Px(Me, 20), RoundedHelper.Px(Me, 14), RoundedHelper.Px(Me, 20), RoundedHelper.Px(Me, 16))
        }

        Controls.Add(_pnlBody)
        Controls.Add(pnlHeader)

        CancelButton = btnClose
    End Sub

    Private Sub BuildMahasiswaBody(m As MahasiswaDetailModel)
        Dim cardW As Integer = ClientSize.Width - 46
        Dim card As New RoundedPanel() With {
            .Dock = DockStyle.Fill,
            .BackColor = Color.White,
            .CornerRadius = 12,
            .BorderColor = Color.FromArgb(226, 232, 240),
            .BorderThickness = 1
        }

        Dim innerW As Integer = cardW - 44
        Dim halfW As Integer = (innerW - 16) \ 2
        Dim col2X As Integer = 22 + halfW + 16

        Dim lblSec As New Label() With {
            .Text = "Data Mahasiswa",
            .Font = New Font("Segoe UI", 11.0F, FontStyle.Bold),
            .ForeColor = AppTheme.Primary,
            .AutoSize = True,
            .Location = New Point(22, 18)
        }
        card.Controls.Add(lblSec)

        ' Row 1: Nama Lengkap (full)
        AddReadOnlyField(card, "Nama Lengkap", m.Nama, 22, 52, innerW)

        ' Row 2: NIM & Email
        AddReadOnlyField(card, "NIM / Username", m.Nim, 22, 118, halfW)
        AddReadOnlyField(card, "Email", If(String.IsNullOrEmpty(m.Email), "-", m.Email), col2X, 118, halfW)

        ' Row 3: Jurusan & Program Studi
        AddReadOnlyField(card, "Jurusan", If(String.IsNullOrEmpty(m.NamaJurusan), "-", m.NamaJurusan), 22, 184, halfW)
        AddReadOnlyField(card, "Program Studi", If(String.IsNullOrEmpty(m.NamaProdi), "-", m.NamaProdi), col2X, 184, halfW)

        ' Row 4: Kelas & Angkatan
        AddReadOnlyField(card, "Kelas", If(String.IsNullOrEmpty(m.NamaKelas), "-", m.NamaKelas), 22, 250, halfW)
        AddReadOnlyField(card, "Angkatan", m.Angkatan.ToString(), col2X, 250, halfW)

        ' Row 5: Password Akun (full)
        AddPasswordField(card, 22, 316, innerW)

        ' Row 6: Status Studi & Status Akun (pill badges)
        AddStatusPillField(card, "Status Studi", KapitalAwal(m.StatusMahasiswa), 22, 384, halfW)
        AddStatusPillField(card, "Status Akun", m.StatusText, col2X, 384, halfW)

        _pnlBody.Controls.Add(card)
    End Sub

    Private Sub BuildDosenBody(d As DosenDetailModel)
        Dim cardW As Integer = ClientSize.Width - 46
        Dim card As New RoundedPanel() With {
            .Dock = DockStyle.Fill,
            .BackColor = Color.White,
            .CornerRadius = 12,
            .BorderColor = Color.FromArgb(226, 232, 240),
            .BorderThickness = 1
        }

        Dim innerW As Integer = cardW - 44
        Dim halfW As Integer = (innerW - 16) \ 2
        Dim col2X As Integer = 22 + halfW + 16

        Dim lblSec As New Label() With {
            .Text = "Data Dosen",
            .Font = New Font("Segoe UI", 11.0F, FontStyle.Bold),
            .ForeColor = AppTheme.Primary,
            .AutoSize = True,
            .Location = New Point(22, 18)
        }
        card.Controls.Add(lblSec)

        ' Row 1: Nama Lengkap (full)
        AddReadOnlyField(card, "Nama Lengkap", d.Nama, 22, 52, innerW)

        ' Row 2: NIP & Email
        AddReadOnlyField(card, "NIP / Username", d.Nip, 22, 118, halfW)
        AddReadOnlyField(card, "Email", If(String.IsNullOrEmpty(d.Email), "-", d.Email), col2X, 118, halfW)

        ' Row 3: Jurusan & Program Studi
        AddReadOnlyField(card, "Jurusan", If(String.IsNullOrEmpty(d.NamaJurusan), "-", d.NamaJurusan), 22, 184, halfW)
        AddReadOnlyField(card, "Program Studi", If(String.IsNullOrEmpty(d.NamaProdi), "-", d.NamaProdi), col2X, 184, halfW)

        ' Row 4: Password Akun (full)
        AddPasswordField(card, 22, 250, innerW)

        ' Row 5: Status Akun (pill badge)
        AddStatusPillField(card, "Status Akun", d.StatusText, 22, 318, halfW)

        _pnlBody.Controls.Add(card)
    End Sub

    Private Sub AddReadOnlyField(parentCard As Control, labelText As String, valueText As String, x As Integer, y As Integer, w As Integer)
        Dim lbl As New Label() With {
            .Text = labelText,
            .Font = New Font("Segoe UI", 8.5F, FontStyle.Bold),
            .ForeColor = AppTheme.Primary,
            .AutoSize = True,
            .Location = New Point(x, y)
        }

        Dim box As New RoundedPanel() With {
            .Location = New Point(x, y + 19),
            .Size = New Size(w, 38),
            .BackColor = Color.FromArgb(249, 250, 252),
            .BorderColor = Color.FromArgb(226, 232, 240),
            .BorderThickness = 1,
            .CornerRadius = 8,
            .Padding = New Padding(12, 0, 12, 0)
        }

        Dim val As New Label() With {
            .Text = valueText,
            .Font = New Font("Segoe UI", 9.25F, FontStyle.Regular),
            .ForeColor = AppTheme.TextDark,
            .Dock = DockStyle.Fill,
            .TextAlign = ContentAlignment.MiddleLeft,
            .AutoEllipsis = True
        }

        box.Controls.Add(val)
        parentCard.Controls.Add(lbl)
        parentCard.Controls.Add(box)
    End Sub

    Private Sub AddPasswordField(parentCard As Control, x As Integer, y As Integer, w As Integer)
        Dim lbl As New Label() With {
            .Text = "Password Akun",
            .Font = New Font("Segoe UI", 8.5F, FontStyle.Bold),
            .ForeColor = AppTheme.Primary,
            .AutoSize = True,
            .Location = New Point(x, y)
        }

        Dim resetW As Integer = 94
        Dim copyW As Integer = 66
        Dim toggleW As Integer = 36
        Dim boxW As Integer = w - resetW - copyW - toggleW - 18

        Dim box As New RoundedPanel() With {
            .Location = New Point(x, y + 19),
            .Size = New Size(boxW, 38),
            .BackColor = Color.FromArgb(249, 250, 252),
            .BorderColor = Color.FromArgb(226, 232, 240),
            .BorderThickness = 1,
            .CornerRadius = 8,
            .Padding = New Padding(12, 0, 10, 0)
        }

        _lblPasswordValue = New Label() With {
            .Font = New Font("Consolas", 9.75F, FontStyle.Bold),
            .ForeColor = AppTheme.TextDark,
            .Dock = DockStyle.Fill,
            .TextAlign = ContentAlignment.MiddleLeft,
            .AutoEllipsis = True
        }
        box.Controls.Add(_lblPasswordValue)

        _btnTogglePass = New RoundedButton() With {
            .Icon = IconKind.Eye,
            .Text = "",
            .Location = New Point(x + boxW + 6, y + 19),
            .Size = New Size(toggleW, 38),
            .BackColor = Color.White,
            .ForeColor = AppTheme.Primary,
            .BorderColor = Color.FromArgb(203, 213, 225),
            .BorderThickness = 1,
            .CornerRadius = 8,
            .ShowShadow = False
        }
        AddHandler _btnTogglePass.Click, Sub()
                                             _passwordVisible = Not _passwordVisible
                                             RefreshPasswordDisplay()
                                         End Sub

        _btnCopyPass = New RoundedButton() With {
            .Text = "Salin",
            .Location = New Point(x + boxW + toggleW + 12, y + 19),
            .Size = New Size(copyW, 38),
            .BackColor = Color.FromArgb(238, 245, 255),
            .ForeColor = AppTheme.Primary,
            .BorderColor = Color.FromArgb(186, 215, 242),
            .BorderThickness = 1,
            .CornerRadius = 8,
            .ShowShadow = False,
            .Font = New Font("Segoe UI", 8.25F, FontStyle.Bold)
        }
        AddHandler _btnCopyPass.Click, Sub()
                                           If Not String.IsNullOrEmpty(_plainPassword) Then
                                               Clipboard.SetText(_plainPassword)
                                               FormHelper.ShowInfo("Password berhasil disalin ke clipboard.", "Disalin")
                                           End If
                                       End Sub

        _btnResetPass = New RoundedButton() With {
            .Text = "Reset Sandi",
            .Location = New Point(x + boxW + toggleW + copyW + 18, y + 19),
            .Size = New Size(resetW, 38),
            .BackColor = AppTheme.Primary,
            .ForeColor = Color.White,
            .CornerRadius = 8,
            .ShowShadow = False,
            .Font = New Font("Segoe UI", 8.25F, FontStyle.Bold)
        }
        AddHandler _btnResetPass.Click, AddressOf ResetPassword_Click

        parentCard.Controls.Add(lbl)
        parentCard.Controls.Add(box)
        parentCard.Controls.Add(_btnTogglePass)
        parentCard.Controls.Add(_btnCopyPass)
        parentCard.Controls.Add(_btnResetPass)

        RefreshPasswordDisplay()
    End Sub

    Private Sub RefreshPasswordDisplay()
        If _isHashedOnly OrElse String.IsNullOrEmpty(_plainPassword) Then
            _lblPasswordValue.Font = _fontHashedInfo
            _lblPasswordValue.ForeColor = AppTheme.TextSecondary
            _lblPasswordValue.Text = "Terenkripsi (BCrypt) — Klik 'Reset Sandi' untuk melihat sandi baru"
            _btnTogglePass.Enabled = False
            _btnCopyPass.Enabled = False
        Else
            _lblPasswordValue.Font = _fontPlainPass
            _lblPasswordValue.ForeColor = AppTheme.TextDark
            _lblPasswordValue.Text = If(_passwordVisible, _plainPassword, New String("•"c, _plainPassword.Length))
            _btnTogglePass.Icon = If(_passwordVisible, IconKind.EyeSlash, IconKind.Eye)
            _btnTogglePass.Enabled = True
            _btnCopyPass.Enabled = True
        End If
    End Sub

    Private Sub ResetPassword_Click(sender As Object, e As EventArgs)
        Dim msg As String = "Buat password acak baru untuk akun ini? Password lama akan diganti dan password baru akan langsung ditampilkan."
        If Not FormHelper.Confirm(msg, "Reset Password Akun") Then Return

        Try
            Dim newPlain As String = If(_isMahasiswa, PasswordHelper.GeneratePasswordMahasiswa(8), PasswordHelper.GeneratePasswordDosen(10))
            Dim newHash As String = PasswordHelper.HashPassword(newPlain)
            If AkunModel.UpdatePassword(_akunId, newHash) Then
                PasswordHelper.CacheSessionPassword(_akunId, newPlain)
                _plainPassword = newPlain
                _isHashedOnly = False
                _passwordVisible = True
                RefreshPasswordDisplay()
                FormHelper.ShowInfo("Password baru berhasil dibuat: " & newPlain, "Password Direset")
            Else
                FormHelper.ShowError("Gagal memperbarui password pada database.")
            End If
        Catch ex As Exception
            FormHelper.ShowError("Gagal mereset password: " & ex.Message)
        End Try
    End Sub

    Private Sub AddStatusPillField(parentCard As Control, labelText As String, statusText As String, x As Integer, y As Integer, w As Integer)
        Dim lbl As New Label() With {
            .Text = labelText,
            .Font = New Font("Segoe UI", 8.5F, FontStyle.Bold),
            .ForeColor = AppTheme.Primary,
            .AutoSize = True,
            .Location = New Point(x, y)
        }

        Dim tLower As String = statusText.Trim().ToLowerInvariant()
        Dim bgCol As Color = Color.FromArgb(241, 245, 249)
        Dim fgCol As Color = Color.FromArgb(71, 85, 105)
        Dim dotCol As Color = Color.FromArgb(100, 116, 139)

        If tLower = "aktif" Then
            bgCol = Color.FromArgb(220, 252, 231)
            fgCol = Color.FromArgb(21, 128, 61)
            dotCol = Color.FromArgb(16, 185, 129)
        ElseIf tLower = "nonaktif" Then
            bgCol = Color.FromArgb(254, 226, 226)
            fgCol = Color.FromArgb(185, 28, 28)
            dotCol = Color.FromArgb(239, 68, 68)
        ElseIf tLower = "cuti" Then
            bgCol = Color.FromArgb(254, 243, 199)
            fgCol = Color.FromArgb(180, 83, 9)
            dotCol = Color.FromArgb(245, 158, 11)
        ElseIf tLower = "lulus" Then
            bgCol = Color.FromArgb(224, 242, 254)
            fgCol = Color.FromArgb(3, 105, 161)
            dotCol = Color.FromArgb(14, 165, 233)
        End If

        Dim pill As New Panel() With {
            .Location = New Point(x, y + 20),
            .Size = New Size(Math.Min(w, 124), 32),
            .BackColor = Color.White
        }
        AddHandler pill.Paint, Sub(s As Object, pe As PaintEventArgs)
                                   Dim g = pe.Graphics
                                   g.Clear(Color.White)
                                   RoundedHelper.HighQuality(g)
                                   Dim r As New Rectangle(0, 0, pill.Width - 1, pill.Height - 1)
                                   Using br As New SolidBrush(bgCol)
                                       RoundedHelper.FillRounded(g, br, r, 10)
                                   End Using
                                   Using brDot As New SolidBrush(dotCol)
                                       g.FillEllipse(brDot, 12, (r.Height - 7) \ 2, 7, 7)
                                   End Using
                                   Using f As New Font("Segoe UI", 8.75F, FontStyle.Bold)
                                       TextRenderer.DrawText(g, statusText, f, New Rectangle(24, 0, r.Width - 28, r.Height), fgCol,
                                                             TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPadding)
                                   End Using
                               End Sub

        parentCard.Controls.Add(lbl)
        parentCard.Controls.Add(pill)
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)
        Using pen As New Pen(Color.FromArgb(203, 213, 225), 1)
            e.Graphics.DrawRectangle(pen, 0, 0, ClientSize.Width - 1, ClientSize.Height - 1)
        End Using
    End Sub

    Protected Overrides Sub OnKeyDown(e As KeyEventArgs)
        If e.KeyCode = Keys.Escape Then
            DialogResult = DialogResult.Cancel
            Close()
            e.Handled = True
        End If
        MyBase.OnKeyDown(e)
    End Sub

    Private Sub Header_MouseDown(sender As Object, e As MouseEventArgs)
        If e.Button = MouseButtons.Left Then
            ReleaseCapture()
            SendMessage(Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0)
        End If
    End Sub

    Private Shared Function KapitalAwal(teks As String) As String
        If String.IsNullOrEmpty(teks) Then Return "-"
        Return Char.ToUpper(teks(0)) & teks.Substring(1).ToLower()
    End Function

End Class
