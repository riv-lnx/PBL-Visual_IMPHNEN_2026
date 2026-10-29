' Pusat koneksi database.
Imports MySql.Data.MySqlClient

Public Class DBConnection

    Private Shared ReadOnly _connectionString As String =
    "Server=localhost;Port=3306;Database=pblvisual_2026_4;" &
    "Uid=root;Pwd=;SslMode=None;AllowPublicKeyRetrieval=True;"

    Public Shared Function GetConnection() As MySqlConnection
        Return New MySqlConnection(_connectionString)
    End Function

    ' Database connection test function
    Public Shared Function TestConnection(ByRef errorMessage As String) As Boolean
        Try
            Using conn = GetConnection()
                conn.Open()
            End Using
            errorMessage = ""
            Return True
        Catch ex As Exception
            errorMessage = ex.Message
            Return False
        End Try
    End Function

    ' Executes a SQL query and returns the result as a DataTable.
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

    ' Executes a SQL command that does not return any data (e.g., INSERT, UPDATE, DELETE).
    Public Shared Function ExecuteNonQuery(sql As String, ParamArray parameters() As MySqlParameter) As Integer
        Using conn = GetConnection()
            conn.Open()
            Using cmd As New MySqlCommand(sql, conn)
                If parameters IsNot Nothing Then cmd.Parameters.AddRange(parameters)
                Return cmd.ExecuteNonQuery()
            End Using
        End Using
    End Function

    ' Executes a SQL command that returns a single value.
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
