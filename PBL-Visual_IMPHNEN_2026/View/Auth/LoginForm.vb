''' <summary>
''' Halaman login (hanya tampilan, belum terhubung ke database).
'''
''' Alur:  klik MASUK -> ValidateInput -> HandleLogin -> [Controller] -> buka dashboard
''' Layout responsif: sisi gambar 57% lebar form, konten login dipusatkan di sisi kanan.
''' Pintasan: F11 = fullscreen tanpa border, Esc = keluar fullscreen.
''' </summary>
Public Class LoginForm

#Region "Constants & Fields"

    ' --- Pengaturan ---
    Private Const StartFullscreen As Boolean = False   ' True = langsung fullscreen tanpa border
    Private Const ImagePanelRatio As Double = 0.57     ' lebar sisi gambar dibanding lebar form

    ' --- State ---
    Private _isFullscreen As Boolean = False

    ' --- Data layout responsif (diisi saat Load) ---
    Private _logoControls As Control()
    Private _contentControls As Control()
    Private ReadOnly _originalPositions As New Dictionary(Of Control, Point)
    Private _blockLeft As Integer
    Private _blockRight As Integer
    Private _contentTop As Integer
    Private _contentHeight As Integer

    ' --- Pasangan input -> garis bawahnya ---
    Private ReadOnly _underlines As New Dictionary(Of TextBox, Panel)

#End Region

#Region "Form Events"

    Private Sub LoginForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InitializeUnderlines()
        InitializeWindow()
        InitializeResponsiveLayout()
        Me.AcceptButton = btnLogin

        If StartFullscreen Then
            ApplyFullscreen(True)
        Else
            Me.WindowState = FormWindowState.Maximized
        End If

        ApplyLayout()
    End Sub

    Private Sub LoginForm_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
        ApplyLayout()
    End Sub

    Private Sub LoginForm_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyCode
            Case Keys.F11
                ApplyFullscreen(Not _isFullscreen)
                e.Handled = True
            Case Keys.Escape
                If _isFullscreen Then
                    ApplyFullscreen(False)
                    e.Handled = True
                End If
        End Select
    End Sub

#End Region

#Region "Initialization"

    ''' <summary>Pengaturan dasar jendela.</summary>
    Private Sub InitializeWindow()
        Me.MinimumSize = Me.Size          ' ukuran desain = ukuran minimum
        Me.FormBorderStyle = FormBorderStyle.Sizable
        Me.MaximizeBox = True
        Me.KeyPreview = True              ' agar F11 / Esc terbaca di form
    End Sub

    ''' <summary>Hubungkan tiap TextBox dengan garis bawahnya.</summary>
    Private Sub InitializeUnderlines()
        _underlines(txtUsername) = lineUsername
        _underlines(txtPassword) = linePassword

        For Each input As TextBox In _underlines.Keys
            SetUnderlineActive(input, False)
        Next
    End Sub

    ''' <summary>Simpan posisi desain kontrol sisi kanan sebagai acuan penataan layout.</summary>
    Private Sub InitializeResponsiveLayout()
        _logoControls = New Control() {lblLogoS, lblBrand, lblBrandSub}
        _contentControls = New Control() {lblLogin, lblUsername, txtUsername, lineUsername,
                                          lblPassword, txtPassword, linePassword,
                                          chkTampil, lnkLupa, btnLogin, lblStatus}

        For Each c As Control In _logoControls.Concat(_contentControls)
            _originalPositions(c) = c.Location
        Next

        Dim allControls = _logoControls.Concat(_contentControls)
        _blockLeft = allControls.Min(Function(c) c.Left)
        _blockRight = allControls.Max(Function(c) c.Right)
        _contentTop = _contentControls.Min(Function(c) c.Top)
        _contentHeight = _contentControls.Max(Function(c) c.Bottom) - _contentTop
    End Sub

#End Region

