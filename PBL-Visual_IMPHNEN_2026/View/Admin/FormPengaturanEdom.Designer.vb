<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormPengaturanEdom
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
        lblPeriode = New Label()
        txtPeriode = New ModernInputBox()
        lblStatus = New Label()
        cmbStatus = New ComboBox()
        lblTglBuka = New Label()
        dtpBuka = New DateTimePicker()
        lblTglTutup = New Label()
        dtpTutup = New DateTimePicker()
        cardInfo = New RoundedPanel()
        lblInfoJadwal = New Label()
        pnlHeader.SuspendLayout()
        pnlFooter.SuspendLayout()
        pnlBody.SuspendLayout()
        cardForm.SuspendLayout()
        cardInfo.SuspendLayout()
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
        lblJudul.Size = New Size(240, 25)
        lblJudul.TabIndex = 1
        lblJudul.Text = "Pengaturan Jadwal EDOM"
        '
        ' lblSubjudul
        '
        lblSubjudul.AutoSize = True
        lblSubjudul.Font = New Font("Segoe UI", 8.5F)
        lblSubjudul.ForeColor = Color.FromArgb(100, 116, 139)
        lblSubjudul.Location = New Point(37, 39)
        lblSubjudul.Name = "lblSubjudul"
        lblSubjudul.Size = New Size(390, 15)
        lblSubjudul.TabIndex = 2
        lblSubjudul.Text = "Atur status dan rentang jadwal pengisian kuesioner evaluasi mahasiswa."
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
        pnlFooter.Location = New Point(1, 383)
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
        lblWajibNote.Text = "ⓘ  Perubahan berlaku langsung ke mahasiswa"
        '
        ' btnBatal
        '
        btnBatal.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnBatal.BackColor = Color.FromArgb(220, 53, 69)
        btnBatal.CornerRadius = 8
        btnBatal.DialogResult = DialogResult.Cancel
        btnBatal.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        btnBatal.ForeColor = Color.White
        btnBatal.Location = New Point(286, 15)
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
        btnSimpan.Location = New Point(388, 15)
        btnSimpan.Name = "btnSimpan"
        btnSimpan.ShowShadow = False
        btnSimpan.Size = New Size(148, 38)
        btnSimpan.TabIndex = 2
        btnSimpan.Text = "Simpan Jadwal"
        '
        ' pnlBody
        '
        pnlBody.BackColor = Color.FromArgb(244, 246, 250)
        pnlBody.Controls.Add(cardInfo)
        pnlBody.Controls.Add(cardForm)
        pnlBody.Dock = DockStyle.Fill
        pnlBody.Location = New Point(1, 71)
        pnlBody.Name = "pnlBody"
        pnlBody.Padding = New Padding(20, 16, 20, 16)
        pnlBody.Size = New Size(558, 312)
        pnlBody.TabIndex = 1
        '
        ' cardForm
        '
        cardForm.BackColor = Color.White
        cardForm.BorderColor = Color.FromArgb(226, 232, 240)
        cardForm.BorderThickness = 1
        cardForm.Controls.Add(dtpTutup)
        cardForm.Controls.Add(lblTglTutup)
        cardForm.Controls.Add(dtpBuka)
        cardForm.Controls.Add(lblTglBuka)
        cardForm.Controls.Add(cmbStatus)
        cardForm.Controls.Add(lblStatus)
        cardForm.Controls.Add(txtPeriode)
        cardForm.Controls.Add(lblPeriode)
        cardForm.CornerRadius = 12
        cardForm.Location = New Point(20, 16)
        cardForm.Name = "cardForm"
        cardForm.ShowShadow = False
        cardForm.Size = New Size(518, 214)
        cardForm.TabIndex = 0
        '
        ' lblPeriode
        '
        lblPeriode.AutoSize = True
        lblPeriode.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        lblPeriode.ForeColor = Color.FromArgb(0, 70, 132)
        lblPeriode.Location = New Point(20, 18)
        lblPeriode.Name = "lblPeriode"
        lblPeriode.Size = New Size(86, 15)
        lblPeriode.TabIndex = 0
        lblPeriode.Text = "Periode Aktif"
        '
        ' txtPeriode
        '
        txtPeriode.BackColor = Color.FromArgb(241, 245, 249)
        txtPeriode.BorderColor = Color.FromArgb(226, 232, 240)
        txtPeriode.CornerRadius = 8
        txtPeriode.FocusedBorderColor = Color.FromArgb(226, 232, 240)
        txtPeriode.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        txtPeriode.Location = New Point(20, 36)
        txtPeriode.Name = "txtPeriode"
        txtPeriode.Size = New Size(478, 36)
        txtPeriode.TabIndex = 1
        '
        ' lblStatus
        '
        lblStatus.AutoSize = True
        lblStatus.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        lblStatus.ForeColor = Color.FromArgb(0, 70, 132)
        lblStatus.Location = New Point(20, 84)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(90, 15)
        lblStatus.TabIndex = 2
        lblStatus.Text = "Status EDOM *"
        '
        ' cmbStatus
        '
        cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStatus.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        cmbStatus.Items.AddRange(New Object() {"Belum Dibuka", "Dibuka", "Ditutup", "Dipublikasi"})
        cmbStatus.Location = New Point(20, 104)
        cmbStatus.Name = "cmbStatus"
        cmbStatus.Size = New Size(478, 24)
        cmbStatus.TabIndex = 3
        '
        ' lblTglBuka
        '
        lblTglBuka.AutoSize = True
        lblTglBuka.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        lblTglBuka.ForeColor = Color.FromArgb(0, 70, 132)
        lblTglBuka.Location = New Point(20, 144)
        lblTglBuka.Name = "lblTglBuka"
        lblTglBuka.Size = New Size(94, 15)
        lblTglBuka.TabIndex = 4
        lblTglBuka.Text = "Tanggal Buka *"
        '
        ' dtpBuka
        '
        dtpBuka.CustomFormat = "dd MMMM yyyy"
        dtpBuka.Font = New Font("Segoe UI", 9.5F)
        dtpBuka.Format = DateTimePickerFormat.Custom
        dtpBuka.Location = New Point(20, 164)
        dtpBuka.Name = "dtpBuka"
        dtpBuka.Size = New Size(230, 24)
        dtpBuka.TabIndex = 5
        '
        ' lblTglTutup
        '
        lblTglTutup.AutoSize = True
        lblTglTutup.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        lblTglTutup.ForeColor = Color.FromArgb(0, 70, 132)
        lblTglTutup.Location = New Point(268, 144)
        lblTglTutup.Name = "lblTglTutup"
        lblTglTutup.Size = New Size(98, 15)
        lblTglTutup.TabIndex = 6
        lblTglTutup.Text = "Tanggal Tutup *"
        '
        ' dtpTutup
        '
        dtpTutup.CustomFormat = "dd MMMM yyyy"
        dtpTutup.Font = New Font("Segoe UI", 9.5F)
        dtpTutup.Format = DateTimePickerFormat.Custom
        dtpTutup.Location = New Point(268, 164)
        dtpTutup.Name = "dtpTutup"
        dtpTutup.Size = New Size(230, 24)
        dtpTutup.TabIndex = 7
        '
        ' cardInfo
        '
        cardInfo.BackColor = Color.FromArgb(238, 245, 255)
        cardInfo.BorderColor = Color.FromArgb(191, 219, 254)
        cardInfo.BorderThickness = 1
        cardInfo.Controls.Add(lblInfoJadwal)
        cardInfo.CornerRadius = 10
        cardInfo.Location = New Point(20, 242)
        cardInfo.Name = "cardInfo"
        cardInfo.Padding = New Padding(14, 10, 14, 10)
        cardInfo.ShowShadow = False
        cardInfo.Size = New Size(518, 54)
        cardInfo.TabIndex = 1
        '
        ' lblInfoJadwal
        '
        lblInfoJadwal.BackColor = Color.Transparent
        lblInfoJadwal.Dock = DockStyle.Fill
        lblInfoJadwal.Font = New Font("Segoe UI", 8.5F)
        lblInfoJadwal.ForeColor = Color.FromArgb(0, 70, 132)
        lblInfoJadwal.Location = New Point(14, 10)
        lblInfoJadwal.Name = "lblInfoJadwal"
        lblInfoJadwal.Size = New Size(490, 34)
        lblInfoJadwal.TabIndex = 0
        lblInfoJadwal.Text = "Pilih status 'Dibuka' agar mahasiswa dapat mulai mengisi kuesioner pada rentang tanggal yang ditentukan."
        lblInfoJadwal.TextAlign = ContentAlignment.MiddleLeft
        '
        ' FormPengaturanEdom
        '
        AcceptButton = btnSimpan
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(244, 246, 250)
        CancelButton = btnBatal
        ClientSize = New Size(560, 450)
        Controls.Add(pnlBody)
        Controls.Add(pnlFooter)
        Controls.Add(pnlHeader)
        Font = New Font("Segoe UI", 9.25F)
        FormBorderStyle = FormBorderStyle.None
        MaximizeBox = False
        MinimizeBox = False
        Name = "FormPengaturanEdom"
        Padding = New Padding(1)
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterParent
        Text = "Waktu Pengisian EDOM"
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        pnlFooter.ResumeLayout(False)
        pnlFooter.PerformLayout()
        pnlBody.ResumeLayout(False)
        cardForm.ResumeLayout(False)
        cardForm.PerformLayout()
        cardInfo.ResumeLayout(False)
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
    Friend WithEvents lblPeriode As Label
    Friend WithEvents txtPeriode As ModernInputBox
    Friend WithEvents lblStatus As Label
    Friend WithEvents cmbStatus As ComboBox
    Friend WithEvents lblTglBuka As Label
    Friend WithEvents dtpBuka As DateTimePicker
    Friend WithEvents lblTglTutup As Label
    Friend WithEvents dtpTutup As DateTimePicker
    Friend WithEvents cardInfo As RoundedPanel
    Friend WithEvents lblInfoJadwal As Label

End Class
