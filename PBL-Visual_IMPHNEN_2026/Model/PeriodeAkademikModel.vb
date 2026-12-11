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

    ''' <summary>Mengambil ID periode akademik yang sedang berstatus aktif (0 jika tidak ada).</summary>
    Public Shared Function GetActivePeriodeId() As Long
        Dim res = DBConnection.ExecuteScalar("SELECT id FROM periode_akademik WHERE status = 'aktif' LIMIT 1;")
        If res IsNot Nothing AndAlso Not Convert.IsDBNull(res) Then Return Convert.ToInt64(res)
        Return 0L
    End Function

    ''' <summary>Memeriksa apakah pengisian EDOM sedang dibuka (status 'dibuka' dan berada dalam rentang jadwal inklusif).</summary>
    Public Shared Function IsPengisianDibuka(Optional periodeId As Long = 0) As Boolean
        Dim sql As String =
            "SELECT COUNT(*) FROM periode_akademik " &
            "WHERE ((@id > 0 AND id = @id) OR (@id <= 0 AND status = 'aktif')) " &
            "  AND status_edom = 'dibuka' " &
            "  AND (tanggal_buka_edom IS NULL OR tanggal_buka_edom <= CURDATE()) " &
            "  AND (tanggal_tutup_edom IS NULL OR tanggal_tutup_edom >= CURDATE());"
        Dim res = DBConnection.ExecuteScalar(sql, New MySqlParameter("@id", periodeId))
        If res Is Nothing OrElse Convert.IsDBNull(res) Then Return False
        Return Convert.ToInt32(res) > 0
    End Function

    ''' <summary>Mengambil periode EDOM yang sudah melewati tanggal tutup (inklusif) dan belum dipublikasi.</summary>
    Public Shared Function GetDueEdomPeriodIds() As List(Of Long)
        Dim dt = DBConnection.ExecuteQuery(
            "SELECT id FROM periode_akademik " &
            "WHERE status_edom IN ('dibuka','ditutup') AND tanggal_tutup_edom IS NOT NULL " &
            "AND tanggal_tutup_edom < CURDATE() " &
            "ORDER BY tanggal_tutup_edom, id;")
        Dim ids As New List(Of Long)()
        For Each row As DataRow In dt.Rows
            ids.Add(Convert.ToInt64(row("id")))
        Next
        Return ids
    End Function

    ''' <summary>Mengambil status EDOM periode untuk validasi transisi.</summary>
    Public Shared Function GetStatusEdom(id As Long) As String
        Dim value = DBConnection.ExecuteScalar(
            "SELECT status_edom FROM periode_akademik WHERE id=@id LIMIT 1;",
            New MySqlParameter("@id", id))
        Return If(value Is Nothing OrElse Convert.IsDBNull(value), "", value.ToString().ToLowerInvariant())
    End Function

    Public Shared Function SetEdomDitutup(id As Long) As Boolean
        Return DBConnection.ExecuteNonQuery(
            "UPDATE periode_akademik SET status_edom='ditutup' WHERE id=@id AND status_edom='dibuka';",
            New MySqlParameter("@id", id)) > 0
    End Function

    Public Shared Function SetEdomDibuka(id As Long) As Boolean
        Return DBConnection.ExecuteNonQuery(
            "UPDATE periode_akademik SET status_edom='dibuka' " &
            "WHERE id=@id AND status_edom IN ('ditutup','dipublikasi') " &
            "AND (tanggal_tutup_edom IS NULL OR tanggal_tutup_edom >= CURDATE()) " &
            "AND tanggal_selesai > CURDATE();",
            New MySqlParameter("@id", id)) > 0
    End Function

    Public Shared Function SetEdomDipublikasi(id As Long) As Boolean
        Return DBConnection.ExecuteNonQuery(
            "UPDATE periode_akademik SET status_edom='dipublikasi' WHERE id=@id AND status_edom='ditutup';",
            New MySqlParameter("@id", id)) > 0
    End Function

    ''' <summary>Menambahkan baris periode akademik baru (menonaktifkan periode aktif lain jika status = aktif).</summary>
    Public Shared Function Insert(tahunAjaran As String, semester As String,
                                 tanggalMulai As Date, tanggalSelesai As Date,
                                 status As String, instrumenId As Long?,
                                 statusEdom As String, tanggalBukaEdom As Date?,
                                 tanggalTutupEdom As Date?) As Long
        Dim stNorm As String = If(String.IsNullOrWhiteSpace(status), "nonaktif", status.ToLower().Trim())
        Dim stEdomNorm As String = If(String.IsNullOrWhiteSpace(statusEdom), "belum_dibuka", statusEdom.ToLower().Trim())
        Dim effectiveInstrumenId As Long = If(instrumenId.HasValue AndAlso instrumenId.Value > 0,
                                              instrumenId.Value,
                                              InstrumenEdomModel.GetActiveInstrumenId())

        Dim sql As String =
            "INSERT INTO periode_akademik (tahun_ajaran, semester, tanggal_mulai, tanggal_selesai, status, " &
            "                              instrumen_edom_id, status_edom, tanggal_buka_edom, tanggal_tutup_edom) " &
            "VALUES (@ta, @sem, @tMulai, @tSelesai, @st, @iId, @stEdom, @tBuka, @tTutup);"

        Using conn = DBConnection.GetConnection()
            conn.Open()
            Using trans = conn.BeginTransaction()
                Try
                    If stNorm = "aktif" Then
                        Using cmdOff As New MySqlCommand("UPDATE periode_akademik SET status = 'nonaktif' WHERE status = 'aktif';", conn, trans)
                            cmdOff.ExecuteNonQuery()
                        End Using
                    End If

                    Dim insertedId As Long = 0
                    Using cmd As New MySqlCommand(sql, conn, trans)
                        cmd.Parameters.AddWithValue("@ta", tahunAjaran.Trim())
                        cmd.Parameters.AddWithValue("@sem", semester.ToLower().Trim())
                        cmd.Parameters.AddWithValue("@tMulai", tanggalMulai.Date)
                        cmd.Parameters.AddWithValue("@tSelesai", tanggalSelesai.Date)
                        cmd.Parameters.AddWithValue("@st", stNorm)
                        cmd.Parameters.AddWithValue("@iId", If(effectiveInstrumenId > 0, CObj(effectiveInstrumenId), DBNull.Value))
                        cmd.Parameters.AddWithValue("@stEdom", stEdomNorm)
                        cmd.Parameters.AddWithValue("@tBuka", If(tanggalBukaEdom.HasValue, CObj(tanggalBukaEdom.Value.Date), DBNull.Value))
                        cmd.Parameters.AddWithValue("@tTutup", If(tanggalTutupEdom.HasValue, CObj(tanggalTutupEdom.Value.Date), DBNull.Value))
                        cmd.ExecuteNonQuery()
                        insertedId = cmd.LastInsertedId
                    End Using

                    trans.Commit()
                    Return insertedId
                Catch
                    trans.Rollback()
                    Throw
                End Try
            End Using
        End Using
    End Function

    ''' <summary>Memperbarui seluruh data periode akademik secara aman terhadap constraint &amp; trigger DB.</summary>
    Public Shared Function Update(id As Long, tahunAjaran As String, semester As String,
                                 tanggalMulai As Date, tanggalSelesai As Date,
                                 status As String, instrumenId As Long?,
                                 statusEdom As String, tanggalBukaEdom As Date?,
                                 tanggalTutupEdom As Date?) As Boolean
        Dim stNorm As String = If(String.IsNullOrWhiteSpace(status), "nonaktif", status.ToLower().Trim())
        Dim stEdomNorm As String = If(String.IsNullOrWhiteSpace(statusEdom), "belum_dibuka", statusEdom.ToLower().Trim())
        Dim fallbackInstId As Long = InstrumenEdomModel.GetActiveInstrumenId()

        Dim sql As String =
            "UPDATE periode_akademik SET tahun_ajaran = @ta, semester = @sem, " &
            "       tanggal_mulai = @tMulai, tanggal_selesai = @tSelesai, status = @st, " &
            "       instrumen_edom_id = CASE " &
            "           WHEN status_edom <> 'belum_dibuka' AND instrumen_edom_id IS NOT NULL THEN instrumen_edom_id " &
            "           ELSE COALESCE(@iId, instrumen_edom_id, @fallbackInstId) " &
            "       END, " &
            "       status_edom = @stEdom, " &
            "       tanggal_buka_edom = @tBuka, tanggal_tutup_edom = @tTutup " &
            "WHERE id = @id;"

        Using conn = DBConnection.GetConnection()
            conn.Open()
            Using trans = conn.BeginTransaction()
                Try
                    If stNorm = "aktif" Then
                        Using cmdOff As New MySqlCommand("UPDATE periode_akademik SET status = 'nonaktif' WHERE status = 'aktif' AND id <> @id;", conn, trans)
                            cmdOff.Parameters.AddWithValue("@id", id)
                            cmdOff.ExecuteNonQuery()
                        End Using
                    End If

                    Dim affected As Integer = 0
                    Using cmd As New MySqlCommand(sql, conn, trans)
                        cmd.Parameters.AddWithValue("@ta", tahunAjaran.Trim())
                        cmd.Parameters.AddWithValue("@sem", semester.ToLower().Trim())
                        cmd.Parameters.AddWithValue("@tMulai", tanggalMulai.Date)
                        cmd.Parameters.AddWithValue("@tSelesai", tanggalSelesai.Date)
                        cmd.Parameters.AddWithValue("@st", stNorm)
                        cmd.Parameters.AddWithValue("@iId", If(instrumenId.HasValue AndAlso instrumenId.Value > 0, CObj(instrumenId.Value), DBNull.Value))
                        cmd.Parameters.AddWithValue("@fallbackInstId", If(fallbackInstId > 0, CObj(fallbackInstId), DBNull.Value))
                        cmd.Parameters.AddWithValue("@stEdom", stEdomNorm)
                        cmd.Parameters.AddWithValue("@tBuka", If(tanggalBukaEdom.HasValue, CObj(tanggalBukaEdom.Value.Date), DBNull.Value))
                        cmd.Parameters.AddWithValue("@tTutup", If(tanggalTutupEdom.HasValue, CObj(tanggalTutupEdom.Value.Date), DBNull.Value))
                        cmd.Parameters.AddWithValue("@id", id)
                        affected = cmd.ExecuteNonQuery()
                    End Using

                    trans.Commit()
                    Return affected > 0
                Catch
                    trans.Rollback()
                    Throw
                End Try
            End Using
        End Using
    End Function

    ''' <summary>Memperbarui pengaturan operasional EDOM (mempertahankan instrumen EDOM agar trigger DB terpenuhi).</summary>
    Public Shared Function UpdateStatusEdom(id As Long, statusEdom As String,
                                           tanggalBuka As Date?, tanggalTutup As Date?,
                                           instrumenId As Long?) As Boolean
        Dim fallbackInstId As Long = InstrumenEdomModel.GetActiveInstrumenId()

        Dim sql As String =
            "UPDATE periode_akademik SET " &
            "       instrumen_edom_id = CASE " &
            "           WHEN status_edom <> 'belum_dibuka' AND instrumen_edom_id IS NOT NULL THEN instrumen_edom_id " &
            "           ELSE COALESCE(@iId, instrumen_edom_id, @fallbackInstId) " &
            "       END, " &
            "       status_edom = @stEdom, " &
            "       tanggal_buka_edom = @tBuka, tanggal_tutup_edom = @tTutup " &
            "WHERE id = @id;"

        Using conn = DBConnection.GetConnection()
            conn.Open()
            Using cmd As New MySqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@stEdom", statusEdom.ToLower().Trim())
                cmd.Parameters.AddWithValue("@tBuka", If(tanggalBuka.HasValue, CObj(tanggalBuka.Value.Date), DBNull.Value))
                cmd.Parameters.AddWithValue("@tTutup", If(tanggalTutup.HasValue, CObj(tanggalTutup.Value.Date), DBNull.Value))
                cmd.Parameters.AddWithValue("@iId", If(instrumenId.HasValue AndAlso instrumenId.Value > 0, CObj(instrumenId.Value), DBNull.Value))
                cmd.Parameters.AddWithValue("@fallbackInstId", If(fallbackInstId > 0, CObj(fallbackInstId), DBNull.Value))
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
                    Using cmdOff As New MySqlCommand("UPDATE periode_akademik SET status = 'nonaktif' WHERE status = 'aktif' AND id <> @id;", conn, trans)
                        cmdOff.Parameters.AddWithValue("@id", id)
                        cmdOff.ExecuteNonQuery()
                    End Using

                    Dim affected As Integer = 0
                    Using cmdOn As New MySqlCommand("UPDATE periode_akademik SET status = 'aktif' WHERE id = @id;", conn, trans)
                        cmdOn.Parameters.AddWithValue("@id", id)
                        affected = cmdOn.ExecuteNonQuery()
                    End Using

                    If affected = 0 Then
                        trans.Rollback()
                        Return False
                    End If

                    trans.Commit()
                    Return True
                Catch
                    trans.Rollback()
                    Throw
                End Try
            End Using
        End Using
    End Function

    ''' <summary>Menonaktifkan periode akademik berdasarkan ID.</summary>
    Public Shared Function SetNonactivePeriode(id As Long) As Boolean
        Dim sql As String = "UPDATE periode_akademik SET status = 'nonaktif' WHERE id = @id;"
        Return DBConnection.ExecuteNonQuery(sql, New MySqlParameter("@id", id)) > 0
    End Function

    ''' <summary>Menghapus periode akademik berdasarkan ID.</summary>
    Public Shared Function Delete(id As Long) As Boolean
        Dim sql As String = "DELETE FROM periode_akademik WHERE id = @id;"
        Return DBConnection.ExecuteNonQuery(sql, New MySqlParameter("@id", id)) > 0
    End Function

End Class
