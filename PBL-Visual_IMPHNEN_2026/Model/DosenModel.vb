Imports MySql.Data.MySqlClient

''' <summary>
''' Model akses data untuk tabel `dosen`.
''' Berisi seluruh query SQL dan operasi langsung ke tabel dosen.
''' Mendukung pemetaan Jurusan dan Program Studi untuk setiap Dosen.
''' </summary>
Public Class DosenModel

    ''' <summary>Mengambil seluruh dosen dengan filter pencarian dan opsi filter jurusan/prodi.</summary>
    Public Shared Function GetAll(keyword As String, Optional jurusanId As Long = 0, Optional prodiId As Long = 0) As DataTable
        Dim kw As String = If(keyword, "").Trim()
        Dim sql As String =
            "SELECT d.id AS dosen_id, COALESCE(a.id, 0) AS akun_id, d.nip, d.nama, " &
            "       COALESCE(a.email, '') AS email, COALESCE(a.username, d.nip) AS username, COALESCE(a.status, 'aktif') AS status, " &
            "       d.jurusan_id, j.nama AS jurusan_nama, j.kode AS jurusan_kode, " &
            "       d.program_studi_id, ps.nama AS prodi_nama, ps.kode AS prodi_kode " &
            "FROM dosen d " &
            "LEFT JOIN akun a ON d.akun_id = a.id " &
            "LEFT JOIN jurusan j ON d.jurusan_id = j.id " &
            "LEFT JOIN program_studi ps ON d.program_studi_id = ps.id " &
            "WHERE (@kw = '' OR d.nip LIKE @kwLike OR d.nama LIKE @kwLike OR a.email LIKE @kwLike) " &
            "  AND (@jId = 0 OR d.jurusan_id = @jId OR d.jurusan_id IS NULL OR d.jurusan_id = 0) " &
            "  AND (@pId = 0 OR d.program_studi_id = @pId) " &
            "ORDER BY d.nama ASC;"
        Return DBConnection.ExecuteQuery(sql,
            New MySqlParameter("@kw", kw),
            New MySqlParameter("@kwLike", "%" & kw & "%"),
            New MySqlParameter("@jId", jurusanId),
            New MySqlParameter("@pId", prodiId))
    End Function

    ''' <summary>Mengambil satu baris data dosen berdasarkan ID dosen.</summary>
    Public Shared Function GetById(id As Long) As DataTable
        Dim sql As String =
            "SELECT d.id AS dosen_id, COALESCE(a.id, 0) AS akun_id, d.nip, d.nama, " &
            "       COALESCE(a.email, '') AS email, COALESCE(a.username, d.nip) AS username, COALESCE(a.status, 'aktif') AS status, " &
            "       d.jurusan_id, j.nama AS jurusan_nama, j.kode AS jurusan_kode, " &
            "       d.program_studi_id, ps.nama AS prodi_nama, ps.kode AS prodi_kode " &
            "FROM dosen d " &
            "LEFT JOIN akun a ON d.akun_id = a.id " &
            "LEFT JOIN jurusan j ON d.jurusan_id = j.id " &
            "LEFT JOIN program_studi ps ON d.program_studi_id = ps.id " &
            "WHERE d.id = @id LIMIT 1;"
        Return DBConnection.ExecuteQuery(sql, New MySqlParameter("@id", id))
    End Function

    ''' <summary>Mengambil profil dosen berdasarkan ID akun terkait.</summary>
    Public Shared Function GetByAkunId(akunId As Long) As DataTable
        Dim sql As String =
            "SELECT d.id, d.nip, d.nama, d.jurusan_id, d.program_studi_id " &
            "FROM dosen d WHERE d.akun_id = @aId LIMIT 1;"
        Return DBConnection.ExecuteQuery(sql, New MySqlParameter("@aId", akunId))
    End Function

    ''' <summary>Memeriksa apakah NIP sudah terdaftar untuk dosen lain.</summary>
    Public Shared Function CheckNipExists(nip As String, excludeId As Long) As Boolean
        Dim sql As String =
            "SELECT COUNT(*) FROM dosen WHERE nip = @nip AND (@id = 0 OR id <> @id);"
        Dim res = DBConnection.ExecuteScalar(sql,
            New MySqlParameter("@nip", If(nip, "").Trim()),
            New MySqlParameter("@id", excludeId))
        If res Is Nothing OrElse Convert.IsDBNull(res) Then Return False
        Return Convert.ToInt32(res) > 0
    End Function

    ''' <summary>Mengambil jumlah total dosen yang terdaftar.</summary>
    Public Shared Function GetTotal() As Integer
        Dim sql As String = "SELECT COUNT(*) FROM dosen;"
        Dim res = DBConnection.ExecuteScalar(sql)
        If res IsNot Nothing AndAlso Not Convert.IsDBNull(res) Then Return Convert.ToInt32(res)
        Return 0
    End Function

    ''' <summary>Menambahkan baris dosen baru beserta Jurusan dan Program Studi.</summary>
    Public Shared Function Insert(akunId As Long, nip As String, nama As String,
                                  Optional jurusanId As Long = 0, Optional programStudiId As Long = 0) As Long
        Dim valJurusan As Object = If(jurusanId > 0, CObj(jurusanId), DBNull.Value)
        Dim valProdi As Object = If(programStudiId > 0, CObj(programStudiId), DBNull.Value)
        Dim sql As String =
            "INSERT INTO dosen (akun_id, tipe_profil, nip, nama, jurusan_id, program_studi_id) " &
            "VALUES (@aId, 'dosen', @nip, @nama, @jId, @pId);"
        Using conn = DBConnection.GetConnection()
            conn.Open()
            Using cmd As New MySqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@aId", akunId)
                cmd.Parameters.AddWithValue("@nip", If(nip, "").Trim())
                cmd.Parameters.AddWithValue("@nama", If(nama, "").Trim())
                cmd.Parameters.AddWithValue("@jId", valJurusan)
                cmd.Parameters.AddWithValue("@pId", valProdi)
                cmd.ExecuteNonQuery()
                Return cmd.LastInsertedId
            End Using
        End Using
    End Function

    ''' <summary>Memperbarui baris dosen beserta Jurusan dan Program Studi.</summary>
    Public Shared Function Update(id As Long, nip As String, nama As String,
                                  Optional jurusanId As Long = 0, Optional programStudiId As Long = 0) As Boolean
        Dim valJurusan As Object = If(jurusanId > 0, CObj(jurusanId), DBNull.Value)
        Dim valProdi As Object = If(programStudiId > 0, CObj(programStudiId), DBNull.Value)
        Dim sql As String =
            "UPDATE dosen SET nip = @nip, nama = @nama, jurusan_id = @jId, program_studi_id = @pId WHERE id = @id;"
        Return DBConnection.ExecuteNonQuery(sql,
            New MySqlParameter("@nip", If(nip, "").Trim()),
            New MySqlParameter("@nama", If(nama, "").Trim()),
            New MySqlParameter("@jId", valJurusan),
            New MySqlParameter("@pId", valProdi),
            New MySqlParameter("@id", id)) > 0
    End Function

    ''' <summary>Menghapus baris dosen berdasarkan ID dosen.</summary>
    Public Shared Function Delete(id As Long) As Boolean
        Dim sql As String = "DELETE FROM dosen WHERE id = @id;"
        Return DBConnection.ExecuteNonQuery(sql, New MySqlParameter("@id", id)) > 0
    End Function

End Class
