''' <summary>
''' Halaman Hasil EDOM Dosen: menampilkan hasil evaluasi mahasiswa secara transparan per butir kuesioner
''' untuk setiap mata kuliah yang diampu, dengan rata-rata penilaian 1-5.
''' </summary>
Public Class HasilEdomDosenPage

#Region "Fields / State"

    Private _pengampuanList As New List(Of DosenPengampuanItemModel)()
    Private _selectedPengampuanId As Long = 0

#End Region

#Region "Konstruktor & Inisialisasi"

    Public Sub New()
        InitializeComponent()

        ' Setup kolom DataGridView
        gridHasil.Columns.Add("colNo", "No")
        gridHasil.Columns.Add("colKompetensi", "Kompetensi")
        gridHasil.Columns.Add("colPertanyaan", "Indikator / Pernyataan Evaluasi")
        gridHasil.Columns.Add("colSkor", "Skor Rata-rata")
        gridHasil.Columns.Add("colPredikat", "Kategori Nilai")

        gridHasil.Columns("colNo").FillWeight = 8
        gridHasil.Columns("colKompetensi").FillWeight = 20
        gridHasil.Columns("colPertanyaan").FillWeight = 48
        gridHasil.Columns("colSkor").FillWeight = 12
        gridHasil.Columns("colPredikat").FillWeight = 12
    End Sub

#End Region

#Region "Siklus halaman"

    Public Overrides ReadOnly Property PageTitle As String
        Get
            Return "Hasil EDOM"
        End Get
    End Property

    Public Overrides ReadOnly Property PageSubtitle As String
        Get
            Return "Rincian penilaian mahasiswa per butir indikator evaluasi"
        End Get
    End Property

    Public Overrides Sub SetParameter(parameter As Object)
        If parameter IsNot Nothing Then
            Long.TryParse(parameter.ToString(), _selectedPengampuanId)
        End If
    End Sub

    Public Overrides Sub OnPageShown()
        GridHelper.StyleGrid(gridHasil)
        LoadPilihanPengampuan()
    End Sub

#End Region

#Region "Muat Data"

    Private Sub LoadPilihanPengampuan()
        Dim dosenId As Long = 1
        If AppSession.CurrentUser IsNot Nothing AndAlso AppSession.CurrentUser.DosenId.HasValue Then
            dosenId = AppSession.CurrentUser.DosenId.Value
        End If

        _pengampuanList = HasilEdomDosenController.GetDaftarPengampuan(dosenId)

        cmbPengampuan.Items.Clear()
        If _pengampuanList.Count = 0 Then
            cmbPengampuan.Items.Add("Tidak ada mata kuliah")
            cmbPengampuan.SelectedIndex = 0
            gridHasil.Rows.Clear()
            hdrHasil.SideText = "0 indikator"
            Return
        End If

        For Each p In _pengampuanList
            cmbPengampuan.Items.Add(p.KodeMataKuliah & " - " & p.MataKuliah & " (" & p.Kelas & ")")
        Next

        Dim targetIdx As Integer = 0
        If _selectedPengampuanId > 0 Then
            Dim foundIdx = _pengampuanList.FindIndex(Function(x) x.PengampuanId = _selectedPengampuanId)
            If foundIdx >= 0 Then targetIdx = foundIdx
        End If

        cmbPengampuan.SelectedIndex = targetIdx
        LoadDetailHasil()
    End Sub

    Private Sub LoadDetailHasil()
        If _pengampuanList.Count = 0 OrElse cmbPengampuan.SelectedIndex < 0 Then Return

        Dim terpilih = _pengampuanList(cmbPengampuan.SelectedIndex)
        Dim listButir = HasilEdomDosenController.GetDetailHasilButir(terpilih.PengampuanId)

        gridHasil.Rows.Clear()
        For Each b In listButir
            Dim predikat As String = "Belum Ada Nilai"
            If b.SkorRataRata >= 4.5 Then
                predikat = "Sangat Baik"
            ElseIf b.SkorRataRata >= 3.75 Then
                predikat = "Baik"
            ElseIf b.SkorRataRata >= 3.0 Then
                predikat = "Cukup"
            ElseIf b.SkorRataRata > 0 Then
                predikat = "Kurang"
            End If

            Dim rowIndex As Integer = gridHasil.Rows.Add(
                b.NomorButir.ToString(),
                b.Kompetensi,
                b.Pertanyaan,
                If(b.SkorRataRata > 0, b.SkorRataRata.ToString("0.00"), "-"),
                predikat
            )

            If predikat = "Sangat Baik" Then
                gridHasil.Rows(rowIndex).DefaultCellStyle.ForeColor = AppTheme.Success
            ElseIf predikat = "Kurang" Then
                gridHasil.Rows(rowIndex).DefaultCellStyle.ForeColor = AppTheme.Danger
            End If
        Next

        gridHasil.ClearSelection()
        hdrHasil.SideText = "Responden: " & terpilih.JumlahResponden & " dari " & terpilih.JumlahPeserta & " mhs  *  Rata-rata: " &
                            If(terpilih.SkorRataRata > 0, terpilih.SkorRataRata.ToString("0.00"), "-")
    End Sub

#End Region

#Region "Event Handlers"

    Private Sub cmbPengampuan_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbPengampuan.SelectedIndexChanged
        LoadDetailHasil()
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        LoadPilihanPengampuan()
    End Sub

#End Region

End Class
