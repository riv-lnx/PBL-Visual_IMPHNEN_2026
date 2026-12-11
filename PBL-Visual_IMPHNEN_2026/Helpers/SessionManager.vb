''' <summary>
''' Pengelola sesi pengguna aplikasi berbasis UserModel dan AppSession.
''' </summary>
Public Class SessionManager

    Public Shared Property CurrentUser As UserModel
        Get
            Return AppSession.CurrentUser
        End Get
        Set(value As UserModel)
            If value Is Nothing Then
                AppSession.SignOut()
            Else
                AppSession.SignIn(value)
            End If
        End Set
    End Property

    Public Shared ReadOnly Property IsLoggedIn As Boolean
        Get
            Return AppSession.CurrentUser IsNot Nothing
        End Get
    End Property

    Public Shared Sub SetSession(user As UserModel)
        CurrentUser = user
    End Sub

    Public Shared Sub Logout()
        AppSession.SignOut()
    End Sub

End Class
