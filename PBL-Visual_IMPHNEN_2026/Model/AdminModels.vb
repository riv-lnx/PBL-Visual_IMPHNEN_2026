''' <summary>
''' Kumpulan model data untuk kebutuhan halaman Admin.
''' Mengikuti arsitektur model aplikasi (POCO tanpa ketergantungan UI).
''' </summary>

#Region "Model Dasbor Admin"

''' <summary>
''' Ringkasan data statistik untuk halaman Dasbor Admin.
''' </summary>
Public Class AdminDashboardStatsModel

    Public Property TotalMahasiswa As Integer = 0
    Public Property TotalDosen As Integer = 0
    Public Property TotalMataKuliah As Integer = 0
    Public Property TotalPengampuan As Integer = 0

    Public Property JumlahEvaluasiSelesai As Integer = 0
    Public Property JumlahEvaluasiDraft As Integer = 0
    Public Property JumlahEvaluasiBelum As Integer = 0
    Public Property PersenPartisipasi As Double = 0.0

    Public Property PeriodeId As Long = 1
    Public Property TahunAjaranAktif As String = "2026/2027"
    Public Property SemesterAktif As String = "Ganjil"
    Public Property StatusEdom As String = "dibuka"     ' belum_dibuka | dibuka | ditutup | dipublikasi
    Public Property TanggalBukaEdom As Date? = New Date(2026, 11, 1)
    Public Property TanggalTutupEdom As Date? = New Date(2026, 12, 20)

    ''' <summary>Label status EDOM untuk ditampilkan di layar.</summary>
    Public ReadOnly Property StatusEdomText As String
        Get
            Select Case StatusEdom.ToLower()
                Case "dibuka" : Return "EDOM Dibuka"
                Case "ditutup" : Return "EDOM Ditutup"
                Case "dipublikasi" : Return "Hasil Dipublikasi"
                Case Else : Return "Belum Dibuka"
            End Select
        End Get
    End Property

    Public ReadOnly Property RentangWaktuText As String
        Get
            If TanggalBukaEdom.HasValue AndAlso TanggalTutupEdom.HasValue Then
                Return TanggalBukaEdom.Value.ToString("dd MMM yyyy") & " s.d. " & TanggalTutupEdom.Value.ToString("dd MMM yyyy")
            Else
                Return "Jadwal belum ditentukan"
            End If
        End Get
    End Property

End Class

''' <summary>
''' Satu baris rekapitulasi pengisian EDOM per pengampuan (dosen + mata kuliah + kelas).
''' </summary>
Public Class RekapPengisianAdminModel

    Public Property PengampuanId As Long
    Public Property NamaDosen As String = ""
    Public Property NipDosen As String = ""
    Public Property MataKuliah As String = ""
    Public Property KodeMataKuliah As String = ""
    Public Property Kelas As String = ""
    Public Property JumlahPeserta As Integer = 0
    Public Property JumlahResponden As Integer = 0
    Public Property PersenTerisi As Double = 0.0

    ''' <summary>Label persentase (mis. "75%").</summary>
    Public ReadOnly Property PersenText As String
        Get
            Return PersenTerisi.ToString("0.#") & "%"
        End Get
    End Property

    ''' <summary>Keterangan perbandingan responden/peserta.</summary>
    Public ReadOnly Property RasioText As String
        Get
            Return JumlahResponden & " dari " & JumlahPeserta & " mahasiswa"
        End Get
    End Property

End Class

#End Region

#Region "Model CRUD Mahasiswa & Dosen"

''' <summary>
''' Model detail akun mahasiswa untuk keperluan CRUD.
''' </summary>
Public Class MahasiswaDetailModel

    Public Property MahasiswaId As Long = 0
    Public Property AkunId As Long = 0
    Public Property Nim As String = ""
    Public Property Nama As String = ""
    Public Property Email As String = ""
    Public Property Password As String = ""
    Public Property ProgramStudiId As Long = 1
    Public Property NamaProdi As String = ""
    Public Property KelasId As Long = 1
    Public Property NamaKelas As String = ""
    Public Property Angkatan As Integer = 2024
    Public Property StatusAkun As String = "aktif"          ' aktif | nonaktif
    Public Property StatusMahasiswa As String = "aktif"     ' aktif | cuti | lulus | nonaktif

    Public ReadOnly Property StatusText As String
        Get
            Return If(StatusAkun.ToLower() = "aktif", "Aktif", "Nonaktif")
        End Get
    End Property

End Class

