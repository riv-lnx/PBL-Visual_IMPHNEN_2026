<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class SidebarControl
    Inherits System.Windows.Forms.UserControl

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        pnlMenu = New Panel()
        pnlBottom = New Panel()
        lineTop = New Panel()
        avatarUser = New AvatarCircle()
        lblUserName = New Label()
        lblUserRole = New Label()
        btnLogout = New SidebarButton()
        lblMenuCaption = New Label()
        pnlBrand = New Panel()
        avatarLogo = New AvatarCircle()
        lblBrand = New Label()
        lblBrandSub = New Label()
        pnlBottom.SuspendLayout()
        pnlBrand.SuspendLayout()
        SuspendLayout()
        '
        ' pnlMenu  (tombol menu dibuat lewat kode di LoadMenu)
        '
        pnlMenu.BackColor = AppTheme.Dark
        pnlMenu.Dock = DockStyle.Fill
        pnlMenu.Location = New Point(0, 120)
        pnlMenu.Name = "pnlMenu"
        pnlMenu.Size = New Size(260, 448)
        pnlMenu.TabIndex = 0
        '
        ' pnlBottom
        '
        pnlBottom.BackColor = AppTheme.Dark
        pnlBottom.Controls.Add(btnLogout)
        pnlBottom.Controls.Add(lblUserRole)
        pnlBottom.Controls.Add(lblUserName)
        pnlBottom.Controls.Add(avatarUser)
        pnlBottom.Controls.Add(lineTop)
        pnlBottom.Dock = DockStyle.Bottom
        pnlBottom.Location = New Point(0, 568)
        pnlBottom.Name = "pnlBottom"
        pnlBottom.Size = New Size(260, 132)
        pnlBottom.TabIndex = 1
        '
        ' lineTop
        '
        lineTop.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        lineTop.BackColor = Color.FromArgb(32, 72, 110)
        lineTop.Location = New Point(16, 0)
        lineTop.Name = "lineTop"
        lineTop.Size = New Size(228, 1)
        lineTop.TabIndex = 0
        '
        ' avatarUser
        '
        avatarUser.BackColor = AppTheme.Tertiary
        avatarUser.Font = New Font("Arial", 10.0F, FontStyle.Bold)
        avatarUser.ForeColor = Color.White
        avatarUser.Initials = "A"
        avatarUser.Location = New Point(20, 20)
        avatarUser.Name = "avatarUser"
        avatarUser.Size = New Size(40, 40)
        avatarUser.TabIndex = 1
        '
        ' lblUserName
        '
        lblUserName.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        lblUserName.AutoEllipsis = True
        lblUserName.BackColor = Color.Transparent
        lblUserName.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        lblUserName.ForeColor = Color.White
        lblUserName.Location = New Point(70, 20)
        lblUserName.Name = "lblUserName"
        lblUserName.Size = New Size(176, 20)
        lblUserName.TabIndex = 2
        lblUserName.Text = "Nama Pengguna"
        lblUserName.TextAlign = ContentAlignment.MiddleLeft
        '
        ' lblUserRole
        '
        lblUserRole.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        lblUserRole.BackColor = Color.Transparent
        lblUserRole.Font = New Font("Arial", 8.5F)
        lblUserRole.ForeColor = AppTheme.SidebarMuted
        lblUserRole.Location = New Point(70, 41)
        lblUserRole.Name = "lblUserRole"
        lblUserRole.Size = New Size(176, 18)
        lblUserRole.TabIndex = 3
        lblUserRole.Text = "Peran"
        lblUserRole.TextAlign = ContentAlignment.MiddleLeft
        '
        ' btnLogout
        '
        btnLogout.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        btnLogout.Icon = IconKind.Power
        btnLogout.Location = New Point(14, 76)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(232, 44)
        btnLogout.TabIndex = 4
        btnLogout.Text = "Keluar"
        '
        ' lblMenuCaption
        '
        lblMenuCaption.BackColor = Color.Transparent
        lblMenuCaption.Dock = DockStyle.Top
        lblMenuCaption.Font = New Font("Arial", 7.5F, FontStyle.Bold)
        lblMenuCaption.ForeColor = AppTheme.SidebarMuted
        lblMenuCaption.Location = New Point(0, 84)
        lblMenuCaption.Name = "lblMenuCaption"
        lblMenuCaption.Padding = New Padding(22, 0, 0, 4)
        lblMenuCaption.Size = New Size(260, 36)
        lblMenuCaption.TabIndex = 2
        lblMenuCaption.Text = "MENU"
        lblMenuCaption.TextAlign = ContentAlignment.BottomLeft
        '
        ' pnlBrand
        '
        pnlBrand.BackColor = AppTheme.Dark
        pnlBrand.Controls.Add(lblBrandSub)
        pnlBrand.Controls.Add(lblBrand)
        pnlBrand.Controls.Add(avatarLogo)
        pnlBrand.Dock = DockStyle.Top
        pnlBrand.Location = New Point(0, 0)
        pnlBrand.Name = "pnlBrand"
        pnlBrand.Size = New Size(260, 84)
        pnlBrand.TabIndex = 3
        '
        ' avatarLogo
        '
        avatarLogo.BackColor = Color.White
        avatarLogo.Font = New Font("Arial", 13.0F, FontStyle.Bold)
        avatarLogo.ForeColor = AppTheme.Primary
        avatarLogo.Initials = "E"
        avatarLogo.Location = New Point(20, 22)
        avatarLogo.Name = "avatarLogo"
        avatarLogo.Size = New Size(40, 40)
        avatarLogo.TabIndex = 0
        '
        ' lblBrand
        '
        lblBrand.AutoSize = True
        lblBrand.BackColor = Color.Transparent
        lblBrand.Font = New Font("Arial", 14.0F, FontStyle.Bold)
        lblBrand.ForeColor = Color.White
        lblBrand.Location = New Point(70, 20)
        lblBrand.Name = "lblBrand"
        lblBrand.Size = New Size(58, 22)
        lblBrand.TabIndex = 1
        lblBrand.Text = "EDOM"
        '
        ' lblBrandSub
        '
        lblBrandSub.AutoSize = True
        lblBrandSub.BackColor = Color.Transparent
        lblBrandSub.Font = New Font("Arial", 7.0F)
        lblBrandSub.ForeColor = AppTheme.SidebarMuted
        lblBrandSub.Location = New Point(72, 44)
        lblBrandSub.Name = "lblBrandSub"
        lblBrandSub.Size = New Size(140, 13)
        lblBrandSub.TabIndex = 2
        lblBrandSub.Text = "Evaluasi Dosen oleh Mahasiswa"
        '
        ' SidebarControl
        '
        AutoScaleDimensions = New SizeF(96.0F, 96.0F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = AppTheme.Dark
        Controls.Add(pnlMenu)
        Controls.Add(pnlBottom)
        Controls.Add(lblMenuCaption)
        Controls.Add(pnlBrand)
        Font = New Font("Arial", 10.0F)
        Name = "SidebarControl"
        Size = New Size(260, 700)
        pnlBottom.ResumeLayout(False)
        pnlBrand.ResumeLayout(False)
        pnlBrand.PerformLayout()
        ResumeLayout(False)

    End Sub

    Friend WithEvents pnlMenu As Panel
    Friend WithEvents pnlBottom As Panel
    Friend WithEvents lineTop As Panel
    Friend WithEvents avatarUser As AvatarCircle
    Friend WithEvents lblUserName As Label
    Friend WithEvents lblUserRole As Label
    Friend WithEvents btnLogout As SidebarButton
    Friend WithEvents lblMenuCaption As Label
    Friend WithEvents pnlBrand As Panel
    Friend WithEvents avatarLogo As AvatarCircle
    Friend WithEvents lblBrand As Label
    Friend WithEvents lblBrandSub As Label

End Class
