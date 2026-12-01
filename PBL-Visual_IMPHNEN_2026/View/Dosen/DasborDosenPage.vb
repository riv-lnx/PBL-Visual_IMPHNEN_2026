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
        _btnLihatHasil.Location = New Point(pnlGreeting.ClientSize.Width - _btnLihatHasil.Width, 8)
    End Sub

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
        gridPengampuan.Columns("colResponden").FillWeight = 16
        gridPengampuan.Columns("colSkor").FillWeight = 16
        gridPengampuan.Columns("colStatus").FillWeight = 14
        gridPengampuan.Columns("colAksi").FillWeight = 13

        gridPengampuan.Columns("colKelas").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        gridPengampuan.Columns("colResponden").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        gridPengampuan.Columns("colStatus").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        gridPengampuan.Columns("colAksi").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

        GridHelper.StyleModernAccountGrid(gridPengampuan)
        gridPengampuan.RowTemplate.Height = RoundedHelper.Px(gridPengampuan, 52)
        GridHelper.AttachTwoLineCell(gridPengampuan, "colMatkul", "colSkor")
        GridHelper.AttachDotStatusPills(gridPengampuan, "colStatus")
        GridHelper.AttachPillActionButton(gridPengampuan, "colAksi")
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
        ElseIf AppSession.ProfilId > 0 Then
            Return AppSession.ProfilId
        Else
            Try
                Dim dt = DosenModel.GetAll("")
                If dt.Rows.Count > 0 Then
                    Return Convert.ToInt64(dt.Rows(0)("dosen_id"))
                End If
            Catch
            End Try
            Return 1
        End If
    End Function

    Private Sub LoadData()
        AppSession.RefreshAcademicPeriod()
        lblGreeting.Text = "Selamat Datang, " & If(String.IsNullOrWhiteSpace(AppSession.UserName), "Dosen", AppSession.UserName)
        LayoutGreetingHeader()

        Dim dosenId As Long = GetCurrentDosenId()
        Dim stats = DashboardDosenController.GetDashboardStats(dosenId)
        _pengampuanList = DashboardDosenController.GetDaftarPengampuan(dosenId)

        ' 1. Kartu Statistik Utama (nilai resmi hanya dari kelas yang sudah diverifikasi Admin)
        statMatkul.Value = _pengampuanList.Count.ToString("N0") & " Kelas"
        statResponden.Value = stats.TotalResponden.ToString("N0") & " / " & stats.TotalMahasiswaPeserta.ToString("N0")

        Dim kelasTerverifikasi = _pengampuanList.Where(Function(x) x.IsDikonfirmasi AndAlso x.JumlahResponden > 0).ToList()
        Dim kelasFuzzy = kelasTerverifikasi.Where(Function(x) x.NilaiFuzzy.HasValue AndAlso x.NilaiFuzzy.Value > 0).ToList()
        Dim respFuzzy As Integer = kelasFuzzy.Sum(Function(x) x.JumlahResponden)
        Dim predikatText As String = "Belum Ada Nilai"

        If respFuzzy > 0 Then
            Dim rataFuzzy As Double = Math.Round(kelasFuzzy.Sum(Function(x) x.NilaiFuzzy.Value * x.JumlahResponden) / respFuzzy, 2)
            statSkor.Value = rataFuzzy.ToString("0.00") & "%"
            predikatText = If(kelasFuzzy.Count = 1 AndAlso Not String.IsNullOrWhiteSpace(kelasFuzzy(0).KategoriFuzzy),
                              kelasFuzzy(0).KategoriFuzzy,
                              FuzzyEngine.KategoriDariSkor100(rataFuzzy))
        ElseIf kelasTerverifikasi.Count > 0 Then
            Dim respVerif As Integer = kelasTerverifikasi.Sum(Function(x) x.JumlahResponden)
            Dim rataSkala5 As Double = Math.Round(kelasTerverifikasi.Sum(Function(x) x.SkorRataRata * x.JumlahResponden) / respVerif, 2)
            statSkor.Value = Math.Round(rataSkala5 * 20.0, 2).ToString("0.##") & "%"
            predikatText = DashboardDosenController.TentukanPredikat(rataSkala5)
        Else
            statSkor.Value = "-"
            predikatText = If(stats.TotalResponden > 0, "Menunggu Verifikasi Admin", "Belum Ada Nilai")
        End If

        ' 2. Bar Partisipasi Responden
        Dim responden As Integer = stats.TotalResponden
        Dim belum As Integer = Math.Max(0, stats.TotalMahasiswaPeserta - stats.TotalResponden)

        barProgress.SetSegments(
            New SegmentItem("Sudah Mengisi", responden, AppTheme.Success),
            New SegmentItem("Belum Mengisi", belum, AppTheme.Danger)
        )
        hdrProgress.SideText = String.Format("{0:0.#}% partisipasi terkumpul  •  Predikat: {1}", stats.PersenResponden, predikatText)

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
                skorCell = "-|Menunggu verifikasi"
            ElseIf p.NilaiFuzzy.HasValue AndAlso p.NilaiFuzzy.Value > 0 Then
                skorCell = p.NilaiFuzzy.Value.ToString("0.00") & "%|" & p.Predikat
            ElseIf p.SkorRataRata > 0 Then
                skorCell = Math.Round(p.SkorRataRata * 20.0, 2).ToString("0.##") & "%|" & p.Predikat
            Else
                skorCell = "-|Belum Ada Nilai"
            End If
            Dim respCell As String = String.Format("{0} / {1} ({2:0.#}%)", p.JumlahResponden, p.JumlahPeserta, p.PersenTerisi)
            Dim statusCell As String = If(p.IsDikonfirmasi, "Terkirim", "Menunggu")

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
