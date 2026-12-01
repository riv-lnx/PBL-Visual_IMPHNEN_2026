Imports System.IO
Imports System.Text
Imports System.Threading.Tasks

''' <summary>
''' Controller untuk Hasil EDOM pada sisi Admin (Menu: Hasil EDOM).
''' Mengatur pemuatan hasil evaluasi tingkat Dosen dan rincian per Pengampuan/Mata Kuliah,
''' perhitungan predikat nilai, dan ekspor data CSV.
''' </summary>
Public Class HasilEdomAdminController

    ''' <summary>
    ''' Mengambil daftar ringkasan evaluasi dosen (1 baris per Dosen) untuk periode aktif (atau periodeId tertentu).
    ''' Skor dosen dihitung sebagai rata-rata berbobot jumlah responden mahasiswa dari 4 kompetensi EDOM.
    ''' </summary>
    Public Shared Function GetDaftarRingkasanDosen(Optional periodeId As Long = -1, Optional keyword As String = "") As List(Of RingkasanDosenHasilEdomModel)
        Dim mapDosen As New Dictionary(Of Long, RingkasanDosenHasilEdomModel)()

        Dim targetPeriodeId As Long = periodeId
        If targetPeriodeId < 0 Then
            targetPeriodeId = PeriodeAkademikModel.GetActivePeriodeId()
        End If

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

        ' 2. Muat hasil rekapitulasi pengampuan pada periode aktif (lewati jika tidak ada periode aktif)
        If periodeId = 0 OrElse targetPeriodeId > 0 Then
            Try
                Dim dtRekap = HasilEdomModel.GetHasilRekapitulasi(If(periodeId = 0, 0L, targetPeriodeId))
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
                        .PeriodeAkademikId = If(dtRekap.Columns.Contains("periode_akademik_id") AndAlso row("periode_akademik_id") IsNot DBNull.Value, Convert.ToInt64(row("periode_akademik_id")), targetPeriodeId),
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
                        .NilaiFuzzy = If(dtRekap.Columns.Contains("nilai_fuzzy") AndAlso row("nilai_fuzzy") IsNot DBNull.Value, CType(Convert.ToDouble(row("nilai_fuzzy")), Double?), Nothing),
                        .KategoriFuzzy = If(dtRekap.Columns.Contains("kategori_fuzzy") AndAlso row("kategori_fuzzy") IsNot DBNull.Value, row("kategori_fuzzy").ToString(), ""),
                        .DetailFuzzyJson = If(dtRekap.Columns.Contains("detail_fuzzy") AndAlso row("detail_fuzzy") IsNot DBNull.Value, row("detail_fuzzy").ToString(), ""),
                        .FuzzyPedagogik = If(dtRekap.Columns.Contains("fuzzy_pedagogik") AndAlso row("fuzzy_pedagogik") IsNot DBNull.Value, CType(Convert.ToDouble(row("fuzzy_pedagogik")), Double?), Nothing),
                        .FuzzyProfesional = If(dtRekap.Columns.Contains("fuzzy_profesional") AndAlso row("fuzzy_profesional") IsNot DBNull.Value, CType(Convert.ToDouble(row("fuzzy_profesional")), Double?), Nothing),
                        .FuzzyKepribadian = If(dtRekap.Columns.Contains("fuzzy_kepribadian") AndAlso row("fuzzy_kepribadian") IsNot DBNull.Value, CType(Convert.ToDouble(row("fuzzy_kepribadian")), Double?), Nothing),
                        .FuzzySosial = If(dtRekap.Columns.Contains("fuzzy_sosial") AndAlso row("fuzzy_sosial") IsNot DBNull.Value, CType(Convert.ToDouble(row("fuzzy_sosial")), Double?), Nothing),
                        .IsDikonfirmasi = If(dtRekap.Columns.Contains("is_dikonfirmasi") AndAlso row("is_dikonfirmasi") IsNot DBNull.Value, Convert.ToInt32(row("is_dikonfirmasi")) = 1, False)
                    }
                    pDetail.KategoriPedagogik = FuzzyEngine.ExtractKategoriKompetensi(pDetail.DetailFuzzyJson, "A", pDetail.SkorPedagogikTampil)
                    pDetail.KategoriProfesional = FuzzyEngine.ExtractKategoriKompetensi(pDetail.DetailFuzzyJson, "B", pDetail.SkorProfesionalTampil)
                    pDetail.KategoriKepribadian = FuzzyEngine.ExtractKategoriKompetensi(pDetail.DetailFuzzyJson, "C", pDetail.SkorKepribadianTampil)
                    pDetail.KategoriSosial = FuzzyEngine.ExtractKategoriKompetensi(pDetail.DetailFuzzyJson, "D", pDetail.SkorSosialTampil)
                    pDetail.Predikat = If(pDetail.HasFuzzy AndAlso Not String.IsNullOrWhiteSpace(pDetail.KategoriFuzzy), pDetail.KategoriFuzzy, TentukanPredikat(pDetail.SkorRataRata))
                    pDetail.Kategori = pDetail.Predikat

                    dosenRingkas.DaftarPengampuan.Add(pDetail)
                Next
            Catch ex As Exception
                System.Diagnostics.Debug.WriteLine("Error muat pengampuan di Hasil EDOM: " & ex.Message)
            End Try
        End If

        ' 3. Hitung agregasi untuk setiap dosen (akumulasi berbobot responden mahasiswa)
        Dim listResult As New List(Of RingkasanDosenHasilEdomModel)()
        For Each d In mapDosen.Values
            d.JumlahPengampuan = d.DaftarPengampuan.Count
            d.TotalResponden = d.DaftarPengampuan.Sum(Function(p) p.JumlahResponden)
            d.TotalPeserta = d.DaftarPengampuan.Sum(Function(p) p.JumlahPeserta)
            d.IsDikonfirmasi = d.DaftarPengampuan.Count > 0 AndAlso d.DaftarPengampuan.All(Function(p) p.IsDikonfirmasi)

            Dim pengampuanBernilai = d.DaftarPengampuan.Where(Function(p) p.SkorRataRata > 0 AndAlso p.JumlahResponden > 0).ToList()
            Dim totalRespBernilai As Integer = pengampuanBernilai.Sum(Function(p) p.JumlahResponden)
            If totalRespBernilai > 0 Then
                Dim totalAkumulasi As Double = pengampuanBernilai.Sum(Function(p) p.SkorRataRata * p.JumlahResponden)
                d.SkorRataRata = Math.Round(totalAkumulasi / totalRespBernilai, 2)
            Else
                d.SkorRataRata = 0.0
            End If

            ' Agregasi Nilai Fuzzy Python berbobot responden mahasiswa
            Dim pengampuanFuzzy = d.DaftarPengampuan.Where(Function(p) p.HasFuzzy AndAlso p.JumlahResponden > 0).ToList()
            Dim totalRespFuzzy As Integer = pengampuanFuzzy.Sum(Function(p) p.JumlahResponden)
            If totalRespFuzzy > 0 Then
                Dim totalAkumulasiFuzzy As Double = pengampuanFuzzy.Sum(Function(p) p.NilaiFuzzy.Value * p.JumlahResponden)
                d.NilaiFuzzyRataRata = Math.Round(totalAkumulasiFuzzy / totalRespFuzzy, 2)
                If pengampuanFuzzy.Count = 1 AndAlso Not String.IsNullOrWhiteSpace(pengampuanFuzzy(0).KategoriFuzzy) Then
                    d.KategoriFuzzy = pengampuanFuzzy(0).KategoriFuzzy
                Else
                    d.KategoriFuzzy = FuzzyEngine.KategoriDariSkor100(d.NilaiFuzzyRataRata)
                End If
                d.Predikat = d.KategoriFuzzy
            Else
                d.NilaiFuzzyRataRata = 0.0
                d.KategoriFuzzy = ""
                d.Predikat = TentukanPredikat(d.SkorRataRata)
            End If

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
    ''' Menghitung Fuzzy Logic Python dan mengirimkan hasil evaluasi satu mata kuliah ke akun dosen.
    ''' </summary>
    Public Shared Function KonfirmasiKirimKeDosen(pengampuanId As Long) As OperationResult
        Dim errMsg As String = ""
        Dim ok = HasilEdomModel.KonfirmasiDanKirimHasil(pengampuanId, errMsg)
        If ok Then
            Return OperationResult.Ok("Hasil EDOM (Fuzzy Logic) berhasil dihitung, dikonfirmasi, dan dikirim ke dosen.")
        Else
            Return OperationResult.Fail(If(String.IsNullOrWhiteSpace(errMsg), "Gagal mengonfirmasi hasil EDOM mata kuliah.", errMsg))
        End If
    End Function

    Public Shared Function KonfirmasiKirimKeDosenAsync(pengampuanId As Long) As Task(Of OperationResult)
        Return Task.Run(Function() KonfirmasiKirimKeDosen(pengampuanId))
    End Function

    ''' <summary>
    ''' Menghitung Fuzzy Logic Python (batch) dan mengirimkan seluruh hasil evaluasi dosen pada periode aktif ke akun dosen.
    ''' </summary>
    Public Shared Function KonfirmasiKirimSemuaDosen(dosenId As Long, Optional periodeId As Long = -1) As OperationResult
        Dim targetPeriodeId As Long = If(periodeId < 0, PeriodeAkademikModel.GetActivePeriodeId(), periodeId)
        Dim errMsg As String = ""
        Dim ok = HasilEdomModel.KonfirmasiDanKirimDosen(dosenId, targetPeriodeId, errMsg)
        If ok Then
            Return OperationResult.Ok("Seluruh hasil EDOM (Fuzzy Logic) berhasil dihitung, dikonfirmasi, dan dikirim ke akun dosen.")
        Else
            Return OperationResult.Fail(If(String.IsNullOrWhiteSpace(errMsg), "Gagal mengonfirmasi seluruh hasil EDOM dosen.", errMsg))
        End If
    End Function

    Public Shared Function KonfirmasiKirimSemuaDosenAsync(dosenId As Long, Optional periodeId As Long = -1) As Task(Of OperationResult)
        Return Task.Run(Function() KonfirmasiKirimSemuaDosen(dosenId, periodeId))
    End Function

    ''' <summary>
    ''' Menjalankan perhitungan Fuzzy Logic Python untuk seluruh pengampuan terevaluasi pada periode aktif.
    ''' </summary>
    Public Shared Function HitungFuzzySemuaPeriodeAktif() As OperationResult
        Dim activePeriodeId As Long = PeriodeAkademikModel.GetActivePeriodeId()
        If activePeriodeId <= 0 Then
            Return OperationResult.Fail("Belum ada periode akademik yang aktif. Aktifkan periode terlebih dahulu di menu Data Akademik.")
        End If

        Dim jumlahSukses As Integer = 0
        Dim errMsg As String = ""
        Dim ok = HasilEdomModel.HitungDanSimpanFuzzyPeriode(activePeriodeId, jumlahSukses, errMsg)
        If ok Then
            Return OperationResult.Ok("Perhitungan Fuzzy Logic berhasil diproses & disimpan untuk " & jumlahSukses & " kelas pengampuan.")
        Else
            Return OperationResult.Fail(If(String.IsNullOrWhiteSpace(errMsg), "Gagal memproses Fuzzy Logic periode aktif.", errMsg))
        End If
    End Function

    Public Shared Function HitungFuzzySemuaPeriodeAktifAsync() As Task(Of OperationResult)
        Return Task.Run(Function() HitungFuzzySemuaPeriodeAktif())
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
                            FormatSkor100(p.SkorPedagogikTampil),
                            FormatSkor100(p.SkorProfesionalTampil),
                            FormatSkor100(p.SkorKepribadianTampil),
                            FormatSkor100(p.SkorSosialTampil),
                            FormatSkor100(p.NilaiEdomTampil),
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

    ''' <summary>Mengambil daftar komentar mahasiswa untuk seorang dosen pada periode aktif.</summary>
    Public Shared Function GetDaftarKomentarDosen(dosenId As Long, Optional periodeId As Long = -1) As List(Of KomentarEdomModel)
        Dim list As New List(Of KomentarEdomModel)()
        Try
            Dim targetPeriodeId As Long = If(periodeId < 0, PeriodeAkademikModel.GetActivePeriodeId(), periodeId)
            If periodeId < 0 AndAlso targetPeriodeId <= 0 Then Return list
            Dim dt = EvaluasiModel.GetKomentarByDosen(dosenId, targetPeriodeId)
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
                    FormatSkor100(p.SkorPedagogikTampil),
                    FormatSkor100(p.SkorProfesionalTampil),
                    FormatSkor100(p.SkorKepribadianTampil),
                    FormatSkor100(p.SkorSosialTampil),
                    FormatSkor100(p.NilaiEdomTampil),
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
