''' <summary>
''' Controller untuk Dasbor Dosen (Menu: Dasbor).
''' Mengatur ringkasan statistik mengajar dan progres responden kuesioner.
''' Tidak mengandung sintaks query SQL; seluruh operasi query berada di PengampuanModel.
''' </summary>
Public Class DashboardDosenController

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
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine("Error GetDashboardStats Dosen: " & ex.Message)
        End Try

        ' Fallback jika data belum ada
        Return New DosenDashboardStatsModel With {
            .TotalMataKuliah = 0,
            .TotalKelas = 0,
            .TotalMahasiswaPeserta = 0,
            .TotalResponden = 0,
            .SkorRataRata = 0.0,
            .Predikat = "Belum Ada Nilai"
        }
    End Function

    Public Shared Function GetDaftarPengampuan(dosenId As Long) As List(Of DosenPengampuanItemModel)
        Dim list As New List(Of DosenPengampuanItemModel)()

        Try
            Dim dt = PengampuanModel.GetByDosenId(dosenId)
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
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine("Error GetDaftarPengampuan Dosen: " & ex.Message)
        End Try

        Return list
    End Function

    Public Shared Function TentukanPredikat(skor As Double) As String
        If skor >= 4.5 Then Return "Sangat Baik"
        If skor >= 3.5 Then Return "Baik"
        If skor >= 2.5 Then Return "Cukup"
        If skor > 0 Then Return "Kurang"
        Return "Belum Ada Nilai"
    End Function

End Class
