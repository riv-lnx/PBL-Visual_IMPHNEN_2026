Imports MySql.Data.MySqlClient

''' <summary>
''' Model akses data untuk tabel `program_studi`.
''' Berisi seluruh query SQL dan operasi langsung ke tabel program_studi.
''' </summary>
Public Class ProgramStudiModel

    ''' <summary>Mengambil seluruh program studi beserta nama jurusannya.</summary>
    Public Shared Function GetAll() As DataTable
        Dim sql As String =
            "SELECT p.id, p.jurusan_id, j.nama AS nama_jurusan, p.kode, p.nama, p.jenjang " &
            "FROM program_studi p " &
            "JOIN jurusan j ON p.jurusan_id = j.id " &
            "ORDER BY p.nama ASC;"
        Return DBConnection.ExecuteQuery(sql)
    End Function

    ''' <summary>Mengambil daftar program studi pada satu jurusan tertentu.</summary>
    Public Shared Function GetByJurusanId(jurusanId As Long) As DataTable
        Dim sql As String =
            "SELECT id, jurusan_id, kode, nama, jenjang " &
            "FROM program_studi WHERE jurusan_id = @jId ORDER BY nama ASC;"
        Return DBConnection.ExecuteQuery(sql, New MySqlParameter("@jId", jurusanId))
    End Function

    ''' <summary>Mengambil satu program studi berdasarkan ID.</summary>
    Public Shared Function GetById(id As Long) As DataTable
        Dim sql As String =
            "SELECT id, jurusan_id, kode, nama, jenjang " &
            "FROM program_studi WHERE id = @id LIMIT 1;"
        Return DBConnection.ExecuteQuery(sql, New MySqlParameter("@id", id))
    End Function

    ''' <summary>Menambahkan program studi baru.</summary>
    Public Shared Function Insert(jurusanId As Long, kode As String, nama As String, jenjang As String) As Long
        Dim sql As String =
            "INSERT INTO program_studi (jurusan_id, kode, nama, jenjang) " &
            "VALUES (@jId, @k, @n, @jen);"
        Using conn = DBConnection.GetConnection()
            conn.Open()
            Using cmd As New MySqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@jId", jurusanId)
                cmd.Parameters.AddWithValue("@k", kode.Trim())
                cmd.Parameters.AddWithValue("@n", nama.Trim())
                cmd.Parameters.AddWithValue("@jen", If(String.IsNullOrWhiteSpace(jenjang), "D4", jenjang.Trim()))
                cmd.ExecuteNonQuery()
                Return cmd.LastInsertedId
            End Using
        End Using
    End Function

    ''' <summary>Memperbarui data program studi.</summary>
    Public Shared Function Update(id As Long, jurusanId As Long, kode As String, nama As String, jenjang As String) As Boolean
        Dim sql As String =
            "UPDATE program_studi SET jurusan_id = @jId, kode = @k, nama = @n, jenjang = @jen " &
            "WHERE id = @id;"
        Return DBConnection.ExecuteNonQuery(sql,
            New MySqlParameter("@jId", jurusanId),
            New MySqlParameter("@k", kode.Trim()),
            New MySqlParameter("@n", nama.Trim()),
            New MySqlParameter("@jen", If(String.IsNullOrWhiteSpace(jenjang), "D4", jenjang.Trim())),
            New MySqlParameter("@id", id)) > 0
    End Function

    ''' <summary>Menghapus program studi berdasarkan ID.</summary>
    Public Shared Function Delete(id As Long) As Boolean
        Dim sql As String = "DELETE FROM program_studi WHERE id = @id;"
        Return DBConnection.ExecuteNonQuery(sql, New MySqlParameter("@id", id)) > 0
    End Function

End Class
