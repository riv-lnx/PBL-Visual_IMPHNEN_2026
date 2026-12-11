Imports MySql.Data.MySqlClient

''' <summary>
''' Controller untuk pengelolaan Akun Mahasiswa (Menu: Akun Mahasiswa).
''' Mengatur alur validasi bisnis CRUD akun mahasiswa, penggantian kelas massal, dan status akun.
''' Tidak mengandung sintaks query SQL; seluruh operasi query berada di MahasiswaModel dan AkunModel.
''' </summary>
Public Class AkunMahasiswaController

    Public Shared Function GetDaftarMahasiswa(Optional keyword As String = "") As List(Of MahasiswaDetailModel)
        Dim list As New List(Of MahasiswaDetailModel)()

        Try
            Dim dt = MahasiswaModel.GetAll(keyword.Trim())
            For Each row As DataRow In dt.Rows
                list.Add(BarisKeMahasiswaModel(row))
            Next
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine("Error GetDaftarMahasiswa: " & ex.Message)
        End Try

        Return list
    End Function

    Public Shared Function GetMahasiswaById(id As Long) As MahasiswaDetailModel
        Try
            Dim dt = MahasiswaModel.GetById(id)
            If dt.Rows.Count > 0 Then
                Return BarisKeMahasiswaModel(dt.Rows(0))
            End If
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine("Error GetMahasiswaById: " & ex.Message)
        End Try
        Return Nothing
    End Function

    Public Shared Function SimpanMahasiswa(m As MahasiswaDetailModel, isNew As Boolean) As OperationResult
        If m Is Nothing Then Return OperationResult.Fail("Data mahasiswa tidak valid.")

        ' 1. Validasi Input
        If String.IsNullOrWhiteSpace(m.Nim) Then Return OperationResult.Fail("NIM wajib diisi.")
        Dim nimTrim As String = m.Nim.Trim()
        If nimTrim.Length < 5 OrElse nimTrim.Length > 25 Then Return OperationResult.Fail("NIM harus antara 5 sampai 25 karakter.")
        If Not nimTrim.All(AddressOf Char.IsDigit) Then Return OperationResult.Fail("NIM hanya boleh berisi angka.")
        If String.IsNullOrWhiteSpace(m.Nama) Then Return OperationResult.Fail("Nama mahasiswa wajib diisi.")
        If m.Nama.Trim().Length > 120 Then Return OperationResult.Fail("Nama mahasiswa maksimal 120 karakter.")
        If m.ProgramStudiId <= 0 Then Return OperationResult.Fail("Pilih Program Studi terlebih dahulu.")

        If isNew AndAlso String.IsNullOrWhiteSpace(m.Password) Then
            m.Password = PasswordHelper.GeneratePasswordMahasiswa(8)
        End If

        If isNew Then
            If String.IsNullOrWhiteSpace(m.Password) Then Return OperationResult.Fail("Password akun wajib diisi untuk mahasiswa baru.")
            If m.Password.Length < 6 Then Return OperationResult.Fail("Password minimal 6 karakter.")
        Else
            If Not String.IsNullOrEmpty(m.Password) Then
                If String.IsNullOrWhiteSpace(m.Password) Then Return OperationResult.Fail("Password baru tidak boleh hanya berisi spasi.")
                If m.Password.Length < 6 Then Return OperationResult.Fail("Password baru minimal 6 karakter.")
            End If
        End If

        ' 2. Cek duplikasi NIM, Username, dan Email via Model
        Try
            If MahasiswaModel.CheckNimExists(nimTrim, If(isNew, 0, m.MahasiswaId)) Then
                Return OperationResult.Fail("NIM '" & nimTrim & "' sudah terdaftar untuk mahasiswa lain.")
            End If
            If AkunModel.CheckUsernameExists(nimTrim, If(isNew, 0, m.AkunId)) Then
                Return OperationResult.Fail("Username '" & nimTrim & "' sudah terdaftar pada sistem.")
            End If
            If Not String.IsNullOrWhiteSpace(m.Email) AndAlso AkunModel.CheckEmailExists(m.Email.Trim(), If(isNew, 0, m.AkunId)) Then
                Return OperationResult.Fail("Email '" & m.Email.Trim() & "' sudah terdaftar pada sistem.")
            End If
        Catch ex As Exception
            Return OperationResult.Fail("Gagal memeriksa keunikan data: " & ex.Message)
        End Try

        ' Jika email kosong, buatkan email otomatis resmi PNJ
        If String.IsNullOrWhiteSpace(m.Email) Then
            m.Email = GenerateEmailMahasiswa(m.Nama, m.JurusanId, m.Angkatan, m.NamaJurusan)
        End If

        ' 3. Eksekusi simpan melalui AkunModel dan MahasiswaModel
        Try
            If isNew Then
                Dim hashPass As String = PasswordHelper.HashPassword(m.Password)
                Dim akunId As Long = AkunModel.Insert(nimTrim, m.Email, hashPass, "mahasiswa", m.StatusAkun)
                Try
                    MahasiswaModel.Insert(akunId, nimTrim, m.Nama.Trim(), m.ProgramStudiId, m.KelasId, m.Angkatan, m.StatusMahasiswa)
                Catch
                    ' Rollback akun jika pembuatan profil mahasiswa gagal agar tidak meninggalkan akun yatim
                    Try : AkunModel.Delete(akunId) : Catch : End Try
                    Throw
                End Try
                PasswordHelper.CacheSessionPassword(akunId, m.Password)
                Return OperationResult.Ok("Akun mahasiswa " & m.Nama.Trim() & " (" & nimTrim & ") berhasil ditambahkan.")
            Else
                Dim hashPass As String = If(Not String.IsNullOrEmpty(m.Password), PasswordHelper.HashPassword(m.Password), "")
                AkunModel.Update(m.AkunId, nimTrim, m.Email, m.StatusAkun, hashPass)
                If Not String.IsNullOrEmpty(m.Password) Then PasswordHelper.CacheSessionPassword(m.AkunId, m.Password)
                MahasiswaModel.Update(m.MahasiswaId, nimTrim, m.Nama.Trim(), m.ProgramStudiId, m.KelasId, m.Angkatan, m.StatusMahasiswa)
                Return OperationResult.Ok("Data mahasiswa " & m.Nama.Trim() & " berhasil diperbarui.")
            End If
        Catch ex As Exception
            Return OperationResult.Fail(PesanErrorDb(ex, "Simpan mahasiswa"))
        End Try
    End Function

    Public Shared Function HapusMahasiswa(mahasiswaId As Long, akunId As Long) As OperationResult
        If mahasiswaId <= 0 OrElse akunId <= 0 Then Return OperationResult.Fail("ID mahasiswa tidak valid.")

        Try
            If Not AkunModel.Delete(akunId) Then
                Return OperationResult.Fail("Akun mahasiswa tidak ditemukan atau sudah dihapus.")
            End If
            Return OperationResult.Ok("Mahasiswa beserta akun login-nya berhasil dihapus.")
        Catch ex As Exception
            Return OperationResult.Fail(PesanErrorDb(ex, "Hapus mahasiswa"))
        End Try
    End Function

    Public Shared Function ToggleStatusMahasiswa(mahasiswaId As Long, akunId As Long, statusBaru As String) As OperationResult
        If mahasiswaId <= 0 OrElse akunId <= 0 Then Return OperationResult.Fail("ID mahasiswa tidak valid.")
        Dim statusNorm As String = If(statusBaru, "").Trim().ToLower()
        If statusNorm = "" Then Return OperationResult.Fail("Status akun tidak valid.")

        Try
            If Not AkunModel.UpdateStatus(akunId, statusNorm) Then
                Return OperationResult.Fail("Akun mahasiswa tidak ditemukan.")
            End If
            Return OperationResult.Ok("Status akun mahasiswa berhasil diubah menjadi " & statusNorm & ".")
        Catch ex As Exception
            Return OperationResult.Fail(PesanErrorDb(ex, "Ubah status mahasiswa"))
        End Try
    End Function

    Public Shared Function PerbaruiKelasMahasiswa(mahasiswaIds As IEnumerable(Of Long), kelasTujuanId As Long) As OperationResult
        If mahasiswaIds Is Nothing OrElse Not mahasiswaIds.Any() Then
            Return OperationResult.Fail("Pilih minimal satu mahasiswa untuk diperbarui kelasnya.")
        End If
        If kelasTujuanId <= 0 Then
            Return OperationResult.Fail("Pilih kelas tujuan pembaruan.")
        End If

        Try
            Dim list = mahasiswaIds.ToList()
            MahasiswaModel.UpdateKelasMassal(list, kelasTujuanId)
            Return OperationResult.Ok("Berhasil memperbarui kelas untuk " & list.Count & " mahasiswa.")
        Catch ex As Exception
            Return OperationResult.Fail(PesanErrorDb(ex, "Perbarui kelas mahasiswa"))
        End Try
    End Function

    ''' <summary>
    ''' Menghasilkan email mahasiswa resmi PNJ: {nama}.{jurusan}{angkatan2}@stu.pnj.ac.id
    ''' Contoh: Rafid Ismail Dwithama (TIK, 2025) -> rafid.ismail.dwithama.tik25@stu.pnj.ac.id
    ''' </summary>
    Public Shared Function GenerateEmailMahasiswa(nama As String, jurusanId As Long, angkatan As Integer, Optional fallbackJurusanText As String = "") As String
        Dim kdJurusan As String = fallbackJurusanText
        If jurusanId > 0 Then
            Try
                Dim dt = JurusanModel.GetById(jurusanId)
                If dt.Rows.Count > 0 Then
                    kdJurusan = dt.Rows(0)("kode").ToString()
                End If
            Catch
            End Try
        End If
        Return EmailHelper.GenerateMahasiswaEmail(nama, kdJurusan, angkatan)
    End Function

    ''' <summary>
    ''' Menghasilkan NIM mahasiswa otomatis sesuai struktur:
    ''' [Angkatan 2 digit][Kode Jenjang 1 digit][Kode Prodi 2 digit][Jalur Masuk 1 digit][Nomor Registrasi 4 digit]
    ''' Contoh: 2507411010
    ''' </summary>
    Public Shared Function GenerateNimMahasiswa(prodiId As Long, angkatan As Integer, jalurKode As String) As String
        Dim thnStr As String = (angkatan Mod 100).ToString("D2")
        Dim jenjangKode As String = "0"
        Dim kodeProdiStr As String = "74"

        If prodiId > 0 Then
            Try
                Dim dtProdi = ProgramStudiModel.GetById(prodiId)
                If dtProdi.Rows.Count > 0 Then
                    Dim r = dtProdi.Rows(0)
                    Dim jenjang As String = r("jenjang").ToString().Trim().ToUpper()
                    Dim kd As String = r("kode").ToString().Trim()
                    Dim namaProdi As String = r("nama").ToString().Trim()

                    ' Digit 3: Kode jenjang pendidikan (0 = D4 / Sarjana Terapan, 1 = D3, 2 = D2, 3 = D1, 9 = S2)
                    If jenjang.Contains("D4") OrElse jenjang.Contains("SARJANA") OrElse jenjang.Contains("TERAPAN") Then
                        jenjangKode = "0"
                    ElseIf jenjang.Contains("D3") OrElse jenjang.Contains("DIPLOMA 3") Then
                        jenjangKode = "1"
                    ElseIf jenjang.Contains("D1") Then
                        jenjangKode = "3"
                    ElseIf jenjang.Contains("D2") Then
                        jenjangKode = "2"
                    ElseIf jenjang.Contains("S2") OrElse jenjang.Contains("MAGISTER") Then
                        jenjangKode = "9"
                    Else
                        jenjangKode = "0"
                    End If

                    ' Digit 4-5: Kode prodi / jurusan di PNJ (misal 01 = Sipil, 02 = Mesin, 05 = Elektro, 31 = Akuntansi, 32 = Administrasi Niaga, 51 = TGP, 74 = TI)
                    Dim upNama = namaProdi.ToUpper()
                    Dim upKd = kd.ToUpper()

                    ' 1. Cek spesifik prodi TIK (Teknik Informatika = 74, TMD = 72, TMJ = 73, RKS = 75, TKJ = 71)
                    If upKd = "TI" OrElse upNama.Contains("TEKNIK INFORMATIKA") Then
                        kodeProdiStr = "74"
                    ElseIf upKd = "TMD" OrElse upNama.Contains("MULTIMEDIA DIGITAL") Then
                        kodeProdiStr = "72"
                    ElseIf upKd = "TMJ" OrElse upNama.Contains("MULTIMEDIA DAN JARINGAN") Then
                        kodeProdiStr = "73"
                    ElseIf upKd = "RKS" OrElse upNama.Contains("KEAMANAN SIBER") OrElse upNama.Contains("CYBER") Then
                        kodeProdiStr = "75"
                    ElseIf upKd = "TKJ" OrElse upNama.Contains("KOMPUTER DAN JARINGAN") Then
                        kodeProdiStr = "71"
                    ' 2. Cek per Jurusan PNJ
                    ElseIf upNama.Contains("SIPIL") OrElse upNama.Contains("GEDUNG") OrElse upNama.Contains("JALAN DAN JEMBATAN") Then
                        kodeProdiStr = "01"
                    ElseIf upNama.Contains("MESIN") OrElse upNama.Contains("KONVERSI ENERGI") OrElse upNama.Contains("ALAT BERAT") OrElse upNama.Contains("MANUFAKTUR") OrElse upNama.Contains("PEMBANGKIT") Then
                        kodeProdiStr = "02"
                    ElseIf upNama.Contains("ELEKTRO") OrElse upNama.Contains("ELEKTRONIKA") OrElse upNama.Contains("LISTRIK") OrElse upNama.Contains("TELEKOMUNIKASI") OrElse upNama.Contains("INSTRUMENTASI") OrElse upNama.Contains("OTOMASI") OrElse upNama.Contains("BROADBAND") Then
                        kodeProdiStr = "05"
                    ElseIf upNama.Contains("AKUNTANSI") OrElse upNama.Contains("KEUANGAN") OrElse upNama.Contains("PERBANKAN") OrElse upNama.Contains("PEMASARAN") Then
                        kodeProdiStr = "31"
                    ElseIf upNama.Contains("ADMINISTRASI") OrElse upNama.Contains("BISNIS") OrElse upNama.Contains("MICE") OrElse upNama.Contains("BAHASA INGGRIS") Then
                        kodeProdiStr = "32"
                    ElseIf upNama.Contains("GRAFIKA") OrElse upNama.Contains("PENERBITAN") OrElse upNama.Contains("DESAIN GRAFIS") OrElse upNama.Contains("CETAK") Then
                        kodeProdiStr = "51"
                    Else
                        kodeProdiStr = (Math.Abs(prodiId) Mod 100).ToString("D2")
                    End If
                End If
            Catch
            End Try
        End If

        ' Digit 6: Jalur masuk (1 digit, default "1" = Reguler)
        Dim jalurDigit As String = If(String.IsNullOrWhiteSpace(jalurKode), "1", jalurKode.Trim())
        If jalurDigit.Length > 1 Then jalurDigit = jalurDigit.Substring(0, 1)

        Dim prefix6 As String = thnStr & jenjangKode & kodeProdiStr & jalurDigit
        Dim nomorUrut As Integer = MahasiswaModel.GetNextNomorUrut(prefix6)

        Return prefix6 & nomorUrut.ToString("D4")
    End Function

    Private Shared Function BarisKeMahasiswaModel(row As DataRow) As MahasiswaDetailModel
        Dim m As New MahasiswaDetailModel With {
            .MahasiswaId = Convert.ToInt64(row("mahasiswa_id")),
            .AkunId = Convert.ToInt64(row("akun_id")),
            .Nim = row("nim").ToString(),
            .Nama = row("nama").ToString(),
            .Email = If(row("email") Is DBNull.Value, "", row("email").ToString()),
            .Username = row("username").ToString(),
            .StatusAkun = If(row("status") Is DBNull.Value, "aktif", row("status").ToString()),
            .ProgramStudiId = Convert.ToInt64(row("program_studi_id")),
            .ProgramStudi = If(row("prodi_nama") Is DBNull.Value, "-", row("prodi_nama").ToString()),
            .NamaProdi = If(row("prodi_nama") Is DBNull.Value, "-", row("prodi_nama").ToString()),
            .StatusMahasiswa = If(row("status_mahasiswa") Is DBNull.Value, "aktif", row("status_mahasiswa").ToString())
        }

        If row.Table.Columns.Contains("jurusan_id") AndAlso row("jurusan_id") IsNot DBNull.Value Then
            m.JurusanId = Convert.ToInt64(row("jurusan_id"))
        End If
        If row.Table.Columns.Contains("jurusan_nama") AndAlso row("jurusan_nama") IsNot DBNull.Value Then
            m.NamaJurusan = row("jurusan_nama").ToString()
        End If

        If row("kelas_id") IsNot DBNull.Value Then m.KelasId = Convert.ToInt64(row("kelas_id"))
        m.Kelas = If(row("kelas_nama") Is DBNull.Value, "-", row("kelas_nama").ToString())
        m.NamaKelas = m.Kelas
        If row("angkatan") IsNot DBNull.Value Then m.Angkatan = Convert.ToInt32(row("angkatan"))

        Return m
    End Function

    Private Shared Function PesanErrorDb(ex As Exception, aksi As String) As String
        Dim mex As MySqlException = TryCast(ex, MySqlException)
        If mex IsNot Nothing Then
            Select Case mex.Number
                Case 1062 : Return aksi & " gagal: data yang sama (NIM/username/email) sudah terdaftar."
                Case 1451 : Return aksi & " gagal: data masih dipakai oleh data evaluasi mahasiswa." & vbCrLf & "Saran: ubah status menjadi Nonaktif sebagai pengganti hapus."
                Case 1452 : Return aksi & " gagal: data referensi prodi atau kelas tidak ditemukan."
                Case 1644 : Return aksi & " ditolak oleh database: " & mex.Message
            End Select
        End If
        Return aksi & " gagal: " & ex.Message
    End Function

End Class
