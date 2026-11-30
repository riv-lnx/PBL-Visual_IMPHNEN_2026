<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class SidebarControl
    Inherits System.Windows.Forms.UserControl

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
        pnlMenu = New Panel()
        pnlBottom = New Panel()
        lineTop = New Panel()
        btnLogout = New SidebarButton()
        lblMenuCaption = New Label()
        pnlBrand = New Panel()
        picLogo = New PictureBox()
        lblBrand = New Label()
        lblBrandSub = New Label()
        pnlBottom.SuspendLayout()
        pnlBrand.SuspendLayout()
        CType(picLogo, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        '
        ' pnlMenu  (tombol menu dibuat lewat kode di LoadMenu)
        '
        pnlMenu.BackColor = AppTheme.Dark
        pnlMenu.Dock = DockStyle.Fill
        pnlMenu.Location = New Point(0, 120)
        pnlMenu.Name = "pnlMenu"
        pnlMenu.Size = New Size(260, 448)
        pnlMenu.TabIndex = 0
        '
        ' pnlBottom
        '
        pnlBottom.BackColor = AppTheme.Dark
        pnlBottom.Controls.Add(btnLogout)
        pnlBottom.Controls.Add(lineTop)
        pnlBottom.Dock = DockStyle.Bottom
        pnlBottom.Location = New Point(0, 626)
        pnlBottom.Name = "pnlBottom"
        pnlBottom.Size = New Size(260, 74)
        pnlBottom.TabIndex = 1
        '
        ' lineTop
        '
        lineTop.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        lineTop.BackColor = Color.FromArgb(32, 72, 110)
        lineTop.Location = New Point(16, 0)
        lineTop.Name = "lineTop"
        lineTop.Size = New Size(228, 1)
        lineTop.TabIndex = 0
        '
        ' btnLogout
        '
        btnLogout.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        btnLogout.Icon = IconKind.Power
        btnLogout.Location = New Point(14, 15)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(232, 44)
        btnLogout.TabIndex = 4
        btnLogout.Text = "Keluar"
        '
        ' lblMenuCaption
        '
        lblMenuCaption.BackColor = Color.Transparent
        lblMenuCaption.Dock = DockStyle.Top
        lblMenuCaption.Font = New Font("Segoe UI", 8.0F, FontStyle.Bold)
        lblMenuCaption.ForeColor = AppTheme.SidebarMuted
        lblMenuCaption.Location = New Point(0, 84)
        lblMenuCaption.Name = "lblMenuCaption"
        lblMenuCaption.Padding = New Padding(22, 0, 0, 4)
        lblMenuCaption.Size = New Size(260, 36)
        lblMenuCaption.TabIndex = 2
        lblMenuCaption.Text = "MENU"
        lblMenuCaption.TextAlign = ContentAlignment.BottomLeft
        '
        ' pnlBrand
        '
        pnlBrand.BackColor = AppTheme.Dark
        pnlBrand.Controls.Add(lblBrandSub)
        pnlBrand.Controls.Add(lblBrand)
        pnlBrand.Controls.Add(picLogo)
        pnlBrand.Dock = DockStyle.Top
        pnlBrand.Location = New Point(0, 0)
        pnlBrand.Name = "pnlBrand"
        pnlBrand.Size = New Size(260, 84)
        pnlBrand.TabIndex = 3
        '
        ' picLogo
        '
        picLogo.BackColor = Color.Transparent
        picLogo.Location = New Point(18, 20)
        picLogo.Name = "picLogo"
        picLogo.Size = New Size(44, 44)
        picLogo.SizeMode = PictureBoxSizeMode.Zoom
        picLogo.TabIndex = 0
        picLogo.TabStop = False
        '
        ' lblBrand
        '
        lblBrand.AutoSize = True
        lblBrand.BackColor = Color.Transparent
        lblBrand.Font = New Font("Segoe UI", 14.5F, FontStyle.Bold)
        lblBrand.ForeColor = Color.White
        lblBrand.Location = New Point(70, 18)
        lblBrand.Name = "lblBrand"
        lblBrand.Size = New Size(58, 26)
        lblBrand.TabIndex = 1
        lblBrand.Text = "EDOM"
        '
        ' lblBrandSub
        '
        lblBrandSub.AutoSize = True
        lblBrandSub.BackColor = Color.Transparent
        lblBrandSub.Font = New Font("Segoe UI", 7.75F)
        lblBrandSub.ForeColor = AppTheme.SidebarMuted
        lblBrandSub.Location = New Point(71, 44)
        lblBrandSub.Name = "lblBrandSub"
        lblBrandSub.Size = New Size(150, 14)
        lblBrandSub.TabIndex = 2
        lblBrandSub.Text = "Evaluasi Dosen oleh Mahasiswa"
        '
        ' SidebarControl
        '
        AutoScaleDimensions = New SizeF(96.0F, 96.0F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = AppTheme.Dark
        Controls.Add(pnlMenu)
        Controls.Add(pnlBottom)
        Controls.Add(lblMenuCaption)
        Controls.Add(pnlBrand)
        Font = New Font("Segoe UI", 9.75F)
        Name = "SidebarControl"
        Size = New Size(260, 700)
        pnlBottom.ResumeLayout(False)
        pnlBrand.ResumeLayout(False)
        pnlBrand.PerformLayout()
        CType(picLogo, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)

    End Sub

    Friend WithEvents pnlMenu As Panel
    Friend WithEvents pnlBottom As Panel
    Friend WithEvents lineTop As Panel
    Friend WithEvents btnLogout As SidebarButton
    Friend WithEvents lblMenuCaption As Label
    Friend WithEvents pnlBrand As Panel
    Friend WithEvents picLogo As PictureBox
    Friend WithEvents lblBrand As Label
    Friend WithEvents lblBrandSub As Label

End Class
