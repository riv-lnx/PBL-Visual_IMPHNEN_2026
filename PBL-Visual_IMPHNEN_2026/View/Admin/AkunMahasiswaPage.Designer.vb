<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class AkunMahasiswaPage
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
        cardMain = New RoundedPanel()
        pnlSearchRow = New Panel()
        txtCari = New ModernInputBox()
        btnCari = New RoundedButton()
        btnFilter = New RoundedButton()
        pnlActionRow = New Panel()
        chkPilihSemua = New CheckBox()
        btnUbahStatus = New RoundedButton()
        btnTambah = New RoundedButton()
        gridMahasiswa = New DataGridView()
        paginationBar = New PaginationBar()
        pnlTopHeader.SuspendLayout()
        cardStatCount.SuspendLayout()
        cardMain.SuspendLayout()
        pnlSearchRow.SuspendLayout()
        pnlActionRow.SuspendLayout()
        CType(gridMahasiswa, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        '
        ' pnlTopHeader
        '
        pnlTopHeader.BackColor = Color.Transparent
        pnlTopHeader.Controls.Add(cardStatCount)
        pnlTopHeader.Controls.Add(lblPageDesc)
        pnlTopHeader.Controls.Add(lblPageHeading)
        pnlTopHeader.Dock = DockStyle.Top
        pnlTopHeader.Location = New Point(28, 20)
        pnlTopHeader.Name = "pnlTopHeader"
        pnlTopHeader.Padding = New Padding(0, 0, 0, 14)
        pnlTopHeader.Size = New Size(1122, 68)
        pnlTopHeader.TabIndex = 0
        '
        ' lblPageHeading
        '
        lblPageHeading.AutoSize = True
        lblPageHeading.Font = New Font("Segoe UI", 16.0F, FontStyle.Bold)
        lblPageHeading.ForeColor = Color.FromArgb(26, 26, 26)
        lblPageHeading.Location = New Point(0, 2)
        lblPageHeading.Name = "lblPageHeading"
        lblPageHeading.Size = New Size(280, 30)
        lblPageHeading.TabIndex = 0
        lblPageHeading.Text = "Manajemen Akun Mahasiswa"
        '
        ' lblPageDesc
        '
        lblPageDesc.AutoSize = True
        lblPageDesc.Font = New Font("Segoe UI", 9.0F)
        lblPageDesc.ForeColor = Color.FromArgb(100, 116, 139)
        lblPageDesc.Location = New Point(2, 34)
        lblPageDesc.Name = "lblPageDesc"
        lblPageDesc.Size = New Size(290, 16)
        lblPageDesc.TabIndex = 1
        lblPageDesc.Text = "Sistem EDOM Politeknik Negeri Jakarta"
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
        cardStatCount.Size = New Size(310, 48)
        cardStatCount.TabIndex = 2
        '
        ' lblActiveCount
        '
        lblActiveCount.Dock = DockStyle.Fill
        lblActiveCount.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblActiveCount.ForeColor = Color.FromArgb(0, 70, 132)
        lblActiveCount.Location = New Point(0, 0)
        lblActiveCount.Name = "lblActiveCount"
        lblActiveCount.Size = New Size(310, 48)
        lblActiveCount.TabIndex = 0
        lblActiveCount.Text = "JUMLAH MAHASISWA AKTIF : 0 AKUN"
        lblActiveCount.TextAlign = ContentAlignment.MiddleCenter
        '
        ' cardMain
        '
        cardMain.BackColor = Color.White
        cardMain.BorderColor = Color.FromArgb(226, 232, 240)
        cardMain.BorderThickness = 1
        cardMain.Controls.Add(gridMahasiswa)
        cardMain.Controls.Add(paginationBar)
        cardMain.Controls.Add(pnlActionRow)
        cardMain.Controls.Add(pnlSearchRow)
        cardMain.CornerRadius = 14
        cardMain.Dock = DockStyle.Fill
        cardMain.Location = New Point(28, 88)
        cardMain.Name = "cardMain"
        cardMain.Padding = New Padding(22, 20, 22, 16)
        cardMain.ShowShadow = False
        cardMain.Size = New Size(1122, 576)
        cardMain.TabIndex = 1
        '
        ' pnlSearchRow
        '
        pnlSearchRow.BackColor = Color.White
        pnlSearchRow.Controls.Add(btnFilter)
        pnlSearchRow.Controls.Add(btnCari)
        pnlSearchRow.Controls.Add(txtCari)
        pnlSearchRow.Dock = DockStyle.Top
        pnlSearchRow.Location = New Point(22, 20)
        pnlSearchRow.Name = "pnlSearchRow"
        pnlSearchRow.Size = New Size(1078, 48)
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
        txtCari.IsPassword = False
        txtCari.Location = New Point(0, 2)
        txtCari.Name = "txtCari"
        txtCari.PlaceholderText = "Cari nama, email, atau NIM mahasiswa..."
        txtCari.ShowTogglePassword = False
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
        pnlActionRow.Controls.Add(btnUbahStatus)
        pnlActionRow.Controls.Add(chkPilihSemua)
        pnlActionRow.Dock = DockStyle.Top
        pnlActionRow.Location = New Point(22, 68)
        pnlActionRow.Name = "pnlActionRow"
        pnlActionRow.Size = New Size(1078, 48)
        pnlActionRow.TabIndex = 1
        '
        ' chkPilihSemua
        '
        chkPilihSemua.AutoSize = True
        chkPilihSemua.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        chkPilihSemua.ForeColor = Color.FromArgb(51, 65, 85)
        chkPilihSemua.Location = New Point(12, 13)
        chkPilihSemua.Name = "chkPilihSemua"
        chkPilihSemua.Size = New Size(96, 19)
        chkPilihSemua.TabIndex = 0
        chkPilihSemua.Text = "Pilih Semua"
        chkPilihSemua.UseVisualStyleBackColor = True
        '
        ' btnUbahStatus
        '
        btnUbahStatus.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnUbahStatus.BackColor = Color.White
        btnUbahStatus.BorderColor = Color.FromArgb(148, 163, 184)
        btnUbahStatus.BorderThickness = 1
        btnUbahStatus.CornerRadius = 8
        btnUbahStatus.Font = New Font("Segoe UI", 8.75F, FontStyle.Bold)
        btnUbahStatus.ForeColor = Color.FromArgb(30, 41, 59)
        btnUbahStatus.Location = New Point(800, 4)
        btnUbahStatus.Name = "btnUbahStatus"
        btnUbahStatus.ShowShadow = False
        btnUbahStatus.Size = New Size(128, 36)
        btnUbahStatus.TabIndex = 1
        btnUbahStatus.Text = "Ubah Status  ▾"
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
        paginationBar.Location = New Point(22, 514)
        paginationBar.Name = "paginationBar"
        paginationBar.Size = New Size(1078, 46)
        paginationBar.TabIndex = 3
        '
        ' gridMahasiswa
        '
        gridMahasiswa.Dock = DockStyle.Fill
        gridMahasiswa.Location = New Point(22, 116)
        gridMahasiswa.Name = "gridMahasiswa"
        gridMahasiswa.Size = New Size(1078, 398)
        gridMahasiswa.TabIndex = 2
        '
        ' AkunMahasiswaPage
        '
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        Controls.Add(cardMain)
        Controls.Add(pnlTopHeader)
        Name = "AkunMahasiswaPage"
        Padding = New Padding(28, 20, 28, 20)
        Size = New Size(1178, 684)
        pnlTopHeader.ResumeLayout(False)
        pnlTopHeader.PerformLayout()
        cardStatCount.ResumeLayout(False)
        cardMain.ResumeLayout(False)
        pnlSearchRow.ResumeLayout(False)
        pnlActionRow.ResumeLayout(False)
        pnlActionRow.PerformLayout()
        CType(gridMahasiswa, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlTopHeader As Panel
    Friend WithEvents lblPageHeading As Label
    Friend WithEvents lblPageDesc As Label
    Friend WithEvents cardStatCount As RoundedPanel
    Friend WithEvents lblActiveCount As Label
    Friend WithEvents cardMain As RoundedPanel
    Friend WithEvents pnlSearchRow As Panel
    Friend WithEvents txtCari As ModernInputBox
    Friend WithEvents btnCari As RoundedButton
    Friend WithEvents btnFilter As RoundedButton
    Friend WithEvents pnlActionRow As Panel
    Friend WithEvents chkPilihSemua As CheckBox
    Friend WithEvents btnUbahStatus As RoundedButton
    Friend WithEvents btnTambah As RoundedButton
    Friend WithEvents gridMahasiswa As DataGridView
    Friend WithEvents paginationBar As PaginationBar

End Class
