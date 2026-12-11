Imports MySql.Data.MySqlClient
Imports System.Threading.Tasks

''' <summary>
''' Controller untuk Pengisian Kuesioner EDOM Mahasiswa (Menu: Isi EDOM & Dasbor Mahasiswa).
''' Mengatur alur pemuatan butir kuesioner dari database, penyimpanan draft, dan pengiriman evaluasi.
''' Terhubung murni ke database MySQL melalui EvaluasiModel, EvaluasiJawabanModel, InstrumenEdomModel,
''' KompetensiEdomModel, dan ButirEdomModel. Tanpa data dummy/mock.
''' </summary>
Public Class IsiEdomController

    ''' <summary>
    ''' Mengambil daftar penugasan evaluasi dosen untuk mahasiswa yang sedang login pada periode aktif/terbuka.
    ''' </summary>
    Public Shared Function GetTugas() As List(Of TugasEvaluasiModel)
        Dim list As New List(Of TugasEvaluasiModel)()

        Try
            Dim mhsId As Long = If(AppSession.ProfilId > 0, AppSession.ProfilId, 0)
            If mhsId > 0 Then
                Dim dt = EvaluasiModel.GetTugasMahasiswa(mhsId)
                For Each row As DataRow In dt.Rows
                    list.Add(New TugasEvaluasiModel With {
                        .PengampuanId = Convert.ToInt64(row("pengampuan_id")),
                        .NamaDosen = row("nama_dosen").ToString(),
                        .NipDosen = If(dt.Columns.Contains("nip_dosen") AndAlso row("nip_dosen") IsNot DBNull.Value, row("nip_dosen").ToString(), ""),
                        .KodeMataKuliah = row("kode_mata_kuliah").ToString(),
                        .MataKuliah = row("mata_kuliah").ToString(),
                        .Sks = If(dt.Columns.Contains("sks") AndAlso row("sks") IsNot DBNull.Value, Convert.ToInt32(row("sks")), 0),
                        .Kelas = row("kelas").ToString(),
                        .Status = row("status_pengisian").ToString()
                    })
                Next
            End If
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine("Error GetTugas: " & ex.Message)
        End Try

        Return list
    End Function

    Public Shared Function GetTugasById(pengampuanId As Long) As TugasEvaluasiModel
        Return GetTugas().FirstOrDefault(Function(t) t.PengampuanId = pengampuanId)
    End Function

    ''' <summary>
    ''' Mengambil instrumen kuesioner aktif berserta kompetensi dan seluruh butir pertanyaannya dari database.
    ''' </summary>
    Public Shared Function GetInstrumen() As List(Of KompetensiEdomDetailModel)
        Dim list As New List(Of KompetensiEdomDetailModel)()

        Try
            Dim instrumenId = InstrumenEdomModel.GetActiveInstrumenId()
            Dim dtKomp = KompetensiEdomModel.GetByInstrumenId(instrumenId)
            Dim kompIds As New List(Of Long)()

            For Each rKomp As DataRow In dtKomp.Rows
                Dim kId = Convert.ToInt64(rKomp("id"))
                kompIds.Add(kId)
                list.Add(New KompetensiEdomDetailModel With {
                    .Id = kId,
                    .Kode = rKomp("kode").ToString(),
                    .Nama = rKomp("nama").ToString()
                })
            Next

            If kompIds.Count > 0 Then
                Dim dtButir = ButirEdomModel.GetByKompetensiIds(kompIds)
                For Each rButir As DataRow In dtButir.Rows
                    Dim kId = Convert.ToInt64(rButir("kompetensi_edom_id"))
                    Dim targetKomp = list.FirstOrDefault(Function(x) x.Id = kId)
                    If targetKomp IsNot Nothing Then
                        targetKomp.Butir.Add(New ButirEdomDetailModel With {
                            .Id = Convert.ToInt64(rButir("id")),
                            .Nomor = Convert.ToInt32(rButir("nomor")),
                            .Pertanyaan = rButir("pertanyaan").ToString()
                        })
                    End If
                Next
            End If
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine("Error GetInstrumen: " & ex.Message)
        End Try

        Return list
    End Function

    Public Shared Function TotalButir() As Integer
        Return GetInstrumen().Sum(Function(k) k.Butir.Count)
    End Function

    ''' <summary>
    ''' Mengambil opsi skala penilaian resmi dari database (tabel skala_edom).
    ''' </summary>
    Public Shared Function GetSkala() As String()
        Return InstrumenEdomModel.GetSkala()
    End Function

    ''' <summary>
    ''' Mengambil jawaban butir kuesioner yang sudah tersimpan di database.
    ''' </summary>
    Public Shared Function GetJawaban(pengampuanId As Long) As Dictionary(Of Long, Integer)
        Dim hasil As New Dictionary(Of Long, Integer)()

        Try
            Dim mhsId As Long = If(AppSession.ProfilId > 0, AppSession.ProfilId, 0)
            If mhsId > 0 Then
                Dim dt = EvaluasiJawabanModel.GetByPengampuanAndMahasiswa(pengampuanId, mhsId)
                For Each row As DataRow In dt.Rows
                    Dim bId = Convert.ToInt64(row("butir_edom_id"))
                    Dim n = Convert.ToInt32(row("nilai"))
                    hasil(bId) = n
                Next
            End If
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine("Error GetJawaban: " & ex.Message)
        End Try

        Return hasil
    End Function

    ''' <summary>
    ''' Mengambil komentar / saran evaluasi yang tersimpan di database.
    ''' </summary>
    Public Shared Function GetKomentar(pengampuanId As Long) As String
        Try
            Dim mhsId As Long = If(AppSession.ProfilId > 0, AppSession.ProfilId, 0)
            If mhsId > 0 Then
                Return EvaluasiModel.GetKomentar(pengampuanId, mhsId)
            End If
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine("Error GetKomentar: " & ex.Message)
        End Try

        Return ""
    End Function

    ''' <summary>
    ''' Menyimpan draft evaluasi mahasiswa ke database MySQL secara transaksional.
    ''' </summary>
    Public Shared Sub SimpanDraft(pengampuanId As Long, jawaban As Dictionary(Of Long, Integer), komentar As String)
        Dim mhsId As Long = If(AppSession.ProfilId > 0, AppSession.ProfilId, 0)
        If mhsId <= 0 Then Return

        Dim periodeAktif = DataAkademikController.GetPeriodeAktif()
        If periodeAktif Is Nothing OrElse Not periodeAktif.IsPengisianDibuka Then Return

        Try
            Dim evaluasiId As Long = EvaluasiModel.InsertOrUpdateDraft(pengampuanId, mhsId, komentar)
            If jawaban IsNot Nothing AndAlso jawaban.Count > 0 Then
                EvaluasiJawabanModel.SaveJawabanBatch(evaluasiId, jawaban)
            End If
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine("SimpanDraft DB Error: " & ex.Message)
            Throw
        End Try
    End Sub

    ''' <summary>
    ''' Memvalidasi apakah periode aktif sedang membuka pengisian EDOM sesuai status dan rentang jadwal inklusif.
    ''' </summary>
    Private Shared Function ValidasiJadwalPengisian(periodeAktif As PeriodeAkademikDetailModel) As String
        If periodeAktif Is Nothing Then
            Return "Tidak ada periode akademik yang aktif saat ini."
        End If
        Dim statusNorm As String = If(periodeAktif.StatusEdom, "").Trim().ToLowerInvariant()
        If statusNorm <> "dibuka" Then
            Return "Pengisian EDOM sedang ditutup atau belum dibuka."
        End If
        If periodeAktif.TanggalBukaEdom.HasValue AndAlso Date.Today < periodeAktif.TanggalBukaEdom.Value.Date Then
            Return "Pengisian EDOM belum dimulai. Jadwal pengisian dibuka pada " &
                   periodeAktif.TanggalBukaEdom.Value.ToString("dd MMM yyyy") & "."
        End If
        If periodeAktif.TanggalTutupEdom.HasValue AndAlso Date.Today > periodeAktif.TanggalTutupEdom.Value.Date Then
            Return "Batas waktu pengisian EDOM telah berakhir pada " &
                   periodeAktif.TanggalTutupEdom.Value.ToString("dd MMM yyyy") & "."
        End If
        Return ""
    End Function

    ''' <summary>
    ''' Mengirim evaluasi final mahasiswa ke database MySQL (status menjadi 'selesai')
    ''' lalu menghitung dan menyimpan rata-rata nilai setiap kompetensi.
    ''' </summary>
    Public Shared Function Kirim(pengampuanId As Long, jawaban As Dictionary(Of Long, Integer), komentar As String) As String
        Dim periodeAktif = DataAkademikController.GetPeriodeAktif()
        Dim jadwalErr As String = ValidasiJadwalPengisian(periodeAktif)
        If jadwalErr <> "" Then
            Return jadwalErr
        End If

        Dim total = TotalButir()
        If total <= 0 Then
            Return "Instrumen EDOM tidak ditemukan atau gagal dimuat dari database."
        End If
        If jawaban Is Nothing OrElse jawaban.Count < total Then
            Return "Semua butir (" & total & " butir) wajib dijawab sebelum evaluasi dikirim."
        End If

        Dim mhsId As Long = If(AppSession.ProfilId > 0, AppSession.ProfilId, 0)
        If mhsId <= 0 Then
            Return "Sesi login mahasiswa tidak valid. Silakan login kembali."
        End If

        Try
            Dim evaluasiId As Long = EvaluasiModel.InsertOrUpdateDraft(pengampuanId, mhsId, komentar)
            EvaluasiJawabanModel.SaveJawabanBatch(evaluasiId, jawaban)
            If Not EvaluasiModel.KirimEvaluasi(evaluasiId, komentar) Then
                Return "Gagal mengubah status evaluasi menjadi selesai."
            End If

            Dim hasilErr As String = ""
            If Not HasilEdomModel.HitungDanSimpanRataRataKompetensi(pengampuanId, hasilErr) Then
                System.Diagnostics.Debug.WriteLine("Perhitungan hasil kompetensi gagal: " & hasilErr)
                Return "Evaluasi berhasil dikirim, tetapi perhitungan hasil kompetensi gagal: " & hasilErr
            End If
            If Not HasilEdomModel.HitungFuzzyOtomatis(pengampuanId, hasilErr) Then
                System.Diagnostics.Debug.WriteLine("Perhitungan fuzzy otomatis gagal: " & hasilErr)
                Return "Evaluasi dan rata-rata kompetensi berhasil disimpan, tetapi perhitungan fuzzy gagal: " & hasilErr
            End If

            Return ""
        Catch mex As MySqlException When mex.Number = 1644
            System.Diagnostics.Debug.WriteLine("Kirim Trigger DB Error: " & mex.Message)
            Return mex.Message
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine("Kirim DB Error: " & ex.Message)
            Return "Gagal mengirim evaluasi ke database: " & ex.Message
        End Try
    End Function

    Public Shared Function KirimAsync(pengampuanId As Long, jawaban As Dictionary(Of Long, Integer), komentar As String) As Task(Of String)
        Return Task.Run(Function() Kirim(pengampuanId, jawaban, komentar))
    End Function

End Class
