Imports MySql.Data.MySqlClient

''' <summary>
''' Model akses data untuk tabel `kompetensi_edom`.
''' Berisi seluruh query SQL dan operasi langsung ke tabel kompetensi_edom.
''' </summary>
Public Class KompetensiEdomModel

    ''' <summary>Mengambil seluruh kompetensi pada satu instrumen EDOM.</summary>
    Public Shared Function GetByInstrumenId(instrumenId As Long) As DataTable
        Dim sql As String =
            "SELECT id, instrumen_edom_id, kode, nama, urutan, bobot " &
            "FROM kompetensi_edom WHERE instrumen_edom_id = @iId ORDER BY urutan ASC;"
        Return DBConnection.ExecuteQuery(sql, New MySqlParameter("@iId", instrumenId))
    End Function

    ''' <summary>Mengambil satu kompetensi berdasarkan ID.</summary>
    Public Shared Function GetById(id As Long) As DataTable
        Dim sql As String =
            "SELECT id, instrumen_edom_id, kode, nama, urutan, bobot " &
            "FROM kompetensi_edom WHERE id = @id LIMIT 1;"
        Return DBConnection.ExecuteQuery(sql, New MySqlParameter("@id", id))
    End Function

    ''' <summary>Menambahkan kompetensi EDOM baru.</summary>
    Public Shared Function Insert(instrumenId As Long, kode As String, nama As String,
                                 urutan As Integer, bobot As Double) As Long
        Dim sql As String =
            "INSERT INTO kompetensi_edom (instrumen_edom_id, kode, nama, urutan, bobot) " &
            "VALUES (@iId, @k, @n, @ur, @b);"
        Using conn = DBConnection.GetConnection()
            conn.Open()
            Using cmd As New MySqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@iId", instrumenId)
                cmd.Parameters.AddWithValue("@k", kode.Trim())
                cmd.Parameters.AddWithValue("@n", nama.Trim())
                cmd.Parameters.AddWithValue("@ur", urutan)
                cmd.Parameters.AddWithValue("@b", If(bobot <= 0, 1.0, bobot))
                cmd.ExecuteNonQuery()
                Return cmd.LastInsertedId
            End Using
        End Using
    End Function

    ''' <summary>Memperbarui data kompetensi EDOM.</summary>
    Public Shared Function Update(id As Long, kode As String, nama As String,
                                 urutan As Integer, bobot As Double) As Boolean
        Dim sql As String =
            "UPDATE kompetensi_edom SET kode = @k, nama = @n, urutan = @ur, bobot = @b " &
            "WHERE id = @id;"
        Return DBConnection.ExecuteNonQuery(sql,
            New MySqlParameter("@k", kode.Trim()),
            New MySqlParameter("@n", nama.Trim()),
            New MySqlParameter("@ur", urutan),
            New MySqlParameter("@b", If(bobot <= 0, 1.0, bobot)),
            New MySqlParameter("@id", id)) > 0
    End Function

    ''' <summary>Menghapus kompetensi EDOM berdasarkan ID.</summary>
    Public Shared Function Delete(id As Long) As Boolean
        Dim sql As String = "DELETE FROM kompetensi_edom WHERE id = @id;"
        Return DBConnection.ExecuteNonQuery(sql, New MySqlParameter("@id", id)) > 0
    End Function

End Class
