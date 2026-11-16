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
        tblMain = New TableLayoutPanel()
        tblStats = New TableLayoutPanel()
        statMatkul = New StatCard()
        statResponden = New StatCard()
        statSkor = New StatCard()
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
        tblMain.Location = New Point(28, 26)
        tblMain.Name = "tblMain"
        tblMain.RowCount = 3
        tblMain.RowStyles.Add(New RowStyle(SizeType.Absolute, 145F))
        tblMain.RowStyles.Add(New RowStyle(SizeType.Absolute, 137F))
        tblMain.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tblMain.Size = New Size(1470, 836)
        tblMain.TabIndex = 0
        ' 
        ' tblStats
        ' 
        tblStats.ColumnCount = 3
        tblStats.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33333F))
        tblStats.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33333F))
        tblStats.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33333F))
        tblStats.Controls.Add(statMatkul, 0, 0)
        tblStats.Controls.Add(statResponden, 1, 0)
        tblStats.Controls.Add(statSkor, 2, 0)
        tblStats.Dock = DockStyle.Fill
        tblStats.Location = New Point(0, 0)
        tblStats.Margin = New Padding(0, 0, 0, 17)
        tblStats.Name = "tblStats"
        tblStats.RowCount = 1
        tblStats.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tblStats.Size = New Size(1470, 128)
        tblStats.TabIndex = 0
        ' 
        ' statMatkul
        ' 
        statMatkul.AccentColor = Color.FromArgb(0, 70, 132)
        statMatkul.ActionText = "Lihat daftar"
        statMatkul.Caption = "Mata kuliah diampu semester ini"
        statMatkul.Dock = DockStyle.Fill
        statMatkul.Location = New Point(0, 0)
        statMatkul.Margin = New Padding(0, 0, 16, 0)
        statMatkul.Name = "statMatkul"
        statMatkul.Size = New Size(474, 128)
        statMatkul.TabIndex = 0
        statMatkul.ValueColor = Color.FromArgb(0, 70, 132)
        ' 
        ' statResponden
        ' 
        statResponden.AccentColor = Color.FromArgb(16, 185, 129)
        statResponden.ActionText = "Progres EDOM"
        statResponden.Caption = "Mahasiswa yang telah mengisi"
        statResponden.Dock = DockStyle.Fill
        statResponden.Location = New Point(490, 0)
        statResponden.Margin = New Padding(0, 0, 16, 0)
        statResponden.Name = "statResponden"
        statResponden.Size = New Size(474, 128)
        statResponden.TabIndex = 1
        statResponden.ValueColor = Color.FromArgb(21, 128, 61)
        ' 
        ' statSkor
        ' 
        statSkor.AccentColor = Color.FromArgb(245, 158, 11)
        statSkor.ActionText = "Detail hasil"
        statSkor.Caption = "Skor rata-rata evaluasi"
        statSkor.Dock = DockStyle.Fill
        statSkor.Location = New Point(980, 0)
        statSkor.Margin = New Padding(0)
        statSkor.Name = "statSkor"
        statSkor.Size = New Size(490, 128)
        statSkor.TabIndex = 2
        statSkor.ValueColor = Color.FromArgb(180, 83, 9)
        ' 
        ' cardProgress
        ' 
        cardProgress.Controls.Add(barProgress)
        cardProgress.Controls.Add(hdrProgress)
        cardProgress.Dock = DockStyle.Fill
        cardProgress.Location = New Point(0, 145)
        cardProgress.Margin = New Padding(0, 0, 0, 17)
        cardProgress.Name = "cardProgress"
        cardProgress.Padding = New Padding(20, 17, 20, 21)
        cardProgress.Size = New Size(1470, 120)
        cardProgress.TabIndex = 1
        ' 
        ' barProgress
        ' 
        barProgress.Dock = DockStyle.Fill
        barProgress.Location = New Point(20, 55)
        barProgress.Name = "barProgress"
        barProgress.Size = New Size(1430, 44)
        barProgress.TabIndex = 1
        ' 
        ' hdrProgress
        ' 
        hdrProgress.Dock = DockStyle.Top
        hdrProgress.Location = New Point(20, 17)
        hdrProgress.Name = "hdrProgress"
        hdrProgress.Size = New Size(1430, 38)
        hdrProgress.TabIndex = 0
        hdrProgress.Title = "Tingkat Partisipasi Responden EDOM"
        ' 
        ' cardList
        ' 
        cardList.Controls.Add(pnlRows)
        cardList.Controls.Add(hdrList)
        cardList.Dock = DockStyle.Fill
        cardList.Location = New Point(0, 282)
        cardList.Margin = New Padding(0)
        cardList.Name = "cardList"
        cardList.Padding = New Padding(20, 17, 20, 17)
        cardList.Size = New Size(1470, 554)
        cardList.TabIndex = 2
        ' 
        ' pnlRows
        ' 
        pnlRows.AutoScroll = True
        pnlRows.Dock = DockStyle.Fill
        pnlRows.Location = New Point(20, 55)
        pnlRows.Name = "pnlRows"
        pnlRows.Size = New Size(1430, 482)
        pnlRows.TabIndex = 1
        ' 
        ' hdrList
        ' 
        hdrList.Dock = DockStyle.Top
        hdrList.Location = New Point(20, 17)
        hdrList.Name = "hdrList"
        hdrList.SideIsLink = True
        hdrList.SideText = "Lihat Penilaian Lengkap ->"
        hdrList.Size = New Size(1430, 38)
        hdrList.TabIndex = 0
        hdrList.Title = "Daftar Mata Kuliah Diampu"
        ' 
        ' DasborDosenPage
        ' 
        AutoScaleDimensions = New SizeF(7F, 16F)
        AutoScaleMode = AutoScaleMode.Font
        Controls.Add(tblMain)
        Name = "DasborDosenPage"
        Padding = New Padding(28, 26, 28, 26)
        Size = New Size(1526, 888)
        tblMain.ResumeLayout(False)
        tblStats.ResumeLayout(False)
        cardProgress.ResumeLayout(False)
        cardList.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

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
    Friend WithEvents pnlRows As Panel

End Class
