''' <summary>
''' Halaman Instrumen EDOM (Mode Baca / Read-Only) bergaya modern seragam:
''' Menampilkan 4 tab pilar kompetensi dengan jumlah butir dinamis, font nyaman dibaca (10pt),
''' tinggi baris & jumlah baris per halaman yang menyesuaikan tinggi frame secara proporsional,
''' serta keterangan skala penilaian baku. CRUD dinonaktifkan untuk menjaga konsistensi logika fuzzy.
''' </summary>
Public Class InstrumenEdomPage

    Private Class InstrumenRowItem
        Public Property Nomor As Integer
        Public Property Kompetensi As String
        Public Property Kode As String
        Public Property Pertanyaan As String
    End Class

    Private _instrumenCache As New List(Of KompetensiEdomDetailModel)()
    Private _allRows As New List(Of InstrumenRowItem)()
    Private _filteredRows As New List(Of InstrumenRowItem)()
    Private _activeFilterIndex As Integer = 0 ' 0 = Semua, 1..4 = Kompetensi
    Private _currentPage As Integer = 1
    Private _pageSize As Integer = 9

#Region "Konstruktor & Inisialisasi"

    Public Sub New()
        InitializeComponent()
        SetupGridColumns()
        UpdateTabButtonStyles()
    End Sub

    Private Sub SetupGridColumns()
        gridInstrumen.Columns.Clear()
        gridInstrumen.Columns.Add("colNo", "NO")
        gridInstrumen.Columns.Add("colKompetensi", "KOMPETENSI")
        gridInstrumen.Columns.Add("colKode", "KODE")
        gridInstrumen.Columns.Add("colTeks", "PERNYATAAN / INDIKATOR EVALUASI")

        gridInstrumen.Columns("colNo").FillWeight = 7
        gridInstrumen.Columns("colKompetensi").FillWeight = 22
        gridInstrumen.Columns("colKode").FillWeight = 10
        gridInstrumen.Columns("colTeks").FillWeight = 61

        gridInstrumen.Columns("colNo").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        gridInstrumen.Columns("colNo").DefaultCellStyle.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        gridInstrumen.Columns("colNo").DefaultCellStyle.ForeColor = AppTheme.TextSecondary

        gridInstrumen.Columns("colKompetensi").DefaultCellStyle.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        gridInstrumen.Columns("colKompetensi").DefaultCellStyle.ForeColor = AppTheme.Dark

        gridInstrumen.Columns("colKode").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        gridInstrumen.Columns("colKode").DefaultCellStyle.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        gridInstrumen.Columns("colKode").DefaultCellStyle.ForeColor = AppTheme.Primary

        gridInstrumen.Columns("colTeks").DefaultCellStyle.Font = New Font("Segoe UI", 10.0F, FontStyle.Regular)
        gridInstrumen.Columns("colTeks").DefaultCellStyle.ForeColor = AppTheme.TextDark
        gridInstrumen.Columns("colTeks").DefaultCellStyle.Padding = New Padding(12, 10, 14, 10)

        GridHelper.StyleModernAccountGrid(gridInstrumen)
        gridInstrumen.Columns("colTeks").DefaultCellStyle.WrapMode = DataGridViewTriState.True
        gridInstrumen.ColumnHeadersHeight = RoundedHelper.Px(gridInstrumen, 44)
        gridInstrumen.RowTemplate.Height = RoundedHelper.Px(gridInstrumen, 58)
        gridInstrumen.RowTemplate.MinimumHeight = RoundedHelper.Px(gridInstrumen, 54)
        gridInstrumen.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None
    End Sub

#End Region

#Region "Siklus halaman"

    Public Overrides ReadOnly Property PageTitle As String
        Get
            Return "Instrumen EDOM"
        End Get
    End Property

    Public Overrides ReadOnly Property PageSubtitle As String
        Get
            Return "Daftar butir indikator penilaian kompetensi dosen (baku / mode baca)"
        End Get
    End Property

    Public Overrides Sub OnPageShown()
        LoadData(resetPage:=True)
    End Sub

