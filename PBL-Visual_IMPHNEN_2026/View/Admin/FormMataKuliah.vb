''' <summary>
''' Dialog Tambah / Edit data Master Mata Kuliah.
''' Mendukung pemetaan kurikulum per Jurusan dan Program Studi.
''' </summary>
Public Class FormMataKuliah

#Region "Fields / State"

    Private ReadOnly _dataLama As MataKuliahDetailModel
    Private ReadOnly _isNew As Boolean
    Private _isInitializing As Boolean = True

#End Region

#Region "Konstruktor & Inisialisasi"

    Public Sub New()
        Me.New(Nothing)
    End Sub

    Public Sub New(data As MataKuliahDetailModel)
        InitializeComponent()

        _dataLama = data
        _isNew = (data Is Nothing)
        RoundedHelper.ApplyRegion(pnlAccent, 2)
        txtKode.InnerTextBox.MaxLength = 20
        txtNama.InnerTextBox.MaxLength = 150
        FormHelper.SetupModernModal(Me, pnlHeader, lblJudul, lblSubjudul)
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        DialogResult = DialogResult.Cancel
        Close()
    End Sub

    Private Sub FormMataKuliah_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        _isInitializing = True
        MuatPilihanJurusan()

        If _isNew Then
            Text = "Tambah Mata Kuliah"
            lblJudul.Text = "Tambah Mata Kuliah"
            lblSubjudul.Text = "Masukkan data kurikulum mata kuliah per Jurusan dan Program Studi."
            numSks.Value = 3

            If cmbJurusan.Items.Count > 0 Then
                cmbJurusan.SelectedIndex = 0
                PerbaruiPilihanProdi()
            End If
        Else
            Text = "Edit Mata Kuliah"
            lblJudul.Text = "Edit Mata Kuliah"
            lblSubjudul.Text = "Mengubah data mata kuliah " & _dataLama.Kode & " - " & _dataLama.Nama

            ' Cari JurusanId jika belum terisi di model
            Dim targetJurusanId As Long = _dataLama.JurusanId
            If targetJurusanId <= 0 AndAlso _dataLama.ProgramStudiId > 0 Then
                Try
                    Dim dtProdi = ProgramStudiModel.GetById(_dataLama.ProgramStudiId)
                    If dtProdi.Rows.Count > 0 Then
                        targetJurusanId = Convert.ToInt64(dtProdi.Rows(0)("jurusan_id"))
                    End If
                Catch
                End Try
            End If

            If targetJurusanId > 0 Then
                FormHelper.SetSelectedId(cmbJurusan, targetJurusanId)
            End If

            PerbaruiPilihanProdi()
            If _dataLama.ProgramStudiId > 0 Then
                FormHelper.SetSelectedId(cmbProdi, _dataLama.ProgramStudiId)
            End If

            txtKode.Text = _dataLama.Kode
            txtNama.Text = _dataLama.Nama
            numSks.Value = Math.Max(numSks.Minimum, Math.Min(numSks.Maximum, _dataLama.Sks))
        End If

        _isInitializing = False
        txtKode.Select()
    End Sub

    Private Sub MuatPilihanJurusan()
        cmbJurusan.DisplayMember = "Value"
        cmbJurusan.ValueMember = "Key"
        cmbJurusan.DataSource = DataAkademikController.GetPilihanJurusan()
    End Sub

    Private Sub PerbaruiPilihanProdi()
        Dim jurusanId As Long = FormHelper.GetSelectedId(cmbJurusan)
        Dim listProdi = DataAkademikController.GetPilihanProdiByJurusan(jurusanId)
        cmbProdi.DisplayMember = "Value"
        cmbProdi.ValueMember = "Key"
        cmbProdi.DataSource = listProdi
    End Sub

    Private Sub cmbJurusan_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbJurusan.SelectedIndexChanged
        If Not _isInitializing Then
            PerbaruiPilihanProdi()
        End If
    End Sub

#End Region

#Region "Simpan"

    Private Sub Simpan()
        Dim jurusanId As Long = FormHelper.GetSelectedId(cmbJurusan)
        Dim prodiId As Long = FormHelper.GetSelectedId(cmbProdi)
        Dim kode As String = txtKode.Text.Trim().ToUpper()
        Dim nama As String = txtNama.Text.Trim()
        Dim sks As Integer = CInt(numSks.Value)

        If jurusanId <= 0 Then
            FormHelper.ShowWarning("Jurusan mata kuliah wajib dipilih.")
            cmbJurusan.Focus()
            Return
        End If

        If prodiId <= 0 Then
            FormHelper.ShowWarning("Program studi mata kuliah wajib dipilih.")
            cmbProdi.Focus()
            Return
        End If

        If String.IsNullOrWhiteSpace(kode) Then
            FormHelper.ShowWarning("Kode mata kuliah wajib diisi (contoh: TIK1401).")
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
            .JurusanId = jurusanId,
            .NamaJurusan = cmbJurusan.Text,
            .ProgramStudiId = prodiId,
            .NamaProdi = cmbProdi.Text,
            .Kode = kode,
            .Nama = nama,
            .Sks = sks
        }

        Dim hasil = DataAkademikController.SimpanMataKuliah(model, _isNew)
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
