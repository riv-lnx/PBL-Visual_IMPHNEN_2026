Public Class LoginForm

    ' ===== PENGATURAN =====
    Private Const MulaiFullscreen As Boolean = False
    Private Const ProporsiGambar As Double = 0.57

    Private ReadOnly _garisAktif As Color = Color.FromArgb(0, 82, 158)
    Private ReadOnly _garisNormal As Color = Color.FromArgb(200, 200, 200)

    Private _fullscreen As Boolean = False
    Private _logo As Control()
    Private _konten As Control()
    Private ReadOnly _posAwal As New Dictionary(Of Control, Point)
    Private _blokKiri, _blokKanan, _kontenTop, _kontenTinggi As Integer

    ' ===== Load: simpan posisi desain, aktifkan mode resize & fullscreen =====
    Private Sub LoginForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Ukuran desain dijadikan ukuran minimum supaya layout tidak rusak
        Me.MinimumSize = Me.Size
        Me.FormBorderStyle = FormBorderStyle.Sizable
        Me.MaximizeBox = True
        Me.KeyPreview = True

        ' Kontrol sisi kanan: logo menempel di atas, konten login di tengah
        _logo = New Control() {lblLogoS, lblBrand, lblBrandSub}
        _konten = New Control() {lblLogin, lblUsername, txtUsername, lineUsername,
                                 lblPassword, txtPassword, linePassword,
                                 chkTampil, lnkLupa, btnLogin, lblStatus}

        For Each c As Control In _logo.Concat(_konten)
            _posAwal(c) = c.Location
        Next

        Dim semua = _logo.Concat(_konten)
        _blokKiri = semua.Min(Function(c) c.Left)
        _blokKanan = semua.Max(Function(c) c.Right)
        _kontenTop = _konten.Min(Function(c) c.Top)
        _kontenTinggi = _konten.Max(Function(c) c.Bottom) - _kontenTop

        If MulaiFullscreen Then
            SetFullscreen(True)
        Else
            Me.WindowState = FormWindowState.Maximized
        End If

        AturLayout()
    End Sub

    ' ===== Tata ulang layout setiap ukuran jendela berubah =====
    Private Sub LoginForm_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
        AturLayout()
    End Sub

    Private Sub AturLayout()
        If _posAwal.Count = 0 OrElse ClientSize.Width < 100 OrElse ClientSize.Height < 100 Then Return

        Me.SuspendLayout()

        ' Sisi gambar kiri
        pnlImage.Width = CInt(ClientSize.Width * ProporsiGambar)

        ' Pusatkan blok kanan secara horizontal di area sisa
        Dim areaKanan As Integer = ClientSize.Width - pnlImage.Width
        Dim lebarBlok As Integer = _blokKanan - _blokKiri
        Dim dx As Integer = pnlImage.Width + (areaKanan - lebarBlok) \ 2 - _blokKiri

        ' Pusatkan konten login secara vertikal
        Dim dy As Integer = (ClientSize.Height - _kontenTinggi) \ 2 - _kontenTop

        For Each c As Control In _logo
            c.Location = New Point(_posAwal(c).X + dx, _posAwal(c).Y)
        Next
        For Each c As Control In _konten
            c.Location = New Point(_posAwal(c).X + dx, _posAwal(c).Y + dy)
        Next

        Me.ResumeLayout()
    End Sub

    ' ===== Fullscreen tanpa border (F11), keluar dengan Esc / F11 =====
    Private Sub SetFullscreen(aktif As Boolean)
        _fullscreen = aktif
        Me.WindowState = FormWindowState.Normal      ' reset dulu agar taskbar ikut tertutup
        If aktif Then
            Me.FormBorderStyle = FormBorderStyle.None
        Else
            Me.FormBorderStyle = FormBorderStyle.Sizable
        End If
        Me.WindowState = FormWindowState.Maximized
    End Sub

    Private Sub LoginForm_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        If e.KeyCode = Keys.F11 Then
            SetFullscreen(Not _fullscreen)
            e.Handled = True
        ElseIf e.KeyCode = Keys.Escape AndAlso _fullscreen Then
            SetFullscreen(False)
            e.Handled = True
        End If
    End Sub

    ' ===== Garis bawah input berubah warna saat fokus =====
    Private Sub txtUsername_Enter(sender As Object, e As EventArgs) Handles txtUsername.Enter
        lineUsername.BackColor = _garisAktif
    End Sub

    Private Sub txtUsername_Leave(sender As Object, e As EventArgs) Handles txtUsername.Leave
        lineUsername.BackColor = _garisNormal
    End Sub

    Private Sub txtPassword_Enter(sender As Object, e As EventArgs) Handles txtPassword.Enter
        linePassword.BackColor = _garisAktif
    End Sub

    Private Sub txtPassword_Leave(sender As Object, e As EventArgs) Handles txtPassword.Leave
        linePassword.BackColor = _garisNormal
    End Sub

    ' ===== Show password =====
    Private Sub chkTampil_CheckedChanged(sender As Object, e As EventArgs) Handles chkTampil.CheckedChanged
        txtPassword.UseSystemPasswordChar = Not chkTampil.Checked
    End Sub

    ' ===== Lupa password (placeholder) =====
    Private Sub lnkLupa_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkLupa.LinkClicked
        MessageBox.Show("Silakan hubungi admin untuk mereset password.",
                        "Lupa Password", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    ' ===== Tombol login (belum terhubung ke database) =====
    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        lblStatus.Text = ""

        Dim username As String = txtUsername.Text.Trim()
        Dim password As String = txtPassword.Text

        If username = "" OrElse password = "" Then
            lblStatus.Text = "NIM/NIP dan password wajib diisi."
            Return
        End If

        ' TODO: panggil proses login (Controller -> Database) di sini
        MessageBox.Show("Tampilan login saja. Belum terhubung ke database.",
                        "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

End Class