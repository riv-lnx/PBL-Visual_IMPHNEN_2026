''' <summary>
''' Helper untuk verifikasi dan hashing password menggunakan BCrypt,
''' dengan fallback plaintext untuk kemudahan pengujian basis data lokal.
''' </summary>
Public Class PasswordHelper

    Private Shared ReadOnly _sessionPlainCache As New Dictionary(Of Long, String)()

    ''' <summary>Simpan sementara password plaintext hasil tambah/edit/reset di sesi admin aktif.</summary>
    Public Shared Sub CacheSessionPassword(akunId As Long, plainPassword As String)
        If akunId > 0 AndAlso Not String.IsNullOrEmpty(plainPassword) Then
            _sessionPlainCache(akunId) = plainPassword
        End If
    End Sub

    ''' <summary>Ambil password plaintext dari cache sesi jika tersedia.</summary>
    Public Shared Function GetCachedSessionPassword(akunId As Long) As String
        Dim val As String = Nothing
        If _sessionPlainCache.TryGetValue(akunId, val) Then Return val
        Return ""
    End Function

    ''' <summary>
    ''' Memverifikasi kecocokan password plaintext terhadap hash BCrypt (atau teks langsung).
    ''' </summary>
    Public Shared Function VerifyPassword(password As String, hashOrPlain As String) As Boolean
        If String.IsNullOrEmpty(password) OrElse String.IsNullOrEmpty(hashOrPlain) Then
            Return False
        End If

        ' Format hash BCrypt diawali $2a$, $2b$, atau $2y$
        If hashOrPlain.StartsWith("$2") Then
            Try
                Return BCrypt.Net.BCrypt.Verify(password, hashOrPlain)
            Catch
                Return False
            End Try
        End If

        ' Fallback jika password di basis data disimpan plaintext
        Return password = hashOrPlain
    End Function

    ''' <summary>
    ''' Membuat hash BCrypt dari password plaintext.
    ''' </summary>
    Public Shared Function HashPassword(password As String) As String
        If String.IsNullOrEmpty(password) Then Return ""
        Return BCrypt.Net.BCrypt.HashPassword(password, workFactor:=10)
    End Function

    ''' <summary>
    ''' Menghasilkan password acak 8 digit perpaduan huruf dan angka untuk mahasiswa.
    ''' Menggabungkan huruf besar, huruf kecil, dan angka dengan posisi teracak secara aman.
    ''' </summary>
    Public Shared Function GeneratePasswordMahasiswa(Optional length As Integer = 8) As String
        If length < 6 Then length = 8
        Const upperChars As String = "ABCDEFGHJKLMNPQRSTUVWXYZ"
        Const lowerChars As String = "abcdefghjkmnpqrstuvwxyz"
        Const digitChars As String = "23456789"
        Const allChars As String = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghjkmnpqrstuvwxyz23456789"

        Dim rng As New Random()
        Dim result As New List(Of Char)()

        ' Minimal terdapat huruf besar, huruf kecil, dan angka
        result.Add(upperChars(rng.Next(upperChars.Length)))
        result.Add(upperChars(rng.Next(upperChars.Length)))
        result.Add(lowerChars(rng.Next(lowerChars.Length)))
        result.Add(lowerChars(rng.Next(lowerChars.Length)))
        result.Add(digitChars(rng.Next(digitChars.Length)))
        result.Add(digitChars(rng.Next(digitChars.Length)))

        While result.Count < length
            result.Add(allChars(rng.Next(allChars.Length)))
        End While

        ' Acak urutan karakter (Fisher-Yates Shuffle)
        For i As Integer = result.Count - 1 To 1 Step -1
            Dim j As Integer = rng.Next(i + 1)
            Dim temp = result(i)
            result(i) = result(j)
            result(j) = temp
        Next

        Return New String(result.ToArray())
    End Function

    ''' <summary>
    ''' Menghasilkan password acak 10 digit random untuk akun dosen.
    ''' Terdiri dari perpaduan huruf besar, huruf kecil, dan angka.
    ''' </summary>
    Public Shared Function GeneratePasswordDosen(Optional length As Integer = 10) As String
        If length < 6 Then length = 10
        Const upperChars As String = "ABCDEFGHJKLMNPQRSTUVWXYZ"
        Const lowerChars As String = "abcdefghjkmnpqrstuvwxyz"
        Const digitChars As String = "23456789"
        Const allChars As String = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghjkmnpqrstuvwxyz23456789"

        Dim rng As New Random()
        Dim result As New List(Of Char)()

        result.Add(upperChars(rng.Next(upperChars.Length)))
        result.Add(upperChars(rng.Next(upperChars.Length)))
        result.Add(lowerChars(rng.Next(lowerChars.Length)))
        result.Add(lowerChars(rng.Next(lowerChars.Length)))
        result.Add(digitChars(rng.Next(digitChars.Length)))
        result.Add(digitChars(rng.Next(digitChars.Length)))

        While result.Count < length
            result.Add(allChars(rng.Next(allChars.Length)))
        End While

        For i As Integer = result.Count - 1 To 1 Step -1
            Dim j As Integer = rng.Next(i + 1)
            Dim temp = result(i)
            result(i) = result(j)
            result(j) = temp
        Next

        Return New String(result.ToArray())
    End Function

End Class
