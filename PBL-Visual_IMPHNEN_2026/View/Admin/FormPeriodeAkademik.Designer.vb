<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormPeriodeAkademik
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
        cardPeriode = New RoundedPanel()
        lblSec1 = New Label()
        lblTahunAjaran = New Label()
        txtTahunAjaran = New ModernInputBox()
        lblSemester = New Label()
        cmbSemester = New ComboBox()
        lblStatusPeriode = New Label()
        cmbStatusPeriode = New ComboBox()
        lblTanggalPeriode = New Label()
        dtpMulai = New DateTimePicker()
        lblSdPeriode = New Label()
        dtpSelesai = New DateTimePicker()
        lblInfoAktif = New Label()
        cardJadwalEdom = New RoundedPanel()
        lblSec2 = New Label()
        lblInstrumen = New Label()
        cmbInstrumen = New ComboBox()
        lblStatusEdom = New Label()
        cmbStatusEdom = New ComboBox()
        lblJadwalEdom = New Label()
        dtpBukaEdom = New DateTimePicker()
        lblSdEdom = New Label()
        dtpTutupEdom = New DateTimePicker()
        pnlHeader.SuspendLayout()
        pnlFooter.SuspendLayout()
        pnlBody.SuspendLayout()
        cardPeriode.SuspendLayout()
        cardJadwalEdom.SuspendLayout()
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
        pnlHeader.Size = New Size(618, 70)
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
        lblJudul.Text = "Tambah Periode Akademik"
        '
        ' lblSubjudul
        '
        lblSubjudul.AutoSize = True
        lblSubjudul.Font = New Font("Segoe UI", 8.5F)
        lblSubjudul.ForeColor = Color.FromArgb(100, 116, 139)
        lblSubjudul.Location = New Point(37, 39)
        lblSubjudul.Name = "lblSubjudul"
        lblSubjudul.Size = New Size(380, 15)
        lblSubjudul.TabIndex = 2
        lblSubjudul.Text = "Hanya satu periode yang boleh berstatus aktif di dalam sistem."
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
        btnClose.Location = New Point(568, 17)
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
        lineHeader.Size = New Size(618, 1)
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
        pnlFooter.Location = New Point(1, 523)
        pnlFooter.Name = "pnlFooter"
        pnlFooter.Size = New Size(618, 66)
        pnlFooter.TabIndex = 2
        '
        ' lineFooter
        '
        lineFooter.BackColor = Color.FromArgb(226, 232, 240)
        lineFooter.Dock = DockStyle.Top
        lineFooter.Location = New Point(0, 0)
        lineFooter.Name = "lineFooter"
        lineFooter.Size = New Size(618, 1)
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
        btnBatal.Location = New Point(340, 15)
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
        btnSimpan.Location = New Point(442, 15)
        btnSimpan.Name = "btnSimpan"
        btnSimpan.ShowShadow = False
        btnSimpan.Size = New Size(154, 38)
        btnSimpan.TabIndex = 2
        btnSimpan.Text = "Simpan Periode"
        '
        ' pnlBody
        '
        pnlBody.AutoScroll = True
        pnlBody.BackColor = Color.FromArgb(244, 246, 250)
        pnlBody.Controls.Add(cardJadwalEdom)
        pnlBody.Controls.Add(cardPeriode)
        pnlBody.Dock = DockStyle.Fill
        pnlBody.Location = New Point(1, 71)
        pnlBody.Name = "pnlBody"
        pnlBody.Padding = New Padding(20, 14, 20, 14)
        pnlBody.Size = New Size(618, 452)
        pnlBody.TabIndex = 1
        '
        ' cardPeriode
        '
        cardPeriode.BackColor = Color.White
        cardPeriode.BorderColor = Color.FromArgb(226, 232, 240)
        cardPeriode.BorderThickness = 1
        cardPeriode.Controls.Add(lblInfoAktif)
        cardPeriode.Controls.Add(dtpSelesai)
        cardPeriode.Controls.Add(lblSdPeriode)
        cardPeriode.Controls.Add(dtpMulai)
        cardPeriode.Controls.Add(lblTanggalPeriode)
        cardPeriode.Controls.Add(cmbStatusPeriode)
        cardPeriode.Controls.Add(lblStatusPeriode)
        cardPeriode.Controls.Add(cmbSemester)
        cardPeriode.Controls.Add(lblSemester)
        cardPeriode.Controls.Add(txtTahunAjaran)
        cardPeriode.Controls.Add(lblTahunAjaran)
        cardPeriode.Controls.Add(lblSec1)
        cardPeriode.CornerRadius = 12
        cardPeriode.Location = New Point(20, 14)
        cardPeriode.Name = "cardPeriode"
        cardPeriode.ShowShadow = False
        cardPeriode.Size = New Size(578, 224)
        cardPeriode.TabIndex = 0
        '
        ' lblSec1
        '
        lblSec1.AutoSize = True
        lblSec1.Font = New Font("Segoe UI", 10.5F, FontStyle.Bold)
        lblSec1.ForeColor = Color.FromArgb(0, 43, 80)
        lblSec1.Location = New Point(20, 14)
        lblSec1.Name = "lblSec1"
        lblSec1.Size = New Size(160, 19)
        lblSec1.TabIndex = 0
        lblSec1.Text = "Informasi Periode Akademik"
        '
        ' lblTahunAjaran
        '
        lblTahunAjaran.AutoSize = True
        lblTahunAjaran.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        lblTahunAjaran.ForeColor = Color.FromArgb(0, 70, 132)
        lblTahunAjaran.Location = New Point(20, 46)
        lblTahunAjaran.Name = "lblTahunAjaran"
        lblTahunAjaran.Size = New Size(94, 15)
        lblTahunAjaran.TabIndex = 1
        lblTahunAjaran.Text = "Tahun Ajaran *"
        '
        ' txtTahunAjaran
        '
        txtTahunAjaran.BackColor = Color.FromArgb(248, 250, 252)
        txtTahunAjaran.BorderColor = Color.FromArgb(226, 232, 240)
        txtTahunAjaran.CornerRadius = 8
        txtTahunAjaran.FocusedBorderColor = Color.FromArgb(0, 70, 132)
        txtTahunAjaran.Font = New Font("Segoe UI", 9.5F)
        txtTahunAjaran.Location = New Point(20, 64)
        txtTahunAjaran.Name = "txtTahunAjaran"
        txtTahunAjaran.PlaceholderText = "Contoh: 2026/2027"
        txtTahunAjaran.Size = New Size(260, 36)
        txtTahunAjaran.TabIndex = 2
        '
        ' lblSemester
        '
        lblSemester.AutoSize = True
        lblSemester.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        lblSemester.ForeColor = Color.FromArgb(0, 70, 132)
        lblSemester.Location = New Point(298, 46)
        lblSemester.Name = "lblSemester"
        lblSemester.Size = New Size(72, 15)
        lblSemester.TabIndex = 3
        lblSemester.Text = "Semester *"
        '
        ' cmbSemester
        '
        cmbSemester.DropDownStyle = ComboBoxStyle.DropDownList
        cmbSemester.Font = New Font("Segoe UI", 9.5F)
        cmbSemester.FormattingEnabled = True
        cmbSemester.Items.AddRange(New Object() {"Ganjil", "Genap"})
        cmbSemester.Location = New Point(298, 69)
        cmbSemester.Name = "cmbSemester"
        cmbSemester.Size = New Size(260, 24)
        cmbSemester.TabIndex = 4
        '
        ' lblStatusPeriode
        '
        lblStatusPeriode.AutoSize = True
        lblStatusPeriode.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        lblStatusPeriode.ForeColor = Color.FromArgb(0, 70, 132)
        lblStatusPeriode.Location = New Point(20, 112)
        lblStatusPeriode.Name = "lblStatusPeriode"
        lblStatusPeriode.Size = New Size(94, 15)
        lblStatusPeriode.TabIndex = 5
        lblStatusPeriode.Text = "Status Periode *"
        '
        ' cmbStatusPeriode
        '
        cmbStatusPeriode.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStatusPeriode.Font = New Font("Segoe UI", 9.25F, FontStyle.Bold)
        cmbStatusPeriode.FormattingEnabled = True
        cmbStatusPeriode.Items.AddRange(New Object() {"Aktif (Periode Aktif Tunggal)", "Nonaktif"})
        cmbStatusPeriode.Location = New Point(20, 132)
        cmbStatusPeriode.Name = "cmbStatusPeriode"
        cmbStatusPeriode.Size = New Size(260, 24)
        cmbStatusPeriode.TabIndex = 6
        '
        ' lblTanggalPeriode
        '
        lblTanggalPeriode.AutoSize = True
        lblTanggalPeriode.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        lblTanggalPeriode.ForeColor = Color.FromArgb(0, 70, 132)
        lblTanggalPeriode.Location = New Point(298, 112)
        lblTanggalPeriode.Name = "lblTanggalPeriode"
        lblTanggalPeriode.Size = New Size(110, 15)
        lblTanggalPeriode.TabIndex = 7
        lblTanggalPeriode.Text = "Rentang Periode *"
        '
        ' dtpMulai
        '
        dtpMulai.CustomFormat = "dd MMM yyyy"
        dtpMulai.Font = New Font("Segoe UI", 9.0F)
        dtpMulai.Format = DateTimePickerFormat.Custom
        dtpMulai.Location = New Point(298, 132)
        dtpMulai.Name = "dtpMulai"
        dtpMulai.Size = New Size(114, 24)
        dtpMulai.TabIndex = 8
        '
        ' lblSdPeriode
        '
        lblSdPeriode.AutoSize = True
        lblSdPeriode.Font = New Font("Segoe UI", 8.5F)
        lblSdPeriode.ForeColor = Color.FromArgb(100, 116, 139)
        lblSdPeriode.Location = New Point(417, 136)
        lblSdPeriode.Name = "lblSdPeriode"
        lblSdPeriode.Size = New Size(22, 15)
        lblSdPeriode.TabIndex = 9
        lblSdPeriode.Text = "s.d"
        '
        ' dtpSelesai
        '
        dtpSelesai.CustomFormat = "dd MMM yyyy"
        dtpSelesai.Font = New Font("Segoe UI", 9.0F)
        dtpSelesai.Format = DateTimePickerFormat.Custom
        dtpSelesai.Location = New Point(444, 132)
        dtpSelesai.Name = "dtpSelesai"
        dtpSelesai.Size = New Size(114, 24)
        dtpSelesai.TabIndex = 10
        '
        ' lblInfoAktif
        '
        lblInfoAktif.AutoSize = True
        lblInfoAktif.Font = New Font("Segoe UI", 8.0F, FontStyle.Italic)
        lblInfoAktif.ForeColor = Color.FromArgb(180, 83, 9)
        lblInfoAktif.Location = New Point(20, 188)
        lblInfoAktif.Name = "lblInfoAktif"
        lblInfoAktif.Size = New Size(390, 15)
        lblInfoAktif.TabIndex = 11
        lblInfoAktif.Text = "* Bila diset Aktif, periode akademik lain otomatis dinonaktifkan."
        '
        ' cardJadwalEdom
        '
        cardJadwalEdom.BackColor = Color.White
        cardJadwalEdom.BorderColor = Color.FromArgb(226, 232, 240)
        cardJadwalEdom.BorderThickness = 1
        cardJadwalEdom.Controls.Add(dtpTutupEdom)
        cardJadwalEdom.Controls.Add(lblSdEdom)
        cardJadwalEdom.Controls.Add(dtpBukaEdom)
        cardJadwalEdom.Controls.Add(lblJadwalEdom)
        cardJadwalEdom.Controls.Add(cmbStatusEdom)
        cardJadwalEdom.Controls.Add(lblStatusEdom)
        cardJadwalEdom.Controls.Add(cmbInstrumen)
        cardJadwalEdom.Controls.Add(lblInstrumen)
        cardJadwalEdom.Controls.Add(lblSec2)
        cardJadwalEdom.CornerRadius = 12
        cardJadwalEdom.Location = New Point(20, 250)
        cardJadwalEdom.Name = "cardJadwalEdom"
        cardJadwalEdom.ShowShadow = False
        cardJadwalEdom.Size = New Size(578, 186)
        cardJadwalEdom.TabIndex = 1
        '
        ' lblSec2
        '
        lblSec2.AutoSize = True
        lblSec2.Font = New Font("Segoe UI", 10.5F, FontStyle.Bold)
        lblSec2.ForeColor = Color.FromArgb(0, 43, 80)
        lblSec2.Location = New Point(20, 14)
        lblSec2.Name = "lblSec2"
        lblSec2.Size = New Size(190, 19)
        lblSec2.TabIndex = 0
        lblSec2.Text = "Instrumen & Jadwal EDOM"
        '
        ' lblInstrumen
        '
        lblInstrumen.AutoSize = True
        lblInstrumen.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        lblInstrumen.ForeColor = Color.FromArgb(0, 70, 132)
        lblInstrumen.Location = New Point(20, 46)
        lblInstrumen.Name = "lblInstrumen"
        lblInstrumen.Size = New Size(106, 15)
        lblInstrumen.TabIndex = 1
        lblInstrumen.Text = "Instrumen EDOM"
        '
        ' cmbInstrumen
        '
        cmbInstrumen.DropDownStyle = ComboBoxStyle.DropDownList
        cmbInstrumen.Font = New Font("Segoe UI", 9.5F)
        cmbInstrumen.FormattingEnabled = True
        cmbInstrumen.Location = New Point(20, 66)
        cmbInstrumen.Name = "cmbInstrumen"
        cmbInstrumen.Size = New Size(538, 24)
        cmbInstrumen.TabIndex = 2
        '
        ' lblStatusEdom
        '
        lblStatusEdom.AutoSize = True
        lblStatusEdom.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        lblStatusEdom.ForeColor = Color.FromArgb(0, 70, 132)
        lblStatusEdom.Location = New Point(20, 108)
        lblStatusEdom.Name = "lblStatusEdom"
        lblStatusEdom.Size = New Size(88, 15)
        lblStatusEdom.TabIndex = 3
        lblStatusEdom.Text = "Status EDOM *"
        '
        ' cmbStatusEdom
        '
        cmbStatusEdom.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStatusEdom.Font = New Font("Segoe UI", 9.5F)
        cmbStatusEdom.FormattingEnabled = True
        cmbStatusEdom.Items.AddRange(New Object() {"Belum Dibuka", "Dibuka", "Ditutup", "Dipublikasi"})
        cmbStatusEdom.Location = New Point(20, 128)
        cmbStatusEdom.Name = "cmbStatusEdom"
        cmbStatusEdom.Size = New Size(260, 24)
        cmbStatusEdom.TabIndex = 4
        '
        ' lblJadwalEdom
        '
        lblJadwalEdom.AutoSize = True
        lblJadwalEdom.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        lblJadwalEdom.ForeColor = Color.FromArgb(0, 70, 132)
        lblJadwalEdom.Location = New Point(298, 108)
        lblJadwalEdom.Name = "lblJadwalEdom"
        lblJadwalEdom.Size = New Size(130, 15)
        lblJadwalEdom.TabIndex = 5
        lblJadwalEdom.Text = "Buka & Tutup EDOM *"
        '
        ' dtpBukaEdom
        '
        dtpBukaEdom.CustomFormat = "dd MMM yyyy"
        dtpBukaEdom.Font = New Font("Segoe UI", 9.0F)
        dtpBukaEdom.Format = DateTimePickerFormat.Custom
        dtpBukaEdom.Location = New Point(298, 128)
        dtpBukaEdom.Name = "dtpBukaEdom"
        dtpBukaEdom.Size = New Size(114, 24)
        dtpBukaEdom.TabIndex = 6
        '
        ' lblSdEdom
        '
        lblSdEdom.AutoSize = True
        lblSdEdom.Font = New Font("Segoe UI", 8.5F)
        lblSdEdom.ForeColor = Color.FromArgb(100, 116, 139)
        lblSdEdom.Location = New Point(417, 132)
        lblSdEdom.Name = "lblSdEdom"
        lblSdEdom.Size = New Size(22, 15)
        lblSdEdom.TabIndex = 7
        lblSdEdom.Text = "s.d"
        '
        ' dtpTutupEdom
        '
        dtpTutupEdom.CustomFormat = "dd MMM yyyy"
        dtpTutupEdom.Font = New Font("Segoe UI", 9.0F)
        dtpTutupEdom.Format = DateTimePickerFormat.Custom
        dtpTutupEdom.Location = New Point(444, 128)
        dtpTutupEdom.Name = "dtpTutupEdom"
        dtpTutupEdom.Size = New Size(114, 24)
        dtpTutupEdom.TabIndex = 8
        '
        ' FormPeriodeAkademik
        '
        AcceptButton = btnSimpan
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(244, 246, 250)
        CancelButton = btnBatal
        ClientSize = New Size(620, 590)
        Controls.Add(pnlBody)
        Controls.Add(pnlFooter)
        Controls.Add(pnlHeader)
        Font = New Font("Segoe UI", 9.25F)
        FormBorderStyle = FormBorderStyle.None
        MaximizeBox = False
        MinimizeBox = False
        Name = "FormPeriodeAkademik"
        Padding = New Padding(1)
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterParent
        Text = "Periode Akademik"
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        pnlFooter.ResumeLayout(False)
        pnlFooter.PerformLayout()
        pnlBody.ResumeLayout(False)
        cardPeriode.ResumeLayout(False)
        cardPeriode.PerformLayout()
        cardJadwalEdom.ResumeLayout(False)
        cardJadwalEdom.PerformLayout()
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
    Friend WithEvents cardPeriode As RoundedPanel
    Friend WithEvents lblSec1 As Label
    Friend WithEvents lblTahunAjaran As Label
    Friend WithEvents txtTahunAjaran As ModernInputBox
    Friend WithEvents lblSemester As Label
    Friend WithEvents cmbSemester As ComboBox
    Friend WithEvents lblStatusPeriode As Label
    Friend WithEvents cmbStatusPeriode As ComboBox
    Friend WithEvents lblTanggalPeriode As Label
    Friend WithEvents dtpMulai As DateTimePicker
    Friend WithEvents lblSdPeriode As Label
    Friend WithEvents dtpSelesai As DateTimePicker
    Friend WithEvents lblInfoAktif As Label
    Friend WithEvents cardJadwalEdom As RoundedPanel
    Friend WithEvents lblSec2 As Label
    Friend WithEvents lblInstrumen As Label
    Friend WithEvents cmbInstrumen As ComboBox
    Friend WithEvents lblStatusEdom As Label
    Friend WithEvents cmbStatusEdom As ComboBox
    Friend WithEvents lblJadwalEdom As Label
    Friend WithEvents dtpBukaEdom As DateTimePicker
    Friend WithEvents lblSdEdom As Label
    Friend WithEvents dtpTutupEdom As DateTimePicker

End Class
