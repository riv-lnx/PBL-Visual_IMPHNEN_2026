''' <summary>
''' Halaman Hasil EDOM Admin bergaya modern seragam dengan Manajemen Akun:
''' 3 KPI StatCard di atas dan satu card putih terpadu berisi pencarian, filter minimal,
''' tabel 2 baris dengan status dot-pill, tombol Lihat Detail, dan paginasi.
''' </summary>
Public Class HasilEdomAdminPage

    Private _allRingkasan As New List(Of RingkasanDosenHasilEdomModel)()
    Private _filteredRingkasan As New List(Of RingkasanDosenHasilEdomModel)()

    Private _currentPage As Integer = 1
    Private Const PageSize As Integer = 10

    Private _sortMode As String = "Nama Dosen (A - Z)"
    Private _filterStatusEdom As String = "Semua"
    Private _filterKonfirmasi As String = "Semua"
    Private _suppressSearch As Boolean = False

#Region "Konstruktor & Inisialisasi"

    Public Sub New()
        InitializeComponent()
        btnHitungFuzzy.Visible = False
        SetupGridColumns()
    End Sub

    Private ReadOnly _colMinWidths As New Dictionary(Of String, Integer) From {
        {"colDosenNip", 180},
        {"colJurusan", 150},
        {"colPengampuan", 110},
        {"colStatusIsi", 118},
        {"colStatusKirim", 118},
        {"colSkor", 120},
        {"colDetail", 76}
    }

    Private Sub SetupGridColumns()
        gridHasil.Columns.Clear()
        gridHasil.Columns.Add("colDosenNip", "DOSEN & NIP")
        gridHasil.Columns.Add("colJurusan", "JURUSAN & PRODI")
        gridHasil.Columns.Add("colPengampuan", "KELAS & RESPONDEN")
        gridHasil.Columns.Add("colStatusIsi", "STATUS EDOM")
        gridHasil.Columns.Add("colStatusKirim", "PUBLIKASI")
        gridHasil.Columns.Add("colSkor", "HASIL FUZZY")
        gridHasil.Columns.Add("colDetail", "DETAIL")

        gridHasil.Columns("colDosenNip").FillWeight = 23
        gridHasil.Columns("colJurusan").FillWeight = 19
        gridHasil.Columns("colPengampuan").FillWeight = 13
        gridHasil.Columns("colStatusIsi").FillWeight = 13
        gridHasil.Columns("colStatusKirim").FillWeight = 13
        gridHasil.Columns("colSkor").FillWeight = 11
        gridHasil.Columns("colDetail").FillWeight = 8

        gridHasil.Columns("colStatusIsi").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        gridHasil.Columns("colStatusKirim").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        gridHasil.Columns("colDetail").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

        GridHelper.StyleModernAccountGrid(gridHasil)
        GridHelper.AttachTwoLineCell(gridHasil, "colDosenNip", "colJurusan", "colPengampuan", "colSkor")
        GridHelper.AttachDotStatusPills(gridHasil, "colStatusIsi", "colStatusKirim")
        GridHelper.AttachLihatButton(gridHasil, "colDetail")
        GridHelper.FitColumnsWithoutHorizontalScroll(gridHasil, _colMinWidths)
    End Sub

#End Region

#Region "Siklus Halaman"

    Public Overrides ReadOnly Property PageTitle As String
        Get
            Return "Hasil EDOM"
        End Get
    End Property

    Public Overrides ReadOnly Property PageSubtitle As String
        Get
            Return "Rekapitulasi penilaian evaluasi dosen oleh mahasiswa tingkat institusi & jurusan"
        End Get
    End Property

    Public Overrides Sub OnPageShown()
        LayoutTopHeaderButtons()
        LoadData(resetPage:=True)
    End Sub

    Private Sub LayoutTopHeaderButtons()
        If pnlTopHeader Is Nothing OrElse btnRefresh Is Nothing OrElse btnHitungFuzzy Is Nothing OrElse pnlTopHeader.ClientSize.Width <= 0 Then Return
        Dim w As Integer = pnlTopHeader.ClientSize.Width
        Dim gap As Integer = RoundedHelper.Px(Me, 10)
        Dim rightReserve As Integer = btnRefresh.Width + If(btnHitungFuzzy.Visible, gap + btnHitungFuzzy.Width, 0) + gap
        FormHelper.LayoutPageHeader(pnlTopHeader, lblPageHeading, lblPageDesc, rightReserve)
        Dim y As Integer = Math.Max(0, (pnlTopHeader.ClientSize.Height - btnRefresh.Height) \ 2)
        btnRefresh.Location = New Point(w - btnRefresh.Width, y)
        btnHitungFuzzy.Location = New Point(btnRefresh.Left - gap - btnHitungFuzzy.Width, y)
        FormHelper.SyncStatCardContainerHeight(tblStats)
        GridHelper.FitColumnsWithoutHorizontalScroll(gridHasil, _colMinWidths)
    End Sub

    Private Sub pnlTopHeader_Resize(sender As Object, e As EventArgs) Handles pnlTopHeader.Resize
        LayoutTopHeaderButtons()
    End Sub

#End Region

#Region "Muat Data & Paginasi"

    Private Sub LoadData(Optional resetPage As Boolean = True)
        Dim keyword As String = txtCari.Text.Trim()
        _allRingkasan = HasilEdomAdminController.GetDaftarRingkasanDosen(-1, keyword)

        ' Terapkan filter minimal
        Dim q As IEnumerable(Of RingkasanDosenHasilEdomModel) = _allRingkasan

        If _filterStatusEdom = "Sudah Terisi" Then
            q = q.Where(Function(x) x.TotalResponden > 0)
        ElseIf _filterStatusEdom = "Belum Terisi" Then
            q = q.Where(Function(x) x.TotalResponden = 0)
        End If

        If _filterKonfirmasi = "Dipublikasi" Then
            q = q.Where(Function(x) x.IsDikonfirmasi)
        ElseIf _filterKonfirmasi = "Belum Dipublikasi" Then
            q = q.Where(Function(x) Not x.IsDikonfirmasi)
        End If

        Select Case _sortMode
            Case "Nama Dosen (Z - A)"
                _filteredRingkasan = q.OrderByDescending(Function(x) x.NamaDosen).ToList()
            Case "Responden Terbanyak"
                _filteredRingkasan = q.OrderByDescending(Function(x) x.TotalResponden).ThenBy(Function(x) x.NamaDosen).ToList()
            Case "Pengampuan Terbanyak"
                _filteredRingkasan = q.OrderByDescending(Function(x) x.JumlahPengampuan).ThenBy(Function(x) x.NamaDosen).ToList()
            Case Else
                _filteredRingkasan = q.OrderBy(Function(x) x.NamaDosen).ToList()
        End Select

        Dim periodeId As Long = 0
        Try
            periodeId = PeriodeAkademikModel.GetActivePeriodeId()
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine("Error ambil periode aktif di HasilEdomAdminPage: " & ex.Message)
        End Try
        Dim completion = HasilEdomModel.GetCompletionStats(periodeId)

        statTotalDosen.Value = completion("dosen_selesai").ToString("N0") & " Dosen"
        statTotalDosen.Caption = "DOSEN SELESAI"
        statTotalDosen.Subtitle = String.Format("{0} dosen selesai dari {1} dosen",
                                                completion("dosen_selesai"),
                                                completion("total_dosen"))

        statTotalResponden.Value = completion("kelas_selesai").ToString("N0") & " Kelas"
        statTotalResponden.Caption = "KELAS LENGKAP"
        statTotalResponden.Subtitle = String.Format("{0} kelas selesai dari {1} kelas",
                                                    completion("kelas_selesai"),
                                                    completion("total_kelas"))

        statRataRataSkor.Value = completion("pengampuan_selesai").ToString("N0") & " Pengampuan"
        statRataRataSkor.Caption = "PENGAMPUAN EDOM SELESAI"
        statRataRataSkor.Subtitle = String.Format("{0} pengampuan selesai dari {1} pengampuan",
                                                  completion("pengampuan_selesai"),
                                                  completion("total_pengampuan"))

        UpdateFilterButtonLabel()

        If resetPage Then _currentPage = 1
        RenderCurrentPage()
    End Sub

    Private Sub RenderCurrentPage()
        Dim totalItems As Integer = _filteredRingkasan.Count
        Dim totalPages As Integer = Math.Max(1, CInt(Math.Ceiling(totalItems / CDbl(PageSize))))
        If _currentPage > totalPages Then _currentPage = totalPages

        Dim slice = _filteredRingkasan.Skip((_currentPage - 1) * PageSize).Take(PageSize).ToList()

        gridHasil.Rows.Clear()
        For Each d In slice
            Dim dosenCell As String = d.NamaDosen & "|NIP: " & If(String.IsNullOrWhiteSpace(d.Nip), "-", d.Nip)
            Dim jurCell As String = FormatJurusanTwoLine(d.JurusanProdiText)
            Dim kelasCell As String = d.JumlahPengampuan & " Kelas|" & d.TotalResponden & " Responden"
            Dim skorCell As String = "Per pengampuan|Lihat nilai pada detail kelas"

            Dim rowIndex As Integer = gridHasil.Rows.Add(
                dosenCell,
                jurCell,
                kelasCell,
                d.StatusPengisian,
                d.StatusKonfirmasiText,
                skorCell,
                "Lihat"
            )
            gridHasil.Rows(rowIndex).Tag = d
        Next

        gridHasil.ClearSelection()
        paginationBar.UpdateState(_currentPage, PageSize, totalItems, "dosen")
    End Sub

    Private Shared Function FormatJurusanTwoLine(raw As String) As String
        If String.IsNullOrWhiteSpace(raw) Then Return "-|-"
        Dim idx As Integer = raw.IndexOf(" - ", StringComparison.Ordinal)
        If idx > 0 Then
            Return raw.Substring(0, idx).Trim() & "|" & raw.Substring(idx + 3).Trim()
        End If
        Return raw.Trim()
    End Function

    Private Sub UpdateFilterButtonLabel()
        Dim activeCount As Integer = 0
        If _sortMode <> "Nama Dosen (A - Z)" Then activeCount += 1
        If _filterStatusEdom <> "Semua" Then activeCount += 1
        If _filterKonfirmasi <> "Semua" Then activeCount += 1

        If activeCount > 0 Then
            btnFilter.Text = String.Format("Filter ({0})  ▾", activeCount)
            btnFilter.BackColor = Color.FromArgb(238, 245, 255)
            btnFilter.ForeColor = AppTheme.Primary
        Else
            btnFilter.Text = "Filter  ▾"
            btnFilter.BackColor = Color.White
            btnFilter.ForeColor = Color.FromArgb(30, 41, 59)
        End If
    End Sub

#End Region

#Region "Popup Filter Minimal"

    Private Sub btnFilter_Click(sender As Object, e As EventArgs) Handles btnFilter.Click
        Dim popup As New ToolStripDropDown() With {
            .Padding = Padding.Empty,
            .Margin = Padding.Empty,
            .BackColor = Color.White
        }

        Dim pnl As New Panel() With {
            .Size = New Size(286, 266),
            .BackColor = Color.White,
            .Padding = New Padding(16, 14, 16, 14)
        }

        Dim lblTitle As New Label() With {
            .Text = "Filter & Urutkan Hasil EDOM",
            .Font = New Font("Segoe UI", 9.5F, FontStyle.Bold),
            .ForeColor = AppTheme.Dark,
            .Location = New Point(16, 12),
            .AutoSize = True
        }

        Dim lblSort As New Label() With {
            .Text = "Urutkan Berdasarkan",
            .Font = New Font("Segoe UI", 8.25F, FontStyle.Bold),
            .ForeColor = AppTheme.TextSecondary,
            .Location = New Point(16, 40),
            .AutoSize = True
        }
        Dim cmbSort As New ComboBox() With {
            .DropDownStyle = ComboBoxStyle.DropDownList,
            .Font = New Font("Segoe UI", 9.0F),
            .Location = New Point(16, 58),
            .Width = 254
        }
        cmbSort.Items.AddRange(New Object() {
            "Nama Dosen (A - Z)", "Nama Dosen (Z - A)", "Responden Terbanyak", "Pengampuan Terbanyak"
        })
        cmbSort.SelectedItem = _sortMode

        Dim lblStatus As New Label() With {
            .Text = "Status Pengisian EDOM",
            .Font = New Font("Segoe UI", 8.25F, FontStyle.Bold),
            .ForeColor = AppTheme.TextSecondary,
            .Location = New Point(16, 94),
            .AutoSize = True
        }
        Dim cmbStatus As New ComboBox() With {
            .DropDownStyle = ComboBoxStyle.DropDownList,
            .Font = New Font("Segoe UI", 9.0F),
            .Location = New Point(16, 112),
            .Width = 254
        }
        cmbStatus.Items.AddRange(New Object() {"Semua", "Sudah Terisi", "Belum Terisi"})
        cmbStatus.SelectedItem = _filterStatusEdom

        Dim lblKonf As New Label() With {
            .Text = "Status Publikasi",
            .Font = New Font("Segoe UI", 8.25F, FontStyle.Bold),
            .ForeColor = AppTheme.TextSecondary,
            .Location = New Point(16, 148),
            .AutoSize = True
        }
        Dim cmbKonf As New ComboBox() With {
            .DropDownStyle = ComboBoxStyle.DropDownList,
            .Font = New Font("Segoe UI", 9.0F),
            .Location = New Point(16, 166),
            .Width = 254
        }
        cmbKonf.Items.AddRange(New Object() {"Semua", "Dipublikasi", "Belum Dipublikasi"})
        cmbKonf.SelectedItem = _filterKonfirmasi

        Dim btnReset As New RoundedButton() With {
            .Text = "Reset",
            .Location = New Point(16, 214),
            .Size = New Size(118, 34),
            .CornerRadius = 7,
            .BackColor = Color.White,
            .ForeColor = AppTheme.TextSecondary,
            .BorderColor = Color.FromArgb(203, 213, 225),
            .BorderThickness = 1,
            .ShowShadow = False,
            .Font = New Font("Segoe UI", 8.75F, FontStyle.Bold)
        }

        Dim btnTerapkan As New RoundedButton() With {
            .Text = "Terapkan",
            .Location = New Point(146, 214),
            .Size = New Size(124, 34),
            .CornerRadius = 7,
            .BackColor = AppTheme.Primary,
            .ForeColor = Color.White,
            .ShowShadow = False,
            .Font = New Font("Segoe UI", 8.75F, FontStyle.Bold)
        }

        AddHandler btnReset.Click, Sub()
                                       _sortMode = "Nama Dosen (A - Z)"
                                       _filterStatusEdom = "Semua"
                                       _filterKonfirmasi = "Semua"
                                       popup.Close()
                                       LoadData(resetPage:=True)
                                   End Sub

        AddHandler btnTerapkan.Click, Sub()
                                          _sortMode = If(cmbSort.SelectedItem IsNot Nothing, cmbSort.SelectedItem.ToString(), "Nama Dosen (A - Z)")
                                          _filterStatusEdom = If(cmbStatus.SelectedItem IsNot Nothing, cmbStatus.SelectedItem.ToString(), "Semua")
                                          _filterKonfirmasi = If(cmbKonf.SelectedItem IsNot Nothing, cmbKonf.SelectedItem.ToString(), "Semua")
                                          popup.Close()
                                          LoadData(resetPage:=True)
                                      End Sub

        pnl.Controls.AddRange(New Control() {lblTitle, lblSort, cmbSort, lblStatus, cmbStatus, lblKonf, cmbKonf, btnReset, btnTerapkan})
        Dim host As New ToolStripControlHost(pnl) With {.Margin = Padding.Empty, .Padding = Padding.Empty}
        popup.Items.Add(host)
        AddHandler popup.Closed, Sub()
                                     popup.Dispose()
                                 End Sub
        popup.Show(btnFilter, New Point(btnFilter.Width - pnl.Width, btnFilter.Height + 6))
    End Sub

#End Region

#Region "Event Grid & Pencarian"

    Private Sub BukaFormDetail(dosen As RingkasanDosenHasilEdomModel)
        If dosen Is Nothing Then Return
        Using dlg As New FormDetailHasilEdomDosen(dosen)
            dlg.ShowDialog(FindForm())
        End Using
        LoadData(resetPage:=False)
    End Sub

    Private Sub gridHasil_CellMouseClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles gridHasil.CellMouseClick
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 OrElse e.Button <> MouseButtons.Left Then Return
        If gridHasil.Columns(e.ColumnIndex).Name = "colDetail" Then
            Dim dosen = TryCast(gridHasil.Rows(e.RowIndex).Tag, RingkasanDosenHasilEdomModel)
            BukaFormDetail(dosen)
        End If
    End Sub

    Private Sub gridHasil_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles gridHasil.CellDoubleClick
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Return
        If gridHasil.Columns(e.ColumnIndex).Name = "colDetail" Then Return
        Dim dosen = TryCast(gridHasil.Rows(e.RowIndex).Tag, RingkasanDosenHasilEdomModel)
        BukaFormDetail(dosen)
    End Sub

    Private Sub gridHasil_CellMouseMove(sender As Object, e As DataGridViewCellMouseEventArgs) Handles gridHasil.CellMouseMove
        If e.RowIndex >= 0 AndAlso e.ColumnIndex >= 0 AndAlso gridHasil.Columns(e.ColumnIndex).Name = "colDetail" Then
            gridHasil.Cursor = Cursors.Hand
        Else
            gridHasil.Cursor = Cursors.Default
        End If
    End Sub

    Private Sub paginationBar_PageChanged(newPage As Integer) Handles paginationBar.PageChanged
        _currentPage = newPage
        RenderCurrentPage()
    End Sub

    Private Sub txtCari_TextChanged(sender As Object, e As EventArgs) Handles txtCari.TextChanged
        If _suppressSearch Then Return
        LoadData(resetPage:=True)
    End Sub

    Private Sub txtCari_KeyDown(sender As Object, e As KeyEventArgs) Handles txtCari.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.Handled = True
            e.SuppressKeyPress = True
            LoadData(resetPage:=True)
        End If
    End Sub

    Private Sub btnCari_Click(sender As Object, e As EventArgs) Handles btnCari.Click
        LoadData(resetPage:=True)
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        _suppressSearch = True
        txtCari.Text = ""
        _suppressSearch = False
        _sortMode = "Nama Dosen (A - Z)"
        _filterStatusEdom = "Semua"
        _filterKonfirmasi = "Semua"
        LoadData(resetPage:=True)
    End Sub

#End Region

End Class
