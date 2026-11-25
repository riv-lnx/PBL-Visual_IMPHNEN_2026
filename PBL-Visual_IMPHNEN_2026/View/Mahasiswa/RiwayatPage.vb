''' <summary>
''' Riwayat evaluasi yang sudah dikirim mahasiswa (semua periode akademik)
''' dengan desain modern seragam: 2 KPI StatCard, card putih terpadu,
''' pencarian modern, tabel 2 baris dengan status dot-pill, dan paginasi.
''' </summary>
Public Class RiwayatPage

    Private _allData As New List(Of RiwayatEvaluasiModel)()
    Private _filteredData As New List(Of RiwayatEvaluasiModel)()

    Private _currentPage As Integer = 1
    Private Const PageSize As Integer = 10

    Public Sub New()
        InitializeComponent()
        SetupGridColumns()
    End Sub

    Private Sub SetupGridColumns()
        gridRiwayat.Columns.Clear()
        gridRiwayat.Columns.Add("colDosenMatkul", "DOSEN & MATA KULIAH")
        gridRiwayat.Columns.Add("colPeriodeKelas", "PERIODE & KELAS")
        gridRiwayat.Columns.Add("colDikirim", "WAKTU PENGIRIMAN")
        gridRiwayat.Columns.Add("colStatus", "STATUS")

        gridRiwayat.Columns("colDosenMatkul").FillWeight = 38
        gridRiwayat.Columns("colPeriodeKelas").FillWeight = 24
        gridRiwayat.Columns("colDikirim").FillWeight = 22
        gridRiwayat.Columns("colStatus").FillWeight = 16

        gridRiwayat.Columns("colDikirim").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        gridRiwayat.Columns("colStatus").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

        GridHelper.StyleModernAccountGrid(gridRiwayat)
        GridHelper.AttachTwoLineCell(gridRiwayat, "colDosenMatkul", "colPeriodeKelas")
        GridHelper.AttachDotStatusPills(gridRiwayat, "colStatus")
    End Sub

    Public Overrides ReadOnly Property PageTitle As String
        Get
            Return "Riwayat EDOM"
        End Get
    End Property

    Public Overrides ReadOnly Property PageSubtitle As String
        Get
            Return "Daftar evaluasi dosen yang telah berhasil Anda kirimkan"
        End Get
    End Property

    Public Overrides Sub OnPageShown()
        LoadData()
    End Sub

    Private Sub LoadData()
        _allData = RiwayatEdomController.GetRiwayat()

        statTotalRiwayat.Value = _allData.Count.ToString("N0") & " Evaluasi"
        statTotalRiwayat.Subtitle = If(_allData.Count > 0, "Seluruh jawaban tercatat permanen", "Belum ada evaluasi yang dikirim")

        If _allData.Count > 0 Then
            Dim terakhir = _allData(0).DikirimPada
            statStatus.Value = terakhir.ToString("dd MMM yyyy")
            statStatus.Subtitle = "Dikirim pukul " & terakhir.ToString("HH:mm") & " WIB"
        Else
            statStatus.Value = "Belum Ada"
            statStatus.Subtitle = "Silakan isi EDOM pada semester aktif"
        End If

        ApplyFilter(resetPage:=True)
    End Sub

    Private Sub ApplyFilter(Optional resetPage As Boolean = True)
        Dim kw As String = txtCari.Text.Trim().ToLowerInvariant()
        If String.IsNullOrEmpty(kw) Then
            _filteredData = _allData.ToList()
        Else
            _filteredData = _allData.Where(Function(r) r.NamaDosen.ToLowerInvariant().Contains(kw) OrElse
                                                       r.MataKuliah.ToLowerInvariant().Contains(kw) OrElse
                                                       r.Kelas.ToLowerInvariant().Contains(kw) OrElse
                                                       r.TahunAjaran.ToLowerInvariant().Contains(kw) OrElse
                                                       r.Semester.ToLowerInvariant().Contains(kw)).ToList()
        End If

        If resetPage Then _currentPage = 1
        RenderCurrentPage()
    End Sub

    Private Sub RenderCurrentPage()
        Dim totalItems As Integer = _filteredData.Count
        Dim totalPages As Integer = Math.Max(1, CInt(Math.Ceiling(totalItems / CDbl(PageSize))))
        If _currentPage > totalPages Then _currentPage = totalPages

        Dim slice = _filteredData.Skip((_currentPage - 1) * PageSize).Take(PageSize).ToList()

        gridRiwayat.Rows.Clear()
        For Each r As RiwayatEvaluasiModel In slice
            gridRiwayat.Rows.Add(
                r.NamaDosen & "|" & r.MataKuliah,
                r.TahunAjaran & " (" & r.Semester & ")|Kelas " & r.Kelas,
                r.DikirimPada.ToString("dd MMM yyyy, HH:mm"),
                "Selesai"
            )
        Next

        gridRiwayat.ClearSelection()
        paginationBar.UpdateState(_currentPage, PageSize, totalItems, "riwayat")
    End Sub

    Private Sub paginationBar_PageChanged(newPage As Integer) Handles paginationBar.PageChanged
        _currentPage = newPage
        RenderCurrentPage()
    End Sub

    Private Sub txtCari_TextChanged(sender As Object, e As EventArgs) Handles txtCari.TextChanged
        ApplyFilter(resetPage:=True)
    End Sub

    Private Sub btnCari_Click(sender As Object, e As EventArgs) Handles btnCari.Click
        ApplyFilter(resetPage:=True)
    End Sub

End Class
