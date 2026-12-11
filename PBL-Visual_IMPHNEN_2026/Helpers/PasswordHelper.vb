Imports System.Security.Cryptography

''' <summary>
''' Helper untuk verifikasi dan hashing password menggunakan BCrypt,
''' dengan fallback plaintext untuk kemudahan pengujian basis data lokal.
''' </summary>
Public Class PasswordHelper

    Private Shared ReadOnly _cacheLock As New Object()
    Private Shared ReadOnly _sessionPlainCache As New Dictionary(Of Long, String)()

    ''' <summary>Simpan sementara password plaintext hasil tambah/edit/reset di sesi admin aktif.</summary>
    Public Shared Sub CacheSessionPassword(akunId As Long, plainPassword As String)
        If akunId > 0 AndAlso Not String.IsNullOrEmpty(plainPassword) Then
            SyncLock _cacheLock
                _sessionPlainCache(akunId) = plainPassword
            End SyncLock
        End If
    End Sub

    ''' <summary>Ambil password plaintext dari cache sesi jika tersedia.</summary>
    Public Shared Function GetCachedSessionPassword(akunId As Long) As String
        SyncLock _cacheLock
            Dim val As String = Nothing
            If _sessionPlainCache.TryGetValue(akunId, val) Then Return val
            Return ""
        End SyncLock
    End Function

    ''' <summary>Membersihkan seluruh cache password sesi (dipanggil saat logout).</summary>
    Public Shared Sub ClearSessionCache()
        SyncLock _cacheLock
            _sessionPlainCache.Clear()
        End SyncLock
    End Sub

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
    ''' Menghasilkan password acak 8 karakter perpaduan huruf dan angka untuk mahasiswa.
    ''' Menggabungkan huruf besar, huruf kecil, dan angka dengan generator kriptografis aman.
    ''' </summary>
    Public Shared Function GeneratePasswordMahasiswa(Optional length As Integer = 8) As String
        If length < 6 Then length = 8
        Return GenerateSecurePassword(length)
    End Function

    ''' <summary>
    ''' Menghasilkan password acak 10 karakter untuk akun dosen.
    ''' Terdiri dari perpaduan huruf besar, huruf kecil, dan angka dengan generator kriptografis aman.
    ''' </summary>
    Public Shared Function GeneratePasswordDosen(Optional length As Integer = 10) As String
        If length < 6 Then length = 10
        Return GenerateSecurePassword(length)
    End Function

    Private Shared Function GenerateSecurePassword(length As Integer) As String
        Const upperChars As String = "ABCDEFGHJKLMNPQRSTUVWXYZ"
        Const lowerChars As String = "abcdefghjkmnpqrstuvwxyz"
        Const digitChars As String = "23456789"
        Const allChars As String = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghjkmnpqrstuvwxyz23456789"

        Dim result As New List(Of Char)()

        ' Minimal terdapat huruf besar, huruf kecil, dan angka
        result.Add(upperChars(RandomNumberGenerator.GetInt32(upperChars.Length)))
        result.Add(upperChars(RandomNumberGenerator.GetInt32(upperChars.Length)))
        result.Add(lowerChars(RandomNumberGenerator.GetInt32(lowerChars.Length)))
        result.Add(lowerChars(RandomNumberGenerator.GetInt32(lowerChars.Length)))
        result.Add(digitChars(RandomNumberGenerator.GetInt32(digitChars.Length)))
        result.Add(digitChars(RandomNumberGenerator.GetInt32(digitChars.Length)))

        While result.Count < length
            result.Add(allChars(RandomNumberGenerator.GetInt32(allChars.Length)))
        End While

        ' Acak urutan karakter (Fisher-Yates Shuffle)
        For i As Integer = result.Count - 1 To 1 Step -1
            Dim j As Integer = RandomNumberGenerator.GetInt32(i + 1)
            Dim temp = result(i)
            result(i) = result(j)
            result(j) = temp
        Next

        Return New String(result.ToArray())
    End Function

End Class
