Imports MySql.Data.MySqlClient

''' <summary>
''' Model akses data untuk tabel `butir_edom`.
''' Berisi seluruh query SQL dan operasi langsung ke tabel butir_edom.
''' </summary>
Public Class ButirEdomModel

    ''' <summary>Mengambil seluruh butir pertanyaan berdasarkan daftar ID kompetensi.</summary>
    Public Shared Function GetByKompetensiIds(kompetensiIds As List(Of Long)) As DataTable
        If kompetensiIds Is Nothing OrElse kompetensiIds.Count = 0 Then Return New DataTable()
        Dim inClause = String.Join(",", kompetensiIds)
        Dim sql As String =
            "SELECT b.id, b.kompetensi_edom_id, b.nomor, b.pertanyaan " &
            "FROM butir_edom b " &
            "WHERE b.kompetensi_edom_id IN (" & inClause & ") " &
            "ORDER BY b.nomor ASC;"
        Return DBConnection.ExecuteQuery(sql)
    End Function

    ''' <summary>Mengambil butir pertanyaan pada satu kompetensi tertentu.</summary>
    Public Shared Function GetByKompetensiId(kompetensiId As Long) As DataTable
        Dim sql As String =
            "SELECT id, kompetensi_edom_id, nomor, pertanyaan " &
            "FROM butir_edom WHERE kompetensi_edom_id = @kId ORDER BY nomor ASC;"
        Return DBConnection.ExecuteQuery(sql, New MySqlParameter("@kId", kompetensiId))
    End Function

    ''' <summary>Mengambil satu butir pertanyaan berdasarkan ID.</summary>
    Public Shared Function GetById(id As Long) As DataTable
        Dim sql As String =
            "SELECT id, kompetensi_edom_id, nomor, pertanyaan " &
            "FROM butir_edom WHERE id = @id LIMIT 1;"
        Return DBConnection.ExecuteQuery(sql, New MySqlParameter("@id", id))
    End Function

    ''' <summary>Mengambil nilai nomor butir terbesar saat ini.</summary>
    Public Shared Function GetMaxNomor() As Integer
        Dim sql As String = "SELECT COALESCE(MAX(nomor), 0) FROM butir_edom;"
        Dim res = DBConnection.ExecuteScalar(sql)
        If res IsNot Nothing AndAlso Not Convert.IsDBNull(res) Then Return Convert.ToInt32(res)
        Return 0
    End Function

    ''' <summary>Menambahkan butir pertanyaan baru.</summary>
    Public Shared Function Insert(kompetensiId As Long, nomor As Integer, pertanyaan As String) As Long
        Dim sql As String =
            "INSERT INTO butir_edom (kompetensi_edom_id, nomor, pertanyaan) " &
            "VALUES (@kId, @nomor, @t);"
        Using conn = DBConnection.GetConnection()
            conn.Open()
            Using cmd As New MySqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@kId", kompetensiId)
                cmd.Parameters.AddWithValue("@nomor", nomor)
                cmd.Parameters.AddWithValue("@t", pertanyaan.Trim())
                cmd.ExecuteNonQuery()
                Return cmd.LastInsertedId
            End Using
        End Using
    End Function

    ''' <summary>Memperbarui butir pertanyaan.</summary>
    Public Shared Function Update(id As Long, kompetensiId As Long, nomor As Integer, pertanyaan As String) As Boolean
        Dim sql As String =
            "UPDATE butir_edom SET kompetensi_edom_id = @kId, nomor = @nomor, pertanyaan = @t " &
            "WHERE id = @id;"
        Return DBConnection.ExecuteNonQuery(sql,
            New MySqlParameter("@kId", kompetensiId),
            New MySqlParameter("@nomor", nomor),
            New MySqlParameter("@t", pertanyaan.Trim()),
            New MySqlParameter("@id", id)) > 0
    End Function

    ''' <summary>Menghapus butir pertanyaan berdasarkan ID.</summary>
    Public Shared Function Delete(id As Long) As Boolean
        Dim sql As String = "DELETE FROM butir_edom WHERE id = @id;"
        Return DBConnection.ExecuteNonQuery(sql, New MySqlParameter("@id", id)) > 0
    End Function

End Class
