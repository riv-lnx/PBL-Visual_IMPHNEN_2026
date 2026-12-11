''' <summary>
''' Kumpulan entitas data (POCO / View Model) untuk kebutuhan halaman Admin.
''' Berisi struktur data murni tanpa sintaks query database.
''' </summary>

#Region "Entitas Dasbor Admin"

Public Class AdminDashboardStatsModel

    Public Property TotalMahasiswa As Integer = 0
    Public Property TotalDosen As Integer = 0
    Public Property TotalMataKuliah As Integer = 0
    Public Property TotalPengampuan As Integer = 0

    Public Property JumlahEvaluasiSelesai As Integer = 0
    Public Property JumlahEvaluasiDraft As Integer = 0
    Public Property JumlahEvaluasiBelum As Integer = 0
    Public Property PersenPartisipasi As Double = 0.0

    Public Property PeriodeId As Long = 0
    Public Property TahunAjaranAktif As String = "-"
    Public Property SemesterAktif As String = "-"
    Public Property StatusEdom As String = "tidak_ada_periode"     ' tidak_ada_periode | belum_dibuka | dibuka | ditutup | dipublikasi
    Public Property TanggalBukaEdom As Date? = Nothing
    Public Property TanggalTutupEdom As Date? = Nothing

    Public ReadOnly Property StatusEdomText As String
        Get
            Select Case If(StatusEdom, "").ToLower()
                Case "tidak_ada_periode" : Return "Belum Aktif"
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

    Public ReadOnly Property PersenText As String
        Get
            Return PersenTerisi.ToString("0.#") & "%"
        End Get
    End Property

    Public ReadOnly Property RasioText As String
        Get
            Return JumlahResponden & " dari " & JumlahPeserta & " mahasiswa"
        End Get
    End Property

End Class

#End Region

#Region "Entitas CRUD Mahasiswa & Dosen"

Public Class MahasiswaDetailModel

    Public Property MahasiswaId As Long = 0
    Public Property AkunId As Long = 0
    Public Property Nim As String = ""
    Public Property Nama As String = ""
    Public Property Username As String = ""
    Public Property Email As String = ""
    Public Property Password As String = ""
    Public Property JurusanId As Long = 0
    Public Property NamaJurusan As String = ""
    Public Property ProgramStudiId As Long = 1
    Public Property NamaProdi As String = ""
    Public Property ProgramStudi As String = ""
    Public Property KelasId As Long? = 1
    Public Property NamaKelas As String = ""
    Public Property Kelas As String = ""
    Public Property Angkatan As Integer = 2024
    Public Property StatusAkun As String = "aktif"          ' aktif | nonaktif
    Public Property StatusMahasiswa As String = "aktif"     ' aktif | cuti | lulus | nonaktif

    Public ReadOnly Property StatusText As String
        Get
            Return If(StatusAkun.ToLower() = "aktif", "Aktif", "Nonaktif")
        End Get
    End Property

    Public ReadOnly Property IsAktif As Boolean
        Get
            Return StatusAkun.ToLower() = "aktif"
        End Get
    End Property

End Class

Public Class DosenDetailModel

    Public Property DosenId As Long = 0
    Public Property AkunId As Long = 0
    Public Property Nip As String = ""
    Public Property Nama As String = ""
    Public Property Email As String = ""
    Public Property Password As String = ""
    Public Property StatusAkun As String = "aktif"          ' aktif | nonaktif
    Public Property Username As String = ""
    Public Property JurusanId As Long = 0
    Public Property KodeJurusan As String = ""
    Public Property NamaJurusan As String = ""
    Public Property ProgramStudiId As Long = 0
    Public Property NamaProdi As String = ""

    Public ReadOnly Property StatusText As String
        Get
            Return If(StatusAkun.ToLower() = "aktif", "Aktif", "Nonaktif")
        End Get
    End Property

    Public ReadOnly Property IsAktif As Boolean
        Get
            Return StatusAkun.ToLower() = "aktif"
        End Get
    End Property

End Class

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

#Region "Entitas Data Akademik & Periode"

