Imports MySql.Data.MySqlClient

''' <summary>
''' Model akses data untuk tabel `admin`.
''' Berisi seluruh query SQL dan operasi langsung ke tabel admin.
''' </summary>
Public Class AdminModel

    ''' <summary>Mengambil profil admin berdasarkan ID akun terkait.</summary>
    Public Shared Function GetByAkunId(akunId As Long) As DataTable
        Dim sql As String =
            "SELECT id, akun_id, tipe_profil, nip, nama, created_at " &
            "FROM admin WHERE akun_id = @aId LIMIT 1;"
        Return DBConnection.ExecuteQuery(sql, New MySqlParameter("@aId", akunId))
    End Function

    ''' <summary>Mengambil profil admin berdasarkan primary key ID admin.</summary>
    Public Shared Function GetById(id As Long) As DataTable
        Dim sql As String =
            "SELECT id, akun_id, tipe_profil, nip, nama, created_at " &
            "FROM admin WHERE id = @id LIMIT 1;"
        Return DBConnection.ExecuteQuery(sql, New MySqlParameter("@id", id))
    End Function

    ''' <summary>Menambahkan profil administrator baru.</summary>
    Public Shared Function Insert(akunId As Long, nip As String, nama As String) As Long
        Dim sql As String =
            "INSERT INTO admin (akun_id, tipe_profil, nip, nama) " &
            "VALUES (@aId, 'admin', @nip, @nama);"
        Using conn = DBConnection.GetConnection()
            conn.Open()
            Using cmd As New MySqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@aId", akunId)
                cmd.Parameters.AddWithValue("@nip", If(String.IsNullOrWhiteSpace(nip), DBNull.Value, CObj(nip.Trim())))
                cmd.Parameters.AddWithValue("@nama", nama.Trim())
                cmd.ExecuteNonQuery()
                Return cmd.LastInsertedId
            End Using
        End Using
    End Function

    ''' <summary>Memperbarui profil administrator berdasarkan ID admin.</summary>
    Public Shared Function Update(id As Long, nip As String, nama As String) As Boolean
        Dim sql As String = "UPDATE admin SET nip = @nip, nama = @nama WHERE id = @id;"
        Return DBConnection.ExecuteNonQuery(sql,
            New MySqlParameter("@nip", If(String.IsNullOrWhiteSpace(nip), DBNull.Value, CObj(nip.Trim()))),
            New MySqlParameter("@nama", nama.Trim()),
            New MySqlParameter("@id", id)) > 0
    End Function

    ''' <summary>Memperbarui profil administrator berdasarkan akun_id.</summary>
    Public Shared Function UpdateByAkunId(akunId As Long, nip As String, nama As String) As Boolean
        Dim sql As String = "UPDATE admin SET nip = @nip, nama = @nama WHERE akun_id = @aId;"
        Return DBConnection.ExecuteNonQuery(sql,
            New MySqlParameter("@nip", If(String.IsNullOrWhiteSpace(nip), DBNull.Value, CObj(nip.Trim()))),
            New MySqlParameter("@nama", nama.Trim()),
            New MySqlParameter("@aId", akunId)) > 0
    End Function

End Class
