<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormDetailHasilEdomDosen
    Inherits Form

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
        pnlHeader = New Panel()
        btnClose = New Button()
        lblDosenInfo = New Label()
        lblTitle = New Label()
        pnlAccent = New Panel()
        lineHeader = New Panel()
        pnlFooter = New Panel()
        btnTutup = New RoundedButton()
        btnKirimSemua = New RoundedButton()
        lblInfoGrid = New Label()
        lineFooter = New Panel()
        pnlBody = New Panel()
        cardContent = New RoundedPanel()
        pnlKomentar = New Panel()
        gridPengampuan = New DataGridView()
        pnlTabBar = New FlowLayoutPanel()
        btnTabRekap = New RoundedButton()
        btnTabKomentar = New RoundedButton()
        tblStats = New TableLayoutPanel()
        statPengampuan = New StatCard()
        statResponden = New StatCard()
        statRataRata = New StatCard()
        pnlHeader.SuspendLayout()
        pnlFooter.SuspendLayout()
        pnlBody.SuspendLayout()
        cardContent.SuspendLayout()
        CType(gridPengampuan, ComponentModel.ISupportInitialize).BeginInit()
        pnlTabBar.SuspendLayout()
        tblStats.SuspendLayout()
        SuspendLayout()
        ' 
        ' pnlHeader
        ' 
        pnlHeader.BackColor = Color.White
        pnlHeader.Controls.Add(btnClose)
        pnlHeader.Controls.Add(lblDosenInfo)
        pnlHeader.Controls.Add(lblTitle)
        pnlHeader.Controls.Add(pnlAccent)
        pnlHeader.Controls.Add(lineHeader)
        pnlHeader.Dock = DockStyle.Top
        pnlHeader.Location = New Point(1, 1)
        pnlHeader.Name = "pnlHeader"
        pnlHeader.Size = New Size(1258, 72)
        pnlHeader.TabIndex = 0
        ' 
        ' btnClose
        ' 
        btnClose.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnClose.BackColor = Color.White
        btnClose.Cursor = Cursors.Hand
        btnClose.FlatAppearance.BorderSize = 0
        btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(254), CByte(226), CByte(226))
        btnClose.FlatStyle = FlatStyle.Flat
        btnClose.Font = New Font("Segoe UI", 10.5F, FontStyle.Bold)
        btnClose.ForeColor = Color.FromArgb(CByte(220), CByte(53), CByte(69))
        btnClose.Location = New Point(1208, 18)
        btnClose.Name = "btnClose"
        btnClose.Size = New Size(32, 32)
        btnClose.TabIndex = 3
        btnClose.TabStop = False
        btnClose.Text = "✕"
        btnClose.UseVisualStyleBackColor = False
        ' 
        ' lblDosenInfo
        ' 
        lblDosenInfo.AutoSize = True
        lblDosenInfo.Font = New Font("Segoe UI", 8.75F)
        lblDosenInfo.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        lblDosenInfo.Location = New Point(37, 40)
        lblDosenInfo.Name = "lblDosenInfo"
        lblDosenInfo.Size = New Size(220, 20)
        lblDosenInfo.TabIndex = 2
        lblDosenInfo.Text = "Nama Dosen • NIP: - • Jurusan: -"
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Font = New Font("Segoe UI", 14F, FontStyle.Bold)
        lblTitle.ForeColor = Color.FromArgb(CByte(0), CByte(43), CByte(80))
        lblTitle.Location = New Point(36, 12)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(419, 32)
        lblTitle.TabIndex = 1
        lblTitle.Text = "Detail Hasil Evaluasi Dosen (EDOM)"
        ' 
        ' pnlAccent
        ' 
        pnlAccent.BackColor = Color.FromArgb(CByte(0), CByte(70), CByte(132))
        pnlAccent.Location = New Point(22, 16)
        pnlAccent.Name = "pnlAccent"
        pnlAccent.Size = New Size(4, 40)
        pnlAccent.TabIndex = 0
        ' 
        ' lineHeader
        ' 
        lineHeader.BackColor = Color.FromArgb(CByte(226), CByte(232), CByte(240))
        lineHeader.Dock = DockStyle.Bottom
        lineHeader.Location = New Point(0, 71)
        lineHeader.Name = "lineHeader"
        lineHeader.Size = New Size(1258, 1)
        lineHeader.TabIndex = 4
        ' 
        ' pnlFooter
        ' 
        pnlFooter.BackColor = Color.White
        pnlFooter.Controls.Add(btnTutup)
        pnlFooter.Controls.Add(btnKirimSemua)
        pnlFooter.Controls.Add(lblInfoGrid)
        pnlFooter.Controls.Add(lineFooter)
        pnlFooter.Dock = DockStyle.Bottom
        pnlFooter.Location = New Point(1, 693)
        pnlFooter.Name = "pnlFooter"
        pnlFooter.Size = New Size(1258, 66)
        pnlFooter.TabIndex = 2
        ' 
        ' btnTutup
        ' 
        btnTutup.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnTutup.BackColor = Color.FromArgb(CByte(220), CByte(53), CByte(69))
        btnTutup.BorderColor = Color.FromArgb(CByte(203), CByte(213), CByte(225))
        btnTutup.CornerRadius = 8
        btnTutup.DialogResult = DialogResult.Cancel
        btnTutup.FlatStyle = FlatStyle.Flat
        btnTutup.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnTutup.ForeColor = Color.White
        btnTutup.Location = New Point(1146, 15)
        btnTutup.Name = "btnTutup"
        btnTutup.ShowShadow = False
        btnTutup.Size = New Size(90, 38)
        btnTutup.TabIndex = 3
        btnTutup.Text = "Tutup"
        btnTutup.UseVisualStyleBackColor = False
        ' 
        ' btnKirimSemua
        ' 
        btnKirimSemua.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnKirimSemua.BackColor = Color.FromArgb(CByte(0), CByte(70), CByte(132))
        btnKirimSemua.BorderColor = Color.FromArgb(CByte(203), CByte(213), CByte(225))
        btnKirimSemua.CornerRadius = 8
        btnKirimSemua.FlatStyle = FlatStyle.Flat
        btnKirimSemua.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnKirimSemua.ForeColor = Color.White
        btnKirimSemua.Icon = IconKind.Check
        btnKirimSemua.Location = New Point(892, 15)
        btnKirimSemua.Name = "btnKirimSemua"
        btnKirimSemua.ShowShadow = False
        btnKirimSemua.Size = New Size(242, 38)
        btnKirimSemua.TabIndex = 2
        btnKirimSemua.Text = "Konfirmasi & Kirim Semua"
        btnKirimSemua.UseVisualStyleBackColor = False
        ' 
        ' lblInfoGrid
        ' 
        lblInfoGrid.AutoSize = True
        lblInfoGrid.Font = New Font("Segoe UI", 8.5F)
        lblInfoGrid.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        lblInfoGrid.Location = New Point(22, 24)
        lblInfoGrid.Name = "lblInfoGrid"
        lblInfoGrid.Size = New Size(490, 20)
        lblInfoGrid.TabIndex = 1
        lblInfoGrid.Text = "ⓘ  Konfirmasi hasil evaluasi agar dosen dapat melihat rekapitulasi resmi."
        ' 
        ' lineFooter
        ' 
        lineFooter.BackColor = Color.FromArgb(CByte(226), CByte(232), CByte(240))
        lineFooter.Dock = DockStyle.Top
        lineFooter.Location = New Point(0, 0)
        lineFooter.Name = "lineFooter"
        lineFooter.Size = New Size(1258, 1)
        lineFooter.TabIndex = 0
        ' 
        ' pnlBody
        ' 
        pnlBody.BackColor = Color.FromArgb(CByte(244), CByte(246), CByte(250))
        pnlBody.Controls.Add(cardContent)
        pnlBody.Controls.Add(pnlTabBar)
        pnlBody.Controls.Add(tblStats)
        pnlBody.Dock = DockStyle.Fill
        pnlBody.Location = New Point(1, 73)
        pnlBody.Name = "pnlBody"
        pnlBody.Padding = New Padding(20, 14, 20, 14)
        pnlBody.Size = New Size(1258, 620)
        pnlBody.TabIndex = 1
        ' 
        ' cardContent
        ' 
        cardContent.BackColor = Color.White
        cardContent.BorderColor = Color.FromArgb(CByte(226), CByte(232), CByte(240))
        cardContent.Controls.Add(pnlKomentar)
        cardContent.Controls.Add(gridPengampuan)
        cardContent.CornerRadius = 14
        cardContent.Dock = DockStyle.Fill
        cardContent.Location = New Point(20, 174)
        cardContent.Name = "cardContent"
        cardContent.Padding = New Padding(18, 16, 18, 16)
        cardContent.Size = New Size(1218, 432)
        cardContent.TabIndex = 2
        ' 
        ' pnlKomentar
        ' 
        pnlKomentar.AutoScroll = True
        pnlKomentar.BackColor = Color.White
        pnlKomentar.Dock = DockStyle.Fill
        pnlKomentar.Location = New Point(18, 16)
        pnlKomentar.Name = "pnlKomentar"
        pnlKomentar.Size = New Size(1182, 400)
        pnlKomentar.TabIndex = 1
        pnlKomentar.Visible = False
        ' 
        ' gridPengampuan
        ' 
        gridPengampuan.ColumnHeadersHeight = 29
        gridPengampuan.Dock = DockStyle.Fill
        gridPengampuan.Location = New Point(18, 16)
        gridPengampuan.Name = "gridPengampuan"
        gridPengampuan.RowHeadersWidth = 51
        gridPengampuan.Size = New Size(1182, 400)
        gridPengampuan.TabIndex = 0
        ' 
        ' pnlTabBar
        ' 
        pnlTabBar.BackColor = Color.Transparent
        pnlTabBar.Controls.Add(btnTabRekap)
        pnlTabBar.Controls.Add(btnTabKomentar)
        pnlTabBar.Dock = DockStyle.Top
        pnlTabBar.Location = New Point(20, 128)
        pnlTabBar.Name = "pnlTabBar"
        pnlTabBar.Padding = New Padding(0, 2, 0, 10)
        pnlTabBar.Size = New Size(1218, 46)
        pnlTabBar.TabIndex = 1
        ' 
        ' btnTabRekap
        ' 
        btnTabRekap.BackColor = Color.FromArgb(CByte(0), CByte(70), CByte(132))
        btnTabRekap.BorderColor = Color.FromArgb(CByte(203), CByte(213), CByte(225))
        btnTabRekap.CornerRadius = 8
        btnTabRekap.FlatStyle = FlatStyle.Flat
        btnTabRekap.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnTabRekap.ForeColor = Color.White
        btnTabRekap.Icon = IconKind.Report
        btnTabRekap.Location = New Point(0, 2)
        btnTabRekap.Margin = New Padding(0, 0, 10, 0)
        btnTabRekap.Name = "btnTabRekap"
        btnTabRekap.ShowShadow = False
        btnTabRekap.Size = New Size(224, 34)
        btnTabRekap.TabIndex = 0
        btnTabRekap.Text = "Rekap Mata Kuliah & Kelas"
        btnTabRekap.UseVisualStyleBackColor = False
        ' 
        ' btnTabKomentar
        ' 
        btnTabKomentar.BackColor = Color.White
        btnTabKomentar.BorderColor = Color.FromArgb(CByte(203), CByte(213), CByte(225))
        btnTabKomentar.BorderThickness = 1
        btnTabKomentar.CornerRadius = 8
        btnTabKomentar.FlatStyle = FlatStyle.Flat
        btnTabKomentar.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnTabKomentar.ForeColor = Color.FromArgb(CByte(71), CByte(85), CByte(105))
        btnTabKomentar.Icon = IconKind.Document
        btnTabKomentar.Location = New Point(234, 2)
        btnTabKomentar.Margin = New Padding(0, 0, 10, 0)
        btnTabKomentar.Name = "btnTabKomentar"
        btnTabKomentar.ShowShadow = False
        btnTabKomentar.Size = New Size(246, 34)
        btnTabKomentar.TabIndex = 1
        btnTabKomentar.Text = "Masukan & Ulasan Mahasiswa (0)"
        btnTabKomentar.UseVisualStyleBackColor = False
        ' 
        ' tblStats
        ' 
        tblStats.BackColor = Color.Transparent
        tblStats.ColumnCount = 3
        tblStats.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33333F))
        tblStats.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33333F))
        tblStats.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33334F))
        tblStats.Controls.Add(statPengampuan, 0, 0)
        tblStats.Controls.Add(statResponden, 1, 0)
        tblStats.Controls.Add(statRataRata, 2, 0)
        tblStats.Dock = DockStyle.Top
        tblStats.Location = New Point(20, 14)
        tblStats.Name = "tblStats"
        tblStats.Padding = New Padding(0, 0, 0, 12)
        tblStats.RowCount = 1
        tblStats.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tblStats.Size = New Size(1218, 114)
        tblStats.TabIndex = 0
        ' 
        ' statPengampuan
        ' 
        statPengampuan.AccentColor = Color.FromArgb(CByte(0), CByte(70), CByte(132))
        statPengampuan.BorderColor = Color.FromArgb(CByte(226), CByte(230), CByte(238))
        statPengampuan.Caption = "TOTAL PENGAMPUAN"
        statPengampuan.Dock = DockStyle.Fill
        statPengampuan.Icon = IconKind.School
        statPengampuan.Location = New Point(0, 0)
        statPengampuan.Margin = New Padding(0, 0, 12, 0)
        statPengampuan.Name = "statPengampuan"
        statPengampuan.Size = New Size(393, 102)
        statPengampuan.Subtitle = "Kelas diampu semester aktif"
        statPengampuan.TabIndex = 0
        statPengampuan.TabStop = False
        statPengampuan.Value = "0 Kelas"
        statPengampuan.ValueColor = Color.Empty
        ' 
        ' statResponden
        ' 
        statResponden.AccentColor = Color.FromArgb(CByte(0), CByte(70), CByte(132))
        statResponden.BorderColor = Color.FromArgb(CByte(226), CByte(230), CByte(238))
        statResponden.Caption = "TOTAL RESPONDEN"
        statResponden.Dock = DockStyle.Fill
        statResponden.Icon = IconKind.Users
        statResponden.Location = New Point(405, 0)
        statResponden.Margin = New Padding(0, 0, 12, 0)
        statResponden.Name = "statResponden"
        statResponden.Size = New Size(393, 102)
        statResponden.Subtitle = "Mahasiswa mengisi evaluasi"
        statResponden.TabIndex = 1
        statResponden.TabStop = False
        statResponden.Value = "0 Mhs"
        statResponden.ValueColor = Color.Empty
        ' 
        ' statRataRata
        ' 
        statRataRata.AccentColor = Color.FromArgb(CByte(0), CByte(70), CByte(132))
        statRataRata.BorderColor = Color.FromArgb(CByte(226), CByte(230), CByte(238))
        statRataRata.Caption = "HASIL FUZZY EDOM"
        statRataRata.Dock = DockStyle.Fill
        statRataRata.Icon = IconKind.Star
        statRataRata.Location = New Point(810, 0)
        statRataRata.Margin = New Padding(0)
        statRataRata.Name = "statRataRata"
        statRataRata.Size = New Size(408, 102)
        statRataRata.Subtitle = "Nilai & kategori Fuzzy Mamdani"
        statRataRata.TabIndex = 2
        statRataRata.TabStop = False
        statRataRata.Value = "-"
        statRataRata.ValueColor = Color.Empty
        ' 
        ' FormDetailHasilEdomDosen
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(244), CByte(246), CByte(250))
        CancelButton = btnTutup
        ClientSize = New Size(1260, 760)
        Controls.Add(pnlBody)
        Controls.Add(pnlFooter)
        Controls.Add(pnlHeader)
        Font = New Font("Segoe UI", 9.25F)
        FormBorderStyle = FormBorderStyle.None
        MaximizeBox = False
        MinimizeBox = False
        Name = "FormDetailHasilEdomDosen"
        Padding = New Padding(1)
        ShowIcon = False
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterParent
        Text = "Rincian Hasil EDOM Dosen"
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        pnlFooter.ResumeLayout(False)
        pnlFooter.PerformLayout()
        pnlBody.ResumeLayout(False)
        cardContent.ResumeLayout(False)
        CType(gridPengampuan, ComponentModel.ISupportInitialize).EndInit()
        pnlTabBar.ResumeLayout(False)
        tblStats.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents pnlAccent As Panel
    Friend WithEvents lblTitle As Label
    Friend WithEvents lblDosenInfo As Label
    Friend WithEvents btnClose As Button
    Friend WithEvents lineHeader As Panel
    Friend WithEvents pnlFooter As Panel
    Friend WithEvents lineFooter As Panel
    Friend WithEvents lblInfoGrid As Label
    Friend WithEvents btnKirimSemua As RoundedButton
    Friend WithEvents btnTutup As RoundedButton
    Friend WithEvents pnlBody As Panel
    Friend WithEvents tblStats As TableLayoutPanel
    Friend WithEvents statPengampuan As StatCard
    Friend WithEvents statResponden As StatCard
    Friend WithEvents statRataRata As StatCard
    Friend WithEvents pnlTabBar As FlowLayoutPanel
    Friend WithEvents btnTabRekap As RoundedButton
    Friend WithEvents btnTabKomentar As RoundedButton
    Friend WithEvents cardContent As RoundedPanel
    Friend WithEvents gridPengampuan As DataGridView
    Friend WithEvents pnlKomentar As Panel

End Class
