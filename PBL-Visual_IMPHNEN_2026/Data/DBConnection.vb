' Pusat koneksi dan eksekusi SQL yang terhubung dengan modul koneksi.vb.
Imports MySql.Data.MySqlClient

Public Class DBConnection

    Private Shared ReadOnly _koneksi As New koneksi()

    ''' <summary>
    ''' Mengambil instance MySqlConnection dari kelas koneksi (koneksi.vb).
    ''' </summary>
    Public Shared Function GetConnection() As MySqlConnection
        Return _koneksi.GetConn()
    End Function

    ''' <summary>
    ''' Menjalankan pengecekan koneksi menggunakan modul koneksi.vb.
    ''' </summary>
    Public Shared Sub CekKoneksi()
        _koneksi.CekKoneksi()
    End Sub

    ''' <summary>Menjalankan query SELECT dan mengembalikan hasilnya dalam bentuk DataTable.</summary>
    Public Shared Function ExecuteQuery(sql As String, ParamArray parameters() As MySqlParameter) As DataTable
        Dim dt As New DataTable()
        Using conn = GetConnection()
            Using cmd As New MySqlCommand(sql, conn)
                If parameters IsNot Nothing Then cmd.Parameters.AddRange(parameters)
                Using da As New MySqlDataAdapter(cmd)
                    da.Fill(dt)
                End Using
            End Using
        End Using
        Return dt
    End Function

    ''' <summary>Menjalankan perintah SQL non-query (INSERT, UPDATE, DELETE).</summary>
    Public Shared Function ExecuteNonQuery(sql As String, ParamArray parameters() As MySqlParameter) As Integer
        Using conn = GetConnection()
            conn.Open()
            Using cmd As New MySqlCommand(sql, conn)
                If parameters IsNot Nothing Then cmd.Parameters.AddRange(parameters)
                Return cmd.ExecuteNonQuery()
            End Using
        End Using
    End Function

    ''' <summary>Menjalankan perintah SQL dan mengembalikan nilai tunggal (skalar).</summary>
    Public Shared Function ExecuteScalar(sql As String, ParamArray parameters() As MySqlParameter) As Object
        Using conn = GetConnection()
            conn.Open()
            Using cmd As New MySqlCommand(sql, conn)
                If parameters IsNot Nothing Then cmd.Parameters.AddRange(parameters)
                Return cmd.ExecuteScalar()
            End Using
        End Using
    End Function

End Class
