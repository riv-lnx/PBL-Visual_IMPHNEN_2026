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
        lblDaftarSub = New Label()
        lblDaftarJudul = New Label()
        btnEkspor = New RoundedButton()
        btnRefresh = New RoundedButton()
        tblStats = New TableLayoutPanel()
        statResponden = New StatCard()
        statSkorRataRata = New StatCard()
        statPredikat = New StatCard()
        cardContent = New RoundedPanel()
        hdrHasil = New SectionHeader()
        gridHasil = New DataGridView()
        tblMain.SuspendLayout()
        cardFilter.SuspendLayout()
        pnlFilterControls.SuspendLayout()
        tblStats.SuspendLayout()
        cardContent.SuspendLayout()
        CType(gridHasil, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' tblMain
        ' 
        tblMain.ColumnCount = 1
        tblMain.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tblMain.Controls.Add(cardFilter, 0, 0)
        tblMain.Controls.Add(tblStats, 0, 1)
        tblMain.Controls.Add(cardContent, 0, 2)
        tblMain.Dock = DockStyle.Fill
        tblMain.Location = New Point(28, 20)
        tblMain.Name = "tblMain"
        tblMain.RowCount = 3
        tblMain.RowStyles.Add(New RowStyle(SizeType.Absolute, 66F))
        tblMain.RowStyles.Add(New RowStyle(SizeType.Absolute, 106F))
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
        cardFilter.Padding = New Padding(20, 12, 20, 12)
        cardFilter.Size = New Size(1470, 56)
        cardFilter.TabIndex = 0
        ' 
        ' pnlFilterControls
        ' 
        pnlFilterControls.Controls.Add(lblDaftarSub)
        pnlFilterControls.Controls.Add(lblDaftarJudul)
        pnlFilterControls.Controls.Add(btnEkspor)
        pnlFilterControls.Controls.Add(btnRefresh)
        pnlFilterControls.Dock = DockStyle.Fill
        pnlFilterControls.Location = New Point(20, 12)
        pnlFilterControls.Name = "pnlFilterControls"
        pnlFilterControls.Size = New Size(1430, 32)
        pnlFilterControls.TabIndex = 0
        ' 
        ' lblDaftarSub
        ' 
        lblDaftarSub.AutoSize = True
        lblDaftarSub.Font = New Font("Arial", 8.5F)
        lblDaftarSub.ForeColor = Color.FromArgb(100, 116, 139)
        lblDaftarSub.Location = New Point(0, 18)
        lblDaftarSub.Name = "lblDaftarSub"
        lblDaftarSub.Size = New Size(542, 15)
        lblDaftarSub.TabIndex = 1
        lblDaftarSub.Text = "Capaian evaluasi 4 pilar kompetensi per mata kuliah & kelas yang diampu (format tabel rekapitulasi)"
        ' 
        ' lblDaftarJudul
        ' 
        lblDaftarJudul.AutoSize = True
        lblDaftarJudul.Font = New Font("Arial", 11F, FontStyle.Bold)
        lblDaftarJudul.ForeColor = Color.FromArgb(0, 70, 132)
        lblDaftarJudul.Location = New Point(0, 0)
        lblDaftarJudul.Name = "lblDaftarJudul"
        lblDaftarJudul.Size = New Size(302, 18)
        lblDaftarJudul.TabIndex = 0
        lblDaftarJudul.Text = "Rekapitulasi Hasil EDOM Semester Aktif"
        ' 
        ' btnEkspor
        ' 
        btnEkspor.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnEkspor.BackColor = Color.FromArgb(21, 128, 61)
        btnEkspor.Font = New Font("Arial", 9F, FontStyle.Bold)
        btnEkspor.ForeColor = Color.White
        btnEkspor.Icon = IconKind.Export
        btnEkspor.Location = New Point(1190, 1)
        btnEkspor.Name = "btnEkspor"
        btnEkspor.Size = New Size(124, 30)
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
        tblStats.Location = New Point(0, 66)
        tblStats.Margin = New Padding(0, 0, 0, 10)
        tblStats.Name = "tblStats"
        tblStats.RowCount = 1
        tblStats.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tblStats.Size = New Size(1470, 96)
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
        statResponden.Size = New Size(476, 96)
        statResponden.TabIndex = 0
        statResponden.Value = "0 Mahasiswa"
        statResponden.ValueColor = Color.FromArgb(21, 128, 61)
        ' 
        ' statSkorRataRata
        ' 
        statSkorRataRata.AccentColor = Color.FromArgb(0, 102, 204)
        statSkorRataRata.Caption = "Rata-rata nilai EDOM seluruh kelas"
        statSkorRataRata.Dock = DockStyle.Fill
        statSkorRataRata.Location = New Point(490, 0)
        statSkorRataRata.Margin = New Padding(0, 0, 14, 0)
        statSkorRataRata.Name = "statSkorRataRata"
        statSkorRataRata.Size = New Size(476, 96)
        statSkorRataRata.TabIndex = 1
        statSkorRataRata.Value = "0.00 / 100"
        statSkorRataRata.ValueColor = Color.FromArgb(0, 70, 132)
        ' 
        ' statPredikat
        ' 
        statPredikat.AccentColor = Color.FromArgb(245, 158, 11)
        statPredikat.Caption = "Predikat mutu pembelajaran & konfirmasi"
        statPredikat.Dock = DockStyle.Fill
        statPredikat.Location = New Point(980, 0)
        statPredikat.Margin = New Padding(0)
        statPredikat.Name = "statPredikat"
        statPredikat.Size = New Size(490, 96)
        statPredikat.TabIndex = 2
        statPredikat.Value = "Belum Ada Nilai"
        statPredikat.ValueColor = Color.FromArgb(180, 83, 9)
        ' 
        ' cardContent
        ' 
        cardContent.BackColor = Color.White
        cardContent.BorderColor = Color.FromArgb(226, 230, 235)
        cardContent.BorderThickness = 1
        cardContent.Controls.Add(gridHasil)
        cardContent.Controls.Add(hdrHasil)
        cardContent.CornerRadius = 10
        cardContent.Dock = DockStyle.Fill
        cardContent.Location = New Point(0, 172)
        cardContent.Margin = New Padding(0)
        cardContent.Name = "cardContent"
        cardContent.Padding = New Padding(14)
        cardContent.Size = New Size(1470, 435)
        cardContent.TabIndex = 2
        ' 
        ' hdrHasil
        ' 
        hdrHasil.Dock = DockStyle.Top
        hdrHasil.Location = New Point(14, 14)
        hdrHasil.Name = "hdrHasil"
        hdrHasil.SideText = "0 kelas terdaftar"
        hdrHasil.Size = New Size(1442, 28)
        hdrHasil.TabIndex = 0
        hdrHasil.Title = "Daftar Hasil EDOM Mata Kuliah & Kelas"
        ' 
        ' gridHasil
        ' 
        gridHasil.Dock = DockStyle.Fill
        gridHasil.Location = New Point(14, 42)
        gridHasil.Name = "gridHasil"
        gridHasil.Size = New Size(1442, 379)
        gridHasil.TabIndex = 1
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
        cardContent.ResumeLayout(False)
        CType(gridHasil, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents tblMain As TableLayoutPanel
    Friend WithEvents cardFilter As RoundedPanel
    Friend WithEvents pnlFilterControls As Panel
    Friend WithEvents lblDaftarJudul As Label
    Friend WithEvents lblDaftarSub As Label
    Friend WithEvents btnRefresh As RoundedButton
    Friend WithEvents btnEkspor As RoundedButton
    Friend WithEvents tblStats As TableLayoutPanel
    Friend WithEvents statResponden As StatCard
    Friend WithEvents statSkorRataRata As StatCard
    Friend WithEvents statPredikat As StatCard
    Friend WithEvents cardContent As RoundedPanel
    Friend WithEvents hdrHasil As SectionHeader
    Friend WithEvents gridHasil As DataGridView

End Class
