''' <summary>Tiga peran pengguna aplikasi.</summary>
Public Enum UserRole
    Admin
    Mahasiswa
    Dosen
End Enum

''' <summary>
''' Informasi sesi yang dipakai banyak halaman (pengguna login, peran, periode aktif).
''' Nilai di bawah masih CONTOH. Nanti diisi setelah login dan dari pengaturan periode di database.
''' </summary>
Public Module AppSession

    Public Property UserName As String = "Admin TIK"
    Public Property Role As UserRole = UserRole.Admin
    Public Property AcademicPeriod As String = "Tahun ajaran 2026/2027, semester ganjil"

    ''' <summary>Nama peran untuk ditampilkan di layar.</summary>
    Public ReadOnly Property RoleText As String
        Get
            Select Case Role
                Case UserRole.Admin : Return "Admin"
                Case UserRole.Dosen : Return "Dosen"
                Case Else : Return "Mahasiswa"
            End Select
        End Get
    End Property

    ''' <summary>Inisial untuk avatar, mis. "Admin TIK" menjadi "AT".</summary>
    Public ReadOnly Property UserInitials As String
        Get
            Dim parts As String() = UserName.Split(" "c, StringSplitOptions.RemoveEmptyEntries)
            If parts.Length = 0 Then Return "?"
            If parts.Length = 1 Then Return parts(0).Substring(0, 1).ToUpper()
            Return (parts(0).Substring(0, 1) & parts(1).Substring(0, 1)).ToUpper()
        End Get
    End Property

    ''' <summary>Dipanggil setelah login berhasil.</summary>
    Public Sub SignIn(newRole As UserRole, name As String)
        Role = newRole
        UserName = name
    End Sub

    ''' <summary>Dipanggil saat keluar.</summary>
    Public Sub SignOut()
        UserName = ""
    End Sub

End Module
