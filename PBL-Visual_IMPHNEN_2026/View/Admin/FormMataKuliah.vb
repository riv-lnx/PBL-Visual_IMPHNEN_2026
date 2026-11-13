''' <summary>
''' Dialog Tambah / Edit data Master Mata Kuliah.
''' </summary>
Public Class FormMataKuliah

#Region "Fields / State"

    Private ReadOnly _dataLama As MataKuliahDetailModel
    Private ReadOnly _isNew As Boolean

#End Region

#Region "Konstruktor & Inisialisasi"

    Public Sub New()
        Me.New(Nothing)
    End Sub

    Public Sub New(data As MataKuliahDetailModel)
        InitializeComponent()

        _dataLama = data
        _isNew = (data Is Nothing)
    End Sub

    Private Sub FormMataKuliah_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If _isNew Then
            Text = "Tambah Mata Kuliah"
            lblJudul.Text = "Tambah Mata Kuliah"
            lblSubjudul.Text = "Masukkan data kurikulum mata kuliah baru."
            numSks.Value = 3
        Else
            Text = "Edit Mata Kuliah"
            lblJudul.Text = "Edit Mata Kuliah"
            lblSubjudul.Text = "Mengubah data mata kuliah " & _dataLama.Kode & " - " & _dataLama.Nama

            txtKode.Text = _dataLama.Kode
            txtNama.Text = _dataLama.Nama
            numSks.Value = Math.Max(numSks.Minimum, Math.Min(numSks.Maximum, _dataLama.Sks))
        End If

        txtKode.Select()
    End Sub

#End Region

#Region "Simpan"

    Private Sub Simpan()
        Dim kode As String = txtKode.Text.Trim().ToUpper()
        Dim nama As String = txtNama.Text.Trim()
        Dim sks As Integer = CInt(numSks.Value)

        If String.IsNullOrWhiteSpace(kode) Then
            FormHelper.ShowWarning("Kode mata kuliah wajib diisi (contoh: TI301).")
            txtKode.Focus()
            Return
        End If

        If String.IsNullOrWhiteSpace(nama) Then
            FormHelper.ShowWarning("Nama mata kuliah wajib diisi.")
            txtNama.Focus()
            Return
        End If

        Dim model As New MataKuliahDetailModel With {
            .Id = If(_isNew, 0, _dataLama.Id),
            .Kode = kode,
            .Nama = nama,
            .Sks = sks
        }

        Dim hasil = AdminController.SimpanMataKuliah(model, _isNew)
        If hasil.Success Then
            FormHelper.ShowInfo(hasil.Message, "Berhasil")
            DialogResult = DialogResult.OK
            Close()
        Else
            FormHelper.ShowError(hasil.Message, "Gagal Menyimpan Mata Kuliah")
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
