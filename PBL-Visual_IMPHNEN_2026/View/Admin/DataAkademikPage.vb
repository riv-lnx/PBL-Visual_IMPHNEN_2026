''' <summary>
''' Halaman Manajemen Data Akademik (Periode Akademik, Kelas, Mata Kuliah, Pengampuan Dosen).
''' Mengikuti style terpadu Manajemen Akun: tab modern, satu card utama, pencarian + filter minimal per tab,
''' tabel 2 baris modern dengan status dot-pill, tombol Edit & Hapus di kolom AKSI, serta paginasi.
''' </summary>
Public Class DataAkademikPage

#Region "Tab Enums & State"

    Private Enum AcademicTab
        Periode
        Kelas
        MataKuliah
        Pengampuan
    End Enum

    Private Const PageSize As Integer = 10
    Private _activeTab As AcademicTab = AcademicTab.Periode
    Private _currentPage As Integer = 1
    Private _suppressSearch As Boolean = False

    ' Cache data aktif tiap tab
    Private _dataPeriode As New List(Of PeriodeAkademikDetailModel)()
    Private _dataKelas As New List(Of KelasDetailModel)()
    Private _dataMatkul As New List(Of MataKuliahDetailModel)()
    Private _dataPengampuan As New List(Of PengampuanDetailModel)()

    ' State Filter tiap tab
    Private _fltKelasJurusanId As Long = 0
    Private _fltKelasProdiId As Long = 0
    Private _fltMatkulJurusan As String = ""
    Private _fltMatkulProdi As String = ""
    Private _fltPengPeriodeId As Long = 0
    Private _fltPengKelasId As Long = 0

    Private _filterDropDown As ToolStripDropDown
    Private _statusPeriodeMenu As ContextMenuStrip

#End Region

#Region "Konstruktor & Inisialisasi"

    Public Sub New()
        InitializeComponent()
        SetupSemuaGrid()
    End Sub

    Private Sub SetupSemuaGrid()
        ' 1. Grid Periode Akademik
        gridPeriode.Columns.Add("colPeriode", "PERIODE & SEMESTER")
        gridPeriode.Columns.Add("colInstrumen", "INSTRUMEN EDOM")
        gridPeriode.Columns.Add("colJadwal", "JADWAL PENGISIAN & KALENDER")
        gridPeriode.Columns.Add("colStatusPeriode", "STATUS PERIODE")
        gridPeriode.Columns.Add("colStatusEdom", "STATUS EDOM")
        gridPeriode.Columns.Add(New DataGridViewButtonColumn With {
            .Name = "colFinalisasi",
            .HeaderText = "AKSI EDOM",
            .FlatStyle = FlatStyle.Flat,
            .UseColumnTextForButtonValue = False
        })
        gridPeriode.Columns.Add("colAksi", "AKSI")

        gridPeriode.Columns("colPeriode").FillWeight = 17
        gridPeriode.Columns("colInstrumen").FillWeight = 17
        gridPeriode.Columns("colJadwal").FillWeight = 21
        gridPeriode.Columns("colStatusPeriode").FillWeight = 10
        gridPeriode.Columns("colStatusEdom").FillWeight = 10
        gridPeriode.Columns("colFinalisasi").FillWeight = 13
        gridPeriode.Columns("colAksi").FillWeight = 12

        gridPeriode.Columns("colStatusPeriode").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        gridPeriode.Columns("colStatusEdom").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        gridPeriode.Columns("colFinalisasi").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        gridPeriode.Columns("colAksi").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

        GridHelper.StyleModernAccountGrid(gridPeriode)
        GridHelper.AutoFitHeaderWidths(gridPeriode)
        gridPeriode.Columns("colFinalisasi").MinimumWidth = 112
        gridPeriode.Columns("colAksi").MinimumWidth = 142
        GridHelper.AttachTwoLineCell(gridPeriode, "colPeriode", "colJadwal")
        GridHelper.AttachDotStatusPills(gridPeriode, "colStatusPeriode", "colStatusEdom")
        GridHelper.AttachEditDeleteButtons(gridPeriode, "colAksi")

        ' 2. Grid Kelas
        gridKelas.Columns.Add("colKelasProdi", "KELAS & PROGRAM STUDI")
        gridKelas.Columns.Add("colJurusanKelas", "JURUSAN")
        gridKelas.Columns.Add("colJumlahMhs", "JUMLAH MAHASISWA")
        gridKelas.Columns.Add("colAksi", "AKSI")

        gridKelas.Columns("colKelasProdi").FillWeight = 34
        gridKelas.Columns("colJurusanKelas").FillWeight = 30
        gridKelas.Columns("colJumlahMhs").FillWeight = 18
        gridKelas.Columns("colAksi").FillWeight = 18

        gridKelas.Columns("colJumlahMhs").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        gridKelas.Columns("colAksi").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

        GridHelper.StyleModernAccountGrid(gridKelas)
        GridHelper.AutoFitHeaderWidths(gridKelas)
        gridKelas.Columns("colAksi").MinimumWidth = 142
        GridHelper.AttachTwoLineCell(gridKelas, "colKelasProdi")
        GridHelper.AttachEditDeleteButtons(gridKelas, "colAksi")

        ' 3. Grid Mata Kuliah
        gridMatkul.Columns.Add("colMatkulKode", "MATA KULIAH & KODE")
        gridMatkul.Columns.Add("colProdiJurusan", "PROGRAM STUDI & JURUSAN")
        gridMatkul.Columns.Add("colSksMatkul", "BOBOT SKS")
        gridMatkul.Columns.Add("colAksi", "AKSI")

        gridMatkul.Columns("colMatkulKode").FillWeight = 36
        gridMatkul.Columns("colProdiJurusan").FillWeight = 34
        gridMatkul.Columns("colSksMatkul").FillWeight = 12
        gridMatkul.Columns("colAksi").FillWeight = 18

        gridMatkul.Columns("colSksMatkul").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        gridMatkul.Columns("colAksi").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

        GridHelper.StyleModernAccountGrid(gridMatkul)
        GridHelper.AutoFitHeaderWidths(gridMatkul)
        gridMatkul.Columns("colAksi").MinimumWidth = 142
        GridHelper.AttachTwoLineCell(gridMatkul, "colMatkulKode", "colProdiJurusan")
        GridHelper.AttachEditDeleteButtons(gridMatkul, "colAksi")

        ' 4. Grid Pengampuan
        gridPengampuan.Columns.Add("colDosenPeriode", "DOSEN PENGAMPU & PERIODE")
        gridPengampuan.Columns.Add("colMatkulKelas", "MATA KULIAH & KELAS")
        gridPengampuan.Columns.Add("colTeamPeng", "METODE")
        gridPengampuan.Columns.Add("colFormulirPeng", "FORMULIR")
        gridPengampuan.Columns.Add("colAksi", "AKSI")

        gridPengampuan.Columns("colDosenPeriode").FillWeight = 28
        gridPengampuan.Columns("colMatkulKelas").FillWeight = 30
        gridPengampuan.Columns("colTeamPeng").FillWeight = 14
        gridPengampuan.Columns("colFormulirPeng").FillWeight = 13
        gridPengampuan.Columns("colAksi").FillWeight = 15

        gridPengampuan.Columns("colTeamPeng").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        gridPengampuan.Columns("colFormulirPeng").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        gridPengampuan.Columns("colAksi").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

        GridHelper.StyleModernAccountGrid(gridPengampuan)
        GridHelper.AutoFitHeaderWidths(gridPengampuan)
        gridPengampuan.Columns("colAksi").MinimumWidth = 142
        GridHelper.AttachTwoLineCell(gridPengampuan, "colDosenPeriode", "colMatkulKelas")
        GridHelper.AttachDotStatusPills(gridPengampuan, "colTeamPeng")
        GridHelper.AttachEditDeleteButtons(gridPengampuan, "colAksi")
    End Sub

#End Region

#Region "Siklus Halaman BasePage"

    Public Overrides ReadOnly Property PageTitle As String
        Get
            Return "Data Akademik"
        End Get
    End Property

    Public Overrides ReadOnly Property PageSubtitle As String
        Get
            Return "Kelola Periode Akademik, Kelas, Mata Kuliah, dan Penetapan Pengampuan Dosen"
        End Get
    End Property

    Public Overrides Sub OnPageShown()
        PilihTab(_activeTab)
    End Sub

#End Region

#Region "Manajemen Tab Navigasi"

    Private Sub PilihTab(tab As AcademicTab)
        _activeTab = tab
        _currentPage = 1

        _suppressSearch = True
        txtCari.Clear()
        _suppressSearch = False

        SetTabStyle(btnTabPeriode, tab = AcademicTab.Periode)
        SetTabStyle(btnTabKelas, tab = AcademicTab.Kelas)
        SetTabStyle(btnTabMatkul, tab = AcademicTab.MataKuliah)
        SetTabStyle(btnTabPengampuan, tab = AcademicTab.Pengampuan)

        gridPeriode.Visible = (tab = AcademicTab.Periode)
        gridKelas.Visible = (tab = AcademicTab.Kelas)
        gridMatkul.Visible = (tab = AcademicTab.MataKuliah)
        gridPengampuan.Visible = (tab = AcademicTab.Pengampuan)
        btnSetAktif.Visible = (tab = AcademicTab.Periode OrElse tab = AcademicTab.Kelas)
        btnFilter.Visible = (tab <> AcademicTab.Periode)

        Select Case tab
            Case AcademicTab.Periode
                txtCari.PlaceholderText = "Cari tahun ajaran, semester, atau instrumen..."
                lblTabInfo.Text = "Daftar Periode Akademik (Klik baris untuk ubah status)"
                btnTambah.Text = "Tambah Periode"
                btnTambah.Size = New Size(154, 36)
                btnSetAktif.Text = "Ubah Status  ▾"
                btnSetAktif.Icon = IconKind.None
                btnSetAktif.ForeColor = AppTheme.Primary
                btnSetAktif.BorderColor = AppTheme.Primary
                btnSetAktif.Size = New Size(146, 36)
            Case AcademicTab.Kelas
                txtCari.PlaceholderText = "Cari nama kelas, program studi, atau jurusan..."
                lblTabInfo.Text = "Daftar Kelas per Program Studi"
                btnTambah.Text = "Tambah Kelas"
                btnTambah.Size = New Size(140, 36)
                btnSetAktif.Text = "Pindah Kelas Mahasiswa"
                btnSetAktif.Icon = IconKind.Users
                btnSetAktif.ForeColor = AppTheme.Primary
                btnSetAktif.BorderColor = AppTheme.Primary
                btnSetAktif.Size = New Size(206, 36)
            Case AcademicTab.MataKuliah
                txtCari.PlaceholderText = "Cari kode atau nama mata kuliah..."
                lblTabInfo.Text = "Daftar Master Mata Kuliah"
                btnTambah.Text = "Tambah Mata Kuliah"
                btnTambah.Size = New Size(170, 36)
            Case AcademicTab.Pengampuan
                txtCari.PlaceholderText = "Cari nama dosen, mata kuliah, atau kelas..."
                lblTabInfo.Text = "Penetapan Pengampuan Dosen (Mendukung Team Teaching)"
                btnTambah.Text = "Tetapkan Dosen"
                btnTambah.Size = New Size(154, 36)
        End Select

        AdjustSearchRowLayout()
        LayoutActionRowButtons()
        UpdateFilterButtonVisual()
        MuatDataTabAktif()
    End Sub

    Private Sub LayoutActionRowButtons()
        If pnlActionRow Is Nothing OrElse btnTambah Is Nothing OrElse btnSetAktif Is Nothing OrElse pnlActionRow.ClientSize.Width <= 0 Then Return
        Dim totalW As Integer = pnlActionRow.ClientSize.Width
        Dim gap As Integer = 10
        Dim yPos As Integer = (pnlActionRow.ClientSize.Height - btnTambah.Height) \ 2

        btnTambah.Location = New Point(totalW - btnTambah.Width, yPos)
        If btnSetAktif.Visible Then
            btnSetAktif.Location = New Point(btnTambah.Left - gap - btnSetAktif.Width, yPos)
        End If
    End Sub

    Private Sub pnlActionRow_Resize(sender As Object, e As EventArgs) Handles pnlActionRow.Resize
        LayoutActionRowButtons()
    End Sub

    Private Sub AdjustSearchRowLayout()
        If pnlSearchRow Is Nothing OrElse btnFilter Is Nothing OrElse btnCari Is Nothing OrElse txtCari Is Nothing OrElse pnlSearchRow.ClientSize.Width <= 0 Then Return

        Dim totalW As Integer = pnlSearchRow.ClientSize.Width
        Dim gap As Integer = 10
        Dim yPos As Integer = 2
        Dim h As Integer = 38

        If btnFilter.Visible Then
            btnFilter.Location = New Point(totalW - btnFilter.Width, yPos)
            btnFilter.Height = h
            btnCari.Location = New Point(btnFilter.Left - gap - btnCari.Width, yPos)
            btnCari.Height = h
        Else
            btnCari.Location = New Point(totalW - btnCari.Width, yPos)
            btnCari.Height = h
        End If

        txtCari.Location = New Point(0, yPos)
        txtCari.Size = New Size(Math.Max(180, btnCari.Left - gap), h)
    End Sub

    Private Sub pnlSearchRow_Resize(sender As Object, e As EventArgs) Handles pnlSearchRow.Resize
        AdjustSearchRowLayout()
    End Sub

    Private Sub SetTabStyle(btn As RoundedButton, active As Boolean)
        If active Then
            btn.BackColor = AppTheme.Primary
            btn.ForeColor = Color.White
            btn.BorderThickness = 0
        Else
            btn.BackColor = Color.White
            btn.ForeColor = Color.FromArgb(71, 85, 105)
            btn.BorderColor = Color.FromArgb(203, 213, 225)
            btn.BorderThickness = 1
        End If
    End Sub

    Private Sub UpdateFilterButtonVisual()
        If Not btnFilter.Visible Then Return
        Dim cnt As Integer = 0
        Select Case _activeTab
            Case AcademicTab.Kelas
                If _fltKelasJurusanId > 0 Then cnt += 1
                If _fltKelasProdiId > 0 Then cnt += 1
            Case AcademicTab.MataKuliah
                If _fltMatkulJurusan <> "" Then cnt += 1
                If _fltMatkulProdi <> "" Then cnt += 1
            Case AcademicTab.Pengampuan
                If _fltPengPeriodeId > 0 Then cnt += 1
                If _fltPengKelasId > 0 Then cnt += 1
        End Select

        If cnt > 0 Then
            btnFilter.Text = "Filter (" & cnt & ")  ▾"
            btnFilter.BackColor = Color.FromArgb(238, 245, 255)
            btnFilter.ForeColor = AppTheme.Primary
        Else
            btnFilter.Text = "Filter  ▾"
            btnFilter.BackColor = Color.White
            btnFilter.ForeColor = Color.FromArgb(30, 41, 59)
        End If
    End Sub

#End Region

#Region "Muat & Render Data Per Tab"

    Private Sub MuatDataTabAktif()
        Select Case _activeTab
            Case AcademicTab.Periode : MuatDataPeriode()
            Case AcademicTab.Kelas : MuatDataKelas()
            Case AcademicTab.MataKuliah : MuatDataMatkul()
            Case AcademicTab.Pengampuan : MuatDataPengampuan()
        End Select
    End Sub

    Private Sub MuatDataPeriode()
        Dim kw As String = txtCari.Text.Trim()
        _dataPeriode = DataAkademikController.GetDaftarPeriode(kw)

        Dim aktifPeriode = _dataPeriode.FirstOrDefault(Function(x) x.Status.ToLowerInvariant() = "aktif")
        lblActiveCount.Text = If(aktifPeriode IsNot Nothing,
                                 "PERIODE AKTIF : " & aktifPeriode.NamaPeriode.ToUpper(),
                                 "PERIODE AKADEMIK : " & _dataPeriode.Count & " DATA")

        RenderPagePeriode()
    End Sub

    Private Sub RenderPagePeriode()
        Dim pageItems = Paginate(_dataPeriode, "periode")

        gridPeriode.Rows.Clear()
        For Each p In pageItems
            Dim periodeText As String = p.TahunAjaran & "|Semester " & KapitalAwal(p.Semester)
            Dim kalender As String = p.TanggalMulai.ToString("dd MMM yyyy") & " - " & p.TanggalSelesai.ToString("dd MMM yyyy")
            Dim jadwalText As String = p.RentangWaktuText & "|Kalender: " & kalender
            Dim statusEdom As String = p.StatusEdom.ToLowerInvariant()
            Dim bisaBukaKembali As Boolean = Date.Today < p.TanggalSelesai.Date AndAlso
                                             (Not p.TanggalTutupEdom.HasValue OrElse Date.Today <= p.TanggalTutupEdom.Value.Date)
            Dim aksiEdom As String = "Belum Dibuka"
            Dim bisaKlik As Boolean = False
            If statusEdom = "dibuka" Then
                aksiEdom = "Kirim Hasil"
                bisaKlik = True
            ElseIf statusEdom = "ditutup" Then
                If bisaBukaKembali Then
                    aksiEdom = "Buka Kembali"
                    bisaKlik = True
                Else
                    aksiEdom = "Kirim Hasil"
                    bisaKlik = True
                End If
            ElseIf statusEdom = "dipublikasi" Then
                If bisaBukaKembali Then
                    aksiEdom = "Buka Kembali"
                    bisaKlik = True
                Else
                    aksiEdom = "Dipublikasi"
                    bisaKlik = False
                End If
            End If
            Dim instrLabel As String = If(String.IsNullOrWhiteSpace(p.NamaInstrumenEdom) OrElse p.NamaInstrumenEdom = "-", "Instrumen Standar", p.NamaInstrumenEdom)
            Dim rowIndex = gridPeriode.Rows.Add(
                periodeText,
                instrLabel,
                jadwalText,
                p.StatusPeriodeText,
                p.StatusEdomText,
                aksiEdom,
                ""
            )
            gridPeriode.Rows(rowIndex).Tag = p
            gridPeriode.Rows(rowIndex).Cells("colFinalisasi").ReadOnly = Not bisaKlik
        Next
        gridPeriode.ClearSelection()
        UpdatePeriodeSelectionInfo()
    End Sub

    Private Sub UpdatePeriodeSelectionInfo()
        If _activeTab <> AcademicTab.Periode Then Return
        If gridPeriode.SelectedRows.Count > 0 Then
            Dim p = TryCast(gridPeriode.SelectedRows(0).Tag, PeriodeAkademikDetailModel)
            If p IsNot Nothing Then
                lblTabInfo.Text = "Terpilih: " & p.NamaPeriode & "  •  Status: " & p.StatusPeriodeText
                Return
            End If
        End If
        lblTabInfo.Text = "Daftar Periode Akademik (Klik baris untuk memilih)"
    End Sub

    Private Sub gridPeriode_SelectionChanged(sender As Object, e As EventArgs) Handles gridPeriode.SelectionChanged
        UpdatePeriodeSelectionInfo()
    End Sub

    Private Sub MuatDataKelas()
        Dim kw As String = txtCari.Text.Trim()
        _dataKelas = DataAkademikController.GetDaftarKelas(_fltKelasJurusanId, _fltKelasProdiId, kw)
        lblActiveCount.Text = "TOTAL KELAS TERDAFTAR : " & _dataKelas.Count & " KELAS"
        RenderPageKelas()
    End Sub

    Private Sub RenderPageKelas()
        Dim pageItems = Paginate(_dataKelas, "kelas")

        gridKelas.Rows.Clear()
        For Each k In pageItems
            Dim rowIndex = gridKelas.Rows.Add(
                k.NamaKelas & "|" & k.NamaProdi,
                k.NamaJurusan,
                k.JumlahMahasiswa & " Mahasiswa",
                ""
            )
            gridKelas.Rows(rowIndex).Tag = k
        Next
        gridKelas.ClearSelection()
    End Sub

    Private Sub MuatDataMatkul()
        Dim kw As String = txtCari.Text.Trim()
        _dataMatkul = DataAkademikController.GetDaftarMataKuliah(kw)
        lblActiveCount.Text = "TOTAL MATA KULIAH : " & _dataMatkul.Count & " MK"
        RenderPageMatkul()
    End Sub

    Private Sub RenderPageMatkul()
        Dim filtered As IEnumerable(Of MataKuliahDetailModel) = _dataMatkul
        If Not String.IsNullOrEmpty(_fltMatkulJurusan) Then
            filtered = filtered.Where(Function(m) String.Equals(m.NamaJurusan, _fltMatkulJurusan, StringComparison.OrdinalIgnoreCase))
        End If
        If Not String.IsNullOrEmpty(_fltMatkulProdi) Then
            filtered = filtered.Where(Function(m) String.Equals(m.NamaProdi, _fltMatkulProdi, StringComparison.OrdinalIgnoreCase))
        End If

        Dim list = filtered.ToList()
        Dim pageItems = Paginate(list, "mata kuliah")

        gridMatkul.Rows.Clear()
        For Each m In pageItems
            Dim prodi As String = If(String.IsNullOrEmpty(m.NamaProdi), "-", m.NamaProdi)
            Dim jur As String = If(String.IsNullOrEmpty(m.NamaJurusan), "-", m.NamaJurusan)
            Dim rowIndex = gridMatkul.Rows.Add(
                m.Nama & "|Kode: " & m.Kode,
                prodi & "|" & jur,
                m.SksText,
                ""
            )
            gridMatkul.Rows(rowIndex).Tag = m
        Next
        gridMatkul.ClearSelection()
    End Sub

    Private Sub MuatDataPengampuan()
        Dim kw As String = txtCari.Text.Trim()
        _dataPengampuan = DataAkademikController.GetDaftarPengampuan(_fltPengPeriodeId, _fltPengKelasId, kw)
        lblActiveCount.Text = "TOTAL PENGAMPUAN : " & _dataPengampuan.Count & " PENGAMPUAN"
        RenderPagePengampuan()
    End Sub

    Private Sub RenderPagePengampuan()
        Dim pageItems = Paginate(_dataPengampuan, "pengampuan")

        gridPengampuan.Rows.Clear()
        For Each p In pageItems
            Dim rowIndex = gridPengampuan.Rows.Add(
                p.NamaDosen & "|" & p.NamaPeriode,
                p.NamaMataKuliah & "|" & p.KodeMataKuliah & " • Kelas " & p.NamaKelas,
                p.StatusTeamTeachingText,
                p.InfoFormulirText,
                ""
            )
            gridPengampuan.Rows(rowIndex).Tag = p
        Next
        gridPengampuan.ClearSelection()
    End Sub

    Private Function Paginate(Of T)(source As List(Of T), label As String) As List(Of T)
        Dim totalPages As Integer = Math.Max(1, CInt(Math.Ceiling(source.Count / CDbl(PageSize))))
        If _currentPage > totalPages Then _currentPage = totalPages
        If _currentPage < 1 Then _currentPage = 1

        paginationBar.UpdateState(_currentPage, PageSize, source.Count, label)
        Return source.Skip((_currentPage - 1) * PageSize).Take(PageSize).ToList()
    End Function

#End Region

#Region "Filter Popup Minimal per Tab"

    Private Sub ShowFilterPopup()
        If _activeTab = AcademicTab.Periode Then Return
        If _filterDropDown IsNot Nothing Then
            _filterDropDown.Close()
            _filterDropDown.Dispose()
            _filterDropDown = Nothing
        End If

        Dim pnl As New Panel() With {
            .BackColor = Color.White,
            .Padding = New Padding(14)
        }

        Select Case _activeTab
            Case AcademicTab.Periode
                pnl.Dispose()
                Return

            Case AcademicTab.Kelas
                pnl.Size = New Size(256, 184)
                Dim lblJur As New Label() With {.Text = "Jurusan", .Font = New Font("Segoe UI", 8.25F, FontStyle.Bold), .ForeColor = AppTheme.TextSecondary, .AutoSize = True, .Location = New Point(14, 12)}
                Dim cmbJur As New ComboBox() With {.DropDownStyle = ComboBoxStyle.DropDownList, .Font = New Font("Segoe UI", 9.0F), .Location = New Point(14, 30), .Size = New Size(228, 24)}
                Dim listJur As New List(Of DropdownItemModel) From {New DropdownItemModel(0, "Semua Jurusan")}
                listJur.AddRange(DataAkademikController.GetPilihanJurusan())
                cmbJur.DisplayMember = "Value" : cmbJur.ValueMember = "Key" : cmbJur.DataSource = listJur
                FormHelper.SetSelectedId(cmbJur, _fltKelasJurusanId)

                Dim lblProdi As New Label() With {.Text = "Program Studi", .Font = New Font("Segoe UI", 8.25F, FontStyle.Bold), .ForeColor = AppTheme.TextSecondary, .AutoSize = True, .Location = New Point(14, 66)}
                Dim cmbProdi As New ComboBox() With {.DropDownStyle = ComboBoxStyle.DropDownList, .Font = New Font("Segoe UI", 9.0F), .Location = New Point(14, 84), .Size = New Size(228, 24)}
                Dim bindProdi = Sub(jurId As Long)
                                    Dim lp As New List(Of DropdownItemModel) From {New DropdownItemModel(0, "Semua Program Studi")}
                                    lp.AddRange(If(jurId > 0, DataAkademikController.GetPilihanProdiByJurusan(jurId), DataAkademikController.GetPilihanProdi()))
                                    cmbProdi.DisplayMember = "Value" : cmbProdi.ValueMember = "Key" : cmbProdi.DataSource = lp
                                End Sub
                bindProdi(_fltKelasJurusanId)
                FormHelper.SetSelectedId(cmbProdi, _fltKelasProdiId)
                AddHandler cmbJur.SelectedIndexChanged, Sub() bindProdi(FormHelper.GetSelectedId(cmbJur))

                AddFilterActionButtons(pnl, 130,
                    Sub()
                        _fltKelasJurusanId = 0 : _fltKelasProdiId = 0
                        UpdateFilterButtonVisual()
                        _currentPage = 1
                        MuatDataKelas()
                    End Sub,
                    Sub()
                        _fltKelasJurusanId = FormHelper.GetSelectedId(cmbJur)
                        _fltKelasProdiId = FormHelper.GetSelectedId(cmbProdi)
                        UpdateFilterButtonVisual()
                        _currentPage = 1
                        MuatDataKelas()
                    End Sub)
                pnl.Controls.AddRange({lblJur, cmbJur, lblProdi, cmbProdi})

            Case AcademicTab.MataKuliah
                pnl.Size = New Size(256, 184)
                Dim lblJur As New Label() With {.Text = "Jurusan", .Font = New Font("Segoe UI", 8.25F, FontStyle.Bold), .ForeColor = AppTheme.TextSecondary, .AutoSize = True, .Location = New Point(14, 12)}
                Dim cmbJur As New ComboBox() With {.DropDownStyle = ComboBoxStyle.DropDownList, .Font = New Font("Segoe UI", 9.0F), .Location = New Point(14, 30), .Size = New Size(228, 24)}
                cmbJur.Items.Add("Semua Jurusan")
                For Each j In _dataMatkul.Select(Function(x) x.NamaJurusan).Where(Function(s) Not String.IsNullOrWhiteSpace(s)).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(Function(s) s)
                    cmbJur.Items.Add(j)
                Next
                cmbJur.SelectedIndex = Math.Max(0, cmbJur.Items.IndexOf(_fltMatkulJurusan))

                Dim lblProdi As New Label() With {.Text = "Program Studi", .Font = New Font("Segoe UI", 8.25F, FontStyle.Bold), .ForeColor = AppTheme.TextSecondary, .AutoSize = True, .Location = New Point(14, 66)}
                Dim cmbProdi As New ComboBox() With {.DropDownStyle = ComboBoxStyle.DropDownList, .Font = New Font("Segoe UI", 9.0F), .Location = New Point(14, 84), .Size = New Size(228, 24)}
                cmbProdi.Items.Add("Semua Program Studi")
                For Each p In _dataMatkul.Select(Function(x) x.NamaProdi).Where(Function(s) Not String.IsNullOrWhiteSpace(s)).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(Function(s) s)
                    cmbProdi.Items.Add(p)
                Next
                cmbProdi.SelectedIndex = Math.Max(0, cmbProdi.Items.IndexOf(_fltMatkulProdi))

                AddFilterActionButtons(pnl, 130,
                    Sub()
                        _fltMatkulJurusan = "" : _fltMatkulProdi = ""
                        UpdateFilterButtonVisual()
                        _currentPage = 1
                        RenderPageMatkul()
                    End Sub,
                    Sub()
                        _fltMatkulJurusan = If(cmbJur.SelectedIndex > 0, cmbJur.SelectedItem.ToString(), "")
                        _fltMatkulProdi = If(cmbProdi.SelectedIndex > 0, cmbProdi.SelectedItem.ToString(), "")
                        UpdateFilterButtonVisual()
                        _currentPage = 1
                        RenderPageMatkul()
                    End Sub)
                pnl.Controls.AddRange({lblJur, cmbJur, lblProdi, cmbProdi})

            Case AcademicTab.Pengampuan
                pnl.Size = New Size(256, 184)
                Dim lblPer As New Label() With {.Text = "Periode Akademik", .Font = New Font("Segoe UI", 8.25F, FontStyle.Bold), .ForeColor = AppTheme.TextSecondary, .AutoSize = True, .Location = New Point(14, 12)}
                Dim cmbPer As New ComboBox() With {.DropDownStyle = ComboBoxStyle.DropDownList, .Font = New Font("Segoe UI", 9.0F), .Location = New Point(14, 30), .Size = New Size(228, 24)}
                Dim listPer As New List(Of DropdownItemModel) From {New DropdownItemModel(0, "Semua Periode")}
                listPer.AddRange(DataAkademikController.GetPilihanPeriode())
                cmbPer.DisplayMember = "Value" : cmbPer.ValueMember = "Key" : cmbPer.DataSource = listPer
                FormHelper.SetSelectedId(cmbPer, _fltPengPeriodeId)

                Dim lblKls As New Label() With {.Text = "Kelas", .Font = New Font("Segoe UI", 8.25F, FontStyle.Bold), .ForeColor = AppTheme.TextSecondary, .AutoSize = True, .Location = New Point(14, 66)}
                Dim cmbKls As New ComboBox() With {.DropDownStyle = ComboBoxStyle.DropDownList, .Font = New Font("Segoe UI", 9.0F), .Location = New Point(14, 84), .Size = New Size(228, 24)}
                Dim listKls As New List(Of DropdownItemModel) From {New DropdownItemModel(0, "Semua Kelas")}
                listKls.AddRange(DataAkademikController.GetPilihanKelas())
                cmbKls.DisplayMember = "Value" : cmbKls.ValueMember = "Key" : cmbKls.DataSource = listKls
                FormHelper.SetSelectedId(cmbKls, _fltPengKelasId)

                AddFilterActionButtons(pnl, 130,
                    Sub()
                        _fltPengPeriodeId = 0 : _fltPengKelasId = 0
                        UpdateFilterButtonVisual()
                        _currentPage = 1
                        MuatDataPengampuan()
                    End Sub,
                    Sub()
                        _fltPengPeriodeId = FormHelper.GetSelectedId(cmbPer)
                        _fltPengKelasId = FormHelper.GetSelectedId(cmbKls)
                        UpdateFilterButtonVisual()
                        _currentPage = 1
                        MuatDataPengampuan()
                    End Sub)
                pnl.Controls.AddRange({lblPer, cmbPer, lblKls, cmbKls})
        End Select

        Dim host As New ToolStripControlHost(pnl) With {.Margin = Padding.Empty, .Padding = Padding.Empty, .AutoSize = False, .Size = pnl.Size}
        _filterDropDown = New ToolStripDropDown() With {.Padding = New Padding(1), .BackColor = Color.FromArgb(203, 213, 225)}
        _filterDropDown.Items.Add(host)

        Dim xOffset As Integer = btnFilter.Width - _filterDropDown.Width
        _filterDropDown.Show(btnFilter, New Point(xOffset, btnFilter.Height + 4))
    End Sub

    Private Sub AddFilterActionButtons(pnl As Panel, y As Integer, onReset As Action, onApply As Action)
        Dim btnReset As New RoundedButton() With {
            .Text = "Reset",
            .BackColor = Color.White,
            .ForeColor = AppTheme.TextSecondary,
            .BorderColor = Color.FromArgb(203, 213, 225),
            .BorderThickness = 1,
            .CornerRadius = 7,
            .ShowShadow = False,
            .Font = New Font("Segoe UI", 8.5F, FontStyle.Bold),
            .Location = New Point(14, y),
            .Size = New Size(90, 32)
        }
        AddHandler btnReset.Click, Sub()
                                       onReset()
                                       _filterDropDown?.Close()
                                   End Sub

        Dim btnTerapkan As New RoundedButton() With {
            .Text = "Terapkan",
            .BackColor = AppTheme.Primary,
            .ForeColor = Color.White,
            .CornerRadius = 7,
            .ShowShadow = False,
            .Font = New Font("Segoe UI", 8.5F, FontStyle.Bold),
            .Location = New Point(112, y),
            .Size = New Size(130, 32)
        }
        AddHandler btnTerapkan.Click, Sub()
                                          onApply()
                                          _filterDropDown?.Close()
                                      End Sub

        pnl.Controls.Add(btnReset)
        pnl.Controls.Add(btnTerapkan)
    End Sub

#End Region

#Region "Operasi CRUD"

    Private Sub TambahDataAktif()
        Select Case _activeTab
            Case AcademicTab.Periode
                Using dlg As New FormPeriodeAkademik()
                    If dlg.ShowDialog(FindForm()) = DialogResult.OK Then
                        SyncHeaderPeriod()
                        MuatDataPeriode()
                    End If
                End Using
            Case AcademicTab.Kelas
                Using dlg As New FormKelas()
                    If dlg.ShowDialog(FindForm()) = DialogResult.OK Then MuatDataKelas()
                End Using
            Case AcademicTab.MataKuliah
                Using dlg As New FormMataKuliah()
                    If dlg.ShowDialog(FindForm()) = DialogResult.OK Then MuatDataMatkul()
                End Using
            Case AcademicTab.Pengampuan
                Using dlg As New FormPengampuan()
                    If dlg.ShowDialog(FindForm()) = DialogResult.OK Then MuatDataPengampuan()
                End Using
        End Select
    End Sub

    Private Sub SyncHeaderPeriod()
        Dim mainFrm = TryCast(FindForm(), MainForm)
        If mainFrm IsNot Nothing Then
            mainFrm.RefreshHeaderPeriod()
        Else
            AppSession.RefreshAcademicPeriod()
        End If
    End Sub

    Private Sub EditPeriode(p As PeriodeAkademikDetailModel)
        If p Is Nothing Then Return
        Using dlg As New FormPeriodeAkademik(p)
            If dlg.ShowDialog(FindForm()) = DialogResult.OK Then
                SyncHeaderPeriod()
                MuatDataPeriode()
            End If
        End Using
    End Sub

    Private Sub HapusPeriode(p As PeriodeAkademikDetailModel)
        If p Is Nothing Then Return
        If Not FormHelper.Confirm("Hapus periode akademik " & p.NamaPeriode & "?", "Hapus Periode") Then Return
        Dim hasil = DataAkademikController.HapusPeriodeAkademik(p.Id)
        If hasil.Success Then
            SyncHeaderPeriod()
            FormHelper.ShowInfo(hasil.Message, "Berhasil")
            MuatDataPeriode()
        Else
            FormHelper.ShowError(hasil.Message, "Gagal Menghapus")
        End If
    End Sub

    Private _isFinalizing As Boolean = False

    Private Sub KirimHasilEdom(p As PeriodeAkademikDetailModel)
        If p Is Nothing OrElse _isFinalizing Then Return
        Dim statusEdom As String = If(p.StatusEdom, "").ToLowerInvariant()
        Dim bisaBukaKembali As Boolean = Date.Today < p.TanggalSelesai.Date AndAlso
                                         (Not p.TanggalTutupEdom.HasValue OrElse Date.Today <= p.TanggalTutupEdom.Value.Date)

        If (statusEdom = "ditutup" OrElse statusEdom = "dipublikasi") AndAlso bisaBukaKembali Then
            If Not FormHelper.Confirm(
                "Buka kembali pengisian EDOM untuk periode " & p.TahunAjaran & " Semester " &
                KapitalAwal(p.Semester) & "?" & vbCrLf & vbCrLf &
                "Alur ubah jadwal: Dipublikasi → Buka Kembali → Ubah Jadwal (hanya sebelum tanggal tutup EDOM berakhir dan sebelum tanggal selesai akademik).",
                "Buka Kembali EDOM") Then Return

            _isFinalizing = True
            Cursor = Cursors.WaitCursor
            Try
                Dim reopenResult = DataAkademikController.BukaKembaliEdom(p.Id)
                If reopenResult.Success Then
                    SyncHeaderPeriod()
                    FormHelper.ShowInfo(reopenResult.Message, "EDOM Dibuka Kembali")
                Else
                    FormHelper.ShowError(reopenResult.Message, "Gagal Membuka EDOM")
                End If
                MuatDataPeriode()
            Finally
                Cursor = Cursors.Default
                _isFinalizing = False
            End Try
            Return
        End If

        If statusEdom = "dipublikasi" Then
            FormHelper.ShowInfo("Hasil EDOM periode ini telah dipublikasi dan batas waktu perubahan telah berakhir.", "Sudah Dipublikasi")
            Return
        End If

        If statusEdom <> "dibuka" AndAlso statusEdom <> "ditutup" Then
            FormHelper.ShowWarning("Periode EDOM harus sudah dibuka sebelum hasil dapat dipublikasikan.")
            Return
        End If
        If Not FormHelper.Confirm(
            "Kirim seluruh hasil EDOM untuk periode " & p.TahunAjaran & " Semester " &
            KapitalAwal(p.Semester) & "?" & vbCrLf & vbCrLf &
            "Status EDOM akan ditutup, skor rata-rata & Fuzzy dihitung, lalu hasil dipublikasi bagi dosen.",
            "Finalisasi EDOM") Then Return

        _isFinalizing = True
        Cursor = Cursors.WaitCursor
        Try
            Dim result = DataAkademikController.FinalisasiHasilEdom(p.Id)
            If result.Success Then
                SyncHeaderPeriod()
                FormHelper.ShowInfo(result.Message, "Hasil Dipublikasi")
                MuatDataPeriode()
            Else
                FormHelper.ShowError(result.Message, "Gagal Mengirim Hasil")
                MuatDataPeriode()
            End If
        Finally
            Cursor = Cursors.Default
            _isFinalizing = False
        End Try
    End Sub

    Private Sub TampilkanMenuUbahStatusPeriode()
        If gridPeriode.SelectedRows.Count = 0 Then
            FormHelper.ShowWarning("Pilih salah satu periode pada tabel terlebih dahulu.")
            Return
        End If

        Dim p = TryCast(gridPeriode.SelectedRows(0).Tag, PeriodeAkademikDetailModel)
        If p Is Nothing Then Return

        If _statusPeriodeMenu Is Nothing Then
            _statusPeriodeMenu = New ContextMenuStrip() With {
                .Font = New Font("Segoe UI", 9.0F),
                .BackColor = Color.White
            }
        End If
        _statusPeriodeMenu.Items.Clear()

        Dim isAktif As Boolean = (p.Status.ToLowerInvariant() = "aktif")

        Dim itemAktif As New ToolStripMenuItem("●  Aktifkan Periode") With {
            .ForeColor = Color.FromArgb(21, 128, 61),
            .Enabled = Not isAktif
        }
        AddHandler itemAktif.Click, Sub() UbahStatusPeriode(p, True)

        Dim itemNonaktif As New ToolStripMenuItem("●  Nonaktifkan Periode") With {
            .ForeColor = Color.FromArgb(185, 28, 28),
            .Enabled = isAktif
        }
        AddHandler itemNonaktif.Click, Sub() UbahStatusPeriode(p, False)

        _statusPeriodeMenu.Items.Add(itemAktif)
        _statusPeriodeMenu.Items.Add(itemNonaktif)
        _statusPeriodeMenu.Show(btnSetAktif, New Point(0, btnSetAktif.Height + 4))
    End Sub

    Private Sub UbahStatusPeriode(p As PeriodeAkademikDetailModel, aktifkan As Boolean)
        If p Is Nothing Then Return
        If Date.Today >= p.TanggalSelesai.Date Then
            FormHelper.ShowWarning("Status periode tidak dapat diubah pada atau setelah tanggal selesai akademik.")
            Return
        End If
        If aktifkan Then
            If Not FormHelper.Confirm("Aktifkan periode " & p.NamaPeriode & "?" & vbCrLf & "Periode lain akan otomatis dinonaktifkan.", "Aktifkan Periode") Then Return
            Dim hasil = DataAkademikController.SetPeriodeAktif(p.Id)
            If hasil.Success Then
                SyncHeaderPeriod()
                FormHelper.ShowInfo(hasil.Message, "Periode Diaktifkan")
                MuatDataPeriode()
            Else
                FormHelper.ShowError(hasil.Message, "Gagal Mengaktifkan")
            End If
        Else
            If Not FormHelper.Confirm("Nonaktifkan periode " & p.NamaPeriode & "?" & vbCrLf & "Mahasiswa tidak akan dapat mengisi EDOM hingga ada periode yang diaktifkan kembali.", "Nonaktifkan Periode") Then Return
            Dim hasil = DataAkademikController.SetPeriodeNonaktif(p.Id)
            If hasil.Success Then
                SyncHeaderPeriod()
                FormHelper.ShowInfo(hasil.Message, "Periode Dinonaktifkan")
                MuatDataPeriode()
            Else
                FormHelper.ShowError(hasil.Message, "Gagal Menonaktifkan")
            End If
        End If
    End Sub

    Private Sub BukaPindahKelasMahasiswa()
        Dim selectedKelasId As Long = 0
        If gridKelas.CurrentRow IsNot Nothing AndAlso gridKelas.CurrentRow.Selected Then
            Dim k = TryCast(gridKelas.CurrentRow.Tag, KelasDetailModel)
            If k IsNot Nothing Then selectedKelasId = k.Id
        End If
        Using dlg As New FormPerbaruiKelasMahasiswa(selectedKelasId)
            If dlg.ShowDialog(FindForm()) = DialogResult.OK Then
                MuatDataKelas()
            End If
        End Using
    End Sub

    Private Sub EditKelas(k As KelasDetailModel)
        If k Is Nothing Then Return
        Using dlg As New FormKelas(k)
            If dlg.ShowDialog(FindForm()) = DialogResult.OK Then MuatDataKelas()
        End Using
    End Sub

    Private Sub HapusKelas(k As KelasDetailModel)
        If k Is Nothing Then Return
        If Not FormHelper.Confirm("Hapus kelas " & k.NamaKelas & " (" & k.NamaProdi & ")?", "Hapus Kelas") Then Return
        Dim hasil = DataAkademikController.HapusKelas(k.Id)
        If hasil.Success Then
            FormHelper.ShowInfo(hasil.Message, "Berhasil")
            MuatDataKelas()
        Else
            FormHelper.ShowError(hasil.Message, "Gagal Menghapus")
        End If
    End Sub

    Private Sub EditMatkul(m As MataKuliahDetailModel)
        If m Is Nothing Then Return
        Using dlg As New FormMataKuliah(m)
            If dlg.ShowDialog(FindForm()) = DialogResult.OK Then MuatDataMatkul()
        End Using
    End Sub

    Private Sub HapusMatkul(m As MataKuliahDetailModel)
        If m Is Nothing Then Return
        If Not FormHelper.Confirm("Hapus mata kuliah " & m.Kode & " - " & m.Nama & "?", "Hapus Mata Kuliah") Then Return
        Dim hasil = DataAkademikController.HapusMataKuliah(m.Id)
        If hasil.Success Then
            FormHelper.ShowInfo(hasil.Message, "Berhasil")
            MuatDataMatkul()
        Else
            FormHelper.ShowError(hasil.Message, "Gagal Menghapus")
        End If
    End Sub

    Private Sub EditPengampuan(p As PengampuanDetailModel)
        If p Is Nothing Then Return
        Using dlg As New FormPengampuan(p)
            If dlg.ShowDialog(FindForm()) = DialogResult.OK Then MuatDataPengampuan()
        End Using
    End Sub

    Private Sub HapusPengampuan(p As PengampuanDetailModel)
        If p Is Nothing Then Return
        Dim pesan As String = "Hapus penetapan pengampuan " & p.NamaDosen & " (" & p.NamaMataKuliah & " - " & p.NamaKelas & ")?"
        If Not FormHelper.Confirm(pesan, "Hapus Pengampuan") Then Return
        Dim hasil = DataAkademikController.HapusPengampuan(p.Id)
        If hasil.Success Then
            FormHelper.ShowInfo(hasil.Message, "Berhasil")
            MuatDataPengampuan()
        Else
            FormHelper.ShowError(hasil.Message, "Gagal Menghapus")
        End If
    End Sub

#End Region

#Region "Event Handlers"
    Private Sub gridPeriode_CellPainting(sender As Object, e As DataGridViewCellPaintingEventArgs) Handles gridPeriode.CellPainting
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Return
        If gridPeriode.Columns(e.ColumnIndex).Name <> "colFinalisasi" Then Return

        e.PaintBackground(e.ClipBounds, True)

        Dim teks As String = Convert.ToString(e.FormattedValue)
        Dim fill, border, fore As Color

        Select Case teks
            Case "Kirim Hasil"          ' aktif: biru solid
                fill = AppTheme.Primary
                border = AppTheme.Primary
                fore = Color.White
            Case "Buka Kembali"         ' aktif (dapat dibuka kembali): hijau lembut
                fill = Color.FromArgb(220, 252, 231)
                border = Color.FromArgb(134, 239, 172)
                fore = Color.FromArgb(21, 128, 61)
            Case "Dipublikasi"          ' selesai: hijau lembut
                teks = "✓ Dipublikasi"
                fill = Color.FromArgb(220, 252, 231)
                border = Color.FromArgb(134, 239, 172)
                fore = Color.FromArgb(21, 128, 61)
            Case Else                   ' belum dibuka / batas waktu: abu-abu
                fill = Color.FromArgb(241, 245, 249)
                border = Color.FromArgb(226, 232, 240)
                fore = Color.FromArgb(148, 163, 184)
        End Select

        Dim r As New Rectangle(e.CellBounds.X + 10,
                           e.CellBounds.Y + (e.CellBounds.Height - 30) \ 2,
                           Math.Max(10, e.CellBounds.Width - 21), 29)

        RoundedHelper.HighQuality(e.Graphics)
        Using path = RoundedHelper.RoundedRectPath(r, 8)
            Using br As New SolidBrush(fill)
                e.Graphics.FillPath(br, path)
            End Using
            Using pen As New Pen(border, 1.25F)
                e.Graphics.DrawPath(pen, path)
            End Using
        End Using

        Using fBtn As New Font("Segoe UI", 8.5F, FontStyle.Bold)
            TextRenderer.DrawText(e.Graphics, teks, fBtn, r, fore,
                              TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis)
        End Using

        e.Handled = True
    End Sub

    Private Sub btnTabPeriode_Click(sender As Object, e As EventArgs) Handles btnTabPeriode.Click
        PilihTab(AcademicTab.Periode)
    End Sub

    Private Sub btnTabKelas_Click(sender As Object, e As EventArgs) Handles btnTabKelas.Click
        PilihTab(AcademicTab.Kelas)
    End Sub

    Private Sub btnTabMatkul_Click(sender As Object, e As EventArgs) Handles btnTabMatkul.Click
        PilihTab(AcademicTab.MataKuliah)
    End Sub

    Private Sub btnTabPengampuan_Click(sender As Object, e As EventArgs) Handles btnTabPengampuan.Click
        PilihTab(AcademicTab.Pengampuan)
    End Sub

    Private Sub btnCari_Click(sender As Object, e As EventArgs) Handles btnCari.Click
        _currentPage = 1
        MuatDataTabAktif()
    End Sub

    Private Sub txtCari_TextChanged(sender As Object, e As EventArgs) Handles txtCari.TextChanged
        If _suppressSearch Then Return
        _currentPage = 1
        MuatDataTabAktif()
    End Sub

    Private Sub txtCari_KeyDown(sender As Object, e As KeyEventArgs) Handles txtCari.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.Handled = True
            e.SuppressKeyPress = True
            _currentPage = 1
            MuatDataTabAktif()
        End If
    End Sub

    Private Sub btnFilter_Click(sender As Object, e As EventArgs) Handles btnFilter.Click
        ShowFilterPopup()
    End Sub

    Private Sub btnSetAktif_Click(sender As Object, e As EventArgs) Handles btnSetAktif.Click
        If _activeTab = AcademicTab.Periode Then
            TampilkanMenuUbahStatusPeriode()
        ElseIf _activeTab = AcademicTab.Kelas Then
            BukaPindahKelasMahasiswa()
        End If
    End Sub

    Private Sub Grid_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles gridPeriode.CellDoubleClick, gridKelas.CellDoubleClick, gridMatkul.CellDoubleClick, gridPengampuan.CellDoubleClick
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Return
        Dim grid = DirectCast(sender, DataGridView)
        Dim colName As String = grid.Columns(e.ColumnIndex).Name
        If colName = "colAksi" OrElse colName = "colFinalisasi" Then Return
        Dim tagObj = grid.Rows(e.RowIndex).Tag
        If grid Is gridPeriode Then
            EditPeriode(TryCast(tagObj, PeriodeAkademikDetailModel))
        ElseIf grid Is gridKelas Then
            EditKelas(TryCast(tagObj, KelasDetailModel))
        ElseIf grid Is gridMatkul Then
            EditMatkul(TryCast(tagObj, MataKuliahDetailModel))
        ElseIf grid Is gridPengampuan Then
            EditPengampuan(TryCast(tagObj, PengampuanDetailModel))
        End If
    End Sub

    Private Sub btnTambah_Click(sender As Object, e As EventArgs) Handles btnTambah.Click
        TambahDataAktif()
    End Sub

    Private Sub paginationBar_PageChanged(newPage As Integer) Handles paginationBar.PageChanged
        _currentPage = newPage
        Select Case _activeTab
            Case AcademicTab.Periode : RenderPagePeriode()
            Case AcademicTab.Kelas : RenderPageKelas()
            Case AcademicTab.MataKuliah : RenderPageMatkul()
            Case AcademicTab.Pengampuan : RenderPagePengampuan()
        End Select
    End Sub

    Private Sub Grid_CellMouseClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles gridPeriode.CellMouseClick, gridKelas.CellMouseClick, gridMatkul.CellMouseClick, gridPengampuan.CellMouseClick
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 OrElse e.Button <> MouseButtons.Left Then Return
        Dim grid = DirectCast(sender, DataGridView)
        If grid Is gridPeriode AndAlso grid.Columns(e.ColumnIndex).Name = "colFinalisasi" Then
            KirimHasilEdom(TryCast(grid.Rows(e.RowIndex).Tag, PeriodeAkademikDetailModel))
            Return
        End If
        If grid.Columns(e.ColumnIndex).Name <> "colAksi" Then Return

        Dim cellRect = grid.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, False)
        Dim action = GridHelper.GetEditDeleteAction(cellRect.Size, e.Location)
        Dim tagObj = grid.Rows(e.RowIndex).Tag

        If grid Is gridPeriode Then
            Dim item = TryCast(tagObj, PeriodeAkademikDetailModel)
            If action = "edit" Then
                EditPeriode(item)
            ElseIf action = "hapus" Then
                HapusPeriode(item)
            End If
        ElseIf grid Is gridKelas Then
            Dim item = TryCast(tagObj, KelasDetailModel)
            If action = "edit" Then
                EditKelas(item)
            ElseIf action = "hapus" Then
                HapusKelas(item)
            End If
        ElseIf grid Is gridMatkul Then
            Dim item = TryCast(tagObj, MataKuliahDetailModel)
            If action = "edit" Then
                EditMatkul(item)
            ElseIf action = "hapus" Then
                HapusMatkul(item)
            End If
        ElseIf grid Is gridPengampuan Then
            Dim item = TryCast(tagObj, PengampuanDetailModel)
            If action = "edit" Then
                EditPengampuan(item)
            ElseIf action = "hapus" Then
                HapusPengampuan(item)
            End If
        End If
    End Sub

    Private Sub Grid_CellMouseEnter(sender As Object, e As DataGridViewCellEventArgs) Handles gridPeriode.CellMouseEnter, gridKelas.CellMouseEnter, gridMatkul.CellMouseEnter, gridPengampuan.CellMouseEnter
        Dim grid = DirectCast(sender, DataGridView)
        If e.RowIndex >= 0 AndAlso e.ColumnIndex >= 0 AndAlso
           (grid.Columns(e.ColumnIndex).Name = "colAksi" OrElse
            (grid Is gridPeriode AndAlso grid.Columns(e.ColumnIndex).Name = "colFinalisasi" AndAlso
             Not grid.Rows(e.RowIndex).Cells(e.ColumnIndex).ReadOnly)) Then
            grid.Cursor = Cursors.Hand
        Else
            grid.Cursor = Cursors.Default
        End If
    End Sub

    Private Sub Grid_CellMouseLeave(sender As Object, e As EventArgs) Handles gridPeriode.CellMouseLeave, gridKelas.CellMouseLeave, gridMatkul.CellMouseLeave, gridPengampuan.CellMouseLeave
        DirectCast(sender, DataGridView).Cursor = Cursors.Default
    End Sub

#End Region

#Region "Bantuan"

    Private Shared Function KapitalAwal(teks As String) As String
        If String.IsNullOrEmpty(teks) Then Return "-"
        Return Char.ToUpper(teks(0)) & teks.Substring(1).ToLower()
    End Function

#End Region

End Class
