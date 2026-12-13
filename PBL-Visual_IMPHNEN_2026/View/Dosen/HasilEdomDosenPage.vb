Imports System.IO
Imports System.Text

''' <summary>
''' Halaman Hasil EDOM Dosen bergaya modern seragam dengan halaman lainnya:
''' 3 KPI StatCard ringkasan + card putih terpadu berisi pencarian, filter minimal,
''' tabel capaian 4 kompetensi mengajar dengan dot-pill status, tombol Lihat Detail, dan paginasi.
''' </summary>
Public Class HasilEdomDosenPage

#Region "Fields / State"

    Private _rekapList As New List(Of HasilEdomDosenModel)()
    Private _filteredList As New List(Of HasilEdomDosenModel)()
    Private _selectedPengampuanId As Long = 0
    Private _selectedRowItem As HasilEdomDosenModel = Nothing

    Private _currentPage As Integer = 1
    Private Const PageSize As Integer = 10

    Private _sortMode As String = "Nilai Tertinggi"
    Private _filterStatus As String = "Semua"

#End Region

#Region "Konstruktor & Inisialisasi"

    Public Sub New()
        InitializeComponent()
        SetupGridColumns()
    End Sub

    Private ReadOnly _colMinWidths As New Dictionary(Of String, Integer) From {
        {"colMatkulKelas", 136},
        {"colPedagogik", 64},
        {"colProfesional", 64},
        {"colKepribadian", 64},
        {"colSosial", 58},
        {"colNilaiRataRata", 68},
        {"colNilaiEdom", 74},
        {"colJumlahMhs", 62},
        {"colStatus", 104},
        {"colGrafik", 72},
        {"colDetail", 68}
    }

    Private Sub SetupGridColumns()
        gridHasil.Columns.Clear()
        gridHasil.Columns.Add("colMatkulKelas", "MATA KULIAH & KELAS")
        gridHasil.Columns.Add("colPedagogik", "PEDAGOGIK")
        gridHasil.Columns.Add("colProfesional", "PROFESIONAL")
        gridHasil.Columns.Add("colKepribadian", "KEPRIBADIAN")
        gridHasil.Columns.Add("colSosial", "SOSIAL")
        gridHasil.Columns.Add("colNilaiRataRata", "RATA-RATA")
        gridHasil.Columns.Add("colNilaiEdom", "NILAI EDOM")
        gridHasil.Columns.Add("colJumlahMhs", "RESP.")
        gridHasil.Columns.Add("colStatus", "STATUS")
        gridHasil.Columns.Add("colGrafik", "GRAFIK")
        gridHasil.Columns.Add("colDetail", "DETAIL")

        gridHasil.Columns("colMatkulKelas").FillWeight = 18
        gridHasil.Columns("colPedagogik").FillWeight = 7.5F
        gridHasil.Columns("colProfesional").FillWeight = 7.5F
        gridHasil.Columns("colKepribadian").FillWeight = 7.5F
        gridHasil.Columns("colSosial").FillWeight = 7
        gridHasil.Columns("colNilaiRataRata").FillWeight = 8
        gridHasil.Columns("colNilaiEdom").FillWeight = 9
        gridHasil.Columns("colJumlahMhs").FillWeight = 7
        gridHasil.Columns("colStatus").FillWeight = 12.5F
        gridHasil.Columns("colGrafik").FillWeight = 8
        gridHasil.Columns("colDetail").FillWeight = 8

        For Each colName As String In {"colNilaiRataRata", "colJumlahMhs", "colStatus", "colGrafik", "colDetail"}
            gridHasil.Columns(colName).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            gridHasil.Columns(colName).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
        Next

        GridHelper.StyleModernAccountGrid(gridHasil)
        GridHelper.AttachTwoLineCell(gridHasil, "colMatkulKelas", "colPedagogik", "colProfesional", "colKepribadian", "colSosial", "colNilaiEdom", "colNilaiRataRata")
        GridHelper.AttachDotStatusPills(gridHasil, "colStatus")
        GridHelper.AttachGrafikButton(gridHasil, "colGrafik")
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
            Return "Rekapitulasi capaian 4 kompetensi mengajar dan nilai EDOM per mata kuliah"
        End Get
    End Property

    Public Overrides Sub SetParameter(parameter As Object)
        If parameter IsNot Nothing Then
            Long.TryParse(parameter.ToString(), _selectedPengampuanId)
        End If
    End Sub

    Public Overrides Sub OnPageShown()
        LayoutTopHeaderButtons()
        LoadData(resetPage:=True)

        If _selectedPengampuanId > 0 Then
            Dim target = _rekapList.FirstOrDefault(Function(x) x.PengampuanId = _selectedPengampuanId)
            _selectedPengampuanId = 0
            If target IsNot Nothing Then
                BukaDetail(target)
            End If
        End If
    End Sub

    Private Sub LayoutTopHeaderButtons()
        If pnlTopHeader Is Nothing OrElse btnRefresh Is Nothing OrElse btnEkspor Is Nothing OrElse pnlTopHeader.ClientSize.Width <= 0 Then Return
        Dim w As Integer = pnlTopHeader.ClientSize.Width
        Dim gap As Integer = RoundedHelper.Px(Me, 10)
        Dim rightReserve As Integer = btnRefresh.Width + gap + btnEkspor.Width + gap
        FormHelper.LayoutPageHeader(pnlTopHeader, lblPageHeading, lblPageDesc, rightReserve)
        Dim y As Integer = Math.Max(0, (pnlTopHeader.ClientSize.Height - btnRefresh.Height) \ 2)
        btnRefresh.Location = New Point(w - btnRefresh.Width, y)
        btnEkspor.Location = New Point(btnRefresh.Left - gap - btnEkspor.Width, y)
        GridHelper.FitColumnsWithoutHorizontalScroll(gridHasil, _colMinWidths)
    End Sub

    Private Sub pnlTopHeader_Resize(sender As Object, e As EventArgs) Handles pnlTopHeader.Resize
        LayoutTopHeaderButtons()
    End Sub

#End Region

#Region "Helper Sesi Dosen"

    Private Function GetCurrentDosenId() As Long
        If AppSession.CurrentUser IsNot Nothing AndAlso AppSession.CurrentUser.DosenId.HasValue AndAlso AppSession.CurrentUser.DosenId.Value > 0 Then
            Return AppSession.CurrentUser.DosenId.Value
        ElseIf AppSession.ProfilId > 0 AndAlso AppSession.Role = UserRole.Dosen Then
            Return AppSession.ProfilId
        End If
        Return 0L
    End Function

#End Region

#Region "Muat Data & Paginasi"

    Private Sub LoadData(Optional resetPage As Boolean = True)
        Dim dosenId As Long = GetCurrentDosenId()
        _rekapList = HasilEdomDosenController.GetRekapHasilDosen(dosenId)
        tblStats.Visible = False

        ApplyFilterAndSort(resetPage)
    End Sub

    Private Sub ApplyFilterAndSort(Optional resetPage As Boolean = True)
        Dim kw As String = txtCari.Text.Trim().ToLowerInvariant()
        Dim q As IEnumerable(Of HasilEdomDosenModel) = _rekapList

        If kw <> "" Then
            q = q.Where(Function(x) (x.MataKuliah IsNot Nothing AndAlso x.MataKuliah.ToLowerInvariant().Contains(kw)) OrElse
                                    (x.KodeMataKuliah IsNot Nothing AndAlso x.KodeMataKuliah.ToLowerInvariant().Contains(kw)) OrElse
                                    (x.Kelas IsNot Nothing AndAlso x.Kelas.ToLowerInvariant().Contains(kw)))
        End If

        If _filterStatus = "Dipublikasi" Then
            q = q.Where(Function(x) x.IsDikonfirmasi)
        ElseIf _filterStatus = "Menunggu Publikasi" Then
            q = q.Where(Function(x) Not x.IsDikonfirmasi)
        End If

        Select Case _sortMode
            Case "Nilai Tertinggi"
                _filteredList = q.OrderByDescending(Function(x) If(x.IsDikonfirmasi AndAlso x.NilaiEdomTampil.HasValue, x.NilaiEdomTampil.Value, -1.0)).ThenBy(Function(x) x.MataKuliah).ToList()
            Case "Nilai Terendah"
                _filteredList = q.OrderBy(Function(x) If(x.IsDikonfirmasi AndAlso x.NilaiEdomTampil.HasValue AndAlso x.NilaiEdomTampil.Value > 0, x.NilaiEdomTampil.Value, 999.0)).ThenBy(Function(x) x.MataKuliah).ToList()
            Case Else
                _filteredList = q.OrderBy(Function(x) x.MataKuliah).ThenBy(Function(x) x.Kelas).ToList()
        End Select

        UpdateFilterButtonLabel()
        If resetPage Then _currentPage = 1
        RenderCurrentPage()
    End Sub

    Private Sub RenderCurrentPage()
        Dim totalItems As Integer = _filteredList.Count
        Dim totalPages As Integer = Math.Max(1, CInt(Math.Ceiling(totalItems / CDbl(PageSize))))
        If _currentPage > totalPages Then _currentPage = totalPages

        Dim slice = _filteredList.Skip((_currentPage - 1) * PageSize).Take(PageSize).ToList()

        gridHasil.Rows.Clear()
        For Each p In slice
            Dim pedTeks As String
            Dim profTeks As String
            Dim kepTeks As String
            Dim sosTeks As String
            Dim nilaiRataRataTeks As String
            Dim nilaiEdomTeks As String

            If p.IsDikonfirmasi Then
                pedTeks = FormatNilaiKategori(p.SkorPedagogikTampil, p.KategoriPedagogik)
                profTeks = FormatNilaiKategori(p.SkorProfesionalTampil, p.KategoriProfesional)
                kepTeks = FormatNilaiKategori(p.SkorKepribadianTampil, p.KategoriKepribadian)
                sosTeks = FormatNilaiKategori(p.SkorSosialTampil, p.KategoriSosial)
                nilaiRataRataTeks = FormatNilai(p.NilaiRataRata)
                nilaiEdomTeks = FormatNilaiKategori(p.NilaiEdomTampil, p.Predikat)
            Else
                pedTeks = "-|Menunggu"
                profTeks = "-|Menunggu"
                kepTeks = "-|Menunggu"
                sosTeks = "-|Menunggu"
                nilaiRataRataTeks = "-"
                nilaiEdomTeks = "-|Menunggu publikasi"
            End If

            Dim statusTeks As String = If(p.IsDikonfirmasi, "Dipublikasi", "Menunggu Publikasi")
            Dim respTeks As String = If(p.JumlahPeserta > 0, p.JumlahResponden & " / " & p.JumlahPeserta, p.JumlahResponden.ToString())
            Dim grafikTeks As String = If(p.IsDikonfirmasi AndAlso p.JumlahResponden > 0, "Grafik", "-")

            Dim rowIdx = gridHasil.Rows.Add(
                p.MataKuliah & "|Kelas " & p.Kelas,
                pedTeks,
                profTeks,
                kepTeks,
                sosTeks,
                nilaiRataRataTeks,
                nilaiEdomTeks,
                respTeks,
                statusTeks,
                grafikTeks,
                "Lihat"
            )
            gridHasil.Rows(rowIdx).Tag = p
        Next

        gridHasil.ClearSelection()
        _selectedRowItem = Nothing
        paginationBar.UpdateState(_currentPage, PageSize, totalItems, "kelas")
    End Sub

    Private Shared Function FormatNilaiKategori(val As Double?, kategori As String) As String
        If Not val.HasValue OrElse val.Value <= 0 Then Return "-|-"
        Dim kat As String = If(String.IsNullOrWhiteSpace(kategori) OrElse kategori = "-", "-", kategori)
        Return val.Value.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture) & "|" & kat
    End Function

    Private Shared Function FormatNilai(val As Double?) As String
        If Not val.HasValue OrElse val.Value <= 0 Then Return "-"
        Return val.Value.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)
    End Function

    Private Sub UpdateFilterButtonLabel()
        Dim activeCount As Integer = 0
        If _sortMode <> "Nilai Tertinggi" Then activeCount += 1
        If _filterStatus <> "Semua" Then activeCount += 1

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
            .Size = New Size(276, 212),
            .BackColor = Color.White,
            .Padding = New Padding(16, 14, 16, 14)
        }

        Dim lblTitle As New Label() With {
            .Text = "Filter & Urutkan Kelas",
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
            .Width = 244
        }
        cmbSort.Items.AddRange(New Object() {"Nilai Tertinggi", "Nilai Terendah", "Mata Kuliah (A - Z)"})
        cmbSort.SelectedItem = _sortMode

        Dim lblStatus As New Label() With {
            .Text = "Status Publikasi",
            .Font = New Font("Segoe UI", 8.25F, FontStyle.Bold),
            .ForeColor = AppTheme.TextSecondary,
            .Location = New Point(16, 94),
            .AutoSize = True
        }
        Dim cmbStatus As New ComboBox() With {
            .DropDownStyle = ComboBoxStyle.DropDownList,
            .Font = New Font("Segoe UI", 9.0F),
            .Location = New Point(16, 112),
            .Width = 244
        }
        cmbStatus.Items.AddRange(New Object() {"Semua", "Dipublikasi", "Menunggu Publikasi"})
        cmbStatus.SelectedItem = _filterStatus

        Dim btnReset As New RoundedButton() With {
            .Text = "Reset",
            .Location = New Point(16, 160),
            .Size = New Size(112, 34),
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
            .Location = New Point(138, 160),
            .Size = New Size(122, 34),
            .CornerRadius = 7,
            .BackColor = AppTheme.Primary,
            .ForeColor = Color.White,
            .ShowShadow = False,
            .Font = New Font("Segoe UI", 8.75F, FontStyle.Bold)
        }

        AddHandler btnReset.Click, Sub()
                                       _sortMode = "Nilai Tertinggi"
                                       _filterStatus = "Semua"
                                       popup.Close()
                                       ApplyFilterAndSort(resetPage:=True)
                                   End Sub

        AddHandler btnTerapkan.Click, Sub()
                                          _sortMode = If(cmbSort.SelectedItem IsNot Nothing, cmbSort.SelectedItem.ToString(), "Nilai Tertinggi")
                                          _filterStatus = If(cmbStatus.SelectedItem IsNot Nothing, cmbStatus.SelectedItem.ToString(), "Semua")
                                          popup.Close()
                                          ApplyFilterAndSort(resetPage:=True)
                                      End Sub

        pnl.Controls.AddRange(New Control() {lblTitle, lblSort, cmbSort, lblStatus, cmbStatus, btnReset, btnTerapkan})
        Dim host As New ToolStripControlHost(pnl) With {.Margin = Padding.Empty, .Padding = Padding.Empty}
        popup.Items.Add(host)
        AddHandler popup.Closed, Sub()
                                     popup.Dispose()
                                 End Sub
        popup.Show(btnFilter, New Point(btnFilter.Width - pnl.Width, btnFilter.Height + 6))
    End Sub

#End Region

#Region "Detail & Aksi"

    Private Sub BukaDetail(item As HasilEdomDosenModel)
        If item Is Nothing Then Return
        Using dlg As New FormDetailHasilEdomMatkulDosen(item)
            dlg.ShowDialog(FindForm())
        End Using
    End Sub

    Private Sub BukaGrafik(item As HasilEdomDosenModel)
        If item Is Nothing Then Return
        If Not item.IsDikonfirmasi Then
            FormHelper.ShowInfo("Grafik hasil EDOM akan tersedia setelah periode dipublikasi.", "Menunggu Publikasi")
            Return
        End If
        If item.JumlahResponden <= 0 Then
            FormHelper.ShowInfo("Belum ada respon mahasiswa untuk kelas " & item.MataKuliah & " (" & item.Kelas & ").", "Grafik Fuzzy")
            Return
        End If
        Using dlg As New FormGrafikFuzzy(item, isDosenMode:=True)
            dlg.ShowDialog(FindForm())
        End Using
    End Sub

    Private Sub gridHasil_CellMouseClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles gridHasil.CellMouseClick
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 OrElse e.Button <> MouseButtons.Left Then Return
        Dim item = TryCast(gridHasil.Rows(e.RowIndex).Tag, HasilEdomDosenModel)
        _selectedRowItem = item
        If item Is Nothing Then Return

        Dim colName As String = gridHasil.Columns(e.ColumnIndex).Name
        If colName = "colDetail" Then
            BukaDetail(item)
        ElseIf colName = "colGrafik" Then
            BukaGrafik(item)
        End If
    End Sub

    Private Sub gridHasil_SelectionChanged(sender As Object, e As EventArgs) Handles gridHasil.SelectionChanged
        If gridHasil.CurrentRow IsNot Nothing AndAlso gridHasil.CurrentRow.Index >= 0 Then
            _selectedRowItem = TryCast(gridHasil.CurrentRow.Tag, HasilEdomDosenModel)
        End If
    End Sub

    Private Sub gridHasil_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles gridHasil.CellDoubleClick
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Return
        Dim colName As String = gridHasil.Columns(e.ColumnIndex).Name
        If colName = "colDetail" OrElse colName = "colGrafik" Then Return
        Dim item = TryCast(gridHasil.Rows(e.RowIndex).Tag, HasilEdomDosenModel)
        If item IsNot Nothing Then
            BukaDetail(item)
        End If
    End Sub

    Private Sub gridHasil_CellMouseMove(sender As Object, e As DataGridViewCellMouseEventArgs) Handles gridHasil.CellMouseMove
        If e.RowIndex >= 0 AndAlso e.ColumnIndex >= 0 Then
            Dim colName As String = gridHasil.Columns(e.ColumnIndex).Name
            If colName = "colDetail" Then
                gridHasil.Cursor = Cursors.Hand
                Return
            ElseIf colName = "colGrafik" Then
                Dim item = TryCast(gridHasil.Rows(e.RowIndex).Tag, HasilEdomDosenModel)
                If item IsNot Nothing AndAlso item.IsDikonfirmasi AndAlso item.JumlahResponden > 0 Then
                    gridHasil.Cursor = Cursors.Hand
                    Return
                End If
            End If
        End If
        gridHasil.Cursor = Cursors.Default
    End Sub

    Private Sub paginationBar_PageChanged(newPage As Integer) Handles paginationBar.PageChanged
        _currentPage = newPage
        RenderCurrentPage()
    End Sub

    Private Sub txtCari_TextChanged(sender As Object, e As EventArgs) Handles txtCari.TextChanged
        ApplyFilterAndSort(resetPage:=True)
    End Sub

    Private Sub btnCari_Click(sender As Object, e As EventArgs) Handles btnCari.Click
        ApplyFilterAndSort(resetPage:=True)
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        txtCari.Text = ""
        _sortMode = "Nilai Tertinggi"
        _filterStatus = "Semua"
        LoadData(resetPage:=True)
    End Sub

    Private Sub btnEkspor_Click(sender As Object, e As EventArgs) Handles btnEkspor.Click
        Dim dosenId As Long = GetCurrentDosenId()

        If _rekapList.Count = 0 Then
            FormHelper.ShowWarning("Tidak ada data evaluasi EDOM yang dapat diekspor.", "Peringatan")
            Return
        End If

        If Not _rekapList.Any(Function(x) x.IsDikonfirmasi) Then
            FormHelper.ShowWarning("Belum ada hasil EDOM yang telah dipublikasi untuk diekspor.", "Menunggu Publikasi")
            Return
        End If

        Using dlgPilih As New FormPilihEksporEdomDosen(_rekapList, _selectedRowItem)
            If dlgPilih.ShowDialog(FindForm()) <> DialogResult.OK Then Return

            Using sfd As New SaveFileDialog()
                sfd.Filter = "Excel Workbook (*.xlsx)|*.xlsx|CSV File (*.csv)|*.csv"
                sfd.DefaultExt = "xlsx"

                Dim namaFileDefault As String
                If dlgPilih.IsEksporSemua Then
                    Dim safeDosen = SanitizeFileName(If(_rekapList.Count > 0, _rekapList(0).NamaDosen, "Dosen"))
                    namaFileDefault = "Rekap_EDOM_Semua_Mata_Kuliah_" & safeDosen & "_" & DateTime.Now.ToString("yyyyMMdd") & ".xlsx"
                Else
                    Dim safeMk = SanitizeFileName(dlgPilih.SelectedMataKuliahNama)
                    Dim safeKelas = SanitizeFileName(dlgPilih.SelectedKelas)
                    namaFileDefault = "Rekap_EDOM_" & safeMk & "_" & safeKelas & "_" & DateTime.Now.ToString("yyyyMMdd") & ".xlsx"
                End If

                sfd.FileName = namaFileDefault
                If sfd.ShowDialog(FindForm()) = DialogResult.OK Then
                    Dim hasil = HasilEdomDosenController.EksporCsvDosen(dosenId, sfd.FileName, dlgPilih.SelectedPengampuanId)
                    If hasil.Success Then
                        FormHelper.ShowInfo(hasil.Message, "Berhasil Ekspor")
                    Else
                        FormHelper.ShowWarning(hasil.Message, "Gagal Ekspor")
                    End If
                End If
            End Using
        End Using
    End Sub

    Private Shared Function SanitizeFileName(raw As String) As String
        Dim s As String = If(raw, "").Trim().Replace(" ", "_").Replace(".", "")
        For Each ch In Path.GetInvalidFileNameChars()
            s = s.Replace(ch, "-"c)
        Next
        Return If(String.IsNullOrWhiteSpace(s), "EDOM", s)
    End Function

#End Region

End Class
