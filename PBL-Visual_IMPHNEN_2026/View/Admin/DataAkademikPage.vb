''' <summary>
''' Halaman Data Akademik:
''' Mengelola 4 fitur utama akademik:
''' 1. Periode Akademik: Mengatur tahun ajaran dan semester. Hanya satu periode yang boleh berstatus aktif.
'''    Memilih instrumen EDOM yang dipakai, serta tanggal buka dan tutup pengisian.
''' 2. Kelas: Mengelola daftar kelas per program studi.
''' 3. Mata Kuliah: Mengelola daftar mata kuliah dan bobot SKS.
''' 4. Pengampuan: Menetapkan dosen yang mengajar mata kuliah tertentu di kelas tertentu pada suatu periode.
'''    Mendukung team teaching (satu kelas diajar >1 dosen), di mana tiap dosen menjadi satu formulir evaluasi tersendiri.
''' </summary>
Public Class DataAkademikPage

#Region "Tab Enums & State"

    Private Enum AcademicTab
        Periode
        Kelas
        MataKuliah
        Pengampuan
    End Enum

    Private _activeTab As AcademicTab = AcademicTab.Periode
    Private _isInitializing As Boolean = True

#End Region

#Region "Konstruktor & Inisialisasi"

    Public Sub New()
        InitializeComponent()
        SetupSemuaGrid()
    End Sub

    Private Sub SetupSemuaGrid()
        ' Grid Periode
        gridPeriode.Columns.Add("colTahunAjaran", "Tahun Ajaran")
        gridPeriode.Columns.Add("colSemester", "Semester")
        gridPeriode.Columns.Add("colStatusPeriode", "Status Periode")
        gridPeriode.Columns.Add("colInstrumen", "Instrumen EDOM")
        gridPeriode.Columns.Add("colStatusEdom", "Status EDOM")
        gridPeriode.Columns.Add("colJadwalEdom", "Jadwal Pengisian EDOM")
        gridPeriode.Columns.Add("colRentangKalender", "Rentang Kalender")

        gridPeriode.Columns("colTahunAjaran").FillWeight = 13
        gridPeriode.Columns("colSemester").FillWeight = 9
        gridPeriode.Columns("colStatusPeriode").FillWeight = 12
        gridPeriode.Columns("colInstrumen").FillWeight = 22
        gridPeriode.Columns("colStatusEdom").FillWeight = 11
        gridPeriode.Columns("colJadwalEdom").FillWeight = 18
        gridPeriode.Columns("colRentangKalender").FillWeight = 15

        ' Grid Kelas (Hierarki: Jurusan -> Program Studi -> Kelas)
        gridKelas.Columns.Add("colJurusanKelas", "Jurusan")
        gridKelas.Columns.Add("colProdiKelas", "Program Studi")
        gridKelas.Columns.Add("colNamaKelas", "Nama Kelas")
        gridKelas.Columns.Add("colJumlahMhs", "Jumlah Mahasiswa")

        gridKelas.Columns("colJurusanKelas").FillWeight = 28
        gridKelas.Columns("colProdiKelas").FillWeight = 32
        gridKelas.Columns("colNamaKelas").FillWeight = 22
        gridKelas.Columns("colJumlahMhs").FillWeight = 18

        ' Grid Mata Kuliah
        gridMatkul.Columns.Add("colJurusanMatkul", "Jurusan")
        gridMatkul.Columns.Add("colProdiMatkul", "Program Studi")
        gridMatkul.Columns.Add("colKodeMatkul", "Kode Mata Kuliah")
        gridMatkul.Columns.Add("colNamaMatkul", "Nama Mata Kuliah")
        gridMatkul.Columns.Add("colSksMatkul", "Bobot SKS")

        gridMatkul.Columns("colJurusanMatkul").FillWeight = 22
        gridMatkul.Columns("colProdiMatkul").FillWeight = 24
        gridMatkul.Columns("colKodeMatkul").FillWeight = 16
        gridMatkul.Columns("colNamaMatkul").FillWeight = 28
        gridMatkul.Columns("colSksMatkul").FillWeight = 10

        ' Grid Pengampuan
        gridPengampuan.Columns.Add("colPeriodePeng", "Periode")
        gridPengampuan.Columns.Add("colKelasPeng", "Kelas")
        gridPengampuan.Columns.Add("colMatkulPeng", "Mata Kuliah")
        gridPengampuan.Columns.Add("colDosenPeng", "Dosen Pengampu")
        gridPengampuan.Columns.Add("colTeamPeng", "Metode Pengajaran")
        gridPengampuan.Columns.Add("colFormulirPeng", "Formulir Evaluasi")

        gridPengampuan.Columns("colPeriodePeng").FillWeight = 13
        gridPengampuan.Columns("colKelasPeng").FillWeight = 9
        gridPengampuan.Columns("colMatkulPeng").FillWeight = 26
        gridPengampuan.Columns("colDosenPeng").FillWeight = 26
        gridPengampuan.Columns("colTeamPeng").FillWeight = 14
        gridPengampuan.Columns("colFormulirPeng").FillWeight = 12

        GridHelper.StyleGrid(gridPeriode)
        GridHelper.StyleGrid(gridKelas)
        GridHelper.StyleGrid(gridMatkul)
        GridHelper.StyleGrid(gridPengampuan)

        GridHelper.AttachStatusPills(gridPeriode, "colStatusPeriode", "colStatusEdom")
        GridHelper.AttachStatusPills(gridPengampuan, "colTeamPeng")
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
        MuatPilihanFilter()
        PilihTab(_activeTab)
    End Sub

    Private Sub MuatPilihanFilter()
        _isInitializing = True

        ' Filter Jurusan di tab Kelas
        Dim listJurusanKelas As New List(Of DropdownItemModel) From {
            New DropdownItemModel(0, "Semua Jurusan")
        }
        listJurusanKelas.AddRange(DataAkademikController.GetPilihanJurusan())
        cmbFilterJurusanKelas.DisplayMember = "Value"
        cmbFilterJurusanKelas.ValueMember = "Key"
        cmbFilterJurusanKelas.DataSource = listJurusanKelas

        ' Filter Prodi di tab Kelas (menyesuaikan Jurusan)
        PerbaruiFilterProdiKelas()

        ' Filter Periode di tab Pengampuan
        Dim listPeriodePeng As New List(Of DropdownItemModel) From {
            New DropdownItemModel(0, "Semua Periode")
        }
        listPeriodePeng.AddRange(DataAkademikController.GetPilihanPeriode())
        cmbFilterPeriodePeng.DisplayMember = "Value"
        cmbFilterPeriodePeng.ValueMember = "Key"
        cmbFilterPeriodePeng.DataSource = listPeriodePeng

        ' Filter Kelas di tab Pengampuan
        Dim listKelasPeng As New List(Of DropdownItemModel) From {
            New DropdownItemModel(0, "Semua Kelas")
        }
        listKelasPeng.AddRange(DataAkademikController.GetPilihanKelas())
        cmbFilterKelasPeng.DisplayMember = "Value"
        cmbFilterKelasPeng.ValueMember = "Key"
        cmbFilterKelasPeng.DataSource = listKelasPeng

        _isInitializing = False
    End Sub

    Private Sub PerbaruiFilterProdiKelas()
        Dim jurusanId As Long = FormHelper.GetSelectedId(cmbFilterJurusanKelas)
        Dim listProdiKelas As New List(Of DropdownItemModel) From {
            New DropdownItemModel(0, "Semua Program Studi")
        }
        If jurusanId > 0 Then
            listProdiKelas.AddRange(DataAkademikController.GetPilihanProdiByJurusan(jurusanId))
        Else
            listProdiKelas.AddRange(DataAkademikController.GetPilihanProdi())
        End If
        cmbFilterProdiKelas.DisplayMember = "Value"
        cmbFilterProdiKelas.ValueMember = "Key"
        cmbFilterProdiKelas.DataSource = listProdiKelas
    End Sub

