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
        lblSubtitle = New Label()
        lblTitle = New Label()
        pnlBody = New Panel()
        cardPreview = New RoundedPanel()
        lblPreviewText = New Label()
        lblPreviewTitle = New Label()
        rbSemuaMatkul = New RadioButton()
        cmbMataKuliah = New ComboBox()
        rbMatkulSpesifik = New RadioButton()
        pnlFooter = New Panel()
        btnBatal = New RoundedButton()
        btnEkspor = New RoundedButton()
        pnlHeader.SuspendLayout()
        pnlBody.SuspendLayout()
        cardPreview.SuspendLayout()
        pnlFooter.SuspendLayout()
        SuspendLayout()
        ' 
        ' pnlHeader
        ' 
        pnlHeader.BackColor = Color.FromArgb(0, 70, 132)
        pnlHeader.Controls.Add(lblSubtitle)
        pnlHeader.Controls.Add(lblTitle)
        pnlHeader.Dock = DockStyle.Top
        pnlHeader.Location = New Point(0, 0)
        pnlHeader.Name = "pnlHeader"
        pnlHeader.Padding = New Padding(20, 14, 20, 14)
        pnlHeader.Size = New Size(540, 74)
        pnlHeader.TabIndex = 0
        ' 
        ' lblSubtitle
        ' 
        lblSubtitle.AutoSize = True
        lblSubtitle.Font = New Font("Arial", 8.75F)
        lblSubtitle.ForeColor = Color.FromArgb(210, 230, 250)
        lblSubtitle.Location = New Point(20, 42)
        lblSubtitle.Name = "lblSubtitle"
        lblSubtitle.Size = New Size(378, 15)
        lblSubtitle.TabIndex = 1
        lblSubtitle.Text = "Pilih mata kuliah yang ingin diekspor ke file CSV sesuai format output"
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Font = New Font("Arial", 12.5F, FontStyle.Bold)
        lblTitle.ForeColor = Color.White
        lblTitle.Location = New Point(20, 14)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(224, 19)
        lblTitle.TabIndex = 0
        lblTitle.Text = "Ekspor Hasil EDOM ke CSV"
        ' 
        ' pnlBody
        ' 
        pnlBody.BackColor = Color.White
        pnlBody.Controls.Add(cardPreview)
        pnlBody.Controls.Add(rbSemuaMatkul)
        pnlBody.Controls.Add(cmbMataKuliah)
        pnlBody.Controls.Add(rbMatkulSpesifik)
        pnlBody.Dock = DockStyle.Fill
        pnlBody.Location = New Point(0, 74)
        pnlBody.Name = "pnlBody"
        pnlBody.Padding = New Padding(24, 18, 24, 14)
        pnlBody.Size = New Size(540, 276)
        pnlBody.TabIndex = 1
        ' 
        ' cardPreview
        ' 
        cardPreview.BackColor = Color.FromArgb(241, 245, 249)
        cardPreview.BorderColor = Color.FromArgb(203, 213, 225)
        cardPreview.BorderThickness = 1
        cardPreview.Controls.Add(lblPreviewText)
        cardPreview.Controls.Add(lblPreviewTitle)
        cardPreview.CornerRadius = 8
        cardPreview.Dock = DockStyle.Bottom
        cardPreview.Location = New Point(24, 168)
        cardPreview.Name = "cardPreview"
        cardPreview.Padding = New Padding(14, 10, 14, 10)
        cardPreview.Size = New Size(492, 94)
        cardPreview.TabIndex = 3
        ' 
        ' lblPreviewText
        ' 
        lblPreviewText.Dock = DockStyle.Fill
        lblPreviewText.Font = New Font("Arial", 8.25F)
        lblPreviewText.ForeColor = Color.FromArgb(71, 85, 105)
        lblPreviewText.Location = New Point(14, 28)
        lblPreviewText.Name = "lblPreviewText"
        lblPreviewText.Size = New Size(464, 56)
        lblPreviewText.TabIndex = 1
        lblPreviewText.Text = "• Kolom: NAMA DOSEN, MATA KULIAH, KOMPETENSI PEDAGOGIK, PROFESIONAL, KEPRIBADIAN, SOSIAL, NILAI EDOM, JUMLAH MAHASISWA" & vbCrLf & "• Kompatibel dengan Microsoft Excel dan Google Spreadsheet."
        ' 
        ' lblPreviewTitle
        ' 
        lblPreviewTitle.Dock = DockStyle.Top
        lblPreviewTitle.Font = New Font("Arial", 8.5F, FontStyle.Bold)
        lblPreviewTitle.ForeColor = Color.FromArgb(0, 70, 132)
        lblPreviewTitle.Location = New Point(14, 10)
        lblPreviewTitle.Name = "lblPreviewTitle"
        lblPreviewTitle.Size = New Size(464, 18)
        lblPreviewTitle.TabIndex = 0
        lblPreviewTitle.Text = "Format Berkas Ekspor (Standar output.png):"
        ' 
        ' rbSemuaMatkul
        ' 
        rbSemuaMatkul.AutoSize = True
        rbSemuaMatkul.Font = New Font("Arial", 9.5F, FontStyle.Bold)
        rbSemuaMatkul.ForeColor = Color.FromArgb(30, 41, 59)
        rbSemuaMatkul.Location = New Point(28, 120)
        rbSemuaMatkul.Name = "rbSemuaMatkul"
        rbSemuaMatkul.Size = New Size(378, 20)
        rbSemuaMatkul.TabIndex = 2
        rbSemuaMatkul.Text = "Ekspor Seluruh Mata Kuliah (Semua Kelas yang Diampu)"
        rbSemuaMatkul.UseVisualStyleBackColor = True
        ' 
        ' cmbMataKuliah
        ' 
        cmbMataKuliah.DropDownStyle = ComboBoxStyle.DropDownList
        cmbMataKuliah.Font = New Font("Arial", 9.5F)
        cmbMataKuliah.FormattingEnabled = True
        cmbMataKuliah.Location = New Point(50, 52)
        cmbMataKuliah.Name = "cmbMataKuliah"
        cmbMataKuliah.Size = New Size(464, 23)
        cmbMataKuliah.TabIndex = 1
        ' 
        ' rbMatkulSpesifik
        ' 
        rbMatkulSpesifik.AutoSize = True
        rbMatkulSpesifik.Checked = True
        rbMatkulSpesifik.Font = New Font("Arial", 9.5F, FontStyle.Bold)
        rbMatkulSpesifik.ForeColor = Color.FromArgb(30, 41, 59)
        rbMatkulSpesifik.Location = New Point(28, 24)
        rbMatkulSpesifik.Name = "rbMatkulSpesifik"
        rbMatkulSpesifik.Size = New Size(260, 20)
        rbMatkulSpesifik.TabIndex = 0
        rbMatkulSpesifik.TabStop = True
        rbMatkulSpesifik.Text = "Ekspor Satu Mata Kuliah / Kelas Tertentu:"
        rbMatkulSpesifik.UseVisualStyleBackColor = True
        ' 
        ' pnlFooter
        ' 
        pnlFooter.BackColor = Color.FromArgb(248, 250, 252)
        pnlFooter.Controls.Add(btnBatal)
        pnlFooter.Controls.Add(btnEkspor)
        pnlFooter.Dock = DockStyle.Bottom
        pnlFooter.Location = New Point(0, 350)
        pnlFooter.Name = "pnlFooter"
        pnlFooter.Padding = New Padding(16, 10, 16, 10)
        pnlFooter.Size = New Size(540, 56)
        pnlFooter.TabIndex = 2
        ' 
        ' btnBatal
        ' 
        btnBatal.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnBatal.BackColor = Color.FromArgb(96, 106, 119)
        btnBatal.DialogResult = DialogResult.Cancel
        btnBatal.Font = New Font("Arial", 9F, FontStyle.Bold)
        btnBatal.ForeColor = Color.White
        btnBatal.Icon = IconKind.Cancel
        btnBatal.Location = New Point(426, 10)
        btnBatal.Name = "btnBatal"
        btnBatal.Size = New Size(98, 34)
        btnBatal.TabIndex = 1
        btnBatal.Text = "Batal"
        ' 
        ' btnEkspor
        ' 
        btnEkspor.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnEkspor.BackColor = Color.FromArgb(21, 128, 61)
        btnEkspor.Font = New Font("Arial", 9F, FontStyle.Bold)
        btnEkspor.ForeColor = Color.White
        btnEkspor.Icon = IconKind.Export
        btnEkspor.Location = New Point(252, 10)
        btnEkspor.Name = "btnEkspor"
        btnEkspor.Size = New Size(164, 34)
        btnEkspor.TabIndex = 0
        btnEkspor.Text = "Lanjutkan Ekspor →"
        ' 
        ' FormPilihEksporEdomDosen
        ' 
        AcceptButton = btnEkspor
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        CancelButton = btnBatal
        ClientSize = New Size(540, 406)
        Controls.Add(pnlBody)
        Controls.Add(pnlFooter)
        Controls.Add(pnlHeader)
        Font = New Font("Arial", 9F)
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        MinimizeBox = False
        Name = "FormPilihEksporEdomDosen"
        ShowIcon = False
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterParent
        Text = "Pilih Cakupan Ekspor EDOM"
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        pnlBody.ResumeLayout(False)
        pnlBody.PerformLayout()
        cardPreview.ResumeLayout(False)
        pnlFooter.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblTitle As Label
    Friend WithEvents lblSubtitle As Label
    Friend WithEvents pnlBody As Panel
    Friend WithEvents rbMatkulSpesifik As RadioButton
    Friend WithEvents cmbMataKuliah As ComboBox
    Friend WithEvents rbSemuaMatkul As RadioButton
    Friend WithEvents cardPreview As RoundedPanel
    Friend WithEvents lblPreviewTitle As Label
    Friend WithEvents lblPreviewText As Label
    Friend WithEvents pnlFooter As Panel
    Friend WithEvents btnEkspor As RoundedButton
    Friend WithEvents btnBatal As RoundedButton

End Class
