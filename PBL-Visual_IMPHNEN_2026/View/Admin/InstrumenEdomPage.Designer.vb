<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class InstrumenEdomPage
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
        cardReadOnlyBadge = New RoundedPanel()
        lblReadOnlyNote = New Label()
        pnlTabBar = New FlowLayoutPanel()
        btnTabSemua = New RoundedButton()
        btnTabPedagogik = New RoundedButton()
        btnTabProfesional = New RoundedButton()
        btnTabKepribadian = New RoundedButton()
        btnTabSosial = New RoundedButton()
        cardMain = New RoundedPanel()
        pnlSearchRow = New Panel()
        txtCari = New ModernInputBox()
        btnRefresh = New RoundedButton()
        gridInstrumen = New DataGridView()
        pnlScaleStrip = New Panel()
        lblScaleLegend = New Label()
        paginationBar = New PaginationBar()
        pnlTopHeader.SuspendLayout()
        cardReadOnlyBadge.SuspendLayout()
        pnlTabBar.SuspendLayout()
        cardMain.SuspendLayout()
        pnlSearchRow.SuspendLayout()
        pnlScaleStrip.SuspendLayout()
        CType(gridInstrumen, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        '
        ' pnlTopHeader
        '
        pnlTopHeader.BackColor = Color.Transparent
        pnlTopHeader.Controls.Add(cardReadOnlyBadge)
        pnlTopHeader.Controls.Add(lblPageDesc)
        pnlTopHeader.Controls.Add(lblPageHeading)
        pnlTopHeader.Dock = DockStyle.Top
        pnlTopHeader.Location = New Point(28, 18)
        pnlTopHeader.Name = "pnlTopHeader"
        pnlTopHeader.Size = New Size(1122, 60)
        pnlTopHeader.TabIndex = 0
        '
        ' lblPageHeading
        '
        lblPageHeading.AutoSize = True
        lblPageHeading.Font = New Font("Segoe UI", 16.0F, FontStyle.Bold)
        lblPageHeading.ForeColor = Color.FromArgb(26, 26, 26)
        lblPageHeading.Location = New Point(0, 0)
        lblPageHeading.Name = "lblPageHeading"
        lblPageHeading.Size = New Size(280, 30)
        lblPageHeading.TabIndex = 0
        lblPageHeading.Text = "Instrumen Kuesioner EDOM"
        '
        ' lblPageDesc
        '
        lblPageDesc.AutoSize = True
        lblPageDesc.Font = New Font("Segoe UI", 9.0F)
        lblPageDesc.ForeColor = Color.FromArgb(100, 116, 139)
        lblPageDesc.Location = New Point(2, 32)
        lblPageDesc.Name = "lblPageDesc"
        lblPageDesc.Size = New Size(440, 16)
        lblPageDesc.TabIndex = 1
        lblPageDesc.Text = "Daftar butir indikator penilaian 4 pilar kompetensi dosen (baku / mode baca)"
        '
        ' cardReadOnlyBadge
        '
        cardReadOnlyBadge.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        cardReadOnlyBadge.BackColor = Color.FromArgb(238, 245, 255)
        cardReadOnlyBadge.BorderColor = Color.FromArgb(191, 219, 254)
        cardReadOnlyBadge.BorderThickness = 1
        cardReadOnlyBadge.Controls.Add(lblReadOnlyNote)
        cardReadOnlyBadge.CornerRadius = 10
        cardReadOnlyBadge.Location = New Point(756, 6)
        cardReadOnlyBadge.Name = "cardReadOnlyBadge"
        cardReadOnlyBadge.ShowShadow = False
        cardReadOnlyBadge.Size = New Size(366, 40)
        cardReadOnlyBadge.TabIndex = 2
        '
        ' lblReadOnlyNote
        '
        lblReadOnlyNote.BackColor = Color.Transparent
        lblReadOnlyNote.Dock = DockStyle.Fill
        lblReadOnlyNote.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        lblReadOnlyNote.ForeColor = Color.FromArgb(0, 70, 132)
        lblReadOnlyNote.Location = New Point(0, 0)
        lblReadOnlyNote.Name = "lblReadOnlyNote"
        lblReadOnlyNote.Size = New Size(366, 40)
        lblReadOnlyNote.TabIndex = 0
        lblReadOnlyNote.Text = "Instrumen Baku • Mode Baca (Menjaga Logika Fuzzy)"
        lblReadOnlyNote.TextAlign = ContentAlignment.MiddleCenter
        '
        ' pnlTabBar
        '
        pnlTabBar.BackColor = Color.Transparent
        pnlTabBar.Controls.Add(btnTabSemua)
        pnlTabBar.Controls.Add(btnTabPedagogik)
        pnlTabBar.Controls.Add(btnTabProfesional)
        pnlTabBar.Controls.Add(btnTabKepribadian)
        pnlTabBar.Controls.Add(btnTabSosial)
        pnlTabBar.Dock = DockStyle.Top
        pnlTabBar.Location = New Point(28, 78)
        pnlTabBar.Name = "pnlTabBar"
        pnlTabBar.Padding = New Padding(0, 4, 0, 10)
        pnlTabBar.Size = New Size(1122, 50)
        pnlTabBar.TabIndex = 1
        '
        ' btnTabSemua
        '
        btnTabSemua.BackColor = Color.FromArgb(0, 70, 132)
        btnTabSemua.BorderColor = Color.FromArgb(203, 213, 225)
        btnTabSemua.BorderThickness = 0
        btnTabSemua.CornerRadius = 8
        btnTabSemua.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        btnTabSemua.ForeColor = Color.White
        btnTabSemua.Margin = New Padding(0, 0, 10, 0)
        btnTabSemua.Name = "btnTabSemua"
        btnTabSemua.ShowShadow = False
        btnTabSemua.Size = New Size(122, 36)
        btnTabSemua.TabIndex = 0
        btnTabSemua.Text = "Semua (27)"
        '
        ' btnTabPedagogik
        '
        btnTabPedagogik.BackColor = Color.White
        btnTabPedagogik.BorderColor = Color.FromArgb(203, 213, 225)
        btnTabPedagogik.BorderThickness = 1
        btnTabPedagogik.CornerRadius = 8
        btnTabPedagogik.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        btnTabPedagogik.ForeColor = Color.FromArgb(71, 85, 105)
        btnTabPedagogik.Margin = New Padding(0, 0, 10, 0)
        btnTabPedagogik.Name = "btnTabPedagogik"
        btnTabPedagogik.ShowShadow = False
        btnTabPedagogik.Size = New Size(134, 36)
        btnTabPedagogik.TabIndex = 1
        btnTabPedagogik.Text = "Pedagogik (9)"
        '
        ' btnTabProfesional
        '
        btnTabProfesional.BackColor = Color.White
        btnTabProfesional.BorderColor = Color.FromArgb(203, 213, 225)
        btnTabProfesional.BorderThickness = 1
        btnTabProfesional.CornerRadius = 8
        btnTabProfesional.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        btnTabProfesional.ForeColor = Color.FromArgb(71, 85, 105)
        btnTabProfesional.Margin = New Padding(0, 0, 10, 0)
        btnTabProfesional.Name = "btnTabProfesional"
        btnTabProfesional.ShowShadow = False
        btnTabProfesional.Size = New Size(138, 36)
        btnTabProfesional.TabIndex = 2
        btnTabProfesional.Text = "Profesional (8)"
        '
        ' btnTabKepribadian
        '
        btnTabKepribadian.BackColor = Color.White
        btnTabKepribadian.BorderColor = Color.FromArgb(203, 213, 225)
        btnTabKepribadian.BorderThickness = 1
        btnTabKepribadian.CornerRadius = 8
        btnTabKepribadian.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        btnTabKepribadian.ForeColor = Color.FromArgb(71, 85, 105)
        btnTabKepribadian.Margin = New Padding(0, 0, 10, 0)
        btnTabKepribadian.Name = "btnTabKepribadian"
        btnTabKepribadian.ShowShadow = False
        btnTabKepribadian.Size = New Size(144, 36)
        btnTabKepribadian.TabIndex = 3
        btnTabKepribadian.Text = "Kepribadian (6)"
        '
        ' btnTabSosial
        '
        btnTabSosial.BackColor = Color.White
        btnTabSosial.BorderColor = Color.FromArgb(203, 213, 225)
        btnTabSosial.BorderThickness = 1
        btnTabSosial.CornerRadius = 8
        btnTabSosial.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        btnTabSosial.ForeColor = Color.FromArgb(71, 85, 105)
        btnTabSosial.Margin = New Padding(0, 0, 10, 0)
        btnTabSosial.Name = "btnTabSosial"
        btnTabSosial.ShowShadow = False
        btnTabSosial.Size = New Size(112, 36)
        btnTabSosial.TabIndex = 4
        btnTabSosial.Text = "Sosial (4)"
        '
        ' cardMain
        '
        cardMain.BackColor = Color.White
        cardMain.BorderColor = Color.FromArgb(226, 232, 240)
        cardMain.BorderThickness = 1
        cardMain.Controls.Add(gridInstrumen)
        cardMain.Controls.Add(pnlScaleStrip)
        cardMain.Controls.Add(paginationBar)
        cardMain.Controls.Add(pnlSearchRow)
        cardMain.CornerRadius = 14
        cardMain.Dock = DockStyle.Fill
        cardMain.Location = New Point(28, 128)
        cardMain.Name = "cardMain"
        cardMain.Padding = New Padding(22, 18, 22, 14)
        cardMain.ShowShadow = False
        cardMain.Size = New Size(1122, 536)
        cardMain.TabIndex = 2
        '
        ' pnlSearchRow
        '
        pnlSearchRow.BackColor = Color.White
        pnlSearchRow.Controls.Add(btnRefresh)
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
        txtCari.PlaceholderText = "Cari pernyataan indikator, kode butir, atau nama kompetensi..."
        txtCari.Size = New Size(954, 38)
        txtCari.TabIndex = 0
        '
        ' btnRefresh
        '
        btnRefresh.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnRefresh.BackColor = Color.White
        btnRefresh.BorderColor = Color.FromArgb(203, 213, 225)
        btnRefresh.BorderThickness = 1
        btnRefresh.CornerRadius = 8
        btnRefresh.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        btnRefresh.ForeColor = Color.FromArgb(30, 41, 59)
        btnRefresh.Icon = IconKind.Refresh
        btnRefresh.Location = New Point(966, 2)
        btnRefresh.Name = "btnRefresh"
        btnRefresh.ShowShadow = False
        btnRefresh.Size = New Size(112, 38)
        btnRefresh.TabIndex = 1
        btnRefresh.Text = "Refresh"
        '
        ' paginationBar
        '
        paginationBar.BackColor = Color.White
        paginationBar.Dock = DockStyle.Bottom
        paginationBar.Location = New Point(22, 476)
        paginationBar.Name = "paginationBar"
        paginationBar.Size = New Size(1078, 46)
        paginationBar.TabIndex = 3
        '
        ' pnlScaleStrip
        '
        pnlScaleStrip.BackColor = Color.FromArgb(248, 250, 252)
        pnlScaleStrip.Controls.Add(lblScaleLegend)
        pnlScaleStrip.Dock = DockStyle.Bottom
        pnlScaleStrip.Location = New Point(22, 440)
        pnlScaleStrip.Name = "pnlScaleStrip"
        pnlScaleStrip.Padding = New Padding(12, 0, 12, 0)
        pnlScaleStrip.Size = New Size(1078, 36)
        pnlScaleStrip.TabIndex = 2
        '
        ' lblScaleLegend
        '
        lblScaleLegend.BackColor = Color.Transparent
        lblScaleLegend.Dock = DockStyle.Fill
        lblScaleLegend.Font = New Font("Segoe UI", 8.5F, FontStyle.Regular)
        lblScaleLegend.ForeColor = Color.FromArgb(71, 85, 105)
        lblScaleLegend.Location = New Point(12, 0)
        lblScaleLegend.Name = "lblScaleLegend"
        lblScaleLegend.Size = New Size(1054, 36)
        lblScaleLegend.TabIndex = 0
        lblScaleLegend.Text = "Skala Penilaian Baku:   [1] Sangat Kurang   •   [2] Kurang   •   [3] Cukup   •   [4] Baik   •   [5] Sangat Baik"
        lblScaleLegend.TextAlign = ContentAlignment.MiddleLeft
        '
        ' gridInstrumen
        '
        gridInstrumen.Dock = DockStyle.Fill
        gridInstrumen.Location = New Point(22, 70)
        gridInstrumen.Name = "gridInstrumen"
        gridInstrumen.Size = New Size(1078, 370)
        gridInstrumen.TabIndex = 1
        '
        ' InstrumenEdomPage
        '
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        Controls.Add(cardMain)
        Controls.Add(pnlTabBar)
        Controls.Add(pnlTopHeader)
        Name = "InstrumenEdomPage"
        Padding = New Padding(28, 18, 28, 20)
        Size = New Size(1178, 684)
        pnlTopHeader.ResumeLayout(False)
        pnlTopHeader.PerformLayout()
        cardReadOnlyBadge.ResumeLayout(False)
        pnlTabBar.ResumeLayout(False)
        cardMain.ResumeLayout(False)
        pnlSearchRow.ResumeLayout(False)
        pnlScaleStrip.ResumeLayout(False)
        CType(gridInstrumen, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlTopHeader As Panel
    Friend WithEvents lblPageHeading As Label
    Friend WithEvents lblPageDesc As Label
    Friend WithEvents cardReadOnlyBadge As RoundedPanel
    Friend WithEvents lblReadOnlyNote As Label
    Friend WithEvents pnlTabBar As FlowLayoutPanel
    Friend WithEvents btnTabSemua As RoundedButton
    Friend WithEvents btnTabPedagogik As RoundedButton
    Friend WithEvents btnTabProfesional As RoundedButton
    Friend WithEvents btnTabKepribadian As RoundedButton
    Friend WithEvents btnTabSosial As RoundedButton
    Friend WithEvents cardMain As RoundedPanel
    Friend WithEvents pnlSearchRow As Panel
    Friend WithEvents txtCari As ModernInputBox
    Friend WithEvents btnRefresh As RoundedButton
    Friend WithEvents gridInstrumen As DataGridView
    Friend WithEvents pnlScaleStrip As Panel
    Friend WithEvents lblScaleLegend As Label
    Friend WithEvents paginationBar As PaginationBar

End Class
