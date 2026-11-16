''' <summary>
''' Kumpulan entitas data (POCO / View Model) untuk kuesioner dan tugas evaluasi EDOM mahasiswa.
''' Berisi struktur data murni tanpa sintaks query database.
''' </summary>

Public Class TugasEvaluasiModel
    Public Property PengampuanId As Long
    Public Property NamaDosen As String = ""
    Public Property KodeMataKuliah As String = ""
    Public Property MataKuliah As String = ""
    Public Property Kelas As String = ""

    ''' <summary>belum | draft | selesai</summary>
    Public Property Status As String = "belum"

    Public ReadOnly Property StatusText As String
        Get
            Select Case Status.ToLower()
                Case "selesai" : Return "Selesai"
                Case "draft" : Return "Draft"
                Case Else : Return "Belum diisi"
            End Select
        End Get
    End Property

    Public ReadOnly Property StatusBadge As BadgeKind
        Get
            Select Case Status.ToLower()
                Case "selesai" : Return BadgeKind.Success
                Case "draft" : Return BadgeKind.Warning
                Case Else : Return BadgeKind.Danger
            End Select
        End Get
    End Property

    Public Overrides Function ToString() As String
        Return NamaDosen & "  -  " & MataKuliah & "  (" & StatusText & ")"
    End Function
End Class

Public Class ButirEdomDetailModel
    Public Property Id As Long
    Public Property Nomor As Integer
    Public Property Pertanyaan As String = ""
End Class

Public Class KompetensiEdomDetailModel
    Public Property Id As Long
    Public Property Kode As String = ""
    Public Property Nama As String = ""
    Public ReadOnly Butir As New List(Of ButirEdomDetailModel)
End Class

Public Class RiwayatEvaluasiModel
    Public Property TahunAjaran As String = ""
    Public Property Semester As String = ""
    Public Property NamaDosen As String = ""
    Public Property MataKuliah As String = ""
    Public Property Kelas As String = ""
    Public Property DikirimPada As Date
End Class

Public Class KomentarEdomModel
    Public Property Id As Long
    Public Property Komentar As String = ""
    Public Property DikirimPada As Date
    Public Property MataKuliah As String = ""
    Public Property KodeMataKuliah As String = ""
    Public Property Kelas As String = ""
End Class
