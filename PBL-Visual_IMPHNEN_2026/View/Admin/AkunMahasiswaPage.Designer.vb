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
        tblMain = New TableLayoutPanel()
        cardFilter = New RoundedPanel()
        pnlFilterControls = New Panel()
        btnRefresh = New RoundedButton()
        btnHapus = New RoundedButton()
        btnEdit = New RoundedButton()
        btnTambah = New RoundedButton()
        txtCari = New TextBox()
        lblCari = New Label()
        hdrMahasiswa = New SectionHeader()
        cardTable = New RoundedPanel()
        gridMahasiswa = New DataGridView()
        tblMain.SuspendLayout()
        cardFilter.SuspendLayout()
        pnlFilterControls.SuspendLayout()
        cardTable.SuspendLayout()
        CType(gridMahasiswa, ComponentModel.ISupportInitialize).BeginInit()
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
        cardFilter.Controls.Add(hdrMahasiswa)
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
        pnlFilterControls.Controls.Add(btnHapus)
        pnlFilterControls.Controls.Add(btnEdit)
        pnlFilterControls.Controls.Add(btnTambah)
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
        btnRefresh.BackColor = Color.FromArgb(96, 106, 119)
        btnRefresh.Font = New Font("Arial", 9F, FontStyle.Bold)
        btnRefresh.ForeColor = Color.White
        btnRefresh.Location = New Point(1320, 0)
        btnRefresh.Name = "btnRefresh"
        btnRefresh.Size = New Size(110, 30)
        btnRefresh.TabIndex = 5
        btnRefresh.Text = "Segarkan"
        ' 
        ' btnHapus
        ' 
        btnHapus.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnHapus.BackColor = Color.FromArgb(220, 53, 69)
        btnHapus.Font = New Font("Arial", 9F, FontStyle.Bold)
        btnHapus.ForeColor = Color.White
        btnHapus.Location = New Point(1200, 0)
        btnHapus.Name = "btnHapus"
        btnHapus.Size = New Size(110, 30)
        btnHapus.TabIndex = 4
        btnHapus.Text = "Hapus"
        ' 
        ' btnEdit
        ' 
        btnEdit.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnEdit.BackColor = Color.FromArgb(0, 166, 166)
        btnEdit.Font = New Font("Arial", 9F, FontStyle.Bold)
        btnEdit.ForeColor = Color.White
        btnEdit.Location = New Point(1080, 0)
        btnEdit.Name = "btnEdit"
        btnEdit.Size = New Size(110, 30)
        btnEdit.TabIndex = 3
        btnEdit.Text = "Edit"
        ' 
        ' btnTambah
        ' 
        btnTambah.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnTambah.BackColor = Color.FromArgb(0, 70, 132)
        btnTambah.Font = New Font("Arial", 9F, FontStyle.Bold)
        btnTambah.ForeColor = Color.White
        btnTambah.Location = New Point(940, 0)
        btnTambah.Name = "btnTambah"
        btnTambah.Size = New Size(130, 30)
        btnTambah.TabIndex = 2
        btnTambah.Text = "+ Tambah"
        ' 
        ' txtCari
        ' 
        txtCari.Font = New Font("Arial", 9.75F)
        txtCari.Location = New Point(74, 3)
        txtCari.Name = "txtCari"
        txtCari.PlaceholderText = "Ketik NIM, nama, email, prodi, atau kelas..."
        txtCari.Size = New Size(300, 22)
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
        ' hdrMahasiswa
        ' 
        hdrMahasiswa.Dock = DockStyle.Top
        hdrMahasiswa.Location = New Point(20, 14)
        hdrMahasiswa.Name = "hdrMahasiswa"
        hdrMahasiswa.SideText = ""
        hdrMahasiswa.Size = New Size(1430, 36)
        hdrMahasiswa.TabIndex = 0
        hdrMahasiswa.Title = "Manajemen Akun Mahasiswa"
        ' 
        ' cardTable
        ' 
        cardTable.Controls.Add(gridMahasiswa)
        cardTable.Dock = DockStyle.Fill
        cardTable.Location = New Point(0, 110)
        cardTable.Margin = New Padding(0)
        cardTable.Name = "cardTable"
        cardTable.Padding = New Padding(16)
        cardTable.Size = New Size(1470, 489)
        cardTable.TabIndex = 1
        ' 
        ' gridMahasiswa
        ' 
        gridMahasiswa.Dock = DockStyle.Fill
        gridMahasiswa.Location = New Point(16, 16)
        gridMahasiswa.Name = "gridMahasiswa"
        gridMahasiswa.Size = New Size(1438, 457)
        gridMahasiswa.TabIndex = 0
        ' 
        ' AkunMahasiswaPage
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        Controls.Add(tblMain)
        Name = "AkunMahasiswaPage"
        Padding = New Padding(28, 24, 28, 24)
        Size = New Size(1526, 647)
        tblMain.ResumeLayout(False)
        cardFilter.ResumeLayout(False)
        pnlFilterControls.ResumeLayout(False)
        pnlFilterControls.PerformLayout()
        cardTable.ResumeLayout(False)
        CType(gridMahasiswa, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents tblMain As TableLayoutPanel
    Friend WithEvents cardFilter As RoundedPanel
    Friend WithEvents hdrMahasiswa As SectionHeader
    Friend WithEvents pnlFilterControls As Panel
    Friend WithEvents lblCari As Label
    Friend WithEvents txtCari As TextBox
    Friend WithEvents btnTambah As RoundedButton
    Friend WithEvents btnEdit As RoundedButton
    Friend WithEvents btnHapus As RoundedButton
    Friend WithEvents btnRefresh As RoundedButton
    Friend WithEvents cardTable As RoundedPanel
    Friend WithEvents gridMahasiswa As DataGridView

End Class
