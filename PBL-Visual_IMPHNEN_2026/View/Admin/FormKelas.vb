''' <summary>
''' Dialog Tambah / Edit data Kelas.
''' Mengikuti hierarki akademik resmi: Jurusan -> Program Studi -> Kelas.
''' Format nama kelas otomatis menyesuaikan singkatan prodi (misal: prodi TI + tingkat 3A -> TI-3A).
''' </summary>
Public Class FormKelas

#Region "Fields / State"

    Private ReadOnly _dataLama As KelasDetailModel
    Private ReadOnly _isNew As Boolean
    Private _isInitializing As Boolean = True

#End Region

#Region "Konstruktor & Inisialisasi"

    Public Sub New()
        Me.New(Nothing)
    End Sub

    Public Sub New(data As KelasDetailModel)
        InitializeComponent()

        _dataLama = data
        _isNew = (data Is Nothing)
        RoundedHelper.ApplyRegion(pnlAccent, 2)
        RoundedHelper.ApplyRegion(pnlInputKelas, 8)
        AddHandler pnlInputKelas.Paint, Sub(s, e)
                                            Using pen As New Pen(Color.FromArgb(226, 232, 240), 1)
                                                e.Graphics.DrawRectangle(pen, 0, 0, pnlInputKelas.Width - 1, pnlInputKelas.Height - 1)
                                            End Using
                                        End Sub
        FormHelper.SetupModernModal(Me, pnlHeader, lblJudul, lblSubjudul)
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        DialogResult = DialogResult.Cancel
        Close()
    End Sub

    Private Sub FormKelas_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        _isInitializing = True
        MuatPilihanJurusan()

        If _isNew AndAlso cmbJurusan.Items.Count = 0 Then
            FormHelper.ShowWarning("Data Jurusan belum ada di database." & vbCrLf &
                                   "Silakan pastikan data Jurusan dan Program Studi sudah terdaftar.", "Data Belum Lengkap")
            BeginInvoke(New Action(Sub() Me.Close()))
            Return
        End If

        If _isNew Then
            Text = "Tambah Kelas"
            lblJudul.Text = "Tambah Kelas"
            lblSubjudul.Text = "Nama kelas otomatis mengikuti singkatan prodi yang dipilih."

            If cmbJurusan.Items.Count > 0 Then
                cmbJurusan.SelectedIndex = 0
                PerbaruiPilihanProdi()
            End If
            PerbaruiPrefixDanPreview()
        Else
            Text = "Edit Kelas"
            lblJudul.Text = "Edit Kelas"
            lblSubjudul.Text = "Mengubah data kelas " & _dataLama.NamaKelas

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
            FormHelper.SetSelectedId(cmbProdi, _dataLama.ProgramStudiId)

            ' Pisahkan prefix dan tingkat jika berformat KODE-TINGKAT (misal: TI-3A -> 3A, TI-3A-PAGI -> 3A-PAGI)
            Dim namaAwal = If(_dataLama.NamaKelas, "").Trim()
            Dim dashIdx As Integer = namaAwal.IndexOf("-"c)
            If dashIdx >= 0 AndAlso dashIdx < namaAwal.Length - 1 Then
                txtNamaKelas.Text = namaAwal.Substring(dashIdx + 1).Trim()
            Else
                txtNamaKelas.Text = namaAwal
            End If

            PerbaruiPrefixDanPreview()
        End If

        _isInitializing = False
        txtNamaKelas.Select()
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
        PerbaruiPrefixDanPreview()
    End Sub

    Private Sub PerbaruiPrefixDanPreview()
        Dim prodiId As Long = FormHelper.GetSelectedId(cmbProdi)
        Dim singkatan = DataAkademikController.GetSingkatanProdi(prodiId, cmbProdi.Text)

        lblPrefixProdi.Text = singkatan & " -"
        lblPrefixProdi.Width = Math.Max(48, TextRenderer.MeasureText(lblPrefixProdi.Text, lblPrefixProdi.Font).Width + 6)

        Dim input = txtNamaKelas.Text.Trim().ToUpper()
        Dim displayTingkat = input
        If displayTingkat.StartsWith(singkatan & "-") Then
            displayTingkat = displayTingkat.Substring((singkatan & "-").Length).Trim()
        ElseIf displayTingkat.StartsWith(singkatan) AndAlso displayTingkat.Length > singkatan.Length Then
            displayTingkat = displayTingkat.Substring(singkatan.Length).TrimStart("-"c).Trim()
        End If

        If String.IsNullOrEmpty(displayTingkat) Then
            lblPreviewKelas.Text = "Hasil format nama kelas: " & singkatan & "-..."
        Else
            lblPreviewKelas.Text = "Hasil format nama kelas: " & singkatan & "-" & displayTingkat
        End If
    End Sub

    Private Sub cmbJurusan_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbJurusan.SelectedIndexChanged
        If Not _isInitializing Then
            PerbaruiPilihanProdi()
        End If
    End Sub

    Private Sub cmbProdi_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbProdi.SelectedIndexChanged
        If Not _isInitializing Then
            PerbaruiPrefixDanPreview()
        End If
    End Sub

    Private Sub txtNamaKelas_TextChanged(sender As Object, e As EventArgs) Handles txtNamaKelas.TextChanged
        If Not _isInitializing Then
            PerbaruiPrefixDanPreview()
        End If
    End Sub

#End Region

#Region "Simpan"

    Private Sub Simpan()
        Dim jurusanId As Long = FormHelper.GetSelectedId(cmbJurusan)
        If jurusanId <= 0 Then
            FormHelper.ShowWarning("Jurusan wajib dipilih.")
            cmbJurusan.Focus()
            Return
        End If

        Dim prodiId As Long = FormHelper.GetSelectedId(cmbProdi)
        If prodiId <= 0 Then
            FormHelper.ShowWarning("Program studi wajib dipilih.")
            cmbProdi.Focus()
            Return
        End If

        Dim singkatan = DataAkademikController.GetSingkatanProdi(prodiId, cmbProdi.Text)
        Dim inputRaw = txtNamaKelas.Text.Trim().ToUpper().Replace(" ", "")

        ' Bersihkan jika user tak sengaja mengetik kembali prefix singkatan prodi
        If inputRaw.StartsWith(singkatan & "-") Then
            inputRaw = inputRaw.Substring((singkatan & "-").Length).Trim()
        ElseIf inputRaw.StartsWith(singkatan) AndAlso inputRaw.Length > singkatan.Length Then
            inputRaw = inputRaw.Substring(singkatan.Length).TrimStart("-"c).Trim()
        End If

        If String.IsNullOrWhiteSpace(inputRaw) Then
            FormHelper.ShowWarning("Masukkan semester/tingkat dan kelas (contoh: 3A, 1B).")
            txtNamaKelas.Focus()
            Return
        End If

        ' Bentuk nama kelas resmi: SINGKATAN-TINGKAT (contoh: TI-3A)
        Dim namaFinal = singkatan & "-" & inputRaw

        Dim model As New KelasDetailModel With {
            .Id = If(_isNew, 0, _dataLama.Id),
            .JurusanId = jurusanId,
            .ProgramStudiId = prodiId,
            .NamaKelas = namaFinal,
            .NamaProdi = cmbProdi.Text,
            .NamaJurusan = cmbJurusan.Text
        }

        Dim hasil = DataAkademikController.SimpanKelas(model, _isNew)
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
