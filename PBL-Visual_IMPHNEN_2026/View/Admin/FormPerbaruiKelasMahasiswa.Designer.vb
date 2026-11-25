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
        pnlHeader = New Panel()
        pnlAccent = New Panel()
        lblJudul = New Label()
        lblSubjudul = New Label()
        btnClose = New Button()
        lineHeader = New Panel()
        pnlFooter = New Panel()
        lineFooter = New Panel()
        lblRingkasan = New Label()
        btnBatal = New RoundedButton()
        btnTerapkan = New RoundedButton()
        pnlBody = New Panel()
        cardFilter = New RoundedPanel()
        lblProdi = New Label()
        cmbProdi = New ComboBox()
        lblKelasAsal = New Label()
        cmbKelasAsal = New ComboBox()
        lblKelasTujuan = New Label()
        cmbKelasTujuan = New ComboBox()
        cardGrid = New RoundedPanel()
        pnlActions = New Panel()
        lblListTitle = New Label()
        btnPilihSemua = New RoundedButton()
        btnBatalPilih = New RoundedButton()
        gridMahasiswa = New DataGridView()
        pnlHeader.SuspendLayout()
        pnlFooter.SuspendLayout()
        pnlBody.SuspendLayout()
        cardFilter.SuspendLayout()
        cardGrid.SuspendLayout()
        pnlActions.SuspendLayout()
        CType(gridMahasiswa, ComponentModel.ISupportInitialize).BeginInit()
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
        pnlHeader.Size = New Size(798, 70)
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
        lblJudul.Size = New Size(390, 25)
        lblJudul.TabIndex = 1
        lblJudul.Text = "Perbarui Kelas Mahasiswa (Pergantian Semester)"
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
        lblSubjudul.Text = "Pindahkan mahasiswa dari kelas saat ini ke kelas baru secara massal untuk semester berikutnya."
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
        btnClose.Location = New Point(748, 17)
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
        lineHeader.Size = New Size(798, 1)
        lineHeader.TabIndex = 4
        '
        ' pnlFooter
        '
        pnlFooter.BackColor = Color.White
        pnlFooter.Controls.Add(btnTerapkan)
        pnlFooter.Controls.Add(btnBatal)
        pnlFooter.Controls.Add(lblRingkasan)
        pnlFooter.Controls.Add(lineFooter)
        pnlFooter.Dock = DockStyle.Bottom
        pnlFooter.Location = New Point(1, 513)
        pnlFooter.Name = "pnlFooter"
        pnlFooter.Size = New Size(798, 66)
        pnlFooter.TabIndex = 2
        '
        ' lineFooter
        '
        lineFooter.BackColor = Color.FromArgb(226, 232, 240)
        lineFooter.Dock = DockStyle.Top
        lineFooter.Location = New Point(0, 0)
        lineFooter.Name = "lineFooter"
        lineFooter.Size = New Size(798, 1)
        lineFooter.TabIndex = 0
        '
        ' lblRingkasan
        '
        lblRingkasan.AutoSize = True
        lblRingkasan.Font = New Font("Segoe UI", 8.75F, FontStyle.Bold)
        lblRingkasan.ForeColor = Color.FromArgb(71, 85, 105)
        lblRingkasan.Location = New Point(22, 24)
        lblRingkasan.Name = "lblRingkasan"
        lblRingkasan.Size = New Size(320, 16)
        lblRingkasan.TabIndex = 1
        lblRingkasan.Text = "Pilih mahasiswa yang akan dinaikkan kelasnya."
        '
        ' btnBatal
        '
        btnBatal.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnBatal.BackColor = Color.FromArgb(220, 53, 69)
        btnBatal.CornerRadius = 8
        btnBatal.DialogResult = DialogResult.Cancel
        btnBatal.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        btnBatal.ForeColor = Color.White
        btnBatal.Location = New Point(514, 15)
        btnBatal.Name = "btnBatal"
        btnBatal.ShowShadow = False
        btnBatal.Size = New Size(90, 38)
        btnBatal.TabIndex = 3
        btnBatal.Text = "Batal"
        '
        ' btnTerapkan
        '
        btnTerapkan.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnTerapkan.BackColor = Color.FromArgb(0, 70, 132)
        btnTerapkan.CornerRadius = 8
        btnTerapkan.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        btnTerapkan.ForeColor = Color.White
        btnTerapkan.Icon = IconKind.Check
        btnTerapkan.Location = New Point(616, 15)
        btnTerapkan.Name = "btnTerapkan"
        btnTerapkan.ShowShadow = False
        btnTerapkan.Size = New Size(160, 38)
        btnTerapkan.TabIndex = 2
        btnTerapkan.Text = "Perbarui Kelas"
        '
        ' pnlBody
        '
        pnlBody.BackColor = Color.FromArgb(244, 246, 250)
        pnlBody.Controls.Add(cardGrid)
        pnlBody.Controls.Add(cardFilter)
        pnlBody.Dock = DockStyle.Fill
        pnlBody.Location = New Point(1, 71)
        pnlBody.Name = "pnlBody"
        pnlBody.Padding = New Padding(20, 14, 20, 14)
        pnlBody.Size = New Size(798, 442)
        pnlBody.TabIndex = 1
        '
        ' cardFilter
        '
        cardFilter.BackColor = Color.White
        cardFilter.BorderColor = Color.FromArgb(226, 232, 240)
        cardFilter.BorderThickness = 1
        cardFilter.Controls.Add(cmbKelasTujuan)
        cardFilter.Controls.Add(lblKelasTujuan)
        cardFilter.Controls.Add(cmbKelasAsal)
        cardFilter.Controls.Add(lblKelasAsal)
        cardFilter.Controls.Add(cmbProdi)
        cardFilter.Controls.Add(lblProdi)
        cardFilter.CornerRadius = 12
        cardFilter.Dock = DockStyle.Top
        cardFilter.Location = New Point(20, 14)
        cardFilter.Name = "cardFilter"
        cardFilter.ShowShadow = False
        cardFilter.Size = New Size(758, 80)
        cardFilter.TabIndex = 0
        '
        ' lblProdi
        '
        lblProdi.AutoSize = True
        lblProdi.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        lblProdi.ForeColor = Color.FromArgb(0, 70, 132)
        lblProdi.Location = New Point(18, 14)
        lblProdi.Name = "lblProdi"
        lblProdi.Size = New Size(98, 15)
        lblProdi.TabIndex = 0
        lblProdi.Text = "Program Studi"
        '
        ' cmbProdi
        '
        cmbProdi.DropDownStyle = ComboBoxStyle.DropDownList
        cmbProdi.Font = New Font("Segoe UI", 9.5F)
        cmbProdi.FormattingEnabled = True
        cmbProdi.Location = New Point(18, 34)
        cmbProdi.Name = "cmbProdi"
        cmbProdi.Size = New Size(236, 24)
        cmbProdi.TabIndex = 1
        '
        ' lblKelasAsal
        '
        lblKelasAsal.AutoSize = True
        lblKelasAsal.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        lblKelasAsal.ForeColor = Color.FromArgb(0, 70, 132)
        lblKelasAsal.Location = New Point(272, 14)
        lblKelasAsal.Name = "lblKelasAsal"
        lblKelasAsal.Size = New Size(130, 15)
        lblKelasAsal.TabIndex = 2
        lblKelasAsal.Text = "Kelas Asal (Saat Ini) *"
        '
        ' cmbKelasAsal
        '
        cmbKelasAsal.DropDownStyle = ComboBoxStyle.DropDownList
        cmbKelasAsal.Font = New Font("Segoe UI", 9.5F)
        cmbKelasAsal.FormattingEnabled = True
        cmbKelasAsal.Location = New Point(272, 34)
        cmbKelasAsal.Name = "cmbKelasAsal"
        cmbKelasAsal.Size = New Size(224, 24)
        cmbKelasAsal.TabIndex = 3
        '
        ' lblKelasTujuan
        '
        lblKelasTujuan.AutoSize = True
        lblKelasTujuan.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        lblKelasTujuan.ForeColor = Color.FromArgb(5, 150, 105)
        lblKelasTujuan.Location = New Point(514, 14)
        lblKelasTujuan.Name = "lblKelasTujuan"
        lblKelasTujuan.Size = New Size(140, 15)
        lblKelasTujuan.TabIndex = 4
        lblKelasTujuan.Text = "Kelas Semester Baru *"
        '
        ' cmbKelasTujuan
        '
        cmbKelasTujuan.DropDownStyle = ComboBoxStyle.DropDownList
        cmbKelasTujuan.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        cmbKelasTujuan.FormattingEnabled = True
        cmbKelasTujuan.Location = New Point(514, 34)
        cmbKelasTujuan.Name = "cmbKelasTujuan"
        cmbKelasTujuan.Size = New Size(226, 24)
        cmbKelasTujuan.TabIndex = 5
        '
        ' cardGrid
        '
        cardGrid.BackColor = Color.White
        cardGrid.BorderColor = Color.FromArgb(226, 232, 240)
        cardGrid.BorderThickness = 1
        cardGrid.Controls.Add(gridMahasiswa)
        cardGrid.Controls.Add(pnlActions)
        cardGrid.CornerRadius = 12
        cardGrid.Dock = DockStyle.Fill
        cardGrid.Location = New Point(20, 106)
        cardGrid.Name = "cardGrid"
        cardGrid.Padding = New Padding(16, 12, 16, 14)
        cardGrid.ShowShadow = False
        cardGrid.Size = New Size(758, 322)
        cardGrid.TabIndex = 1
        '
        ' pnlActions
        '
        pnlActions.BackColor = Color.White
        pnlActions.Controls.Add(btnBatalPilih)
        pnlActions.Controls.Add(btnPilihSemua)
        pnlActions.Controls.Add(lblListTitle)
        pnlActions.Dock = DockStyle.Top
        pnlActions.Location = New Point(16, 12)
        pnlActions.Name = "pnlActions"
        pnlActions.Size = New Size(726, 40)
        pnlActions.TabIndex = 0
        '
        ' lblListTitle
        '
        lblListTitle.AutoSize = True
        lblListTitle.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        lblListTitle.ForeColor = Color.FromArgb(0, 43, 80)
        lblListTitle.Location = New Point(2, 9)
        lblListTitle.Name = "lblListTitle"
        lblListTitle.Size = New Size(220, 17)
        lblListTitle.TabIndex = 0
        lblListTitle.Text = "Daftar Mahasiswa di Kelas Asal"
        '
        ' btnPilihSemua
        '
        btnPilihSemua.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnPilihSemua.BackColor = Color.FromArgb(238, 245, 255)
        btnPilihSemua.BorderColor = Color.FromArgb(186, 215, 242)
        btnPilihSemua.BorderThickness = 1
        btnPilihSemua.CornerRadius = 7
        btnPilihSemua.Font = New Font("Segoe UI", 8.25F, FontStyle.Bold)
        btnPilihSemua.ForeColor = Color.FromArgb(0, 70, 132)
        btnPilihSemua.Icon = IconKind.Check
        btnPilihSemua.Location = New Point(504, 2)
        btnPilihSemua.Name = "btnPilihSemua"
        btnPilihSemua.ShowShadow = False
        btnPilihSemua.Size = New Size(106, 30)
        btnPilihSemua.TabIndex = 1
        btnPilihSemua.Text = "Pilih Semua"
        '
        ' btnBatalPilih
        '
        btnBatalPilih.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnBatalPilih.BackColor = Color.White
        btnBatalPilih.BorderColor = Color.FromArgb(203, 213, 225)
        btnBatalPilih.BorderThickness = 1
        btnBatalPilih.CornerRadius = 7
        btnBatalPilih.Font = New Font("Segoe UI", 8.25F, FontStyle.Bold)
        btnBatalPilih.ForeColor = Color.FromArgb(71, 85, 105)
        btnBatalPilih.Location = New Point(618, 2)
        btnBatalPilih.Name = "btnBatalPilih"
        btnBatalPilih.ShowShadow = False
        btnBatalPilih.Size = New Size(106, 30)
        btnBatalPilih.TabIndex = 2
        btnBatalPilih.Text = "Batal Pilih"
        '
        ' gridMahasiswa
        '
        gridMahasiswa.Dock = DockStyle.Fill
        gridMahasiswa.Location = New Point(16, 52)
        gridMahasiswa.Name = "gridMahasiswa"
        gridMahasiswa.Size = New Size(726, 256)
        gridMahasiswa.TabIndex = 1
        '
        ' FormPerbaruiKelasMahasiswa
        '
        AcceptButton = btnTerapkan
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(244, 246, 250)
        CancelButton = btnBatal
        ClientSize = New Size(800, 580)
        Controls.Add(pnlBody)
        Controls.Add(pnlFooter)
        Controls.Add(pnlHeader)
        Font = New Font("Segoe UI", 9.25F)
        FormBorderStyle = FormBorderStyle.None
        MaximizeBox = False
        MinimizeBox = False
        Name = "FormPerbaruiKelasMahasiswa"
        Padding = New Padding(1)
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterParent
        Text = "Perbarui Kelas Mahasiswa"
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        pnlFooter.ResumeLayout(False)
        pnlFooter.PerformLayout()
        pnlBody.ResumeLayout(False)
        cardFilter.ResumeLayout(False)
        cardFilter.PerformLayout()
        cardGrid.ResumeLayout(False)
        pnlActions.ResumeLayout(False)
        pnlActions.PerformLayout()
        CType(gridMahasiswa, ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents lblRingkasan As Label
    Friend WithEvents btnBatal As RoundedButton
    Friend WithEvents btnTerapkan As RoundedButton
    Friend WithEvents pnlBody As Panel
    Friend WithEvents cardFilter As RoundedPanel
    Friend WithEvents lblProdi As Label
    Friend WithEvents cmbProdi As ComboBox
    Friend WithEvents lblKelasAsal As Label
    Friend WithEvents cmbKelasAsal As ComboBox
    Friend WithEvents lblKelasTujuan As Label
    Friend WithEvents cmbKelasTujuan As ComboBox
    Friend WithEvents cardGrid As RoundedPanel
    Friend WithEvents pnlActions As Panel
    Friend WithEvents lblListTitle As Label
    Friend WithEvents btnPilihSemua As RoundedButton
    Friend WithEvents btnBatalPilih As RoundedButton
    Friend WithEvents gridMahasiswa As DataGridView

End Class
