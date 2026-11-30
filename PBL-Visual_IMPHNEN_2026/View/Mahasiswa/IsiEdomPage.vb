''' <summary>
''' Form pengisian EDOM mahasiswa per Kompetensi (Pedagogik, Profesional, Kepribadian, Sosial).
''' Fitur:
'''   - Pengisian terbagi rapi per Kompetensi (multi-step / wizard).
'''   - Tab/Pill navigasi di bagian atas menunjukkan status terjawab per kompetensi (✓ jika selesai).
'''   - Tombol Sebelumnya, Simpan Draft, dan Lanjut per kompetensi.
'''   - Kolom saran/kritik dan tombol Kirim Evaluasi berada pada kompetensi terakhir.
'''   - Validasi kelengkapan butir saat hendak melanjutkan ke kompetensi berikutnya.
''' </summary>
Public Class IsiEdomPage

    Private _tugas As New List(Of TugasEvaluasiModel)
    Private _instrumen As New List(Of KompetensiEdomDetailModel)
    Private _current As TugasEvaluasiModel
    Private _pilihan As New Dictionary(Of Long, Integer)          ' butirId -> nilai yang dipilih di layar
    Private ReadOnly _rowByButir As New Dictionary(Of Long, Control)
    Private ReadOnly _stepButtons As New List(Of Button)
    Private _currentKompIndex As Integer = 0
    Private _txtKomentar As TextBox
    Private _pendingId As Long = 0
    Private _total As Integer = 0
    Private _locked As Boolean = False
    Private _loading As Boolean = False                            ' True = jangan tanggapi event saat form sedang dibangun

    Public Sub New()
        InitializeComponent()
    End Sub

#Region "Siklus halaman"

    Public Overrides ReadOnly Property PageTitle As String
        Get
            Return "Isi EDOM"
        End Get
    End Property

    Public Overrides ReadOnly Property PageSubtitle As String
        Get
            Return "Nilai setiap dosen yang mengajar Anda pada semester ini per kompetensi"
        End Get
    End Property

    Public Overrides Sub SetParameter(parameter As Object)
        If parameter IsNot Nothing Then _pendingId = CLng(parameter)
    End Sub

    Public Overrides Sub OnPageShown()
        _instrumen = IsiEdomController.GetInstrumen()
        _total = IsiEdomController.TotalButir()
        _tugas = IsiEdomController.GetTugas()
        lblSkala.Text = BuatTeksSkala()

        ' Isi ComboBox, lalu pilih dosen yang diminta (atau yang pertama belum selesai)
        _loading = True
        cbTugas.Items.Clear()
        For Each t As TugasEvaluasiModel In _tugas
            cbTugas.Items.Add(t)
        Next

        Dim idx As Integer = -1
        If _pendingId > 0 Then idx = _tugas.FindIndex(Function(t) t.PengampuanId = _pendingId)
        If idx < 0 Then idx = _tugas.FindIndex(Function(t) t.Status <> "selesai")
        If idx < 0 AndAlso _tugas.Count > 0 Then idx = 0

        cbTugas.Enabled = _tugas.Count > 0
        cbTugas.SelectedIndex = idx
        _loading = False

        _current = Nothing
        If idx >= 0 Then
            TampilkanForm(_tugas(idx))
        Else
            TampilkanKosong()
        End If
    End Sub

    Public Overrides Sub OnPageLeaving()
        SimpanOtomatis()
    End Sub

#End Region

#Region "Membangun Form Per Kompetensi"

    Private Sub TampilkanForm(t As TugasEvaluasiModel)
        _loading = True
        _current = t
        _locked = (t.Status = "selesai")
        _pilihan = IsiEdomController.GetJawaban(t.PengampuanId)

        ' Temukan kompetensi pertama yang belum selesai diisi (jika ada)
        _currentKompIndex = 0
        If Not _locked Then
            For i As Integer = 0 To _instrumen.Count - 1
                Dim k = _instrumen(i)
                If HitungTerjawabKompetensi(k) < k.Butir.Count Then
                    _currentKompIndex = i
                    Exit For
                End If
            Next
        End If

        BangunStepHeader()
        TampilkanKompetensi(_currentKompIndex)
        _loading = False
    End Sub

    Private Sub BangunStepHeader()
        pnlStepHeader.SuspendLayout()
        pnlStepHeader.Controls.Clear()
        _stepButtons.Clear()

        For i As Integer = 0 To _instrumen.Count - 1
            Dim stepIdx As Integer = i
            Dim k As KompetensiEdomDetailModel = _instrumen(i)

            Dim btn As New Button With {
                .Height = Dp(34),
                .FlatStyle = FlatStyle.Flat,
                .Font = New Font("Segoe UI", 8.5F, FontStyle.Regular),
                .Cursor = Cursors.Hand,
                .Margin = New Padding(0, 2, Dp(8), 2),
                .Tag = stepIdx,
                .UseVisualStyleBackColor = False
            }
            btn.FlatAppearance.BorderSize = 1

            AddHandler btn.Click, Sub(s, ev)
                                      If _currentKompIndex <> stepIdx Then
                                          ' Pengisian harus berurut: boleh kembali ke langkah sebelumnya,
                                          ' tetapi tidak boleh melompati kompetensi yang belum selesai diisi.
                                          If Not _locked AndAlso stepIdx > _currentKompIndex Then
                                              For prevIdx As Integer = 0 To stepIdx - 1
                                                  Dim prevK = _instrumen(prevIdx)
                                                  Dim kurang = prevK.Butir.Where(Function(b) Not _pilihan.ContainsKey(b.Id)).ToList()
                                                  If kurang.Count > 0 Then
                                                      FormHelper.ShowWarning("Pengisian EDOM dilakukan secara berurutan." & vbCrLf &
                                                                             "Selesaikan seluruh butir pada " & prevK.Nama & " terlebih dahulu (mulai nomor " & kurang(0).Nomor & ").", "Urutan Kompetensi")
                                                      If _currentKompIndex <> prevIdx Then TampilkanKompetensi(prevIdx)
                                                      Dim rowMiss As Control = Nothing
                                                      If _rowByButir.TryGetValue(kurang(0).Id, rowMiss) Then pnlForm.ScrollControlIntoView(rowMiss)
                                                      Return
                                                  End If
                                              Next
                                          End If
                                          If Not _locked Then SimpanSementara()
                                          TampilkanKompetensi(stepIdx)
                                      End If
                                  End Sub

            _stepButtons.Add(btn)
            pnlStepHeader.Controls.Add(btn)
        Next

        PerbaruiTampilanStepHeader()
        pnlStepHeader.ResumeLayout()
    End Sub

    Private Sub PerbaruiTampilanStepHeader()
        For i As Integer = 0 To _stepButtons.Count - 1
            If i >= _instrumen.Count Then Exit For
            Dim btn As Button = _stepButtons(i)
            Dim k As KompetensiEdomDetailModel = _instrumen(i)
            Dim terjawab As Integer = HitungTerjawabKompetensi(k)
            Dim selesai As Boolean = (terjawab >= k.Butir.Count AndAlso k.Butir.Count > 0)
            Dim judulKomp As String = k.Nama.Replace("Kompetensi ", "")
            Dim infoTeks As String = (i + 1) & ". " & judulKomp & " (" & terjawab & "/" & k.Butir.Count & ")"

            If i = _currentKompIndex Then
                btn.Text = "▶ " & infoTeks
                btn.BackColor = AppTheme.Primary
                btn.ForeColor = Color.White
                btn.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
                btn.FlatAppearance.BorderColor = AppTheme.Primary
            ElseIf selesai Then
                btn.Text = "✓ " & infoTeks
                btn.BackColor = Color.FromArgb(232, 245, 233)
                btn.ForeColor = Color.FromArgb(46, 125, 50)
                btn.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
                btn.FlatAppearance.BorderColor = Color.FromArgb(165, 214, 167)
            Else
                btn.Text = infoTeks
                btn.BackColor = Color.FromArgb(243, 244, 246)
                btn.ForeColor = Color.FromArgb(75, 85, 99)
                btn.Font = New Font("Segoe UI", 8.5F, FontStyle.Regular)
                btn.FlatAppearance.BorderColor = Color.FromArgb(229, 231, 235)
            End If

            Dim textSize = TextRenderer.MeasureText(btn.Text, btn.Font)
            btn.Width = textSize.Width + Dp(20)
        Next
    End Sub

    Private Function HitungTerjawabKompetensi(k As KompetensiEdomDetailModel) As Integer
        Dim count As Integer = 0
        For Each b In k.Butir
            If _pilihan.ContainsKey(b.Id) Then count += 1
        Next
        Return count
    End Function

    Private Sub TampilkanKompetensi(kompIdx As Integer)
        If _instrumen.Count = 0 Then
            TampilkanKosong()
            Return
        End If

        _loading = True
        _currentKompIndex = Math.Max(0, Math.Min(_instrumen.Count - 1, kompIdx))
        Dim k As KompetensiEdomDetailModel = _instrumen(_currentKompIndex)
        _rowByButir.Clear()

        Dim komentarTeks As String = KomentarSaatIni()
        pnlForm.SuspendLayout()
        KosongkanForm()

        Dim items As New List(Of Control)
        items.Add(BuatInfoAnonim())
        items.Add(BuatSpacer(10))
        items.Add(BuatHeaderKompetensi(k))

        For Each b As ButirEdomDetailModel In k.Butir
            items.Add(BuatBarisButir(b))
        Next

        ' Jika berada di kompetensi terakhir, sertakan kolom kritik & saran
        If _currentKompIndex = _instrumen.Count - 1 Then
            items.Add(BuatSpacer(14))
            Dim teks As String = If(Not String.IsNullOrEmpty(komentarTeks), komentarTeks, IsiEdomController.GetKomentar(_current.PengampuanId))
            items.Add(BuatBlokKomentar(teks))
        End If

        TumpukDariAtas(pnlForm, items)
        pnlForm.ResumeLayout()
        pnlForm.AutoScrollPosition = New Point(0, 0)

        _loading = False
        PerbaruiTampilanStepHeader()
        PerbaruiStatus()
    End Sub

    Private Sub TampilkanKosong()
        pnlForm.SuspendLayout()
        KosongkanForm()
        _txtKomentar = Nothing

        Dim lbl As New Label With {
            .Text = "Belum ada dosen yang perlu dievaluasi." & vbCrLf &
                    "Pengisian EDOM belum dibuka atau kelas Anda belum memiliki pengampuan.",
            .Dock = DockStyle.Top,
            .Height = Dp(80),
            .ForeColor = AppTheme.TextSecondary,
            .TextAlign = ContentAlignment.MiddleLeft
        }
        pnlForm.Controls.Add(lbl)
        pnlForm.ResumeLayout()

        pnlStepHeader.Controls.Clear()
        lblStatus.Text = ""
        lblProgress.Text = ""
        btnSebelumnya.Visible = False
        btnLanjut.Visible = False
        btnKirim.Visible = False
    End Sub

    Private Sub KosongkanForm()
        For i As Integer = pnlForm.Controls.Count - 1 To 0 Step -1
            Dim c As Control = pnlForm.Controls(i)
            pnlForm.Controls.RemoveAt(i)
            c.Dispose()
        Next
        _txtKomentar = Nothing
    End Sub

    Private Sub TumpukDariAtas(host As Control, urutanTampil As List(Of Control))
        For i As Integer = urutanTampil.Count - 1 To 0 Step -1
            host.Controls.Add(urutanTampil(i))
        Next
    End Sub

    Private Function BuatSpacer(tinggi As Integer) As Control
        Return New Panel With {.Height = Dp(tinggi), .Dock = DockStyle.Top, .BackColor = AppTheme.Surface}
    End Function

    Private Function BuatInfoAnonim() As Control
        Return New Label With {
            .Text = "🔒 Jawaban Anda bersifat anonim. Dosen hanya melihat rekapitulasi penilaian gabungan seluruh mahasiswa.",
            .Dock = DockStyle.Top,
            .Height = Dp(36),
            .BackColor = AppTheme.SurfaceMuted,
            .ForeColor = AppTheme.TextSecondary,
            .TextAlign = ContentAlignment.MiddleLeft,
            .Padding = New Padding(Dp(12), 0, 0, 0)
        }
    End Function

    Private Function BuatHeaderKompetensi(k As KompetensiEdomDetailModel) As Control
        Dim pnl As New Panel With {.Height = Dp(44), .Dock = DockStyle.Top, .BackColor = AppTheme.Secondary}
        Dim lblTitle As New Label With {
            .Text = "Langkah " & (_currentKompIndex + 1) & " dari " & _instrumen.Count & ":  " & k.Kode & ". " & k.Nama & " (" & k.Butir.Count & " butir)",
            .Dock = DockStyle.Fill,
            .ForeColor = AppTheme.Primary,
            .Font = New Font(Font.FontFamily, 9.75F, FontStyle.Bold),
            .TextAlign = ContentAlignment.MiddleLeft,
            .Padding = New Padding(Dp(12), 0, 0, 0)
        }
        pnl.Controls.Add(lblTitle)
        Return pnl
    End Function

    Private Function BuatBarisButir(b As ButirEdomDetailModel) As Control
        Dim tinggiBaris As Integer = Dp(68)
        Dim tinggiTombol As Integer = Dp(36)
        Dim lebarLabelKiri As Integer = Dp(92)
        Dim lebarLabelKanan As Integer = Dp(80)
        Dim lebarTombol As Integer = Dp(40)
        Dim jarakTombol As Integer = Dp(44)
        Dim padAntar As Integer = Dp(8)
        Dim startBtnX As Integer = lebarLabelKiri + padAntar
        Dim totalBtnW As Integer = (4 * jarakTombol) + lebarTombol
        Dim totalOpsiW As Integer = startBtnX + totalBtnW + padAntar + lebarLabelKanan + Dp(8)

        Dim nilaiLama As Integer = 0
        _pilihan.TryGetValue(b.Id, nilaiLama)

        Dim row As New Panel With {
            .Height = tinggiBaris,
            .Dock = DockStyle.Top,
            .BackColor = If(nilaiLama > 0, Color.FromArgb(246, 250, 254), AppTheme.Surface)
        }
        Dim garis As New Panel With {.Height = 1, .Dock = DockStyle.Bottom, .BackColor = AppTheme.Border}
        Dim opsi As New Panel With {.Width = totalOpsiW, .Dock = DockStyle.Right, .BackColor = Color.Transparent}
        Dim lbl As New Label With {
            .Text = b.Nomor & ".  " & b.Pertanyaan,
            .Dock = DockStyle.Fill,
            .TextAlign = ContentAlignment.MiddleLeft,
            .ForeColor = AppTheme.TextDark,
            .Padding = New Padding(Dp(12), 0, Dp(8), 0),
            .Font = New Font(Font.FontFamily, 9.25F, FontStyle.Regular),
            .UseMnemonic = False
        }

        ' Label rentang ujung kiri (1 = Sangat Kurang)
        Dim lblKiri As New Label With {
            .Text = "Sangat Kurang",
            .AutoSize = False,
            .Size = New Size(lebarLabelKiri, tinggiBaris - 2),
            .Location = New Point(0, 0),
            .TextAlign = ContentAlignment.MiddleRight,
            .ForeColor = AppTheme.TextSecondary,
            .Font = New Font("Segoe UI", 8.25F, FontStyle.Regular),
            .BackColor = Color.Transparent,
            .UseMnemonic = False
        }
        opsi.Controls.Add(lblKiri)

        For v As Integer = 1 To 5
            Dim rb As New RadioButton With {
                .Appearance = Appearance.Button,
                .FlatStyle = FlatStyle.Flat,
                .UseVisualStyleBackColor = False,
                .Text = v.ToString(),
                .TextAlign = ContentAlignment.MiddleCenter,
                .BackColor = AppTheme.Surface,
                .ForeColor = AppTheme.TextDark,
                .Size = New Size(lebarTombol, tinggiTombol),
                .Location = New Point(startBtnX + (v - 1) * jarakTombol, (tinggiBaris - tinggiTombol) \ 2),
                .Tag = b.Id,
                .AutoCheck = Not _locked,
                .Cursor = If(_locked, Cursors.Default, Cursors.Hand),
                .Font = New Font(Font.FontFamily, 9.5F, FontStyle.Bold)
            }
            rb.FlatAppearance.BorderColor = AppTheme.Border
            rb.FlatAppearance.CheckedBackColor = AppTheme.Primary
            rb.FlatAppearance.MouseOverBackColor = AppTheme.SurfaceHover
            AddHandler rb.CheckedChanged, AddressOf Radio_CheckedChanged
            opsi.Controls.Add(rb)

            If nilaiLama = v Then
                rb.Checked = True
                rb.ForeColor = Color.White
            End If
        Next

        ' Label rentang ujung kanan (5 = Sangat Baik)
        Dim lblKanan As New Label With {
            .Text = "Sangat Baik",
            .AutoSize = False,
            .Size = New Size(lebarLabelKanan, tinggiBaris - 2),
            .Location = New Point(startBtnX + totalBtnW + padAntar, 0),
            .TextAlign = ContentAlignment.MiddleLeft,
            .ForeColor = AppTheme.TextSecondary,
            .Font = New Font("Segoe UI", 8.25F, FontStyle.Regular),
            .BackColor = Color.Transparent,
            .UseMnemonic = False
        }
        opsi.Controls.Add(lblKanan)

        row.Controls.Add(lbl)
        row.Controls.Add(opsi)
        row.Controls.Add(garis)
        _rowByButir(b.Id) = row
        Return row
    End Function

    Private Function BuatBlokKomentar(teks As String) As Control
        Dim blok As New Panel With {.Height = Dp(170), .Dock = DockStyle.Top, .BackColor = AppTheme.Surface}
        Dim lbl As New Label With {
            .Text = "Saran / kritik konstruktif untuk dosen (opsional)",
            .Dock = DockStyle.Top,
            .Height = Dp(28),
            .Font = New Font(Font, FontStyle.Bold),
            .ForeColor = AppTheme.TextDark,
            .TextAlign = ContentAlignment.MiddleLeft
        }
        _txtKomentar = New TextBox With {
            .Multiline = True,
            .Dock = DockStyle.Fill,
            .ScrollBars = ScrollBars.Vertical,
            .BorderStyle = BorderStyle.FixedSingle,
            .Text = teks,
            .ReadOnly = _locked
        }
        blok.Controls.Add(_txtKomentar)
        blok.Controls.Add(lbl)
        Return blok
    End Function

    Private Function BuatTeksSkala() As String
        Dim label As String() = IsiEdomController.GetSkala()
        Dim bagian As New List(Of String)
        For i As Integer = 0 To label.Length - 1
            bagian.Add("[" & (i + 1) & "] " & label(i))
        Next
        Return "Keterangan Skala Nilai:   " & String.Join("   •   ", bagian)
    End Function

#End Region

#Region "Event & Navigasi Antar Kompetensi"

    Private Sub Radio_CheckedChanged(sender As Object, e As EventArgs)
        Dim rb As RadioButton = DirectCast(sender, RadioButton)
        rb.ForeColor = If(rb.Checked, Color.White, AppTheme.TextDark)

        If _loading OrElse Not rb.Checked Then Return
        Dim butirId = CLng(rb.Tag)
        _pilihan(butirId) = CInt(rb.Text)

        ' Berikan sorotan lembut pada baris saat telah dijawab
        Dim rowCtrl As Control = Nothing
        If _rowByButir.TryGetValue(butirId, rowCtrl) Then
            rowCtrl.BackColor = Color.FromArgb(246, 250, 254)
        End If

        ' Simpan jawaban sementara secara senyap agar aman bila terjadi lag/kendala jaringan
        SimpanSementara()

        PerbaruiTampilanStepHeader()
        PerbaruiStatus()
    End Sub

    Private Sub cbTugas_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbTugas.SelectedIndexChanged
        If _loading Then Return

        SimpanSementara()
        Dim t As TugasEvaluasiModel = TryCast(cbTugas.SelectedItem, TugasEvaluasiModel)
        If t IsNot Nothing Then TampilkanForm(t)
    End Sub

    Private Sub btnSebelumnya_Click(sender As Object, e As EventArgs) Handles btnSebelumnya.Click
        If _currentKompIndex > 0 Then
            If Not _locked Then SimpanSementara()
            TampilkanKompetensi(_currentKompIndex - 1)
        End If
    End Sub

    Private Sub btnLanjut_Click(sender As Object, e As EventArgs) Handles btnLanjut.Click
        If _current Is Nothing Then Return

        ' Cek apakah seluruh butir pada kompetensi saat ini sudah dijawab
        Dim k = _instrumen(_currentKompIndex)
        Dim belumJawab = k.Butir.Where(Function(b) Not _pilihan.ContainsKey(b.Id)).ToList()

        If belumJawab.Count > 0 AndAlso Not _locked Then
            FormHelper.ShowWarning("Masih ada " & belumJawab.Count & " butir pada " & k.Nama & " yang belum dijawab." & vbCrLf & vbCrLf &
                                   "Silakan lengkapi butir penilaian mulai dari nomor " & belumJawab(0).Nomor & " sebelum lanjut ke kompetensi berikutnya.", "Kompetensi Belum Lengkap")
            Dim row As Control = Nothing
            If _rowByButir.TryGetValue(belumJawab(0).Id, row) Then pnlForm.ScrollControlIntoView(row)
            Return
        End If

        If Not _locked Then SimpanSementara()

        If _currentKompIndex < _instrumen.Count - 1 Then
            TampilkanKompetensi(_currentKompIndex + 1)
        End If
    End Sub

    Private Async Sub btnKirim_Click(sender As Object, e As EventArgs) Handles btnKirim.Click
        If _current Is Nothing OrElse _locked Then Return

        ' Periksa apakah seluruh butir di semua kompetensi sudah terisi
        If _pilihan.Count < _total Then
            Dim kosong As ButirEdomDetailModel = CariButirKosong()
            Dim noKosong As Integer = If(kosong IsNot Nothing, kosong.Nomor, 1)

            ' Arahkan otomatis ke tab kompetensi tempat butir kosong berada
            If kosong IsNot Nothing Then
                For i As Integer = 0 To _instrumen.Count - 1
                    If _instrumen(i).Butir.Any(Function(b) b.Id = kosong.Id) Then
                        TampilkanKompetensi(i)
                        Exit For
                    End If
                Next
            End If

            FormHelper.ShowWarning("Masih ada " & (_total - _pilihan.Count) & " butir yang belum dijawab (mulai dari nomor " &
                                   noKosong & ")." & vbCrLf &
                                   "Semua kompetensi wajib dijawab lengkap sebelum evaluasi dikirim.", "Belum Lengkap")
            If kosong IsNot Nothing Then
                Dim row As Control = Nothing
                If _rowByButir.TryGetValue(kosong.Id, row) Then pnlForm.ScrollControlIntoView(row)
            End If
            Return
        End If

        Dim namaDosenTarget As String = _current.NamaDosen
        If Not FormHelper.Confirm("Kirim evaluasi untuk " & namaDosenTarget & "?" & vbCrLf & vbCrLf &
                                  "Setelah dikirim, jawaban akan tersimpan permanen dan dihitung otomatis.", "Kirim Evaluasi") Then Return

        Dim targetPengampuanId As Long = _current.PengampuanId
        Dim snapshotPilihan As New Dictionary(Of Long, Integer)(_pilihan)
        Dim komentarText As String = KomentarSaatIni()

        btnKirim.Enabled = False
        btnSebelumnya.Enabled = False
        cbTugas.Enabled = False
        btnKirim.Text = "Mengirim..."
        Cursor = Cursors.WaitCursor

        Dim pesan As String = ""
        Try
            pesan = Await IsiEdomController.KirimAsync(targetPengampuanId, snapshotPilihan, komentarText)
        Finally
            Cursor = Cursors.Default
            btnKirim.Text = "✓ Kirim Evaluasi"
            btnKirim.Enabled = True
            cbTugas.Enabled = True
        End Try

        If pesan <> "" Then
            PerbaruiStatus()
            FormHelper.ShowWarning(pesan, "Gagal Mengirim")
            Return
        End If

        ' Langsung kembali ke halaman pengisian EDOM untuk memilih dosen lainnya
        _pendingId = 0
        FormHelper.ShowInfo("Evaluasi untuk " & namaDosenTarget & " berhasil dikirim! Terima kasih atas partisipasi Anda.", "Berhasil Dikirim")

        ' Segarkan daftar tugas & arahkan ke dosen berikutnya yang belum dievaluasi
        OnPageShown()
        If cbTugas.Enabled Then
            cbTugas.Focus()
        End If
    End Sub

#End Region

#Region "Bantuan"

    Private Sub SimpanSementara()
        If _current IsNot Nothing AndAlso Not _locked AndAlso _pilihan.Count > 0 Then
            Try
                IsiEdomController.SimpanDraft(_current.PengampuanId, _pilihan, KomentarSaatIni())
            Catch
                ' Simpan sementara bersifat senyap agar tidak mengganggu saat pengisian
            End Try
        End If
    End Sub

    Private Sub SimpanOtomatis()
        SimpanSementara()
    End Sub

    Private Function KomentarSaatIni() As String
        If _txtKomentar Is Nothing Then Return ""
        Return _txtKomentar.Text
    End Function

    Private Function CariButirKosong() As ButirEdomDetailModel
        For Each k As KompetensiEdomDetailModel In _instrumen
            For Each b As ButirEdomDetailModel In k.Butir
                If Not _pilihan.ContainsKey(b.Id) Then Return b
            Next
        Next
        Return Nothing
    End Function

    ''' <summary>Teks item ComboBox memuat status, jadi perlu disegarkan setelah status berubah.</summary>
    Private Sub RefreshTeksCombo()
        Dim sebelumnya As Boolean = _loading
        _loading = True
        Dim idx As Integer = cbTugas.SelectedIndex
        For i As Integer = 0 To cbTugas.Items.Count - 1
            cbTugas.Items(i) = cbTugas.Items(i)
        Next
        cbTugas.SelectedIndex = idx
        _loading = sebelumnya
    End Sub

    Private Sub PerbaruiStatus()
        If _current Is Nothing Then Return

        lblStatus.Text = "Status: " & _current.StatusText
        Select Case If(_current.Status, "").ToLower()
            Case "selesai" : lblStatus.ForeColor = AppTheme.BadgeSuccessFore
            Case Else : lblStatus.ForeColor = AppTheme.BadgeDangerFore
        End Select

        If _locked Then
            lblProgress.Text = "Evaluasi ini sudah dikirim dan tidak dapat diubah."
        Else
            Dim k = If(_instrumen.Count > _currentKompIndex, _instrumen(_currentKompIndex), Nothing)
            Dim terjawabKomp As Integer = If(k IsNot Nothing, HitungTerjawabKompetensi(k), 0)
            Dim totalKomp As Integer = If(k IsNot Nothing, k.Butir.Count, 0)
            Dim namaKomp As String = If(k IsNot Nothing, k.Nama, "")

            lblProgress.Text = "Langkah " & (_currentKompIndex + 1) & " dari " & _instrumen.Count & ": " &
                               namaKomp & " (" & terjawabKomp & "/" & totalKomp & " butir terjawab)  •  Total: " &
                               _pilihan.Count & " dari " & _total & " butir"
        End If

        btnSebelumnya.Visible = (_instrumen.Count > 1)
        btnSebelumnya.Enabled = (_currentKompIndex > 0)

        Dim isLastStep As Boolean = (_currentKompIndex >= _instrumen.Count - 1)
        btnLanjut.Visible = Not isLastStep
        btnKirim.Visible = isLastStep AndAlso Not _locked
        LayoutBottomButtons()
    End Sub

    Private Sub LayoutBottomButtons()
        If pnlBottom Is Nothing OrElse pnlBottom.ClientSize.Width <= 0 Then Return
        Dim padRight As Integer = 20
        Dim gap As Integer = 12
        Dim btnY As Integer = (pnlBottom.ClientSize.Height - btnLanjut.Height) \ 2
        Dim rightX As Integer = pnlBottom.ClientSize.Width - padRight

        If btnKirim.Visible Then
            btnKirim.Location = New Point(rightX - btnKirim.Width, btnY)
            rightX = btnKirim.Left - gap
        ElseIf btnLanjut.Visible Then
            btnLanjut.Location = New Point(rightX - btnLanjut.Width, btnY)
            rightX = btnLanjut.Left - gap
        End If

        If btnSebelumnya.Visible Then
            btnSebelumnya.Location = New Point(rightX - btnSebelumnya.Width, btnY)
        End If
    End Sub

    Private Sub pnlBottom_Resize(sender As Object, e As EventArgs) Handles pnlBottom.Resize
        LayoutBottomButtons()
    End Sub

#End Region

End Class
