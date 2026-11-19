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
        lblDosenInfo = New Label()
        lblSubtitle = New Label()
        lblTitle = New Label()
        tblStats = New TableLayoutPanel()
        cardStat1 = New RoundedPanel()
        lblStatVal1 = New Label()
        lblStatLbl1 = New Label()
        cardStat2 = New RoundedPanel()
        lblStatVal2 = New Label()
        lblStatLbl2 = New Label()
        cardStat3 = New RoundedPanel()
        lblStatVal3 = New Label()
        lblStatLbl3 = New Label()
        cardContent = New RoundedPanel()
        tabDetail = New TabControl()
        tabPengampuan = New TabPage()
        gridPengampuan = New DataGridView()
        tabKomentar = New TabPage()
        pnlKomentar = New Panel()
        pnlFooter = New Panel()
        btnTutup = New RoundedButton()
        btnKirimSemua = New RoundedButton()
        lblInfoGrid = New Label()
        pnlHeader.SuspendLayout()
        tblStats.SuspendLayout()
        cardStat1.SuspendLayout()
        cardStat2.SuspendLayout()
        cardStat3.SuspendLayout()
        cardContent.SuspendLayout()
        tabDetail.SuspendLayout()
        tabPengampuan.SuspendLayout()
        CType(gridPengampuan, ComponentModel.ISupportInitialize).BeginInit()
        tabKomentar.SuspendLayout()
        pnlFooter.SuspendLayout()
        SuspendLayout()
        ' 
        ' pnlHeader
        ' 
        pnlHeader.BackColor = Color.FromArgb(0, 70, 132)
        pnlHeader.Controls.Add(lblDosenInfo)
        pnlHeader.Controls.Add(lblSubtitle)
        pnlHeader.Controls.Add(lblTitle)
        pnlHeader.Dock = DockStyle.Top
        pnlHeader.Location = New Point(0, 0)
        pnlHeader.Name = "pnlHeader"
        pnlHeader.Padding = New Padding(24, 14, 24, 14)
        pnlHeader.Size = New Size(1300, 92)
        pnlHeader.TabIndex = 0
        ' 
        ' lblDosenInfo
        ' 
        lblDosenInfo.AutoSize = True
        lblDosenInfo.Font = New Font("Arial", 9.5F, FontStyle.Bold)
        lblDosenInfo.ForeColor = Color.FromArgb(254, 218, 106)
        lblDosenInfo.Location = New Point(24, 62)
        lblDosenInfo.Name = "lblDosenInfo"
        lblDosenInfo.Size = New Size(244, 16)
        lblDosenInfo.TabIndex = 2
        lblDosenInfo.Text = "Nama Dosen • NIP: - • Jurusan: -"
        ' 
        ' lblSubtitle
        ' 
        lblSubtitle.AutoSize = True
        lblSubtitle.Font = New Font("Arial", 9F)
        lblSubtitle.ForeColor = Color.FromArgb(210, 230, 250)
        lblSubtitle.Location = New Point(24, 40)
        lblSubtitle.Name = "lblSubtitle"
        lblSubtitle.Size = New Size(428, 15)
        lblSubtitle.TabIndex = 1
        lblSubtitle.Text = "Rekapitulasi evaluasi mahasiswa, kompetensi mengajar, dan umpan balik tertulis"
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Font = New Font("Arial", 14F, FontStyle.Bold)
        lblTitle.ForeColor = Color.White
        lblTitle.Location = New Point(24, 12)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(328, 22)
        lblTitle.TabIndex = 0
        lblTitle.Text = "Detail Hasil Evaluasi Dosen (EDOM)"
        ' 
        ' tblStats
        ' 
        tblStats.ColumnCount = 3
        tblStats.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33333F))
        tblStats.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33333F))
        tblStats.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33334F))
        tblStats.Controls.Add(cardStat1, 0, 0)
        tblStats.Controls.Add(cardStat2, 1, 0)
        tblStats.Controls.Add(cardStat3, 2, 0)
        tblStats.Dock = DockStyle.Top
        tblStats.Location = New Point(0, 92)
        tblStats.Name = "tblStats"
        tblStats.Padding = New Padding(20, 10, 20, 8)
        tblStats.RowCount = 1
        tblStats.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tblStats.Size = New Size(1300, 88)
        tblStats.TabIndex = 1
        ' 
        ' cardStat1
        ' 
        cardStat1.BackColor = Color.White
        cardStat1.BorderColor = Color.FromArgb(226, 232, 240)
        cardStat1.BorderThickness = 1
        cardStat1.Controls.Add(lblStatVal1)
        cardStat1.Controls.Add(lblStatLbl1)
        cardStat1.CornerRadius = 8
        cardStat1.Dock = DockStyle.Fill
        cardStat1.Location = New Point(23, 13)
        cardStat1.Margin = New Padding(3, 3, 10, 3)
        cardStat1.Name = "cardStat1"
        cardStat1.Padding = New Padding(12, 8, 12, 8)
        cardStat1.Size = New Size(407, 64)
        cardStat1.TabIndex = 0
        ' 
        ' lblStatVal1
        ' 
        lblStatVal1.Dock = DockStyle.Fill
        lblStatVal1.Font = New Font("Arial", 12.5F, FontStyle.Bold)
        lblStatVal1.ForeColor = Color.FromArgb(0, 70, 132)
        lblStatVal1.Location = New Point(12, 24)
        lblStatVal1.Name = "lblStatVal1"
        lblStatVal1.Size = New Size(383, 32)
        lblStatVal1.TabIndex = 1
        lblStatVal1.Text = "0 Pengampuan"
        lblStatVal1.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblStatLbl1
        ' 
        lblStatLbl1.Dock = DockStyle.Top
        lblStatLbl1.Font = New Font("Arial", 8F, FontStyle.Bold)
        lblStatLbl1.ForeColor = Color.FromArgb(100, 116, 139)
        lblStatLbl1.Location = New Point(12, 8)
        lblStatLbl1.Name = "lblStatLbl1"
        lblStatLbl1.Size = New Size(383, 16)
        lblStatLbl1.TabIndex = 0
        lblStatLbl1.Text = "TOTAL PENGAMPUAN"
        ' 
        ' cardStat2
        ' 
        cardStat2.BackColor = Color.White
        cardStat2.BorderColor = Color.FromArgb(226, 232, 240)
        cardStat2.BorderThickness = 1
        cardStat2.Controls.Add(lblStatVal2)
        cardStat2.Controls.Add(lblStatLbl2)
        cardStat2.CornerRadius = 8
        cardStat2.Dock = DockStyle.Fill
        cardStat2.Location = New Point(443, 13)
        cardStat2.Margin = New Padding(10, 3, 10, 3)
        cardStat2.Name = "cardStat2"
        cardStat2.Padding = New Padding(12, 8, 12, 8)
        cardStat2.Size = New Size(400, 64)
        cardStat2.TabIndex = 1
        ' 
        ' lblStatVal2
        ' 
        lblStatVal2.Dock = DockStyle.Fill
        lblStatVal2.Font = New Font("Arial", 12.5F, FontStyle.Bold)
        lblStatVal2.ForeColor = Color.FromArgb(21, 128, 61)
        lblStatVal2.Location = New Point(12, 24)
        lblStatVal2.Name = "lblStatVal2"
        lblStatVal2.Size = New Size(376, 32)
        lblStatVal2.TabIndex = 1
        lblStatVal2.Text = "0 Mahasiswa"
        lblStatVal2.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblStatLbl2
        ' 
        lblStatLbl2.Dock = DockStyle.Top
        lblStatLbl2.Font = New Font("Arial", 8F, FontStyle.Bold)
        lblStatLbl2.ForeColor = Color.FromArgb(100, 116, 139)
        lblStatLbl2.Location = New Point(12, 8)
        lblStatLbl2.Name = "lblStatLbl2"
        lblStatLbl2.Size = New Size(376, 16)
        lblStatLbl2.TabIndex = 0
        lblStatLbl2.Text = "TOTAL RESPONDEN"
        ' 
        ' cardStat3
        ' 
        cardStat3.BackColor = Color.White
        cardStat3.BorderColor = Color.FromArgb(226, 232, 240)
        cardStat3.BorderThickness = 1
        cardStat3.Controls.Add(lblStatVal3)
        cardStat3.Controls.Add(lblStatLbl3)
        cardStat3.CornerRadius = 8
        cardStat3.Dock = DockStyle.Fill
        cardStat3.Location = New Point(863, 13)
        cardStat3.Margin = New Padding(10, 3, 3, 3)
        cardStat3.Name = "cardStat3"
        cardStat3.Padding = New Padding(12, 8, 12, 8)
        cardStat3.Size = New Size(414, 64)
        cardStat3.TabIndex = 2
        ' 
        ' lblStatVal3
        ' 
        lblStatVal3.Dock = DockStyle.Fill
        lblStatVal3.Font = New Font("Arial", 12.5F, FontStyle.Bold)
        lblStatVal3.ForeColor = Color.FromArgb(0, 70, 132)
        lblStatVal3.Location = New Point(12, 24)
        lblStatVal3.Name = "lblStatVal3"
        lblStatVal3.Size = New Size(390, 32)
        lblStatVal3.TabIndex = 1
        lblStatVal3.Text = "- / 100"
        lblStatVal3.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblStatLbl3
        ' 
        lblStatLbl3.Dock = DockStyle.Top
        lblStatLbl3.Font = New Font("Arial", 8F, FontStyle.Bold)
        lblStatLbl3.ForeColor = Color.FromArgb(100, 116, 139)
        lblStatLbl3.Location = New Point(12, 8)
        lblStatLbl3.Name = "lblStatLbl3"
        lblStatLbl3.Size = New Size(390, 16)
        lblStatLbl3.TabIndex = 0
        lblStatLbl3.Text = "RATA-RATA NILAI EDOM"
        ' 
        ' cardContent
        ' 
        cardContent.BackColor = Color.White
        cardContent.BorderColor = Color.FromArgb(226, 232, 240)
        cardContent.BorderThickness = 1
        cardContent.Controls.Add(tabDetail)
        cardContent.CornerRadius = 8
        cardContent.Dock = DockStyle.Fill
        cardContent.Location = New Point(0, 180)
        cardContent.Margin = New Padding(20, 8, 20, 0)
        cardContent.Name = "cardContent"
        cardContent.Padding = New Padding(12)
        cardContent.Size = New Size(1300, 470)
        cardContent.TabIndex = 2
        ' 
        ' tabDetail
        ' 
        tabDetail.Controls.Add(tabPengampuan)
        tabDetail.Controls.Add(tabKomentar)
        tabDetail.Dock = DockStyle.Fill
        tabDetail.Font = New Font("Arial", 9.5F, FontStyle.Bold)
        tabDetail.Location = New Point(12, 12)
        tabDetail.Name = "tabDetail"
        tabDetail.SelectedIndex = 0
        tabDetail.Size = New Size(1276, 446)
        tabDetail.TabIndex = 0
        ' 
        ' tabPengampuan
        ' 
        tabPengampuan.BackColor = Color.White
        tabPengampuan.Controls.Add(gridPengampuan)
        tabPengampuan.Location = New Point(4, 25)
        tabPengampuan.Name = "tabPengampuan"
        tabPengampuan.Padding = New Padding(8)
        tabPengampuan.Size = New Size(1268, 417)
        tabPengampuan.TabIndex = 0
        tabPengampuan.Text = " Rekap Mata Kuliah & Kelas "
        ' 
        ' gridPengampuan
        ' 
        gridPengampuan.Dock = DockStyle.Fill
        gridPengampuan.Location = New Point(8, 8)
        gridPengampuan.Name = "gridPengampuan"
        gridPengampuan.Size = New Size(1252, 401)
        gridPengampuan.TabIndex = 0
        ' 
        ' tabKomentar
        ' 
        tabKomentar.BackColor = Color.FromArgb(248, 250, 252)
        tabKomentar.Controls.Add(pnlKomentar)
        tabKomentar.Location = New Point(4, 25)
        tabKomentar.Name = "tabKomentar"
        tabKomentar.Padding = New Padding(12)
        tabKomentar.Size = New Size(1268, 417)
        tabKomentar.TabIndex = 1
        tabKomentar.Text = " Masukan & Ulasan Mahasiswa "
        ' 
        ' pnlKomentar
        ' 
        pnlKomentar.AutoScroll = True
        pnlKomentar.Dock = DockStyle.Fill
        pnlKomentar.Location = New Point(12, 12)
        pnlKomentar.Name = "pnlKomentar"
        pnlKomentar.Size = New Size(1244, 393)
        pnlKomentar.TabIndex = 0
        ' 
        ' pnlFooter
        ' 
        pnlFooter.BackColor = Color.FromArgb(248, 250, 252)
        pnlFooter.Controls.Add(lblInfoGrid)
        pnlFooter.Controls.Add(btnKirimSemua)
        pnlFooter.Controls.Add(btnTutup)
        pnlFooter.Dock = DockStyle.Bottom
        pnlFooter.Location = New Point(0, 650)
        pnlFooter.Name = "pnlFooter"
        pnlFooter.Padding = New Padding(20, 10, 20, 10)
        pnlFooter.Size = New Size(1300, 56)
        pnlFooter.TabIndex = 3
        ' 
        ' btnTutup
        ' 
        btnTutup.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnTutup.BackColor = Color.FromArgb(96, 106, 119)
        btnTutup.Font = New Font("Arial", 9F, FontStyle.Bold)
        btnTutup.ForeColor = Color.White
        btnTutup.Icon = IconKind.Cancel
        btnTutup.Location = New Point(1176, 10)
        btnTutup.Name = "btnTutup"
        btnTutup.Size = New Size(104, 34)
        btnTutup.TabIndex = 1
        btnTutup.Text = "Tutup"
        ' 
        ' btnKirimSemua
        ' 
        btnKirimSemua.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnKirimSemua.BackColor = Color.FromArgb(0, 70, 132)
        btnKirimSemua.Font = New Font("Arial", 9F, FontStyle.Bold)
        btnKirimSemua.ForeColor = Color.White
        btnKirimSemua.Icon = IconKind.Check
        btnKirimSemua.Location = New Point(926, 10)
        btnKirimSemua.Name = "btnKirimSemua"
        btnKirimSemua.Size = New Size(240, 34)
        btnKirimSemua.TabIndex = 0
        btnKirimSemua.Text = "Konfirmasi & Kirim ke Dosen"
        ' 
        ' lblInfoGrid
        ' 
        lblInfoGrid.AutoSize = True
        lblInfoGrid.Font = New Font("Arial", 8.75F, FontStyle.Italic)
        lblInfoGrid.ForeColor = Color.FromArgb(100, 116, 139)
        lblInfoGrid.Location = New Point(20, 20)
        lblInfoGrid.Name = "lblInfoGrid"
        lblInfoGrid.Size = New Size(328, 15)
        lblInfoGrid.TabIndex = 2
        lblInfoGrid.Text = "Klik kolom header untuk mengurutkan (sorting) data rincian."
        ' 
        ' FormDetailHasilEdomDosen
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(241, 245, 249)
        ClientSize = New Size(1460, 820)
        Controls.Add(cardContent)
        Controls.Add(tblStats)
        Controls.Add(pnlHeader)
        Controls.Add(pnlFooter)
        Font = New Font("Arial", 9F)
        MaximizeBox = True
        MinimizeBox = False
        MinimumSize = New Size(1250, 720)
        Name = "FormDetailHasilEdomDosen"
        ShowIcon = False
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterParent
        Text = "Rincian Hasil EDOM Dosen"
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        tblStats.ResumeLayout(False)
        cardStat1.ResumeLayout(False)
        cardStat2.ResumeLayout(False)
        cardStat3.ResumeLayout(False)
        cardContent.ResumeLayout(False)
        tabDetail.ResumeLayout(False)
        tabPengampuan.ResumeLayout(False)
        CType(gridPengampuan, ComponentModel.ISupportInitialize).EndInit()
        tabKomentar.ResumeLayout(False)
        pnlFooter.ResumeLayout(False)
        pnlFooter.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblTitle As Label
    Friend WithEvents lblSubtitle As Label
    Friend WithEvents lblDosenInfo As Label
    Friend WithEvents tblStats As TableLayoutPanel
    Friend WithEvents cardStat1 As RoundedPanel
    Friend WithEvents lblStatVal1 As Label
    Friend WithEvents lblStatLbl1 As Label
    Friend WithEvents cardStat2 As RoundedPanel
    Friend WithEvents lblStatVal2 As Label
    Friend WithEvents lblStatLbl2 As Label
    Friend WithEvents cardStat3 As RoundedPanel
    Friend WithEvents lblStatVal3 As Label
    Friend WithEvents lblStatLbl3 As Label
    Friend WithEvents cardContent As RoundedPanel
    Friend WithEvents tabDetail As TabControl
    Friend WithEvents tabPengampuan As TabPage
    Friend WithEvents gridPengampuan As DataGridView
    Friend WithEvents tabKomentar As TabPage
    Friend WithEvents pnlKomentar As Panel
    Friend WithEvents pnlFooter As Panel
    Friend WithEvents btnKirimSemua As RoundedButton
    Friend WithEvents btnTutup As RoundedButton
    Friend WithEvents lblInfoGrid As Label

End Class