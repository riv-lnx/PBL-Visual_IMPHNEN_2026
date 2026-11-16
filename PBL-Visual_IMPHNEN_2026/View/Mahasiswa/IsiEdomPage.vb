''' <summary>
''' Form pengisian EDOM untuk SATU dosen (27 butir, skala 1-5) + kolom saran.
'''   - Pilih dosen di ComboBox atas (atau datang dari Dasbor dengan dosen sudah terpilih).
'''   - Pindah dosen / pindah halaman = jawaban yang belum dikirim disimpan otomatis sebagai draft.
'''   - Setelah dikirim, form terkunci (hanya bisa dilihat).
''' Isi form (judul kompetensi, baris butir, tombol 1-5) dibuat lewat kode, karena jumlahnya mengikuti instrumen.
''' </summary>
Public Class IsiEdomPage

    Private _tugas As New List(Of TugasEvaluasiModel)
    Private _instrumen As New List(Of KompetensiEdomDetailModel)
    Private _current As TugasEvaluasiModel
    Private _pilihan As New Dictionary(Of Long, Integer)          ' butirId -> nilai yang dipilih di layar
    Private ReadOnly _rowByButir As New Dictionary(Of Long, Control)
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
            Return "Nilai setiap dosen yang mengajar Anda pada semester ini"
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

#Region "Membangun form"

    Private Sub TampilkanForm(t As TugasEvaluasiModel)
        _loading = True
        _current = t
        _locked = (t.Status = "selesai")
        _pilihan = IsiEdomController.GetJawaban(t.PengampuanId)
        _rowByButir.Clear()

        pnlForm.SuspendLayout()
        KosongkanForm()

        Dim items As New List(Of Control)
        items.Add(BuatInfoAnonim())
        items.Add(BuatSpacer(12))

        Dim pertama As Boolean = True
        For Each k As KompetensiEdomDetailModel In _instrumen
            If Not pertama Then items.Add(BuatSpacer(14))
            pertama = False
            items.Add(BuatHeaderKompetensi(k))
            For Each b As ButirEdomDetailModel In k.Butir
                items.Add(BuatBarisButir(b))
            Next
        Next

        items.Add(BuatSpacer(14))
        items.Add(BuatBlokKomentar(IsiEdomController.GetKomentar(t.PengampuanId)))

        TumpukDariAtas(pnlForm, items)
        pnlForm.ResumeLayout()
        pnlForm.AutoScrollPosition = New Point(0, 0)

        _loading = False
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

        lblStatus.Text = ""
        lblProgress.Text = ""
        btnDraft.Visible = False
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

    ''' <summary>Dock = Top menumpuk dari kontrol yang ditambahkan TERAKHIR, jadi tambahkan dari bawah ke atas.</summary>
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
            .Text = "Jawaban Anda bersifat anonim. Dosen hanya melihat hasil gabungan seluruh mahasiswa.",
            .Dock = DockStyle.Top,
            .Height = Dp(36),
            .BackColor = AppTheme.SurfaceMuted,
            .ForeColor = AppTheme.TextSecondary,
            .TextAlign = ContentAlignment.MiddleLeft,
            .Padding = New Padding(Dp(12), 0, 0, 0)
        }
    End Function

    Private Function BuatHeaderKompetensi(k As KompetensiEdomDetailModel) As Control
        Return New Label With {
            .Text = k.Kode & ".  " & k.Nama & "   (" & k.Butir.Count & " butir)",
            .Dock = DockStyle.Top,
            .Height = Dp(38),
            .BackColor = AppTheme.Secondary,
            .ForeColor = AppTheme.Primary,
            .Font = New Font(Font, FontStyle.Bold),
            .TextAlign = ContentAlignment.MiddleLeft,
            .Padding = New Padding(Dp(12), 0, 0, 0)
        }
    End Function

    ''' <summary>Satu baris: pertanyaan di kiri, lima tombol 1-5 di kanan.</summary>
    Private Function BuatBarisButir(b As ButirEdomDetailModel) As Control
        Dim tinggiBaris As Integer = Dp(60)
        Dim tinggiTombol As Integer = Dp(36)

        Dim row As New Panel With {.Height = tinggiBaris, .Dock = DockStyle.Top, .BackColor = AppTheme.Surface}
        Dim garis As New Panel With {.Height = 1, .Dock = DockStyle.Bottom, .BackColor = AppTheme.Border}
        Dim opsi As New Panel With {.Width = Dp(5 * 46 + 12), .Dock = DockStyle.Right, .BackColor = AppTheme.Surface}
        Dim lbl As New Label With {
            .Text = b.Nomor & ".  " & b.Pertanyaan,
            .Dock = DockStyle.Fill,
            .TextAlign = ContentAlignment.MiddleLeft,
            .ForeColor = AppTheme.TextDark,
            .Padding = New Padding(Dp(8), 0, Dp(8), 0)
        }

        Dim nilaiLama As Integer = 0
        _pilihan.TryGetValue(b.Id, nilaiLama)

        For v As Integer = 1 To 5
            Dim rb As New RadioButton With {
                .Appearance = Appearance.Button,
                .FlatStyle = FlatStyle.Flat,
                .UseVisualStyleBackColor = False,
                .Text = v.ToString(),
                .TextAlign = ContentAlignment.MiddleCenter,
                .BackColor = AppTheme.Surface,
                .ForeColor = AppTheme.TextDark,
                .Size = New Size(Dp(42), tinggiTombol),
                .Location = New Point(Dp(6 + (v - 1) * 46), (tinggiBaris - tinggiTombol) \ 2),
                .Tag = b.Id,
                .AutoCheck = Not _locked,
                .Cursor = If(_locked, Cursors.Default, Cursors.Hand)
            }
            rb.FlatAppearance.BorderColor = AppTheme.Border
            rb.FlatAppearance.CheckedBackColor = AppTheme.Primary
            rb.FlatAppearance.MouseOverBackColor = AppTheme.SurfaceHover
            AddHandler rb.CheckedChanged, AddressOf Radio_CheckedChanged
            opsi.Controls.Add(rb)

            If nilaiLama = v Then rb.Checked = True      ' _loading = True, jadi tidak dicatat ulang
        Next

        row.Controls.Add(lbl)
        row.Controls.Add(opsi)
        row.Controls.Add(garis)
        _rowByButir(b.Id) = row
        Return row
    End Function

    Private Function BuatBlokKomentar(teks As String) As Control
        Dim blok As New Panel With {.Height = Dp(170), .Dock = DockStyle.Top, .BackColor = AppTheme.Surface}
        Dim lbl As New Label With {
            .Text = "Saran / kritik untuk dosen (opsional)",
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
            bagian.Add((i + 1) & " = " & label(i))
        Next
        Return "Skala penilaian:    " & String.Join("     ", bagian)
    End Function

#End Region

#Region "Event"

    Private Sub Radio_CheckedChanged(sender As Object, e As EventArgs)
        Dim rb As RadioButton = DirectCast(sender, RadioButton)
        rb.ForeColor = If(rb.Checked, Color.White, AppTheme.TextDark)

        If _loading OrElse Not rb.Checked Then Return
        _pilihan(CLng(rb.Tag)) = CInt(rb.Text)
        PerbaruiStatus()
    End Sub

    Private Sub cbTugas_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbTugas.SelectedIndexChanged
        If _loading Then Return

        SimpanOtomatis()
        Dim t As TugasEvaluasiModel = TryCast(cbTugas.SelectedItem, TugasEvaluasiModel)
        If t IsNot Nothing Then TampilkanForm(t)
    End Sub

    Private Sub btnDraft_Click(sender As Object, e As EventArgs) Handles btnDraft.Click
        If _current Is Nothing OrElse _locked Then Return

        Try
            IsiEdomController.SimpanDraft(_current.PengampuanId, _pilihan, KomentarSaatIni())
            If _current.Status = "belum" AndAlso _pilihan.Count > 0 Then
                _current.Status = "draft"
            End If
            RefreshTeksCombo()
            PerbaruiStatus()
            FormHelper.ShowInfo("Draft evaluasi berhasil disimpan ke database. Anda dapat melanjutkan pengisian nanti.", "Draft Disimpan")
        Catch ex As Exception
            FormHelper.ShowError("Gagal menyimpan draft ke database: " & ex.Message, "Kesalahan Penyimpanan")
        End Try
    End Sub

    Private Sub btnKirim_Click(sender As Object, e As EventArgs) Handles btnKirim.Click
        If _current Is Nothing OrElse _locked Then Return

        ' Semua butir wajib terisi
        If _pilihan.Count < _total Then
            Dim kosong As ButirEdomDetailModel = CariButirKosong()
            Dim noKosong As Integer = If(kosong IsNot Nothing, kosong.Nomor, 1)
            FormHelper.ShowWarning("Masih ada " & (_total - _pilihan.Count) & " butir yang belum dijawab (mulai dari nomor " &
                                   noKosong & ").", "Belum Lengkap")
            If kosong IsNot Nothing Then
                Dim row As Control = Nothing
                If _rowByButir.TryGetValue(kosong.Id, row) Then pnlForm.ScrollControlIntoView(row)
            End If
            Return
        End If

        If Not FormHelper.Confirm("Kirim evaluasi untuk " & _current.NamaDosen & "?" & vbCrLf &
                                  "Setelah dikirim, jawaban akan tersimpan permanen di database dan tidak dapat diubah.", "Kirim Evaluasi") Then Return

        Dim pesan As String = IsiEdomController.Kirim(_current.PengampuanId, _pilihan, KomentarSaatIni())
        If pesan <> "" Then
            FormHelper.ShowWarning(pesan, "Gagal Mengirim")
            Return
        End If

        _current.Status = "selesai"
        _locked = True
        RefreshTeksCombo()
        TampilkanForm(_current)
        FormHelper.ShowInfo("Evaluasi berhasil dikirim dan tersimpan di database. Terima kasih atas partisipasi Anda!", "Berhasil")
    End Sub

#End Region

#Region "Bantuan"

    Private Sub SimpanOtomatis()
        If _current IsNot Nothing AndAlso Not _locked Then
            IsiEdomController.SimpanDraft(_current.PengampuanId, _pilihan, KomentarSaatIni())
            RefreshTeksCombo()
        End If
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
        Select Case _current.Status
            Case "selesai" : lblStatus.ForeColor = AppTheme.BadgeSuccessFore
            Case "draft" : lblStatus.ForeColor = AppTheme.BadgeWarningFore
            Case Else : lblStatus.ForeColor = AppTheme.BadgeDangerFore
        End Select

        If _locked Then
            lblProgress.Text = "Evaluasi ini sudah dikirim dan tidak dapat diubah."
        Else
            lblProgress.Text = _pilihan.Count & " dari " & _total & " butir terjawab"
        End If

        btnDraft.Visible = Not _locked
        btnKirim.Visible = Not _locked
    End Sub

#End Region

End Class
