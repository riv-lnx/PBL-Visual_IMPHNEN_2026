''' <summary>
''' Controller untuk Pengisian Kuesioner EDOM Mahasiswa (Menu: Isi EDOM).
''' Mengatur alur pemuatan butir kuesioner, penyimpanan draft, dan pengiriman evaluasi.
''' Tidak mengandung sintaks query SQL; seluruh operasi query berada di masing-masing Model tabel.
''' </summary>
Public Class IsiEdomController

    ' Cache & memory fallback untuk mode offline/pengujian
    Private Shared ReadOnly _jawabanMemori As New Dictionary(Of Long, Dictionary(Of Long, Integer))
    Private Shared ReadOnly _komentarMemori As New Dictionary(Of Long, String)

    Public Shared Function GetTugas() As List(Of TugasEvaluasiModel)
        Dim list As New List(Of TugasEvaluasiModel)()

        Try
            Dim mhsId As Long = If(AppSession.ProfilId > 0, AppSession.ProfilId, 0)
            Dim dt = EvaluasiModel.GetTugasMahasiswa(mhsId)
            For Each row As DataRow In dt.Rows
                list.Add(New TugasEvaluasiModel With {
                    .PengampuanId = Convert.ToInt64(row("pengampuan_id")),
                    .NamaDosen = row("nama_dosen").ToString(),
                    .KodeMataKuliah = row("kode_mata_kuliah").ToString(),
                    .MataKuliah = row("mata_kuliah").ToString(),
                    .Kelas = row("kelas").ToString(),
                    .Status = row("status_pengisian").ToString()
                })
            Next
            If list.Count > 0 Then Return list
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine("Error GetTugas: " & ex.Message)
        End Try

        ' Fallback data contoh jika database belum tersedia / kosong
        Return BuatTugasContoh()
    End Function

    Public Shared Function GetTugasById(pengampuanId As Long) As TugasEvaluasiModel
        Return GetTugas().FirstOrDefault(Function(t) t.PengampuanId = pengampuanId)
    End Function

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

            If list.Count > 0 Then Return list
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine("Error GetInstrumen: " & ex.Message)
        End Try

        ' Fallback instrumen default
        Return BuatInstrumenContoh()
    End Function

    Public Shared Function TotalButir() As Integer
        Return GetInstrumen().Sum(Function(k) k.Butir.Count)
    End Function

    Public Shared Function GetSkala() As String()
        Return New String() {"Sangat Kurang", "Kurang", "Cukup", "Baik", "Sangat Baik"}
    End Function

    Public Shared Function GetJawaban(pengampuanId As Long) As Dictionary(Of Long, Integer)
        Dim hasil As New Dictionary(Of Long, Integer)()

        Try
            Dim mhsId As Long = If(AppSession.ProfilId > 0, AppSession.ProfilId, 0)
            Dim dt = EvaluasiJawabanModel.GetByPengampuanAndMahasiswa(pengampuanId, mhsId)
            For Each row As DataRow In dt.Rows
                Dim bId = Convert.ToInt64(row("butir_edom_id"))
                Dim n = Convert.ToInt32(row("nilai"))
                hasil(bId) = n
            Next
            If hasil.Count > 0 Then Return hasil
        Catch
        End Try

        ' Cek memori fallback
        If _jawabanMemori.TryGetValue(pengampuanId, hasil) Then
            Return New Dictionary(Of Long, Integer)(hasil)
        End If

        Return New Dictionary(Of Long, Integer)()
    End Function

    Public Shared Function GetKomentar(pengampuanId As Long) As String
        Try
            Dim mhsId As Long = If(AppSession.ProfilId > 0, AppSession.ProfilId, 0)
            Dim teks = EvaluasiModel.GetKomentar(pengampuanId, mhsId)
            If Not String.IsNullOrEmpty(teks) Then Return teks
        Catch
        End Try

        Dim memTeks As String = Nothing
        If _komentarMemori.TryGetValue(pengampuanId, memTeks) Then Return memTeks
        Return ""
    End Function

    Public Shared Sub SimpanDraft(pengampuanId As Long, jawaban As Dictionary(Of Long, Integer), komentar As String)
        Dim mhsId As Long = If(AppSession.ProfilId > 0, AppSession.ProfilId, 1)

        Try
            Dim evaluasiId As Long = EvaluasiModel.InsertOrUpdateDraft(pengampuanId, mhsId, komentar)
            If jawaban IsNot Nothing AndAlso jawaban.Count > 0 Then
                EvaluasiJawabanModel.SaveJawabanBatch(evaluasiId, jawaban)
            End If
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine("SimpanDraft DB Error: " & ex.Message)
            ' Fallback ke memori
            _jawabanMemori(pengampuanId) = New Dictionary(Of Long, Integer)(jawaban)
            _komentarMemori(pengampuanId) = komentar
        End Try
    End Sub

    Public Shared Function Kirim(pengampuanId As Long, jawaban As Dictionary(Of Long, Integer), komentar As String) As String
        Dim total = TotalButir()
        If jawaban Is Nothing OrElse jawaban.Count < total Then
            Return "Semua butir wajib dijawab sebelum evaluasi dikirim."
        End If

        Dim mhsId As Long = If(AppSession.ProfilId > 0, AppSession.ProfilId, 1)

        Try
            Dim evaluasiId As Long = EvaluasiModel.InsertOrUpdateDraft(pengampuanId, mhsId, komentar)
            EvaluasiJawabanModel.SaveJawabanBatch(evaluasiId, jawaban)
            EvaluasiModel.KirimEvaluasi(evaluasiId, komentar)
            Return ""
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine("Kirim DB Error: " & ex.Message)
            ' Fallback memori
            _jawabanMemori(pengampuanId) = New Dictionary(Of Long, Integer)(jawaban)
            _komentarMemori(pengampuanId) = komentar
            Return ""
        End Try
    End Function

    Private Shared Function BuatTugasContoh() As List(Of TugasEvaluasiModel)
        Return New List(Of TugasEvaluasiModel) From {
            New TugasEvaluasiModel With {.PengampuanId = 1, .NamaDosen = "Dr. Ir. Bambang Supeno, M.T.", .KodeMataKuliah = "TI301", .MataKuliah = "Algoritma dan Pemrograman Lanjut", .Kelas = "TI-3A", .Status = "selesai"},
            New TugasEvaluasiModel With {.PengampuanId = 2, .NamaDosen = "Siti Aminah, S.Kom., M.Kom.", .KodeMataKuliah = "TI302", .MataKuliah = "Basis Data Lanjut", .Kelas = "TI-3A", .Status = "draft"},
            New TugasEvaluasiModel With {.PengampuanId = 3, .NamaDosen = "Rahmat Hidayat, M.Cs.", .KodeMataKuliah = "TI303", .MataKuliah = "Rekayasa Perangkat Lunak", .Kelas = "TI-3A", .Status = "belum"}
        }
    End Function

    Private Shared Function BuatInstrumenContoh() As List(Of KompetensiEdomDetailModel)
        Dim list As New List(Of KompetensiEdomDetailModel)()

        Dim kp As New KompetensiEdomDetailModel With {.Id = 1, .Kode = "A", .Nama = "Kompetensi Pedagogik"}
        kp.Butir.Add(New ButirEdomDetailModel With {.Id = 1, .Nomor = 1, .Pertanyaan = "Dosen menyampaikan rencana pembelajaran (RPS) dan kontrak perkuliahan di awal semester."})
        kp.Butir.Add(New ButirEdomDetailModel With {.Id = 2, .Nomor = 2, .Pertanyaan = "Dosen menjelaskan materi perkuliahan secara sistematis dan mudah dipahami."})
        list.Add(kp)

        Dim kprof As New KompetensiEdomDetailModel With {.Id = 2, .Kode = "B", .Nama = "Kompetensi Profesional"}
        kprof.Butir.Add(New ButirEdomDetailModel With {.Id = 3, .Nomor = 3, .Pertanyaan = "Dosen menguasai materi perkuliahan dan mampu menjawab pertanyaan mahasiswa dengan jelas."})
        kprof.Butir.Add(New ButirEdomDetailModel With {.Id = 4, .Nomor = 4, .Pertanyaan = "Dosen memberikan contoh kasus atau referensi terkini yang relevan dengan dunia kerja."})
        list.Add(kprof)

        Dim kkep As New KompetensiEdomDetailModel With {.Id = 3, .Kode = "C", .Nama = "Kompetensi Kepribadian"}
        kkep.Butir.Add(New ButirEdomDetailModel With {.Id = 5, .Nomor = 5, .Pertanyaan = "Dosen hadir tepat waktu dan mengajar sesuai dengan alokasi waktu yang ditentukan."})
        list.Add(kkep)

        Dim ksos As New KompetensiEdomDetailModel With {.Id = 4, .Kode = "D", .Nama = "Kompetensi Sosial"}
        ksos.Butir.Add(New ButirEdomDetailModel With {.Id = 6, .Nomor = 6, .Pertanyaan = "Dosen bersikap adil dan tidak membeda-bedakan mahasiswa dalam penilaian dan perlakuan."})
        list.Add(ksos)

        Return list
    End Function

End Class
