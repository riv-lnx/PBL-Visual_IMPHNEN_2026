<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class RiwayatPage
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
        cardRiwayat = New RoundedPanel()
        gridRiwayat = New DataGridView()
        hdrRiwayat = New SectionHeader()
        cardRiwayat.SuspendLayout()
        CType(gridRiwayat, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' cardRiwayat
        ' 
        cardRiwayat.BackColor = Color.White
        cardRiwayat.BorderColor = Color.FromArgb(CByte(226), CByte(230), CByte(235))
        cardRiwayat.BorderThickness = 1
        cardRiwayat.Controls.Add(gridRiwayat)
        cardRiwayat.Controls.Add(hdrRiwayat)
        cardRiwayat.CornerRadius = 12
        cardRiwayat.Dock = DockStyle.Fill
        cardRiwayat.Location = New Point(28, 24)
        cardRiwayat.Name = "cardRiwayat"
        cardRiwayat.Padding = New Padding(20, 16, 20, 12)
        cardRiwayat.Size = New Size(1470, 599)
        cardRiwayat.TabIndex = 0
        ' 
        ' gridRiwayat
        ' 
        gridRiwayat.Dock = DockStyle.Fill
        gridRiwayat.Location = New Point(20, 56)
        gridRiwayat.Name = "gridRiwayat"
        gridRiwayat.Size = New Size(1430, 531)
        gridRiwayat.TabIndex = 1
        ' 
        ' hdrRiwayat
        ' 
        hdrRiwayat.Dock = DockStyle.Top
        hdrRiwayat.Location = New Point(20, 16)
        hdrRiwayat.Name = "hdrRiwayat"
        hdrRiwayat.Size = New Size(1430, 40)
        hdrRiwayat.TabIndex = 0
        hdrRiwayat.Title = "Evaluasi yang sudah dikirim"
        ' 
        ' RiwayatPage
        ' 
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        Controls.Add(cardRiwayat)
        Name = "RiwayatPage"
        Padding = New Padding(28, 24, 28, 24)
        Size = New Size(1526, 647)
        cardRiwayat.ResumeLayout(False)
        CType(gridRiwayat, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)

    End Sub

    Friend WithEvents cardRiwayat As RoundedPanel
    Friend WithEvents gridRiwayat As DataGridView
    Friend WithEvents hdrRiwayat As SectionHeader

End Class