#End Region

#Region "Manajemen Tab Navigasi"

    Private Sub PilihTab(tab As AcademicTab)
        _activeTab = tab

        ' Reset style tombol tab
        btnTabPeriode.BackColor = AppTheme.SurfaceMuted
        btnTabPeriode.ForeColor = AppTheme.TextSecondary
        btnTabKelas.BackColor = AppTheme.SurfaceMuted
        btnTabKelas.ForeColor = AppTheme.TextSecondary
        btnTabMatkul.BackColor = AppTheme.SurfaceMuted
        btnTabMatkul.ForeColor = AppTheme.TextSecondary
        btnTabPengampuan.BackColor = AppTheme.SurfaceMuted
        btnTabPengampuan.ForeColor = AppTheme.TextSecondary

        ' Sembunyikan panel filter & grid
        pnlFilterPeriode.Visible = False
        pnlFilterKelas.Visible = False
        pnlFilterMatkul.Visible = False
        pnlFilterPengampuan.Visible = False

        gridPeriode.Visible = False
        gridKelas.Visible = False
        gridMatkul.Visible = False
        gridPengampuan.Visible = False

        Select Case tab
            Case AcademicTab.Periode
                btnTabPeriode.BackColor = AppTheme.Primary
                btnTabPeriode.ForeColor = Color.White
                pnlFilterPeriode.Visible = True
                gridPeriode.Visible = True
                hdrAkademik.Title = "Periode Akademik (Hanya Satu Periode Aktif)"
                MuatDataPeriode()

            Case AcademicTab.Kelas
                btnTabKelas.BackColor = AppTheme.Primary
                btnTabKelas.ForeColor = Color.White
                pnlFilterKelas.Visible = True
                gridKelas.Visible = True
                hdrAkademik.Title = "Daftar Kelas per Program Studi"
                MuatDataKelas()

            Case AcademicTab.MataKuliah
                btnTabMatkul.BackColor = AppTheme.Primary
                btnTabMatkul.ForeColor = Color.White
                pnlFilterMatkul.Visible = True
                gridMatkul.Visible = True
                hdrAkademik.Title = "Daftar Master Mata Kuliah"
                MuatDataMatkul()

            Case AcademicTab.Pengampuan
                btnTabPengampuan.BackColor = AppTheme.Primary
                btnTabPengampuan.ForeColor = Color.White
                pnlFilterPengampuan.Visible = True
                gridPengampuan.Visible = True
                hdrAkademik.Title = "Penetapan Pengampuan Dosen (Mendukung Team Teaching)"
                MuatDataPengampuan()
        End Select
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

