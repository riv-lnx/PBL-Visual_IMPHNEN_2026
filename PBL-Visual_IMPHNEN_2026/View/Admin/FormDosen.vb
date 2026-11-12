''' <summary>
''' Dialog Tambah / Edit akun dosen.
'''   New FormDosen()          -> mode Tambah
'''   New FormDosen(data)      -> mode Edit (data tidak diubah langsung; perubahan dikirim lewat model baru)
''' Mengembalikan DialogResult.OK bila data berhasil disimpan.
''' </summary>
Public Class FormDosen

#Region "Fields / State"

    Private ReadOnly _dataLama As DosenDetailModel
    Private ReadOnly _isNew As Boolean

    ' Urutan item ComboBox status = urutan nilai di database
    Private ReadOnly _statusAkunDb As String() = {"aktif", "nonaktif"}

#End Region

#Region "Konstruktor & Inisialisasi"

    Public Sub New()
        Me.New(Nothing)
    End Sub

    Public Sub New(data As DosenDetailModel)
        InitializeComponent()

        _dataLama = data
        _isNew = (data Is Nothing)
    End Sub

    Private Sub FormDosen_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If _isNew Then
            SiapkanModeTambah()
        Else
            SiapkanModeEdit(_dataLama)
        End If
        txtNip.Select()
    End Sub

    Private Sub SiapkanModeTambah()
        Text = "Tambah Dosen"
        lblJudul.Text = "Tambah Dosen"
        cmbStatusAkun.SelectedIndex = 0
        lblInfoPassword.Text = "Kosongkan untuk memakai password bawaan: password123"
    End Sub

    Private Sub SiapkanModeEdit(data As DosenDetailModel)
        Text = "Edit Dosen"
        lblJudul.Text = "Edit Dosen"
        lblSubjudul.Text = "Mengubah data " & data.Nip & " - " & data.Nama

        txtNip.Text = data.Nip
        txtNama.Text = data.Nama
        txtEmail.Text = data.Email
        cmbStatusAkun.SelectedIndex = Math.Max(0, Array.IndexOf(_statusAkunDb, data.StatusAkun.ToLower()))
        lblInfoPassword.Text = "Kosongkan bila password tidak ingin diubah."
    End Sub

#End Region

#Region "Simpan"

    ''' <summary>Menyusun model dari isian form (data lama tidak diubah sampai simpan berhasil).</summary>
    Private Function BacaIsianForm() As DosenDetailModel
        Return New DosenDetailModel With {
            .DosenId = If(_isNew, 0, _dataLama.DosenId),
            .AkunId = If(_isNew, 0, _dataLama.AkunId),
            .Nip = txtNip.Text.Trim(),
            .Nama = txtNama.Text.Trim(),
            .Email = txtEmail.Text.Trim(),
            .Password = txtPassword.Text,
            .StatusAkun = _statusAkunDb(Math.Max(0, cmbStatusAkun.SelectedIndex))
        }
    End Function

    Private Sub Simpan()
        Dim hasil As OperationResult = AdminController.SimpanDosen(BacaIsianForm(), _isNew)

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

    ''' <summary>NIP hanya menerima angka.</summary>
    Private Sub txtNip_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtNip.KeyPress
        If Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsDigit(e.KeyChar) Then e.Handled = True
    End Sub

#End Region

End Class
