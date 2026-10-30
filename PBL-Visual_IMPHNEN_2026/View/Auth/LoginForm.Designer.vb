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
        lblLogoS = New Label()
        lblBrand = New Label()
        lblBrandSub = New Label()
        lblLogin = New Label()
        lblUsername = New Label()
        txtUsername = New TextBox()
        lineUsername = New Panel()
        lblPassword = New Label()
        txtPassword = New TextBox()
        linePassword = New Panel()
        chkTampil = New CheckBox()
        lnkLupa = New LinkLabel()
        btnLogin = New RoundedButton()
        lblStatus = New Label()
        SuspendLayout()
        ' 
        ' pnlImage
        ' 
        pnlImage.Dock = DockStyle.Left
        pnlImage.Location = New Point(0, 0)
        pnlImage.Name = "pnlImage"
        pnlImage.Size = New Size(438, 640)
        pnlImage.TabIndex = 10
        ' 
        ' lblLogoS
        ' 
        lblLogoS.BackColor = Color.FromArgb(CByte(0), CByte(82), CByte(158))
        lblLogoS.Font = New Font("Microsoft Sans Serif", 11.0F, FontStyle.Bold)
        lblLogoS.ForeColor = Color.White
        lblLogoS.Location = New Point(600, 48)
        lblLogoS.Name = "lblLogoS"
        lblLogoS.Size = New Size(36, 28)
        lblLogoS.TabIndex = 11
        lblLogoS.Text = "S"
        lblLogoS.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblBrand
        ' 
        lblBrand.AutoSize = True
        lblBrand.Font = New Font("Microsoft Sans Serif", 10.0F, FontStyle.Bold)
        lblBrand.ForeColor = Color.FromArgb(CByte(0), CByte(82), CByte(158))
        lblBrand.Location = New Point(644, 43)
        lblBrand.Name = "lblBrand"
        lblBrand.Size = New Size(66, 17)
        lblBrand.TabIndex = 12
        lblBrand.Text = "SIDANG"
        ' 
        ' lblBrandSub
        ' 
        lblBrandSub.AutoSize = True
        lblBrandSub.Font = New Font("Microsoft Sans Serif", 6.5F)
        lblBrandSub.ForeColor = Color.FromArgb(CByte(0), CByte(82), CByte(158))
        lblBrandSub.Location = New Point(646, 62)
        lblBrandSub.Name = "lblBrandSub"
        lblBrandSub.Size = New Size(113, 12)
        lblBrandSub.TabIndex = 13
        lblBrandSub.Text = "SISTEM AKADEMIK PTN"
        ' 
        ' lblLogin
        ' 
        lblLogin.AutoSize = True
        lblLogin.Font = New Font("Microsoft Sans Serif", 26.0F, FontStyle.Bold)
        lblLogin.ForeColor = Color.FromArgb(CByte(26), CByte(26), CByte(26))
        lblLogin.Location = New Point(596, 206)
        lblLogin.Name = "lblLogin"
        lblLogin.Size = New Size(129, 39)
        lblLogin.TabIndex = 14
        lblLogin.Text = "LOGIN"
        ' 
        ' lblUsername
        ' 
        lblUsername.AutoSize = True
        lblUsername.Font = New Font("Microsoft Sans Serif", 7.5F, FontStyle.Bold)
        lblUsername.ForeColor = Color.FromArgb(CByte(110), CByte(110), CByte(110))
        lblUsername.Location = New Point(600, 282)
        lblUsername.Name = "lblUsername"
        lblUsername.Size = New Size(61, 13)
        lblUsername.TabIndex = 15
        lblUsername.Text = "NIM / NIP"
        ' 
        ' txtUsername
        ' 
        txtUsername.BorderStyle = BorderStyle.None
        txtUsername.Font = New Font("Microsoft Sans Serif", 11.0F)
        txtUsername.Location = New Point(600, 304)
        txtUsername.Name = "txtUsername"
        txtUsername.PlaceholderText = "Masukkan NIM atau NIP"
        txtUsername.Size = New Size(320, 17)
        txtUsername.TabIndex = 0
        ' 
        ' lineUsername
        ' 
        lineUsername.BackColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        lineUsername.Location = New Point(600, 330)
        lineUsername.Name = "lineUsername"
        lineUsername.Size = New Size(320, 1)
        lineUsername.TabIndex = 16
        ' 
        ' lblPassword
        ' 
        lblPassword.AutoSize = True
        lblPassword.Font = New Font("Microsoft Sans Serif", 7.5F, FontStyle.Bold)
        lblPassword.ForeColor = Color.FromArgb(CByte(110), CByte(110), CByte(110))
        lblPassword.Location = New Point(600, 356)
        lblPassword.Name = "lblPassword"
        lblPassword.Size = New Size(75, 13)
        lblPassword.TabIndex = 17
        lblPassword.Text = "PASSWORD"
        ' 
        ' txtPassword
        ' 
        txtPassword.BorderStyle = BorderStyle.None
        txtPassword.Font = New Font("Microsoft Sans Serif", 11.0F)
        txtPassword.Location = New Point(600, 378)
        txtPassword.Name = "txtPassword"
        txtPassword.PlaceholderText = "Masukkan Password"
        txtPassword.Size = New Size(320, 17)
        txtPassword.TabIndex = 1
        txtPassword.UseSystemPasswordChar = True
        ' 
        ' linePassword
        ' 
        linePassword.BackColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        linePassword.Location = New Point(600, 404)
        linePassword.Name = "linePassword"
        linePassword.Size = New Size(320, 1)
        linePassword.TabIndex = 18
        ' 
        ' chkTampil
        ' 
        chkTampil.AutoSize = True
        chkTampil.Font = New Font("Microsoft Sans Serif", 8.0F)
        chkTampil.ForeColor = Color.FromArgb(CByte(90), CByte(90), CByte(90))
        chkTampil.Location = New Point(598, 418)
        chkTampil.Name = "chkTampil"
        chkTampil.Size = New Size(102, 17)
        chkTampil.TabIndex = 2
        chkTampil.Text = "Show Password"
        chkTampil.UseVisualStyleBackColor = True
        ' 
        ' lnkLupa
        ' 
        lnkLupa.ActiveLinkColor = Color.FromArgb(CByte(0), CByte(82), CByte(158))
        lnkLupa.Font = New Font("Microsoft Sans Serif", 8.5F, FontStyle.Bold)
        lnkLupa.LinkBehavior = LinkBehavior.HoverUnderline
        lnkLupa.LinkColor = Color.FromArgb(CByte(26), CByte(26), CByte(26))
        lnkLupa.Location = New Point(740, 416)
        lnkLupa.Name = "lnkLupa"
        lnkLupa.Size = New Size(180, 22)
        lnkLupa.TabIndex = 3
        lnkLupa.TabStop = True
        lnkLupa.Text = "Forgot your password?"
        lnkLupa.TextAlign = ContentAlignment.MiddleRight
        lnkLupa.VisitedLinkColor = Color.FromArgb(CByte(26), CByte(26), CByte(26))
        ' 
        ' btnLogin
        ' 
        btnLogin.BackColor = Color.FromArgb(CByte(0), CByte(82), CByte(158))
        btnLogin.FlatStyle = FlatStyle.Flat
        btnLogin.Font = New Font("Microsoft Sans Serif", 10.0F, FontStyle.Bold)
        btnLogin.ForeColor = Color.White
        btnLogin.Location = New Point(594, 474)
        btnLogin.Name = "btnLogin"
        btnLogin.Size = New Size(332, 52)
        btnLogin.TabIndex = 4
        btnLogin.Text = "LOGIN →"
        btnLogin.UseVisualStyleBackColor = False
        ' 
        ' lblStatus
        ' 
        lblStatus.Font = New Font("Microsoft Sans Serif", 9.0F)
        lblStatus.ForeColor = Color.Firebrick
        lblStatus.Location = New Point(600, 536)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(320, 48)
        lblStatus.TabIndex = 19
        ' 
        ' LoginForm
        ' 
        AcceptButton = btnLogin
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(980, 640)
        Controls.Add(lblStatus)
        Controls.Add(btnLogin)
        Controls.Add(lnkLupa)
        Controls.Add(chkTampil)
        Controls.Add(linePassword)
        Controls.Add(txtPassword)
        Controls.Add(lblPassword)
        Controls.Add(lineUsername)
        Controls.Add(txtUsername)
        Controls.Add(lblUsername)
        Controls.Add(lblLogin)
        Controls.Add(lblBrandSub)
        Controls.Add(lblBrand)
        Controls.Add(lblLogoS)
        Controls.Add(pnlImage)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "LoginForm"
        StartPosition = FormStartPosition.CenterScreen
        Text = "SIDANG - Login"
        ResumeLayout(False)
        PerformLayout()

    End Sub

    Friend WithEvents pnlImage As CurvedImagePanel
    Friend WithEvents lblLogoS As System.Windows.Forms.Label
    Friend WithEvents lblBrand As System.Windows.Forms.Label
    Friend WithEvents lblBrandSub As System.Windows.Forms.Label
    Friend WithEvents lblLogin As System.Windows.Forms.Label
    Friend WithEvents lblUsername As System.Windows.Forms.Label
    Friend WithEvents txtUsername As System.Windows.Forms.TextBox
    Friend WithEvents lineUsername As System.Windows.Forms.Panel
    Friend WithEvents lblPassword As System.Windows.Forms.Label
    Friend WithEvents txtPassword As System.Windows.Forms.TextBox
    Friend WithEvents linePassword As System.Windows.Forms.Panel
    Friend WithEvents chkTampil As System.Windows.Forms.CheckBox
    Friend WithEvents lnkLupa As System.Windows.Forms.LinkLabel
    Friend WithEvents btnLogin As RoundedButton
    Friend WithEvents lblStatus As System.Windows.Forms.Label

End Class