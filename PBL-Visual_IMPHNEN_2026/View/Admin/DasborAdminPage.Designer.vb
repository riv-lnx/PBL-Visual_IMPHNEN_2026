<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class DasborAdminPage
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
        btnAturPeriode = New RoundedButton()
        tblMain = New TableLayoutPanel()
        tblStats = New TableLayoutPanel()
        statMahasiswa = New StatCard()
        statDosen = New StatCard()
        statPengisian = New StatCard()
        statPeriode = New StatCard()
        cardProgress = New RoundedPanel()
        barProgress = New SegmentBar()
        hdrProgress = New SectionHeader()
        cardList = New RoundedPanel()
        hdrList = New SectionHeader()
        gridMonitoring = New DataGridView()
        paginationBar = New PaginationBar()
        pnlGreeting.SuspendLayout()
        cardPeriodeBadge.SuspendLayout()
        tblMain.SuspendLayout()
        tblStats.SuspendLayout()
        cardProgress.SuspendLayout()
        cardList.SuspendLayout()
        CType(gridMonitoring, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        '
        ' pnlGreeting
        '
        pnlGreeting.BackColor = Color.Transparent
        pnlGreeting.Controls.Add(btnAturPeriode)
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
        lblGreeting.Text = "Selamat Datang, Admin"
        '
        ' lblGreetSub
        '
        lblGreetSub.AutoSize = True
        lblGreetSub.Font = New Font("Segoe UI", 9.0F)
        lblGreetSub.ForeColor = Color.FromArgb(100, 116, 139)
        lblGreetSub.Location = New Point(2, 33)
        lblGreetSub.Name = "lblGreetSub"
        lblGreetSub.Size = New Size(420, 16)
        lblGreetSub.TabIndex = 1
        lblGreetSub.Text = "Pantau tingkat partisipasi mahasiswa, status jadwal EDOM, dan kelas prioritas"
        '
        ' cardPeriodeBadge
        '
        cardPeriodeBadge.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        cardPeriodeBadge.BackColor = Color.FromArgb(232, 241, 250)
        cardPeriodeBadge.BorderColor = Color.FromArgb(191, 219, 254)
        cardPeriodeBadge.BorderThickness = 1
        cardPeriodeBadge.Controls.Add(lblPeriodePill)
        cardPeriodeBadge.CornerRadius = 10
        cardPeriodeBadge.Location = New Point(686, 6)
        cardPeriodeBadge.Name = "cardPeriodeBadge"
        cardPeriodeBadge.ShowShadow = False
        cardPeriodeBadge.Size = New Size(280, 40)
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
        lblPeriodePill.Size = New Size(280, 40)
        lblPeriodePill.TabIndex = 0
        lblPeriodePill.Text = "Tahun Ajaran: -"
        lblPeriodePill.TextAlign = ContentAlignment.MiddleCenter
        '
        ' btnAturPeriode
        '
        btnAturPeriode.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnAturPeriode.BackColor = Color.White
        btnAturPeriode.BorderColor = Color.FromArgb(0, 70, 132)
        btnAturPeriode.BorderThickness = 1
        btnAturPeriode.CornerRadius = 10
        btnAturPeriode.Font = New Font("Segoe UI", 8.75F, FontStyle.Bold)
        btnAturPeriode.ForeColor = Color.FromArgb(0, 70, 132)
        btnAturPeriode.Icon = IconKind.Calendar
        btnAturPeriode.Location = New Point(976, 6)
        btnAturPeriode.Name = "btnAturPeriode"
        btnAturPeriode.ShowShadow = False
        btnAturPeriode.Size = New Size(146, 40)
        btnAturPeriode.TabIndex = 3
        btnAturPeriode.Text = "Atur Status EDOM"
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
        tblStats.ColumnCount = 4
        tblStats.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25F))
        tblStats.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25F))
        tblStats.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25F))
        tblStats.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25F))
        tblStats.Controls.Add(statMahasiswa, 0, 0)
        tblStats.Controls.Add(statDosen, 1, 0)
        tblStats.Controls.Add(statPengisian, 2, 0)
        tblStats.Controls.Add(statPeriode, 3, 0)
        tblStats.Dock = DockStyle.Fill
        tblStats.Location = New Point(0, 0)
        tblStats.Margin = New Padding(0, 0, 0, 14)
        tblStats.Name = "tblStats"
        tblStats.RowCount = 1
        tblStats.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tblStats.Size = New Size(1122, 118)
        tblStats.TabIndex = 0
        '
        ' statMahasiswa
        '
        statMahasiswa.AccentColor = Color.FromArgb(0, 70, 132)
        statMahasiswa.ActionText = "Kelola mahasiswa"
        statMahasiswa.Caption = "MAHASISWA AKTIF"
        statMahasiswa.Dock = DockStyle.Fill
        statMahasiswa.Icon = IconKind.Users
        statMahasiswa.Location = New Point(0, 0)
        statMahasiswa.Margin = New Padding(0, 0, 14, 0)
        statMahasiswa.Name = "statMahasiswa"
        statMahasiswa.Size = New Size(266, 118)
        statMahasiswa.TabIndex = 0
        statMahasiswa.Value = "0"
        '
        ' statDosen
        '
        statDosen.AccentColor = Color.FromArgb(0, 166, 166)
        statDosen.ActionText = "Kelola dosen"
        statDosen.Caption = "DOSEN PENGAMPU"
        statDosen.Dock = DockStyle.Fill
        statDosen.Icon = IconKind.School
        statDosen.Location = New Point(280, 0)
        statDosen.Margin = New Padding(0, 0, 14, 0)
        statDosen.Name = "statDosen"
        statDosen.Size = New Size(266, 118)
        statDosen.TabIndex = 1
        statDosen.Value = "0"
        '
        ' statPengisian
        '
        statPengisian.AccentColor = Color.FromArgb(5, 150, 105)
        statPengisian.ActionText = "Lihat hasil EDOM"
        statPengisian.Caption = "PARTISIPASI EDOM"
        statPengisian.Dock = DockStyle.Fill
        statPengisian.Icon = IconKind.Report
        statPengisian.Location = New Point(560, 0)
        statPengisian.Margin = New Padding(0, 0, 14, 0)
        statPengisian.Name = "statPengisian"
        statPengisian.Size = New Size(266, 118)
        statPengisian.TabIndex = 2
        statPengisian.Value = "0%"
        statPengisian.ValueColor = Color.FromArgb(5, 150, 105)
        '
        ' statPeriode
        '
        statPeriode.AccentColor = Color.FromArgb(217, 119, 6)
        statPeriode.ActionText = "Buka / Tutup EDOM"
        statPeriode.Caption = "STATUS PERIODE EDOM"
        statPeriode.Dock = DockStyle.Fill
        statPeriode.Icon = IconKind.Calendar
        statPeriode.Location = New Point(840, 0)
        statPeriode.Margin = New Padding(0)
        statPeriode.Name = "statPeriode"
        statPeriode.Size = New Size(282, 118)
        statPeriode.TabIndex = 3
        statPeriode.Value = "-"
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
        hdrProgress.Title = "Progres Partisipasi Pengisian EDOM"
        '
        ' cardList
        '
        cardList.BackColor = Color.White
        cardList.BorderColor = Color.FromArgb(226, 232, 240)
        cardList.BorderThickness = 1
        cardList.Controls.Add(gridMonitoring)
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
        hdrList.SideText = "Lihat Semua Hasil"
        hdrList.Size = New Size(1078, 36)
        hdrList.TabIndex = 0
        hdrList.Title = "Prioritas Monitoring Pengisian per Pengampuan"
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
        ' gridMonitoring
        '
        gridMonitoring.Dock = DockStyle.Fill
        gridMonitoring.Location = New Point(22, 52)
        gridMonitoring.Name = "gridMonitoring"
        gridMonitoring.Size = New Size(1078, 228)
        gridMonitoring.TabIndex = 1
        '
        ' DasborAdminPage
        '
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        Controls.Add(tblMain)
        Controls.Add(pnlGreeting)
        Name = "DasborAdminPage"
        Padding = New Padding(28, 18, 28, 20)
        Size = New Size(1178, 684)
        pnlGreeting.ResumeLayout(False)
        pnlGreeting.PerformLayout()
        cardPeriodeBadge.ResumeLayout(False)
        tblMain.ResumeLayout(False)
        tblStats.ResumeLayout(False)
        cardProgress.ResumeLayout(False)
        cardList.ResumeLayout(False)
        CType(gridMonitoring, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlGreeting As Panel
    Friend WithEvents lblGreeting As Label
    Friend WithEvents lblGreetSub As Label
    Friend WithEvents cardPeriodeBadge As RoundedPanel
    Friend WithEvents lblPeriodePill As Label
    Friend WithEvents btnAturPeriode As RoundedButton
    Friend WithEvents tblMain As TableLayoutPanel
    Friend WithEvents tblStats As TableLayoutPanel
    Friend WithEvents statMahasiswa As StatCard
    Friend WithEvents statDosen As StatCard
    Friend WithEvents statPengisian As StatCard
    Friend WithEvents statPeriode As StatCard
    Friend WithEvents cardProgress As RoundedPanel
    Friend WithEvents hdrProgress As SectionHeader
    Friend WithEvents barProgress As SegmentBar
    Friend WithEvents cardList As RoundedPanel
    Friend WithEvents hdrList As SectionHeader
    Friend WithEvents gridMonitoring As DataGridView
    Friend WithEvents paginationBar As PaginationBar

End Class
