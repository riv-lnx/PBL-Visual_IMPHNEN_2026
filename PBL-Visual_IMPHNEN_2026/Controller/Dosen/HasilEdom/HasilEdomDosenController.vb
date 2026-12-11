Imports System.IO
Imports System.Text

''' <summary>
''' Controller untuk Hasil EDOM pada sisi Dosen (Menu: Hasil EDOM).
''' Mengatur pemuatan data hasil evaluasi resmi per mata kuliah, capaian 4 kompetensi,
''' detail per butir pertanyaan kuesioner, masukan mahasiswa, serta ekspor CSV untuk dosen.
''' </summary>
Public Class HasilEdomDosenController

    ''' <summary>
    ''' Nilai hasil sudah tersimpan pada skala 20-100.
    ''' </summary>
    Public Shared Function KonversiSkor100(val As Double?) As Double
        If Not val.HasValue Then Return 0.0
        Return Math.Round(val.Value, 2)
    End Function

    ''' <summary>
    ''' Memformat nilai skala 20-100 dengan dua angka desimal.
    ''' </summary>
    Public Shared Function FormatSkor100(val As Double?, Optional fallback As String = "-") As String
        If Not val.HasValue Then Return fallback
        Dim skor100 = KonversiSkor100(val)
        Return skor100.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)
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
                    .NomorButir = If(row("nomor") Is DBNull.Value, 0, Convert.ToInt32(row("nomor"))),
                    .Kompetensi = If(row("kompetensi") Is DBNull.Value, "-", row("kompetensi").ToString()),
                    .Pertanyaan = If(row("pertanyaan") Is DBNull.Value, "", row("pertanyaan").ToString()),
                    .SkorRataRata = If(row("skor") Is DBNull.Value, 0.0, Convert.ToDouble(row("skor")))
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
                    .Komentar = If(row("komentar") Is DBNull.Value, "", row("komentar").ToString()),
                    .DikirimPada = If(row("dikirim_pada") Is DBNull.Value, Date.Now, Convert.ToDateTime(row("dikirim_pada"))),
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
        If dosenId <= 0 Then Return list

        Try
            Dim activePeriodeId As Long = PeriodeAkademikModel.GetActivePeriodeId()
            If activePeriodeId <= 0 Then Return list

            Dim dt = HasilEdomModel.GetHasilRekapitulasi(activePeriodeId)
            For Each row As DataRow In dt.Rows
                Dim dId As Long = Convert.ToInt64(row("dosen_id"))
                If dId <> dosenId Then Continue For

                Dim isDikonfirmasi As Boolean = If(dt.Columns.Contains("is_dikonfirmasi") AndAlso row("is_dikonfirmasi") IsNot DBNull.Value, Convert.ToInt32(row("is_dikonfirmasi")) = 1, False)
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
                    .IsDikonfirmasi = isDikonfirmasi
                }

                ' Hanya muat skor & detail Fuzzy untuk hasil yang telah dipublikasi agar data belum resmi tidak bocor ke sisi Dosen
                If isDikonfirmasi Then
                    item.NilaiRataRata = If(dt.Columns.Contains("nilai_rata_rata") AndAlso row("nilai_rata_rata") IsNot DBNull.Value, CType(Convert.ToDouble(row("nilai_rata_rata")), Double?), Nothing)
                    item.SkorRataRata = If(row("skor") Is DBNull.Value, 0.0, Convert.ToDouble(row("skor")))
                    item.KompetensiPedagogik = If(dt.Columns.Contains("skor_pedagogik") AndAlso row("skor_pedagogik") IsNot DBNull.Value, Convert.ToDouble(row("skor_pedagogik")), 0.0)
                    item.KompetensiProfesional = If(dt.Columns.Contains("skor_profesional") AndAlso row("skor_profesional") IsNot DBNull.Value, Convert.ToDouble(row("skor_profesional")), 0.0)
                    item.KompetensiKepribadian = If(dt.Columns.Contains("skor_kepribadian") AndAlso row("skor_kepribadian") IsNot DBNull.Value, Convert.ToDouble(row("skor_kepribadian")), 0.0)
                    item.KompetensiSosial = If(dt.Columns.Contains("skor_sosial") AndAlso row("skor_sosial") IsNot DBNull.Value, Convert.ToDouble(row("skor_sosial")), 0.0)
                    item.NilaiFuzzy = If(dt.Columns.Contains("nilai_fuzzy") AndAlso row("nilai_fuzzy") IsNot DBNull.Value, CType(Convert.ToDouble(row("nilai_fuzzy")), Double?), Nothing)
                    item.KategoriFuzzy = If(dt.Columns.Contains("kategori_fuzzy") AndAlso row("kategori_fuzzy") IsNot DBNull.Value, row("kategori_fuzzy").ToString(), "")
                    item.DetailFuzzyJson = If(dt.Columns.Contains("detail_fuzzy") AndAlso row("detail_fuzzy") IsNot DBNull.Value, row("detail_fuzzy").ToString(), "")
                    item.FuzzyPedagogik = If(dt.Columns.Contains("fuzzy_pedagogik") AndAlso row("fuzzy_pedagogik") IsNot DBNull.Value, CType(Convert.ToDouble(row("fuzzy_pedagogik")), Double?), Nothing)
                    item.FuzzyProfesional = If(dt.Columns.Contains("fuzzy_profesional") AndAlso row("fuzzy_profesional") IsNot DBNull.Value, CType(Convert.ToDouble(row("fuzzy_profesional")), Double?), Nothing)
                    item.FuzzyKepribadian = If(dt.Columns.Contains("fuzzy_kepribadian") AndAlso row("fuzzy_kepribadian") IsNot DBNull.Value, CType(Convert.ToDouble(row("fuzzy_kepribadian")), Double?), Nothing)
                    item.FuzzySosial = If(dt.Columns.Contains("fuzzy_sosial") AndAlso row("fuzzy_sosial") IsNot DBNull.Value, CType(Convert.ToDouble(row("fuzzy_sosial")), Double?), Nothing)
                    item.KategoriPedagogik = FuzzyEngine.ExtractKategoriKompetensi(item.DetailFuzzyJson, "A")
                    item.KategoriProfesional = FuzzyEngine.ExtractKategoriKompetensi(item.DetailFuzzyJson, "B")
                    item.KategoriKepribadian = FuzzyEngine.ExtractKategoriKompetensi(item.DetailFuzzyJson, "C")
                    item.KategoriSosial = FuzzyEngine.ExtractKategoriKompetensi(item.DetailFuzzyJson, "D")
                    item.NilaiEdom = If(item.HasFuzzy, item.NilaiFuzzy, item.SkorRataRata)
                    item.Predikat = If(item.HasFuzzy AndAlso Not String.IsNullOrWhiteSpace(item.KategoriFuzzy), item.KategoriFuzzy, "-")
                    item.Kategori = item.Predikat
                Else
                    item.Predikat = "-"
                    item.Kategori = "-"
                End If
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

            ' Hanya hasil evaluasi yang sudah diverifikasi & dikirim oleh Admin yang boleh diekspor
            rekapList = rekapList.Where(Function(x) x.IsDikonfirmasi).ToList()
            If rekapList.Count = 0 Then
                Return OperationResult.Fail("Hasil evaluasi belum diverifikasi & dikirim oleh Admin sehingga belum dapat diekspor.")
            End If

            Dim sb As New StringBuilder()
            ' Format kolom persis sesuai output.png
            sb.AppendLine("NAMA DOSEN,MATA KULIAH,KOMPETENSI PEDAGOGIK,KOMPETENSI PROFESIONAL,KOMPETENSI KEPRIBADIAN,KOMPETENSI SOSIAL,NILAI EDOM,JUMLAH MAHASISWA")

            For Each p In rekapList
                Dim namaDosen As String = EscapeCsvText(p.NamaDosen)
                Dim mkNama As String = EscapeCsvText(p.MataKuliah)
                Dim ped As String = FormatSkor100(p.SkorPedagogikTampil, "0")
                Dim prof As String = FormatSkor100(p.SkorProfesionalTampil, "0")
                Dim kep As String = FormatSkor100(p.SkorKepribadianTampil, "0")
                Dim sos As String = FormatSkor100(p.SkorSosialTampil, "0")
                Dim nilaiEdom As String = FormatSkor100(p.NilaiEdomTampil, "0")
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

    Private Shared Function EscapeCsvText(value As String) As String
        Dim s As String = If(value, "")
        If s.Length > 0 AndAlso (s(0) = "="c OrElse s(0) = "+"c OrElse s(0) = "-"c OrElse s(0) = "@"c OrElse s(0) = ControlChars.Tab OrElse s(0) = ControlChars.Cr) Then
            s = "'" & s
        End If
        Return s.Replace("""", """""")
    End Function

End Class