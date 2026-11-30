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

                Dim listAdaNilai = list.Where(Function(x) x.SkorRataRata > 0 AndAlso x.JumlahResponden > 0).ToList()
                Dim totalRespBernilai As Integer = listAdaNilai.Sum(Function(x) x.JumlahResponden)
                If totalRespBernilai > 0 Then
                    Dim totalAkumulasi As Double = listAdaNilai.Sum(Function(x) x.SkorRataRata * x.JumlahResponden)
                    stats.SkorRataRata = Math.Round(totalAkumulasi / totalRespBernilai, 2)
                Else
                    stats.SkorRataRata = 0.0
                End If

                Dim listFuzzy = list.Where(Function(x) x.NilaiFuzzy.HasValue AndAlso x.NilaiFuzzy.Value > 0 AndAlso x.JumlahResponden > 0).ToList()
                Dim totalRespFuzzy As Integer = listFuzzy.Sum(Function(x) x.JumlahResponden)
                If totalRespFuzzy > 0 Then
                    stats.NilaiFuzzyRataRata = Math.Round(listFuzzy.Sum(Function(x) x.NilaiFuzzy.Value * x.JumlahResponden) / totalRespFuzzy, 2)
                    stats.Predikat = If(listFuzzy.Count = 1 AndAlso Not String.IsNullOrWhiteSpace(listFuzzy(0).KategoriFuzzy),
                                        listFuzzy(0).KategoriFuzzy,
                                        FuzzyEngine.KategoriDariSkor100(stats.NilaiFuzzyRataRata))
                Else
                    stats.NilaiFuzzyRataRata = 0.0
                    stats.Predikat = TentukanPredikat(stats.SkorRataRata)
                End If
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
            Dim resolvedDosenId As Long = dosenId
            If resolvedDosenId <= 0 Then
                ' Ambil dosen pertama dari master dosen sebagai fallback jika sesi belum terisi
                Dim dtAll = DosenModel.GetAll("")
                If dtAll.Rows.Count > 0 Then
                    resolvedDosenId = Convert.ToInt64(dtAll.Rows(0)("dosen_id"))
                End If
            End If

            Dim activePeriodeId As Long = PeriodeAkademikModel.GetActivePeriodeId()
            If activePeriodeId <= 0 Then Return list

            Dim dt = PengampuanModel.GetByDosenId(resolvedDosenId, activePeriodeId)
            For Each row As DataRow In dt.Rows
                Dim item As New DosenPengampuanItemModel With {
                    .PengampuanId = Convert.ToInt64(row("pengampuan_id")),
                    .DosenId = resolvedDosenId,
                    .NamaDosen = If(dt.Columns.Contains("nama_dosen") AndAlso row("nama_dosen") IsNot DBNull.Value, row("nama_dosen").ToString(), ""),
                    .Nip = If(dt.Columns.Contains("nip") AndAlso row("nip") IsNot DBNull.Value, row("nip").ToString(), ""),
                    .KodeMataKuliah = row("kode_mk").ToString(),
                    .MataKuliah = row("mata_kuliah").ToString(),
                    .Sks = If(row("sks") Is DBNull.Value, 3, Convert.ToInt32(row("sks"))),
                    .Kelas = row("kelas").ToString(),
                    .JumlahPeserta = If(row("jumlah_peserta") Is DBNull.Value, 0, Convert.ToInt32(row("jumlah_peserta"))),
                    .JumlahResponden = If(row("jumlah_responden") Is DBNull.Value, 0, Convert.ToInt32(row("jumlah_responden"))),
                    .IsDikonfirmasi = If(dt.Columns.Contains("is_dikonfirmasi") AndAlso row("is_dikonfirmasi") IsNot DBNull.Value, Convert.ToInt32(row("is_dikonfirmasi")) = 1, False),
                    .SkorRataRata = If(row("skor") Is DBNull.Value, 0.0, Convert.ToDouble(row("skor"))),
                    .NilaiFuzzy = If(dt.Columns.Contains("nilai_fuzzy") AndAlso row("nilai_fuzzy") IsNot DBNull.Value, CType(Convert.ToDouble(row("nilai_fuzzy")), Double?), Nothing),
                    .KategoriFuzzy = If(dt.Columns.Contains("predikat_resmi") AndAlso row("predikat_resmi") IsNot DBNull.Value, row("predikat_resmi").ToString(), "")
                }
                item.Predikat = If(item.NilaiFuzzy.HasValue AndAlso item.NilaiFuzzy.Value > 0 AndAlso Not String.IsNullOrWhiteSpace(item.KategoriFuzzy),
                                   item.KategoriFuzzy,
                                   TentukanPredikat(item.SkorRataRata))
                list.Add(item)
            Next
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine("Error GetDaftarPengampuan Dosen: " & ex.Message)
        End Try

        Return list
    End Function

    Public Shared Function TentukanPredikat(skor As Double) As String
        If skor >= 4.5 Then Return "Sangat Baik"
        If skor >= 3.75 Then Return "Baik"
        If skor >= 3.0 Then Return "Cukup"
        If skor > 0 Then Return "Kurang"
        Return "Belum Ada Nilai"
    End Function

End Class
