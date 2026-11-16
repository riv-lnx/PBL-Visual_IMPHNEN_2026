<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormDosen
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
        lblJudul = New Label()
        lblSubjudul = New Label()
        tblForm = New TableLayoutPanel()
        lblNip = New Label()
        txtNip = New TextBox()
        lblNama = New Label()
        txtNama = New TextBox()
        lblJurusan = New Label()
        cmbJurusan = New ComboBox()
        lblProdi = New Label()
        cmbProdi = New ComboBox()
        lblEmail = New Label()
        pnlEmail = New Panel()
        txtEmail = New TextBox()
        btnGenerateEmail = New RoundedButton()
        lblStatusAkun = New Label()
        cmbStatusAkun = New ComboBox()
        lblPassword = New Label()
        pnlPassword = New Panel()
        txtPassword = New TextBox()
        btnTogglePassword = New Button()
        btnGeneratePassword = New RoundedButton()
        lblInfoPassword = New Label()
        pnlTombol = New Panel()
        btnBatal = New RoundedButton()
        btnSimpan = New RoundedButton()
        tblForm.SuspendLayout()
        pnlEmail.SuspendLayout()
        pnlTombol.SuspendLayout()
        SuspendLayout()
        ' 
        ' lblJudul
        ' 
        lblJudul.Dock = DockStyle.Top
        lblJudul.Font = New Font("Arial", 14F, FontStyle.Bold)
        lblJudul.ForeColor = Color.FromArgb(0, 43, 80)
        lblJudul.Location = New Point(24, 20)
        lblJudul.Name = "lblJudul"
        lblJudul.Size = New Size(472, 30)
        lblJudul.TabIndex = 0
        lblJudul.Text = "Tambah Dosen"
        ' 
        ' lblSubjudul
        ' 
        lblSubjudul.Dock = DockStyle.Top
        lblSubjudul.ForeColor = Color.FromArgb(96, 106, 119)
        lblSubjudul.Location = New Point(24, 50)
        lblSubjudul.Name = "lblSubjudul"
        lblSubjudul.Size = New Size(472, 30)
        lblSubjudul.TabIndex = 1
        lblSubjudul.Text = "NIP dipakai sebagai username untuk login."
        ' 
        ' tblForm
        ' 
        tblForm.ColumnCount = 2
        tblForm.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 130F))
        tblForm.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tblForm.Controls.Add(lblNip, 0, 0)
        tblForm.Controls.Add(txtNip, 1, 0)
        tblForm.Controls.Add(lblNama, 0, 1)
        tblForm.Controls.Add(txtNama, 1, 1)
        tblForm.Controls.Add(lblJurusan, 0, 2)
        tblForm.Controls.Add(cmbJurusan, 1, 2)
        tblForm.Controls.Add(lblProdi, 0, 3)
        tblForm.Controls.Add(cmbProdi, 1, 3)
        tblForm.Controls.Add(lblEmail, 0, 4)
        tblForm.Controls.Add(pnlEmail, 1, 4)
        tblForm.Controls.Add(lblStatusAkun, 0, 5)
        tblForm.Controls.Add(cmbStatusAkun, 1, 5)
        tblForm.Controls.Add(lblPassword, 0, 6)
        tblForm.Controls.Add(pnlPassword, 1, 6)
        tblForm.Controls.Add(lblInfoPassword, 1, 7)
        tblForm.Dock = DockStyle.Fill
        tblForm.Location = New Point(24, 80)
        tblForm.Name = "tblForm"
        tblForm.RowCount = 8
        tblForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 38F))
        tblForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 38F))
        tblForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 38F))
        tblForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 38F))
        tblForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 38F))
        tblForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 38F))
        tblForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 38F))
        tblForm.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tblForm.Size = New Size(472, 318)
        tblForm.TabIndex = 2
        ' 
        ' lblNip
        ' 
        lblNip.Anchor = AnchorStyles.Left
        lblNip.AutoSize = True
        lblNip.Name = "lblNip"
        lblNip.TabIndex = 0
        lblNip.Text = "NIP *"
        ' 
        ' txtNip
        ' 
        txtNip.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        txtNip.MaxLength = 30
        txtNip.Name = "txtNip"
        txtNip.TabIndex = 1
        ' 
        ' lblNama
        ' 
        lblNama.Anchor = AnchorStyles.Left
        lblNama.AutoSize = True
        lblNama.Name = "lblNama"
        lblNama.TabIndex = 2
        lblNama.Text = "Nama Lengkap *"
        ' 
        ' txtNama
        ' 
        txtNama.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        txtNama.MaxLength = 100
        txtNama.Name = "txtNama"
        txtNama.TabIndex = 3
        ' 
        ' lblJurusan
        ' 
        lblJurusan.Anchor = AnchorStyles.Left
        lblJurusan.AutoSize = True
        lblJurusan.Name = "lblJurusan"
        lblJurusan.TabIndex = 4
        lblJurusan.Text = "Jurusan *"
        ' 
        ' cmbJurusan
        ' 
        cmbJurusan.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        cmbJurusan.DropDownStyle = ComboBoxStyle.DropDownList
        cmbJurusan.Name = "cmbJurusan"
        cmbJurusan.TabIndex = 5
        ' 
        ' lblProdi
        ' 
        lblProdi.Anchor = AnchorStyles.Left
        lblProdi.AutoSize = True
        lblProdi.Name = "lblProdi"
        lblProdi.TabIndex = 6
        lblProdi.Text = "Program Studi *"
        ' 
        ' cmbProdi
        ' 
        cmbProdi.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        cmbProdi.DropDownStyle = ComboBoxStyle.DropDownList
        cmbProdi.Name = "cmbProdi"
        cmbProdi.TabIndex = 7
        ' 
        ' lblEmail
        ' 
        lblEmail.Anchor = AnchorStyles.Left
        lblEmail.AutoSize = True
        lblEmail.Name = "lblEmail"
        lblEmail.TabIndex = 8
        lblEmail.Text = "Email"
        ' 
        ' pnlEmail
        ' 
        pnlEmail.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        pnlEmail.Controls.Add(btnGenerateEmail)
        pnlEmail.Controls.Add(txtEmail)
        pnlEmail.Location = New Point(133, 156)
        pnlEmail.Name = "pnlEmail"
        pnlEmail.Size = New Size(336, 30)
        pnlEmail.TabIndex = 9
        ' 
        ' txtEmail
        ' 
        txtEmail.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        txtEmail.Location = New Point(0, 4)
        txtEmail.MaxLength = 100
        txtEmail.Name = "txtEmail"
        txtEmail.Size = New Size(210, 22)
        txtEmail.TabIndex = 0
        ' 
        ' btnGenerateEmail
        ' 
        btnGenerateEmail.Anchor = AnchorStyles.Right
        btnGenerateEmail.BackColor = Color.FromArgb(0, 70, 132)
        btnGenerateEmail.Font = New Font("Arial", 8.5F, FontStyle.Bold)
        btnGenerateEmail.ForeColor = Color.White
        btnGenerateEmail.Icon = IconKind.Refresh
        btnGenerateEmail.Location = New Point(216, 1)
        btnGenerateEmail.Name = "btnGenerateEmail"
        btnGenerateEmail.Size = New Size(120, 28)
        btnGenerateEmail.TabIndex = 1
        btnGenerateEmail.Text = "Auto Email"
        ' 
        ' lblStatusAkun
        ' 
        lblStatusAkun.Anchor = AnchorStyles.Left
        lblStatusAkun.AutoSize = True
        lblStatusAkun.Name = "lblStatusAkun"
        lblStatusAkun.TabIndex = 10
        lblStatusAkun.Text = "Status Akun"
        ' 
        ' cmbStatusAkun
        ' 
        cmbStatusAkun.Anchor = AnchorStyles.Left
        cmbStatusAkun.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStatusAkun.Items.AddRange(New Object() {"Aktif", "Nonaktif"})
        cmbStatusAkun.Name = "cmbStatusAkun"
        cmbStatusAkun.Size = New Size(160, 24)
        cmbStatusAkun.TabIndex = 11
        ' 
        ' lblPassword
        ' 
        lblPassword.Anchor = AnchorStyles.Left
        lblPassword.AutoSize = True
        lblPassword.Name = "lblPassword"
        lblPassword.TabIndex = 12
        lblPassword.Text = "Password"
        ' 
        ' pnlPassword
        ' 
        pnlPassword.Controls.Add(txtPassword)
        pnlPassword.Controls.Add(btnTogglePassword)
        pnlPassword.Controls.Add(btnGeneratePassword)
        pnlPassword.Dock = DockStyle.Fill
        pnlPassword.Location = New Point(133, 231)
        pnlPassword.Margin = New Padding(3, 3, 3, 3)
        pnlPassword.Name = "pnlPassword"
        pnlPassword.Size = New Size(336, 32)
        pnlPassword.TabIndex = 13
        ' 
        ' txtPassword
        ' 
        txtPassword.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        txtPassword.Location = New Point(0, 5)
        txtPassword.MaxLength = 50
        txtPassword.Name = "txtPassword"
        txtPassword.Size = New Size(176, 22)
        txtPassword.TabIndex = 0
        txtPassword.UseSystemPasswordChar = False
        ' 
        ' btnTogglePassword
        ' 
        btnTogglePassword.Anchor = AnchorStyles.Right
        btnTogglePassword.BackColor = Color.FromArgb(240, 243, 246)
        btnTogglePassword.FlatStyle = FlatStyle.Flat
        btnTogglePassword.FlatAppearance.BorderColor = Color.FromArgb(210, 215, 220)
        btnTogglePassword.Font = New Font("Segoe UI", 8.5F)
        btnTogglePassword.ForeColor = Color.FromArgb(50, 50, 50)
        btnTogglePassword.Location = New Point(180, 2)
        btnTogglePassword.Name = "btnTogglePassword"
        btnTogglePassword.Size = New Size(32, 28)
        btnTogglePassword.TabIndex = 1
        btnTogglePassword.Text = "👁"
        btnTogglePassword.UseVisualStyleBackColor = False
        ' 
        ' btnGeneratePassword
        ' 
        btnGeneratePassword.Anchor = AnchorStyles.Right
        btnGeneratePassword.BackColor = Color.FromArgb(0, 70, 132)
        btnGeneratePassword.Font = New Font("Arial", 8.5F, FontStyle.Bold)
        btnGeneratePassword.ForeColor = Color.White
        btnGeneratePassword.Icon = IconKind.Refresh
        btnGeneratePassword.Location = New Point(216, 2)
        btnGeneratePassword.Name = "btnGeneratePassword"
        btnGeneratePassword.Size = New Size(120, 28)
        btnGeneratePassword.TabIndex = 2
        btnGeneratePassword.Text = "Auto Pass"
        ' 
        ' lblInfoPassword
        ' 
        lblInfoPassword.Dock = DockStyle.Fill
        lblInfoPassword.Font = New Font("Arial", 8.25F, FontStyle.Italic)
        lblInfoPassword.ForeColor = Color.FromArgb(110, 110, 110)
        lblInfoPassword.Name = "lblInfoPassword"
        lblInfoPassword.TabIndex = 14
        lblInfoPassword.Text = "Kosongkan untuk memakai password bawaan: password123"
        ' 
        ' pnlTombol
        ' 
        pnlTombol.Controls.Add(btnBatal)
        pnlTombol.Controls.Add(btnSimpan)
        pnlTombol.Dock = DockStyle.Bottom
        pnlTombol.Location = New Point(24, 408)
        pnlTombol.Name = "pnlTombol"
        pnlTombol.Size = New Size(472, 46)
        pnlTombol.TabIndex = 3
        ' 
        ' btnBatal
        ' 
        btnBatal.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnBatal.BackColor = Color.FromArgb(96, 106, 119)
        btnBatal.DialogResult = DialogResult.Cancel
        btnBatal.Font = New Font("Arial", 9F, FontStyle.Bold)
        btnBatal.ForeColor = Color.White
        btnBatal.Location = New Point(232, 6)
        btnBatal.Name = "btnBatal"
        btnBatal.Size = New Size(110, 36)
        btnBatal.TabIndex = 1
        btnBatal.Icon = IconKind.Cancel
        btnBatal.Text = "Batal"
        ' 
        ' btnSimpan
        ' 
        btnSimpan.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnSimpan.BackColor = Color.FromArgb(0, 70, 132)
        btnSimpan.Font = New Font("Arial", 9F, FontStyle.Bold)
        btnSimpan.ForeColor = Color.White
        btnSimpan.Location = New Point(352, 6)
        btnSimpan.Name = "btnSimpan"
        btnSimpan.Size = New Size(120, 36)
        btnSimpan.TabIndex = 0
        btnSimpan.Icon = IconKind.Save
        btnSimpan.Text = "Simpan"
        ' 
        ' FormDosen
        ' 
        AcceptButton = btnSimpan
        AutoScaleDimensions = New SizeF(7F, 16F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        CancelButton = btnBatal
        ClientSize = New Size(520, 474)
        Controls.Add(tblForm)
        Controls.Add(pnlTombol)
        Controls.Add(lblSubjudul)
        Controls.Add(lblJudul)
        Font = New Font("Arial", 9.75F)
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        MinimizeBox = False
        Name = "FormDosen"
        Padding = New Padding(24, 20, 24, 20)
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterParent
        Text = "Akun Dosen"
        tblForm.ResumeLayout(False)
        tblForm.PerformLayout()
        pnlEmail.ResumeLayout(False)
        pnlEmail.PerformLayout()
        pnlTombol.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents lblJudul As Label
    Friend WithEvents lblSubjudul As Label
    Friend WithEvents tblForm As TableLayoutPanel
    Friend WithEvents lblNip As Label
    Friend WithEvents txtNip As TextBox
    Friend WithEvents lblNama As Label
    Friend WithEvents txtNama As TextBox
    Friend WithEvents lblJurusan As Label
    Friend WithEvents cmbJurusan As ComboBox
    Friend WithEvents lblProdi As Label
    Friend WithEvents cmbProdi As ComboBox
    Friend WithEvents lblEmail As Label
    Friend WithEvents pnlEmail As Panel
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents btnGenerateEmail As RoundedButton
    Friend WithEvents lblStatusAkun As Label
    Friend WithEvents cmbStatusAkun As ComboBox
    Friend WithEvents lblPassword As Label
    Friend WithEvents pnlPassword As Panel
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents btnTogglePassword As Button
    Friend WithEvents btnGeneratePassword As RoundedButton
    Friend WithEvents lblInfoPassword As Label
    Friend WithEvents pnlTombol As Panel
    Friend WithEvents btnBatal As RoundedButton
    Friend WithEvents btnSimpan As RoundedButton

End Class
