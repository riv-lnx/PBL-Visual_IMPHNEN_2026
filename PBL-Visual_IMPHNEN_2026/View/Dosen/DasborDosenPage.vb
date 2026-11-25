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
        lblGreeting.Text = "Selamat Datang, " & If(String.IsNullOrWhiteSpace(AppSession.UserName), "Dosen", AppSession.UserName)
        lblPeriodePill.Text = "Tahun Ajaran: " & If(String.IsNullOrWhiteSpace(AppSession.AcademicPeriod), "Belum Aktif", AppSession.AcademicPeriod)

        Dim dosenId As Long = GetCurrentDosenId()
        Dim stats = DashboardDosenController.GetDashboardStats(dosenId)

        ' 1. Kartu Statistik Utama
        statMatkul.Value = stats.TotalMataKuliah.ToString("N0") & " Kelas"
        statResponden.Value = stats.TotalResponden.ToString("N0") & " / " & stats.TotalMahasiswaPeserta.ToString("N0")
        statSkor.Value = If(stats.SkorRataRata > 0, stats.SkorRataRata.ToString("0.00") & " / 5.0", "-")

        ' 2. Bar Partisipasi Responden
        Dim responden As Integer = stats.TotalResponden
        Dim belum As Integer = Math.Max(0, stats.TotalMahasiswaPeserta - stats.TotalResponden)

        barProgress.SetSegments(
            New SegmentItem("Sudah Mengisi", responden, AppTheme.Success),
            New SegmentItem("Belum Mengisi", belum, AppTheme.Danger)
        )
        Dim predikatText As String = If(stats.SkorRataRata > 0, DashboardDosenController.TentukanPredikat(stats.SkorRataRata), "Belum Ada Nilai")
        hdrProgress.SideText = String.Format("{0:0.#}% partisipasi terkumpul  •  Predikat: {1}", stats.PersenResponden, predikatText)

        ' 3. Daftar Pengampuan Kelas
        _pengampuanList = DashboardDosenController.GetDaftarPengampuan(dosenId)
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
            Dim skorCell As String = If(p.SkorRataRata > 0, p.SkorRataRata.ToString("0.00") & " / 5.00", "- / 5.00") & "|" & p.Predikat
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
