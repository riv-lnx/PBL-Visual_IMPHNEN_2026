''' <summary>
''' KERANGKA aplikasi. Hanya menempelkan tiga bagian:
'''   ucSidebar (kiri) + ucHeader (atas) + pnlContent (halaman aktif).
''' Berpindah halaman = NavigateTo(kunci). Halaman lama dibuang, halaman baru ditempel.
'''
''' Keluar (logout): DialogResult = Retry  -> LoginForm tampil lagi.
''' Tutup jendela (X): DialogResult = Cancel -> aplikasi selesai.
''' </summary>
Public Class MainForm

    Private _currentPage As BasePage

    Private Sub MainForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim appIcon As Icon = AppLogoHelper.GetAppIcon()
        If appIcon IsNot Nothing Then Me.Icon = appIcon

        AppSession.RefreshAcademicPeriod()
        Dim menu As List(Of MenuItemInfo) = PageFactory.GetMenu(AppSession.Role)

        ucSidebar.LoadMenu(menu)
        ucSidebar.RefreshUser()
        ucHeader.RefreshUser()

        If menu.Count > 0 Then NavigateTo(menu(0).Key)
    End Sub

    ''' <summary>Memperbarui tampilan badge periode akademik di Header secara real-time.</summary>
    Public Sub RefreshHeaderPeriod()
        AppSession.RefreshAcademicPeriod()
        ucHeader.RefreshUser()
    End Sub

#Region "Navigasi"

    ''' <summary>Tampilkan halaman untuk menu tertentu. parameter = data kiriman untuk halaman (boleh kosong).</summary>
    Public Sub NavigateTo(key As String, Optional parameter As Object = Nothing)
        Dim page As BasePage = PageFactory.Create(AppSession.Role, key)
        If page Is Nothing Then Return

        If _currentPage IsNot Nothing Then _currentPage.OnPageLeaving()

        pnlContent.SuspendLayout()

        Dim old As BasePage = _currentPage
        _currentPage = page

        page.Dock = DockStyle.Fill
        AddHandler page.NavigateRequested, AddressOf Page_NavigateRequested
        page.SetParameter(parameter)
        pnlContent.Controls.Add(page)

        If old IsNot Nothing Then
            RemoveHandler old.NavigateRequested, AddressOf Page_NavigateRequested
            pnlContent.Controls.Remove(old)
            old.Dispose()
        End If

        pnlContent.ResumeLayout()

        ucHeader.SetPage(page.PageTitle, page.PageSubtitle)
        ucHeader.RefreshUser()
        ucSidebar.SetActive(key)

        ' Ditunda sampai halaman selesai di-layout/skala DPI, baru data dimuat.
        BeginInvoke(New MethodInvoker(Sub()
                                          If Not page.IsDisposed Then page.OnPageShown()
                                      End Sub))
    End Sub

    ' Ditunda dengan BeginInvoke supaya halaman lama tidak dibuang saat masih memproses kliknya sendiri.
    Private Sub Page_NavigateRequested(key As String, parameter As Object)
        BeginInvoke(New MethodInvoker(Sub() NavigateTo(key, parameter)))
    End Sub

    Private Sub ucSidebar_MenuSelected(key As String) Handles ucSidebar.MenuSelected
        NavigateTo(key)
    End Sub

    Private Sub ucSidebar_LogoutRequested() Handles ucSidebar.LogoutRequested
        If FormHelper.Confirm("Keluar dari aplikasi?", "Keluar") Then
            DialogResult = DialogResult.Retry
        End If
    End Sub

#End Region

End Class
