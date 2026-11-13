Imports MySql.Data.MySqlClient

''' <summary>
''' Controller untuk menangani proses autentikasi (login / logout) pengguna.
''' Terhubung ke database MySQL (tabel akun, admin, dosen, mahasiswa),
''' serta memiliki fallback data dummy (mahasiswa & dosen dari data contoh, serta admin fix).
''' </summary>
Public Class AuthController

    ''' <summary>
    ''' Proses login pengguna berdasarkan username (NIM / NIP / admin) dan password.
    ''' </summary>
    Public Shared Function Login(username As String, password As String) As OperationResult(Of UserModel)
        If String.IsNullOrWhiteSpace(username) Then
            Return OperationResult(Of UserModel).Fail("NIM/NIP atau Username wajib diisi.")
        End If

        If String.IsNullOrEmpty(password) Then
            Return OperationResult(Of UserModel).Fail("Password wajib diisi.")
        End If

        Dim cleanUsername As String = username.Trim()

        ' 1. Coba autentikasi melalui Database MySQL
        Dim dbAvailable As Boolean = False
        Try
            Dim sqlAkun As String = "SELECT id, username, email, password, tipe_profil, status FROM akun WHERE username = @username LIMIT 1;"
            Dim dtAkun As DataTable = DBConnection.ExecuteQuery(sqlAkun, New MySqlParameter("@username", cleanUsername))
            dbAvailable = True

            If dtAkun IsNot Nothing AndAlso dtAkun.Rows.Count > 0 Then
                Dim row = dtAkun.Rows(0)
                Dim statusAkun As String = If(row("status") Is DBNull.Value, "aktif", row("status").ToString().ToLower())
                If statusAkun <> "aktif" Then
                    Return OperationResult(Of UserModel).Fail("Akun Anda sedang dinonaktifkan. Silakan hubungi admin.")
                End If

                Dim storedHash As String = row("password").ToString()
                If Not PasswordHelper.VerifyPassword(password, storedHash) Then
                    Return OperationResult(Of UserModel).Fail("Username atau password salah.")
                End If

                ' Password cocok, bangun UserModel dari database
                Dim user As UserModel = BuildUserFromDatabase(row)

                ' Ambil periode akademik aktif jika tersedia
                LoadActiveAcademicPeriod()

                SessionManager.CurrentUser = user
                Return OperationResult(Of UserModel).Ok(user, "Login berhasil.")
            End If

        Catch ex As Exception
            ' Database gagal dihubungi atau tabel belum siap -> beralih ke pengecekan dummy
            dbAvailable = False
        End Try

        ' 2. Jika akun belum ada di database atau database belum berjalan, cek data dummy / akun fix
        Dim fallbackUser As UserModel = VerifyDummyAccount(cleanUsername, password)
        If fallbackUser IsNot Nothing Then
            SessionManager.CurrentUser = fallbackUser
            Return OperationResult(Of UserModel).Ok(fallbackUser, "Login berhasil.")
        End If

        If dbAvailable Then
            Return OperationResult(Of UserModel).Fail("Username atau password salah.")
        Else
            Return OperationResult(Of UserModel).Fail("Username atau password salah (Koneksi database offline).")
        End If
    End Function

    ''' <summary>
    ''' Mengambil detail profil dari tabel admin, dosen, atau mahasiswa sesuai tipe_profil.
    ''' </summary>
    Private Shared Function BuildUserFromDatabase(row As DataRow) As UserModel
        Dim akunId As Long = Convert.ToInt64(row("id"))
        Dim username As String = row("username").ToString()
        Dim email As String = If(row("email") Is DBNull.Value, "", row("email").ToString())
        Dim tipeProfil As String = row("tipe_profil").ToString().ToLower()

        Dim user As New UserModel()
        user.AkunId = akunId
        user.Username = username
        user.Email = email
        user.TipeProfil = tipeProfil

        Select Case tipeProfil
            Case "admin"
                user.Role = UserRole.Admin
                user.Nama = "Administrator TIK"
                user.NomorInduk = username
                Try
                    Dim dtAdmin = DBConnection.ExecuteQuery("SELECT id, nip, nama FROM admin WHERE akun_id = @akun_id LIMIT 1;",
                                                          New MySqlParameter("@akun_id", akunId))
                    If dtAdmin.Rows.Count > 0 Then
                        Dim r = dtAdmin.Rows(0)
                        user.ProfilId = Convert.ToInt64(r("id"))
                        user.Nama = r("nama").ToString()
                        If r("nip") IsNot DBNull.Value AndAlso Not String.IsNullOrEmpty(r("nip").ToString()) Then
                            user.NomorInduk = r("nip").ToString()
                        End If
                    End If
                Catch
                End Try

            Case "dosen"
                user.Role = UserRole.Dosen
                user.Nama = "Dosen"
                user.NomorInduk = username
                Try
                    Dim dtDosen = DBConnection.ExecuteQuery("SELECT id, nip, nama FROM dosen WHERE akun_id = @akun_id LIMIT 1;",
                                                          New MySqlParameter("@akun_id", akunId))
                    If dtDosen.Rows.Count > 0 Then
                        Dim r = dtDosen.Rows(0)
                        user.ProfilId = Convert.ToInt64(r("id"))
                        user.Nama = r("nama").ToString()
                        user.NomorInduk = r("nip").ToString()
                    End If
                Catch
                End Try

            Case Else   ' mahasiswa
                user.Role = UserRole.Mahasiswa
                user.Nama = "Mahasiswa"
                user.NomorInduk = username
                Try
                    Dim sqlMhs = "SELECT m.id, m.nim, m.nama, m.program_studi_id, m.kelas_id, m.angkatan, " &
                                 "k.nama AS nama_kelas, ps.nama AS nama_prodi " &
                                 "FROM mahasiswa m " &
                                 "LEFT JOIN kelas k ON m.kelas_id = k.id " &
                                 "LEFT JOIN program_studi ps ON m.program_studi_id = ps.id " &
                                 "WHERE m.akun_id = @akun_id LIMIT 1;"
                    Dim dtMhs = DBConnection.ExecuteQuery(sqlMhs, New MySqlParameter("@akun_id", akunId))
                    If dtMhs.Rows.Count > 0 Then
                        Dim r = dtMhs.Rows(0)
                        user.ProfilId = Convert.ToInt64(r("id"))
                        user.Nama = r("nama").ToString()
                        user.NomorInduk = r("nim").ToString()
                        If r("program_studi_id") IsNot DBNull.Value Then user.ProgramStudiId = Convert.ToInt64(r("program_studi_id"))
                        If r("kelas_id") IsNot DBNull.Value Then user.KelasId = Convert.ToInt64(r("kelas_id"))
                        If r("nama_kelas") IsNot DBNull.Value Then user.NamaKelas = r("nama_kelas").ToString()
                        If r("nama_prodi") IsNot DBNull.Value Then user.NamaProdi = r("nama_prodi").ToString()
                        If r("angkatan") IsNot DBNull.Value Then user.Angkatan = Convert.ToInt32(r("angkatan"))
                    End If
                Catch
                End Try
        End Select

        Return user
    End Function

    ''' <summary>
    ''' Mengambil periode akademik aktif dari database.
    ''' </summary>
    Private Shared Sub LoadActiveAcademicPeriod()
        Try
            Dim dt = DBConnection.ExecuteQuery("SELECT tahun_ajaran, semester FROM periode_akademik WHERE status = 'aktif' LIMIT 1;")
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                Dim row = dt.Rows(0)
                AppSession.AcademicPeriod = "Tahun ajaran " & row("tahun_ajaran").ToString() & ", semester " & row("semester").ToString()
            End If
        Catch
        End Try
    End Sub

    ''' <summary>
    ''' Pengecekan data dummy dosen & mahasiswa (dari data SQL contoh) serta akun fix admin.
    ''' </summary>
    Private Shared Function VerifyDummyAccount(username As String, password As String) As UserModel
        ' 1. Akun Fix Admin: username 'admin', password 'admin123'
        If username.Equals("admin", StringComparison.OrdinalIgnoreCase) Then
            If password = "admin123" Then
                Return New UserModel(1, "admin", UserRole.Admin, "Administrator TIK", "ADM001", 1)
            End If
            Return Nothing
        End If

        ' 2. Data Akun Dosen Dummy (Password: password123)
        Dim dosenList As New List(Of UserModel) From {
            New UserModel(2, "52000000000000481", UserRole.Dosen, "Dr. Maryono, S.Kom., M.T.", "52000000000000481", 1),
            New UserModel(3, "199007252020122012", UserRole.Dosen, "Defi Triana, S.Pd., M.Kom.", "199007252020122012", 2),
            New UserModel(4, "52000000000000596", UserRole.Dosen, "Fitri Prasetyo, S.Kom., M.Sc.", "52000000000000596", 3),
            New UserModel(5, "52000000000000588", UserRole.Dosen, "Rahmat Hidayat, S.Kom., M.T.", "52000000000000588", 4),
            New UserModel(6, "199108142025061008", UserRole.Dosen, "Muhammad Fikri, S.Kom., M.Kom.", "199108142025061008", 5),
            New UserModel(7, "52000000000000301", UserRole.Dosen, "Nur Azizah, S.Kom., M.Kom.", "52000000000000301", 6),
            New UserModel(8, "198606072019031011", UserRole.Dosen, "Mauldy Laya, S.Kom., M.Kom.", "198606072019031011", 7),
            New UserModel(9, "197908032003122003", UserRole.Dosen, "Dr. Prihatin Oktivasari, S.Si., M.Si.", "197908032003122003", 8),
            New UserModel(10, "52000000000000191", UserRole.Dosen, "Endah Triastuti, S.T., M.Kom.", "52000000000000191", 9),
            New UserModel(11, "198501292010121003", UserRole.Dosen, "Asep Taufik Muharram, S.Kom., M.Kom.", "198501292010121003", 10)
        }

        Dim d = dosenList.FirstOrDefault(Function(x) x.Username.Equals(username, StringComparison.OrdinalIgnoreCase))
        If d IsNot Nothing Then
            If password = "password123" Then Return d
            Return Nothing
        End If

        ' 3. Data Akun Mahasiswa Dummy (Password: password123)
        Dim mhsList As New List(Of UserModel) From {
            New UserModel(12, "2507411010", UserRole.Mahasiswa, "Rafid Ismail", "2507411010", 1) With {.KelasId = 5, .NamaKelas = "TI-3A", .Angkatan = 2024},
            New UserModel(13, "2507411011", UserRole.Mahasiswa, "Ahmad Maulana", "2507411011", 2) With {.KelasId = 5, .NamaKelas = "TI-3A", .Angkatan = 2024},
            New UserModel(14, "2507411012", UserRole.Mahasiswa, "Siti Nurhaliza", "2507411012", 3) With {.KelasId = 5, .NamaKelas = "TI-3A", .Angkatan = 2024},
            New UserModel(15, "2507411013", UserRole.Mahasiswa, "Budi Santoso", "2507411013", 4) With {.KelasId = 5, .NamaKelas = "TI-3A", .Angkatan = 2024},
            New UserModel(16, "2507411014", UserRole.Mahasiswa, "Dimas Pratama", "2507411014", 5) With {.KelasId = 5, .NamaKelas = "TI-3A", .Angkatan = 2024},
            New UserModel(17, "2507411015", UserRole.Mahasiswa, "Anisa Rahmawati", "2507411015", 6) With {.KelasId = 5, .NamaKelas = "TI-3A", .Angkatan = 2024},
            New UserModel(22, "2507411020", UserRole.Mahasiswa, "Kevin Sanjaya", "2507411020", 11) With {.KelasId = 6, .NamaKelas = "TI-3B", .Angkatan = 2024}
        }

        Dim m = mhsList.FirstOrDefault(Function(x) x.Username.Equals(username, StringComparison.OrdinalIgnoreCase))
        If m IsNot Nothing Then
            If password = "password123" Then Return m
            Return Nothing
        End If

        Return Nothing
    End Function

End Class
