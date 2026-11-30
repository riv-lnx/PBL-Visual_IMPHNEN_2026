''' <summary>
''' Controller untuk Dasbor Admin (Menu: Dasbor).
''' Mengatur dan mengolah data statistik dan rekapitulasi pengisian EDOM.
''' Tidak mengandung sintaks query SQL; seluruh operasi query berada di masing-masing Model tabel.
''' </summary>
Public Class DashboardAdminController

    ''' <summary>
    ''' Mengambil ringkasan statistik Dasbor Admin dari database melalui Model tabel.
    ''' </summary>
    Public Shared Function GetDashboardStats() As AdminDashboardStatsModel
        Dim stats As New AdminDashboardStatsModel()

        Try
            Dim dtPeriode = PeriodeAkademikModel.GetActive()
            If dtPeriode.Rows.Count > 0 Then
                Dim row = dtPeriode.Rows(0)
                stats.PeriodeId = Convert.ToInt64(row("id"))
                stats.TahunAjaranAktif = row("tahun_ajaran").ToString()
                stats.SemesterAktif = row("semester").ToString().ToUpper()
                stats.StatusEdom = row("status_edom").ToString()
                If row("tanggal_buka_edom") IsNot DBNull.Value Then stats.TanggalBukaEdom = Convert.ToDateTime(row("tanggal_buka_edom"))
                If row("tanggal_tutup_edom") IsNot DBNull.Value Then stats.TanggalTutupEdom = Convert.ToDateTime(row("tanggal_tutup_edom"))
            Else
                stats.PeriodeId = 0
                stats.TahunAjaranAktif = "-"
                stats.SemesterAktif = "-"
                stats.StatusEdom = "tidak_ada_periode"
                stats.TanggalBukaEdom = Nothing
                stats.TanggalTutupEdom = Nothing
            End If

            stats.TotalMahasiswa = MahasiswaModel.GetTotalAktif()
            stats.TotalDosen = DosenModel.GetTotal()
            stats.TotalMataKuliah = MataKuliahModel.GetTotal()

            If stats.PeriodeId > 0 Then
                stats.TotalPengampuan = PengampuanModel.GetTotalByPeriode(stats.PeriodeId)
                stats.JumlahEvaluasiSelesai = EvaluasiModel.GetTotalSelesaiByPeriode(stats.PeriodeId)
                stats.JumlahEvaluasiDraft = EvaluasiModel.GetTotalDraftByPeriode(stats.PeriodeId)

                Dim totalKewajiban As Integer = PengampuanModel.GetTotalKewajibanEvaluasi(stats.PeriodeId)
                stats.JumlahEvaluasiBelum = Math.Max(0, totalKewajiban - (stats.JumlahEvaluasiSelesai + stats.JumlahEvaluasiDraft))

                If totalKewajiban > 0 Then
                    stats.PersenPartisipasi = Math.Round((stats.JumlahEvaluasiSelesai * 100.0) / totalKewajiban, 1)
                Else
                    stats.PersenPartisipasi = 0.0
                End If
            Else
                stats.TotalPengampuan = 0
                stats.JumlahEvaluasiSelesai = 0
                stats.JumlahEvaluasiDraft = 0
                stats.JumlahEvaluasiBelum = 0
                stats.PersenPartisipasi = 0.0
            End If

        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine("Error GetDashboardStats: " & ex.Message)
        End Try

        Return stats
    End Function

    ''' <summary>
    ''' Mengambil rekapitulasi pengisian EDOM per pengampuan untuk periode aktif melalui PengampuanModel.
    ''' </summary>
    Public Shared Function GetRekapPengisian(Optional periodeId As Long = -1) As List(Of RekapPengisianAdminModel)
        Dim list As New List(Of RekapPengisianAdminModel)()

        Try
            Dim targetPeriodeId As Long = periodeId
            If targetPeriodeId < 0 Then
                Dim dtActive = PeriodeAkademikModel.GetActive()
                targetPeriodeId = If(dtActive.Rows.Count > 0, Convert.ToInt64(dtActive.Rows(0)("id")), 0L)
            End If

            If targetPeriodeId <= 0 Then Return list

            Dim dt = PengampuanModel.GetRekapPengisian(targetPeriodeId)
            For Each row As DataRow In dt.Rows
                list.Add(New RekapPengisianAdminModel With {
                    .PengampuanId = Convert.ToInt64(row("pengampuan_id")),
                    .NamaDosen = row("nama_dosen").ToString(),
                    .NipDosen = If(row("nip_dosen") Is DBNull.Value, "-", row("nip_dosen").ToString()),
                    .MataKuliah = row("mata_kuliah").ToString(),
                    .KodeMataKuliah = row("kode_mata_kuliah").ToString(),
                    .Kelas = row("kelas").ToString(),
                    .JumlahPeserta = If(row("jumlah_peserta") Is DBNull.Value, 0, Convert.ToInt32(row("jumlah_peserta"))),
                    .JumlahResponden = If(row("jumlah_responden") Is DBNull.Value, 0, Convert.ToInt32(row("jumlah_responden"))),
                    .PersenTerisi = If(row("persen_terisi") Is DBNull.Value, 0.0, Convert.ToDouble(row("persen_terisi")))
                })
            Next
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine("Error GetRekapPengisian: " & ex.Message)
        End Try

        Return list
    End Function

End Class