#End Region

#Region "Fitur 1: Periode Akademik"

    Private Sub MuatDataPeriode()
        Dim kw As String = txtCariPeriode.Text.Trim()
        Dim daftar = DataAkademikController.GetDaftarPeriode(kw)

        gridPeriode.Rows.Clear()
        For Each p In daftar
            Dim rentangKalender As String = p.TanggalMulai.ToString("dd MMM yyyy") & " s.d. " & p.TanggalSelesai.ToString("dd MMM yyyy")
            Dim rowIndex = gridPeriode.Rows.Add(
                p.TahunAjaran,
                KapitalAwal(p.Semester),
                p.StatusPeriodeText,
                If(String.IsNullOrEmpty(p.NamaInstrumenEdom), "Instrumen Standar", p.NamaInstrumenEdom),
                p.StatusEdomText,
                p.RentangWaktuText,
                rentangKalender
            )
            gridPeriode.Rows(rowIndex).Tag = p

            If p.Status.ToLower() = "aktif" Then
                gridPeriode.Rows(rowIndex).DefaultCellStyle.Font = New Font(gridPeriode.Font, FontStyle.Bold)
            End If
        Next

        GridHelper.EnableSorting(gridPeriode)
        gridPeriode.ClearSelection()
        hdrAkademik.SideText = daftar.Count & " periode terdaftar"
    End Sub

    Private Sub TambahPeriode()
        Using dlg As New FormPeriodeAkademik()
            If dlg.ShowDialog(FindForm()) = DialogResult.OK Then
                MuatDataPeriode()
                MuatPilihanFilter()
            End If
        End Using
    End Sub

    Private Sub EditPeriode()
        Dim terpilih = GetPeriodeTerpilih()
        If terpilih Is Nothing Then Return

        Using dlg As New FormPeriodeAkademik(terpilih)
            If dlg.ShowDialog(FindForm()) = DialogResult.OK Then
                MuatDataPeriode()
                MuatPilihanFilter()
            End If
        End Using
    End Sub

    Private Sub JadikanAktifPeriode()
        Dim terpilih = GetPeriodeTerpilih()
        If terpilih Is Nothing Then Return

        If terpilih.Status.ToLower() = "aktif" Then
            FormHelper.ShowInfo("Periode " & terpilih.NamaPeriode & " sudah berstatus aktif.")
            Return
        End If

        Dim pesan As String = "Aktifkan periode akademik berikut?" & vbCrLf & vbCrLf &
                              terpilih.NamaPeriode & vbCrLf & vbCrLf &
                              "Hanya satu periode yang boleh berstatus aktif. Periode lain yang aktif saat ini akan otomatis dinonaktifkan."
        If Not FormHelper.Confirm(pesan, "Aktifkan Periode Akademik") Then Return

        Dim hasil = DataAkademikController.SetPeriodeAktif(terpilih.Id)
        If hasil.Success Then
            FormHelper.ShowInfo(hasil.Message, "Periode Diaktifkan")
            MuatDataPeriode()
            MuatPilihanFilter()
        Else
            FormHelper.ShowError(hasil.Message, "Gagal Mengaktifkan")
        End If
    End Sub

    Private Sub HapusPeriode()
        Dim terpilih = GetPeriodeTerpilih()
        If terpilih Is Nothing Then Return

        Dim pesan As String = "Hapus periode akademik berikut?" & vbCrLf & vbCrLf &
                              terpilih.NamaPeriode & vbCrLf & vbCrLf &
                              "Data periode akademik akan dihapus permanen."
        If Not FormHelper.Confirm(pesan, "Hapus Periode") Then Return

        Dim hasil = DataAkademikController.HapusPeriodeAkademik(terpilih.Id)
        If hasil.Success Then
            FormHelper.ShowInfo(hasil.Message, "Berhasil")
            MuatDataPeriode()
            MuatPilihanFilter()
        Else
            FormHelper.ShowError(hasil.Message, "Gagal Menghapus")
        End If
    End Sub

    Private Function GetPeriodeTerpilih() As PeriodeAkademikDetailModel
        If gridPeriode.CurrentRow Is Nothing OrElse gridPeriode.CurrentRow.Index < 0 Then
            FormHelper.ShowWarning("Pilih salah satu periode pada tabel terlebih dahulu.")
            Return Nothing
        End If
        Return TryCast(gridPeriode.CurrentRow.Tag, PeriodeAkademikDetailModel)
    End Function

    Private Sub btnTambahPeriode_Click(sender As Object, e As EventArgs) Handles btnTambahPeriode.Click
        TambahPeriode()
    End Sub

    Private Sub btnEditPeriode_Click(sender As Object, e As EventArgs) Handles btnEditPeriode.Click
        EditPeriode()
    End Sub

    Private Sub btnSetAktifPeriode_Click(sender As Object, e As EventArgs) Handles btnSetAktifPeriode.Click
        JadikanAktifPeriode()
    End Sub

    Private Sub btnHapusPeriode_Click(sender As Object, e As EventArgs) Handles btnHapusPeriode.Click
        HapusPeriode()
    End Sub

    Private Sub btnRefreshPeriode_Click(sender As Object, e As EventArgs) Handles btnRefreshPeriode.Click
        txtCariPeriode.Clear()
        MuatDataPeriode()
    End Sub

    Private Sub txtCariPeriode_TextChanged(sender As Object, e As EventArgs) Handles txtCariPeriode.TextChanged
        MuatDataPeriode()
    End Sub

    Private Sub gridPeriode_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles gridPeriode.CellDoubleClick
        If e.RowIndex >= 0 Then EditPeriode()
    End Sub

