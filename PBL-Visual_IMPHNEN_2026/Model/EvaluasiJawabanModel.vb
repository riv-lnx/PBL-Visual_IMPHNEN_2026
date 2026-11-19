Imports MySql.Data.MySqlClient

''' <summary>
''' Model akses data untuk tabel `evaluasi_jawaban`.
''' Berisi seluruh query SQL dan operasi langsung ke tabel evaluasi_jawaban.
''' </summary>
Public Class EvaluasiJawabanModel

    ''' <summary>Mengambil seluruh baris jawaban untuk satu evaluasi.</summary>
    Public Shared Function GetByEvaluasiId(evaluasiId As Long) As DataTable
        Dim sql As String =
            "SELECT evaluasi_id, butir_edom_id, nilai " &
            "FROM evaluasi_jawaban WHERE evaluasi_id = @eId;"
        Return DBConnection.ExecuteQuery(sql, New MySqlParameter("@eId", evaluasiId))
    End Function

    ''' <summary>Mengambil jawaban evaluasi berdasarkan pengampuan dan mahasiswa.</summary>
    Public Shared Function GetByPengampuanAndMahasiswa(pengampuanId As Long, mahasiswaId As Long) As DataTable
        Dim sql As String =
            "SELECT ej.butir_edom_id, ej.nilai " &
            "FROM evaluasi_jawaban ej " &
            "JOIN evaluasi e ON e.id = ej.evaluasi_id " &
            "WHERE e.pengampuan_id = @pId AND e.mahasiswa_id = @mId;"
        Return DBConnection.ExecuteQuery(sql,
            New MySqlParameter("@pId", pengampuanId),
            New MySqlParameter("@mId", mahasiswaId))
    End Function

    ''' <summary>Menyimpan daftar jawaban evaluasi secara batch (insert on duplicate key update).</summary>
    Public Shared Sub SaveJawabanBatch(evaluasiId As Long, jawaban As Dictionary(Of Long, Integer))
        If jawaban Is Nothing OrElse jawaban.Count = 0 Then Return

        Using conn = DBConnection.GetConnection()
            conn.Open()
            Using trans = conn.BeginTransaction()
                Try
                    Dim sqlUpsert As String =
                        "INSERT INTO evaluasi_jawaban (evaluasi_id, butir_edom_id, nilai) " &
                        "VALUES (@eId, @bId, @val) " &
                        "ON DUPLICATE KEY UPDATE nilai = VALUES(nilai);"

                    For Each kvp In jawaban
                        Using cmd As New MySqlCommand(sqlUpsert, conn, trans)
                            cmd.Parameters.AddWithValue("@eId", evaluasiId)
                            cmd.Parameters.AddWithValue("@bId", kvp.Key)
                            cmd.Parameters.AddWithValue("@val", kvp.Value)
                            cmd.ExecuteNonQuery()
                        End Using
                    Next

                    trans.Commit()
                Catch
                    trans.Rollback()
                    Throw
                End Try
            End Using
        End Using
    End Sub

    ''' <summary>Mengambil rincian skor per butir pertanyaan untuk sebuah pengampuan dosen.</summary>
    Public Shared Function GetDetailSkorButir(pengampuanId As Long) As DataTable
        Dim sql As String =
            "SELECT b.nomor, k.nama AS kompetensi, b.pertanyaan, " &
            "       COALESCE(ROUND(AVG(ej.nilai), 2), 0.0) AS skor " &
            "FROM butir_edom b " &
            "JOIN kompetensi_edom k ON b.kompetensi_edom_id = k.id " &
            "LEFT JOIN ( " &
            "    SELECT j.butir_edom_id, j.nilai " &
            "    FROM evaluasi_jawaban j " &
            "    JOIN evaluasi e ON j.evaluasi_id = e.id " &
            "    WHERE e.pengampuan_id = @pengampuanId AND e.status = 'selesai' " &
            ") ej ON ej.butir_edom_id = b.id " &
            "WHERE k.instrumen_edom_id = ( " &
            "    SELECT pa.instrumen_edom_id FROM pengampuan p " &
            "    JOIN periode_akademik pa ON pa.id = p.periode_akademik_id " &
            "    WHERE p.id = @pengampuanId " &
            ") " &
            "GROUP BY b.id, b.nomor, k.nama, b.pertanyaan " &
            "ORDER BY b.nomor ASC;"
        Return DBConnection.ExecuteQuery(sql, New MySqlParameter("@pengampuanId", pengampuanId))
    End Function

End Class
