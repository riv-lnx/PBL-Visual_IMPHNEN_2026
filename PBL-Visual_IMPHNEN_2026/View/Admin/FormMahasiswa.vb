''' <summary>
''' Dialog Tambah / Edit akun mahasiswa.
'''   New FormMahasiswa()          -> mode Tambah
'''   New FormMahasiswa(data)      -> mode Edit (data tidak diubah langsung; perubahan dikirim lewat model baru)
''' Mengembalikan DialogResult.OK bila data berhasil disimpan.
''' </summary>
Public Class FormMahasiswa

#Region "Fields / State"

    Private ReadOnly _dataLama As MahasiswaDetailModel
    Private ReadOnly _isNew As Boolean
    Private _isInitializing As Boolean = True
    Private _isAutoNim As Boolean = True
    Private _isAutoEmail As Boolean = True

    ' Urutan item ComboBox status = urutan nilai di database
    Private ReadOnly _statusMhsDb As String() = {"aktif", "cuti", "lulus", "nonaktif"}
    Private ReadOnly _statusAkunDb As String() = {"aktif", "nonaktif"}

#End Region

#Region "Konstruktor & Inisialisasi"

    Public Sub New()
        Me.New(Nothing)
    End Sub

    Public Sub New(data As MahasiswaDetailModel)
        InitializeComponent()

        _dataLama = data
        _isNew = (data Is Nothing)
    End Sub

    ''' <summary>Isi form saat Load (ComboBox ber-DataSource baru bisa dipilih setelah form siap).</summary>
    Private Sub FormMahasiswa_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        _isInitializing = True
        IsiPilihanDropdown()

        If _isNew AndAlso cmbProdi.Items.Count = 0 Then
            FormHelper.ShowWarning("Data Program Studi belum ada di database." & vbCrLf &
                                   "Silakan pastikan data Jurusan dan Program Studi sudah tersedia pada Data Akademik.", "Data Belum Lengkap")
            BeginInvoke(New Action(Sub() Me.Close()))
            Return
        End If

        If _isNew Then
            SiapkanModeTambah()
        Else
            SiapkanModeEdit(_dataLama)
        End If

        _isInitializing = False
        txtNama.Select()
    End Sub

    Private Sub FormMahasiswa_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        If Not _isNew AndAlso _dataLama IsNot Nothing Then
            If _dataLama.ProgramStudiId > 0 Then
                FormHelper.SetSelectedId(cmbProdi, _dataLama.ProgramStudiId)
            End If
            If _dataLama.KelasId > 0 Then
                FormHelper.SetSelectedId(cmbKelas, _dataLama.KelasId)
            End If
        End If
    End Sub

    Private Sub IsiPilihanDropdown()
        ' Jurusan
        cmbJurusan.DisplayMember = "Value"
        cmbJurusan.ValueMember = "Key"
        cmbJurusan.DataSource = DataAkademikController.GetPilihanJurusan()

        ' Jalur Masuk (Digit 6 NIM)
        cmbJalur.Items.Clear()
        cmbJalur.Items.Add("1 - Reguler (SNBP / SNBT)")
        cmbJalur.Items.Add("2 - Mandiri (SIMAK PNJ)")
        cmbJalur.Items.Add("3 - Kerjasama / Lainnya")
        cmbJalur.Items.Add("4 - Alih Jenjang / Fast Track")
        cmbJalur.SelectedIndex = 0

        PerbaruiPilihanProdi()
        PerbaruiPilihanKelas()
    End Sub

    Private Sub PerbaruiPilihanProdi()
        Dim jurusanId As Long = FormHelper.GetSelectedId(cmbJurusan)
        Dim listProdi = If(jurusanId > 0, DataAkademikController.GetPilihanProdiByJurusan(jurusanId), DataAkademikController.GetPilihanProdi())
        cmbProdi.DisplayMember = "Value"
        cmbProdi.ValueMember = "Key"
        cmbProdi.DataSource = listProdi
    End Sub

    Private Sub PerbaruiPilihanKelas()
        Dim prodiId As Long = FormHelper.GetSelectedId(cmbProdi)
        Dim listKelas = DataAkademikController.GetPilihanKelasByProdi(prodiId)
        cmbKelas.DisplayMember = "Value"
        cmbKelas.ValueMember = "Key"
        cmbKelas.DataSource = listKelas
    End Sub

    Private Sub GenerateNimOtomatis()
        Dim prodiId As Long = FormHelper.GetSelectedId(cmbProdi)
        Dim angkatan As Integer = CInt(numAngkatan.Value)
        Dim jalurKode As String = (cmbJalur.SelectedIndex + 1).ToString()

        If prodiId > 0 Then
            Dim nimBaru As String = AkunMahasiswaController.GenerateNimMahasiswa(prodiId, angkatan, jalurKode)
            txtNim.Text = nimBaru
        End If
    End Sub

    Private Sub GenerateEmailOtomatis()
        Dim nama As String = txtNama.Text.Trim()
        Dim jurusanId As Long = FormHelper.GetSelectedId(cmbJurusan)
        Dim angkatan As Integer = CInt(numAngkatan.Value)
        If nama.Length > 0 Then
            Dim emailBaru As String = AkunMahasiswaController.GenerateEmailMahasiswa(nama, jurusanId, angkatan, cmbJurusan.Text)
            If Not String.IsNullOrEmpty(emailBaru) Then
                txtEmail.Text = emailBaru
            End If
        End If
    End Sub

    Private Sub GeneratePasswordOtomatis()
        Dim passBaru As String = PasswordHelper.GeneratePasswordMahasiswa(8)
        txtPassword.Text = passBaru
        txtPassword.UseSystemPasswordChar = False
    End Sub

    Private Sub SiapkanModeTambah()
        Text = "Tambah Mahasiswa"
        lblJudul.Text = "Tambah Mahasiswa"
        lblSubjudul.Text = "NIM, Email, dan Password dibuat otomatis berdasarkan data akademik."
        numAngkatan.Value = Math.Min(numAngkatan.Maximum, Date.Today.Year)
        cmbStatusMhs.SelectedIndex = 0
        cmbStatusAkun.SelectedIndex = 0

        _isAutoNim = True
        _isAutoEmail = True
        GenerateNimOtomatis()
        GeneratePasswordOtomatis()
        lblInfoPassword.Text = "Password otomatis 8-digit telah dibuat. Anda dapat menyalin atau mengubahnya."
    End Sub

    Private Sub SiapkanModeEdit(data As MahasiswaDetailModel)
        Text = "Edit Mahasiswa"
        lblJudul.Text = "Edit Mahasiswa"
        lblSubjudul.Text = "Mengubah data " & data.Nim & " - " & data.Nama

        ' Cari JurusanId jika belum terisi di model
        Dim targetJurusanId As Long = data.JurusanId
        If targetJurusanId <= 0 AndAlso data.ProgramStudiId > 0 Then
            Try
                Dim dtProdi = ProgramStudiModel.GetById(data.ProgramStudiId)
                If dtProdi.Rows.Count > 0 Then
                    targetJurusanId = Convert.ToInt64(dtProdi.Rows(0)("jurusan_id"))
                End If
            Catch
            End Try
        End If

        If targetJurusanId > 0 Then FormHelper.SetSelectedId(cmbJurusan, targetJurusanId)
        PerbaruiPilihanProdi()
        FormHelper.SetSelectedId(cmbProdi, data.ProgramStudiId)
        PerbaruiPilihanKelas()
        FormHelper.SetSelectedId(cmbKelas, data.KelasId)
        numAngkatan.Value = Math.Max(numAngkatan.Minimum, Math.Min(numAngkatan.Maximum, data.Angkatan))

        ' Deteksi jalur dari digit ke-6 NIM
        If data.Nim.Length >= 6 Then
            Dim c As Char = data.Nim(5)
            Select Case c
                Case "1"c : cmbJalur.SelectedIndex = 0
                Case "2"c : cmbJalur.SelectedIndex = 1
                Case "3"c : cmbJalur.SelectedIndex = 2
                Case "4"c : cmbJalur.SelectedIndex = 3
                Case Else : cmbJalur.SelectedIndex = 0
            End Select
        End If

        txtNim.Text = data.Nim
        txtNama.Text = data.Nama
        txtEmail.Text = data.Email
        txtPassword.Text = ""
        txtPassword.UseSystemPasswordChar = True
        cmbStatusMhs.SelectedIndex = Math.Max(0, Array.IndexOf(_statusMhsDb, data.StatusMahasiswa.ToLower()))
        cmbStatusAkun.SelectedIndex = Math.Max(0, Array.IndexOf(_statusAkunDb, data.StatusAkun.ToLower()))
        lblInfoPassword.Text = "Kosongkan bila password tidak ingin diubah, atau klik Auto Pass untuk membuat password baru."

        _isAutoNim = False
        _isAutoEmail = False
    End Sub

#End Region

#Region "Simpan"

    ''' <summary>Menyusun model dari isian form (data lama tidak diubah sampai simpan berhasil).</summary>
    Private Function BacaIsianForm() As MahasiswaDetailModel
        Return New MahasiswaDetailModel With {
            .MahasiswaId = If(_isNew, 0, _dataLama.MahasiswaId),
            .AkunId = If(_isNew, 0, _dataLama.AkunId),
            .Nim = txtNim.Text.Trim(),
            .Nama = txtNama.Text.Trim(),
            .Email = txtEmail.Text.Trim(),
            .Password = txtPassword.Text,
            .JurusanId = FormHelper.GetSelectedId(cmbJurusan),
            .NamaJurusan = cmbJurusan.Text,
            .ProgramStudiId = FormHelper.GetSelectedId(cmbProdi),
            .NamaProdi = cmbProdi.Text,
            .KelasId = FormHelper.GetSelectedId(cmbKelas),
            .NamaKelas = cmbKelas.Text,
            .Angkatan = CInt(numAngkatan.Value),
            .StatusMahasiswa = _statusMhsDb(Math.Max(0, cmbStatusMhs.SelectedIndex)),
            .StatusAkun = _statusAkunDb(Math.Max(0, cmbStatusAkun.SelectedIndex))
        }
    End Function

    Private Sub Simpan()
        Dim hasil As OperationResult = AkunMahasiswaController.SimpanMahasiswa(BacaIsianForm(), _isNew)

        If hasil.Success Then
            FormHelper.ShowInfo(hasil.Message, "Berhasil")
            DialogResult = DialogResult.OK
            Close()
        Else
            FormHelper.ShowWarning(hasil.Message, "Data Belum Valid")
        End If
    End Sub

