<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class DasborMahasiswaPage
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
        btnIsiSekarang = New RoundedButton()
        tblMain = New TableLayoutPanel()
        tblStats = New TableLayoutPanel()
        statBelum = New StatCard()
        statDraft = New StatCard()
        statSelesai = New StatCard()
        cardProgress = New RoundedPanel()
        barProgress = New SegmentBar()
        hdrProgress = New SectionHeader()
        cardList = New RoundedPanel()
        hdrList = New SectionHeader()
        gridTugas = New DataGridView()
        paginationBar = New PaginationBar()
        pnlGreeting.SuspendLayout()
        cardPeriodeBadge.SuspendLayout()
        tblMain.SuspendLayout()
        tblStats.SuspendLayout()
        cardProgress.SuspendLayout()
        cardList.SuspendLayout()
        CType(gridTugas, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        '
        ' pnlGreeting
        '
        pnlGreeting.BackColor = Color.Transparent
        pnlGreeting.Controls.Add(btnIsiSekarang)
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
        lblGreeting.Size = New Size(280, 31)
        lblGreeting.TabIndex = 0
        lblGreeting.Text = "Selamat Datang, Mahasiswa"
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
        lblGreetSub.Text = "Selesaikan evaluasi dosen mata kuliah Anda pada semester aktif secara anonim"
        '
        ' cardPeriodeBadge
        '
        cardPeriodeBadge.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        cardPeriodeBadge.BackColor = Color.FromArgb(232, 241, 250)
        cardPeriodeBadge.BorderColor = Color.FromArgb(191, 219, 254)
        cardPeriodeBadge.BorderThickness = 1
        cardPeriodeBadge.Controls.Add(lblPeriodePill)
        cardPeriodeBadge.CornerRadius = 10
        cardPeriodeBadge.Location = New Point(682, 6)
        cardPeriodeBadge.Name = "cardPeriodeBadge"
        cardPeriodeBadge.ShowShadow = False
        cardPeriodeBadge.Size = New Size(274, 40)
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
        lblPeriodePill.Size = New Size(274, 40)
        lblPeriodePill.TabIndex = 0
        lblPeriodePill.Text = "Tahun Ajaran: -"
        lblPeriodePill.TextAlign = ContentAlignment.MiddleCenter
        '
        ' btnIsiSekarang
        '
        btnIsiSekarang.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnIsiSekarang.BackColor = Color.FromArgb(0, 70, 132)
        btnIsiSekarang.CornerRadius = 10
        btnIsiSekarang.Font = New Font("Segoe UI", 8.75F, FontStyle.Bold)
        btnIsiSekarang.ForeColor = Color.White
        btnIsiSekarang.Icon = IconKind.Edit
        btnIsiSekarang.Location = New Point(966, 6)
        btnIsiSekarang.Name = "btnIsiSekarang"
        btnIsiSekarang.ShowShadow = False
        btnIsiSekarang.Size = New Size(156, 40)
        btnIsiSekarang.TabIndex = 3
        btnIsiSekarang.Text = "Isi EDOM Sekarang"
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
        tblStats.Controls.Add(statBelum, 0, 0)
        tblStats.Controls.Add(statDraft, 1, 0)
        tblStats.Controls.Add(statSelesai, 2, 0)
        tblStats.Dock = DockStyle.Fill
        tblStats.Location = New Point(0, 0)
        tblStats.Margin = New Padding(0, 0, 0, 14)
        tblStats.Name = "tblStats"
        tblStats.RowCount = 1
        tblStats.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tblStats.Size = New Size(1122, 118)
        tblStats.TabIndex = 0
        '
        ' statBelum
        '
        statBelum.AccentColor = Color.FromArgb(220, 53, 69)
        statBelum.ActionText = "Isi sekarang"
        statBelum.Caption = "BELUM DIEVALUASI"
        statBelum.Dock = DockStyle.Fill
        statBelum.Icon = IconKind.Checklist
        statBelum.Location = New Point(0, 0)
        statBelum.Margin = New Padding(0, 0, 14, 0)
        statBelum.Name = "statBelum"
        statBelum.Size = New Size(360, 118)
        statBelum.TabIndex = 0
        statBelum.Value = "0"
        statBelum.ValueColor = Color.FromArgb(185, 28, 28)
        '
        ' statDraft
        '
        statDraft.AccentColor = Color.FromArgb(217, 119, 6)
        statDraft.ActionText = "Lanjutkan draft"
        statDraft.Caption = "DRAFT TERSIMPAN"
        statDraft.Dock = DockStyle.Fill
        statDraft.Icon = IconKind.Edit
        statDraft.Location = New Point(374, 0)
        statDraft.Margin = New Padding(0, 0, 14, 0)
        statDraft.Name = "statDraft"
        statDraft.Size = New Size(360, 118)
        statDraft.TabIndex = 1
        statDraft.Value = "0"
        statDraft.ValueColor = Color.FromArgb(180, 83, 9)
        '
        ' statSelesai
        '
        statSelesai.AccentColor = Color.FromArgb(5, 150, 105)
        statSelesai.ActionText = "Lihat riwayat"
        statSelesai.Caption = "EVALUASI SELESAI"
        statSelesai.Dock = DockStyle.Fill
        statSelesai.Icon = IconKind.Check
        statSelesai.Location = New Point(748, 0)
        statSelesai.Margin = New Padding(0)
        statSelesai.Name = "statSelesai"
        statSelesai.Size = New Size(374, 118)
        statSelesai.TabIndex = 2
        statSelesai.Value = "0"
        statSelesai.ValueColor = Color.FromArgb(5, 150, 105)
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
        hdrProgress.Title = "Progres Pengisian EDOM Anda"
        '
        ' cardList
        '
        cardList.BackColor = Color.White
        cardList.BorderColor = Color.FromArgb(226, 232, 240)
        cardList.BorderThickness = 1
        cardList.Controls.Add(gridTugas)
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
        hdrList.SideText = "Buka Isi EDOM"
        hdrList.Size = New Size(1078, 36)
        hdrList.TabIndex = 0
        hdrList.Title = "Daftar Dosen yang Perlu Dievaluasi"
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
        ' gridTugas
        '
        gridTugas.Dock = DockStyle.Fill
        gridTugas.Location = New Point(22, 52)
        gridTugas.Name = "gridTugas"
        gridTugas.Size = New Size(1078, 228)
        gridTugas.TabIndex = 1
        '
        ' DasborMahasiswaPage
        '
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        Controls.Add(tblMain)
        Controls.Add(pnlGreeting)
        Name = "DasborMahasiswaPage"
        Padding = New Padding(28, 18, 28, 20)
        Size = New Size(1178, 684)
        pnlGreeting.ResumeLayout(False)
        pnlGreeting.PerformLayout()
        cardPeriodeBadge.ResumeLayout(False)
        tblMain.ResumeLayout(False)
        tblStats.ResumeLayout(False)
        cardProgress.ResumeLayout(False)
        cardList.ResumeLayout(False)
        CType(gridTugas, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlGreeting As Panel
    Friend WithEvents lblGreeting As Label
    Friend WithEvents lblGreetSub As Label
    Friend WithEvents cardPeriodeBadge As RoundedPanel
    Friend WithEvents lblPeriodePill As Label
    Friend WithEvents btnIsiSekarang As RoundedButton
    Friend WithEvents tblMain As TableLayoutPanel
    Friend WithEvents tblStats As TableLayoutPanel
    Friend WithEvents statBelum As StatCard
    Friend WithEvents statDraft As StatCard
    Friend WithEvents statSelesai As StatCard
    Friend WithEvents cardProgress As RoundedPanel
    Friend WithEvents hdrProgress As SectionHeader
    Friend WithEvents barProgress As SegmentBar
    Friend WithEvents cardList As RoundedPanel
    Friend WithEvents hdrList As SectionHeader
    Friend WithEvents gridTugas As DataGridView
    Friend WithEvents paginationBar As PaginationBar

End Class
