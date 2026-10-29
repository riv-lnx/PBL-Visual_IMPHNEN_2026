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
        pnlLeft = New Panel()
        lblSub = New Label()
        lblJudul = New Label()
        lblMasuk = New Label()
        lblInfo = New Label()
        lblUsername = New Label()
        txtUsername = New TextBox()
        lblPassword = New Label()
        txtPassword = New TextBox()
        chkTampil = New CheckBox()
        btnLogin = New Button()
        lblStatus = New Label()
        pnlLeft.SuspendLayout()
        SuspendLayout()
        ' 
        ' pnlLeft
        ' 
        pnlLeft.BackColor = Color.FromArgb(CByte(31), CByte(58), CByte(95))
        pnlLeft.Controls.Add(lblSub)
        pnlLeft.Controls.Add(lblJudul)
        pnlLeft.Dock = DockStyle.Left
        pnlLeft.Location = New Point(0, 0)
        pnlLeft.Name = "pnlLeft"
        pnlLeft.Size = New Size(340, 480)
        pnlLeft.TabIndex = 0
        ' 
        ' lblSub
        ' 
        lblSub.AutoSize = True
        lblSub.Font = New Font("Arimo", 10.0F)
        lblSub.ForeColor = Color.FromArgb(CByte(200), CByte(215), CByte(235))
        lblSub.Location = New Point(32, 250)
        lblSub.MaximumSize = New Size(276, 0)
        lblSub.Name = "lblSub"
        lblSub.Size = New Size(248, 38)
        lblSub.TabIndex = 1
        lblSub.Text = "Sistem penentu kelayakan maju skripsi berbasis Logika Fuzzy."
        ' 
        ' lblJudul
        ' 
        lblJudul.AutoSize = True
        lblJudul.Font = New Font("Arimo", 22.0F, FontStyle.Bold)
        lblJudul.ForeColor = Color.White
        lblJudul.Location = New Point(28, 150)
        lblJudul.Name = "lblJudul"
        lblJudul.Size = New Size(161, 82)
        lblJudul.TabIndex = 0
        lblJudul.Text = "Kelayakan" & vbCrLf & "Skripsi"
        ' 
        ' lblMasuk
        ' 
        lblMasuk.AutoSize = True
        lblMasuk.Font = New Font("Arimo", 24.0F, FontStyle.Bold)
        lblMasuk.ForeColor = Color.FromArgb(CByte(31), CByte(58), CByte(95))
        lblMasuk.Location = New Point(408, 60)
        lblMasuk.Name = "lblMasuk"
        lblMasuk.Size = New Size(119, 45)
        lblMasuk.TabIndex = 1
        lblMasuk.Text = "Masuk"
        ' 
        ' lblInfo
        ' 
        lblInfo.AutoSize = True
        lblInfo.Font = New Font("Arimo", 10.0F)
        lblInfo.ForeColor = Color.Gray
        lblInfo.Location = New Point(411, 112)
        lblInfo.Name = "lblInfo"
        lblInfo.Size = New Size(247, 19)
        lblInfo.TabIndex = 2
        lblInfo.Text = "Silakan login menggunakan akun Anda"
        ' 
        ' lblUsername
        ' 
        lblUsername.AutoSize = True
        lblUsername.Font = New Font("Arimo", 10.0F, FontStyle.Bold)
        lblUsername.Location = New Point(411, 160)
        lblUsername.Name = "lblUsername"
        lblUsername.Size = New Size(76, 19)
        lblUsername.TabIndex = 3
        lblUsername.Text = "Username"
        ' 
        ' txtUsername
        ' 
        txtUsername.Font = New Font("Arimo", 12.0F)
        txtUsername.Location = New Point(411, 184)
        txtUsername.Name = "txtUsername"
        txtUsername.Size = New Size(340, 29)
        txtUsername.TabIndex = 0
        ' 
        ' lblPassword
        ' 
        lblPassword.AutoSize = True
        lblPassword.Font = New Font("Arimo", 10.0F, FontStyle.Bold)
        lblPassword.Location = New Point(411, 232)
        lblPassword.Name = "lblPassword"
        lblPassword.Size = New Size(73, 19)
        lblPassword.TabIndex = 5
        lblPassword.Text = "Password"
        ' 
        ' txtPassword
        ' 
        txtPassword.Font = New Font("Arimo", 12.0F)
        txtPassword.Location = New Point(411, 256)
        txtPassword.Name = "txtPassword"
        txtPassword.Size = New Size(340, 29)
        txtPassword.TabIndex = 1
        txtPassword.UseSystemPasswordChar = True
        ' 
        ' chkTampil
        ' 
        chkTampil.AutoSize = True
        chkTampil.Font = New Font("Arimo", 9.0F)
        chkTampil.Location = New Point(411, 296)
        chkTampil.Name = "chkTampil"
        chkTampil.Size = New Size(134, 19)
        chkTampil.TabIndex = 2
        chkTampil.Text = "Tampilkan password"
        chkTampil.UseVisualStyleBackColor = True
        ' 
        ' btnLogin
        ' 
        btnLogin.BackColor = Color.FromArgb(CByte(31), CByte(58), CByte(95))
        btnLogin.Cursor = Cursors.Hand
        btnLogin.FlatAppearance.BorderSize = 0
        btnLogin.FlatStyle = FlatStyle.Flat
        btnLogin.Font = New Font("Arimo", 11.0F, FontStyle.Bold)
        btnLogin.ForeColor = Color.White
        btnLogin.Location = New Point(411, 336)
        btnLogin.Name = "btnLogin"
        btnLogin.Size = New Size(340, 44)
        btnLogin.TabIndex = 3
        btnLogin.Text = "MASUK"
        btnLogin.UseVisualStyleBackColor = False
        ' 
        ' lblStatus
        ' 
        lblStatus.Font = New Font("Arimo", 9.0F)
        lblStatus.ForeColor = Color.Firebrick
        lblStatus.Location = New Point(411, 394)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(340, 50)
        lblStatus.TabIndex = 9
        ' 
        ' LoginForm
        ' 
        AcceptButton = btnLogin
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(820, 480)
        Controls.Add(lblStatus)
        Controls.Add(btnLogin)
        Controls.Add(chkTampil)
        Controls.Add(txtPassword)
        Controls.Add(lblPassword)
        Controls.Add(txtUsername)
        Controls.Add(lblUsername)
        Controls.Add(lblInfo)
        Controls.Add(lblMasuk)
        Controls.Add(pnlLeft)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "LoginForm"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Login - Kelayakan Skripsi"
        pnlLeft.ResumeLayout(False)
        pnlLeft.PerformLayout()
        ResumeLayout(False)
        PerformLayout()

    End Sub

    Friend WithEvents pnlLeft As System.Windows.Forms.Panel
    Friend WithEvents lblSub As System.Windows.Forms.Label
    Friend WithEvents lblJudul As System.Windows.Forms.Label
    Friend WithEvents lblMasuk As System.Windows.Forms.Label
    Friend WithEvents lblInfo As System.Windows.Forms.Label
    Friend WithEvents lblUsername As System.Windows.Forms.Label
    Friend WithEvents txtUsername As System.Windows.Forms.TextBox
    Friend WithEvents lblPassword As System.Windows.Forms.Label
    Friend WithEvents txtPassword As System.Windows.Forms.TextBox
    Friend WithEvents chkTampil As System.Windows.Forms.CheckBox
    Friend WithEvents btnLogin As System.Windows.Forms.Button
    Friend WithEvents lblStatus As System.Windows.Forms.Label

End Class