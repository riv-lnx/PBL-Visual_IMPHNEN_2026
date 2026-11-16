''' <summary>
''' Controller untuk Hasil EDOM pada sisi Dosen (Menu: Hasil EDOM).
''' Mengatur pemuatan data hasil kuesioner dan detail per butir pertanyaan untuk dosen.
''' Tidak mengandung sintaks query SQL; seluruh operasi query berada di EvaluasiJawabanModel dan PengampuanModel.
''' </summary>
Public Class HasilEdomDosenController

    Public Shared Function GetDaftarPengampuan(dosenId As Long) As List(Of DosenPengampuanItemModel)
        Return DashboardDosenController.GetDaftarPengampuan(dosenId)
    End Function

    Public Shared Function GetDetailHasilButir(pengampuanId As Long) As List(Of DosenHasilButirModel)
        Dim list As New List(Of DosenHasilButirModel)()

        Try
            Dim dt = EvaluasiJawabanModel.GetDetailSkorButir(pengampuanId)
            For Each row As DataRow In dt.Rows
                list.Add(New DosenHasilButirModel With {
                    .NomorButir = Convert.ToInt32(row("nomor")),
                    .Kompetensi = row("kompetensi").ToString(),
                    .Pertanyaan = row("pertanyaan").ToString(),
                    .SkorRataRata = Convert.ToDouble(row("skor"))
                })
            Next
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine("Error GetDetailHasilButir Dosen: " & ex.Message)
        End Try

        Return list
    End Function

    Public Shared Function GetDaftarKomentarPengampuan(pengampuanId As Long) As List(Of KomentarEdomModel)
        Dim list As New List(Of KomentarEdomModel)()
        Try
            Dim dt = EvaluasiModel.GetKomentarByPengampuan(pengampuanId)
            For Each row As DataRow In dt.Rows
                list.Add(New KomentarEdomModel With {
                    .Id = Convert.ToInt64(row("id")),
                    .Komentar = row("komentar").ToString(),
                    .DikirimPada = Convert.ToDateTime(row("dikirim_pada")),
                    .Kelas = row("kelas").ToString(),
                    .MataKuliah = row("mata_kuliah").ToString(),
                    .KodeMataKuliah = If(dt.Columns.Contains("kode_mata_kuliah") AndAlso row("kode_mata_kuliah") IsNot DBNull.Value, row("kode_mata_kuliah").ToString(), "")
                })
            Next
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine("Error GetDaftarKomentarPengampuan: " & ex.Message)
        End Try
        Return list
    End Function

End Class
