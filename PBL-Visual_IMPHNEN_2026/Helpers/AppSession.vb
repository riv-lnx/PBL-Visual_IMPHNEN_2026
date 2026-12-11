''' <summary>Tiga peran pengguna aplikasi.</summary>
Public Enum UserRole
    Admin
    Mahasiswa
    Dosen
End Enum

''' <summary>
''' Informasi sesi yang dipakai banyak halaman (pengguna login, peran, periode aktif).
''' </summary>
Public Module AppSession

    Public Property CurrentUser As UserModel = Nothing
    Public Property UserName As String = ""
    Public Property Role As UserRole = UserRole.Mahasiswa
    Public Property UserId As Long = 0
    Public Property ProfilId As Long = 0
    Public Property UserIdentifier As String = ""
    Public Property AcademicPeriod As String = ""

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
            If String.IsNullOrWhiteSpace(UserName) Then Return "?"
            Dim parts As String() = UserName.Split(" "c, StringSplitOptions.RemoveEmptyEntries)
            If parts.Length = 0 Then Return "?"
            If parts.Length = 1 Then Return parts(0).Substring(0, 1).ToUpper()
            Return (parts(0).Substring(0, 1) & parts(1).Substring(0, 1)).ToUpper()
        End Get
    End Property

    ''' <summary>Menyegarkan teks periode akademik aktif langsung dari database.</summary>
    Public Sub RefreshAcademicPeriod()
        Try
            Dim p = DataAkademikController.GetPeriodeAktif()
            If p IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(p.TahunAjaran) Then
                Dim semText As String = If(String.IsNullOrWhiteSpace(p.Semester), "", Char.ToUpper(p.Semester(0)) & p.Semester.Substring(1).ToLower())
                AcademicPeriod = String.Format("{0} — Semester {1}", p.TahunAjaran, semText)
            Else
                AcademicPeriod = "Belum Ada Periode Aktif"
            End If
        Catch
            If String.IsNullOrWhiteSpace(AcademicPeriod) Then
                AcademicPeriod = "Belum Ada Periode Aktif"
            End If
        End Try
    End Sub

    ''' <summary>Dipanggil setelah login berhasil menggunakan objek UserModel.</summary>
    Public Sub SignIn(user As UserModel)
        If user Is Nothing Then Return
        CurrentUser = user
        Role = user.Role
        UserName = user.Nama
        UserId = user.AkunId
        ProfilId = user.ProfilId
        UserIdentifier = user.NomorInduk
        RefreshAcademicPeriod()
    End Sub

    ''' <summary>Dipanggil setelah login manual dengan peran dan nama.</summary>
    Public Sub SignIn(newRole As UserRole, name As String)
        Role = newRole
        UserName = name
        RefreshAcademicPeriod()
    End Sub

    ''' <summary>Dipanggil saat keluar / logout.</summary>
    Public Sub SignOut()
        CurrentUser = Nothing
        Role = UserRole.Mahasiswa
        UserName = ""
        UserId = 0
        ProfilId = 0
        UserIdentifier = ""
        AcademicPeriod = ""
        PasswordHelper.ClearSessionCache()
    End Sub

End Module
