''' <summary>
''' Satu "tugas evaluasi" milik mahasiswa = satu baris pengampuan (dosen mengajar mata kuliah di kelas).
''' Nanti diisi dari view v_tugas_evaluasi.
''' </summary>
Public Class TugasEvaluasiModel
    Public Property PengampuanId As Long
    Public Property NamaDosen As String = ""
    Public Property KodeMataKuliah As String = ""
    Public Property MataKuliah As String = ""
    Public Property Kelas As String = ""

    ''' <summary>belum | draft | selesai  (sama dengan v_tugas_evaluasi.status_pengisian)</summary>
    Public Property Status As String = "belum"

    Public ReadOnly Property StatusText As String
        Get
            Select Case Status
                Case "selesai" : Return "Selesai"
                Case "draft" : Return "Draft"
                Case Else : Return "Belum diisi"
            End Select
        End Get
    End Property

    Public ReadOnly Property StatusBadge As BadgeKind
        Get
            Select Case Status
                Case "selesai" : Return BadgeKind.Success
                Case "draft" : Return BadgeKind.Warning
                Case Else : Return BadgeKind.Danger
            End Select
        End Get
    End Property

    ''' <summary>Teks yang tampil di ComboBox.</summary>
    Public Overrides Function ToString() As String
        Return NamaDosen & "  -  " & MataKuliah & "  (" & StatusText & ")"
    End Function
End Class

''' <summary>Satu pertanyaan EDOM (tabel butir_edom).</summary>
Public Class ButirEdomModel
    Public Property Id As Long
    Public Property Nomor As Integer
    Public Property Pertanyaan As String = ""
End Class

''' <summary>Satu kelompok kompetensi (A-D) beserta butir-butirnya (tabel kompetensi_edom).</summary>
Public Class KompetensiEdomModel
    Public Property Id As Long
    Public Property Kode As String = ""
    Public Property Nama As String = ""
    Public ReadOnly Butir As New List(Of ButirEdomModel)
End Class

''' <summary>Satu evaluasi yang sudah dikirim mahasiswa (untuk halaman Riwayat).</summary>
Public Class RiwayatEvaluasiModel
    Public Property TahunAjaran As String = ""
    Public Property Semester As String = ""
    Public Property NamaDosen As String = ""
    Public Property MataKuliah As String = ""
    Public Property Kelas As String = ""
    Public Property DikirimPada As Date
End Class
