<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class HasilEdomAdminPage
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
        lblPageHeading = New Label()
        lblPageDesc = New Label()
        btnHitungFuzzy = New RoundedButton()
        btnRefresh = New RoundedButton()
        tblStats = New TableLayoutPanel()
        statTotalDosen = New StatCard()
        statTotalResponden = New StatCard()
        statRataRataSkor = New StatCard()
        cardMain = New RoundedPanel()
        pnlSearchRow = New Panel()
        txtCari = New ModernInputBox()
        btnCari = New RoundedButton()
        btnFilter = New RoundedButton()
        gridHasil = New DataGridView()
        paginationBar = New PaginationBar()
        pnlTopHeader.SuspendLayout()
        tblStats.SuspendLayout()
        cardMain.SuspendLayout()
        pnlSearchRow.SuspendLayout()
        CType(gridHasil, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        '
        ' pnlTopHeader
        '
        pnlTopHeader.BackColor = Color.Transparent
        pnlTopHeader.Controls.Add(btnRefresh)
        pnlTopHeader.Controls.Add(btnHitungFuzzy)
        pnlTopHeader.Controls.Add(lblPageDesc)
        pnlTopHeader.Controls.Add(lblPageHeading)
        pnlTopHeader.Dock = DockStyle.Top
        pnlTopHeader.Location = New Point(28, 18)
        pnlTopHeader.Name = "pnlTopHeader"
        pnlTopHeader.Size = New Size(1122, 60)
        pnlTopHeader.TabIndex = 0
        '
        ' lblPageHeading
        '
        lblPageHeading.AutoSize = True
        lblPageHeading.Font = New Font("Segoe UI", 16.0F, FontStyle.Bold)
        lblPageHeading.ForeColor = Color.FromArgb(26, 26, 26)
        lblPageHeading.Location = New Point(0, 0)
        lblPageHeading.Name = "lblPageHeading"
        lblPageHeading.Size = New Size(260, 30)
        lblPageHeading.TabIndex = 0
        lblPageHeading.Text = "Rekapitulasi Hasil EDOM"
        lblPageHeading.UseMnemonic = False
        '
        ' lblPageDesc
        '
        lblPageDesc.AutoSize = True
        lblPageDesc.Font = New Font("Segoe UI", 9.0F)
        lblPageDesc.ForeColor = Color.FromArgb(100, 116, 139)
        lblPageDesc.Location = New Point(2, 32)
        lblPageDesc.Name = "lblPageDesc"
        lblPageDesc.Size = New Size(440, 16)
        lblPageDesc.TabIndex = 1
        lblPageDesc.Text = "Ringkasan penilaian evaluasi dosen oleh mahasiswa & perhitungan Fuzzy Logic"
        lblPageDesc.UseMnemonic = False
        '
        ' btnHitungFuzzy
        '
        btnHitungFuzzy.BackColor = Color.FromArgb(0, 70, 132)
        btnHitungFuzzy.CornerRadius = 8
        btnHitungFuzzy.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        btnHitungFuzzy.ForeColor = Color.White
        btnHitungFuzzy.Icon = IconKind.Star
        btnHitungFuzzy.Location = New Point(844, 10)
        btnHitungFuzzy.Name = "btnHitungFuzzy"
        btnHitungFuzzy.ShowShadow = False
        btnHitungFuzzy.Size = New Size(154, 38)
        btnHitungFuzzy.TabIndex = 2
        btnHitungFuzzy.Text = "Hitung Fuzzy"
        '
        ' btnRefresh
        '
        btnRefresh.BackColor = Color.White
        btnRefresh.BorderColor = Color.FromArgb(203, 213, 225)
        btnRefresh.BorderThickness = 1
        btnRefresh.CornerRadius = 8
        btnRefresh.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        btnRefresh.ForeColor = Color.FromArgb(30, 41, 59)
        btnRefresh.Icon = IconKind.Refresh
        btnRefresh.Location = New Point(1010, 10)
        btnRefresh.Name = "btnRefresh"
        btnRefresh.ShowShadow = False
        btnRefresh.Size = New Size(112, 38)
        btnRefresh.TabIndex = 3
        btnRefresh.Text = "Refresh"
        '
        ' tblStats
        '
        tblStats.BackColor = Color.Transparent
        tblStats.ColumnCount = 3
        tblStats.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33333F))
        tblStats.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33333F))
        tblStats.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33334F))
        tblStats.Controls.Add(statTotalDosen, 0, 0)
        tblStats.Controls.Add(statTotalResponden, 1, 0)
        tblStats.Controls.Add(statRataRataSkor, 2, 0)
        tblStats.Dock = DockStyle.Top
        tblStats.Location = New Point(28, 78)
        tblStats.Name = "tblStats"
        tblStats.Padding = New Padding(0, 4, 0, 14)
        tblStats.RowCount = 1
        tblStats.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tblStats.Size = New Size(1122, 122)
        tblStats.TabIndex = 1
        '
        ' statTotalDosen
        '
        statTotalDosen.AccentColor = Color.FromArgb(0, 70, 132)
        statTotalDosen.Caption = "DOSEN TEREVALUASI"
        statTotalDosen.Dock = DockStyle.Fill
        statTotalDosen.Icon = IconKind.School
        statTotalDosen.Location = New Point(0, 4)
        statTotalDosen.Margin = New Padding(0, 0, 14, 0)
        statTotalDosen.Name = "statTotalDosen"
        statTotalDosen.Size = New Size(360, 104)
        statTotalDosen.Subtitle = "Dosen aktif terdaftar"
        statTotalDosen.TabIndex = 0
        statTotalDosen.Value = "0 Dosen"
        '
        ' statTotalResponden
        '
        statTotalResponden.AccentColor = Color.FromArgb(0, 70, 132)
        statTotalResponden.Caption = "TOTAL RESPONDEN"
        statTotalResponden.Dock = DockStyle.Fill
        statTotalResponden.Icon = IconKind.Users
        statTotalResponden.Location = New Point(374, 4)
        statTotalResponden.Margin = New Padding(0, 0, 14, 0)
        statTotalResponden.Name = "statTotalResponden"
        statTotalResponden.Size = New Size(360, 104)
        statTotalResponden.Subtitle = "Suara evaluasi mahasiswa terkumpul"
        statTotalResponden.TabIndex = 1
        statTotalResponden.Value = "0 Mhs"
        '
        ' statRataRataSkor
        '
        statRataRataSkor.AccentColor = Color.FromArgb(0, 70, 132)
        statRataRataSkor.Caption = "RATA-RATA HASIL FUZZY"
        statRataRataSkor.Dock = DockStyle.Fill
        statRataRataSkor.Icon = IconKind.Star
        statRataRataSkor.Location = New Point(748, 4)
        statRataRataSkor.Margin = New Padding(0)
        statRataRataSkor.Name = "statRataRataSkor"
        statRataRataSkor.Size = New Size(374, 104)
        statRataRataSkor.Subtitle = "Jumlah pengampuan yang telah selesai"
        statRataRataSkor.TabIndex = 2
        statRataRataSkor.Value = "-"
        '
        ' cardMain
        '
        cardMain.BackColor = Color.White
        cardMain.BorderColor = Color.FromArgb(226, 232, 240)
        cardMain.BorderThickness = 1
        cardMain.Controls.Add(gridHasil)
        cardMain.Controls.Add(paginationBar)
        cardMain.Controls.Add(pnlSearchRow)
        cardMain.CornerRadius = 14
        cardMain.Dock = DockStyle.Fill
        cardMain.Location = New Point(28, 200)
        cardMain.Name = "cardMain"
        cardMain.Padding = New Padding(22, 18, 22, 14)
        cardMain.ShowShadow = False
        cardMain.Size = New Size(1122, 464)
        cardMain.TabIndex = 2
        '
        ' pnlSearchRow
        '
        pnlSearchRow.BackColor = Color.White
        pnlSearchRow.Controls.Add(btnFilter)
        pnlSearchRow.Controls.Add(btnCari)
        pnlSearchRow.Controls.Add(txtCari)
        pnlSearchRow.Dock = DockStyle.Top
        pnlSearchRow.Location = New Point(22, 18)
        pnlSearchRow.Name = "pnlSearchRow"
        pnlSearchRow.Size = New Size(1078, 52)
        pnlSearchRow.TabIndex = 0
        '
        ' txtCari
        '
        txtCari.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        txtCari.BackColor = Color.White
        txtCari.BorderColor = Color.FromArgb(226, 232, 240)
        txtCari.CornerRadius = 8
        txtCari.FocusedBorderColor = Color.FromArgb(0, 70, 132)
        txtCari.Font = New Font("Segoe UI", 9.5F)
        txtCari.Icon = IconKind.Search
        txtCari.IconColor = Color.FromArgb(148, 163, 184)
        txtCari.Location = New Point(0, 2)
        txtCari.Name = "txtCari"
        txtCari.PlaceholderText = "Cari nama dosen, NIP, jurusan, atau program studi..."
        txtCari.Size = New Size(786, 38)
        txtCari.TabIndex = 0
        '
        ' btnCari
        '
        btnCari.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnCari.BackColor = Color.FromArgb(0, 70, 132)
        btnCari.CornerRadius = 8
        btnCari.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        btnCari.ForeColor = Color.White
        btnCari.Icon = IconKind.Search
        btnCari.Location = New Point(798, 2)
        btnCari.Name = "btnCari"
        btnCari.ShowShadow = False
        btnCari.Size = New Size(94, 38)
        btnCari.TabIndex = 1
        btnCari.Text = "Cari"
        '
        ' btnFilter
        '
        btnFilter.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnFilter.BackColor = Color.White
        btnFilter.BorderColor = Color.FromArgb(0, 70, 132)
        btnFilter.BorderThickness = 1
        btnFilter.CornerRadius = 8
        btnFilter.Font = New Font("Segoe UI", 9.0F, FontStyle.Regular)
        btnFilter.ForeColor = Color.FromArgb(30, 41, 59)
        btnFilter.Icon = IconKind.Filter
        btnFilter.Location = New Point(904, 2)
        btnFilter.Name = "btnFilter"
        btnFilter.ShowShadow = False
        btnFilter.Size = New Size(174, 38)
        btnFilter.TabIndex = 2
        btnFilter.Text = "Filter  ▾"
        '
        ' paginationBar
        '
        paginationBar.BackColor = Color.White
        paginationBar.Dock = DockStyle.Bottom
        paginationBar.Location = New Point(22, 404)
        paginationBar.Name = "paginationBar"
        paginationBar.Size = New Size(1078, 46)
        paginationBar.TabIndex = 2
        '
        ' gridHasil
        '
        gridHasil.Dock = DockStyle.Fill
        gridHasil.Location = New Point(22, 70)
        gridHasil.Name = "gridHasil"
        gridHasil.Size = New Size(1078, 334)
        gridHasil.TabIndex = 1
        '
        ' HasilEdomAdminPage
        '
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        Controls.Add(cardMain)
        Controls.Add(tblStats)
        Controls.Add(pnlTopHeader)
        Name = "HasilEdomAdminPage"
        Padding = New Padding(28, 18, 28, 20)
        Size = New Size(1178, 684)
        pnlTopHeader.ResumeLayout(False)
        pnlTopHeader.PerformLayout()
        tblStats.ResumeLayout(False)
        cardMain.ResumeLayout(False)
        pnlSearchRow.ResumeLayout(False)
        CType(gridHasil, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlTopHeader As Panel
    Friend WithEvents lblPageHeading As Label
    Friend WithEvents lblPageDesc As Label
    Friend WithEvents btnHitungFuzzy As RoundedButton
    Friend WithEvents btnRefresh As RoundedButton
    Friend WithEvents tblStats As TableLayoutPanel
    Friend WithEvents statTotalDosen As StatCard
    Friend WithEvents statTotalResponden As StatCard
    Friend WithEvents statRataRataSkor As StatCard
    Friend WithEvents cardMain As RoundedPanel
    Friend WithEvents pnlSearchRow As Panel
    Friend WithEvents txtCari As ModernInputBox
    Friend WithEvents btnCari As RoundedButton
    Friend WithEvents btnFilter As RoundedButton
    Friend WithEvents gridHasil As DataGridView
    Friend WithEvents paginationBar As PaginationBar

End Class
