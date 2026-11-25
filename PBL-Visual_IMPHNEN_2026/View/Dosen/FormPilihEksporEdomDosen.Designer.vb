<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormPilihEksporEdomDosen
    Inherits Form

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
        lblTitle = New Label()
        lblSubtitle = New Label()
        btnClose = New Button()
        lineHeader = New Panel()
        pnlFooter = New Panel()
        lineFooter = New Panel()
        btnBatal = New RoundedButton()
        btnEkspor = New RoundedButton()
        pnlBody = New Panel()
        cardOptions = New RoundedPanel()
        rbMatkulSpesifik = New RadioButton()
        cmbMataKuliah = New ComboBox()
        rbSemuaMatkul = New RadioButton()
        cardPreview = New RoundedPanel()
        lblPreviewTitle = New Label()
        lblPreviewText = New Label()
        pnlHeader.SuspendLayout()
        pnlFooter.SuspendLayout()
        pnlBody.SuspendLayout()
        cardOptions.SuspendLayout()
        cardPreview.SuspendLayout()
        SuspendLayout()
        '
        ' pnlHeader
        '
        pnlHeader.BackColor = Color.White
        pnlHeader.Controls.Add(btnClose)
        pnlHeader.Controls.Add(lblSubtitle)
        pnlHeader.Controls.Add(lblTitle)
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
        pnlAccent.BackColor = Color.FromArgb(5, 150, 105)
        pnlAccent.Location = New Point(22, 16)
        pnlAccent.Name = "pnlAccent"
        pnlAccent.Size = New Size(4, 38)
        pnlAccent.TabIndex = 0
        '
        ' lblTitle
        '
        lblTitle.AutoSize = True
        lblTitle.Font = New Font("Segoe UI", 13.5F, FontStyle.Bold)
        lblTitle.ForeColor = Color.FromArgb(0, 43, 80)
        lblTitle.Location = New Point(36, 13)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(240, 25)
        lblTitle.TabIndex = 1
        lblTitle.Text = "Ekspor Hasil EDOM ke CSV"
        '
        ' lblSubtitle
        '
        lblSubtitle.AutoSize = True
        lblSubtitle.Font = New Font("Segoe UI", 8.5F)
        lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139)
        lblSubtitle.Location = New Point(37, 39)
        lblSubtitle.Name = "lblSubtitle"
        lblSubtitle.Size = New Size(390, 15)
        lblSubtitle.TabIndex = 2
        lblSubtitle.Text = "Pilih cakupan mata kuliah yang ingin diekspor ke berkas CSV."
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
        pnlFooter.Controls.Add(btnEkspor)
        pnlFooter.Controls.Add(btnBatal)
        pnlFooter.Controls.Add(lineFooter)
        pnlFooter.Dock = DockStyle.Bottom
        pnlFooter.Location = New Point(1, 353)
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
        ' btnBatal
        '
        btnBatal.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnBatal.BackColor = Color.FromArgb(220, 53, 69)
        btnBatal.CornerRadius = 8
        btnBatal.DialogResult = DialogResult.Cancel
        btnBatal.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        btnBatal.ForeColor = Color.White
        btnBatal.Location = New Point(268, 15)
        btnBatal.Name = "btnBatal"
        btnBatal.ShowShadow = False
        btnBatal.Size = New Size(90, 38)
        btnBatal.TabIndex = 1
        btnBatal.Text = "Batal"
        '
        ' btnEkspor
        '
        btnEkspor.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnEkspor.BackColor = Color.FromArgb(5, 150, 105)
        btnEkspor.CornerRadius = 8
        btnEkspor.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        btnEkspor.ForeColor = Color.White
        btnEkspor.Icon = IconKind.Export
        btnEkspor.Location = New Point(370, 15)
        btnEkspor.Name = "btnEkspor"
        btnEkspor.ShowShadow = False
        btnEkspor.Size = New Size(166, 38)
        btnEkspor.TabIndex = 0
        btnEkspor.Text = "Lanjutkan Ekspor"
        '
        ' pnlBody
        '
        pnlBody.BackColor = Color.FromArgb(244, 246, 250)
        pnlBody.Controls.Add(cardPreview)
        pnlBody.Controls.Add(cardOptions)
        pnlBody.Dock = DockStyle.Fill
        pnlBody.Location = New Point(1, 71)
        pnlBody.Name = "pnlBody"
        pnlBody.Padding = New Padding(20, 16, 20, 16)
        pnlBody.Size = New Size(558, 282)
        pnlBody.TabIndex = 1
        '
        ' cardOptions
        '
        cardOptions.BackColor = Color.White
        cardOptions.BorderColor = Color.FromArgb(226, 232, 240)
        cardOptions.BorderThickness = 1
        cardOptions.Controls.Add(rbSemuaMatkul)
        cardOptions.Controls.Add(cmbMataKuliah)
        cardOptions.Controls.Add(rbMatkulSpesifik)
        cardOptions.CornerRadius = 12
        cardOptions.Location = New Point(20, 16)
        cardOptions.Name = "cardOptions"
        cardOptions.ShowShadow = False
        cardOptions.Size = New Size(518, 144)
        cardOptions.TabIndex = 0
        '
        ' rbMatkulSpesifik
        '
        rbMatkulSpesifik.AutoSize = True
        rbMatkulSpesifik.Checked = True
        rbMatkulSpesifik.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        rbMatkulSpesifik.ForeColor = Color.FromArgb(30, 41, 59)
        rbMatkulSpesifik.Location = New Point(20, 18)
        rbMatkulSpesifik.Name = "rbMatkulSpesifik"
        rbMatkulSpesifik.Size = New Size(260, 21)
        rbMatkulSpesifik.TabIndex = 0
        rbMatkulSpesifik.TabStop = True
        rbMatkulSpesifik.Text = "Ekspor Satu Mata Kuliah / Kelas Tertentu:"
        rbMatkulSpesifik.UseVisualStyleBackColor = True
        '
        ' cmbMataKuliah
        '
        cmbMataKuliah.DropDownStyle = ComboBoxStyle.DropDownList
        cmbMataKuliah.Font = New Font("Segoe UI", 9.5F)
        cmbMataKuliah.FormattingEnabled = True
        cmbMataKuliah.Location = New Point(40, 48)
        cmbMataKuliah.Name = "cmbMataKuliah"
        cmbMataKuliah.Size = New Size(458, 24)
        cmbMataKuliah.TabIndex = 1
        '
        ' rbSemuaMatkul
        '
        rbSemuaMatkul.AutoSize = True
        rbSemuaMatkul.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        rbSemuaMatkul.ForeColor = Color.FromArgb(30, 41, 59)
        rbSemuaMatkul.Location = New Point(20, 96)
        rbSemuaMatkul.Name = "rbSemuaMatkul"
        rbSemuaMatkul.Size = New Size(390, 21)
        rbSemuaMatkul.TabIndex = 2
        rbSemuaMatkul.Text = "Ekspor Seluruh Mata Kuliah (Semua Kelas yang Diampu)"
        rbSemuaMatkul.UseVisualStyleBackColor = True
        '
        ' cardPreview
        '
        cardPreview.BackColor = Color.FromArgb(238, 245, 255)
        cardPreview.BorderColor = Color.FromArgb(191, 219, 254)
        cardPreview.BorderThickness = 1
        cardPreview.Controls.Add(lblPreviewText)
        cardPreview.Controls.Add(lblPreviewTitle)
        cardPreview.CornerRadius = 10
        cardPreview.Location = New Point(20, 172)
        cardPreview.Name = "cardPreview"
        cardPreview.Padding = New Padding(16, 12, 16, 12)
        cardPreview.ShowShadow = False
        cardPreview.Size = New Size(518, 94)
        cardPreview.TabIndex = 1
        '
        ' lblPreviewTitle
        '
        lblPreviewTitle.BackColor = Color.Transparent
        lblPreviewTitle.Dock = DockStyle.Top
        lblPreviewTitle.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        lblPreviewTitle.ForeColor = Color.FromArgb(0, 70, 132)
        lblPreviewTitle.Location = New Point(16, 12)
        lblPreviewTitle.Name = "lblPreviewTitle"
        lblPreviewTitle.Size = New Size(486, 18)
        lblPreviewTitle.TabIndex = 0
        lblPreviewTitle.Text = "Format Berkas Ekspor CSV:"
        '
        ' lblPreviewText
        '
        lblPreviewText.BackColor = Color.Transparent
        lblPreviewText.Dock = DockStyle.Fill
        lblPreviewText.Font = New Font("Segoe UI", 8.25F)
        lblPreviewText.ForeColor = Color.FromArgb(51, 65, 85)
        lblPreviewText.Location = New Point(16, 30)
        lblPreviewText.Name = "lblPreviewText"
        lblPreviewText.Size = New Size(486, 52)
        lblPreviewText.TabIndex = 1
        lblPreviewText.Text = "• Kolom: NAMA DOSEN, MATA KULIAH, PEDAGOGIK, PROFESIONAL, KEPRIBADIAN, SOSIAL, NILAI EDOM, JUMLAH MAHASISWA" & vbCrLf & "• Kompatibel dengan Microsoft Excel dan Google Spreadsheet."
        '
        ' FormPilihEksporEdomDosen
        '
        AcceptButton = btnEkspor
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(244, 246, 250)
        CancelButton = btnBatal
        ClientSize = New Size(560, 420)
        Controls.Add(pnlBody)
        Controls.Add(pnlFooter)
        Controls.Add(pnlHeader)
        Font = New Font("Segoe UI", 9.25F)
        FormBorderStyle = FormBorderStyle.None
        MaximizeBox = False
        MinimizeBox = False
        Name = "FormPilihEksporEdomDosen"
        Padding = New Padding(1)
        ShowIcon = False
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterParent
        Text = "Pilih Cakupan Ekspor EDOM"
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        pnlFooter.ResumeLayout(False)
        pnlBody.ResumeLayout(False)
        cardOptions.ResumeLayout(False)
        cardOptions.PerformLayout()
        cardPreview.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents pnlAccent As Panel
    Friend WithEvents lblTitle As Label
    Friend WithEvents lblSubtitle As Label
    Friend WithEvents btnClose As Button
    Friend WithEvents lineHeader As Panel
    Friend WithEvents pnlFooter As Panel
    Friend WithEvents lineFooter As Panel
    Friend WithEvents btnEkspor As RoundedButton
    Friend WithEvents btnBatal As RoundedButton
    Friend WithEvents pnlBody As Panel
    Friend WithEvents cardOptions As RoundedPanel
    Friend WithEvents rbMatkulSpesifik As RadioButton
    Friend WithEvents cmbMataKuliah As ComboBox
    Friend WithEvents rbSemuaMatkul As RadioButton
    Friend WithEvents cardPreview As RoundedPanel
    Friend WithEvents lblPreviewTitle As Label
    Friend WithEvents lblPreviewText As Label

End Class
