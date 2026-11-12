Imports MySql.Data.MySqlClient

''' <summary>
''' Controller untuk menangani logika bisnis dan query data pada halaman-halaman Admin,
''' termasuk operasi CRUD Akun Mahasiswa, Akun Dosen, Pengaturan Jadwal EDOM, dan Instrumen Kuesioner.
''' Mengambil data dari database MySQL dengan fallback data contoh (seed data dummy) jika database offline.
''' </summary>
Public Class AdminController

#Region "Cache / Memory State untuk Mode Offline"

    Private Shared ReadOnly _mhsDummy As New List(Of MahasiswaDetailModel) From {
        New MahasiswaDetailModel With {.MahasiswaId = 1, .AkunId = 5, .Nim = "2407411001", .Nama = "Mahasiswa Contoh 1", .Email = "mhs1@student.ac.id", .ProgramStudiId = 1, .NamaProdi = "Teknik Informatika", .KelasId = 1, .NamaKelas = "TI-3A", .Angkatan = 2024, .StatusAkun = "aktif", .StatusMahasiswa = "aktif"},
        New MahasiswaDetailModel With {.MahasiswaId = 2, .AkunId = 6, .Nim = "2407411002", .Nama = "Mahasiswa Contoh 2", .Email = "mhs2@student.ac.id", .ProgramStudiId = 1, .NamaProdi = "Teknik Informatika", .KelasId = 1, .NamaKelas = "TI-3A", .Angkatan = 2024, .StatusAkun = "aktif", .StatusMahasiswa = "aktif"},
        New MahasiswaDetailModel With {.MahasiswaId = 3, .AkunId = 7, .Nim = "2407411003", .Nama = "Mahasiswa Contoh 3", .Email = "mhs3@student.ac.id", .ProgramStudiId = 1, .NamaProdi = "Teknik Informatika", .KelasId = 1, .NamaKelas = "TI-3A", .Angkatan = 2024, .StatusAkun = "aktif", .StatusMahasiswa = "aktif"},
        New MahasiswaDetailModel With {.MahasiswaId = 4, .AkunId = 8, .Nim = "2407411004", .Nama = "Mahasiswa Contoh 4", .Email = "mhs4@student.ac.id", .ProgramStudiId = 1, .NamaProdi = "Teknik Informatika", .KelasId = 1, .NamaKelas = "TI-3A", .Angkatan = 2024, .StatusAkun = "aktif", .StatusMahasiswa = "aktif"},
        New MahasiswaDetailModel With {.MahasiswaId = 5, .AkunId = 9, .Nim = "2407411005", .Nama = "Mahasiswa Contoh 5", .Email = "mhs5@student.ac.id", .ProgramStudiId = 1, .NamaProdi = "Teknik Informatika", .KelasId = 2, .NamaKelas = "TI-3B", .Angkatan = 2024, .StatusAkun = "aktif", .StatusMahasiswa = "aktif"},
        New MahasiswaDetailModel With {.MahasiswaId = 6, .AkunId = 10, .Nim = "2407411006", .Nama = "Mahasiswa Contoh 6", .Email = "mhs6@student.ac.id", .ProgramStudiId = 1, .NamaProdi = "Teknik Informatika", .KelasId = 2, .NamaKelas = "TI-3B", .Angkatan = 2024, .StatusAkun = "aktif", .StatusMahasiswa = "aktif"}
    }

    Private Shared ReadOnly _dosenDummy As New List(Of DosenDetailModel) From {
        New DosenDetailModel With {.DosenId = 1, .AkunId = 2, .Nip = "198501012010011001", .Nama = "Dosen Contoh Satu", .Email = "dosen1@kampus.ac.id", .StatusAkun = "aktif"},
        New DosenDetailModel With {.DosenId = 2, .AkunId = 3, .Nip = "198702022011012002", .Nama = "Dosen Contoh Dua", .Email = "dosen2@kampus.ac.id", .StatusAkun = "aktif"},
        New DosenDetailModel With {.DosenId = 3, .AkunId = 4, .Nip = "199003032015011003", .Nama = "Dosen Contoh Tiga", .Email = "dosen3@kampus.ac.id", .StatusAkun = "aktif"}
    }

    Private Shared _periodeAktifDummy As New PeriodeAkademikModel With {
        .Id = 1,
        .TahunAjaran = "2026/2027",
        .Semester = "ganjil",
        .TanggalMulai = New Date(2026, 9, 1),
        .TanggalSelesai = New Date(2027, 1, 31),
        .Status = "aktif",
        .StatusEdom = "dibuka",
        .TanggalBukaEdom = New Date(2026, 11, 1),
        .TanggalTutupEdom = New Date(2026, 12, 20)
    }

#End Region

#Region "Dasbor Admin"

    ''' <summary>
    ''' Mengambil ringkasan statistik untuk Dasbor Admin.
    ''' </summary>
    Public Shared Function GetDashboardStats() As AdminDashboardStatsModel
        Dim stats As New AdminDashboardStatsModel()

        Try
            Dim dtPeriode = DBConnection.ExecuteQuery("SELECT id, tahun_ajaran, semester, status_edom, tanggal_buka_edom, tanggal_tutup_edom FROM periode_akademik WHERE status = 'aktif' LIMIT 1;")
            If dtPeriode.Rows.Count > 0 Then
                Dim row = dtPeriode.Rows(0)
                stats.PeriodeId = Convert.ToInt64(row("id"))
                stats.TahunAjaranAktif = row("tahun_ajaran").ToString()
                stats.SemesterAktif = row("semester").ToString().ToUpper()
                stats.StatusEdom = row("status_edom").ToString()
                If row("tanggal_buka_edom") IsNot DBNull.Value Then stats.TanggalBukaEdom = Convert.ToDateTime(row("tanggal_buka_edom"))
                If row("tanggal_tutup_edom") IsNot DBNull.Value Then stats.TanggalTutupEdom = Convert.ToDateTime(row("tanggal_tutup_edom"))
            End If

            Dim objMhs = DBConnection.ExecuteScalar("SELECT COUNT(*) FROM mahasiswa WHERE status_mahasiswa = 'aktif';")
            If objMhs IsNot Nothing AndAlso Not Convert.IsDBNull(objMhs) Then stats.TotalMahasiswa = Convert.ToInt32(objMhs)

            Dim objDosen = DBConnection.ExecuteScalar("SELECT COUNT(*) FROM dosen;")
            If objDosen IsNot Nothing AndAlso Not Convert.IsDBNull(objDosen) Then stats.TotalDosen = Convert.ToInt32(objDosen)

            Dim objMatkul = DBConnection.ExecuteScalar("SELECT COUNT(*) FROM mata_kuliah;")
            If objMatkul IsNot Nothing AndAlso Not Convert.IsDBNull(objMatkul) Then stats.TotalMataKuliah = Convert.ToInt32(objMatkul)

            Dim objPengampuan = DBConnection.ExecuteScalar("SELECT COUNT(*) FROM pengampuan;")
            If objPengampuan IsNot Nothing AndAlso Not Convert.IsDBNull(objPengampuan) Then stats.TotalPengampuan = Convert.ToInt32(objPengampuan)

            Dim objSelesai = DBConnection.ExecuteScalar("SELECT COUNT(*) FROM evaluasi WHERE status = 'selesai';")
            Dim objDraft = DBConnection.ExecuteScalar("SELECT COUNT(*) FROM evaluasi WHERE status = 'draft';")
            If objSelesai IsNot Nothing AndAlso Not Convert.IsDBNull(objSelesai) Then stats.JumlahEvaluasiSelesai = Convert.ToInt32(objSelesai)
            If objDraft IsNot Nothing AndAlso Not Convert.IsDBNull(objDraft) Then stats.JumlahEvaluasiDraft = Convert.ToInt32(objDraft)

            Dim totalKewajiban As Integer = stats.TotalMahasiswa * stats.TotalPengampuan
            If totalKewajiban > 0 Then
                stats.JumlahEvaluasiBelum = Math.Max(0, totalKewajiban - (stats.JumlahEvaluasiSelesai + stats.JumlahEvaluasiDraft))
                stats.PersenPartisipasi = Math.Round((stats.JumlahEvaluasiSelesai * 100.0) / totalKewajiban, 1)
            Else
                stats.JumlahEvaluasiBelum = 0
                stats.PersenPartisipasi = 0.0
            End If

            Return stats

        Catch ex As Exception
            Dim dummy = BuatStatsDummy()
            dummy.StatusEdom = _periodeAktifDummy.StatusEdom
            dummy.TanggalBukaEdom = _periodeAktifDummy.TanggalBukaEdom
            dummy.TanggalTutupEdom = _periodeAktifDummy.TanggalTutupEdom
            Return dummy
        End Try
    End Function

    ''' <summary>
    ''' Mengambil rekapitulasi pengisian EDOM per pengampuan dosen dari view v_rekap_pengisian.
    ''' </summary>
    Public Shared Function GetRekapPengisian() As List(Of RekapPengisianAdminModel)
        Dim list As New List(Of RekapPengisianAdminModel)()

        Try
            Dim sql As String = "SELECT pengampuan_id, nama_dosen, mata_kuliah, kelas, jumlah_peserta, jumlah_responden, persen_terisi " &
                                "FROM v_rekap_pengisian ORDER BY persen_terisi DESC, nama_dosen ASC;"
            Dim dt = DBConnection.ExecuteQuery(sql)

            For Each row As DataRow In dt.Rows
                Dim item As New RekapPengisianAdminModel()
                item.PengampuanId = Convert.ToInt64(row("pengampuan_id"))
                item.NamaDosen = row("nama_dosen").ToString()
                item.MataKuliah = row("mata_kuliah").ToString()
                item.Kelas = row("kelas").ToString()
                item.JumlahPeserta = If(row("jumlah_peserta") Is DBNull.Value, 0, Convert.ToInt32(row("jumlah_peserta")))
                item.JumlahResponden = If(row("jumlah_responden") Is DBNull.Value, 0, Convert.ToInt32(row("jumlah_responden")))
                item.PersenTerisi = If(row("persen_terisi") Is DBNull.Value, 0.0, Convert.ToDouble(row("persen_terisi")))
                list.Add(item)
            Next

            If list.Count > 0 Then Return list
        Catch
        End Try

        Return BuatRekapPengisianDummy()
    End Function

#End Region

#Region "Bantuan Koneksi & Pesan Error"

    ''' <summary>
    ''' Mengecek apakah database dapat dihubungi.
    ''' Bila TIDAK, operasi tulis memakai data memori (mode offline) supaya aplikasi tetap bisa dicoba.
    ''' Bila YA, kegagalan query dilaporkan apa adanya (tidak dianggap berhasil).
    ''' </summary>
    Private Shared Function DatabaseTersedia() As Boolean
        Dim pesan As String = ""
        Return DBConnection.TestConnection(pesan)
    End Function

    ''' <summary>Menerjemahkan error MySQL menjadi pesan yang mudah dipahami admin.</summary>
    Private Shared Function PesanErrorDb(ex As Exception, aksi As String) As String
        Dim mex As MySqlException = TryCast(ex, MySqlException)
        If mex IsNot Nothing Then
            Select Case mex.Number
                Case 1062 : Return aksi & " gagal: data yang sama (NIM/NIP/username/email/nomor) sudah terdaftar."
                Case 1451 : Return aksi & " gagal: data masih dipakai oleh data lain (mis. evaluasi, pengampuan, atau jawaban)." &
                                   vbCrLf & "Saran: ubah status menjadi Nonaktif sebagai pengganti hapus."
                Case 1452 : Return aksi & " gagal: data referensi (prodi / kelas / kompetensi) tidak ditemukan."
                Case 1644 : Return aksi & " ditolak oleh database: " & mex.Message      ' SIGNAL dari trigger
            End Select
        End If
        Return aksi & " gagal: " & ex.Message
    End Function

    ''' <summary>Menjalankan satu perintah SQL di dalam transaksi. Mengembalikan id baris terakhir yang di-INSERT.</summary>
    Private Shared Function JalankanDalamTransaksi(conn As MySqlConnection, trans As MySqlTransaction,
                                                   sql As String, ParamArray parameters() As MySqlParameter) As Long
        Using cmd As New MySqlCommand(sql, conn, trans)
            If parameters IsNot Nothing Then cmd.Parameters.AddRange(parameters)
            cmd.ExecuteNonQuery()
            Return cmd.LastInsertedId
        End Using
    End Function

    ''' <summary>Nilai NULL untuk teks kosong (dipakai kolom email yang boleh kosong).</summary>
    Private Shared Function NullJikaKosong(teks As String) As Object
        If String.IsNullOrWhiteSpace(teks) Then Return DBNull.Value
        Return teks.Trim()
    End Function

#End Region

#Region "Pengaturan Periode & Waktu EDOM"

    ''' <summary>
    ''' Mengambil data periode akademik aktif beserta waktu buka/tutup EDOM.
    ''' </summary>
    Public Shared Function GetPeriodeAktif() As PeriodeAkademikModel
        Try
            Dim dt = DBConnection.ExecuteQuery("SELECT id, tahun_ajaran, semester, tanggal_mulai, tanggal_selesai, status, status_edom, tanggal_buka_edom, tanggal_tutup_edom " &
                                              "FROM periode_akademik WHERE status = 'aktif' LIMIT 1;")
            If dt.Rows.Count > 0 Then
                Dim row = dt.Rows(0)
                Dim p As New PeriodeAkademikModel With {
                    .Id = Convert.ToInt64(row("id")),
                    .TahunAjaran = row("tahun_ajaran").ToString(),
                    .Semester = row("semester").ToString(),
                    .TanggalMulai = Convert.ToDateTime(row("tanggal_mulai")),
                    .TanggalSelesai = Convert.ToDateTime(row("tanggal_selesai")),
                    .Status = row("status").ToString(),
                    .StatusEdom = row("status_edom").ToString()
                }
                p.TanggalBukaEdom = If(row("tanggal_buka_edom") Is DBNull.Value, Nothing, CType(Convert.ToDateTime(row("tanggal_buka_edom")), Date?))
                p.TanggalTutupEdom = If(row("tanggal_tutup_edom") Is DBNull.Value, Nothing, CType(Convert.ToDateTime(row("tanggal_tutup_edom")), Date?))
                Return p
            End If
        Catch
        End Try

        Return _periodeAktifDummy
    End Function

    ''' <summary>
    ''' Mengatur status dan jadwal (tanggal buka / tutup) pengisian EDOM pada periode tertentu.
    ''' statusEdom: belum_dibuka | dibuka | ditutup | dipublikasi
    ''' </summary>
    Public Shared Function UpdateWaktuEdom(periodeId As Long, statusEdom As String, tglBuka As Date?, tglTutup As Date?) As OperationResult
        Dim cleanStatus As String = If(statusEdom, "").Trim().ToLower()

        ' --- Validasi ---
        Dim statusValid As String() = {"belum_dibuka", "dibuka", "ditutup", "dipublikasi"}
        If Not statusValid.Contains(cleanStatus) Then Return OperationResult.Fail("Status EDOM tidak dikenal.")
        If cleanStatus = "dibuka" AndAlso (Not tglBuka.HasValue OrElse Not tglTutup.HasValue) Then
            Return OperationResult.Fail("Tanggal buka dan tanggal tutup wajib diisi untuk membuka pengisian EDOM.")
        End If
        If tglBuka.HasValue AndAlso tglTutup.HasValue AndAlso tglTutup.Value.Date < tglBuka.Value.Date Then
            Return OperationResult.Fail("Tanggal tutup tidak boleh lebih awal dari tanggal buka.")
        End If

        ' --- Mode offline ---
        If Not DatabaseTersedia() Then
            _periodeAktifDummy.StatusEdom = cleanStatus
            _periodeAktifDummy.TanggalBukaEdom = tglBuka
            _periodeAktifDummy.TanggalTutupEdom = tglTutup
            Return OperationResult.Ok("Pengaturan EDOM berhasil disimpan (mode offline).")
        End If

        ' --- Simpan ke database ---
        Try
            Dim sql As String = "UPDATE periode_akademik SET status_edom = @status, " &
                                "tanggal_buka_edom = @tglBuka, tanggal_tutup_edom = @tglTutup " &
                                "WHERE id = @id;"

            Dim pBuka As Object = If(tglBuka.HasValue, CObj(tglBuka.Value), DBNull.Value)
            Dim pTutup As Object = If(tglTutup.HasValue, CObj(tglTutup.Value), DBNull.Value)

            DBConnection.ExecuteNonQuery(sql,
                                         New MySqlParameter("@status", cleanStatus),
                                         New MySqlParameter("@tglBuka", pBuka),
                                         New MySqlParameter("@tglTutup", pTutup),
                                         New MySqlParameter("@id", periodeId))

            Return OperationResult.Ok("Pengaturan waktu dan status EDOM berhasil disimpan.")
        Catch ex As Exception
            Return OperationResult.Fail(PesanErrorDb(ex, "Simpan pengaturan EDOM"))
        End Try
    End Function

