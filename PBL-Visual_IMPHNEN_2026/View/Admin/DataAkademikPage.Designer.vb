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
        cardStatCount = New RoundedPanel()
        lblActiveCount = New Label()
        lblPageDesc = New Label()
        lblPageHeading = New Label()
        pnlTabBar = New FlowLayoutPanel()
        btnTabPeriode = New RoundedButton()
        btnTabKelas = New RoundedButton()
        btnTabMatkul = New RoundedButton()
        btnTabPengampuan = New RoundedButton()
        cardMain = New RoundedPanel()
        pnlGridHost = New Panel()
        gridPengampuan = New DataGridView()
        gridMatkul = New DataGridView()
        gridKelas = New DataGridView()
        gridPeriode = New DataGridView()
        paginationBar = New PaginationBar()
        pnlActionRow = New Panel()
        btnTambah = New RoundedButton()
        btnSetAktif = New RoundedButton()
        lblTabInfo = New Label()
        pnlSearchRow = New Panel()
        btnFilter = New RoundedButton()
        btnCari = New RoundedButton()
        txtCari = New ModernInputBox()
        pnlTopHeader.SuspendLayout()
        cardStatCount.SuspendLayout()
        pnlTabBar.SuspendLayout()
        cardMain.SuspendLayout()
        pnlGridHost.SuspendLayout()
        CType(gridPengampuan, ComponentModel.ISupportInitialize).BeginInit()
        CType(gridMatkul, ComponentModel.ISupportInitialize).BeginInit()
        CType(gridKelas, ComponentModel.ISupportInitialize).BeginInit()
        CType(gridPeriode, ComponentModel.ISupportInitialize).BeginInit()
        pnlActionRow.SuspendLayout()
        pnlSearchRow.SuspendLayout()
        SuspendLayout()
        ' 
        ' pnlTopHeader
        ' 
        pnlTopHeader.BackColor = Color.Transparent
        pnlTopHeader.Controls.Add(cardStatCount)
        pnlTopHeader.Controls.Add(lblPageDesc)
        pnlTopHeader.Controls.Add(lblPageHeading)
        pnlTopHeader.Dock = DockStyle.Top
        pnlTopHeader.Location = New Point(36, 25)
        pnlTopHeader.Margin = New Padding(4)
        pnlTopHeader.Name = "pnlTopHeader"
        pnlTopHeader.Size = New Size(1799, 87)
        pnlTopHeader.TabIndex = 0
        ' 
        ' cardStatCount
        ' 
        cardStatCount.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        cardStatCount.BackColor = Color.White
        cardStatCount.BorderColor = Color.FromArgb(CByte(226), CByte(232), CByte(240))
        cardStatCount.Controls.Add(lblActiveCount)
        cardStatCount.CornerRadius = 10
        cardStatCount.Location = New Point(1400, 6)
        cardStatCount.Margin = New Padding(4)
        cardStatCount.Name = "cardStatCount"
        cardStatCount.Size = New Size(399, 64)
        cardStatCount.TabIndex = 2
        ' 
        ' lblActiveCount
        ' 
        lblActiveCount.Dock = DockStyle.Fill
        lblActiveCount.Font = New Font("Segoe UI", 8.75F, FontStyle.Bold)
        lblActiveCount.ForeColor = Color.FromArgb(CByte(0), CByte(70), CByte(132))
        lblActiveCount.Location = New Point(0, 0)
        lblActiveCount.Margin = New Padding(4, 0, 4, 0)
        lblActiveCount.Name = "lblActiveCount"
        lblActiveCount.Size = New Size(399, 64)
        lblActiveCount.TabIndex = 0
        lblActiveCount.Text = "PERIODE AKADEMIK : 0 DATA"
        lblActiveCount.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblPageDesc
        ' 
        lblPageDesc.AutoSize = True
        lblPageDesc.Font = New Font("Segoe UI", 9F)
        lblPageDesc.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        lblPageDesc.Location = New Point(3, 45)
        lblPageDesc.Margin = New Padding(4, 0, 4, 0)
        lblPageDesc.Name = "lblPageDesc"
        lblPageDesc.Size = New Size(544, 20)
        lblPageDesc.TabIndex = 1
        lblPageDesc.Text = "Kelola Periode Akademik, Kelas, Mata Kuliah, dan Penetapan Pengampuan Dosen"
        ' 
        ' lblPageHeading
        ' 
        lblPageHeading.AutoSize = True
        lblPageHeading.Font = New Font("Segoe UI", 16F, FontStyle.Bold)
        lblPageHeading.ForeColor = Color.FromArgb(CByte(26), CByte(26), CByte(26))
        lblPageHeading.Location = New Point(0, 0)
        lblPageHeading.Margin = New Padding(4, 0, 4, 0)
        lblPageHeading.Name = "lblPageHeading"
        lblPageHeading.Size = New Size(372, 37)
        lblPageHeading.TabIndex = 0
        lblPageHeading.Text = "Manajemen Data Akademik"
        ' 
        ' pnlTabBar
        ' 
        pnlTabBar.BackColor = Color.Transparent
        pnlTabBar.Controls.Add(btnTabPeriode)
        pnlTabBar.Controls.Add(btnTabKelas)
        pnlTabBar.Controls.Add(btnTabMatkul)
        pnlTabBar.Controls.Add(btnTabPengampuan)
        pnlTabBar.Dock = DockStyle.Top
        pnlTabBar.Location = New Point(36, 112)
        pnlTabBar.Margin = New Padding(4)
        pnlTabBar.Name = "pnlTabBar"
        pnlTabBar.Padding = New Padding(0, 6, 0, 14)
        pnlTabBar.Size = New Size(1799, 70)
        pnlTabBar.TabIndex = 1
        ' 
        ' btnTabPeriode
        ' 
        btnTabPeriode.BackColor = Color.FromArgb(CByte(0), CByte(70), CByte(132))
        btnTabPeriode.BorderColor = Color.FromArgb(CByte(203), CByte(213), CByte(225))
        btnTabPeriode.CornerRadius = 8
        btnTabPeriode.FlatStyle = FlatStyle.Flat
        btnTabPeriode.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnTabPeriode.ForeColor = Color.White
        btnTabPeriode.Icon = IconKind.Calendar
        btnTabPeriode.Location = New Point(0, 6)
        btnTabPeriode.Margin = New Padding(0, 0, 13, 0)
        btnTabPeriode.Name = "btnTabPeriode"
        btnTabPeriode.ShowShadow = False
        btnTabPeriode.Size = New Size(216, 50)
        btnTabPeriode.TabIndex = 0
        btnTabPeriode.Text = "Periode Akademik"
        btnTabPeriode.UseVisualStyleBackColor = False
        ' 
        ' btnTabKelas
        ' 
        btnTabKelas.BackColor = Color.White
        btnTabKelas.BorderColor = Color.FromArgb(CByte(203), CByte(213), CByte(225))
        btnTabKelas.BorderThickness = 1
        btnTabKelas.CornerRadius = 8
        btnTabKelas.FlatStyle = FlatStyle.Flat
        btnTabKelas.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnTabKelas.ForeColor = Color.FromArgb(CByte(71), CByte(85), CByte(105))
        btnTabKelas.Icon = IconKind.Users
        btnTabKelas.Location = New Point(229, 6)
        btnTabKelas.Margin = New Padding(0, 0, 13, 0)
        btnTabKelas.Name = "btnTabKelas"
        btnTabKelas.ShowShadow = False
        btnTabKelas.Size = New Size(144, 50)
        btnTabKelas.TabIndex = 1
        btnTabKelas.Text = "Kelas"
        btnTabKelas.UseVisualStyleBackColor = False
        ' 
        ' btnTabMatkul
        ' 
        btnTabMatkul.BackColor = Color.White
        btnTabMatkul.BorderColor = Color.FromArgb(CByte(203), CByte(213), CByte(225))
        btnTabMatkul.BorderThickness = 1
        btnTabMatkul.CornerRadius = 8
        btnTabMatkul.FlatStyle = FlatStyle.Flat
        btnTabMatkul.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnTabMatkul.ForeColor = Color.FromArgb(CByte(71), CByte(85), CByte(105))
        btnTabMatkul.Icon = IconKind.Document
        btnTabMatkul.Location = New Point(386, 6)
        btnTabMatkul.Margin = New Padding(0, 0, 13, 0)
        btnTabMatkul.Name = "btnTabMatkul"
        btnTabMatkul.ShowShadow = False
        btnTabMatkul.Size = New Size(180, 50)
        btnTabMatkul.TabIndex = 2
        btnTabMatkul.Text = "Mata Kuliah"
        btnTabMatkul.UseVisualStyleBackColor = False
        ' 
        ' btnTabPengampuan
        ' 
        btnTabPengampuan.BackColor = Color.White
        btnTabPengampuan.BorderColor = Color.FromArgb(CByte(203), CByte(213), CByte(225))
        btnTabPengampuan.BorderThickness = 1
        btnTabPengampuan.CornerRadius = 8
        btnTabPengampuan.FlatStyle = FlatStyle.Flat
        btnTabPengampuan.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnTabPengampuan.ForeColor = Color.FromArgb(CByte(71), CByte(85), CByte(105))
        btnTabPengampuan.Icon = IconKind.School
        btnTabPengampuan.Location = New Point(579, 6)
        btnTabPengampuan.Margin = New Padding(0, 0, 13, 0)
        btnTabPengampuan.Name = "btnTabPengampuan"
        btnTabPengampuan.ShowShadow = False
        btnTabPengampuan.Size = New Size(206, 50)
        btnTabPengampuan.TabIndex = 3
        btnTabPengampuan.Text = "Pengampuan"
        btnTabPengampuan.UseVisualStyleBackColor = False
        ' 
        ' cardMain
        ' 
        cardMain.BackColor = Color.White
        cardMain.BorderColor = Color.FromArgb(CByte(226), CByte(232), CByte(240))
        cardMain.Controls.Add(pnlGridHost)
        cardMain.Controls.Add(paginationBar)
        cardMain.Controls.Add(pnlActionRow)
        cardMain.Controls.Add(pnlSearchRow)
        cardMain.CornerRadius = 14
        cardMain.Dock = DockStyle.Fill
        cardMain.Location = New Point(36, 182)
        cardMain.Margin = New Padding(4)
        cardMain.Name = "cardMain"
        cardMain.Padding = New Padding(28, 25, 28, 20)
        cardMain.Size = New Size(1799, 547)
        cardMain.TabIndex = 2
        ' 
        ' pnlGridHost
        ' 
        pnlGridHost.BackColor = Color.White
        pnlGridHost.Controls.Add(gridPengampuan)
        pnlGridHost.Controls.Add(gridMatkul)
        pnlGridHost.Controls.Add(gridKelas)
        pnlGridHost.Controls.Add(gridPeriode)
        pnlGridHost.Dock = DockStyle.Fill
        pnlGridHost.Location = New Point(28, 156)
        pnlGridHost.Margin = New Padding(4)
        pnlGridHost.Name = "pnlGridHost"
        pnlGridHost.Size = New Size(1743, 307)
        pnlGridHost.TabIndex = 2
        ' 
        ' gridPengampuan
        ' 
        gridPengampuan.ColumnHeadersHeight = 29
        gridPengampuan.Dock = DockStyle.Fill
        gridPengampuan.Location = New Point(0, 0)
        gridPengampuan.Margin = New Padding(4)
        gridPengampuan.Name = "gridPengampuan"
        gridPengampuan.RowHeadersWidth = 51
        gridPengampuan.Size = New Size(1743, 307)
        gridPengampuan.TabIndex = 3
        gridPengampuan.Visible = False
        ' 
        ' gridMatkul
        ' 
        gridMatkul.ColumnHeadersHeight = 29
        gridMatkul.Dock = DockStyle.Fill
        gridMatkul.Location = New Point(0, 0)
        gridMatkul.Margin = New Padding(4)
        gridMatkul.Name = "gridMatkul"
        gridMatkul.RowHeadersWidth = 51
        gridMatkul.Size = New Size(1743, 307)
        gridMatkul.TabIndex = 2
        gridMatkul.Visible = False
        ' 
        ' gridKelas
        ' 
        gridKelas.ColumnHeadersHeight = 29
        gridKelas.Dock = DockStyle.Fill
        gridKelas.Location = New Point(0, 0)
        gridKelas.Margin = New Padding(4)
        gridKelas.Name = "gridKelas"
        gridKelas.RowHeadersWidth = 51
        gridKelas.Size = New Size(1743, 307)
        gridKelas.TabIndex = 1
        gridKelas.Visible = False
        ' 
        ' gridPeriode
        ' 
        gridPeriode.ColumnHeadersHeight = 29
        gridPeriode.Dock = DockStyle.Fill
        gridPeriode.Location = New Point(0, 0)
        gridPeriode.Margin = New Padding(4)
        gridPeriode.Name = "gridPeriode"
        gridPeriode.RowHeadersWidth = 51
        gridPeriode.Size = New Size(1743, 307)
        gridPeriode.TabIndex = 0
        ' 
        ' paginationBar
        ' 
        paginationBar.BackColor = Color.White
        paginationBar.Dock = DockStyle.Bottom
        paginationBar.Location = New Point(28, 463)
        paginationBar.Margin = New Padding(4)
        paginationBar.Name = "paginationBar"
        paginationBar.Padding = New Padding(5, 8, 5, 3)
        paginationBar.Size = New Size(1743, 64)
        paginationBar.TabIndex = 3
        ' 
        ' pnlActionRow
        ' 
        pnlActionRow.BackColor = Color.White
        pnlActionRow.Controls.Add(btnTambah)
        pnlActionRow.Controls.Add(btnSetAktif)
        pnlActionRow.Controls.Add(lblTabInfo)
        pnlActionRow.Dock = DockStyle.Top
        pnlActionRow.Location = New Point(28, 89)
        pnlActionRow.Margin = New Padding(4)
        pnlActionRow.Name = "pnlActionRow"
        pnlActionRow.Size = New Size(1743, 67)
        pnlActionRow.TabIndex = 1
        ' 
        ' btnTambah
        ' 
        btnTambah.BackColor = Color.FromArgb(CByte(0), CByte(70), CByte(132))
        btnTambah.BorderColor = Color.FromArgb(CByte(203), CByte(213), CByte(225))
        btnTambah.CornerRadius = 8
        btnTambah.FlatStyle = FlatStyle.Flat
        btnTambah.Font = New Font("Segoe UI", 8.75F, FontStyle.Bold)
        btnTambah.ForeColor = Color.White
        btnTambah.Icon = IconKind.Add
        btnTambah.Location = New Point(1191, 7)
        btnTambah.Margin = New Padding(4)
        btnTambah.Name = "btnTambah"
        btnTambah.ShowShadow = False
        btnTambah.Size = New Size(195, 50)
        btnTambah.TabIndex = 2
        btnTambah.Text = "Tambah Periode"
        btnTambah.UseVisualStyleBackColor = False
        ' 
        ' btnSetAktif
        ' 
        btnSetAktif.BackColor = Color.White
        btnSetAktif.BorderColor = Color.FromArgb(CByte(0), CByte(70), CByte(132))
        btnSetAktif.BorderThickness = 1
        btnSetAktif.CornerRadius = 8
        btnSetAktif.FlatStyle = FlatStyle.Flat
        btnSetAktif.Font = New Font("Segoe UI", 8.75F, FontStyle.Bold)
        btnSetAktif.ForeColor = Color.FromArgb(CByte(0), CByte(70), CByte(132))
        btnSetAktif.Location = New Point(987, 7)
        btnSetAktif.Margin = New Padding(4)
        btnSetAktif.Name = "btnSetAktif"
        btnSetAktif.ShowShadow = False
        btnSetAktif.Size = New Size(188, 50)
        btnSetAktif.TabIndex = 1
        btnSetAktif.Text = "Ubah Status  ▾"
        btnSetAktif.UseVisualStyleBackColor = False
        ' 
        ' lblTabInfo
        ' 
        lblTabInfo.AutoSize = True
        lblTabInfo.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        lblTabInfo.ForeColor = Color.FromArgb(CByte(0), CByte(43), CByte(80))
        lblTabInfo.Location = New Point(3, 18)
        lblTabInfo.Margin = New Padding(4, 0, 4, 0)
        lblTabInfo.Name = "lblTabInfo"
        lblTabInfo.Size = New Size(214, 23)
        lblTabInfo.TabIndex = 0
        lblTabInfo.Text = "Daftar Periode Akademik"
        lblTabInfo.UseMnemonic = False
        ' 
        ' pnlSearchRow
        ' 
        pnlSearchRow.BackColor = Color.White
        pnlSearchRow.Controls.Add(btnFilter)
        pnlSearchRow.Controls.Add(btnCari)
        pnlSearchRow.Controls.Add(txtCari)
        pnlSearchRow.Dock = DockStyle.Top
        pnlSearchRow.Location = New Point(28, 25)
        pnlSearchRow.Margin = New Padding(4)
        pnlSearchRow.Name = "pnlSearchRow"
        pnlSearchRow.Size = New Size(1743, 64)
        pnlSearchRow.TabIndex = 0
        ' 
        ' btnFilter
        ' 
        btnFilter.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnFilter.BackColor = Color.White
        btnFilter.BorderColor = Color.FromArgb(CByte(0), CByte(70), CByte(132))
        btnFilter.BorderThickness = 1
        btnFilter.CornerRadius = 8
        btnFilter.FlatStyle = FlatStyle.Flat
        btnFilter.Font = New Font("Segoe UI", 9F)
        btnFilter.ForeColor = Color.FromArgb(CByte(30), CByte(41), CByte(59))
        btnFilter.Icon = IconKind.Filter
        btnFilter.Location = New Point(1519, 3)
        btnFilter.Margin = New Padding(4)
        btnFilter.Name = "btnFilter"
        btnFilter.ShowShadow = False
        btnFilter.Size = New Size(224, 53)
        btnFilter.TabIndex = 2
        btnFilter.Text = "Filter  ▾"
        btnFilter.UseVisualStyleBackColor = False
        ' 
        ' btnCari
        ' 
        btnCari.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnCari.BackColor = Color.FromArgb(CByte(0), CByte(70), CByte(132))
        btnCari.BorderColor = Color.FromArgb(CByte(203), CByte(213), CByte(225))
        btnCari.CornerRadius = 8
        btnCari.FlatStyle = FlatStyle.Flat
        btnCari.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnCari.ForeColor = Color.White
        btnCari.Icon = IconKind.Search
        btnCari.Location = New Point(1383, 3)
        btnCari.Margin = New Padding(4)
        btnCari.Name = "btnCari"
        btnCari.ShowShadow = False
        btnCari.Size = New Size(121, 53)
        btnCari.TabIndex = 1
        btnCari.Text = "Cari"
        btnCari.UseVisualStyleBackColor = False
        ' 
        ' txtCari
        ' 
        txtCari.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        txtCari.BackColor = Color.White
        txtCari.BorderColor = Color.FromArgb(CByte(226), CByte(232), CByte(240))
        txtCari.CornerRadius = 8
        txtCari.FocusedBorderColor = Color.FromArgb(CByte(0), CByte(70), CByte(132))
        txtCari.Font = New Font("Segoe UI", 9.5F)
        txtCari.Icon = IconKind.Search
        txtCari.IconColor = Color.FromArgb(CByte(148), CByte(163), CByte(184))
        txtCari.Location = New Point(0, 3)
        txtCari.Margin = New Padding(4)
        txtCari.Name = "txtCari"
        txtCari.PasswordRevealed = False
        txtCari.PlaceholderText = "Cari tahun ajaran atau semester..."
        txtCari.Size = New Size(1368, 53)
        txtCari.TabIndex = 0
        txtCari.TabStop = False
        ' 
        ' DataAkademikPage
        ' 
        AutoScaleDimensions = New SizeF(9F, 21F)
        AutoScaleMode = AutoScaleMode.Font
        Controls.Add(cardMain)
        Controls.Add(pnlTabBar)
        Controls.Add(pnlTopHeader)
        Margin = New Padding(4)
        Name = "DataAkademikPage"
        Padding = New Padding(36, 25, 36, 28)
        Size = New Size(1871, 757)
        pnlTopHeader.ResumeLayout(False)
        pnlTopHeader.PerformLayout()
        cardStatCount.ResumeLayout(False)
        pnlTabBar.ResumeLayout(False)
        cardMain.ResumeLayout(False)
        pnlGridHost.ResumeLayout(False)
        CType(gridPengampuan, ComponentModel.ISupportInitialize).EndInit()
        CType(gridMatkul, ComponentModel.ISupportInitialize).EndInit()
        CType(gridKelas, ComponentModel.ISupportInitialize).EndInit()
        CType(gridPeriode, ComponentModel.ISupportInitialize).EndInit()
        pnlActionRow.ResumeLayout(False)
        pnlActionRow.PerformLayout()
        pnlSearchRow.ResumeLayout(False)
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