#End Region

#Region "Muat Data & Penyesuaian Proporsi Frame"

    Private Sub LoadData(Optional resetPage As Boolean = True)
        _instrumenCache = InstrumenEdomController.GetInstrumen()
        UpdateTabCounts()
        ApplyFilter(resetPage)
    End Sub

    Private Sub UpdateTabCounts()
        Dim totalAll As Integer = _instrumenCache.Sum(Function(k) k.Butir.Count)
        btnTabSemua.Text = String.Format("Semua ({0})", totalAll)

        Dim tabButtons() As RoundedButton = {btnTabPedagogik, btnTabProfesional, btnTabKepribadian, btnTabSosial}
        Dim defaultNames() As String = {"Pedagogik", "Profesional", "Kepribadian", "Sosial"}

        For i As Integer = 0 To tabButtons.Length - 1
            If i < _instrumenCache.Count Then
                Dim shortName As String = _instrumenCache(i).Nama.Replace("Kompetensi ", "").Trim()
                tabButtons(i).Text = String.Format("{0} ({1})", shortName, _instrumenCache(i).Butir.Count)
            Else
                tabButtons(i).Text = String.Format("{0} (0)", defaultNames(i))
            End If
        Next
    End Sub

    Private Sub ApplyFilter(Optional resetPage As Boolean = True)
        Dim kw As String = txtCari.Text.Trim().ToLowerInvariant()
        _allRows.Clear()

        For kIdx As Integer = 0 To _instrumenCache.Count - 1
            If _activeFilterIndex > 0 AndAlso (_activeFilterIndex - 1) <> kIdx Then Continue For
            Dim komp = _instrumenCache(kIdx)
            For Each b In komp.Butir
                _allRows.Add(New InstrumenRowItem With {
                    .Nomor = b.Nomor,
                    .Kompetensi = komp.Nama.Replace("Kompetensi ", "").Trim(),
                    .Kode = "B" & b.Id.ToString("D2"),
                    .Pertanyaan = b.Pertanyaan
                })
            Next
        Next

        If String.IsNullOrEmpty(kw) Then
            _filteredRows = _allRows.ToList()
        Else
            _filteredRows = _allRows.Where(Function(r) r.Pertanyaan.ToLowerInvariant().Contains(kw) OrElse
                                                       r.Kode.ToLowerInvariant().Contains(kw) OrElse
                                                       r.Kompetensi.ToLowerInvariant().Contains(kw)).ToList()
        End If

        If resetPage Then _currentPage = 1
        RecalculateAdaptivePageSize()
        RenderCurrentPage()
    End Sub

    ''' <summary>
    ''' Menyesuaikan jumlah baris per halaman dan tinggi baris secara adaptif terhadap tinggi grid
    ''' agar tidak ada ruang kosong berlebih di bawah tabel sekaligus teks tetap besar dan nyaman dibaca.
    ''' </summary>
    Private Sub RecalculateAdaptivePageSize()
        Dim availH As Integer = gridInstrumen.ClientSize.Height - gridInstrumen.ColumnHeadersHeight - 4
        If availH <= 100 Then Return

        Dim targetRowH As Integer = RoundedHelper.Px(gridInstrumen, 60)
        Dim fitRows As Integer = Math.Max(5, availH \ targetRowH)

        ' Jika sedang melihat 1 kompetensi tertentu (4 s.d. 9 butir), tampilkan seluruh butirnya langsung dalam 1 halaman agar nyaman
        If _activeFilterIndex > 0 AndAlso _filteredRows.Count > 0 AndAlso _filteredRows.Count <= 10 Then
            _pageSize = _filteredRows.Count
        Else
            _pageSize = fitRows
        End If
    End Sub

    Private Sub RenderCurrentPage()
        Dim totalItems As Integer = _filteredRows.Count
        Dim totalPages As Integer = Math.Max(1, CInt(Math.Ceiling(totalItems / CDbl(Math.Max(1, _pageSize)))))
        If _currentPage > totalPages Then _currentPage = totalPages

        Dim slice = _filteredRows.Skip((_currentPage - 1) * _pageSize).Take(_pageSize).ToList()

        ' Hitung tinggi baris proporsional agar mengisi frame dengan rapi (tidak renggang berlebihan atau sempit)
        Dim availH As Integer = gridInstrumen.ClientSize.Height - gridInstrumen.ColumnHeadersHeight - 4
        Dim minRowH As Integer = RoundedHelper.Px(gridInstrumen, 56)
        Dim maxRowH As Integer = RoundedHelper.Px(gridInstrumen, 86)
        Dim computedRowH As Integer = minRowH
        If slice.Count > 0 AndAlso availH > 100 Then
            computedRowH = Math.Max(minRowH, Math.Min(maxRowH, availH \ slice.Count))
        End If

        gridInstrumen.SuspendLayout()
        gridInstrumen.Rows.Clear()
        For Each item In slice
            Dim idx As Integer = gridInstrumen.Rows.Add(item.Nomor.ToString(), item.Kompetensi, item.Kode, item.Pertanyaan)
            Dim row = gridInstrumen.Rows(idx)
            Dim prefH As Integer = row.GetPreferredHeight(idx, DataGridViewAutoSizeRowMode.AllCells, True)
            row.Height = Math.Max(computedRowH, prefH + 10)
        Next
        gridInstrumen.ResumeLayout()

        gridInstrumen.ClearSelection()
        paginationBar.UpdateState(_currentPage, _pageSize, totalItems, "butir indikator")
    End Sub

    Private Sub UpdateTabButtonStyles()
        Dim tabs() As RoundedButton = {btnTabSemua, btnTabPedagogik, btnTabProfesional, btnTabKepribadian, btnTabSosial}
        For i As Integer = 0 To tabs.Length - 1
            Dim isActive As Boolean = (i = _activeFilterIndex)
            tabs(i).BackColor = If(isActive, AppTheme.Primary, Color.White)
            tabs(i).ForeColor = If(isActive, Color.White, Color.FromArgb(71, 85, 105))
            tabs(i).BorderThickness = If(isActive, 0, 1)
        Next
    End Sub

