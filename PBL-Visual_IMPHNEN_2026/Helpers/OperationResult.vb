''' <summary>
''' Bentuk hasil STANDAR yang dikembalikan Controller ke View.
''' View cukup memeriksa .Success, lalu memakai .Message atau .Data.
'''
''' Contoh di Controller:
'''   Return OperationResult(Of UserModel).Ok(user)
'''   Return OperationResult(Of UserModel).Fail("Username atau password salah.")
''' Contoh di View:
'''   Dim result = AuthController.Login(username, password)
'''   If Not result.Success Then ShowStatus(result.Message) : Return
'''   Dim user = result.Data
''' </summary>
Public Class OperationResult

    Public Property Success As Boolean
    Public Property Message As String = ""

    ''' <summary>Hasil berhasil tanpa data (mis. simpan / hapus).</summary>
    Public Shared Function Ok(Optional message As String = "") As OperationResult
        Return New OperationResult With {.Success = True, .Message = message}
    End Function

    ''' <summary>Hasil gagal beserta alasannya.</summary>
    Public Shared Function Fail(message As String) As OperationResult
        Return New OperationResult With {.Success = False, .Message = message}
    End Function

End Class

''' <summary>Versi yang membawa data bertipe T (mis. UserModel, List(Of MahasiswaModel)).</summary>
Public Class OperationResult(Of T)
    Inherits OperationResult

    Public Property Data As T

    Public Shared Shadows Function Ok(data As T, Optional message As String = "") As OperationResult(Of T)
        Return New OperationResult(Of T) With {.Success = True, .Message = message, .Data = data}
    End Function

    Public Shared Shadows Function Fail(message As String) As OperationResult(Of T)
        Return New OperationResult(Of T) With {.Success = False, .Message = message}
    End Function

End Class