#End Region

#Region "Event Handlers"

    Private Sub cmbJurusan_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbJurusan.SelectedIndexChanged
        If Not _isInitializing Then
            PerbaruiPilihanProdi()
            PerbaruiPilihanKelas()
            If _isNew AndAlso _isAutoNim Then GenerateNimOtomatis()
            If _isNew AndAlso _isAutoEmail Then GenerateEmailOtomatis()
        End If
    End Sub

    Private Sub cmbProdi_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbProdi.SelectedIndexChanged
        If Not _isInitializing Then
            PerbaruiPilihanKelas()
            If _isNew AndAlso _isAutoNim Then GenerateNimOtomatis()
        End If
    End Sub

    Private Sub numAngkatan_ValueChanged(sender As Object, e As EventArgs) Handles numAngkatan.ValueChanged
        If Not _isInitializing AndAlso _isNew Then
            If _isAutoNim Then GenerateNimOtomatis()
            If _isAutoEmail Then GenerateEmailOtomatis()
        End If
    End Sub

    Private Sub cmbJalur_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbJalur.SelectedIndexChanged
        If Not _isInitializing AndAlso _isNew AndAlso _isAutoNim Then
            GenerateNimOtomatis()
        End If
    End Sub

    Private Sub txtNama_TextChanged(sender As Object, e As EventArgs) Handles txtNama.TextChanged
        If Not _isInitializing AndAlso _isNew AndAlso _isAutoEmail Then
            GenerateEmailOtomatis()
        End If
    End Sub

    Private Sub btnGenerateNim_Click(sender As Object, e As EventArgs) Handles btnGenerateNim.Click
        GenerateNimOtomatis()
        _isAutoNim = True
    End Sub

    Private Sub txtNim_TextChanged(sender As Object, e As EventArgs) Handles txtNim.TextChanged
        If ActiveControl Is txtNim Then
            _isAutoNim = False
        End If
    End Sub

    Private Sub btnGenerateEmail_Click(sender As Object, e As EventArgs) Handles btnGenerateEmail.Click
        GenerateEmailOtomatis()
        _isAutoEmail = True
    End Sub

    Private Sub txtEmail_TextChanged(sender As Object, e As EventArgs) Handles txtEmail.TextChanged
        If ActiveControl Is txtEmail Then
            _isAutoEmail = False
        End If
    End Sub

    Private Sub btnGeneratePassword_Click(sender As Object, e As EventArgs) Handles btnGeneratePassword.Click
        GeneratePasswordOtomatis()
        lblInfoPassword.Text = "Password baru 8-digit berhasil di-generate."
    End Sub

    Private Sub btnTogglePassword_Click(sender As Object, e As EventArgs) Handles btnTogglePassword.Click
        txtPassword.UseSystemPasswordChar = Not txtPassword.UseSystemPasswordChar
    End Sub

    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        Simpan()
    End Sub

    Private Sub btnBatal_Click(sender As Object, e As EventArgs) Handles btnBatal.Click
        DialogResult = DialogResult.Cancel
        Close()
    End Sub

    ''' <summary>NIM hanya menerima angka.</summary>
    Private Sub txtNim_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtNim.KeyPress
        If Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsDigit(e.KeyChar) Then e.Handled = True
    End Sub

#End Region

End Class