Public Class PeriodeAkademikDetailModel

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
    Public Property NamaInstrumen As String = "Instrumen Standar EDOM"

    Public Property NamaInstrumenEdom As String
        Get
            Return NamaInstrumen
        End Get
        Set(value As String)
            NamaInstrumen = value
        End Set
    End Property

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

    Public ReadOnly Property NamaPeriode As String
        Get
            If String.IsNullOrEmpty(Semester) Then Return TahunAjaran
            Return TahunAjaran & " " & Char.ToUpper(Semester(0)) & Semester.Substring(1).ToLower()
        End Get
    End Property

    Public ReadOnly Property RentangWaktuText As String
        Get
            If TanggalBukaEdom.HasValue AndAlso TanggalTutupEdom.HasValue Then
                Return TanggalBukaEdom.Value.ToString("dd MMM yyyy") & " s.d. " & TanggalTutupEdom.Value.ToString("dd MMM yyyy")
            End If
            Return "Jadwal belum ditentukan"
        End Get
    End Property

    Public ReadOnly Property IsPengisianDibuka As Boolean
        Get
            If If(StatusEdom, "").Trim().ToLowerInvariant() <> "dibuka" Then Return False
            If TanggalBukaEdom.HasValue AndAlso Date.Today < TanggalBukaEdom.Value.Date Then Return False
            If TanggalTutupEdom.HasValue AndAlso Date.Today > TanggalTutupEdom.Value.Date Then Return False
            Return True
        End Get
    End Property

End Class

Public Class KelasDetailModel

    Public Property Id As Long = 0
    Public Property JurusanId As Long = 0
    Public Property ProgramStudiId As Long = 1
    Public Property NamaProdi As String = ""
    Public Property NamaJurusan As String = ""
    Public Property NamaKelas As String = ""
    Public Property JumlahMahasiswa As Integer = 0

    Public Property ProgramStudi As String
        Get
            Return NamaProdi
        End Get
        Set(value As String)
            NamaProdi = value
        End Set
    End Property

    Public Property Nama As String
        Get
            Return NamaKelas
        End Get
        Set(value As String)
            NamaKelas = value
        End Set
    End Property

End Class

Public Class MataKuliahDetailModel

    Public Property Id As Long = 0
    Public Property Kode As String = ""
    Public Property Nama As String = ""
    Public Property Sks As Integer = 3
    Public Property JurusanId As Long = 0
    Public Property NamaJurusan As String = ""
    Public Property ProgramStudiId As Long = 0
    Public Property NamaProdi As String = ""
    Public Property JumlahPengampuan As Integer = 0

    Public ReadOnly Property SksText As String
        Get
            Return Sks & " SKS"
        End Get
    End Property

End Class

Public Class PengampuanDetailModel

    Public Property Id As Long = 0
    Public Property PeriodeAkademikId As Long = 1
    Public Property NamaPeriode As String = ""
    Public Property TahunAjaran As String = ""
    Public Property Semester As String = ""
    Public Property KelasId As Long = 1
    Public Property NamaKelas As String = ""
    Public Property Kelas As String
        Get
            Return NamaKelas
        End Get
        Set(value As String)
            NamaKelas = value
        End Set
    End Property
    Public Property ProgramStudiId As Long = 1
    Public Property NamaProdi As String = ""
    Public Property ProgramStudi As String
        Get
            Return NamaProdi
        End Get
        Set(value As String)
            NamaProdi = value
        End Set
    End Property
    Public Property MataKuliahId As Long = 1
    Public Property KodeMataKuliah As String = ""
    Public Property NamaMataKuliah As String = ""
    Public Property MataKuliah As String
        Get
            Return NamaMataKuliah
        End Get
        Set(value As String)
            NamaMataKuliah = value
        End Set
    End Property
    Public Property Sks As Integer = 3
    Public Property DosenId As Long = 1
    Public Property NipDosen As String = ""
    Public Property NamaDosen As String = ""
    Public Property IsTeamTeaching As Boolean = False
    Public Property JumlahDosenTeam As Integer = 1
    Public Property JumlahPeserta As Integer = 0
    Public Property JumlahResponden As Integer = 0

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

