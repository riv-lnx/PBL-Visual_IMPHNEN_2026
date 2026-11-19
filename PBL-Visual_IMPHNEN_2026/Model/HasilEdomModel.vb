Imports MySql.Data.MySqlClient

''' <summary>
''' Model akses data untuk tabel `hasil_edom` dan `hasil_edom_kompetensi`.
''' Berisi seluruh query SQL dan pemanggilan prosedur terkait hasil evaluasi EDOM,
''' serta fungsi konfirmasi dan pengiriman hasil EDOM oleh admin ke akun dosen.
''' </summary>
Public Class HasilEdomModel

    ''' <summary>Mengambil rekapitulasi hasil EDOM seluruh pengampuan beserta breakdown nilai kompetensi dan status konfirmasi.</summary>
    Public Shared Function GetHasilRekapitulasi(Optional periodeId As Long = 0) As DataTable
        Try
            Dim sql As String =
                "SELECT p.id AS pengampuan_id, p.periode_akademik_id, d.id AS dosen_id, d.nama AS nama_dosen, d.nip, " &
                "       d.jurusan_id, j.nama AS jurusan_nama, d.program_studi_id, ps.nama AS prodi_nama, " &
                "       mk.kode AS kode_mata_kuliah, mk.nama AS mata_kuliah, mk.sks, kl.nama AS kelas, " &
                "       COALESCE((SELECT COUNT(DISTINCT e.mahasiswa_id) FROM evaluasi e WHERE e.pengampuan_id = p.id AND e.status = 'selesai'), 0) AS jumlah_responden, " &
                "       COALESCE((SELECT COUNT(*) FROM mahasiswa m WHERE m.kelas_id = kl.id AND m.status_mahasiswa = 'aktif'), 0) AS jumlah_peserta, " &
                "       COALESCE(ROUND(AVG(ej.nilai), 2), 0.0) AS skor, " &
                "       COALESCE(ROUND(AVG(CASE WHEN k.kode = 'A' THEN ej.nilai END), 2), 0.0) AS skor_pedagogik, " &
                "       COALESCE(ROUND(AVG(CASE WHEN k.kode = 'B' THEN ej.nilai END), 2), 0.0) AS skor_profesional, " &
                "       COALESCE(ROUND(AVG(CASE WHEN k.kode = 'C' THEN ej.nilai END), 2), 0.0) AS skor_kepribadian, " &
                "       COALESCE(ROUND(AVG(CASE WHEN k.kode = 'D' THEN ej.nilai END), 2), 0.0) AS skor_sosial, " &
                "       CASE WHEN h.pengampuan_id IS NOT NULL THEN 1 ELSE 0 END AS is_dikonfirmasi, " &
                "       h.dihitung_pada AS tanggal_konfirmasi " &
                "FROM pengampuan p " &
                "JOIN dosen d ON p.dosen_id = d.id " &
                "LEFT JOIN jurusan j ON d.jurusan_id = j.id " &
                "LEFT JOIN program_studi ps ON d.program_studi_id = ps.id " &
                "JOIN mata_kuliah mk ON p.mata_kuliah_id = mk.id " &
                "JOIN kelas kl ON p.kelas_id = kl.id " &
                "LEFT JOIN hasil_edom h ON h.pengampuan_id = p.id " &
                "LEFT JOIN evaluasi e ON e.pengampuan_id = p.id AND e.status = 'selesai' " &
                "LEFT JOIN evaluasi_jawaban ej ON ej.evaluasi_id = e.id " &
                "LEFT JOIN butir_edom b ON ej.butir_edom_id = b.id " &
                "LEFT JOIN kompetensi_edom k ON b.kompetensi_edom_id = k.id " &
                "WHERE (@pId = 0 OR p.periode_akademik_id = @pId) " &
                "GROUP BY p.id, p.periode_akademik_id, d.id, d.nama, d.nip, d.jurusan_id, j.nama, d.program_studi_id, ps.nama, mk.kode, mk.nama, mk.sks, kl.nama, h.pengampuan_id, h.dihitung_pada " &
                "ORDER BY d.nama ASC, mk.nama ASC;"

            Return DBConnection.ExecuteQuery(sql, New MySqlParameter("@pId", periodeId))
        Catch ex As Exception
            ' Fallback sederhana jika tabel kolom relasi belum diselaraskan
            Dim sqlFallback As String =
                "SELECT p.id AS pengampuan_id, p.periode_akademik_id, d.id AS dosen_id, d.nama AS nama_dosen, d.nip, " &
                "       mk.kode AS kode_mata_kuliah, mk.nama AS mata_kuliah, mk.sks, kl.nama AS kelas, " &
                "       COALESCE((SELECT COUNT(DISTINCT e.mahasiswa_id) FROM evaluasi e WHERE e.pengampuan_id = p.id AND e.status = 'selesai'), 0) AS jumlah_responden, " &
                "       COALESCE((SELECT COUNT(*) FROM mahasiswa m WHERE m.kelas_id = kl.id AND m.status_mahasiswa = 'aktif'), 0) AS jumlah_peserta, " &
                "       COALESCE(ROUND(AVG(ej.nilai), 2), 0.0) AS skor, " &
                "       CASE WHEN h.pengampuan_id IS NOT NULL THEN 1 ELSE 0 END AS is_dikonfirmasi " &
                "FROM pengampuan p " &
                "JOIN dosen d ON p.dosen_id = d.id " &
                "JOIN mata_kuliah mk ON p.mata_kuliah_id = mk.id " &
                "JOIN kelas kl ON p.kelas_id = kl.id " &
                "LEFT JOIN hasil_edom h ON h.pengampuan_id = p.id " &
                "LEFT JOIN evaluasi e ON e.pengampuan_id = p.id AND e.status = 'selesai' " &
                "LEFT JOIN evaluasi_jawaban ej ON ej.evaluasi_id = e.id " &
                "WHERE (@pId = 0 OR p.periode_akademik_id = @pId) " &
                "GROUP BY p.id, p.periode_akademik_id, d.id, d.nama, d.nip, mk.kode, mk.nama, mk.sks, kl.nama, h.pengampuan_id " &
                "ORDER BY d.nama ASC, mk.nama ASC;"
            Return DBConnection.ExecuteQuery(sqlFallback, New MySqlParameter("@pId", periodeId))
        End Try
    End Function

    ''' <summary>
    ''' Mengonfirmasi dan mengirimkan hasil evaluasi sebuah pengampuan ke akun dosen.
    ''' Menghitung dan menyimpan hasil rekapitulasi ke tabel `hasil_edom` dan `hasil_edom_kompetensi`.
    ''' </summary>
    Public Shared Function KonfirmasiDanKirimHasil(pengampuanId As Long) As Boolean
        Try
            ' 1. Simpan rekapitulasi ke tabel hasil_edom
            Dim sqlHasil As String =
                "INSERT INTO hasil_edom (pengampuan_id, jumlah_responden, nilai_rata_rata, kategori, dihitung_pada) " &
                "SELECT p.id, " &
                "       COALESCE((SELECT COUNT(DISTINCT e.mahasiswa_id) FROM evaluasi e WHERE e.pengampuan_id = p.id AND e.status = 'selesai'), 0) AS resp, " &
                "       COALESCE(ROUND(AVG(ej.nilai) * 20, 2), 0.0) AS skor100, " &
                "       CASE " &
                "           WHEN AVG(ej.nilai) >= 4.5 THEN 'Sangat Baik' " &
                "           WHEN AVG(ej.nilai) >= 3.75 THEN 'Baik' " &
                "           WHEN AVG(ej.nilai) >= 3.0 THEN 'Cukup' " &
                "           WHEN AVG(ej.nilai) > 0 THEN 'Kurang' " &
                "           ELSE 'Belum Ada Nilai' " &
                "       END AS predikat, " &
                "       NOW() " &
                "FROM pengampuan p " &
                "LEFT JOIN evaluasi e ON e.pengampuan_id = p.id AND e.status = 'selesai' " &
                "LEFT JOIN evaluasi_jawaban ej ON ej.evaluasi_id = e.id " &
                "WHERE p.id = @pId " &
                "GROUP BY p.id " &
                "ON DUPLICATE KEY UPDATE " &
                "    jumlah_responden = VALUES(jumlah_responden), " &
                "    nilai_rata_rata  = VALUES(nilai_rata_rata), " &
                "    kategori         = VALUES(kategori), " &
                "    dihitung_pada    = VALUES(dihitung_pada);"

            DBConnection.ExecuteNonQuery(sqlHasil, New MySqlParameter("@pId", pengampuanId))

            ' 2. Simpan breakdown per kompetensi ke tabel hasil_edom_kompetensi
            Dim sqlKompetensi As String =
                "INSERT INTO hasil_edom_kompetensi (pengampuan_id, kompetensi_edom_id, skor_rata_rata) " &
                "SELECT p.id, k.id, " &
                "       COALESCE(ROUND(AVG(ej.nilai) * 20, 2), 0.0) AS skor_komp " &
                "FROM pengampuan p " &
                "JOIN periode_akademik pa ON pa.id = p.periode_akademik_id " &
                "JOIN instrumen_edom i ON i.id = pa.instrumen_edom_id " &
                "JOIN kompetensi_edom k ON k.instrumen_edom_id = i.id " &
                "LEFT JOIN butir_edom b ON b.kompetensi_edom_id = k.id " &
                "LEFT JOIN evaluasi e ON e.pengampuan_id = p.id AND e.status = 'selesai' " &
                "LEFT JOIN evaluasi_jawaban ej ON ej.evaluasi_id = e.id AND ej.butir_edom_id = b.id " &
                "WHERE p.id = @pId " &
                "GROUP BY p.id, k.id " &
                "ON DUPLICATE KEY UPDATE " &
                "    skor_rata_rata = VALUES(skor_rata_rata);"

            DBConnection.ExecuteNonQuery(sqlKompetensi, New MySqlParameter("@pId", pengampuanId))

            Return True
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine("Error KonfirmasiDanKirimHasil: " & ex.Message)
            Return False
        End Try
    End Function

    ''' <summary>
    ''' Mengonfirmasi dan mengirimkan seluruh hasil pengampuan dari seorang dosen tertentu ke akun dosen.
    ''' </summary>
    Public Shared Function KonfirmasiDanKirimDosen(dosenId As Long, Optional periodeId As Long = 0) As Boolean
        Try
            Dim sqlList As String = "SELECT id FROM pengampuan WHERE dosen_id = @dId AND (@pId = 0 OR periode_akademik_id = @pId);"
            Dim dt = DBConnection.ExecuteQuery(sqlList, New MySqlParameter("@dId", dosenId), New MySqlParameter("@pId", periodeId))

            For Each row As DataRow In dt.Rows
                Dim pId As Long = Convert.ToInt64(row("id"))
                KonfirmasiDanKirimHasil(pId)
            Next

            Return True
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine("Error KonfirmasiDanKirimDosen: " & ex.Message)
            Return False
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