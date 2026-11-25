<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormMataKuliah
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
        pnlHeader = New Panel()
        pnlAccent = New Panel()
        lblJudul = New Label()
        lblSubjudul = New Label()
        btnClose = New Button()
        lineHeader = New Panel()
        pnlFooter = New Panel()
        lineFooter = New Panel()
        lblWajibNote = New Label()
        btnBatal = New RoundedButton()
        btnSimpan = New RoundedButton()
        pnlBody = New Panel()
        cardForm = New RoundedPanel()
        lblJurusan = New Label()
        cmbJurusan = New ComboBox()
        lblProdi = New Label()
        cmbProdi = New ComboBox()
        lblKode = New Label()
        txtKode = New ModernInputBox()
        lblSks = New Label()
        numSks = New NumericUpDown()
        lblNama = New Label()
        txtNama = New ModernInputBox()
        pnlHeader.SuspendLayout()
        pnlFooter.SuspendLayout()
        pnlBody.SuspendLayout()
        cardForm.SuspendLayout()
        CType(numSks, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        '
        ' pnlHeader
        '
        pnlHeader.BackColor = Color.White
        pnlHeader.Controls.Add(btnClose)
        pnlHeader.Controls.Add(lblSubjudul)
        pnlHeader.Controls.Add(lblJudul)
        pnlHeader.Controls.Add(pnlAccent)
        pnlHeader.Controls.Add(lineHeader)
        pnlHeader.Dock = DockStyle.Top
        pnlHeader.Location = New Point(1, 1)
        pnlHeader.Name = "pnlHeader"
        pnlHeader.Size = New Size(558, 70)
        pnlHeader.TabIndex = 0
        '
        ' pnlAccent
        '
        pnlAccent.BackColor = Color.FromArgb(0, 70, 132)
        pnlAccent.Location = New Point(22, 16)
        pnlAccent.Name = "pnlAccent"
        pnlAccent.Size = New Size(4, 38)
        pnlAccent.TabIndex = 0
        '
        ' lblJudul
        '
        lblJudul.AutoSize = True
        lblJudul.Font = New Font("Segoe UI", 13.5F, FontStyle.Bold)
        lblJudul.ForeColor = Color.FromArgb(0, 43, 80)
        lblJudul.Location = New Point(36, 13)
        lblJudul.Name = "lblJudul"
        lblJudul.Size = New Size(190, 25)
        lblJudul.TabIndex = 1
        lblJudul.Text = "Tambah Mata Kuliah"
        '
        ' lblSubjudul
        '
        lblSubjudul.AutoSize = True
        lblSubjudul.Font = New Font("Segoe UI", 8.5F)
        lblSubjudul.ForeColor = Color.FromArgb(100, 116, 139)
        lblSubjudul.Location = New Point(37, 39)
        lblSubjudul.Name = "lblSubjudul"
        lblSubjudul.Size = New Size(350, 15)
        lblSubjudul.TabIndex = 2
        lblSubjudul.Text = "Kelola kurikulum mata kuliah per Jurusan dan Program Studi."
        '
        ' btnClose
        '
        btnClose.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnClose.BackColor = Color.White
        btnClose.Cursor = Cursors.Hand
        btnClose.FlatAppearance.BorderSize = 0
        btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(254, 226, 226)
        btnClose.FlatStyle = FlatStyle.Flat
        btnClose.Font = New Font("Segoe UI", 10.5F, FontStyle.Bold)
        btnClose.ForeColor = Color.FromArgb(220, 53, 69)
        btnClose.Location = New Point(508, 17)
        btnClose.Name = "btnClose"
        btnClose.Size = New Size(32, 32)
        btnClose.TabIndex = 3
        btnClose.TabStop = False
        btnClose.Text = "✕"
        btnClose.UseVisualStyleBackColor = False
        '
        ' lineHeader
        '
        lineHeader.BackColor = Color.FromArgb(226, 232, 240)
        lineHeader.Dock = DockStyle.Bottom
        lineHeader.Location = New Point(0, 69)
        lineHeader.Name = "lineHeader"
        lineHeader.Size = New Size(558, 1)
        lineHeader.TabIndex = 4
        '
        ' pnlFooter
        '
        pnlFooter.BackColor = Color.White
        pnlFooter.Controls.Add(btnSimpan)
        pnlFooter.Controls.Add(btnBatal)
        pnlFooter.Controls.Add(lblWajibNote)
        pnlFooter.Controls.Add(lineFooter)
        pnlFooter.Dock = DockStyle.Bottom
        pnlFooter.Location = New Point(1, 393)
        pnlFooter.Name = "pnlFooter"
        pnlFooter.Size = New Size(558, 66)
        pnlFooter.TabIndex = 2
        '
        ' lineFooter
        '
        lineFooter.BackColor = Color.FromArgb(226, 232, 240)
        lineFooter.Dock = DockStyle.Top
        lineFooter.Location = New Point(0, 0)
        lineFooter.Name = "lineFooter"
        lineFooter.Size = New Size(558, 1)
        lineFooter.TabIndex = 0
        '
        ' lblWajibNote
        '
        lblWajibNote.AutoSize = True
        lblWajibNote.Font = New Font("Segoe UI", 8.5F)
        lblWajibNote.ForeColor = Color.FromArgb(100, 116, 139)
        lblWajibNote.Location = New Point(22, 25)
        lblWajibNote.Name = "lblWajibNote"
        lblWajibNote.Size = New Size(220, 15)
        lblWajibNote.TabIndex = 1
        lblWajibNote.Text = "ⓘ  Bidang bertanda bintang (*) wajib diisi"
        '
        ' btnBatal
        '
        btnBatal.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnBatal.BackColor = Color.FromArgb(220, 53, 69)
        btnBatal.CornerRadius = 8
        btnBatal.DialogResult = DialogResult.Cancel
        btnBatal.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        btnBatal.ForeColor = Color.White
        btnBatal.Location = New Point(270, 15)
        btnBatal.Name = "btnBatal"
        btnBatal.ShowShadow = False
        btnBatal.Size = New Size(90, 38)
        btnBatal.TabIndex = 3
        btnBatal.Text = "Batal"
        '
        ' btnSimpan
        '
        btnSimpan.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnSimpan.BackColor = Color.FromArgb(0, 70, 132)
        btnSimpan.CornerRadius = 8
        btnSimpan.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        btnSimpan.ForeColor = Color.White
        btnSimpan.Icon = IconKind.Check
        btnSimpan.Location = New Point(372, 15)
        btnSimpan.Name = "btnSimpan"
        btnSimpan.ShowShadow = False
        btnSimpan.Size = New Size(164, 38)
        btnSimpan.TabIndex = 2
        btnSimpan.Text = "Simpan Mata Kuliah"
        '
        ' pnlBody
        '
        pnlBody.BackColor = Color.FromArgb(244, 246, 250)
        pnlBody.Controls.Add(cardForm)
        pnlBody.Dock = DockStyle.Fill
        pnlBody.Location = New Point(1, 71)
        pnlBody.Name = "pnlBody"
        pnlBody.Padding = New Padding(20, 16, 20, 16)
        pnlBody.Size = New Size(558, 322)
        pnlBody.TabIndex = 1
        '
        ' cardForm
        '
        cardForm.BackColor = Color.White
        cardForm.BorderColor = Color.FromArgb(226, 232, 240)
        cardForm.BorderThickness = 1
        cardForm.Controls.Add(txtNama)
        cardForm.Controls.Add(lblNama)
        cardForm.Controls.Add(numSks)
        cardForm.Controls.Add(lblSks)
        cardForm.Controls.Add(txtKode)
        cardForm.Controls.Add(lblKode)
        cardForm.Controls.Add(cmbProdi)
        cardForm.Controls.Add(lblProdi)
        cardForm.Controls.Add(cmbJurusan)
        cardForm.Controls.Add(lblJurusan)
        cardForm.CornerRadius = 12
        cardForm.Dock = DockStyle.Fill
        cardForm.Location = New Point(20, 16)
        cardForm.Name = "cardForm"
        cardForm.ShowShadow = False
        cardForm.Size = New Size(518, 290)
        cardForm.TabIndex = 0
        '
        ' lblJurusan
        '
        lblJurusan.AutoSize = True
        lblJurusan.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        lblJurusan.ForeColor = Color.FromArgb(0, 70, 132)
        lblJurusan.Location = New Point(20, 18)
        lblJurusan.Name = "lblJurusan"
        lblJurusan.Size = New Size(62, 15)
        lblJurusan.TabIndex = 0
        lblJurusan.Text = "Jurusan *"
        '
        ' cmbJurusan
        '
        cmbJurusan.DropDownStyle = ComboBoxStyle.DropDownList
        cmbJurusan.Font = New Font("Segoe UI", 9.5F)
        cmbJurusan.FormattingEnabled = True
        cmbJurusan.Location = New Point(20, 38)
        cmbJurusan.Name = "cmbJurusan"
        cmbJurusan.Size = New Size(478, 24)
        cmbJurusan.TabIndex = 1
        '
        ' lblProdi
        '
        lblProdi.AutoSize = True
        lblProdi.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        lblProdi.ForeColor = Color.FromArgb(0, 70, 132)
        lblProdi.Location = New Point(20, 76)
        lblProdi.Name = "lblProdi"
        lblProdi.Size = New Size(98, 15)
        lblProdi.TabIndex = 2
        lblProdi.Text = "Program Studi *"
        '
        ' cmbProdi
        '
        cmbProdi.DropDownStyle = ComboBoxStyle.DropDownList
        cmbProdi.Font = New Font("Segoe UI", 9.5F)
        cmbProdi.FormattingEnabled = True
        cmbProdi.Location = New Point(20, 96)
        cmbProdi.Name = "cmbProdi"
        cmbProdi.Size = New Size(478, 24)
        cmbProdi.TabIndex = 3
        '
        ' lblKode
        '
        lblKode.AutoSize = True
        lblKode.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        lblKode.ForeColor = Color.FromArgb(0, 70, 132)
        lblKode.Location = New Point(20, 134)
        lblKode.Name = "lblKode"
        lblKode.Size = New Size(116, 15)
        lblKode.TabIndex = 4
        lblKode.Text = "Kode Mata Kuliah *"
        '
        ' txtKode
        '
        txtKode.BackColor = Color.FromArgb(248, 250, 252)
        txtKode.BorderColor = Color.FromArgb(226, 232, 240)
        txtKode.CornerRadius = 8
        txtKode.FocusedBorderColor = Color.FromArgb(0, 70, 132)
        txtKode.Font = New Font("Segoe UI", 9.5F)
        txtKode.Location = New Point(20, 152)
        txtKode.Name = "txtKode"
        txtKode.PlaceholderText = "Contoh: TIK1401, TIF2401"
        txtKode.Size = New Size(334, 36)
        txtKode.TabIndex = 5
        '
        ' lblSks
        '
        lblSks.AutoSize = True
        lblSks.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        lblSks.ForeColor = Color.FromArgb(0, 70, 132)
        lblSks.Location = New Point(372, 134)
        lblSks.Name = "lblSks"
        lblSks.Size = New Size(81, 15)
        lblSks.TabIndex = 6
        lblSks.Text = "Bobot SKS *"
        '
        ' numSks
        '
        numSks.Font = New Font("Segoe UI", 10.0F)
        numSks.Location = New Point(372, 156)
        numSks.Maximum = New Decimal(New Integer() {8, 0, 0, 0})
        numSks.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        numSks.Name = "numSks"
        numSks.Size = New Size(126, 25)
        numSks.TabIndex = 7
        numSks.Value = New Decimal(New Integer() {3, 0, 0, 0})
        '
        ' lblNama
        '
        lblNama.AutoSize = True
        lblNama.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        lblNama.ForeColor = Color.FromArgb(0, 70, 132)
        lblNama.Location = New Point(20, 200)
        lblNama.Name = "lblNama"
        lblNama.Size = New Size(120, 15)
        lblNama.TabIndex = 8
        lblNama.Text = "Nama Mata Kuliah *"
        '
        ' txtNama
        '
        txtNama.BackColor = Color.FromArgb(248, 250, 252)
        txtNama.BorderColor = Color.FromArgb(226, 232, 240)
        txtNama.CornerRadius = 8
        txtNama.FocusedBorderColor = Color.FromArgb(0, 70, 132)
        txtNama.Font = New Font("Segoe UI", 9.5F)
        txtNama.Location = New Point(20, 218)
        txtNama.Name = "txtNama"
        txtNama.PlaceholderText = "Contoh: Pemrograman Visual"
        txtNama.Size = New Size(478, 36)
        txtNama.TabIndex = 9
        '
        ' FormMataKuliah
        '
        AcceptButton = btnSimpan
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(244, 246, 250)
        CancelButton = btnBatal
        ClientSize = New Size(560, 460)
        Controls.Add(pnlBody)
        Controls.Add(pnlFooter)
        Controls.Add(pnlHeader)
        Font = New Font("Segoe UI", 9.25F)
        FormBorderStyle = FormBorderStyle.None
        MaximizeBox = False
        MinimizeBox = False
        Name = "FormMataKuliah"
        Padding = New Padding(1)
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterParent
        Text = "Mata Kuliah"
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        pnlFooter.ResumeLayout(False)
        pnlFooter.PerformLayout()
        pnlBody.ResumeLayout(False)
        cardForm.ResumeLayout(False)
        cardForm.PerformLayout()
        CType(numSks, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents pnlAccent As Panel
    Friend WithEvents lblJudul As Label
    Friend WithEvents lblSubjudul As Label
    Friend WithEvents btnClose As Button
    Friend WithEvents lineHeader As Panel
    Friend WithEvents pnlFooter As Panel
    Friend WithEvents lineFooter As Panel
    Friend WithEvents lblWajibNote As Label
    Friend WithEvents btnBatal As RoundedButton
    Friend WithEvents btnSimpan As RoundedButton
    Friend WithEvents pnlBody As Panel
    Friend WithEvents cardForm As RoundedPanel
    Friend WithEvents lblJurusan As Label
    Friend WithEvents cmbJurusan As ComboBox
    Friend WithEvents lblProdi As Label
    Friend WithEvents cmbProdi As ComboBox
    Friend WithEvents lblKode As Label
    Friend WithEvents txtKode As ModernInputBox
    Friend WithEvents lblSks As Label
    Friend WithEvents numSks As NumericUpDown
    Friend WithEvents lblNama As Label
    Friend WithEvents txtNama As ModernInputBox

End Class
