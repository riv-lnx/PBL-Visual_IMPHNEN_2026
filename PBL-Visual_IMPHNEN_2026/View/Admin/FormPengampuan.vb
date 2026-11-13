''' <summary>
''' Dialog Tambah / Edit penetapan pengampuan dosen.
''' Mendukung team teaching: satu kelas & mata kuliah dapat diajar lebih dari satu dosen,
''' di mana masing-masing dosen tersimpan sebagai satu formulir evaluasi tersendiri.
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
    End Sub

    Private Sub FormPengampuan_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        MuatPilihanDropdown()

        If _isNew Then
            Text = "Tetapkan Pengampuan Dosen"
            lblJudul.Text = "Tetapkan Pengampuan Dosen"
            lblSubjudul.Text = "Menetapkan dosen yang mengajar mata kuliah tertentu di kelas tertentu."

            ' Pilih periode aktif secara default
            Dim periodeAktif = AdminController.GetPeriodeAktif()
            If periodeAktif IsNot Nothing Then
                cmbPeriode.SelectedValue = periodeAktif.Id
            End If
        Else
            Text = "Edit Pengampuan Dosen"
            lblJudul.Text = "Edit Pengampuan Dosen"
            lblSubjudul.Text = "Mengubah data pengampuan " & _dataLama.NamaDosen & " - " & _dataLama.NamaMataKuliah

            cmbPeriode.SelectedValue = _dataLama.PeriodeAkademikId
            cmbProdi.SelectedValue = _dataLama.ProgramStudiId
            PerbaruiPilihanKelas()
            cmbKelas.SelectedValue = _dataLama.KelasId
            cmbMataKuliah.SelectedValue = _dataLama.MataKuliahId
            cmbDosen.SelectedValue = _dataLama.DosenId
        End If

        _isInitializing = False
    End Sub

    Private Sub MuatPilihanDropdown()
        _isInitializing = True

        ' Periode
        cmbPeriode.DisplayMember = "Value"
        cmbPeriode.ValueMember = "Key"
        cmbPeriode.DataSource = AdminController.GetPilihanPeriode()

        ' Prodi
        cmbProdi.DisplayMember = "Value"
        cmbProdi.ValueMember = "Key"
        cmbProdi.DataSource = AdminController.GetPilihanProdi()

        ' Kelas
        PerbaruiPilihanKelas()

        ' Mata Kuliah
        cmbMataKuliah.DisplayMember = "Value"
        cmbMataKuliah.ValueMember = "Key"
        cmbMataKuliah.DataSource = AdminController.GetPilihanMataKuliah()

        ' Dosen
        cmbDosen.DisplayMember = "Value"
        cmbDosen.ValueMember = "Key"
        cmbDosen.DataSource = AdminController.GetPilihanDosen()
    End Sub

    Private Sub PerbaruiPilihanKelas()
        Dim prodiId As Long = 0
        If cmbProdi.SelectedValue IsNot Nothing AndAlso TypeOf cmbProdi.SelectedValue Is Long Then
            prodiId = CLng(cmbProdi.SelectedValue)
        End If

        Dim listKelas = AdminController.GetPilihanKelasByProdi(prodiId)
        cmbKelas.DisplayMember = "Value"
        cmbKelas.ValueMember = "Key"
        cmbKelas.DataSource = listKelas
    End Sub

    Private Sub cmbProdi_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbProdi.SelectedIndexChanged
        If Not _isInitializing Then
            PerbaruiPilihanKelas()
        End If
    End Sub

#End Region

#Region "Simpan"

    Private Sub Simpan()
        If cmbPeriode.SelectedValue Is Nothing Then
            FormHelper.ShowWarning("Periode akademik wajib dipilih.")
            cmbPeriode.Focus()
            Return
        End If

        If cmbKelas.SelectedValue Is Nothing Then
            FormHelper.ShowWarning("Kelas wajib dipilih.")
            cmbKelas.Focus()
            Return
        End If

        If cmbMataKuliah.SelectedValue Is Nothing Then
            FormHelper.ShowWarning("Mata kuliah wajib dipilih.")
            cmbMataKuliah.Focus()
            Return
        End If

        If cmbDosen.SelectedValue Is Nothing Then
            FormHelper.ShowWarning("Dosen pengampu wajib dipilih.")
            cmbDosen.Focus()
            Return
        End If

        Dim periodeId As Long = CLng(cmbPeriode.SelectedValue)
        Dim kelasId As Long = CLng(cmbKelas.SelectedValue)
        Dim matkulId As Long = CLng(cmbMataKuliah.SelectedValue)
        Dim dosenId As Long = CLng(cmbDosen.SelectedValue)

        Dim model As New PengampuanDetailModel With {
            .Id = If(_isNew, 0, _dataLama.Id),
            .PeriodeAkademikId = periodeId,
            .NamaPeriode = cmbPeriode.Text,
            .KelasId = kelasId,
            .NamaKelas = cmbKelas.Text,
            .MataKuliahId = matkulId,
            .NamaMataKuliah = cmbMataKuliah.Text,
            .DosenId = dosenId,
            .NamaDosen = cmbDosen.Text
        }

        Dim hasil = AdminController.SimpanPengampuan(model, _isNew)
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
