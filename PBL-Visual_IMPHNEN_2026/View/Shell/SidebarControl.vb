''' <summary>
''' Sidebar kerangka. Isi menunya dibangun lewat kode sesuai peran (lihat PageFactory.GetMenu).
'''   MenuSelected    : pengguna mengklik sebuah menu (membawa kunci menu)
'''   LogoutRequested : pengguna mengklik Keluar
''' </summary>
Public Class SidebarControl

    Public Event MenuSelected(key As String)
    Public Event LogoutRequested()

    Private ReadOnly _buttons As New List(Of SidebarButton)

    Public Sub New()
        InitializeComponent()
    End Sub

    ''' <summary>Bangun ulang daftar tombol menu.</summary>
    Public Sub LoadMenu(items As IEnumerable(Of MenuItemInfo))
        pnlMenu.SuspendLayout()

        For Each old As SidebarButton In _buttons
            pnlMenu.Controls.Remove(old)
            old.Dispose()
        Next
        _buttons.Clear()

        Dim padX As Integer = RoundedHelper.Px(Me, 14)
        Dim h As Integer = RoundedHelper.Px(Me, 44)
        Dim gap As Integer = RoundedHelper.Px(Me, 6)
        Dim y As Integer = RoundedHelper.Px(Me, 4)

        For Each item As MenuItemInfo In items
            Dim btn As New SidebarButton With {
                .Text = item.Text,
                .Icon = item.Icon,
                .Tag = item.Key,
                .Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right,
                .Location = New Point(padX, y),
                .Size = New Size(pnlMenu.ClientSize.Width - padX * 2, h)
            }
            AddHandler btn.Click, AddressOf MenuButton_Click
            pnlMenu.Controls.Add(btn)
            _buttons.Add(btn)
            y += h + gap
        Next

        pnlMenu.ResumeLayout()
    End Sub

    ''' <summary>Tandai menu yang sedang dibuka.</summary>
    Public Sub SetActive(key As String)
        For Each btn As SidebarButton In _buttons
            btn.IsActive = (CStr(btn.Tag) = key)
        Next
    End Sub

    ''' <summary>Perbarui nama, peran, dan inisial pengguna dari AppSession.</summary>
    Public Sub RefreshUser()
        avatarUser.Initials = AppSession.UserInitials
        lblUserName.Text = AppSession.UserName
        lblUserRole.Text = AppSession.RoleText
    End Sub

    Private Sub MenuButton_Click(sender As Object, e As EventArgs)
        RaiseEvent MenuSelected(CStr(DirectCast(sender, SidebarButton).Tag))
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        RaiseEvent LogoutRequested()
    End Sub

End Class
