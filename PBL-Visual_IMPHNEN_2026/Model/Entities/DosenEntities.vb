''' <summary>
''' Kumpulan entitas data (POCO / View Model) untuk kebutuhan halaman Dosen.
''' Berisi struktur data murni tanpa sintaks query database.
''' </summary>

#Region "Entitas Dasbor Dosen"

Public Class DosenDashboardStatsModel

    Public Property TotalMataKuliah As Integer = 0
    Public Property TotalKelas As Integer = 0
    Public Property TotalMahasiswaPeserta As Integer = 0
    Public Property TotalResponden As Integer = 0
    Public Property SkorRataRata As Double = 0.0
    Public Property NilaiFuzzyRataRata As Double = 0.0
    Public Property Predikat As String = "Baik"

    Public ReadOnly Property PersenResponden As Double
        Get
            If TotalMahasiswaPeserta <= 0 Then Return 0.0
            Return Math.Round((TotalResponden * 100.0) / TotalMahasiswaPeserta, 1)
        End Get
    End Property

End Class

Public Class DosenPengampuanItemModel

    Public Property PengampuanId As Long
    Public Property DosenId As Long = 0
    Public Property NamaDosen As String = ""
    Public Property Nip As String = ""
    Public Property KodeMataKuliah As String = ""
    Public Property MataKuliah As String = ""
    Public Property Kelas As String = ""
    Public Property Sks As Integer = 3
    Public Property JumlahPeserta As Integer = 0
    Public Property JumlahResponden As Integer = 0
    Public Property SkorRataRata As Double = 0.0
    Public Property NilaiFuzzy As Double?
    Public Property KategoriFuzzy As String = ""
    Public Property Predikat As String = "Belum Ada Nilai"
    Public Property IsDikonfirmasi As Boolean = False
    Public Property KompetensiPedagogik As Double?
    Public Property KompetensiProfesional As Double?
    Public Property KompetensiKepribadian As Double?
    Public Property KompetensiSosial As Double?

    Public ReadOnly Property PersenTerisi As Double
        Get
            If JumlahPeserta <= 0 Then Return 0.0
            Return Math.Round((JumlahResponden * 100.0) / JumlahPeserta, 1)
        End Get
    End Property

    Public ReadOnly Property StatusKonfirmasiText As String
        Get
            If IsDikonfirmasi Then
                Return "Sudah Dikirim"
            Else
                Return "Menunggu Konfirmasi Admin"
            End If
        End Get
    End Property

End Class

#End Region

#Region "Entitas Hasil EDOM Per Butir Dosen"

Public Class DosenHasilButirModel

    Public Property NomorButir As Integer
    Public Property Kompetensi As String = ""
    Public Property Pertanyaan As String = ""
    Public Property SkorRataRata As Double = 0.0

End Class

#End Region
