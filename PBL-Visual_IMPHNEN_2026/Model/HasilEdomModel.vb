Imports MySql.Data.MySqlClient

''' <summary>
''' Model akses data untuk tabel `hasil_edom` dan `hasil_edom_kompetensi`.
''' Berisi seluruh query SQL dan pemanggilan prosedur terkait hasil evaluasi EDOM.
''' </summary>
Public Class HasilEdomModel

    ''' <summary>Mengambil rekapitulasi hasil EDOM seluruh pengampuan.</summary>
    Public Shared Function GetHasilRekapitulasi(Optional periodeId As Long = 0) As DataTable
        Dim sql As String =
            "SELECT p.id AS pengampuan_id, d.id AS dosen_id, d.nama AS nama_dosen, d.nip, " &
            "       mk.nama AS mata_kuliah, kl.nama AS kelas, " &
            "       COALESCE((SELECT COUNT(DISTINCT e.mahasiswa_id) FROM evaluasi e WHERE e.pengampuan_id = p.id AND e.status = 'selesai'), 0) AS jumlah_responden, " &
            "       COALESCE(ROUND(AVG(ej.nilai), 2), 0.0) AS skor " &
            "FROM pengampuan p " &
            "JOIN dosen d ON p.dosen_id = d.id " &
            "JOIN mata_kuliah mk ON p.mata_kuliah_id = mk.id " &
            "JOIN kelas kl ON p.kelas_id = kl.id " &
            "LEFT JOIN evaluasi e ON e.pengampuan_id = p.id AND e.status = 'selesai' " &
            "LEFT JOIN evaluasi_jawaban ej ON ej.evaluasi_id = e.id " &
            "WHERE (@pId = 0 OR p.periode_akademik_id = @pId) " &
            "GROUP BY p.id, d.id, d.nama, d.nip, mk.nama, kl.nama " &
            "ORDER BY skor DESC, d.nama ASC;"

        Return DBConnection.ExecuteQuery(sql, New MySqlParameter("@pId", periodeId))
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
