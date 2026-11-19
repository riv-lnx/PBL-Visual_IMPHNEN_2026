Imports System.IO
Imports System.Text

''' <summary>
''' Controller untuk Hasil EDOM pada sisi Dosen (Menu: Hasil EDOM).
''' Mengatur pemuatan data hasil evaluasi resmi per mata kuliah, capaian 4 kompetensi,
''' detail per butir pertanyaan kuesioner, masukan mahasiswa, serta ekspor CSV untuk dosen.
''' </summary>
Public Class HasilEdomDosenController

    ''' <summary>
    ''' Mengonversi nilai skala 1-5 ke skala 1-100 (misalnya 4.54 -> 90.8).
    ''' </summary>
    Public Shared Function KonversiSkor100(val As Double?) As Double
        If Not val.HasValue OrElse val.Value <= 0 Then Return 0.0
        If val.Value <= 5.0 Then
            Return Math.Round(val.Value * 20.0, 2)
        Else
            Return Math.Round(val.Value, 2)
        End If
    End Function

    ''' <summary>
    ''' Memformat skor ke format desimal skala 100 tanpa trailing zero berlebih (contoh: 90.8, 90.17, 90).
    ''' </summary>
    Public Shared Function FormatSkor100(val As Double?, Optional fallback As String = "-") As String
        If Not val.HasValue OrElse val.Value <= 0 Then Return fallback
        Dim skor100 = KonversiSkor100(val)
        Return skor100.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture)
    End Function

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

    ''' <summary>
    ''' Mengambil rekapitulasi lengkap hasil EDOM dosen per mata kuliah dari database
    ''' beserta rincian nilai 4 kompetensi (Pedagogik, Profesional, Kepribadian, Sosial).
    ''' </summary>
    Public Shared Function GetRekapHasilDosen(dosenId As Long) As List(Of HasilEdomDosenModel)
        Dim list As New List(Of HasilEdomDosenModel)()
        Try
            Dim dt = HasilEdomModel.GetHasilRekapitulasi(0)
            For Each row As DataRow In dt.Rows
                Dim dId As Long = Convert.ToInt64(row("dosen_id"))
                If dId <> dosenId Then Continue For

                Dim item As New HasilEdomDosenModel With {
                    .PengampuanId = Convert.ToInt64(row("pengampuan_id")),
                    .DosenId = dId,
                    .Nip = If(row("nip") Is DBNull.Value, "-", row("nip").ToString()),
                    .NamaDosen = row("nama_dosen").ToString(),
                    .KodeMataKuliah = If(dt.Columns.Contains("kode_mata_kuliah") AndAlso row("kode_mata_kuliah") IsNot DBNull.Value, row("kode_mata_kuliah").ToString(), ""),
                    .MataKuliah = row("mata_kuliah").ToString(),
                    .Kelas = row("kelas").ToString(),
                    .JumlahResponden = If(row("jumlah_responden") Is DBNull.Value, 0, Convert.ToInt32(row("jumlah_responden"))),
                    .JumlahMahasiswa = If(row("jumlah_responden") Is DBNull.Value, 0, Convert.ToInt32(row("jumlah_responden"))),
                    .JumlahPeserta = If(dt.Columns.Contains("jumlah_peserta") AndAlso row("jumlah_peserta") IsNot DBNull.Value, Convert.ToInt32(row("jumlah_peserta")), 0),
                    .SkorRataRata = If(row("skor") Is DBNull.Value, 0.0, Convert.ToDouble(row("skor"))),
                    .KompetensiPedagogik = If(dt.Columns.Contains("skor_pedagogik") AndAlso row("skor_pedagogik") IsNot DBNull.Value, Convert.ToDouble(row("skor_pedagogik")), 0.0),
                    .KompetensiProfesional = If(dt.Columns.Contains("skor_profesional") AndAlso row("skor_profesional") IsNot DBNull.Value, Convert.ToDouble(row("skor_profesional")), 0.0),
                    .KompetensiKepribadian = If(dt.Columns.Contains("skor_kepribadian") AndAlso row("skor_kepribadian") IsNot DBNull.Value, Convert.ToDouble(row("skor_kepribadian")), 0.0),
                    .KompetensiSosial = If(dt.Columns.Contains("skor_sosial") AndAlso row("skor_sosial") IsNot DBNull.Value, Convert.ToDouble(row("skor_sosial")), 0.0),
                    .IsDikonfirmasi = If(dt.Columns.Contains("is_dikonfirmasi") AndAlso row("is_dikonfirmasi") IsNot DBNull.Value, Convert.ToInt32(row("is_dikonfirmasi")) = 1, False)
                }
                item.NilaiEdom = item.SkorRataRata
                item.Predikat = DashboardDosenController.TentukanPredikat(item.SkorRataRata)
                list.Add(item)
            Next
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine("Error GetRekapHasilDosen: " & ex.Message)
        End Try

        Return list
    End Function

    ''' <summary>
    ''' Ekspor hasil EDOM dosen ke berkas CSV sesuai format output.png.
    ''' Header kolom: NAMA DOSEN,MATA KULIAH,KOMPETENSI PEDAGOGIK,KOMPETENSI PROFESIONAL,KOMPETENSI KEPRIBADIAN,KOMPETENSI SOSIAL,NILAI EDOM,JUMLAH MAHASISWA
    ''' </summary>
    Public Shared Function EksporCsvDosen(dosenId As Long, filePath As String, Optional pengampuanIdTerpilih As Long = 0) As OperationResult
        Try
            Dim rekapList = GetRekapHasilDosen(dosenId)
            If rekapList.Count = 0 Then
                Return OperationResult.Fail("Belum ada data evaluasi EDOM yang tersedia untuk diekspor.")
            End If

            ' Filter jika hanya ingin mengekspor satu pengampuan tertentu
            If pengampuanIdTerpilih > 0 Then
                rekapList = rekapList.Where(Function(x) x.PengampuanId = pengampuanIdTerpilih).ToList()
                If rekapList.Count = 0 Then
                    Return OperationResult.Fail("Mata kuliah terpilih belum memiliki data evaluasi.")
                End If
            End If

            Dim sb As New StringBuilder()
            ' Format kolom persis sesuai output.png
            sb.AppendLine("NAMA DOSEN,MATA KULIAH,KOMPETENSI PEDAGOGIK,KOMPETENSI PROFESIONAL,KOMPETENSI KEPRIBADIAN,KOMPETENSI SOSIAL,NILAI EDOM,JUMLAH MAHASISWA")

            For Each p In rekapList
                Dim namaDosen As String = p.NamaDosen.Replace("""", """""")
                Dim mkNama As String = p.MataKuliah.Replace("""", """""")
                Dim ped As String = FormatSkor100(p.KompetensiPedagogik, "0")
                Dim prof As String = FormatSkor100(p.KompetensiProfesional, "0")
                Dim kep As String = FormatSkor100(p.KompetensiKepribadian, "0")
                Dim sos As String = FormatSkor100(p.KompetensiSosial, "0")
                Dim nilaiEdom As String = FormatSkor100(p.SkorRataRata, "0")
                Dim jmlMhs As Integer = p.JumlahResponden

                sb.AppendLine(String.Format("""{0}"",""{1}"",{2},{3},{4},{5},{6},{7}",
                    namaDosen, mkNama, ped, prof, kep, sos, nilaiEdom, jmlMhs))
            Next

            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8)
            Return OperationResult.Ok("Hasil EDOM berhasil diekspor ke: " & Path.GetFileName(filePath))
        Catch ex As Exception
            Return OperationResult.Fail("Gagal mengekspor berkas CSV: " & ex.Message)
        End Try
    End Function

End Class