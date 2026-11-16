<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class HasilEdomDosenPage
    Inherits BasePage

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
        tblMain = New TableLayoutPanel()
        cardFilter = New RoundedPanel()
        pnlFilterControls = New Panel()
        btnEkspor = New RoundedButton()
        btnRefresh = New RoundedButton()
        cmbPengampuan = New ComboBox()
        lblFilterPengampuan = New Label()
        tblStats = New TableLayoutPanel()
        statResponden = New StatCard()
        statSkorRataRata = New StatCard()
        statPredikat = New StatCard()
        cardKompetensi = New RoundedPanel()
        hdrKompetensi = New SectionHeader()
        tblKompetensiBars = New TableLayoutPanel()
        barPedagogik = New CompetencyRatingBar()
        barProfesional = New CompetencyRatingBar()
        barKepribadian = New CompetencyRatingBar()
        barSosial = New CompetencyRatingBar()
        cardContent = New RoundedPanel()
        tabHasil = New TabControl()
        tabButir = New TabPage()
        gridHasil = New DataGridView()
        tabKomentar = New TabPage()
        pnlKomentar = New Panel()
        tblMain.SuspendLayout()
        cardFilter.SuspendLayout()
        pnlFilterControls.SuspendLayout()
        tblStats.SuspendLayout()
        cardKompetensi.SuspendLayout()
        tblKompetensiBars.SuspendLayout()
        cardContent.SuspendLayout()
        tabHasil.SuspendLayout()
        tabButir.SuspendLayout()
        CType(gridHasil, ComponentModel.ISupportInitialize).BeginInit()
        tabKomentar.SuspendLayout()
        SuspendLayout()
        ' 
        ' tblMain
        ' 
        tblMain.ColumnCount = 1
        tblMain.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tblMain.Controls.Add(cardFilter, 0, 0)
        tblMain.Controls.Add(tblStats, 0, 1)
        tblMain.Controls.Add(cardKompetensi, 0, 2)
        tblMain.Controls.Add(cardContent, 0, 3)
        tblMain.Dock = DockStyle.Fill
        tblMain.Location = New Point(28, 20)
        tblMain.Name = "tblMain"
        tblMain.RowCount = 4
        tblMain.RowStyles.Add(New RowStyle(SizeType.Absolute, 70F))
        tblMain.RowStyles.Add(New RowStyle(SizeType.Absolute, 114F))
        tblMain.RowStyles.Add(New RowStyle(SizeType.Absolute, 92F))
        tblMain.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tblMain.Size = New Size(1470, 607)
        tblMain.TabIndex = 0
        ' 
        ' cardFilter
        ' 
        cardFilter.Controls.Add(pnlFilterControls)
        cardFilter.Dock = DockStyle.Fill
        cardFilter.Location = New Point(0, 0)
        cardFilter.Margin = New Padding(0, 0, 0, 10)
        cardFilter.Name = "cardFilter"
        cardFilter.Padding = New Padding(20, 14, 20, 14)
        cardFilter.Size = New Size(1470, 60)
        cardFilter.TabIndex = 0
        ' 
        ' pnlFilterControls
        ' 
        pnlFilterControls.Controls.Add(btnEkspor)
        pnlFilterControls.Controls.Add(btnRefresh)
        pnlFilterControls.Controls.Add(cmbPengampuan)
        pnlFilterControls.Controls.Add(lblFilterPengampuan)
        pnlFilterControls.Dock = DockStyle.Fill
        pnlFilterControls.Location = New Point(20, 14)
        pnlFilterControls.Name = "pnlFilterControls"
        pnlFilterControls.Size = New Size(1430, 32)
        pnlFilterControls.TabIndex = 0
        ' 
        ' btnEkspor
        ' 
        btnEkspor.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnEkspor.BackColor = Color.FromArgb(21, 128, 61)
        btnEkspor.Font = New Font("Arial", 9F, FontStyle.Bold)
        btnEkspor.ForeColor = Color.White
        btnEkspor.Icon = IconKind.Export
        btnEkspor.Location = New Point(1200, 1)
        btnEkspor.Name = "btnEkspor"
        btnEkspor.Size = New Size(114, 30)
        btnEkspor.TabIndex = 3
        btnEkspor.Text = "Ekspor CSV"
        btnEkspor.UseVisualStyleBackColor = False
        ' 
        ' btnRefresh
        ' 
        btnRefresh.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnRefresh.BackColor = Color.FromArgb(96, 106, 119)
        btnRefresh.Font = New Font("Arial", 9F, FontStyle.Bold)
        btnRefresh.ForeColor = Color.White
        btnRefresh.Icon = IconKind.Refresh
        btnRefresh.Location = New Point(1322, 1)
        btnRefresh.Name = "btnRefresh"
        btnRefresh.Size = New Size(108, 30)
        btnRefresh.TabIndex = 2
        btnRefresh.Text = "Segarkan"
        btnRefresh.UseVisualStyleBackColor = False
        ' 
        ' cmbPengampuan
        ' 
        cmbPengampuan.DropDownStyle = ComboBoxStyle.DropDownList
        cmbPengampuan.Font = New Font("Arial", 9.75F)
        cmbPengampuan.FormattingEnabled = True
        cmbPengampuan.Location = New Point(126, 4)
        cmbPengampuan.Name = "cmbPengampuan"
        cmbPengampuan.Size = New Size(460, 24)
        cmbPengampuan.TabIndex = 1
        ' 
        ' lblFilterPengampuan
        ' 
        lblFilterPengampuan.AutoSize = True
        lblFilterPengampuan.Font = New Font("Arial", 9.25F, FontStyle.Bold)
        lblFilterPengampuan.ForeColor = Color.FromArgb(96, 106, 119)
        lblFilterPengampuan.Location = New Point(0, 8)
        lblFilterPengampuan.Name = "lblFilterPengampuan"
        lblFilterPengampuan.Size = New Size(118, 16)
        lblFilterPengampuan.TabIndex = 0
        lblFilterPengampuan.Text = "Pilih Mata Kuliah:"
        ' 
        ' tblStats
        ' 
        tblStats.ColumnCount = 3
        tblStats.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33333F))
        tblStats.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33333F))
        tblStats.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33333F))
        tblStats.Controls.Add(statResponden, 0, 0)
        tblStats.Controls.Add(statSkorRataRata, 1, 0)
        tblStats.Controls.Add(statPredikat, 2, 0)
        tblStats.Dock = DockStyle.Fill
        tblStats.Location = New Point(0, 70)
        tblStats.Margin = New Padding(0, 0, 0, 10)
        tblStats.Name = "tblStats"
        tblStats.RowCount = 1
        tblStats.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tblStats.Size = New Size(1470, 104)
        tblStats.TabIndex = 1
        ' 
        ' statResponden
        ' 
        statResponden.AccentColor = Color.FromArgb(16, 185, 129)
        statResponden.Caption = "Mahasiswa yang telah mengisi EDOM"
        statResponden.Dock = DockStyle.Fill
        statResponden.Location = New Point(0, 0)
        statResponden.Margin = New Padding(0, 0, 14, 0)
        statResponden.Name = "statResponden"
        statResponden.Size = New Size(476, 104)
        statResponden.TabIndex = 0
        statResponden.Value = "0 / 0 Mhs (0%)"
        statResponden.ValueColor = Color.FromArgb(21, 128, 61)
        ' 
        ' statSkorRataRata
        ' 
        statSkorRataRata.AccentColor = Color.FromArgb(0, 102, 204)
        statSkorRataRata.Caption = "Rata-rata skor evaluasi mata kuliah"
        statSkorRataRata.Dock = DockStyle.Fill
        statSkorRataRata.Location = New Point(490, 0)
        statSkorRataRata.Margin = New Padding(0, 0, 14, 0)
        statSkorRataRata.Name = "statSkorRataRata"
        statSkorRataRata.Size = New Size(476, 104)
        statSkorRataRata.TabIndex = 1
        statSkorRataRata.Value = "0.00 / 5.00"
        statSkorRataRata.ValueColor = Color.FromArgb(0, 70, 132)
        ' 
        ' statPredikat
        ' 
        statPredikat.AccentColor = Color.FromArgb(245, 158, 11)
        statPredikat.Caption = "Kategori predikat mutu pembelajaran"
        statPredikat.Dock = DockStyle.Fill
        statPredikat.Location = New Point(980, 0)
        statPredikat.Margin = New Padding(0)
        statPredikat.Name = "statPredikat"
        statPredikat.Size = New Size(490, 104)
        statPredikat.TabIndex = 2
        statPredikat.Value = "Belum Ada Nilai"
        statPredikat.ValueColor = Color.FromArgb(180, 83, 9)
        ' 
        ' cardKompetensi
        ' 
        cardKompetensi.BackColor = Color.White
        cardKompetensi.BorderColor = Color.FromArgb(226, 230, 235)
        cardKompetensi.BorderThickness = 1
        cardKompetensi.Controls.Add(tblKompetensiBars)
        cardKompetensi.Controls.Add(hdrKompetensi)
        cardKompetensi.CornerRadius = 10
        cardKompetensi.Dock = DockStyle.Fill
        cardKompetensi.Location = New Point(0, 184)
        cardKompetensi.Margin = New Padding(0, 0, 0, 10)
        cardKompetensi.Name = "cardKompetensi"
        cardKompetensi.Padding = New Padding(16, 8, 16, 10)
        cardKompetensi.Size = New Size(1470, 82)
        cardKompetensi.TabIndex = 2
        ' 
        ' hdrKompetensi
        ' 
        hdrKompetensi.Dock = DockStyle.Top
        hdrKompetensi.Location = New Point(16, 8)
        hdrKompetensi.Name = "hdrKompetensi"
        hdrKompetensi.SideText = ""
        hdrKompetensi.Size = New Size(1438, 22)
        hdrKompetensi.TabIndex = 0
        hdrKompetensi.Title = "Skor Per Butir Kompetensi Pengajaran"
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
        tblKompetensiBars.Location = New Point(16, 30)
        tblKompetensiBars.Name = "tblKompetensiBars"
        tblKompetensiBars.RowCount = 1
        tblKompetensiBars.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tblKompetensiBars.Size = New Size(1438, 42)
        tblKompetensiBars.TabIndex = 1
        ' 
        ' barPedagogik
        ' 
        barPedagogik.Dock = DockStyle.Fill
        barPedagogik.Location = New Point(0, 0)
        barPedagogik.Margin = New Padding(0, 0, 14, 0)
        barPedagogik.Name = "barPedagogik"
        barPedagogik.Score = 0R
        barPedagogik.Size = New Size(345, 42)
        barPedagogik.TabIndex = 0
        barPedagogik.Title = "1. Pedagogik"
        ' 
        ' barProfesional
        ' 
        barProfesional.Dock = DockStyle.Fill
        barProfesional.Location = New Point(359, 0)
        barProfesional.Margin = New Padding(0, 0, 14, 0)
        barProfesional.Name = "barProfesional"
        barProfesional.Score = 0R
        barProfesional.Size = New Size(345, 42)
        barProfesional.TabIndex = 1
        barProfesional.Title = "2. Profesional"
        ' 
        ' barKepribadian
        ' 
        barKepribadian.Dock = DockStyle.Fill
        barKepribadian.Location = New Point(718, 0)
        barKepribadian.Margin = New Padding(0, 0, 14, 0)
        barKepribadian.Name = "barKepribadian"
        barKepribadian.Score = 0R
        barKepribadian.Size = New Size(345, 42)
        barKepribadian.TabIndex = 2
        barKepribadian.Title = "3. Kepribadian"
        ' 
        ' barSosial
        ' 
        barSosial.Dock = DockStyle.Fill
        barSosial.Location = New Point(1077, 0)
        barSosial.Margin = New Padding(0)
        barSosial.Name = "barSosial"
        barSosial.Score = 0R
        barSosial.Size = New Size(361, 42)
        barSosial.TabIndex = 3
        barSosial.Title = "4. Sosial"
        ' 
        ' cardContent
        ' 
        cardContent.BackColor = Color.White
        cardContent.BorderColor = Color.FromArgb(226, 230, 235)
        cardContent.BorderThickness = 1
        cardContent.Controls.Add(tabHasil)
        cardContent.CornerRadius = 10
        cardContent.Dock = DockStyle.Fill
        cardContent.Location = New Point(0, 276)
        cardContent.Margin = New Padding(0)
        cardContent.Name = "cardContent"
        cardContent.Padding = New Padding(12)
        cardContent.Size = New Size(1470, 331)
        cardContent.TabIndex = 3
        ' 
        ' tabHasil
        ' 
        tabHasil.Controls.Add(tabButir)
        tabHasil.Controls.Add(tabKomentar)
        tabHasil.Dock = DockStyle.Fill
        tabHasil.Font = New Font("Arial", 9.5F, FontStyle.Bold)
        tabHasil.Location = New Point(12, 12)
        tabHasil.Name = "tabHasil"
        tabHasil.SelectedIndex = 0
        tabHasil.Size = New Size(1446, 307)
        tabHasil.TabIndex = 0
        ' 
        ' tabButir
        ' 
        tabButir.BackColor = Color.White
        tabButir.Controls.Add(gridHasil)
        tabButir.Location = New Point(4, 25)
        tabButir.Name = "tabButir"
        tabButir.Padding = New Padding(8)
        tabButir.Size = New Size(1438, 278)
        tabButir.TabIndex = 0
        tabButir.Text = " Rincian Penilaian Butir Kuesioner "
        ' 
        ' gridHasil
        ' 
        gridHasil.Dock = DockStyle.Fill
        gridHasil.Location = New Point(8, 8)
        gridHasil.Name = "gridHasil"
        gridHasil.Size = New Size(1422, 262)
        gridHasil.TabIndex = 0
        ' 
        ' tabKomentar
        ' 
        tabKomentar.BackColor = Color.FromArgb(248, 250, 252)
        tabKomentar.Controls.Add(pnlKomentar)
        tabKomentar.Location = New Point(4, 25)
        tabKomentar.Name = "tabKomentar"
        tabKomentar.Padding = New Padding(12)
        tabKomentar.Size = New Size(1438, 278)
        tabKomentar.TabIndex = 1
        tabKomentar.Text = " Masukan & Ulasan Mahasiswa "
        ' 
        ' pnlKomentar
        ' 
        pnlKomentar.AutoScroll = True
        pnlKomentar.Dock = DockStyle.Fill
        pnlKomentar.Location = New Point(12, 12)
        pnlKomentar.Name = "pnlKomentar"
        pnlKomentar.Size = New Size(1414, 254)
        pnlKomentar.TabIndex = 0
        ' 
        ' HasilEdomDosenPage
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        Controls.Add(tblMain)
        Name = "HasilEdomDosenPage"
        Padding = New Padding(28, 20, 28, 20)
        Size = New Size(1526, 647)
        tblMain.ResumeLayout(False)
        cardFilter.ResumeLayout(False)
        pnlFilterControls.ResumeLayout(False)
        pnlFilterControls.PerformLayout()
        tblStats.ResumeLayout(False)
        cardKompetensi.ResumeLayout(False)
        tblKompetensiBars.ResumeLayout(False)
        cardContent.ResumeLayout(False)
        tabHasil.ResumeLayout(False)
        tabButir.ResumeLayout(False)
        CType(gridHasil, ComponentModel.ISupportInitialize).EndInit()
        tabKomentar.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents tblMain As TableLayoutPanel
    Friend WithEvents cardFilter As RoundedPanel
    Friend WithEvents pnlFilterControls As Panel
    Friend WithEvents lblFilterPengampuan As Label
    Friend WithEvents cmbPengampuan As ComboBox
    Friend WithEvents btnRefresh As RoundedButton
    Friend WithEvents btnEkspor As RoundedButton
    Friend WithEvents tblStats As TableLayoutPanel
    Friend WithEvents statResponden As StatCard
    Friend WithEvents statSkorRataRata As StatCard
    Friend WithEvents statPredikat As StatCard
    Friend WithEvents cardKompetensi As RoundedPanel
    Friend WithEvents hdrKompetensi As SectionHeader
    Friend WithEvents tblKompetensiBars As TableLayoutPanel
    Friend WithEvents barPedagogik As CompetencyRatingBar
    Friend WithEvents barProfesional As CompetencyRatingBar
    Friend WithEvents barKepribadian As CompetencyRatingBar
    Friend WithEvents barSosial As CompetencyRatingBar
    Friend WithEvents cardContent As RoundedPanel
    Friend WithEvents tabHasil As TabControl
    Friend WithEvents tabButir As TabPage
    Friend WithEvents gridHasil As DataGridView
    Friend WithEvents tabKomentar As TabPage
    Friend WithEvents pnlKomentar As Panel

End Class
