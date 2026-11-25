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
        cardDataUtama = New RoundedPanel()
        lblSec1 = New Label()
        lblBadge1 = New Label()
        lblNama = New Label()
        txtNama = New ModernInputBox()
        lblNim = New Label()
        txtNim = New ModernInputBox()
        btnGenerateNim = New RoundedButton()
        lblEmail = New Label()
        txtEmail = New ModernInputBox()
        btnGenerateEmail = New RoundedButton()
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
        cardStatusAkun = New RoundedPanel()
        lblSec2 = New Label()
        lblBadge2 = New Label()
        lblStatusAkun = New Label()
        statusAkun = New StatusSelector()
        lblStatusMhs = New Label()
        cmbStatusMhs = New ComboBox()
        lblPassword = New Label()
        txtPassword = New ModernInputBox()
        btnGeneratePassword = New RoundedButton()
        lblInfoPassword = New Label()
        pnlHeader.SuspendLayout()
        pnlFooter.SuspendLayout()
        pnlBody.SuspendLayout()
        cardDataUtama.SuspendLayout()
        cardStatusAkun.SuspendLayout()
        CType(numAngkatan, ComponentModel.ISupportInitialize).BeginInit()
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
        pnlHeader.Size = New Size(698, 70)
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
        lblJudul.Size = New Size(260, 25)
        lblJudul.TabIndex = 1
        lblJudul.Text = "Formulir Tambah Akun Mahasiswa"
        '
        ' lblSubjudul
        '
        lblSubjudul.AutoSize = True
        lblSubjudul.Font = New Font("Segoe UI", 8.5F)
        lblSubjudul.ForeColor = Color.FromArgb(100, 116, 139)
        lblSubjudul.Location = New Point(37, 39)
        lblSubjudul.Name = "lblSubjudul"
        lblSubjudul.Size = New Size(320, 15)
        lblSubjudul.TabIndex = 2
        lblSubjudul.Text = "Sistem EDOM PNJ • Kelola Data & Akun Terdaftar"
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
        btnClose.Location = New Point(648, 17)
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
        lineHeader.Size = New Size(698, 1)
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
        pnlFooter.Location = New Point(1, 623)
        pnlFooter.Name = "pnlFooter"
        pnlFooter.Size = New Size(698, 66)
        pnlFooter.TabIndex = 2
        '
        ' lineFooter
        '
        lineFooter.BackColor = Color.FromArgb(226, 232, 240)
        lineFooter.Dock = DockStyle.Top
        lineFooter.Location = New Point(0, 0)
        lineFooter.Name = "lineFooter"
        lineFooter.Size = New Size(698, 1)
        lineFooter.TabIndex = 0
        '
        ' lblWajibNote
        '
        lblWajibNote.AutoSize = True
        lblWajibNote.Font = New Font("Segoe UI", 8.5F)
        lblWajibNote.ForeColor = Color.FromArgb(100, 116, 139)
        lblWajibNote.Location = New Point(24, 24)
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
        btnBatal.Location = New Point(372, 15)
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
        btnSimpan.Location = New Point(474, 15)
        btnSimpan.Name = "btnSimpan"
        btnSimpan.ShowShadow = False
        btnSimpan.Size = New Size(202, 38)
        btnSimpan.TabIndex = 2
        btnSimpan.Text = "Simpan Data Mahasiswa"
        '
        ' pnlBody
        '
        pnlBody.AutoScroll = True
        pnlBody.BackColor = Color.FromArgb(244, 246, 250)
        pnlBody.Controls.Add(cardStatusAkun)
        pnlBody.Controls.Add(cardDataUtama)
        pnlBody.Dock = DockStyle.Fill
        pnlBody.Location = New Point(1, 71)
        pnlBody.Name = "pnlBody"
        pnlBody.Padding = New Padding(20, 14, 20, 14)
        pnlBody.Size = New Size(698, 552)
        pnlBody.TabIndex = 1
        '
        ' cardDataUtama
        '
        cardDataUtama.BackColor = Color.White
        cardDataUtama.BorderColor = Color.FromArgb(226, 232, 240)
        cardDataUtama.BorderThickness = 1
        cardDataUtama.Controls.Add(cmbJalur)
        cardDataUtama.Controls.Add(lblJalur)
        cardDataUtama.Controls.Add(numAngkatan)
        cardDataUtama.Controls.Add(lblAngkatan)
        cardDataUtama.Controls.Add(cmbKelas)
        cardDataUtama.Controls.Add(lblKelas)
        cardDataUtama.Controls.Add(cmbProdi)
        cardDataUtama.Controls.Add(lblProdi)
        cardDataUtama.Controls.Add(cmbJurusan)
        cardDataUtama.Controls.Add(lblJurusan)
        cardDataUtama.Controls.Add(btnGenerateEmail)
        cardDataUtama.Controls.Add(txtEmail)
        cardDataUtama.Controls.Add(lblEmail)
        cardDataUtama.Controls.Add(btnGenerateNim)
        cardDataUtama.Controls.Add(txtNim)
        cardDataUtama.Controls.Add(lblNim)
        cardDataUtama.Controls.Add(txtNama)
        cardDataUtama.Controls.Add(lblNama)
        cardDataUtama.Controls.Add(lblBadge1)
        cardDataUtama.Controls.Add(lblSec1)
        cardDataUtama.CornerRadius = 12
        cardDataUtama.Location = New Point(20, 14)
        cardDataUtama.Name = "cardDataUtama"
        cardDataUtama.ShowShadow = False
        cardDataUtama.Size = New Size(658, 320)
        cardDataUtama.TabIndex = 0
        '
        ' lblSec1
        '
        lblSec1.AutoSize = True
        lblSec1.Font = New Font("Segoe UI", 11.0F, FontStyle.Bold)
        lblSec1.ForeColor = Color.FromArgb(0, 43, 80)
        lblSec1.Location = New Point(20, 16)
        lblSec1.Name = "lblSec1"
        lblSec1.Size = New Size(130, 20)
        lblSec1.TabIndex = 0
        lblSec1.Text = "Data Mahasiswa"
        '
        ' lblBadge1
        '
        lblBadge1.BackColor = Color.FromArgb(238, 245, 255)
        lblBadge1.Font = New Font("Segoe UI", 8.0F, FontStyle.Bold)
        lblBadge1.ForeColor = Color.FromArgb(0, 70, 132)
        lblBadge1.Location = New Point(536, 15)
        lblBadge1.Name = "lblBadge1"
        lblBadge1.Size = New Size(102, 24)
        lblBadge1.TabIndex = 1
        lblBadge1.Text = "Bagian 1 dari 2"
        lblBadge1.TextAlign = ContentAlignment.MiddleCenter
        '
        ' lblNama
        '
        lblNama.AutoSize = True
        lblNama.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        lblNama.ForeColor = Color.FromArgb(0, 70, 132)
        lblNama.Location = New Point(20, 50)
        lblNama.Name = "lblNama"
        lblNama.Size = New Size(100, 15)
        lblNama.TabIndex = 2
        lblNama.Text = "Nama Lengkap *"
        '
        ' txtNama
        '
        txtNama.BackColor = Color.FromArgb(248, 250, 252)
        txtNama.BorderColor = Color.FromArgb(226, 232, 240)
        txtNama.CornerRadius = 8
        txtNama.FocusedBorderColor = Color.FromArgb(0, 70, 132)
        txtNama.Font = New Font("Segoe UI", 9.5F)
        txtNama.Location = New Point(20, 68)
        txtNama.Name = "txtNama"
        txtNama.PlaceholderText = "Contoh: Ahmad Rizky Pratama"
        txtNama.Size = New Size(618, 36)
        txtNama.TabIndex = 3
        '
        ' lblNim
        '
        lblNim.AutoSize = True
        lblNim.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        lblNim.ForeColor = Color.FromArgb(0, 70, 132)
        lblNim.Location = New Point(20, 114)
        lblNim.Name = "lblNim"
        lblNim.Size = New Size(42, 15)
        lblNim.TabIndex = 4
        lblNim.Text = "NIM *"
        '
        ' txtNim
        '
        txtNim.BackColor = Color.FromArgb(248, 250, 252)
        txtNim.BorderColor = Color.FromArgb(226, 232, 240)
        txtNim.CornerRadius = 8
        txtNim.FocusedBorderColor = Color.FromArgb(0, 70, 132)
        txtNim.Font = New Font("Segoe UI", 9.5F)
        txtNim.Location = New Point(20, 132)
        txtNim.Name = "txtNim"
        txtNim.PlaceholderText = "2507411010"
        txtNim.Size = New Size(220, 36)
        txtNim.TabIndex = 5
        '
        ' btnGenerateNim
        '
        btnGenerateNim.BackColor = Color.FromArgb(238, 245, 255)
        btnGenerateNim.BorderColor = Color.FromArgb(186, 215, 242)
        btnGenerateNim.BorderThickness = 1
        btnGenerateNim.CornerRadius = 8
        btnGenerateNim.Font = New Font("Segoe UI", 8.25F, FontStyle.Bold)
        btnGenerateNim.ForeColor = Color.FromArgb(0, 70, 132)
        btnGenerateNim.Icon = IconKind.Refresh
        btnGenerateNim.Location = New Point(246, 132)
        btnGenerateNim.Name = "btnGenerateNim"
        btnGenerateNim.ShowShadow = False
        btnGenerateNim.Size = New Size(74, 36)
        btnGenerateNim.TabIndex = 6
        btnGenerateNim.Text = "Auto"
        '
        ' lblEmail
        '
        lblEmail.AutoSize = True
        lblEmail.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        lblEmail.ForeColor = Color.FromArgb(0, 70, 132)
        lblEmail.Location = New Point(338, 114)
        lblEmail.Name = "lblEmail"
        lblEmail.Size = New Size(40, 15)
        lblEmail.TabIndex = 7
        lblEmail.Text = "Email"
        '
        ' txtEmail
        '
        txtEmail.BackColor = Color.FromArgb(248, 250, 252)
        txtEmail.BorderColor = Color.FromArgb(226, 232, 240)
        txtEmail.CornerRadius = 8
        txtEmail.FocusedBorderColor = Color.FromArgb(0, 70, 132)
        txtEmail.Font = New Font("Segoe UI", 9.5F)
        txtEmail.Location = New Point(338, 132)
        txtEmail.Name = "txtEmail"
        txtEmail.PlaceholderText = "nama.tik25@stu.pnj.ac.id"
        txtEmail.Size = New Size(220, 36)
        txtEmail.TabIndex = 8
        '
        ' btnGenerateEmail
        '
        btnGenerateEmail.BackColor = Color.FromArgb(238, 245, 255)
        btnGenerateEmail.BorderColor = Color.FromArgb(186, 215, 242)
        btnGenerateEmail.BorderThickness = 1
        btnGenerateEmail.CornerRadius = 8
        btnGenerateEmail.Font = New Font("Segoe UI", 8.25F, FontStyle.Bold)
        btnGenerateEmail.ForeColor = Color.FromArgb(0, 70, 132)
        btnGenerateEmail.Icon = IconKind.Refresh
        btnGenerateEmail.Location = New Point(564, 132)
        btnGenerateEmail.Name = "btnGenerateEmail"
        btnGenerateEmail.ShowShadow = False
        btnGenerateEmail.Size = New Size(74, 36)
        btnGenerateEmail.TabIndex = 9
        btnGenerateEmail.Text = "Auto"
        '
        ' lblJurusan
        '
        lblJurusan.AutoSize = True
        lblJurusan.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        lblJurusan.ForeColor = Color.FromArgb(0, 70, 132)
        lblJurusan.Location = New Point(20, 178)
        lblJurusan.Name = "lblJurusan"
        lblJurusan.Size = New Size(60, 15)
        lblJurusan.TabIndex = 10
        lblJurusan.Text = "Jurusan *"
        '
        ' cmbJurusan
        '
        cmbJurusan.DropDownStyle = ComboBoxStyle.DropDownList
        cmbJurusan.Font = New Font("Segoe UI", 9.5F)
        cmbJurusan.Location = New Point(20, 198)
        cmbJurusan.Name = "cmbJurusan"
        cmbJurusan.Size = New Size(300, 24)
        cmbJurusan.TabIndex = 11
        '
        ' lblProdi
        '
        lblProdi.AutoSize = True
        lblProdi.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        lblProdi.ForeColor = Color.FromArgb(0, 70, 132)
        lblProdi.Location = New Point(338, 178)
        lblProdi.Name = "lblProdi"
        lblProdi.Size = New Size(96, 15)
        lblProdi.TabIndex = 12
        lblProdi.Text = "Program Studi *"
        '
        ' cmbProdi
        '
        cmbProdi.DropDownStyle = ComboBoxStyle.DropDownList
        cmbProdi.Font = New Font("Segoe UI", 9.5F)
        cmbProdi.Location = New Point(338, 198)
        cmbProdi.Name = "cmbProdi"
        cmbProdi.Size = New Size(300, 24)
        cmbProdi.TabIndex = 13
        '
        ' lblKelas
        '
        lblKelas.AutoSize = True
        lblKelas.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        lblKelas.ForeColor = Color.FromArgb(0, 70, 132)
        lblKelas.Location = New Point(20, 242)
        lblKelas.Name = "lblKelas"
        lblKelas.Size = New Size(46, 15)
        lblKelas.TabIndex = 14
        lblKelas.Text = "Kelas *"
        '
        ' cmbKelas
        '
        cmbKelas.DropDownStyle = ComboBoxStyle.DropDownList
        cmbKelas.Font = New Font("Segoe UI", 9.5F)
        cmbKelas.Location = New Point(20, 262)
        cmbKelas.Name = "cmbKelas"
        cmbKelas.Size = New Size(220, 24)
        cmbKelas.TabIndex = 15
        '
        ' lblAngkatan
        '
        lblAngkatan.AutoSize = True
        lblAngkatan.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        lblAngkatan.ForeColor = Color.FromArgb(0, 70, 132)
        lblAngkatan.Location = New Point(256, 242)
        lblAngkatan.Name = "lblAngkatan"
        lblAngkatan.Size = New Size(68, 15)
        lblAngkatan.TabIndex = 16
        lblAngkatan.Text = "Angkatan *"
        '
        ' numAngkatan
        '
        numAngkatan.Font = New Font("Segoe UI", 9.5F)
        numAngkatan.Location = New Point(256, 262)
        numAngkatan.Maximum = New Decimal(New Integer() {2100, 0, 0, 0})
        numAngkatan.Minimum = New Decimal(New Integer() {2000, 0, 0, 0})
        numAngkatan.Name = "numAngkatan"
        numAngkatan.Size = New Size(110, 24)
        numAngkatan.TabIndex = 17
        numAngkatan.Value = New Decimal(New Integer() {2025, 0, 0, 0})
        '
        ' lblJalur
        '
        lblJalur.AutoSize = True
        lblJalur.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        lblJalur.ForeColor = Color.FromArgb(0, 70, 132)
        lblJalur.Location = New Point(382, 242)
        lblJalur.Name = "lblJalur"
        lblJalur.Size = New Size(82, 15)
        lblJalur.TabIndex = 18
        lblJalur.Text = "Jalur Masuk *"
        '
        ' cmbJalur
        '
        cmbJalur.DropDownStyle = ComboBoxStyle.DropDownList
        cmbJalur.Font = New Font("Segoe UI", 9.5F)
        cmbJalur.Location = New Point(382, 262)
        cmbJalur.Name = "cmbJalur"
        cmbJalur.Size = New Size(256, 24)
        cmbJalur.TabIndex = 19
        '
        ' cardStatusAkun
        '
        cardStatusAkun.BackColor = Color.White
        cardStatusAkun.BorderColor = Color.FromArgb(226, 232, 240)
        cardStatusAkun.BorderThickness = 1
        cardStatusAkun.Controls.Add(lblInfoPassword)
        cardStatusAkun.Controls.Add(btnGeneratePassword)
        cardStatusAkun.Controls.Add(txtPassword)
        cardStatusAkun.Controls.Add(lblPassword)
        cardStatusAkun.Controls.Add(cmbStatusMhs)
        cardStatusAkun.Controls.Add(lblStatusMhs)
        cardStatusAkun.Controls.Add(statusAkun)
        cardStatusAkun.Controls.Add(lblStatusAkun)
        cardStatusAkun.Controls.Add(lblBadge2)
        cardStatusAkun.Controls.Add(lblSec2)
        cardStatusAkun.CornerRadius = 12
        cardStatusAkun.Location = New Point(20, 348)
        cardStatusAkun.Name = "cardStatusAkun"
        cardStatusAkun.ShowShadow = False
        cardStatusAkun.Size = New Size(658, 212)
        cardStatusAkun.TabIndex = 1
        '
        ' lblSec2
        '
        lblSec2.AutoSize = True
        lblSec2.Font = New Font("Segoe UI", 11.0F, FontStyle.Bold)
        lblSec2.ForeColor = Color.FromArgb(0, 43, 80)
        lblSec2.Location = New Point(20, 16)
        lblSec2.Name = "lblSec2"
        lblSec2.Size = New Size(200, 20)
        lblSec2.TabIndex = 0
        lblSec2.Text = "Status & Kredensial Akun"
        '
        ' lblBadge2
        '
        lblBadge2.BackColor = Color.FromArgb(238, 245, 255)
        lblBadge2.Font = New Font("Segoe UI", 8.0F, FontStyle.Bold)
        lblBadge2.ForeColor = Color.FromArgb(0, 70, 132)
        lblBadge2.Location = New Point(536, 15)
        lblBadge2.Name = "lblBadge2"
        lblBadge2.Size = New Size(102, 24)
        lblBadge2.TabIndex = 1
        lblBadge2.Text = "Bagian 2 dari 2"
        lblBadge2.TextAlign = ContentAlignment.MiddleCenter
        '
        ' lblStatusAkun
        '
        lblStatusAkun.AutoSize = True
        lblStatusAkun.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        lblStatusAkun.ForeColor = Color.FromArgb(0, 70, 132)
        lblStatusAkun.Location = New Point(20, 48)
        lblStatusAkun.Name = "lblStatusAkun"
        lblStatusAkun.Size = New Size(82, 15)
        lblStatusAkun.TabIndex = 2
        lblStatusAkun.Text = "Status Akun *"
        '
        ' statusAkun
        '
        statusAkun.BackColor = Color.White
        statusAkun.Location = New Point(20, 68)
        statusAkun.Name = "statusAkun"
        statusAkun.SelectedStatus = "aktif"
        statusAkun.Size = New Size(618, 42)
        statusAkun.TabIndex = 3
        '
        ' lblStatusMhs
        '
        lblStatusMhs.AutoSize = True
        lblStatusMhs.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        lblStatusMhs.ForeColor = Color.FromArgb(0, 70, 132)
        lblStatusMhs.Location = New Point(20, 122)
        lblStatusMhs.Name = "lblStatusMhs"
        lblStatusMhs.Size = New Size(76, 15)
        lblStatusMhs.TabIndex = 4
        lblStatusMhs.Text = "Status Studi"
        '
        ' cmbStatusMhs
        '
        cmbStatusMhs.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStatusMhs.Font = New Font("Segoe UI", 9.5F)
        cmbStatusMhs.Items.AddRange(New Object() {"Aktif", "Cuti", "Lulus", "Nonaktif"})
        cmbStatusMhs.Location = New Point(20, 144)
        cmbStatusMhs.Name = "cmbStatusMhs"
        cmbStatusMhs.Size = New Size(220, 24)
        cmbStatusMhs.TabIndex = 5
        '
        ' lblPassword
        '
        lblPassword.AutoSize = True
        lblPassword.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        lblPassword.ForeColor = Color.FromArgb(0, 70, 132)
        lblPassword.Location = New Point(256, 122)
        lblPassword.Name = "lblPassword"
        lblPassword.Size = New Size(64, 15)
        lblPassword.TabIndex = 6
        lblPassword.Text = "Password"
        '
        ' txtPassword
        '
        txtPassword.BackColor = Color.FromArgb(248, 250, 252)
        txtPassword.BorderColor = Color.FromArgb(226, 232, 240)
        txtPassword.CornerRadius = 8
        txtPassword.FocusedBorderColor = Color.FromArgb(0, 70, 132)
        txtPassword.Font = New Font("Segoe UI", 9.5F)
        txtPassword.Icon = IconKind.Lock
        txtPassword.IsPassword = True
        txtPassword.Location = New Point(256, 140)
        txtPassword.Name = "txtPassword"
        txtPassword.PlaceholderText = "Minimal 6 karakter"
        txtPassword.ShowTogglePassword = True
        txtPassword.Size = New Size(276, 36)
        txtPassword.TabIndex = 7
        '
        ' btnGeneratePassword
        '
        btnGeneratePassword.BackColor = Color.FromArgb(238, 245, 255)
        btnGeneratePassword.BorderColor = Color.FromArgb(186, 215, 242)
        btnGeneratePassword.BorderThickness = 1
        btnGeneratePassword.CornerRadius = 8
        btnGeneratePassword.Font = New Font("Segoe UI", 8.25F, FontStyle.Bold)
        btnGeneratePassword.ForeColor = Color.FromArgb(0, 70, 132)
        btnGeneratePassword.Icon = IconKind.Refresh
        btnGeneratePassword.Location = New Point(538, 140)
        btnGeneratePassword.Name = "btnGeneratePassword"
        btnGeneratePassword.ShowShadow = False
        btnGeneratePassword.Size = New Size(100, 36)
        btnGeneratePassword.TabIndex = 8
        btnGeneratePassword.Text = "Auto Pass"
        '
        ' lblInfoPassword
        '
        lblInfoPassword.AutoSize = False
        lblInfoPassword.Font = New Font("Segoe UI", 8.0F, FontStyle.Italic)
        lblInfoPassword.ForeColor = Color.FromArgb(100, 116, 139)
        lblInfoPassword.Location = New Point(256, 180)
        lblInfoPassword.Name = "lblInfoPassword"
        lblInfoPassword.Size = New Size(382, 22)
        lblInfoPassword.TabIndex = 9
        lblInfoPassword.Text = "Password otomatis dibuat. Anda dapat menyalin atau mengubahnya."
        '
        ' FormMahasiswa
        '
        AcceptButton = btnSimpan
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(244, 246, 250)
        CancelButton = btnBatal
        ClientSize = New Size(700, 690)
        Controls.Add(pnlBody)
        Controls.Add(pnlFooter)
        Controls.Add(pnlHeader)
        Font = New Font("Segoe UI", 9.25F)
        FormBorderStyle = FormBorderStyle.None
        MaximizeBox = False
        MinimizeBox = False
        Name = "FormMahasiswa"
        Padding = New Padding(1)
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterParent
        Text = "Formulir Akun Mahasiswa"
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        pnlFooter.ResumeLayout(False)
        pnlFooter.PerformLayout()
        pnlBody.ResumeLayout(False)
        cardDataUtama.ResumeLayout(False)
        cardDataUtama.PerformLayout()
        cardStatusAkun.ResumeLayout(False)
        cardStatusAkun.PerformLayout()
        CType(numAngkatan, ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents cardDataUtama As RoundedPanel
    Friend WithEvents lblSec1 As Label
    Friend WithEvents lblBadge1 As Label
    Friend WithEvents lblNama As Label
    Friend WithEvents txtNama As ModernInputBox
    Friend WithEvents lblNim As Label
    Friend WithEvents txtNim As ModernInputBox
    Friend WithEvents btnGenerateNim As RoundedButton
    Friend WithEvents lblEmail As Label
    Friend WithEvents txtEmail As ModernInputBox
    Friend WithEvents btnGenerateEmail As RoundedButton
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
    Friend WithEvents cardStatusAkun As RoundedPanel
    Friend WithEvents lblSec2 As Label
    Friend WithEvents lblBadge2 As Label
    Friend WithEvents lblStatusAkun As Label
    Friend WithEvents statusAkun As StatusSelector
    Friend WithEvents lblStatusMhs As Label
    Friend WithEvents cmbStatusMhs As ComboBox
    Friend WithEvents lblPassword As Label
    Friend WithEvents txtPassword As ModernInputBox
    Friend WithEvents btnGeneratePassword As RoundedButton
    Friend WithEvents lblInfoPassword As Label

End Class
