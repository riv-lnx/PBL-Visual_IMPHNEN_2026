Imports MySql.Data.MySqlClient

''' <summary>
''' Model akses data untuk tabel `hasil_edom` dan `hasil_edom_kompetensi`.
''' Berisi seluruh query SQL dan pemanggilan prosedur terkait hasil evaluasi EDOM.
''' </summary>
Public Class HasilEdomModel

    ''' <summary>Mengambil rekapitulasi hasil EDOM seluruh pengampuan beserta breakdown nilai kompetensi.</summary>
    Public Shared Function GetHasilRekapitulasi(Optional periodeId As Long = 0) As DataTable
        Try
            Dim sql As String =
                "SELECT p.id AS pengampuan_id, p.periode_akademik_id, d.id AS dosen_id, d.nama AS nama_dosen, d.nip, " &
                "       d.jurusan_id, j.nama AS jurusan_nama, d.program_studi_id, ps.nama AS prodi_nama, " &
                "       mk.kode AS kode_mata_kuliah, mk.nama AS mata_kuliah, mk.sks, kl.nama AS kelas, " &
                "       COALESCE((SELECT COUNT(DISTINCT e.mahasiswa_id) FROM evaluasi e WHERE e.pengampuan_id = p.id AND e.status = 'selesai'), 0) AS jumlah_responden, " &
                "       COALESCE(ROUND(AVG(ej.nilai), 2), 0.0) AS skor, " &
                "       COALESCE(ROUND(AVG(CASE WHEN k.kode = 'A' THEN ej.nilai END), 2), 0.0) AS skor_pedagogik, " &
                "       COALESCE(ROUND(AVG(CASE WHEN k.kode = 'B' THEN ej.nilai END), 2), 0.0) AS skor_profesional, " &
                "       COALESCE(ROUND(AVG(CASE WHEN k.kode = 'C' THEN ej.nilai END), 2), 0.0) AS skor_kepribadian, " &
                "       COALESCE(ROUND(AVG(CASE WHEN k.kode = 'D' THEN ej.nilai END), 2), 0.0) AS skor_sosial " &
                "FROM pengampuan p " &
                "JOIN dosen d ON p.dosen_id = d.id " &
                "LEFT JOIN jurusan j ON d.jurusan_id = j.id " &
                "LEFT JOIN program_studi ps ON d.program_studi_id = ps.id " &
                "JOIN mata_kuliah mk ON p.mata_kuliah_id = mk.id " &
                "JOIN kelas kl ON p.kelas_id = kl.id " &
                "LEFT JOIN evaluasi e ON e.pengampuan_id = p.id AND e.status = 'selesai' " &
                "LEFT JOIN evaluasi_jawaban ej ON ej.evaluasi_id = e.id " &
                "LEFT JOIN butir_edom b ON ej.butir_edom_id = b.id " &
                "LEFT JOIN kompetensi_edom k ON b.kompetensi_edom_id = k.id " &
                "WHERE (@pId = 0 OR p.periode_akademik_id = @pId) " &
                "GROUP BY p.id, p.periode_akademik_id, d.id, d.nama, d.nip, d.jurusan_id, j.nama, d.program_studi_id, ps.nama, mk.kode, mk.nama, mk.sks, kl.nama " &
                "ORDER BY d.nama ASC, mk.nama ASC;"

            Return DBConnection.ExecuteQuery(sql, New MySqlParameter("@pId", periodeId))
        Catch ex As Exception
            ' Fallback sederhana jika tabel kolom relasi belum diselaraskan
            Dim sqlFallback As String =
                "SELECT p.id AS pengampuan_id, p.periode_akademik_id, d.id AS dosen_id, d.nama AS nama_dosen, d.nip, " &
                "       mk.kode AS kode_mata_kuliah, mk.nama AS mata_kuliah, mk.sks, kl.nama AS kelas, " &
                "       COALESCE((SELECT COUNT(DISTINCT e.mahasiswa_id) FROM evaluasi e WHERE e.pengampuan_id = p.id AND e.status = 'selesai'), 0) AS jumlah_responden, " &
                "       COALESCE(ROUND(AVG(ej.nilai), 2), 0.0) AS skor " &
                "FROM pengampuan p " &
                "JOIN dosen d ON p.dosen_id = d.id " &
                "JOIN mata_kuliah mk ON p.mata_kuliah_id = mk.id " &
                "JOIN kelas kl ON p.kelas_id = kl.id " &
                "LEFT JOIN evaluasi e ON e.pengampuan_id = p.id AND e.status = 'selesai' " &
                "LEFT JOIN evaluasi_jawaban ej ON ej.evaluasi_id = e.id " &
                "WHERE (@pId = 0 OR p.periode_akademik_id = @pId) " &
                "GROUP BY p.id, p.periode_akademik_id, d.id, d.nama, d.nip, mk.kode, mk.nama, mk.sks, kl.nama " &
                "ORDER BY d.nama ASC, mk.nama ASC;"
            Return DBConnection.ExecuteQuery(sqlFallback, New MySqlParameter("@pId", periodeId))
        End Try
    End Function

    ''' <summary>Menjalankan stored procedure perhitungan rata-rata nilai EDOM.</summary>
    Public Shared Function HitungRataRataEdom(periodeId As Long) As Boolean
        Dim sql As String = "CALL sp_hitung_rata_rata_edom(@pId);"
        Return DBConnection.ExecuteNonQuery(sql, New MySqlParameter("@pId", periodeId)) >= 0
    End Function

    ''' <summary>Mengambil rekapitulasi nilai dosen dari view v_hasil_edom_dosen.</summary>
    Public Shared Function GetHasilDosenView(dosenId As Long, Optional periodeId As Long = 0) As DataTable
        Dim sql As String =
            "SELECT * FROM v_hasil_edom_dosen " &
            "WHERE dosen_id = @dId AND (@pId = 0 OR periode_akademik_id = @pId) " &
            "ORDER BY mata_kuliah ASC, kelas ASC;"
        Return DBConnection.ExecuteQuery(sql,
            New MySqlParameter("@dId", dosenId),
            New MySqlParameter("@pId", periodeId))
    End Function

End Class
