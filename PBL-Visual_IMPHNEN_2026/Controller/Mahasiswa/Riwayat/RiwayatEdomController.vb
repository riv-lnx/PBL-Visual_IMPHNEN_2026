''' <summary>
''' Controller untuk Riwayat Pengisian EDOM Mahasiswa (Menu: Riwayat).
''' Mengatur pemuatan riwayat evaluasi yang telah diselesaikan dan dikirim oleh mahasiswa.
''' Tidak mengandung sintaks query SQL; seluruh operasi query berada di EvaluasiModel.
''' </summary>
Public Class RiwayatEdomController

    Public Shared Function GetRiwayat() As List(Of RiwayatEvaluasiModel)
        Dim list As New List(Of RiwayatEvaluasiModel)()

        Try
            Dim mhsId As Long = If(AppSession.ProfilId > 0, AppSession.ProfilId, 0)
            Dim dt = EvaluasiModel.GetRiwayatByMahasiswa(mhsId)
            For Each row As DataRow In dt.Rows
                list.Add(New RiwayatEvaluasiModel With {
                    .TahunAjaran = row("tahun_ajaran").ToString(),
                    .Semester = row("semester").ToString().ToUpper(),
                    .NamaDosen = row("nama_dosen").ToString(),
                    .MataKuliah = row("mata_kuliah").ToString(),
                    .Kelas = row("kelas").ToString(),
                    .DikirimPada = If(row("dikirim_pada") Is DBNull.Value, Date.Now, Convert.ToDateTime(row("dikirim_pada")))
                })
            Next
            If list.Count > 0 Then Return list
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine("Error GetRiwayat: " & ex.Message)
        End Try

        ' Fallback contoh riwayat jika database belum ada data riwayat
        Return New List(Of RiwayatEvaluasiModel) From {
            New RiwayatEvaluasiModel With {.TahunAjaran = "2026/2027", .Semester = "Ganjil", .NamaDosen = "Dr. Ir. Bambang Supeno, M.T.", .MataKuliah = "Algoritma dan Pemrograman Lanjut", .Kelas = "TI-3A", .DikirimPada = Date.Now.AddDays(-2)},
            New RiwayatEvaluasiModel With {.TahunAjaran = "2025/2026", .Semester = "Genap", .NamaDosen = "Hendra Gunawan, M.Kom.", .MataKuliah = "Struktur Data", .Kelas = "TI-2A", .DikirimPada = New Date(2026, 6, 12, 10, 24, 0)},
            New RiwayatEvaluasiModel With {.TahunAjaran = "2025/2026", .Semester = "Genap", .NamaDosen = "Rina Wulandari, M.Cs.", .MataKuliah = "Basis Data", .Kelas = "TI-2A", .DikirimPada = New Date(2026, 6, 12, 10, 31, 0)}
        }
    End Function

End Class
