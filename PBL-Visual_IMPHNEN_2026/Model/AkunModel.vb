Imports MySql.Data.MySqlClient

''' <summary>
''' Model akses data untuk tabel `akun`.
''' Berisi seluruh query SQL dan operasi langsung ke tabel akun.
''' </summary>
Public Class AkunModel

    ''' <summary>Mencari satu akun berdasarkan username (NIM/NIP) atau email.</summary>
    Public Shared Function FindByUsername(usernameOrEmail As String) As DataTable
        Dim sql As String =
            "SELECT id, username, email, password, tipe_profil, status " &
            "FROM akun WHERE (username = @u OR email = @u) LIMIT 1;"
        Return DBConnection.ExecuteQuery(sql, New MySqlParameter("@u", usernameOrEmail.Trim()))
    End Function

    ''' <summary>Mencari satu akun berdasarkan ID.</summary>
    Public Shared Function GetById(id As Long) As DataTable
        Dim sql As String =
            "SELECT id, username, email, password, tipe_profil, status " &
            "FROM akun WHERE id = @id LIMIT 1;"
        Return DBConnection.ExecuteQuery(sql, New MySqlParameter("@id", id))
    End Function

    ''' <summary>Memeriksa apakah username sudah dipakai oleh akun lain.</summary>
    Public Shared Function CheckUsernameExists(username As String, excludeId As Long) As Boolean
        Dim sql As String =
            "SELECT COUNT(*) FROM akun WHERE username = @u AND (@id = 0 OR id <> @id);"
        Dim res = DBConnection.ExecuteScalar(sql,
            New MySqlParameter("@u", username.Trim()),
            New MySqlParameter("@id", excludeId))
        Return Convert.ToInt32(res) > 0
    End Function

    ''' <summary>Memeriksa apakah email sudah dipakai oleh akun lain.</summary>
    Public Shared Function CheckEmailExists(email As String, excludeId As Long) As Boolean
        If String.IsNullOrWhiteSpace(email) Then Return False
        Dim sql As String =
            "SELECT COUNT(*) FROM akun WHERE email = @e AND (@id = 0 OR id <> @id);"
        Dim res = DBConnection.ExecuteScalar(sql,
            New MySqlParameter("@e", email.Trim()),
            New MySqlParameter("@id", excludeId))
        Return Convert.ToInt32(res) > 0
    End Function

    ''' <summary>Menambahkan baris akun baru dan mengembalikan ID akun.</summary>
    Public Shared Function Insert(username As String, email As String, passwordHash As String,
                                 tipeProfil As String, status As String) As Long
        Dim sql As String =
            "INSERT INTO akun (username, email, password, tipe_profil, status) " &
            "VALUES (@u, @e, @p, @t, @st);"
        Using conn = DBConnection.GetConnection()
            conn.Open()
            Using cmd As New MySqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@u", username.Trim())
                cmd.Parameters.AddWithValue("@e", If(String.IsNullOrWhiteSpace(email), DBNull.Value, CObj(email.Trim())))
                cmd.Parameters.AddWithValue("@p", passwordHash)
                cmd.Parameters.AddWithValue("@t", tipeProfil.ToLower().Trim())
                cmd.Parameters.AddWithValue("@st", If(String.IsNullOrWhiteSpace(status), "aktif", status.ToLower().Trim()))
                cmd.ExecuteNonQuery()
                Return cmd.LastInsertedId
            End Using
        End Using
    End Function

    ''' <summary>Memperbarui data akun (username, email, status, dan password opsional).</summary>
    Public Shared Function Update(id As Long, username As String, email As String, status As String,
                                 Optional newPasswordHash As String = "") As Boolean
        Dim ubahPassword As Boolean = Not String.IsNullOrEmpty(newPasswordHash)
        Dim sql As String =
            "UPDATE akun SET username = @u, email = @e, status = @st" &
            If(ubahPassword, ", password = @p ", " ") &
            "WHERE id = @id;"

        Using conn = DBConnection.GetConnection()
            conn.Open()
            Using cmd As New MySqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@u", username.Trim())
                cmd.Parameters.AddWithValue("@e", If(String.IsNullOrWhiteSpace(email), DBNull.Value, CObj(email.Trim())))
                cmd.Parameters.AddWithValue("@st", status.ToLower().Trim())
                If ubahPassword Then cmd.Parameters.AddWithValue("@p", newPasswordHash)
                cmd.Parameters.AddWithValue("@id", id)
                Return cmd.ExecuteNonQuery() > 0
            End Using
        End Using
    End Function

    ''' <summary>Memperbarui password akun saja.</summary>
    Public Shared Function UpdatePassword(id As Long, newPasswordHash As String) As Boolean
        Dim sql As String = "UPDATE akun SET password = @p WHERE id = @id;"
        Return DBConnection.ExecuteNonQuery(sql,
            New MySqlParameter("@p", newPasswordHash),
            New MySqlParameter("@id", id)) > 0
    End Function

    ''' <summary>Memperbarui status aktif/nonaktif akun.</summary>
    Public Shared Function UpdateStatus(id As Long, status As String) As Boolean
        Dim sql As String = "UPDATE akun SET status = @st WHERE id = @id;"
        Return DBConnection.ExecuteNonQuery(sql,
            New MySqlParameter("@st", status.ToLower().Trim()),
            New MySqlParameter("@id", id)) > 0
    End Function

    ''' <summary>Menghapus baris akun (cascade ke profil terkait).</summary>
    Public Shared Function Delete(id As Long) As Boolean
        Dim sql As String = "DELETE FROM akun WHERE id = @id;"
        Return DBConnection.ExecuteNonQuery(sql, New MySqlParameter("@id", id)) > 0
    End Function

End Class
