<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormDetailHasilEdomDosen
    Inherits Form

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
        lblDosenInfo = New Label()
        lblSubtitle = New Label()
        lblTitle = New Label()
        tblStats = New TableLayoutPanel()
        cardStat1 = New RoundedPanel()
        lblStatVal1 = New Label()
        lblStatLbl1 = New Label()
        cardStat2 = New RoundedPanel()
        lblStatVal2 = New Label()
        lblStatLbl2 = New Label()
        cardStat3 = New RoundedPanel()
        lblStatVal3 = New Label()
        lblStatLbl3 = New Label()
        cardStat4 = New RoundedPanel()
        lblStatVal4 = New Label()
        lblStatLbl4 = New Label()
        cardKompetensi = New RoundedPanel()
        hdrKompetensi = New SectionHeader()
        tblKompetensiBars = New TableLayoutPanel()
        barPedagogik = New CompetencyRatingBar()
        barProfesional = New CompetencyRatingBar()
        barKepribadian = New CompetencyRatingBar()
        barSosial = New CompetencyRatingBar()
        cardContent = New RoundedPanel()
        tabDetail = New TabControl()
        tabPengampuan = New TabPage()
        gridPengampuan = New DataGridView()
        tabKomentar = New TabPage()
        pnlKomentar = New Panel()
        pnlFooter = New Panel()
        btnTutup = New RoundedButton()
        btnEkspor = New RoundedButton()
        lblInfoGrid = New Label()
        pnlHeader.SuspendLayout()
        tblStats.SuspendLayout()
        cardStat1.SuspendLayout()
        cardStat2.SuspendLayout()
        cardStat3.SuspendLayout()
        cardStat4.SuspendLayout()
        cardKompetensi.SuspendLayout()
        tblKompetensiBars.SuspendLayout()
        cardContent.SuspendLayout()
        tabDetail.SuspendLayout()
        tabPengampuan.SuspendLayout()
        CType(gridPengampuan, ComponentModel.ISupportInitialize).BeginInit()
        tabKomentar.SuspendLayout()
        pnlFooter.SuspendLayout()
        SuspendLayout()
        ' 
        ' pnlHeader
        ' 
        pnlHeader.BackColor = Color.FromArgb(0, 70, 132)
        pnlHeader.Controls.Add(lblDosenInfo)
        pnlHeader.Controls.Add(lblSubtitle)
        pnlHeader.Controls.Add(lblTitle)
        pnlHeader.Dock = DockStyle.Top
        pnlHeader.Location = New Point(0, 0)
        pnlHeader.Name = "pnlHeader"
        pnlHeader.Padding = New Padding(24, 14, 24, 14)
        pnlHeader.Size = New Size(1100, 92)
        pnlHeader.TabIndex = 0
        ' 
        ' lblDosenInfo
        ' 
        lblDosenInfo.AutoSize = True
        lblDosenInfo.Font = New Font("Arial", 9.5F, FontStyle.Bold)
        lblDosenInfo.ForeColor = Color.FromArgb(254, 218, 106)
        lblDosenInfo.Location = New Point(24, 62)
        lblDosenInfo.Name = "lblDosenInfo"
        lblDosenInfo.Size = New Size(244, 16)
        lblDosenInfo.TabIndex = 2
        lblDosenInfo.Text = "Nama Dosen • NIP: - • Jurusan: -"
        ' 
        ' lblSubtitle
        ' 
        lblSubtitle.AutoSize = True
        lblSubtitle.Font = New Font("Arial", 9F)
        lblSubtitle.ForeColor = Color.FromArgb(210, 230, 250)
        lblSubtitle.Location = New Point(24, 40)
        lblSubtitle.Name = "lblSubtitle"
        lblSubtitle.Size = New Size(428, 15)
        lblSubtitle.TabIndex = 1
        lblSubtitle.Text = "Rekapitulasi evaluasi mahasiswa, kompetensi mengajar, dan umpan balik tertulis"
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Font = New Font("Arial", 14F, FontStyle.Bold)
        lblTitle.ForeColor = Color.White
        lblTitle.Location = New Point(24, 12)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(328, 22)
        lblTitle.TabIndex = 0
        lblTitle.Text = "Detail Hasil Evaluasi Dosen (EDOM)"
        ' 
        ' tblStats
        ' 
        tblStats.ColumnCount = 4
        tblStats.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25F))
        tblStats.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25F))
        tblStats.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25F))
        tblStats.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25F))
        tblStats.Controls.Add(cardStat1, 0, 0)
        tblStats.Controls.Add(cardStat2, 1, 0)
        tblStats.Controls.Add(cardStat3, 2, 0)
        tblStats.Controls.Add(cardStat4, 3, 0)
        tblStats.Dock = DockStyle.Top
        tblStats.Location = New Point(0, 92)
        tblStats.Name = "tblStats"
        tblStats.Padding = New Padding(20, 10, 20, 8)
        tblStats.RowCount = 1
        tblStats.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tblStats.Size = New Size(1100, 88)
        tblStats.TabIndex = 1
        ' 
        ' cardStat1
        ' 
        cardStat1.BackColor = Color.White
        cardStat1.BorderColor = Color.FromArgb(226, 232, 240)
        cardStat1.BorderThickness = 1
        cardStat1.Controls.Add(lblStatVal1)
        cardStat1.Controls.Add(lblStatLbl1)
        cardStat1.CornerRadius = 8
        cardStat1.Dock = DockStyle.Fill
        cardStat1.Location = New Point(23, 13)
        cardStat1.Name = "cardStat1"
        cardStat1.Padding = New Padding(12, 8, 12, 8)
        cardStat1.Size = New Size(259, 64)
        cardStat1.TabIndex = 0
        ' 
        ' lblStatVal1
        ' 
        lblStatVal1.Dock = DockStyle.Fill
        lblStatVal1.Font = New Font("Arial", 12.5F, FontStyle.Bold)
        lblStatVal1.ForeColor = Color.FromArgb(0, 70, 132)
        lblStatVal1.Location = New Point(12, 24)
        lblStatVal1.Name = "lblStatVal1"
        lblStatVal1.Size = New Size(235, 32)
        lblStatVal1.TabIndex = 1
        lblStatVal1.Text = "0 Pengampuan"
        lblStatVal1.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblStatLbl1
        ' 
        lblStatLbl1.Dock = DockStyle.Top
        lblStatLbl1.Font = New Font("Arial", 8F, FontStyle.Bold)
        lblStatLbl1.ForeColor = Color.FromArgb(100, 116, 139)
        lblStatLbl1.Location = New Point(12, 8)
        lblStatLbl1.Name = "lblStatLbl1"
        lblStatLbl1.Size = New Size(235, 16)
        lblStatLbl1.TabIndex = 0
        lblStatLbl1.Text = "TOTAL PENGAMPUAN"
        ' 
        ' cardStat2
        ' 
        cardStat2.BackColor = Color.White
        cardStat2.BorderColor = Color.FromArgb(226, 232, 240)
        cardStat2.BorderThickness = 1
        cardStat2.Controls.Add(lblStatVal2)
        cardStat2.Controls.Add(lblStatLbl2)
        cardStat2.CornerRadius = 8
        cardStat2.Dock = DockStyle.Fill
        cardStat2.Location = New Point(288, 13)
        cardStat2.Name = "cardStat2"
        cardStat2.Padding = New Padding(12, 8, 12, 8)
        cardStat2.Size = New Size(259, 64)
        cardStat2.TabIndex = 1
        ' 
        ' lblStatVal2
        ' 
        lblStatVal2.Dock = DockStyle.Fill
        lblStatVal2.Font = New Font("Arial", 12.5F, FontStyle.Bold)
        lblStatVal2.ForeColor = Color.FromArgb(21, 128, 61)
        lblStatVal2.Location = New Point(12, 24)
        lblStatVal2.Name = "lblStatVal2"
        lblStatVal2.Size = New Size(235, 32)
        lblStatVal2.TabIndex = 1
        lblStatVal2.Text = "0 Mahasiswa"
        lblStatVal2.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblStatLbl2
        ' 
        lblStatLbl2.Dock = DockStyle.Top
        lblStatLbl2.Font = New Font("Arial", 8F, FontStyle.Bold)
        lblStatLbl2.ForeColor = Color.FromArgb(100, 116, 139)
        lblStatLbl2.Location = New Point(12, 8)
        lblStatLbl2.Name = "lblStatLbl2"
        lblStatLbl2.Size = New Size(235, 16)
        lblStatLbl2.TabIndex = 0
        lblStatLbl2.Text = "TOTAL RESPONDEN"
        ' 
        ' cardStat3
        ' 
        cardStat3.BackColor = Color.White
        cardStat3.BorderColor = Color.FromArgb(226, 232, 240)
        cardStat3.BorderThickness = 1
        cardStat3.Controls.Add(lblStatVal3)
        cardStat3.Controls.Add(lblStatLbl3)
        cardStat3.CornerRadius = 8
        cardStat3.Dock = DockStyle.Fill
        cardStat3.Location = New Point(553, 13)
        cardStat3.Name = "cardStat3"
        cardStat3.Padding = New Padding(12, 8, 12, 8)
        cardStat3.Size = New Size(259, 64)
        cardStat3.TabIndex = 2
        ' 
        ' lblStatVal3
        ' 
        lblStatVal3.Dock = DockStyle.Fill
        lblStatVal3.Font = New Font("Arial", 12.5F, FontStyle.Bold)
        lblStatVal3.ForeColor = Color.FromArgb(0, 70, 132)
        lblStatVal3.Location = New Point(12, 24)
        lblStatVal3.Name = "lblStatVal3"
        lblStatVal3.Size = New Size(235, 32)
        lblStatVal3.TabIndex = 1
        lblStatVal3.Text = "- / 5.00"
        lblStatVal3.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblStatLbl3
        ' 
        lblStatLbl3.Dock = DockStyle.Top
        lblStatLbl3.Font = New Font("Arial", 8F, FontStyle.Bold)
        lblStatLbl3.ForeColor = Color.FromArgb(100, 116, 139)
        lblStatLbl3.Location = New Point(12, 8)
        lblStatLbl3.Name = "lblStatLbl3"
        lblStatLbl3.Size = New Size(235, 16)
        lblStatLbl3.TabIndex = 0
        lblStatLbl3.Text = "RATA-RATA SKOR TOTAL"
        ' 
        ' cardStat4
        ' 
        cardStat4.BackColor = Color.White
        cardStat4.BorderColor = Color.FromArgb(226, 232, 240)
        cardStat4.BorderThickness = 1
        cardStat4.Controls.Add(lblStatVal4)
        cardStat4.Controls.Add(lblStatLbl4)
        cardStat4.CornerRadius = 8
        cardStat4.Dock = DockStyle.Fill
        cardStat4.Location = New Point(818, 13)
        cardStat4.Name = "cardStat4"
        cardStat4.Padding = New Padding(12, 8, 12, 8)
        cardStat4.Size = New Size(259, 64)
        cardStat4.TabIndex = 3
        ' 
        ' lblStatVal4
        ' 
        lblStatVal4.Dock = DockStyle.Fill
        lblStatVal4.Font = New Font("Arial", 12.5F, FontStyle.Bold)
        lblStatVal4.ForeColor = Color.FromArgb(21, 128, 61)
        lblStatVal4.Location = New Point(12, 24)
        lblStatVal4.Name = "lblStatVal4"
        lblStatVal4.Size = New Size(235, 32)
        lblStatVal4.TabIndex = 1
        lblStatVal4.Text = "Belum Ada Nilai"
        lblStatVal4.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblStatLbl4
        ' 
        lblStatLbl4.Dock = DockStyle.Top
        lblStatLbl4.Font = New Font("Arial", 8F, FontStyle.Bold)
        lblStatLbl4.ForeColor = Color.FromArgb(100, 116, 139)
        lblStatLbl4.Location = New Point(12, 8)
        lblStatLbl4.Name = "lblStatLbl4"
        lblStatLbl4.Size = New Size(235, 16)
        lblStatLbl4.TabIndex = 0
        lblStatLbl4.Text = "PREDIKAT UMUM"
        ' 
        ' cardKompetensi
        ' 
        cardKompetensi.BackColor = Color.White
        cardKompetensi.BorderColor = Color.FromArgb(226, 232, 240)
        cardKompetensi.BorderThickness = 1
        cardKompetensi.Controls.Add(tblKompetensiBars)
        cardKompetensi.Controls.Add(hdrKompetensi)
        cardKompetensi.CornerRadius = 8
        cardKompetensi.Dock = DockStyle.Top
        cardKompetensi.Location = New Point(0, 180)
        cardKompetensi.Margin = New Padding(20, 0, 20, 8)
        cardKompetensi.Name = "cardKompetensi"
        cardKompetensi.Padding = New Padding(16, 10, 16, 12)
        cardKompetensi.Size = New Size(1100, 94)
        cardKompetensi.TabIndex = 2
        ' 
        ' hdrKompetensi
        ' 
        hdrKompetensi.Dock = DockStyle.Top
        hdrKompetensi.Location = New Point(16, 10)
        hdrKompetensi.Name = "hdrKompetensi"
        hdrKompetensi.SideText = ""
        hdrKompetensi.Size = New Size(1068, 24)
        hdrKompetensi.TabIndex = 0
        hdrKompetensi.Title = "Rata-Rata Penilaian 4 Kompetensi Pengajaran"
        ' 
        ' tblKompetensiBars
        ' 
        tblKompetensiBars.ColumnCount = 4
        tblKompetensiBars.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25F))
        tblKompetensiBars.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25F))
        tblKompetensiBars.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25F))
        tblKompetensiBars.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25F))
        tblKompetensiBars.Controls.Add(barPedagogik, 0, 0)
        tblKompetensiBars.Controls.Add(barProfesional, 1, 0)
        tblKompetensiBars.Controls.Add(barKepribadian, 2, 0)
        tblKompetensiBars.Controls.Add(barSosial, 3, 0)
        tblKompetensiBars.Dock = DockStyle.Fill
        tblKompetensiBars.Location = New Point(16, 34)
        tblKompetensiBars.Name = "tblKompetensiBars"
        tblKompetensiBars.RowCount = 1
        tblKompetensiBars.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tblKompetensiBars.Size = New Size(1068, 48)
        tblKompetensiBars.TabIndex = 1
        ' 
        ' barPedagogik
        ' 
        barPedagogik.Dock = DockStyle.Fill
        barPedagogik.Location = New Point(0, 0)
        barPedagogik.Margin = New Padding(0, 0, 12, 0)
        barPedagogik.Name = "barPedagogik"
        barPedagogik.Score = 0R
        barPedagogik.Size = New Size(255, 48)
        barPedagogik.TabIndex = 0
        barPedagogik.Title = "1. Pedagogik"
        ' 
        ' barProfesional
        ' 
        barProfesional.Dock = DockStyle.Fill
        barProfesional.Location = New Point(267, 0)
        barProfesional.Margin = New Padding(0, 0, 12, 0)
        barProfesional.Name = "barProfesional"
        barProfesional.Score = 0R
        barProfesional.Size = New Size(255, 48)
        barProfesional.TabIndex = 1
        barProfesional.Title = "2. Profesional"
        ' 
        ' barKepribadian
        ' 
        barKepribadian.Dock = DockStyle.Fill
        barKepribadian.Location = New Point(534, 0)
        barKepribadian.Margin = New Padding(0, 0, 12, 0)
        barKepribadian.Name = "barKepribadian"
        barKepribadian.Score = 0R
        barKepribadian.Size = New Size(255, 48)
        barKepribadian.TabIndex = 2
        barKepribadian.Title = "3. Kepribadian"
        ' 
        ' barSosial
        ' 
        barSosial.Dock = DockStyle.Fill
        barSosial.Location = New Point(801, 0)
        barSosial.Margin = New Padding(0)
        barSosial.Name = "barSosial"
        barSosial.Score = 0R
        barSosial.Size = New Size(267, 48)
        barSosial.TabIndex = 3
        barSosial.Title = "4. Sosial"
        ' 
        ' cardContent
        ' 
        cardContent.BackColor = Color.White
        cardContent.BorderColor = Color.FromArgb(226, 232, 240)
        cardContent.BorderThickness = 1
        cardContent.Controls.Add(tabDetail)
        cardContent.CornerRadius = 8
        cardContent.Dock = DockStyle.Fill
        cardContent.Location = New Point(0, 274)
        cardContent.Margin = New Padding(20, 8, 20, 0)
        cardContent.Name = "cardContent"
        cardContent.Padding = New Padding(12)
        cardContent.Size = New Size(1100, 376)
        cardContent.TabIndex = 3
        ' 
        ' tabDetail
        ' 
        tabDetail.Controls.Add(tabPengampuan)
        tabDetail.Controls.Add(tabKomentar)
        tabDetail.Dock = DockStyle.Fill
        tabDetail.Font = New Font("Arial", 9.5F, FontStyle.Bold)
        tabDetail.Location = New Point(12, 12)
        tabDetail.Name = "tabDetail"
        tabDetail.SelectedIndex = 0
        tabDetail.Size = New Size(1076, 352)
        tabDetail.TabIndex = 0
        ' 
        ' tabPengampuan
        ' 
        tabPengampuan.BackColor = Color.White
        tabPengampuan.Controls.Add(gridPengampuan)
        tabPengampuan.Location = New Point(4, 25)
        tabPengampuan.Name = "tabPengampuan"
        tabPengampuan.Padding = New Padding(8)
        tabPengampuan.Size = New Size(1068, 323)
        tabPengampuan.TabIndex = 0
        tabPengampuan.Text = " Rekap Mata Kuliah & Kelas "
        ' 
        ' gridPengampuan
        ' 
        gridPengampuan.Dock = DockStyle.Fill
        gridPengampuan.Location = New Point(8, 8)
        gridPengampuan.Name = "gridPengampuan"
        gridPengampuan.Size = New Size(1052, 307)
        gridPengampuan.TabIndex = 0
        ' 
        ' tabKomentar
        ' 
        tabKomentar.BackColor = Color.FromArgb(248, 250, 252)
        tabKomentar.Controls.Add(pnlKomentar)
        tabKomentar.Location = New Point(4, 25)
        tabKomentar.Name = "tabKomentar"
        tabKomentar.Padding = New Padding(12)
        tabKomentar.Size = New Size(1068, 323)
        tabKomentar.TabIndex = 1
        tabKomentar.Text = " Masukan & Ulasan Mahasiswa "
        ' 
        ' pnlKomentar
        ' 
        pnlKomentar.AutoScroll = True
        pnlKomentar.Dock = DockStyle.Fill
        pnlKomentar.Location = New Point(12, 12)
        pnlKomentar.Name = "pnlKomentar"
        pnlKomentar.Size = New Size(1044, 299)
        pnlKomentar.TabIndex = 0
        ' 
        ' pnlFooter
        ' 
        pnlFooter.BackColor = Color.FromArgb(248, 250, 252)
        pnlFooter.Controls.Add(lblInfoGrid)
        pnlFooter.Controls.Add(btnEkspor)
        pnlFooter.Controls.Add(btnTutup)
        pnlFooter.Dock = DockStyle.Bottom
        pnlFooter.Location = New Point(0, 650)
        pnlFooter.Name = "pnlFooter"
        pnlFooter.Padding = New Padding(20, 10, 20, 10)
        pnlFooter.Size = New Size(1100, 56)
        pnlFooter.TabIndex = 4
        ' 
        ' btnTutup
        ' 
        btnTutup.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnTutup.BackColor = Color.FromArgb(96, 106, 119)
        btnTutup.Font = New Font("Arial", 9F, FontStyle.Bold)
        btnTutup.ForeColor = Color.White
        btnTutup.Icon = IconKind.Cancel
        btnTutup.Location = New Point(976, 10)
        btnTutup.Name = "btnTutup"
        btnTutup.Size = New Size(104, 34)
        btnTutup.TabIndex = 1
        btnTutup.Text = "Tutup"
        ' 
        ' btnEkspor
        ' 
        btnEkspor.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnEkspor.BackColor = Color.FromArgb(21, 128, 61)
        btnEkspor.Font = New Font("Arial", 9F, FontStyle.Bold)
        btnEkspor.ForeColor = Color.White
        btnEkspor.Icon = IconKind.Export
        btnEkspor.Location = New Point(830, 10)
        btnEkspor.Name = "btnEkspor"
        btnEkspor.Size = New Size(136, 34)
        btnEkspor.TabIndex = 0
        btnEkspor.Text = "Ekspor CSV"
        ' 
        ' lblInfoGrid
        ' 
        lblInfoGrid.AutoSize = True
        lblInfoGrid.Font = New Font("Arial", 8.75F, FontStyle.Italic)
        lblInfoGrid.ForeColor = Color.FromArgb(100, 116, 139)
        lblInfoGrid.Location = New Point(20, 20)
        lblInfoGrid.Name = "lblInfoGrid"
        lblInfoGrid.Size = New Size(328, 15)
        lblInfoGrid.TabIndex = 2
        lblInfoGrid.Text = "Klik kolom header untuk mengurutkan (sorting) data rincian."
        ' 
        ' FormDetailHasilEdomDosen
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(241, 245, 249)
        ClientSize = New Size(1100, 706)
        Controls.Add(cardContent)
        Controls.Add(cardKompetensi)
        Controls.Add(tblStats)
        Controls.Add(pnlHeader)
        Controls.Add(pnlFooter)
        Font = New Font("Arial", 9F)
        MinimizeBox = False
        MinimumSize = New Size(950, 640)
        Name = "FormDetailHasilEdomDosen"
        ShowIcon = False
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterParent
        Text = "Rincian Hasil EDOM Dosen"
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        tblStats.ResumeLayout(False)
        cardStat1.ResumeLayout(False)
        cardStat2.ResumeLayout(False)
        cardStat3.ResumeLayout(False)
        cardStat4.ResumeLayout(False)
        cardKompetensi.ResumeLayout(False)
        tblKompetensiBars.ResumeLayout(False)
        cardContent.ResumeLayout(False)
        tabDetail.ResumeLayout(False)
        tabPengampuan.ResumeLayout(False)
        CType(gridPengampuan, ComponentModel.ISupportInitialize).EndInit()
        tabKomentar.ResumeLayout(False)
        pnlFooter.ResumeLayout(False)
        pnlFooter.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblTitle As Label
    Friend WithEvents lblSubtitle As Label
    Friend WithEvents lblDosenInfo As Label
    Friend WithEvents tblStats As TableLayoutPanel
    Friend WithEvents cardStat1 As RoundedPanel
    Friend WithEvents lblStatVal1 As Label
    Friend WithEvents lblStatLbl1 As Label
    Friend WithEvents cardStat2 As RoundedPanel
    Friend WithEvents lblStatVal2 As Label
    Friend WithEvents lblStatLbl2 As Label
    Friend WithEvents cardStat3 As RoundedPanel
    Friend WithEvents lblStatVal3 As Label
    Friend WithEvents lblStatLbl3 As Label
    Friend WithEvents cardStat4 As RoundedPanel
    Friend WithEvents lblStatVal4 As Label
    Friend WithEvents lblStatLbl4 As Label
    Friend WithEvents cardKompetensi As RoundedPanel
    Friend WithEvents hdrKompetensi As SectionHeader
    Friend WithEvents tblKompetensiBars As TableLayoutPanel
    Friend WithEvents barPedagogik As CompetencyRatingBar
    Friend WithEvents barProfesional As CompetencyRatingBar
    Friend WithEvents barKepribadian As CompetencyRatingBar
    Friend WithEvents barSosial As CompetencyRatingBar
    Friend WithEvents cardContent As RoundedPanel
    Friend WithEvents tabDetail As TabControl
    Friend WithEvents tabPengampuan As TabPage
    Friend WithEvents gridPengampuan As DataGridView
    Friend WithEvents tabKomentar As TabPage
    Friend WithEvents pnlKomentar As Panel
    Friend WithEvents pnlFooter As Panel
    Friend WithEvents btnEkspor As RoundedButton
    Friend WithEvents btnTutup As RoundedButton
    Friend WithEvents lblInfoGrid As Label

End Class
