Imports MySql.Data.MySqlClient

''' <summary>
''' Kelas koneksi database MySQL sesuai modul ajar.
''' Mengatur objek MySqlConnection ke database db_edom di server MySQL/XAMPP.
''' </summary>
Public Class koneksi

    Private Const ConnString As String = "Server=localhost;Database=db_edom;Uid=root;Pwd=;"

    ' Fungsi untuk mengambil objek koneksi baru yang thread-safe
    Public Function GetConn() As MySqlConnection
        Return New MySqlConnection(ConnString)
    End Function

    ' Sub/Method untuk tes apakah database sudah berhasil terkoneksi
    Public Sub CekKoneksi()
        Try
            Using db As MySqlConnection = GetConn()
                db.Open()
                MessageBox.Show("Koneksi ke Database MySQL Berhasil!", "Status Koneksi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End Using
        Catch ex As Exception
            MessageBox.Show("Koneksi Gagal! Pesan Error: " & ex.Message, "Error Koneksi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

End Class
