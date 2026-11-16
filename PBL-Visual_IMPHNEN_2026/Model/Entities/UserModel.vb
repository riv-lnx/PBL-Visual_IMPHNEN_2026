''' <summary>
''' Model data entitas pengguna yang sedang login.
''' </summary>
Public Class UserModel

    Public Property AkunId As Long
    Public Property Username As String = ""
    Public Property Email As String = ""
    Public Property TipeProfil As String = ""
    Public Property Role As UserRole = UserRole.Mahasiswa

    Public Property ProfilId As Long
    Public Property Nama As String = ""
    Public Property NomorInduk As String = ""   ' NIM (mahasiswa), NIP (dosen), atau NIP/username (admin)

    ' Khusus Dosen
    Public ReadOnly Property DosenId As Long?
        Get
            If Role = UserRole.Dosen AndAlso ProfilId > 0 Then Return ProfilId
            Return Nothing
        End Get
    End Property

    ' Khusus Mahasiswa
    Public Property ProgramStudiId As Long?
    Public Property KelasId As Long?
    Public Property NamaProdi As String = ""
    Public Property NamaKelas As String = ""
    Public Property Angkatan As Integer

    Public Sub New()
    End Sub

    Public Sub New(akunId As Long, username As String, role As UserRole, nama As String, Optional nomorInduk As String = "", Optional profilId As Long = 0)
        Me.AkunId = akunId
        Me.Username = username
        Me.Role = role
        Me.Nama = nama
        Me.NomorInduk = If(String.IsNullOrEmpty(nomorInduk), username, nomorInduk)
        Me.ProfilId = profilId

        Select Case role
            Case UserRole.Admin : Me.TipeProfil = "admin"
            Case UserRole.Dosen : Me.TipeProfil = "dosen"
            Case UserRole.Mahasiswa : Me.TipeProfil = "mahasiswa"
        End Select
    End Sub

End Class
