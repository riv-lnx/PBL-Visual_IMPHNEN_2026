<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class HasilEdomAdminPage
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
        txtCari = New TextBox()
        lblCari = New Label()
        hdrHasil = New SectionHeader()
        cardTable = New RoundedPanel()
        gridHasil = New DataGridView()
        tblMain.SuspendLayout()
        cardFilter.SuspendLayout()
        pnlFilterControls.SuspendLayout()
        cardTable.SuspendLayout()
        CType(gridHasil, ComponentModel.ISupportInitialize).BeginInit()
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
        cardFilter.Controls.Add(hdrHasil)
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
        btnRefresh.TabIndex = 2
        btnRefresh.Icon = IconKind.Refresh
        btnRefresh.Text = "Refresh"
        ' 
        ' txtCari
        ' 
        txtCari.Font = New Font("Arial", 9.75F)
        txtCari.Location = New Point(74, 3)
        txtCari.Name = "txtCari"
        txtCari.PlaceholderText = "Ketik nama dosen, mata kuliah, atau NIP..."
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
        ' hdrHasil
        ' 
        hdrHasil.Dock = DockStyle.Top
        hdrHasil.Location = New Point(20, 14)
        hdrHasil.Name = "hdrHasil"
        hdrHasil.SideText = ""
        hdrHasil.Size = New Size(1430, 36)
        hdrHasil.TabIndex = 0
        hdrHasil.Title = "Hasil Rekapitulasi Penilaian EDOM Dosen"
        ' 
        ' cardTable
        ' 
        cardTable.Controls.Add(gridHasil)
        cardTable.Dock = DockStyle.Fill
        cardTable.Location = New Point(0, 110)
        cardTable.Margin = New Padding(0)
        cardTable.Name = "cardTable"
        cardTable.Padding = New Padding(16)
        cardTable.Size = New Size(1470, 489)
        cardTable.TabIndex = 1
        ' 
        ' gridHasil
        ' 
        gridHasil.Dock = DockStyle.Fill
        gridHasil.Location = New Point(16, 16)
        gridHasil.Name = "gridHasil"
        gridHasil.Size = New Size(1438, 457)
        gridHasil.TabIndex = 0
        ' 
        ' HasilEdomAdminPage
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        Controls.Add(tblMain)
        Name = "HasilEdomAdminPage"
        Padding = New Padding(28, 24, 28, 24)
        Size = New Size(1526, 647)
        tblMain.ResumeLayout(False)
        cardFilter.ResumeLayout(False)
        pnlFilterControls.ResumeLayout(False)
        pnlFilterControls.PerformLayout()
        cardTable.ResumeLayout(False)
        CType(gridHasil, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents tblMain As TableLayoutPanel
    Friend WithEvents cardFilter As RoundedPanel
    Friend WithEvents hdrHasil As SectionHeader
    Friend WithEvents pnlFilterControls As Panel
    Friend WithEvents lblCari As Label
    Friend WithEvents txtCari As TextBox
    Friend WithEvents btnRefresh As RoundedButton
    Friend WithEvents cardTable As RoundedPanel
    Friend WithEvents gridHasil As DataGridView

End Class
