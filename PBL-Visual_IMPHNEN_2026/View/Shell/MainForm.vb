''' <summary>
''' KERANGKA aplikasi dengan Adaptive / Role-Based Navigation Layout:
'''   - Admin           : Sidebar kiri (ucSidebar) + Header atas (ucHeader) + pnlContent.
'''   - Mahasiswa/Dosen : Top Navbar modern bergaya website (ucTopNavbar) + pnlContent terpusat (max-width web container),
'''                       serta dukungan Mode Fokus penuh (seperti formulir pengisian EDOM).
''' Berpindah halaman = NavigateTo(kunci). Halaman lama dibuang, halaman baru ditempel.
'''
''' Keluar (logout): DialogResult = Retry  -> LoginForm tampil lagi.
''' Tutup jendela (X): DialogResult = Cancel -> aplikasi selesai.
''' </summary>
Imports System.Threading.Tasks

Public Class MainForm

    Private _currentPage As BasePage
    Private _ucTopNavbar As TopNavbarControl
    Private _useTopNavigation As Boolean = False
    Private _isFocusMode As Boolean = False
    Private _isFullscreen As Boolean = False
    Private _deadlineTimer As Timer
    Private _finalizationRunning As Boolean

    Private Async Sub MainForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If DesignMode Then Return

        Me.KeyPreview = True
        Dim appIcon As Icon = AppLogoHelper.GetAppIcon()
        If appIcon IsNot Nothing Then Me.Icon = appIcon

        AppSession.RefreshAcademicPeriod()

        Dim menu As List(Of MenuItemInfo) = PageFactory.GetMenu(AppSession.Role)

        ' Adaptive Navigation Layout: Mahasiswa & Dosen memakai Top Navbar modern bergaya website,
        ' sedangkan Admin tetap memakai Sidebar kiri karena menunya lebih banyak.
        _useTopNavigation = (AppSession.Role = UserRole.Mahasiswa OrElse AppSession.Role = UserRole.Dosen)

        If _useTopNavigation Then
            ucSidebar.Visible = False
            ucHeader.Visible = False

            _ucTopNavbar = New TopNavbarControl With {
                .Dock = DockStyle.Top
            }
            AddHandler _ucTopNavbar.MenuSelected, AddressOf TopNavbar_MenuSelected
            AddHandler _ucTopNavbar.LogoutRequested, AddressOf TopNavbar_LogoutRequested

            Controls.Add(_ucTopNavbar)
            ' Pastikan pnlContent tetap mengisi ruang di bawah navbar (Dock Top harus lebih belakang di Z-order)
            pnlContent.BringToFront()

            _ucTopNavbar.LoadMenu(menu)
            _ucTopNavbar.RefreshUser()
            ApplyAdaptiveContentPadding()
        Else
            ucSidebar.Visible = True
            ucHeader.Visible = True
            pnlContent.Padding = Padding.Empty

            ucSidebar.LoadMenu(menu)
            ucSidebar.RefreshUser()
            ucHeader.RefreshUser()
        End If

        If menu.Count > 0 Then NavigateTo(menu(0).Key)

        _deadlineTimer = New Timer With {.Interval = 60000}
        AddHandler _deadlineTimer.Tick, AddressOf DeadlineTimer_Tick
        _deadlineTimer.Start()

        ' Jalankan pemeriksaan jadwal penutupan EDOM di latar belakang tanpa memblokir tampilan awal
        Try
            _finalizationRunning = True
            Dim finalizedCount = Await Task.Run(Function() HasilEdomModel.FinalisasiPeriodeJatuhTempo())
            If Not IsDisposed AndAlso finalizedCount > 0 Then
                RefreshHeaderPeriod()
            End If
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine("Pemeriksaan awal jadwal EDOM gagal: " & ex.Message)
        Finally
            _finalizationRunning = False
        End Try
    End Sub

    Private Async Sub DeadlineTimer_Tick(sender As Object, e As EventArgs)
        If _finalizationRunning OrElse IsDisposed Then Return
        _finalizationRunning = True
        Try
            Dim finalizedCount = Await Task.Run(Function() HasilEdomModel.FinalisasiPeriodeJatuhTempo())
            If Not IsDisposed AndAlso finalizedCount > 0 Then
                RefreshHeaderPeriod()
            End If
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine("Pemeriksaan jadwal penutupan EDOM gagal: " & ex.Message)
        Finally
            _finalizationRunning = False
        End Try
    End Sub

    Private Sub MainForm_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        If _currentPage IsNot Nothing AndAlso Not _currentPage.IsDisposed Then
            Try
                _currentPage.OnPageLeaving()
            Catch ex As Exception
                System.Diagnostics.Debug.WriteLine("OnPageLeaving saat FormClosing gagal: " & ex.Message)
            End Try
        End If
    End Sub

    Private Sub MainForm_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        If _deadlineTimer IsNot Nothing Then
            _deadlineTimer.Stop()
            RemoveHandler _deadlineTimer.Tick, AddressOf DeadlineTimer_Tick
            _deadlineTimer.Dispose()
            _deadlineTimer = Nothing
        End If
    End Sub

    Private Sub MainForm_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyCode
            Case Keys.F11
                _isFullscreen = Not _isFullscreen
                FormHelper.SetFullscreen(Me, _isFullscreen)
                e.Handled = True
            Case Keys.Escape
                If _isFullscreen Then
                    _isFullscreen = False
                    FormHelper.SetFullscreen(Me, False)
                    e.Handled = True
                End If
        End Select
    End Sub

    Private Sub MainForm_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
        If _useTopNavigation Then
            ApplyAdaptiveContentPadding()
        End If
    End Sub

    ''' <summary>
    ''' Mengatur ruang pinggir horizontal secara adaptif agar halaman Mahasiswa &amp; Dosen
    ''' tampil terpusat seperti website modern (max-width ~1280px) pada layar lebar,
    ''' dan penuh (full-bleed) saat Mode Fokus pengisian EDOM aktif.
    ''' </summary>
    Private Sub ApplyAdaptiveContentPadding()
        If Not _useTopNavigation Then
            pnlContent.Padding = Padding.Empty
            Return
        End If

        If _isFocusMode Then
            pnlContent.Padding = Padding.Empty
            Return
        End If

        Dim w As Integer = pnlContent.ClientSize.Width
        Dim maxWebWidth As Integer = 1320
        Dim sidePad As Integer = If(w > maxWebWidth, (w - maxWebWidth) \ 2, 0)
        pnlContent.Padding = New Padding(sidePad, 4, sidePad, 4)
    End Sub

    ''' <summary>Memperbarui tampilan badge periode akademik di Header / Top Navbar secara real-time.</summary>
    Public Sub RefreshHeaderPeriod()
        AppSession.RefreshAcademicPeriod()
        If _useTopNavigation AndAlso _ucTopNavbar IsNot Nothing Then
            _ucTopNavbar.RefreshUser()
        Else
            ucHeader.RefreshUser()
        End If
    End Sub

