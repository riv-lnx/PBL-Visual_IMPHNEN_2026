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
        tblStats.Margin = New Padding(0, 0, 0, 17)
        tblStats.Name = "tblStats"
        tblStats.RowCount = 1
        tblStats.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tblStats.Size = New Size(1470, 128)
        tblStats.TabIndex = 0
        ' 
        ' statMahasiswa
        ' 
        statMahasiswa.ActionText = "Kelola akun"
        statMahasiswa.Caption = "Mahasiswa aktif terdaftar"
        statMahasiswa.Dock = DockStyle.Fill
        statMahasiswa.Location = New Point(0, 0)
        statMahasiswa.Margin = New Padding(0, 0, 16, 0)
        statMahasiswa.Name = "statMahasiswa"
        statMahasiswa.Size = New Size(351, 128)
        statMahasiswa.TabIndex = 0
        ' 
        ' statDosen
        ' 
        statDosen.ActionText = "Data akademik"
        statDosen.Caption = "Dosen pengampu terdaftar"
        statDosen.Dock = DockStyle.Fill
        statDosen.Location = New Point(367, 0)
        statDosen.Margin = New Padding(0, 0, 16, 0)
        statDosen.Name = "statDosen"
        statDosen.Size = New Size(351, 128)
        statDosen.TabIndex = 1
        ' 
        ' statPengisian
        ' 
        statPengisian.ActionText = "Lihat rekap"
        statPengisian.Caption = "Tingkat partisipasi pengisian"
        statPengisian.Dock = DockStyle.Fill
        statPengisian.Location = New Point(734, 0)
        statPengisian.Margin = New Padding(0, 0, 16, 0)
        statPengisian.Name = "statPengisian"
        statPengisian.Size = New Size(351, 128)
        statPengisian.TabIndex = 2
        ' 
        ' statPeriode
        ' 
        statPeriode.ActionText = "Buka / Tutup"
        statPeriode.Caption = "Status periode akademik"
        statPeriode.Dock = DockStyle.Fill
        statPeriode.Location = New Point(1101, 0)
        statPeriode.Margin = New Padding(0)
        statPeriode.Name = "statPeriode"
        statPeriode.Size = New Size(369, 128)
        statPeriode.TabIndex = 3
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
        hdrProgress.Title = "Progres Partisipasi Pengisian EDOM"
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
        hdrList.SideText = "Lihat Semua Hasil ->"
        hdrList.Size = New Size(1430, 38)
        hdrList.TabIndex = 0
        hdrList.Title = "Rekapitulasi Pengisian per Pengampuan Dosen"
        ' 
        ' DasborAdminPage
        ' 
        AutoScaleDimensions = New SizeF(7F, 16F)
        AutoScaleMode = AutoScaleMode.Font
        Controls.Add(tblMain)
        Name = "DasborAdminPage"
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
    Friend WithEvents statMahasiswa As StatCard
    Friend WithEvents statDosen As StatCard
    Friend WithEvents statPengisian As StatCard
    Friend WithEvents statPeriode As StatCard
    Friend WithEvents cardProgress As RoundedPanel
    Friend WithEvents hdrProgress As SectionHeader
    Friend WithEvents barProgress As SegmentBar
    Friend WithEvents cardList As RoundedPanel
    Friend WithEvents hdrList As SectionHeader
    Friend WithEvents pnlRows As Panel

End Class
