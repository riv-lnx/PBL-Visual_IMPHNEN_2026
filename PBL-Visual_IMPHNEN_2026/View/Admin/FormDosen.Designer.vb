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
        lblEmail = New Label()
        txtEmail = New TextBox()
        lblStatusAkun = New Label()
        cmbStatusAkun = New ComboBox()
        lblPassword = New Label()
        txtPassword = New TextBox()
        lblInfoPassword = New Label()
        pnlTombol = New Panel()
        btnBatal = New RoundedButton()
        btnSimpan = New RoundedButton()
        tblForm.SuspendLayout()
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
        tblForm.Controls.Add(lblEmail, 0, 2)
        tblForm.Controls.Add(txtEmail, 1, 2)
        tblForm.Controls.Add(lblStatusAkun, 0, 3)
        tblForm.Controls.Add(cmbStatusAkun, 1, 3)
        tblForm.Controls.Add(lblPassword, 0, 4)
        tblForm.Controls.Add(txtPassword, 1, 4)
        tblForm.Controls.Add(lblInfoPassword, 1, 5)
        tblForm.Dock = DockStyle.Fill
        tblForm.Location = New Point(24, 80)
        tblForm.Name = "tblForm"
        tblForm.RowCount = 6
        tblForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 38F))
        tblForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 38F))
        tblForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 38F))
        tblForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 38F))
        tblForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 38F))
        tblForm.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tblForm.Size = New Size(472, 250)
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
        ' lblStatusAkun
        ' 
        lblStatusAkun.Anchor = AnchorStyles.Left
        lblStatusAkun.AutoSize = True
        lblStatusAkun.Name = "lblStatusAkun"
        lblStatusAkun.TabIndex = 6
        lblStatusAkun.Text = "Status Akun"
        ' 
        ' cmbStatusAkun
        ' 
        cmbStatusAkun.Anchor = AnchorStyles.Left
        cmbStatusAkun.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStatusAkun.Items.AddRange(New Object() {"Aktif", "Nonaktif"})
        cmbStatusAkun.Name = "cmbStatusAkun"
        cmbStatusAkun.Size = New Size(160, 24)
        cmbStatusAkun.TabIndex = 7
        ' 
        ' lblPassword
        ' 
        lblPassword.Anchor = AnchorStyles.Left
        lblPassword.AutoSize = True
        lblPassword.Name = "lblPassword"
        lblPassword.TabIndex = 8
        lblPassword.Text = "Password"
        ' 
        ' txtPassword
        ' 
        txtPassword.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        txtPassword.MaxLength = 50
        txtPassword.Name = "txtPassword"
        txtPassword.TabIndex = 9
        txtPassword.UseSystemPasswordChar = True
        ' 
        ' lblInfoPassword
        ' 
        lblInfoPassword.Dock = DockStyle.Fill
        lblInfoPassword.Font = New Font("Arial", 8.25F, FontStyle.Italic)
        lblInfoPassword.ForeColor = Color.FromArgb(110, 110, 110)
        lblInfoPassword.Name = "lblInfoPassword"
        lblInfoPassword.TabIndex = 10
        lblInfoPassword.Text = "Kosongkan untuk memakai password bawaan: password123"
        ' 
        ' pnlTombol
        ' 
        pnlTombol.Controls.Add(btnBatal)
        pnlTombol.Controls.Add(btnSimpan)
        pnlTombol.Dock = DockStyle.Bottom
        pnlTombol.Location = New Point(24, 330)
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
        ' FormDosen
        ' 
        AcceptButton = btnSimpan
        AutoScaleDimensions = New SizeF(7F, 16F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        CancelButton = btnBatal
        ClientSize = New Size(520, 396)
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
    Friend WithEvents lblEmail As Label
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents lblStatusAkun As Label
    Friend WithEvents cmbStatusAkun As ComboBox
    Friend WithEvents lblPassword As Label
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents lblInfoPassword As Label
    Friend WithEvents pnlTombol As Panel
    Friend WithEvents btnBatal As RoundedButton
    Friend WithEvents btnSimpan As RoundedButton

End Class
