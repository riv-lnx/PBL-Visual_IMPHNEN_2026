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
        cardForm = New RoundedPanel()
        pnlForm = New Panel()
        pnlStepHeader = New FlowLayoutPanel()
        pnlBottom = New Panel()
        btnKirim = New RoundedButton()
        btnLanjut = New RoundedButton()
        btnDraft = New RoundedButton()
        btnSebelumnya = New RoundedButton()
        lblProgress = New Label()
        pnlTop = New Panel()
        lblSkala = New Label()
        lblStatus = New Label()
        cbTugas = New ComboBox()
        lblPilih = New Label()
        cardForm.SuspendLayout()
        pnlBottom.SuspendLayout()
        pnlTop.SuspendLayout()
        SuspendLayout()
        ' 
        ' cardForm
        ' 
        cardForm.BackColor = Color.White
        cardForm.BorderColor = Color.FromArgb(CByte(226), CByte(230), CByte(235))
        cardForm.BorderThickness = 1
        cardForm.Controls.Add(pnlForm)
        cardForm.Controls.Add(pnlStepHeader)
        cardForm.CornerRadius = 12
        cardForm.Dock = DockStyle.Fill
        cardForm.Location = New Point(28, 128)
        cardForm.Name = "cardForm"
        cardForm.Padding = New Padding(16, 12, 8, 12)
        cardForm.Size = New Size(1470, 431)
        cardForm.TabIndex = 0
        ' 
        ' pnlStepHeader
        ' 
        pnlStepHeader.AutoScroll = True
        pnlStepHeader.BackColor = Color.White
        pnlStepHeader.Dock = DockStyle.Top
        pnlStepHeader.Location = New Point(16, 12)
        pnlStepHeader.Name = "pnlStepHeader"
        pnlStepHeader.Padding = New Padding(0, 0, 0, 8)
        pnlStepHeader.Size = New Size(1446, 46)
        pnlStepHeader.TabIndex = 0
        pnlStepHeader.WrapContents = False
        ' 
        ' pnlForm
        ' 
        pnlForm.AutoScroll = True
        pnlForm.BackColor = Color.White
        pnlForm.Dock = DockStyle.Fill
        pnlForm.Location = New Point(16, 58)
        pnlForm.Name = "pnlForm"
        pnlForm.Size = New Size(1446, 361)
        pnlForm.TabIndex = 1
        ' 
        ' pnlBottom
        ' 
        pnlBottom.BackColor = Color.White
        pnlBottom.Controls.Add(btnKirim)
        pnlBottom.Controls.Add(btnLanjut)
        pnlBottom.Controls.Add(btnDraft)
        pnlBottom.Controls.Add(btnSebelumnya)
        pnlBottom.Controls.Add(lblProgress)
        pnlBottom.Dock = DockStyle.Bottom
        pnlBottom.Location = New Point(28, 559)
        pnlBottom.Name = "pnlBottom"
        pnlBottom.Size = New Size(1470, 64)
        pnlBottom.TabIndex = 1
        ' 
        ' btnKirim
        ' 
        btnKirim.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnKirim.BackColor = Color.FromArgb(CByte(0), CByte(70), CByte(132))
        btnKirim.FlatStyle = FlatStyle.Flat
        btnKirim.Font = New Font("Arial", 10F, FontStyle.Bold)
        btnKirim.ForeColor = Color.White
        btnKirim.Location = New Point(1280, 14)
        btnKirim.Name = "btnKirim"
        btnKirim.ShowShadow = False
        btnKirim.Size = New Size(190, 44)
        btnKirim.TabIndex = 3
        btnKirim.Text = "Kirim Evaluasi"
        btnKirim.UseVisualStyleBackColor = False
        ' 
        ' btnLanjut
        ' 
        btnLanjut.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnLanjut.BackColor = Color.FromArgb(CByte(0), CByte(70), CByte(132))
        btnLanjut.FlatStyle = FlatStyle.Flat
        btnLanjut.Font = New Font("Arial", 10F, FontStyle.Bold)
        btnLanjut.ForeColor = Color.White
        btnLanjut.Location = New Point(1280, 14)
        btnLanjut.Name = "btnLanjut"
        btnLanjut.ShowShadow = False
        btnLanjut.Size = New Size(190, 44)
        btnLanjut.TabIndex = 2
        btnLanjut.Text = "Lanjut ▶"
        btnLanjut.UseVisualStyleBackColor = False
        ' 
        ' btnDraft
        ' 
        btnDraft.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnDraft.BackColor = Color.FromArgb(CByte(232), CByte(241), CByte(250))
        btnDraft.FlatStyle = FlatStyle.Flat
        btnDraft.Font = New Font("Arial", 10F, FontStyle.Bold)
        btnDraft.ForeColor = Color.FromArgb(CByte(0), CByte(70), CByte(132))
        btnDraft.Location = New Point(1096, 14)
        btnDraft.Name = "btnDraft"
        btnDraft.ShowShadow = False
        btnDraft.Size = New Size(172, 44)
        btnDraft.TabIndex = 1
        btnDraft.Text = "Simpan Draft"
        btnDraft.UseVisualStyleBackColor = False
        ' 
        ' btnSebelumnya
        ' 
        btnSebelumnya.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnSebelumnya.BackColor = Color.FromArgb(CByte(240), CByte(243), CByte(246))
        btnSebelumnya.FlatStyle = FlatStyle.Flat
        btnSebelumnya.Font = New Font("Arial", 10F, FontStyle.Bold)
        btnSebelumnya.ForeColor = Color.FromArgb(CByte(70), CByte(80), CByte(95))
        btnSebelumnya.Location = New Point(920, 14)
        btnSebelumnya.Name = "btnSebelumnya"
        btnSebelumnya.ShowShadow = False
        btnSebelumnya.Size = New Size(164, 44)
        btnSebelumnya.TabIndex = 0
        btnSebelumnya.Text = "◀ Sebelumnya"
        btnSebelumnya.UseVisualStyleBackColor = False
        ' 
        ' lblProgress
        ' 
        lblProgress.AutoSize = True
        lblProgress.Font = New Font("Arial", 10F, FontStyle.Bold)
        lblProgress.ForeColor = Color.FromArgb(CByte(26), CByte(26), CByte(26))
        lblProgress.Location = New Point(2, 26)
        lblProgress.Name = "lblProgress"
        lblProgress.Size = New Size(167, 16)
        lblProgress.TabIndex = 0
        lblProgress.Text = "0 dari 27 butir terjawab"
        ' 
        ' pnlTop
        ' 
        pnlTop.BackColor = Color.White
        pnlTop.Controls.Add(lblSkala)
        pnlTop.Controls.Add(lblStatus)
        pnlTop.Controls.Add(cbTugas)
        pnlTop.Controls.Add(lblPilih)
        pnlTop.Dock = DockStyle.Top
        pnlTop.Location = New Point(28, 24)
        pnlTop.Name = "pnlTop"
        pnlTop.Size = New Size(1470, 104)
        pnlTop.TabIndex = 2
        ' 
        ' lblSkala
        ' 
        lblSkala.AutoSize = True
        lblSkala.Font = New Font("Arial", 9F)
        lblSkala.ForeColor = Color.FromArgb(CByte(96), CByte(106), CByte(119))
        lblSkala.Location = New Point(2, 72)
        lblSkala.Name = "lblSkala"
        lblSkala.Size = New Size(92, 15)
        lblSkala.TabIndex = 3
        lblSkala.Text = "Skala penilaian"
        ' 
        ' lblStatus
        ' 
        lblStatus.AutoSize = True
        lblStatus.Font = New Font("Arial", 10F, FontStyle.Bold)
        lblStatus.ForeColor = Color.FromArgb(CByte(96), CByte(106), CByte(119))
        lblStatus.Location = New Point(552, 32)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(51, 16)
        lblStatus.TabIndex = 2
        lblStatus.Text = "Status"
        ' 
        ' cbTugas
        ' 
        cbTugas.DropDownStyle = ComboBoxStyle.DropDownList
        cbTugas.Font = New Font("Arial", 10.5F)
        cbTugas.FormattingEnabled = True
        cbTugas.Location = New Point(0, 28)
        cbTugas.Name = "cbTugas"
        cbTugas.Size = New Size(540, 24)
        cbTugas.TabIndex = 1
        ' 
        ' lblPilih
        ' 
        lblPilih.AutoSize = True
        lblPilih.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        lblPilih.ForeColor = Color.FromArgb(CByte(26), CByte(26), CByte(26))
        lblPilih.Location = New Point(2, 4)
        lblPilih.Name = "lblPilih"
        lblPilih.Size = New Size(150, 16)
        lblPilih.TabIndex = 0
        lblPilih.Text = "Dosen yang dievaluasi"
        ' 
        ' IsiEdomPage
        ' 
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        Controls.Add(cardForm)
        Controls.Add(pnlBottom)
        Controls.Add(pnlTop)
        Name = "IsiEdomPage"
        Padding = New Padding(28, 24, 28, 24)
        Size = New Size(1526, 647)
        cardForm.ResumeLayout(False)
        pnlBottom.ResumeLayout(False)
        pnlBottom.PerformLayout()
        pnlTop.ResumeLayout(False)
        pnlTop.PerformLayout()
        ResumeLayout(False)

    End Sub

    Friend WithEvents cardForm As RoundedPanel
    Friend WithEvents pnlStepHeader As FlowLayoutPanel
    Friend WithEvents pnlForm As Panel
    Friend WithEvents pnlBottom As Panel
    Friend WithEvents btnKirim As RoundedButton
    Friend WithEvents btnLanjut As RoundedButton
    Friend WithEvents btnDraft As RoundedButton
    Friend WithEvents btnSebelumnya As RoundedButton
    Friend WithEvents lblProgress As Label
    Friend WithEvents pnlTop As Panel
    Friend WithEvents lblSkala As Label
    Friend WithEvents lblStatus As Label
    Friend WithEvents cbTugas As ComboBox
    Friend WithEvents lblPilih As Label

End Class
