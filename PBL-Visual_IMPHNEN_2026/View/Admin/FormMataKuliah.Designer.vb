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
        lblJudul = New Label()
        lblSubjudul = New Label()
        tblForm = New TableLayoutPanel()
        lblKode = New Label()
        txtKode = New TextBox()
        lblNama = New Label()
        txtNama = New TextBox()
        lblSks = New Label()
        numSks = New NumericUpDown()
        pnlTombol = New Panel()
        btnBatal = New RoundedButton()
        btnSimpan = New RoundedButton()
        tblForm.SuspendLayout()
        CType(numSks, ComponentModel.ISupportInitialize).BeginInit()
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
        lblJudul.Size = New Size(452, 28)
        lblJudul.TabIndex = 0
        lblJudul.Text = "Tambah Mata Kuliah"
        ' 
        ' lblSubjudul
        ' 
        lblSubjudul.Dock = DockStyle.Top
        lblSubjudul.ForeColor = Color.FromArgb(96, 106, 119)
        lblSubjudul.Location = New Point(24, 48)
        lblSubjudul.Name = "lblSubjudul"
        lblSubjudul.Size = New Size(452, 28)
        lblSubjudul.TabIndex = 1
        lblSubjudul.Text = "Kelola data kurikulum dan bobot SKS mata kuliah."
        ' 
        ' tblForm
        ' 
        tblForm.ColumnCount = 2
        tblForm.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 140F))
        tblForm.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tblForm.Controls.Add(lblKode, 0, 0)
        tblForm.Controls.Add(txtKode, 1, 0)
        tblForm.Controls.Add(lblNama, 0, 1)
        tblForm.Controls.Add(txtNama, 1, 1)
        tblForm.Controls.Add(lblSks, 0, 2)
        tblForm.Controls.Add(numSks, 1, 2)
        tblForm.Dock = DockStyle.Top
        tblForm.Location = New Point(24, 76)
        tblForm.Name = "tblForm"
        tblForm.RowCount = 3
        tblForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 38F))
        tblForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 38F))
        tblForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 38F))
        tblForm.Size = New Size(452, 115)
        tblForm.TabIndex = 2
        ' 
        ' lblKode
        ' 
        lblKode.Anchor = AnchorStyles.Left
        lblKode.AutoSize = True
        lblKode.ForeColor = Color.FromArgb(0, 43, 80)
        lblKode.Location = New Point(3, 11)
        lblKode.Name = "lblKode"
        lblKode.Size = New Size(106, 16)
        lblKode.TabIndex = 0
        lblKode.Text = "Kode Mata Kuliah:"
        ' 
        ' txtKode
        ' 
        txtKode.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        txtKode.Font = New Font("Arial", 9.75F)
        txtKode.Location = New Point(143, 8)
        txtKode.Name = "txtKode"
        txtKode.PlaceholderText = "Contoh: TI301"
        txtKode.Size = New Size(306, 22)
        txtKode.TabIndex = 1
        ' 
        ' lblNama
        ' 
        lblNama.Anchor = AnchorStyles.Left
        lblNama.AutoSize = True
        lblNama.ForeColor = Color.FromArgb(0, 43, 80)
        lblNama.Location = New Point(3, 49)
        lblNama.Name = "lblNama"
        lblNama.Size = New Size(111, 16)
        lblNama.TabIndex = 2
        lblNama.Text = "Nama Mata Kuliah:"
        ' 
        ' txtNama
        ' 
        txtNama.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        txtNama.Font = New Font("Arial", 9.75F)
        txtNama.Location = New Point(143, 46)
        txtNama.Name = "txtNama"
        txtNama.PlaceholderText = "Contoh: Machine Learning"
        txtNama.Size = New Size(306, 22)
        txtNama.TabIndex = 3
        ' 
        ' lblSks
        ' 
        lblSks.Anchor = AnchorStyles.Left
        lblSks.AutoSize = True
        lblSks.ForeColor = Color.FromArgb(0, 43, 80)
        lblSks.Location = New Point(3, 87)
        lblSks.Name = "lblSks"
        lblSks.Size = New Size(71, 16)
        lblSks.TabIndex = 4
        lblSks.Text = "Bobot SKS:"
        ' 
        ' numSks
        ' 
        numSks.Location = New Point(143, 84)
        numSks.Maximum = New Decimal(New Integer() {8, 0, 0, 0})
        numSks.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        numSks.Name = "numSks"
        numSks.Size = New Size(100, 22)
        numSks.TabIndex = 5
        numSks.Value = New Decimal(New Integer() {3, 0, 0, 0})
        ' 
        ' pnlTombol
        ' 
        pnlTombol.Controls.Add(btnBatal)
        pnlTombol.Controls.Add(btnSimpan)
        pnlTombol.Dock = DockStyle.Bottom
        pnlTombol.Location = New Point(24, 205)
        pnlTombol.Name = "pnlTombol"
        pnlTombol.Size = New Size(452, 45)
        pnlTombol.TabIndex = 3
        ' 
        ' btnBatal
        ' 
        btnBatal.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        btnBatal.BackColor = Color.FromArgb(244, 246, 249)
        btnBatal.DialogResult = DialogResult.Cancel
        btnBatal.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnBatal.ForeColor = Color.FromArgb(96, 106, 119)
        btnBatal.Location = New Point(200, 9)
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
        btnSimpan.Location = New Point(322, 9)
        btnSimpan.Name = "btnSimpan"
        btnSimpan.Size = New Size(130, 36)
        btnSimpan.TabIndex = 0
        btnSimpan.Text = "Simpan"
        ' 
        ' FormMataKuliah
        ' 
        AcceptButton = btnSimpan
        AutoScaleDimensions = New SizeF(7F, 16F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        CancelButton = btnBatal
        ClientSize = New Size(500, 270)
        Controls.Add(pnlTombol)
        Controls.Add(tblForm)
        Controls.Add(lblSubjudul)
        Controls.Add(lblJudul)
        Font = New Font("Arial", 9.75F)
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        MinimizeBox = False
        Name = "FormMataKuliah"
        Padding = New Padding(24, 20, 24, 20)
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterParent
        Text = "Data Mata Kuliah"
        tblForm.ResumeLayout(False)
        tblForm.PerformLayout()
        CType(numSks, ComponentModel.ISupportInitialize).EndInit()
        pnlTombol.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents lblJudul As Label
    Friend WithEvents lblSubjudul As Label
    Friend WithEvents tblForm As TableLayoutPanel
    Friend WithEvents lblKode As Label
    Friend WithEvents txtKode As TextBox
    Friend WithEvents lblNama As Label
    Friend WithEvents txtNama As TextBox
    Friend WithEvents lblSks As Label
    Friend WithEvents numSks As NumericUpDown
    Friend WithEvents pnlTombol As Panel
    Friend WithEvents btnBatal As RoundedButton
    Friend WithEvents btnSimpan As RoundedButton

End Class
