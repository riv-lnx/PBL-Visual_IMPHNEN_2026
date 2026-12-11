''' <summary>
''' Dialog Tambah / Edit data Periode Akademik.
''' Mengatur tahun ajaran, semester, pemilihan instrumen EDOM, jadwal pengisian (buka/tutup),
''' dan status periode (hanya satu periode yang boleh berstatus aktif).
''' </summary>
Public Class FormPeriodeAkademik

#Region "Fields / State"

    Private ReadOnly _dataLama As PeriodeAkademikDetailModel
    Private ReadOnly _isNew As Boolean

    Private ReadOnly _statusEdomKeys As String() = {"belum_dibuka", "dibuka", "ditutup", "dipublikasi"}

#End Region

#Region "Konstruktor & Inisialisasi"

    Public Sub New()
        Me.New(Nothing)
    End Sub

    Public Sub New(data As PeriodeAkademikDetailModel)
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

    Private Sub FormPeriodeAkademik_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        MuatPilihanInstrumen()

        If _isNew Then
            cmbStatusEdom.Items.Remove("Dipublikasi")
            SiapkanModeTambah()
        Else
            SiapkanModeEdit(_dataLama)
            If Date.Today >= _dataLama.TanggalSelesai.Date Then
                cmbStatusPeriode.Enabled = False
                cmbStatusEdom.Enabled = False
            ElseIf _dataLama.TanggalTutupEdom.HasValue AndAlso Date.Today > _dataLama.TanggalTutupEdom.Value.Date Then
                cmbStatusEdom.Enabled = False
            ElseIf _dataLama.StatusEdom.ToLowerInvariant() <> "dipublikasi" Then
                cmbStatusEdom.Items.Remove("Dipublikasi")
            End If
            If _dataLama.StatusEdom.ToLowerInvariant() <> "belum_dibuka" Then
                cmbInstrumen.Enabled = False
            End If
            If _dataLama.StatusEdom.ToLowerInvariant() = "dipublikasi" Then
                cmbStatusEdom.Enabled = False
                lblSubjudul.Text = "Periode dipublikasi — klik 'Buka Kembali' di Data Akademik → Periode sebelum mengubah jadwal."
            End If
        End If

        txtTahunAjaran.Select()
    End Sub

    Private Sub MuatPilihanInstrumen()
        Dim list = DataAkademikController.GetPilihanInstrumenEdom()
        cmbInstrumen.DisplayMember = "Value"
        cmbInstrumen.ValueMember = "Key"
        cmbInstrumen.DataSource = list
    End Sub

    Private Sub SiapkanModeTambah()
        Text = "Tambah Periode Akademik"
        lblJudul.Text = "Tambah Periode Akademik"
        lblSubjudul.Text = "Hanya satu periode yang boleh berstatus aktif. Periode aktif menjadi acuan pengisian EDOM."

        txtTahunAjaran.Text = Date.Today.Year & "/" & (Date.Today.Year + 1)
        cmbSemester.SelectedIndex = 0 ' Ganjil
        cmbStatusPeriode.SelectedIndex = 1 ' Nonaktif secara default saat tambah baru
        cmbStatusEdom.SelectedIndex = 0 ' Belum Dibuka

        dtpMulai.Value = New Date(Date.Today.Year, 9, 1)
        dtpSelesai.Value = New Date(Date.Today.Year + 1, 1, 31)

        dtpBukaEdom.Value = New Date(Date.Today.Year, 11, 1)
        dtpTutupEdom.Value = New Date(Date.Today.Year, 12, 20)
    End Sub

    Private Sub SiapkanModeEdit(data As PeriodeAkademikDetailModel)
        Text = "Edit Periode Akademik"
        lblJudul.Text = "Edit Periode Akademik"
        lblSubjudul.Text = "Mengubah data periode " & data.NamaPeriode

        txtTahunAjaran.Text = data.TahunAjaran
        cmbSemester.SelectedIndex = If(data.Semester.ToLower() = "genap", 1, 0)
        cmbStatusPeriode.SelectedIndex = If(data.Status.ToLower() = "aktif", 0, 1)

        dtpMulai.Value = data.TanggalMulai
        dtpSelesai.Value = data.TanggalSelesai

        If data.InstrumenEdomId.HasValue Then
            FormHelper.SetSelectedId(cmbInstrumen, data.InstrumenEdomId.Value)
        End If

        Dim idxEdom As Integer = Array.IndexOf(_statusEdomKeys, data.StatusEdom.ToLower())
        cmbStatusEdom.SelectedIndex = Math.Max(0, idxEdom)

        dtpBukaEdom.Value = If(data.TanggalBukaEdom.HasValue, data.TanggalBukaEdom.Value, Date.Today)
        dtpTutupEdom.Value = If(data.TanggalTutupEdom.HasValue, data.TanggalTutupEdom.Value, Date.Today.AddDays(30))
    End Sub

#End Region

#Region "Simpan"

    Private Sub Simpan()
        Dim ta As String = txtTahunAjaran.Text.Trim()
        If String.IsNullOrWhiteSpace(ta) Then
            FormHelper.ShowWarning("Tahun ajaran wajib diisi (contoh: 2026/2027).")
            txtTahunAjaran.Focus()
            Return
        End If

        Dim sem As String = If(cmbSemester.SelectedIndex = 1, "genap", "ganjil")
        Dim isAktif As Boolean = (cmbStatusPeriode.SelectedIndex = 0)
        Dim stPeriode As String = If(isAktif, "aktif", "nonaktif")

        Dim tglMulai As Date = dtpMulai.Value.Date
        Dim tglSelesai As Date = dtpSelesai.Value.Date
        If tglSelesai < tglMulai Then
            FormHelper.ShowWarning("Tanggal selesai periode tidak boleh lebih awal dari tanggal mulai.")
            Return
        End If

        Dim tglBuka As Date = dtpBukaEdom.Value.Date
        Dim tglTutup As Date = dtpTutupEdom.Value.Date
        If tglTutup < tglBuka Then
            FormHelper.ShowWarning("Tanggal tutup pengisian EDOM tidak boleh lebih awal dari tanggal buka.")
            Return
        End If

        Dim stEdom As String = _statusEdomKeys(Math.Max(0, cmbStatusEdom.SelectedIndex))

        Dim instrumenId As Long? = Nothing
        Dim selectedInstId As Long = FormHelper.GetSelectedId(cmbInstrumen)
        If selectedInstId > 0 Then instrumenId = selectedInstId

        ' Konfirmasi jika mengaktifkan periode
        If isAktif Then
            Dim pesanAktif As String = "Periode ini akan dijadikan sebagai periode AKTIF tunggal." & vbCrLf & vbCrLf &
                                       "Semua periode lain akan otomatis dinonaktifkan. Lanjutkan?"
            If Not FormHelper.Confirm(pesanAktif, "Konfirmasi Periode Aktif") Then Return
        End If

        Dim model As New PeriodeAkademikDetailModel With {
            .Id = If(_isNew, 0, _dataLama.Id),
            .TahunAjaran = ta,
            .Semester = sem,
            .TanggalMulai = tglMulai,
            .TanggalSelesai = tglSelesai,
            .Status = stPeriode,
            .StatusEdom = stEdom,
            .TanggalBukaEdom = tglBuka,
            .TanggalTutupEdom = tglTutup,
            .InstrumenEdomId = instrumenId,
            .NamaInstrumenEdom = cmbInstrumen.Text
        }

        btnSimpan.Enabled = False
        Cursor = Cursors.WaitCursor
        Try
            Dim hasil = DataAkademikController.SimpanPeriodeAkademik(model, _isNew)
            If hasil.Success Then
                AppSession.RefreshAcademicPeriod()
                FormHelper.ShowInfo(hasil.Message, "Berhasil")
                DialogResult = DialogResult.OK
                Close()
            Else
                FormHelper.ShowError(hasil.Message, "Gagal Menyimpan")
            End If
        Finally
            If Not IsDisposed Then
                Cursor = Cursors.Default
                btnSimpan.Enabled = True
            End If
        End Try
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
