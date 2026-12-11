''' <summary>
''' Dialog modal untuk empat grafik input dan satu grafik output Fuzzy per pengampuan.
''' Digunakan pada Detail Hasil EDOM Admin maupun halaman Hasil EDOM Dosen.
''' </summary>
Public Class FormGrafikFuzzy
    Inherits Form

    Private ReadOnly _data As HasilEdomDosenModel
    Private ReadOnly _isDosenMode As Boolean

    Private pnlHeader As Panel
    Private pnlAccent As Panel
    Private lblTitle As Label
    Private lblSubtitle As Label
    Private btnClose As Button
    Private lineHeader As Panel

    Private pnlBody As Panel
    Private tblCharts As TableLayoutPanel
    Private chartPedagogik As FuzzyChartControl
    Private chartProfesional As FuzzyChartControl
    Private chartKepribadian As FuzzyChartControl
    Private chartSosial As FuzzyChartControl
    Private chartNilaiAkhir As FuzzyChartControl

    Private pnlFooter As Panel
    Private lineFooter As Panel
    Private lblFooterInfo As Label
    Private btnTutup As RoundedButton

    Public Sub New(data As HasilEdomDosenModel, Optional isDosenMode As Boolean = False)
        _data = data
        _isDosenMode = isDosenMode
        InitializeLayout()
        RoundedHelper.ApplyRegion(pnlAccent, 2)
        FormHelper.SetupModernModal(Me, pnlHeader, lblTitle, lblSubtitle)
    End Sub

    Private Sub InitializeLayout()
        SuspendLayout()

        Text = "Grafik Fuzzy Logic EDOM"
        FormBorderStyle = FormBorderStyle.None
        StartPosition = FormStartPosition.CenterParent
        BackColor = Color.FromArgb(245, 247, 250)
        Font = New Font("Segoe UI", 9.0F, FontStyle.Regular)
        Padding = New Padding(1)
        ShowInTaskbar = False
        KeyPreview = True

        ' === HEADER ===
        pnlHeader = New Panel With {
            .Dock = DockStyle.Top,
            .Height = 72,
            .BackColor = Color.White
        }

        pnlAccent = New Panel With {
            .BackColor = AppTheme.Primary,
            .Location = New Point(22, 16),
            .Size = New Size(4, 40)
        }

        lblTitle = New Label With {
            .AutoSize = False,
            .AutoEllipsis = True,
            .Font = New Font("Segoe UI", 13.5F, FontStyle.Bold),
            .ForeColor = AppTheme.Dark,
            .Location = New Point(36, 12),
            .Size = New Size(1120, 26),
            .Text = "Grafik Fuzzy Logic Mamdani per Kompetensi"
        }

        lblSubtitle = New Label With {
            .AutoSize = False,
            .AutoEllipsis = True,
            .Font = New Font("Segoe UI", 8.75F, FontStyle.Regular),
            .ForeColor = AppTheme.TextSecondary,
            .Location = New Point(37, 40),
            .Size = New Size(1120, 20),
            .Text = "-"
        }

        btnClose = New Button With {
            .Anchor = AnchorStyles.Top Or AnchorStyles.Right,
            .BackColor = Color.White,
            .Cursor = Cursors.Hand,
            .FlatStyle = FlatStyle.Flat,
            .Font = New Font("Segoe UI", 12.0F, FontStyle.Regular),
            .ForeColor = Color.FromArgb(148, 163, 184),
            .Size = New Size(36, 36),
            .Location = New Point(1180, 18),
            .Text = "✕",
            .TabStop = False
        }
        btnClose.FlatAppearance.BorderSize = 0
        btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(254, 226, 226)
        AddHandler btnClose.Click, Sub() Close()

        lineHeader = New Panel With {
            .Dock = DockStyle.Bottom,
            .Height = 1,
            .BackColor = Color.FromArgb(226, 232, 240)
        }

        pnlHeader.Controls.AddRange(New Control() {pnlAccent, lblTitle, lblSubtitle, btnClose, lineHeader})

        ' === FOOTER ===
        pnlFooter = New Panel With {
            .Dock = DockStyle.Bottom,
            .Height = 60,
            .BackColor = Color.White
        }

        lineFooter = New Panel With {
            .Dock = DockStyle.Top,
            .Height = 1,
            .BackColor = Color.FromArgb(226, 232, 240)
        }

        lblFooterInfo = New Label With {
            .AutoSize = True,
            .Font = New Font("Segoe UI", 8.25F, FontStyle.Regular),
            .ForeColor = AppTheme.TextSecondary,
            .Location = New Point(22, 22),
            .Text = "Kurva fungsi keanggotaan skala 20-100; hasil output dan aktivasi berasal dari Python."
        }

        btnTutup = New RoundedButton With {
            .Anchor = AnchorStyles.Top Or AnchorStyles.Right,
            .BackColor = AppTheme.Primary,
            .ForeColor = Color.White,
            .CornerRadius = 8,
            .ShowShadow = False,
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold),
            .Size = New Size(106, 36),
            .Location = New Point(1110, 12),
            .Text = "Tutup"
        }
        AddHandler btnTutup.Click, Sub() Close()

        pnlFooter.Controls.AddRange(New Control() {lineFooter, lblFooterInfo, btnTutup})

        ' === BODY (Scrollable grid 2x2 kompetensi + 1 full-width Nilai Akhir) ===
        pnlBody = New Panel With {
            .Dock = DockStyle.Fill,
            .BackColor = Color.FromArgb(245, 247, 250),
            .AutoScroll = True,
            .Padding = New Padding(20, 16, 20, 16)
        }

        tblCharts = New TableLayoutPanel With {
            .Dock = DockStyle.Top,
            .AutoSize = True,
            .AutoSizeMode = AutoSizeMode.GrowAndShrink,
            .ColumnCount = 2,
            .RowCount = 3,
            .BackColor = Color.Transparent,
            .Margin = Padding.Empty,
            .Padding = Padding.Empty
        }
        tblCharts.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        tblCharts.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        tblCharts.RowStyles.Add(New RowStyle(SizeType.Absolute, 238.0F))
        tblCharts.RowStyles.Add(New RowStyle(SizeType.Absolute, 238.0F))
        tblCharts.RowStyles.Add(New RowStyle(SizeType.Absolute, 254.0F))

        chartPedagogik = New FuzzyChartControl With {.Dock = DockStyle.Fill, .Margin = New Padding(0, 0, 8, 12)}
        chartProfesional = New FuzzyChartControl With {.Dock = DockStyle.Fill, .Margin = New Padding(8, 0, 0, 12)}
        chartKepribadian = New FuzzyChartControl With {.Dock = DockStyle.Fill, .Margin = New Padding(0, 0, 8, 12)}
        chartSosial = New FuzzyChartControl With {.Dock = DockStyle.Fill, .Margin = New Padding(8, 0, 0, 12)}
        chartNilaiAkhir = New FuzzyChartControl With {.Dock = DockStyle.Fill, .Margin = New Padding(0, 0, 0, 4)}

        tblCharts.Controls.Add(chartPedagogik, 0, 0)
        tblCharts.Controls.Add(chartProfesional, 1, 0)
        tblCharts.Controls.Add(chartKepribadian, 0, 1)
        tblCharts.Controls.Add(chartSosial, 1, 1)
        tblCharts.Controls.Add(chartNilaiAkhir, 0, 2)
        tblCharts.SetColumnSpan(chartNilaiAkhir, 2)

        pnlBody.Controls.Add(tblCharts)

        ' Urutan penambahan Dock: Fill dulu, lalu Top/Bottom
        Controls.Add(pnlBody)
        Controls.Add(pnlFooter)
        Controls.Add(pnlHeader)

        Size = New Size(1240, 820)
        ResumeLayout(True)
    End Sub

    Protected Overrides Sub OnLoad(e As EventArgs)
        MyBase.OnLoad(e)

        If _data Is Nothing Then
            FormHelper.ShowWarning("Data hasil EDOM tidak ditemukan.", "Peringatan")
            Close()
            Return
        End If

        Dim screenArea = Screen.FromControl(Me).WorkingArea
        Dim targetW = Math.Min(screenArea.Width - 24, Math.Min(1280, Math.Max(780, CInt(screenArea.Width * 0.88))))
        Dim targetH = Math.Min(screenArea.Height - 24, Math.Min(885, Math.Max(560, CInt(screenArea.Height * 0.90))))
        Size = New Size(targetW, targetH)
        LayoutHeaderFooter()
        CenterToScreen()

        BindDataAsync()
    End Sub

    Protected Overrides Sub OnResize(e As EventArgs)
        MyBase.OnResize(e)
        LayoutHeaderFooter()
    End Sub

    Private Sub LayoutHeaderFooter()
        FormHelper.LayoutModalHeader(pnlHeader, pnlAccent, lblTitle, lblSubtitle, btnClose)
        If tblCharts IsNot Nothing AndAlso tblCharts.RowStyles.Count >= 3 Then
            tblCharts.RowStyles(0).Height = CSng(RoundedHelper.Px(Me, 238))
            tblCharts.RowStyles(1).Height = CSng(RoundedHelper.Px(Me, 238))
            tblCharts.RowStyles(2).Height = CSng(RoundedHelper.Px(Me, 254))
        End If
        If pnlFooter IsNot Nothing AndAlso btnTutup IsNot Nothing Then
            Dim fH As Integer = Math.Max(RoundedHelper.Px(Me, 56), btnTutup.Height + RoundedHelper.Px(Me, 20))
            If pnlFooter.Height <> fH Then pnlFooter.Height = fH
            btnTutup.Location = New Point(pnlFooter.ClientSize.Width - btnTutup.Width - RoundedHelper.Px(Me, 20), (pnlFooter.ClientSize.Height - btnTutup.Height) \ 2)
            If lblFooterInfo IsNot Nothing Then
                lblFooterInfo.Location = New Point(RoundedHelper.Px(Me, 20), (pnlFooter.ClientSize.Height - lblFooterInfo.Height) \ 2)
            End If
        End If
    End Sub

    Private Async Sub BindDataAsync()
        Dim mkTitle As String = If(String.IsNullOrWhiteSpace(_data.MataKuliah), "Mata Kuliah", _data.MataKuliah)
        Dim kelasTitle As String = If(String.IsNullOrWhiteSpace(_data.Kelas), "-", _data.Kelas)
        Dim dosenTitle As String = If(String.IsNullOrWhiteSpace(_data.NamaDosen), "", "  •  Dosen: " & _data.NamaDosen)
        Dim respTitle As String = If(_data.JumlahPeserta > 0,
                                     String.Format("{0} / {1} Responden", _data.JumlahResponden, _data.JumlahPeserta),
                                     String.Format("{0} Responden", _data.JumlahResponden))

        Text = "Grafik Fuzzy EDOM - " & mkTitle & " (" & kelasTitle & ")"
        lblTitle.Text = "Grafik Fuzzy Logic: " & mkTitle & " — Kelas " & kelasTitle
        lblSubtitle.Text = respTitle & dosenTitle &
                           If(_data.IsDikonfirmasi, "  •  Status: Dipublikasi", "  •  Status: Belum Dipublikasi")

        If _isDosenMode AndAlso Not _data.IsDikonfirmasi Then
            chartPedagogik.SetInputGraph("Pedagogik", "", "pedagogik")
            chartProfesional.SetInputGraph("Profesional", "", "profesional")
            chartKepribadian.SetInputGraph("Kepribadian", "", "kepribadian")
            chartSosial.SetInputGraph("Sosial", "", "sosial")
            chartNilaiAkhir.SetOutputGraph("", Nothing)
            lblFooterInfo.Text = "Hasil evaluasi belum dipublikasi untuk dosen."
            Return
        End If

        Dim avgTampil As Double? = If(_data.NilaiRataRata.HasValue, _data.NilaiRataRata, CType(_data.SkorRataRata, Double?))
        chartPedagogik.SetInputGraph("Pedagogik", _data.DetailFuzzyJson, "pedagogik")
        chartProfesional.SetInputGraph("Profesional", _data.DetailFuzzyJson, "profesional")
        chartKepribadian.SetInputGraph("Kepribadian", _data.DetailFuzzyJson, "kepribadian")
        chartSosial.SetInputGraph("Sosial", _data.DetailFuzzyJson, "sosial")
        chartNilaiAkhir.SetOutputGraph(_data.DetailFuzzyJson, avgTampil)

        If chartPedagogik.HasDataError OrElse
           chartProfesional.HasDataError OrElse
           chartKepribadian.HasDataError OrElse
           chartSosial.HasDataError OrElse
           chartNilaiAkhir.HasDataError Then
            If Not (_data.SkorPedagogikTampil.HasValue AndAlso
                    _data.SkorProfesionalTampil.HasValue AndAlso
                    _data.SkorKepribadianTampil.HasValue AndAlso
                    _data.SkorSosialTampil.HasValue) Then Return

            lblFooterInfo.Text = "Menghitung ulang data grafik Fuzzy dari rata-rata kompetensi..."
            Cursor = Cursors.WaitCursor
            Dim result = Await FuzzyEngine.HitungFuzzyAsync(
                _data.SkorPedagogikTampil.Value,
                _data.SkorProfesionalTampil.Value,
                _data.SkorKepribadianTampil.Value,
                _data.SkorSosialTampil.Value,
                _data.PengampuanId)
            If IsDisposed Then Return
            Cursor = Cursors.Default

            If Not result.Success Then
                lblFooterInfo.Text = "Data grafik tidak valid dan perhitungan ulang gagal: " & result.ErrorMessage
                Return
            End If

            _data.DetailFuzzyJson = result.DetailFuzzyJson
            lblFooterInfo.Text = "Detail grafik sebelumnya kosong/rusak; grafik dihitung ulang sementara dari rata-rata kompetensi."
            chartPedagogik.SetInputGraph("Pedagogik", _data.DetailFuzzyJson, "pedagogik")
            chartProfesional.SetInputGraph("Profesional", _data.DetailFuzzyJson, "profesional")
            chartKepribadian.SetInputGraph("Kepribadian", _data.DetailFuzzyJson, "kepribadian")
            chartSosial.SetInputGraph("Sosial", _data.DetailFuzzyJson, "sosial")
            chartNilaiAkhir.SetOutputGraph(_data.DetailFuzzyJson, avgTampil)
        End If
    End Sub

End Class
