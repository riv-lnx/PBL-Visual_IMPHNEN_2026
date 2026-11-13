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
        lblProdi = New Label()
        cmbProdi = New ComboBox()
        lblNamaKelas = New Label()
        txtNamaKelas = New TextBox()
        pnlTombol = New Panel()
        btnBatal = New RoundedButton()
        btnSimpan = New RoundedButton()
        tblForm.SuspendLayout()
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
        tblForm.Controls.Add(lblProdi, 0, 0)
        tblForm.Controls.Add(cmbProdi, 1, 0)
        tblForm.Controls.Add(lblNamaKelas, 0, 1)
        tblForm.Controls.Add(txtNamaKelas, 1, 1)
        tblForm.Dock = DockStyle.Top
        tblForm.Location = New Point(24, 76)
        tblForm.Name = "tblForm"
        tblForm.RowCount = 2
        tblForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 40F))
        tblForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 40F))
        tblForm.Size = New Size(432, 85)
        tblForm.TabIndex = 2
        ' 
        ' lblProdi
        ' 
        lblProdi.Anchor = AnchorStyles.Left
        lblProdi.AutoSize = True
        lblProdi.ForeColor = Color.FromArgb(0, 43, 80)
        lblProdi.Location = New Point(3, 12)
        lblProdi.Name = "lblProdi"
        lblProdi.Size = New Size(93, 16)
        lblProdi.TabIndex = 0
        lblProdi.Text = "Program Studi:"
        ' 
        ' cmbProdi
        ' 
        cmbProdi.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        cmbProdi.DropDownStyle = ComboBoxStyle.DropDownList
        cmbProdi.Font = New Font("Arial", 9.75F)
        cmbProdi.FormattingEnabled = True
        cmbProdi.Location = New Point(133, 8)
        cmbProdi.Name = "cmbProdi"
        cmbProdi.Size = New Size(296, 24)
        cmbProdi.TabIndex = 1
        ' 
        ' lblNamaKelas
        ' 
        lblNamaKelas.Anchor = AnchorStyles.Left
        lblNamaKelas.AutoSize = True
        lblNamaKelas.ForeColor = Color.FromArgb(0, 43, 80)
        lblNamaKelas.Location = New Point(3, 52)
        lblNamaKelas.Name = "lblNamaKelas"
        lblNamaKelas.Size = New Size(81, 16)
        lblNamaKelas.TabIndex = 2
        lblNamaKelas.Text = "Nama Kelas:"
        ' 
        ' txtNamaKelas
        ' 
        txtNamaKelas.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        txtNamaKelas.Font = New Font("Arial", 9.75F)
        txtNamaKelas.Location = New Point(133, 49)
        txtNamaKelas.Name = "txtNamaKelas"
        txtNamaKelas.PlaceholderText = "Contoh: TI-1A, TI-3B, dsb."
        txtNamaKelas.Size = New Size(296, 22)
        txtNamaKelas.TabIndex = 3
        ' 
        ' pnlTombol
        ' 
        pnlTombol.Controls.Add(btnBatal)
        pnlTombol.Controls.Add(btnSimpan)
        pnlTombol.Dock = DockStyle.Bottom
        pnlTombol.Location = New Point(24, 180)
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
        btnBatal.Location = New Point(180, 9)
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
        btnSimpan.Location = New Point(302, 9)
        btnSimpan.Name = "btnSimpan"
        btnSimpan.Size = New Size(130, 36)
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
        ClientSize = New Size(480, 245)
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
        pnlTombol.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents lblJudul As Label
    Friend WithEvents lblSubjudul As Label
    Friend WithEvents tblForm As TableLayoutPanel
    Friend WithEvents lblProdi As Label
    Friend WithEvents cmbProdi As ComboBox
    Friend WithEvents lblNamaKelas As Label
    Friend WithEvents txtNamaKelas As TextBox
    Friend WithEvents pnlTombol As Panel
    Friend WithEvents btnBatal As RoundedButton
    Friend WithEvents btnSimpan As RoundedButton

End Class
