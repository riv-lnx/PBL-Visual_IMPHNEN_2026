Imports MySql.Data.MySqlClient

''' <summary>
''' Model akses data untuk tabel `periode_akademik`.
''' Berisi seluruh query SQL dan operasi langsung ke tabel periode_akademik.
''' </summary>
Public Class PeriodeAkademikModel

    ''' <summary>Mengambil seluruh periode akademik dengan filter pencarian.</summary>
    Public Shared Function GetAll(keyword As String) As DataTable
        Dim sql As String =
            "SELECT p.id, p.tahun_ajaran, p.semester, p.tanggal_mulai, p.tanggal_selesai, " &
            "       p.status, p.instrumen_edom_id, i.nama AS instrumen_nama, " &
            "       p.status_edom, p.tanggal_buka_edom, p.tanggal_tutup_edom " &
            "FROM periode_akademik p " &
            "LEFT JOIN instrumen_edom i ON p.instrumen_edom_id = i.id " &
            "WHERE (@kw = '' OR p.tahun_ajaran LIKE @kwLike OR p.semester LIKE @kwLike) " &
            "ORDER BY p.tanggal_mulai DESC;"

        Dim pKw As New MySqlParameter("@kw", keyword.Trim())
        Dim pKwLike As New MySqlParameter("@kwLike", "%" & keyword.Trim() & "%")
        Return DBConnection.ExecuteQuery(sql, pKw, pKwLike)
    End Function

    ''' <summary>Mengambil satu baris periode akademik berdasarkan ID.</summary>
    Public Shared Function GetById(id As Long) As DataTable
        Dim sql As String =
            "SELECT p.id, p.tahun_ajaran, p.semester, p.tanggal_mulai, p.tanggal_selesai, " &
            "       p.status, p.instrumen_edom_id, i.nama AS instrumen_nama, " &
            "       p.status_edom, p.tanggal_buka_edom, p.tanggal_tutup_edom " &
            "FROM periode_akademik p " &
            "LEFT JOIN instrumen_edom i ON p.instrumen_edom_id = i.id " &
            "WHERE p.id = @id LIMIT 1;"
        Return DBConnection.ExecuteQuery(sql, New MySqlParameter("@id", id))
    End Function

    ''' <summary>Mengambil periode akademik yang sedang berstatus aktif.</summary>
    Public Shared Function GetActive() As DataTable
        Dim sql As String =
            "SELECT p.id, p.tahun_ajaran, p.semester, p.tanggal_mulai, p.tanggal_selesai, " &
            "       p.status, p.instrumen_edom_id, i.nama AS instrumen_nama, " &
            "       p.status_edom, p.tanggal_buka_edom, p.tanggal_tutup_edom " &
            "FROM periode_akademik p " &
            "LEFT JOIN instrumen_edom i ON p.instrumen_edom_id = i.id " &
            "WHERE p.status = 'aktif' LIMIT 1;"
        Return DBConnection.ExecuteQuery(sql)
    End Function

    ''' <summary>Menambahkan baris periode akademik baru.</summary>
    Public Shared Function Insert(tahunAjaran As String, semester As String,
                                 tanggalMulai As Date, tanggalSelesai As Date,
                                 status As String, instrumenId As Long?,
                                 statusEdom As String, tanggalBukaEdom As Date?,
                                 tanggalTutupEdom As Date?) As Long
        Dim sql As String =
            "INSERT INTO periode_akademik (tahun_ajaran, semester, tanggal_mulai, tanggal_selesai, status, " &
            "                              instrumen_edom_id, status_edom, tanggal_buka_edom, tanggal_tutup_edom) " &
            "VALUES (@ta, @sem, @tMulai, @tSelesai, @st, @iId, @stEdom, @tBuka, @tTutup);"

        Using conn = DBConnection.GetConnection()
            conn.Open()
            Using cmd As New MySqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@ta", tahunAjaran.Trim())
                cmd.Parameters.AddWithValue("@sem", semester.ToLower().Trim())
                cmd.Parameters.AddWithValue("@tMulai", tanggalMulai.Date)
                cmd.Parameters.AddWithValue("@tSelesai", tanggalSelesai.Date)
                cmd.Parameters.AddWithValue("@st", If(String.IsNullOrWhiteSpace(status), "direncanakan", status.ToLower().Trim()))
                cmd.Parameters.AddWithValue("@iId", If(instrumenId.HasValue AndAlso instrumenId.Value > 0, CObj(instrumenId.Value), DBNull.Value))
                cmd.Parameters.AddWithValue("@stEdom", If(String.IsNullOrWhiteSpace(statusEdom), "belum_dibuka", statusEdom.ToLower().Trim()))
                cmd.Parameters.AddWithValue("@tBuka", If(tanggalBukaEdom.HasValue, CObj(tanggalBukaEdom.Value.Date), DBNull.Value))
                cmd.Parameters.AddWithValue("@tTutup", If(tanggalTutupEdom.HasValue, CObj(tanggalTutupEdom.Value.Date), DBNull.Value))
                cmd.ExecuteNonQuery()
                Return cmd.LastInsertedId
            End Using
        End Using
    End Function

    ''' <summary>Memperbarui seluruh data periode akademik.</summary>
    Public Shared Function Update(id As Long, tahunAjaran As String, semester As String,
                                 tanggalMulai As Date, tanggalSelesai As Date,
                                 status As String, instrumenId As Long?,
                                 statusEdom As String, tanggalBukaEdom As Date?,
                                 tanggalTutupEdom As Date?) As Boolean
        Dim sql As String =
            "UPDATE periode_akademik SET tahun_ajaran = @ta, semester = @sem, " &
            "       tanggal_mulai = @tMulai, tanggal_selesai = @tSelesai, status = @st, " &
            "       instrumen_edom_id = @iId, status_edom = @stEdom, " &
            "       tanggal_buka_edom = @tBuka, tanggal_tutup_edom = @tTutup " &
            "WHERE id = @id;"

        Using conn = DBConnection.GetConnection()
            conn.Open()
            Using cmd As New MySqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@ta", tahunAjaran.Trim())
                cmd.Parameters.AddWithValue("@sem", semester.ToLower().Trim())
                cmd.Parameters.AddWithValue("@tMulai", tanggalMulai.Date)
                cmd.Parameters.AddWithValue("@tSelesai", tanggalSelesai.Date)
                cmd.Parameters.AddWithValue("@st", status.ToLower().Trim())
                cmd.Parameters.AddWithValue("@iId", If(instrumenId.HasValue AndAlso instrumenId.Value > 0, CObj(instrumenId.Value), DBNull.Value))
                cmd.Parameters.AddWithValue("@stEdom", statusEdom.ToLower().Trim())
                cmd.Parameters.AddWithValue("@tBuka", If(tanggalBukaEdom.HasValue, CObj(tanggalBukaEdom.Value.Date), DBNull.Value))
                cmd.Parameters.AddWithValue("@tTutup", If(tanggalTutupEdom.HasValue, CObj(tanggalTutupEdom.Value.Date), DBNull.Value))
                cmd.Parameters.AddWithValue("@id", id)
                Return cmd.ExecuteNonQuery() > 0
            End Using
        End Using
    End Function

    ''' <summary>Memperbarui pengaturan operasional EDOM (status buka/tutup dan instrumen kuesioner).</summary>
    Public Shared Function UpdateStatusEdom(id As Long, statusEdom As String,
                                           tanggalBuka As Date?, tanggalTutup As Date?,
                                           instrumenId As Long?) As Boolean
        Dim sql As String =
            "UPDATE periode_akademik SET status_edom = @stEdom, " &
            "       tanggal_buka_edom = @tBuka, tanggal_tutup_edom = @tTutup, " &
            "       instrumen_edom_id = @iId " &
            "WHERE id = @id;"

        Using conn = DBConnection.GetConnection()
            conn.Open()
            Using cmd As New MySqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@stEdom", statusEdom.ToLower().Trim())
                cmd.Parameters.AddWithValue("@tBuka", If(tanggalBuka.HasValue, CObj(tanggalBuka.Value.Date), DBNull.Value))
                cmd.Parameters.AddWithValue("@tTutup", If(tanggalTutup.HasValue, CObj(tanggalTutup.Value.Date), DBNull.Value))
                cmd.Parameters.AddWithValue("@iId", If(instrumenId.HasValue AndAlso instrumenId.Value > 0, CObj(instrumenId.Value), DBNull.Value))
                cmd.Parameters.AddWithValue("@id", id)
                Return cmd.ExecuteNonQuery() > 0
            End Using
        End Using
    End Function

    ''' <summary>Menetapkan satu periode sebagai periode aktif (dan menonaktifkan periode lainnya).</summary>
    Public Shared Function SetActivePeriode(id As Long) As Boolean
        Using conn = DBConnection.GetConnection()
            conn.Open()
            Using trans = conn.BeginTransaction()
                Try
                    Using cmdOff As New MySqlCommand("UPDATE periode_akademik SET status = 'nonaktif' WHERE status = 'aktif';", conn, trans)
                        cmdOff.ExecuteNonQuery()
                    End Using

                    Using cmdOn As New MySqlCommand("UPDATE periode_akademik SET status = 'aktif' WHERE id = @id;", conn, trans)
                        cmdOn.Parameters.AddWithValue("@id", id)
                        cmdOn.ExecuteNonQuery()
                    End Using

                    trans.Commit()
                    Return True
                Catch
                    trans.Rollback()
                    Throw
                End Try
            End Using
        End Using
    End Function

    ''' <summary>Menghapus periode akademik berdasarkan ID.</summary>
    Public Shared Function Delete(id As Long) As Boolean
        Dim sql As String = "DELETE FROM periode_akademik WHERE id = @id;"
        Return DBConnection.ExecuteNonQuery(sql, New MySqlParameter("@id", id)) > 0
    End Function

End Class
