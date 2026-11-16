Imports System.Text.RegularExpressions

''' <summary>
''' Helper untuk standarisasi dan pembuatan alamat email otomatis mahasiswa dan dosen di lingkungan Politeknik Negeri Jakarta (PNJ).
''' 
''' Format Resmi:
''' Mahasiswa : {nama}.{jurusan}{angkatan2}@stu.pnj.ac.id
'''             Contoh: Rafid Ismail Dwithama, Jurusan TIK, Angkatan 2025
'''             -> rafid.ismail.dwithama.tik25@stu.pnj.ac.id
''' 
''' Dosen     : {nama}@{jurusan}.pnj.ac.id
'''             Contoh: Chairul Fikri, Jurusan TIK
'''             -> chairul.fikri@tik.pnj.ac.id
''' </summary>
Public Class EmailHelper

    ''' <summary>
    ''' Membersihkan nama lengkap untuk format email:
    ''' - Menghilangkan gelar akademis di belakang koma (misal: "Chairul Fikri, M.Kom" -> "Chairul Fikri")
    ''' - Menghilangkan gelar kehormatan / akademis di depan (seperti Dr., Prof., Ir., Drs., Dra., H., Hj.)
    ''' - Menghapus tanda baca / karakter khusus (hanya menyisakan huruf dan angka)
    ''' - Mengubah ke huruf kecil (lowercase) dan memisahkan setiap kata dengan tanda titik (.)
    ''' </summary>
    Public Shared Function CleanNameForEmail(nama As String) As String
        If String.IsNullOrWhiteSpace(nama) Then Return ""

        Dim s As String = nama.Trim()

        ' 1. Hapus gelar di belakang koma (misal: ", M.Kom", ", S.T., M.T.", dsb.)
        Dim idxKoma As Integer = s.IndexOf(","c)
        If idxKoma >= 0 Then
            s = s.Substring(0, idxKoma).Trim()
        End If

        ' 2. Hapus prefix gelar depan (Prof., Dr., Dra., Drs., Ir., H., Hj.)
        Dim prefixes As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase) From {
            "prof", "dr", "dra", "drs", "ir", "h", "hj"
        }

        Dim words As New List(Of String)(s.Split(New Char() {" "c, vbTab(0)}, StringSplitOptions.RemoveEmptyEntries))
        While words.Count > 1
            Dim tokenBersih As String = Regex.Replace(words(0), "[^a-zA-Z]", "").ToLowerInvariant()
            If prefixes.Contains(tokenBersih) Then
                words.RemoveAt(0)
            Else
                Exit While
            End If
        End While

        s = String.Join(" ", words)

        ' 3. Ganti seluruh karakter selain huruf dan angka dengan spasi
        s = Regex.Replace(s, "[^a-zA-Z0-9\s]", " ")

        ' 4. Ambil kata-kata dan ubah ke lowercase
        Dim tokens As String() = s.Split(New Char() {" "c, vbTab(0)}, StringSplitOptions.RemoveEmptyEntries)
        If tokens.Length = 0 Then Return ""

        Dim listClean As New List(Of String)()
        For Each t In tokens
            Dim cleanT As String = t.Trim().ToLowerInvariant()
            If cleanT.Length > 0 Then listClean.Add(cleanT)
        Next

        Return String.Join(".", listClean)
    End Function

    ''' <summary>
    ''' Mengekstrak dan menstandarisasi kode jurusan PNJ menjadi huruf kecil:
    ''' - TIK (Teknik Informatika dan Komputer) -> "tik"
    ''' - TS (Teknik Sipil)                    -> "ts"
    ''' - TM (Teknik Mesin)                    -> "tm"
    ''' - TE (Teknik Elektro)                  -> "te"
    ''' - AK (Akuntansi)                       -> "ak"
    ''' - AN (Administrasi Niaga)              -> "an"
    ''' - TGP (Teknik Grafika Penerbitan)      -> "tgp"
    ''' </summary>
    Public Shared Function CleanJurusanCode(jurusanKodeOrText As String) As String
        If String.IsNullOrWhiteSpace(jurusanKodeOrText) Then Return "tik"

        Dim s As String = jurusanKodeOrText.Trim()
        If s.Contains("-"c) Then
            s = s.Split("-"c)(0).Trim()
        End If

        Dim up As String = s.ToUpperInvariant()
        If up.Contains("TIK") OrElse up.Contains("INFORMATIKA") Then
            Return "tik"
        ElseIf up.Contains("TS") OrElse up.Contains("SIPIL") Then
            Return "ts"
        ElseIf up.Contains("TM") OrElse up.Contains("MESIN") Then
            Return "tm"
        ElseIf up.Contains("TE") OrElse up.Contains("ELEKTRO") Then
            Return "te"
        ElseIf up.Contains("AK") OrElse up.Contains("AKUNTANSI") Then
            Return "ak"
        ElseIf up.Contains("AN") OrElse up.Contains("ADMINISTRASI") Then
            Return "an"
        ElseIf up.Contains("TGP") OrElse up.Contains("GRAFIKA") OrElse up.Contains("PENERBITAN") Then
            Return "tgp"
        End If

        Dim clean As String = Regex.Replace(s, "[^a-zA-Z0-9]", "").ToLowerInvariant()
        Return If(String.IsNullOrEmpty(clean), "tik", clean)
    End Function

    ''' <summary>
    ''' Menghasilkan email mahasiswa otomatis sesuai struktur resmi:
    ''' {nama}.{jurusan}{angkatan2}@stu.pnj.ac.id
    ''' Contoh: Rafid Ismail Dwithama (TIK, 2025) -> rafid.ismail.dwithama.tik25@stu.pnj.ac.id
    ''' </summary>
    Public Shared Function GenerateMahasiswaEmail(nama As String, jurusanKodeOrText As String, angkatan As Integer) As String
        Dim namaClean As String = CleanNameForEmail(nama)
        If String.IsNullOrEmpty(namaClean) Then Return ""

        Dim kdJurusan As String = CleanJurusanCode(jurusanKodeOrText)
        Dim thn2 As String = (angkatan Mod 100).ToString("D2")

        Return $"{namaClean}.{kdJurusan}{thn2}@stu.pnj.ac.id"
    End Function

    ''' <summary>
    ''' Menghasilkan email dosen otomatis sesuai struktur resmi:
    ''' {nama}@{jurusan}.pnj.ac.id
    ''' Contoh: Chairul Fikri (TIK) -> chairul.fikri@tik.pnj.ac.id
    ''' </summary>
    Public Shared Function GenerateDosenEmail(nama As String, jurusanKodeOrText As String) As String
        Dim namaClean As String = CleanNameForEmail(nama)
        If String.IsNullOrEmpty(namaClean) Then Return ""

        Dim kdJurusan As String = CleanJurusanCode(jurusanKodeOrText)

        Return $"{namaClean}@{kdJurusan}.pnj.ac.id"
    End Function

End Class