#End Region

#Region "Fitur 2: Kelas per Program Studi"

    Private Sub MuatDataKelas()
        Dim jurusanId As Long = FormHelper.GetSelectedId(cmbFilterJurusanKelas)
        Dim prodiId As Long = FormHelper.GetSelectedId(cmbFilterProdiKelas)

        Dim kw As String = txtCariKelas.Text.Trim()
        Dim daftar = DataAkademikController.GetDaftarKelas(jurusanId, prodiId, kw)

        gridKelas.Rows.Clear()
        For Each k In daftar
            Dim rowIndex = gridKelas.Rows.Add(
                k.NamaJurusan,
                k.NamaProdi,
                k.NamaKelas,
                k.JumlahMahasiswa & " Mahasiswa"
            )
            gridKelas.Rows(rowIndex).Tag = k
        Next

        GridHelper.EnableSorting(gridKelas)
        gridKelas.ClearSelection()
        hdrAkademik.SideText = daftar.Count & " kelas terdaftar"
    End Sub

    Private Sub TambahKelas()
        Using dlg As New FormKelas()
            If dlg.ShowDialog(FindForm()) = DialogResult.OK Then
                MuatDataKelas()
                MuatPilihanFilter()
            End If
        End Using
    End Sub

    Private Sub EditKelas()
        Dim terpilih = GetKelasTerpilih()
        If terpilih Is Nothing Then Return

        Using dlg As New FormKelas(terpilih)
            If dlg.ShowDialog(FindForm()) = DialogResult.OK Then
                MuatDataKelas()
                MuatPilihanFilter()
            End If
        End Using
    End Sub

    Private Sub HapusKelas()
        Dim terpilih = GetKelasTerpilih()
        If terpilih Is Nothing Then Return

        Dim pesan As String = "Hapus kelas berikut?" & vbCrLf & vbCrLf &
                              terpilih.NamaKelas & " (" & terpilih.NamaProdi & ")"
        If Not FormHelper.Confirm(pesan, "Hapus Kelas") Then Return

        Dim hasil = DataAkademikController.HapusKelas(terpilih.Id)
        If hasil.Success Then
            FormHelper.ShowInfo(hasil.Message, "Berhasil")
            MuatDataKelas()
            MuatPilihanFilter()
        Else
            FormHelper.ShowError(hasil.Message, "Gagal Menghapus")
        End If
    End Sub

    Private Function GetKelasTerpilih() As KelasDetailModel
        If gridKelas.CurrentRow Is Nothing OrElse gridKelas.CurrentRow.Index < 0 Then
            FormHelper.ShowWarning("Pilih salah satu kelas pada tabel terlebih dahulu.")
            Return Nothing
        End If
        Return TryCast(gridKelas.CurrentRow.Tag, KelasDetailModel)
    End Function

    Private Sub btnTambahKelas_Click(sender As Object, e As EventArgs) Handles btnTambahKelas.Click
        TambahKelas()
    End Sub

    Private Sub btnEditKelas_Click(sender As Object, e As EventArgs) Handles btnEditKelas.Click
        EditKelas()
    End Sub

    Private Sub btnHapusKelas_Click(sender As Object, e As EventArgs) Handles btnHapusKelas.Click
        HapusKelas()
    End Sub

    Private Sub btnRefreshKelas_Click(sender As Object, e As EventArgs) Handles btnRefreshKelas.Click
        txtCariKelas.Clear()
        cmbFilterJurusanKelas.SelectedIndex = 0
        PerbaruiFilterProdiKelas()
        cmbFilterProdiKelas.SelectedIndex = 0
        MuatDataKelas()
    End Sub

    Private Sub cmbFilterJurusanKelas_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbFilterJurusanKelas.SelectedIndexChanged
        If Not _isInitializing Then
            PerbaruiFilterProdiKelas()
            MuatDataKelas()
        End If
    End Sub

    Private Sub cmbFilterProdiKelas_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbFilterProdiKelas.SelectedIndexChanged
        If Not _isInitializing Then MuatDataKelas()
    End Sub

    Private Sub txtCariKelas_TextChanged(sender As Object, e As EventArgs) Handles txtCariKelas.TextChanged
        MuatDataKelas()
    End Sub

    Private Sub gridKelas_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles gridKelas.CellDoubleClick
        If e.RowIndex >= 0 Then EditKelas()
    End Sub

