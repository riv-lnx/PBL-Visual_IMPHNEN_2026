''' <summary>
''' Dialog pengaturan status dan rentang jadwal buka/tutup pengisian EDOM.
''' </summary>
Public Class FormPengaturanEdom

#Region "Fields / State"

    Private _periode As PeriodeAkademikDetailModel
    Private ReadOnly _statusKeys As String() = {"belum_dibuka", "dibuka", "ditutup", "dipublikasi"}

#End Region

#Region "Konstruktor & Inisialisasi"

    Public Sub New()
        InitializeComponent()
        RoundedHelper.ApplyRegion(pnlAccent, 2)
        txtPeriode.InnerTextBox.ReadOnly = True
        FormHelper.SetupModernModal(Me, pnlHeader, lblJudul, lblSubjudul)
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        DialogResult = DialogResult.Cancel
        Close()
    End Sub

    Private Sub FormPengaturanEdom_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        _periode = DataAkademikController.GetPeriodeAktif()

        If _periode Is Nothing Then
            FormHelper.ShowWarning("Tidak ada periode akademik yang berstatus aktif saat ini." & vbCrLf &
                                   "Silakan tentukan atau aktifkan salah satu periode terlebih dahulu di menu Data Akademik.", "Periode Belum Aktif")
            BeginInvoke(New Action(Sub() Me.Close()))
            Return
        End If

        txtPeriode.Text = _periode.NamaPeriode & " (ID: " & _periode.Id & ")"

        Dim idx As Integer = Array.IndexOf(_statusKeys, _periode.StatusEdom.ToLower())
        cmbStatus.SelectedIndex = Math.Max(0, idx)

        dtpBuka.Value = If(_periode.TanggalBukaEdom.HasValue, _periode.TanggalBukaEdom.Value, Date.Today)
        dtpTutup.Value = If(_periode.TanggalTutupEdom.HasValue, _periode.TanggalTutupEdom.Value, Date.Today.AddDays(30))

        PerbaruiInfoKeterangan()
    End Sub

    Private Sub PerbaruiInfoKeterangan()
        Dim st As String = _statusKeys(Math.Max(0, cmbStatus.SelectedIndex))
        Select Case st
            Case "dibuka"
                lblInfoJadwal.Text = "Mahasiswa dapat mengisi kuesioner mulai " & dtpBuka.Value.ToString("dd MMM yyyy") &
                                     " s.d. " & dtpTutup.Value.ToString("dd MMM yyyy") & "."
                dtpBuka.Enabled = True
                dtpTutup.Enabled = True
            Case "ditutup"
                lblInfoJadwal.Text = "Pengisian EDOM dinonaktifkan sementara. Mahasiswa tidak dapat mengisi kuesioner."
                dtpBuka.Enabled = True
                dtpTutup.Enabled = True
            Case "dipublikasi"
                lblInfoJadwal.Text = "Pengisian EDOM selesai dan rekapitulasi penilaian dipublikasikan ke dosen."
                dtpBuka.Enabled = False
                dtpTutup.Enabled = False
            Case Else
                lblInfoJadwal.Text = "Pengisian kuesioner belum dibuka untuk mahasiswa."
                dtpBuka.Enabled = True
                dtpTutup.Enabled = True
        End Select
    End Sub

#End Region

#Region "Simpan"

    Private Sub Simpan()
        If _periode Is Nothing Then Return

        Dim statusDipilih As String = _statusKeys(Math.Max(0, cmbStatus.SelectedIndex))
        Dim tglBuka As Date = dtpBuka.Value.Date
        Dim tglTutup As Date = dtpTutup.Value.Date

        If tglTutup < tglBuka Then
            FormHelper.ShowWarning("Tanggal tutup tidak boleh lebih awal dari tanggal buka.")
            Return
        End If

        Dim hasil = DataAkademikController.UpdateWaktuEdom(_periode.Id, statusDipilih, tglBuka, tglTutup)
        If hasil.Success Then
            AppSession.RefreshAcademicPeriod()
            FormHelper.ShowInfo(hasil.Message, "Berhasil")
            DialogResult = DialogResult.OK
            Close()
        Else
            FormHelper.ShowWarning(hasil.Message, "Gagal Menyimpan")
        End If
    End Sub

#End Region

#Region "Event Handlers"

    Private Sub cmbStatus_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbStatus.SelectedIndexChanged
        PerbaruiInfoKeterangan()
    End Sub

    Private Sub dtpBuka_ValueChanged(sender As Object, e As EventArgs) Handles dtpBuka.ValueChanged
        PerbaruiInfoKeterangan()
    End Sub

    Private Sub dtpTutup_ValueChanged(sender As Object, e As EventArgs) Handles dtpTutup.ValueChanged
        PerbaruiInfoKeterangan()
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
