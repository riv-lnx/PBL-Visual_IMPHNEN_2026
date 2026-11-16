<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormButirEdom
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
        lblKompetensi = New Label()
        cmbKompetensi = New ComboBox()
        lblNomor = New Label()
        numNomor = New NumericUpDown()
        lblPertanyaan = New Label()
        txtPertanyaan = New TextBox()
        pnlTombol = New Panel()
        btnBatal = New RoundedButton()
        btnSimpan = New RoundedButton()
        tblForm.SuspendLayout()
        CType(numNomor, ComponentModel.ISupportInitialize).BeginInit()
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
        lblJudul.Size = New Size(512, 30)
        lblJudul.TabIndex = 0
        lblJudul.Text = "Tambah Butir Instrumen EDOM"
        ' 
        ' lblSubjudul
        ' 
        lblSubjudul.Dock = DockStyle.Top
        lblSubjudul.ForeColor = Color.FromArgb(96, 106, 119)
        lblSubjudul.Location = New Point(24, 50)
        lblSubjudul.Name = "lblSubjudul"
        lblSubjudul.Size = New Size(512, 30)
        lblSubjudul.TabIndex = 1
        lblSubjudul.Text = "Pernyataan indikator penilaian yang akan dinilai oleh mahasiswa."
        ' 
        ' tblForm
        ' 
        tblForm.ColumnCount = 2
        tblForm.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 130F))
        tblForm.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tblForm.Controls.Add(lblKompetensi, 0, 0)
        tblForm.Controls.Add(cmbKompetensi, 1, 0)
        tblForm.Controls.Add(lblNomor, 0, 1)
        tblForm.Controls.Add(numNomor, 1, 1)
        tblForm.Controls.Add(lblPertanyaan, 0, 2)
        tblForm.Controls.Add(txtPertanyaan, 1, 2)
        tblForm.Dock = DockStyle.Fill
        tblForm.Location = New Point(24, 80)
        tblForm.Name = "tblForm"
        tblForm.RowCount = 3
        tblForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 38F))
        tblForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 38F))
        tblForm.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tblForm.Size = New Size(512, 220)
        tblForm.TabIndex = 2
        ' 
        ' lblKompetensi
        ' 
        lblKompetensi.Anchor = AnchorStyles.Left
        lblKompetensi.AutoSize = True
        lblKompetensi.Name = "lblKompetensi"
        lblKompetensi.TabIndex = 0
        lblKompetensi.Text = "Kompetensi *"
        ' 
        ' cmbKompetensi
        ' 
        cmbKompetensi.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        cmbKompetensi.DropDownStyle = ComboBoxStyle.DropDownList
        cmbKompetensi.Name = "cmbKompetensi"
        cmbKompetensi.TabIndex = 1
        ' 
        ' lblNomor
        ' 
        lblNomor.Anchor = AnchorStyles.Left
        lblNomor.AutoSize = True
        lblNomor.Name = "lblNomor"
        lblNomor.TabIndex = 2
        lblNomor.Text = "Nomor Urut *"
        ' 
        ' numNomor
        ' 
        numNomor.Anchor = AnchorStyles.Left
        numNomor.Maximum = New Decimal(New Integer() {999, 0, 0, 0})
        numNomor.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        numNomor.Name = "numNomor"
        numNomor.Size = New Size(100, 22)
        numNomor.TabIndex = 3
        numNomor.Value = New Decimal(New Integer() {1, 0, 0, 0})
        ' 
        ' lblPertanyaan
        ' 
        lblPertanyaan.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        lblPertanyaan.AutoSize = True
        lblPertanyaan.Location = New Point(0, 82)
        lblPertanyaan.Margin = New Padding(0, 6, 0, 0)
        lblPertanyaan.Name = "lblPertanyaan"
        lblPertanyaan.TabIndex = 4
        lblPertanyaan.Text = "Pernyataan / Butir *"
        ' 
        ' txtPertanyaan
        ' 
        txtPertanyaan.Dock = DockStyle.Fill
        txtPertanyaan.Location = New Point(133, 79)
        txtPertanyaan.Multiline = True
        txtPertanyaan.Name = "txtPertanyaan"
        txtPertanyaan.ScrollBars = ScrollBars.Vertical
        txtPertanyaan.Size = New Size(376, 138)
        txtPertanyaan.TabIndex = 5
        ' 
        ' pnlTombol
        ' 
        pnlTombol.Controls.Add(btnBatal)
        pnlTombol.Controls.Add(btnSimpan)
        pnlTombol.Dock = DockStyle.Bottom
        pnlTombol.Location = New Point(24, 300)
        pnlTombol.Name = "pnlTombol"
        pnlTombol.Size = New Size(512, 46)
        pnlTombol.TabIndex = 3
        ' 
        ' btnBatal
        ' 
        btnBatal.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnBatal.BackColor = Color.FromArgb(96, 106, 119)
        btnBatal.DialogResult = DialogResult.Cancel
        btnBatal.Font = New Font("Arial", 9F, FontStyle.Bold)
        btnBatal.ForeColor = Color.White
        btnBatal.Location = New Point(272, 6)
        btnBatal.Name = "btnBatal"
        btnBatal.Size = New Size(110, 36)
        btnBatal.TabIndex = 1
        btnBatal.Icon = IconKind.Cancel
        btnBatal.Text = "Batal"
        ' 
        ' btnSimpan
        ' 
        btnSimpan.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnSimpan.BackColor = Color.FromArgb(0, 70, 132)
        btnSimpan.Font = New Font("Arial", 9F, FontStyle.Bold)
        btnSimpan.ForeColor = Color.White
        btnSimpan.Location = New Point(392, 6)
        btnSimpan.Name = "btnSimpan"
        btnSimpan.Size = New Size(120, 36)
        btnSimpan.TabIndex = 0
        btnSimpan.Icon = IconKind.Save
        btnSimpan.Text = "Simpan"
        ' 
        ' FormButirEdom
        ' 
        AcceptButton = btnSimpan
        AutoScaleDimensions = New SizeF(7F, 16F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        CancelButton = btnBatal
        ClientSize = New Size(560, 366)
        Controls.Add(tblForm)
        Controls.Add(pnlTombol)
        Controls.Add(lblSubjudul)
        Controls.Add(lblJudul)
        Font = New Font("Arial", 9.75F)
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        MinimizeBox = False
        Name = "FormButirEdom"
        Padding = New Padding(24, 20, 24, 20)
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterParent
        Text = "Instrumen Butir EDOM"
        tblForm.ResumeLayout(False)
        tblForm.PerformLayout()
        CType(numNomor, ComponentModel.ISupportInitialize).EndInit()
        pnlTombol.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents lblJudul As Label
    Friend WithEvents lblSubjudul As Label
    Friend WithEvents tblForm As TableLayoutPanel
    Friend WithEvents lblKompetensi As Label
    Friend WithEvents cmbKompetensi As ComboBox
    Friend WithEvents lblNomor As Label
    Friend WithEvents numNomor As NumericUpDown
    Friend WithEvents lblPertanyaan As Label
    Friend WithEvents txtPertanyaan As TextBox
    Friend WithEvents pnlTombol As Panel
    Friend WithEvents btnBatal As RoundedButton
    Friend WithEvents btnSimpan As RoundedButton

End Class
