<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormPengampuan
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
        cmbPeriode = New ComboBox()
        lblJurusan = New Label()
        cmbJurusan = New ComboBox()
        lblProdi = New Label()
        cmbProdi = New ComboBox()
        lblKelas = New Label()
        cmbKelas = New ComboBox()
        lblMataKuliah = New Label()
        cmbMataKuliah = New ComboBox()
        lblDosen = New Label()
        cmbDosen = New ComboBox()
        cardInfoTeam = New RoundedPanel()
        lblInfoTeam = New Label()
        pnlHeader.SuspendLayout()
        pnlFooter.SuspendLayout()
        pnlBody.SuspendLayout()
        cardForm.SuspendLayout()
        cardInfoTeam.SuspendLayout()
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
        lblJudul.Size = New Size(250, 25)
        lblJudul.TabIndex = 1
        lblJudul.Text = "Tetapkan Pengampuan Dosen"
        '
        ' lblSubjudul
        '
        lblSubjudul.AutoSize = True
        lblSubjudul.Font = New Font("Segoe UI", 8.5F)
        lblSubjudul.ForeColor = Color.FromArgb(100, 116, 139)
        lblSubjudul.Location = New Point(37, 39)
        lblSubjudul.Name = "lblSubjudul"
        lblSubjudul.Size = New Size(440, 15)
        lblSubjudul.TabIndex = 2
        lblSubjudul.Text = "Dosen dapat mengajar di prodi berbeda asalkan masih dalam satu jurusan yang sama."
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
        pnlFooter.Location = New Point(1, 473)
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
        btnBatal.Location = New Point(320, 15)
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
        btnSimpan.Location = New Point(422, 15)
        btnSimpan.Name = "btnSimpan"
        btnSimpan.ShowShadow = False
        btnSimpan.Size = New Size(174, 38)
        btnSimpan.TabIndex = 2
        btnSimpan.Text = "Simpan Pengampuan"
        '
        ' pnlBody
        '
        pnlBody.BackColor = Color.FromArgb(244, 246, 250)
        pnlBody.Controls.Add(cardInfoTeam)
        pnlBody.Controls.Add(cardForm)
        pnlBody.Dock = DockStyle.Fill
        pnlBody.Location = New Point(1, 71)
        pnlBody.Name = "pnlBody"
        pnlBody.Padding = New Padding(20, 16, 20, 16)
        pnlBody.Size = New Size(618, 402)
        pnlBody.TabIndex = 1
        '
        ' cardForm
        '
        cardForm.BackColor = Color.White
        cardForm.BorderColor = Color.FromArgb(226, 232, 240)
        cardForm.BorderThickness = 1
        cardForm.Controls.Add(cmbDosen)
        cardForm.Controls.Add(lblDosen)
        cardForm.Controls.Add(cmbMataKuliah)
        cardForm.Controls.Add(lblMataKuliah)
        cardForm.Controls.Add(cmbKelas)
        cardForm.Controls.Add(lblKelas)
        cardForm.Controls.Add(cmbProdi)
        cardForm.Controls.Add(lblProdi)
        cardForm.Controls.Add(cmbJurusan)
        cardForm.Controls.Add(lblJurusan)
        cardForm.Controls.Add(cmbPeriode)
        cardForm.Controls.Add(lblPeriode)
        cardForm.CornerRadius = 12
        cardForm.Location = New Point(20, 16)
        cardForm.Name = "cardForm"
        cardForm.ShowShadow = False
        cardForm.Size = New Size(578, 314)
        cardForm.TabIndex = 0
        '
        ' lblPeriode
        '
        lblPeriode.AutoSize = True
        lblPeriode.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        lblPeriode.ForeColor = Color.FromArgb(0, 70, 132)
        lblPeriode.Location = New Point(20, 18)
        lblPeriode.Name = "lblPeriode"
        lblPeriode.Size = New Size(116, 15)
        lblPeriode.TabIndex = 0
        lblPeriode.Text = "Periode Akademik *"
        '
        ' cmbPeriode
        '
        cmbPeriode.DropDownStyle = ComboBoxStyle.DropDownList
        cmbPeriode.Font = New Font("Segoe UI", 9.5F)
        cmbPeriode.FormattingEnabled = True
        cmbPeriode.Location = New Point(20, 38)
        cmbPeriode.Name = "cmbPeriode"
        cmbPeriode.Size = New Size(538, 24)
        cmbPeriode.TabIndex = 1
        '
        ' lblJurusan
        '
        lblJurusan.AutoSize = True
        lblJurusan.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        lblJurusan.ForeColor = Color.FromArgb(0, 70, 132)
        lblJurusan.Location = New Point(20, 76)
        lblJurusan.Name = "lblJurusan"
        lblJurusan.Size = New Size(62, 15)
        lblJurusan.TabIndex = 2
        lblJurusan.Text = "Jurusan *"
        '
        ' cmbJurusan
        '
        cmbJurusan.DropDownStyle = ComboBoxStyle.DropDownList
        cmbJurusan.Font = New Font("Segoe UI", 9.5F)
        cmbJurusan.FormattingEnabled = True
        cmbJurusan.Location = New Point(20, 96)
        cmbJurusan.Name = "cmbJurusan"
        cmbJurusan.Size = New Size(260, 24)
        cmbJurusan.TabIndex = 3
        '
        ' lblProdi
        '
        lblProdi.AutoSize = True
        lblProdi.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        lblProdi.ForeColor = Color.FromArgb(0, 70, 132)
        lblProdi.Location = New Point(298, 76)
        lblProdi.Name = "lblProdi"
        lblProdi.Size = New Size(98, 15)
        lblProdi.TabIndex = 4
        lblProdi.Text = "Program Studi *"
        '
        ' cmbProdi
        '
        cmbProdi.DropDownStyle = ComboBoxStyle.DropDownList
        cmbProdi.Font = New Font("Segoe UI", 9.5F)
        cmbProdi.FormattingEnabled = True
        cmbProdi.Location = New Point(298, 96)
        cmbProdi.Name = "cmbProdi"
        cmbProdi.Size = New Size(260, 24)
        cmbProdi.TabIndex = 5
        '
        ' lblKelas
        '
        lblKelas.AutoSize = True
        lblKelas.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        lblKelas.ForeColor = Color.FromArgb(0, 70, 132)
        lblKelas.Location = New Point(20, 134)
        lblKelas.Name = "lblKelas"
        lblKelas.Size = New Size(50, 15)
        lblKelas.TabIndex = 6
        lblKelas.Text = "Kelas *"
        '
        ' cmbKelas
        '
        cmbKelas.DropDownStyle = ComboBoxStyle.DropDownList
        cmbKelas.Font = New Font("Segoe UI", 9.5F)
        cmbKelas.FormattingEnabled = True
        cmbKelas.Location = New Point(20, 154)
        cmbKelas.Name = "cmbKelas"
        cmbKelas.Size = New Size(260, 24)
        cmbKelas.TabIndex = 7
        '
        ' lblMataKuliah
        '
        lblMataKuliah.AutoSize = True
        lblMataKuliah.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        lblMataKuliah.ForeColor = Color.FromArgb(0, 70, 132)
        lblMataKuliah.Location = New Point(298, 134)
        lblMataKuliah.Name = "lblMataKuliah"
        lblMataKuliah.Size = New Size(86, 15)
        lblMataKuliah.TabIndex = 8
        lblMataKuliah.Text = "Mata Kuliah *"
        '
        ' cmbMataKuliah
        '
        cmbMataKuliah.DropDownStyle = ComboBoxStyle.DropDownList
        cmbMataKuliah.Font = New Font("Segoe UI", 9.5F)
        cmbMataKuliah.FormattingEnabled = True
        cmbMataKuliah.Location = New Point(298, 154)
        cmbMataKuliah.Name = "cmbMataKuliah"
        cmbMataKuliah.Size = New Size(260, 24)
        cmbMataKuliah.TabIndex = 9
        '
        ' lblDosen
        '
        lblDosen.AutoSize = True
        lblDosen.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        lblDosen.ForeColor = Color.FromArgb(0, 70, 132)
        lblDosen.Location = New Point(20, 196)
        lblDosen.Name = "lblDosen"
        lblDosen.Size = New Size(118, 15)
        lblDosen.TabIndex = 10
        lblDosen.Text = "Dosen Pengampu *"
        '
        ' cmbDosen
        '
        cmbDosen.DropDownStyle = ComboBoxStyle.DropDownList
        cmbDosen.Font = New Font("Segoe UI", 9.5F)
        cmbDosen.FormattingEnabled = True
        cmbDosen.Location = New Point(20, 216)
        cmbDosen.Name = "cmbDosen"
        cmbDosen.Size = New Size(538, 24)
        cmbDosen.TabIndex = 11
        '
        ' cardInfoTeam
        '
        cardInfoTeam.BackColor = Color.FromArgb(238, 245, 255)
        cardInfoTeam.BorderColor = Color.FromArgb(191, 219, 254)
        cardInfoTeam.BorderThickness = 1
        cardInfoTeam.Controls.Add(lblInfoTeam)
        cardInfoTeam.CornerRadius = 10
        cardInfoTeam.Location = New Point(20, 342)
        cardInfoTeam.Name = "cardInfoTeam"
        cardInfoTeam.Padding = New Padding(14, 8, 14, 8)
        cardInfoTeam.ShowShadow = False
        cardInfoTeam.Size = New Size(578, 44)
        cardInfoTeam.TabIndex = 1
        '
        ' lblInfoTeam
        '
        lblInfoTeam.BackColor = Color.Transparent
        lblInfoTeam.Dock = DockStyle.Fill
        lblInfoTeam.Font = New Font("Segoe UI", 8.5F)
        lblInfoTeam.ForeColor = Color.FromArgb(0, 70, 132)
        lblInfoTeam.Location = New Point(14, 8)
        lblInfoTeam.Name = "lblInfoTeam"
        lblInfoTeam.Size = New Size(550, 28)
        lblInfoTeam.TabIndex = 0
        lblInfoTeam.Text = "ⓘ  Dosen pengampu dapat mengajar di lintas prodi selama masih dalam satu jurusan yang sama."
        lblInfoTeam.TextAlign = ContentAlignment.MiddleLeft
        '
        ' FormPengampuan
        '
        AcceptButton = btnSimpan
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(244, 246, 250)
        CancelButton = btnBatal
        ClientSize = New Size(620, 540)
        Controls.Add(pnlBody)
        Controls.Add(pnlFooter)
        Controls.Add(pnlHeader)
        Font = New Font("Segoe UI", 9.25F)
        FormBorderStyle = FormBorderStyle.None
        MaximizeBox = False
        MinimizeBox = False
        Name = "FormPengampuan"
        Padding = New Padding(1)
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterParent
        Text = "Penetapan Pengampuan"
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        pnlFooter.ResumeLayout(False)
        pnlFooter.PerformLayout()
        pnlBody.ResumeLayout(False)
        cardForm.ResumeLayout(False)
        cardForm.PerformLayout()
        cardInfoTeam.ResumeLayout(False)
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
    Friend WithEvents cmbPeriode As ComboBox
    Friend WithEvents lblJurusan As Label
    Friend WithEvents cmbJurusan As ComboBox
    Friend WithEvents lblProdi As Label
    Friend WithEvents cmbProdi As ComboBox
    Friend WithEvents lblKelas As Label
    Friend WithEvents cmbKelas As ComboBox
    Friend WithEvents lblMataKuliah As Label
    Friend WithEvents cmbMataKuliah As ComboBox
    Friend WithEvents lblDosen As Label
    Friend WithEvents cmbDosen As ComboBox
    Friend WithEvents cardInfoTeam As RoundedPanel
    Friend WithEvents lblInfoTeam As Label

End Class
