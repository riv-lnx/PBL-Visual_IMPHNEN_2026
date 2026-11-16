Imports MySql.Data.MySqlClient

''' <summary>
''' Model akses data untuk tabel `instrumen_edom`.
''' Berisi seluruh query SQL dan operasi langsung ke tabel instrumen_edom.
''' </summary>
Public Class InstrumenEdomModel

    ''' <summary>Mengambil seluruh instrumen EDOM.</summary>
    Public Shared Function GetAll() As DataTable
        Dim sql As String =
            "SELECT id, nama, tahun, skala_min, skala_maks, status, keterangan, created_at " &
            "FROM instrumen_edom ORDER BY id DESC;"
        Return DBConnection.ExecuteQuery(sql)
    End Function

    ''' <summary>Mengambil satu instrumen EDOM berdasarkan ID.</summary>
    Public Shared Function GetById(id As Long) As DataTable
        Dim sql As String =
            "SELECT id, nama, tahun, skala_min, skala_maks, status, keterangan " &
            "FROM instrumen_edom WHERE id = @id LIMIT 1;"
        Return DBConnection.ExecuteQuery(sql, New MySqlParameter("@id", id))
    End Function

    ''' <summary>Mengambil ID instrumen yang digunakan pada periode aktif saat ini.</summary>
    Public Shared Function GetActiveInstrumenId() As Long
        Dim sql As String =
            "SELECT COALESCE((SELECT instrumen_edom_id FROM periode_akademik WHERE status = 'aktif' AND instrumen_edom_id IS NOT NULL LIMIT 1), " &
            "                (SELECT id FROM instrumen_edom ORDER BY id DESC LIMIT 1));"
        Dim res = DBConnection.ExecuteScalar(sql)
        If res IsNot Nothing AndAlso Not Convert.IsDBNull(res) Then Return Convert.ToInt64(res)
        Return 1
    End Function

    ''' <summary>Mengambil opsi label skala kuesioner dari tabel skala_edom.</summary>
    Public Shared Function GetSkala(Optional instrumenId As Long = 0) As String()
        Try
            Dim iId As Long = If(instrumenId > 0, instrumenId, GetActiveInstrumenId())
            Dim sql As String = "SELECT label FROM skala_edom WHERE instrumen_edom_id = @iId ORDER BY nilai ASC;"
            Dim dt = DBConnection.ExecuteQuery(sql, New MySqlParameter("@iId", iId))
            If dt.Rows.Count > 0 Then
                Dim labels As New List(Of String)()
                For Each r As DataRow In dt.Rows
                    labels.Add(r("label").ToString())
                Next
                Return labels.ToArray()
            End If
        Catch
        End Try
        Return New String() {"Sangat Kurang", "Kurang", "Cukup", "Baik", "Sangat Baik"}
    End Function

    ''' <summary>Menambahkan instrumen EDOM baru.</summary>
    Public Shared Function Insert(nama As String, tahun As Integer?, status As String, keterangan As String) As Long
        Dim sql As String =
            "INSERT INTO instrumen_edom (nama, tahun, status, keterangan) " &
            "VALUES (@n, @th, @st, @ket);"
        Using conn = DBConnection.GetConnection()
            conn.Open()
            Using cmd As New MySqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@n", nama.Trim())
                cmd.Parameters.AddWithValue("@th", If(tahun.HasValue, CObj(tahun.Value), DBNull.Value))
                cmd.Parameters.AddWithValue("@st", If(String.IsNullOrWhiteSpace(status), "draft", status.ToLower().Trim()))
                cmd.Parameters.AddWithValue("@ket", If(String.IsNullOrWhiteSpace(keterangan), DBNull.Value, CObj(keterangan.Trim())))
                cmd.ExecuteNonQuery()
                Return cmd.LastInsertedId
            End Using
        End Using
    End Function

    ''' <summary>Memperbarui data instrumen EDOM.</summary>
    Public Shared Function Update(id As Long, nama As String, tahun As Integer?, status As String, keterangan As String) As Boolean
        Dim sql As String =
            "UPDATE instrumen_edom SET nama = @n, tahun = @th, status = @st, keterangan = @ket " &
            "WHERE id = @id;"
        Return DBConnection.ExecuteNonQuery(sql,
            New MySqlParameter("@n", nama.Trim()),
            New MySqlParameter("@th", If(tahun.HasValue, CObj(tahun.Value), DBNull.Value)),
            New MySqlParameter("@st", status.ToLower().Trim()),
            New MySqlParameter("@ket", If(String.IsNullOrWhiteSpace(keterangan), DBNull.Value, CObj(keterangan.Trim()))),
            New MySqlParameter("@id", id)) > 0
    End Function

    ''' <summary>Menghapus instrumen EDOM berdasarkan ID.</summary>
    Public Shared Function Delete(id As Long) As Boolean
        Dim sql As String = "DELETE FROM instrumen_edom WHERE id = @id;"
        Return DBConnection.ExecuteNonQuery(sql, New MySqlParameter("@id", id)) > 0
    End Function

End Class
