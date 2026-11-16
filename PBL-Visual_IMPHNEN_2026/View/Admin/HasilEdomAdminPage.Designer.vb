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
        tblMain = New TableLayoutPanel()
        tblStats = New TableLayoutPanel()
        statTotalDosen = New StatCard()
        statTotalResponden = New StatCard()
        statRataRataSkor = New StatCard()
        statPredikatUnggul = New StatCard()
        cardFilter = New RoundedPanel()
        pnlFilterControls = New Panel()
        btnRefresh = New RoundedButton()
        btnEkspor = New RoundedButton()
        btnDetail = New RoundedButton()
        cmbSort = New ComboBox()
        lblSort = New Label()
        txtCari = New TextBox()
        lblCari = New Label()
        hdrHasil = New SectionHeader()
        cardTable = New RoundedPanel()
        gridHasil = New DataGridView()
        tblMain.SuspendLayout()
        tblStats.SuspendLayout()
        cardFilter.SuspendLayout()
        pnlFilterControls.SuspendLayout()
        cardTable.SuspendLayout()
        CType(gridHasil, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' tblMain
        ' 
        tblMain.ColumnCount = 1
        tblMain.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tblMain.Controls.Add(tblStats, 0, 0)
        tblMain.Controls.Add(cardFilter, 0, 1)
        tblMain.Controls.Add(cardTable, 0, 2)
        tblMain.Dock = DockStyle.Fill
        tblMain.Location = New Point(28, 20)
        tblMain.Name = "tblMain"
        tblMain.RowCount = 3
        tblMain.RowStyles.Add(New RowStyle(SizeType.Absolute, 116F))
        tblMain.RowStyles.Add(New RowStyle(SizeType.Absolute, 94F))
        tblMain.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tblMain.Size = New Size(1470, 607)
        tblMain.TabIndex = 0
        ' 
        ' tblStats
        ' 
        tblStats.ColumnCount = 4
        tblStats.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25F))
        tblStats.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25F))
        tblStats.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25F))
        tblStats.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25F))
        tblStats.Controls.Add(statTotalDosen, 0, 0)
        tblStats.Controls.Add(statTotalResponden, 1, 0)
        tblStats.Controls.Add(statRataRataSkor, 2, 0)
        tblStats.Controls.Add(statPredikatUnggul, 3, 0)
        tblStats.Dock = DockStyle.Fill
        tblStats.Location = New Point(0, 0)
        tblStats.Margin = New Padding(0, 0, 0, 12)
        tblStats.Name = "tblStats"
        tblStats.RowCount = 1
        tblStats.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tblStats.Size = New Size(1470, 104)
        tblStats.TabIndex = 0
        ' 
        ' statTotalDosen
        ' 
        statTotalDosen.AccentColor = Color.FromArgb(0, 70, 132)
        statTotalDosen.Caption = "Dosen aktif dievaluasi"
        statTotalDosen.Dock = DockStyle.Fill
        statTotalDosen.Location = New Point(0, 0)
        statTotalDosen.Margin = New Padding(0, 0, 14, 0)
        statTotalDosen.Name = "statTotalDosen"
        statTotalDosen.Size = New Size(353, 104)
        statTotalDosen.TabIndex = 0
        statTotalDosen.Value = "0 Dosen"
        ' 
        ' statTotalResponden
        ' 
        statTotalResponden.AccentColor = Color.FromArgb(16, 185, 129)
        statTotalResponden.Caption = "Partisipasi mahasiswa"
        statTotalResponden.Dock = DockStyle.Fill
        statTotalResponden.Location = New Point(367, 0)
        statTotalResponden.Margin = New Padding(0, 0, 14, 0)
        statTotalResponden.Name = "statTotalResponden"
        statTotalResponden.Size = New Size(353, 104)
        statTotalResponden.TabIndex = 1
        statTotalResponden.Value = "0 Responden"
        ' 
        ' statRataRataSkor
        ' 
        statRataRataSkor.AccentColor = Color.FromArgb(0, 102, 204)
        statRataRataSkor.Caption = "Rata-rata indeks kepuasan"
        statRataRataSkor.Dock = DockStyle.Fill
        statRataRataSkor.Location = New Point(734, 0)
        statRataRataSkor.Margin = New Padding(0, 0, 14, 0)
        statRataRataSkor.Name = "statRataRataSkor"
        statRataRataSkor.Size = New Size(353, 104)
        statRataRataSkor.TabIndex = 2
        statRataRataSkor.Value = "0.00 / 5.00"
        statRataRataSkor.ValueColor = Color.FromArgb(0, 70, 132)
        ' 
        ' statPredikatUnggul
        ' 
        statPredikatUnggul.AccentColor = Color.FromArgb(245, 158, 11)
        statPredikatUnggul.Caption = "Predikat Sangat Baik"
        statPredikatUnggul.Dock = DockStyle.Fill
        statPredikatUnggul.Location = New Point(1101, 0)
        statPredikatUnggul.Margin = New Padding(0)
        statPredikatUnggul.Name = "statPredikatUnggul"
        statPredikatUnggul.Size = New Size(369, 104)
        statPredikatUnggul.TabIndex = 3
        statPredikatUnggul.Value = "0 Dosen"
        statPredikatUnggul.ValueColor = Color.FromArgb(21, 128, 61)
        ' 
        ' cardFilter
        ' 
        cardFilter.Controls.Add(pnlFilterControls)
        cardFilter.Controls.Add(hdrHasil)
        cardFilter.Dock = DockStyle.Fill
        cardFilter.Location = New Point(0, 116)
        cardFilter.Margin = New Padding(0, 0, 0, 12)
        cardFilter.Name = "cardFilter"
        cardFilter.Padding = New Padding(20, 12, 20, 12)
        cardFilter.Size = New Size(1470, 82)
        cardFilter.TabIndex = 1
        ' 
        ' pnlFilterControls
        ' 
        pnlFilterControls.Controls.Add(btnRefresh)
        pnlFilterControls.Controls.Add(btnEkspor)
        pnlFilterControls.Controls.Add(btnDetail)
        pnlFilterControls.Controls.Add(cmbSort)
        pnlFilterControls.Controls.Add(lblSort)
        pnlFilterControls.Controls.Add(txtCari)
        pnlFilterControls.Controls.Add(lblCari)
        pnlFilterControls.Dock = DockStyle.Fill
        pnlFilterControls.Location = New Point(20, 42)
        pnlFilterControls.Name = "pnlFilterControls"
        pnlFilterControls.Size = New Size(1430, 28)
        pnlFilterControls.TabIndex = 1
        ' 
        ' btnRefresh
        ' 
        btnRefresh.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnRefresh.BackColor = Color.FromArgb(96, 106, 119)
        btnRefresh.Font = New Font("Arial", 9F, FontStyle.Bold)
        btnRefresh.ForeColor = Color.White
        btnRefresh.Icon = IconKind.Refresh
        btnRefresh.Location = New Point(1330, 0)
        btnRefresh.Name = "btnRefresh"
        btnRefresh.Size = New Size(100, 28)
        btnRefresh.TabIndex = 6
        btnRefresh.Text = "Refresh"
        btnRefresh.UseVisualStyleBackColor = False
        ' 
        ' btnEkspor
        ' 
        btnEkspor.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnEkspor.BackColor = Color.FromArgb(21, 128, 61)
        btnEkspor.Font = New Font("Arial", 9F, FontStyle.Bold)
        btnEkspor.ForeColor = Color.White
        btnEkspor.Icon = IconKind.Export
        btnEkspor.Location = New Point(1206, 0)
        btnEkspor.Name = "btnEkspor"
        btnEkspor.Size = New Size(118, 28)
        btnEkspor.TabIndex = 5
        btnEkspor.Text = "Ekspor CSV"
        btnEkspor.UseVisualStyleBackColor = False
        ' 
        ' btnDetail
        ' 
        btnDetail.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnDetail.BackColor = Color.FromArgb(0, 70, 132)
        btnDetail.Font = New Font("Arial", 9F, FontStyle.Bold)
        btnDetail.ForeColor = Color.White
        btnDetail.Icon = IconKind.Document
        btnDetail.Location = New Point(1052, 0)
        btnDetail.Name = "btnDetail"
        btnDetail.Size = New Size(148, 28)
        btnDetail.TabIndex = 4
        btnDetail.Text = "Lihat Detail Dosen"
        btnDetail.UseVisualStyleBackColor = False
        ' 
        ' lblSort
        ' 
        lblSort.AutoSize = True
        lblSort.Font = New Font("Arial", 9.25F)
        lblSort.ForeColor = Color.FromArgb(96, 106, 119)
        lblSort.Location = New Point(390, 5)
        lblSort.Name = "lblSort"
        lblSort.Size = New Size(57, 16)
        lblSort.TabIndex = 2
        lblSort.Text = "Urutkan:"
        ' 
        ' cmbSort
        ' 
        cmbSort.DropDownStyle = ComboBoxStyle.DropDownList
        cmbSort.Font = New Font("Arial", 9.25F)
        cmbSort.Items.AddRange(New Object() {"Skor Tertinggi", "Skor Terendah", "Nama Dosen (A - Z)", "Nama Dosen (Z - A)", "Responden Terbanyak", "Pengampuan Terbanyak"})
        cmbSort.Location = New Point(452, 2)
        cmbSort.Name = "cmbSort"
        cmbSort.Size = New Size(190, 23)
        cmbSort.TabIndex = 3
        ' 
        ' txtCari
        ' 
        txtCari.Font = New Font("Arial", 9.25F)
        txtCari.Location = New Point(74, 2)
        txtCari.Name = "txtCari"
        txtCari.PlaceholderText = "Ketik nama dosen, NIP, jurusan, prodi..."
        txtCari.Size = New Size(290, 22)
        txtCari.TabIndex = 1
        ' 
        ' lblCari
        ' 
        lblCari.AutoSize = True
        lblCari.Font = New Font("Arial", 9.25F)
        lblCari.ForeColor = Color.FromArgb(96, 106, 119)
        lblCari.Location = New Point(0, 5)
        lblCari.Name = "lblCari"
        lblCari.Size = New Size(67, 16)
        lblCari.TabIndex = 0
        lblCari.Text = "Pencarian:"
        ' 
        ' hdrHasil
        ' 
        hdrHasil.Dock = DockStyle.Top
        hdrHasil.Location = New Point(20, 12)
        hdrHasil.Name = "hdrHasil"
        hdrHasil.SideText = ""
        hdrHasil.Size = New Size(1430, 30)
        hdrHasil.TabIndex = 0
        hdrHasil.Title = "Daftar Evaluasi Dosen oleh Mahasiswa"
        ' 
        ' cardTable
        ' 
        cardTable.Controls.Add(gridHasil)
        cardTable.Dock = DockStyle.Fill
        cardTable.Location = New Point(0, 210)
        cardTable.Margin = New Padding(0)
        cardTable.Name = "cardTable"
        cardTable.Padding = New Padding(16)
        cardTable.Size = New Size(1470, 397)
        cardTable.TabIndex = 2
        ' 
        ' gridHasil
        ' 
        gridHasil.Dock = DockStyle.Fill
        gridHasil.Location = New Point(16, 16)
        gridHasil.Name = "gridHasil"
        gridHasil.Size = New Size(1438, 365)
        gridHasil.TabIndex = 0
        ' 
        ' HasilEdomAdminPage
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        Controls.Add(tblMain)
        Name = "HasilEdomAdminPage"
        Padding = New Padding(28, 20, 28, 20)
        Size = New Size(1526, 647)
        tblMain.ResumeLayout(False)
        tblStats.ResumeLayout(False)
        cardFilter.ResumeLayout(False)
        pnlFilterControls.ResumeLayout(False)
        pnlFilterControls.PerformLayout()
        cardTable.ResumeLayout(False)
        CType(gridHasil, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents tblMain As TableLayoutPanel
    Friend WithEvents tblStats As TableLayoutPanel
    Friend WithEvents statTotalDosen As StatCard
    Friend WithEvents statTotalResponden As StatCard
    Friend WithEvents statRataRataSkor As StatCard
    Friend WithEvents statPredikatUnggul As StatCard
    Friend WithEvents cardFilter As RoundedPanel
    Friend WithEvents hdrHasil As SectionHeader
    Friend WithEvents pnlFilterControls As Panel
    Friend WithEvents lblCari As Label
    Friend WithEvents txtCari As TextBox
    Friend WithEvents lblSort As Label
    Friend WithEvents cmbSort As ComboBox
    Friend WithEvents btnDetail As RoundedButton
    Friend WithEvents btnEkspor As RoundedButton
    Friend WithEvents btnRefresh As RoundedButton
    Friend WithEvents cardTable As RoundedPanel
    Friend WithEvents gridHasil As DataGridView

End Class