''' <summary>
''' Model detail akun dosen untuk keperluan CRUD.
''' </summary>
Public Class DosenDetailModel

    Public Property DosenId As Long = 0
    Public Property AkunId As Long = 0
    Public Property Nip As String = ""
    Public Property Nama As String = ""
    Public Property Email As String = ""
    Public Property Password As String = ""
    Public Property StatusAkun As String = "aktif"          ' aktif | nonaktif

    Public ReadOnly Property StatusText As String
        Get
            Return If(StatusAkun.ToLower() = "aktif", "Aktif", "Nonaktif")
        End Get
    End Property

End Class

''' <summary>
''' Data akun pengguna (Admin, Dosen, Mahasiswa) umum.
''' </summary>
Public Class AkunPenggunaModel

    Public Property Id As Long
    Public Property Username As String = ""
    Public Property Email As String = ""
    Public Property TipeProfil As String = ""   ' admin | dosen | mahasiswa
    Public Property Nama As String = ""
    Public Property NomorInduk As String = ""   ' NIM atau NIP
    Public Property Status As String = "aktif"  ' aktif | nonaktif
    Public Property InfoTambahan As String = "" ' misal: Prodi / Kelas

    Public ReadOnly Property PeranText As String
        Get
            Select Case TipeProfil.ToLower()
                Case "admin" : Return "Admin"
                Case "dosen" : Return "Dosen"
                Case Else : Return "Mahasiswa"
            End Select
        End Get
    End Property

    Public ReadOnly Property StatusText As String
        Get
            Return If(Status.ToLower() = "aktif", "Aktif", "Nonaktif")
        End Get
    End Property

End Class

#End Region

#Region "Model Data Akademik & Periode"

''' <summary>
''' Data lengkap periode akademik dan pengaturan waktu EDOM.
''' </summary>
Public Class PeriodeAkademikModel

    Public Property Id As Long = 1
    Public Property TahunAjaran As String = "2026/2027"
    Public Property Semester As String = "ganjil"
    Public Property TanggalMulai As Date = New Date(2026, 9, 1)
    Public Property TanggalSelesai As Date = New Date(2027, 1, 31)
    Public Property Status As String = "aktif"
    Public Property StatusEdom As String = "dibuka"
    Public Property TanggalBukaEdom As Date? = New Date(2026, 11, 1)
    Public Property TanggalTutupEdom As Date? = New Date(2026, 12, 20)
    Public Property InstrumenEdomId As Long? = 1
    Public Property NamaInstrumenEdom As String = "Instrumen Standar EDOM"

    Public ReadOnly Property StatusPeriodeText As String
        Get
            Return If(Status.ToLower() = "aktif", "Aktif", "Nonaktif")
        End Get
    End Property

    Public ReadOnly Property StatusEdomText As String
        Get
            Select Case StatusEdom.ToLower()
                Case "dibuka" : Return "Dibuka"
                Case "ditutup" : Return "Ditutup"
                Case "dipublikasi" : Return "Dipublikasi"
                Case Else : Return "Belum Dibuka"
            End Select
        End Get
    End Property

    ''' <summary>Label periode, mis. "2026/2027 Ganjil".</summary>
    Public ReadOnly Property NamaPeriode As String
        Get
            If String.IsNullOrEmpty(Semester) Then Return TahunAjaran
            Return TahunAjaran & " " & Char.ToUpper(Semester(0)) & Semester.Substring(1).ToLower()
        End Get
    End Property

    ''' <summary>Rentang jadwal pengisian, mis. "01 Nov 2026 s.d. 20 Des 2026".</summary>
    Public ReadOnly Property RentangWaktuText As String
        Get
            If TanggalBukaEdom.HasValue AndAlso TanggalTutupEdom.HasValue Then
                Return TanggalBukaEdom.Value.ToString("dd MMM yyyy") & " s.d. " & TanggalTutupEdom.Value.ToString("dd MMM yyyy")
            End If
            Return "Jadwal belum ditentukan"
        End Get
    End Property

    ''' <summary>
    ''' True bila mahasiswa BOLEH mengisi EDOM saat ini:
    ''' status "dibuka" DAN hari ini berada di antara tanggal buka dan tanggal tutup (inklusif).
    ''' </summary>
    Public ReadOnly Property IsPengisianDibuka As Boolean
        Get
            If StatusEdom.ToLower() <> "dibuka" Then Return False
            If Not TanggalBukaEdom.HasValue OrElse Not TanggalTutupEdom.HasValue Then Return False
            Return Date.Today >= TanggalBukaEdom.Value.Date AndAlso Date.Today <= TanggalTutupEdom.Value.Date
        End Get
    End Property

    ''' <summary>Keterangan singkat kondisi pengisian saat ini (untuk ditampilkan ke admin / mahasiswa).</summary>
    Public ReadOnly Property KeteranganPengisian As String
        Get
            Select Case StatusEdom.ToLower()
                Case "dibuka"
                    If Not TanggalBukaEdom.HasValue OrElse Not TanggalTutupEdom.HasValue Then Return "Status dibuka, tetapi jadwal belum lengkap."
                    If Date.Today < TanggalBukaEdom.Value.Date Then Return "Pengisian akan dimulai " & TanggalBukaEdom.Value.ToString("dd MMM yyyy") & "."
                    If Date.Today > TanggalTutupEdom.Value.Date Then Return "Jadwal pengisian sudah berakhir pada " & TanggalTutupEdom.Value.ToString("dd MMM yyyy") & "."
                    Dim sisa As Integer = CInt((TanggalTutupEdom.Value.Date - Date.Today).TotalDays)
                    Return "Pengisian sedang berlangsung, sisa " & sisa & " hari."
                Case "ditutup" : Return "Pengisian EDOM sudah ditutup oleh admin."
                Case "dipublikasi" : Return "Pengisian selesai dan hasil EDOM sudah dipublikasikan."
                Case Else : Return "Pengisian EDOM belum dibuka oleh admin."
            End Select
        End Get
    End Property

