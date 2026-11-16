<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class RiwayatPage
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
        statTotalRiwayat = New StatCard()
        statStatus = New StatCard()
        cardRiwayat = New RoundedPanel()
        pnlSearch = New Panel()
        txtCari = New TextBox()
        lblCari = New Label()
        gridRiwayat = New DataGridView()
        hdrRiwayat = New SectionHeader()
        tblMain.SuspendLayout()
        tblStats.SuspendLayout()
        cardRiwayat.SuspendLayout()
        pnlSearch.SuspendLayout()
        CType(gridRiwayat, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' tblMain
        ' 
        tblMain.ColumnCount = 1
        tblMain.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tblMain.Controls.Add(tblStats, 0, 0)
        tblMain.Controls.Add(cardRiwayat, 0, 1)
        tblMain.Dock = DockStyle.Fill
        tblMain.Location = New Point(28, 20)
        tblMain.Name = "tblMain"
        tblMain.RowCount = 2
        tblMain.RowStyles.Add(New RowStyle(SizeType.Absolute, 116F))
        tblMain.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tblMain.Size = New Size(1470, 607)
        tblMain.TabIndex = 0
        ' 
        ' tblStats
        ' 
        tblStats.ColumnCount = 2
        tblStats.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50F))
        tblStats.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50F))
        tblStats.Controls.Add(statTotalRiwayat, 0, 0)
        tblStats.Controls.Add(statStatus, 1, 0)
        tblStats.Dock = DockStyle.Fill
        tblStats.Location = New Point(0, 0)
        tblStats.Margin = New Padding(0, 0, 0, 14)
        tblStats.Name = "tblStats"
        tblStats.RowCount = 1
        tblStats.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tblStats.Size = New Size(1470, 102)
        tblStats.TabIndex = 0
        ' 
        ' statTotalRiwayat
        ' 
        statTotalRiwayat.AccentColor = Color.FromArgb(16, 185, 129)
        statTotalRiwayat.Caption = "Total kuesioner evaluasi yang telah diselesaikan"
        statTotalRiwayat.Dock = DockStyle.Fill
        statTotalRiwayat.Location = New Point(0, 0)
        statTotalRiwayat.Margin = New Padding(0, 0, 14, 0)
        statTotalRiwayat.Name = "statTotalRiwayat"
        statTotalRiwayat.Size = New Size(721, 102)
        statTotalRiwayat.TabIndex = 0
        statTotalRiwayat.Value = "0 Evaluasi"
        statTotalRiwayat.ValueColor = Color.FromArgb(21, 128, 61)
        ' 
        ' statStatus
        ' 
        statStatus.AccentColor = Color.FromArgb(0, 70, 132)
        statStatus.Caption = "Status pengisian EDOM Anda pada semester aktif"
        statStatus.Dock = DockStyle.Fill
        statStatus.Location = New Point(735, 0)
        statStatus.Margin = New Padding(0)
        statStatus.Name = "statStatus"
        statStatus.Size = New Size(735, 102)
        statStatus.TabIndex = 1
        statStatus.Value = "Tersimpan di Sistem"
        statStatus.ValueColor = Color.FromArgb(0, 70, 132)
        ' 
        ' cardRiwayat
        ' 
        cardRiwayat.BackColor = Color.White
        cardRiwayat.BorderColor = Color.FromArgb(226, 230, 235)
        cardRiwayat.BorderThickness = 1
        cardRiwayat.Controls.Add(gridRiwayat)
        cardRiwayat.Controls.Add(pnlSearch)
        cardRiwayat.Controls.Add(hdrRiwayat)
        cardRiwayat.CornerRadius = 12
        cardRiwayat.Dock = DockStyle.Fill
        cardRiwayat.Location = New Point(0, 116)
        cardRiwayat.Name = "cardRiwayat"
        cardRiwayat.Padding = New Padding(20, 14, 20, 14)
        cardRiwayat.Size = New Size(1470, 491)
        cardRiwayat.TabIndex = 1
        ' 
        ' pnlSearch
        ' 
        pnlSearch.Controls.Add(txtCari)
        pnlSearch.Controls.Add(lblCari)
        pnlSearch.Dock = DockStyle.Top
        pnlSearch.Location = New Point(20, 50)
        pnlSearch.Name = "pnlSearch"
        pnlSearch.Padding = New Padding(0, 4, 0, 10)
        pnlSearch.Size = New Size(1430, 36)
        pnlSearch.TabIndex = 1
        ' 
        ' txtCari
        ' 
        txtCari.Font = New Font("Arial", 9.5F)
        txtCari.Location = New Point(110, 4)
        txtCari.Name = "txtCari"
        txtCari.PlaceholderText = "Cari berdasarkan nama dosen atau mata kuliah..."
        txtCari.Size = New Size(360, 22)
        txtCari.TabIndex = 1
        ' 
        ' lblCari
        ' 
        lblCari.AutoSize = True
        lblCari.Font = New Font("Arial", 9.25F, FontStyle.Bold)
        lblCari.ForeColor = Color.FromArgb(96, 106, 119)
        lblCari.Location = New Point(0, 7)
        lblCari.Name = "lblCari"
        lblCari.Size = New Size(102, 16)
        lblCari.TabIndex = 0
        lblCari.Text = "Filter Riwayat:"
        ' 
        ' gridRiwayat
        ' 
        gridRiwayat.Dock = DockStyle.Fill
        gridRiwayat.Location = New Point(20, 86)
        gridRiwayat.Name = "gridRiwayat"
        gridRiwayat.Size = New Size(1430, 391)
        gridRiwayat.TabIndex = 2
        ' 
        ' hdrRiwayat
        ' 
        hdrRiwayat.Dock = DockStyle.Top
        hdrRiwayat.Location = New Point(20, 14)
        hdrRiwayat.Name = "hdrRiwayat"
        hdrRiwayat.Size = New Size(1430, 36)
        hdrRiwayat.TabIndex = 0
        hdrRiwayat.Title = "Daftar Evaluasi Dosen yang Pernah Dikirim"
        ' 
        ' RiwayatPage
        ' 
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        Controls.Add(tblMain)
        Name = "RiwayatPage"
        Padding = New Padding(28, 20, 28, 20)
        Size = New Size(1526, 647)
        tblMain.ResumeLayout(False)
        tblStats.ResumeLayout(False)
        cardRiwayat.ResumeLayout(False)
        pnlSearch.ResumeLayout(False)
        pnlSearch.PerformLayout()
        CType(gridRiwayat, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents tblMain As TableLayoutPanel
    Friend WithEvents tblStats As TableLayoutPanel
    Friend WithEvents statTotalRiwayat As StatCard
    Friend WithEvents statStatus As StatCard
    Friend WithEvents cardRiwayat As RoundedPanel
    Friend WithEvents pnlSearch As Panel
    Friend WithEvents lblCari As Label
    Friend WithEvents txtCari As TextBox
    Friend WithEvents gridRiwayat As DataGridView
    Friend WithEvents hdrRiwayat As SectionHeader

End Class
