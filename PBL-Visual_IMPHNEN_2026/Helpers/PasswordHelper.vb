''' <summary>
''' Helper untuk verifikasi dan hashing password menggunakan BCrypt,
''' dengan fallback plaintext untuk kemudahan pengujian basis data lokal.
''' </summary>
Public Class PasswordHelper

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

End Class
