Imports MySql.Data.MySqlClient

''' <summary>
''' Controller untuk pengelolaan Akun Dosen (Menu: Akun Dosen).
''' Mengatur alur validasi bisnis CRUD akun dosen, validasi keunikan NIP, dan aktivasi akun.
''' Tidak mengandung sintaks query SQL; seluruh operasi query berada di DosenModel dan AkunModel.
''' </summary>
Public Class AkunDosenController

    Public Shared Function GetDaftarDosen(Optional keyword As String = "", Optional jurusanId As Long = 0, Optional prodiId As Long = 0) As List(Of DosenDetailModel)
        Dim list As New List(Of DosenDetailModel)()

        Try
            Dim dt = DosenModel.GetAll(keyword.Trim(), jurusanId, prodiId)
            For Each row As DataRow In dt.Rows
                list.Add(BarisKeDosenModel(row))
            Next
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine("Error GetDaftarDosen: " & ex.Message)
        End Try

        Return list
    End Function

    Public Shared Function GetDosenById(id As Long) As DosenDetailModel
        Try
            Dim dt = DosenModel.GetById(id)
            If dt.Rows.Count > 0 Then
                Return BarisKeDosenModel(dt.Rows(0))
            End If
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine("Error GetDosenById: " & ex.Message)
        End Try
        Return Nothing
    End Function

    Public Shared Function SimpanDosen(d As DosenDetailModel, isNew As Boolean) As OperationResult
        If d Is Nothing Then Return OperationResult.Fail("Data dosen tidak valid.")

        ' 1. Validasi Input
        If String.IsNullOrWhiteSpace(d.Nip) Then Return OperationResult.Fail("NIP wajib diisi.")
        Dim nipTrim As String = d.Nip.Trim()
        If nipTrim.Length < 5 OrElse nipTrim.Length > 30 Then Return OperationResult.Fail("NIP harus antara 5 sampai 30 karakter.")
        If Not nipTrim.All(AddressOf Char.IsDigit) Then Return OperationResult.Fail("NIP hanya boleh berisi angka.")
        If String.IsNullOrWhiteSpace(d.Nama) Then Return OperationResult.Fail("Nama lengkap dosen wajib diisi.")
        If d.Nama.Trim().Length > 120 Then Return OperationResult.Fail("Nama lengkap dosen maksimal 120 karakter.")

        If isNew AndAlso String.IsNullOrWhiteSpace(d.Password) Then
            d.Password = PasswordHelper.GeneratePasswordDosen(10)
        End If

        If isNew Then
            If String.IsNullOrWhiteSpace(d.Password) Then Return OperationResult.Fail("Password akun wajib diisi untuk dosen baru.")
            If d.Password.Length < 6 Then Return OperationResult.Fail("Password minimal 6 karakter.")
        Else
            If Not String.IsNullOrEmpty(d.Password) Then
                If String.IsNullOrWhiteSpace(d.Password) Then Return OperationResult.Fail("Password baru tidak boleh hanya berisi spasi.")
                If d.Password.Length < 6 Then Return OperationResult.Fail("Password baru minimal 6 karakter.")
            End If
        End If

        ' 2. Cek keunikan data via Model
        Try
            If DosenModel.CheckNipExists(nipTrim, If(isNew, 0, d.DosenId)) Then
                Return OperationResult.Fail("NIP '" & nipTrim & "' sudah terdaftar untuk dosen lain.")
            End If
            If AkunModel.CheckUsernameExists(nipTrim, If(isNew, 0, d.AkunId)) Then
                Return OperationResult.Fail("Username '" & nipTrim & "' sudah terdaftar pada sistem.")
            End If
            If Not String.IsNullOrWhiteSpace(d.Email) AndAlso AkunModel.CheckEmailExists(d.Email.Trim(), If(isNew, 0, d.AkunId)) Then
                Return OperationResult.Fail("Email '" & d.Email.Trim() & "' sudah terdaftar pada sistem.")
            End If
        Catch ex As Exception
            Return OperationResult.Fail("Gagal memeriksa keunikan data: " & ex.Message)
        End Try

        ' Jika email belum diisi, generate otomatis sesuai format resmi PNJ
        If String.IsNullOrWhiteSpace(d.Email) Then
            d.Email = GenerateEmailDosen(d.Nama, d.JurusanId, If(String.IsNullOrEmpty(d.KodeJurusan), d.NamaJurusan, d.KodeJurusan))
        End If

        ' 3. Eksekusi simpan melalui AkunModel dan DosenModel
        Try
            If isNew Then
                Dim hashPass As String = PasswordHelper.HashPassword(d.Password)
                Dim akunId As Long = AkunModel.Insert(nipTrim, d.Email, hashPass, "dosen", d.StatusAkun)
                Try
                    DosenModel.Insert(akunId, nipTrim, d.Nama.Trim(), d.JurusanId, d.ProgramStudiId)
                Catch
                    ' Rollback akun jika pembuatan profil dosen gagal agar tidak meninggalkan akun yatim
                    Try : AkunModel.Delete(akunId) : Catch : End Try
                    Throw
                End Try
                PasswordHelper.CacheSessionPassword(akunId, d.Password)
                Return OperationResult.Ok("Akun dosen " & d.Nama.Trim() & " (" & nipTrim & ") berhasil ditambahkan.")
            Else
                Dim hashPass As String = If(Not String.IsNullOrEmpty(d.Password), PasswordHelper.HashPassword(d.Password), "")
                AkunModel.Update(d.AkunId, nipTrim, d.Email, d.StatusAkun, hashPass)
                If Not String.IsNullOrEmpty(d.Password) Then PasswordHelper.CacheSessionPassword(d.AkunId, d.Password)
                DosenModel.Update(d.DosenId, nipTrim, d.Nama.Trim(), d.JurusanId, d.ProgramStudiId)
                Return OperationResult.Ok("Data dosen " & d.Nama.Trim() & " berhasil diperbarui.")
            End If
        Catch ex As Exception
            Return OperationResult.Fail(PesanErrorDb(ex, "Simpan dosen"))
        End Try
    End Function

    Public Shared Function HapusDosen(dosenId As Long, akunId As Long) As OperationResult
        If dosenId <= 0 OrElse akunId <= 0 Then Return OperationResult.Fail("ID dosen tidak valid.")

        Try
            If Not AkunModel.Delete(akunId) Then
                Return OperationResult.Fail("Akun dosen tidak ditemukan atau sudah dihapus.")
            End If
            Return OperationResult.Ok("Dosen beserta akun login-nya berhasil dihapus.")
        Catch ex As Exception
            Return OperationResult.Fail(PesanErrorDb(ex, "Hapus dosen"))
        End Try
    End Function

    Public Shared Function ToggleStatusDosen(akunId As Long, statusBaru As String) As OperationResult
        If akunId <= 0 Then Return OperationResult.Fail("ID akun tidak valid.")
        Dim statusNorm As String = If(statusBaru, "").Trim().ToLower()
        If statusNorm = "" Then Return OperationResult.Fail("Status akun tidak valid.")

        Try
            If Not AkunModel.UpdateStatus(akunId, statusNorm) Then
                Return OperationResult.Fail("Akun dosen tidak ditemukan.")
            End If
            Return OperationResult.Ok("Status akun dosen berhasil diubah menjadi " & statusNorm & ".")
        Catch ex As Exception
            Return OperationResult.Fail(PesanErrorDb(ex, "Ubah status dosen"))
        End Try
    End Function

    ''' <summary>
    ''' Menghasilkan email dosen resmi PNJ: {nama}@{jurusan}.pnj.ac.id
    ''' Contoh: Chairul Fikri (TIK) -> chairul.fikri@tik.pnj.ac.id
    ''' </summary>
    Public Shared Function GenerateEmailDosen(nama As String, jurusanId As Long, Optional fallbackJurusanText As String = "") As String
        Dim kdJurusan As String = fallbackJurusanText
        If jurusanId > 0 Then
            Try
                Dim dt = JurusanModel.GetById(jurusanId)
                If dt.Rows.Count > 0 Then
                    kdJurusan = dt.Rows(0)("kode").ToString()
                End If
            Catch
            End Try
        End If
        Return EmailHelper.GenerateDosenEmail(nama, kdJurusan)
    End Function

    Private Shared Function BarisKeDosenModel(row As DataRow) As DosenDetailModel
        Dim d As New DosenDetailModel With {
            .DosenId = Convert.ToInt64(row("dosen_id")),
            .AkunId = Convert.ToInt64(row("akun_id")),
            .Nip = row("nip").ToString(),
            .Nama = row("nama").ToString(),
            .Email = If(row("email") Is DBNull.Value, "", row("email").ToString()),
            .Username = row("username").ToString(),
            .StatusAkun = If(row("status") Is DBNull.Value, "aktif", row("status").ToString())
        }

        If row.Table.Columns.Contains("jurusan_id") AndAlso row("jurusan_id") IsNot DBNull.Value Then
            d.JurusanId = Convert.ToInt64(row("jurusan_id"))
        End If
        If row.Table.Columns.Contains("jurusan_nama") AndAlso row("jurusan_nama") IsNot DBNull.Value Then
            d.NamaJurusan = row("jurusan_nama").ToString()
        End If
        If row.Table.Columns.Contains("jurusan_kode") AndAlso row("jurusan_kode") IsNot DBNull.Value Then
            d.KodeJurusan = row("jurusan_kode").ToString()
        End If
        If row.Table.Columns.Contains("program_studi_id") AndAlso row("program_studi_id") IsNot DBNull.Value Then
            d.ProgramStudiId = Convert.ToInt64(row("program_studi_id"))
        End If
        If row.Table.Columns.Contains("prodi_nama") AndAlso row("prodi_nama") IsNot DBNull.Value Then
            d.NamaProdi = row("prodi_nama").ToString()
        End If

        If String.IsNullOrEmpty(d.KodeJurusan) AndAlso Not String.IsNullOrEmpty(d.Email) AndAlso d.Email.Contains("@"c) Then
            Dim parts = d.Email.Split("@"c)
            If parts.Length = 2 Then
                Dim domain = parts(1).ToLowerInvariant()
                If domain.EndsWith(".pnj.ac.id") Then
                    d.KodeJurusan = domain.Replace(".pnj.ac.id", "").Trim().ToUpperInvariant()
                End If
            End If
        End If

        Return d
    End Function

    Private Shared Function PesanErrorDb(ex As Exception, aksi As String) As String
        Dim mex As MySqlException = TryCast(ex, MySqlException)
        If mex IsNot Nothing Then
            Select Case mex.Number
                Case 1062 : Return aksi & " gagal: NIP atau email sudah terdaftar."
                Case 1451 : Return aksi & " gagal: data dosen masih dipakai pada data pengampuan mata kuliah." & vbCrLf & "Saran: ubah status menjadi Nonaktif sebagai pengganti hapus."
                Case 1644 : Return aksi & " ditolak oleh database: " & mex.Message
            End Select
        End If
        Return aksi & " gagal: " & ex.Message
    End Function

End Class
