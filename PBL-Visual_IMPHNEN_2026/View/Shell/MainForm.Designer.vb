<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class MainForm
    Inherits System.Windows.Forms.Form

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
        pnlContent = New Panel()
        ucHeader = New HeaderControl()
        ucSidebar = New SidebarControl()
        SuspendLayout()
        ' 
        ' pnlContent
        ' 
        pnlContent.BackColor = Color.FromArgb(CByte(244), CByte(246), CByte(250))
        pnlContent.Dock = DockStyle.Fill
        pnlContent.Location = New Point(260, 72)
        pnlContent.Name = "pnlContent"
        pnlContent.Size = New Size(1020, 688)
        pnlContent.TabIndex = 2
        ' 
        ' ucHeader
        ' 
        ucHeader.BackColor = Color.White
        ucHeader.Dock = DockStyle.Top
        ucHeader.Font = New Font("Segoe UI", 9.5F)
        ucHeader.Location = New Point(260, 0)
        ucHeader.Name = "ucHeader"
        ucHeader.Size = New Size(1020, 72)
        ucHeader.TabIndex = 1
        ' 
        ' ucSidebar
        ' 
        ucSidebar.BackColor = Color.FromArgb(CByte(0), CByte(43), CByte(80))
        ucSidebar.Dock = DockStyle.Left
        ucSidebar.Font = New Font("Segoe UI", 9.75F)
        ucSidebar.Location = New Point(0, 0)
        ucSidebar.Name = "ucSidebar"
        ucSidebar.Size = New Size(260, 760)
        ucSidebar.TabIndex = 0
        ' 
        ' MainForm
        ' 
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.White
        ClientSize = New Size(1280, 760)
        Controls.Add(pnlContent)
        Controls.Add(ucHeader)
        Controls.Add(ucSidebar)
        Font = New Font("Segoe UI", 9.5F)
        MinimumSize = New Size(1100, 680)
        Name = "MainForm"
        StartPosition = FormStartPosition.CenterScreen
        Text = "EDOM - Evaluasi Dosen oleh Mahasiswa"
        WindowState = FormWindowState.Maximized
        ResumeLayout(False)

    End Sub

    Friend WithEvents pnlContent As Panel
    Friend WithEvents ucHeader As HeaderControl
    Friend WithEvents ucSidebar As SidebarControl

End Class
