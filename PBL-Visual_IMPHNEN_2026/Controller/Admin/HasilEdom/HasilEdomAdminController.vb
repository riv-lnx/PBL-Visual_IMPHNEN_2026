Imports System.IO
Imports System.Text

''' <summary>
''' Controller untuk Hasil EDOM pada sisi Admin (Menu: Hasil EDOM).
''' Mengatur pemuatan hasil evaluasi tingkat Dosen dan rincian per Pengampuan/Mata Kuliah,
''' perhitungan predikat nilai, dan ekspor data CSV.
''' </summary>
Public Class HasilEdomAdminController

    ''' <summary>
    ''' Mengambil daftar ringkasan evaluasi dosen (1 baris per Dosen).
    ''' Mengagregasikan seluruh mata kuliah dan kelas yang diampu oleh masing-masing dosen.
    ''' </summary>
    Public Shared Function GetDaftarRingkasanDosen(Optional periodeId As Long = 0, Optional keyword As String = "") As List(Of RingkasanDosenHasilEdomModel)
        Dim mapDosen As New Dictionary(Of Long, RingkasanDosenHasilEdomModel)()

        ' 1. Muat seluruh data master dosen agar dosen yang belum ada pengampuan tetap terdaftar
        Try
            Dim dtDosen = DosenModel.GetAll("")
            For Each row As DataRow In dtDosen.Rows
                Dim dId As Long = Convert.ToInt64(row("dosen_id"))
                If Not mapDosen.ContainsKey(dId) Then
                    Dim item As New RingkasanDosenHasilEdomModel With {
                        .DosenId = dId,
                        .Nip = If(row("nip") Is DBNull.Value, "-", row("nip").ToString()),
                        .NamaDosen = row("nama").ToString(),
                        .Email = If(row("email") Is DBNull.Value, "-", row("email").ToString()),
                        .StatusAkun = If(row("status") Is DBNull.Value, "aktif", row("status").ToString()),
                        .JurusanId = If(dtDosen.Columns.Contains("jurusan_id") AndAlso row("jurusan_id") IsNot DBNull.Value, Convert.ToInt64(row("jurusan_id")), 0L),
                        .NamaJurusan = If(dtDosen.Columns.Contains("jurusan_nama") AndAlso row("jurusan_nama") IsNot DBNull.Value, row("jurusan_nama").ToString(), ""),
                        .ProgramStudiId = If(dtDosen.Columns.Contains("program_studi_id") AndAlso row("program_studi_id") IsNot DBNull.Value, Convert.ToInt64(row("program_studi_id")), 0L),
                        .NamaProdi = If(dtDosen.Columns.Contains("prodi_nama") AndAlso row("prodi_nama") IsNot DBNull.Value, row("prodi_nama").ToString(), "")
                    }
                    mapDosen(dId) = item
                End If
            Next
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine("Error muat master dosen di Hasil EDOM: " & ex.Message)
        End Try

        ' 2. Muat hasil rekapitulasi pengampuan dan pasangkan ke masing-masing dosen
        Try
            Dim dtRekap = HasilEdomModel.GetHasilRekapitulasi(periodeId)
            For Each row As DataRow In dtRekap.Rows
                Dim dId As Long = Convert.ToInt64(row("dosen_id"))
                Dim dosenRingkas As RingkasanDosenHasilEdomModel = Nothing

                If Not mapDosen.TryGetValue(dId, dosenRingkas) Then
                    dosenRingkas = New RingkasanDosenHasilEdomModel With {
                        .DosenId = dId,
                        .Nip = If(row("nip") Is DBNull.Value, "-", row("nip").ToString()),
                        .NamaDosen = row("nama_dosen").ToString(),
                        .NamaJurusan = If(dtRekap.Columns.Contains("jurusan_nama") AndAlso row("jurusan_nama") IsNot DBNull.Value, row("jurusan_nama").ToString(), ""),
                        .NamaProdi = If(dtRekap.Columns.Contains("prodi_nama") AndAlso row("prodi_nama") IsNot DBNull.Value, row("prodi_nama").ToString(), "")
                    }
                    mapDosen(dId) = dosenRingkas
                End If

                Dim pDetail As New HasilEdomDosenModel With {
                    .PengampuanId = Convert.ToInt64(row("pengampuan_id")),
                    .DosenId = dId,
                    .Nip = dosenRingkas.Nip,
                    .NamaDosen = dosenRingkas.NamaDosen,
                    .KodeMataKuliah = If(dtRekap.Columns.Contains("kode_mata_kuliah") AndAlso row("kode_mata_kuliah") IsNot DBNull.Value, row("kode_mata_kuliah").ToString(), ""),
                    .MataKuliah = row("mata_kuliah").ToString(),
                    .Kelas = row("kelas").ToString(),
                    .JumlahResponden = If(row("jumlah_responden") Is DBNull.Value, 0, Convert.ToInt32(row("jumlah_responden"))),
                    .JumlahMahasiswa = If(row("jumlah_responden") Is DBNull.Value, 0, Convert.ToInt32(row("jumlah_responden"))),
                    .JumlahPeserta = If(dtRekap.Columns.Contains("jumlah_peserta") AndAlso row("jumlah_peserta") IsNot DBNull.Value, Convert.ToInt32(row("jumlah_peserta")), 0),
                    .SkorRataRata = If(row("skor") Is DBNull.Value, 0.0, Convert.ToDouble(row("skor"))),
                    .KompetensiPedagogik = If(dtRekap.Columns.Contains("skor_pedagogik") AndAlso row("skor_pedagogik") IsNot DBNull.Value, Convert.ToDouble(row("skor_pedagogik")), 0.0),
                    .KompetensiProfesional = If(dtRekap.Columns.Contains("skor_profesional") AndAlso row("skor_profesional") IsNot DBNull.Value, Convert.ToDouble(row("skor_profesional")), 0.0),
                    .KompetensiKepribadian = If(dtRekap.Columns.Contains("skor_kepribadian") AndAlso row("skor_kepribadian") IsNot DBNull.Value, Convert.ToDouble(row("skor_kepribadian")), 0.0),
                    .KompetensiSosial = If(dtRekap.Columns.Contains("skor_sosial") AndAlso row("skor_sosial") IsNot DBNull.Value, Convert.ToDouble(row("skor_sosial")), 0.0),
                    .IsDikonfirmasi = If(dtRekap.Columns.Contains("is_dikonfirmasi") AndAlso row("is_dikonfirmasi") IsNot DBNull.Value, Convert.ToInt32(row("is_dikonfirmasi")) = 1, False)
                }
                pDetail.Predikat = TentukanPredikat(pDetail.SkorRataRata)

                dosenRingkas.DaftarPengampuan.Add(pDetail)
            Next
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine("Error muat pengampuan di Hasil EDOM: " & ex.Message)
        End Try

        ' 3. Hitung agregasi untuk setiap dosen
        Dim listResult As New List(Of RingkasanDosenHasilEdomModel)()
        For Each d In mapDosen.Values
            d.JumlahPengampuan = d.DaftarPengampuan.Count
            d.TotalResponden = d.DaftarPengampuan.Sum(Function(p) p.JumlahResponden)
            d.TotalPeserta = d.DaftarPengampuan.Sum(Function(p) p.JumlahPeserta)
            d.IsDikonfirmasi = d.DaftarPengampuan.Count > 0 AndAlso d.DaftarPengampuan.All(Function(p) p.IsDikonfirmasi)

            Dim pengampuanBernilai = d.DaftarPengampuan.Where(Function(p) p.SkorRataRata > 0).ToList()
            If pengampuanBernilai.Count > 0 Then
                d.SkorRataRata = Math.Round(pengampuanBernilai.Average(Function(p) p.SkorRataRata), 2)
            Else
                d.SkorRataRata = 0.0
            End If
            d.Predikat = TentukanPredikat(d.SkorRataRata)

            ' Filter pencarian
            If Not String.IsNullOrWhiteSpace(keyword) Then
                Dim kw = keyword.Trim().ToLower()
                Dim match = d.NamaDosen.ToLower().Contains(kw) OrElse
                            d.Nip.ToLower().Contains(kw) OrElse
                            d.NamaJurusan.ToLower().Contains(kw) OrElse
                            d.NamaProdi.ToLower().Contains(kw) OrElse
                            d.DaftarPengampuan.Any(Function(p) p.MataKuliah.ToLower().Contains(kw) OrElse p.Kelas.ToLower().Contains(kw))
                If Not match Then Continue For
            End If

            listResult.Add(d)
        Next

        ' Urutan default: Dosen dengan skor tertinggi ke terendah, lalu nama alfabetis
        Return listResult.OrderByDescending(Function(x) x.SkorRataRata).ThenBy(Function(x) x.NamaDosen).ToList()
    End Function

    ''' <summary>
    ''' Mengambil detail lengkap hasil EDOM untuk satu dosen tertentu.
    ''' </summary>
    Public Shared Function GetDetailHasilDosen(dosenId As Long, Optional periodeId As Long = 0) As RingkasanDosenHasilEdomModel
        Dim list = GetDaftarRingkasanDosen(periodeId)
        Return list.FirstOrDefault(Function(d) d.DosenId = dosenId)
    End Function

    Public Shared Function GetHasilEdom() As List(Of HasilEdomDosenModel)
        Dim list As New List(Of HasilEdomDosenModel)()

        Try
            Dim dt = HasilEdomModel.GetHasilRekapitulasi()
            For Each row As DataRow In dt.Rows
                Dim item As New HasilEdomDosenModel()
                item.PengampuanId = If(row("pengampuan_id") IsNot DBNull.Value, Convert.ToInt64(row("pengampuan_id")), Convert.ToInt64(row("dosen_id")))
                item.NamaDosen = row("nama_dosen").ToString()
                item.Nip = If(row("nip") Is DBNull.Value, "-", row("nip").ToString())
                item.MataKuliah = row("mata_kuliah").ToString()
                item.Kelas = row("kelas").ToString()
                item.JumlahResponden = If(row("jumlah_responden") Is DBNull.Value, 0, Convert.ToInt32(row("jumlah_responden")))
                item.SkorRataRata = If(row("skor") Is DBNull.Value, 0.0, Convert.ToDouble(row("skor")))
                item.Predikat = TentukanPredikat(item.SkorRataRata)

                list.Add(item)
            Next
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine("Error GetHasilEdom Admin: " & ex.Message)
        End Try

        Return list
    End Function

    Public Shared Function TentukanPredikat(skor As Double) As String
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

    ''' <summary>
    ''' Mengonfirmasi dan mengirimkan hasil evaluasi mata kuliah/pengampuan tertentu ke akun dosen.
    ''' </summary>
    Public Shared Function KonfirmasiKirimKeDosen(pengampuanId As Long) As OperationResult
        Dim ok = HasilEdomModel.KonfirmasiDanKirimHasil(pengampuanId)
        If ok Then
            Return OperationResult.Ok("Hasil EDOM mata kuliah berhasil dikonfirmasi dan dikirim ke dosen.")
        Else
            Return OperationResult.Fail("Gagal mengonfirmasi hasil EDOM mata kuliah.")
        End If
    End Function

    ''' <summary>
    ''' Mengonfirmasi dan mengirimkan seluruh hasil evaluasi dosen ke akun dosen.
    ''' </summary>
    Public Shared Function KonfirmasiKirimSemuaDosen(dosenId As Long, Optional periodeId As Long = 0) As OperationResult
        Dim ok = HasilEdomModel.KonfirmasiDanKirimDosen(dosenId, periodeId)
        If ok Then
            Return OperationResult.Ok("Seluruh hasil EDOM berhasil dikonfirmasi dan dikirim ke akun dosen.")
        Else
            Return OperationResult.Fail("Gagal mengonfirmasi seluruh hasil EDOM dosen.")
        End If
    End Function

    ''' <summary>
    ''' Mengonversi nilai skala 1-5 ke skala 1-100 (misalnya 4.54 -> 90.8).
    ''' Jika nilai sudah berada dalam skala > 5.0, nilai dipertahankan.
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
    Public Shared Function FormatSkor100(val As Double?) As String
        If Not val.HasValue OrElse val.Value <= 0 Then Return "0"
        Dim skor100 = KonversiSkor100(val)
        Return skor100.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture)
    End Function

    ''' <summary>Ekspor daftar hasil evaluasi dosen ke file CSV sesuai format output.png.</summary>
    Public Shared Function EksporRingkasanDosenCsv(data As List(Of RingkasanDosenHasilEdomModel), filePath As String) As OperationResult
        If data Is Nothing OrElse data.Count = 0 Then Return OperationResult.Fail("Tidak ada data untuk diekspor.")
        If String.IsNullOrWhiteSpace(filePath) Then Return OperationResult.Fail("Lokasi berkas ekspor tidak valid.")

        Try
            Dim sb As New StringBuilder()
            ' Format kolom persis seperti output.png:
            ' NAMA DOSEN,MATA KULIAH,KOMPETENSI PEDAGOGIK,KOMPETENSI PROFESIONAL,KOMPETENSI KEPRIBADIAN,KOMPETENSI SOSIAL,NILAI EDOM,JUMLAH MAHASISWA
            sb.AppendLine("NAMA DOSEN,MATA KULIAH,KOMPETENSI PEDAGOGIK,KOMPETENSI PROFESIONAL,KOMPETENSI KEPRIBADIAN,KOMPETENSI SOSIAL,NILAI EDOM,JUMLAH MAHASISWA")

            For Each dosen In data
                If dosen.DaftarPengampuan IsNot Nothing AndAlso dosen.DaftarPengampuan.Count > 0 Then
                    For Each p In dosen.DaftarPengampuan
                        sb.AppendLine(String.Format("""{0}"",""{1}"",{2},{3},{4},{5},{6},{7}",
                            dosen.NamaDosen.Replace("""", """"""),
                            p.MataKuliah.Replace("""", """"""),
                            FormatSkor100(p.KompetensiPedagogik),
                            FormatSkor100(p.KompetensiProfesional),
                            FormatSkor100(p.KompetensiKepribadian),
                            FormatSkor100(p.KompetensiSosial),
                            FormatSkor100(p.SkorRataRata),
                            p.JumlahResponden))
                    Next
                Else
                    sb.AppendLine(String.Format("""{0}"",""-"",0,0,0,0,0,0", dosen.NamaDosen.Replace("""", """""")))
                End If
            Next

            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8)
            Return OperationResult.Ok("Data hasil EDOM berhasil diekspor ke: " & Path.GetFileName(filePath))
        Catch ex As Exception
            Return OperationResult.Fail("Gagal mengekspor data: " & ex.Message)
        End Try
    End Function

    ''' <summary>Mengambil daftar komentar mahasiswa untuk seorang dosen.</summary>
    Public Shared Function GetDaftarKomentarDosen(dosenId As Long, Optional periodeId As Long = 0) As List(Of KomentarEdomModel)
        Dim list As New List(Of KomentarEdomModel)()
        Try
            Dim dt = EvaluasiModel.GetKomentarByDosen(dosenId, periodeId)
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
            System.Diagnostics.Debug.WriteLine("Error GetDaftarKomentarDosen: " & ex.Message)
        End Try
        Return list
    End Function

    ''' <summary>Ekspor detail rincian mata kuliah dan kelas dari satu dosen ke file CSV sesuai format output.png.</summary>
    Public Shared Function EksporDetailDosenCsv(dosen As RingkasanDosenHasilEdomModel, filePath As String) As OperationResult
        If dosen Is Nothing OrElse dosen.DaftarPengampuan.Count = 0 Then Return OperationResult.Fail("Tidak ada data pengampuan untuk diekspor.")
        If String.IsNullOrWhiteSpace(filePath) Then Return OperationResult.Fail("Lokasi berkas ekspor tidak valid.")

        Try
            Dim sb As New StringBuilder()
            ' Format kolom persis seperti output.png:
            ' NAMA DOSEN,MATA KULIAH,KOMPETENSI PEDAGOGIK,KOMPETENSI PROFESIONAL,KOMPETENSI KEPRIBADIAN,KOMPETENSI SOSIAL,NILAI EDOM,JUMLAH MAHASISWA
            sb.AppendLine("NAMA DOSEN,MATA KULIAH,KOMPETENSI PEDAGOGIK,KOMPETENSI PROFESIONAL,KOMPETENSI KEPRIBADIAN,KOMPETENSI SOSIAL,NILAI EDOM,JUMLAH MAHASISWA")

            For Each p In dosen.DaftarPengampuan
                sb.AppendLine(String.Format("""{0}"",""{1}"",{2},{3},{4},{5},{6},{7}",
                    dosen.NamaDosen.Replace("""", """"""),
                    p.MataKuliah.Replace("""", """"""),
                    FormatSkor100(p.KompetensiPedagogik),
                    FormatSkor100(p.KompetensiProfesional),
                    FormatSkor100(p.KompetensiKepribadian),
                    FormatSkor100(p.KompetensiSosial),
                    FormatSkor100(p.SkorRataRata),
                    p.JumlahResponden))
            Next

            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8)
            Return OperationResult.Ok("Detail hasil EDOM dosen " & dosen.NamaDosen & " berhasil diekspor.")
        Catch ex As Exception
            Return OperationResult.Fail("Gagal mengekspor data detail: " & ex.Message)
        End Try
    End Function

    Public Shared Function EksporHasilEdomCsv(data As List(Of HasilEdomDosenModel), filePath As String) As OperationResult
        If data Is Nothing OrElse data.Count = 0 Then Return OperationResult.Fail("Tidak ada data untuk diekspor.")
        If String.IsNullOrWhiteSpace(filePath) Then Return OperationResult.Fail("Lokasi berkas ekspor tidak valid.")

        Try
            Dim sb As New StringBuilder()
            ' Format kolom persis seperti output.png:
            ' NAMA DOSEN,MATA KULIAH,KOMPETENSI PEDAGOGIK,KOMPETENSI PROFESIONAL,KOMPETENSI KEPRIBADIAN,KOMPETENSI SOSIAL,NILAI EDOM,JUMLAH MAHASISWA
            sb.AppendLine("NAMA DOSEN,MATA KULIAH,KOMPETENSI PEDAGOGIK,KOMPETENSI PROFESIONAL,KOMPETENSI KEPRIBADIAN,KOMPETENSI SOSIAL,NILAI EDOM,JUMLAH MAHASISWA")

            For Each row In data
                sb.AppendLine(String.Format("""{0}"",""{1}"",{2},{3},{4},{5},{6},{7}",
                    row.NamaDosen.Replace("""", """"""),
                    row.MataKuliah.Replace("""", """"""),
                    FormatSkor100(row.KompetensiPedagogik),
                    FormatSkor100(row.KompetensiProfesional),
                    FormatSkor100(row.KompetensiKepribadian),
                    FormatSkor100(row.KompetensiSosial),
                    FormatSkor100(row.SkorRataRata),
                    row.JumlahResponden))
            Next

            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8)
            Return OperationResult.Ok("Data hasil EDOM berhasil diekspor ke: " & Path.GetFileName(filePath))
        Catch ex As Exception
            Return OperationResult.Fail("Gagal mengekspor data: " & ex.Message)
        End Try
    End Function

End Class
