<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class DataAkademikPage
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
        cardStatCount = New RoundedPanel()
        lblActiveCount = New Label()
        pnlTabBar = New FlowLayoutPanel()
        btnTabPeriode = New RoundedButton()
        btnTabKelas = New RoundedButton()
        btnTabMatkul = New RoundedButton()
        btnTabPengampuan = New RoundedButton()
        cardMain = New RoundedPanel()
        pnlSearchRow = New Panel()
        txtCari = New ModernInputBox()
        btnCari = New RoundedButton()
        btnFilter = New RoundedButton()
        pnlActionRow = New Panel()
        lblTabInfo = New Label()
        btnSetAktif = New RoundedButton()
        btnTambah = New RoundedButton()
        pnlGridHost = New Panel()
        gridPeriode = New DataGridView()
        gridKelas = New DataGridView()
        gridMatkul = New DataGridView()
        gridPengampuan = New DataGridView()
        paginationBar = New PaginationBar()
        pnlTopHeader.SuspendLayout()
        cardStatCount.SuspendLayout()
        pnlTabBar.SuspendLayout()
        cardMain.SuspendLayout()
        pnlSearchRow.SuspendLayout()
        pnlActionRow.SuspendLayout()
        pnlGridHost.SuspendLayout()
        CType(gridPeriode, ComponentModel.ISupportInitialize).BeginInit()
        CType(gridKelas, ComponentModel.ISupportInitialize).BeginInit()
        CType(gridMatkul, ComponentModel.ISupportInitialize).BeginInit()
        CType(gridPengampuan, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        '
        ' pnlTopHeader
        '
        pnlTopHeader.BackColor = Color.Transparent
        pnlTopHeader.Controls.Add(cardStatCount)
        pnlTopHeader.Controls.Add(lblPageDesc)
        pnlTopHeader.Controls.Add(lblPageHeading)
        pnlTopHeader.Dock = DockStyle.Top
        pnlTopHeader.Location = New Point(28, 18)
        pnlTopHeader.Name = "pnlTopHeader"
        pnlTopHeader.Size = New Size(1122, 62)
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
        lblPageHeading.Text = "Manajemen Data Akademik"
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
        lblPageDesc.Text = "Kelola Periode Akademik, Kelas, Mata Kuliah, dan Penetapan Pengampuan Dosen"
        '
        ' cardStatCount
        '
        cardStatCount.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        cardStatCount.BackColor = Color.White
        cardStatCount.BorderColor = Color.FromArgb(226, 232, 240)
        cardStatCount.BorderThickness = 1
        cardStatCount.Controls.Add(lblActiveCount)
        cardStatCount.CornerRadius = 10
        cardStatCount.Location = New Point(812, 4)
        cardStatCount.Name = "cardStatCount"
        cardStatCount.ShowShadow = False
        cardStatCount.Size = New Size(310, 46)
        cardStatCount.TabIndex = 2
        '
        ' lblActiveCount
        '
        lblActiveCount.Dock = DockStyle.Fill
        lblActiveCount.Font = New Font("Segoe UI", 8.75F, FontStyle.Bold)
        lblActiveCount.ForeColor = Color.FromArgb(0, 70, 132)
        lblActiveCount.Location = New Point(0, 0)
        lblActiveCount.Name = "lblActiveCount"
        lblActiveCount.Size = New Size(310, 46)
        lblActiveCount.TabIndex = 0
        lblActiveCount.Text = "PERIODE AKADEMIK : 0 DATA"
        lblActiveCount.TextAlign = ContentAlignment.MiddleCenter
        '
        ' pnlTabBar
        '
        pnlTabBar.BackColor = Color.Transparent
        pnlTabBar.Controls.Add(btnTabPeriode)
        pnlTabBar.Controls.Add(btnTabKelas)
        pnlTabBar.Controls.Add(btnTabMatkul)
        pnlTabBar.Controls.Add(btnTabPengampuan)
        pnlTabBar.Dock = DockStyle.Top
        pnlTabBar.Location = New Point(28, 80)
        pnlTabBar.Name = "pnlTabBar"
        pnlTabBar.Padding = New Padding(0, 4, 0, 10)
        pnlTabBar.Size = New Size(1122, 50)
        pnlTabBar.TabIndex = 1
        '
        ' btnTabPeriode
        '
        btnTabPeriode.BackColor = Color.FromArgb(0, 70, 132)
        btnTabPeriode.BorderColor = Color.FromArgb(203, 213, 225)
        btnTabPeriode.BorderThickness = 0
        btnTabPeriode.CornerRadius = 8
        btnTabPeriode.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        btnTabPeriode.ForeColor = Color.White
        btnTabPeriode.Icon = IconKind.Calendar
        btnTabPeriode.Margin = New Padding(0, 0, 10, 0)
        btnTabPeriode.Name = "btnTabPeriode"
        btnTabPeriode.ShowShadow = False
        btnTabPeriode.Size = New Size(168, 36)
        btnTabPeriode.TabIndex = 0
        btnTabPeriode.Text = "Periode Akademik"
        '
        ' btnTabKelas
        '
        btnTabKelas.BackColor = Color.White
        btnTabKelas.BorderColor = Color.FromArgb(203, 213, 225)
        btnTabKelas.BorderThickness = 1
        btnTabKelas.CornerRadius = 8
        btnTabKelas.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        btnTabKelas.ForeColor = Color.FromArgb(71, 85, 105)
        btnTabKelas.Icon = IconKind.Users
        btnTabKelas.Margin = New Padding(0, 0, 10, 0)
        btnTabKelas.Name = "btnTabKelas"
        btnTabKelas.ShowShadow = False
        btnTabKelas.Size = New Size(112, 36)
        btnTabKelas.TabIndex = 1
        btnTabKelas.Text = "Kelas"
        '
        ' btnTabMatkul
        '
        btnTabMatkul.BackColor = Color.White
        btnTabMatkul.BorderColor = Color.FromArgb(203, 213, 225)
        btnTabMatkul.BorderThickness = 1
        btnTabMatkul.CornerRadius = 8
        btnTabMatkul.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        btnTabMatkul.ForeColor = Color.FromArgb(71, 85, 105)
        btnTabMatkul.Icon = IconKind.Document
        btnTabMatkul.Margin = New Padding(0, 0, 10, 0)
        btnTabMatkul.Name = "btnTabMatkul"
        btnTabMatkul.ShowShadow = False
        btnTabMatkul.Size = New Size(140, 36)
        btnTabMatkul.TabIndex = 2
        btnTabMatkul.Text = "Mata Kuliah"
        '
        ' btnTabPengampuan
        '
        btnTabPengampuan.BackColor = Color.White
        btnTabPengampuan.BorderColor = Color.FromArgb(203, 213, 225)
        btnTabPengampuan.BorderThickness = 1
        btnTabPengampuan.CornerRadius = 8
        btnTabPengampuan.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        btnTabPengampuan.ForeColor = Color.FromArgb(71, 85, 105)
        btnTabPengampuan.Icon = IconKind.School
        btnTabPengampuan.Margin = New Padding(0, 0, 10, 0)
        btnTabPengampuan.Name = "btnTabPengampuan"
        btnTabPengampuan.ShowShadow = False
        btnTabPengampuan.Size = New Size(160, 36)
        btnTabPengampuan.TabIndex = 3
        btnTabPengampuan.Text = "Pengampuan"
        '
        ' cardMain
        '
        cardMain.BackColor = Color.White
        cardMain.BorderColor = Color.FromArgb(226, 232, 240)
        cardMain.BorderThickness = 1
        cardMain.Controls.Add(pnlGridHost)
        cardMain.Controls.Add(paginationBar)
        cardMain.Controls.Add(pnlActionRow)
        cardMain.Controls.Add(pnlSearchRow)
        cardMain.CornerRadius = 14
        cardMain.Dock = DockStyle.Fill
        cardMain.Location = New Point(28, 130)
        cardMain.Name = "cardMain"
        cardMain.Padding = New Padding(22, 18, 22, 14)
        cardMain.ShowShadow = False
        cardMain.Size = New Size(1122, 534)
        cardMain.TabIndex = 2
        '
        ' pnlSearchRow
        '
        pnlSearchRow.BackColor = Color.White
        pnlSearchRow.Controls.Add(btnFilter)
        pnlSearchRow.Controls.Add(btnCari)
        pnlSearchRow.Controls.Add(txtCari)
        pnlSearchRow.Dock = DockStyle.Top
        pnlSearchRow.Location = New Point(22, 18)
        pnlSearchRow.Name = "pnlSearchRow"
        pnlSearchRow.Size = New Size(1078, 46)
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
        txtCari.PlaceholderText = "Cari tahun ajaran atau semester..."
        txtCari.Size = New Size(786, 38)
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
        btnCari.Location = New Point(798, 2)
        btnCari.Name = "btnCari"
        btnCari.ShowShadow = False
        btnCari.Size = New Size(94, 38)
        btnCari.TabIndex = 1
        btnCari.Text = "Cari"
        '
        ' btnFilter
        '
        btnFilter.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnFilter.BackColor = Color.White
        btnFilter.BorderColor = Color.FromArgb(0, 70, 132)
        btnFilter.BorderThickness = 1
        btnFilter.CornerRadius = 8
        btnFilter.Font = New Font("Segoe UI", 9.0F, FontStyle.Regular)
        btnFilter.ForeColor = Color.FromArgb(30, 41, 59)
        btnFilter.Icon = IconKind.Filter
        btnFilter.Location = New Point(904, 2)
        btnFilter.Name = "btnFilter"
        btnFilter.ShowShadow = False
        btnFilter.Size = New Size(174, 38)
        btnFilter.TabIndex = 2
        btnFilter.Text = "Filter  ▾"
        '
        ' pnlActionRow
        '
        pnlActionRow.BackColor = Color.White
        pnlActionRow.Controls.Add(btnTambah)
        pnlActionRow.Controls.Add(btnSetAktif)
        pnlActionRow.Controls.Add(lblTabInfo)
        pnlActionRow.Dock = DockStyle.Top
        pnlActionRow.Location = New Point(22, 64)
        pnlActionRow.Name = "pnlActionRow"
        pnlActionRow.Size = New Size(1078, 46)
        pnlActionRow.TabIndex = 1
        '
        ' lblTabInfo
        '
        lblTabInfo.AutoSize = True
        lblTabInfo.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        lblTabInfo.ForeColor = Color.FromArgb(0, 43, 80)
        lblTabInfo.Location = New Point(2, 12)
        lblTabInfo.Name = "lblTabInfo"
        lblTabInfo.Size = New Size(280, 19)
        lblTabInfo.TabIndex = 0
        lblTabInfo.Text = "Periode Akademik (Hanya Satu Aktif)"
        '
        ' btnSetAktif
        '
        btnSetAktif.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnSetAktif.BackColor = Color.White
        btnSetAktif.BorderColor = Color.FromArgb(217, 119, 6)
        btnSetAktif.BorderThickness = 1
        btnSetAktif.CornerRadius = 8
        btnSetAktif.Font = New Font("Segoe UI", 8.75F, FontStyle.Bold)
        btnSetAktif.ForeColor = Color.FromArgb(180, 83, 9)
        btnSetAktif.Icon = IconKind.Star
        btnSetAktif.Location = New Point(792, 4)
        btnSetAktif.Name = "btnSetAktif"
        btnSetAktif.ShowShadow = False
        btnSetAktif.Size = New Size(136, 36)
        btnSetAktif.TabIndex = 1
        btnSetAktif.Text = "Jadikan Aktif"
        '
        ' btnTambah
        '
        btnTambah.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnTambah.BackColor = Color.FromArgb(0, 70, 132)
        btnTambah.CornerRadius = 8
        btnTambah.Font = New Font("Segoe UI", 8.75F, FontStyle.Bold)
        btnTambah.ForeColor = Color.White
        btnTambah.Icon = IconKind.Add
        btnTambah.Location = New Point(940, 4)
        btnTambah.Name = "btnTambah"
        btnTambah.ShowShadow = False
        btnTambah.Size = New Size(138, 36)
        btnTambah.TabIndex = 2
        btnTambah.Text = "Tambah Data"
        '
        ' paginationBar
        '
        paginationBar.BackColor = Color.White
        paginationBar.Dock = DockStyle.Bottom
        paginationBar.Location = New Point(22, 474)
        paginationBar.Name = "paginationBar"
        paginationBar.Size = New Size(1078, 46)
        paginationBar.TabIndex = 3
        '
        ' pnlGridHost
        '
        pnlGridHost.BackColor = Color.White
        pnlGridHost.Controls.Add(gridPengampuan)
        pnlGridHost.Controls.Add(gridMatkul)
        pnlGridHost.Controls.Add(gridKelas)
        pnlGridHost.Controls.Add(gridPeriode)
        pnlGridHost.Dock = DockStyle.Fill
        pnlGridHost.Location = New Point(22, 110)
        pnlGridHost.Name = "pnlGridHost"
        pnlGridHost.Size = New Size(1078, 364)
        pnlGridHost.TabIndex = 2
        '
        ' gridPeriode
        '
        gridPeriode.Dock = DockStyle.Fill
        gridPeriode.Name = "gridPeriode"
        gridPeriode.TabIndex = 0
        '
        ' gridKelas
        '
        gridKelas.Dock = DockStyle.Fill
        gridKelas.Name = "gridKelas"
        gridKelas.TabIndex = 1
        gridKelas.Visible = False
        '
        ' gridMatkul
        '
        gridMatkul.Dock = DockStyle.Fill
        gridMatkul.Name = "gridMatkul"
        gridMatkul.TabIndex = 2
        gridMatkul.Visible = False
        '
        ' gridPengampuan
        '
        gridPengampuan.Dock = DockStyle.Fill
        gridPengampuan.Name = "gridPengampuan"
        gridPengampuan.TabIndex = 3
        gridPengampuan.Visible = False
        '
        ' DataAkademikPage
        '
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        Controls.Add(cardMain)
        Controls.Add(pnlTabBar)
        Controls.Add(pnlTopHeader)
        Name = "DataAkademikPage"
        Padding = New Padding(28, 18, 28, 20)
        Size = New Size(1178, 684)
        pnlTopHeader.ResumeLayout(False)
        pnlTopHeader.PerformLayout()
        cardStatCount.ResumeLayout(False)
        pnlTabBar.ResumeLayout(False)
        cardMain.ResumeLayout(False)
        pnlSearchRow.ResumeLayout(False)
        pnlActionRow.ResumeLayout(False)
        pnlActionRow.PerformLayout()
        pnlGridHost.ResumeLayout(False)
        CType(gridPeriode, ComponentModel.ISupportInitialize).EndInit()
        CType(gridKelas, ComponentModel.ISupportInitialize).EndInit()
        CType(gridMatkul, ComponentModel.ISupportInitialize).EndInit()
        CType(gridPengampuan, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlTopHeader As Panel
    Friend WithEvents lblPageHeading As Label
    Friend WithEvents lblPageDesc As Label
    Friend WithEvents cardStatCount As RoundedPanel
    Friend WithEvents lblActiveCount As Label
    Friend WithEvents pnlTabBar As FlowLayoutPanel
    Friend WithEvents btnTabPeriode As RoundedButton
    Friend WithEvents btnTabKelas As RoundedButton
    Friend WithEvents btnTabMatkul As RoundedButton
    Friend WithEvents btnTabPengampuan As RoundedButton
    Friend WithEvents cardMain As RoundedPanel
    Friend WithEvents pnlSearchRow As Panel
    Friend WithEvents txtCari As ModernInputBox
    Friend WithEvents btnCari As RoundedButton
    Friend WithEvents btnFilter As RoundedButton
    Friend WithEvents pnlActionRow As Panel
    Friend WithEvents lblTabInfo As Label
    Friend WithEvents btnSetAktif As RoundedButton
    Friend WithEvents btnTambah As RoundedButton
    Friend WithEvents pnlGridHost As Panel
    Friend WithEvents gridPeriode As DataGridView
    Friend WithEvents gridKelas As DataGridView
    Friend WithEvents gridMatkul As DataGridView
    Friend WithEvents gridPengampuan As DataGridView
    Friend WithEvents paginationBar As PaginationBar

End Class
