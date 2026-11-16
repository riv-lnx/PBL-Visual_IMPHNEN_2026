''' <summary>
''' Controller untuk menangani proses autentikasi (login / logout) pengguna.
''' Mengontrol alur validasi input, verifikasi password, dan manajemen sesi.
''' Seluruh akses database dieksekusi melalui AkunModel, AdminModel, DosenModel, MahasiswaModel, dan PeriodeAkademikModel (tanpa query SQL di Controller).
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

        ' 1. Autentikasi murni melalui Database MySQL via AkunModel
        Try
            Dim dtAkun As DataTable = AkunModel.FindByUsername(cleanUsername)

            If dtAkun IsNot Nothing AndAlso dtAkun.Rows.Count > 0 Then
                Dim row = dtAkun.Rows(0)
                Dim statusAkun As String = If(row("status") Is DBNull.Value, "aktif", row("status").ToString().ToLower())
                If statusAkun <> "aktif" Then
                    Return OperationResult(Of UserModel).Fail("Akun Anda sedang dinonaktifkan. Silakan hubungi admin.")
                End If

                Dim storedHash As String = row("password").ToString()
                If Not PasswordHelper.VerifyPassword(password, storedHash) Then
                    Return OperationResult(Of UserModel).Fail("Username/NIM/Email atau password salah.")
                End If

                ' Password cocok, bangun UserModel dari database
                Dim user As UserModel = BuildUserFromDatabase(row)

                ' Ambil periode akademik aktif jika tersedia
                LoadActiveAcademicPeriod()

                SessionManager.CurrentUser = user
                Return OperationResult(Of UserModel).Ok(user, "Login berhasil.")
            Else
                Return OperationResult(Of UserModel).Fail("Username/NIM/Email atau password salah.")
            End If

        Catch ex As Exception
            ' Database gagal dihubungi
            Return OperationResult(Of UserModel).Fail("Koneksi ke database MySQL gagal. Pastikan XAMPP (Apache dan MySQL) sudah menyala." & vbCrLf & "Detail: " & ex.Message)
        End Try
    End Function

    ''' <summary>
    ''' Mengambil detail profil dari tabel admin, dosen, atau mahasiswa sesuai tipe_profil via masing-masing Model tabel.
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
                user.Nama = "Administrator Utama"
                user.NomorInduk = username
                Try
                    Dim dtAdmin = AdminModel.GetByAkunId(akunId)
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
                user.Nama = "Dosen Pengajar"
                user.NomorInduk = username
                Try
                    Dim dtDosen = DosenModel.GetByAkunId(akunId)
                    If dtDosen.Rows.Count > 0 Then
                        Dim r = dtDosen.Rows(0)
                        user.ProfilId = Convert.ToInt64(r("id"))
                        user.Nama = r("nama").ToString()
                        user.NomorInduk = r("nip").ToString()
                    End If
                Catch
                End Try

            Case "mahasiswa"
                user.Role = UserRole.Mahasiswa
                user.Nama = "Mahasiswa"
                user.NomorInduk = username
                Try
                    Dim dtMhs = MahasiswaModel.GetByAkunId(akunId)
                    If dtMhs.Rows.Count > 0 Then
                        Dim r = dtMhs.Rows(0)
                        user.ProfilId = Convert.ToInt64(r("id"))
                        user.Nama = r("nama").ToString()
                        user.NomorInduk = r("nim").ToString()
                        If r("program_studi_id") IsNot DBNull.Value Then user.ProgramStudiId = Convert.ToInt64(r("program_studi_id"))
                        If r("kelas_id") IsNot DBNull.Value Then user.KelasId = Convert.ToInt64(r("kelas_id"))
                        If r("angkatan") IsNot DBNull.Value Then user.Angkatan = Convert.ToInt32(r("angkatan"))
                        user.NamaProdi = If(r("nama_prodi") Is DBNull.Value, "", r("nama_prodi").ToString())
                        user.NamaKelas = If(r("nama_kelas") Is DBNull.Value, "", r("nama_kelas").ToString())
                    End If
                Catch
                End Try
        End Select

        Return user
    End Function

    ''' <summary>
    ''' Mengisi AppSession.AcademicPeriod dari periode aktif di database melalui PeriodeAkademikModel.
    ''' </summary>
    Private Shared Sub LoadActiveAcademicPeriod()
        Try
            Dim dt = PeriodeAkademikModel.GetActive()
            If dt.Rows.Count > 0 Then
                Dim ta = dt.Rows(0)("tahun_ajaran").ToString()
                Dim sem = dt.Rows(0)("semester").ToString()
                AppSession.AcademicPeriod = "Tahun ajaran " & ta & ", semester " & sem.ToLower()
            End If
        Catch
        End Try
    End Sub

    ''' <summary>Proses logout dan pembersihan sesi pengguna.</summary>
    Public Shared Sub Logout()
        SessionManager.Logout()
    End Sub

End Class