#Region "Navigasi"

    ''' <summary>Tampilkan halaman untuk menu tertentu. parameter = data kiriman untuk halaman (boleh kosong).</summary>
    Public Sub NavigateTo(key As String, Optional parameter As Object = Nothing)
        Dim page As BasePage = PageFactory.Create(AppSession.Role, key)
        If page Is Nothing Then Return

        If _currentPage IsNot Nothing Then _currentPage.OnPageLeaving()

        ' Reset mode fokus saat pindah halaman
        SetShellFocusMode(False)

        pnlContent.SuspendLayout()

        Dim old As BasePage = _currentPage
        _currentPage = page

        page.Dock = DockStyle.Fill
        AddHandler page.NavigateRequested, AddressOf Page_NavigateRequested
        AddHandler page.FocusModeChanged, AddressOf Page_FocusModeChanged
        page.SetParameter(parameter)
        pnlContent.Controls.Add(page)

        If old IsNot Nothing Then
            RemoveHandler old.NavigateRequested, AddressOf Page_NavigateRequested
            RemoveHandler old.FocusModeChanged, AddressOf Page_FocusModeChanged
            pnlContent.Controls.Remove(old)
            old.Dispose()
        End If

        pnlContent.ResumeLayout()

        If _useTopNavigation AndAlso _ucTopNavbar IsNot Nothing Then
            _ucTopNavbar.SetActive(key)
            _ucTopNavbar.RefreshUser()
            ApplyAdaptiveContentPadding()
        Else
            ucHeader.SetPage(page.PageTitle, page.PageSubtitle)
            ucHeader.RefreshUser()
            ucSidebar.SetActive(key)
        End If

        ' Ditunda sampai halaman selesai di-layout/skala DPI, baru data dimuat.
        BeginInvoke(New MethodInvoker(Sub()
                                          If Not page.IsDisposed Then page.OnPageShown()
                                      End Sub))
    End Sub

    Private Sub SetShellFocusMode(enabled As Boolean)
        If Not _useTopNavigation Then Return
        If _isFocusMode = enabled Then Return

        _isFocusMode = enabled
        If _ucTopNavbar IsNot Nothing Then
            _ucTopNavbar.Visible = Not enabled
        End If
        ApplyAdaptiveContentPadding()
    End Sub

    ' Ditunda dengan BeginInvoke supaya halaman lama tidak dibuang saat masih memproses kliknya sendiri.
    Private Sub Page_NavigateRequested(key As String, parameter As Object)
        If IsDisposed OrElse Not IsHandleCreated Then Return
        BeginInvoke(New MethodInvoker(Sub()
                                          If Not IsDisposed Then NavigateTo(key, parameter)
                                      End Sub))
    End Sub

    Private Sub Page_FocusModeChanged(isFocusMode As Boolean)
        SetShellFocusMode(isFocusMode)
    End Sub

    Private Sub ucSidebar_MenuSelected(key As String) Handles ucSidebar.MenuSelected
        NavigateTo(key)
    End Sub

    Private Sub ucSidebar_LogoutRequested() Handles ucSidebar.LogoutRequested
        KonfirmasiKeluar()
    End Sub

    Private Sub TopNavbar_MenuSelected(key As String)
        NavigateTo(key)
    End Sub

    Private Sub TopNavbar_LogoutRequested()
        KonfirmasiKeluar()
    End Sub

    Private Sub KonfirmasiKeluar()
        If FormHelper.Confirm("Keluar dari aplikasi?", "Keluar") Then
            If _currentPage IsNot Nothing AndAlso Not _currentPage.IsDisposed Then
                Try
                    _currentPage.OnPageLeaving()
                Catch ex As Exception
                    System.Diagnostics.Debug.WriteLine("OnPageLeaving saat logout gagal: " & ex.Message)
                End Try
            End If
            DialogResult = DialogResult.Retry
        End If
    End Sub

#End Region

End Class