#End Region

#Region "CRUD Akun Mahasiswa"

    ''' <summary>
    ''' Mengambil daftar akun mahasiswa untuk halaman khusus Akun Mahasiswa.
    ''' </summary>
    Public Shared Function GetDaftarMahasiswa(Optional keyword As String = "") As List(Of MahasiswaDetailModel)
        Dim list As New List(Of MahasiswaDetailModel)()

        Try
            Dim sql As String = "SELECT m.id AS mahasiswa_id, m.akun_id, m.nim, m.nama, a.email, " &
                                "m.program_studi_id, m.kelas_id, m.angkatan, a.status AS status_akun, m.status_mahasiswa, " &
                                "COALESCE(k.nama, '-') AS nama_kelas, COALESCE(ps.nama, '-') AS nama_prodi " &
                                "FROM mahasiswa m " &
                                "JOIN akun a ON m.akun_id = a.id " &
                                "LEFT JOIN kelas k ON m.kelas_id = k.id " &
                                "LEFT JOIN program_studi ps ON m.program_studi_id = ps.id " &
                                "ORDER BY m.nim ASC;"

            Dim dt = DBConnection.ExecuteQuery(sql)
            For Each row As DataRow In dt.Rows
                Dim item As New MahasiswaDetailModel With {
                    .MahasiswaId = Convert.ToInt64(row("mahasiswa_id")),
                    .AkunId = Convert.ToInt64(row("akun_id")),
                    .Nim = row("nim").ToString(),
                    .Nama = row("nama").ToString(),
                    .Email = If(row("email") Is DBNull.Value, "", row("email").ToString()),
                    .ProgramStudiId = If(row("program_studi_id") Is DBNull.Value, 0, Convert.ToInt64(row("program_studi_id"))),
                    .NamaProdi = row("nama_prodi").ToString(),
                    .KelasId = If(row("kelas_id") Is DBNull.Value, 0, Convert.ToInt64(row("kelas_id"))),
                    .NamaKelas = row("nama_kelas").ToString(),
                    .Angkatan = If(row("angkatan") Is DBNull.Value, 0, Convert.ToInt32(row("angkatan"))),
                    .StatusAkun = row("status_akun").ToString(),
                    .StatusMahasiswa = row("status_mahasiswa").ToString()
                }
                list.Add(item)
            Next

            Return FilterListMahasiswa(list, keyword)
        Catch
        End Try

        Return FilterListMahasiswa(_mhsDummy, keyword)
    End Function

    Private Shared Function FilterListMahasiswa(source As List(Of MahasiswaDetailModel), keyword As String) As List(Of MahasiswaDetailModel)
        If String.IsNullOrWhiteSpace(keyword) Then Return source.ToList()
        Dim kw As String = keyword.Trim().ToLower()
        Return source.Where(Function(m) m.Nim.ToLower().Contains(kw) OrElse
                                       m.Nama.ToLower().Contains(kw) OrElse
                                       m.Email.ToLower().Contains(kw) OrElse
                                       m.NamaKelas.ToLower().Contains(kw) OrElse
                                       m.NamaProdi.ToLower().Contains(kw)).ToList()
    End Function

    ''' <summary>Validasi isian mahasiswa. Mengembalikan "" bila valid, atau pesan kesalahan.</summary>
    Private Shared Function ValidasiMahasiswa(mhs As MahasiswaDetailModel, isNew As Boolean) As String
        If String.IsNullOrWhiteSpace(mhs.Nim) Then Return "NIM wajib diisi."
        If Not mhs.Nim.Trim().All(AddressOf Char.IsDigit) Then Return "NIM hanya boleh berisi angka."
        If String.IsNullOrWhiteSpace(mhs.Nama) Then Return "Nama mahasiswa wajib diisi."
        If Not String.IsNullOrWhiteSpace(mhs.Email) AndAlso Not mhs.Email.Contains("@") Then Return "Format email tidak valid."
        If mhs.ProgramStudiId <= 0 Then Return "Program studi wajib dipilih."
        If mhs.KelasId <= 0 Then Return "Kelas wajib dipilih."
        If mhs.Angkatan < 2000 OrElse mhs.Angkatan > Date.Today.Year + 1 Then Return "Tahun angkatan tidak valid."
        If Not String.IsNullOrEmpty(mhs.Password) AndAlso mhs.Password.Length < 6 Then Return "Password minimal 6 karakter."

        ' Cek NIM ganda di memori (mode offline)
        Dim ganda = _mhsDummy.Any(Function(x) x.Nim = mhs.Nim.Trim() AndAlso (isNew OrElse x.MahasiswaId <> mhs.MahasiswaId))
        If ganda AndAlso Not DatabaseTersedia() Then Return "NIM sudah terdaftar."
        Return ""
    End Function

    ''' <summary>
    ''' Menyimpan penambahan atau perubahan data mahasiswa beserta akunnya (username = NIM).
    ''' Password kosong: akun baru memakai "password123", akun lama tetap memakai password sebelumnya.
    ''' </summary>
    Public Shared Function SimpanMahasiswa(mhs As MahasiswaDetailModel, isNew As Boolean) As OperationResult
        Dim pesanValidasi As String = ValidasiMahasiswa(mhs, isNew)
        If pesanValidasi <> "" Then Return OperationResult.Fail(pesanValidasi)

        ' --- Mode offline ---
        If Not DatabaseTersedia() Then
            SyncDummyMahasiswa(mhs, isNew)
            Return OperationResult.Ok("Data mahasiswa berhasil disimpan (mode offline).")
        End If

        ' --- Simpan ke database (akun + mahasiswa dalam satu transaksi) ---
        Dim gantiPassword As Boolean = isNew OrElse Not String.IsNullOrEmpty(mhs.Password)
        Dim hashPassword As String = If(gantiPassword, PasswordHelper.HashPassword(If(String.IsNullOrEmpty(mhs.Password), "password123", mhs.Password)), "")

        Try
            Using conn = DBConnection.GetConnection()
                conn.Open()
                Using trans = conn.BeginTransaction()
                    If isNew Then
                        Dim newAkunId As Long = JalankanDalamTransaksi(conn, trans,
                            "INSERT INTO akun (username, email, password, tipe_profil, status) VALUES (@u, @e, @p, 'mahasiswa', @st);",
                            New MySqlParameter("@u", mhs.Nim.Trim()),
                            New MySqlParameter("@e", NullJikaKosong(mhs.Email)),
                            New MySqlParameter("@p", hashPassword),
                            New MySqlParameter("@st", mhs.StatusAkun.ToLower()))

                        JalankanDalamTransaksi(conn, trans,
                            "INSERT INTO mahasiswa (akun_id, tipe_profil, nim, nama, program_studi_id, kelas_id, angkatan, status_mahasiswa) " &
                            "VALUES (@aId, 'mahasiswa', @nim, @nama, @prodi, @kelas, @angkatan, @stm);",
                            New MySqlParameter("@aId", newAkunId),
                            New MySqlParameter("@nim", mhs.Nim.Trim()),
                            New MySqlParameter("@nama", mhs.Nama.Trim()),
                            New MySqlParameter("@prodi", mhs.ProgramStudiId),
                            New MySqlParameter("@kelas", mhs.KelasId),
                            New MySqlParameter("@angkatan", mhs.Angkatan),
                            New MySqlParameter("@stm", mhs.StatusMahasiswa.ToLower()))
                    Else
                        JalankanDalamTransaksi(conn, trans,
                            "UPDATE akun SET username = @u, email = @e, status = @st" &
                            If(gantiPassword, ", password = @p", "") & " WHERE id = @aId;",
                            New MySqlParameter("@u", mhs.Nim.Trim()),
                            New MySqlParameter("@e", NullJikaKosong(mhs.Email)),
                            New MySqlParameter("@st", mhs.StatusAkun.ToLower()),
                            New MySqlParameter("@p", hashPassword),
                            New MySqlParameter("@aId", mhs.AkunId))

                        JalankanDalamTransaksi(conn, trans,
                            "UPDATE mahasiswa SET nim = @nim, nama = @nama, program_studi_id = @prodi, " &
                            "kelas_id = @kelas, angkatan = @angkatan, status_mahasiswa = @stm WHERE id = @mId;",
                            New MySqlParameter("@nim", mhs.Nim.Trim()),
                            New MySqlParameter("@nama", mhs.Nama.Trim()),
                            New MySqlParameter("@prodi", mhs.ProgramStudiId),
                            New MySqlParameter("@kelas", mhs.KelasId),
                            New MySqlParameter("@angkatan", mhs.Angkatan),
                            New MySqlParameter("@stm", mhs.StatusMahasiswa.ToLower()),
                            New MySqlParameter("@mId", mhs.MahasiswaId))
                    End If

                    trans.Commit()      ' bila terjadi error sebelum baris ini, transaksi otomatis dibatalkan
                End Using
            End Using

            Return OperationResult.Ok("Data mahasiswa berhasil disimpan.")
        Catch ex As Exception
            Return OperationResult.Fail(PesanErrorDb(ex, "Simpan data mahasiswa"))
        End Try
    End Function

    ''' <summary>
    ''' Menghapus data mahasiswa dan akun yang terkait.
    ''' Ditolak database bila mahasiswa sudah memiliki data evaluasi.
    ''' </summary>
    Public Shared Function HapusMahasiswa(mahasiswaId As Long, akunId As Long) As OperationResult
        ' --- Mode offline ---
        If Not DatabaseTersedia() Then
            _mhsDummy.RemoveAll(Function(x) x.MahasiswaId = mahasiswaId)
            Return OperationResult.Ok("Akun mahasiswa berhasil dihapus (mode offline).")
        End If

        Try
            Using conn = DBConnection.GetConnection()
                conn.Open()
                Using trans = conn.BeginTransaction()
                    JalankanDalamTransaksi(conn, trans, "DELETE FROM mahasiswa WHERE id = @id;", New MySqlParameter("@id", mahasiswaId))
                    JalankanDalamTransaksi(conn, trans, "DELETE FROM akun WHERE id = @id;", New MySqlParameter("@id", akunId))
                    trans.Commit()
                End Using
            End Using
            Return OperationResult.Ok("Akun mahasiswa berhasil dihapus.")
        Catch ex As Exception
            Return OperationResult.Fail(PesanErrorDb(ex, "Hapus akun mahasiswa"))
        End Try
    End Function

    Private Shared Sub SyncDummyMahasiswa(mhs As MahasiswaDetailModel, isNew As Boolean)
        ' Lengkapi nama prodi / kelas agar tampil di tabel
        Dim prodi = GetPilihanProdi().FirstOrDefault(Function(p) p.Key = mhs.ProgramStudiId)
        Dim kelas = GetPilihanKelas().FirstOrDefault(Function(k) k.Key = mhs.KelasId)
        mhs.NamaProdi = If(prodi.Value, "-")
        mhs.NamaKelas = If(kelas.Value, "-")

        If isNew Then
            mhs.MahasiswaId = If(_mhsDummy.Count > 0, _mhsDummy.Max(Function(x) x.MahasiswaId), 0L) + 1
            mhs.AkunId = 1000 + mhs.MahasiswaId
            mhs.Password = ""
            _mhsDummy.Add(mhs)
        Else
            Dim existing = _mhsDummy.FirstOrDefault(Function(x) x.MahasiswaId = mhs.MahasiswaId)
            If existing IsNot Nothing Then
                existing.Nim = mhs.Nim.Trim()
                existing.Nama = mhs.Nama.Trim()
                existing.Email = mhs.Email
                existing.ProgramStudiId = mhs.ProgramStudiId
                existing.NamaProdi = mhs.NamaProdi
                existing.KelasId = mhs.KelasId
                existing.NamaKelas = mhs.NamaKelas
                existing.Angkatan = mhs.Angkatan
                existing.StatusAkun = mhs.StatusAkun
                existing.StatusMahasiswa = mhs.StatusMahasiswa
            End If
        End If
    End Sub

