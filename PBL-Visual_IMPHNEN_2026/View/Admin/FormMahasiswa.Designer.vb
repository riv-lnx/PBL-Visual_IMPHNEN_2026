<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormMahasiswa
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
        lblJurusan = New Label()
        cmbJurusan = New ComboBox()
        lblProdi = New Label()
        cmbProdi = New ComboBox()
        lblKelas = New Label()
        cmbKelas = New ComboBox()
        lblAngkatan = New Label()
        numAngkatan = New NumericUpDown()
        lblJalur = New Label()
        cmbJalur = New ComboBox()
        lblNim = New Label()
        pnlNim = New Panel()
        txtNim = New TextBox()
        btnGenerateNim = New RoundedButton()
        lblNama = New Label()
        txtNama = New TextBox()
        lblEmail = New Label()
        pnlEmail = New Panel()
        txtEmail = New TextBox()
        btnGenerateEmail = New RoundedButton()
        lblStatusMhs = New Label()
        cmbStatusMhs = New ComboBox()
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
        CType(numAngkatan, ComponentModel.ISupportInitialize).BeginInit()
        pnlNim.SuspendLayout()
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
        lblJudul.Text = "Tambah Mahasiswa"
        ' 
        ' lblSubjudul
        ' 
        lblSubjudul.Dock = DockStyle.Top
        lblSubjudul.ForeColor = Color.FromArgb(96, 106, 119)
        lblSubjudul.Location = New Point(24, 50)
        lblSubjudul.Name = "lblSubjudul"
        lblSubjudul.Size = New Size(472, 30)
        lblSubjudul.TabIndex = 1
        lblSubjudul.Text = "NIM dipakai sebagai username untuk login."
        ' 
        ' tblForm
        ' 
        tblForm.ColumnCount = 2
        tblForm.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 130F))
        tblForm.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tblForm.Controls.Add(lblJurusan, 0, 0)
        tblForm.Controls.Add(cmbJurusan, 1, 0)
        tblForm.Controls.Add(lblProdi, 0, 1)
        tblForm.Controls.Add(cmbProdi, 1, 1)
        tblForm.Controls.Add(lblKelas, 0, 2)
        tblForm.Controls.Add(cmbKelas, 1, 2)
        tblForm.Controls.Add(lblAngkatan, 0, 3)
        tblForm.Controls.Add(numAngkatan, 1, 3)
        tblForm.Controls.Add(lblJalur, 0, 4)
        tblForm.Controls.Add(cmbJalur, 1, 4)
        tblForm.Controls.Add(lblNim, 0, 5)
        tblForm.Controls.Add(pnlNim, 1, 5)
        tblForm.Controls.Add(lblNama, 0, 6)
        tblForm.Controls.Add(txtNama, 1, 6)
        tblForm.Controls.Add(lblEmail, 0, 7)
        tblForm.Controls.Add(pnlEmail, 1, 7)
        tblForm.Controls.Add(lblStatusMhs, 0, 8)
        tblForm.Controls.Add(cmbStatusMhs, 1, 8)
        tblForm.Controls.Add(lblStatusAkun, 0, 9)
        tblForm.Controls.Add(cmbStatusAkun, 1, 9)
        tblForm.Controls.Add(lblPassword, 0, 10)
        tblForm.Controls.Add(pnlPassword, 1, 10)
        tblForm.Controls.Add(lblInfoPassword, 1, 11)
        tblForm.Dock = DockStyle.Fill
        tblForm.Location = New Point(24, 80)
        tblForm.Name = "tblForm"
        tblForm.RowCount = 12
        tblForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 36F))
        tblForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 36F))
        tblForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 36F))
        tblForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 36F))
        tblForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 36F))
        tblForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 36F))
        tblForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 36F))
        tblForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 36F))
        tblForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 36F))
        tblForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 36F))
        tblForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 36F))
        tblForm.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tblForm.Size = New Size(492, 470)
        tblForm.TabIndex = 2
        ' 
        ' lblJurusan
        ' 
        lblJurusan.Anchor = AnchorStyles.Left
        lblJurusan.AutoSize = True
        lblJurusan.Name = "lblJurusan"
        lblJurusan.TabIndex = 0
        lblJurusan.Text = "Jurusan *"
        ' 
        ' cmbJurusan
        ' 
        cmbJurusan.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        cmbJurusan.DropDownStyle = ComboBoxStyle.DropDownList
        cmbJurusan.Name = "cmbJurusan"
        cmbJurusan.TabIndex = 1
        ' 
        ' lblProdi
        ' 
        lblProdi.Anchor = AnchorStyles.Left
        lblProdi.AutoSize = True
        lblProdi.Name = "lblProdi"
        lblProdi.TabIndex = 2
        lblProdi.Text = "Program Studi *"
        ' 
        ' cmbProdi
        ' 
        cmbProdi.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        cmbProdi.DropDownStyle = ComboBoxStyle.DropDownList
        cmbProdi.Name = "cmbProdi"
        cmbProdi.TabIndex = 3
        ' 
        ' lblKelas
        ' 
        lblKelas.Anchor = AnchorStyles.Left
        lblKelas.AutoSize = True
        lblKelas.Name = "lblKelas"
        lblKelas.TabIndex = 4
        lblKelas.Text = "Kelas *"
        ' 
        ' cmbKelas
        ' 
        cmbKelas.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        cmbKelas.DropDownStyle = ComboBoxStyle.DropDownList
        cmbKelas.Name = "cmbKelas"
        cmbKelas.TabIndex = 5
        ' 
        ' lblAngkatan
        ' 
        lblAngkatan.Anchor = AnchorStyles.Left
        lblAngkatan.AutoSize = True
        lblAngkatan.Name = "lblAngkatan"
        lblAngkatan.TabIndex = 6
        lblAngkatan.Text = "Angkatan *"
        ' 
        ' numAngkatan
        ' 
        numAngkatan.Anchor = AnchorStyles.Left
        numAngkatan.Maximum = New Decimal(New Integer() {2100, 0, 0, 0})
        numAngkatan.Minimum = New Decimal(New Integer() {2000, 0, 0, 0})
        numAngkatan.Name = "numAngkatan"
        numAngkatan.Size = New Size(120, 22)
        numAngkatan.TabIndex = 7
        numAngkatan.Value = New Decimal(New Integer() {2024, 0, 0, 0})
        ' 
        ' lblJalur
        ' 
        lblJalur.Anchor = AnchorStyles.Left
        lblJalur.AutoSize = True
        lblJalur.Name = "lblJalur"
        lblJalur.TabIndex = 8
        lblJalur.Text = "Jalur Masuk *"
        ' 
        ' cmbJalur
        ' 
        cmbJalur.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        cmbJalur.DropDownStyle = ComboBoxStyle.DropDownList
        cmbJalur.Name = "cmbJalur"
        cmbJalur.TabIndex = 9
        ' 
        ' lblNim
        ' 
        lblNim.Anchor = AnchorStyles.Left
        lblNim.AutoSize = True
        lblNim.Name = "lblNim"
        lblNim.TabIndex = 10
        lblNim.Text = "NIM *"
        ' 
        ' pnlNim
        ' 
        pnlNim.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        pnlNim.Controls.Add(btnGenerateNim)
        pnlNim.Controls.Add(txtNim)
        pnlNim.Location = New Point(133, 183)
        pnlNim.Name = "pnlNim"
        pnlNim.Size = New Size(356, 30)
        pnlNim.TabIndex = 11
        ' 
        ' txtNim
        ' 
        txtNim.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        txtNim.Location = New Point(0, 4)
        txtNim.MaxLength = 20
        txtNim.Name = "txtNim"
        txtNim.Size = New Size(230, 22)
        txtNim.TabIndex = 0
        ' 
        ' btnGenerateNim
        ' 
        btnGenerateNim.Anchor = AnchorStyles.Right
        btnGenerateNim.BackColor = Color.FromArgb(0, 70, 132)
        btnGenerateNim.Font = New Font("Arial", 8.5F, FontStyle.Bold)
        btnGenerateNim.ForeColor = Color.White
        btnGenerateNim.Icon = IconKind.Refresh
        btnGenerateNim.Location = New Point(236, 1)
        btnGenerateNim.Name = "btnGenerateNim"
        btnGenerateNim.Size = New Size(120, 28)
        btnGenerateNim.TabIndex = 1
        btnGenerateNim.Text = "Auto NIM"
        ' 
        ' lblNama
        ' 
        lblNama.Anchor = AnchorStyles.Left
        lblNama.AutoSize = True
        lblNama.Name = "lblNama"
        lblNama.TabIndex = 12
        lblNama.Text = "Nama Lengkap *"
        ' 
        ' txtNama
        ' 
        txtNama.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        txtNama.MaxLength = 100
        txtNama.Name = "txtNama"
        txtNama.TabIndex = 13
        ' 
        ' lblEmail
        ' 
        lblEmail.Anchor = AnchorStyles.Left
        lblEmail.AutoSize = True
        lblEmail.Name = "lblEmail"
        lblEmail.TabIndex = 14
        lblEmail.Text = "Email"
        ' 
        ' pnlEmail
        ' 
        pnlEmail.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        pnlEmail.Controls.Add(btnGenerateEmail)
        pnlEmail.Controls.Add(txtEmail)
        pnlEmail.Location = New Point(133, 255)
        pnlEmail.Name = "pnlEmail"
        pnlEmail.Size = New Size(356, 30)
        pnlEmail.TabIndex = 15
        ' 
        ' txtEmail
        ' 
        txtEmail.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        txtEmail.Location = New Point(0, 4)
        txtEmail.MaxLength = 100
        txtEmail.Name = "txtEmail"
        txtEmail.Size = New Size(230, 22)
        txtEmail.TabIndex = 0
        ' 
        ' btnGenerateEmail
        ' 
        btnGenerateEmail.Anchor = AnchorStyles.Right
        btnGenerateEmail.BackColor = Color.FromArgb(0, 70, 132)
        btnGenerateEmail.Font = New Font("Arial", 8.5F, FontStyle.Bold)
        btnGenerateEmail.ForeColor = Color.White
        btnGenerateEmail.Icon = IconKind.Refresh
        btnGenerateEmail.Location = New Point(236, 1)
        btnGenerateEmail.Name = "btnGenerateEmail"
        btnGenerateEmail.Size = New Size(120, 28)
        btnGenerateEmail.TabIndex = 1
        btnGenerateEmail.Text = "Auto Email"
        ' 
        ' lblStatusMhs
        ' 
        lblStatusMhs.Anchor = AnchorStyles.Left
        lblStatusMhs.AutoSize = True
        lblStatusMhs.Name = "lblStatusMhs"
        lblStatusMhs.TabIndex = 16
        lblStatusMhs.Text = "Status Studi"
        ' 
        ' cmbStatusMhs
        ' 
        cmbStatusMhs.Anchor = AnchorStyles.Left
        cmbStatusMhs.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStatusMhs.Items.AddRange(New Object() {"Aktif", "Cuti", "Lulus", "Nonaktif"})
        cmbStatusMhs.Name = "cmbStatusMhs"
        cmbStatusMhs.Size = New Size(160, 24)
        cmbStatusMhs.TabIndex = 17
        ' 
        ' lblStatusAkun
        ' 
        lblStatusAkun.Anchor = AnchorStyles.Left
        lblStatusAkun.AutoSize = True
        lblStatusAkun.Name = "lblStatusAkun"
        lblStatusAkun.TabIndex = 18
        lblStatusAkun.Text = "Status Akun"
        ' 
        ' cmbStatusAkun
        ' 
        cmbStatusAkun.Anchor = AnchorStyles.Left
        cmbStatusAkun.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStatusAkun.Items.AddRange(New Object() {"Aktif", "Nonaktif"})
        cmbStatusAkun.Name = "cmbStatusAkun"
        cmbStatusAkun.Size = New Size(160, 24)
        cmbStatusAkun.TabIndex = 19
        ' 
        ' lblPassword
        ' 
        lblPassword.Anchor = AnchorStyles.Left
        lblPassword.AutoSize = True
        lblPassword.Name = "lblPassword"
        lblPassword.TabIndex = 20
        lblPassword.Text = "Password"
        ' 
        ' pnlPassword
        ' 
        pnlPassword.Controls.Add(txtPassword)
        pnlPassword.Controls.Add(btnTogglePassword)
        pnlPassword.Controls.Add(btnGeneratePassword)
        pnlPassword.Dock = DockStyle.Fill
        pnlPassword.Location = New Point(133, 363)
        pnlPassword.Margin = New Padding(3, 3, 3, 3)
        pnlPassword.Name = "pnlPassword"
        pnlPassword.Size = New Size(356, 30)
        pnlPassword.TabIndex = 21
        ' 
        ' txtPassword
        ' 
        txtPassword.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        txtPassword.Location = New Point(0, 4)
        txtPassword.MaxLength = 50
        txtPassword.Name = "txtPassword"
        txtPassword.Size = New Size(196, 22)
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
        btnTogglePassword.Location = New Point(200, 1)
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
        btnGeneratePassword.Location = New Point(236, 1)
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
        lblInfoPassword.TabIndex = 22
        lblInfoPassword.Text = "Kosongkan untuk memakai password bawaan: password123"
        ' 
        ' pnlTombol
        ' 
        pnlTombol.Controls.Add(btnBatal)
        pnlTombol.Controls.Add(btnSimpan)
        pnlTombol.Dock = DockStyle.Bottom
        pnlTombol.Location = New Point(24, 550)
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
        ' FormMahasiswa
        ' 
        AcceptButton = btnSimpan
        AutoScaleDimensions = New SizeF(7F, 16F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        CancelButton = btnBatal
        ClientSize = New Size(540, 630)
        Controls.Add(tblForm)
        Controls.Add(pnlTombol)
        Controls.Add(lblSubjudul)
        Controls.Add(lblJudul)
        Font = New Font("Arial", 9.75F)
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        MinimizeBox = False
        Name = "FormMahasiswa"
        Padding = New Padding(24, 20, 24, 20)
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterParent
        Text = "Akun Mahasiswa"
        tblForm.ResumeLayout(False)
        tblForm.PerformLayout()
        CType(numAngkatan, ComponentModel.ISupportInitialize).EndInit()
        pnlNim.ResumeLayout(False)
        pnlNim.PerformLayout()
        pnlEmail.ResumeLayout(False)
        pnlEmail.PerformLayout()
        pnlTombol.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents lblJudul As Label
    Friend WithEvents lblSubjudul As Label
    Friend WithEvents tblForm As TableLayoutPanel
    Friend WithEvents lblJurusan As Label
    Friend WithEvents cmbJurusan As ComboBox
    Friend WithEvents lblProdi As Label
    Friend WithEvents cmbProdi As ComboBox
    Friend WithEvents lblKelas As Label
    Friend WithEvents cmbKelas As ComboBox
    Friend WithEvents lblAngkatan As Label
    Friend WithEvents numAngkatan As NumericUpDown
    Friend WithEvents lblJalur As Label
    Friend WithEvents cmbJalur As ComboBox
    Friend WithEvents lblNim As Label
    Friend WithEvents pnlNim As Panel
    Friend WithEvents txtNim As TextBox
    Friend WithEvents btnGenerateNim As RoundedButton
    Friend WithEvents lblNama As Label
    Friend WithEvents txtNama As TextBox
    Friend WithEvents lblEmail As Label
    Friend WithEvents pnlEmail As Panel
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents btnGenerateEmail As RoundedButton
    Friend WithEvents lblStatusMhs As Label
    Friend WithEvents cmbStatusMhs As ComboBox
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
