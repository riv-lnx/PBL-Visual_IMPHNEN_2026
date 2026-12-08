Imports MySql.Data.MySqlClient

''' <summary>
''' Model akses data untuk tabel `hasil_edom` dan `hasil_edom_kompetensi`.
''' Berisi query SQL, penyimpanan nilai rata-rata kompetensi, integrasi hasil Fuzzy Logic Python,
''' serta konfirmasi ke akun dosen.
''' </summary>
Public Class HasilEdomModel

    ''' <summary>
    ''' Menghitung statistik penyelesaian EDOM untuk kartu ringkasan Admin.
    ''' Pengampuan selesai bila jumlah responden unik sama dengan jumlah mahasiswa aktif di kelas.
    ''' </summary>
    Public Shared Function GetCompletionStats(Optional periodeId As Long = 0) As Dictionary(Of String, Integer)
        Dim stats As New Dictionary(Of String, Integer) From {
            {"total_dosen", 0},
            {"dosen_selesai", 0},
            {"total_mahasiswa", 0},
            {"mahasiswa_selesai", 0},
            {"total_kelas", 0},
            {"kelas_selesai", 0},
            {"total_pengampuan", 0},
            {"pengampuan_selesai", 0}
        }

        If periodeId <= 0 Then periodeId = PeriodeAkademikModel.GetActivePeriodeId()
        If periodeId <= 0 Then Return stats

        Try
            Dim sql As String =
                "SELECT " &
                "  (SELECT COUNT(DISTINCT p.dosen_id) FROM pengampuan p WHERE p.periode_akademik_id=@pId) AS total_dosen, " &
                "  (SELECT COUNT(*) FROM dosen d WHERE d.id IN (" &
                "    SELECT p.dosen_id FROM pengampuan p WHERE p.periode_akademik_id=@pId" &
                "  ) AND NOT EXISTS (" &
                "    SELECT 1 FROM pengampuan px " &
                "    JOIN kelas kx ON kx.id=px.kelas_id " &
                "    WHERE px.dosen_id=d.id AND px.periode_akademik_id=@pId " &
                "      AND (SELECT COUNT(DISTINCT e.mahasiswa_id) FROM evaluasi e " &
                "           JOIN mahasiswa mx ON mx.id=e.mahasiswa_id AND mx.status_mahasiswa='aktif' " &
                "           WHERE e.pengampuan_id=px.id AND e.status='selesai') < " &
                "      (SELECT COUNT(*) FROM mahasiswa mx2 WHERE mx2.kelas_id=kx.id AND mx2.status_mahasiswa='aktif')" &
                "  )) AS dosen_selesai, " &
                "  (SELECT COUNT(*) FROM mahasiswa m " &
                "   WHERE m.status_mahasiswa='aktif' AND m.kelas_id IN (" &
                "     SELECT DISTINCT p.kelas_id FROM pengampuan p WHERE p.periode_akademik_id=@pId)) AS total_mahasiswa, " &
                "  (SELECT COUNT(*) FROM mahasiswa m " &
                "   WHERE m.status_mahasiswa='aktif' AND m.kelas_id IN (" &
                "     SELECT DISTINCT p.kelas_id FROM pengampuan p WHERE p.periode_akademik_id=@pId) " &
                "   AND NOT EXISTS (" &
                "     SELECT 1 FROM pengampuan px " &
                "     WHERE px.periode_akademik_id=@pId AND px.kelas_id=m.kelas_id " &
                "       AND NOT EXISTS (SELECT 1 FROM evaluasi ex " &
                "                       WHERE ex.pengampuan_id=px.id AND ex.mahasiswa_id=m.id AND ex.status='selesai'))" &
                "  ) AS mahasiswa_selesai, " &
                "  (SELECT COUNT(DISTINCT p.kelas_id) FROM pengampuan p WHERE p.periode_akademik_id=@pId) AS total_kelas, " &
                "  (SELECT COUNT(*) FROM kelas kl WHERE kl.id IN (" &
                "    SELECT DISTINCT p.kelas_id FROM pengampuan p WHERE p.periode_akademik_id=@pId" &
                "  ) AND NOT EXISTS (" &
                "    SELECT 1 FROM pengampuan px WHERE px.kelas_id=kl.id AND px.periode_akademik_id=@pId " &
                "      AND (SELECT COUNT(DISTINCT ex.mahasiswa_id) FROM evaluasi ex " &
                "           JOIN mahasiswa mx ON mx.id=ex.mahasiswa_id AND mx.status_mahasiswa='aktif' " &
                "           WHERE ex.pengampuan_id=px.id AND ex.status='selesai') < " &
                "      (SELECT COUNT(*) FROM mahasiswa mx2 WHERE mx2.kelas_id=kl.id AND mx2.status_mahasiswa='aktif')" &
                "  )) AS kelas_selesai, " &
                "  (SELECT COUNT(*) FROM pengampuan p WHERE p.periode_akademik_id=@pId) AS total_pengampuan, " &
                "  (SELECT COUNT(*) FROM pengampuan px " &
                "   WHERE px.periode_akademik_id=@pId " &
                "     AND (SELECT COUNT(DISTINCT ex.mahasiswa_id) FROM evaluasi ex " &
                "          JOIN mahasiswa mx ON mx.id=ex.mahasiswa_id AND mx.status_mahasiswa='aktif' " &
                "          WHERE ex.pengampuan_id=px.id AND ex.status='selesai') >= " &
                "     (SELECT COUNT(*) FROM mahasiswa mx2 WHERE mx2.kelas_id=px.kelas_id AND mx2.status_mahasiswa='aktif')" &
                "  ) AS pengampuan_selesai;"

            Dim dt = DBConnection.ExecuteQuery(sql, New MySqlParameter("@pId", periodeId))
            If dt.Rows.Count > 0 Then
                stats("total_dosen") = Convert.ToInt32(dt.Rows(0)("total_dosen"))
                stats("dosen_selesai") = Convert.ToInt32(dt.Rows(0)("dosen_selesai"))
                stats("total_mahasiswa") = Convert.ToInt32(dt.Rows(0)("total_mahasiswa"))
                stats("mahasiswa_selesai") = Convert.ToInt32(dt.Rows(0)("mahasiswa_selesai"))
                stats("total_kelas") = Convert.ToInt32(dt.Rows(0)("total_kelas"))
                stats("kelas_selesai") = Convert.ToInt32(dt.Rows(0)("kelas_selesai"))
                stats("total_pengampuan") = Convert.ToInt32(dt.Rows(0)("total_pengampuan"))
                stats("pengampuan_selesai") = Convert.ToInt32(dt.Rows(0)("pengampuan_selesai"))
            End If
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine("Error GetCompletionStats: " & ex.Message)
        End Try

        Return stats
    End Function

    ''' <summary>
    ''' Mengambil rekapitulasi EDOM beserta rata-rata kompetensi dan hasil fuzzy akhir yang tersimpan.
    ''' </summary>
    Public Shared Function GetHasilRekapitulasi(Optional periodeId As Long = 0) As DataTable
        Try
            Dim sql As String =
                "SELECT p.id AS pengampuan_id, p.periode_akademik_id, d.id AS dosen_id, d.nama AS nama_dosen, d.nip, " &
                "       d.jurusan_id, j.nama AS jurusan_nama, d.program_studi_id, ps.nama AS prodi_nama, " &
                "       mk.kode AS kode_mata_kuliah, mk.nama AS mata_kuliah, mk.sks, kl.nama AS kelas, " &
                "       COALESCE((SELECT COUNT(DISTINCT e.mahasiswa_id) FROM evaluasi e " &
                "                 JOIN mahasiswa m ON m.id = e.mahasiswa_id AND m.status_mahasiswa = 'aktif' " &
                "                 WHERE e.pengampuan_id = p.id AND e.status = 'selesai'), 0) AS jumlah_responden, " &
                "       COALESCE((SELECT COUNT(*) FROM mahasiswa m WHERE m.kelas_id = kl.id AND m.status_mahasiswa = 'aktif'), 0) AS jumlah_peserta, " &
                "       COALESCE(ROUND(( " &
                "           COALESCE(hk.skor_pedagogik, 0) + " &
                "           COALESCE(hk.skor_profesional, 0) + " &
                "           COALESCE(hk.skor_kepribadian, 0) + " &
                "           COALESCE(hk.skor_sosial, 0) " &
                "       ) / NULLIF( " &
                "           (CASE WHEN hk.skor_pedagogik IS NOT NULL THEN 1 ELSE 0 END) + " &
                "           (CASE WHEN hk.skor_profesional IS NOT NULL THEN 1 ELSE 0 END) + " &
                "           (CASE WHEN hk.skor_kepribadian IS NOT NULL THEN 1 ELSE 0 END) + " &
                "           (CASE WHEN hk.skor_sosial IS NOT NULL THEN 1 ELSE 0 END), " &
                "       0), 2), 0.0) AS skor, " &
                "       COALESCE(ROUND(hk.skor_pedagogik, 2), 0.0) AS skor_pedagogik, " &
                "       COALESCE(ROUND(hk.skor_profesional, 2), 0.0) AS skor_profesional, " &
                "       COALESCE(ROUND(hk.skor_kepribadian, 2), 0.0) AS skor_kepribadian, " &
                "       COALESCE(ROUND(hk.skor_sosial, 2), 0.0) AS skor_sosial, " &
                "       h.nilai_fuzzy, " &
                "       h.kategori AS kategori_fuzzy, " &
                "       h.detail_fuzzy, " &
                "       hk.skor_pedagogik AS fuzzy_pedagogik, " &
                "       hk.skor_profesional AS fuzzy_profesional, " &
                "       hk.skor_kepribadian AS fuzzy_kepribadian, " &
                "       hk.skor_sosial AS fuzzy_sosial, " &
                "       CASE WHEN h.pengampuan_id IS NOT NULL AND (h.detail_fuzzy IS NULL OR " &
                "            COALESCE(JSON_UNQUOTE(JSON_EXTRACT(h.detail_fuzzy, '$.terverifikasi')), 'true') <> 'false') " &
                "            THEN 1 ELSE 0 END AS is_dikonfirmasi, " &
                "       h.dihitung_pada AS tanggal_konfirmasi " &
                "FROM pengampuan p " &
                "JOIN dosen d ON p.dosen_id = d.id " &
                "LEFT JOIN jurusan j ON d.jurusan_id = j.id " &
                "LEFT JOIN program_studi ps ON d.program_studi_id = ps.id " &
                "JOIN mata_kuliah mk ON p.mata_kuliah_id = mk.id " &
                "JOIN kelas kl ON p.kelas_id = kl.id " &
                "LEFT JOIN hasil_edom h ON h.pengampuan_id = p.id " &
                "LEFT JOIN ( " &
                "    SELECT hk.pengampuan_id, " &
                "           MAX(CASE WHEN kk.kode = 'A' THEN hk.skor_rata_rata END) AS skor_pedagogik, " &
                "           MAX(CASE WHEN kk.kode = 'B' THEN hk.skor_rata_rata END) AS skor_profesional, " &
                "           MAX(CASE WHEN kk.kode = 'C' THEN hk.skor_rata_rata END) AS skor_kepribadian, " &
                "           MAX(CASE WHEN kk.kode = 'D' THEN hk.skor_rata_rata END) AS skor_sosial " &
                "    FROM hasil_edom_kompetensi hk " &
                "    JOIN kompetensi_edom kk ON kk.id = hk.kompetensi_edom_id " &
                "    GROUP BY hk.pengampuan_id " &
                ") hk ON hk.pengampuan_id = p.id " &
                "WHERE (@pId = 0 OR p.periode_akademik_id = @pId) " &
                "ORDER BY d.nama ASC, mk.nama ASC;"

            Return DBConnection.ExecuteQuery(sql, New MySqlParameter("@pId", periodeId))
        Catch ex As Exception
            Dim sqlFallback As String =
                "SELECT p.id AS pengampuan_id, p.periode_akademik_id, d.id AS dosen_id, d.nama AS nama_dosen, d.nip, " &
                "       mk.kode AS kode_mata_kuliah, mk.nama AS mata_kuliah, mk.sks, kl.nama AS kelas, " &
                "       COALESCE((SELECT COUNT(DISTINCT e.mahasiswa_id) FROM evaluasi e " &
                "                 JOIN mahasiswa m ON m.id = e.mahasiswa_id AND m.status_mahasiswa = 'aktif' " &
                "                 WHERE e.pengampuan_id = p.id AND e.status = 'selesai'), 0) AS jumlah_responden, " &
                "       COALESCE((SELECT COUNT(*) FROM mahasiswa m WHERE m.kelas_id = kl.id AND m.status_mahasiswa = 'aktif'), 0) AS jumlah_peserta, " &
                "       COALESCE(ROUND(( " &
                "           COALESCE(hk.skor_pedagogik, 0) + " &
                "           COALESCE(hk.skor_profesional, 0) + " &
                "           COALESCE(hk.skor_kepribadian, 0) + " &
                "           COALESCE(hk.skor_sosial, 0) " &
                "       ) / NULLIF( " &
                "           (CASE WHEN hk.skor_pedagogik IS NOT NULL THEN 1 ELSE 0 END) + " &
                "           (CASE WHEN hk.skor_profesional IS NOT NULL THEN 1 ELSE 0 END) + " &
                "           (CASE WHEN hk.skor_kepribadian IS NOT NULL THEN 1 ELSE 0 END) + " &
                "           (CASE WHEN hk.skor_sosial IS NOT NULL THEN 1 ELSE 0 END), " &
                "       0), 2), 0.0) AS skor, " &
                "       COALESCE(ROUND(hk.skor_pedagogik, 2), 0.0) AS skor_pedagogik, " &
                "       COALESCE(ROUND(hk.skor_profesional, 2), 0.0) AS skor_profesional, " &
                "       COALESCE(ROUND(hk.skor_kepribadian, 2), 0.0) AS skor_kepribadian, " &
                "       COALESCE(ROUND(hk.skor_sosial, 2), 0.0) AS skor_sosial, " &
                "       hk.skor_pedagogik AS fuzzy_pedagogik, " &
                "       hk.skor_profesional AS fuzzy_profesional, " &
                "       hk.skor_kepribadian AS fuzzy_kepribadian, " &
                "       hk.skor_sosial AS fuzzy_sosial, " &
                "       h.nilai_fuzzy, h.kategori AS kategori_fuzzy, h.detail_fuzzy, " &
                "       CASE WHEN h.pengampuan_id IS NOT NULL AND (h.detail_fuzzy IS NULL OR " &
                "            COALESCE(JSON_UNQUOTE(JSON_EXTRACT(h.detail_fuzzy, '$.terverifikasi')), 'true') <> 'false') " &
                "            THEN 1 ELSE 0 END AS is_dikonfirmasi " &
                "FROM pengampuan p " &
                "JOIN dosen d ON p.dosen_id = d.id " &
                "JOIN mata_kuliah mk ON p.mata_kuliah_id = mk.id " &
                "JOIN kelas kl ON p.kelas_id = kl.id " &
                "LEFT JOIN hasil_edom h ON h.pengampuan_id = p.id " &
                "LEFT JOIN ( " &
                "    SELECT hk.pengampuan_id, " &
                "           MAX(CASE WHEN kk.kode = 'A' THEN hk.skor_rata_rata END) AS skor_pedagogik, " &
                "           MAX(CASE WHEN kk.kode = 'B' THEN hk.skor_rata_rata END) AS skor_profesional, " &
                "           MAX(CASE WHEN kk.kode = 'C' THEN hk.skor_rata_rata END) AS skor_kepribadian, " &
                "           MAX(CASE WHEN kk.kode = 'D' THEN hk.skor_rata_rata END) AS skor_sosial " &
                "    FROM hasil_edom_kompetensi hk " &
                "    JOIN kompetensi_edom kk ON kk.id = hk.kompetensi_edom_id " &
                "    GROUP BY hk.pengampuan_id " &
                ") hk ON hk.pengampuan_id = p.id " &
                "WHERE (@pId = 0 OR p.periode_akademik_id = @pId) " &
                "ORDER BY d.nama ASC, mk.nama ASC;"
            Return DBConnection.ExecuteQuery(sqlFallback, New MySqlParameter("@pId", periodeId))
        End Try
    End Function

    ''' <summary>
    ''' Menghitung nilai setiap mahasiswa per kompetensi, merata-ratakannya, dan menyimpan hasil skala 20-100.
    ''' </summary>
    Public Shared Function HitungDanSimpanRataRataKompetensi(pengampuanId As Long, Optional ByRef errorMsg As String = "") As Boolean
        errorMsg = ""
        If pengampuanId <= 0 Then
            errorMsg = "ID pengampuan tidak valid."
            Return False
        End If

        Try
            Dim sql As String =
                "SELECT nilai_mahasiswa.kompetensi_edom_id, " &
                "       ROUND(AVG(nilai_mahasiswa.nilai_mahasiswa), 2) AS skor_rata_rata " &
                "FROM ( " &
                "    SELECT e.id AS evaluasi_id, e.mahasiswa_id, e.pengampuan_id, b.kompetensi_edom_id, " &
                "           (SUM(COALESCE(ej.nilai, 0)) / " &
                "               ((SELECT COUNT(*) FROM butir_edom b2 " &
                "                 WHERE b2.kompetensi_edom_id = b.kompetensi_edom_id) * 5.0)) * 100 AS nilai_mahasiswa " &
                "    FROM evaluasi e " &
                "    JOIN mahasiswa m ON m.id = e.mahasiswa_id AND m.status_mahasiswa = 'aktif' " &
                "    JOIN pengampuan p ON p.id = e.pengampuan_id " &
                "    JOIN periode_akademik pa ON pa.id = p.periode_akademik_id " &
                "    JOIN kompetensi_edom k ON k.instrumen_edom_id = pa.instrumen_edom_id " &
                "    JOIN butir_edom b ON b.kompetensi_edom_id = k.id " &
                "    LEFT JOIN evaluasi_jawaban ej ON ej.evaluasi_id = e.id AND ej.butir_edom_id = b.id " &
                "    WHERE e.pengampuan_id = @pId AND e.status = 'selesai' " &
                "    GROUP BY e.id, e.mahasiswa_id, e.pengampuan_id, b.kompetensi_edom_id " &
                ") nilai_mahasiswa " &
                "GROUP BY nilai_mahasiswa.kompetensi_edom_id;"

            Dim dt = DBConnection.ExecuteQuery(sql, New MySqlParameter("@pId", pengampuanId))
            If dt.Rows.Count = 0 Then
                errorMsg = "Tidak ditemukan evaluasi selesai dari mahasiswa aktif untuk pengampuan ini."
                Return False
            End If

            ' Ensure the parent row exists because hasil_edom_kompetensi references it.
            Dim sqlEnsureHasil As String =
                "INSERT INTO hasil_edom (pengampuan_id, detail_fuzzy) " &
                "VALUES (@pId, @detail) " &
                "ON DUPLICATE KEY UPDATE pengampuan_id = VALUES(pengampuan_id);"
            DBConnection.ExecuteNonQuery(sqlEnsureHasil,
                New MySqlParameter("@pId", pengampuanId),
                New MySqlParameter("@detail", "{""terverifikasi"":false}"))

            Dim sqlUpsert As String =
                "INSERT INTO hasil_edom_kompetensi " &
                "    (pengampuan_id, kompetensi_edom_id, skor_rata_rata, skor_fuzzy) " &
                "VALUES (@pId, @kompetensiId, @skorRataRata, 0) " &
                "ON DUPLICATE KEY UPDATE " &
                "    skor_rata_rata = VALUES(skor_rata_rata), " &
                "    skor_fuzzy = 0;"

            For Each row As DataRow In dt.Rows
                DBConnection.ExecuteNonQuery(sqlUpsert,
                    New MySqlParameter("@pId", pengampuanId),
                    New MySqlParameter("@kompetensiId", Convert.ToInt64(row("kompetensi_edom_id"))),
                    New MySqlParameter("@skorRataRata", Convert.ToDecimal(row("skor_rata_rata"))))
            Next

            Return True
        Catch ex As Exception
            errorMsg = "Gagal menghitung atau menyimpan rata-rata kompetensi: " & ex.Message
            System.Diagnostics.Debug.WriteLine("Error HitungDanSimpanRataRataKompetensi: " & ex.ToString())
            Return False
        End Try
    End Function

    ''' <summary>
    ''' Menghitung skor Fuzzy Logic Python untuk pengampuan dan menyimpannya dengan status belum diverifikasi Admin.
    ''' </summary>
    Public Shared Function HitungFuzzyOtomatis(pengampuanId As Long, Optional ByRef errorMsg As String = "") As Boolean
        Dim jumlahSukses As Integer = 0
        Return KonfirmasiDanKirimBatch(New List(Of Long) From {pengampuanId}, jumlahSukses, errorMsg, setTerverifikasi:=False)
    End Function

    ''' <summary>
    ''' Mengonfirmasi, menghitung skor Fuzzy Logic Python (FuzzyLengkap.py), dan mengirimkan
    ''' hasil evaluasi sebuah pengampuan ke akun dosen.
    ''' </summary>
    Public Shared Function KonfirmasiDanKirimHasil(pengampuanId As Long, Optional ByRef errorMsg As String = "") As Boolean
        Dim jumlahSukses As Integer = 0
        Return KonfirmasiDanKirimBatch(New List(Of Long) From {pengampuanId}, jumlahSukses, errorMsg, setTerverifikasi:=True)
    End Function

    ''' <summary>
    ''' Menghitung skor Fuzzy Logic Python secara batch (1 proses Python) dan menyimpan hasil ke
    ''' tabel `hasil_edom` (`nilai_rata_rata`, `nilai_fuzzy`, `kategori`, `detail_fuzzy`) serta
    ''' `hasil_edom_kompetensi` (`skor_rata_rata`, `skor_fuzzy`).
    ''' </summary>
    Public Shared Function KonfirmasiDanKirimBatch(pengampuanIds As List(Of Long),
                                                   Optional ByRef jumlahSukses As Integer = 0,
                                                   Optional ByRef errorMsg As String = "",
                                                   Optional setTerverifikasi As Boolean = True) As Boolean
        jumlahSukses = 0
        errorMsg = ""

        If pengampuanIds Is Nothing OrElse pengampuanIds.Count = 0 Then
            errorMsg = "Tidak ada data pengampuan yang diproses."
            Return False
        End If

        Dim distinctIds = pengampuanIds.Where(Function(id) id > 0).Distinct().ToList()
        If distinctIds.Count = 0 Then
            errorMsg = "Daftar ID pengampuan tidak valid."
            Return False
        End If

        Try
            ' 1. Ambil rata-rata mentah 4 kompetensi per pengampuan
            Dim idCsv As String = String.Join(",", distinctIds)
            Dim sqlRaw As String =
                "SELECT p.id AS pengampuan_id, " &
                "       COALESCE(pa.instrumen_edom_id, @fallbackInstId) AS instrumen_id, " &
                "       COALESCE((SELECT COUNT(DISTINCT e2.mahasiswa_id) FROM evaluasi e2 WHERE e2.pengampuan_id = p.id AND e2.status = 'selesai'), 0) AS resp, " &
                "       AVG(CASE WHEN k.kode = 'A' THEN ej.nilai END) AS avg_a, " &
                "       AVG(CASE WHEN k.kode = 'B' THEN ej.nilai END) AS avg_b, " &
                "       AVG(CASE WHEN k.kode = 'C' THEN ej.nilai END) AS avg_c, " &
                "       AVG(CASE WHEN k.kode = 'D' THEN ej.nilai END) AS avg_d " &
                "FROM pengampuan p " &
                "JOIN periode_akademik pa ON pa.id = p.periode_akademik_id " &
                "LEFT JOIN evaluasi e ON e.pengampuan_id = p.id AND e.status = 'selesai' " &
                "LEFT JOIN evaluasi_jawaban ej ON ej.evaluasi_id = e.id " &
                "LEFT JOIN butir_edom b ON ej.butir_edom_id = b.id " &
                "LEFT JOIN kompetensi_edom k ON b.kompetensi_edom_id = k.id " &
                "WHERE p.id IN (" & idCsv & ") " &
                "GROUP BY p.id, pa.instrumen_edom_id;"

            Dim fallbackInstId As Long = InstrumenEdomModel.GetActiveInstrumenId()
            Dim dtRaw = DBConnection.ExecuteQuery(sqlRaw, New MySqlParameter("@fallbackInstId", fallbackInstId))

            If dtRaw.Rows.Count = 0 Then
                errorMsg = "Data pengampuan tidak ditemukan di database."
                Return False
            End If

            ' 2. Siapkan input batch untuk Python Fuzzy bagi pengampuan yang sudah memiliki responden
            Dim batchInputs As New List(Of FuzzyInputItem)()
            For Each row As DataRow In dtRaw.Rows
                Dim resp As Integer = Convert.ToInt32(row("resp"))
                If resp > 0 AndAlso row("avg_a") IsNot DBNull.Value Then
                    batchInputs.Add(New FuzzyInputItem With {
                        .PengampuanId = Convert.ToInt64(row("pengampuan_id")),
                        .RataPedagogik = Convert.ToDouble(row("avg_a")),
                        .RataProfesional = If(row("avg_b") Is DBNull.Value, Convert.ToDouble(row("avg_a")), Convert.ToDouble(row("avg_b"))),
                        .RataKepribadian = If(row("avg_c") Is DBNull.Value, Convert.ToDouble(row("avg_a")), Convert.ToDouble(row("avg_c"))),
                        .RataSosial = If(row("avg_d") Is DBNull.Value, Convert.ToDouble(row("avg_a")), Convert.ToDouble(row("avg_d")))
                    })
                End If
            Next

            ' 3. Eksekusi Fuzzy Logic Python (1 proses untuk seluruh batch, atau single jika 1 item)
            Dim fuzzyMap As New Dictionary(Of Long, FuzzyResultModel)()
            If batchInputs.Count = 1 Then
                Dim inp = batchInputs(0)
                Dim singleRes = FuzzyEngine.HitungFuzzy(inp.RataPedagogik, inp.RataProfesional, inp.RataKepribadian, inp.RataSosial, inp.PengampuanId)
                If Not singleRes.Success Then
                    errorMsg = singleRes.ErrorMessage
                    Return False
                End If
                fuzzyMap(inp.PengampuanId) = singleRes
            ElseIf batchInputs.Count > 1 Then
                Dim batchErr As String = ""
                fuzzyMap = FuzzyEngine.HitungFuzzyBatch(batchInputs, batchErr)
                If Not String.IsNullOrEmpty(batchErr) Then
                    errorMsg = batchErr
                    Return False
                End If
            End If

            ' 4. Simpan ke tabel hasil_edom dan hasil_edom_kompetensi dalam satu koneksi
            Using conn = DBConnection.GetConnection()
                conn.Open()
                For Each row As DataRow In dtRaw.Rows
                    Dim pId As Long = Convert.ToInt64(row("pengampuan_id"))
                    Dim instId As Long = Convert.ToInt64(row("instrumen_id"))
                    Dim resp As Integer = Convert.ToInt32(row("resp"))

                    Dim hasA As Boolean = (row("avg_a") IsNot DBNull.Value)
                    Dim hasB As Boolean = (row("avg_b") IsNot DBNull.Value)
                    Dim hasC As Boolean = (row("avg_c") IsNot DBNull.Value)
                    Dim hasD As Boolean = (row("avg_d") IsNot DBNull.Value)

                    Dim avgA As Double = If(hasA, Convert.ToDouble(row("avg_a")), 0.0)
                    Dim avgB As Double = If(hasB, Convert.ToDouble(row("avg_b")), 0.0)
                    Dim avgC As Double = If(hasC, Convert.ToDouble(row("avg_c")), 0.0)
                    Dim avgD As Double = If(hasD, Convert.ToDouble(row("avg_d")), 0.0)

                    Dim cntKomp As Integer = If(hasA, 1, 0) + If(hasB, 1, 0) + If(hasC, 1, 0) + If(hasD, 1, 0)
                    Dim skorSkala5 As Double = If(cntKomp > 0, (avgA + avgB + avgC + avgD) / cntKomp, 0.0)
                    Dim skorRata100 As Double = Math.Round(skorSkala5 * 20.0, 2)

                    Dim fRes As FuzzyResultModel = Nothing
                    Dim adaFuzzy As Boolean = fuzzyMap.TryGetValue(pId, fRes) AndAlso fRes IsNot Nothing AndAlso fRes.Success

                    Dim kategoriFinal As String = If(adaFuzzy, fRes.Kategori,
                                                     If(skorSkala5 >= 4.5, "Sangat Baik",
                                                        If(skorSkala5 >= 3.75, "Baik",
                                                           If(skorSkala5 >= 3.0, "Cukup",
                                                              If(skorSkala5 > 0, "Kurang", "Belum Ada Nilai")))))

                    Dim sqlUpsertHasil As String =
                        "INSERT INTO hasil_edom (pengampuan_id, jumlah_responden, nilai_rata_rata, nilai_fuzzy, kategori, detail_fuzzy, dihitung_pada) " &
                        "VALUES (@pId, @resp, @rata100, @fuzzy, @kat, @detailJson, NOW()) " &
                        "ON DUPLICATE KEY UPDATE " &
                        "    jumlah_responden = VALUES(jumlah_responden), " &
                        "    nilai_rata_rata  = VALUES(nilai_rata_rata), " &
                        "    nilai_fuzzy      = VALUES(nilai_fuzzy), " &
                        "    kategori         = VALUES(kategori), " &
                        "    detail_fuzzy     = VALUES(detail_fuzzy), " &
                        "    dihitung_pada    = VALUES(dihitung_pada);"

                    Dim detailJsonFinal As String = If(adaFuzzy, FuzzyEngine.BuildDetailFuzzyJson(fRes, setTerverifikasi),
                                                       If(setTerverifikasi, "{""terverifikasi"":true}", "{""terverifikasi"":false}"))

                    Using cmdH As New MySqlCommand(sqlUpsertHasil, conn)
                        cmdH.Parameters.AddWithValue("@pId", pId)
                        cmdH.Parameters.AddWithValue("@resp", resp)
                        cmdH.Parameters.AddWithValue("@rata100", skorRata100)
                        cmdH.Parameters.AddWithValue("@fuzzy", If(adaFuzzy, CObj(fRes.NilaiEdom), DBNull.Value))
                        cmdH.Parameters.AddWithValue("@kat", kategoriFinal)
                        cmdH.Parameters.AddWithValue("@detailJson", CObj(detailJsonFinal))
                        cmdH.ExecuteNonQuery()
                    End Using

                    ' Simpan skor rata-rata & skor fuzzy per kompetensi (A, B, C, D)
                    Dim sqlUpsertKomp As String =
                        "INSERT INTO hasil_edom_kompetensi (pengampuan_id, kompetensi_edom_id, skor_rata_rata, skor_fuzzy) " &
                        "SELECT @pId, k.id, " &
                        "       CASE k.kode WHEN 'A' THEN @rA WHEN 'B' THEN @rB WHEN 'C' THEN @rC WHEN 'D' THEN @rD ELSE 0 END, " &
                        "       CASE k.kode WHEN 'A' THEN @fA WHEN 'B' THEN @fB WHEN 'C' THEN @fC WHEN 'D' THEN @fD ELSE NULL END " &
                        "FROM kompetensi_edom k " &
                        "WHERE k.instrumen_edom_id = @instId " &
                        "ON DUPLICATE KEY UPDATE " &
                        "    skor_rata_rata = VALUES(skor_rata_rata), " &
                        "    skor_fuzzy     = VALUES(skor_fuzzy);"

                    Using cmdK As New MySqlCommand(sqlUpsertKomp, conn)
                        cmdK.Parameters.AddWithValue("@pId", pId)
                        cmdK.Parameters.AddWithValue("@instId", instId)
                        cmdK.Parameters.AddWithValue("@rA", Math.Round(avgA * 20.0, 2))
                        cmdK.Parameters.AddWithValue("@rB", Math.Round(avgB * 20.0, 2))
                        cmdK.Parameters.AddWithValue("@rC", Math.Round(avgC * 20.0, 2))
                        cmdK.Parameters.AddWithValue("@rD", Math.Round(avgD * 20.0, 2))
                        cmdK.Parameters.AddWithValue("@fA", If(adaFuzzy, CObj(fRes.SkorPedagogik), DBNull.Value))
                        cmdK.Parameters.AddWithValue("@fB", If(adaFuzzy, CObj(fRes.SkorProfesional), DBNull.Value))
                        cmdK.Parameters.AddWithValue("@fC", If(adaFuzzy, CObj(fRes.SkorKepribadian), DBNull.Value))
                        cmdK.Parameters.AddWithValue("@fD", If(adaFuzzy, CObj(fRes.SkorSosial), DBNull.Value))
                        cmdK.ExecuteNonQuery()
                    End Using

                    ' nilai_rata_rata wajib berasal dari hasil kompetensi EDOM ID 1, 2, 3, dan 4
                    ' pada pengampuan yang sama, bukan dari skor fuzzy.
                    Dim sqlRataKompetensi As String =
                        "SELECT ROUND(AVG(skor_rata_rata), 2) " &
                        "FROM hasil_edom_kompetensi " &
                        "WHERE pengampuan_id=@pId " &
                        "AND kompetensi_edom_id IN (1,2,3,4);"
                    Using cmdRata As New MySqlCommand(sqlRataKompetensi, conn)
                        cmdRata.Parameters.AddWithValue("@pId", pId)
                        Dim rataDariKompetensi = cmdRata.ExecuteScalar()
                        If rataDariKompetensi IsNot Nothing AndAlso rataDariKompetensi IsNot DBNull.Value Then
                            Dim rataBaru As Double = Convert.ToDouble(rataDariKompetensi)
                            Using cmdUpdateRata As New MySqlCommand(
                                "UPDATE hasil_edom SET nilai_rata_rata=@rata WHERE pengampuan_id=@pId;", conn)
                                cmdUpdateRata.Parameters.AddWithValue("@pId", pId)
                                cmdUpdateRata.Parameters.AddWithValue("@rata", rataBaru)
                                cmdUpdateRata.ExecuteNonQuery()
                            End Using
                        End If
                    End Using

                    jumlahSukses += 1
                Next
            End Using

            Return True
        Catch ex As Exception
            errorMsg = "Gagal menyimpan hasil EDOM Fuzzy: " & ex.Message
            System.Diagnostics.Debug.WriteLine("Error KonfirmasiDanKirimBatch: " & ex.Message)
            Return False
        End Try
    End Function

    ''' <summary>
    ''' Mengonfirmasi, memproses Fuzzy Logic Python, dan mengirimkan seluruh hasil pengampuan
    ''' dari seorang dosen tertentu ke akun dosen.
    ''' </summary>
    Public Shared Function KonfirmasiDanKirimDosen(dosenId As Long, Optional periodeId As Long = 0, Optional ByRef errorMsg As String = "") As Boolean
        Try
            Dim sqlList As String = "SELECT id FROM pengampuan WHERE dosen_id = @dId AND (@pId = 0 OR periode_akademik_id = @pId);"
            Dim dt = DBConnection.ExecuteQuery(sqlList, New MySqlParameter("@dId", dosenId), New MySqlParameter("@pId", periodeId))

            Dim ids As New List(Of Long)()
            For Each row As DataRow In dt.Rows
                ids.Add(Convert.ToInt64(row("id")))
            Next

            If ids.Count = 0 Then
                errorMsg = "Tidak ada pengampuan untuk dosen ini pada periode aktif."
                Return False
            End If

            Dim sukses As Integer = 0
            Return KonfirmasiDanKirimBatch(ids, sukses, errorMsg)
        Catch ex As Exception
            errorMsg = "Gagal memproses hasil dosen: " & ex.Message
            System.Diagnostics.Debug.WriteLine("Error KonfirmasiDanKirimDosen: " & ex.Message)
            Return False
        End Try
    End Function

    ''' <summary>
    ''' Menghitung Fuzzy Logic Python dan menyimpan hasil untuk seluruh pengampuan yang sudah memiliki
    ''' responden pada periode akademik tertentu.
    ''' </summary>
    Public Shared Function HitungDanSimpanFuzzyPeriode(periodeId As Long, Optional ByRef jumlahSukses As Integer = 0, Optional ByRef errorMsg As String = "") As Boolean
        jumlahSukses = 0
        errorMsg = ""
        If periodeId <= 0 Then
            errorMsg = "Belum ada periode akademik yang aktif."
            Return False
        End If

        Try
            Dim sql As String =
                "SELECT DISTINCT p.id " &
                "FROM pengampuan p " &
                "JOIN evaluasi e ON e.pengampuan_id = p.id AND e.status = 'selesai' " &
                "WHERE p.periode_akademik_id = @pId;"
            Dim dt = DBConnection.ExecuteQuery(sql, New MySqlParameter("@pId", periodeId))

            Dim ids As New List(Of Long)()
            For Each row As DataRow In dt.Rows
                ids.Add(Convert.ToInt64(row("id")))
            Next

            If ids.Count = 0 Then
                errorMsg = "Belum ada kelas yang memiliki respon evaluasi selesai pada periode aktif."
                Return False
            End If

            Return KonfirmasiDanKirimBatch(ids, jumlahSukses, errorMsg)
        Catch ex As Exception
            errorMsg = "Gagal memproses Fuzzy periode: " & ex.Message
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
