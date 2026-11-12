''' <summary>
''' Kumpulan model data untuk kebutuhan halaman Dosen.
''' </summary>

#Region "Model Dasbor Dosen"

''' <summary>
''' Ringkasan data statistik untuk halaman Dasbor Dosen.
''' </summary>
Public Class DosenDashboardStatsModel

    Public Property TotalMataKuliah As Integer = 0
    Public Property TotalKelas As Integer = 0
    Public Property TotalMahasiswaPeserta As Integer = 0
    Public Property TotalResponden As Integer = 0
    Public Property SkorRataRata As Double = 0.0
    Public Property Predikat As String = "Baik"

    Public ReadOnly Property PersenResponden As Double
        Get
            If TotalMahasiswaPeserta <= 0 Then Return 0.0
            Return Math.Round((TotalResponden * 100.0) / TotalMahasiswaPeserta, 1)
        End Get
    End Property

End Class

''' <summary>
''' Ringkasan pengampuan dosen dan progres EDOM per kelas.
''' </summary>
Public Class DosenPengampuanItemModel

    Public Property PengampuanId As Long
    Public Property KodeMataKuliah As String = ""
    Public Property MataKuliah As String = ""
    Public Property Kelas As String = ""
    Public Property Sks As Integer = 3
    Public Property JumlahPeserta As Integer = 0
    Public Property JumlahResponden As Integer = 0
    Public Property SkorRataRata As Double = 0.0
    Public Property Predikat As String = "Belum Ada Nilai"

    Public ReadOnly Property PersenTerisi As Double
        Get
            If JumlahPeserta <= 0 Then Return 0.0
            Return Math.Round((JumlahResponden * 100.0) / JumlahPeserta, 1)
        End Get
    End Property

End Class

#End Region

#Region "Model Hasil EDOM Per Butir & Kompetensi"

''' <summary>
''' Rekapitulasi penilaian per butir kuesioner untuk dosen yang login.
''' </summary>
Public Class DosenHasilButirModel

    Public Property NomorButir As Integer
    Public Property Kompetensi As String = ""
    Public Property Pertanyaan As String = ""
    Public Property SkorRataRata As Double = 0.0

End Class

#End Region