#End Region

#Region "Event Handlers"

    Private Sub TabButton_Click(sender As Object, e As EventArgs) Handles btnTabSemua.Click, btnTabPedagogik.Click, btnTabProfesional.Click, btnTabKepribadian.Click, btnTabSosial.Click
        If sender Is btnTabSemua Then
            _activeFilterIndex = 0
        ElseIf sender Is btnTabPedagogik Then
            _activeFilterIndex = 1
        ElseIf sender Is btnTabProfesional Then
            _activeFilterIndex = 2
        ElseIf sender Is btnTabKepribadian Then
            _activeFilterIndex = 3
        Else
            _activeFilterIndex = 4
        End If
        UpdateTabButtonStyles()
        ApplyFilter(resetPage:=True)
    End Sub

    Private Sub gridInstrumen_Resize(sender As Object, e As EventArgs) Handles gridInstrumen.Resize
        If _filteredRows.Count = 0 Then Return
        RecalculateAdaptivePageSize()
        RenderCurrentPage()
    End Sub

    Private Sub paginationBar_PageChanged(newPage As Integer) Handles paginationBar.PageChanged
        _currentPage = newPage
        RenderCurrentPage()
    End Sub

    Private Sub txtCari_TextChanged(sender As Object, e As EventArgs) Handles txtCari.TextChanged
        ApplyFilter(resetPage:=True)
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        txtCari.Text = ""
        _activeFilterIndex = 0
        UpdateTabButtonStyles()
        LoadData(resetPage:=True)
    End Sub

#End Region

End Class