#End Region

#Region "Fitur 3: Mata Kuliah"

    Private Sub MuatDataMatkul()
        Dim kw As String = txtCariMatkul.Text.Trim()
        Dim daftar = DataAkademikController.GetDaftarMataKuliah(kw)

        gridMatkul.Rows.Clear()
        For Each m In daftar
            Dim rowIndex = gridMatkul.Rows.Add(
                If(String.IsNullOrEmpty(m.NamaJurusan), "-", m.NamaJurusan),
                If(String.IsNullOrEmpty(m.NamaProdi), "-", m.NamaProdi),
                m.Kode,
                m.Nama,
                m.SksText
            )
            gridMatkul.Rows(rowIndex).Tag = m
        Next

        GridHelper.EnableSorting(gridMatkul)
        gridMatkul.ClearSelection()
        hdrAkademik.SideText = daftar.Count & " mata kuliah terdaftar"
    End Sub

    Private Sub TambahMatkul()
        Using dlg As New FormMataKuliah()
            If dlg.ShowDialog(FindForm()) = DialogResult.OK Then
                MuatDataMatkul()
            End If
        End Using
    End Sub

    Private Sub EditMatkul()
        Dim terpilih = GetMatkulTerpilih()
        If terpilih Is Nothing Then Return

        Using dlg As New FormMataKuliah(terpilih)
            If dlg.ShowDialog(FindForm()) = DialogResult.OK Then
                MuatDataMatkul()
            End If
        End Using
    End Sub

    Private Sub HapusMatkul()
        Dim terpilih = GetMatkulTerpilih()
        If terpilih Is Nothing Then Return

        Dim pesan As String = "Hapus mata kuliah berikut?" & vbCrLf & vbCrLf &
                              terpilih.Kode & " - " & terpilih.Nama
        If Not FormHelper.Confirm(pesan, "Hapus Mata Kuliah") Then Return

        Dim hasil = DataAkademikController.HapusMataKuliah(terpilih.Id)
        If hasil.Success Then
            FormHelper.ShowInfo(hasil.Message, "Berhasil")
            MuatDataMatkul()
        Else
            FormHelper.ShowError(hasil.Message, "Gagal Menghapus")
        End If
    End Sub

    Private Function GetMatkulTerpilih() As MataKuliahDetailModel
        If gridMatkul.CurrentRow Is Nothing OrElse gridMatkul.CurrentRow.Index < 0 Then
            FormHelper.ShowWarning("Pilih salah satu mata kuliah pada tabel terlebih dahulu.")
            Return Nothing
        End If
        Return TryCast(gridMatkul.CurrentRow.Tag, MataKuliahDetailModel)
    End Function

    Private Sub btnTambahMatkul_Click(sender As Object, e As EventArgs) Handles btnTambahMatkul.Click
        TambahMatkul()
    End Sub

    Private Sub btnEditMatkul_Click(sender As Object, e As EventArgs) Handles btnEditMatkul.Click
        EditMatkul()
    End Sub

    Private Sub btnHapusMatkul_Click(sender As Object, e As EventArgs) Handles btnHapusMatkul.Click
        HapusMatkul()
    End Sub

    Private Sub btnRefreshMatkul_Click(sender As Object, e As EventArgs) Handles btnRefreshMatkul.Click
        txtCariMatkul.Clear()
        MuatDataMatkul()
    End Sub

    Private Sub txtCariMatkul_TextChanged(sender As Object, e As EventArgs) Handles txtCariMatkul.TextChanged
        MuatDataMatkul()
    End Sub

    Private Sub gridMatkul_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles gridMatkul.CellDoubleClick
        If e.RowIndex >= 0 Then EditMatkul()
    End Sub

