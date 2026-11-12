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
        cardFilter = New RoundedPanel()
        pnlFilterControls = New Panel()
        btnRefresh = New RoundedButton()
        cmbKategori = New ComboBox()
        lblFilterKategori = New Label()
        txtCari = New TextBox()
        lblCari = New Label()
        hdrAkademik = New SectionHeader()
        cardTable = New RoundedPanel()
        gridAkademik = New DataGridView()
        tblMain.SuspendLayout()
        cardFilter.SuspendLayout()
        pnlFilterControls.SuspendLayout()
        cardTable.SuspendLayout()
        CType(gridAkademik, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' tblMain
        ' 
        tblMain.ColumnCount = 1
        tblMain.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tblMain.Controls.Add(cardFilter, 0, 0)
        tblMain.Controls.Add(cardTable, 0, 1)
        tblMain.Dock = DockStyle.Fill
        tblMain.Location = New Point(28, 24)
        tblMain.Name = "tblMain"
        tblMain.RowCount = 2
        tblMain.RowStyles.Add(New RowStyle(SizeType.Absolute, 110F))
        tblMain.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tblMain.Size = New Size(1470, 599)
        tblMain.TabIndex = 0
        ' 
        ' cardFilter
        ' 
        cardFilter.Controls.Add(pnlFilterControls)
        cardFilter.Controls.Add(hdrAkademik)
        cardFilter.Dock = DockStyle.Fill
        cardFilter.Location = New Point(0, 0)
        cardFilter.Margin = New Padding(0, 0, 0, 16)
        cardFilter.Name = "cardFilter"
        cardFilter.Padding = New Padding(20, 14, 20, 14)
        cardFilter.Size = New Size(1470, 94)
        cardFilter.TabIndex = 0
        ' 
        ' pnlFilterControls
        ' 
        pnlFilterControls.Controls.Add(btnRefresh)
        pnlFilterControls.Controls.Add(cmbKategori)
        pnlFilterControls.Controls.Add(lblFilterKategori)
        pnlFilterControls.Controls.Add(txtCari)
        pnlFilterControls.Controls.Add(lblCari)
        pnlFilterControls.Dock = DockStyle.Fill
        pnlFilterControls.Location = New Point(20, 50)
        pnlFilterControls.Name = "pnlFilterControls"
        pnlFilterControls.Size = New Size(1430, 30)
        pnlFilterControls.TabIndex = 1
        ' 
        ' btnRefresh
        ' 
        btnRefresh.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnRefresh.BackColor = Color.FromArgb(0, 70, 132)
        btnRefresh.Font = New Font("Arial", 9F, FontStyle.Bold)
        btnRefresh.ForeColor = Color.White
        btnRefresh.Location = New Point(1320, 0)
        btnRefresh.Name = "btnRefresh"
        btnRefresh.Size = New Size(110, 30)
        btnRefresh.TabIndex = 4
        btnRefresh.Text = "Segarkan"
        ' 
        ' cmbKategori
        ' 
        cmbKategori.DropDownStyle = ComboBoxStyle.DropDownList
        cmbKategori.Font = New Font("Arial", 9.75F)
        cmbKategori.FormattingEnabled = True
        cmbKategori.Items.AddRange(New Object() {"Semua Kategori", "Jurusan", "Program Studi", "Kelas", "Mata Kuliah", "Pengampuan"})
        cmbKategori.Location = New Point(400, 2)
        cmbKategori.Name = "cmbKategori"
        cmbKategori.Size = New Size(180, 24)
        cmbKategori.TabIndex = 3
        ' 
        ' lblFilterKategori
        ' 
        lblFilterKategori.AutoSize = True
        lblFilterKategori.Font = New Font("Arial", 9.75F)
        lblFilterKategori.ForeColor = Color.FromArgb(96, 106, 119)
        lblFilterKategori.Location = New Point(332, 5)
        lblFilterKategori.Name = "lblFilterKategori"
        lblFilterKategori.Size = New Size(62, 16)
        lblFilterKategori.TabIndex = 2
        lblFilterKategori.Text = "Kategori:"
        ' 
        ' txtCari
        ' 
        txtCari.Font = New Font("Arial", 9.75F)
        txtCari.Location = New Point(74, 3)
        txtCari.Name = "txtCari"
        txtCari.PlaceholderText = "Ketik kode atau nama..."
        txtCari.Size = New Size(230, 22)
        txtCari.TabIndex = 1
        ' 
        ' lblCari
        ' 
        lblCari.AutoSize = True
        lblCari.Font = New Font("Arial", 9.75F)
        lblCari.ForeColor = Color.FromArgb(96, 106, 119)
        lblCari.Location = New Point(0, 5)
        lblCari.Name = "lblCari"
        lblCari.Size = New Size(68, 16)
        lblCari.TabIndex = 0
        lblCari.Text = "Pencarian:"
        ' 
        ' hdrAkademik
        ' 
        hdrAkademik.Dock = DockStyle.Top
        hdrAkademik.Location = New Point(20, 14)
        hdrAkademik.Name = "hdrAkademik"
        hdrAkademik.SideText = ""
        hdrAkademik.Size = New Size(1430, 36)
        hdrAkademik.TabIndex = 0
        hdrAkademik.Title = "Master Data Akademik"
        ' 
        ' cardTable
        ' 
        cardTable.Controls.Add(gridAkademik)
        cardTable.Dock = DockStyle.Fill
        cardTable.Location = New Point(0, 110)
        cardTable.Margin = New Padding(0)
        cardTable.Name = "cardTable"
        cardTable.Padding = New Padding(16)
        cardTable.Size = New Size(1470, 489)
        cardTable.TabIndex = 1
        ' 
        ' gridAkademik
        ' 
        gridAkademik.Dock = DockStyle.Fill
        gridAkademik.Location = New Point(16, 16)
        gridAkademik.Name = "gridAkademik"
        gridAkademik.Size = New Size(1438, 457)
        gridAkademik.TabIndex = 0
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
        cardFilter.ResumeLayout(False)
        pnlFilterControls.ResumeLayout(False)
        pnlFilterControls.PerformLayout()
        cardTable.ResumeLayout(False)
        CType(gridAkademik, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents tblMain As TableLayoutPanel
    Friend WithEvents cardFilter As RoundedPanel
    Friend WithEvents hdrAkademik As SectionHeader
    Friend WithEvents pnlFilterControls As Panel
    Friend WithEvents lblCari As Label
    Friend WithEvents txtCari As TextBox
    Friend WithEvents lblFilterKategori As Label
    Friend WithEvents cmbKategori As ComboBox
    Friend WithEvents btnRefresh As RoundedButton
    Friend WithEvents cardTable As RoundedPanel
    Friend WithEvents gridAkademik As DataGridView

End Class
