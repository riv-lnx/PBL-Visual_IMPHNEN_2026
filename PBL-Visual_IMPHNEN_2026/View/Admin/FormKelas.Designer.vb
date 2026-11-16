<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormKelas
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
        lblNamaKelas = New Label()
        pnlInputKelas = New Panel()
        lblPrefixProdi = New Label()
        txtNamaKelas = New TextBox()
        lblPreviewKelas = New Label()
        pnlTombol = New Panel()
        btnBatal = New RoundedButton()
        btnSimpan = New RoundedButton()
        tblForm.SuspendLayout()
        pnlInputKelas.SuspendLayout()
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
        lblJudul.Size = New Size(432, 28)
        lblJudul.TabIndex = 0
        lblJudul.Text = "Tambah Kelas"
        ' 
        ' lblSubjudul
        ' 
        lblSubjudul.Dock = DockStyle.Top
        lblSubjudul.ForeColor = Color.FromArgb(96, 106, 119)
        lblSubjudul.Location = New Point(24, 48)
        lblSubjudul.Name = "lblSubjudul"
        lblSubjudul.Size = New Size(432, 28)
        lblSubjudul.TabIndex = 1
        lblSubjudul.Text = "Kelola daftar kelas rombongan belajar per program studi."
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
        tblForm.Controls.Add(lblNamaKelas, 0, 2)
        tblForm.Controls.Add(pnlInputKelas, 1, 2)
        tblForm.Controls.Add(lblPreviewKelas, 1, 3)
        tblForm.Dock = DockStyle.Top
        tblForm.Location = New Point(24, 76)
        tblForm.Name = "tblForm"
        tblForm.RowCount = 4
        tblForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 40F))
        tblForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 40F))
        tblForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 36F))
        tblForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 28F))
        tblForm.Size = New Size(432, 148)
        tblForm.TabIndex = 2
        ' 
        ' lblJurusan
        ' 
        lblJurusan.Anchor = AnchorStyles.Left
        lblJurusan.AutoSize = True
        lblJurusan.ForeColor = Color.FromArgb(0, 43, 80)
        lblJurusan.Location = New Point(3, 12)
        lblJurusan.Name = "lblJurusan"
        lblJurusan.Size = New Size(62, 16)
        lblJurusan.TabIndex = 0
        lblJurusan.Text = "Jurusan *:"
        ' 
        ' cmbJurusan
        ' 
        cmbJurusan.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        cmbJurusan.DropDownStyle = ComboBoxStyle.DropDownList
        cmbJurusan.Font = New Font("Arial", 9.75F)
        cmbJurusan.FormattingEnabled = True
        cmbJurusan.Location = New Point(133, 8)
        cmbJurusan.Name = "cmbJurusan"
        cmbJurusan.Size = New Size(296, 24)
        cmbJurusan.TabIndex = 1
        ' 
        ' lblProdi
        ' 
        lblProdi.Anchor = AnchorStyles.Left
        lblProdi.AutoSize = True
        lblProdi.ForeColor = Color.FromArgb(0, 43, 80)
        lblProdi.Location = New Point(3, 52)
        lblProdi.Name = "lblProdi"
        lblProdi.Size = New Size(101, 16)
        lblProdi.TabIndex = 2
        lblProdi.Text = "Program Studi *:"
        ' 
        ' cmbProdi
        ' 
        cmbProdi.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        cmbProdi.DropDownStyle = ComboBoxStyle.DropDownList
        cmbProdi.Font = New Font("Arial", 9.75F)
        cmbProdi.FormattingEnabled = True
        cmbProdi.Location = New Point(133, 48)
        cmbProdi.Name = "cmbProdi"
        cmbProdi.Size = New Size(296, 24)
        cmbProdi.TabIndex = 3
        ' 
        ' lblNamaKelas
        ' 
        lblNamaKelas.Anchor = AnchorStyles.Left
        lblNamaKelas.AutoSize = True
        lblNamaKelas.ForeColor = Color.FromArgb(0, 43, 80)
        lblNamaKelas.Location = New Point(3, 90)
        lblNamaKelas.Name = "lblNamaKelas"
        lblNamaKelas.Size = New Size(111, 16)
        lblNamaKelas.TabIndex = 4
        lblNamaKelas.Text = "Tingkat / Kelas *:"
        ' 
        ' pnlInputKelas
        ' 
        pnlInputKelas.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        pnlInputKelas.Controls.Add(txtNamaKelas)
        pnlInputKelas.Controls.Add(lblPrefixProdi)
        pnlInputKelas.Location = New Point(133, 84)
        pnlInputKelas.Name = "pnlInputKelas"
        pnlInputKelas.Size = New Size(296, 28)
        pnlInputKelas.TabIndex = 5
        ' 
        ' lblPrefixProdi
        ' 
        lblPrefixProdi.Dock = DockStyle.Left
        lblPrefixProdi.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        lblPrefixProdi.ForeColor = Color.FromArgb(0, 70, 132)
        lblPrefixProdi.Location = New Point(0, 0)
        lblPrefixProdi.Name = "lblPrefixProdi"
        lblPrefixProdi.Size = New Size(54, 28)
        lblPrefixProdi.TabIndex = 0
        lblPrefixProdi.Text = "TI -"
        lblPrefixProdi.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' txtNamaKelas
        ' 
        txtNamaKelas.Dock = DockStyle.Fill
        txtNamaKelas.Font = New Font("Arial", 9.75F)
        txtNamaKelas.Location = New Point(54, 0)
        txtNamaKelas.MaxLength = 10
        txtNamaKelas.Name = "txtNamaKelas"
        txtNamaKelas.PlaceholderText = "Masukkan tingkat, misal: 3A"
        txtNamaKelas.Size = New Size(242, 22)
        txtNamaKelas.TabIndex = 1
        ' 
        ' lblPreviewKelas
        ' 
        lblPreviewKelas.Anchor = AnchorStyles.Left
        lblPreviewKelas.AutoSize = True
        lblPreviewKelas.Font = New Font("Arial", 8.5F, FontStyle.Italic)
        lblPreviewKelas.ForeColor = Color.FromArgb(96, 106, 119)
        lblPreviewKelas.Location = New Point(133, 126)
        lblPreviewKelas.Name = "lblPreviewKelas"
        lblPreviewKelas.Size = New Size(140, 15)
        lblPreviewKelas.TabIndex = 6
        lblPreviewKelas.Text = "Hasil nama kelas: TI-3A"
        ' 
        ' pnlTombol
        ' 
        pnlTombol.Controls.Add(btnBatal)
        pnlTombol.Controls.Add(btnSimpan)
        pnlTombol.Dock = DockStyle.Bottom
        pnlTombol.Location = New Point(24, 235)
        pnlTombol.Name = "pnlTombol"
        pnlTombol.Size = New Size(432, 45)
        pnlTombol.TabIndex = 3
        ' 
        ' btnBatal
        ' 
        btnBatal.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        btnBatal.BackColor = Color.FromArgb(244, 246, 249)
        btnBatal.DialogResult = DialogResult.Cancel
        btnBatal.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnBatal.ForeColor = Color.FromArgb(96, 106, 119)
        btnBatal.Icon = IconKind.Cancel
        btnBatal.Location = New Point(220, 5)
        btnBatal.Name = "btnBatal"
        btnBatal.Size = New Size(100, 35)
        btnBatal.TabIndex = 1
        btnBatal.Text = "Batal"
        ' 
        ' btnSimpan
        ' 
        btnSimpan.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        btnSimpan.BackColor = Color.FromArgb(0, 70, 132)
        btnSimpan.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnSimpan.ForeColor = Color.White
        btnSimpan.Icon = IconKind.Save
        btnSimpan.Location = New Point(328, 5)
        btnSimpan.Name = "btnSimpan"
        btnSimpan.Size = New Size(100, 35)
        btnSimpan.TabIndex = 0
        btnSimpan.Text = "Simpan"
        ' 
        ' FormKelas
        ' 
        AcceptButton = btnSimpan
        AutoScaleDimensions = New SizeF(7F, 16F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        CancelButton = btnBatal
        ClientSize = New Size(480, 296)
        Controls.Add(pnlTombol)
        Controls.Add(tblForm)
        Controls.Add(lblSubjudul)
        Controls.Add(lblJudul)
        Font = New Font("Arial", 9.75F)
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        MinimizeBox = False
        Name = "FormKelas"
        Padding = New Padding(24, 20, 24, 20)
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterParent
        Text = "Data Kelas"
        tblForm.ResumeLayout(False)
        tblForm.PerformLayout()
        pnlInputKelas.ResumeLayout(False)
        pnlInputKelas.PerformLayout()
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
    Friend WithEvents lblNamaKelas As Label
    Friend WithEvents pnlInputKelas As Panel
    Friend WithEvents lblPrefixProdi As Label
    Friend WithEvents txtNamaKelas As TextBox
    Friend WithEvents lblPreviewKelas As Label
    Friend WithEvents pnlTombol As Panel
    Friend WithEvents btnBatal As RoundedButton
    Friend WithEvents btnSimpan As RoundedButton

End Class