#End Region

#Region "Fitur 4: Pengampuan Dosen (Team Teaching)"

    Private Sub MuatDataPengampuan()
        Dim periodeId As Long = FormHelper.GetSelectedId(cmbFilterPeriodePeng)
        Dim kelasId As Long = FormHelper.GetSelectedId(cmbFilterKelasPeng)

        Dim kw As String = txtCariPeng.Text.Trim()
        Dim daftar = DataAkademikController.GetDaftarPengampuan(periodeId, kelasId, kw)

        gridPengampuan.Rows.Clear()
        For Each p In daftar
            Dim rowIndex = gridPengampuan.Rows.Add(
                p.NamaPeriode,
                p.NamaKelas,
                p.KodeMataKuliah & " - " & p.NamaMataKuliah,
                p.NamaDosen,
                p.StatusTeamTeachingText,
                p.InfoFormulirText
            )
            gridPengampuan.Rows(rowIndex).Tag = p
        Next

        GridHelper.EnableSorting(gridPengampuan)
        gridPengampuan.ClearSelection()
        hdrAkademik.SideText = daftar.Count & " penetapan pengampuan"
    End Sub

    Private Sub TambahPengampuan()
        Using dlg As New FormPengampuan()
            If dlg.ShowDialog(FindForm()) = DialogResult.OK Then
                MuatDataPengampuan()
            End If
        End Using
    End Sub

    Private Sub EditPengampuan()
        Dim terpilih = GetPengampuanTerpilih()
        If terpilih Is Nothing Then Return

        Using dlg As New FormPengampuan(terpilih)
            If dlg.ShowDialog(FindForm()) = DialogResult.OK Then
                MuatDataPengampuan()
            End If
        End Using
    End Sub

    Private Sub HapusPengampuan()
        Dim terpilih = GetPengampuanTerpilih()
        If terpilih Is Nothing Then Return

        Dim pesan As String = "Hapus penetapan pengampuan berikut?" & vbCrLf & vbCrLf &
                              terpilih.NamaDosen & vbCrLf &
                              "Mata Kuliah: " & terpilih.NamaMataKuliah & vbCrLf &
                              "Kelas: " & terpilih.NamaKelas & " (" & terpilih.NamaPeriode & ")" & vbCrLf & vbCrLf &
                              "Formulir evaluasi dosen ini akan dihapus dari mahasiswa terkait."
        If Not FormHelper.Confirm(pesan, "Hapus Pengampuan") Then Return

        Dim hasil = DataAkademikController.HapusPengampuan(terpilih.Id)
        If hasil.Success Then
            FormHelper.ShowInfo(hasil.Message, "Berhasil")
            MuatDataPengampuan()
        Else
            FormHelper.ShowError(hasil.Message, "Gagal Menghapus")
        End If
    End Sub

    Private Function GetPengampuanTerpilih() As PengampuanDetailModel
        If gridPengampuan.CurrentRow Is Nothing OrElse gridPengampuan.CurrentRow.Index < 0 Then
            FormHelper.ShowWarning("Pilih salah satu penetapan pengampuan pada tabel terlebih dahulu.")
            Return Nothing
        End If
        Return TryCast(gridPengampuan.CurrentRow.Tag, PengampuanDetailModel)
    End Function

    Private Sub btnTambahPeng_Click(sender As Object, e As EventArgs) Handles btnTambahPeng.Click
        TambahPengampuan()
    End Sub

    Private Sub btnEditPeng_Click(sender As Object, e As EventArgs) Handles btnEditPeng.Click
        EditPengampuan()
    End Sub

    Private Sub btnHapusPeng_Click(sender As Object, e As EventArgs) Handles btnHapusPeng.Click
        HapusPengampuan()
    End Sub

    Private Sub btnRefreshPeng_Click(sender As Object, e As EventArgs) Handles btnRefreshPeng.Click
        txtCariPeng.Clear()
        cmbFilterPeriodePeng.SelectedIndex = 0
        cmbFilterKelasPeng.SelectedIndex = 0
        MuatDataPengampuan()
    End Sub

    Private Sub cmbFilterPeriodePeng_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbFilterPeriodePeng.SelectedIndexChanged
        If Not _isInitializing Then MuatDataPengampuan()
    End Sub

    Private Sub cmbFilterKelasPeng_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbFilterKelasPeng.SelectedIndexChanged
        If Not _isInitializing Then MuatDataPengampuan()
    End Sub

    Private Sub txtCariPeng_TextChanged(sender As Object, e As EventArgs) Handles txtCariPeng.TextChanged
        MuatDataPengampuan()
    End Sub

    Private Sub gridPengampuan_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles gridPengampuan.CellDoubleClick
        If e.RowIndex >= 0 Then EditPengampuan()
    End Sub

#End Region

#Region "Bantuan"

    Private Shared Function KapitalAwal(teks As String) As String
        If String.IsNullOrEmpty(teks) Then Return "-"
        Return Char.ToUpper(teks(0)) & teks.Substring(1).ToLower()
    End Function

#End Region

End Class
