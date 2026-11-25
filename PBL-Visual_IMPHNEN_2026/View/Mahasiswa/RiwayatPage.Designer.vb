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
        pnlTopHeader = New Panel()
        lblPageHeading = New Label()
        lblPageDesc = New Label()
        tblStats = New TableLayoutPanel()
        statTotalRiwayat = New StatCard()
        statStatus = New StatCard()
        cardRiwayat = New RoundedPanel()
        pnlSearchRow = New Panel()
        txtCari = New ModernInputBox()
        btnCari = New RoundedButton()
        gridRiwayat = New DataGridView()
        paginationBar = New PaginationBar()
        pnlTopHeader.SuspendLayout()
        tblStats.SuspendLayout()
        cardRiwayat.SuspendLayout()
        pnlSearchRow.SuspendLayout()
        CType(gridRiwayat, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        '
        ' pnlTopHeader
        '
        pnlTopHeader.BackColor = Color.Transparent
        pnlTopHeader.Controls.Add(lblPageDesc)
        pnlTopHeader.Controls.Add(lblPageHeading)
        pnlTopHeader.Dock = DockStyle.Top
        pnlTopHeader.Location = New Point(28, 18)
        pnlTopHeader.Name = "pnlTopHeader"
        pnlTopHeader.Size = New Size(1122, 58)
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
        lblPageHeading.Text = "Riwayat Evaluasi EDOM"
        '
        ' lblPageDesc
        '
        lblPageDesc.AutoSize = True
        lblPageDesc.Font = New Font("Segoe UI", 9.0F)
        lblPageDesc.ForeColor = Color.FromArgb(100, 116, 139)
        lblPageDesc.Location = New Point(2, 32)
        lblPageDesc.Name = "lblPageDesc"
        lblPageDesc.Size = New Size(420, 16)
        lblPageDesc.TabIndex = 1
        lblPageDesc.Text = "Daftar evaluasi dosen yang telah berhasil Anda kirimkan di seluruh periode akademik"
        '
        ' tblStats
        '
        tblStats.BackColor = Color.Transparent
        tblStats.ColumnCount = 2
        tblStats.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50F))
        tblStats.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50F))
        tblStats.Controls.Add(statTotalRiwayat, 0, 0)
        tblStats.Controls.Add(statStatus, 1, 0)
        tblStats.Dock = DockStyle.Top
        tblStats.Location = New Point(28, 76)
        tblStats.Name = "tblStats"
        tblStats.Padding = New Padding(0, 4, 0, 14)
        tblStats.RowCount = 1
        tblStats.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tblStats.Size = New Size(1122, 122)
        tblStats.TabIndex = 1
        '
        ' statTotalRiwayat
        '
        statTotalRiwayat.AccentColor = Color.FromArgb(5, 150, 105)
        statTotalRiwayat.Caption = "EVALUASI SELESAI"
        statTotalRiwayat.Dock = DockStyle.Fill
        statTotalRiwayat.Icon = IconKind.Check
        statTotalRiwayat.Location = New Point(0, 4)
        statTotalRiwayat.Margin = New Padding(0, 0, 14, 0)
        statTotalRiwayat.Name = "statTotalRiwayat"
        statTotalRiwayat.Size = New Size(547, 104)
        statTotalRiwayat.Subtitle = "Total kuesioner evaluasi berhasil dikirim"
        statTotalRiwayat.TabIndex = 0
        statTotalRiwayat.Value = "0 Evaluasi"
        statTotalRiwayat.ValueColor = Color.FromArgb(5, 150, 105)
        '
        ' statStatus
        '
        statStatus.AccentColor = Color.FromArgb(0, 70, 132)
        statStatus.Caption = "PENGIRIMAN TERAKHIR"
        statStatus.Dock = DockStyle.Fill
        statStatus.Icon = IconKind.Calendar
        statStatus.Location = New Point(561, 4)
        statStatus.Margin = New Padding(0)
        statStatus.Name = "statStatus"
        statStatus.Size = New Size(561, 104)
        statStatus.Subtitle = "Jawaban tersimpan aman dan anonim di sistem"
        statStatus.TabIndex = 1
        statStatus.Value = "Belum Ada"
        statStatus.ValueColor = Color.FromArgb(0, 70, 132)
        '
        ' cardRiwayat
        '
        cardRiwayat.BackColor = Color.White
        cardRiwayat.BorderColor = Color.FromArgb(226, 232, 240)
        cardRiwayat.BorderThickness = 1
        cardRiwayat.Controls.Add(gridRiwayat)
        cardRiwayat.Controls.Add(paginationBar)
        cardRiwayat.Controls.Add(pnlSearchRow)
        cardRiwayat.CornerRadius = 14
        cardRiwayat.Dock = DockStyle.Fill
        cardRiwayat.Location = New Point(28, 198)
        cardRiwayat.Name = "cardRiwayat"
        cardRiwayat.Padding = New Padding(22, 18, 22, 14)
        cardRiwayat.ShowShadow = False
        cardRiwayat.Size = New Size(1122, 466)
        cardRiwayat.TabIndex = 2
        '
        ' pnlSearchRow
        '
        pnlSearchRow.BackColor = Color.White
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
        txtCari.PlaceholderText = "Cari nama dosen, mata kuliah, kelas, atau tahun ajaran..."
        txtCari.Size = New Size(972, 38)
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
        btnCari.Location = New Point(984, 2)
        btnCari.Name = "btnCari"
        btnCari.ShowShadow = False
        btnCari.Size = New Size(94, 38)
        btnCari.TabIndex = 1
        btnCari.Text = "Cari"
        '
        ' paginationBar
        '
        paginationBar.BackColor = Color.White
        paginationBar.Dock = DockStyle.Bottom
        paginationBar.Location = New Point(22, 406)
        paginationBar.Name = "paginationBar"
        paginationBar.Size = New Size(1078, 46)
        paginationBar.TabIndex = 2
        '
        ' gridRiwayat
        '
        gridRiwayat.Dock = DockStyle.Fill
        gridRiwayat.Location = New Point(22, 70)
        gridRiwayat.Name = "gridRiwayat"
        gridRiwayat.Size = New Size(1078, 336)
        gridRiwayat.TabIndex = 1
        '
        ' RiwayatPage
        '
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        Controls.Add(cardRiwayat)
        Controls.Add(tblStats)
        Controls.Add(pnlTopHeader)
        Name = "RiwayatPage"
        Padding = New Padding(28, 18, 28, 20)
        Size = New Size(1178, 684)
        pnlTopHeader.ResumeLayout(False)
        pnlTopHeader.PerformLayout()
        tblStats.ResumeLayout(False)
        cardRiwayat.ResumeLayout(False)
        pnlSearchRow.ResumeLayout(False)
        CType(gridRiwayat, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlTopHeader As Panel
    Friend WithEvents lblPageHeading As Label
    Friend WithEvents lblPageDesc As Label
    Friend WithEvents tblStats As TableLayoutPanel
    Friend WithEvents statTotalRiwayat As StatCard
    Friend WithEvents statStatus As StatCard
    Friend WithEvents cardRiwayat As RoundedPanel
    Friend WithEvents pnlSearchRow As Panel
    Friend WithEvents txtCari As ModernInputBox
    Friend WithEvents btnCari As RoundedButton
    Friend WithEvents gridRiwayat As DataGridView
    Friend WithEvents paginationBar As PaginationBar

End Class
