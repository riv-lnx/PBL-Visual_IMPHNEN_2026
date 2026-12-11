''' <summary>
''' Halaman Dasbor Dosen modern: menampilkan sapaan & periode aktif,
''' 3 KPI utama (Kelas Diampu, Partisipasi Responden, Skor Rata-Rata),
''' bar partisipasi responden, dan tabel ringkasan evaluasi per mata kuliah diampu.
''' </summary>
Public Class DasborDosenPage

    Private _pengampuanList As New List(Of DosenPengampuanItemModel)()
    Private _currentPage As Integer = 1
    Private Const PageSize As Integer = 5

#Region "Konstruktor & Inisialisasi"

    Public Sub New()
        InitializeComponent()
        SetupGridColumns()
        SetupWebHeroAction()
    End Sub

    Private _btnLihatHasil As RoundedButton

    Private Sub SetupWebHeroAction()
        ' Periode aktif sudah tampil di Top Navbar; ganti area kanan hero dengan tombol CTA modern
        cardPeriodeBadge.Visible = False
        _btnLihatHasil = New RoundedButton With {
            .Text = "Lihat Hasil EDOM →",
            .Icon = IconKind.Report,
            .Size = New Size(182, 40),
            .CornerRadius = 10,
            .BackColor = AppTheme.Primary,
            .ForeColor = Color.White,
            .ShowShadow = False,
            .Font = New Font("Segoe UI", 8.75F, FontStyle.Bold)
        }
        AddHandler _btnLihatHasil.Click, Sub() RequestNavigate("hasil")
        pnlGreeting.Controls.Add(_btnLihatHasil)
        AddHandler pnlGreeting.Resize, Sub() LayoutGreetingHeader()
        LayoutGreetingHeader()
    End Sub

    Private Sub LayoutGreetingHeader()
        If pnlGreeting Is Nothing OrElse _btnLihatHasil Is Nothing OrElse pnlGreeting.ClientSize.Width <= 0 Then Return
        Dim gap As Integer = RoundedHelper.Px(Me, 12)
        FormHelper.LayoutPageHeader(pnlGreeting, lblGreeting, lblGreetSub, _btnLihatHasil.Width + gap)
        _btnLihatHasil.Location = New Point(pnlGreeting.ClientSize.Width - _btnLihatHasil.Width, Math.Max(0, (pnlGreeting.ClientSize.Height - _btnLihatHasil.Height) \ 2))
        FormHelper.SyncStatCardContainerHeight(tblStats, tblMain, 0)
        GridHelper.FitColumnsWithoutHorizontalScroll(gridPengampuan, _colMinWidths)
    End Sub

    Private ReadOnly _colMinWidths As New Dictionary(Of String, Integer) From {
        {"colMatkul", 180},
        {"colKelas", 68},
        {"colResponden", 88},
        {"colSkor", 112},
        {"colStatus", 128},
        {"colAksi", 106}
    }

    Private Sub SetupGridColumns()
        gridPengampuan.Columns.Clear()
        gridPengampuan.Columns.Add("colMatkul", "MATA KULIAH & KODE")
        gridPengampuan.Columns.Add("colKelas", "KELAS")
        gridPengampuan.Columns.Add("colResponden", "RESPONDEN")
        gridPengampuan.Columns.Add("colSkor", "SKOR & PREDIKAT")
        gridPengampuan.Columns.Add("colStatus", "STATUS")
        gridPengampuan.Columns.Add("colAksi", "AKSI")

        gridPengampuan.Columns("colMatkul").FillWeight = 30
        gridPengampuan.Columns("colKelas").FillWeight = 11
        gridPengampuan.Columns("colResponden").FillWeight = 15
        gridPengampuan.Columns("colSkor").FillWeight = 16
        gridPengampuan.Columns("colStatus").FillWeight = 15
        gridPengampuan.Columns("colAksi").FillWeight = 13

        gridPengampuan.Columns("colKelas").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        gridPengampuan.Columns("colResponden").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        gridPengampuan.Columns("colStatus").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        gridPengampuan.Columns("colAksi").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

        GridHelper.StyleModernAccountGrid(gridPengampuan)
        GridHelper.AttachTwoLineCell(gridPengampuan, "colMatkul", "colSkor")
        GridHelper.AttachDotStatusPills(gridPengampuan, "colStatus")
        GridHelper.AttachPillActionButton(gridPengampuan, "colAksi")
        GridHelper.FitColumnsWithoutHorizontalScroll(gridPengampuan, _colMinWidths)
    End Sub

#End Region

#Region "Siklus halaman"

    Public Overrides ReadOnly Property PageTitle As String
        Get
            Return "Dasbor Dosen"
        End Get
    End Property

    Public Overrides ReadOnly Property PageSubtitle As String
        Get
            Return "Ringkasan kegiatan mengajar dan progres hasil evaluasi EDOM"
        End Get
    End Property

    Public Overrides Sub OnPageShown()
        LoadData()
    End Sub

#End Region

#Region "Muat Data"

    Private Function GetCurrentDosenId() As Long
        If AppSession.CurrentUser IsNot Nothing AndAlso AppSession.CurrentUser.DosenId.HasValue AndAlso AppSession.CurrentUser.DosenId.Value > 0 Then
            Return AppSession.CurrentUser.DosenId.Value
        ElseIf AppSession.ProfilId > 0 AndAlso AppSession.Role = UserRole.Dosen Then
            Return AppSession.ProfilId
        End If
        Return 0L
    End Function

    Private Sub LoadData()
        AppSession.RefreshAcademicPeriod()
        lblGreeting.Text = "Selamat Datang, " & If(String.IsNullOrWhiteSpace(AppSession.UserName), "Dosen", AppSession.UserName)
        LayoutGreetingHeader()

        Dim dosenId As Long = GetCurrentDosenId()
        Dim stats = DashboardDosenController.GetDashboardStats(dosenId)
        _pengampuanList = DashboardDosenController.GetDaftarPengampuan(dosenId)

        ' 1. Kartu Statistik Utama
        statMatkul.Value = _pengampuanList.Count.ToString("N0") & " Kelas"
        statMatkul.Subtitle = "Total kelas yang diampu pada periode aktif"

        Dim mahasiswaSelesai As Integer = _pengampuanList.Sum(Function(x) If(x.JumlahPeserta > 0 AndAlso x.JumlahResponden >= x.JumlahPeserta, x.JumlahPeserta, x.JumlahResponden))
        Dim totalMahasiswa As Integer = _pengampuanList.Sum(Function(x) x.JumlahPeserta)
        statResponden.Caption = "MAHASISWA SELESAI"
        statResponden.Value = mahasiswaSelesai.ToString("N0") & " Mhs"
        statResponden.Subtitle = String.Format("{0} mahasiswa selesai mengisi dari {1} mahasiswa",
                                               mahasiswaSelesai, totalMahasiswa)

        Dim pengampuanSelesai As Integer = _pengampuanList.Where(
            Function(x) x.JumlahPeserta > 0 AndAlso x.JumlahResponden >= x.JumlahPeserta
        ).Count()
        statSkor.Caption = "PENGAMPUAN EDOM SELESAI"
        statSkor.Value = pengampuanSelesai.ToString("N0") & " Pengampuan"
        statSkor.Subtitle = String.Format("{0} pengampuan selesai dari {1} pengampuan",
                                          pengampuanSelesai, _pengampuanList.Count)

        ' 2. Bar Partisipasi Responden
        Dim responden As Integer = stats.TotalResponden
        Dim belum As Integer = Math.Max(0, stats.TotalMahasiswaPeserta - stats.TotalResponden)

        barProgress.SetSegments(
            New SegmentItem("Sudah Mengisi", responden, AppTheme.Success),
            New SegmentItem("Belum Mengisi", belum, AppTheme.Danger)
        )
        hdrProgress.SideText = String.Format("{0} mahasiswa selesai dari {1} peserta",
                                             responden, responden + belum)

        ' 3. Daftar Pengampuan Kelas
        _currentPage = 1
        RenderCurrentPage()
    End Sub

    Private Sub RenderCurrentPage()
        Dim totalItems As Integer = _pengampuanList.Count
        Dim totalPages As Integer = Math.Max(1, CInt(Math.Ceiling(totalItems / CDbl(PageSize))))
        If _currentPage > totalPages Then _currentPage = totalPages

        Dim slice = _pengampuanList.Skip((_currentPage - 1) * PageSize).Take(PageSize).ToList()

        gridPengampuan.Rows.Clear()
        For Each p In slice
            Dim skorCell As String
            If Not p.IsDikonfirmasi Then
                skorCell = "-|Menunggu publikasi"
            ElseIf p.NilaiFuzzy.HasValue AndAlso p.NilaiFuzzy.Value > 0 Then
                skorCell = p.NilaiFuzzy.Value.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture) & "|" & p.Predikat
            ElseIf p.SkorRataRata > 0 Then
                skorCell = p.SkorRataRata.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture) & "|" & p.Predikat
            Else
                skorCell = "-|Belum Ada Nilai"
            End If
            Dim respCell As String = String.Format("{0} / {1}", p.JumlahResponden, p.JumlahPeserta)
            Dim statusCell As String = If(p.IsDikonfirmasi, "Dipublikasi", "Menunggu Publikasi")

            Dim rowIdx = gridPengampuan.Rows.Add(
                p.MataKuliah & "|" & If(String.IsNullOrWhiteSpace(p.KodeMataKuliah), "-", p.KodeMataKuliah),
                p.Kelas,
                respCell,
                skorCell,
                statusCell,
                "Lihat Detail ›"
            )
            gridPengampuan.Rows(rowIdx).Tag = p
        Next

        gridPengampuan.ClearSelection()
        paginationBar.UpdateState(_currentPage, PageSize, totalItems, "kelas")
    End Sub

#End Region

#Region "Event Handlers"

    Private Sub paginationBar_PageChanged(newPage As Integer) Handles paginationBar.PageChanged
        _currentPage = newPage
        RenderCurrentPage()
    End Sub

    Private Sub gridPengampuan_CellMouseClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles gridPengampuan.CellMouseClick
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 OrElse e.Button <> MouseButtons.Left Then Return
        If gridPengampuan.Columns(e.ColumnIndex).Name = "colAksi" Then
            Dim item = TryCast(gridPengampuan.Rows(e.RowIndex).Tag, DosenPengampuanItemModel)
            If item IsNot Nothing Then RequestNavigate("hasil", item.PengampuanId)
        End If
    End Sub

    Private Sub gridPengampuan_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles gridPengampuan.CellDoubleClick
        If e.RowIndex < 0 Then Return
        Dim item = TryCast(gridPengampuan.Rows(e.RowIndex).Tag, DosenPengampuanItemModel)
        If item IsNot Nothing Then RequestNavigate("hasil", item.PengampuanId)
    End Sub

    Private Sub gridPengampuan_CellMouseMove(sender As Object, e As DataGridViewCellMouseEventArgs) Handles gridPengampuan.CellMouseMove
        If e.RowIndex >= 0 AndAlso e.ColumnIndex >= 0 AndAlso gridPengampuan.Columns(e.ColumnIndex).Name = "colAksi" Then
            gridPengampuan.Cursor = Cursors.Hand
        Else
            gridPengampuan.Cursor = Cursors.Default
        End If
    End Sub

    Private Sub statMatkul_Click(sender As Object, e As EventArgs) Handles statMatkul.Click
        RequestNavigate("hasil")
    End Sub

    Private Sub statResponden_Click(sender As Object, e As EventArgs) Handles statResponden.Click
        RequestNavigate("hasil")
    End Sub

    Private Sub statSkor_Click(sender As Object, e As EventArgs) Handles statSkor.Click
        RequestNavigate("hasil")
    End Sub

    Private Sub hdrList_SideClick(sender As Object, e As EventArgs) Handles hdrList.SideClick
        RequestNavigate("hasil")
    End Sub

#End Region

End Class
