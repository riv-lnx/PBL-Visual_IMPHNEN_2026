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
        lblJudul = New Label()
        lblSubjudul = New Label()
        tblForm = New TableLayoutPanel()
        lblPeriode = New Label()
        txtPeriode = New TextBox()
        lblStatus = New Label()
        cmbStatus = New ComboBox()
        lblTglBuka = New Label()
        dtpBuka = New DateTimePicker()
        lblTglTutup = New Label()
        dtpTutup = New DateTimePicker()
        lblKet = New Label()
        lblInfoJadwal = New Label()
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
        lblJudul.Size = New Size(472, 30)
        lblJudul.TabIndex = 0
        lblJudul.Text = "Pengaturan Waktu EDOM"
        ' 
        ' lblSubjudul
        ' 
        lblSubjudul.Dock = DockStyle.Top
        lblSubjudul.ForeColor = Color.FromArgb(96, 106, 119)
        lblSubjudul.Location = New Point(24, 50)
        lblSubjudul.Name = "lblSubjudul"
        lblSubjudul.Size = New Size(472, 30)
        lblSubjudul.TabIndex = 1
        lblSubjudul.Text = "Atur status dan rentang jadwal pengisian kuesioner evaluasi oleh mahasiswa."
        ' 
        ' tblForm
        ' 
        tblForm.ColumnCount = 2
        tblForm.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 140F))
        tblForm.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tblForm.Controls.Add(lblPeriode, 0, 0)
        tblForm.Controls.Add(txtPeriode, 1, 0)
        tblForm.Controls.Add(lblStatus, 0, 1)
        tblForm.Controls.Add(cmbStatus, 1, 1)
        tblForm.Controls.Add(lblTglBuka, 0, 2)
        tblForm.Controls.Add(dtpBuka, 1, 2)
        tblForm.Controls.Add(lblTglTutup, 0, 3)
        tblForm.Controls.Add(dtpTutup, 1, 3)
        tblForm.Controls.Add(lblKet, 0, 4)
        tblForm.Controls.Add(lblInfoJadwal, 1, 4)
        tblForm.Dock = DockStyle.Fill
        tblForm.Location = New Point(24, 80)
        tblForm.Name = "tblForm"
        tblForm.RowCount = 5
        tblForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 38F))
        tblForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 38F))
        tblForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 38F))
        tblForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 38F))
        tblForm.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tblForm.Size = New Size(472, 190)
        tblForm.TabIndex = 2
        ' 
        ' lblPeriode
        ' 
        lblPeriode.Anchor = AnchorStyles.Left
        lblPeriode.AutoSize = True
        lblPeriode.Name = "lblPeriode"
        lblPeriode.TabIndex = 0
        lblPeriode.Text = "Periode Aktif"
        ' 
        ' txtPeriode
        ' 
        txtPeriode.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        txtPeriode.Name = "txtPeriode"
        txtPeriode.ReadOnly = True
        txtPeriode.TabIndex = 1
        ' 
        ' lblStatus
        ' 
        lblStatus.Anchor = AnchorStyles.Left
        lblStatus.AutoSize = True
        lblStatus.Name = "lblStatus"
        lblStatus.TabIndex = 2
        lblStatus.Text = "Status EDOM *"
        ' 
        ' cmbStatus
        ' 
        cmbStatus.Anchor = AnchorStyles.Left
        cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStatus.Items.AddRange(New Object() {"Belum Dibuka", "Dibuka", "Ditutup", "Dipublikasi"})
        cmbStatus.Name = "cmbStatus"
        cmbStatus.Size = New Size(200, 24)
        cmbStatus.TabIndex = 3
        ' 
        ' lblTglBuka
        ' 
        lblTglBuka.Anchor = AnchorStyles.Left
        lblTglBuka.AutoSize = True
        lblTglBuka.Name = "lblTglBuka"
        lblTglBuka.TabIndex = 4
        lblTglBuka.Text = "Tanggal Buka *"
        ' 
        ' dtpBuka
        ' 
        dtpBuka.Anchor = AnchorStyles.Left
        dtpBuka.CustomFormat = "dd MMMM yyyy"
        dtpBuka.Format = DateTimePickerFormat.Custom
        dtpBuka.Name = "dtpBuka"
        dtpBuka.Size = New Size(200, 22)
        dtpBuka.TabIndex = 5
        ' 
        ' lblTglTutup
        ' 
        lblTglTutup.Anchor = AnchorStyles.Left
        lblTglTutup.AutoSize = True
        lblTglTutup.Name = "lblTglTutup"
        lblTglTutup.TabIndex = 6
        lblTglTutup.Text = "Tanggal Tutup *"
        ' 
        ' dtpTutup
        ' 
        dtpTutup.Anchor = AnchorStyles.Left
        dtpTutup.CustomFormat = "dd MMMM yyyy"
        dtpTutup.Format = DateTimePickerFormat.Custom
        dtpTutup.Name = "dtpTutup"
        dtpTutup.Size = New Size(200, 22)
        dtpTutup.TabIndex = 7
        ' 
        ' lblKet
        ' 
        lblKet.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        lblKet.AutoSize = True
        lblKet.Location = New Point(0, 158)
        lblKet.Margin = New Padding(0, 6, 0, 0)
        lblKet.Name = "lblKet"
        lblKet.TabIndex = 8
        lblKet.Text = "Keterangan"
        ' 
        ' lblInfoJadwal
        ' 
        lblInfoJadwal.Dock = DockStyle.Fill
        lblInfoJadwal.Font = New Font("Arial", 8.25F, FontStyle.Italic)
        lblInfoJadwal.ForeColor = Color.FromArgb(96, 106, 119)
        lblInfoJadwal.Name = "lblInfoJadwal"
        lblInfoJadwal.Size = New Size(332, 38)
        lblInfoJadwal.TabIndex = 9
        lblInfoJadwal.Text = "Pilih status 'Dibuka' agar mahasiswa dapat mulai mengisi kuesioner pada rentang tanggal yang ditentukan."
        ' 
        ' pnlTombol
        ' 
        pnlTombol.Controls.Add(btnBatal)
        pnlTombol.Controls.Add(btnSimpan)
        pnlTombol.Dock = DockStyle.Bottom
        pnlTombol.Location = New Point(24, 270)
        pnlTombol.Name = "pnlTombol"
        pnlTombol.Size = New Size(472, 46)
        pnlTombol.TabIndex = 3
        ' 
        ' btnBatal
        ' 
        btnBatal.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnBatal.BackColor = Color.FromArgb(96, 106, 119)
        btnBatal.DialogResult = DialogResult.Cancel
        btnBatal.Font = New Font("Arial", 9F, FontStyle.Bold)
        btnBatal.ForeColor = Color.White
        btnBatal.Location = New Point(232, 6)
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
        btnSimpan.Location = New Point(352, 6)
        btnSimpan.Name = "btnSimpan"
        btnSimpan.Size = New Size(120, 36)
        btnSimpan.TabIndex = 0
        btnSimpan.Icon = IconKind.Save
        btnSimpan.Text = "Simpan"
        ' 
        ' FormPengaturanEdom
        ' 
        AcceptButton = btnSimpan
        AutoScaleDimensions = New SizeF(7F, 16F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        CancelButton = btnBatal
        ClientSize = New Size(520, 336)
        Controls.Add(tblForm)
        Controls.Add(pnlTombol)
        Controls.Add(lblSubjudul)
        Controls.Add(lblJudul)
        Font = New Font("Arial", 9.75F)
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        MinimizeBox = False
        Name = "FormPengaturanEdom"
        Padding = New Padding(24, 20, 24, 20)
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterParent
        Text = "Waktu Pengisian EDOM"
        tblForm.ResumeLayout(False)
        tblForm.PerformLayout()
        pnlTombol.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents lblJudul As Label
    Friend WithEvents lblSubjudul As Label
    Friend WithEvents tblForm As TableLayoutPanel
    Friend WithEvents lblPeriode As Label
    Friend WithEvents txtPeriode As TextBox
    Friend WithEvents lblStatus As Label
    Friend WithEvents cmbStatus As ComboBox
    Friend WithEvents lblTglBuka As Label
    Friend WithEvents dtpBuka As DateTimePicker
    Friend WithEvents lblTglTutup As Label
    Friend WithEvents dtpTutup As DateTimePicker
    Friend WithEvents lblKet As Label
    Friend WithEvents lblInfoJadwal As Label
    Friend WithEvents pnlTombol As Panel
    Friend WithEvents btnBatal As RoundedButton
    Friend WithEvents btnSimpan As RoundedButton

End Class
