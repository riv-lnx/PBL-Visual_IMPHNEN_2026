Imports MySql.Data.MySqlClient

''' <summary>
''' Controller untuk pengelolaan Data Akademik (Menu: Data Akademik).
''' Mengatur alur CRUD Periode Akademik, Master Kelas, Master Mata Kuliah, Penetapan Pengampuan, dan Pengaturan EDOM.
''' Tidak mengandung sintaks query SQL; seluruh operasi query berada di masing-masing Model tabel.
''' </summary>
Public Class DataAkademikController

#Region "Periode Akademik & Jadwal EDOM"

    Public Shared Function GetDaftarPeriode(Optional keyword As String = "") As List(Of PeriodeAkademikDetailModel)
        Dim list As New List(Of PeriodeAkademikDetailModel)()
        Try
            Dim dt = PeriodeAkademikModel.GetAll(keyword.Trim())
            For Each row As DataRow In dt.Rows
                list.Add(BarisKePeriodeModel(row))
            Next
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine("Error GetDaftarPeriode: " & ex.Message)
        End Try
        Return list
    End Function

    Public Shared Function GetPeriodeById(id As Long) As PeriodeAkademikDetailModel
        Try
            Dim dt = PeriodeAkademikModel.GetById(id)
            If dt.Rows.Count > 0 Then Return BarisKePeriodeModel(dt.Rows(0))
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine("Error GetPeriodeById: " & ex.Message)
        End Try
        Return Nothing
    End Function

    Public Shared Function GetPeriodeAktif() As PeriodeAkademikDetailModel
        Try
            Dim dt = PeriodeAkademikModel.GetActive()
            If dt.Rows.Count > 0 Then Return BarisKePeriodeModel(dt.Rows(0))
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine("Error GetPeriodeAktif: " & ex.Message)
        End Try
        Return Nothing
    End Function

    Private Shared Function AdaPeriodeAktifYangSudahBerakhir(Optional exceptId As Long = 0) As Boolean
        Return GetDaftarPeriode().Any(Function(x) x.Id <> exceptId AndAlso
                                                    String.Equals(x.Status, "aktif", StringComparison.OrdinalIgnoreCase) AndAlso
                                                    Date.Today >= x.TanggalSelesai.Date)
    End Function

    Public Shared Function SimpanPeriodeAkademik(p As PeriodeAkademikDetailModel, isNew As Boolean) As OperationResult
        If p Is Nothing Then Return OperationResult.Fail("Data periode tidak valid.")

        If String.Equals(p.Status, "aktif", StringComparison.OrdinalIgnoreCase) AndAlso
           AdaPeriodeAktifYangSudahBerakhir(If(isNew, 0L, p.Id)) Then
            Return OperationResult.Fail("Periode aktif yang telah mencapai tanggal selesai tidak dapat dinonaktifkan otomatis.")
        End If

        If Not isNew Then
            Dim current = GetPeriodeById(p.Id)
            If current Is Nothing Then Return OperationResult.Fail("Periode akademik tidak ditemukan.")

            If Not String.Equals(p.Status, current.Status, StringComparison.OrdinalIgnoreCase) AndAlso
               Date.Today >= current.TanggalSelesai.Date Then
                Return OperationResult.Fail("Status periode tidak dapat diubah pada atau setelah tanggal selesai akademik.")
            End If

            If Not String.Equals(p.StatusEdom, current.StatusEdom, StringComparison.OrdinalIgnoreCase) Then
                If Date.Today >= current.TanggalSelesai.Date Then
                    Return OperationResult.Fail("Status EDOM tidak dapat diubah pada atau setelah tanggal selesai akademik.")
                End If
                If current.TanggalTutupEdom.HasValue AndAlso Date.Today >= current.TanggalTutupEdom.Value.Date Then
                    Return OperationResult.Fail("Status EDOM tidak dapat diubah pada atau setelah tanggal tutup EDOM.")
                End If
            End If
        End If

        ' 1. Validasi
        If String.IsNullOrWhiteSpace(p.TahunAjaran) Then Return OperationResult.Fail("Tahun ajaran wajib diisi (mis. 2026/2027).")
        If p.TahunAjaran.Trim().Length > 9 Then Return OperationResult.Fail("Format tahun ajaran maksimal 9 karakter (mis. 2026/2027).")
        If String.IsNullOrWhiteSpace(p.Semester) Then Return OperationResult.Fail("Semester wajib dipilih (Ganjil / Genap).")
        If p.TanggalSelesai < p.TanggalMulai Then Return OperationResult.Fail("Tanggal selesai tidak boleh lebih awal dari tanggal mulai.")

        Dim statusEdomNorm As String = If(p.StatusEdom, "").Trim().ToLowerInvariant()
        If statusEdomNorm = "dipublikasi" Then
            Try
                If isNew OrElse PeriodeAkademikModel.GetStatusEdom(p.Id) <> "dipublikasi" Then
                    Return OperationResult.Fail("Gunakan tombol 'Kirim Hasil' untuk mempublikasikan hasil EDOM.")
                End If
            Catch ex As Exception
                Return OperationResult.Fail(PesanErrorDb(ex, "Validasi status EDOM"))
            End Try
        End If

        If p.TanggalBukaEdom.HasValue AndAlso p.TanggalTutupEdom.HasValue Then
            If p.TanggalTutupEdom.Value < p.TanggalBukaEdom.Value Then
                Return OperationResult.Fail("Tanggal penutupan EDOM tidak boleh lebih awal dari pembukaan.")
            End If
        End If

        ' 2. Eksekusi via Model
        Try
            If isNew Then
                PeriodeAkademikModel.Insert(p.TahunAjaran, p.Semester, p.TanggalMulai, p.TanggalSelesai,
                                           p.Status, p.InstrumenEdomId, p.StatusEdom,
                                           p.TanggalBukaEdom, p.TanggalTutupEdom)
                AppSession.RefreshAcademicPeriod()
                Return OperationResult.Ok("Periode akademik baru berhasil ditambahkan.")
            Else
                PeriodeAkademikModel.Update(p.Id, p.TahunAjaran, p.Semester, p.TanggalMulai, p.TanggalSelesai,
                                           p.Status, p.InstrumenEdomId, p.StatusEdom,
                                           p.TanggalBukaEdom, p.TanggalTutupEdom)
                AppSession.RefreshAcademicPeriod()
                Return OperationResult.Ok("Periode akademik berhasil diperbarui.")
            End If
        Catch ex As Exception
            Return OperationResult.Fail(PesanErrorDb(ex, "Simpan periode akademik"))
        End Try
    End Function

    Public Shared Function SetPeriodeAktif(periodeId As Long) As OperationResult
        If periodeId <= 0 Then Return OperationResult.Fail("ID periode tidak valid.")
        Try
            Dim periode = GetPeriodeById(periodeId)
            If periode Is Nothing Then Return OperationResult.Fail("Periode akademik tidak ditemukan.")
            If Date.Today >= periode.TanggalSelesai.Date Then
                Return OperationResult.Fail("Status periode tidak dapat diubah pada atau setelah tanggal selesai akademik.")
            End If
            If AdaPeriodeAktifYangSudahBerakhir(periodeId) Then
                Return OperationResult.Fail("Periode aktif yang telah mencapai tanggal selesai tidak dapat dinonaktifkan otomatis.")
            End If
            If Not PeriodeAkademikModel.SetActivePeriode(periodeId) Then
                Return OperationResult.Fail("Periode akademik tidak ditemukan atau gagal diaktifkan.")
            End If
            AppSession.RefreshAcademicPeriod()
            Return OperationResult.Ok("Periode akademik berhasil diaktifkan.")
        Catch ex As Exception
            Return OperationResult.Fail(PesanErrorDb(ex, "Aktivasi periode"))
        End Try
    End Function

    Public Shared Function SetPeriodeNonaktif(periodeId As Long) As OperationResult
        If periodeId <= 0 Then Return OperationResult.Fail("ID periode tidak valid.")
        Try
            Dim periode = GetPeriodeById(periodeId)
            If periode Is Nothing Then Return OperationResult.Fail("Periode akademik tidak ditemukan.")
            If Date.Today >= periode.TanggalSelesai.Date Then
                Return OperationResult.Fail("Status periode tidak dapat diubah pada atau setelah tanggal selesai akademik.")
            End If
            PeriodeAkademikModel.SetNonactivePeriode(periodeId)
            AppSession.RefreshAcademicPeriod()
            Return OperationResult.Ok("Periode akademik berhasil dinonaktifkan.")
        Catch ex As Exception
            Return OperationResult.Fail(PesanErrorDb(ex, "Nonaktifkan periode"))
        End Try
    End Function

    Public Shared Function HapusPeriodeAkademik(periodeId As Long) As OperationResult
        If periodeId <= 0 Then Return OperationResult.Fail("ID periode tidak valid.")
        Try
            Dim p = GetPeriodeById(periodeId)
            If p IsNot Nothing AndAlso p.Status.ToLower() = "aktif" Then
                Return OperationResult.Fail("Periode yang sedang berstatus AKTIF tidak boleh dihapus. Nonaktifkan terlebih dahulu.")
            End If

            PeriodeAkademikModel.Delete(periodeId)
            Return OperationResult.Ok("Periode akademik berhasil dihapus.")
        Catch ex As Exception
            Return OperationResult.Fail(PesanErrorDb(ex, "Hapus periode"))
        End Try
    End Function

    Public Shared Function UpdateWaktuEdom(periodeId As Long, status As String, tglBuka As Date?, tglTutup As Date?) As OperationResult
        If periodeId <= 0 Then Return OperationResult.Fail("ID periode tidak valid.")
        Dim current = GetPeriodeById(periodeId)
        If current Is Nothing Then Return OperationResult.Fail("Periode akademik tidak ditemukan.")
        If Not String.Equals(status, current.StatusEdom, StringComparison.OrdinalIgnoreCase) Then
            If Date.Today >= current.TanggalSelesai.Date Then
                Return OperationResult.Fail("Status EDOM tidak dapat diubah pada atau setelah tanggal selesai akademik.")
            End If
            If current.TanggalTutupEdom.HasValue AndAlso Date.Today >= current.TanggalTutupEdom.Value.Date Then
                Return OperationResult.Fail("Status EDOM tidak dapat diubah pada atau setelah tanggal tutup EDOM.")
            End If
        End If
        If current.StatusEdom = "dipublikasi" Then
            Return OperationResult.Fail("Periode yang telah dipublikasi tidak dapat diubah kembali.")
        End If
        If status.ToLowerInvariant() = "dipublikasi" Then
            Return OperationResult.Fail("Gunakan tombol 'Kirim Hasil' untuk mempublikasikan hasil EDOM.")
        End If
        If tglBuka.HasValue AndAlso tglTutup.HasValue AndAlso tglTutup.Value < tglBuka.Value Then
            Return OperationResult.Fail("Tanggal penutupan tidak boleh lebih awal dari tanggal pembukaan.")
        End If

        Try
            PeriodeAkademikModel.UpdateStatusEdom(periodeId, status, tglBuka, tglTutup, Nothing)
            AppSession.RefreshAcademicPeriod()
            Return OperationResult.Ok("Jadwal dan status EDOM berhasil diperbarui.")
        Catch ex As Exception
            Return OperationResult.Fail(PesanErrorDb(ex, "Pembaruan waktu EDOM"))
        End Try
    End Function

    Public Shared Function FinalisasiHasilEdom(periodeId As Long) As OperationResult
        If periodeId <= 0 Then Return OperationResult.Fail("ID periode tidak valid.")
        Try
            Dim periode = GetPeriodeById(periodeId)
            If periode Is Nothing Then Return OperationResult.Fail("Periode akademik tidak ditemukan.")
            If Date.Today >= periode.TanggalSelesai.Date OrElse
               (periode.TanggalTutupEdom.HasValue AndAlso Date.Today >= periode.TanggalTutupEdom.Value.Date) Then
                Return OperationResult.Fail("Status EDOM tidak dapat diubah pada atau setelah batas tanggal periode.")
            End If
            Dim errorMsg As String = ""
            If Not HasilEdomModel.FinalisasiPeriodeEdom(periodeId, errorMsg) Then
                Return OperationResult.Fail(errorMsg)
            End If
            AppSession.RefreshAcademicPeriod()
            Return OperationResult.Ok("Hasil EDOM berhasil dihitung dan dipublikasi untuk seluruh pengampuan pada periode tersebut.")
        Catch ex As Exception
            Return OperationResult.Fail(PesanErrorDb(ex, "Finalisasi hasil EDOM"))
        End Try
    End Function

    Public Shared Function BukaKembaliEdom(periodeId As Long) As OperationResult
        If periodeId <= 0 Then Return OperationResult.Fail("ID periode tidak valid.")
        Try
            Dim periode = GetPeriodeById(periodeId)
            If periode Is Nothing Then Return OperationResult.Fail("Periode akademik tidak ditemukan.")
            If Date.Today >= periode.TanggalSelesai.Date Then
                Return OperationResult.Fail("Status EDOM tidak dapat diubah pada atau setelah tanggal selesai akademik.")
            End If
            If periode.TanggalTutupEdom.HasValue AndAlso Date.Today >= periode.TanggalTutupEdom.Value.Date Then
                Return OperationResult.Fail("Status EDOM tidak dapat diubah pada atau setelah tanggal tutup EDOM.")
            End If
            If periode.StatusEdom <> "ditutup" AndAlso periode.StatusEdom <> "dipublikasi" Then
                Return OperationResult.Fail("Hanya EDOM yang ditutup atau dipublikasi yang dapat dibuka kembali.")
            End If
            If Not PeriodeAkademikModel.SetEdomDibuka(periodeId) Then
                Return OperationResult.Fail("Status EDOM gagal dibuka kembali. Periksa kembali batas tanggal periode.")
            End If
            AppSession.RefreshAcademicPeriod()
            Return OperationResult.Ok("EDOM berhasil dibuka kembali.")
        Catch ex As Exception
            Return OperationResult.Fail(PesanErrorDb(ex, "Buka kembali EDOM"))
        End Try
    End Function

#End Region

#Region "Master Kelas"

    Public Shared Function GetDaftarKelas(Optional jurusanId As Long = 0, Optional prodiId As Long = 0, Optional keyword As String = "") As List(Of KelasDetailModel)
        Dim list As New List(Of KelasDetailModel)()
        Try
            Dim dt = KelasModel.GetAll(keyword.Trim())
            For Each row As DataRow In dt.Rows
                Dim jId = If(row("jurusan_id") IsNot DBNull.Value, Convert.ToInt64(row("jurusan_id")), 0L)
                Dim pId = Convert.ToInt64(row("program_studi_id"))

                If jurusanId > 0 AndAlso jId <> jurusanId Then Continue For
                If prodiId > 0 AndAlso pId <> prodiId Then Continue For

                list.Add(New KelasDetailModel With {
                    .Id = Convert.ToInt64(row("id")),
                    .JurusanId = jId,
                    .ProgramStudiId = pId,
                    .NamaProdi = row("prodi_nama").ToString(),
                    .NamaJurusan = If(row("jurusan_nama") Is DBNull.Value, "-", row("jurusan_nama").ToString()),
                    .NamaKelas = row("nama_kelas").ToString(),
                    .JumlahMahasiswa = If(row("jumlah_mahasiswa") Is DBNull.Value, 0, Convert.ToInt32(row("jumlah_mahasiswa")))
                })
            Next
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine("Error GetDaftarKelas: " & ex.Message)
        End Try
        Return list
    End Function

    Public Shared Function SimpanKelas(k As KelasDetailModel, isNew As Boolean) As OperationResult
        If k Is Nothing Then Return OperationResult.Fail("Data kelas tidak valid.")
        If String.IsNullOrWhiteSpace(k.NamaKelas) Then Return OperationResult.Fail("Nama kelas wajib diisi (mis. TI-3A).")
        If k.ProgramStudiId <= 0 Then Return OperationResult.Fail("Pilih Program Studi terlebih dahulu.")

        Try
            If KelasModel.CheckNamaExists(k.ProgramStudiId, k.NamaKelas.Trim(), If(isNew, 0, k.Id)) Then
                Return OperationResult.Fail("Nama kelas '" & k.NamaKelas.Trim() & "' sudah terdaftar untuk prodi tersebut.")
            End If

            If isNew Then
                KelasModel.Insert(k.ProgramStudiId, k.NamaKelas.Trim())
                Return OperationResult.Ok("Kelas " & k.NamaKelas.Trim() & " berhasil ditambahkan.")
            Else
                KelasModel.Update(k.Id, k.ProgramStudiId, k.NamaKelas.Trim())
                Return OperationResult.Ok("Kelas " & k.NamaKelas.Trim() & " berhasil diperbarui.")
            End If
        Catch ex As Exception
            Return OperationResult.Fail(PesanErrorDb(ex, "Simpan kelas"))
        End Try
    End Function

    Public Shared Function HapusKelas(id As Long) As OperationResult
        If id <= 0 Then Return OperationResult.Fail("ID kelas tidak valid.")
        Try
            KelasModel.Delete(id)
            Return OperationResult.Ok("Kelas berhasil dihapus.")
        Catch ex As Exception
            Return OperationResult.Fail(PesanErrorDb(ex, "Hapus kelas"))
        End Try
    End Function

#End Region

#Region "Master Mata Kuliah"

    Public Shared Function GetDaftarMataKuliah(Optional keyword As String = "", Optional prodiId As Long = 0, Optional jurusanId As Long = 0) As List(Of MataKuliahDetailModel)
        Dim list As New List(Of MataKuliahDetailModel)()
        Try
            Dim dt = MataKuliahModel.GetAll(keyword.Trim(), prodiId, jurusanId)
            For Each row As DataRow In dt.Rows
                Dim m As New MataKuliahDetailModel With {
                    .Id = Convert.ToInt64(row("id")),
                    .Kode = row("kode").ToString(),
                    .Nama = row("nama").ToString(),
                    .Sks = If(row("sks") Is DBNull.Value, 3, Convert.ToInt32(row("sks"))),
                    .JumlahPengampuan = If(dt.Columns.Contains("jumlah_pengampuan") AndAlso row("jumlah_pengampuan") IsNot DBNull.Value, Convert.ToInt32(row("jumlah_pengampuan")), 0)
                }
                If dt.Columns.Contains("program_studi_id") AndAlso row("program_studi_id") IsNot DBNull.Value Then
                    m.ProgramStudiId = Convert.ToInt64(row("program_studi_id"))
                End If
                If dt.Columns.Contains("prodi_nama") AndAlso row("prodi_nama") IsNot DBNull.Value Then
                    m.NamaProdi = row("prodi_nama").ToString()
                End If
                If dt.Columns.Contains("jurusan_id") AndAlso row("jurusan_id") IsNot DBNull.Value Then
                    m.JurusanId = Convert.ToInt64(row("jurusan_id"))
                End If
                If dt.Columns.Contains("jurusan_nama") AndAlso row("jurusan_nama") IsNot DBNull.Value Then
                    m.NamaJurusan = row("jurusan_nama").ToString()
                End If
                list.Add(m)
            Next
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine("Error GetDaftarMataKuliah: " & ex.Message)
        End Try
        Return list
    End Function

    Public Shared Function SimpanMataKuliah(m As MataKuliahDetailModel, isNew As Boolean) As OperationResult
        If m Is Nothing Then Return OperationResult.Fail("Data mata kuliah tidak valid.")
        If String.IsNullOrWhiteSpace(m.Kode) Then Return OperationResult.Fail("Kode mata kuliah wajib diisi.")
        If String.IsNullOrWhiteSpace(m.Nama) Then Return OperationResult.Fail("Nama mata kuliah wajib diisi.")
        If m.Sks < 1 OrElse m.Sks > 8 Then Return OperationResult.Fail("Jumlah SKS harus antara 1 sampai 8.")

        Try
            If MataKuliahModel.CheckKodeExists(m.Kode.Trim(), m.Nama.Trim(), If(isNew, 0, m.Id)) Then
                Return OperationResult.Fail("Mata kuliah dengan kode '" & m.Kode.Trim() & "' atau nama tersebut sudah ada.")
            End If

            If isNew Then
                MataKuliahModel.Insert(m.Kode.Trim(), m.Nama.Trim(), m.Sks, m.ProgramStudiId)
                Return OperationResult.Ok("Mata kuliah " & m.Nama.Trim() & " berhasil ditambahkan.")
            Else
                MataKuliahModel.Update(m.Id, m.Kode.Trim(), m.Nama.Trim(), m.Sks, m.ProgramStudiId)
                Return OperationResult.Ok("Mata kuliah " & m.Nama.Trim() & " berhasil diperbarui.")
            End If
        Catch ex As Exception
            Return OperationResult.Fail(PesanErrorDb(ex, "Simpan mata kuliah"))
        End Try
    End Function

    Public Shared Function HapusMataKuliah(id As Long) As OperationResult
        If id <= 0 Then Return OperationResult.Fail("ID mata kuliah tidak valid.")
        Try
            MataKuliahModel.Delete(id)
            Return OperationResult.Ok("Mata kuliah berhasil dihapus.")
        Catch ex As Exception
            Return OperationResult.Fail(PesanErrorDb(ex, "Hapus mata kuliah"))
        End Try
    End Function

#End Region

#Region "Penetapan Pengampuan (Team Teaching)"

    Public Shared Function GetDaftarPengampuan(Optional periodeId As Long = 0, Optional kelasId As Long = 0, Optional keyword As String = "") As List(Of PengampuanDetailModel)
        Dim list As New List(Of PengampuanDetailModel)()
        Try
            Dim dt = PengampuanModel.GetAll(keyword.Trim())
            For Each row As DataRow In dt.Rows
                Dim pId = Convert.ToInt64(row("periode_akademik_id"))
                Dim kId = Convert.ToInt64(row("kelas_id"))

                If periodeId > 0 AndAlso pId <> periodeId Then Continue For
                If kelasId > 0 AndAlso kId <> kelasId Then Continue For

                Dim item As New PengampuanDetailModel With {
                    .Id = Convert.ToInt64(row("id")),
                    .PeriodeAkademikId = pId,
                    .NamaPeriode = row("tahun_ajaran").ToString() & " (" & row("semester").ToString().ToUpper() & ")",
                    .TahunAjaran = row("tahun_ajaran").ToString(),
                    .Semester = row("semester").ToString().ToUpper(),
                    .MataKuliahId = Convert.ToInt64(row("mata_kuliah_id")),
                    .KodeMataKuliah = row("matkul_kode").ToString(),
                    .NamaMataKuliah = row("matkul_nama").ToString(),
                    .Sks = If(row("sks") Is DBNull.Value, 3, Convert.ToInt32(row("sks"))),
                    .KelasId = kId,
                    .NamaKelas = row("nama_kelas").ToString(),
                    .ProgramStudiId = Convert.ToInt64(row("program_studi_id")),
                    .NamaProdi = row("prodi_nama").ToString(),
                    .DosenId = Convert.ToInt64(row("dosen_id")),
                    .NipDosen = If(row("dosen_nip") Is DBNull.Value, "-", row("dosen_nip").ToString()),
                    .NamaDosen = row("dosen_nama").ToString(),
                    .JumlahPeserta = If(row("jumlah_peserta") Is DBNull.Value, 0, Convert.ToInt32(row("jumlah_peserta"))),
                    .JumlahResponden = If(row("jumlah_responden") Is DBNull.Value, 0, Convert.ToInt32(row("jumlah_responden")))
                }
                If dt.Columns.Contains("jumlah_dosen_team") AndAlso row("jumlah_dosen_team") IsNot DBNull.Value Then
                    item.JumlahDosenTeam = Convert.ToInt32(row("jumlah_dosen_team"))
                    item.IsTeamTeaching = (item.JumlahDosenTeam > 1)
                End If
                list.Add(item)
            Next
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine("Error GetDaftarPengampuan: " & ex.Message)
        End Try
        Return list
    End Function

    Public Shared Function SimpanPengampuan(p As PengampuanDetailModel, isNew As Boolean) As OperationResult
        If p Is Nothing Then Return OperationResult.Fail("Data pengampuan tidak valid.")
        If p.PeriodeAkademikId <= 0 Then Return OperationResult.Fail("Pilih Periode Akademik terlebih dahulu.")
        If p.MataKuliahId <= 0 Then Return OperationResult.Fail("Pilih Mata Kuliah terlebih dahulu.")
        If p.KelasId <= 0 Then Return OperationResult.Fail("Pilih Kelas terlebih dahulu.")
        If p.DosenId <= 0 Then Return OperationResult.Fail("Pilih Dosen Pengampu terlebih dahulu.")

        Try
            ' Validasi aturan bisnis: Dosen boleh mengajar lintas prodi, tetapi HARUS dalam satu jurusan yang sama
            Dim dtDosen = DosenModel.GetById(p.DosenId)
            Dim dtKelas = KelasModel.GetById(p.KelasId)
            If dtDosen.Rows.Count > 0 AndAlso dtKelas.Rows.Count > 0 Then
                Dim rowD = dtDosen.Rows(0)
                Dim rowK = dtKelas.Rows(0)
                Dim dJurusanId As Long = 0
                Dim kJurusanId As Long = 0

                If rowD.Table.Columns.Contains("jurusan_id") AndAlso rowD("jurusan_id") IsNot DBNull.Value Then
                    dJurusanId = Convert.ToInt64(rowD("jurusan_id"))
                End If
                If rowK.Table.Columns.Contains("jurusan_id") AndAlso rowK("jurusan_id") IsNot DBNull.Value Then
                    kJurusanId = Convert.ToInt64(rowK("jurusan_id"))
                End If

                If dJurusanId > 0 AndAlso kJurusanId > 0 AndAlso dJurusanId <> kJurusanId Then
                    Dim namaJDosen = If(rowD.Table.Columns.Contains("jurusan_nama"), rowD("jurusan_nama").ToString(), "Jurusan Dosen")
                    Dim namaJKelas = If(rowK.Table.Columns.Contains("jurusan_nama"), rowK("jurusan_nama").ToString(), "Jurusan Kelas")
                    Return OperationResult.Fail("Dosen tidak dapat mengajar di kelas ini karena berbeda jurusan." & vbCrLf &
                                                "• Jurusan Dosen: " & namaJDosen & vbCrLf &
                                                "• Jurusan Kelas: " & namaJKelas & vbCrLf &
                                                "Dosen diperbolehkan mengajar di prodi berbeda asalkan masih dalam satu jurusan yang sama.")
                End If
            End If

            If PengampuanModel.CheckPengampuanExists(p.PeriodeAkademikId, p.MataKuliahId, p.KelasId, p.DosenId, If(isNew, 0, p.Id)) Then
                Return OperationResult.Fail("Dosen ini sudah ditetapkan mengampu mata kuliah tersebut di kelas yang sama.")
            End If

            If isNew Then
                PengampuanModel.Insert(p.PeriodeAkademikId, p.MataKuliahId, p.KelasId, p.DosenId)
                Return OperationResult.Ok("Pengampuan berhasil ditetapkan.")
            Else
                PengampuanModel.Update(p.Id, p.PeriodeAkademikId, p.MataKuliahId, p.KelasId, p.DosenId)
                Return OperationResult.Ok("Data pengampuan berhasil diperbarui.")
            End If
        Catch ex As Exception
            Return OperationResult.Fail(PesanErrorDb(ex, "Simpan pengampuan"))
        End Try
    End Function

    Public Shared Function HapusPengampuan(id As Long) As OperationResult
        If id <= 0 Then Return OperationResult.Fail("ID pengampuan tidak valid.")
        Try
            PengampuanModel.Delete(id)
            Return OperationResult.Ok("Pengampuan berhasil dihapus.")
        Catch ex As Exception
            Return OperationResult.Fail(PesanErrorDb(ex, "Hapus pengampuan"))
        End Try
    End Function

#End Region

#Region "Pilihan Dropdown Master Data"

    Public Shared Function GetPilihanJurusan() As List(Of DropdownItemModel)
        Dim list As New List(Of DropdownItemModel)()
        Try
            Dim dt = JurusanModel.GetAll()
            For Each r As DataRow In dt.Rows
                list.Add(New DropdownItemModel(Convert.ToInt64(r("id")), r("kode").ToString() & " - " & r("nama").ToString()))
            Next
        Catch
        End Try
        Return list
    End Function

    Public Shared Function GetPilihanProdiByJurusan(jurusanId As Long) As List(Of DropdownItemModel)
        Dim list As New List(Of DropdownItemModel)()
        Try
            Dim dt = If(jurusanId > 0, ProgramStudiModel.GetByJurusanId(jurusanId), ProgramStudiModel.GetAll())
            For Each r As DataRow In dt.Rows
                list.Add(New DropdownItemModel(Convert.ToInt64(r("id")), r("jenjang").ToString() & " " & r("nama").ToString()))
            Next
        Catch
        End Try
        Return list
    End Function

    Public Shared Function GetPilihanProdi() As List(Of DropdownItemModel)
        Dim list As New List(Of DropdownItemModel)()
        Try
            Dim dt = ProgramStudiModel.GetAll()
            For Each r As DataRow In dt.Rows
                list.Add(New DropdownItemModel(Convert.ToInt64(r("id")), r("jenjang").ToString() & " " & r("nama").ToString()))
            Next
        Catch
        End Try
        Return list
    End Function

    Public Shared Function GetPilihanKelas() As List(Of DropdownItemModel)
        Dim list As New List(Of DropdownItemModel)()
        Try
            Dim dt = KelasModel.GetAll("")
            For Each r As DataRow In dt.Rows
                list.Add(New DropdownItemModel(Convert.ToInt64(r("id")), r("nama_kelas").ToString()))
            Next
        Catch
        End Try
        Return list
    End Function

    Public Shared Function GetPilihanKelasByProdi(prodiId As Long) As List(Of DropdownItemModel)
        Dim list As New List(Of DropdownItemModel)()
        Try
            Dim dt = KelasModel.GetByProdi(prodiId)
            For Each r As DataRow In dt.Rows
                list.Add(New DropdownItemModel(Convert.ToInt64(r("id")), r("nama").ToString()))
            Next
        Catch
        End Try
        Return list
    End Function

    ''' <summary>
    ''' Mengambil singkatan resmi kode program studi (misal: TI, TMD, TMJ, RKS, KS, TM).
    ''' </summary>
    Public Shared Function GetSingkatanProdi(prodiId As Long, Optional prodiText As String = "") As String
        If prodiId > 0 Then
            Try
                Dim dt = ProgramStudiModel.GetById(prodiId)
                If dt.Rows.Count > 0 Then
                    Dim kd As String = dt.Rows(0)("kode").ToString().Trim()
                    If kd.Contains("-"c) Then
                        kd = kd.Split("-"c)(0).Trim()
                    End If
                    If Not String.IsNullOrEmpty(kd) Then Return kd.ToUpperInvariant()
                End If
            Catch
            End Try
        End If

        If Not String.IsNullOrWhiteSpace(prodiText) Then
            Dim t = prodiText.Trim()
            If t.Contains("-"c) Then
                Dim prefix = t.Split("-"c)(0).Trim()
                If prefix.Contains(" ") Then
                    Dim parts = prefix.Split(" "c)
                    Return parts(parts.Length - 1).ToUpperInvariant()
                End If
                Return prefix.ToUpperInvariant()
            End If
        End If

        Return "TI"
    End Function

    Public Shared Function GetPilihanMataKuliah(Optional prodiId As Long = 0, Optional jurusanId As Long = 0) As List(Of DropdownItemModel)
        Dim list As New List(Of DropdownItemModel)()
        Try
            Dim dt = MataKuliahModel.GetAll("", prodiId, jurusanId)
            For Each r As DataRow In dt.Rows
                list.Add(New DropdownItemModel(Convert.ToInt64(r("id")), r("kode").ToString() & " - " & r("nama").ToString()))
            Next
        Catch
        End Try
        Return list
    End Function

    Public Shared Function GetTotalDosen() As Integer
        Try
            Return DosenModel.GetTotal()
        Catch
            Return 0
        End Try
    End Function

    Public Shared Function GetPilihanDosen(Optional jurusanId As Long = 0) As List(Of DropdownItemModel)
        Dim list As New List(Of DropdownItemModel)()
        Try
            Dim dt = DosenModel.GetAll("", jurusanId)
            For Each r As DataRow In dt.Rows
                Dim label As String = r("nama").ToString()
                If dt.Columns.Contains("prodi_nama") AndAlso r("prodi_nama") IsNot DBNull.Value AndAlso Not String.IsNullOrEmpty(r("prodi_nama").ToString()) Then
                    label &= " (" & r("prodi_nama").ToString() & ")"
                ElseIf dt.Columns.Contains("jurusan_nama") AndAlso r("jurusan_nama") IsNot DBNull.Value AndAlso Not String.IsNullOrEmpty(r("jurusan_nama").ToString()) Then
                    label &= " (" & r("jurusan_nama").ToString() & ")"
                End If
                list.Add(New DropdownItemModel(Convert.ToInt64(r("dosen_id")), label))
            Next

            ' Jika filter jurusan spesifik menghasilkan 0 dosen, cari apakah ada dosen dengan jurusan belum terpetakan (0/NULL)
            If list.Count = 0 AndAlso jurusanId > 0 Then
                Dim dtSemua = DosenModel.GetAll("", 0)
                For Each r As DataRow In dtSemua.Rows
                    Dim jId As Long = 0
                    If dtSemua.Columns.Contains("jurusan_id") AndAlso r("jurusan_id") IsNot DBNull.Value Then
                        jId = Convert.ToInt64(r("jurusan_id"))
                    End If
                    If jId = 0 OrElse jId = jurusanId Then
                        Dim label As String = r("nama").ToString()
                        If dtSemua.Columns.Contains("prodi_nama") AndAlso r("prodi_nama") IsNot DBNull.Value AndAlso Not String.IsNullOrEmpty(r("prodi_nama").ToString()) Then
                            label &= " (" & r("prodi_nama").ToString() & ")"
                        ElseIf dtSemua.Columns.Contains("jurusan_nama") AndAlso r("jurusan_nama") IsNot DBNull.Value AndAlso Not String.IsNullOrEmpty(r("jurusan_nama").ToString()) Then
                            label &= " (" & r("jurusan_nama").ToString() & ")"
                        End If
                        list.Add(New DropdownItemModel(Convert.ToInt64(r("dosen_id")), label))
                    End If
                Next
            End If
        Catch
        End Try
        Return list
    End Function

    Public Shared Function GetPilihanPeriode() As List(Of DropdownItemModel)
        Dim list As New List(Of DropdownItemModel)()
        Try
            Dim dt = PeriodeAkademikModel.GetAll("")
            For Each r As DataRow In dt.Rows
                Dim label = r("tahun_ajaran").ToString() & " (" & r("semester").ToString().ToUpper() & ")" &
                            If(r("status").ToString() = "aktif", " [AKTIF]", "")
                list.Add(New DropdownItemModel(Convert.ToInt64(r("id")), label))
            Next
        Catch
        End Try
        Return list
    End Function

    Public Shared Function GetPilihanInstrumenEdom() As List(Of DropdownItemModel)
        Dim list As New List(Of DropdownItemModel)()
        Try
            Dim dt = InstrumenEdomModel.GetAll()
            For Each r As DataRow In dt.Rows
                list.Add(New DropdownItemModel(Convert.ToInt64(r("id")), r("nama").ToString()))
            Next
        Catch
        End Try
        Return list
    End Function

