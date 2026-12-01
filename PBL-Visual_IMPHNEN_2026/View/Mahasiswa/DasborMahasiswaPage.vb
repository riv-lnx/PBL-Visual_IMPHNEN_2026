''' <summary>
''' Dasbor Mahasiswa modern: banner sapaan + tombol cepat Isi EDOM + periode aktif,
''' 3 KPI status pengisian, progres bar, dan tabel prioritas dosen yang perlu dievaluasi
''' (tugas belum diisi & draft tampil paling atas dengan tombol aksi pill langsung).
''' </summary>
Public Class DasborMahasiswaPage

    Private _tugasList As New List(Of TugasEvaluasiModel)()
    Private _currentPage As Integer = 1
    Private Const PageSize As Integer = 5

    Public Sub New()
        InitializeComponent()
        SetupGridColumns()
    End Sub

    Private Sub SetupGridColumns()
        gridTugas.Columns.Clear()
        gridTugas.Columns.Add("colDosenMatkul", "DOSEN & MATA KULIAH")
        gridTugas.Columns.Add("colKodeKelas", "KODE & KELAS")
        gridTugas.Columns.Add("colStatus", "STATUS")
        gridTugas.Columns.Add("colAksi", "AKSI")

        gridTugas.Columns("colDosenMatkul").FillWeight = 46
        gridTugas.Columns("colKodeKelas").FillWeight = 22
        gridTugas.Columns("colStatus").FillWeight = 16
        gridTugas.Columns("colAksi").FillWeight = 16

        gridTugas.Columns("colStatus").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        gridTugas.Columns("colAksi").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

        GridHelper.StyleModernAccountGrid(gridTugas)
        gridTugas.RowTemplate.Height = RoundedHelper.Px(gridTugas, 52)
        GridHelper.AttachTwoLineCell(gridTugas, "colDosenMatkul", "colKodeKelas")
        GridHelper.AttachDotStatusPills(gridTugas, "colStatus")
        GridHelper.AttachPillActionButton(gridTugas, "colAksi")
    End Sub

    Public Overrides ReadOnly Property PageTitle As String
        Get
            Return "Dasbor"
        End Get
    End Property

    Public Overrides ReadOnly Property PageSubtitle As String
        Get
            Return "Selamat datang, " & AppSession.UserName
        End Get
    End Property

    Public Overrides Sub OnPageShown()
        LoadData()
    End Sub

    Private Sub LoadData()
        AppSession.RefreshAcademicPeriod()
        lblGreeting.Text = "Selamat Datang, " & If(String.IsNullOrWhiteSpace(AppSession.UserName), "Mahasiswa", AppSession.UserName)
        ' Periode aktif sudah tampil di Top Navbar, jadi sembunyikan badge duplikat agar hero lebih bersih bergaya web
        cardPeriodeBadge.Visible = False
        LayoutGreetingHeader()

        Dim tugasRaw As List(Of TugasEvaluasiModel) = DashboardMahasiswaController.GetTugas()
        Dim selesai As Integer = tugasRaw.Where(Function(t) t.Status = "selesai").Count()
        Dim belum As Integer = tugasRaw.Count - selesai

        statBelum.Value = belum.ToString("N0")
        statDraft.Value = tugasRaw.Count.ToString("N0")
        statSelesai.Value = selesai.ToString("N0")

        ' Perbarui teks tombol CTA di kanan atas
        If belum > 0 Then
            btnIsiSekarang.Text = "Isi EDOM (" & belum & " Sisa)"
            btnIsiSekarang.BackColor = AppTheme.Primary
        ElseIf tugasRaw.Count > 0 Then
            btnIsiSekarang.Text = "Semua Selesai ✓"
            btnIsiSekarang.BackColor = AppTheme.Success
        Else
            btnIsiSekarang.Text = "Isi EDOM"
            btnIsiSekarang.BackColor = AppTheme.Primary
        End If
        btnIsiSekarang.Width = 184
        LayoutGreetingHeader()

        barProgress.SetSegments(
            New SegmentItem("Selesai", selesai, AppTheme.Success),
            New SegmentItem("Belum Diisi", belum, AppTheme.Danger)
        )
        hdrProgress.SideText = String.Format("{0} dari {1} dosen selesai dievaluasi", selesai, tugasRaw.Count)

        ' Prioritaskan tugas yang belum diisi (0) -> selesai (1)
        _tugasList = tugasRaw.OrderBy(Function(t) If(t.Status = "selesai", 1, 0)).ThenBy(Function(t) t.NamaDosen).ToList()
        _currentPage = 1
        RenderCurrentPage()
    End Sub

    Private Sub LayoutGreetingHeader()
        If pnlGreeting Is Nothing OrElse btnIsiSekarang Is Nothing OrElse cardPeriodeBadge Is Nothing OrElse pnlGreeting.ClientSize.Width <= 0 Then Return
        Dim w As Integer = pnlGreeting.ClientSize.Width
        Dim gap As Integer = 10
        btnIsiSekarang.Location = New Point(w - btnIsiSekarang.Width, 8)
        If cardPeriodeBadge.Visible Then
            cardPeriodeBadge.Location = New Point(btnIsiSekarang.Left - gap - cardPeriodeBadge.Width, 8)
        End If
    End Sub

    Private Sub pnlGreeting_Resize(sender As Object, e As EventArgs) Handles pnlGreeting.Resize
        LayoutGreetingHeader()
    End Sub

    Private Sub RenderCurrentPage()
        Dim totalItems As Integer = _tugasList.Count
        Dim totalPages As Integer = Math.Max(1, CInt(Math.Ceiling(totalItems / CDbl(PageSize))))
        If _currentPage > totalPages Then _currentPage = totalPages

        Dim slice = _tugasList.Skip((_currentPage - 1) * PageSize).Take(PageSize).ToList()

        gridTugas.Rows.Clear()
        For Each t In slice
            Dim aksiText As String = If(t.Status = "selesai", "Lihat Detail ›", "Isi EDOM ›")
            Dim rowIdx = gridTugas.Rows.Add(
                t.NamaDosen & "|" & t.MataKuliah,
                If(String.IsNullOrWhiteSpace(t.KodeMataKuliah), "-", t.KodeMataKuliah) & "|Kelas " & t.Kelas,
                t.StatusText,
                aksiText
            )
            gridTugas.Rows(rowIdx).Tag = t
        Next

        gridTugas.ClearSelection()
        paginationBar.UpdateState(_currentPage, PageSize, totalItems, "dosen")
    End Sub

    Private Sub paginationBar_PageChanged(newPage As Integer) Handles paginationBar.PageChanged
        _currentPage = newPage
        RenderCurrentPage()
    End Sub

    Private Sub gridTugas_CellMouseClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles gridTugas.CellMouseClick
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 OrElse e.Button <> MouseButtons.Left Then Return
        If gridTugas.Columns(e.ColumnIndex).Name = "colAksi" Then
            Dim item = TryCast(gridTugas.Rows(e.RowIndex).Tag, TugasEvaluasiModel)
            If item IsNot Nothing Then RequestNavigate("isi", item.PengampuanId)
        End If
    End Sub

    Private Sub gridTugas_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles gridTugas.CellDoubleClick
        If e.RowIndex < 0 Then Return
        Dim item = TryCast(gridTugas.Rows(e.RowIndex).Tag, TugasEvaluasiModel)
        If item IsNot Nothing Then RequestNavigate("isi", item.PengampuanId)
    End Sub

    Private Sub gridTugas_CellMouseMove(sender As Object, e As DataGridViewCellMouseEventArgs) Handles gridTugas.CellMouseMove
        If e.RowIndex >= 0 AndAlso e.ColumnIndex >= 0 AndAlso gridTugas.Columns(e.ColumnIndex).Name = "colAksi" Then
            gridTugas.Cursor = Cursors.Hand
        Else
            gridTugas.Cursor = Cursors.Default
        End If
    End Sub

    Private Sub BukaTugasPrioritas()
        Dim pertama As TugasEvaluasiModel = _tugasList.FirstOrDefault(Function(t) t.Status <> "selesai")
        If pertama IsNot Nothing Then
            RequestNavigate("isi", pertama.PengampuanId)
        Else
            RequestNavigate("isi")
        End If
    End Sub

    Private Sub btnIsiSekarang_Click(sender As Object, e As EventArgs) Handles btnIsiSekarang.Click
        BukaTugasPrioritas()
    End Sub

    Private Sub statBelum_Click(sender As Object, e As EventArgs) Handles statBelum.Click
        BukaTugasPrioritas()
    End Sub

    Private Sub statDraft_Click(sender As Object, e As EventArgs) Handles statDraft.Click
        RequestNavigate("isi")
    End Sub

    Private Sub statSelesai_Click(sender As Object, e As EventArgs) Handles statSelesai.Click
        RequestNavigate("riwayat")
    End Sub

    Private Sub hdrList_SideClick(sender As Object, e As EventArgs) Handles hdrList.SideClick
        RequestNavigate("isi")
    End Sub

End Class
