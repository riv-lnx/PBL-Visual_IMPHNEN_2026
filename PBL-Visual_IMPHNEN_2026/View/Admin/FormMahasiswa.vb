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
        IsiPilihanDropdown()
        If _isNew Then
            SiapkanModeTambah()
        Else
            SiapkanModeEdit(_dataLama)
        End If
        txtNim.Select()
    End Sub

    Private Sub IsiPilihanDropdown()
        cmbProdi.DisplayMember = "Value"
        cmbProdi.ValueMember = "Key"
        cmbProdi.DataSource = AdminController.GetPilihanProdi()

        cmbKelas.DisplayMember = "Value"
        cmbKelas.ValueMember = "Key"
        cmbKelas.DataSource = AdminController.GetPilihanKelas()
    End Sub

    Private Sub SiapkanModeTambah()
        Text = "Tambah Mahasiswa"
        lblJudul.Text = "Tambah Mahasiswa"
        numAngkatan.Value = Math.Min(numAngkatan.Maximum, Date.Today.Year)
        cmbStatusMhs.SelectedIndex = 0
        cmbStatusAkun.SelectedIndex = 0
        lblInfoPassword.Text = "Kosongkan untuk memakai password bawaan: password123"
    End Sub

    Private Sub SiapkanModeEdit(data As MahasiswaDetailModel)
        Text = "Edit Mahasiswa"
        lblJudul.Text = "Edit Mahasiswa"
        lblSubjudul.Text = "Mengubah data " & data.Nim & " - " & data.Nama

        txtNim.Text = data.Nim
        txtNama.Text = data.Nama
        txtEmail.Text = data.Email
        cmbProdi.SelectedValue = data.ProgramStudiId
        cmbKelas.SelectedValue = data.KelasId
        numAngkatan.Value = Math.Max(numAngkatan.Minimum, Math.Min(numAngkatan.Maximum, data.Angkatan))
        cmbStatusMhs.SelectedIndex = Math.Max(0, Array.IndexOf(_statusMhsDb, data.StatusMahasiswa.ToLower()))
        cmbStatusAkun.SelectedIndex = Math.Max(0, Array.IndexOf(_statusAkunDb, data.StatusAkun.ToLower()))
        lblInfoPassword.Text = "Kosongkan bila password tidak ingin diubah."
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
            .ProgramStudiId = If(cmbProdi.SelectedValue Is Nothing, 0L, CLng(cmbProdi.SelectedValue)),
            .KelasId = If(cmbKelas.SelectedValue Is Nothing, 0L, CLng(cmbKelas.SelectedValue)),
            .Angkatan = CInt(numAngkatan.Value),
            .StatusMahasiswa = _statusMhsDb(Math.Max(0, cmbStatusMhs.SelectedIndex)),
            .StatusAkun = _statusAkunDb(Math.Max(0, cmbStatusAkun.SelectedIndex))
        }
    End Function

    Private Sub Simpan()
        Dim hasil As OperationResult = AdminController.SimpanMahasiswa(BacaIsianForm(), _isNew)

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