Public Class DropdownItemModel
    Implements IConvertible

    Public Property Key As Long
    Public Property Value As String

    Public Sub New(key As Long, value As String)
        Me.Key = key
        Me.Value = value
    End Sub

    Public Overloads Overrides Function ToString() As String
        Return Value
    End Function

    ' --- Implementasi IConvertible agar Convert.ToInt64 / CLng selalu aman ---
    Public Function GetTypeCode() As TypeCode Implements IConvertible.GetTypeCode
        Return TypeCode.Int64
    End Function

    Public Function ToBoolean(provider As IFormatProvider) As Boolean Implements IConvertible.ToBoolean
        Return Key <> 0
    End Function

    Public Function ToByte(provider As IFormatProvider) As Byte Implements IConvertible.ToByte
        Return CByte(Key)
    End Function

    Public Function ToChar(provider As IFormatProvider) As Char Implements IConvertible.ToChar
        Return Convert.ToChar(Key)
    End Function

    Public Function ToDateTime(provider As IFormatProvider) As Date Implements IConvertible.ToDateTime
        Return Date.MinValue
    End Function

    Public Function ToDecimal(provider As IFormatProvider) As Decimal Implements IConvertible.ToDecimal
        Return CDec(Key)
    End Function

    Public Function ToDouble(provider As IFormatProvider) As Double Implements IConvertible.ToDouble
        Return CDbl(Key)
    End Function

    Public Function ToInt16(provider As IFormatProvider) As Short Implements IConvertible.ToInt16
        Return CShort(Key)
    End Function

    Public Function ToInt32(provider As IFormatProvider) As Integer Implements IConvertible.ToInt32
        Return CInt(Key)
    End Function

    Public Function ToInt64(provider As IFormatProvider) As Long Implements IConvertible.ToInt64
        Return Key
    End Function

    Public Function ToSByte(provider As IFormatProvider) As SByte Implements IConvertible.ToSByte
        Return CSByte(Key)
    End Function

    Public Function ToSingle(provider As IFormatProvider) As Single Implements IConvertible.ToSingle
        Return CSng(Key)
    End Function

    Public Overloads Function ToString(provider As IFormatProvider) As String Implements IConvertible.ToString
        Return Value
    End Function

    Public Function ToType(conversionType As Type, provider As IFormatProvider) As Object Implements IConvertible.ToType
        If conversionType = GetType(Long) Then Return Key
        If conversionType = GetType(Integer) Then Return CInt(Key)
        If conversionType = GetType(String) Then Return Value
        Return Convert.ChangeType(Key, conversionType, provider)
    End Function

    Public Function ToUInt16(provider As IFormatProvider) As UShort Implements IConvertible.ToUInt16
        Return CUShort(Key)
    End Function

    Public Function ToUInt32(provider As IFormatProvider) As UInteger Implements IConvertible.ToUInt32
        Return CUInt(Key)
    End Function

    Public Function ToUInt64(provider As IFormatProvider) As ULong Implements IConvertible.ToUInt64
        Return CULng(Key)
    End Function

End Class

#End Region

#Region "Entitas Hasil EDOM Admin"

Public Class HasilEdomDosenModel

    Public Property PeriodeAkademikId As Long
    Public Property TahunAjaran As String = ""
    Public Property Semester As String = ""
    Public Property StatusEdom As String = ""
    Public Property DosenId As Long
    Public Property PengampuanId As Long
    Public Property NamaDosen As String = ""
    Public Property Nip As String = ""
    Public Property KodeMataKuliah As String = ""
    Public Property MataKuliah As String = ""
    Public Property Kelas As String = ""
    Public Property JumlahResponden As Integer = 0
    Public Property JumlahMahasiswa As Integer = 0
    Public Property JumlahPeserta As Integer = 0
    Public Property KompetensiPedagogik As Double?
    Public Property KompetensiProfesional As Double?
    Public Property KompetensiKepribadian As Double?
    Public Property KompetensiSosial As Double?
    Public Property FuzzyPedagogik As Double?
    Public Property FuzzyProfesional As Double?
    Public Property FuzzyKepribadian As Double?
    Public Property FuzzySosial As Double?
    Public Property KategoriPedagogik As String = "-"
    Public Property KategoriProfesional As String = "-"
    Public Property KategoriKepribadian As String = "-"
    Public Property KategoriSosial As String = "-"
    Public Property NilaiEdom As Double?
    Public Property NilaiFuzzy As Double?
    Public Property KategoriFuzzy As String = ""
    Public Property DetailFuzzyJson As String = ""
    Public Property NilaiRataRata As Double?
    Public Property SkorRataRata As Double = 0.0
    Public Property Predikat As String = "-"
    Public Property Kategori As String = "-"
    Public Property IsDikonfirmasi As Boolean = False
    Public Property TanggalKonfirmasi As Date?

    Public ReadOnly Property HasFuzzy As Boolean
        Get
            Return NilaiFuzzy.HasValue AndAlso NilaiFuzzy.Value > 0
        End Get
    End Property

    Public ReadOnly Property SkorPedagogikTampil As Double?
        Get
            If FuzzyPedagogik.HasValue AndAlso FuzzyPedagogik.Value > 0 Then Return FuzzyPedagogik
            Return KompetensiPedagogik
        End Get
    End Property

    Public ReadOnly Property SkorProfesionalTampil As Double?
        Get
            If FuzzyProfesional.HasValue AndAlso FuzzyProfesional.Value > 0 Then Return FuzzyProfesional
            Return KompetensiProfesional
        End Get
    End Property

    Public ReadOnly Property SkorKepribadianTampil As Double?
        Get
            If FuzzyKepribadian.HasValue AndAlso FuzzyKepribadian.Value > 0 Then Return FuzzyKepribadian
            Return KompetensiKepribadian
        End Get
    End Property

    Public ReadOnly Property SkorSosialTampil As Double?
        Get
            If FuzzySosial.HasValue AndAlso FuzzySosial.Value > 0 Then Return FuzzySosial
            Return KompetensiSosial
        End Get
    End Property

    Public ReadOnly Property NilaiEdomTampil As Double?
        Get
            If NilaiFuzzy.HasValue AndAlso NilaiFuzzy.Value > 0 Then Return NilaiFuzzy
            If SkorRataRata > 0 Then Return SkorRataRata
            Return Nothing
        End Get
    End Property

    Public ReadOnly Property StatusPengisianText As String
        Get
            If JumlahResponden > 0 Then
                Return "Sudah Terisi (" & JumlahResponden & " Mhs)"
            Else
                Return "Belum Terisi"
            End If
        End Get
    End Property

    Public ReadOnly Property StatusKonfirmasiText As String
        Get
            If IsDikonfirmasi Then
                Return "Dipublikasi"
            Else
                Return "Belum Dipublikasi"
            End If
        End Get
    End Property

