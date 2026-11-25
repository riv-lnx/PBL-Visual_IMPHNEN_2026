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
        pnlAccent = New Panel()
        lblTitle = New Label()
        lblDosenInfo = New Label()
        btnClose = New Button()
        lineHeader = New Panel()
        pnlFooter = New Panel()
        lineFooter = New Panel()
        lblInfoGrid = New Label()
        btnKirimSemua = New RoundedButton()
        btnTutup = New RoundedButton()
        pnlBody = New Panel()
        tblStats = New TableLayoutPanel()
        statPengampuan = New StatCard()
        statResponden = New StatCard()
        statRataRata = New StatCard()
        pnlTabBar = New FlowLayoutPanel()
        btnTabRekap = New RoundedButton()
        btnTabKomentar = New RoundedButton()
        cardContent = New RoundedPanel()
        gridPengampuan = New DataGridView()
        pnlKomentar = New Panel()
        pnlHeader.SuspendLayout()
        pnlFooter.SuspendLayout()
        pnlBody.SuspendLayout()
        tblStats.SuspendLayout()
        pnlTabBar.SuspendLayout()
        cardContent.SuspendLayout()
        CType(gridPengampuan, ComponentModel.ISupportInitialize).BeginInit()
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
        ' pnlAccent
        '
        pnlAccent.BackColor = Color.FromArgb(0, 70, 132)
        pnlAccent.Location = New Point(22, 16)
        pnlAccent.Name = "pnlAccent"
        pnlAccent.Size = New Size(4, 40)
        pnlAccent.TabIndex = 0
        '
        ' lblTitle
        '
        lblTitle.AutoSize = True
        lblTitle.Font = New Font("Segoe UI", 14.0F, FontStyle.Bold)
        lblTitle.ForeColor = Color.FromArgb(0, 43, 80)
        lblTitle.Location = New Point(36, 12)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(360, 25)
        lblTitle.TabIndex = 1
        lblTitle.Text = "Detail Hasil Evaluasi Dosen (EDOM)"
        '
        ' lblDosenInfo
        '
        lblDosenInfo.AutoSize = True
        lblDosenInfo.Font = New Font("Segoe UI", 8.75F)
        lblDosenInfo.ForeColor = Color.FromArgb(100, 116, 139)
        lblDosenInfo.Location = New Point(37, 40)
        lblDosenInfo.Name = "lblDosenInfo"
        lblDosenInfo.Size = New Size(320, 15)
        lblDosenInfo.TabIndex = 2
        lblDosenInfo.Text = "Nama Dosen • NIP: - • Jurusan: -"
        '
        ' btnClose
        '
        btnClose.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnClose.BackColor = Color.White
        btnClose.Cursor = Cursors.Hand
        btnClose.FlatAppearance.BorderSize = 0
        btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(254, 226, 226)
        btnClose.FlatStyle = FlatStyle.Flat
        btnClose.Font = New Font("Segoe UI", 10.5F, FontStyle.Bold)
        btnClose.ForeColor = Color.FromArgb(220, 53, 69)
        btnClose.Location = New Point(1208, 18)
        btnClose.Name = "btnClose"
        btnClose.Size = New Size(32, 32)
        btnClose.TabIndex = 3
        btnClose.TabStop = False
        btnClose.Text = "✕"
        btnClose.UseVisualStyleBackColor = False
        '
        ' lineHeader
        '
        lineHeader.BackColor = Color.FromArgb(226, 232, 240)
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
        ' lineFooter
        '
        lineFooter.BackColor = Color.FromArgb(226, 232, 240)
        lineFooter.Dock = DockStyle.Top
        lineFooter.Location = New Point(0, 0)
        lineFooter.Name = "lineFooter"
        lineFooter.Size = New Size(1258, 1)
        lineFooter.TabIndex = 0
        '
        ' lblInfoGrid
        '
        lblInfoGrid.AutoSize = True
        lblInfoGrid.Font = New Font("Segoe UI", 8.5F)
        lblInfoGrid.ForeColor = Color.FromArgb(100, 116, 139)
        lblInfoGrid.Location = New Point(22, 24)
        lblInfoGrid.Name = "lblInfoGrid"
        lblInfoGrid.Size = New Size(380, 15)
        lblInfoGrid.TabIndex = 1
        lblInfoGrid.Text = "ⓘ  Konfirmasi hasil evaluasi agar dosen dapat melihat rekapitulasi resmi."
        '
        ' btnKirimSemua
        '
        btnKirimSemua.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnKirimSemua.BackColor = Color.FromArgb(0, 70, 132)
        btnKirimSemua.CornerRadius = 8
        btnKirimSemua.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        btnKirimSemua.ForeColor = Color.White
        btnKirimSemua.Icon = IconKind.Check
        btnKirimSemua.Location = New Point(892, 15)
        btnKirimSemua.Name = "btnKirimSemua"
        btnKirimSemua.ShowShadow = False
        btnKirimSemua.Size = New Size(242, 38)
        btnKirimSemua.TabIndex = 2
        btnKirimSemua.Text = "Konfirmasi & Kirim Semua"
        '
        ' btnTutup
        '
        btnTutup.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnTutup.BackColor = Color.FromArgb(220, 53, 69)
        btnTutup.CornerRadius = 8
        btnTutup.DialogResult = DialogResult.Cancel
        btnTutup.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        btnTutup.ForeColor = Color.White
        btnTutup.Location = New Point(1146, 15)
        btnTutup.Name = "btnTutup"
        btnTutup.ShowShadow = False
        btnTutup.Size = New Size(90, 38)
        btnTutup.TabIndex = 3
        btnTutup.Text = "Tutup"
        '
        ' pnlBody
        '
        pnlBody.BackColor = Color.FromArgb(244, 246, 250)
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
        statPengampuan.AccentColor = Color.FromArgb(0, 70, 132)
        statPengampuan.Caption = "TOTAL PENGAMPUAN"
        statPengampuan.Dock = DockStyle.Fill
        statPengampuan.Icon = IconKind.School
        statPengampuan.Location = New Point(0, 0)
        statPengampuan.Margin = New Padding(0, 0, 12, 0)
        statPengampuan.Name = "statPengampuan"
        statPengampuan.Size = New Size(394, 102)
        statPengampuan.Subtitle = "Kelas diampu semester aktif"
        statPengampuan.TabIndex = 0
        statPengampuan.Value = "0 Kelas"
        '
        ' statResponden
        '
        statResponden.AccentColor = Color.FromArgb(5, 150, 105)
        statResponden.Caption = "TOTAL RESPONDEN"
        statResponden.Dock = DockStyle.Fill
        statResponden.Icon = IconKind.Users
        statResponden.Location = New Point(406, 0)
        statResponden.Margin = New Padding(0, 0, 12, 0)
        statResponden.Name = "statResponden"
        statResponden.Size = New Size(394, 102)
        statResponden.Subtitle = "Mahasiswa mengisi evaluasi"
        statResponden.TabIndex = 1
        statResponden.Value = "0 Mhs"
        statResponden.ValueColor = Color.FromArgb(5, 150, 105)
        '
        ' statRataRata
        '
        statRataRata.AccentColor = Color.FromArgb(0, 166, 166)
        statRataRata.Caption = "RATA-RATA NILAI EDOM"
        statRataRata.Dock = DockStyle.Fill
        statRataRata.Icon = IconKind.Star
        statRataRata.Location = New Point(812, 0)
        statRataRata.Margin = New Padding(0)
        statRataRata.Name = "statRataRata"
        statRataRata.Size = New Size(406, 102)
        statRataRata.Subtitle = "Skala penilaian 1 - 100"
        statRataRata.TabIndex = 2
        statRataRata.Value = "- / 100"
        statRataRata.ValueColor = Color.FromArgb(0, 70, 132)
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
        btnTabRekap.BackColor = Color.FromArgb(0, 70, 132)
        btnTabRekap.BorderColor = Color.FromArgb(203, 213, 225)
        btnTabRekap.BorderThickness = 0
        btnTabRekap.CornerRadius = 8
        btnTabRekap.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        btnTabRekap.ForeColor = Color.White
        btnTabRekap.Icon = IconKind.Report
        btnTabRekap.Margin = New Padding(0, 0, 10, 0)
        btnTabRekap.Name = "btnTabRekap"
        btnTabRekap.ShowShadow = False
        btnTabRekap.Size = New Size(224, 34)
        btnTabRekap.TabIndex = 0
        btnTabRekap.Text = "Rekap Mata Kuliah & Kelas"
        '
        ' btnTabKomentar
        '
        btnTabKomentar.BackColor = Color.White
        btnTabKomentar.BorderColor = Color.FromArgb(203, 213, 225)
        btnTabKomentar.BorderThickness = 1
        btnTabKomentar.CornerRadius = 8
        btnTabKomentar.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        btnTabKomentar.ForeColor = Color.FromArgb(71, 85, 105)
        btnTabKomentar.Icon = IconKind.Document
        btnTabKomentar.Margin = New Padding(0, 0, 10, 0)
        btnTabKomentar.Name = "btnTabKomentar"
        btnTabKomentar.ShowShadow = False
        btnTabKomentar.Size = New Size(246, 34)
        btnTabKomentar.TabIndex = 1
        btnTabKomentar.Text = "Masukan & Ulasan Mahasiswa (0)"
        '
        ' cardContent
        '
        cardContent.BackColor = Color.White
        cardContent.BorderColor = Color.FromArgb(226, 232, 240)
        cardContent.BorderThickness = 1
        cardContent.Controls.Add(pnlKomentar)
        cardContent.Controls.Add(gridPengampuan)
        cardContent.CornerRadius = 14
        cardContent.Dock = DockStyle.Fill
        cardContent.Location = New Point(20, 174)
        cardContent.Name = "cardContent"
        cardContent.Padding = New Padding(18, 16, 18, 16)
        cardContent.ShowShadow = False
        cardContent.Size = New Size(1218, 432)
        cardContent.TabIndex = 2
        '
        ' gridPengampuan
        '
        gridPengampuan.Dock = DockStyle.Fill
        gridPengampuan.Location = New Point(18, 16)
        gridPengampuan.Name = "gridPengampuan"
        gridPengampuan.Size = New Size(1182, 400)
        gridPengampuan.TabIndex = 0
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
        ' FormDetailHasilEdomDosen
        '
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(244, 246, 250)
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
        tblStats.ResumeLayout(False)
        pnlTabBar.ResumeLayout(False)
        cardContent.ResumeLayout(False)
        CType(gridPengampuan, ComponentModel.ISupportInitialize).EndInit()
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
