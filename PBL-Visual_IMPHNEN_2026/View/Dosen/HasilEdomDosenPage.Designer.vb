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
        pnlTopHeader = New Panel()
        btnRefresh = New RoundedButton()
        btnEkspor = New RoundedButton()
        lblPageDesc = New Label()
        lblPageHeading = New Label()
        tblStats = New TableLayoutPanel()
        statResponden = New StatCard()
        statSkorRataRata = New StatCard()
        statPredikat = New StatCard()
        cardMain = New RoundedPanel()
        gridHasil = New DataGridView()
        paginationBar = New PaginationBar()
        pnlSearchRow = New Panel()
        btnFilter = New RoundedButton()
        btnCari = New RoundedButton()
        txtCari = New ModernInputBox()
        pnlTopHeader.SuspendLayout()
        tblStats.SuspendLayout()
        cardMain.SuspendLayout()
        CType(gridHasil, ComponentModel.ISupportInitialize).BeginInit()
        pnlSearchRow.SuspendLayout()
        SuspendLayout()
        ' 
        ' pnlTopHeader
        ' 
        pnlTopHeader.BackColor = Color.Transparent
        pnlTopHeader.Controls.Add(btnRefresh)
        pnlTopHeader.Controls.Add(btnEkspor)
        pnlTopHeader.Controls.Add(lblPageDesc)
        pnlTopHeader.Controls.Add(lblPageHeading)
        pnlTopHeader.Dock = DockStyle.Top
        pnlTopHeader.Location = New Point(36, 25)
        pnlTopHeader.Margin = New Padding(4)
        pnlTopHeader.Name = "pnlTopHeader"
        pnlTopHeader.Size = New Size(1356, 84)
        pnlTopHeader.TabIndex = 0
        ' 
        ' btnRefresh
        ' 
        btnRefresh.BackColor = Color.White
        btnRefresh.BorderColor = Color.FromArgb(CByte(203), CByte(213), CByte(225))
        btnRefresh.BorderThickness = 1
        btnRefresh.CornerRadius = 8
        btnRefresh.FlatStyle = FlatStyle.Flat
        btnRefresh.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        btnRefresh.ForeColor = Color.FromArgb(CByte(30), CByte(41), CByte(59))
        btnRefresh.Icon = IconKind.Refresh
        btnRefresh.Location = New Point(1293, 14)
        btnRefresh.Margin = New Padding(4)
        btnRefresh.Name = "btnRefresh"
        btnRefresh.ShowShadow = False
        btnRefresh.Size = New Size(149, 53)
        btnRefresh.TabIndex = 3
        btnRefresh.Text = "Refresh"
        btnRefresh.UseVisualStyleBackColor = False
        ' 
        ' btnEkspor
        ' 
        btnEkspor.BackColor = Color.FromArgb(CByte(5), CByte(150), CByte(105))
        btnEkspor.BorderColor = Color.FromArgb(CByte(203), CByte(213), CByte(225))
        btnEkspor.CornerRadius = 8
        btnEkspor.FlatStyle = FlatStyle.Flat
        btnEkspor.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        btnEkspor.ForeColor = Color.White
        btnEkspor.Icon = IconKind.Export
        btnEkspor.Location = New Point(1116, 14)
        btnEkspor.Margin = New Padding(4)
        btnEkspor.Name = "btnEkspor"
        btnEkspor.ShowShadow = False
        btnEkspor.Size = New Size(165, 53)
        btnEkspor.TabIndex = 2
        btnEkspor.Text = "Ekspor Excel"
        btnEkspor.UseVisualStyleBackColor = False
        ' 
        ' lblPageDesc
        ' 
        lblPageDesc.AutoSize = True
        lblPageDesc.Font = New Font("Segoe UI", 9.0F)
        lblPageDesc.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        lblPageDesc.Location = New Point(3, 45)
        lblPageDesc.Margin = New Padding(4, 0, 4, 0)
        lblPageDesc.Name = "lblPageDesc"
        lblPageDesc.Size = New Size(624, 20)
        lblPageDesc.TabIndex = 1
        lblPageDesc.Text = "Capaian 4 kompetensi mengajar dan hasil Fuzzy EDOM per mata kuliah & kelas yang diampu"
        lblPageDesc.UseMnemonic = False
        ' 
        ' lblPageHeading
        ' 
        lblPageHeading.AutoSize = True
        lblPageHeading.Font = New Font("Segoe UI", 16.0F, FontStyle.Bold)
        lblPageHeading.ForeColor = Color.FromArgb(CByte(26), CByte(26), CByte(26))
        lblPageHeading.Location = New Point(0, 0)
        lblPageHeading.Margin = New Padding(4, 0, 4, 0)
        lblPageHeading.Name = "lblPageHeading"
        lblPageHeading.Size = New Size(332, 37)
        lblPageHeading.TabIndex = 0
        lblPageHeading.Text = "Rekapitulasi Hasil EDOM"
        ' 
        ' tblStats
        ' 
        tblStats.BackColor = Color.Transparent
        tblStats.ColumnCount = 3
        tblStats.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33333F))
        tblStats.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33333F))
        tblStats.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33334F))
        tblStats.Controls.Add(statResponden, 0, 0)
        tblStats.Controls.Add(statSkorRataRata, 1, 0)
        tblStats.Controls.Add(statPredikat, 2, 0)
        tblStats.Dock = DockStyle.Top
        tblStats.Location = New Point(36, 109)
        tblStats.Margin = New Padding(4)
        tblStats.Name = "tblStats"
        tblStats.Padding = New Padding(0, 6, 0, 20)
        tblStats.RowCount = 1
        tblStats.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tblStats.Size = New Size(1356, 171)
        tblStats.TabIndex = 1
        ' 
        ' statResponden
        ' 
        statResponden.AccentColor = Color.FromArgb(CByte(0), CByte(70), CByte(132))
        statResponden.BorderColor = Color.FromArgb(CByte(226), CByte(230), CByte(238))
        statResponden.Caption = "TOTAL RESPONDEN"
        statResponden.Dock = DockStyle.Fill
        statResponden.Icon = IconKind.Users
        statResponden.Location = New Point(0, 6)
        statResponden.Margin = New Padding(0, 0, 18, 0)
        statResponden.Name = "statResponden"
        statResponden.Size = New Size(433, 145)
        statResponden.Subtitle = "Partisipasi mahasiswa semester aktif"
        statResponden.TabIndex = 0
        statResponden.TabStop = False
        statResponden.Value = "0 Mhs"
        statResponden.ValueColor = Color.Empty
        ' 
        ' statSkorRataRata
        ' 
        statSkorRataRata.AccentColor = Color.FromArgb(CByte(0), CByte(70), CByte(132))
        statSkorRataRata.BorderColor = Color.FromArgb(CByte(226), CByte(230), CByte(238))
        statSkorRataRata.Caption = "HASIL FUZZY EDOM"
        statSkorRataRata.Dock = DockStyle.Fill
        statSkorRataRata.Icon = IconKind.Star
        statSkorRataRata.Location = New Point(451, 6)
        statSkorRataRata.Margin = New Padding(0, 0, 18, 0)
        statSkorRataRata.Name = "statSkorRataRata"
        statSkorRataRata.Size = New Size(433, 145)
        statSkorRataRata.Subtitle = "Nilai Fuzzy Mamdani"
        statSkorRataRata.TabIndex = 1
        statSkorRataRata.TabStop = False
        statSkorRataRata.Value = "-"
        statSkorRataRata.ValueColor = Color.Empty
        ' 
        ' statPredikat
        ' 
        statPredikat.AccentColor = Color.FromArgb(CByte(0), CByte(70), CByte(132))
        statPredikat.BorderColor = Color.FromArgb(CByte(226), CByte(230), CByte(238))
        statPredikat.Caption = "KATEGORI FUZZY"
        statPredikat.Dock = DockStyle.Fill
        statPredikat.Icon = IconKind.Check
        statPredikat.Location = New Point(902, 6)
        statPredikat.Margin = New Padding(0)
        statPredikat.Name = "statPredikat"
        statPredikat.Size = New Size(454, 145)
        statPredikat.Subtitle = "Status verifikasi dari Admin"
        statPredikat.TabIndex = 2
        statPredikat.TabStop = False
        statPredikat.Value = "Belum Ada Nilai"
        statPredikat.ValueColor = Color.Empty
        ' 
        ' cardMain
        ' 
        cardMain.BackColor = Color.White
        cardMain.BorderColor = Color.FromArgb(CByte(226), CByte(232), CByte(240))
        cardMain.Controls.Add(gridHasil)
        cardMain.Controls.Add(paginationBar)
        cardMain.Controls.Add(pnlSearchRow)
        cardMain.CornerRadius = 14
        cardMain.Dock = DockStyle.Fill
        cardMain.Location = New Point(36, 280)
        cardMain.Margin = New Padding(4)
        cardMain.Name = "cardMain"
        cardMain.Padding = New Padding(28, 25, 28, 20)
        cardMain.Size = New Size(1356, 524)
        cardMain.TabIndex = 2
        ' 
        ' gridHasil
        ' 
        gridHasil.ColumnHeadersHeight = 29
        gridHasil.Dock = DockStyle.Fill
        gridHasil.Location = New Point(28, 98)
        gridHasil.Margin = New Padding(4)
        gridHasil.Name = "gridHasil"
        gridHasil.RowHeadersWidth = 51
        gridHasil.Size = New Size(1300, 342)
        gridHasil.TabIndex = 1
        ' 
        ' paginationBar
        ' 
        paginationBar.BackColor = Color.White
        paginationBar.Dock = DockStyle.Bottom
        paginationBar.Location = New Point(28, 440)
        paginationBar.Margin = New Padding(4)
        paginationBar.Name = "paginationBar"
        paginationBar.Padding = New Padding(5, 8, 5, 3)
        paginationBar.Size = New Size(1300, 64)
        paginationBar.TabIndex = 2
        ' 
        ' pnlSearchRow
        ' 
        pnlSearchRow.BackColor = Color.White
        pnlSearchRow.Controls.Add(btnFilter)
        pnlSearchRow.Controls.Add(btnCari)
        pnlSearchRow.Controls.Add(txtCari)
        pnlSearchRow.Dock = DockStyle.Top
        pnlSearchRow.Location = New Point(28, 25)
        pnlSearchRow.Margin = New Padding(4)
        pnlSearchRow.Name = "pnlSearchRow"
        pnlSearchRow.Size = New Size(1300, 73)
        pnlSearchRow.TabIndex = 0
        ' 
        ' btnFilter
        ' 
        btnFilter.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnFilter.BackColor = Color.White
        btnFilter.BorderColor = Color.FromArgb(CByte(0), CByte(70), CByte(132))
        btnFilter.BorderThickness = 1
        btnFilter.CornerRadius = 8
        btnFilter.FlatStyle = FlatStyle.Flat
        btnFilter.Font = New Font("Segoe UI", 9.0F)
        btnFilter.ForeColor = Color.FromArgb(CByte(30), CByte(41), CByte(59))
        btnFilter.Icon = IconKind.Filter
        btnFilter.Location = New Point(1076, 3)
        btnFilter.Margin = New Padding(4)
        btnFilter.Name = "btnFilter"
        btnFilter.ShowShadow = False
        btnFilter.Size = New Size(224, 53)
        btnFilter.TabIndex = 2
        btnFilter.Text = "Filter  ▾"
        btnFilter.UseVisualStyleBackColor = False
        ' 
        ' btnCari
        ' 
        btnCari.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnCari.BackColor = Color.FromArgb(CByte(0), CByte(70), CByte(132))
        btnCari.BorderColor = Color.FromArgb(CByte(203), CByte(213), CByte(225))
        btnCari.CornerRadius = 8
        btnCari.FlatStyle = FlatStyle.Flat
        btnCari.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        btnCari.ForeColor = Color.White
        btnCari.Icon = IconKind.Search
        btnCari.Location = New Point(940, 3)
        btnCari.Margin = New Padding(4)
        btnCari.Name = "btnCari"
        btnCari.ShowShadow = False
        btnCari.Size = New Size(121, 53)
        btnCari.TabIndex = 1
        btnCari.Text = "Cari"
        btnCari.UseVisualStyleBackColor = False
        ' 
        ' txtCari
        ' 
        txtCari.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        txtCari.BackColor = Color.White
        txtCari.BorderColor = Color.FromArgb(CByte(226), CByte(232), CByte(240))
        txtCari.CornerRadius = 8
        txtCari.FocusedBorderColor = Color.FromArgb(CByte(0), CByte(70), CByte(132))
        txtCari.Font = New Font("Segoe UI", 9.5F)
        txtCari.Icon = IconKind.Search
        txtCari.IconColor = Color.FromArgb(CByte(148), CByte(163), CByte(184))
        txtCari.Location = New Point(0, 3)
        txtCari.Margin = New Padding(4)
        txtCari.Name = "txtCari"
        txtCari.PasswordRevealed = False
        txtCari.PlaceholderText = "Cari nama mata kuliah atau kelas..."
        txtCari.Size = New Size(925, 53)
        txtCari.TabIndex = 0
        txtCari.TabStop = False
        ' 
        ' HasilEdomDosenPage
        ' 
        AutoScaleDimensions = New SizeF(9.0F, 21.0F)
        AutoScaleMode = AutoScaleMode.Font
        Controls.Add(cardMain)
        Controls.Add(tblStats)
        Controls.Add(pnlTopHeader)
        Margin = New Padding(4)
        Name = "HasilEdomDosenPage"
        Padding = New Padding(36, 25, 36, 28)
        Size = New Size(1428, 832)
        pnlTopHeader.ResumeLayout(False)
        pnlTopHeader.PerformLayout()
        tblStats.ResumeLayout(False)
        cardMain.ResumeLayout(False)
        CType(gridHasil, ComponentModel.ISupportInitialize).EndInit()
        pnlSearchRow.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlTopHeader As Panel
    Friend WithEvents lblPageHeading As Label
    Friend WithEvents lblPageDesc As Label
    Friend WithEvents btnEkspor As RoundedButton
    Friend WithEvents btnRefresh As RoundedButton
    Friend WithEvents tblStats As TableLayoutPanel
    Friend WithEvents statResponden As StatCard
    Friend WithEvents statSkorRataRata As StatCard
    Friend WithEvents statPredikat As StatCard
    Friend WithEvents cardMain As RoundedPanel
    Friend WithEvents pnlSearchRow As Panel
    Friend WithEvents txtCari As ModernInputBox
    Friend WithEvents btnCari As RoundedButton
    Friend WithEvents btnFilter As RoundedButton
    Friend WithEvents gridHasil As DataGridView
    Friend WithEvents paginationBar As PaginationBar

End Class
