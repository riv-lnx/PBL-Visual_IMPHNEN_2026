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
        tblMain = New TableLayoutPanel()
        tblStats = New TableLayoutPanel()
        statBelum = New StatCard()
        statDraft = New StatCard()
        statSelesai = New StatCard()
        cardProgress = New RoundedPanel()
        barProgress = New SegmentBar()
        hdrProgress = New SectionHeader()
        cardList = New RoundedPanel()
        pnlRows = New Panel()
        hdrList = New SectionHeader()
        tblMain.SuspendLayout()
        tblStats.SuspendLayout()
        cardProgress.SuspendLayout()
        cardList.SuspendLayout()
        SuspendLayout()
        ' 
        ' tblMain
        ' 
        tblMain.ColumnCount = 1
        tblMain.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tblMain.Controls.Add(tblStats, 0, 0)
        tblMain.Controls.Add(cardProgress, 0, 1)
        tblMain.Controls.Add(cardList, 0, 2)
        tblMain.Dock = DockStyle.Fill
        tblMain.Location = New Point(28, 24)
        tblMain.Name = "tblMain"
        tblMain.RowCount = 3
        tblMain.RowStyles.Add(New RowStyle(SizeType.Absolute, 136F))
        tblMain.RowStyles.Add(New RowStyle(SizeType.Absolute, 128F))
        tblMain.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tblMain.Size = New Size(1470, 599)
        tblMain.TabIndex = 0
        ' 
        ' tblStats
        ' 
        tblStats.ColumnCount = 3
        tblStats.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33F))
        tblStats.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33F))
        tblStats.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.34F))
        tblStats.Controls.Add(statBelum, 0, 0)
        tblStats.Controls.Add(statDraft, 1, 0)
        tblStats.Controls.Add(statSelesai, 2, 0)
        tblStats.Dock = DockStyle.Fill
        tblStats.Location = New Point(0, 0)
        tblStats.Margin = New Padding(0, 0, 0, 16)
        tblStats.Name = "tblStats"
        tblStats.RowCount = 1
        tblStats.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tblStats.Size = New Size(1470, 120)
        tblStats.TabIndex = 0
        ' 
        ' statBelum
        ' 
        statBelum.AccentColor = Color.FromArgb(239, 68, 68)
        statBelum.ActionText = "Isi sekarang"
        statBelum.Caption = "Dosen belum dievaluasi"
        statBelum.Dock = DockStyle.Fill
        statBelum.Location = New Point(0, 0)
        statBelum.Margin = New Padding(0, 0, 16, 0)
        statBelum.Name = "statBelum"
        statBelum.Size = New Size(473, 120)
        statBelum.TabIndex = 0
        statBelum.ValueColor = Color.FromArgb(185, 28, 28)
        ' 
        ' statDraft
        ' 
        statDraft.AccentColor = Color.FromArgb(245, 158, 11)
        statDraft.ActionText = "Lanjutkan"
        statDraft.Caption = "Evaluasi tersimpan sebagai draft"
        statDraft.Dock = DockStyle.Fill
        statDraft.Location = New Point(489, 0)
        statDraft.Margin = New Padding(0, 0, 16, 0)
        statDraft.Name = "statDraft"
        statDraft.Size = New Size(473, 120)
        statDraft.TabIndex = 1
        statDraft.ValueColor = Color.FromArgb(180, 83, 9)
        ' 
        ' statSelesai
        ' 
        statSelesai.AccentColor = Color.FromArgb(16, 185, 129)
        statSelesai.ActionText = "Lihat riwayat"
        statSelesai.Caption = "Evaluasi sudah dikirim"
        statSelesai.Dock = DockStyle.Fill
        statSelesai.Location = New Point(978, 0)
        statSelesai.Margin = New Padding(0)
        statSelesai.Name = "statSelesai"
        statSelesai.Size = New Size(492, 120)
        statSelesai.TabIndex = 2
        statSelesai.ValueColor = Color.FromArgb(21, 128, 61)
        ' 
        ' cardProgress
        ' 
        cardProgress.BackColor = Color.White
        cardProgress.BorderColor = Color.FromArgb(CByte(226), CByte(230), CByte(235))
        cardProgress.BorderThickness = 1
        cardProgress.Controls.Add(barProgress)
        cardProgress.Controls.Add(hdrProgress)
        cardProgress.CornerRadius = 12
        cardProgress.Dock = DockStyle.Fill
        cardProgress.Location = New Point(0, 136)
        cardProgress.Margin = New Padding(0, 0, 0, 16)
        cardProgress.Name = "cardProgress"
        cardProgress.Padding = New Padding(20, 16, 20, 12)
        cardProgress.Size = New Size(1470, 112)
        cardProgress.TabIndex = 1
        ' 
        ' barProgress
        ' 
        barProgress.Dock = DockStyle.Fill
        barProgress.Location = New Point(20, 50)
        barProgress.Name = "barProgress"
        barProgress.Size = New Size(1430, 50)
        barProgress.TabIndex = 1
        ' 
        ' hdrProgress
        ' 
        hdrProgress.Dock = DockStyle.Top
        hdrProgress.Location = New Point(20, 16)
        hdrProgress.Name = "hdrProgress"
        hdrProgress.Size = New Size(1430, 34)
        hdrProgress.TabIndex = 0
        hdrProgress.Title = "Progres pengisian"
        ' 
        ' cardList
        ' 
        cardList.BackColor = Color.White
        cardList.BorderColor = Color.FromArgb(CByte(226), CByte(230), CByte(235))
        cardList.BorderThickness = 1
        cardList.Controls.Add(pnlRows)
        cardList.Controls.Add(hdrList)
        cardList.CornerRadius = 12
        cardList.Dock = DockStyle.Fill
        cardList.Location = New Point(0, 264)
        cardList.Margin = New Padding(0)
        cardList.Name = "cardList"
        cardList.Padding = New Padding(20, 16, 20, 12)
        cardList.Size = New Size(1470, 335)
        cardList.TabIndex = 2
        ' 
        ' pnlRows
        ' 
        pnlRows.AutoScroll = True
        pnlRows.BackColor = Color.White
        pnlRows.Dock = DockStyle.Fill
        pnlRows.Location = New Point(20, 56)
        pnlRows.Name = "pnlRows"
        pnlRows.Size = New Size(1430, 267)
        pnlRows.TabIndex = 1
        ' 
        ' hdrList
        ' 
        hdrList.Dock = DockStyle.Top
        hdrList.Location = New Point(20, 16)
        hdrList.Name = "hdrList"
        hdrList.SideIsLink = True
        hdrList.SideText = "Buka Isi EDOM"
        hdrList.Size = New Size(1430, 40)
        hdrList.TabIndex = 0
        hdrList.Title = "Dosen yang perlu dievaluasi"
        ' 
        ' DasborMahasiswaPage
        ' 
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        Controls.Add(tblMain)
        Name = "DasborMahasiswaPage"
        Padding = New Padding(28, 24, 28, 24)
        Size = New Size(1526, 647)
        tblMain.ResumeLayout(False)
        tblStats.ResumeLayout(False)
        cardProgress.ResumeLayout(False)
        cardList.ResumeLayout(False)
        ResumeLayout(False)

    End Sub

    Friend WithEvents tblMain As TableLayoutPanel
    Friend WithEvents tblStats As TableLayoutPanel
    Friend WithEvents statBelum As StatCard
    Friend WithEvents statDraft As StatCard
    Friend WithEvents statSelesai As StatCard
    Friend WithEvents cardProgress As RoundedPanel
    Friend WithEvents barProgress As SegmentBar
    Friend WithEvents hdrProgress As SectionHeader
    Friend WithEvents cardList As RoundedPanel
    Friend WithEvents pnlRows As Panel
    Friend WithEvents hdrList As SectionHeader

End Class
