<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class HeaderControl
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
        lblTitle = New Label()
        lblSubtitle = New Label()
        lblPeriod = New Label()
        avatarUser = New AvatarCircle()
        lblUserName = New Label()
        lblUserRole = New Label()
        lineBottom = New Panel()
        SuspendLayout()
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Font = New Font("Segoe UI", 15.5F, FontStyle.Bold)
        lblTitle.ForeColor = Color.FromArgb(CByte(26), CByte(26), CByte(26))
        lblTitle.Location = New Point(28, 10)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(68, 28)
        lblTitle.TabIndex = 0
        lblTitle.Text = "Judul"
        lblTitle.UseMnemonic = False
        ' 
        ' lblSubtitle
        ' 
        lblSubtitle.AutoSize = True
        lblSubtitle.Font = New Font("Segoe UI", 9.0F)
        lblSubtitle.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        lblSubtitle.Location = New Point(30, 41)
        lblSubtitle.Name = "lblSubtitle"
        lblSubtitle.Size = New Size(57, 16)
        lblSubtitle.TabIndex = 1
        lblSubtitle.Text = "Subjudul"
        lblSubtitle.UseMnemonic = False
        ' 
        ' lblPeriod
        ' 
        lblPeriod.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        lblPeriod.BackColor = Color.FromArgb(238, 245, 255)
        lblPeriod.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        lblPeriod.ForeColor = Color.FromArgb(0, 70, 132)
        lblPeriod.Location = New Point(488, 22)
        lblPeriod.Name = "lblPeriod"
        lblPeriod.Size = New Size(256, 28)
        lblPeriod.TabIndex = 2
        lblPeriod.Text = "Periode"
        lblPeriod.TextAlign = ContentAlignment.MiddleCenter
        lblPeriod.UseMnemonic = False
        ' 
        ' avatarUser
        ' 
        avatarUser.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        avatarUser.BackColor = Color.FromArgb(CByte(0), CByte(70), CByte(132))
        avatarUser.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        avatarUser.ForeColor = Color.White
        avatarUser.Location = New Point(760, 16)
        avatarUser.Name = "avatarUser"
        avatarUser.Size = New Size(40, 40)
        avatarUser.TabIndex = 3
        ' 
        ' lblUserName
        ' 
        lblUserName.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        lblUserName.AutoEllipsis = True
        lblUserName.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        lblUserName.ForeColor = Color.FromArgb(CByte(26), CByte(26), CByte(26))
        lblUserName.Location = New Point(810, 15)
        lblUserName.Name = "lblUserName"
        lblUserName.Size = New Size(178, 20)
        lblUserName.TabIndex = 4
        lblUserName.Text = "Nama Pengguna"
        lblUserName.TextAlign = ContentAlignment.MiddleLeft
        lblUserName.UseMnemonic = False
        ' 
        ' lblUserRole
        ' 
        lblUserRole.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        lblUserRole.Font = New Font("Segoe UI", 8.5F)
        lblUserRole.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        lblUserRole.Location = New Point(810, 36)
        lblUserRole.Name = "lblUserRole"
        lblUserRole.Size = New Size(178, 18)
        lblUserRole.TabIndex = 5
        lblUserRole.Text = "Peran"
        lblUserRole.TextAlign = ContentAlignment.MiddleLeft
        lblUserRole.UseMnemonic = False
        ' 
        ' lineBottom
        ' 
        lineBottom.BackColor = Color.FromArgb(CByte(226), CByte(230), CByte(235))
        lineBottom.Dock = DockStyle.Bottom
        lineBottom.Location = New Point(0, 71)
        lineBottom.Name = "lineBottom"
        lineBottom.Size = New Size(1000, 1)
        lineBottom.TabIndex = 6
        ' 
        ' HeaderControl
        ' 
        AutoScaleDimensions = New SizeF(96.0F, 96.0F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.White
        Controls.Add(lineBottom)
        Controls.Add(lblUserRole)
        Controls.Add(lblUserName)
        Controls.Add(avatarUser)
        Controls.Add(lblPeriod)
        Controls.Add(lblSubtitle)
        Controls.Add(lblTitle)
        Font = New Font("Segoe UI", 9.5F)
        Name = "HeaderControl"
        Size = New Size(1000, 72)
        ResumeLayout(False)
        PerformLayout()

    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents lblSubtitle As Label
    Friend WithEvents lblPeriod As Label
    Friend WithEvents avatarUser As AvatarCircle
    Friend WithEvents lblUserName As Label
    Friend WithEvents lblUserRole As Label
    Friend WithEvents lineBottom As Panel

End Class
