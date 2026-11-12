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
        lblNim = New Label()
        txtNim = New TextBox()
        lblNama = New Label()
        txtNama = New TextBox()
        lblEmail = New Label()
        txtEmail = New TextBox()
        lblProdi = New Label()
        cmbProdi = New ComboBox()
        lblKelas = New Label()
        cmbKelas = New ComboBox()
        lblAngkatan = New Label()
        numAngkatan = New NumericUpDown()
        lblStatusMhs = New Label()
        cmbStatusMhs = New ComboBox()
        lblStatusAkun = New Label()
        cmbStatusAkun = New ComboBox()
        lblPassword = New Label()
        txtPassword = New TextBox()
        lblInfoPassword = New Label()
        pnlTombol = New Panel()
        btnBatal = New RoundedButton()
        btnSimpan = New RoundedButton()
        tblForm.SuspendLayout()
        CType(numAngkatan, ComponentModel.ISupportInitialize).BeginInit()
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
        tblForm.Controls.Add(lblNim, 0, 0)
        tblForm.Controls.Add(txtNim, 1, 0)
        tblForm.Controls.Add(lblNama, 0, 1)
        tblForm.Controls.Add(txtNama, 1, 1)
        tblForm.Controls.Add(lblEmail, 0, 2)
        tblForm.Controls.Add(txtEmail, 1, 2)
        tblForm.Controls.Add(lblProdi, 0, 3)
        tblForm.Controls.Add(cmbProdi, 1, 3)
        tblForm.Controls.Add(lblKelas, 0, 4)
        tblForm.Controls.Add(cmbKelas, 1, 4)
        tblForm.Controls.Add(lblAngkatan, 0, 5)
        tblForm.Controls.Add(numAngkatan, 1, 5)
        tblForm.Controls.Add(lblStatusMhs, 0, 6)
        tblForm.Controls.Add(cmbStatusMhs, 1, 6)
        tblForm.Controls.Add(lblStatusAkun, 0, 7)
        tblForm.Controls.Add(cmbStatusAkun, 1, 7)
        tblForm.Controls.Add(lblPassword, 0, 8)
        tblForm.Controls.Add(txtPassword, 1, 8)
        tblForm.Controls.Add(lblInfoPassword, 1, 9)
        tblForm.Dock = DockStyle.Fill
        tblForm.Location = New Point(24, 80)
        tblForm.Name = "tblForm"
        tblForm.RowCount = 10
        tblForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 38F))
        tblForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 38F))
        tblForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 38F))
        tblForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 38F))
        tblForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 38F))
        tblForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 38F))
        tblForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 38F))
        tblForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 38F))
        tblForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 38F))
        tblForm.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tblForm.Size = New Size(472, 410)
        tblForm.TabIndex = 2
        ' 
        ' lblNim
        ' 
        lblNim.Anchor = AnchorStyles.Left
        lblNim.AutoSize = True
        lblNim.Name = "lblNim"
        lblNim.TabIndex = 0
        lblNim.Text = "NIM *"
        ' 
        ' txtNim
        ' 
        txtNim.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        txtNim.MaxLength = 20
        txtNim.Name = "txtNim"
        txtNim.TabIndex = 1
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
        ' lblEmail
        ' 
        lblEmail.Anchor = AnchorStyles.Left
        lblEmail.AutoSize = True
        lblEmail.Name = "lblEmail"
        lblEmail.TabIndex = 4
        lblEmail.Text = "Email"
        ' 
        ' txtEmail
        ' 
        txtEmail.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        txtEmail.MaxLength = 100
        txtEmail.Name = "txtEmail"
        txtEmail.TabIndex = 5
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
        ' lblKelas
        ' 
        lblKelas.Anchor = AnchorStyles.Left
        lblKelas.AutoSize = True
        lblKelas.Name = "lblKelas"
        lblKelas.TabIndex = 8
        lblKelas.Text = "Kelas *"
        ' 
        ' cmbKelas
        ' 
        cmbKelas.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        cmbKelas.DropDownStyle = ComboBoxStyle.DropDownList
        cmbKelas.Name = "cmbKelas"
        cmbKelas.TabIndex = 9
        ' 
        ' lblAngkatan
        ' 
        lblAngkatan.Anchor = AnchorStyles.Left
        lblAngkatan.AutoSize = True
        lblAngkatan.Name = "lblAngkatan"
        lblAngkatan.TabIndex = 10
        lblAngkatan.Text = "Angkatan *"
        ' 
        ' numAngkatan
        ' 
        numAngkatan.Anchor = AnchorStyles.Left
        numAngkatan.Maximum = New Decimal(New Integer() {2100, 0, 0, 0})
        numAngkatan.Minimum = New Decimal(New Integer() {2000, 0, 0, 0})
        numAngkatan.Name = "numAngkatan"
        numAngkatan.Size = New Size(120, 22)
        numAngkatan.TabIndex = 11
        numAngkatan.Value = New Decimal(New Integer() {2024, 0, 0, 0})
        ' 
        ' lblStatusMhs
        ' 
        lblStatusMhs.Anchor = AnchorStyles.Left
        lblStatusMhs.AutoSize = True
        lblStatusMhs.Name = "lblStatusMhs"
        lblStatusMhs.TabIndex = 12
        lblStatusMhs.Text = "Status Studi"
        ' 
        ' cmbStatusMhs
        ' 
        cmbStatusMhs.Anchor = AnchorStyles.Left
        cmbStatusMhs.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStatusMhs.Items.AddRange(New Object() {"Aktif", "Cuti", "Lulus", "Nonaktif"})
        cmbStatusMhs.Name = "cmbStatusMhs"
        cmbStatusMhs.Size = New Size(160, 24)
        cmbStatusMhs.TabIndex = 13
        ' 
        ' lblStatusAkun
        ' 
        lblStatusAkun.Anchor = AnchorStyles.Left
        lblStatusAkun.AutoSize = True
        lblStatusAkun.Name = "lblStatusAkun"
        lblStatusAkun.TabIndex = 14
        lblStatusAkun.Text = "Status Akun"
        ' 
        ' cmbStatusAkun
        ' 
        cmbStatusAkun.Anchor = AnchorStyles.Left
        cmbStatusAkun.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStatusAkun.Items.AddRange(New Object() {"Aktif", "Nonaktif"})
        cmbStatusAkun.Name = "cmbStatusAkun"
        cmbStatusAkun.Size = New Size(160, 24)
        cmbStatusAkun.TabIndex = 15
        ' 
        ' lblPassword
        ' 
        lblPassword.Anchor = AnchorStyles.Left
        lblPassword.AutoSize = True
        lblPassword.Name = "lblPassword"
        lblPassword.TabIndex = 16
        lblPassword.Text = "Password"
        ' 
        ' txtPassword
        ' 
        txtPassword.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        txtPassword.MaxLength = 50
        txtPassword.Name = "txtPassword"
        txtPassword.TabIndex = 17
        txtPassword.UseSystemPasswordChar = True
        ' 
        ' lblInfoPassword
        ' 
        lblInfoPassword.Dock = DockStyle.Fill
        lblInfoPassword.Font = New Font("Arial", 8.25F, FontStyle.Italic)
        lblInfoPassword.ForeColor = Color.FromArgb(110, 110, 110)
        lblInfoPassword.Name = "lblInfoPassword"
        lblInfoPassword.TabIndex = 18
        lblInfoPassword.Text = "Kosongkan untuk memakai password bawaan: password123"
        ' 
        ' pnlTombol
        ' 
        pnlTombol.Controls.Add(btnBatal)
        pnlTombol.Controls.Add(btnSimpan)
        pnlTombol.Dock = DockStyle.Bottom
        pnlTombol.Location = New Point(24, 490)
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
        btnSimpan.Text = "Simpan"
        ' 
        ' FormMahasiswa
        ' 
        AcceptButton = btnSimpan
        AutoScaleDimensions = New SizeF(7F, 16F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        CancelButton = btnBatal
        ClientSize = New Size(520, 556)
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
        pnlTombol.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents lblJudul As Label
    Friend WithEvents lblSubjudul As Label
    Friend WithEvents tblForm As TableLayoutPanel
    Friend WithEvents lblNim As Label
    Friend WithEvents txtNim As TextBox
    Friend WithEvents lblNama As Label
    Friend WithEvents txtNama As TextBox
    Friend WithEvents lblEmail As Label
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents lblProdi As Label
    Friend WithEvents cmbProdi As ComboBox
    Friend WithEvents lblKelas As Label
    Friend WithEvents cmbKelas As ComboBox
    Friend WithEvents lblAngkatan As Label
    Friend WithEvents numAngkatan As NumericUpDown
    Friend WithEvents lblStatusMhs As Label
    Friend WithEvents cmbStatusMhs As ComboBox
    Friend WithEvents lblStatusAkun As Label
    Friend WithEvents cmbStatusAkun As ComboBox
    Friend WithEvents lblPassword As Label
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents lblInfoPassword As Label
    Friend WithEvents pnlTombol As Panel
    Friend WithEvents btnBatal As RoundedButton
    Friend WithEvents btnSimpan As RoundedButton

End Class
