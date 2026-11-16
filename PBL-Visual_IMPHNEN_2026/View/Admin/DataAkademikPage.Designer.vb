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
        tblMain = New TableLayoutPanel()
        pnlTabBar = New FlowLayoutPanel()
        btnTabPeriode = New RoundedButton()
        btnTabKelas = New RoundedButton()
        btnTabMatkul = New RoundedButton()
        btnTabPengampuan = New RoundedButton()
        cardFilter = New RoundedPanel()
        pnlFilterPeriode = New Panel()
        btnRefreshPeriode = New RoundedButton()
        btnHapusPeriode = New RoundedButton()
        btnSetAktifPeriode = New RoundedButton()
        btnEditPeriode = New RoundedButton()
        btnTambahPeriode = New RoundedButton()
        txtCariPeriode = New TextBox()
        lblCariPeriode = New Label()
        pnlFilterKelas = New Panel()
        btnRefreshKelas = New RoundedButton()
        btnHapusKelas = New RoundedButton()
        btnEditKelas = New RoundedButton()
        btnTambahKelas = New RoundedButton()
        txtCariKelas = New TextBox()
        lblCariKelas = New Label()
        cmbFilterProdiKelas = New ComboBox()
        lblFilterProdiKelas = New Label()
        cmbFilterJurusanKelas = New ComboBox()
        lblFilterJurusanKelas = New Label()
        pnlFilterMatkul = New Panel()
        btnRefreshMatkul = New RoundedButton()
        btnHapusMatkul = New RoundedButton()
        btnEditMatkul = New RoundedButton()
        btnTambahMatkul = New RoundedButton()
        txtCariMatkul = New TextBox()
        lblCariMatkul = New Label()
        pnlFilterPengampuan = New Panel()
        btnRefreshPeng = New RoundedButton()
        btnHapusPeng = New RoundedButton()
        btnEditPeng = New RoundedButton()
        btnTambahPeng = New RoundedButton()
        txtCariPeng = New TextBox()
        lblCariPeng = New Label()
        cmbFilterKelasPeng = New ComboBox()
        lblFilterKelasPeng = New Label()
        cmbFilterPeriodePeng = New ComboBox()
        lblFilterPeriodePeng = New Label()
        hdrAkademik = New SectionHeader()
        cardTable = New RoundedPanel()
        gridPeriode = New DataGridView()
        gridKelas = New DataGridView()
        gridMatkul = New DataGridView()
        gridPengampuan = New DataGridView()
        tblMain.SuspendLayout()
        pnlTabBar.SuspendLayout()
        cardFilter.SuspendLayout()
        pnlFilterPeriode.SuspendLayout()
        pnlFilterKelas.SuspendLayout()
        pnlFilterMatkul.SuspendLayout()
        pnlFilterPengampuan.SuspendLayout()
        cardTable.SuspendLayout()
        CType(gridPeriode, ComponentModel.ISupportInitialize).BeginInit()
        CType(gridKelas, ComponentModel.ISupportInitialize).BeginInit()
        CType(gridMatkul, ComponentModel.ISupportInitialize).BeginInit()
        CType(gridPengampuan, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' tblMain
        ' 
        tblMain.ColumnCount = 1
        tblMain.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tblMain.Controls.Add(pnlTabBar, 0, 0)
        tblMain.Controls.Add(cardFilter, 0, 1)
        tblMain.Controls.Add(cardTable, 0, 2)
        tblMain.Dock = DockStyle.Fill
        tblMain.Location = New Point(28, 24)
        tblMain.Name = "tblMain"
        tblMain.RowCount = 3
        tblMain.RowStyles.Add(New RowStyle(SizeType.Absolute, 46F))
        tblMain.RowStyles.Add(New RowStyle(SizeType.Absolute, 104F))
        tblMain.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tblMain.Size = New Size(1470, 599)
        tblMain.TabIndex = 0
        ' 
        ' pnlTabBar
        ' 
        pnlTabBar.Controls.Add(btnTabPeriode)
        pnlTabBar.Controls.Add(btnTabKelas)
        pnlTabBar.Controls.Add(btnTabMatkul)
        pnlTabBar.Controls.Add(btnTabPengampuan)
        pnlTabBar.Dock = DockStyle.Fill
        pnlTabBar.Location = New Point(0, 0)
        pnlTabBar.Margin = New Padding(0, 0, 0, 8)
        pnlTabBar.Name = "pnlTabBar"
        pnlTabBar.Size = New Size(1470, 38)
        pnlTabBar.TabIndex = 0
        ' 
        ' btnTabPeriode
        ' 
        btnTabPeriode.BackColor = Color.FromArgb(0, 70, 132)
        btnTabPeriode.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnTabPeriode.ForeColor = Color.White
        btnTabPeriode.Location = New Point(0, 0)
        btnTabPeriode.Margin = New Padding(0, 0, 10, 0)
        btnTabPeriode.Name = "btnTabPeriode"
        btnTabPeriode.Size = New Size(175, 36)
        btnTabPeriode.TabIndex = 0
        btnTabPeriode.Text = "Periode Akademik"
        ' 
        ' btnTabKelas
        ' 
        btnTabKelas.BackColor = Color.FromArgb(244, 246, 249)
        btnTabKelas.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnTabKelas.ForeColor = Color.FromArgb(96, 106, 119)
        btnTabKelas.Location = New Point(185, 0)
        btnTabKelas.Margin = New Padding(0, 0, 10, 0)
        btnTabKelas.Name = "btnTabKelas"
        btnTabKelas.Size = New Size(130, 36)
        btnTabKelas.TabIndex = 1
        btnTabKelas.Text = "Kelas"
        ' 
        ' btnTabMatkul
        ' 
        btnTabMatkul.BackColor = Color.FromArgb(244, 246, 249)
        btnTabMatkul.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnTabMatkul.ForeColor = Color.FromArgb(96, 106, 119)
        btnTabMatkul.Location = New Point(325, 0)
        btnTabMatkul.Margin = New Padding(0, 0, 10, 0)
        btnTabMatkul.Name = "btnTabMatkul"
        btnTabMatkul.Size = New Size(140, 36)
        btnTabMatkul.TabIndex = 2
        btnTabMatkul.Text = "Mata Kuliah"
        ' 
        ' btnTabPengampuan
        ' 
        btnTabPengampuan.BackColor = Color.FromArgb(244, 246, 249)
        btnTabPengampuan.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnTabPengampuan.ForeColor = Color.FromArgb(96, 106, 119)
        btnTabPengampuan.Location = New Point(475, 0)
        btnTabPengampuan.Margin = New Padding(0, 0, 10, 0)
        btnTabPengampuan.Name = "btnTabPengampuan"
        btnTabPengampuan.Size = New Size(230, 36)
        btnTabPengampuan.TabIndex = 3
        btnTabPengampuan.Text = "Pengampuan (Team Teaching)"
        ' 
        ' cardFilter
        ' 
        cardFilter.Controls.Add(pnlFilterPeriode)
        cardFilter.Controls.Add(pnlFilterKelas)
        cardFilter.Controls.Add(pnlFilterMatkul)
        cardFilter.Controls.Add(pnlFilterPengampuan)
        cardFilter.Controls.Add(hdrAkademik)
        cardFilter.Dock = DockStyle.Fill
        cardFilter.Location = New Point(0, 46)
        cardFilter.Margin = New Padding(0, 0, 0, 12)
        cardFilter.Name = "cardFilter"
        cardFilter.Padding = New Padding(20, 12, 20, 12)
        cardFilter.Size = New Size(1470, 92)
        cardFilter.TabIndex = 1
        ' 
        ' pnlFilterPeriode
        ' 
        pnlFilterPeriode.Controls.Add(btnRefreshPeriode)
        pnlFilterPeriode.Controls.Add(btnHapusPeriode)
        pnlFilterPeriode.Controls.Add(btnSetAktifPeriode)
        pnlFilterPeriode.Controls.Add(btnEditPeriode)
        pnlFilterPeriode.Controls.Add(btnTambahPeriode)
        pnlFilterPeriode.Controls.Add(txtCariPeriode)
        pnlFilterPeriode.Controls.Add(lblCariPeriode)
        pnlFilterPeriode.Dock = DockStyle.Fill
        pnlFilterPeriode.Location = New Point(20, 48)
        pnlFilterPeriode.Name = "pnlFilterPeriode"
        pnlFilterPeriode.Size = New Size(1430, 32)
        pnlFilterPeriode.TabIndex = 1
        ' 
        ' btnRefreshPeriode
        ' 
        btnRefreshPeriode.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnRefreshPeriode.BackColor = Color.FromArgb(96, 106, 119)
        btnRefreshPeriode.Font = New Font("Arial", 9F, FontStyle.Bold)
        btnRefreshPeriode.ForeColor = Color.White
        btnRefreshPeriode.Location = New Point(1335, 0)
        btnRefreshPeriode.Name = "btnRefreshPeriode"
        btnRefreshPeriode.Size = New Size(95, 30)
        btnRefreshPeriode.TabIndex = 6
        btnRefreshPeriode.Icon = IconKind.Refresh
        btnRefreshPeriode.Text = "Refresh"
        ' 
        ' btnHapusPeriode
        ' 
        btnHapusPeriode.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnHapusPeriode.BackColor = Color.FromArgb(220, 53, 69)
        btnHapusPeriode.Font = New Font("Arial", 9F, FontStyle.Bold)
        btnHapusPeriode.ForeColor = Color.White
        btnHapusPeriode.Location = New Point(1245, 0)
        btnHapusPeriode.Name = "btnHapusPeriode"
        btnHapusPeriode.Size = New Size(85, 30)
        btnHapusPeriode.TabIndex = 5
        btnHapusPeriode.Icon = IconKind.Delete
        btnHapusPeriode.Text = "Hapus"
        ' 
        ' btnSetAktifPeriode
        ' 
        btnSetAktifPeriode.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnSetAktifPeriode.BackColor = Color.FromArgb(217, 119, 6)
        btnSetAktifPeriode.Font = New Font("Arial", 9F, FontStyle.Bold)
        btnSetAktifPeriode.ForeColor = Color.White
        btnSetAktifPeriode.Location = New Point(1115, 0)
        btnSetAktifPeriode.Name = "btnSetAktifPeriode"
        btnSetAktifPeriode.Size = New Size(125, 30)
        btnSetAktifPeriode.TabIndex = 4
        btnSetAktifPeriode.Icon = IconKind.Star
        btnSetAktifPeriode.Text = "Jadikan Aktif"
        ' 
        ' btnEditPeriode
        ' 
        btnEditPeriode.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnEditPeriode.BackColor = Color.FromArgb(0, 166, 166)
        btnEditPeriode.Font = New Font("Arial", 9F, FontStyle.Bold)
        btnEditPeriode.ForeColor = Color.White
        btnEditPeriode.Location = New Point(1025, 0)
        btnEditPeriode.Name = "btnEditPeriode"
        btnEditPeriode.Size = New Size(85, 30)
        btnEditPeriode.TabIndex = 3
        btnEditPeriode.Icon = IconKind.Edit
        btnEditPeriode.Text = "Edit"
        ' 
        ' btnTambahPeriode
        ' 
        btnTambahPeriode.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnTambahPeriode.BackColor = Color.FromArgb(0, 70, 132)
        btnTambahPeriode.Font = New Font("Arial", 9F, FontStyle.Bold)
        btnTambahPeriode.ForeColor = Color.White
        btnTambahPeriode.Location = New Point(875, 0)
        btnTambahPeriode.Name = "btnTambahPeriode"
        btnTambahPeriode.Size = New Size(145, 30)
        btnTambahPeriode.TabIndex = 2
        btnTambahPeriode.Icon = IconKind.Add
        btnTambahPeriode.Text = "Tambah"
        ' 
        ' txtCariPeriode
        ' 
        txtCariPeriode.Font = New Font("Arial", 9.75F)
        txtCariPeriode.Location = New Point(74, 3)
        txtCariPeriode.Name = "txtCariPeriode"
        txtCariPeriode.PlaceholderText = "Cari tahun ajaran, semester..."
        txtCariPeriode.Size = New Size(240, 22)
        txtCariPeriode.TabIndex = 1
        ' 
        ' lblCariPeriode
        ' 
        lblCariPeriode.AutoSize = True
        lblCariPeriode.Font = New Font("Arial", 9.75F)
        lblCariPeriode.ForeColor = Color.FromArgb(96, 106, 119)
        lblCariPeriode.Location = New Point(0, 6)
        lblCariPeriode.Name = "lblCariPeriode"
        lblCariPeriode.Size = New Size(68, 16)
        lblCariPeriode.TabIndex = 0
        lblCariPeriode.Text = "Pencarian:"
        ' 
        ' pnlFilterKelas
        ' 
        pnlFilterKelas.Controls.Add(btnRefreshKelas)
        pnlFilterKelas.Controls.Add(btnHapusKelas)
        pnlFilterKelas.Controls.Add(btnEditKelas)
        pnlFilterKelas.Controls.Add(btnTambahKelas)
        pnlFilterKelas.Controls.Add(txtCariKelas)
        pnlFilterKelas.Controls.Add(lblCariKelas)
        pnlFilterKelas.Controls.Add(cmbFilterProdiKelas)
        pnlFilterKelas.Controls.Add(lblFilterProdiKelas)
        pnlFilterKelas.Controls.Add(cmbFilterJurusanKelas)
        pnlFilterKelas.Controls.Add(lblFilterJurusanKelas)
        pnlFilterKelas.Dock = DockStyle.Fill
        pnlFilterKelas.Location = New Point(20, 48)
        pnlFilterKelas.Name = "pnlFilterKelas"
        pnlFilterKelas.Size = New Size(1430, 32)
        pnlFilterKelas.TabIndex = 2
        pnlFilterKelas.Visible = False
        ' 
        ' btnRefreshKelas
        ' 
        btnRefreshKelas.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnRefreshKelas.BackColor = Color.FromArgb(96, 106, 119)
        btnRefreshKelas.Font = New Font("Arial", 9F, FontStyle.Bold)
        btnRefreshKelas.ForeColor = Color.White
        btnRefreshKelas.Location = New Point(1335, 0)
        btnRefreshKelas.Name = "btnRefreshKelas"
        btnRefreshKelas.Size = New Size(95, 30)
        btnRefreshKelas.TabIndex = 7
        btnRefreshKelas.Icon = IconKind.Refresh
        btnRefreshKelas.Text = "Refresh"
        ' 
        ' btnHapusKelas
        ' 
        btnHapusKelas.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnHapusKelas.BackColor = Color.FromArgb(220, 53, 69)
        btnHapusKelas.Font = New Font("Arial", 9F, FontStyle.Bold)
        btnHapusKelas.ForeColor = Color.White
        btnHapusKelas.Location = New Point(1245, 0)
        btnHapusKelas.Name = "btnHapusKelas"
        btnHapusKelas.Size = New Size(85, 30)
        btnHapusKelas.TabIndex = 6
        btnHapusKelas.Icon = IconKind.Delete
        btnHapusKelas.Text = "Hapus"
        ' 
        ' btnEditKelas
        ' 
        btnEditKelas.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnEditKelas.BackColor = Color.FromArgb(0, 166, 166)
        btnEditKelas.Font = New Font("Arial", 9F, FontStyle.Bold)
        btnEditKelas.ForeColor = Color.White
        btnEditKelas.Location = New Point(1155, 0)
        btnEditKelas.Name = "btnEditKelas"
        btnEditKelas.Size = New Size(85, 30)
        btnEditKelas.TabIndex = 5
        btnEditKelas.Icon = IconKind.Edit
        btnEditKelas.Text = "Edit"
        ' 
        ' btnTambahKelas
        ' 
        btnTambahKelas.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnTambahKelas.BackColor = Color.FromArgb(0, 70, 132)
        btnTambahKelas.Font = New Font("Arial", 9F, FontStyle.Bold)
        btnTambahKelas.ForeColor = Color.White
        btnTambahKelas.Location = New Point(1015, 0)
        btnTambahKelas.Name = "btnTambahKelas"
        btnTambahKelas.Size = New Size(135, 30)
        btnTambahKelas.TabIndex = 4
        btnTambahKelas.Icon = IconKind.Add
        btnTambahKelas.Text = "Tambah"
        ' 
        ' lblFilterJurusanKelas
        ' 
        lblFilterJurusanKelas.AutoSize = True
        lblFilterJurusanKelas.Font = New Font("Arial", 9.75F)
        lblFilterJurusanKelas.ForeColor = Color.FromArgb(96, 106, 119)
        lblFilterJurusanKelas.Location = New Point(0, 7)
        lblFilterJurusanKelas.Name = "lblFilterJurusanKelas"
        lblFilterJurusanKelas.Size = New Size(57, 16)
        lblFilterJurusanKelas.TabIndex = 0
        lblFilterJurusanKelas.Text = "Jurusan:"
        ' 
        ' cmbFilterJurusanKelas
        ' 
        cmbFilterJurusanKelas.DropDownStyle = ComboBoxStyle.DropDownList
        cmbFilterJurusanKelas.Font = New Font("Arial", 9.75F)
        cmbFilterJurusanKelas.FormattingEnabled = True
        cmbFilterJurusanKelas.Location = New Point(60, 3)
        cmbFilterJurusanKelas.Name = "cmbFilterJurusanKelas"
        cmbFilterJurusanKelas.Size = New Size(180, 24)
        cmbFilterJurusanKelas.TabIndex = 1
        ' 
        ' lblFilterProdiKelas
        ' 
        lblFilterProdiKelas.AutoSize = True
        lblFilterProdiKelas.Font = New Font("Arial", 9.75F)
        lblFilterProdiKelas.ForeColor = Color.FromArgb(96, 106, 119)
        lblFilterProdiKelas.Location = New Point(248, 7)
        lblFilterProdiKelas.Name = "lblFilterProdiKelas"
        lblFilterProdiKelas.Size = New Size(42, 16)
        lblFilterProdiKelas.TabIndex = 2
        lblFilterProdiKelas.Text = "Prodi:"
        ' 
        ' cmbFilterProdiKelas
        ' 
        cmbFilterProdiKelas.DropDownStyle = ComboBoxStyle.DropDownList
        cmbFilterProdiKelas.Font = New Font("Arial", 9.75F)
        cmbFilterProdiKelas.FormattingEnabled = True
        cmbFilterProdiKelas.Location = New Point(294, 3)
        cmbFilterProdiKelas.Name = "cmbFilterProdiKelas"
        cmbFilterProdiKelas.Size = New Size(190, 24)
        cmbFilterProdiKelas.TabIndex = 3
        ' 
        ' lblCariKelas
        ' 
        lblCariKelas.AutoSize = True
        lblCariKelas.Font = New Font("Arial", 9.75F)
        lblCariKelas.ForeColor = Color.FromArgb(96, 106, 119)
        lblCariKelas.Location = New Point(492, 7)
        lblCariKelas.Name = "lblCariKelas"
        lblCariKelas.Size = New Size(34, 16)
        lblCariKelas.TabIndex = 4
        lblCariKelas.Text = "Cari:"
        ' 
        ' txtCariKelas
        ' 
        txtCariKelas.Font = New Font("Arial", 9.75F)
        txtCariKelas.Location = New Point(530, 4)
        txtCariKelas.Name = "txtCariKelas"
        txtCariKelas.PlaceholderText = "Cari nama kelas..."
        txtCariKelas.Size = New Size(160, 22)
        txtCariKelas.TabIndex = 5
        ' 
        ' pnlFilterMatkul
        ' 
        pnlFilterMatkul.Controls.Add(btnRefreshMatkul)
        pnlFilterMatkul.Controls.Add(btnHapusMatkul)
        pnlFilterMatkul.Controls.Add(btnEditMatkul)
        pnlFilterMatkul.Controls.Add(btnTambahMatkul)
        pnlFilterMatkul.Controls.Add(txtCariMatkul)
        pnlFilterMatkul.Controls.Add(lblCariMatkul)
        pnlFilterMatkul.Dock = DockStyle.Fill
        pnlFilterMatkul.Location = New Point(20, 48)
        pnlFilterMatkul.Name = "pnlFilterMatkul"
        pnlFilterMatkul.Size = New Size(1430, 32)
        pnlFilterMatkul.TabIndex = 3
        pnlFilterMatkul.Visible = False
        ' 
        ' btnRefreshMatkul
        ' 
        btnRefreshMatkul.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnRefreshMatkul.BackColor = Color.FromArgb(96, 106, 119)
        btnRefreshMatkul.Font = New Font("Arial", 9F, FontStyle.Bold)
        btnRefreshMatkul.ForeColor = Color.White
        btnRefreshMatkul.Location = New Point(1335, 0)
        btnRefreshMatkul.Name = "btnRefreshMatkul"
        btnRefreshMatkul.Size = New Size(95, 30)
        btnRefreshMatkul.TabIndex = 5
        btnRefreshMatkul.Icon = IconKind.Refresh
        btnRefreshMatkul.Text = "Refresh"
        ' 
        ' btnHapusMatkul
        ' 
        btnHapusMatkul.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnHapusMatkul.BackColor = Color.FromArgb(220, 53, 69)
        btnHapusMatkul.Font = New Font("Arial", 9F, FontStyle.Bold)
        btnHapusMatkul.ForeColor = Color.White
        btnHapusMatkul.Location = New Point(1245, 0)
        btnHapusMatkul.Name = "btnHapusMatkul"
        btnHapusMatkul.Size = New Size(85, 30)
        btnHapusMatkul.TabIndex = 4
        btnHapusMatkul.Icon = IconKind.Delete
        btnHapusMatkul.Text = "Hapus"
        ' 
        ' btnEditMatkul
        ' 
        btnEditMatkul.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnEditMatkul.BackColor = Color.FromArgb(0, 166, 166)
        btnEditMatkul.Font = New Font("Arial", 9F, FontStyle.Bold)
        btnEditMatkul.ForeColor = Color.White
        btnEditMatkul.Location = New Point(1155, 0)
        btnEditMatkul.Name = "btnEditMatkul"
        btnEditMatkul.Size = New Size(85, 30)
        btnEditMatkul.TabIndex = 3
        btnEditMatkul.Icon = IconKind.Edit
        btnEditMatkul.Text = "Edit"
        ' 
        ' btnTambahMatkul
        ' 
        btnTambahMatkul.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnTambahMatkul.BackColor = Color.FromArgb(0, 70, 132)
        btnTambahMatkul.Font = New Font("Arial", 9F, FontStyle.Bold)
        btnTambahMatkul.ForeColor = Color.White
        btnTambahMatkul.Location = New Point(1015, 0)
        btnTambahMatkul.Name = "btnTambahMatkul"
        btnTambahMatkul.Size = New Size(135, 30)
        btnTambahMatkul.TabIndex = 2
        btnTambahMatkul.Icon = IconKind.Add
        btnTambahMatkul.Text = "Tambah MK"
        ' 
        ' txtCariMatkul
        ' 
        txtCariMatkul.Font = New Font("Arial", 9.75F)
        txtCariMatkul.Location = New Point(74, 3)
        txtCariMatkul.Name = "txtCariMatkul"
        txtCariMatkul.PlaceholderText = "Cari kode atau nama mata kuliah..."
        txtCariMatkul.Size = New Size(280, 22)
        txtCariMatkul.TabIndex = 1
        ' 
        ' lblCariMatkul
        ' 
        lblCariMatkul.AutoSize = True
        lblCariMatkul.Font = New Font("Arial", 9.75F)
        lblCariMatkul.ForeColor = Color.FromArgb(96, 106, 119)
        lblCariMatkul.Location = New Point(0, 6)
        lblCariMatkul.Name = "lblCariMatkul"
        lblCariMatkul.Size = New Size(68, 16)
        lblCariMatkul.TabIndex = 0
        lblCariMatkul.Text = "Pencarian:"
        ' 
        ' pnlFilterPengampuan
        ' 
        pnlFilterPengampuan.Controls.Add(btnRefreshPeng)
        pnlFilterPengampuan.Controls.Add(btnHapusPeng)
        pnlFilterPengampuan.Controls.Add(btnEditPeng)
        pnlFilterPengampuan.Controls.Add(btnTambahPeng)
        pnlFilterPengampuan.Controls.Add(txtCariPeng)
        pnlFilterPengampuan.Controls.Add(lblCariPeng)
        pnlFilterPengampuan.Controls.Add(cmbFilterKelasPeng)
        pnlFilterPengampuan.Controls.Add(lblFilterKelasPeng)
        pnlFilterPengampuan.Controls.Add(cmbFilterPeriodePeng)
        pnlFilterPengampuan.Controls.Add(lblFilterPeriodePeng)
        pnlFilterPengampuan.Dock = DockStyle.Fill
        pnlFilterPengampuan.Location = New Point(20, 48)
        pnlFilterPengampuan.Name = "pnlFilterPengampuan"
        pnlFilterPengampuan.Size = New Size(1430, 32)
        pnlFilterPengampuan.TabIndex = 4
        pnlFilterPengampuan.Visible = False
        ' 
        ' btnRefreshPeng
        ' 
        btnRefreshPeng.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnRefreshPeng.BackColor = Color.FromArgb(96, 106, 119)
        btnRefreshPeng.Font = New Font("Arial", 9F, FontStyle.Bold)
        btnRefreshPeng.ForeColor = Color.White
        btnRefreshPeng.Location = New Point(1335, 0)
        btnRefreshPeng.Name = "btnRefreshPeng"
        btnRefreshPeng.Size = New Size(95, 30)
        btnRefreshPeng.TabIndex = 9
        btnRefreshPeng.Icon = IconKind.Refresh
        btnRefreshPeng.Text = "Refresh"
        ' 
        ' btnHapusPeng
        ' 
        btnHapusPeng.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnHapusPeng.BackColor = Color.FromArgb(220, 53, 69)
        btnHapusPeng.Font = New Font("Arial", 9F, FontStyle.Bold)
        btnHapusPeng.ForeColor = Color.White
        btnHapusPeng.Location = New Point(1245, 0)
        btnHapusPeng.Name = "btnHapusPeng"
        btnHapusPeng.Size = New Size(85, 30)
        btnHapusPeng.TabIndex = 8
        btnHapusPeng.Icon = IconKind.Delete
        btnHapusPeng.Text = "Hapus"
        ' 
        ' btnEditPeng
        ' 
        btnEditPeng.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnEditPeng.BackColor = Color.FromArgb(0, 166, 166)
        btnEditPeng.Font = New Font("Arial", 9F, FontStyle.Bold)
        btnEditPeng.ForeColor = Color.White
        btnEditPeng.Location = New Point(1155, 0)
        btnEditPeng.Name = "btnEditPeng"
        btnEditPeng.Size = New Size(85, 30)
        btnEditPeng.TabIndex = 7
        btnEditPeng.Icon = IconKind.Edit
        btnEditPeng.Text = "Edit"
        ' 
        ' btnTambahPeng
        ' 
        btnTambahPeng.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnTambahPeng.BackColor = Color.FromArgb(0, 70, 132)
        btnTambahPeng.Font = New Font("Arial", 9F, FontStyle.Bold)
        btnTambahPeng.ForeColor = Color.White
        btnTambahPeng.Location = New Point(975, 0)
        btnTambahPeng.Name = "btnTambahPeng"
        btnTambahPeng.Size = New Size(175, 30)
        btnTambahPeng.TabIndex = 6
        btnTambahPeng.Icon = IconKind.Add
        btnTambahPeng.Text = "Tetapkan"
        ' 
        ' txtCariPeng
        ' 
        txtCariPeng.Font = New Font("Arial", 9.75F)
        txtCariPeng.Location = New Point(530, 4)
        txtCariPeng.Name = "txtCariPeng"
        txtCariPeng.PlaceholderText = "Cari dosen, mata kuliah, kelas..."
        txtCariPeng.Size = New Size(200, 22)
        txtCariPeng.TabIndex = 5
        ' 
        ' lblCariPeng
        ' 
        lblCariPeng.AutoSize = True
        lblCariPeng.Font = New Font("Arial", 9.75F)
        lblCariPeng.ForeColor = Color.FromArgb(96, 106, 119)
        lblCariPeng.Location = New Point(456, 7)
        lblCariPeng.Name = "lblCariPeng"
        lblCariPeng.Size = New Size(68, 16)
        lblCariPeng.TabIndex = 4
        lblCariPeng.Text = "Pencarian:"
        ' 
        ' cmbFilterKelasPeng
        ' 
        cmbFilterKelasPeng.DropDownStyle = ComboBoxStyle.DropDownList
        cmbFilterKelasPeng.Font = New Font("Arial", 9.75F)
        cmbFilterKelasPeng.FormattingEnabled = True
        cmbFilterKelasPeng.Location = New Point(325, 3)
        cmbFilterKelasPeng.Name = "cmbFilterKelasPeng"
        cmbFilterKelasPeng.Size = New Size(120, 24)
        cmbFilterKelasPeng.TabIndex = 3
        ' 
        ' lblFilterKelasPeng
        ' 
        lblFilterKelasPeng.AutoSize = True
        lblFilterKelasPeng.Font = New Font("Arial", 9.75F)
        lblFilterKelasPeng.ForeColor = Color.FromArgb(96, 106, 119)
        lblFilterKelasPeng.Location = New Point(275, 7)
        lblFilterKelasPeng.Name = "lblFilterKelasPeng"
        lblFilterKelasPeng.Size = New Size(44, 16)
        lblFilterKelasPeng.TabIndex = 2
        lblFilterKelasPeng.Text = "Kelas:"
        ' 
        ' cmbFilterPeriodePeng
        ' 
        cmbFilterPeriodePeng.DropDownStyle = ComboBoxStyle.DropDownList
        cmbFilterPeriodePeng.Font = New Font("Arial", 9.75F)
        cmbFilterPeriodePeng.FormattingEnabled = True
        cmbFilterPeriodePeng.Location = New Point(60, 3)
        cmbFilterPeriodePeng.Name = "cmbFilterPeriodePeng"
        cmbFilterPeriodePeng.Size = New Size(205, 24)
        cmbFilterPeriodePeng.TabIndex = 1
        ' 
        ' lblFilterPeriodePeng
        ' 
        lblFilterPeriodePeng.AutoSize = True
        lblFilterPeriodePeng.Font = New Font("Arial", 9.75F)
        lblFilterPeriodePeng.ForeColor = Color.FromArgb(96, 106, 119)
        lblFilterPeriodePeng.Location = New Point(0, 7)
        lblFilterPeriodePeng.Name = "lblFilterPeriodePeng"
        lblFilterPeriodePeng.Size = New Size(55, 16)
        lblFilterPeriodePeng.TabIndex = 0
        lblFilterPeriodePeng.Text = "Periode:"
        ' 
        ' hdrAkademik
        ' 
        hdrAkademik.Dock = DockStyle.Top
        hdrAkademik.Location = New Point(20, 12)
        hdrAkademik.Name = "hdrAkademik"
        hdrAkademik.SideText = ""
        hdrAkademik.Size = New Size(1430, 36)
        hdrAkademik.TabIndex = 0
        hdrAkademik.Title = "Periode Akademik"
        ' 
        ' cardTable
        ' 
        cardTable.Controls.Add(gridPengampuan)
        cardTable.Controls.Add(gridMatkul)
        cardTable.Controls.Add(gridKelas)
        cardTable.Controls.Add(gridPeriode)
        cardTable.Dock = DockStyle.Fill
        cardTable.Location = New Point(0, 150)
        cardTable.Margin = New Padding(0)
        cardTable.Name = "cardTable"
        cardTable.Padding = New Padding(16)
        cardTable.Size = New Size(1470, 449)
        cardTable.TabIndex = 2
        ' 
        ' gridPeriode
        ' 
        gridPeriode.Dock = DockStyle.Fill
        gridPeriode.Location = New Point(16, 16)
        gridPeriode.Name = "gridPeriode"
        gridPeriode.Size = New Size(1438, 417)
        gridPeriode.TabIndex = 0
        ' 
        ' gridKelas
        ' 
        gridKelas.Dock = DockStyle.Fill
        gridKelas.Location = New Point(16, 16)
        gridKelas.Name = "gridKelas"
        gridKelas.Size = New Size(1438, 417)
        gridKelas.TabIndex = 1
        gridKelas.Visible = False
        ' 
        ' gridMatkul
        ' 
        gridMatkul.Dock = DockStyle.Fill
        gridMatkul.Location = New Point(16, 16)
        gridMatkul.Name = "gridMatkul"
        gridMatkul.Size = New Size(1438, 417)
        gridMatkul.TabIndex = 2
        gridMatkul.Visible = False
        ' 
        ' gridPengampuan
        ' 
        gridPengampuan.Dock = DockStyle.Fill
        gridPengampuan.Location = New Point(16, 16)
        gridPengampuan.Name = "gridPengampuan"
        gridPengampuan.Size = New Size(1438, 417)
        gridPengampuan.TabIndex = 3
        gridPengampuan.Visible = False
        ' 
        ' DataAkademikPage
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        Controls.Add(tblMain)
        Name = "DataAkademikPage"
        Padding = New Padding(28, 24, 28, 24)
        Size = New Size(1526, 647)
        tblMain.ResumeLayout(False)
        pnlTabBar.ResumeLayout(False)
        cardFilter.ResumeLayout(False)
        pnlFilterPeriode.ResumeLayout(False)
        pnlFilterPeriode.PerformLayout()
        pnlFilterKelas.ResumeLayout(False)
        pnlFilterKelas.PerformLayout()
        pnlFilterMatkul.ResumeLayout(False)
        pnlFilterMatkul.PerformLayout()
        pnlFilterPengampuan.ResumeLayout(False)
        pnlFilterPengampuan.PerformLayout()
        cardTable.ResumeLayout(False)
        CType(gridPeriode, ComponentModel.ISupportInitialize).EndInit()
        CType(gridKelas, ComponentModel.ISupportInitialize).EndInit()
        CType(gridMatkul, ComponentModel.ISupportInitialize).EndInit()
        CType(gridPengampuan, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents tblMain As TableLayoutPanel
    Friend WithEvents pnlTabBar As FlowLayoutPanel
    Friend WithEvents btnTabPeriode As RoundedButton
    Friend WithEvents btnTabKelas As RoundedButton
    Friend WithEvents btnTabMatkul As RoundedButton
    Friend WithEvents btnTabPengampuan As RoundedButton
    Friend WithEvents cardFilter As RoundedPanel
    Friend WithEvents hdrAkademik As SectionHeader
    Friend WithEvents pnlFilterPeriode As Panel
    Friend WithEvents txtCariPeriode As TextBox
    Friend WithEvents lblCariPeriode As Label
    Friend WithEvents btnTambahPeriode As RoundedButton
    Friend WithEvents btnEditPeriode As RoundedButton
    Friend WithEvents btnSetAktifPeriode As RoundedButton
    Friend WithEvents btnHapusPeriode As RoundedButton
    Friend WithEvents btnRefreshPeriode As RoundedButton
    Friend WithEvents pnlFilterKelas As Panel
    Friend WithEvents lblFilterJurusanKelas As Label
    Friend WithEvents cmbFilterJurusanKelas As ComboBox
    Friend WithEvents lblFilterProdiKelas As Label
    Friend WithEvents cmbFilterProdiKelas As ComboBox
    Friend WithEvents lblCariKelas As Label
    Friend WithEvents txtCariKelas As TextBox
    Friend WithEvents btnTambahKelas As RoundedButton
    Friend WithEvents btnEditKelas As RoundedButton
    Friend WithEvents btnHapusKelas As RoundedButton
    Friend WithEvents btnRefreshKelas As RoundedButton
    Friend WithEvents pnlFilterMatkul As Panel
    Friend WithEvents lblCariMatkul As Label
    Friend WithEvents txtCariMatkul As TextBox
    Friend WithEvents btnTambahMatkul As RoundedButton
    Friend WithEvents btnEditMatkul As RoundedButton
    Friend WithEvents btnHapusMatkul As RoundedButton
    Friend WithEvents btnRefreshMatkul As RoundedButton
    Friend WithEvents pnlFilterPengampuan As Panel
    Friend WithEvents lblFilterPeriodePeng As Label
    Friend WithEvents cmbFilterPeriodePeng As ComboBox
    Friend WithEvents lblFilterKelasPeng As Label
    Friend WithEvents cmbFilterKelasPeng As ComboBox
    Friend WithEvents lblCariPeng As Label
    Friend WithEvents txtCariPeng As TextBox
    Friend WithEvents btnTambahPeng As RoundedButton
    Friend WithEvents btnEditPeng As RoundedButton
    Friend WithEvents btnHapusPeng As RoundedButton
    Friend WithEvents btnRefreshPeng As RoundedButton
    Friend WithEvents cardTable As RoundedPanel
    Friend WithEvents gridPeriode As DataGridView
    Friend WithEvents gridKelas As DataGridView
    Friend WithEvents gridMatkul As DataGridView
    Friend WithEvents gridPengampuan As DataGridView

End Class
