Imports MySql.Data.MySqlClient

''' <summary>
''' Model akses data untuk tabel `pengampuan`.
''' Berisi seluruh query SQL dan operasi langsung ke tabel pengampuan.
''' </summary>
Public Class PengampuanModel

    ''' <summary>Mengambil seluruh baris pengampuan dengan detail relasi lengkap.</summary>
    Public Shared Function GetAll(keyword As String) As DataTable
        Dim sql As String =
            "SELECT p.id, p.periode_akademik_id, pa.tahun_ajaran, pa.semester, " &
            "       p.kelas_id, kl.nama AS nama_kelas, kl.program_studi_id, prodi.nama AS prodi_nama, " &
            "       p.mata_kuliah_id, mk.kode AS matkul_kode, mk.nama AS matkul_nama, mk.sks, " &
            "       p.dosen_id, d.nip AS dosen_nip, d.nama AS dosen_nama, " &
            "       (SELECT COUNT(*) FROM pengampuan sub WHERE sub.periode_akademik_id = p.periode_akademik_id AND sub.kelas_id = p.kelas_id AND sub.mata_kuliah_id = p.mata_kuliah_id) AS jumlah_dosen_team, " &
            "       (SELECT COUNT(*) FROM mahasiswa m WHERE m.kelas_id = p.kelas_id AND m.status_mahasiswa = 'aktif') AS jumlah_peserta, " &
            "       (SELECT COUNT(DISTINCT e.mahasiswa_id) FROM evaluasi e WHERE e.pengampuan_id = p.id AND e.status = 'selesai') AS jumlah_responden " &
            "FROM pengampuan p " &
            "JOIN periode_akademik pa ON p.periode_akademik_id = pa.id " &
            "JOIN kelas kl            ON p.kelas_id = kl.id " &
            "JOIN program_studi prodi ON kl.program_studi_id = prodi.id " &
            "JOIN mata_kuliah mk      ON p.mata_kuliah_id = mk.id " &
            "JOIN dosen d             ON p.dosen_id = d.id " &
            "WHERE (@kw = '' OR mk.nama LIKE @kwLike OR mk.kode LIKE @kwLike OR d.nama LIKE @kwLike OR kl.nama LIKE @kwLike) " &
            "ORDER BY pa.tahun_ajaran DESC, kl.nama ASC, mk.nama ASC;"

        Dim pKw As New MySqlParameter("@kw", keyword.Trim())
        Dim pKwLike As New MySqlParameter("@kwLike", "%" & keyword.Trim() & "%")
        Return DBConnection.ExecuteQuery(sql, pKw, pKwLike)
    End Function

    ''' <summary>Mengambil satu baris pengampuan berdasarkan ID.</summary>
    Public Shared Function GetById(id As Long) As DataTable
        Dim sql As String =
            "SELECT p.id, p.periode_akademik_id, pa.tahun_ajaran, pa.semester, " &
            "       p.kelas_id, kl.nama AS nama_kelas, kl.program_studi_id, prodi.nama AS prodi_nama, " &
            "       p.mata_kuliah_id, mk.kode AS matkul_kode, mk.nama AS matkul_nama, mk.sks, " &
            "       p.dosen_id, d.nip AS dosen_nip, d.nama AS dosen_nama " &
            "FROM pengampuan p " &
            "JOIN periode_akademik pa ON p.periode_akademik_id = pa.id " &
            "JOIN kelas kl            ON p.kelas_id = kl.id " &
            "JOIN program_studi prodi ON kl.program_studi_id = prodi.id " &
            "JOIN mata_kuliah mk      ON p.mata_kuliah_id = mk.id " &
            "JOIN dosen d             ON p.dosen_id = d.id " &
            "WHERE p.id = @id LIMIT 1;"
        Return DBConnection.ExecuteQuery(sql, New MySqlParameter("@id", id))
    End Function

    ''' <summary>Mengambil daftar pengampuan dan statistik respon berbasis rata-rata 4 kompetensi untuk seorang dosen.</summary>
    Public Shared Function GetByDosenId(dosenId As Long, Optional periodeId As Long = 0) As DataTable
        Dim sql As String =
            "SELECT p.id AS pengampuan_id, p.periode_akademik_id, d.id AS dosen_id, d.nama AS nama_dosen, d.nip, " &
            "       mk.kode AS kode_mk, mk.nama AS mata_kuliah, mk.sks, kl.nama AS kelas, " &
            "       COALESCE((SELECT COUNT(*) FROM mahasiswa m WHERE m.kelas_id = kl.id AND m.status_mahasiswa = 'aktif'), 0) AS jumlah_peserta, " &
            "       COALESCE((SELECT COUNT(DISTINCT e.mahasiswa_id) FROM evaluasi e WHERE e.pengampuan_id = p.id AND e.status = 'selesai'), 0) AS jumlah_responden, " &
            "       COALESCE(ROUND(( " &
            "           COALESCE(AVG(CASE WHEN k.kode = 'A' THEN ej.nilai END), 0) + " &
            "           COALESCE(AVG(CASE WHEN k.kode = 'B' THEN ej.nilai END), 0) + " &
            "           COALESCE(AVG(CASE WHEN k.kode = 'C' THEN ej.nilai END), 0) + " &
            "           COALESCE(AVG(CASE WHEN k.kode = 'D' THEN ej.nilai END), 0) " &
            "       ) / NULLIF( " &
            "           (CASE WHEN AVG(CASE WHEN k.kode = 'A' THEN ej.nilai END) IS NOT NULL THEN 1 ELSE 0 END) + " &
            "           (CASE WHEN AVG(CASE WHEN k.kode = 'B' THEN ej.nilai END) IS NOT NULL THEN 1 ELSE 0 END) + " &
            "           (CASE WHEN AVG(CASE WHEN k.kode = 'C' THEN ej.nilai END) IS NOT NULL THEN 1 ELSE 0 END) + " &
            "           (CASE WHEN AVG(CASE WHEN k.kode = 'D' THEN ej.nilai END) IS NOT NULL THEN 1 ELSE 0 END), " &
            "       0), 2), 0.0) AS skor, " &
            "       CASE WHEN h.pengampuan_id IS NOT NULL AND (h.detail_fuzzy IS NULL OR h.detail_fuzzy NOT LIKE '%""terverifikasi"":false%') THEN 1 ELSE 0 END AS is_dikonfirmasi, " &
            "       h.nilai_rata_rata AS nilai_edom_resmi, " &
            "       h.nilai_fuzzy, " &
            "       h.kategori AS predikat_resmi " &
            "FROM pengampuan p " &
            "JOIN dosen d ON p.dosen_id = d.id " &
            "JOIN mata_kuliah mk ON p.mata_kuliah_id = mk.id " &
            "JOIN kelas kl ON p.kelas_id = kl.id " &
            "LEFT JOIN hasil_edom h ON h.pengampuan_id = p.id " &
            "LEFT JOIN evaluasi e ON e.pengampuan_id = p.id AND e.status = 'selesai' " &
            "LEFT JOIN evaluasi_jawaban ej ON ej.evaluasi_id = e.id " &
            "LEFT JOIN butir_edom b ON ej.butir_edom_id = b.id " &
            "LEFT JOIN kompetensi_edom k ON b.kompetensi_edom_id = k.id " &
            "WHERE p.dosen_id = @dosenId AND (@pId = 0 OR p.periode_akademik_id = @pId) " &
            "GROUP BY p.id, p.periode_akademik_id, d.id, d.nama, d.nip, mk.kode, mk.nama, mk.sks, kl.nama, h.pengampuan_id, h.nilai_rata_rata, h.nilai_fuzzy, h.kategori, h.detail_fuzzy " &
            "ORDER BY mk.nama ASC, kl.nama ASC;"
        Return DBConnection.ExecuteQuery(sql,
            New MySqlParameter("@dosenId", dosenId),
            New MySqlParameter("@pId", periodeId))
    End Function

    ''' <summary>Mengambil jumlah total baris pengampuan pada periode tertentu.</summary>
    Public Shared Function GetTotalByPeriode(periodeId As Long) As Integer
        Dim sql As String = "SELECT COUNT(*) FROM pengampuan WHERE (@pId = 0 OR periode_akademik_id = @pId);"
        Dim res = DBConnection.ExecuteScalar(sql, New MySqlParameter("@pId", periodeId))
        If res IsNot Nothing AndAlso Not Convert.IsDBNull(res) Then Return Convert.ToInt32(res)
        Return 0
    End Function

    ''' <summary>Menghitung total kuota evaluasi (jumlah mahasiswa pada kelas-kelas yang diampu).</summary>
    Public Shared Function GetTotalKewajibanEvaluasi(periodeId As Long) As Integer
        Dim sql As String =
            "SELECT COUNT(*) FROM pengampuan p " &
            "JOIN mahasiswa m ON m.kelas_id = p.kelas_id AND m.status_mahasiswa = 'aktif' " &
            "WHERE (@pId = 0 OR p.periode_akademik_id = @pId);"
        Dim res = DBConnection.ExecuteScalar(sql, New MySqlParameter("@pId", periodeId))
        If res IsNot Nothing AndAlso Not Convert.IsDBNull(res) Then Return Convert.ToInt32(res)
        Return 0
    End Function

    ''' <summary>Mengambil data rekapitulasi pengisian evaluasi dari view v_rekap_pengisian untuk periode tertentu.</summary>
    Public Shared Function GetRekapPengisian(Optional periodeId As Long = 0) As DataTable
        If periodeId <= 0 Then Return New DataTable()
        Dim sql As String =
            "SELECT * FROM v_rekap_pengisian " &
            "WHERE periode_akademik_id = @pId " &
            "ORDER BY persen_terisi ASC, nama_dosen ASC;"
        Return DBConnection.ExecuteQuery(sql, New MySqlParameter("@pId", periodeId))
    End Function

    ''' <summary>Memeriksa duplikasi pengampuan dosen pada kelas dan matkul yang sama di periode yang sama.</summary>
    Public Shared Function CheckPengampuanExists(periodeId As Long, matkulId As Long, kelasId As Long,
                                                dosenId As Long, excludeId As Long) As Boolean
        Dim sql As String =
            "SELECT COUNT(*) FROM pengampuan " &
            "WHERE periode_akademik_id = @pId AND mata_kuliah_id = @mkId AND kelas_id = @kId AND dosen_id = @dId " &
            "  AND (@id = 0 OR id <> @id);"
        Dim res = DBConnection.ExecuteScalar(sql,
            New MySqlParameter("@pId", periodeId),
            New MySqlParameter("@mkId", matkulId),
            New MySqlParameter("@kId", kelasId),
            New MySqlParameter("@dId", dosenId),
            New MySqlParameter("@id", excludeId))
        Return Convert.ToInt32(res) > 0
    End Function

    ''' <summary>Menambahkan penugasan pengampuan baru.</summary>
    Public Shared Function Insert(periodeId As Long, matkulId As Long, kelasId As Long, dosenId As Long) As Long
        Dim sql As String =
            "INSERT INTO pengampuan (periode_akademik_id, mata_kuliah_id, kelas_id, dosen_id) " &
            "VALUES (@pId, @mkId, @kId, @dId);"
        Using conn = DBConnection.GetConnection()
            conn.Open()
            Using cmd As New MySqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@pId", periodeId)
                cmd.Parameters.AddWithValue("@mkId", matkulId)
                cmd.Parameters.AddWithValue("@kId", kelasId)
                cmd.Parameters.AddWithValue("@dId", dosenId)
                cmd.ExecuteNonQuery()
                Return cmd.LastInsertedId
            End Using
        End Using
    End Function

    ''' <summary>Memperbarui penugasan pengampuan.</summary>
    Public Shared Function Update(id As Long, periodeId As Long, matkulId As Long, kelasId As Long, dosenId As Long) As Boolean
        Dim sql As String =
            "UPDATE pengampuan SET periode_akademik_id = @pId, mata_kuliah_id = @mkId, " &
            "       kelas_id = @kId, dosen_id = @dId " &
            "WHERE id = @id;"
        Return DBConnection.ExecuteNonQuery(sql,
            New MySqlParameter("@pId", periodeId),
            New MySqlParameter("@mkId", matkulId),
            New MySqlParameter("@kId", kelasId),
            New MySqlParameter("@dId", dosenId),
            New MySqlParameter("@id", id)) > 0
    End Function

    ''' <summary>Menghapus penugasan pengampuan.</summary>
    Public Shared Function Delete(id As Long) As Boolean
        Dim sql As String = "DELETE FROM pengampuan WHERE id = @id;"
        Return DBConnection.ExecuteNonQuery(sql, New MySqlParameter("@id", id)) > 0
    End Function

End Class
