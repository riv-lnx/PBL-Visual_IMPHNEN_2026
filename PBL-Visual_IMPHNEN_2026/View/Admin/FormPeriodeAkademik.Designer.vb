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
        lblJudul = New Label()
        lblSubjudul = New Label()
        tblForm = New TableLayoutPanel()
        lblTahunAjaran = New Label()
        txtTahunAjaran = New TextBox()
        lblSemester = New Label()
        cmbSemester = New ComboBox()
        lblStatusPeriode = New Label()
        cmbStatusPeriode = New ComboBox()
        lblTanggalPeriode = New Label()
        pnlTanggalPeriode = New Panel()
        dtpMulai = New DateTimePicker()
        lblSdPeriode = New Label()
        dtpSelesai = New DateTimePicker()
        lblInstrumen = New Label()
        cmbInstrumen = New ComboBox()
        lblStatusEdom = New Label()
        cmbStatusEdom = New ComboBox()
        lblJadwalEdom = New Label()
        pnlJadwalEdom = New Panel()
        dtpBukaEdom = New DateTimePicker()
        lblSdEdom = New Label()
        dtpTutupEdom = New DateTimePicker()
        lblInfoAktif = New Label()
        pnlTombol = New Panel()
        btnBatal = New RoundedButton()
        btnSimpan = New RoundedButton()
        tblForm.SuspendLayout()
        pnlTanggalPeriode.SuspendLayout()
        pnlJadwalEdom.SuspendLayout()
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
        lblJudul.Size = New Size(532, 28)
        lblJudul.TabIndex = 0
        lblJudul.Text = "Tambah Periode Akademik"
        ' 
        ' lblSubjudul
        ' 
        lblSubjudul.Dock = DockStyle.Top
        lblSubjudul.ForeColor = Color.FromArgb(96, 106, 119)
        lblSubjudul.Location = New Point(24, 48)
        lblSubjudul.Name = "lblSubjudul"
        lblSubjudul.Size = New Size(532, 28)
        lblSubjudul.TabIndex = 1
        lblSubjudul.Text = "Hanya satu periode yang boleh berstatus aktif di dalam sistem."
        ' 
        ' tblForm
        ' 
        tblForm.ColumnCount = 2
        tblForm.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 150F))
        tblForm.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tblForm.Controls.Add(lblTahunAjaran, 0, 0)
        tblForm.Controls.Add(txtTahunAjaran, 1, 0)
        tblForm.Controls.Add(lblSemester, 0, 1)
        tblForm.Controls.Add(cmbSemester, 1, 1)
        tblForm.Controls.Add(lblStatusPeriode, 0, 2)
        tblForm.Controls.Add(cmbStatusPeriode, 1, 2)
        tblForm.Controls.Add(lblTanggalPeriode, 0, 3)
        tblForm.Controls.Add(pnlTanggalPeriode, 1, 3)
        tblForm.Controls.Add(lblInstrumen, 0, 4)
        tblForm.Controls.Add(cmbInstrumen, 1, 4)
        tblForm.Controls.Add(lblStatusEdom, 0, 5)
        tblForm.Controls.Add(cmbStatusEdom, 1, 5)
        tblForm.Controls.Add(lblJadwalEdom, 0, 6)
        tblForm.Controls.Add(pnlJadwalEdom, 1, 6)
        tblForm.Controls.Add(lblInfoAktif, 1, 7)
        tblForm.Dock = DockStyle.Top
        tblForm.Location = New Point(24, 76)
        tblForm.Name = "tblForm"
        tblForm.RowCount = 8
        tblForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 36F))
        tblForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 36F))
        tblForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 36F))
        tblForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 36F))
        tblForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 36F))
        tblForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 36F))
        tblForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 36F))
        tblForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 36F))
        tblForm.Size = New Size(532, 288)
        tblForm.TabIndex = 2
        ' 
        ' lblTahunAjaran
        ' 
        lblTahunAjaran.Anchor = AnchorStyles.Left
        lblTahunAjaran.AutoSize = True
        lblTahunAjaran.ForeColor = Color.FromArgb(0, 43, 80)
        lblTahunAjaran.Location = New Point(3, 10)
        lblTahunAjaran.Name = "lblTahunAjaran"
        lblTahunAjaran.Size = New Size(88, 16)
        lblTahunAjaran.TabIndex = 0
        lblTahunAjaran.Text = "Tahun Ajaran:"
        ' 
        ' txtTahunAjaran
        ' 
        txtTahunAjaran.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        txtTahunAjaran.Font = New Font("Arial", 9.75F)
        txtTahunAjaran.Location = New Point(153, 7)
        txtTahunAjaran.Name = "txtTahunAjaran"
        txtTahunAjaran.PlaceholderText = "Contoh: 2026/2027"
        txtTahunAjaran.Size = New Size(376, 22)
        txtTahunAjaran.TabIndex = 1
        ' 
        ' lblSemester
        ' 
        lblSemester.Anchor = AnchorStyles.Left
        lblSemester.AutoSize = True
        lblSemester.ForeColor = Color.FromArgb(0, 43, 80)
        lblSemester.Location = New Point(3, 46)
        lblSemester.Name = "lblSemester"
        lblSemester.Size = New Size(67, 16)
        lblSemester.TabIndex = 2
        lblSemester.Text = "Semester:"
        ' 
        ' cmbSemester
        ' 
        cmbSemester.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        cmbSemester.DropDownStyle = ComboBoxStyle.DropDownList
        cmbSemester.Font = New Font("Arial", 9.75F)
        cmbSemester.FormattingEnabled = True
        cmbSemester.Items.AddRange(New Object() {"Ganjil", "Genap"})
        cmbSemester.Location = New Point(153, 42)
        cmbSemester.Name = "cmbSemester"
        cmbSemester.Size = New Size(376, 24)
        cmbSemester.TabIndex = 3
        ' 
        ' lblStatusPeriode
        ' 
        lblStatusPeriode.Anchor = AnchorStyles.Left
        lblStatusPeriode.AutoSize = True
        lblStatusPeriode.ForeColor = Color.FromArgb(0, 43, 80)
        lblStatusPeriode.Location = New Point(3, 82)
        lblStatusPeriode.Name = "lblStatusPeriode"
        lblStatusPeriode.Size = New Size(94, 16)
        lblStatusPeriode.TabIndex = 4
        lblStatusPeriode.Text = "Status Periode:"
        ' 
        ' cmbStatusPeriode
        ' 
        cmbStatusPeriode.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        cmbStatusPeriode.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStatusPeriode.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        cmbStatusPeriode.FormattingEnabled = True
        cmbStatusPeriode.Items.AddRange(New Object() {"Aktif (Satu-satunya Periode Aktif)", "Nonaktif"})
        cmbStatusPeriode.Location = New Point(153, 78)
        cmbStatusPeriode.Name = "cmbStatusPeriode"
        cmbStatusPeriode.Size = New Size(376, 24)
        cmbStatusPeriode.TabIndex = 5
        ' 
        ' lblTanggalPeriode
        ' 
        lblTanggalPeriode.Anchor = AnchorStyles.Left
        lblTanggalPeriode.AutoSize = True
        lblTanggalPeriode.ForeColor = Color.FromArgb(0, 43, 80)
        lblTanggalPeriode.Location = New Point(3, 118)
        lblTanggalPeriode.Name = "lblTanggalPeriode"
        lblTanggalPeriode.Size = New Size(104, 16)
        lblTanggalPeriode.TabIndex = 6
        lblTanggalPeriode.Text = "Rentang Periode:"
        ' 
        ' pnlTanggalPeriode
        ' 
        pnlTanggalPeriode.Controls.Add(dtpMulai)
        pnlTanggalPeriode.Controls.Add(lblSdPeriode)
        pnlTanggalPeriode.Controls.Add(dtpSelesai)
        pnlTanggalPeriode.Dock = DockStyle.Fill
        pnlTanggalPeriode.Location = New Point(150, 108)
        pnlTanggalPeriode.Margin = New Padding(0)
        pnlTanggalPeriode.Name = "pnlTanggalPeriode"
        pnlTanggalPeriode.Size = New Size(382, 36)
        pnlTanggalPeriode.TabIndex = 7
        ' 
        ' dtpMulai
        ' 
        dtpMulai.CustomFormat = "dd MMM yyyy"
        dtpMulai.Format = DateTimePickerFormat.Custom
        dtpMulai.Location = New Point(3, 7)
        dtpMulai.Name = "dtpMulai"
        dtpMulai.Size = New Size(170, 22)
        dtpMulai.TabIndex = 0
        ' 
        ' lblSdPeriode
        ' 
        lblSdPeriode.AutoSize = True
        lblSdPeriode.ForeColor = Color.FromArgb(96, 106, 119)
        lblSdPeriode.Location = New Point(180, 10)
        lblSdPeriode.Name = "lblSdPeriode"
        lblSdPeriode.Size = New Size(24, 16)
        lblSdPeriode.TabIndex = 1
        lblSdPeriode.Text = "s.d"
        ' 
        ' dtpSelesai
        ' 
        dtpSelesai.CustomFormat = "dd MMM yyyy"
        dtpSelesai.Format = DateTimePickerFormat.Custom
        dtpSelesai.Location = New Point(210, 7)
        dtpSelesai.Name = "dtpSelesai"
        dtpSelesai.Size = New Size(169, 22)
        dtpSelesai.TabIndex = 2
        ' 
        ' lblInstrumen
        ' 
        lblInstrumen.Anchor = AnchorStyles.Left
        lblInstrumen.AutoSize = True
        lblInstrumen.ForeColor = Color.FromArgb(0, 43, 80)
        lblInstrumen.Location = New Point(3, 154)
        lblInstrumen.Name = "lblInstrumen"
        lblInstrumen.Size = New Size(106, 16)
        lblInstrumen.TabIndex = 8
        lblInstrumen.Text = "Instrumen EDOM:"
        ' 
        ' cmbInstrumen
        ' 
        cmbInstrumen.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        cmbInstrumen.DropDownStyle = ComboBoxStyle.DropDownList
        cmbInstrumen.Font = New Font("Arial", 9.75F)
        cmbInstrumen.FormattingEnabled = True
        cmbInstrumen.Location = New Point(153, 150)
        cmbInstrumen.Name = "cmbInstrumen"
        cmbInstrumen.Size = New Size(376, 24)
        cmbInstrumen.TabIndex = 9
        ' 
        ' lblStatusEdom
        ' 
        lblStatusEdom.Anchor = AnchorStyles.Left
        lblStatusEdom.AutoSize = True
        lblStatusEdom.ForeColor = Color.FromArgb(0, 43, 80)
        lblStatusEdom.Location = New Point(3, 190)
        lblStatusEdom.Name = "lblStatusEdom"
        lblStatusEdom.Size = New Size(88, 16)
        lblStatusEdom.TabIndex = 10
        lblStatusEdom.Text = "Status EDOM:"
        ' 
        ' cmbStatusEdom
        ' 
        cmbStatusEdom.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        cmbStatusEdom.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStatusEdom.Font = New Font("Arial", 9.75F)
        cmbStatusEdom.FormattingEnabled = True
        cmbStatusEdom.Items.AddRange(New Object() {"Belum Dibuka", "Dibuka", "Ditutup", "Dipublikasi"})
        cmbStatusEdom.Location = New Point(153, 186)
        cmbStatusEdom.Name = "cmbStatusEdom"
        cmbStatusEdom.Size = New Size(376, 24)
        cmbStatusEdom.TabIndex = 11
        ' 
        ' lblJadwalEdom
        ' 
        lblJadwalEdom.Anchor = AnchorStyles.Left
        lblJadwalEdom.AutoSize = True
        lblJadwalEdom.ForeColor = Color.FromArgb(0, 43, 80)
        lblJadwalEdom.Location = New Point(3, 226)
        lblJadwalEdom.Name = "lblJadwalEdom"
        lblJadwalEdom.Size = New Size(122, 16)
        lblJadwalEdom.TabIndex = 12
        lblJadwalEdom.Text = "Buka & Tutup EDOM:"
        ' 
        ' pnlJadwalEdom
        ' 
        pnlJadwalEdom.Controls.Add(dtpBukaEdom)
        pnlJadwalEdom.Controls.Add(lblSdEdom)
        pnlJadwalEdom.Controls.Add(dtpTutupEdom)
        pnlJadwalEdom.Dock = DockStyle.Fill
        pnlJadwalEdom.Location = New Point(150, 216)
        pnlJadwalEdom.Margin = New Padding(0)
        pnlJadwalEdom.Name = "pnlJadwalEdom"
        pnlJadwalEdom.Size = New Size(382, 36)
        pnlJadwalEdom.TabIndex = 13
        ' 
        ' dtpBukaEdom
        ' 
        dtpBukaEdom.CustomFormat = "dd MMM yyyy"
        dtpBukaEdom.Format = DateTimePickerFormat.Custom
        dtpBukaEdom.Location = New Point(3, 7)
        dtpBukaEdom.Name = "dtpBukaEdom"
        dtpBukaEdom.Size = New Size(170, 22)
        dtpBukaEdom.TabIndex = 0
        ' 
        ' lblSdEdom
        ' 
        lblSdEdom.AutoSize = True
        lblSdEdom.ForeColor = Color.FromArgb(96, 106, 119)
        lblSdEdom.Location = New Point(180, 10)
        lblSdEdom.Name = "lblSdEdom"
        lblSdEdom.Size = New Size(24, 16)
        lblSdEdom.TabIndex = 1
        lblSdEdom.Text = "s.d"
        ' 
        ' dtpTutupEdom
        ' 
        dtpTutupEdom.CustomFormat = "dd MMM yyyy"
        dtpTutupEdom.Format = DateTimePickerFormat.Custom
        dtpTutupEdom.Location = New Point(210, 7)
        dtpTutupEdom.Name = "dtpTutupEdom"
        dtpTutupEdom.Size = New Size(169, 22)
        dtpTutupEdom.TabIndex = 2
        ' 
        ' lblInfoAktif
        ' 
        lblInfoAktif.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        lblInfoAktif.AutoSize = True
        lblInfoAktif.Font = New Font("Arial", 8.25F, FontStyle.Italic)
        lblInfoAktif.ForeColor = Color.FromArgb(133, 100, 4)
        lblInfoAktif.Location = New Point(153, 263)
        lblInfoAktif.Name = "lblInfoAktif"
        lblInfoAktif.Size = New Size(376, 14)
        lblInfoAktif.TabIndex = 14
        lblInfoAktif.Text = "* Bila diset Aktif, periode lain otomatis menjadi Nonaktif."
        ' 
        ' pnlTombol
        ' 
        pnlTombol.Controls.Add(btnBatal)
        pnlTombol.Controls.Add(btnSimpan)
        pnlTombol.Dock = DockStyle.Bottom
        pnlTombol.Location = New Point(24, 380)
        pnlTombol.Name = "pnlTombol"
        pnlTombol.Size = New Size(532, 45)
        pnlTombol.TabIndex = 3
        ' 
        ' btnBatal
        ' 
        btnBatal.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        btnBatal.BackColor = Color.FromArgb(244, 246, 249)
        btnBatal.DialogResult = DialogResult.Cancel
        btnBatal.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnBatal.ForeColor = Color.FromArgb(96, 106, 119)
        btnBatal.Location = New Point(280, 9)
        btnBatal.Name = "btnBatal"
        btnBatal.Size = New Size(110, 36)
        btnBatal.TabIndex = 1
        btnBatal.Icon = IconKind.Cancel
        btnBatal.Text = "Batal"
        ' 
        ' btnSimpan
        ' 
        btnSimpan.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        btnSimpan.BackColor = Color.FromArgb(0, 70, 132)
        btnSimpan.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnSimpan.ForeColor = Color.White
        btnSimpan.Location = New Point(402, 9)
        btnSimpan.Name = "btnSimpan"
        btnSimpan.Size = New Size(130, 36)
        btnSimpan.TabIndex = 0
        btnSimpan.Icon = IconKind.Save
        btnSimpan.Text = "Simpan"
        ' 
        ' FormPeriodeAkademik
        ' 
        AcceptButton = btnSimpan
        AutoScaleDimensions = New SizeF(7F, 16F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        CancelButton = btnBatal
        ClientSize = New Size(580, 445)
        Controls.Add(pnlTombol)
        Controls.Add(tblForm)
        Controls.Add(lblSubjudul)
        Controls.Add(lblJudul)
        Font = New Font("Arial", 9.75F)
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        MinimizeBox = False
        Name = "FormPeriodeAkademik"
        Padding = New Padding(24, 20, 24, 20)
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterParent
        Text = "Periode Akademik"
        tblForm.ResumeLayout(False)
        tblForm.PerformLayout()
        pnlTanggalPeriode.ResumeLayout(False)
        pnlTanggalPeriode.PerformLayout()
        pnlJadwalEdom.ResumeLayout(False)
        pnlJadwalEdom.PerformLayout()
        pnlTombol.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents lblJudul As Label
    Friend WithEvents lblSubjudul As Label
    Friend WithEvents tblForm As TableLayoutPanel
    Friend WithEvents lblTahunAjaran As Label
    Friend WithEvents txtTahunAjaran As TextBox
    Friend WithEvents lblSemester As Label
    Friend WithEvents cmbSemester As ComboBox
    Friend WithEvents lblStatusPeriode As Label
    Friend WithEvents cmbStatusPeriode As ComboBox
    Friend WithEvents lblTanggalPeriode As Label
    Friend WithEvents pnlTanggalPeriode As Panel
    Friend WithEvents dtpMulai As DateTimePicker
    Friend WithEvents lblSdPeriode As Label
    Friend WithEvents dtpSelesai As DateTimePicker
    Friend WithEvents lblInstrumen As Label
    Friend WithEvents cmbInstrumen As ComboBox
    Friend WithEvents lblStatusEdom As Label
    Friend WithEvents cmbStatusEdom As ComboBox
    Friend WithEvents lblJadwalEdom As Label
    Friend WithEvents pnlJadwalEdom As Panel
    Friend WithEvents dtpBukaEdom As DateTimePicker
    Friend WithEvents lblSdEdom As Label
    Friend WithEvents dtpTutupEdom As DateTimePicker
    Friend WithEvents lblInfoAktif As Label
    Friend WithEvents pnlTombol As Panel
    Friend WithEvents btnBatal As RoundedButton
    Friend WithEvents btnSimpan As RoundedButton

End Class
