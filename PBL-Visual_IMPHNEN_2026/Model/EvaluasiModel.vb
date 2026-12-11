Imports MySql.Data.MySqlClient

''' <summary>
''' Model akses data untuk tabel `evaluasi`.
''' Berisi seluruh query SQL dan operasi langsung ke tabel evaluasi.
''' </summary>
Public Class EvaluasiModel

    ''' <summary>Mengambil daftar penugasan evaluasi mahasiswa pada periode EDOM yang dibuka.</summary>
    Public Shared Function GetTugasMahasiswa(mahasiswaId As Long) As DataTable
        If mahasiswaId <= 0 Then Return New DataTable()

        Dim sql As String =
            "SELECT m.id AS mahasiswa_id, m.nim, " &
            "       p.id AS pengampuan_id, pa.id AS periode_akademik_id, pa.tahun_ajaran, pa.semester, " &
            "       d.id AS dosen_id, d.nama AS nama_dosen, COALESCE(d.nip, '') AS nip_dosen, " &
            "       mk.kode AS kode_mata_kuliah, mk.nama AS mata_kuliah, COALESCE(mk.sks, 0) AS sks, kl.nama AS kelas, " &
            "       e.id AS evaluasi_id, " &
            "       COALESCE(e.status, 'belum') AS status_pengisian " &
            "FROM mahasiswa m " &
            "JOIN pengampuan p        ON p.kelas_id = m.kelas_id " &
            "JOIN periode_akademik pa ON pa.id = p.periode_akademik_id " &
            "                         AND pa.status = 'aktif' " &
            "                         AND pa.status_edom = 'dibuka' " &
            "                         AND (pa.tanggal_buka_edom IS NULL OR pa.tanggal_buka_edom <= CURDATE()) " &
            "                         AND (pa.tanggal_tutup_edom IS NULL OR pa.tanggal_tutup_edom >= CURDATE()) " &
            "JOIN dosen d             ON d.id = p.dosen_id " &
            "JOIN mata_kuliah mk      ON mk.id = p.mata_kuliah_id " &
            "JOIN kelas kl            ON kl.id = p.kelas_id " &
            "LEFT JOIN evaluasi e     ON e.pengampuan_id = p.id AND e.mahasiswa_id = m.id " &
            "WHERE m.id = @mId AND m.status_mahasiswa = 'aktif' " &
            "ORDER BY mk.nama ASC, d.nama ASC;"

        Return DBConnection.ExecuteQuery(sql, New MySqlParameter("@mId", mahasiswaId))
    End Function

    ''' <summary>Mengambil seluruh masukan/komentar mahasiswa untuk pengampuan yang sudah dipublikasi (tanpa identitas mahasiswa).</summary>
    Public Shared Function GetKomentarByPengampuan(pengampuanId As Long) As DataTable
        If pengampuanId <= 0 Then Return New DataTable()

        Dim sql As String =
            "SELECT e.id, e.komentar, e.dikirim_pada, kl.nama AS kelas, mk.nama AS mata_kuliah, mk.kode AS kode_mata_kuliah " &
            "FROM evaluasi e " &
            "JOIN pengampuan p ON e.pengampuan_id = p.id " &
            "JOIN periode_akademik pa ON pa.id = p.periode_akademik_id " &
            "JOIN kelas kl ON p.kelas_id = kl.id " &
            "JOIN mata_kuliah mk ON p.mata_kuliah_id = mk.id " &
            "WHERE e.pengampuan_id = @pId AND pa.status_edom = 'dipublikasi' AND e.status = 'selesai' AND e.komentar IS NOT NULL AND TRIM(e.komentar) <> '' " &
            "ORDER BY e.dikirim_pada DESC;"
        Return DBConnection.ExecuteQuery(sql, New MySqlParameter("@pId", pengampuanId))
    End Function

    ''' <summary>Mengambil seluruh masukan/komentar mahasiswa untuk seorang dosen (semua kelas/pengampuan).</summary>
    Public Shared Function GetKomentarByDosen(dosenId As Long, Optional periodeId As Long = 0) As DataTable
        Dim sql As String =
            "SELECT e.id, e.komentar, e.dikirim_pada, kl.nama AS kelas, mk.nama AS mata_kuliah, mk.kode AS kode_mata_kuliah " &
            "FROM evaluasi e " &
            "JOIN pengampuan p ON e.pengampuan_id = p.id " &
            "JOIN kelas kl ON p.kelas_id = kl.id " &
            "JOIN mata_kuliah mk ON p.mata_kuliah_id = mk.id " &
            "WHERE p.dosen_id = @dId AND (@pId = 0 OR p.periode_akademik_id = @pId) " &
            "  AND e.status = 'selesai' AND e.komentar IS NOT NULL AND TRIM(e.komentar) <> '' " &
            "ORDER BY e.dikirim_pada DESC;"
        Return DBConnection.ExecuteQuery(sql, New MySqlParameter("@dId", dosenId), New MySqlParameter("@pId", periodeId))
    End Function

    ''' <summary>Mengambil satu evaluasi berdasarkan pengampuan dan mahasiswa.</summary>
    Public Shared Function GetByPengampuanAndMahasiswa(pengampuanId As Long, mahasiswaId As Long) As DataTable
        Dim sql As String =
            "SELECT id, pengampuan_id, mahasiswa_id, status, komentar, dikirim_pada " &
            "FROM evaluasi WHERE pengampuan_id = @pId AND mahasiswa_id = @mId LIMIT 1;"
        Return DBConnection.ExecuteQuery(sql,
            New MySqlParameter("@pId", pengampuanId),
            New MySqlParameter("@mId", mahasiswaId))
    End Function

    ''' <summary>Mengambil komentar evaluasi yang telah disimpan.</summary>
    Public Shared Function GetKomentar(pengampuanId As Long, mahasiswaId As Long) As String
        Dim sql As String =
            "SELECT komentar FROM evaluasi WHERE pengampuan_id = @pId AND mahasiswa_id = @mId LIMIT 1;"
        Dim res = DBConnection.ExecuteScalar(sql,
            New MySqlParameter("@pId", pengampuanId),
            New MySqlParameter("@mId", mahasiswaId))
        If res IsNot Nothing AndAlso Not Convert.IsDBNull(res) Then Return res.ToString()
        Return ""
    End Function

    ''' <summary>Mengambil status pengisian evaluasi ('belum', 'draft', atau 'selesai').</summary>
    Public Shared Function GetStatus(pengampuanId As Long, mahasiswaId As Long) As String
        Dim sql As String =
            "SELECT status FROM evaluasi WHERE pengampuan_id = @pId AND mahasiswa_id = @mId LIMIT 1;"
        Dim res = DBConnection.ExecuteScalar(sql,
            New MySqlParameter("@pId", pengampuanId),
            New MySqlParameter("@mId", mahasiswaId))
        If res IsNot Nothing AndAlso Not Convert.IsDBNull(res) Then Return res.ToString().ToLower()
        Return "belum"
    End Function

    ''' <summary>Mengambil jumlah total evaluasi yang telah selesai dikirim pada suatu periode.</summary>
    Public Shared Function GetTotalSelesaiByPeriode(periodeId As Long) As Integer
        Dim sql As String =
            "SELECT COUNT(*) FROM evaluasi e " &
            "JOIN pengampuan p ON e.pengampuan_id = p.id " &
            "WHERE e.status = 'selesai' AND (@pId = 0 OR p.periode_akademik_id = @pId);"
        Dim res = DBConnection.ExecuteScalar(sql, New MySqlParameter("@pId", periodeId))
        If res IsNot Nothing AndAlso Not Convert.IsDBNull(res) Then Return Convert.ToInt32(res)
        Return 0
    End Function

    ''' <summary>Mengambil jumlah total evaluasi yang berstatus draft pada suatu periode.</summary>
    Public Shared Function GetTotalDraftByPeriode(periodeId As Long) As Integer
        Dim sql As String =
            "SELECT COUNT(*) FROM evaluasi e " &
            "JOIN pengampuan p ON e.pengampuan_id = p.id " &
            "WHERE e.status = 'draft' AND (@pId = 0 OR p.periode_akademik_id = @pId);"
        Dim res = DBConnection.ExecuteScalar(sql, New MySqlParameter("@pId", periodeId))
        If res IsNot Nothing AndAlso Not Convert.IsDBNull(res) Then Return Convert.ToInt32(res)
        Return 0
    End Function

    ''' <summary>Mengambil riwayat evaluasi yang telah diselesaikan oleh seorang mahasiswa.</summary>
    Public Shared Function GetRiwayatByMahasiswa(mahasiswaId As Long) As DataTable
        Dim sql As String =
            "SELECT pa.tahun_ajaran, pa.semester, d.nama AS nama_dosen, mk.nama AS mata_kuliah, " &
            "       kl.nama AS kelas, e.dikirim_pada " &
            "FROM evaluasi e " &
            "JOIN pengampuan p        ON e.pengampuan_id = p.id " &
            "JOIN periode_akademik pa ON p.periode_akademik_id = pa.id " &
            "JOIN dosen d             ON p.dosen_id = d.id " &
            "JOIN mata_kuliah mk      ON p.mata_kuliah_id = mk.id " &
            "JOIN kelas kl            ON p.kelas_id = kl.id " &
            "WHERE e.mahasiswa_id = @mId AND e.status = 'selesai' " &
            "ORDER BY e.dikirim_pada DESC;"
        Return DBConnection.ExecuteQuery(sql, New MySqlParameter("@mId", mahasiswaId))
    End Function

    ''' <summary>Menyimpan atau memperbarui draft evaluasi.</summary>
    Public Shared Function InsertOrUpdateDraft(pengampuanId As Long, mahasiswaId As Long, komentar As String) As Long
        Dim sqlCek As String = "SELECT id, status FROM evaluasi WHERE pengampuan_id = @pId AND mahasiswa_id = @mId LIMIT 1;"
        Using conn = DBConnection.GetConnection()
            conn.Open()
            Dim existingId As Long = 0
            Dim st As String = ""
            Using cmdCek As New MySqlCommand(sqlCek, conn)
                cmdCek.Parameters.AddWithValue("@pId", pengampuanId)
                cmdCek.Parameters.AddWithValue("@mId", mahasiswaId)
                Using reader = cmdCek.ExecuteReader()
                    If reader.Read() Then
                        existingId = Convert.ToInt64(reader("id"))
                        st = reader("status").ToString()
                    End If
                End Using
            End Using

            If existingId > 0 Then
                If st = "selesai" Then
                    Throw New InvalidOperationException("Evaluasi ini sudah dikirim dan tidak dapat diubah.")
                End If
                Dim sqlUpd As String = "UPDATE evaluasi SET komentar = @k, updated_at = NOW() WHERE id = @id;"
                Using cmdUpd As New MySqlCommand(sqlUpd, conn)
                    cmdUpd.Parameters.AddWithValue("@k", If(String.IsNullOrWhiteSpace(komentar), DBNull.Value, CObj(komentar.Trim())))
                    cmdUpd.Parameters.AddWithValue("@id", existingId)
                    cmdUpd.ExecuteNonQuery()
                    Return existingId
                End Using
            Else
                Dim sqlIns As String =
                    "INSERT INTO evaluasi (pengampuan_id, mahasiswa_id, status, komentar) " &
                    "VALUES (@pId, @mId, 'draft', @k);"
                Using cmdIns As New MySqlCommand(sqlIns, conn)
                    cmdIns.Parameters.AddWithValue("@pId", pengampuanId)
                    cmdIns.Parameters.AddWithValue("@mId", mahasiswaId)
                    cmdIns.Parameters.AddWithValue("@k", If(String.IsNullOrWhiteSpace(komentar), DBNull.Value, CObj(komentar.Trim())))
                    cmdIns.ExecuteNonQuery()
                    Return cmdIns.LastInsertedId
                End Using
            End If
        End Using
    End Function

    ''' <summary>Menyelesaikan evaluasi (status menjadi 'selesai').</summary>
    Public Shared Function KirimEvaluasi(evaluasiId As Long, komentar As String) As Boolean
        Dim sql As String =
            "UPDATE evaluasi SET status = 'selesai', " &
            "       komentar = @k, " &
            "       dikirim_pada = NOW() " &
            "WHERE id = @id;"
        Return DBConnection.ExecuteNonQuery(sql,
            New MySqlParameter("@k", If(String.IsNullOrWhiteSpace(komentar), DBNull.Value, CObj(komentar.Trim()))),
            New MySqlParameter("@id", evaluasiId)) > 0
    End Function

End Class
