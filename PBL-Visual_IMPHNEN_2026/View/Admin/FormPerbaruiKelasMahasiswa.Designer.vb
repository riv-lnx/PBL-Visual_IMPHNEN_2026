<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormPerbaruiKelasMahasiswa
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
        pnlFilter = New Panel()
        lblProdi = New Label()
        cmbProdi = New ComboBox()
        lblKelasAsal = New Label()
        cmbKelasAsal = New ComboBox()
        lblKelasTujuan = New Label()
        cmbKelasTujuan = New ComboBox()
        pnlActions = New Panel()
        btnPilihSemua = New RoundedButton()
        btnBatalPilih = New RoundedButton()
        lblRingkasan = New Label()
        gridMahasiswa = New DataGridView()
        pnlTombol = New Panel()
        btnBatal = New RoundedButton()
        btnTerapkan = New RoundedButton()
        pnlFilter.SuspendLayout()
        pnlActions.SuspendLayout()
        CType(gridMahasiswa, ComponentModel.ISupportInitialize).BeginInit()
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
        lblJudul.Size = New Size(712, 28)
        lblJudul.TabIndex = 0
        lblJudul.Text = "Perbarui Kelas Mahasiswa (Pergantian Semester)"
        ' 
        ' lblSubjudul
        ' 
        lblSubjudul.Dock = DockStyle.Top
        lblSubjudul.ForeColor = Color.FromArgb(96, 106, 119)
        lblSubjudul.Location = New Point(24, 48)
        lblSubjudul.Name = "lblSubjudul"
        lblSubjudul.Size = New Size(712, 28)
        lblSubjudul.TabIndex = 1
        lblSubjudul.Text = "Pindahkan mahasiswa dari kelas saat ini ke kelas baru untuk semester berikutnya."
        ' 
        ' pnlFilter
        ' 
        pnlFilter.Controls.Add(lblProdi)
        pnlFilter.Controls.Add(cmbProdi)
        pnlFilter.Controls.Add(lblKelasAsal)
        pnlFilter.Controls.Add(cmbKelasAsal)
        pnlFilter.Controls.Add(lblKelasTujuan)
        pnlFilter.Controls.Add(cmbKelasTujuan)
        pnlFilter.Dock = DockStyle.Top
        pnlFilter.Location = New Point(24, 76)
        pnlFilter.Name = "pnlFilter"
        pnlFilter.Size = New Size(712, 60)
        pnlFilter.TabIndex = 2
        ' 
        ' lblProdi
        ' 
        lblProdi.AutoSize = True
        lblProdi.Font = New Font("Arial", 9F, FontStyle.Bold)
        lblProdi.ForeColor = Color.FromArgb(0, 43, 80)
        lblProdi.Location = New Point(0, 5)
        lblProdi.Name = "lblProdi"
        lblProdi.Size = New Size(93, 15)
        lblProdi.TabIndex = 0
        lblProdi.Text = "Program Studi:"
        ' 
        ' cmbProdi
        ' 
        cmbProdi.DropDownStyle = ComboBoxStyle.DropDownList
        cmbProdi.Font = New Font("Arial", 9.75F)
        cmbProdi.FormattingEnabled = True
        cmbProdi.Location = New Point(0, 25)
        cmbProdi.Name = "cmbProdi"
        cmbProdi.Size = New Size(220, 24)
        cmbProdi.TabIndex = 1
        ' 
        ' lblKelasAsal
        ' 
        lblKelasAsal.AutoSize = True
        lblKelasAsal.Font = New Font("Arial", 9F, FontStyle.Bold)
        lblKelasAsal.ForeColor = Color.FromArgb(0, 43, 80)
        lblKelasAsal.Location = New Point(240, 5)
        lblKelasAsal.Name = "lblKelasAsal"
        lblKelasAsal.Size = New Size(125, 15)
        lblKelasAsal.TabIndex = 2
        lblKelasAsal.Text = "Kelas Asal (Saat Ini):"
        ' 
        ' cmbKelasAsal
        ' 
        cmbKelasAsal.DropDownStyle = ComboBoxStyle.DropDownList
        cmbKelasAsal.Font = New Font("Arial", 9.75F)
        cmbKelasAsal.FormattingEnabled = True
        cmbKelasAsal.Location = New Point(240, 25)
        cmbKelasAsal.Name = "cmbKelasAsal"
        cmbKelasAsal.Size = New Size(210, 24)
        cmbKelasAsal.TabIndex = 3
        ' 
        ' lblKelasTujuan
        ' 
        lblKelasTujuan.AutoSize = True
        lblKelasTujuan.Font = New Font("Arial", 9F, FontStyle.Bold)
        lblKelasTujuan.ForeColor = Color.FromArgb(0, 70, 132)
        lblKelasTujuan.Location = New Point(470, 5)
        lblKelasTujuan.Name = "lblKelasTujuan"
        lblKelasTujuan.Size = New Size(134, 15)
        lblKelasTujuan.TabIndex = 4
        lblKelasTujuan.Text = "Kelas Semester Baru:"
        ' 
        ' cmbKelasTujuan
        ' 
        cmbKelasTujuan.DropDownStyle = ComboBoxStyle.DropDownList
        cmbKelasTujuan.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        cmbKelasTujuan.FormattingEnabled = True
        cmbKelasTujuan.Location = New Point(470, 25)
        cmbKelasTujuan.Name = "cmbKelasTujuan"
        cmbKelasTujuan.Size = New Size(238, 24)
        cmbKelasTujuan.TabIndex = 5
        ' 
        ' pnlActions
        ' 
        pnlActions.Controls.Add(btnPilihSemua)
        pnlActions.Controls.Add(btnBatalPilih)
        pnlActions.Controls.Add(lblRingkasan)
        pnlActions.Dock = DockStyle.Top
        pnlActions.Location = New Point(24, 136)
        pnlActions.Name = "pnlActions"
        pnlActions.Padding = New Padding(0, 8, 0, 8)
        pnlActions.Size = New Size(712, 38)
        pnlActions.TabIndex = 3
        ' 
        ' btnPilihSemua
        ' 
        btnPilihSemua.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnPilihSemua.BackColor = Color.FromArgb(232, 241, 250)
        btnPilihSemua.Font = New Font("Arial", 8.25F, FontStyle.Bold)
        btnPilihSemua.ForeColor = Color.FromArgb(0, 70, 132)
        btnPilihSemua.Location = New Point(480, 4)
        btnPilihSemua.Name = "btnPilihSemua"
        btnPilihSemua.Size = New Size(110, 26)
        btnPilihSemua.TabIndex = 1
        btnPilihSemua.Icon = IconKind.Check
        btnPilihSemua.Text = "Pilih Semua"
        ' 
        ' btnBatalPilih
        ' 
        btnBatalPilih.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnBatalPilih.BackColor = Color.FromArgb(244, 246, 249)
        btnBatalPilih.Font = New Font("Arial", 8.25F, FontStyle.Bold)
        btnBatalPilih.ForeColor = Color.FromArgb(96, 106, 119)
        btnBatalPilih.Location = New Point(600, 4)
        btnBatalPilih.Name = "btnBatalPilih"
        btnBatalPilih.Size = New Size(110, 26)
        btnBatalPilih.TabIndex = 2
        btnBatalPilih.Icon = IconKind.Cancel
        btnBatalPilih.Text = "Batal Pilih"
        ' 
        ' lblRingkasan
        ' 
        lblRingkasan.AutoSize = True
        lblRingkasan.Font = New Font("Arial", 9F)
        lblRingkasan.ForeColor = Color.FromArgb(96, 106, 119)
        lblRingkasan.Location = New Point(0, 10)
        lblRingkasan.Name = "lblRingkasan"
        lblRingkasan.Size = New Size(260, 15)
        lblRingkasan.TabIndex = 0
        lblRingkasan.Text = "Pilih mahasiswa yang akan dinaikkan kelasnya:"
        ' 
        ' gridMahasiswa
        ' 
        gridMahasiswa.Dock = DockStyle.Fill
        gridMahasiswa.Location = New Point(24, 174)
        gridMahasiswa.Name = "gridMahasiswa"
        gridMahasiswa.Size = New Size(712, 280)
        gridMahasiswa.TabIndex = 4
        ' 
        ' pnlTombol
        ' 
        pnlTombol.Controls.Add(btnBatal)
        pnlTombol.Controls.Add(btnTerapkan)
        pnlTombol.Dock = DockStyle.Bottom
        pnlTombol.Location = New Point(24, 460)
        pnlTombol.Name = "pnlTombol"
        pnlTombol.Padding = New Padding(0, 14, 0, 0)
        pnlTombol.Size = New Size(712, 50)
        pnlTombol.TabIndex = 5
        ' 
        ' btnBatal
        ' 
        btnBatal.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        btnBatal.BackColor = Color.FromArgb(244, 246, 249)
        btnBatal.DialogResult = DialogResult.Cancel
        btnBatal.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnBatal.ForeColor = Color.FromArgb(96, 106, 119)
        btnBatal.Location = New Point(430, 14)
        btnBatal.Name = "btnBatal"
        btnBatal.Size = New Size(110, 36)
        btnBatal.TabIndex = 1
        btnBatal.Icon = IconKind.Cancel
        btnBatal.Text = "Batal"
        ' 
        ' btnTerapkan
        ' 
        btnTerapkan.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        btnTerapkan.BackColor = Color.FromArgb(0, 70, 132)
        btnTerapkan.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnTerapkan.ForeColor = Color.White
        btnTerapkan.Location = New Point(550, 14)
        btnTerapkan.Name = "btnTerapkan"
        btnTerapkan.Size = New Size(160, 36)
        btnTerapkan.TabIndex = 0
        btnTerapkan.Icon = IconKind.Save
        btnTerapkan.Text = "Perbarui Kelas"
        ' 
        ' FormPerbaruiKelasMahasiswa
        ' 
        AcceptButton = btnTerapkan
        AutoScaleDimensions = New SizeF(7F, 16F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        CancelButton = btnBatal
        ClientSize = New Size(760, 534)
        Controls.Add(gridMahasiswa)
        Controls.Add(pnlTombol)
        Controls.Add(pnlActions)
        Controls.Add(pnlFilter)
        Controls.Add(lblSubjudul)
        Controls.Add(lblJudul)
        Font = New Font("Arial", 9.75F)
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        MinimizeBox = False
        Name = "FormPerbaruiKelasMahasiswa"
        Padding = New Padding(24, 20, 24, 20)
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterParent
        Text = "Perbarui Kelas Mahasiswa - Pergantian Semester"
        pnlFilter.ResumeLayout(False)
        pnlFilter.PerformLayout()
        pnlActions.ResumeLayout(False)
        pnlActions.PerformLayout()
        CType(gridMahasiswa, ComponentModel.ISupportInitialize).EndInit()
        pnlTombol.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents lblJudul As Label
    Friend WithEvents lblSubjudul As Label
    Friend WithEvents pnlFilter As Panel
    Friend WithEvents lblProdi As Label
    Friend WithEvents cmbProdi As ComboBox
    Friend WithEvents lblKelasAsal As Label
    Friend WithEvents cmbKelasAsal As ComboBox
    Friend WithEvents lblKelasTujuan As Label
    Friend WithEvents cmbKelasTujuan As ComboBox
    Friend WithEvents pnlActions As Panel
    Friend WithEvents btnPilihSemua As RoundedButton
    Friend WithEvents btnBatalPilih As RoundedButton
    Friend WithEvents lblRingkasan As Label
    Friend WithEvents gridMahasiswa As DataGridView
    Friend WithEvents pnlTombol As Panel
    Friend WithEvents btnBatal As RoundedButton
    Friend WithEvents btnTerapkan As RoundedButton

End Class