#End Region

#Region "Helper Pemetaan & Error"

    Private Shared Function BarisKePeriodeModel(row As DataRow) As PeriodeAkademikDetailModel
        Dim p As New PeriodeAkademikDetailModel With {
            .Id = Convert.ToInt64(row("id")),
            .TahunAjaran = row("tahun_ajaran").ToString(),
            .Semester = row("semester").ToString(),
            .TanggalMulai = If(row("tanggal_mulai") Is DBNull.Value, Date.Today, Convert.ToDateTime(row("tanggal_mulai"))),
            .TanggalSelesai = If(row("tanggal_selesai") Is DBNull.Value, Date.Today, Convert.ToDateTime(row("tanggal_selesai"))),
            .Status = row("status").ToString(),
            .StatusEdom = row("status_edom").ToString()
        }
        If row("instrumen_edom_id") IsNot DBNull.Value Then p.InstrumenEdomId = Convert.ToInt64(row("instrumen_edom_id"))
        p.NamaInstrumen = If(row("instrumen_nama") Is DBNull.Value, "-", row("instrumen_nama").ToString())
        If row("tanggal_buka_edom") IsNot DBNull.Value Then p.TanggalBukaEdom = Convert.ToDateTime(row("tanggal_buka_edom"))
        If row("tanggal_tutup_edom") IsNot DBNull.Value Then p.TanggalTutupEdom = Convert.ToDateTime(row("tanggal_tutup_edom"))
        Return p
    End Function

    Private Shared Function PesanErrorDb(ex As Exception, aksi As String) As String
        Dim mex As MySqlException = TryCast(ex, MySqlException)
        If mex IsNot Nothing Then
            Select Case mex.Number
                Case 1062 : Return aksi & " gagal: data yang sama sudah terdaftar."
                Case 1451 : Return aksi & " gagal: data masih dipakai oleh data lain (evaluasi mahasiswa / jadwal pengampuan)."
                Case 1452 : Return aksi & " gagal: data referensi tidak ditemukan."
                Case 1644 : Return aksi & " ditolak oleh database: " & mex.Message
            End Select
        End If
        Return aksi & " gagal: " & ex.Message
    End Function

#End Region

End Class
