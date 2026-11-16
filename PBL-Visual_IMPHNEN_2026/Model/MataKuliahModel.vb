Imports MySql.Data.MySqlClient

''' <summary>
''' Model akses data untuk tabel `mata_kuliah`.
''' Berisi seluruh query SQL dan operasi langsung ke tabel mata_kuliah.
''' Mendukung pemetaan Jurusan dan Program Studi untuk setiap mata kuliah.
''' </summary>
Public Class MataKuliahModel

    ''' <summary>Mengambil seluruh mata kuliah dengan filter pencarian dan opsi filter prodi/jurusan.</summary>
    Public Shared Function GetAll(keyword As String, Optional prodiId As Long = 0, Optional jurusanId As Long = 0) As DataTable
        Dim pKw As New MySqlParameter("@kw", keyword.Trim())
        Dim pKwLike As New MySqlParameter("@kwLike", "%" & keyword.Trim() & "%")
        Dim pProdi As New MySqlParameter("@pId", prodiId)
        Dim pJurusan As New MySqlParameter("@jId", jurusanId)

        Try
            Dim sql As String =
                "SELECT mk.id, mk.kode, mk.nama, mk.sks, " &
                "       mk.program_studi_id, ps.nama AS prodi_nama, ps.kode AS prodi_kode, " &
                "       ps.jurusan_id, j.nama AS jurusan_nama, " &
                "       (SELECT COUNT(*) FROM pengampuan p WHERE p.mata_kuliah_id = mk.id) AS jumlah_pengampuan " &
                "FROM mata_kuliah mk " &
                "LEFT JOIN program_studi ps ON mk.program_studi_id = ps.id " &
                "LEFT JOIN jurusan j ON ps.jurusan_id = j.id " &
                "WHERE (@kw = '' OR mk.kode LIKE @kwLike OR mk.nama LIKE @kwLike) " &
                "  AND (@pId = 0 OR mk.program_studi_id = @pId) " &
                "  AND (@jId = 0 OR ps.jurusan_id = @jId) " &
                "ORDER BY mk.kode ASC;"
            Return DBConnection.ExecuteQuery(sql, pKw, pKwLike, pProdi, pJurusan)
        Catch
            ' Fallback untuk kompatibilitas jika kolom program_studi_id belum di-alter di DB lokal
            Dim sqlFallback As String =
                "SELECT mk.id, mk.kode, mk.nama, mk.sks, " &
                "       (SELECT COUNT(*) FROM pengampuan p WHERE p.mata_kuliah_id = mk.id) AS jumlah_pengampuan " &
                "FROM mata_kuliah mk " &
                "WHERE (@kw = '' OR mk.kode LIKE @kwLike OR mk.nama LIKE @kwLike) " &
                "ORDER BY mk.kode ASC;"
            Return DBConnection.ExecuteQuery(sqlFallback, pKw, pKwLike)
        End Try
    End Function

    ''' <summary>Mengambil satu mata kuliah berdasarkan ID.</summary>
    Public Shared Function GetById(id As Long) As DataTable
        Try
            Dim sql As String =
                "SELECT mk.id, mk.kode, mk.nama, mk.sks, " &
                "       mk.program_studi_id, ps.nama AS prodi_nama, ps.jurusan_id, j.nama AS jurusan_nama " &
                "FROM mata_kuliah mk " &
                "LEFT JOIN program_studi ps ON mk.program_studi_id = ps.id " &
                "LEFT JOIN jurusan j ON ps.jurusan_id = j.id " &
                "WHERE mk.id = @id LIMIT 1;"
            Return DBConnection.ExecuteQuery(sql, New MySqlParameter("@id", id))
        Catch
            Dim sqlFallback As String = "SELECT id, kode, nama, sks FROM mata_kuliah WHERE id = @id LIMIT 1;"
            Return DBConnection.ExecuteQuery(sqlFallback, New MySqlParameter("@id", id))
        End Try
    End Function

    ''' <summary>Memeriksa duplikasi kode atau nama mata kuliah.</summary>
    Public Shared Function CheckKodeExists(kode As String, nama As String, excludeId As Long) As Boolean
        Dim sql As String =
            "SELECT COUNT(*) FROM mata_kuliah " &
            "WHERE (kode = @k OR nama = @n) AND (@id = 0 OR id <> @id);"
        Dim res = DBConnection.ExecuteScalar(sql,
            New MySqlParameter("@k", kode.Trim()),
            New MySqlParameter("@n", nama.Trim()),
            New MySqlParameter("@id", excludeId))
        Return Convert.ToInt32(res) > 0
    End Function

    ''' <summary>Mengambil jumlah total mata kuliah terdaftar.</summary>
    Public Shared Function GetTotal() As Integer
        Dim sql As String = "SELECT COUNT(*) FROM mata_kuliah;"
        Dim res = DBConnection.ExecuteScalar(sql)
        If res IsNot Nothing AndAlso Not Convert.IsDBNull(res) Then Return Convert.ToInt32(res)
        Return 0
    End Function

    ''' <summary>Menambahkan mata kuliah baru beserta referensi program studi opsional.</summary>
    Public Shared Function Insert(kode As String, nama As String, sks As Integer, Optional programStudiId As Long = 0) As Long
        Dim valProdi As Object = If(programStudiId > 0, CObj(programStudiId), DBNull.Value)

        Try
            Dim sql As String = "INSERT INTO mata_kuliah (program_studi_id, kode, nama, sks) VALUES (@pid, @k, @n, @sks);"
            Using conn = DBConnection.GetConnection()
                conn.Open()
                Using cmd As New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@pid", valProdi)
                    cmd.Parameters.AddWithValue("@k", kode.Trim())
                    cmd.Parameters.AddWithValue("@n", nama.Trim())
                    cmd.Parameters.AddWithValue("@sks", If(sks <= 0, 3, sks))
                    cmd.ExecuteNonQuery()
                    Return cmd.LastInsertedId
                End Using
            End Using
        Catch
            ' Fallback tanpa program_studi_id
            Dim sqlFallback As String = "INSERT INTO mata_kuliah (kode, nama, sks) VALUES (@k, @n, @sks);"
            Using conn = DBConnection.GetConnection()
                conn.Open()
                Using cmd As New MySqlCommand(sqlFallback, conn)
                    cmd.Parameters.AddWithValue("@k", kode.Trim())
                    cmd.Parameters.AddWithValue("@n", nama.Trim())
                    cmd.Parameters.AddWithValue("@sks", If(sks <= 0, 3, sks))
                    cmd.ExecuteNonQuery()
                    Return cmd.LastInsertedId
                End Using
            End Using
        End Try
    End Function

    ''' <summary>Memperbarui data mata kuliah beserta program studi.</summary>
    Public Shared Function Update(id As Long, kode As String, nama As String, sks As Integer, Optional programStudiId As Long = 0) As Boolean
        Dim valProdi As Object = If(programStudiId > 0, CObj(programStudiId), DBNull.Value)

        Try
            Dim sql As String = "UPDATE mata_kuliah SET program_studi_id = @pid, kode = @k, nama = @n, sks = @sks WHERE id = @id;"
            Return DBConnection.ExecuteNonQuery(sql,
                New MySqlParameter("@pid", valProdi),
                New MySqlParameter("@k", kode.Trim()),
                New MySqlParameter("@n", nama.Trim()),
                New MySqlParameter("@sks", If(sks <= 0, 3, sks)),
                New MySqlParameter("@id", id)) > 0
        Catch
            Dim sqlFallback As String = "UPDATE mata_kuliah SET kode = @k, nama = @n, sks = @sks WHERE id = @id;"
            Return DBConnection.ExecuteNonQuery(sqlFallback,
                New MySqlParameter("@k", kode.Trim()),
                New MySqlParameter("@n", nama.Trim()),
                New MySqlParameter("@sks", If(sks <= 0, 3, sks)),
                New MySqlParameter("@id", id)) > 0
        End Try
    End Function

    ''' <summary>Menghapus mata kuliah berdasarkan ID.</summary>
    Public Shared Function Delete(id As Long) As Boolean
        Dim sql As String = "DELETE FROM mata_kuliah WHERE id = @id;"
        Return DBConnection.ExecuteNonQuery(sql, New MySqlParameter("@id", id)) > 0
    End Function

End Class
