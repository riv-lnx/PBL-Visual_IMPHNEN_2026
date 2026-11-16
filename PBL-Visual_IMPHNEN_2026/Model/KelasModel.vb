Imports MySql.Data.MySqlClient

''' <summary>
''' Model akses data untuk tabel `kelas`.
''' Berisi seluruh query SQL dan operasi langsung ke tabel kelas.
''' </summary>
Public Class KelasModel

    ''' <summary>Mengambil seluruh kelas dengan filter pencarian.</summary>
    Public Shared Function GetAll(keyword As String) As DataTable
        Dim sql As String =
            "SELECT k.id, k.program_studi_id, p.jurusan_id, p.nama AS prodi_nama, j.nama AS jurusan_nama, " &
            "       k.nama AS nama_kelas, " &
            "       (SELECT COUNT(*) FROM mahasiswa m WHERE m.kelas_id = k.id) AS jumlah_mahasiswa " &
            "FROM kelas k " &
            "JOIN program_studi p ON k.program_studi_id = p.id " &
            "JOIN jurusan j ON p.jurusan_id = j.id " &
            "WHERE (@kw = '' OR k.nama LIKE @kwLike OR p.nama LIKE @kwLike OR j.nama LIKE @kwLike) " &
            "ORDER BY j.nama ASC, p.nama ASC, k.nama ASC;"

        Dim pKw As New MySqlParameter("@kw", keyword.Trim())
        Dim pKwLike As New MySqlParameter("@kwLike", "%" & keyword.Trim() & "%")
        Return DBConnection.ExecuteQuery(sql, pKw, pKwLike)
    End Function

    ''' <summary>Mengambil satu baris kelas berdasarkan ID.</summary>
    Public Shared Function GetById(id As Long) As DataTable
        Dim sql As String =
            "SELECT k.id, k.program_studi_id, p.jurusan_id, p.nama AS prodi_nama, j.nama AS jurusan_nama, " &
            "       k.nama AS nama_kelas " &
            "FROM kelas k " &
            "JOIN program_studi p ON k.program_studi_id = p.id " &
            "JOIN jurusan j ON p.jurusan_id = j.id " &
            "WHERE k.id = @id LIMIT 1;"
        Return DBConnection.ExecuteQuery(sql, New MySqlParameter("@id", id))
    End Function

    ''' <summary>Mengambil daftar kelas pada satu program studi tertentu.</summary>
    Public Shared Function GetByProdi(prodiId As Long) As DataTable
        Dim sql As String =
            "SELECT id, program_studi_id, nama FROM kelas " &
            "WHERE (program_studi_id = @pId OR @pId = 0) ORDER BY nama ASC;"
        Return DBConnection.ExecuteQuery(sql, New MySqlParameter("@pId", prodiId))
    End Function

    ''' <summary>Memeriksa duplikasi nama kelas dalam satu program studi.</summary>
    Public Shared Function CheckNamaExists(prodiId As Long, nama As String, excludeId As Long) As Boolean
        Dim sql As String =
            "SELECT COUNT(*) FROM kelas WHERE program_studi_id = @pId AND nama = @nama AND (@id = 0 OR id <> @id);"
        Dim res = DBConnection.ExecuteScalar(sql,
            New MySqlParameter("@pId", prodiId),
            New MySqlParameter("@nama", nama.Trim()),
            New MySqlParameter("@id", excludeId))
        Return Convert.ToInt32(res) > 0
    End Function

    ''' <summary>Menambahkan kelas baru.</summary>
    Public Shared Function Insert(prodiId As Long, nama As String) As Long
        Dim sql As String = "INSERT INTO kelas (program_studi_id, nama) VALUES (@pId, @nama);"
        Using conn = DBConnection.GetConnection()
            conn.Open()
            Using cmd As New MySqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@pId", prodiId)
                cmd.Parameters.AddWithValue("@nama", nama.Trim())
                cmd.ExecuteNonQuery()
                Return cmd.LastInsertedId
            End Using
        End Using
    End Function

    ''' <summary>Memperbarui data kelas.</summary>
    Public Shared Function Update(id As Long, prodiId As Long, nama As String) As Boolean
        Dim sql As String = "UPDATE kelas SET program_studi_id = @pId, nama = @nama WHERE id = @id;"
        Return DBConnection.ExecuteNonQuery(sql,
            New MySqlParameter("@pId", prodiId),
            New MySqlParameter("@nama", nama.Trim()),
            New MySqlParameter("@id", id)) > 0
    End Function

    ''' <summary>Menghapus kelas berdasarkan ID.</summary>
    Public Shared Function Delete(id As Long) As Boolean
        Dim sql As String = "DELETE FROM kelas WHERE id = @id;"
        Return DBConnection.ExecuteNonQuery(sql, New MySqlParameter("@id", id)) > 0
    End Function

End Class
