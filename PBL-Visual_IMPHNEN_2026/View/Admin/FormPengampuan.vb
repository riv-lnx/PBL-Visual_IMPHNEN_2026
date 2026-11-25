''' <summary>
''' Dialog Tambah / Edit penetapan pengampuan dosen.
''' Mengikuti hierarki akademik: Periode -> Jurusan -> Prodi -> Kelas -> Mata Kuliah -> Dosen.
''' Aturan Bisnis: Dosen dapat mengajar di lintas program studi asalkan masih dalam satu jurusan yang sama.
''' </summary>
Public Class FormPengampuan

#Region "Fields / State"

    Private ReadOnly _dataLama As PengampuanDetailModel
    Private ReadOnly _isNew As Boolean
    Private _isInitializing As Boolean = True

#End Region

#Region "Konstruktor & Inisialisasi"

    Public Sub New()
        Me.New(Nothing)
    End Sub

    Public Sub New(data As PengampuanDetailModel)
        InitializeComponent()

        _dataLama = data
        _isNew = (data Is Nothing)
        RoundedHelper.ApplyRegion(pnlAccent, 2)
        FormHelper.SetupModernModal(Me, pnlHeader, lblJudul, lblSubjudul)
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        DialogResult = DialogResult.Cancel
        Close()
    End Sub

    Private Sub FormPengampuan_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        MuatPilihanDropdown()

        If _isNew Then
            Dim pesanKurang As New List(Of String)()
            If cmbPeriode.Items.Count = 0 Then pesanKurang.Add("• Periode Akademik (buat di tab Periode)")
            If cmbJurusan.Items.Count = 0 Then pesanKurang.Add("• Jurusan")

            Dim totalDosenSistem As Integer = Math.Max(DataAkademikController.GetTotalDosen(), DataAkademikController.GetPilihanDosen(0).Count)
            If totalDosenSistem = 0 Then pesanKurang.Add("• Dosen Pengampu (tambahkan di menu Akun Dosen)")

            Dim totalProdiSistem As Integer = DataAkademikController.GetPilihanProdi().Count
            If totalProdiSistem = 0 Then pesanKurang.Add("• Program Studi")

            Dim totalKelasSistem As Integer = DataAkademikController.GetPilihanKelas().Count
            If totalKelasSistem = 0 Then pesanKurang.Add("• Kelas (buat di tab Kelas)")

            Dim totalMatkulSistem As Integer = DataAkademikController.GetPilihanMataKuliah().Count
            If totalMatkulSistem = 0 Then pesanKurang.Add("• Mata Kuliah (buat di tab Mata Kuliah)")

            If pesanKurang.Count > 0 Then
                FormHelper.ShowWarning("Data master berikut belum tersedia di database:" & vbCrLf & vbCrLf &
                                       String.Join(vbCrLf, pesanKurang) & vbCrLf & vbCrLf &
                                       "Silakan lengkapi data master tersebut sebelum menetapkan jadwal pengampuan.", "Data Master Belum Lengkap")
                BeginInvoke(New Action(Sub() Me.Close()))
                Return
            End If

            Text = "Tetapkan Pengampuan Dosen"
            lblJudul.Text = "Tetapkan Pengampuan Dosen"
            lblSubjudul.Text = "Dosen dapat mengajar di prodi berbeda asalkan masih dalam satu jurusan yang sama."

            ' Pilih periode aktif secara default
            Dim periodeAktif = DataAkademikController.GetPeriodeAktif()
            If periodeAktif IsNot Nothing Then
                FormHelper.SetSelectedId(cmbPeriode, periodeAktif.Id)
            End If

            ' Cari jurusan yang sudah memiliki dosen atau kelas agar dropdown terisi dengan tepat
            Dim defaultJurusanIdx As Integer = 0
            For i As Integer = 0 To cmbJurusan.Items.Count - 1
                Dim itemJ As DropdownItemModel = TryCast(cmbJurusan.Items(i), DropdownItemModel)
                If itemJ IsNot Nothing AndAlso itemJ.Key > 0 Then
                    If DataAkademikController.GetPilihanDosen(itemJ.Key).Count > 0 Then
                        defaultJurusanIdx = i
                        Exit For
                    End If
                End If
            Next

            If cmbJurusan.Items.Count > 0 Then
                cmbJurusan.SelectedIndex = defaultJurusanIdx
                PerbaruiPilihanProdiDanDosen()
            End If
        Else
            Text = "Edit Pengampuan Dosen"
            lblJudul.Text = "Edit Pengampuan Dosen"
            lblSubjudul.Text = "Mengubah data pengampuan " & _dataLama.NamaDosen & " - " & _dataLama.NamaMataKuliah

            ' Cari JurusanId dari kelas / prodi atau profil dosen
            Dim targetJurusanId As Long = 0
            Try
                Dim dtKelas = KelasModel.GetById(_dataLama.KelasId)
                If dtKelas.Rows.Count > 0 AndAlso dtKelas.Columns.Contains("jurusan_id") AndAlso dtKelas.Rows(0)("jurusan_id") IsNot DBNull.Value Then
                    targetJurusanId = Convert.ToInt64(dtKelas.Rows(0)("jurusan_id"))
                End If
            Catch
            End Try

            If targetJurusanId <= 0 Then
                Try
                    Dim dtDosen = DosenModel.GetById(_dataLama.DosenId)
                    If dtDosen.Rows.Count > 0 AndAlso dtDosen.Columns.Contains("jurusan_id") AndAlso dtDosen.Rows(0)("jurusan_id") IsNot DBNull.Value Then
                        targetJurusanId = Convert.ToInt64(dtDosen.Rows(0)("jurusan_id"))
                    End If
                Catch
                End Try
            End If

            If targetJurusanId > 0 Then
                FormHelper.SetSelectedId(cmbJurusan, targetJurusanId)
            End If

            PerbaruiPilihanProdiDanDosen()
            FormHelper.SetSelectedId(cmbProdi, _dataLama.ProgramStudiId)
            PerbaruiPilihanKelasDanMataKuliah()

            FormHelper.SetSelectedId(cmbPeriode, _dataLama.PeriodeAkademikId)
            FormHelper.SetSelectedId(cmbKelas, _dataLama.KelasId)
            FormHelper.SetSelectedId(cmbMataKuliah, _dataLama.MataKuliahId)

            ' Pastikan dosen yang sedang diedit selalu ada pada pilihan dropdown dosen
            Dim adaDosenLama As Boolean = False
            For Each item In cmbDosen.Items
                Dim dItem = TryCast(item, DropdownItemModel)
                If dItem IsNot Nothing AndAlso dItem.Key = _dataLama.DosenId Then
                    adaDosenLama = True
                    Exit For
                End If
            Next
            If Not adaDosenLama AndAlso _dataLama.DosenId > 0 Then
                Dim listDosen = TryCast(cmbDosen.DataSource, List(Of DropdownItemModel))
                If listDosen IsNot Nothing Then
                    listDosen.Add(New DropdownItemModel(_dataLama.DosenId, _dataLama.NamaDosen))
                    cmbDosen.DataSource = Nothing
                    cmbDosen.DisplayMember = "Value"
                    cmbDosen.ValueMember = "Key"
                    cmbDosen.DataSource = listDosen
                End If
            End If

            FormHelper.SetSelectedId(cmbDosen, _dataLama.DosenId)
        End If

        _isInitializing = False
    End Sub

    Private Sub FormPengampuan_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        If Not _isNew AndAlso _dataLama IsNot Nothing Then
            FormHelper.SetSelectedId(cmbPeriode, _dataLama.PeriodeAkademikId)
            FormHelper.SetSelectedId(cmbKelas, _dataLama.KelasId)
            FormHelper.SetSelectedId(cmbMataKuliah, _dataLama.MataKuliahId)
            FormHelper.SetSelectedId(cmbDosen, _dataLama.DosenId)
        End If
    End Sub

    Private Sub MuatPilihanDropdown()
        _isInitializing = True

        ' Periode
        cmbPeriode.DisplayMember = "Value"
        cmbPeriode.ValueMember = "Key"
        cmbPeriode.DataSource = DataAkademikController.GetPilihanPeriode()

        ' Jurusan
        cmbJurusan.DisplayMember = "Value"
        cmbJurusan.ValueMember = "Key"
        cmbJurusan.DataSource = DataAkademikController.GetPilihanJurusan()

        PerbaruiPilihanProdiDanDosen()
    End Sub

    Private Sub PerbaruiPilihanProdiDanDosen()
        Dim jurusanId As Long = FormHelper.GetSelectedId(cmbJurusan)

        ' Prodi di bawah jurusan terpilih
        cmbProdi.DisplayMember = "Value"
        cmbProdi.ValueMember = "Key"
        cmbProdi.DataSource = DataAkademikController.GetPilihanProdiByJurusan(jurusanId)

        ' Dosen di bawah jurusan yang sama (lintas prodi dalam 1 jurusan diizinkan)
        cmbDosen.DisplayMember = "Value"
        cmbDosen.ValueMember = "Key"
        cmbDosen.DataSource = DataAkademikController.GetPilihanDosen(jurusanId)

        PerbaruiPilihanKelasDanMataKuliah()
    End Sub

    Private Sub PerbaruiPilihanKelasDanMataKuliah()
        Dim jurusanId As Long = FormHelper.GetSelectedId(cmbJurusan)
        Dim prodiId As Long = FormHelper.GetSelectedId(cmbProdi)

        ' Kelas rombel per prodi
        cmbKelas.DisplayMember = "Value"
        cmbKelas.ValueMember = "Key"
        cmbKelas.DataSource = DataAkademikController.GetPilihanKelasByProdi(prodiId)

        ' Mata Kuliah per prodi / jurusan
        cmbMataKuliah.DisplayMember = "Value"
        cmbMataKuliah.ValueMember = "Key"
        cmbMataKuliah.DataSource = DataAkademikController.GetPilihanMataKuliah(prodiId, jurusanId)
    End Sub

    Private Sub cmbJurusan_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbJurusan.SelectedIndexChanged
        If Not _isInitializing Then
            PerbaruiPilihanProdiDanDosen()
        End If
    End Sub

    Private Sub cmbProdi_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbProdi.SelectedIndexChanged
        If Not _isInitializing Then
            PerbaruiPilihanKelasDanMataKuliah()
        End If
    End Sub

#End Region

#Region "Simpan"

    Private Sub Simpan()
        Dim periodeId As Long = FormHelper.GetSelectedId(cmbPeriode)
        Dim jurusanId As Long = FormHelper.GetSelectedId(cmbJurusan)
        Dim prodiId As Long = FormHelper.GetSelectedId(cmbProdi)
        Dim kelasId As Long = FormHelper.GetSelectedId(cmbKelas)
        Dim matkulId As Long = FormHelper.GetSelectedId(cmbMataKuliah)
        Dim dosenId As Long = FormHelper.GetSelectedId(cmbDosen)

        If periodeId <= 0 Then
            FormHelper.ShowWarning("Periode akademik wajib dipilih.")
            cmbPeriode.Focus()
            Return
        End If

        If jurusanId <= 0 Then
            FormHelper.ShowWarning("Jurusan wajib dipilih.")
            cmbJurusan.Focus()
            Return
        End If

        If prodiId <= 0 Then
            FormHelper.ShowWarning("Program studi wajib dipilih.")
            cmbProdi.Focus()
            Return
        End If

        If kelasId <= 0 Then
            FormHelper.ShowWarning("Kelas wajib dipilih.")
            cmbKelas.Focus()
            Return
        End If

        If matkulId <= 0 Then
            FormHelper.ShowWarning("Mata kuliah wajib dipilih.")
            cmbMataKuliah.Focus()
            Return
        End If

        If dosenId <= 0 Then
            FormHelper.ShowWarning("Dosen pengampu wajib dipilih." & vbCrLf &
                                   "Jika daftar dosen kosong, pastikan jurusan yang dipilih memiliki dosen terdaftar.", "Dosen Belum Dipilih")
            cmbDosen.Focus()
            Return
        End If

        Dim model As New PengampuanDetailModel With {
            .Id = If(_isNew, 0, _dataLama.Id),
            .PeriodeAkademikId = periodeId,
            .NamaPeriode = cmbPeriode.Text,
            .ProgramStudiId = prodiId,
            .NamaProdi = cmbProdi.Text,
            .KelasId = kelasId,
            .NamaKelas = cmbKelas.Text,
            .MataKuliahId = matkulId,
            .NamaMataKuliah = cmbMataKuliah.Text,
            .DosenId = dosenId,
            .NamaDosen = cmbDosen.Text
        }

        Dim hasil = DataAkademikController.SimpanPengampuan(model, _isNew)
        If hasil.Success Then
            FormHelper.ShowInfo(hasil.Message, "Berhasil")
            DialogResult = DialogResult.OK
            Close()
        Else
            FormHelper.ShowError(hasil.Message, "Gagal Menetapkan Pengampuan")
        End If
    End Sub

    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        Simpan()
    End Sub

    Private Sub btnBatal_Click(sender As Object, e As EventArgs) Handles btnBatal.Click
        DialogResult = DialogResult.Cancel
        Close()
    End Sub

#End Region

End Class
