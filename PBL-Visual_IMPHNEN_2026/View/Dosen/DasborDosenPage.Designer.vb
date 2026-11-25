<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class DasborDosenPage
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
        pnlGreeting = New Panel()
        lblGreeting = New Label()
        lblGreetSub = New Label()
        cardPeriodeBadge = New RoundedPanel()
        lblPeriodePill = New Label()
        tblMain = New TableLayoutPanel()
        tblStats = New TableLayoutPanel()
        statMatkul = New StatCard()
        statResponden = New StatCard()
        statSkor = New StatCard()
        cardProgress = New RoundedPanel()
        barProgress = New SegmentBar()
        hdrProgress = New SectionHeader()
        cardList = New RoundedPanel()
        hdrList = New SectionHeader()
        gridPengampuan = New DataGridView()
        paginationBar = New PaginationBar()
        pnlGreeting.SuspendLayout()
        cardPeriodeBadge.SuspendLayout()
        tblMain.SuspendLayout()
        tblStats.SuspendLayout()
        cardProgress.SuspendLayout()
        cardList.SuspendLayout()
        CType(gridPengampuan, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        '
        ' pnlGreeting
        '
        pnlGreeting.BackColor = Color.Transparent
        pnlGreeting.Controls.Add(cardPeriodeBadge)
        pnlGreeting.Controls.Add(lblGreetSub)
        pnlGreeting.Controls.Add(lblGreeting)
        pnlGreeting.Dock = DockStyle.Top
        pnlGreeting.Location = New Point(28, 18)
        pnlGreeting.Name = "pnlGreeting"
        pnlGreeting.Size = New Size(1122, 62)
        pnlGreeting.TabIndex = 0
        '
        ' lblGreeting
        '
        lblGreeting.AutoSize = True
        lblGreeting.Font = New Font("Segoe UI", 16.5F, FontStyle.Bold)
        lblGreeting.ForeColor = Color.FromArgb(26, 26, 26)
        lblGreeting.Location = New Point(0, 0)
        lblGreeting.Name = "lblGreeting"
        lblGreeting.Size = New Size(260, 31)
        lblGreeting.TabIndex = 0
        lblGreeting.Text = "Selamat Datang, Dosen"
        '
        ' lblGreetSub
        '
        lblGreetSub.AutoSize = True
        lblGreetSub.Font = New Font("Segoe UI", 9.0F)
        lblGreetSub.ForeColor = Color.FromArgb(100, 116, 139)
        lblGreetSub.Location = New Point(2, 33)
        lblGreetSub.Name = "lblGreetSub"
        lblGreetSub.Size = New Size(440, 16)
        lblGreetSub.TabIndex = 1
        lblGreetSub.Text = "Ringkasan mata kuliah diampu, partisipasi mahasiswa, dan capaian evaluasi EDOM"
        '
        ' cardPeriodeBadge
        '
        cardPeriodeBadge.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        cardPeriodeBadge.BackColor = Color.FromArgb(232, 241, 250)
        cardPeriodeBadge.BorderColor = Color.FromArgb(191, 219, 254)
        cardPeriodeBadge.BorderThickness = 1
        cardPeriodeBadge.Controls.Add(lblPeriodePill)
        cardPeriodeBadge.CornerRadius = 10
        cardPeriodeBadge.Location = New Point(822, 6)
        cardPeriodeBadge.Name = "cardPeriodeBadge"
        cardPeriodeBadge.ShowShadow = False
        cardPeriodeBadge.Size = New Size(300, 40)
        cardPeriodeBadge.TabIndex = 2
        '
        ' lblPeriodePill
        '
        lblPeriodePill.BackColor = Color.Transparent
        lblPeriodePill.Dock = DockStyle.Fill
        lblPeriodePill.Font = New Font("Segoe UI", 8.75F, FontStyle.Bold)
        lblPeriodePill.ForeColor = Color.FromArgb(0, 70, 132)
        lblPeriodePill.Location = New Point(0, 0)
        lblPeriodePill.Name = "lblPeriodePill"
        lblPeriodePill.Size = New Size(300, 40)
        lblPeriodePill.TabIndex = 0
        lblPeriodePill.Text = "Tahun Ajaran: -"
        lblPeriodePill.TextAlign = ContentAlignment.MiddleCenter
        '
        ' tblMain
        '
        tblMain.BackColor = Color.Transparent
        tblMain.ColumnCount = 1
        tblMain.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tblMain.Controls.Add(tblStats, 0, 0)
        tblMain.Controls.Add(cardProgress, 0, 1)
        tblMain.Controls.Add(cardList, 0, 2)
        tblMain.Dock = DockStyle.Fill
        tblMain.Location = New Point(28, 80)
        tblMain.Name = "tblMain"
        tblMain.RowCount = 3
        tblMain.RowStyles.Add(New RowStyle(SizeType.Absolute, 132F))
        tblMain.RowStyles.Add(New RowStyle(SizeType.Absolute, 114F))
        tblMain.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tblMain.Size = New Size(1122, 584)
        tblMain.TabIndex = 1
        '
        ' tblStats
        '
        tblStats.BackColor = Color.Transparent
        tblStats.ColumnCount = 3
        tblStats.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33333F))
        tblStats.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33333F))
        tblStats.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33334F))
        tblStats.Controls.Add(statMatkul, 0, 0)
        tblStats.Controls.Add(statResponden, 1, 0)
        tblStats.Controls.Add(statSkor, 2, 0)
        tblStats.Dock = DockStyle.Fill
        tblStats.Location = New Point(0, 0)
        tblStats.Margin = New Padding(0, 0, 0, 14)
        tblStats.Name = "tblStats"
        tblStats.RowCount = 1
        tblStats.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tblStats.Size = New Size(1122, 118)
        tblStats.TabIndex = 0
        '
        ' statMatkul
        '
        statMatkul.AccentColor = Color.FromArgb(0, 70, 132)
        statMatkul.ActionText = "Lihat rekap hasil"
        statMatkul.Caption = "KELAS DIAMPU"
        statMatkul.Dock = DockStyle.Fill
        statMatkul.Icon = IconKind.School
        statMatkul.Location = New Point(0, 0)
        statMatkul.Margin = New Padding(0, 0, 14, 0)
        statMatkul.Name = "statMatkul"
        statMatkul.Size = New Size(360, 118)
        statMatkul.TabIndex = 0
        statMatkul.Value = "0 Kelas"
        statMatkul.ValueColor = Color.FromArgb(0, 70, 132)
        '
        ' statResponden
        '
        statResponden.AccentColor = Color.FromArgb(5, 150, 105)
        statResponden.ActionText = "Rincian partisipasi"
        statResponden.Caption = "PARTISIPASI RESPONDEN"
        statResponden.Dock = DockStyle.Fill
        statResponden.Icon = IconKind.Users
        statResponden.Location = New Point(374, 0)
        statResponden.Margin = New Padding(0, 0, 14, 0)
        statResponden.Name = "statResponden"
        statResponden.Size = New Size(360, 118)
        statResponden.TabIndex = 1
        statResponden.Value = "0 / 0"
        statResponden.ValueColor = Color.FromArgb(5, 150, 105)
        '
        ' statSkor
        '
        statSkor.AccentColor = Color.FromArgb(217, 119, 6)
        statSkor.ActionText = "Detail penilaian"
        statSkor.Caption = "SKOR RATA-RATA EDOM"
        statSkor.Dock = DockStyle.Fill
        statSkor.Icon = IconKind.Star
        statSkor.Location = New Point(748, 0)
        statSkor.Margin = New Padding(0)
        statSkor.Name = "statSkor"
        statSkor.Size = New Size(374, 118)
        statSkor.TabIndex = 2
        statSkor.Value = "-"
        statSkor.ValueColor = Color.FromArgb(180, 83, 9)
        '
        ' cardProgress
        '
        cardProgress.BackColor = Color.White
        cardProgress.BorderColor = Color.FromArgb(226, 232, 240)
        cardProgress.BorderThickness = 1
        cardProgress.Controls.Add(barProgress)
        cardProgress.Controls.Add(hdrProgress)
        cardProgress.CornerRadius = 14
        cardProgress.Dock = DockStyle.Fill
        cardProgress.Location = New Point(0, 132)
        cardProgress.Margin = New Padding(0, 0, 0, 14)
        cardProgress.Name = "cardProgress"
        cardProgress.Padding = New Padding(22, 14, 22, 14)
        cardProgress.ShowShadow = False
        cardProgress.Size = New Size(1122, 100)
        cardProgress.TabIndex = 1
        '
        ' barProgress
        '
        barProgress.Dock = DockStyle.Fill
        barProgress.Location = New Point(22, 46)
        barProgress.Name = "barProgress"
        barProgress.Size = New Size(1078, 40)
        barProgress.TabIndex = 1
        '
        ' hdrProgress
        '
        hdrProgress.Dock = DockStyle.Top
        hdrProgress.Location = New Point(22, 14)
        hdrProgress.Name = "hdrProgress"
        hdrProgress.Size = New Size(1078, 32)
        hdrProgress.TabIndex = 0
        hdrProgress.Title = "Tingkat Partisipasi Responden EDOM"
        '
        ' cardList
        '
        cardList.BackColor = Color.White
        cardList.BorderColor = Color.FromArgb(226, 232, 240)
        cardList.BorderThickness = 1
        cardList.Controls.Add(gridPengampuan)
        cardList.Controls.Add(paginationBar)
        cardList.Controls.Add(hdrList)
        cardList.CornerRadius = 14
        cardList.Dock = DockStyle.Fill
        cardList.Location = New Point(0, 246)
        cardList.Margin = New Padding(0)
        cardList.Name = "cardList"
        cardList.Padding = New Padding(22, 16, 22, 12)
        cardList.ShowShadow = False
        cardList.Size = New Size(1122, 338)
        cardList.TabIndex = 2
        '
        ' hdrList
        '
        hdrList.Dock = DockStyle.Top
        hdrList.Location = New Point(22, 16)
        hdrList.Name = "hdrList"
        hdrList.SideIsLink = True
        hdrList.SideText = "Lihat Penilaian Lengkap"
        hdrList.Size = New Size(1078, 36)
        hdrList.TabIndex = 0
        hdrList.Title = "Ringkasan Evaluasi Mata Kuliah Diampu"
        '
        ' paginationBar
        '
        paginationBar.BackColor = Color.White
        paginationBar.Dock = DockStyle.Bottom
        paginationBar.Location = New Point(22, 280)
        paginationBar.Name = "paginationBar"
        paginationBar.Size = New Size(1078, 46)
        paginationBar.TabIndex = 2
        '
        ' gridPengampuan
        '
        gridPengampuan.Dock = DockStyle.Fill
        gridPengampuan.Location = New Point(22, 52)
        gridPengampuan.Name = "gridPengampuan"
        gridPengampuan.Size = New Size(1078, 228)
        gridPengampuan.TabIndex = 1
        '
        ' DasborDosenPage
        '
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        Controls.Add(tblMain)
        Controls.Add(pnlGreeting)
        Name = "DasborDosenPage"
        Padding = New Padding(28, 18, 28, 20)
        Size = New Size(1178, 684)
        pnlGreeting.ResumeLayout(False)
        pnlGreeting.PerformLayout()
        cardPeriodeBadge.ResumeLayout(False)
        tblMain.ResumeLayout(False)
        tblStats.ResumeLayout(False)
        cardProgress.ResumeLayout(False)
        cardList.ResumeLayout(False)
        CType(gridPengampuan, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlGreeting As Panel
    Friend WithEvents lblGreeting As Label
    Friend WithEvents lblGreetSub As Label
    Friend WithEvents cardPeriodeBadge As RoundedPanel
    Friend WithEvents lblPeriodePill As Label
    Friend WithEvents tblMain As TableLayoutPanel
    Friend WithEvents tblStats As TableLayoutPanel
    Friend WithEvents statMatkul As StatCard
    Friend WithEvents statResponden As StatCard
    Friend WithEvents statSkor As StatCard
    Friend WithEvents cardProgress As RoundedPanel
    Friend WithEvents hdrProgress As SectionHeader
    Friend WithEvents barProgress As SegmentBar
    Friend WithEvents cardList As RoundedPanel
    Friend WithEvents hdrList As SectionHeader
    Friend WithEvents gridPengampuan As DataGridView
    Friend WithEvents paginationBar As PaginationBar

End Class