End Class

Public Class StatistikHasilEdomModel

    Public Property TotalPengampuan As Integer = 0
    Public Property TotalDosen As Integer = 0
    Public Property RataRataKeseluruhan As Double = 0.0
    Public Property NilaiTertinggi As Double = 0.0
    Public Property NilaiTerendah As Double = 0.0
    Public Property JumlahSangatBaik As Integer = 0
    Public Property JumlahBaik As Integer = 0
    Public Property JumlahCukup As Integer = 0
    Public Property JumlahKurang As Integer = 0

End Class

''' <summary>
''' Model ringkasan hasil EDOM pada level Dosen.
''' Merangkum jumlah pengampuan; nilai fuzzy tetap tersedia per pengampuan dan tidak diagregasi lintas kelas.
''' </summary>
Public Class RingkasanDosenHasilEdomModel

    Public Property DosenId As Long = 0
    Public Property Nip As String = ""
    Public Property NamaDosen As String = ""
    Public Property JurusanId As Long = 0
    Public Property NamaJurusan As String = ""
    Public Property ProgramStudiId As Long = 0
    Public Property NamaProdi As String = ""
    Public Property Email As String = ""
    Public Property StatusAkun As String = "aktif"
    Public Property JumlahPengampuan As Integer = 0
    Public Property TotalResponden As Integer = 0
    Public Property TotalPeserta As Integer = 0
    Public Property IsDikonfirmasi As Boolean = False
    Public Property SkorRataRata As Double = 0.0
    Public Property NilaiFuzzyRataRata As Double = 0.0
    Public Property KategoriFuzzy As String = ""
    Public Property Predikat As String = "-"
    Public Property DaftarPengampuan As New List(Of HasilEdomDosenModel)()

    Public ReadOnly Property HasFuzzy As Boolean
        Get
            Return False
        End Get
    End Property

    Public ReadOnly Property StatusPengisian As String
        Get
            If TotalResponden > 0 Then
                Return "Sudah Terisi (" & TotalResponden & " Mhs)"
            Else
                Return "Belum Terisi"
            End If
        End Get
    End Property

    Public ReadOnly Property StatusKonfirmasiText As String
        Get
            If IsDikonfirmasi Then
                Return "Dipublikasi"
            Else
                Return "Belum Dipublikasi"
            End If
        End Get
    End Property

    Public ReadOnly Property JurusanProdiText As String
        Get
            If Not String.IsNullOrEmpty(NamaJurusan) AndAlso Not String.IsNullOrEmpty(NamaProdi) Then
                Return NamaJurusan & " - " & NamaProdi
            ElseIf Not String.IsNullOrEmpty(NamaJurusan) Then
                Return NamaJurusan
            ElseIf Not String.IsNullOrEmpty(NamaProdi) Then
                Return NamaProdi
            Else
                Return "-"
            End If
        End Get
    End Property

    Public ReadOnly Property SkorText As String
        Get
            If SkorRataRata > 0 Then
                Return SkorRataRata.ToString("0.00") & " / 5.00"
            Else
                Return "-"
            End If
        End Get
    End Property

End Class

#End Region