#End Region

#Region "CRUD Akun Dosen"

    ''' <summary>
    ''' Mengambil daftar akun dosen untuk halaman khusus Akun Dosen.
    ''' </summary>
    Public Shared Function GetDaftarDosen(Optional keyword As String = "") As List(Of DosenDetailModel)
        Dim list As New List(Of DosenDetailModel)()

        Try
            Dim sql As String = "SELECT d.id AS dosen_id, d.akun_id, d.nip, d.nama, a.email, a.status AS status_akun " &
                                "FROM dosen d " &
                                "JOIN akun a ON d.akun_id = a.id " &
                                "ORDER BY d.nama ASC;"

            Dim dt = DBConnection.ExecuteQuery(sql)
            For Each row As DataRow In dt.Rows
                Dim item As New DosenDetailModel With {
                    .DosenId = Convert.ToInt64(row("dosen_id")),
                    .AkunId = Convert.ToInt64(row("akun_id")),
                    .Nip = row("nip").ToString(),
                    .Nama = row("nama").ToString(),
                    .Email = If(row("email") Is DBNull.Value, "", row("email").ToString()),
                    .StatusAkun = row("status_akun").ToString()
                }
                list.Add(item)
            Next

            Return FilterListDosen(list, keyword)
        Catch
        End Try

        Return FilterListDosen(_dosenDummy, keyword)
    End Function

    Private Shared Function FilterListDosen(source As List(Of DosenDetailModel), keyword As String) As List(Of DosenDetailModel)
        If String.IsNullOrWhiteSpace(keyword) Then Return source.ToList()
        Dim kw As String = keyword.Trim().ToLower()
        Return source.Where(Function(d) d.Nip.ToLower().Contains(kw) OrElse
                                       d.Nama.ToLower().Contains(kw) OrElse
                                       d.Email.ToLower().Contains(kw)).ToList()
    End Function

    ''' <summary>Validasi isian dosen. Mengembalikan "" bila valid, atau pesan kesalahan.</summary>
    Private Shared Function ValidasiDosen(dosen As DosenDetailModel, isNew As Boolean) As String
        If String.IsNullOrWhiteSpace(dosen.Nip) Then Return "NIP dosen wajib diisi."
        If Not dosen.Nip.Trim().All(AddressOf Char.IsDigit) Then Return "NIP hanya boleh berisi angka."
        If String.IsNullOrWhiteSpace(dosen.Nama) Then Return "Nama dosen wajib diisi."
        If Not String.IsNullOrWhiteSpace(dosen.Email) AndAlso Not dosen.Email.Contains("@") Then Return "Format email tidak valid."
        If Not String.IsNullOrEmpty(dosen.Password) AndAlso dosen.Password.Length < 6 Then Return "Password minimal 6 karakter."

        Dim ganda = _dosenDummy.Any(Function(x) x.Nip = dosen.Nip.Trim() AndAlso (isNew OrElse x.DosenId <> dosen.DosenId))
        If ganda AndAlso Not DatabaseTersedia() Then Return "NIP sudah terdaftar."
        Return ""
    End Function

    ''' <summary>
    ''' Menyimpan penambahan atau perubahan data dosen beserta akunnya (username = NIP).
    ''' Password kosong: akun baru memakai "password123", akun lama tetap memakai password sebelumnya.
    ''' </summary>
    Public Shared Function SimpanDosen(dosen As DosenDetailModel, isNew As Boolean) As OperationResult
        Dim pesanValidasi As String = ValidasiDosen(dosen, isNew)
        If pesanValidasi <> "" Then Return OperationResult.Fail(pesanValidasi)

        ' --- Mode offline ---
        If Not DatabaseTersedia() Then
            SyncDummyDosen(dosen, isNew)
            Return OperationResult.Ok("Data dosen berhasil disimpan (mode offline).")
        End If

        ' --- Simpan ke database (akun + dosen dalam satu transaksi) ---
        Dim gantiPassword As Boolean = isNew OrElse Not String.IsNullOrEmpty(dosen.Password)
        Dim hashPassword As String = If(gantiPassword, PasswordHelper.HashPassword(If(String.IsNullOrEmpty(dosen.Password), "password123", dosen.Password)), "")

        Try
            Using conn = DBConnection.GetConnection()
                conn.Open()
                Using trans = conn.BeginTransaction()
                    If isNew Then
                        Dim newAkunId As Long = JalankanDalamTransaksi(conn, trans,
                            "INSERT INTO akun (username, email, password, tipe_profil, status) VALUES (@u, @e, @p, 'dosen', @st);",
                            New MySqlParameter("@u", dosen.Nip.Trim()),
                            New MySqlParameter("@e", NullJikaKosong(dosen.Email)),
                            New MySqlParameter("@p", hashPassword),
                            New MySqlParameter("@st", dosen.StatusAkun.ToLower()))

                        JalankanDalamTransaksi(conn, trans,
                            "INSERT INTO dosen (akun_id, tipe_profil, nip, nama) VALUES (@aId, 'dosen', @nip, @nama);",
                            New MySqlParameter("@aId", newAkunId),
                            New MySqlParameter("@nip", dosen.Nip.Trim()),
                            New MySqlParameter("@nama", dosen.Nama.Trim()))
                    Else
                        JalankanDalamTransaksi(conn, trans,
                            "UPDATE akun SET username = @u, email = @e, status = @st" &
                            If(gantiPassword, ", password = @p", "") & " WHERE id = @aId;",
                            New MySqlParameter("@u", dosen.Nip.Trim()),
                            New MySqlParameter("@e", NullJikaKosong(dosen.Email)),
                            New MySqlParameter("@st", dosen.StatusAkun.ToLower()),
                            New MySqlParameter("@p", hashPassword),
                            New MySqlParameter("@aId", dosen.AkunId))

                        JalankanDalamTransaksi(conn, trans,
                            "UPDATE dosen SET nip = @nip, nama = @nama WHERE id = @dId;",
                            New MySqlParameter("@nip", dosen.Nip.Trim()),
                            New MySqlParameter("@nama", dosen.Nama.Trim()),
                            New MySqlParameter("@dId", dosen.DosenId))
                    End If

                    trans.Commit()
                End Using
            End Using

            Return OperationResult.Ok("Data dosen berhasil disimpan.")
        Catch ex As Exception
            Return OperationResult.Fail(PesanErrorDb(ex, "Simpan data dosen"))
        End Try
    End Function

    ''' <summary>
    ''' Menghapus data dosen dan akun yang terkait.
    ''' Ditolak database bila dosen masih memiliki data pengampuan.
    ''' </summary>
    Public Shared Function HapusDosen(dosenId As Long, akunId As Long) As OperationResult
        ' --- Mode offline ---
        If Not DatabaseTersedia() Then
            _dosenDummy.RemoveAll(Function(x) x.DosenId = dosenId)
            Return OperationResult.Ok("Akun dosen berhasil dihapus (mode offline).")
        End If

        Try
            Using conn = DBConnection.GetConnection()
                conn.Open()
                Using trans = conn.BeginTransaction()
                    JalankanDalamTransaksi(conn, trans, "DELETE FROM dosen WHERE id = @id;", New MySqlParameter("@id", dosenId))
                    JalankanDalamTransaksi(conn, trans, "DELETE FROM akun WHERE id = @id;", New MySqlParameter("@id", akunId))
                    trans.Commit()
                End Using
            End Using
            Return OperationResult.Ok("Akun dosen berhasil dihapus.")
        Catch ex As Exception
            Return OperationResult.Fail(PesanErrorDb(ex, "Hapus akun dosen"))
        End Try
    End Function

    Private Shared Sub SyncDummyDosen(dosen As DosenDetailModel, isNew As Boolean)
        If isNew Then
            dosen.DosenId = If(_dosenDummy.Count > 0, _dosenDummy.Max(Function(x) x.DosenId), 0L) + 1
            dosen.AkunId = 2000 + dosen.DosenId
            dosen.Password = ""
            _dosenDummy.Add(dosen)
        Else
            Dim existing = _dosenDummy.FirstOrDefault(Function(x) x.DosenId = dosen.DosenId)
            If existing IsNot Nothing Then
                existing.Nip = dosen.Nip.Trim()
                existing.Nama = dosen.Nama.Trim()
                existing.Email = dosen.Email
                existing.StatusAkun = dosen.StatusAkun
            End If
        End If
    End Sub

