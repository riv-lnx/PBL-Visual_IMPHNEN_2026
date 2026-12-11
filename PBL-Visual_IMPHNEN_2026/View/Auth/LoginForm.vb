''' <summary>
''' Halaman Login Resmi EDOM (Evaluasi Dosen Oleh Mahasiswa).
''' 
''' Fitur:
''' - Layout responsif: Sisi kiri berupa showcase visual lengkung EDOM yang elegan.
'''   Sisi kanan berupa Card container modern yang terpusat otomatis.
''' - Navigasi keyboard mulus: Menekan tombol Tab pada username langsung pindah ke password.
''' - Tombol "Masuk" yang clean dan responsif.
''' - Pintasan: F11 = fullscreen tanpa border, Esc = keluar fullscreen.
''' </summary>
Public Class LoginForm

#Region "Constants & Fields"

    Private Const StartFullscreen As Boolean = False
    Private Const ImagePanelRatio As Double = 0.52

    Private _isFullscreen As Boolean = False

#End Region

#Region "Form Events"

    Private Sub LoginForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InitializeWindow()
        picLogo.Image = AppLogoHelper.GetLogoImage()
        Dim appIcon As Icon = AppLogoHelper.GetAppIcon()
        If appIcon IsNot Nothing Then Me.Icon = appIcon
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

    Private Sub InitializeWindow()
        Me.MinimumSize = New Size(980, 640)
        Me.FormBorderStyle = FormBorderStyle.Sizable
        Me.MaximizeBox = True
        Me.KeyPreview = True
    End Sub

#End Region

#Region "Responsive Layout"

    ''' <summary>
    ''' Mengatur proporsi showcase visual EDOM dan memposisikan cardLogin tepat di tengah sisi kanan.
    ''' </summary>
    Private Sub ApplyLayout()
        If ClientSize.Width < 100 OrElse ClientSize.Height < 100 Then Return
        If pnlImage Is Nothing OrElse cardLogin Is Nothing Then Return

        Me.SuspendLayout()

        ' 1. Lebar sisi kiri pnlImage
        Dim leftWidth As Integer = CInt(ClientSize.Width * ImagePanelRatio)
        leftWidth = Math.Max(420, Math.Min(leftWidth, ClientSize.Width - 460))
        pnlImage.Width = leftWidth

        ' 2. Pusatkan cardLogin di area kanan
        Dim rightX As Integer = pnlImage.Width
        Dim rightW As Integer = ClientSize.Width - rightX
        Dim cardX As Integer = rightX + (rightW - cardLogin.Width) \ 2
        Dim cardY As Integer = (ClientSize.Height - cardLogin.Height) \ 2

        cardLogin.Location = New Point(Math.Max(rightX + 16, cardX), Math.Max(16, cardY))

        Me.ResumeLayout()
    End Sub

    Private Sub ApplyFullscreen(enable As Boolean)
        _isFullscreen = enable
        FormHelper.SetFullscreen(Me, enable)
    End Sub

#End Region

#Region "Control Events"

    ' --- Tombol Masuk ---
    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        HandleLogin()
    End Sub

    ' --- Tekan Enter pada Input Box ---
    Private Sub Input_KeyDown(sender As Object, e As KeyEventArgs) Handles txtUsername.KeyDown, txtPassword.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.Handled = True
            e.SuppressKeyPress = True
            HandleLogin()
        End If
    End Sub

    ' --- Tampilkan Password via CheckBox ---
    Private Sub chkTampil_CheckedChanged(sender As Object, e As EventArgs) Handles chkTampil.CheckedChanged
        txtPassword.IsPassword = Not chkTampil.Checked
    End Sub

    ' --- Bantuan Lupa Password ---
    Private Sub lnkLupa_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkLupa.LinkClicked
        FormHelper.ShowInfo("Silakan hubungi Administrator Sistem atau Bagian Penjaminan Mutu (SPMI) untuk mereset kata sandi Anda.", "Bantuan Masuk Akun EDOM")
    End Sub

#End Region

#Region "Actions"

    ''' <summary>
    ''' Proses login: validasi input, panggil AuthController, dan buka dashboard.
    ''' </summary>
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
            ShowStatus("Terjadi kesalahan saat masuk: " & ex.Message)
        Finally
            If Not IsDisposed Then
                btnLogin.Enabled = True
                Cursor = Cursors.Default
            End If
        End Try
    End Sub

    ''' <summary>
    ''' Buka dashboard utama (MainForm). Jika logout, kembali ke LoginForm.
    ''' </summary>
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

    ''' <summary>
    ''' Validasi kelengkapan input username dan password.
    ''' </summary>
    Private Function ValidateInput(ByRef errorMessage As String) As Boolean
        If String.IsNullOrWhiteSpace(txtUsername.Text) Then
            errorMessage = "NIM, Email, atau NIP wajib diisi."
            txtUsername.Focus()
            Return False
        End If

        If txtPassword.Text.Length = 0 Then
            errorMessage = "Kata sandi wajib diisi."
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

#End Region

End Class
