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
        lblJudul = New Label()
        lblSubjudul = New Label()
        tblForm = New TableLayoutPanel()
        lblPeriode = New Label()
        cmbPeriode = New ComboBox()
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
        pnlTombol = New Panel()
        btnBatal = New RoundedButton()
        btnSimpan = New RoundedButton()
        tblForm.SuspendLayout()
        cardInfoTeam.SuspendLayout()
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
        lblJudul.Text = "Tetapkan Pengampuan Dosen"
        ' 
        ' lblSubjudul
        ' 
        lblSubjudul.Dock = DockStyle.Top
        lblSubjudul.ForeColor = Color.FromArgb(96, 106, 119)
        lblSubjudul.Location = New Point(24, 48)
        lblSubjudul.Name = "lblSubjudul"
        lblSubjudul.Size = New Size(532, 28)
        lblSubjudul.TabIndex = 1
        lblSubjudul.Text = "Menetapkan dosen yang mengajar mata kuliah tertentu di kelas tertentu pada suatu periode."
        ' 
        ' tblForm
        ' 
        tblForm.ColumnCount = 2
        tblForm.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 140F))
        tblForm.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tblForm.Controls.Add(lblPeriode, 0, 0)
        tblForm.Controls.Add(cmbPeriode, 1, 0)
        tblForm.Controls.Add(lblProdi, 0, 1)
        tblForm.Controls.Add(cmbProdi, 1, 1)
        tblForm.Controls.Add(lblKelas, 0, 2)
        tblForm.Controls.Add(cmbKelas, 1, 2)
        tblForm.Controls.Add(lblMataKuliah, 0, 3)
        tblForm.Controls.Add(cmbMataKuliah, 1, 3)
        tblForm.Controls.Add(lblDosen, 0, 4)
        tblForm.Controls.Add(cmbDosen, 1, 4)
        tblForm.Dock = DockStyle.Top
        tblForm.Location = New Point(24, 76)
        tblForm.Name = "tblForm"
        tblForm.RowCount = 5
        tblForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 38F))
        tblForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 38F))
        tblForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 38F))
        tblForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 38F))
        tblForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 38F))
        tblForm.Size = New Size(532, 195)
        tblForm.TabIndex = 2
        ' 
        ' lblPeriode
        ' 
        lblPeriode.Anchor = AnchorStyles.Left
        lblPeriode.AutoSize = True
        lblPeriode.ForeColor = Color.FromArgb(0, 43, 80)
        lblPeriode.Location = New Point(3, 11)
        lblPeriode.Name = "lblPeriode"
        lblPeriode.Size = New Size(117, 16)
        lblPeriode.TabIndex = 0
        lblPeriode.Text = "Periode Akademik:"
        ' 
        ' cmbPeriode
        ' 
        cmbPeriode.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        cmbPeriode.DropDownStyle = ComboBoxStyle.DropDownList
        cmbPeriode.Font = New Font("Arial", 9.75F)
        cmbPeriode.FormattingEnabled = True
        cmbPeriode.Location = New Point(143, 7)
        cmbPeriode.Name = "cmbPeriode"
        cmbPeriode.Size = New Size(386, 24)
        cmbPeriode.TabIndex = 1
        ' 
        ' lblProdi
        ' 
        lblProdi.Anchor = AnchorStyles.Left
        lblProdi.AutoSize = True
        lblProdi.ForeColor = Color.FromArgb(0, 43, 80)
        lblProdi.Location = New Point(3, 49)
        lblProdi.Name = "lblProdi"
        lblProdi.Size = New Size(93, 16)
        lblProdi.TabIndex = 2
        lblProdi.Text = "Program Studi:"
        ' 
        ' cmbProdi
        ' 
        cmbProdi.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        cmbProdi.DropDownStyle = ComboBoxStyle.DropDownList
        cmbProdi.Font = New Font("Arial", 9.75F)
        cmbProdi.FormattingEnabled = True
        cmbProdi.Location = New Point(143, 45)
        cmbProdi.Name = "cmbProdi"
        cmbProdi.Size = New Size(386, 24)
        cmbProdi.TabIndex = 3
        ' 
        ' lblKelas
        ' 
        lblKelas.Anchor = AnchorStyles.Left
        lblKelas.AutoSize = True
        lblKelas.ForeColor = Color.FromArgb(0, 43, 80)
        lblKelas.Location = New Point(3, 87)
        lblKelas.Name = "lblKelas"
        lblKelas.Size = New Size(44, 16)
        lblKelas.TabIndex = 4
        lblKelas.Text = "Kelas:"
        ' 
        ' cmbKelas
        ' 
        cmbKelas.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        cmbKelas.DropDownStyle = ComboBoxStyle.DropDownList
        cmbKelas.Font = New Font("Arial", 9.75F)
        cmbKelas.FormattingEnabled = True
        cmbKelas.Location = New Point(143, 83)
        cmbKelas.Name = "cmbKelas"
        cmbKelas.Size = New Size(386, 24)
        cmbKelas.TabIndex = 5
        ' 
        ' lblMataKuliah
        ' 
        lblMataKuliah.Anchor = AnchorStyles.Left
        lblMataKuliah.AutoSize = True
        lblMataKuliah.ForeColor = Color.FromArgb(0, 43, 80)
        lblMataKuliah.Location = New Point(3, 125)
        lblMataKuliah.Name = "lblMataKuliah"
        lblMataKuliah.Size = New Size(80, 16)
        lblMataKuliah.TabIndex = 6
        lblMataKuliah.Text = "Mata Kuliah:"
        ' 
        ' cmbMataKuliah
        ' 
        cmbMataKuliah.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        cmbMataKuliah.DropDownStyle = ComboBoxStyle.DropDownList
        cmbMataKuliah.Font = New Font("Arial", 9.75F)
        cmbMataKuliah.FormattingEnabled = True
        cmbMataKuliah.Location = New Point(143, 121)
        cmbMataKuliah.Name = "cmbMataKuliah"
        cmbMataKuliah.Size = New Size(386, 24)
        cmbMataKuliah.TabIndex = 7
        ' 
        ' lblDosen
        ' 
        lblDosen.Anchor = AnchorStyles.Left
        lblDosen.AutoSize = True
        lblDosen.ForeColor = Color.FromArgb(0, 43, 80)
        lblDosen.Location = New Point(3, 164)
        lblDosen.Name = "lblDosen"
        lblDosen.Size = New Size(108, 16)
        lblDosen.TabIndex = 8
        lblDosen.Text = "Dosen Pengampu:"
        ' 
        ' cmbDosen
        ' 
        cmbDosen.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        cmbDosen.DropDownStyle = ComboBoxStyle.DropDownList
        cmbDosen.Font = New Font("Arial", 9.75F)
        cmbDosen.FormattingEnabled = True
        cmbDosen.Location = New Point(143, 160)
        cmbDosen.Name = "cmbDosen"
        cmbDosen.Size = New Size(386, 24)
        cmbDosen.TabIndex = 9
        ' 
        ' cardInfoTeam
        ' 
        cardInfoTeam.BackColor = Color.FromArgb(232, 241, 250)
        cardInfoTeam.Controls.Add(lblInfoTeam)
        cardInfoTeam.Dock = DockStyle.Top
        cardInfoTeam.Location = New Point(24, 271)
        cardInfoTeam.Name = "cardInfoTeam"
        cardInfoTeam.Padding = New Padding(14, 10, 14, 10)
        cardInfoTeam.Size = New Size(532, 75)
        cardInfoTeam.TabIndex = 3
        ' 
        ' lblInfoTeam
        ' 
        lblInfoTeam.Dock = DockStyle.Fill
        lblInfoTeam.Font = New Font("Arial", 8.5F)
        lblInfoTeam.ForeColor = Color.FromArgb(0, 43, 80)
        lblInfoTeam.Location = New Point(14, 10)
        lblInfoTeam.Name = "lblInfoTeam"
        lblInfoTeam.Size = New Size(504, 55)
        lblInfoTeam.TabIndex = 0
        lblInfoTeam.Text = "💡 Team Teaching: Satu kelas dapat diajar lebih dari satu dosen. Tambahkan penetapan terpisah untuk setiap dosen pengampu. Masing-masing dosen akan otomatis menjadi satu formulir evaluasi tersendiri bagi mahasiswa."
        ' 
        ' pnlTombol
        ' 
        pnlTombol.Controls.Add(btnBatal)
        pnlTombol.Controls.Add(btnSimpan)
        pnlTombol.Dock = DockStyle.Bottom
        pnlTombol.Location = New Point(24, 355)
        pnlTombol.Name = "pnlTombol"
        pnlTombol.Size = New Size(532, 45)
        pnlTombol.TabIndex = 4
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
        btnSimpan.Text = "Simpan"
        ' 
        ' FormPengampuan
        ' 
        AcceptButton = btnSimpan
        AutoScaleDimensions = New SizeF(7F, 16F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        CancelButton = btnBatal
        ClientSize = New Size(580, 420)
        Controls.Add(pnlTombol)
        Controls.Add(cardInfoTeam)
        Controls.Add(tblForm)
        Controls.Add(lblSubjudul)
        Controls.Add(lblJudul)
        Font = New Font("Arial", 9.75F)
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        MinimizeBox = False
        Name = "FormPengampuan"
        Padding = New Padding(24, 20, 24, 20)
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterParent
        Text = "Penetapan Pengampuan Dosen"
        tblForm.ResumeLayout(False)
        tblForm.PerformLayout()
        cardInfoTeam.ResumeLayout(False)
        pnlTombol.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents lblJudul As Label
    Friend WithEvents lblSubjudul As Label
    Friend WithEvents tblForm As TableLayoutPanel
    Friend WithEvents lblPeriode As Label
    Friend WithEvents cmbPeriode As ComboBox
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
    Friend WithEvents pnlTombol As Panel
    Friend WithEvents btnBatal As RoundedButton
    Friend WithEvents btnSimpan As RoundedButton

End Class
