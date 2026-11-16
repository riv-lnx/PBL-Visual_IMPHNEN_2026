''' <summary>
''' Riwayat evaluasi yang sudah dikirim mahasiswa (semua periode akademik).
''' Dilengkapi pencarian instan, status pills, dan kartu statistik ringkasan.
''' </summary>
Public Class RiwayatPage

    Private _allData As New List(Of RiwayatEvaluasiModel)()

    Public Sub New()
        InitializeComponent()
        SetupGridColumns()
    End Sub

    Private Sub SetupGridColumns()
        gridRiwayat.Columns.Clear()
        gridRiwayat.Columns.Add("colNo", "No")
        gridRiwayat.Columns.Add("colPeriode", "Tahun & Semester")
        gridRiwayat.Columns.Add("colDosen", "Nama Dosen")
        gridRiwayat.Columns.Add("colMatkul", "Mata Kuliah")
        gridRiwayat.Columns.Add("colKelas", "Kelas")
        gridRiwayat.Columns.Add("colDikirim", "Waktu Pengiriman")
        gridRiwayat.Columns.Add("colStatus", "Status")

        gridRiwayat.Columns("colNo").FillWeight = 6
        gridRiwayat.Columns("colPeriode").FillWeight = 16
        gridRiwayat.Columns("colDosen").FillWeight = 26
        gridRiwayat.Columns("colMatkul").FillWeight = 26
        gridRiwayat.Columns("colKelas").FillWeight = 10
        gridRiwayat.Columns("colDikirim").FillWeight = 18
        gridRiwayat.Columns("colStatus").FillWeight = 12

        GridHelper.StyleGrid(gridRiwayat)
        GridHelper.AttachStatusPills(gridRiwayat, "colStatus")
    End Sub

    Public Overrides ReadOnly Property PageTitle As String
        Get
            Return "Riwayat EDOM"
        End Get
    End Property

    Public Overrides ReadOnly Property PageSubtitle As String
        Get
            Return "Daftar evaluasi dosen yang telah berhasil Anda kirimkan"
        End Get
    End Property

    Public Overrides Sub OnPageShown()
        LoadData()
    End Sub

    Private Sub LoadData()
        _allData = RiwayatEdomController.GetRiwayat()
        TampilkanData()

        ' Perbarui kartu statistik
        statTotalRiwayat.Value = _allData.Count & " Evaluasi Selesai"
        If _allData.Count > 0 Then
            Dim terakhir = _allData(0).DikirimPada
            statStatus.Value = "Terakhir: " & terakhir.ToString("dd MMM yyyy")
        Else
            statStatus.Value = "Belum Ada Pengiriman"
        End If
    End Sub

    Private Sub TampilkanData()
        Dim kw As String = txtCari.Text.Trim().ToLower()
        Dim filter = If(String.IsNullOrEmpty(kw),
                        _allData,
                        _allData.Where(Function(r) r.NamaDosen.ToLower().Contains(kw) OrElse
                                                  r.MataKuliah.ToLower().Contains(kw) OrElse
                                                  r.Kelas.ToLower().Contains(kw) OrElse
                                                  r.TahunAjaran.ToLower().Contains(kw)).ToList())

        gridRiwayat.Rows.Clear()
        Dim no As Integer = 1
        For Each r As RiwayatEvaluasiModel In filter
            gridRiwayat.Rows.Add(
                no.ToString(),
                r.TahunAjaran & " (" & r.Semester & ")",
                r.NamaDosen,
                r.MataKuliah,
                r.Kelas,
                r.DikirimPada.ToString("dd MMM yyyy, HH:mm"),
                "Selesai"
            )
            no += 1
        Next

        GridHelper.EnableSorting(gridRiwayat)
        gridRiwayat.ClearSelection()
        hdrRiwayat.SideText = filter.Count & " dari " & _allData.Count & " evaluasi terkirim"
    End Sub

    Private Sub txtCari_TextChanged(sender As Object, e As EventArgs) Handles txtCari.TextChanged
        TampilkanData()
    End Sub

End Class