End Class

''' <summary>
''' Model entitas data akademik (Jurusan, Prodi, Kelas, Mata Kuliah, Pengampuan).
''' </summary>
Public Class DataAkademikItemModel

    Public Property Kategori As String = ""     ' Jurusan | Program Studi | Kelas | Mata Kuliah | Pengampuan
    Public Property Kode As String = ""
    Public Property Nama As String = ""
    Public Property Keterangan As String = ""

End Class

''' <summary>
''' Model detail kelas per program studi.
''' </summary>
Public Class KelasDetailModel

    Public Property Id As Long = 0
    Public Property ProgramStudiId As Long = 1
    Public Property NamaProdi As String = ""
    Public Property NamaJurusan As String = ""
    Public Property NamaKelas As String = ""
    Public Property JumlahMahasiswa As Integer = 0

End Class

''' <summary>
''' Model master mata kuliah.
''' </summary>
Public Class MataKuliahDetailModel

    Public Property Id As Long = 0
    Public Property Kode As String = ""
    Public Property Nama As String = ""
    Public Property Sks As Integer = 3

    Public ReadOnly Property SksText As String
        Get
            Return Sks & " SKS"
        End Get
    End Property

End Class

''' <summary>
''' Model penetapan pengampuan dosen mengajar mata kuliah tertentu di kelas tertentu pada suatu periode.
''' Mendukung team teaching (satu kelas dan mata kuliah dapat diajar lebih dari satu dosen).
''' Setiap penetapan dosen menjadi satu formulir evaluasi tersendiri.
''' </summary>
Public Class PengampuanDetailModel

    Public Property Id As Long = 0
    Public Property PeriodeAkademikId As Long = 1
    Public Property NamaPeriode As String = ""
    Public Property KelasId As Long = 1
    Public Property NamaKelas As String = ""
    Public Property ProgramStudiId As Long = 1
    Public Property NamaProdi As String = ""
    Public Property MataKuliahId As Long = 1
    Public Property KodeMataKuliah As String = ""
    Public Property NamaMataKuliah As String = ""
    Public Property DosenId As Long = 1
    Public Property NipDosen As String = ""
    Public Property NamaDosen As String = ""
    Public Property IsTeamTeaching As Boolean = False
    Public Property JumlahDosenTeam As Integer = 1

    Public ReadOnly Property StatusTeamTeachingText As String
        Get
            Return If(IsTeamTeaching, "Team Teaching (" & JumlahDosenTeam & " Dosen)", "Mandiri (1 Dosen)")
        End Get
    End Property

    Public ReadOnly Property InfoFormulirText As String
        Get
            Return "Formulir Evaluasi #" & Id
        End Get
    End Property

End Class

''' <summary>
''' Model pilihan instrumen EDOM untuk ComboBox periode akademik.
''' </summary>
Public Class InstrumenPilihanModel

    Public Property Id As Long = 0
    Public Property Nama As String = ""

End Class

#End Region

#Region "Model Hasil EDOM"

''' <summary>
''' Rekapitulasi hasil penilaian EDOM per dosen dan mata kuliah.
''' </summary>
Public Class HasilEdomDosenModel

    Public Property PengampuanId As Long
    Public Property NamaDosen As String = ""
    Public Property Nip As String = ""
    Public Property MataKuliah As String = ""
    Public Property Kelas As String = ""
    Public Property JumlahResponden As Integer = 0
    Public Property SkorRataRata As Double = 0.0
    Public Property Predikat As String = "Baik"

End Class

#End Region
