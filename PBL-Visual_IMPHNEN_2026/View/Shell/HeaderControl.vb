''' <summary>
''' Header kerangka: judul + subjudul halaman di kiri, periode dan identitas pengguna di kanan.
''' </summary>
Public Class HeaderControl

    Public Sub New()
        InitializeComponent()
        RoundedHelper.ApplyRegion(lblPeriod, 10)
    End Sub

    ''' <summary>Dipanggil kerangka setiap berpindah halaman.</summary>
    Public Sub SetPage(title As String, subtitle As String)
        lblTitle.Text = title
        lblSubtitle.Text = subtitle
    End Sub

    ''' <summary>Perbarui identitas pengguna dan periode dari AppSession.</summary>
    Public Sub RefreshUser()
        avatarUser.Initials = AppSession.UserInitials
        lblUserName.Text = AppSession.UserName
        lblUserRole.Text = AppSession.RoleText
        lblPeriod.Text = AppSession.AcademicPeriod
    End Sub

End Class
