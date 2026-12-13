Imports MySql.Data.MySqlClient

''' <summary>
''' Model akses data untuk tabel `hasil_edom` dan `hasil_edom_kompetensi`.
''' Berisi query SQL, penyimpanan nilai rata-rata kompetensi, integrasi hasil Fuzzy Logic Python,
''' dan finalisasi publikasi berdasarkan periode akademik.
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
                "      AND ((SELECT COUNT(*) FROM mahasiswa mx2 WHERE mx2.kelas_id=kx.id AND mx2.status_mahasiswa='aktif') = 0 " &
                "           OR (SELECT COUNT(DISTINCT e.mahasiswa_id) FROM evaluasi e " &
                "               JOIN mahasiswa mx ON mx.id=e.mahasiswa_id AND mx.status_mahasiswa='aktif' " &
                "               WHERE e.pengampuan_id=px.id AND e.status='selesai') < " &
                "              (SELECT COUNT(*) FROM mahasiswa mx2 WHERE mx2.kelas_id=kx.id AND mx2.status_mahasiswa='aktif'))" &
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
                "  ) AND (SELECT COUNT(*) FROM mahasiswa mx0 WHERE mx0.kelas_id=kl.id AND mx0.status_mahasiswa='aktif') > 0 " &
                "    AND NOT EXISTS (" &
                "    SELECT 1 FROM pengampuan px WHERE px.kelas_id=kl.id AND px.periode_akademik_id=@pId " &
                "      AND (SELECT COUNT(DISTINCT ex.mahasiswa_id) FROM evaluasi ex " &
                "           JOIN mahasiswa mx ON mx.id=ex.mahasiswa_id AND mx.status_mahasiswa='aktif' " &
                "           WHERE ex.pengampuan_id=px.id AND ex.status='selesai') < " &
                "      (SELECT COUNT(*) FROM mahasiswa mx2 WHERE mx2.kelas_id=kl.id AND mx2.status_mahasiswa='aktif')" &
                "  )) AS kelas_selesai, " &
                "  (SELECT COUNT(*) FROM pengampuan p WHERE p.periode_akademik_id=@pId) AS total_pengampuan, " &
                "  (SELECT COUNT(*) FROM pengampuan px " &
                "   WHERE px.periode_akademik_id=@pId " &
                "     AND (SELECT COUNT(*) FROM mahasiswa mx0 WHERE mx0.kelas_id=px.kelas_id AND mx0.status_mahasiswa='aktif') > 0 " &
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
                "       h.nilai_rata_rata, " &
                "       h.nilai_fuzzy, " &
                "       h.kategori AS kategori_fuzzy, " &
                "       h.detail_fuzzy, " &
                "       hk.skor_pedagogik AS fuzzy_pedagogik, " &
                "       hk.skor_profesional AS fuzzy_profesional, " &
                "       hk.skor_kepribadian AS fuzzy_kepribadian, " &
                "       hk.skor_sosial AS fuzzy_sosial, " &
                "       CASE WHEN (SELECT pa.status_edom FROM periode_akademik pa WHERE pa.id=p.periode_akademik_id)='dipublikasi' " &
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
                "       h.nilai_rata_rata, " &
                "       hk.skor_pedagogik AS fuzzy_pedagogik, " &
                "       hk.skor_profesional AS fuzzy_profesional, " &
                "       hk.skor_kepribadian AS fuzzy_kepribadian, " &
                "       hk.skor_sosial AS fuzzy_sosial, " &
                "       h.nilai_fuzzy, h.kategori AS kategori_fuzzy, h.detail_fuzzy, " &
                "       CASE WHEN (SELECT pa.status_edom FROM periode_akademik pa WHERE pa.id=p.periode_akademik_id)='dipublikasi' " &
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
                "       COUNT(DISTINCT nilai_mahasiswa.mahasiswa_id) AS jumlah_responden, " &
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

            Dim jumlahResponden As Integer = 0
            Dim sumSkor As Decimal = 0D
            Dim countSkor As Integer = 0
            For Each row As DataRow In dt.Rows
                If dt.Columns.Contains("jumlah_responden") AndAlso row("jumlah_responden") IsNot DBNull.Value Then
                    jumlahResponden = Math.Max(jumlahResponden, Convert.ToInt32(row("jumlah_responden")))
                End If
                If row("skor_rata_rata") IsNot DBNull.Value Then
                    sumSkor += Convert.ToDecimal(row("skor_rata_rata"))
                    countSkor += 1
                End If
            Next
            Dim nilaiRataRata As Object = If(countSkor > 0, CType(Math.Round(sumSkor / countSkor, 2), Object), DBNull.Value)

            ' Pastikan baris induk hasil_edom ada dan perbarui responden/rata-rata tanpa menghapus hasil fuzzy sebelumnya.
            Using conn = DBConnection.GetConnection()
                conn.Open()
                Using trans = conn.BeginTransaction()
                    Try
                        Dim sqlEnsureHasil As String =
                            "INSERT INTO hasil_edom (pengampuan_id, jumlah_responden, nilai_rata_rata, detail_fuzzy) " &
                            "VALUES (@pId, @resp, @rata, @detail) " &
                            "ON DUPLICATE KEY UPDATE " &
                            "    jumlah_responden = VALUES(jumlah_responden), " &
                            "    nilai_rata_rata = VALUES(nilai_rata_rata);"
                        Using cmdEnsure As New MySqlCommand(sqlEnsureHasil, conn, trans)
                            cmdEnsure.Parameters.AddWithValue("@pId", pengampuanId)
                            cmdEnsure.Parameters.AddWithValue("@resp", jumlahResponden)
                            cmdEnsure.Parameters.AddWithValue("@rata", nilaiRataRata)
                            cmdEnsure.Parameters.AddWithValue("@detail", "{}")
                            cmdEnsure.ExecuteNonQuery()
                        End Using

                        Dim sqlUpsert As String =
                            "INSERT INTO hasil_edom_kompetensi " &
                            "    (pengampuan_id, kompetensi_edom_id, skor_rata_rata, skor_fuzzy) " &
                            "VALUES (@pId, @kompetensiId, @skorRataRata, NULL) " &
                            "ON DUPLICATE KEY UPDATE " &
                            "    skor_rata_rata = VALUES(skor_rata_rata), " &
                            "    skor_fuzzy = NULL;"

                        Using cmdUpsert As New MySqlCommand(sqlUpsert, conn, trans)
                            Dim pPengampuan = cmdUpsert.Parameters.Add("@pId", MySqlDbType.Int64)
                            Dim pKomp = cmdUpsert.Parameters.Add("@kompetensiId", MySqlDbType.Int64)
                            Dim pSkor = cmdUpsert.Parameters.Add("@skorRataRata", MySqlDbType.Decimal)
                            For Each row As DataRow In dt.Rows
                                If row("skor_rata_rata") Is DBNull.Value Then Continue For
                                pPengampuan.Value = pengampuanId
                                pKomp.Value = Convert.ToInt64(row("kompetensi_edom_id"))
                                pSkor.Value = Convert.ToDecimal(row("skor_rata_rata"))
                                cmdUpsert.ExecuteNonQuery()
                            Next
                        End Using

                        trans.Commit()
                    Catch
                        trans.Rollback()
                        Throw
                    End Try
                End Using
            End Using

            Return True
        Catch ex As Exception
            errorMsg = "Gagal menghitung atau menyimpan rata-rata kompetensi: " & ex.Message
            System.Diagnostics.Debug.WriteLine("Error HitungDanSimpanRataRataKompetensi: " & ex.ToString())
            Return False
        End Try
    End Function

    ''' <summary>
    ''' Menghitung dan menyimpan skor Fuzzy Python untuk satu pengampuan tanpa menunggu verifikasi.
    ''' </summary>
    Public Shared Function HitungFuzzyOtomatis(pengampuanId As Long, Optional ByRef errorMsg As String = "") As Boolean
        Dim jumlahSukses As Integer = 0
        Return HitungDanSimpanFuzzyBatch(New List(Of Long) From {pengampuanId}, jumlahSukses, errorMsg)
    End Function

    ''' <summary>
    ''' Menghitung skor Fuzzy Python dari rata-rata kompetensi tersimpan pada skala 20-100.
    ''' </summary>
    Public Shared Function HitungDanSimpanFuzzyBatch(pengampuanIds As List(Of Long),
                                                      Optional ByRef jumlahSukses As Integer = 0,
                                                      Optional ByRef errorMsg As String = "") As Boolean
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
            ' Nilai input fuzzy diambil dari rata-rata kompetensi tersimpan (skala 20-100).
            Dim idCsv As String = String.Join(",", distinctIds)
            Dim sqlRaw As String =
                "SELECT p.id AS pengampuan_id, " &
                "       COALESCE((SELECT COUNT(DISTINCT e2.mahasiswa_id) FROM evaluasi e2 " &
                "                 JOIN mahasiswa m2 ON m2.id=e2.mahasiswa_id AND m2.status_mahasiswa='aktif' " &
                "                 WHERE e2.pengampuan_id=p.id AND e2.status='selesai'), 0) AS resp, " &
                "       MAX(CASE WHEN k.kode = 'A' THEN hk.skor_rata_rata END) AS avg_a, " &
                "       MAX(CASE WHEN k.kode = 'B' THEN hk.skor_rata_rata END) AS avg_b, " &
                "       MAX(CASE WHEN k.kode = 'C' THEN hk.skor_rata_rata END) AS avg_c, " &
                "       MAX(CASE WHEN k.kode = 'D' THEN hk.skor_rata_rata END) AS avg_d " &
                "FROM pengampuan p " &
                "LEFT JOIN hasil_edom_kompetensi hk ON hk.pengampuan_id=p.id " &
                "LEFT JOIN kompetensi_edom k ON k.id=hk.kompetensi_edom_id " &
                "WHERE p.id IN (" & idCsv & ") " &
                "GROUP BY p.id;"
            Dim dtRaw = DBConnection.ExecuteQuery(sqlRaw)

            If dtRaw.Rows.Count = 0 Then
                errorMsg = "Data pengampuan tidak ditemukan di database."
                Return False
            End If

            ' Only complete four-competency inputs are sent to Python.
            Dim batchInputs As New List(Of FuzzyInputItem)()
            For Each row As DataRow In dtRaw.Rows
                Dim resp As Integer = Convert.ToInt32(row("resp"))
                If resp > 0 AndAlso row("avg_a") IsNot DBNull.Value AndAlso
                   row("avg_b") IsNot DBNull.Value AndAlso row("avg_c") IsNot DBNull.Value AndAlso
                   row("avg_d") IsNot DBNull.Value Then
                    batchInputs.Add(New FuzzyInputItem With {
                        .PengampuanId = Convert.ToInt64(row("pengampuan_id")),
                        .RataPedagogik = Convert.ToDouble(row("avg_a")),
                        .RataProfesional = Convert.ToDouble(row("avg_b")),
                        .RataKepribadian = Convert.ToDouble(row("avg_c")),
                        .RataSosial = Convert.ToDouble(row("avg_d"))
                    })
                ElseIf resp > 0 Then
                    errorMsg = "Hasil rata-rata empat kompetensi belum lengkap untuk pengampuan " & row("pengampuan_id").ToString() & "."
                    Return False
                End If
            Next

            If batchInputs.Count = 0 Then Return True

            Dim fuzzyMap As Dictionary(Of Long, FuzzyResultModel)
            If batchInputs.Count > 0 Then
                Dim batchErr As String = ""
                fuzzyMap = FuzzyEngine.HitungFuzzyBatch(batchInputs, batchErr)
                If Not String.IsNullOrEmpty(batchErr) Then
                    errorMsg = batchErr
                    Return False
                End If
            Else
                fuzzyMap = New Dictionary(Of Long, FuzzyResultModel)()
            End If

            Using conn = DBConnection.GetConnection()
                conn.Open()
                Using trans = conn.BeginTransaction()
                    Try
                        Dim sqlSave As String =
                            "INSERT INTO hasil_edom (pengampuan_id, jumlah_responden, nilai_rata_rata, nilai_fuzzy, kategori, detail_fuzzy, dihitung_pada) " &
                            "VALUES (@pId, @resp, @rata, @fuzzy, @kategori, @detail, NOW()) " &
                            "ON DUPLICATE KEY UPDATE jumlah_responden=VALUES(jumlah_responden), " &
                            "nilai_rata_rata=VALUES(nilai_rata_rata), nilai_fuzzy=VALUES(nilai_fuzzy), " &
                            "kategori=VALUES(kategori), detail_fuzzy=VALUES(detail_fuzzy), dihitung_pada=VALUES(dihitung_pada);"

                        Using cmdSave As New MySqlCommand(sqlSave, conn, trans)
                            For Each item In batchInputs
                                Dim fuzzyResult As FuzzyResultModel = Nothing
                                If Not fuzzyMap.TryGetValue(item.PengampuanId, fuzzyResult) OrElse
                                   fuzzyResult Is Nothing OrElse Not fuzzyResult.Success Then
                                    trans.Rollback()
                                    errorMsg = If(fuzzyResult IsNot Nothing, fuzzyResult.ErrorMessage, "Python tidak mengembalikan hasil untuk pengampuan " & item.PengampuanId & ".")
                                    Return False
                                End If

                                Dim row = dtRaw.Select("pengampuan_id = " & item.PengampuanId.ToString()).First()
                                Dim responden = Convert.ToInt32(row("resp"))
                                Dim nilaiRataRata = Math.Round((item.RataPedagogik + item.RataProfesional +
                                                                item.RataKepribadian + item.RataSosial) / 4.0, 2)
                                cmdSave.Parameters.Clear()
                                cmdSave.Parameters.AddWithValue("@pId", item.PengampuanId)
                                cmdSave.Parameters.AddWithValue("@resp", responden)
                                cmdSave.Parameters.AddWithValue("@rata", nilaiRataRata)
                                cmdSave.Parameters.AddWithValue("@fuzzy", fuzzyResult.NilaiEdom)
                                cmdSave.Parameters.AddWithValue("@kategori", fuzzyResult.Kategori)
                                cmdSave.Parameters.AddWithValue("@detail", FuzzyEngine.BuildDetailFuzzyJson(fuzzyResult))
                                cmdSave.ExecuteNonQuery()
                                jumlahSukses += 1
                            Next
                        End Using

                        trans.Commit()
                    Catch
                        trans.Rollback()
                        Throw
                    End Try
                End Using
            End Using

            Return True
        Catch ex As Exception
            errorMsg = "Gagal menyimpan hasil EDOM Fuzzy: " & ex.Message
            System.Diagnostics.Debug.WriteLine("Error HitungDanSimpanFuzzyBatch: " & ex.Message)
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

            If ids.Count = 0 Then Return True

            For Each pengampuanId In ids
                Dim rataErr As String = ""
                If Not HitungDanSimpanRataRataKompetensi(pengampuanId, rataErr) Then
                    errorMsg = "Gagal memperbarui rata-rata kompetensi pengampuan " & pengampuanId & ": " & rataErr
                    Return False
                End If
            Next

            Return HitungDanSimpanFuzzyBatch(ids, jumlahSukses, errorMsg)
        Catch ex As Exception
            errorMsg = "Gagal memproses Fuzzy periode: " & ex.Message
            Return False
        End Try
    End Function

    ''' <summary>
    ''' Menutup dan mempublikasikan hasil satu periode setelah semua hasil fuzzy berhasil dihitung.
    ''' Dapat dipanggil otomatis saat tanggal tutup atau lebih awal oleh admin.
    ''' </summary>
    Public Shared Function FinalisasiPeriodeEdom(periodeId As Long, Optional ByRef errorMsg As String = "") As Boolean
        errorMsg = ""
        If periodeId <= 0 Then
            errorMsg = "ID periode tidak valid."
            Return False
        End If

        Try
            Dim status = PeriodeAkademikModel.GetStatusEdom(periodeId)
            If status = "dipublikasi" Then Return True
            If status <> "dibuka" AndAlso status <> "ditutup" Then
                errorMsg = "Periode EDOM belum dibuka atau sudah berada pada status yang tidak dapat difinalisasi."
                Return False
            End If

            If status = "dibuka" AndAlso Not PeriodeAkademikModel.SetEdomDitutup(periodeId) Then
                status = PeriodeAkademikModel.GetStatusEdom(periodeId)
                If status = "dipublikasi" Then Return True
                If status <> "ditutup" Then
                    errorMsg = "Status EDOM gagal diubah menjadi ditutup."
                    Return False
                End If
            End If

            Dim jumlahSukses As Integer = 0
            If Not HitungDanSimpanFuzzyPeriode(periodeId, jumlahSukses, errorMsg) Then Return False

            If Not PeriodeAkademikModel.SetEdomDipublikasi(periodeId) AndAlso
               PeriodeAkademikModel.GetStatusEdom(periodeId) <> "dipublikasi" Then
                errorMsg = "Hasil telah dihitung, tetapi status periode gagal diubah menjadi dipublikasi."
                Return False
            End If

            Return True
        Catch ex As Exception
            errorMsg = "Gagal memfinalisasi hasil EDOM: " & ex.Message
            System.Diagnostics.Debug.WriteLine("Error FinalisasiPeriodeEdom: " & ex.ToString())
            Return False
        End Try
    End Function

    ''' <summary>Memproses periode yang tanggal tutup EDOM-nya telah tercapai.</summary>
    Public Shared Function FinalisasiPeriodeJatuhTempo() As Integer
        Dim jumlahSelesai As Integer = 0
        For Each periodeId In PeriodeAkademikModel.GetDueEdomPeriodIds()
            Dim errorMsg As String = ""
            If FinalisasiPeriodeEdom(periodeId, errorMsg) Then
                jumlahSelesai += 1
            Else
                System.Diagnostics.Debug.WriteLine("Finalisasi EDOM periode " & periodeId & " gagal: " & errorMsg)
            End If
        Next
        Return jumlahSelesai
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
