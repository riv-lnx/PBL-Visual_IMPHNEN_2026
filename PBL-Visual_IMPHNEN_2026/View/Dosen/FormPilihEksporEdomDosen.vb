''' <summary>
''' Dialog pemilihan cakupan ekspor CSV untuk dosen.
''' Dosen dapat memilih untuk mengekspor satu mata kuliah tertentu atau seluruh mata kuliah yang diampu,
''' dengan keterangan jelas mengenai format kolom file CSV yang akan dihasilkan.
''' </summary>
Public Class FormPilihEksporEdomDosen

    Private ReadOnly _rekapList As List(Of HasilEdomDosenModel)
    Private ReadOnly _preselectedItem As HasilEdomDosenModel

    Public Property SelectedPengampuanId As Long = 0
    Public Property SelectedMataKuliahNama As String = ""
    Public Property SelectedKelas As String = ""
    Public Property IsEksporSemua As Boolean = False

    Public Sub New(rekapList As List(Of HasilEdomDosenModel), Optional preselectedItem As HasilEdomDosenModel = Nothing)
        InitializeComponent()
        _rekapList = If(rekapList, New List(Of HasilEdomDosenModel)())
        _preselectedItem = preselectedItem
        RoundedHelper.ApplyRegion(pnlAccent, 2)
        FormHelper.SetupModernModal(Me, pnlHeader, lblTitle, lblSubtitle)
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        DialogResult = DialogResult.Cancel
        Close()
    End Sub

    Private Sub FormPilihEksporEdomDosen_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cmbMataKuliah.Items.Clear()

        Dim preselectIdx As Integer = 0
        For i As Integer = 0 To _rekapList.Count - 1
            Dim item = _rekapList(i)
            Dim label = item.MataKuliah & " (" & item.Kelas & ") - " & item.JumlahResponden & " Responden"
            If item.IsDikonfirmasi Then
                label &= " [Terkirim ✓]"
            Else
                label &= " [Menunggu Konfirmasi]"
            End If
            cmbMataKuliah.Items.Add(label)

            If _preselectedItem IsNot Nothing AndAlso item.PengampuanId = _preselectedItem.PengampuanId Then
                preselectIdx = i
            End If
        Next

        If cmbMataKuliah.Items.Count > 0 Then
            cmbMataKuliah.SelectedIndex = preselectIdx
            rbMatkulSpesifik.Checked = True
        Else
            rbSemuaMatkul.Checked = True
            rbMatkulSpesifik.Enabled = False
            cmbMataKuliah.Enabled = False
        End If
    End Sub

    Private Sub rbMatkulSpesifik_CheckedChanged(sender As Object, e As EventArgs) Handles rbMatkulSpesifik.CheckedChanged
        cmbMataKuliah.Enabled = rbMatkulSpesifik.Checked
    End Sub

    Private Sub rbSemuaMatkul_CheckedChanged(sender As Object, e As EventArgs) Handles rbSemuaMatkul.CheckedChanged
        cmbMataKuliah.Enabled = Not rbSemuaMatkul.Checked
    End Sub

    Private Sub btnEkspor_Click(sender As Object, e As EventArgs) Handles btnEkspor.Click
        If rbMatkulSpesifik.Checked Then
            If cmbMataKuliah.SelectedIndex < 0 OrElse cmbMataKuliah.SelectedIndex >= _rekapList.Count Then
                FormHelper.ShowWarning("Silakan pilih mata kuliah yang ingin diekspor terlebih dahulu.", "Peringatan")
                Return
            End If

            Dim terpilih = _rekapList(cmbMataKuliah.SelectedIndex)
            If Not terpilih.IsDikonfirmasi Then
                FormHelper.ShowWarning("Hasil evaluasi untuk " & terpilih.MataKuliah & " (" & terpilih.Kelas & ") belum diverifikasi & dikirim oleh Admin.", "Menunggu Verifikasi Admin")
                Return
            End If
            SelectedPengampuanId = terpilih.PengampuanId
            SelectedMataKuliahNama = terpilih.MataKuliah
            SelectedKelas = terpilih.Kelas
            IsEksporSemua = False
        Else
            If Not _rekapList.Any(Function(x) x.IsDikonfirmasi) Then
                FormHelper.ShowWarning("Belum ada kelas yang hasil evaluasinya telah diverifikasi & dikirim oleh Admin.", "Menunggu Verifikasi Admin")
                Return
            End If
            SelectedPengampuanId = 0
            SelectedMataKuliahNama = "Semua_Mata_Kuliah"
            SelectedKelas = ""
            IsEksporSemua = True
        End If

        DialogResult = DialogResult.OK
        Close()
    End Sub

End Class
