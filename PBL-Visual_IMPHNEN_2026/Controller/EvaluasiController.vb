''' <summary>
''' Pengisian EDOM oleh mahasiswa.
'''
''' SEKARANG: memakai data contoh di memori (hilang saat aplikasi ditutup) supaya tampilan bisa dicoba tanpa database.
''' NANTI    : isi tiap fungsi diganti query ke database. Nama fungsi dan tipe kembaliannya dipertahankan,
'''            jadi halaman (View) tidak perlu diubah.
'''
'''   GetTugas()      -> SELECT * FROM v_tugas_evaluasi WHERE mahasiswa_id = @id
'''   GetInstrumen()  -> kompetensi_edom + butir_edom milik periode_akademik.instrumen_edom_id
'''   GetJawaban()    -> evaluasi_jawaban
'''   SimpanDraft()   -> INSERT/UPDATE evaluasi (status 'draft') + evaluasi_jawaban
'''   Kirim()         -> UPDATE evaluasi SET status = 'selesai'  (trigger di database memeriksa semua butir terisi)
'''   GetRiwayat()    -> evaluasi 'selesai' dari semua periode
''' </summary>
Public Module EvaluasiController

    ' URUTAN DEKLARASI PENTING: field yang dipakai field lain harus dideklarasikan lebih dulu.
    Private ReadOnly _jawaban As New Dictionary(Of Long, Dictionary(Of Long, Integer))   ' pengampuanId -> (butirId -> nilai)
    Private ReadOnly _komentar As New Dictionary(Of Long, String)
    Private ReadOnly _dikirim As New Dictionary(Of Long, Date)
    Private ReadOnly _instrumen As List(Of KompetensiEdomModel) = BuatInstrumen()
    Private ReadOnly _tugas As List(Of TugasEvaluasiModel) = BuatTugasContoh()

