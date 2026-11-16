''' <summary>Riwayat evaluasi yang sudah dikirim mahasiswa (semua periode).</summary>
Public Class RiwayatPage

    Public Sub New()
        InitializeComponent()

        gridRiwayat.Columns.Add("colPeriode", "Periode")
        gridRiwayat.Columns.Add("colDosen", "Dosen")
        gridRiwayat.Columns.Add("colMatkul", "Mata Kuliah")
        gridRiwayat.Columns.Add("colKelas", "Kelas")
        gridRiwayat.Columns.Add("colDikirim", "Dikirim pada")

        gridRiwayat.Columns("colPeriode").FillWeight = 16
        gridRiwayat.Columns("colDosen").FillWeight = 28
        gridRiwayat.Columns("colMatkul").FillWeight = 28
        gridRiwayat.Columns("colKelas").FillWeight = 10
        gridRiwayat.Columns("colDikirim").FillWeight = 18
    End Sub

    Public Overrides ReadOnly Property PageTitle As String
        Get
            Return "Riwayat"
        End Get
    End Property

    Public Overrides ReadOnly Property PageSubtitle As String
        Get
            Return "Daftar evaluasi dosen yang pernah Anda kirim"
        End Get
    End Property

    Public Overrides Sub OnPageShown()
        GridHelper.StyleGrid(gridRiwayat)   ' di sini (bukan di konstruktor) agar ukuran mengikuti DPI yang benar

        Dim data As List(Of RiwayatEvaluasiModel) = RiwayatEdomController.GetRiwayat()

        gridRiwayat.Rows.Clear()
        For Each r As RiwayatEvaluasiModel In data
            gridRiwayat.Rows.Add(r.TahunAjaran & " " & r.Semester,
                                 r.NamaDosen, r.MataKuliah, r.Kelas,
                                 r.DikirimPada.ToString("dd MMM yyyy, HH:mm"))
        Next
        gridRiwayat.ClearSelection()

        hdrRiwayat.SideText = data.Count & " evaluasi"
    End Sub

End Class
