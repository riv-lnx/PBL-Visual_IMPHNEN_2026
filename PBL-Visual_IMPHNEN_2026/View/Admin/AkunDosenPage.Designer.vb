<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class AkunDosenPage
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
        hdrDosen = New SectionHeader()
        cardTable = New RoundedPanel()
        gridDosen = New DataGridView()
        tblMain.SuspendLayout()
        cardFilter.SuspendLayout()
        pnlFilterControls.SuspendLayout()
        cardTable.SuspendLayout()
        CType(gridDosen, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' tblMain
        ' 
        tblMain.ColumnCount = 1
        tblMain.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tblMain.Controls.Add(cardFilter, 0, 0)
        tblMain.Controls.Add(cardTable, 0, 1)
        tblMain.Dock = DockStyle.Fill
        tblMain.Location = New Point(28, 26)
        tblMain.Name = "tblMain"
        tblMain.RowCount = 2
        tblMain.RowStyles.Add(New RowStyle(SizeType.Absolute, 117F))
        tblMain.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tblMain.Size = New Size(1122, 632)
        tblMain.TabIndex = 0
        ' 
        ' cardFilter
        ' 
        cardFilter.Controls.Add(pnlFilterControls)
        cardFilter.Controls.Add(hdrDosen)
        cardFilter.Dock = DockStyle.Fill
        cardFilter.Location = New Point(0, 0)
        cardFilter.Margin = New Padding(0, 0, 0, 17)
        cardFilter.Name = "cardFilter"
        cardFilter.Padding = New Padding(20, 15, 20, 15)
        cardFilter.Size = New Size(1122, 100)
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
        pnlFilterControls.Location = New Point(20, 53)
        pnlFilterControls.Name = "pnlFilterControls"
        pnlFilterControls.Size = New Size(1082, 32)
        pnlFilterControls.TabIndex = 1
        ' 
        ' btnRefresh
        ' 
        btnRefresh.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnRefresh.BackColor = Color.FromArgb(CByte(96), CByte(106), CByte(119))
        btnRefresh.FlatStyle = FlatStyle.Flat
        btnRefresh.Font = New Font("Arial", 9F, FontStyle.Bold)
        btnRefresh.ForeColor = Color.White
        btnRefresh.Location = New Point(972, 0)
        btnRefresh.Name = "btnRefresh"
        btnRefresh.Size = New Size(110, 32)
        btnRefresh.TabIndex = 5
        btnRefresh.Icon = IconKind.Refresh
        btnRefresh.Text = "Refresh"
        btnRefresh.UseVisualStyleBackColor = False
        ' 
        ' btnHapus
        ' 
        btnHapus.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnHapus.BackColor = Color.FromArgb(CByte(220), CByte(53), CByte(69))
        btnHapus.FlatStyle = FlatStyle.Flat
        btnHapus.Font = New Font("Arial", 9F, FontStyle.Bold)
        btnHapus.ForeColor = Color.White
        btnHapus.Location = New Point(852, 0)
        btnHapus.Name = "btnHapus"
        btnHapus.Size = New Size(110, 32)
        btnHapus.TabIndex = 4
        btnHapus.Icon = IconKind.Delete
        btnHapus.Text = "Hapus"
        btnHapus.UseVisualStyleBackColor = False
        ' 
        ' btnEdit
        ' 
        btnEdit.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnEdit.BackColor = Color.FromArgb(CByte(0), CByte(166), CByte(166))
        btnEdit.FlatStyle = FlatStyle.Flat
        btnEdit.Font = New Font("Arial", 9F, FontStyle.Bold)
        btnEdit.ForeColor = Color.White
        btnEdit.Location = New Point(732, 0)
        btnEdit.Name = "btnEdit"
        btnEdit.Size = New Size(110, 32)
        btnEdit.TabIndex = 3
        btnEdit.Icon = IconKind.Edit
        btnEdit.Text = "Edit"
        btnEdit.UseVisualStyleBackColor = False
        ' 
        ' btnTambah
        ' 
        btnTambah.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnTambah.BackColor = Color.FromArgb(CByte(0), CByte(70), CByte(132))
        btnTambah.FlatStyle = FlatStyle.Flat
        btnTambah.Font = New Font("Arial", 9F, FontStyle.Bold)
        btnTambah.ForeColor = Color.White
        btnTambah.Location = New Point(592, 0)
        btnTambah.Name = "btnTambah"
        btnTambah.Size = New Size(130, 32)
        btnTambah.TabIndex = 2
        btnTambah.Icon = IconKind.Add
        btnTambah.Text = "Tambah Dosen"
        btnTambah.UseVisualStyleBackColor = False
        ' 
        ' txtCari
        ' 
        txtCari.Font = New Font("Arial", 9.75F)
        txtCari.Location = New Point(74, 3)
        txtCari.Name = "txtCari"
        txtCari.PlaceholderText = "Ketik NIP, nama, atau email..."
        txtCari.Size = New Size(300, 22)
        txtCari.TabIndex = 1
        ' 
        ' lblCari
        ' 
        lblCari.AutoSize = True
        lblCari.Font = New Font("Arial", 9.75F)
        lblCari.ForeColor = Color.FromArgb(CByte(96), CByte(106), CByte(119))
        lblCari.Location = New Point(0, 5)
        lblCari.Name = "lblCari"
        lblCari.Size = New Size(69, 16)
        lblCari.TabIndex = 0
        lblCari.Text = "Pencarian:"
        ' 
        ' hdrDosen
        ' 
        hdrDosen.Dock = DockStyle.Top
        hdrDosen.Location = New Point(20, 15)
        hdrDosen.Name = "hdrDosen"
        hdrDosen.Size = New Size(1082, 38)
        hdrDosen.TabIndex = 0
        hdrDosen.Title = "Manajemen Akun Dosen"
        ' 
        ' cardTable
        ' 
        cardTable.Controls.Add(gridDosen)
        cardTable.Dock = DockStyle.Fill
        cardTable.Location = New Point(0, 117)
        cardTable.Margin = New Padding(0)
        cardTable.Name = "cardTable"
        cardTable.Padding = New Padding(16, 17, 16, 17)
        cardTable.Size = New Size(1122, 515)
        cardTable.TabIndex = 1
        ' 
        ' gridDosen
        ' 
        gridDosen.Dock = DockStyle.Fill
        gridDosen.Location = New Point(16, 17)
        gridDosen.Name = "gridDosen"
        gridDosen.Size = New Size(1090, 481)
        gridDosen.TabIndex = 0
        ' 
        ' AkunDosenPage
        ' 
        AutoScaleDimensions = New SizeF(7F, 16F)
        AutoScaleMode = AutoScaleMode.Font
        Controls.Add(tblMain)
        Name = "AkunDosenPage"
        Padding = New Padding(28, 26, 28, 26)
        Size = New Size(1178, 684)
        tblMain.ResumeLayout(False)
        cardFilter.ResumeLayout(False)
        pnlFilterControls.ResumeLayout(False)
        pnlFilterControls.PerformLayout()
        cardTable.ResumeLayout(False)
        CType(gridDosen, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents tblMain As TableLayoutPanel
    Friend WithEvents cardFilter As RoundedPanel
    Friend WithEvents hdrDosen As SectionHeader
    Friend WithEvents pnlFilterControls As Panel
    Friend WithEvents lblCari As Label
    Friend WithEvents txtCari As TextBox
    Friend WithEvents btnTambah As RoundedButton
    Friend WithEvents btnEdit As RoundedButton
    Friend WithEvents btnHapus As RoundedButton
    Friend WithEvents btnRefresh As RoundedButton
    Friend WithEvents cardTable As RoundedPanel
    Friend WithEvents gridDosen As DataGridView

End Class

