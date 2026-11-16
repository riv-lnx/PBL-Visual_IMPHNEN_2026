Imports MySql.Data.MySqlClient

''' <summary>
''' Model akses data untuk tabel `jurusan`.
''' Berisi seluruh query SQL dan operasi langsung ke tabel jurusan.
''' </summary>
Public Class JurusanModel

    ''' <summary>Mengambil seluruh data jurusan.</summary>
    Public Shared Function GetAll() As DataTable
        Dim sql As String = "SELECT id, kode, nama FROM jurusan ORDER BY nama ASC;"
        Return DBConnection.ExecuteQuery(sql)
    End Function

    ''' <summary>Mengambil satu jurusan berdasarkan ID.</summary>
    Public Shared Function GetById(id As Long) As DataTable
        Dim sql As String = "SELECT id, kode, nama FROM jurusan WHERE id = @id LIMIT 1;"
        Return DBConnection.ExecuteQuery(sql, New MySqlParameter("@id", id))
    End Function

    ''' <summary>Menambahkan jurusan baru.</summary>
    Public Shared Function Insert(kode As String, nama As String) As Long
        Dim sql As String = "INSERT INTO jurusan (kode, nama) VALUES (@k, @n);"
        Using conn = DBConnection.GetConnection()
            conn.Open()
            Using cmd As New MySqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@k", kode.Trim())
                cmd.Parameters.AddWithValue("@n", nama.Trim())
                cmd.ExecuteNonQuery()
                Return cmd.LastInsertedId
            End Using
        End Using
    End Function

    ''' <summary>Memperbarui data jurusan.</summary>
    Public Shared Function Update(id As Long, kode As String, nama As String) As Boolean
        Dim sql As String = "UPDATE jurusan SET kode = @k, nama = @n WHERE id = @id;"
        Return DBConnection.ExecuteNonQuery(sql,
            New MySqlParameter("@k", kode.Trim()),
            New MySqlParameter("@n", nama.Trim()),
            New MySqlParameter("@id", id)) > 0
    End Function

    ''' <summary>Menghapus jurusan berdasarkan ID.</summary>
    Public Shared Function Delete(id As Long) As Boolean
        Dim sql As String = "DELETE FROM jurusan WHERE id = @id;"
        Return DBConnection.ExecuteNonQuery(sql, New MySqlParameter("@id", id)) > 0
    End Function

End Class
