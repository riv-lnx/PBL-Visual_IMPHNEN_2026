''' <summary>
''' Dialog Tambah / Edit data Kelas per Program Studi.
''' </summary>
Public Class FormKelas

#Region "Fields / State"

    Private ReadOnly _dataLama As KelasDetailModel
    Private ReadOnly _isNew As Boolean

#End Region

#Region "Konstruktor & Inisialisasi"

    Public Sub New()
        Me.New(Nothing)
    End Sub

    Public Sub New(data As KelasDetailModel)
        InitializeComponent()

        _dataLama = data
        _isNew = (data Is Nothing)
    End Sub

    Private Sub FormKelas_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        MuatPilihanProdi()

        If _isNew Then
            Text = "Tambah Kelas"
            lblJudul.Text = "Tambah Kelas"
            lblSubjudul.Text = "Tambahkan kelas baru ke dalam program studi yang dipilih."
        Else
            Text = "Edit Kelas"
            lblJudul.Text = "Edit Kelas"
            lblSubjudul.Text = "Mengubah data kelas " & _dataLama.NamaKelas

            cmbProdi.SelectedValue = _dataLama.ProgramStudiId
            txtNamaKelas.Text = _dataLama.NamaKelas
        End If

        txtNamaKelas.Select()
    End Sub

    Private Sub MuatPilihanProdi()
        cmbProdi.DisplayMember = "Value"
        cmbProdi.ValueMember = "Key"
        cmbProdi.DataSource = AdminController.GetPilihanProdi()
    End Sub

#End Region

#Region "Simpan"

    Private Sub Simpan()
        Dim nama As String = txtNamaKelas.Text.Trim()
        If String.IsNullOrWhiteSpace(nama) Then
            FormHelper.ShowWarning("Nama kelas wajib diisi (contoh: TI-1A).")
            txtNamaKelas.Focus()
            Return
        End If

        If cmbProdi.SelectedValue Is Nothing Then
            FormHelper.ShowWarning("Program studi wajib dipilih.")
            cmbProdi.Focus()
            Return
        End If

        Dim prodiId As Long = CLng(cmbProdi.SelectedValue)

        Dim model As New KelasDetailModel With {
            .Id = If(_isNew, 0, _dataLama.Id),
            .ProgramStudiId = prodiId,
            .NamaKelas = nama,
            .NamaProdi = cmbProdi.Text
        }

        Dim hasil = AdminController.SimpanKelas(model, _isNew)
        If hasil.Success Then
            FormHelper.ShowInfo(hasil.Message, "Berhasil")
            DialogResult = DialogResult.OK
            Close()
        Else
            FormHelper.ShowError(hasil.Message, "Gagal Menyimpan Kelas")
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
