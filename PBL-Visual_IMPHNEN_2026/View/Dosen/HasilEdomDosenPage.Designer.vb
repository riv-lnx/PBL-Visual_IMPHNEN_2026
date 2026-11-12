<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class HasilEdomDosenPage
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
        cmbPengampuan = New ComboBox()
        lblFilterPengampuan = New Label()
        btnRefresh = New RoundedButton()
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
        pnlFilterControls.Controls.Add(cmbPengampuan)
        pnlFilterControls.Controls.Add(lblFilterPengampuan)
        pnlFilterControls.Controls.Add(btnRefresh)
        pnlFilterControls.Dock = DockStyle.Fill
        pnlFilterControls.Location = New Point(20, 50)
        pnlFilterControls.Name = "pnlFilterControls"
        pnlFilterControls.Size = New Size(1430, 30)
        pnlFilterControls.TabIndex = 1
        ' 
        ' cmbPengampuan
        ' 
        cmbPengampuan.DropDownStyle = ComboBoxStyle.DropDownList
        cmbPengampuan.Font = New Font("Arial", 9.75F)
        cmbPengampuan.FormattingEnabled = True
        cmbPengampuan.Location = New Point(130, 2)
        cmbPengampuan.Name = "cmbPengampuan"
        cmbPengampuan.Size = New Size(400, 24)
        cmbPengampuan.TabIndex = 1
        ' 
        ' lblFilterPengampuan
        ' 
        lblFilterPengampuan.AutoSize = True
        lblFilterPengampuan.Font = New Font("Arial", 9.75F)
        lblFilterPengampuan.ForeColor = Color.FromArgb(96, 106, 119)
        lblFilterPengampuan.Location = New Point(0, 5)
        lblFilterPengampuan.Name = "lblFilterPengampuan"
        lblFilterPengampuan.Size = New Size(122, 16)
        lblFilterPengampuan.TabIndex = 0
        lblFilterPengampuan.Text = "Pilih Mata Kuliah:"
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
        btnRefresh.Text = "Segarkan"
        ' 
        ' hdrHasil
        ' 
        hdrHasil.Dock = DockStyle.Top
        hdrHasil.Location = New Point(20, 14)
        hdrHasil.Name = "hdrHasil"
        hdrHasil.SideText = ""
        hdrHasil.Size = New Size(1430, 36)
        hdrHasil.TabIndex = 0
        hdrHasil.Title = "Rincian Penilaian EDOM Per Indikator"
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
        ' HasilEdomDosenPage
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        Controls.Add(tblMain)
        Name = "HasilEdomDosenPage"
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
    Friend WithEvents lblFilterPengampuan As Label
    Friend WithEvents cmbPengampuan As ComboBox
    Friend WithEvents btnRefresh As RoundedButton
    Friend WithEvents cardTable As RoundedPanel
    Friend WithEvents gridHasil As DataGridView

End Class