#Region "Fungsi untuk halaman (View)"

    Public Function GetTugas() As List(Of TugasEvaluasiModel)
        Return _tugas.ToList()
    End Function

    Public Function GetTugasById(pengampuanId As Long) As TugasEvaluasiModel
        Return _tugas.FirstOrDefault(Function(t) t.PengampuanId = pengampuanId)
    End Function

    Public Function GetInstrumen() As List(Of KompetensiEdomModel)
        Return _instrumen
    End Function

    Public Function TotalButir() As Integer
        Return _instrumen.Sum(Function(k) k.Butir.Count)
    End Function

    ''' <summary>Label skala 1-5 (tabel skala_edom).</summary>
    Public Function GetSkala() As String()
        Return New String() {"Sangat Kurang", "Kurang", "Cukup", "Baik", "Sangat Baik"}
    End Function

    Public Function GetJawaban(pengampuanId As Long) As Dictionary(Of Long, Integer)
        Dim hasil As Dictionary(Of Long, Integer) = Nothing
        If _jawaban.TryGetValue(pengampuanId, hasil) Then
            Return New Dictionary(Of Long, Integer)(hasil)
        End If
        Return New Dictionary(Of Long, Integer)
    End Function

    Public Function GetKomentar(pengampuanId As Long) As String
        Dim teks As String = Nothing
        If _komentar.TryGetValue(pengampuanId, teks) Then Return teks
        Return ""
    End Function

    Public Sub SimpanDraft(pengampuanId As Long, jawaban As Dictionary(Of Long, Integer), komentar As String)
        Dim t As TugasEvaluasiModel = GetTugasById(pengampuanId)
        If t Is Nothing OrElse t.Status = "selesai" Then Return

        _jawaban(pengampuanId) = New Dictionary(Of Long, Integer)(jawaban)
        _komentar(pengampuanId) = komentar
        t.Status = If(jawaban.Count > 0 OrElse komentar.Trim() <> "", "draft", "belum")
    End Sub

    ''' <summary>Mengirim evaluasi. Mengembalikan "" bila berhasil, atau pesan kesalahan.</summary>
    Public Function Kirim(pengampuanId As Long, jawaban As Dictionary(Of Long, Integer), komentar As String) As String
        Dim t As TugasEvaluasiModel = GetTugasById(pengampuanId)
        If t Is Nothing Then Return "Data evaluasi tidak ditemukan."
        If t.Status = "selesai" Then Return "Evaluasi ini sudah dikirim."
        If jawaban.Count < TotalButir() Then Return "Semua butir wajib dijawab sebelum evaluasi dikirim."

        _jawaban(pengampuanId) = New Dictionary(Of Long, Integer)(jawaban)
        _komentar(pengampuanId) = komentar
        _dikirim(pengampuanId) = Date.Now
        t.Status = "selesai"
        Return ""
    End Function

    Public Function GetRiwayat() As List(Of RiwayatEvaluasiModel)
        Dim hasil As New List(Of RiwayatEvaluasiModel)

        For Each t As TugasEvaluasiModel In _tugas.Where(Function(x) x.Status = "selesai")
            hasil.Add(New RiwayatEvaluasiModel With {
                .TahunAjaran = "2026/2027", .Semester = "Ganjil",
                .NamaDosen = t.NamaDosen, .MataKuliah = t.MataKuliah, .Kelas = t.Kelas,
                .DikirimPada = _dikirim(t.PengampuanId)})
        Next

        ' Contoh periode sebelumnya
        hasil.Add(New RiwayatEvaluasiModel With {
            .TahunAjaran = "2025/2026", .Semester = "Genap", .NamaDosen = "Hendra Gunawan, M.Kom.",
            .MataKuliah = "Struktur Data", .Kelas = "TI-2A", .DikirimPada = New Date(2026, 6, 12, 10, 24, 0)})
        hasil.Add(New RiwayatEvaluasiModel With {
            .TahunAjaran = "2025/2026", .Semester = "Genap", .NamaDosen = "Rina Wulandari, M.Cs.",
            .MataKuliah = "Basis Data", .Kelas = "TI-2A", .DikirimPada = New Date(2026, 6, 12, 10, 31, 0)})
        hasil.Add(New RiwayatEvaluasiModel With {
            .TahunAjaran = "2025/2026", .Semester = "Ganjil", .NamaDosen = "Siti Rahmawati, M.Kom.",
            .MataKuliah = "Algoritma dan Pemrograman", .Kelas = "TI-1A", .DikirimPada = New Date(2026, 1, 15, 14, 5, 0)})

        Return hasil.OrderByDescending(Function(r) r.DikirimPada).ToList()
    End Function

    ''' <summary>Tambah butir kuesioner baru ke memori instrumen.</summary>
    Public Function TambahButir(kompetensiId As Long, nomor As Integer, pertanyaan As String) As Long
        Dim komp = _instrumen.FirstOrDefault(Function(k) k.Id = kompetensiId)
        If komp Is Nothing AndAlso _instrumen.Count > 0 Then komp = _instrumen(0)
        If komp Is Nothing Then Return 0

        Dim maxId As Long = 0
        For Each k In _instrumen
            For Each b In k.Butir
                If b.Id > maxId Then maxId = b.Id
            Next
        Next
        Dim newId As Long = maxId + 1

        komp.Butir.Add(New ButirEdomModel With {
            .Id = newId,
            .Nomor = If(nomor > 0, nomor, komp.Butir.Count + 1),
            .Pertanyaan = pertanyaan
        })
        Return newId
    End Function

    ''' <summary>Ubah pertanyaan butir kuesioner di memori instrumen.</summary>
    Public Function UbahButir(butirId As Long, kompetensiId As Long, nomor As Integer, pertanyaan As String) As Boolean
        Dim targetButir As ButirEdomModel = Nothing
        Dim oldKomp As KompetensiEdomModel = Nothing

        For Each k In _instrumen
            For Each b In k.Butir
                If b.Id = butirId Then
                    targetButir = b
                    oldKomp = k
                    Exit For
                End If
            Next
            If targetButir IsNot Nothing Then Exit For
        Next

        If targetButir Is Nothing Then Return False

        targetButir.Pertanyaan = pertanyaan
        If nomor > 0 Then targetButir.Nomor = nomor

        If oldKomp IsNot Nothing AndAlso oldKomp.Id <> kompetensiId Then
            Dim newKomp = _instrumen.FirstOrDefault(Function(k) k.Id = kompetensiId)
            If newKomp IsNot Nothing Then
                oldKomp.Butir.Remove(targetButir)
                newKomp.Butir.Add(targetButir)
            End If
        End If

        Return True
    End Function

    ''' <summary>Hapus butir kuesioner dari memori instrumen.</summary>
    Public Function HapusButir(butirId As Long) As Boolean
        For Each k In _instrumen
            Dim found = k.Butir.FirstOrDefault(Function(b) b.Id = butirId)
            If found IsNot Nothing Then
                k.Butir.Remove(found)
                Return True
            End If
        Next
        Return False
    End Function

#End Region

#Region "Data contoh (hapus saat sudah memakai database)"

    Private Function BuatTugasContoh() As List(Of TugasEvaluasiModel)
        Dim daftar As New List(Of TugasEvaluasiModel) From {
            BuatTugas(1, "Budi Santoso, M.T.", "TI301", "Pemrograman Visual", "TI-3A", "selesai"),
            BuatTugas(2, "Siti Rahmawati, M.Kom.", "TI302", "Kecerdasan Buatan", "TI-3A", "draft"),
            BuatTugas(3, "Andi Wijaya, M.T.", "TI303", "Basis Data Lanjut", "TI-3A", "belum"),
            BuatTugas(4, "Rina Wulandari, M.Cs.", "TI304", "Jaringan Komputer", "TI-3A", "belum"),
            BuatTugas(5, "Hendra Gunawan, M.Kom.", "TI305", "Rekayasa Perangkat Lunak", "TI-3A", "belum")
        }

        IsiJawabanContoh(1, TotalButir())   ' sudah selesai: semua butir terisi
        _dikirim(1) = Date.Now.AddDays(-1)
        IsiJawabanContoh(2, 11)             ' draft: baru sebagian
        Return daftar
    End Function

    Private Function BuatTugas(id As Long, dosen As String, kode As String, matkul As String,
                               kelas As String, status As String) As TugasEvaluasiModel
        Return New TugasEvaluasiModel With {
            .PengampuanId = id, .NamaDosen = dosen, .KodeMataKuliah = kode,
            .MataKuliah = matkul, .Kelas = kelas, .Status = status}
    End Function

    Private Sub IsiJawabanContoh(pengampuanId As Long, jumlah As Integer)
        Dim j As New Dictionary(Of Long, Integer)
        Dim n As Integer = 0
        For Each k As KompetensiEdomModel In _instrumen
            For Each b As ButirEdomModel In k.Butir
                If n >= jumlah Then Exit For
                j(b.Id) = 4 + (n Mod 2)
                n += 1
            Next
        Next
        _jawaban(pengampuanId) = j
    End Sub

    ''' <summary>27 butir, 4 kompetensi: sama dengan data awal di file SQL.</summary>
    Private Function BuatInstrumen() As List(Of KompetensiEdomModel)
        Dim daftar As New List(Of KompetensiEdomModel)

        daftar.Add(BuatKompetensi(1, "A", "Kompetensi Pedagogik", 1, New String() {
            "Kesiapan memberikan kuliah dan/atau praktek/praktikum",
            "Keteraturan dan ketertiban penyelenggaraan perkuliahan",
            "Kemampuan menghidupkan suasana kelas",
            "Kejelasan penyampaian materi dan jawaban terhadap pertanyaan di kelas",
            "Pemanfaatan media dan teknologi pembelajaran",
            "Keanekaragaman cara pengukuran/penilaian hasil belajar",
            "Pemberian umpan balik terhadap tugas/penilaian",
            "Kesesuaian materi ujian dan/atau tugas dengan tujuan mata kuliah",
            "Kesesuaian nilai yang diberikan dengan hasil belajar"}))

        daftar.Add(BuatKompetensi(2, "B", "Kompetensi Profesional", 10, New String() {
            "Kemampuan menjelaskan pokok bahasan/topik secara tepat sesuai Garis-garis Besar Pengajaran (GBPP) dan Satuan Acara Pengajaran (SAP)",
            "Kemampuan memberi contoh relevan dari konsep yang diajarkan berdasarkan Program Studi",
            "Kemampuan menjelaskan keterkaitan bidang/topik yang diajarkan dengan bidang/topik lain",
            "Kemampuan menjelaskan keterkaitan bidang/topik yang diajarkan dengan konteks kehidupan",
            "Penguasaan akan isu-isu mutakhir dalam bidang yang diajarkan (kemutakhiran bahan/referensi kuliah)",
            "Penggunaan hasil-hasil penelitian untuk meningkatkan kualitas perkuliahan",
            "Pelibatan mahasiswa dalam penelitian/kajian dan atau pengembangan/rekayasa/desain yang dilakukan dosen",
            "Kemampuan menggunakan beragam teknologi komunikasi"}))

        daftar.Add(BuatKompetensi(3, "C", "Kompetensi Kepribadian", 18, New String() {
            "Kewibawaan sebagai pribadi dosen",
            "Kearifan dalam mengambil keputusan",
            "Menjadi contoh dalam bersikap dan berperilaku",
            "Satu kata dan tindakan",
            "Kemampuan mengendalikan diri dalam berbagai situasi dan kondisi",
            "Adil dalam memperlakukan mahasiswa"}))

        daftar.Add(BuatKompetensi(4, "D", "Kompetensi Sosial", 24, New String() {
            "Kemampuan menyampaikan pendapat",
            "Kemampuan menerima kritik, saran, dan pendapat dari mahasiswa",
            "Mengenal dengan baik mahasiswa yang mengikuti kuliahnya",
            "Toleransi terhadap keberagaman mahasiswa"}))

        Return daftar
    End Function

    Private Function BuatKompetensi(id As Long, kode As String, nama As String,
                                    nomorAwal As Integer, pertanyaan As String()) As KompetensiEdomModel
        Dim k As New KompetensiEdomModel With {.Id = id, .Kode = kode, .Nama = nama}
        For i As Integer = 0 To pertanyaan.Length - 1
            Dim nomor As Integer = nomorAwal + i
            k.Butir.Add(New ButirEdomModel With {.Id = nomor, .Nomor = nomor, .Pertanyaan = pertanyaan(i)})
        Next
        Return k
    End Function

#End Region

End Module
