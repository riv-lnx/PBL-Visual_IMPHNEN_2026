Imports MySql.Data.MySqlClient

''' <summary>
''' Controller untuk Riwayat Pengisian EDOM Mahasiswa (Menu: Riwayat).
''' Mengatur pemuatan riwayat evaluasi yang telah diselesaikan dan dikirim oleh mahasiswa.
''' Terhubung murni ke database MySQL melalui EvaluasiModel. Tanpa data dummy/mock.
''' </summary>
Public Class RiwayatEdomController

    ''' <summary>
    ''' Mengambil seluruh riwayat pengisian evaluasi dosen yang telah dikirim oleh mahasiswa yang sedang login.
    ''' </summary>
    Public Shared Function GetRiwayat() As List(Of RiwayatEvaluasiModel)
        Dim list As New List(Of RiwayatEvaluasiModel)()

        Try
            Dim mhsId As Long = If(AppSession.ProfilId > 0, AppSession.ProfilId, 0)
            If mhsId > 0 Then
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
            End If
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine("Error GetRiwayat: " & ex.Message)
        End Try

        Return list
    End Function

End Class
