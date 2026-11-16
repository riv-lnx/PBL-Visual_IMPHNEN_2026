Imports MySql.Data.MySqlClient

''' <summary>
''' Model akses data untuk tabel `mahasiswa`.
''' Berisi seluruh query SQL dan operasi langsung ke tabel mahasiswa.
''' </summary>
Public Class MahasiswaModel

    ''' <summary>Mengambil seluruh mahasiswa dengan filter pencarian.</summary>
    Public Shared Function GetAll(keyword As String) As DataTable
        Dim sql As String =
            "SELECT m.id AS mahasiswa_id, a.id AS akun_id, m.nim, m.nama, a.email, a.username, a.status, " &
            "       m.program_studi_id, p.nama AS prodi_nama, p.jurusan_id, j.nama AS jurusan_nama, m.kelas_id, k.nama AS kelas_nama, " &
            "       m.angkatan, m.status_mahasiswa " &
            "FROM mahasiswa m " &
            "JOIN akun a ON m.akun_id = a.id " &
            "JOIN program_studi p ON m.program_studi_id = p.id " &
            "LEFT JOIN jurusan j ON p.jurusan_id = j.id " &
            "LEFT JOIN kelas k ON m.kelas_id = k.id " &
            "WHERE (@kw = '' OR m.nim LIKE @kwLike OR m.nama LIKE @kwLike OR a.email LIKE @kwLike OR k.nama LIKE @kwLike OR j.nama LIKE @kwLike OR p.nama LIKE @kwLike) " &
            "ORDER BY m.nama ASC;"

        Dim pKw As New MySqlParameter("@kw", keyword.Trim())
        Dim pKwLike As New MySqlParameter("@kwLike", "%" & keyword.Trim() & "%")
        Return DBConnection.ExecuteQuery(sql, pKw, pKwLike)
    End Function

    ''' <summary>Mengambil satu baris mahasiswa berdasarkan ID mahasiswa.</summary>
    Public Shared Function GetById(id As Long) As DataTable
        Dim sql As String =
            "SELECT m.id AS mahasiswa_id, a.id AS akun_id, m.nim, m.nama, a.email, a.username, a.status, " &
            "       m.program_studi_id, p.nama AS prodi_nama, p.jurusan_id, j.nama AS jurusan_nama, m.kelas_id, k.nama AS kelas_nama, " &
            "       m.angkatan, m.status_mahasiswa " &
            "FROM mahasiswa m " &
            "JOIN akun a ON m.akun_id = a.id " &
            "JOIN program_studi p ON m.program_studi_id = p.id " &
            "LEFT JOIN jurusan j ON p.jurusan_id = j.id " &
            "LEFT JOIN kelas k ON m.kelas_id = k.id " &
            "WHERE m.id = @id LIMIT 1;"

        Return DBConnection.ExecuteQuery(sql, New MySqlParameter("@id", id))
    End Function

    ''' <summary>Mengambil data profil mahasiswa berdasarkan ID akun terkait.</summary>
    Public Shared Function GetByAkunId(akunId As Long) As DataTable
        Dim sql As String =
            "SELECT m.id, m.nim, m.nama, m.program_studi_id, m.kelas_id, m.angkatan, " &
            "       p.jurusan_id, j.nama AS nama_jurusan, p.nama AS nama_prodi, k.nama AS nama_kelas " &
            "FROM mahasiswa m " &
            "LEFT JOIN program_studi p ON m.program_studi_id = p.id " &
            "LEFT JOIN jurusan j       ON p.jurusan_id = j.id " &
            "LEFT JOIN kelas k         ON m.kelas_id = k.id " &
            "WHERE m.akun_id = @aId LIMIT 1;"

        Return DBConnection.ExecuteQuery(sql, New MySqlParameter("@aId", akunId))
    End Function

    ''' <summary>
    ''' Mengambil nomor urut mahasiswa berikutnya (4 digit, mulai 1001) berdasarkan prefix 6 digit NIM.
    ''' </summary>
    Public Shared Function GetNextNomorUrut(prefix6 As String) As Integer
        Try
            Dim sql As String =
                "SELECT nim FROM mahasiswa WHERE nim LIKE @prefix ORDER BY nim DESC LIMIT 1;"
            Dim dt = DBConnection.ExecuteQuery(sql, New MySqlParameter("@prefix", prefix6.Trim() & "%"))
            If dt.Rows.Count > 0 Then
                Dim lastNim As String = dt.Rows(0)("nim").ToString().Trim()
                If lastNim.Length >= 10 Then
                    Dim subUrut As String = lastNim.Substring(6, Math.Min(4, lastNim.Length - 6))
                    Dim urut As Integer = 0
                    If Integer.TryParse(subUrut, urut) AndAlso urut >= 1000 Then
                        Return urut + 1
                    End If
                End If
            End If
        Catch
        End Try
        Return 1001
    End Function

    ''' <summary>Memeriksa apakah NIM sudah terdaftar untuk mahasiswa lain.</summary>
    Public Shared Function CheckNimExists(nim As String, excludeId As Long) As Boolean
        Dim sql As String =
            "SELECT COUNT(*) FROM mahasiswa WHERE nim = @nim AND (@id = 0 OR id <> @id);"
        Dim res = DBConnection.ExecuteScalar(sql,
            New MySqlParameter("@nim", nim.Trim()),
            New MySqlParameter("@id", excludeId))
        Return Convert.ToInt32(res) > 0
    End Function

    ''' <summary>Mengambil jumlah total mahasiswa yang berstatus aktif.</summary>
    Public Shared Function GetTotalAktif() As Integer
        Dim sql As String = "SELECT COUNT(*) FROM mahasiswa WHERE status_mahasiswa = 'aktif';"
        Dim res = DBConnection.ExecuteScalar(sql)
        If res IsNot Nothing AndAlso Not Convert.IsDBNull(res) Then Return Convert.ToInt32(res)
        Return 0
    End Function

    ''' <summary>Menambahkan baris mahasiswa baru.</summary>
    Public Shared Function Insert(akunId As Long, nim As String, nama As String,
                                 prodiId As Long, kelasId As Long?, angkatan As Integer,
                                 statusMahasiswa As String) As Long
        Dim sql As String =
            "INSERT INTO mahasiswa (akun_id, tipe_profil, nim, nama, program_studi_id, kelas_id, angkatan, status_mahasiswa) " &
            "VALUES (@aId, 'mahasiswa', @nim, @nama, @pId, @kId, @ang, @sm);"

        Using conn = DBConnection.GetConnection()
            conn.Open()
            Using cmd As New MySqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@aId", akunId)
                cmd.Parameters.AddWithValue("@nim", nim.Trim())
                cmd.Parameters.AddWithValue("@nama", nama.Trim())
                cmd.Parameters.AddWithValue("@pId", prodiId)
                cmd.Parameters.AddWithValue("@kId", If(kelasId.HasValue AndAlso kelasId.Value > 0, CObj(kelasId.Value), DBNull.Value))
                cmd.Parameters.AddWithValue("@ang", angkatan)
                cmd.Parameters.AddWithValue("@sm", If(String.IsNullOrWhiteSpace(statusMahasiswa), "aktif", statusMahasiswa.ToLower().Trim()))
                cmd.ExecuteNonQuery()
                Return cmd.LastInsertedId
            End Using
        End Using
    End Function

    ''' <summary>Memperbarui baris data mahasiswa berdasarkan ID mahasiswa.</summary>
    Public Shared Function Update(id As Long, nim As String, nama As String,
                                 prodiId As Long, kelasId As Long?, angkatan As Integer,
                                 statusMahasiswa As String) As Boolean
        Dim sql As String =
            "UPDATE mahasiswa SET nim = @nim, nama = @nama, program_studi_id = @pId, " &
            "       kelas_id = @kId, angkatan = @ang, status_mahasiswa = @sm " &
            "WHERE id = @id;"

        Using conn = DBConnection.GetConnection()
            conn.Open()
            Using cmd As New MySqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@nim", nim.Trim())
                cmd.Parameters.AddWithValue("@nama", nama.Trim())
                cmd.Parameters.AddWithValue("@pId", prodiId)
                cmd.Parameters.AddWithValue("@kId", If(kelasId.HasValue AndAlso kelasId.Value > 0, CObj(kelasId.Value), DBNull.Value))
                cmd.Parameters.AddWithValue("@ang", angkatan)
                cmd.Parameters.AddWithValue("@sm", If(String.IsNullOrWhiteSpace(statusMahasiswa), "aktif", statusMahasiswa.ToLower().Trim()))
                cmd.Parameters.AddWithValue("@id", id)
                Return cmd.ExecuteNonQuery() > 0
            End Using
        End Using
    End Function

    ''' <summary>Memperbarui kelas sejumlah mahasiswa sekaligus (massal).</summary>
    Public Shared Function UpdateKelasMassal(mahasiswaIds As List(Of Long), kelasId As Long?) As Boolean
        If mahasiswaIds Is Nothing OrElse mahasiswaIds.Count = 0 Then Return False

        Dim inClause = String.Join(",", mahasiswaIds)
        Dim sql As String = "UPDATE mahasiswa SET kelas_id = @kId WHERE id IN (" & inClause & ");"
        Dim pKid As New MySqlParameter("@kId", If(kelasId.HasValue AndAlso kelasId.Value > 0, CObj(kelasId.Value), DBNull.Value))
        Return DBConnection.ExecuteNonQuery(sql, pKid) > 0
    End Function

    ''' <summary>Menghapus baris mahasiswa (disarankan menghapus dari tabel akun untuk cascade).</summary>
    Public Shared Function Delete(id As Long) As Boolean
        Dim sql As String = "DELETE FROM mahasiswa WHERE id = @id;"
        Return DBConnection.ExecuteNonQuery(sql, New MySqlParameter("@id", id)) > 0
    End Function

End Class