#End Region

#Region "CRUD Instrumen Kuesioner EDOM"

    ''' <summary>
    ''' Mengambil instrumen EDOM (kompetensi + butir) milik periode aktif.
    ''' Bila periode belum memilih instrumen, dipakai instrumen terbaru. Bila database offline, dipakai data memori.
    ''' </summary>
    Public Shared Function GetInstrumen() As List(Of KompetensiEdomModel)
        Try
            Dim objInstrumen = DBConnection.ExecuteScalar(
                "SELECT COALESCE((SELECT instrumen_edom_id FROM periode_akademik WHERE status = 'aktif' LIMIT 1), " &
                "(SELECT id FROM instrumen_edom ORDER BY id DESC LIMIT 1));")

            If objInstrumen IsNot Nothing AndAlso Not Convert.IsDBNull(objInstrumen) Then
                Dim instrumenId As Long = Convert.ToInt64(objInstrumen)
                Dim daftar As New List(Of KompetensiEdomModel)()

                Dim dtKomp = DBConnection.ExecuteQuery("SELECT id, kode, nama FROM kompetensi_edom WHERE instrumen_edom_id = @id ORDER BY urutan, kode;",
                                                       New MySqlParameter("@id", instrumenId))
                For Each r As DataRow In dtKomp.Rows
                    daftar.Add(New KompetensiEdomModel With {.Id = Convert.ToInt64(r("id")), .Kode = r("kode").ToString(), .Nama = r("nama").ToString()})
                Next

                Dim dtButir = DBConnection.ExecuteQuery("SELECT b.id, b.kompetensi_edom_id, b.nomor, b.pertanyaan FROM butir_edom b " &
                                                        "JOIN kompetensi_edom k ON b.kompetensi_edom_id = k.id " &
                                                        "WHERE k.instrumen_edom_id = @id ORDER BY b.nomor;",
                                                        New MySqlParameter("@id", instrumenId))
                For Each r As DataRow In dtButir.Rows
                    Dim kompId As Long = Convert.ToInt64(r("kompetensi_edom_id"))
                    Dim komp = daftar.FirstOrDefault(Function(k) k.Id = kompId)
                    If komp IsNot Nothing Then
                        komp.Butir.Add(New ButirEdomModel With {
                            .Id = Convert.ToInt64(r("id")),
                            .Nomor = Convert.ToInt32(r("nomor")),
                            .Pertanyaan = r("pertanyaan").ToString()
                        })
                    End If
                Next

                If daftar.Count > 0 Then Return daftar
            End If
        Catch
        End Try

        Return EvaluasiController.GetInstrumen()
    End Function

    ''' <summary>Nomor butir berikutnya (nomor terbesar + 1) untuk usulan saat menambah butir.</summary>
    Public Shared Function GetNomorButirBerikutnya() As Integer
        Dim semua = GetInstrumen().SelectMany(Function(k) k.Butir).ToList()
        Return If(semua.Count > 0, semua.Max(Function(b) b.Nomor), 0) + 1
    End Function

    ''' <summary>
    ''' Menyimpan (tambah atau ubah) butir instrumen evaluasi EDOM.
    ''' </summary>
    Public Shared Function SimpanButirEdom(butirId As Long, kompetensiId As Long, nomor As Integer, pertanyaan As String, isNew As Boolean) As OperationResult
        ' --- Validasi ---
        If kompetensiId <= 0 Then Return OperationResult.Fail("Kompetensi wajib dipilih.")
        If nomor <= 0 Then Return OperationResult.Fail("Nomor butir harus lebih dari 0.")
        If String.IsNullOrWhiteSpace(pertanyaan) Then Return OperationResult.Fail("Pernyataan / butir evaluasi wajib diisi.")

        Dim nomorDipakai = GetInstrumen().SelectMany(Function(k) k.Butir).Any(Function(b) b.Nomor = nomor AndAlso (isNew OrElse b.Id <> butirId))
        If nomorDipakai Then Return OperationResult.Fail("Nomor butir " & nomor & " sudah dipakai butir lain.")

        ' --- Mode offline ---
        If Not DatabaseTersedia() Then
            If isNew Then
                EvaluasiController.TambahButir(kompetensiId, nomor, pertanyaan.Trim())
            Else
                EvaluasiController.UbahButir(butirId, kompetensiId, nomor, pertanyaan.Trim())
            End If
            Return OperationResult.Ok("Butir instrumen EDOM berhasil disimpan (mode offline).")
        End If

        ' --- Simpan ke database ---
        Try
            If isNew Then
                DBConnection.ExecuteNonQuery("INSERT INTO butir_edom (kompetensi_edom_id, nomor, pertanyaan) VALUES (@kId, @nomor, @pertanyaan);",
                                             New MySqlParameter("@kId", kompetensiId),
                                             New MySqlParameter("@nomor", nomor),
                                             New MySqlParameter("@pertanyaan", pertanyaan.Trim()))
            Else
                DBConnection.ExecuteNonQuery("UPDATE butir_edom SET kompetensi_edom_id = @kId, nomor = @nomor, pertanyaan = @pertanyaan WHERE id = @id;",
                                             New MySqlParameter("@kId", kompetensiId),
                                             New MySqlParameter("@nomor", nomor),
                                             New MySqlParameter("@pertanyaan", pertanyaan.Trim()),
                                             New MySqlParameter("@id", butirId))
            End If
            Return OperationResult.Ok("Butir instrumen EDOM berhasil disimpan.")
        Catch ex As Exception
            Return OperationResult.Fail(PesanErrorDb(ex, "Simpan butir instrumen"))
        End Try
    End Function

    ''' <summary>
    ''' Menghapus butir kuesioner. Ditolak database bila butir sudah memiliki jawaban evaluasi.
    ''' </summary>
    Public Shared Function HapusButirEdom(butirId As Long) As OperationResult
        ' --- Mode offline ---
        If Not DatabaseTersedia() Then
            EvaluasiController.HapusButir(butirId)
            Return OperationResult.Ok("Butir instrumen berhasil dihapus (mode offline).")
        End If

        Try
            DBConnection.ExecuteNonQuery("DELETE FROM butir_edom WHERE id = @id;", New MySqlParameter("@id", butirId))
            Return OperationResult.Ok("Butir instrumen berhasil dihapus.")
        Catch ex As Exception
            Return OperationResult.Fail(PesanErrorDb(ex, "Hapus butir instrumen"))
        End Try
    End Function

#End Region

#Region "Pilihan Dropdown Master Data"

    ''' <summary>
    ''' Mengambil daftar Program Studi untuk ComboBox.
    ''' </summary>
    Public Shared Function GetPilihanProdi() As List(Of KeyValuePair(Of Long, String))
        Dim list As New List(Of KeyValuePair(Of Long, String))()
        Try
            Dim dt = DBConnection.ExecuteQuery("SELECT id, nama, jenjang FROM program_studi ORDER BY id;")
            For Each r As DataRow In dt.Rows
                list.Add(New KeyValuePair(Of Long, String)(Convert.ToInt64(r("id")), r("jenjang").ToString() & " - " & r("nama").ToString()))
            Next
            If list.Count > 0 Then Return list
        Catch
        End Try

        list.Add(New KeyValuePair(Of Long, String)(1, "D4 - Teknik Informatika"))
        Return list
    End Function

    ''' <summary>
    ''' Mengambil daftar Kelas untuk ComboBox.
    ''' </summary>
    Public Shared Function GetPilihanKelas() As List(Of KeyValuePair(Of Long, String))
        Dim list As New List(Of KeyValuePair(Of Long, String))()
        Try
            Dim dt = DBConnection.ExecuteQuery("SELECT id, nama FROM kelas ORDER BY id;")
            For Each r As DataRow In dt.Rows
                list.Add(New KeyValuePair(Of Long, String)(Convert.ToInt64(r("id")), r("nama").ToString()))
            Next
            If list.Count > 0 Then Return list
        Catch
        End Try

        list.Add(New KeyValuePair(Of Long, String)(1, "TI-3A"))
        list.Add(New KeyValuePair(Of Long, String)(2, "TI-3B"))
        Return list
    End Function

#End Region

#Region "Data Akademik & Hasil EDOM"

    ''' <summary>
    ''' Mengambil daftar master data akademik (Jurusan, Prodi, Kelas, Mata Kuliah, Pengampuan).
    ''' </summary>
    Public Shared Function GetDataAkademik(Optional kategori As String = "semua") As List(Of DataAkademikItemModel)
        Dim list As New List(Of DataAkademikItemModel)()

        Try
            Dim dtJurusan = DBConnection.ExecuteQuery("SELECT kode, nama FROM jurusan ORDER BY kode;")
            For Each r As DataRow In dtJurusan.Rows
                list.Add(New DataAkademikItemModel With {.Kategori = "Jurusan", .Kode = r("kode").ToString(), .Nama = r("nama").ToString(), .Keterangan = "Fakultas / Jurusan Utama"})
            Next

            Dim dtProdi = DBConnection.ExecuteQuery("SELECT kode, nama, jenjang FROM program_studi ORDER BY kode;")
            For Each r As DataRow In dtProdi.Rows
                list.Add(New DataAkademikItemModel With {.Kategori = "Program Studi", .Kode = r("kode").ToString(), .Nama = r("nama").ToString(), .Keterangan = "Jenjang " & r("jenjang").ToString()})
            Next

            Dim dtKelas = DBConnection.ExecuteQuery("SELECT k.nama, ps.nama AS prodi FROM kelas k JOIN program_studi ps ON k.program_studi_id = ps.id ORDER BY k.nama;")
            For Each r As DataRow In dtKelas.Rows
                list.Add(New DataAkademikItemModel With {.Kategori = "Kelas", .Kode = r("nama").ToString(), .Nama = "Kelas " & r("nama").ToString(), .Keterangan = "Prodi " & r("prodi").ToString()})
            Next

            Dim dtMatkul = DBConnection.ExecuteQuery("SELECT kode, nama, sks FROM mata_kuliah ORDER BY kode;")
            For Each r As DataRow In dtMatkul.Rows
                list.Add(New DataAkademikItemModel With {.Kategori = "Mata Kuliah", .Kode = r("kode").ToString(), .Nama = r("nama").ToString(), .Keterangan = r("sks").ToString() & " SKS"})
            Next

            Dim dtPengampuan = DBConnection.ExecuteQuery("SELECT d.nama AS dosen, mk.nama AS matkul, mk.kode, kl.nama AS kelas " &
                                                       "FROM pengampuan p " &
                                                       "JOIN dosen d ON p.dosen_id = d.id " &
                                                       "JOIN mata_kuliah mk ON p.mata_kuliah_id = mk.id " &
                                                       "JOIN kelas kl ON p.kelas_id = kl.id;")
            For Each r As DataRow In dtPengampuan.Rows
                list.Add(New DataAkademikItemModel With {.Kategori = "Pengampuan", .Kode = r("kode").ToString(), .Nama = r("dosen").ToString() & " - " & r("matkul").ToString(), .Keterangan = "Kelas " & r("kelas").ToString()})
            Next

            If list.Count > 0 Then
                If Not String.IsNullOrEmpty(kategori) AndAlso kategori.ToLower() <> "semua" Then
                    Return list.Where(Function(x) x.Kategori.Equals(kategori, StringComparison.OrdinalIgnoreCase)).ToList()
                End If
                Return list
            End If

        Catch
        End Try

        Dim dummy = BuatAkademikDummy()
        If Not String.IsNullOrEmpty(kategori) AndAlso kategori.ToLower() <> "semua" Then
            Return dummy.Where(Function(x) x.Kategori.Equals(kategori, StringComparison.OrdinalIgnoreCase)).ToList()
        End If
        Return dummy
    End Function

    ''' <summary>
    ''' Mengambil rekapitulasi penilaian EDOM dosen.
    ''' </summary>
    Public Shared Function GetHasilEdom() As List(Of HasilEdomDosenModel)
        Dim list As New List(Of HasilEdomDosenModel)()

        Try
            Dim sql As String = "SELECT d.id AS dosen_id, d.nama AS nama_dosen, d.nip, mk.nama AS mata_kuliah, kl.nama AS kelas, " &
                                "COALESCE((SELECT COUNT(DISTINCT e.mahasiswa_id) FROM evaluasi e WHERE e.pengampuan_id = p.id AND e.status = 'selesai'), 0) AS jumlah_responden, " &
                                "COALESCE(ROUND(AVG(ej.nilai), 2), 0.0) AS skor " &
                                "FROM pengampuan p " &
                                "JOIN dosen d ON p.dosen_id = d.id " &
                                "JOIN mata_kuliah mk ON p.mata_kuliah_id = mk.id " &
                                "JOIN kelas kl ON p.kelas_id = kl.id " &
                                "LEFT JOIN evaluasi e ON e.pengampuan_id = p.id AND e.status = 'selesai' " &
                                "LEFT JOIN evaluasi_jawaban ej ON ej.evaluasi_id = e.id " &
                                "GROUP BY p.id, d.id, d.nama, d.nip, mk.nama, kl.nama " &
                                "ORDER BY skor DESC, d.nama ASC;"

            Dim dt = DBConnection.ExecuteQuery(sql)
            For Each row As DataRow In dt.Rows
                Dim item As New HasilEdomDosenModel()
                item.PengampuanId = Convert.ToInt64(row("dosen_id"))
                item.NamaDosen = row("nama_dosen").ToString()
                item.Nip = row("nip").ToString()
                item.MataKuliah = row("mata_kuliah").ToString()
                item.Kelas = row("kelas").ToString()
                item.JumlahResponden = If(row("jumlah_responden") Is DBNull.Value, 0, Convert.ToInt32(row("jumlah_responden")))
                item.SkorRataRata = If(row("skor") Is DBNull.Value, 0.0, Convert.ToDouble(row("skor")))

                If item.SkorRataRata >= 4.5 Then
                    item.Predikat = "Sangat Baik"
                ElseIf item.SkorRataRata >= 3.75 Then
                    item.Predikat = "Baik"
                ElseIf item.SkorRataRata >= 3.0 Then
                    item.Predikat = "Cukup"
                ElseIf item.SkorRataRata > 0 Then
                    item.Predikat = "Kurang"
                Else
                    item.Predikat = "Belum Ada Nilai"
                End If

                list.Add(item)
            Next

            If list.Count > 0 Then Return list
        Catch
        End Try

        Return BuatHasilEdomDummy()
    End Function

#End Region

#Region "Pembangkit Data Fallback (Dummy)"

    Private Shared Function BuatStatsDummy() As AdminDashboardStatsModel
        Return New AdminDashboardStatsModel With {
            .TotalMahasiswa = _mhsDummy.Count,
            .TotalDosen = _dosenDummy.Count,
            .TotalMataKuliah = 4,
            .TotalPengampuan = 6,
            .JumlahEvaluasiSelesai = 15,
            .JumlahEvaluasiDraft = 2,
            .JumlahEvaluasiBelum = 7,
            .PersenPartisipasi = 62.5,
            .TahunAjaranAktif = "2026/2027",
            .SemesterAktif = "Ganjil",
            .StatusEdom = _periodeAktifDummy.StatusEdom
        }
    End Function

    Private Shared Function BuatRekapPengisianDummy() As List(Of RekapPengisianAdminModel)
        Return New List(Of RekapPengisianAdminModel) From {
            New RekapPengisianAdminModel With {.PengampuanId = 1, .NamaDosen = "Dosen Contoh Satu", .MataKuliah = "Algoritma dan Struktur Data", .KodeMataKuliah = "TI301", .Kelas = "TI-3A", .JumlahPeserta = 4, .JumlahResponden = 3, .PersenTerisi = 75.0},
            New RekapPengisianAdminModel With {.PengampuanId = 2, .NamaDosen = "Dosen Contoh Dua", .MataKuliah = "Pengolahan Citra Digital", .KodeMataKuliah = "TI302", .Kelas = "TI-3A", .JumlahPeserta = 4, .JumlahResponden = 3, .PersenTerisi = 75.0},
            New RekapPengisianAdminModel With {.PengampuanId = 3, .NamaDosen = "Dosen Contoh Tiga", .MataKuliah = "Machine Learning", .KodeMataKuliah = "TI303", .Kelas = "TI-3A", .JumlahPeserta = 4, .JumlahResponden = 3, .PersenTerisi = 75.0},
            New RekapPengisianAdminModel With {.PengampuanId = 4, .NamaDosen = "Dosen Contoh Satu", .MataKuliah = "Machine Learning", .KodeMataKuliah = "TI303", .Kelas = "TI-3A", .JumlahPeserta = 4, .JumlahResponden = 3, .PersenTerisi = 75.0},
            New RekapPengisianAdminModel With {.PengampuanId = 5, .NamaDosen = "Dosen Contoh Satu", .MataKuliah = "Algoritma dan Struktur Data", .KodeMataKuliah = "TI301", .Kelas = "TI-3B", .JumlahPeserta = 2, .JumlahResponden = 1, .PersenTerisi = 50.0},
            New RekapPengisianAdminModel With {.PengampuanId = 6, .NamaDosen = "Dosen Contoh Dua", .MataKuliah = "Natural Language Processing", .KodeMataKuliah = "TI304", .Kelas = "TI-3B", .JumlahPeserta = 2, .JumlahResponden = 0, .PersenTerisi = 0.0}
        }
    End Function

    Private Shared Function BuatAkademikDummy() As List(Of DataAkademikItemModel)
        Return New List(Of DataAkademikItemModel) From {
            New DataAkademikItemModel With {.Kategori = "Jurusan", .Kode = "TIK", .Nama = "Teknik Informatika dan Komputer", .Keterangan = "Jurusan Induk"},
            New DataAkademikItemModel With {.Kategori = "Program Studi", .Kode = "TI", .Nama = "Teknik Informatika", .Keterangan = "Jenjang D4"},
            New DataAkademikItemModel With {.Kategori = "Kelas", .Kode = "TI-3A", .Nama = "Kelas TI-3A", .Keterangan = "Angkatan 2024"},
            New DataAkademikItemModel With {.Kategori = "Kelas", .Kode = "TI-3B", .Nama = "Kelas TI-3B", .Keterangan = "Angkatan 2024"},
            New DataAkademikItemModel With {.Kategori = "Mata Kuliah", .Kode = "TI301", .Nama = "Algoritma dan Struktur Data", .Keterangan = "3 SKS"},
            New DataAkademikItemModel With {.Kategori = "Mata Kuliah", .Kode = "TI302", .Nama = "Pengolahan Citra Digital", .Keterangan = "3 SKS"},
            New DataAkademikItemModel With {.Kategori = "Mata Kuliah", .Kode = "TI303", .Nama = "Machine Learning", .Keterangan = "3 SKS"},
            New DataAkademikItemModel With {.Kategori = "Mata Kuliah", .Kode = "TI304", .Nama = "Natural Language Processing", .Keterangan = "3 SKS"},
            New DataAkademikItemModel With {.Kategori = "Pengampuan", .Kode = "TI301", .Nama = "Dosen Contoh Satu - Algoritma dan Struktur Data", .Keterangan = "Kelas TI-3A & TI-3B"},
            New DataAkademikItemModel With {.Kategori = "Pengampuan", .Kode = "TI302", .Nama = "Dosen Contoh Dua - Pengolahan Citra Digital", .Keterangan = "Kelas TI-3A"},
            New DataAkademikItemModel With {.Kategori = "Pengampuan", .Kode = "TI303", .Nama = "Dosen Contoh Tiga & Satu - Machine Learning", .Keterangan = "Kelas TI-3A (Team Teaching)"},
            New DataAkademikItemModel With {.Kategori = "Pengampuan", .Kode = "TI304", .Nama = "Dosen Contoh Dua - Natural Language Processing", .Keterangan = "Kelas TI-3B"}
        }
    End Function

    Private Shared Function BuatHasilEdomDummy() As List(Of HasilEdomDosenModel)
        Return New List(Of HasilEdomDosenModel) From {
            New HasilEdomDosenModel With {.PengampuanId = 1, .NamaDosen = "Dosen Contoh Satu", .Nip = "198501012010011001", .MataKuliah = "Algoritma dan Struktur Data", .Kelas = "TI-3A", .JumlahResponden = 3, .SkorRataRata = 4.45, .Predikat = "Baik"},
            New HasilEdomDosenModel With {.PengampuanId = 2, .NamaDosen = "Dosen Contoh Dua", .Nip = "198702022011012002", .MataKuliah = "Pengolahan Citra Digital", .Kelas = "TI-3A", .JumlahResponden = 3, .SkorRataRata = 4.65, .Predikat = "Sangat Baik"},
            New HasilEdomDosenModel With {.PengampuanId = 3, .NamaDosen = "Dosen Contoh Tiga", .Nip = "199003032015011003", .MataKuliah = "Machine Learning", .Kelas = "TI-3A", .JumlahResponden = 3, .SkorRataRata = 4.25, .Predikat = "Baik"},
            New HasilEdomDosenModel With {.PengampuanId = 4, .NamaDosen = "Dosen Contoh Satu", .Nip = "198501012010011001", .MataKuliah = "Machine Learning", .Kelas = "TI-3A", .JumlahResponden = 3, .SkorRataRata = 4.35, .Predikat = "Baik"},
            New HasilEdomDosenModel With {.PengampuanId = 5, .NamaDosen = "Dosen Contoh Satu", .Nip = "198501012010011001", .MataKuliah = "Algoritma dan Struktur Data", .Kelas = "TI-3B", .JumlahResponden = 1, .SkorRataRata = 4.10, .Predikat = "Baik"},
            New HasilEdomDosenModel With {.PengampuanId = 6, .NamaDosen = "Dosen Contoh Dua", .Nip = "198702022011012002", .MataKuliah = "Natural Language Processing", .Kelas = "TI-3B", .JumlahResponden = 0, .SkorRataRata = 0.0, .Predikat = "Belum Ada Nilai"}
        }
    End Function

#End Region

End Class
