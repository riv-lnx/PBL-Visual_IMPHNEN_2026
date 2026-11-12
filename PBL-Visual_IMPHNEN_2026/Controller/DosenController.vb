Imports MySql.Data.MySqlClient

''' <summary>
''' Controller untuk menangani logika bisnis dan query data pada halaman-halaman Dosen,
''' termasuk ringkasan dasbor dosen dan detail hasil evaluasi EDOM per pengampuan.
''' Mengambil data dari database dengan fallback data contoh (dummy) jika database offline.
''' </summary>
Public Class DosenController

#Region "Dasbor Dosen"

    ''' <summary>
    ''' Mengambil ringkasan statistik untuk Dasbor Dosen berdasarkan akun dosen yang sedang login.
    ''' </summary>
    Public Shared Function GetDashboardStats(dosenId As Long) As DosenDashboardStatsModel
        Dim stats As New DosenDashboardStatsModel()

        Try
            Dim list = GetDaftarPengampuan(dosenId)
            If list.Count > 0 Then
                stats.TotalMataKuliah = list.Select(Function(x) x.KodeMataKuliah).Distinct().Count()
                stats.TotalKelas = list.Select(Function(x) x.Kelas).Distinct().Count()
                stats.TotalMahasiswaPeserta = list.Sum(Function(x) x.JumlahPeserta)
                stats.TotalResponden = list.Sum(Function(x) x.JumlahResponden)

                Dim listAdaNilai = list.Where(Function(x) x.SkorRataRata > 0).ToList()
                If listAdaNilai.Count > 0 Then
                    stats.SkorRataRata = Math.Round(listAdaNilai.Average(Function(x) x.SkorRataRata), 2)
                Else
                    stats.SkorRataRata = 0.0
                End If

                stats.Predikat = TentukanPredikat(stats.SkorRataRata)
                Return stats
            End If
        Catch
        End Try

        ' Fallback dummy
        Return New DosenDashboardStatsModel With {
            .TotalMataKuliah = 2,
            .TotalKelas = 2,
            .TotalMahasiswaPeserta = 6,
            .TotalResponden = 4,
            .SkorRataRata = 4.35,
            .Predikat = "Baik"
        }
    End Function

    ''' <summary>
    ''' Mengambil daftar pengampuan mata kuliah beserta progres pengisian responden EDOM.
    ''' </summary>
    Public Shared Function GetDaftarPengampuan(dosenId As Long) As List(Of DosenPengampuanItemModel)
        Dim list As New List(Of DosenPengampuanItemModel)()

        Try
            Dim sql As String = "SELECT p.id AS pengampuan_id, mk.kode AS kode_mk, mk.nama AS mata_kuliah, mk.sks, kl.nama AS kelas, " &
                                "COALESCE((SELECT COUNT(*) FROM mahasiswa m WHERE m.kelas_id = kl.id AND m.status_mahasiswa = 'aktif'), 0) AS jumlah_peserta, " &
                                "COALESCE((SELECT COUNT(DISTINCT e.mahasiswa_id) FROM evaluasi e WHERE e.pengampuan_id = p.id AND e.status = 'selesai'), 0) AS jumlah_responden, " &
                                "COALESCE(ROUND(AVG(ej.nilai), 2), 0.0) AS skor " &
                                "FROM pengampuan p " &
                                "JOIN mata_kuliah mk ON p.mata_kuliah_id = mk.id " &
                                "JOIN kelas kl ON p.kelas_id = kl.id " &
                                "LEFT JOIN evaluasi e ON e.pengampuan_id = p.id AND e.status = 'selesai' " &
                                "LEFT JOIN evaluasi_jawaban ej ON ej.evaluasi_id = e.id " &
                                "WHERE p.dosen_id = @dosenId " &
                                "GROUP BY p.id, mk.kode, mk.nama, mk.sks, kl.nama " &
                                "ORDER BY mk.nama ASC, kl.nama ASC;"

            Dim dt = DBConnection.ExecuteQuery(sql, New MySqlParameter("@dosenId", dosenId))
            For Each row As DataRow In dt.Rows
                Dim item As New DosenPengampuanItemModel With {
                    .PengampuanId = Convert.ToInt64(row("pengampuan_id")),
                    .KodeMataKuliah = row("kode_mk").ToString(),
                    .MataKuliah = row("mata_kuliah").ToString(),
                    .Sks = If(row("sks") Is DBNull.Value, 3, Convert.ToInt32(row("sks"))),
                    .Kelas = row("kelas").ToString(),
                    .JumlahPeserta = If(row("jumlah_peserta") Is DBNull.Value, 0, Convert.ToInt32(row("jumlah_peserta"))),
                    .JumlahResponden = If(row("jumlah_responden") Is DBNull.Value, 0, Convert.ToInt32(row("jumlah_responden"))),
                    .SkorRataRata = If(row("skor") Is DBNull.Value, 0.0, Convert.ToDouble(row("skor")))
                }
                item.Predikat = TentukanPredikat(item.SkorRataRata)
                list.Add(item)
            Next

            If list.Count > 0 Then Return list
        Catch
        End Try

        ' Fallback dummy
        Return New List(Of DosenPengampuanItemModel) From {
            New DosenPengampuanItemModel With {.PengampuanId = 1, .KodeMataKuliah = "TI301", .MataKuliah = "Algoritma dan Struktur Data", .Kelas = "TI-3A", .Sks = 3, .JumlahPeserta = 4, .JumlahResponden = 3, .SkorRataRata = 4.45, .Predikat = "Baik"},
            New DosenPengampuanItemModel With {.PengampuanId = 4, .KodeMataKuliah = "TI303", .MataKuliah = "Machine Learning", .Kelas = "TI-3A", .Sks = 3, .JumlahPeserta = 4, .JumlahResponden = 3, .SkorRataRata = 4.35, .Predikat = "Baik"},
            New DosenPengampuanItemModel With {.PengampuanId = 5, .KodeMataKuliah = "TI301", .MataKuliah = "Algoritma dan Struktur Data", .Kelas = "TI-3B", .Sks = 3, .JumlahPeserta = 2, .JumlahResponden = 1, .SkorRataRata = 4.10, .Predikat = "Baik"}
        }
    End Function

    ''' <summary>
    ''' Mengambil detail butir evaluasi dan skor rata-rata yang diperoleh dosen per pengampuan/mata kuliah.
    ''' </summary>
    Public Shared Function GetDetailHasilButir(pengampuanId As Long) As List(Of DosenHasilButirModel)
        Dim list As New List(Of DosenHasilButirModel)()

        Try
            Dim sql As String = "SELECT b.nomor, k.nama AS kompetensi, b.pertanyaan, " &
                                "COALESCE(ROUND(AVG(ej.nilai), 2), 0.0) AS skor " &
                                "FROM butir_edom b " &
                                "JOIN kompetensi_edom k ON b.kompetensi_edom_id = k.id " &
                                "LEFT JOIN evaluasi_jawaban ej ON ej.butir_edom_id = b.id " &
                                "LEFT JOIN evaluasi e ON ej.evaluasi_id = e.id AND e.pengampuan_id = @pId AND e.status = 'selesai' " &
                                "GROUP BY b.id, b.nomor, k.nama, b.pertanyaan " &
                                "ORDER BY b.nomor ASC;"

            Dim dt = DBConnection.ExecuteQuery(sql, New MySqlParameter("@pId", pengampuanId))
            For Each row As DataRow In dt.Rows
                list.Add(New DosenHasilButirModel With {
                    .NomorButir = Convert.ToInt32(row("nomor")),
                    .Kompetensi = row("kompetensi").ToString(),
                    .Pertanyaan = row("pertanyaan").ToString(),
                    .SkorRataRata = If(row("skor") Is DBNull.Value, 0.0, Convert.ToDouble(row("skor")))
                })
            Next

            If list.Count > 0 Then Return list
        Catch
        End Try

        ' Fallback dummy: hasil butir contoh
        Return New List(Of DosenHasilButirModel) From {
            New DosenHasilButirModel With {.NomorButir = 1, .Kompetensi = "Pedagogik", .Pertanyaan = "Kesiapan memberikan kuliah dan/atau praktek/praktikum", .SkorRataRata = 4.67},
            New DosenHasilButirModel With {.NomorButir = 2, .Kompetensi = "Pedagogik", .Pertanyaan = "Keteraturan dan ketertiban penyelenggaraan perkuliahan", .SkorRataRata = 4.33},
            New DosenHasilButirModel With {.NomorButir = 3, .Kompetensi = "Pedagogik", .Pertanyaan = "Kemampuan menghidupkan suasana kelas", .SkorRataRata = 4.0},
            New DosenHasilButirModel With {.NomorButir = 10, .Kompetensi = "Profesional", .Pertanyaan = "Kemampuan menjelaskan pokok bahasan sesuai silabus", .SkorRataRata = 4.5},
            New DosenHasilButirModel With {.NomorButir = 18, .Kompetensi = "Kepribadian", .Pertanyaan = "Kewibawaan sebagai pribadi dosen", .SkorRataRata = 4.67},
            New DosenHasilButirModel With {.NomorButir = 24, .Kompetensi = "Sosial", .Pertanyaan = "Kemampuan menyampaikan pendapat dan berdiskusi", .SkorRataRata = 4.33}
        }
    End Function

    Private Shared Function TentukanPredikat(skor As Double) As String
        If skor >= 4.5 Then
            Return "Sangat Baik"
        ElseIf skor >= 3.75 Then
            Return "Baik"
        ElseIf skor >= 3.0 Then
            Return "Cukup"
        ElseIf skor > 0 Then
            Return "Kurang"
        Else
            Return "Belum Ada Nilai"
        End If
    End Function

#End Region

End Class
