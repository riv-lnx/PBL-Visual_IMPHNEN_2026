<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class LoginForm
    Inherits System.Windows.Forms.Form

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
        pnlImage = New CurvedImagePanel()
        cardLogin = New RoundedPanel()
        lblStatus = New Label()
        btnLogin = New RoundedButton()
        lnkLupa = New LinkLabel()
        chkTampil = New CheckBox()
        txtPassword = New ModernInputBox()
        lblPassword = New Label()
        txtUsername = New ModernInputBox()
        lblUsername = New Label()
        lblLoginSub = New Label()
        lblLoginHeader = New Label()
        picLogo = New PictureBox()
        cardLogin.SuspendLayout()
        CType(picLogo, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' pnlImage
        ' 
        pnlImage.Dock = DockStyle.Left
        pnlImage.Location = New Point(0, 0)
        pnlImage.Name = "pnlImage"
        pnlImage.Size = New Size(520, 680)
        pnlImage.TabIndex = 99
        ' 
        ' cardLogin
        ' 
        cardLogin.BackColor = Color.White
        cardLogin.BorderColor = Color.FromArgb(CByte(226), CByte(230), CByte(238))
        cardLogin.BorderThickness = 1
        cardLogin.Controls.Add(lblStatus)
        cardLogin.Controls.Add(btnLogin)
        cardLogin.Controls.Add(lnkLupa)
        cardLogin.Controls.Add(chkTampil)
        cardLogin.Controls.Add(txtPassword)
        cardLogin.Controls.Add(lblPassword)
        cardLogin.Controls.Add(txtUsername)
        cardLogin.Controls.Add(lblUsername)
        cardLogin.Controls.Add(lblLoginSub)
        cardLogin.Controls.Add(lblLoginHeader)
        cardLogin.Controls.Add(picLogo)
        cardLogin.CornerRadius = 16
        cardLogin.Location = New Point(570, 100)
        cardLogin.Name = "cardLogin"
        cardLogin.ShowShadow = True
        cardLogin.Size = New Size(420, 470)
        cardLogin.TabIndex = 0
        cardLogin.TabStop = False
        ' 
        ' lblStatus
        ' 
        lblStatus.Font = New Font("Segoe UI", 8.5F)
        lblStatus.ForeColor = Color.FromArgb(CByte(220), CByte(53), CByte(69))
        lblStatus.Location = New Point(36, 364)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(348, 50)
        lblStatus.TabIndex = 99
        lblStatus.TextAlign = ContentAlignment.TopCenter
        ' 
        ' btnLogin
        ' 
        btnLogin.BackColor = Color.FromArgb(CByte(0), CByte(70), CByte(132))
        btnLogin.CornerRadius = 10
        btnLogin.FlatStyle = FlatStyle.Flat
        btnLogin.Font = New Font("Segoe UI", 10.5F, FontStyle.Bold)
        btnLogin.ForeColor = Color.White
        btnLogin.Location = New Point(36, 308)
        btnLogin.Name = "btnLogin"
        btnLogin.ShowShadow = True
        btnLogin.Size = New Size(348, 46)
        btnLogin.TabIndex = 4
        btnLogin.Text = "Masuk"
        btnLogin.UseVisualStyleBackColor = False
        ' 
        ' lnkLupa
        ' 
        lnkLupa.ActiveLinkColor = Color.FromArgb(CByte(0), CByte(43), CByte(80))
        lnkLupa.Font = New Font("Segoe UI", 8.25F, FontStyle.Bold)
        lnkLupa.LinkBehavior = LinkBehavior.HoverUnderline
        lnkLupa.LinkColor = Color.FromArgb(CByte(0), CByte(70), CByte(132))
        lnkLupa.Location = New Point(218, 274)
        lnkLupa.Name = "lnkLupa"
        lnkLupa.Size = New Size(166, 22)
        lnkLupa.TabIndex = 3
        lnkLupa.TabStop = True
        lnkLupa.Text = "Lupa Password?"
        lnkLupa.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' chkTampil
        ' 
        chkTampil.AutoSize = True
        chkTampil.Font = New Font("Segoe UI", 8.25F)
        chkTampil.ForeColor = Color.FromArgb(CByte(96), CByte(106), CByte(119))
        chkTampil.Location = New Point(38, 276)
        chkTampil.Name = "chkTampil"
        chkTampil.Size = New Size(107, 17)
        chkTampil.TabIndex = 2
        chkTampil.Text = "Tampilkan Sandi"
        chkTampil.UseVisualStyleBackColor = True
        ' 
        ' txtPassword
        ' 
        txtPassword.BackColor = Color.FromArgb(CByte(248), CByte(250), CByte(252))
        txtPassword.BorderColor = Color.FromArgb(CByte(226), CByte(230), CByte(238))
        txtPassword.CornerRadius = 10
        txtPassword.FocusedBorderColor = Color.FromArgb(CByte(0), CByte(70), CByte(132))
        txtPassword.Font = New Font("Segoe UI", 10F)
        txtPassword.Icon = IconKind.Lock
        txtPassword.IconColor = Color.FromArgb(CByte(148), CByte(163), CByte(184))
        txtPassword.IsPassword = True
        txtPassword.Location = New Point(36, 222)
        txtPassword.Name = "txtPassword"
        txtPassword.PlaceholderText = "Masukkan Password"
        txtPassword.ShowTogglePassword = True
        txtPassword.Size = New Size(348, 42)
        txtPassword.TabIndex = 1
        ' 
        ' lblPassword
        ' 
        lblPassword.AutoSize = True
        lblPassword.Font = New Font("Segoe UI", 7.5F, FontStyle.Bold)
        lblPassword.ForeColor = Color.FromArgb(CByte(71), CByte(85), CByte(105))
        lblPassword.Location = New Point(36, 204)
        lblPassword.Name = "lblPassword"
        lblPassword.Size = New Size(68, 12)
        lblPassword.TabIndex = 99
        lblPassword.Text = "KATA SANDI"
        ' 
        ' txtUsername
        ' 
        txtUsername.BackColor = Color.FromArgb(CByte(248), CByte(250), CByte(252))
        txtUsername.BorderColor = Color.FromArgb(CByte(226), CByte(230), CByte(238))
        txtUsername.CornerRadius = 10
        txtUsername.FocusedBorderColor = Color.FromArgb(CByte(0), CByte(70), CByte(132))
        txtUsername.Font = New Font("Segoe UI", 10F)
        txtUsername.Icon = IconKind.Users
        txtUsername.IconColor = Color.FromArgb(CByte(148), CByte(163), CByte(184))
        txtUsername.IsPassword = False
        txtUsername.Location = New Point(36, 150)
        txtUsername.Name = "txtUsername"
        txtUsername.PlaceholderText = "Masukkan NIM, NIP, atau Email"
        txtUsername.ShowTogglePassword = False
        txtUsername.Size = New Size(348, 42)
        txtUsername.TabIndex = 0
        ' 
        ' lblUsername
        ' 
        lblUsername.AutoSize = True
        lblUsername.Font = New Font("Segoe UI", 7.5F, FontStyle.Bold)
        lblUsername.ForeColor = Color.FromArgb(CByte(71), CByte(85), CByte(105))
        lblUsername.Location = New Point(36, 132)
        lblUsername.Name = "lblUsername"
        lblUsername.Size = New Size(106, 12)
        lblUsername.TabIndex = 99
        lblUsername.Text = "NIM / NIP / USERNAME"
        ' 
        ' lblLoginSub
        ' 
        lblLoginSub.Font = New Font("Segoe UI", 9F)
        lblLoginSub.ForeColor = Color.FromArgb(CByte(110), CByte(110), CByte(110))
        lblLoginSub.Location = New Point(0, 102)
        lblLoginSub.Name = "lblLoginSub"
        lblLoginSub.Size = New Size(420, 18)
        lblLoginSub.TabIndex = 99
        lblLoginSub.Text = "Silakan masuk ke akun EDOM Anda"
        lblLoginSub.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblLoginHeader
        ' 
        lblLoginHeader.Font = New Font("Segoe UI", 18F, FontStyle.Bold)
        lblLoginHeader.ForeColor = Color.FromArgb(CByte(0), CByte(43), CByte(80))
        lblLoginHeader.Location = New Point(0, 72)
        lblLoginHeader.Name = "lblLoginHeader"
        lblLoginHeader.Size = New Size(420, 30)
        lblLoginHeader.TabIndex = 99
        lblLoginHeader.Text = "Masuk"
        lblLoginHeader.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' picLogo
        ' 
        picLogo.BackColor = Color.Transparent
        picLogo.Location = New Point(184, 18)
        picLogo.Name = "picLogo"
        picLogo.Size = New Size(52, 52)
        picLogo.SizeMode = PictureBoxSizeMode.Zoom
        picLogo.TabIndex = 99
        picLogo.TabStop = False
        ' 
        ' LoginForm
        ' 
        AcceptButton = btnLogin
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(244), CByte(246), CByte(250))
        ClientSize = New Size(1040, 680)
        Controls.Add(cardLogin)
        Controls.Add(pnlImage)
        MinimumSize = New Size(980, 640)
        Name = "LoginForm"
        StartPosition = FormStartPosition.CenterScreen
        Text = "EDOM - Evaluasi Dosen Oleh Mahasiswa"
        cardLogin.ResumeLayout(False)
        cardLogin.PerformLayout()
        CType(picLogo, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)

    End Sub

    Friend WithEvents pnlImage As CurvedImagePanel
    Friend WithEvents cardLogin As RoundedPanel
    Friend WithEvents picLogo As PictureBox
    Friend WithEvents lblLoginHeader As Label
    Friend WithEvents lblLoginSub As Label
    Friend WithEvents lblUsername As Label
    Friend WithEvents txtUsername As ModernInputBox
    Friend WithEvents lblPassword As Label
    Friend WithEvents txtPassword As ModernInputBox
    Friend WithEvents chkTampil As CheckBox
    Friend WithEvents lnkLupa As LinkLabel
    Friend WithEvents btnLogin As RoundedButton
    Friend WithEvents lblStatus As Label

End Class
