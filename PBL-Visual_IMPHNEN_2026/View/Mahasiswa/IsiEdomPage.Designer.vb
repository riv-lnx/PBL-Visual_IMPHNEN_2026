<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class IsiEdomPage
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
        tblLayout = New TableLayoutPanel()
        cardForm = New RoundedPanel()
        pnlForm = New Panel()
        pnlStepHeader = New FlowLayoutPanel()
        pnlBottom = New RoundedPanel()
        btnKirim = New RoundedButton()
        btnLanjut = New RoundedButton()
        btnDraft = New RoundedButton()
        btnSebelumnya = New RoundedButton()
        lblProgress = New Label()
        pnlTop = New RoundedPanel()
        lblSkala = New Label()
        lblStatus = New Label()
        cbTugas = New ComboBox()
        lblPilih = New Label()
        tblLayout.SuspendLayout()
        cardForm.SuspendLayout()
        pnlBottom.SuspendLayout()
        pnlTop.SuspendLayout()
        SuspendLayout()
        '
        ' tblLayout
        '
        tblLayout.BackColor = Color.Transparent
        tblLayout.ColumnCount = 1
        tblLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tblLayout.Controls.Add(pnlTop, 0, 0)
        tblLayout.Controls.Add(cardForm, 0, 1)
        tblLayout.Controls.Add(pnlBottom, 0, 2)
        tblLayout.Dock = DockStyle.Fill
        tblLayout.Location = New Point(28, 20)
        tblLayout.Name = "tblLayout"
        tblLayout.RowCount = 3
        tblLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 114F))
        tblLayout.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tblLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 76F))
        tblLayout.Size = New Size(1470, 607)
        tblLayout.TabIndex = 0
        '
        ' pnlTop
        '
        pnlTop.BackColor = Color.White
        pnlTop.BorderColor = Color.FromArgb(226, 232, 240)
        pnlTop.BorderThickness = 1
        pnlTop.Controls.Add(lblSkala)
        pnlTop.Controls.Add(lblStatus)
        pnlTop.Controls.Add(cbTugas)
        pnlTop.Controls.Add(lblPilih)
        pnlTop.CornerRadius = 12
        pnlTop.Dock = DockStyle.Fill
        pnlTop.Location = New Point(0, 0)
        pnlTop.Margin = New Padding(0, 0, 0, 12)
        pnlTop.Name = "pnlTop"
        pnlTop.ShowShadow = False
        pnlTop.Size = New Size(1470, 102)
        pnlTop.TabIndex = 0
        '
        ' lblPilih
        '
        lblPilih.AutoSize = True
        lblPilih.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblPilih.ForeColor = Color.FromArgb(0, 70, 132)
        lblPilih.Location = New Point(20, 12)
        lblPilih.Name = "lblPilih"
        lblPilih.Size = New Size(150, 16)
        lblPilih.TabIndex = 0
        lblPilih.Text = "DOSEN & MATA KULIAH YANG DIEVALUASI"
        '
        ' cbTugas
        '
        cbTugas.DropDownStyle = ComboBoxStyle.DropDownList
        cbTugas.Font = New Font("Segoe UI", 10.0F)
        cbTugas.FormattingEnabled = True
        cbTugas.Location = New Point(20, 34)
        cbTugas.Name = "cbTugas"
        cbTugas.Size = New Size(560, 26)
        cbTugas.TabIndex = 1
        '
        ' lblStatus
        '
        lblStatus.AutoSize = True
        lblStatus.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        lblStatus.ForeColor = Color.FromArgb(96, 106, 119)
        lblStatus.Location = New Point(596, 38)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(51, 16)
        lblStatus.TabIndex = 2
        lblStatus.Text = "Status"
        '
        ' lblSkala
        '
        lblSkala.AutoSize = True
        lblSkala.Font = New Font("Segoe UI", 8.5F)
        lblSkala.ForeColor = Color.FromArgb(100, 116, 139)
        lblSkala.Location = New Point(20, 72)
        lblSkala.Name = "lblSkala"
        lblSkala.Size = New Size(92, 15)
        lblSkala.TabIndex = 3
        lblSkala.Text = "Skala penilaian"
        '
        ' cardForm
        '
        cardForm.BackColor = Color.White
        cardForm.BorderColor = Color.FromArgb(226, 232, 240)
        cardForm.BorderThickness = 1
        cardForm.Controls.Add(pnlForm)
        cardForm.Controls.Add(pnlStepHeader)
        cardForm.CornerRadius = 14
        cardForm.Dock = DockStyle.Fill
        cardForm.Location = New Point(0, 114)
        cardForm.Margin = New Padding(0, 0, 0, 12)
        cardForm.Name = "cardForm"
        cardForm.Padding = New Padding(20, 14, 14, 14)
        cardForm.ShowShadow = False
        cardForm.Size = New Size(1470, 405)
        cardForm.TabIndex = 1
        '
        ' pnlStepHeader
        '
        pnlStepHeader.AutoScroll = True
        pnlStepHeader.BackColor = Color.White
        pnlStepHeader.Dock = DockStyle.Top
        pnlStepHeader.Location = New Point(20, 14)
        pnlStepHeader.Name = "pnlStepHeader"
        pnlStepHeader.Padding = New Padding(0, 0, 0, 8)
        pnlStepHeader.Size = New Size(1436, 46)
        pnlStepHeader.TabIndex = 0
        pnlStepHeader.WrapContents = False
        '
        ' pnlForm
        '
        pnlForm.AutoScroll = True
        pnlForm.BackColor = Color.White
        pnlForm.Dock = DockStyle.Fill
        pnlForm.Location = New Point(20, 60)
        pnlForm.Name = "pnlForm"
        pnlForm.Size = New Size(1436, 331)
        pnlForm.TabIndex = 1
        '
        ' pnlBottom
        '
        pnlBottom.BackColor = Color.White
        pnlBottom.BorderColor = Color.FromArgb(226, 232, 240)
        pnlBottom.BorderThickness = 1
        pnlBottom.Controls.Add(btnKirim)
        pnlBottom.Controls.Add(btnLanjut)
        pnlBottom.Controls.Add(btnDraft)
        pnlBottom.Controls.Add(btnSebelumnya)
        pnlBottom.Controls.Add(lblProgress)
        pnlBottom.CornerRadius = 12
        pnlBottom.Dock = DockStyle.Fill
        pnlBottom.Location = New Point(0, 531)
        pnlBottom.Margin = New Padding(0)
        pnlBottom.Name = "pnlBottom"
        pnlBottom.ShowShadow = False
        pnlBottom.Size = New Size(1470, 76)
        pnlBottom.TabIndex = 2
        '
        ' lblProgress
        '
        lblProgress.AutoSize = True
        lblProgress.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        lblProgress.ForeColor = Color.FromArgb(30, 41, 59)
        lblProgress.Location = New Point(20, 28)
        lblProgress.Name = "lblProgress"
        lblProgress.Size = New Size(167, 17)
        lblProgress.TabIndex = 0
        lblProgress.Text = "0 dari 27 butir terjawab"
        '
        ' btnSebelumnya
        '
        btnSebelumnya.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnSebelumnya.BackColor = Color.White
        btnSebelumnya.BorderColor = Color.FromArgb(203, 213, 225)
        btnSebelumnya.BorderThickness = 1
        btnSebelumnya.CornerRadius = 8
        btnSebelumnya.FlatStyle = FlatStyle.Flat
        btnSebelumnya.Font = New Font("Segoe UI", 9.25F, FontStyle.Bold)
        btnSebelumnya.ForeColor = Color.FromArgb(51, 65, 85)
        btnSebelumnya.Location = New Point(900, 17)
        btnSebelumnya.Name = "btnSebelumnya"
        btnSebelumnya.ShowShadow = False
        btnSebelumnya.Size = New Size(158, 42)
        btnSebelumnya.TabIndex = 1
        btnSebelumnya.Text = "◀ Sebelumnya"
        btnSebelumnya.UseVisualStyleBackColor = False
        '
        ' btnDraft
        '
        btnDraft.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnDraft.BackColor = Color.FromArgb(232, 241, 250)
        btnDraft.CornerRadius = 8
        btnDraft.FlatStyle = FlatStyle.Flat
        btnDraft.Font = New Font("Segoe UI", 9.25F, FontStyle.Bold)
        btnDraft.ForeColor = Color.FromArgb(0, 70, 132)
        btnDraft.Location = New Point(1070, 17)
        btnDraft.Name = "btnDraft"
        btnDraft.ShowShadow = False
        btnDraft.Size = New Size(164, 42)
        btnDraft.TabIndex = 2
        btnDraft.Text = "Simpan Draft"
        btnDraft.UseVisualStyleBackColor = False
        '
        ' btnLanjut
        '
        btnLanjut.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnLanjut.BackColor = Color.FromArgb(0, 70, 132)
        btnLanjut.CornerRadius = 8
        btnLanjut.FlatStyle = FlatStyle.Flat
        btnLanjut.Font = New Font("Segoe UI", 9.25F, FontStyle.Bold)
        btnLanjut.ForeColor = Color.White
        btnLanjut.Location = New Point(1246, 17)
        btnLanjut.Name = "btnLanjut"
        btnLanjut.ShowShadow = False
        btnLanjut.Size = New Size(204, 42)
        btnLanjut.TabIndex = 3
        btnLanjut.Text = "Lanjut ▶"
        btnLanjut.UseVisualStyleBackColor = False
        '
        ' btnKirim
        '
        btnKirim.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnKirim.BackColor = Color.FromArgb(5, 150, 105)
        btnKirim.CornerRadius = 8
        btnKirim.FlatStyle = FlatStyle.Flat
        btnKirim.Font = New Font("Segoe UI", 9.25F, FontStyle.Bold)
        btnKirim.ForeColor = Color.White
        btnKirim.Location = New Point(1246, 17)
        btnKirim.Name = "btnKirim"
        btnKirim.ShowShadow = False
        btnKirim.Size = New Size(204, 42)
        btnKirim.TabIndex = 4
        btnKirim.Text = "✓ Kirim Evaluasi"
        btnKirim.UseVisualStyleBackColor = False
        '
        ' IsiEdomPage
        '
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        Controls.Add(tblLayout)
        Name = "IsiEdomPage"
        Padding = New Padding(28, 20, 28, 20)
        Size = New Size(1526, 647)
        tblLayout.ResumeLayout(False)
        cardForm.ResumeLayout(False)
        pnlBottom.ResumeLayout(False)
        pnlBottom.PerformLayout()
        pnlTop.ResumeLayout(False)
        pnlTop.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents tblLayout As TableLayoutPanel
    Friend WithEvents cardForm As RoundedPanel
    Friend WithEvents pnlStepHeader As FlowLayoutPanel
    Friend WithEvents pnlForm As Panel
    Friend WithEvents pnlBottom As RoundedPanel
    Friend WithEvents btnKirim As RoundedButton
    Friend WithEvents btnLanjut As RoundedButton
    Friend WithEvents btnDraft As RoundedButton
    Friend WithEvents btnSebelumnya As RoundedButton
    Friend WithEvents lblProgress As Label
    Friend WithEvents pnlTop As RoundedPanel
    Friend WithEvents lblSkala As Label
    Friend WithEvents lblStatus As Label
    Friend WithEvents cbTugas As ComboBox
    Friend WithEvents lblPilih As Label

End Class