#Region "Layout & Fullscreen"

    ''' <summary>Atur lebar sisi gambar dan pusatkan konten login di sisi kanan.</summary>
    Private Sub ApplyLayout()
        If _originalPositions.Count = 0 Then Return
        If ClientSize.Width < 100 OrElse ClientSize.Height < 100 Then Return   ' saat minimize

        Me.SuspendLayout()

        pnlImage.Width = CInt(ClientSize.Width * ImagePanelRatio)

        Dim rightAreaWidth As Integer = ClientSize.Width - pnlImage.Width
        Dim blockWidth As Integer = _blockRight - _blockLeft
        Dim offsetX As Integer = pnlImage.Width + (rightAreaWidth - blockWidth) \ 2 - _blockLeft
        Dim offsetY As Integer = (ClientSize.Height - _contentHeight) \ 2 - _contentTop

        For Each c As Control In _logoControls          ' logo: geser horizontal saja
            c.Location = New Point(_originalPositions(c).X + offsetX, _originalPositions(c).Y)
        Next
        For Each c As Control In _contentControls       ' konten: geser horizontal + vertikal
            c.Location = New Point(_originalPositions(c).X + offsetX, _originalPositions(c).Y + offsetY)
        Next

        Me.ResumeLayout()
    End Sub

    Private Sub ApplyFullscreen(enable As Boolean)
        _isFullscreen = enable
        FormHelper.SetFullscreen(Me, enable)
    End Sub

#End Region

#Region "Control Events"

    ' --- Input: garis bawah berubah warna saat fokus ---
    Private Sub Input_Enter(sender As Object, e As EventArgs) Handles txtUsername.Enter, txtPassword.Enter
        SetUnderlineActive(DirectCast(sender, TextBox), True)
    End Sub

    Private Sub Input_Leave(sender As Object, e As EventArgs) Handles txtUsername.Leave, txtPassword.Leave
        SetUnderlineActive(DirectCast(sender, TextBox), False)
    End Sub

    ' --- Show password ---
    Private Sub chkTampil_CheckedChanged(sender As Object, e As EventArgs) Handles chkTampil.CheckedChanged
        txtPassword.UseSystemPasswordChar = Not chkTampil.Checked
    End Sub

    ' --- Lupa password (placeholder) ---
    Private Sub lnkLupa_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkLupa.LinkClicked
        FormHelper.ShowInfo("Silakan hubungi admin untuk mereset password.", "Lupa Password")
    End Sub

    ' --- Tombol masuk ---
    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        HandleLogin()
    End Sub

#End Region

#Region "Actions"

    ''' <summary>Proses login: validasi input, lalu panggil Controller.</summary>
    Private Sub HandleLogin()
        ClearStatus()

        Dim errorMessage As String = ""
        If Not ValidateInput(errorMessage) Then
            ShowStatus(errorMessage)
            Return
        End If

        Dim username As String = txtUsername.Text.Trim()
        Dim password As String = txtPassword.Text

        btnLogin.Enabled = False
        Cursor = Cursors.WaitCursor

        Try
            Dim result As OperationResult(Of UserModel) = AuthController.Login(username, password)
            If Not result.Success Then
                ShowStatus(result.Message)
                txtPassword.Clear()
                txtPassword.Focus()
                Return
            End If

            OpenDashboard()
        Catch ex As Exception
            ShowStatus("Terjadi kesalahan saat login: " & ex.Message)
        Finally
            btnLogin.Enabled = True
            Cursor = Cursors.Default
        End Try
    End Sub

    ''' <summary>Buka dashboard utama. Jika logout, kembali ke LoginForm.</summary>
    Private Sub OpenDashboard()
        Me.Hide()
        Using main As New MainForm()
            Dim res As DialogResult = main.ShowDialog()
            If res = DialogResult.Retry Then
                ' Pengguna logout dari MainForm
                SessionManager.Logout()
                txtPassword.Clear()
                ClearStatus()
                Me.Show()
                txtPassword.Focus()
            Else
                ' Pengguna menutup jendela MainForm (X) -> tutup aplikasi
                Me.Close()
            End If
        End Using
    End Sub

#End Region

#Region "Validation"

    ''' <summary>True bila input valid. Jika tidak, errorMessage berisi alasannya dan fokus dipindah.</summary>
    Private Function ValidateInput(ByRef errorMessage As String) As Boolean
        If String.IsNullOrWhiteSpace(txtUsername.Text) Then
            errorMessage = "NIM, Email, atau NIP wajib diisi."
            txtUsername.Focus()
            Return False
        End If

        If txtPassword.Text.Length = 0 Then
            errorMessage = "Password wajib diisi."
            txtPassword.Focus()
            Return False
        End If

        errorMessage = ""
        Return True
    End Function

#End Region

#Region "UI Helpers"

    Private Sub ShowStatus(message As String)
        lblStatus.ForeColor = AppTheme.Danger
        lblStatus.Text = message
    End Sub

    Private Sub ClearStatus()
        lblStatus.Text = ""
    End Sub

    Private Sub SetUnderlineActive(input As TextBox, active As Boolean)
        Dim underline As Panel = Nothing
        If Not _underlines.TryGetValue(input, underline) Then Return   ' belum terdaftar -> abaikan

        underline.BackColor = If(active, AppTheme.LineActive, AppTheme.LineNormal)
    End Sub

    Private Sub pnlImage_Paint(sender As Object, e As PaintEventArgs) Handles pnlImage.Paint

    End Sub

#End Region

End Class