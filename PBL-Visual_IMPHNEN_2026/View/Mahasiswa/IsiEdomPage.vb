Imports System.Drawing.Drawing2D

''' <summary>
''' Halaman Pengisian EDOM Mahasiswa bergaya website modern dengan 2 mode tampilan:
'''   1. Mode Daftar Dosen (Web Card Grid): memilih mata kuliah &amp; dosen pengampu yang akan dievaluasi.
'''   2. Mode Fokus Formulir Evaluasi (mengikuti referensi): header sticky dengan tombol Kembali,
'''      badge kode MK, progres X/27 + bar, tab kompetensi berurut, banner kerahasiaan 100%,
'''      strip keterangan skala, dan kartu pertanyaan modern dengan 5 pilihan tile (1..5).
''' </summary>
Public Class IsiEdomPage

#Region "State & Fields"

    Private _tugas As New List(Of TugasEvaluasiModel)()
    Private _instrumen As New List(Of KompetensiEdomDetailModel)()
    Private _current As TugasEvaluasiModel
    Private _pilihan As New Dictionary(Of Long, Integer)()
    Private ReadOnly _cardByButir As New Dictionary(Of Long, QuestionRatingCard)()
    Private ReadOnly _stepButtons As New List(Of Button)()

    Private _currentKompIndex As Integer = 0
    Private _txtKomentar As TextBox
    Private _komentarDraft As String = ""
    Private _lblKompBadge As Label
    Private _pendingId As Long = 0
    Private _total As Integer = 0
    Private _locked As Boolean = False
    Private _loading As Boolean = False
    Private _isSubmitting As Boolean = False
    Private Shared ReadOnly _stepFontBold As New Font("Segoe UI", 8.5F, FontStyle.Bold)
    Private Shared ReadOnly _stepFontRegular As New Font("Segoe UI", 8.5F, FontStyle.Regular)
    Private Shared ReadOnly _badgeKodeFont As New Font("Segoe UI", 8.0F, FontStyle.Bold)

    ' === VIEW 1: DAFTAR DOSEN ===
    Private pnlListView As Panel
    Private pnlListHeader As Panel
    Private lblListTitle As Label
    Private lblListSub As Label
    Private pnlListProgressPill As RoundedPanel
    Private lblListProgress As Label
    Private pnlListScroll As Panel
    Private pnlCardGridHost As Panel

    ' === VIEW 2: MODE FOKUS FORMULIR ===
    Private pnlFocusView As Panel
    Private pnlFocusTop As Panel
    Private btnKembali As RoundedButton
    Private pnlKodeBadge As RoundedPanel
    Private lblKodeBadge As Label
    Private lblFocusTitle As Label
    Private lblFocusDosen As Label
    Private lblCounter As Label
    Private lblPercent As Label
    Private barFocusProgress As SlimProgressBar
    Private lineFocusTop As Panel

    Private pnlFocusTabs As Panel
    Private flpTabs As FlowLayoutPanel
    Private lineFocusTabs As Panel

    Private pnlFocusScroll As Panel
    Private pnlFormColumn As Panel

    Private pnlFocusBottom As Panel
    Private lineFocusBottom As Panel
    Private lblFooterStatus As Label
    Private btnSebelumnya As RoundedButton
    Private btnLanjut As RoundedButton
    Private btnKirim As RoundedButton

#End Region

#Region "Konstruktor & Bangun Layout"

    Public Sub New()
        InitializeComponent()
        BuildListView()
        BuildFocusView()

        Controls.Add(pnlFocusView)
        Controls.Add(pnlListView)
        pnlFocusView.Visible = False
        pnlListView.Visible = True
    End Sub

    Private Sub BuildListView()
        pnlListView = New Panel With {
            .Dock = DockStyle.Fill,
            .BackColor = Color.FromArgb(245, 247, 250),
            .Padding = New Padding(28, 20, 28, 20)
        }

        pnlListHeader = New Panel With {
            .Dock = DockStyle.Top,
            .Height = 68,
            .BackColor = Color.Transparent
        }

        lblListTitle = New Label With {
            .AutoSize = True,
            .Text = "Isi Evaluasi Dosen (EDOM)",
            .Font = New Font("Segoe UI", 16.5F, FontStyle.Bold),
            .ForeColor = AppTheme.Dark,
            .Location = New Point(0, 0),
            .UseMnemonic = False
        }

        lblListSub = New Label With {
            .AutoSize = True,
            .Text = "Pilih mata kuliah dan dosen pengampu untuk memulai pengisian kuesioner secara anonim",
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Regular),
            .ForeColor = AppTheme.TextSecondary,
            .Location = New Point(2, 34),
            .UseMnemonic = False
        }

        pnlListProgressPill = New RoundedPanel With {
            .BackColor = Color.FromArgb(238, 245, 255),
            .BorderColor = Color.FromArgb(191, 219, 254),
            .BorderThickness = 1,
            .CornerRadius = 18,
            .ShowShadow = False,
            .Size = New Size(230, 36)
        }
        lblListProgress = New Label With {
            .Dock = DockStyle.Fill,
            .Text = "0 dari 0 dosen selesai",
            .Font = New Font("Segoe UI", 8.75F, FontStyle.Bold),
            .ForeColor = AppTheme.Primary,
            .TextAlign = ContentAlignment.MiddleCenter,
            .UseMnemonic = False
        }
        pnlListProgressPill.Controls.Add(lblListProgress)

        pnlListHeader.Controls.AddRange(New Control() {lblListTitle, lblListSub, pnlListProgressPill})
        AddHandler pnlListHeader.Resize, Sub() LayoutListHeader()

        pnlListScroll = New Panel With {
            .Dock = DockStyle.Fill,
            .AutoScroll = True,
            .BackColor = Color.Transparent
        }

        pnlCardGridHost = New Panel With {
            .BackColor = Color.Transparent,
            .Location = New Point(0, 8)
        }
        pnlListScroll.Controls.Add(pnlCardGridHost)
        AddHandler pnlListScroll.Resize, Sub() LayoutDosenCards()

        pnlListView.Controls.Add(pnlListScroll)
        pnlListView.Controls.Add(pnlListHeader)
    End Sub

    Private Sub BuildFocusView()
        pnlFocusView = New Panel With {
            .Dock = DockStyle.Fill,
            .BackColor = Color.FromArgb(245, 247, 250)
        }

        ' === 1. STICKY TOP HEADER ===
        pnlFocusTop = New Panel With {
            .Dock = DockStyle.Top,
            .Height = 74,
            .BackColor = Color.White
        }

        btnKembali = New RoundedButton With {
            .Text = "← Kembali",
            .Size = New Size(106, 36),
            .Location = New Point(24, 19),
            .CornerRadius = 8,
            .BackColor = Color.White,
            .ForeColor = Color.FromArgb(30, 41, 59),
            .BorderColor = Color.FromArgb(203, 213, 225),
            .BorderThickness = 1,
            .ShowShadow = False,
            .Font = New Font("Segoe UI", 8.75F, FontStyle.Bold)
        }
        AddHandler btnKembali.Click, AddressOf btnKembali_Click

        pnlKodeBadge = New RoundedPanel With {
            .BackColor = Color.FromArgb(238, 245, 255),
            .BorderColor = Color.FromArgb(191, 219, 254),
            .BorderThickness = 1,
            .CornerRadius = 6,
            .ShowShadow = False,
            .Size = New Size(72, 24),
            .Location = New Point(146, 15)
        }
        lblKodeBadge = New Label With {
            .Dock = DockStyle.Fill,
            .Font = New Font("Segoe UI", 8.25F, FontStyle.Bold),
            .ForeColor = AppTheme.Primary,
            .TextAlign = ContentAlignment.MiddleCenter,
            .Text = "MK",
            .UseMnemonic = False
        }
        pnlKodeBadge.Controls.Add(lblKodeBadge)

        lblFocusTitle = New Label With {
            .AutoSize = True,
            .Font = New Font("Segoe UI", 11.25F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(15, 23, 42),
            .Location = New Point(226, 14),
            .Text = "Mata Kuliah",
            .UseMnemonic = False
        }

        lblFocusDosen = New Label With {
            .AutoSize = True,
            .Font = New Font("Segoe UI", 8.5F, FontStyle.Regular),
            .ForeColor = AppTheme.TextSecondary,
            .Location = New Point(146, 42),
            .Text = "Dosen Pengampu: -",
            .UseMnemonic = False
        }

        lblCounter = New Label With {
            .AutoSize = True,
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(15, 23, 42),
            .Text = "0 / 27 Terisi",
            .UseMnemonic = False
        }

        lblPercent = New Label With {
            .AutoSize = True,
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold),
            .ForeColor = AppTheme.Primary,
            .Text = "0%",
            .UseMnemonic = False
        }

        barFocusProgress = New SlimProgressBar With {
            .Size = New Size(220, 7)
        }

        lineFocusTop = New Panel With {
            .Dock = DockStyle.Bottom,
            .Height = 1,
            .BackColor = Color.FromArgb(226, 232, 240)
        }

        pnlFocusTop.Controls.AddRange(New Control() {
            btnKembali, pnlKodeBadge, lblFocusTitle, lblFocusDosen,
            lblCounter, lblPercent, barFocusProgress, lineFocusTop
        })
        AddHandler pnlFocusTop.Resize, Sub() LayoutFocusTop()

        ' === 2. SUB-HEADER KOMPETENSI TABS ===
        pnlFocusTabs = New Panel With {
            .Dock = DockStyle.Top,
            .Height = 52,
            .BackColor = Color.White
        }

        flpTabs = New FlowLayoutPanel With {
            .Dock = DockStyle.Fill,
            .BackColor = Color.White,
            .Padding = New Padding(24, 9, 24, 7),
            .WrapContents = False,
            .AutoScroll = True
        }

        lineFocusTabs = New Panel With {
            .Dock = DockStyle.Bottom,
            .Height = 1,
            .BackColor = Color.FromArgb(226, 232, 240)
        }

        pnlFocusTabs.Controls.Add(flpTabs)
        pnlFocusTabs.Controls.Add(lineFocusTabs)

        ' === 3. STICKY BOTTOM ACTION BAR ===
        pnlFocusBottom = New Panel With {
            .Dock = DockStyle.Bottom,
            .Height = 68,
            .BackColor = Color.White
        }

        lineFocusBottom = New Panel With {
            .Dock = DockStyle.Top,
            .Height = 1,
            .BackColor = Color.FromArgb(226, 232, 240)
        }

        lblFooterStatus = New Label With {
            .AutoSize = True,
            .Font = New Font("Segoe UI", 8.75F, FontStyle.Regular),
            .ForeColor = AppTheme.TextSecondary,
            .Text = "Jawaban tersimpan sementara secara otomatis",
            .UseMnemonic = False
        }

        btnSebelumnya = New RoundedButton With {
            .Text = "← Sebelumnya",
            .Size = New Size(140, 40),
            .CornerRadius = 8,
            .BackColor = Color.White,
            .ForeColor = Color.FromArgb(51, 65, 85),
            .BorderColor = Color.FromArgb(203, 213, 225),
            .BorderThickness = 1,
            .ShowShadow = False,
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        }
        AddHandler btnSebelumnya.Click, AddressOf btnSebelumnya_Click

        btnLanjut = New RoundedButton With {
            .Text = "Lanjut →",
            .Size = New Size(196, 40),
            .CornerRadius = 8,
            .BackColor = AppTheme.Primary,
            .ForeColor = Color.White,
            .ShowShadow = False,
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        }
        AddHandler btnLanjut.Click, AddressOf btnLanjut_Click

        btnKirim = New RoundedButton With {
            .Text = "✓ Kirim Evaluasi",
            .Size = New Size(196, 40),
            .CornerRadius = 8,
            .BackColor = Color.FromArgb(5, 150, 105),
            .ForeColor = Color.White,
            .ShowShadow = False,
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        }
        AddHandler btnKirim.Click, AddressOf btnKirim_Click

        pnlFocusBottom.Controls.AddRange(New Control() {
            lineFocusBottom, lblFooterStatus, btnSebelumnya, btnLanjut, btnKirim
        })
        AddHandler pnlFocusBottom.Resize, Sub() LayoutFocusBottom()

        ' === 4. CENTERED SCROLLABLE FORM CANVAS ===
        pnlFocusScroll = New Panel With {
            .Dock = DockStyle.Fill,
            .AutoScroll = True,
            .BackColor = Color.FromArgb(245, 247, 250)
        }

        pnlFormColumn = New Panel With {
            .BackColor = Color.Transparent,
            .Location = New Point(24, 20),
            .Width = 860
        }
        pnlFocusScroll.Controls.Add(pnlFormColumn)
        AddHandler pnlFocusScroll.Resize, Sub() CenterFormColumn()

        ' Urutan penambahan Dock: Fill dulu, lalu Bottom, lalu Top (terbalik agar Top paling atas di belakang)
        pnlFocusView.Controls.Add(pnlFocusScroll)
        pnlFocusView.Controls.Add(pnlFocusBottom)
        pnlFocusView.Controls.Add(pnlFocusTabs)
        pnlFocusView.Controls.Add(pnlFocusTop)
    End Sub

#End Region

#Region "Siklus Halaman"

    Public Overrides ReadOnly Property PageTitle As String
        Get
            Return "Isi EDOM"
        End Get
    End Property

    Public Overrides ReadOnly Property PageSubtitle As String
        Get
            Return "Evaluasi dosen pengampu mata kuliah pada semester aktif secara anonim"
        End Get
    End Property

    Public Overrides Sub SetParameter(parameter As Object)
        If parameter IsNot Nothing Then
            Long.TryParse(parameter.ToString(), _pendingId)
        End If
    End Sub

    Public Overrides Sub OnPageShown()
        _instrumen = IsiEdomController.GetInstrumen()
        _total = IsiEdomController.TotalButir()
        _tugas = IsiEdomController.GetTugas()

        If _pendingId > 0 Then
            Dim target = _tugas.FirstOrDefault(Function(t) t.PengampuanId = _pendingId)
            _pendingId = 0
            If target IsNot Nothing Then
                BukaModeFokus(target)
                Return
            End If
        End If

        TampilkanDaftarDosen()
    End Sub

    Public Overrides Sub OnPageLeaving()
        SimpanSementara()
        SetFocusMode(False)
    End Sub

#End Region

#Region "View 1: Daftar Dosen & Mata Kuliah (Web Card Grid)"

    Private Sub TampilkanDaftarDosen()
        _current = Nothing
        _komentarDraft = ""
        SetFocusMode(False)

        pnlFocusView.Visible = False
        pnlListView.Visible = True

        Dim selesai As Integer = _tugas.Where(Function(t) t.Status = "selesai").Count()
        lblListProgress.Text = String.Format("{0} dari {1} dosen selesai dievaluasi", selesai, _tugas.Count)
        If _tugas.Count > 0 AndAlso selesai = _tugas.Count Then
            pnlListProgressPill.BackColor = Color.FromArgb(220, 252, 231)
            pnlListProgressPill.BorderColor = Color.FromArgb(134, 239, 172)
            lblListProgress.ForeColor = Color.FromArgb(21, 128, 61)
        Else
            pnlListProgressPill.BackColor = Color.FromArgb(238, 245, 255)
            pnlListProgressPill.BorderColor = Color.FromArgb(191, 219, 254)
            lblListProgress.ForeColor = AppTheme.Primary
        End If

        LayoutListHeader()
        RenderDosenCards()
        pnlListScroll.Focus()
    End Sub

    Private Sub LayoutListHeader()
        If pnlListHeader Is Nothing OrElse pnlListProgressPill Is Nothing OrElse pnlListHeader.ClientSize.Width <= 0 Then Return
        Dim w As Integer = pnlListHeader.ClientSize.Width
        pnlListProgressPill.Location = New Point(w - pnlListProgressPill.Width, 10)
    End Sub

    Private Sub RenderDosenCards()
        pnlCardGridHost.SuspendLayout()
        For i As Integer = pnlCardGridHost.Controls.Count - 1 To 0 Step -1
            Dim c = pnlCardGridHost.Controls(i)
            pnlCardGridHost.Controls.RemoveAt(i)
            c.Dispose()
        Next

        If _tugas.Count = 0 Then
            Dim emptyCard As New RoundedPanel With {
                .BackColor = Color.White,
                .BorderColor = Color.FromArgb(226, 232, 240),
                .BorderThickness = 1,
                .CornerRadius = 14,
                .ShowShadow = False,
                .Height = 160,
                .Tag = "EMPTY"
            }
            Dim lblEmptyTitle As New Label With {
                .Text = "Belum Ada Evaluasi yang Perlu Diisi",
                .Font = New Font("Segoe UI", 11.5F, FontStyle.Bold),
                .ForeColor = AppTheme.Dark,
                .Dock = DockStyle.Top,
                .Height = 52,
                .Padding = New Padding(0, 28, 0, 0),
                .TextAlign = ContentAlignment.BottomCenter,
                .UseMnemonic = False
            }
            Dim lblEmptySub As New Label With {
                .Text = "Periode pengisian EDOM belum dibuka oleh Admin atau kelas Anda belum memiliki jadwal pengampuan dosen.",
                .Font = New Font("Segoe UI", 9.0F, FontStyle.Regular),
                .ForeColor = AppTheme.TextSecondary,
                .Dock = DockStyle.Fill,
                .Padding = New Padding(24, 10, 24, 24),
                .TextAlign = ContentAlignment.TopCenter,
                .UseMnemonic = False
            }
            emptyCard.Controls.Add(lblEmptySub)
            emptyCard.Controls.Add(lblEmptyTitle)
            pnlCardGridHost.Controls.Add(emptyCard)
        Else
            Dim ordered = _tugas.OrderBy(Function(t) If(t.Status = "selesai", 1, 0)).ThenBy(Function(t) t.MataKuliah).ToList()
            For Each item In ordered
                pnlCardGridHost.Controls.Add(BuatKartuDosen(item))
            Next
        End If

        pnlCardGridHost.ResumeLayout()
        LayoutDosenCards()
    End Sub

    Private Function BuatKartuDosen(t As TugasEvaluasiModel) As RoundedPanel
        Dim isDone As Boolean = (t.Status = "selesai")
        Dim card As New RoundedPanel With {
            .BackColor = Color.White,
            .BorderColor = If(isDone, Color.FromArgb(187, 247, 208), Color.FromArgb(226, 232, 240)),
            .BorderThickness = 1,
            .CornerRadius = 12,
            .ShowShadow = False,
            .Height = 172,
            .Padding = New Padding(20, 16, 20, 16),
            .Tag = t
        }

        ' Baris 1: Kode MK badge + Kelas/SKS di kiri, Status pill di kanan
        Dim kodeText As String = If(String.IsNullOrWhiteSpace(t.KodeMataKuliah), "MK", t.KodeMataKuliah)
        Dim badgeKode As New RoundedPanel With {
            .BackColor = Color.FromArgb(238, 245, 255),
            .BorderColor = Color.FromArgb(191, 219, 254),
            .BorderThickness = 1,
            .CornerRadius = 6,
            .ShowShadow = False,
            .Size = New Size(Math.Max(66, TextRenderer.MeasureText(kodeText, _badgeKodeFont).Width + 18), 24),
            .Location = New Point(20, 16)
        }
        badgeKode.Controls.Add(New Label With {
            .Dock = DockStyle.Fill,
            .Text = kodeText,
            .Font = _badgeKodeFont,
            .ForeColor = AppTheme.Primary,
            .TextAlign = ContentAlignment.MiddleCenter,
            .UseMnemonic = False
        })

        Dim metaText As String = "Kelas " & t.Kelas & If(t.Sks > 0, "  •  " & t.Sks & " SKS", "")
        Dim lblMeta As New Label With {
            .AutoSize = True,
            .Text = metaText,
            .Font = New Font("Segoe UI", 8.25F, FontStyle.Regular),
            .ForeColor = AppTheme.TextSecondary,
            .Location = New Point(badgeKode.Right + 10, 20),
            .UseMnemonic = False
        }

        Dim statusText As String = If(isDone, "● Selesai", "● Belum Diisi")
        Dim statusBadge As New RoundedPanel With {
            .Anchor = AnchorStyles.Top Or AnchorStyles.Right,
            .BackColor = If(isDone, Color.FromArgb(220, 252, 231), Color.FromArgb(254, 226, 226)),
            .CornerRadius = 11,
            .ShowShadow = False,
            .Size = New Size(If(isDone, 84, 102), 24),
            .Location = New Point(card.Width - If(isDone, 84, 102) - 20, 16)
        }
        statusBadge.Controls.Add(New Label With {
            .Dock = DockStyle.Fill,
            .Text = statusText,
            .Font = New Font("Segoe UI", 8.0F, FontStyle.Bold),
            .ForeColor = If(isDone, Color.FromArgb(21, 128, 61), Color.FromArgb(185, 28, 28)),
            .TextAlign = ContentAlignment.MiddleCenter,
            .UseMnemonic = False
        })

        ' Baris 2: Nama Mata Kuliah & Dosen
        Dim lblMk As New Label With {
            .Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right,
            .Text = t.MataKuliah,
            .Font = New Font("Segoe UI", 11.25F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(15, 23, 42),
            .Location = New Point(20, 50),
            .Size = New Size(card.Width - 40, 24),
            .AutoEllipsis = True,
            .UseMnemonic = False
        }

        Dim dosenInfo As String = "Dosen: " & t.NamaDosen & If(Not String.IsNullOrWhiteSpace(t.NipDosen), "  •  NIP: " & t.NipDosen, "")
        Dim lblDosen As New Label With {
            .Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right,
            .Text = dosenInfo,
            .Font = New Font("Segoe UI", 8.75F, FontStyle.Regular),
            .ForeColor = AppTheme.TextSecondary,
            .Location = New Point(20, 76),
            .Size = New Size(card.Width - 40, 20),
            .AutoEllipsis = True,
            .UseMnemonic = False
        }

        ' Garis halus pemisah footer kartu
        Dim sep As New Panel With {
            .Anchor = AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right,
            .BackColor = Color.FromArgb(241, 245, 249),
            .Location = New Point(20, 108),
            .Size = New Size(card.Width - 40, 1)
        }

        Dim lblHint As New Label With {
            .Anchor = AnchorStyles.Bottom Or AnchorStyles.Left,
            .AutoSize = True,
            .Text = If(isDone, "Evaluasi terkirim permanen", _total & " butir penilaian • 4 kompetensi"),
            .Font = New Font("Segoe UI", 8.25F, FontStyle.Regular),
            .ForeColor = Color.FromArgb(100, 116, 139),
            .Location = New Point(20, 128),
            .UseMnemonic = False
        }

        Dim targetTugas As TugasEvaluasiModel = t
        Dim btnAksi As New RoundedButton With {
            .Anchor = AnchorStyles.Bottom Or AnchorStyles.Right,
            .Text = If(isDone, "Lihat Jawaban", "Mulai Evaluasi →"),
            .Size = New Size(If(isDone, 126, 146), 36),
            .Location = New Point(card.Width - If(isDone, 126, 146) - 20, 120),
            .CornerRadius = 8,
            .BackColor = If(isDone, Color.FromArgb(238, 245, 255), AppTheme.Primary),
            .ForeColor = If(isDone, AppTheme.Primary, Color.White),
            .BorderColor = If(isDone, Color.FromArgb(191, 219, 254), Color.Transparent),
            .BorderThickness = If(isDone, 1, 0),
            .ShowShadow = False,
            .Font = New Font("Segoe UI", 8.75F, FontStyle.Bold)
        }
        AddHandler btnAksi.Click, Sub() BukaModeFokus(targetTugas)

        ' Memungkinkan klik pada kartu atau judul mata kuliah langsung membuka formulir
        card.Cursor = Cursors.Hand
        lblMk.Cursor = Cursors.Hand
        lblDosen.Cursor = Cursors.Hand
        AddHandler card.Click, Sub() BukaModeFokus(targetTugas)
        AddHandler lblMk.Click, Sub() BukaModeFokus(targetTugas)
        AddHandler lblDosen.Click, Sub() BukaModeFokus(targetTugas)

        AddHandler card.Resize, Sub()
                                    statusBadge.Location = New Point(card.Width - statusBadge.Width - 20, 16)
                                    lblMk.Width = Math.Max(140, card.Width - 40)
                                    lblDosen.Width = Math.Max(140, card.Width - 40)
                                    sep.Width = Math.Max(140, card.Width - 40)
                                    btnAksi.Location = New Point(card.Width - btnAksi.Width - 20, 120)
                                End Sub

        card.Controls.AddRange(New Control() {badgeKode, lblMeta, statusBadge, lblMk, lblDosen, sep, lblHint, btnAksi})
        Return card
    End Function

    Private Sub LayoutDosenCards()
        If pnlListScroll Is Nothing OrElse pnlCardGridHost Is Nothing Then Return
        Dim availW As Integer = Math.Max(420, pnlListScroll.ClientSize.Width - 18)
        pnlCardGridHost.Width = availW

        Dim cards = pnlCardGridHost.Controls.OfType(Of RoundedPanel)().ToList()
        If cards.Count = 0 Then Return

        If cards.Count = 1 AndAlso Equals(cards(0).Tag, "EMPTY") Then
            cards(0).Location = New Point(0, 8)
            cards(0).Width = availW
            pnlCardGridHost.Height = cards(0).Bottom + 16
            Return
        End If

        Dim cols As Integer = If(availW >= 820, 2, 1)
        Dim gapX As Integer = 16
        Dim gapY As Integer = 16
        Dim cardW As Integer = (availW - (cols - 1) * gapX) \ cols
        Dim cardH As Integer = 172

        For i As Integer = 0 To cards.Count - 1
            Dim col As Integer = i Mod cols
            Dim row As Integer = i \ cols
            Dim x As Integer = col * (cardW + gapX)
            Dim y As Integer = row * (cardH + gapY)
            cards(i).Location = New Point(x, y)
            cards(i).Size = New Size(cardW, cardH)
        Next

        Dim totalRows As Integer = CInt(Math.Ceiling(cards.Count / CDbl(cols)))
        pnlCardGridHost.Height = totalRows * (cardH + gapY) + 12
    End Sub

#End Region

#Region "View 2: Mode Fokus Formulir Evaluasi (Sesuai Referensi)"

    Private Sub BukaModeFokus(t As TugasEvaluasiModel)
        If t Is Nothing Then Return

        _loading = True
        _current = t
        _locked = (t.Status = "selesai")
        _pilihan = IsiEdomController.GetJawaban(t.PengampuanId)
        _komentarDraft = IsiEdomController.GetKomentar(t.PengampuanId)

        ' Masuk Mode Fokus penuh (sembunyikan Top Navbar agar header fokus tampil bersih seperti referensi)
        SetFocusMode(True)
        pnlListView.Visible = False
        pnlFocusView.Visible = True

        ' Isi info Header Fokus
        Dim kode As String = If(String.IsNullOrWhiteSpace(t.KodeMataKuliah), "MK", t.KodeMataKuliah)
        lblKodeBadge.Text = kode
        pnlKodeBadge.Width = Math.Max(64, TextRenderer.MeasureText(kode, lblKodeBadge.Font).Width + 18)

        Dim titleStr As String = t.MataKuliah & "  •  Kelas " & t.Kelas & If(t.Sks > 0, " (" & t.Sks & " SKS)", "")
        lblFocusTitle.Text = titleStr
        lblFocusTitle.Location = New Point(pnlKodeBadge.Right + 10, 14)

        Dim nipInfo As String = If(Not String.IsNullOrWhiteSpace(t.NipDosen), " (NIP: " & t.NipDosen & ")", "")
        lblFocusDosen.Text = "Dosen Pengampu: " & t.NamaDosen & nipInfo

        ' Temukan kompetensi pertama yang belum selesai diisi
        _currentKompIndex = 0
        If Not _locked Then
            For i As Integer = 0 To _instrumen.Count - 1
                If HitungTerjawabKompetensi(_instrumen(i)) < _instrumen(i).Butir.Count Then
                    _currentKompIndex = i
                    Exit For
                End If
            Next
        End If

        BangunStepTabs()
        LayoutFocusTop()
        LayoutFocusBottom()
        TampilkanKompetensi(_currentKompIndex)
        _loading = False
    End Sub

    Private Sub LayoutFocusTop()
        If pnlFocusTop Is Nothing OrElse barFocusProgress Is Nothing OrElse lblCounter Is Nothing OrElse lblPercent Is Nothing OrElse pnlFocusTop.ClientSize.Width <= 0 Then Return
        Dim w As Integer = pnlFocusTop.ClientSize.Width
        Dim rightEdge As Integer = w - 28
        Dim barW As Integer = 220
        Dim barLeft As Integer = rightEdge - barW

        barFocusProgress.Location = New Point(barLeft, 44)
        barFocusProgress.Width = barW

        lblCounter.Location = New Point(barLeft, 18)
        lblPercent.Location = New Point(rightEdge - lblPercent.Width, 18)
    End Sub

    Private Sub LayoutFocusBottom()
        If pnlFocusBottom Is Nothing OrElse lblFooterStatus Is Nothing OrElse btnKirim Is Nothing OrElse btnLanjut Is Nothing OrElse btnSebelumnya Is Nothing OrElse pnlFocusBottom.ClientSize.Width <= 0 Then Return
        Dim w As Integer = pnlFocusBottom.ClientSize.Width
        Dim colW As Integer = Math.Min(880, Math.Max(620, w - 48))
        Dim leftEdge As Integer = Math.Max(24, (w - colW) \ 2)
        Dim rightEdge As Integer = leftEdge + colW

        lblFooterStatus.Location = New Point(leftEdge, 25)

        Dim rightCursor As Integer = rightEdge
        If btnKirim.Visible Then
            btnKirim.Location = New Point(rightCursor - btnKirim.Width, 14)
            rightCursor = btnKirim.Left - 10
        ElseIf btnLanjut.Visible Then
            btnLanjut.Location = New Point(rightCursor - btnLanjut.Width, 14)
            rightCursor = btnLanjut.Left - 10
        End If

        If btnSebelumnya.Visible Then
            btnSebelumnya.Location = New Point(rightCursor - btnSebelumnya.Width, 14)
        End If
    End Sub

    Private Sub CenterFormColumn()
        If pnlFocusScroll Is Nothing OrElse pnlFormColumn Is Nothing Then Return
        Dim availW As Integer = Math.Max(600, pnlFocusScroll.ClientSize.Width - 48)
        Dim colW As Integer = Math.Min(880, availW)
        Dim colX As Integer = Math.Max(24, (pnlFocusScroll.ClientSize.Width - colW) \ 2)

        ' Y = offset scroll saat ini + margin atas 20 px
        pnlFormColumn.Location = New Point(colX, pnlFocusScroll.AutoScrollPosition.Y + 20)

        If pnlFormColumn.Width <> colW Then
            pnlFormColumn.Width = colW
            ReflowFormColumn()
        End If
    End Sub

    Private Sub BangunStepTabs()
        flpTabs.SuspendLayout()
        For i As Integer = flpTabs.Controls.Count - 1 To 0 Step -1
            Dim oldCtrl = flpTabs.Controls(i)
            flpTabs.Controls.RemoveAt(i)
            oldCtrl.Dispose()
        Next
        _stepButtons.Clear()

        For i As Integer = 0 To _instrumen.Count - 1
            Dim stepIdx As Integer = i
            Dim btn As New Button With {
                .Height = 34,
                .FlatStyle = FlatStyle.Flat,
                .Font = _stepFontRegular,
                .Cursor = Cursors.Hand,
                .Margin = New Padding(0, 0, 8, 0),
                .Tag = stepIdx,
                .UseVisualStyleBackColor = False,
                .UseMnemonic = False
            }
            btn.FlatAppearance.BorderSize = 1

            AddHandler btn.Click, Sub()
                                      If _isSubmitting OrElse _currentKompIndex = stepIdx Then Return
                                      ' Pengisian harus berurut: boleh mundur, tidak boleh melompati kompetensi yang belum lengkap
                                      If Not _locked AndAlso stepIdx > _currentKompIndex Then
                                          For prevIdx As Integer = 0 To stepIdx - 1
                                              Dim prevK = _instrumen(prevIdx)
                                              Dim kurang = prevK.Butir.Where(Function(b) Not _pilihan.ContainsKey(b.Id)).ToList()
                                              If kurang.Count > 0 Then
                                                  FormHelper.ShowWarning("Pengisian EDOM dilakukan secara berurutan." & vbCrLf &
                                                                         "Selesaikan seluruh butir pada " & prevK.Nama & " terlebih dahulu (mulai nomor " & kurang(0).Nomor & ").", "Urutan Kompetensi")
                                                  If _currentKompIndex <> prevIdx Then TampilkanKompetensi(prevIdx)
                                                  ScrollKeButir(kurang(0).Id)
                                                  Return
                                              End If
                                          Next
                                      End If
                                      If Not _locked Then SimpanSementara()
                                      TampilkanKompetensi(stepIdx)
                                  End Sub

            _stepButtons.Add(btn)
            flpTabs.Controls.Add(btn)
        Next

        PerbaruiTampilanStepTabs()
        flpTabs.ResumeLayout()
    End Sub

    Private Sub PerbaruiTampilanStepTabs()
        For i As Integer = 0 To _stepButtons.Count - 1
            If i >= _instrumen.Count Then Exit For
            Dim btn = _stepButtons(i)
            Dim k = _instrumen(i)
            Dim terjawab As Integer = HitungTerjawabKompetensi(k)
            Dim selesai As Boolean = (terjawab >= k.Butir.Count AndAlso k.Butir.Count > 0)
            Dim shortName As String = k.Nama.Replace("Kompetensi ", "")
            Dim labelText As String = String.Format("{0}. {1} ({2}/{3})", k.Kode, shortName, terjawab, k.Butir.Count)

            If i = _currentKompIndex Then
                btn.Text = labelText
                btn.BackColor = Color.FromArgb(238, 245, 255)
                btn.ForeColor = AppTheme.Primary
                btn.Font = _stepFontBold
                btn.FlatAppearance.BorderColor = AppTheme.Primary
            ElseIf selesai Then
                btn.Text = "✓ " & labelText
                btn.BackColor = Color.FromArgb(240, 253, 244)
                btn.ForeColor = Color.FromArgb(21, 128, 61)
                btn.Font = _stepFontBold
                btn.FlatAppearance.BorderColor = Color.FromArgb(134, 239, 172)
            Else
                btn.Text = labelText
                btn.BackColor = Color.White
                btn.ForeColor = Color.FromArgb(71, 85, 105)
                btn.Font = _stepFontRegular
                btn.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240)
            End If

            btn.Width = TextRenderer.MeasureText(btn.Text, btn.Font).Width + 24
        Next
    End Sub

    Private Sub TampilkanKompetensi(kompIdx As Integer)
        If _instrumen.Count = 0 Then Return

        _loading = True
        pnlFocusScroll.AutoScrollPosition = New Point(0, 0)
        _currentKompIndex = Math.Max(0, Math.Min(_instrumen.Count - 1, kompIdx))
        Dim k = _instrumen(_currentKompIndex)
        Dim komentarLama As String = KomentarSaatIni()

        pnlFormColumn.SuspendLayout()
        For i As Integer = pnlFormColumn.Controls.Count - 1 To 0 Step -1
            Dim c = pnlFormColumn.Controls(i)
            pnlFormColumn.Controls.RemoveAt(i)
            c.Dispose()
        Next
        _cardByButir.Clear()
        _txtKomentar = Nothing
        _lblKompBadge = Nothing

        ' 1. Banner Jaminan Kerahasiaan 100%
        pnlFormColumn.Controls.Add(BuatBannerAnonim())

        ' 2. Strip Keterangan Skala
        pnlFormColumn.Controls.Add(BuatStripSkala())

        ' 3. Kartu Kompetensi Aktif berisi QuestionRatingCards
        pnlFormColumn.Controls.Add(BuatKartuKompetensi(k))

        ' 4. Jika kompetensi terakhir -> Kartu Saran/Kritik Konstruktif
        If _currentKompIndex = _instrumen.Count - 1 Then
            Dim teks As String = If(_komentarDraft, "")
            pnlFormColumn.Controls.Add(BuatKartuKomentar(teks))
        End If

        pnlFormColumn.ResumeLayout()
        CenterFormColumn()
        ReflowFormColumn()
        pnlFocusScroll.Focus()

        _loading = False
        PerbaruiTampilanStepTabs()
        PerbaruiProgresDanTombol()
    End Sub

    Private Function BuatBannerAnonim() As RoundedPanel
        Dim banner As New RoundedPanel With {
            .BackColor = Color.FromArgb(238, 244, 255),
            .BorderColor = Color.FromArgb(199, 221, 252),
            .BorderThickness = 1,
            .CornerRadius = 12,
            .ShowShadow = False,
            .Height = 96,
            .Tag = "BANNER"
        }

        Dim lblJudul As New Label With {
            .AutoSize = True,
            .Text = "Jaminan Kerahasiaan 100% (Evaluasi Anonim)",
            .Font = New Font("Segoe UI", 10.0F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(15, 23, 42),
            .Location = New Point(20, 16),
            .UseMnemonic = False
        }

        Dim pillAnon As New RoundedPanel With {
            .BackColor = Color.FromArgb(220, 252, 231),
            .CornerRadius = 10,
            .ShowShadow = False,
            .Size = New Size(134, 22),
            .Location = New Point(320, 16)
        }
        pillAnon.Controls.Add(New Label With {
            .Dock = DockStyle.Fill,
            .Text = "Tanpa Identitas NIM",
            .Font = New Font("Segoe UI", 7.75F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(21, 128, 61),
            .TextAlign = ContentAlignment.MiddleCenter,
            .UseMnemonic = False
        })

        Dim lblDesc As New Label With {
            .Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right,
            .Text = "Berikan evaluasi Anda secara jujur, independen, dan objektif. Identitas mahasiswa tidak ditampilkan pada laporan hasil dosen — dosen hanya melihat rekapitulasi gabungan kelas.",
            .Font = New Font("Segoe UI", 8.5F, FontStyle.Regular),
            .ForeColor = Color.FromArgb(71, 85, 105),
            .Location = New Point(20, 44),
            .Size = New Size(610, 40),
            .UseMnemonic = False
        }

        Dim boxSkala As New RoundedPanel With {
            .Anchor = AnchorStyles.Top Or AnchorStyles.Right,
            .BackColor = Color.White,
            .BorderColor = Color.FromArgb(147, 197, 253),
            .BorderThickness = 1,
            .CornerRadius = 8,
            .ShowShadow = False,
            .Size = New Size(176, 52),
            .Location = New Point(banner.Width - 196, 22)
        }
        boxSkala.Controls.Add(New Label With {
            .Dock = DockStyle.Fill,
            .Text = "Skala Penilaian:" & vbCrLf & "1 (SK) s.d. 5 (SB)",
            .Font = New Font("Segoe UI", 8.25F, FontStyle.Bold),
            .ForeColor = AppTheme.Primary,
            .TextAlign = ContentAlignment.MiddleCenter,
            .UseMnemonic = False
        })

        banner.Controls.AddRange(New Control() {lblJudul, pillAnon, lblDesc, boxSkala})
        AddHandler banner.Resize, Sub()
                                      pillAnon.Location = New Point(lblJudul.Right + 10, 16)
                                      boxSkala.Location = New Point(banner.Width - boxSkala.Width - 20, 22)
                                      lblDesc.Width = Math.Max(220, boxSkala.Left - 36)
                                  End Sub
        Return banner
    End Function

    Private Function BuatStripSkala() As RoundedPanel
        Dim strip As New RoundedPanel With {
            .BackColor = Color.White,
            .BorderColor = Color.FromArgb(226, 232, 240),
            .BorderThickness = 1,
            .CornerRadius = 10,
            .ShowShadow = False,
            .Height = 44,
            .Tag = "STRIP"
        }

        Dim lblKiri As New Label With {
            .AutoSize = True,
            .Text = "KETERANGAN SKALA:",
            .Font = New Font("Segoe UI", 8.0F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(51, 65, 85),
            .Location = New Point(18, 14),
            .UseMnemonic = False
        }

        Dim labelSkala As String() = IsiEdomController.GetSkala()
        Dim bagian As New List(Of String)()
        For i As Integer = 0 To labelSkala.Length - 1
            bagian.Add("[" & (i + 1) & "] " & labelSkala(i))
        Next

        Dim lblKanan As New Label With {
            .Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right,
            .Text = String.Join("   •   ", bagian),
            .Font = New Font("Segoe UI", 8.25F, FontStyle.Regular),
            .ForeColor = Color.FromArgb(71, 85, 105),
            .Location = New Point(160, 0),
            .Size = New Size(strip.Width - 178, 44),
            .TextAlign = ContentAlignment.MiddleRight,
            .UseMnemonic = False
        }

        strip.Controls.AddRange(New Control() {lblKiri, lblKanan})
        AddHandler strip.Resize, Sub()
                                     lblKanan.Location = New Point(lblKiri.Right + 12, 0)
                                     lblKanan.Width = Math.Max(200, strip.Width - lblKiri.Right - 30)
                                 End Sub
        Return strip
    End Function

    Private Function BuatKartuKompetensi(k As KompetensiEdomDetailModel) As RoundedPanel
        Dim card As New RoundedPanel With {
            .BackColor = Color.White,
            .BorderColor = Color.FromArgb(226, 232, 240),
            .BorderThickness = 1,
            .CornerRadius = 14,
            .ShowShadow = False,
            .Tag = "KOMP_CARD"
        }

        ' Header Kompetensi
        Dim pnlHdr As New Panel With {
            .BackColor = Color.Transparent,
            .Height = 56,
            .Location = New Point(22, 16),
            .Tag = "KOMP_HDR"
        }

        Dim lblNama As New Label With {
            .AutoSize = True,
            .Text = k.Kode & ". " & k.Nama,
            .Font = New Font("Segoe UI", 11.5F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(15, 23, 42),
            .Location = New Point(0, 0),
            .UseMnemonic = False
        }

        Dim lblKet As New Label With {
            .AutoSize = True,
            .Text = GetDeskripsiKompetensi(k.Kode),
            .Font = New Font("Segoe UI", 8.5F, FontStyle.Regular),
            .ForeColor = AppTheme.TextSecondary,
            .Location = New Point(0, 26),
            .UseMnemonic = False
        }

        Dim pnlBadge As New RoundedPanel With {
            .Anchor = AnchorStyles.Top Or AnchorStyles.Right,
            .BackColor = Color.FromArgb(238, 245, 255),
            .CornerRadius = 12,
            .ShowShadow = False,
            .Size = New Size(98, 26),
            .Location = New Point(pnlHdr.Width - 98, 8)
        }
        _lblKompBadge = New Label With {
            .Dock = DockStyle.Fill,
            .Text = "0/" & k.Butir.Count & " Terisi",
            .Font = New Font("Segoe UI", 8.25F, FontStyle.Bold),
            .ForeColor = AppTheme.Primary,
            .TextAlign = ContentAlignment.MiddleCenter,
            .UseMnemonic = False
        }
        pnlBadge.Controls.Add(_lblKompBadge)

        pnlHdr.Controls.AddRange(New Control() {lblNama, lblKet, pnlBadge})
        AddHandler pnlHdr.Resize, Sub()
                                      pnlBadge.Location = New Point(pnlHdr.Width - pnlBadge.Width, 8)
                                  End Sub
        card.Controls.Add(pnlHdr)

        ' Garis pemisah tipis bawah header kompetensi
        Dim lineSep As New Panel With {
            .BackColor = Color.FromArgb(241, 245, 249),
            .Height = 1,
            .Tag = "KOMP_SEP"
        }
        card.Controls.Add(lineSep)

        ' Daftar QuestionRatingCard
        For Each b As ButirEdomDetailModel In k.Butir
            Dim nilaiLama As Integer = 0
            _pilihan.TryGetValue(b.Id, nilaiLama)

            Dim qCard As New QuestionRatingCard With {
                .ButirId = b.Id,
                .Nomor = b.Nomor,
                .Pertanyaan = b.Pertanyaan,
                .SelectedValue = nilaiLama,
                .IsLocked = _locked
            }
            AddHandler qCard.RatingSelected, AddressOf QuestionCard_RatingSelected
            card.Controls.Add(qCard)
            _cardByButir(b.Id) = qCard
        Next

        Return card
    End Function

    Private Function BuatKartuKomentar(teks As String) As RoundedPanel
        Dim card As New RoundedPanel With {
            .BackColor = Color.White,
            .BorderColor = Color.FromArgb(226, 232, 240),
            .BorderThickness = 1,
            .CornerRadius = 14,
            .ShowShadow = False,
            .Height = 178,
            .Tag = "KOMENTAR"
        }

        Dim lblTitle As New Label With {
            .AutoSize = True,
            .Text = "Saran & Kritik Konstruktif untuk Dosen (Opsional)",
            .Font = New Font("Segoe UI", 10.0F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(15, 23, 42),
            .Location = New Point(22, 16),
            .UseMnemonic = False
        }

        Dim lblSub As New Label With {
            .AutoSize = True,
            .Text = "Masukan tertulis Anda tetap bersifat anonim dan membantu peningkatan mutu pembelajaran.",
            .Font = New Font("Segoe UI", 8.25F, FontStyle.Regular),
            .ForeColor = AppTheme.TextSecondary,
            .Location = New Point(22, 38),
            .UseMnemonic = False
        }

        _txtKomentar = New TextBox With {
            .Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right Or AnchorStyles.Bottom,
            .Multiline = True,
            .ScrollBars = ScrollBars.Vertical,
            .BorderStyle = BorderStyle.FixedSingle,
            .Font = New Font("Segoe UI", 9.5F, FontStyle.Regular),
            .Location = New Point(22, 66),
            .Size = New Size(card.Width - 44, 92),
            .Text = teks,
            .ReadOnly = _locked
        }
        AddHandler _txtKomentar.TextChanged, Sub()
                                                 If Not _loading AndAlso _txtKomentar IsNot Nothing Then
                                                     _komentarDraft = _txtKomentar.Text
                                                 End If
                                             End Sub

        card.Controls.AddRange(New Control() {lblTitle, lblSub, _txtKomentar})
        AddHandler card.Resize, Sub()
                                    If _txtKomentar IsNot Nothing Then
                                        _txtKomentar.Width = Math.Max(200, card.Width - 44)
                                    End If
                                End Sub
        Return card
    End Function

    Private Sub ReflowFormColumn()
        If pnlFormColumn Is Nothing Then Return
        Dim colW As Integer = pnlFormColumn.Width
        Dim curY As Integer = 0

        For Each ctrl As Control In pnlFormColumn.Controls
            ctrl.Location = New Point(0, curY)
            ctrl.Width = colW

            If Equals(ctrl.Tag, "KOMP_CARD") Then
                LayoutKompetensiCard(DirectCast(ctrl, RoundedPanel), colW)
            End If

            curY = ctrl.Bottom + 14
        Next

        pnlFormColumn.Height = curY + 24
    End Sub

    Private Sub LayoutKompetensiCard(card As RoundedPanel, colW As Integer)
        Dim padX As Integer = 22
        Dim innerW As Integer = Math.Max(300, colW - padX * 2)
        Dim curY As Integer = 18

        For Each child As Control In card.Controls
            If Equals(child.Tag, "KOMP_HDR") Then
                child.Location = New Point(padX, curY)
                child.Width = innerW
                curY = child.Bottom + 10
            ElseIf Equals(child.Tag, "KOMP_SEP") Then
                child.Location = New Point(padX, curY)
                child.Width = innerW
                curY = child.Bottom + 16
            ElseIf TypeOf child Is QuestionRatingCard Then
                Dim qc = DirectCast(child, QuestionRatingCard)
                qc.Location = New Point(padX, curY)
                qc.Width = innerW
                qc.RecalculateHeight()
                curY = qc.Bottom + 12
            End If
        Next

        card.Height = curY + 12
    End Sub

    Private Shared Function GetDeskripsiKompetensi(kode As String) As String
        Select Case If(kode, "").Trim().ToUpperInvariant()
            Case "A" : Return "Kemampuan mengelola pembelajaran mahasiswa, metode perkuliahan, dan evaluasi hasil belajar."
            Case "B" : Return "Penguasaan materi keilmuan, relevansi contoh, keterkaitan topik, dan perkembangan mutakhir."
            Case "C" : Return "Kewibawaan, kearifan keputusan, keteladanan sikap, pengendalian diri, dan keadilan."
            Case "D" : Return "Keterbukaan menerima masukan, komunikasi efektif, pengenalan mahasiswa, dan toleransi."
            Case Else : Return "Evaluasi kinerja pembelajaran dosen berdasarkan pengalaman perkuliahan Anda."
        End Select
    End Function

#End Region

#Region "Event & Navigasi"

    Private Sub btnKembali_Click(sender As Object, e As EventArgs)
        If Not _locked Then SimpanSementara()
        _tugas = IsiEdomController.GetTugas()
        TampilkanDaftarDosen()
    End Sub

    Private Sub QuestionCard_RatingSelected(butirId As Long, nilai As Integer)
        If _loading OrElse _locked OrElse _isSubmitting Then Return
        _pilihan(butirId) = nilai

        ' Simpan sementara secara senyap agar aman bila terjadi lag/kendala
        SimpanSementara()

        PerbaruiTampilanStepTabs()
        PerbaruiProgresDanTombol()
    End Sub

    Private Sub btnSebelumnya_Click(sender As Object, e As EventArgs)
        If _currentKompIndex > 0 Then
            If Not _locked Then SimpanSementara()
            TampilkanKompetensi(_currentKompIndex - 1)
        End If
    End Sub

    Private Sub btnLanjut_Click(sender As Object, e As EventArgs)
        If _current Is Nothing Then Return

        Dim k = _instrumen(_currentKompIndex)
        Dim belumJawab = k.Butir.Where(Function(b) Not _pilihan.ContainsKey(b.Id)).ToList()
        If belumJawab.Count > 0 AndAlso Not _locked Then
            FormHelper.ShowWarning("Masih ada " & belumJawab.Count & " butir pada " & k.Nama & " yang belum dijawab." & vbCrLf & vbCrLf &
                                   "Silakan lengkapi mulai dari nomor " & belumJawab(0).Nomor & " sebelum lanjut ke kompetensi berikutnya.", "Kompetensi Belum Lengkap")
            ScrollKeButir(belumJawab(0).Id)
            Return
        End If

        If Not _locked Then SimpanSementara()
        If _currentKompIndex < _instrumen.Count - 1 Then
            TampilkanKompetensi(_currentKompIndex + 1)
        End If
    End Sub

    Private Async Sub btnKirim_Click(sender As Object, e As EventArgs)
        If _current Is Nothing OrElse _locked OrElse _isSubmitting Then Return

        If _pilihan.Count < _total Then
            Dim kosong = CariButirKosong()
            Dim noKosong As Integer = If(kosong IsNot Nothing, kosong.Nomor, 1)
            If kosong IsNot Nothing Then
                For i As Integer = 0 To _instrumen.Count - 1
                    If _instrumen(i).Butir.Any(Function(b) b.Id = kosong.Id) Then
                        TampilkanKompetensi(i)
                        Exit For
                    End If
                Next
            End If

            FormHelper.ShowWarning("Masih ada " & (_total - _pilihan.Count) & " butir yang belum dijawab (mulai dari nomor " & noKosong & ")." & vbCrLf &
                                   "Semua kompetensi wajib dijawab lengkap sebelum evaluasi dikirim.", "Belum Lengkap")
            If kosong IsNot Nothing Then ScrollKeButir(kosong.Id)
            Return
        End If

        Dim namaDosenTarget As String = _current.NamaDosen
        If Not FormHelper.Confirm("Kirim evaluasi untuk " & namaDosenTarget & "?" & vbCrLf & vbCrLf &
                                  "Setelah dikirim, jawaban akan tersimpan permanen dan dihitung otomatis dengan Fuzzy Logic.", "Kirim Evaluasi") Then Return

        Dim targetPengampuanId As Long = _current.PengampuanId
        Dim snapshotPilihan As New Dictionary(Of Long, Integer)(_pilihan)
        Dim komentarText As String = KomentarSaatIni()

        _isSubmitting = True
        btnKirim.Enabled = False
        btnSebelumnya.Enabled = False
        btnKembali.Enabled = False
        flpTabs.Enabled = False
        pnlFormColumn.Enabled = False
        btnKirim.Text = "Mengirim..."
        Cursor = Cursors.WaitCursor

        Dim pesan As String = ""
        Try
            pesan = Await IsiEdomController.KirimAsync(targetPengampuanId, snapshotPilihan, komentarText)
        Catch ex As Exception
            pesan = "Terjadi kesalahan saat mengirim evaluasi: " & ex.Message
        Finally
            _isSubmitting = False
            If Not IsDisposed Then
                Cursor = Cursors.Default
                btnKirim.Text = "✓ Kirim Evaluasi"
                btnKirim.Enabled = True
                btnKembali.Enabled = True
                flpTabs.Enabled = True
                pnlFormColumn.Enabled = True
            End If
        End Try

        If IsDisposed Then Return

        If pesan <> "" Then
            ' Periksa apakah status evaluasi di database sebenarnya sudah berubah menjadi selesai (mis. gagal di tahap Fuzzy)
            Dim tugasTerbaru = IsiEdomController.GetTugasById(targetPengampuanId)
            If tugasTerbaru IsNot Nothing AndAlso tugasTerbaru.Status = "selesai" Then
                _locked = True
                _current.Status = "selesai"
                For Each card In _cardByButir.Values
                    card.IsLocked = True
                Next
                If _txtKomentar IsNot Nothing Then _txtKomentar.ReadOnly = True
            End If
            PerbaruiProgresDanTombol()
            FormHelper.ShowWarning(pesan, "Gagal Mengirim")
            Return
        End If

        FormHelper.ShowInfo("Evaluasi untuk " & namaDosenTarget & " berhasil dikirim! Terima kasih atas partisipasi Anda.", "Berhasil Dikirim")

        ' Langsung kembali ke halaman daftar dosen pengisian EDOM untuk memilih dosen lainnya
        _tugas = IsiEdomController.GetTugas()
        TampilkanDaftarDosen()
    End Sub

#End Region

#Region "Helper Progres & Auto-Simpan"

    Private Sub ScrollKeButir(butirId As Long)
        Dim qCard As QuestionRatingCard = Nothing
        If _cardByButir.TryGetValue(butirId, qCard) Then
            pnlFocusScroll.ScrollControlIntoView(qCard)
        End If
    End Sub

    Private Function HitungTerjawabKompetensi(k As KompetensiEdomDetailModel) As Integer
        Dim count As Integer = 0
        For Each b In k.Butir
            If _pilihan.ContainsKey(b.Id) Then count += 1
        Next
        Return count
    End Function

    Private Sub PerbaruiProgresDanTombol()
        If _current Is Nothing Then Return

        Dim totalTerjawab As Integer = _pilihan.Count
        Dim pct As Integer = If(_total > 0, CInt(Math.Round((totalTerjawab / CDbl(_total)) * 100.0)), 0)
        lblCounter.Text = String.Format("{0} / {1} Terisi", totalTerjawab, _total)
        lblPercent.Text = pct & "%"
        lblPercent.ForeColor = If(pct >= 100, Color.FromArgb(5, 150, 105), AppTheme.Primary)
        barFocusProgress.Percent = pct
        LayoutFocusTop()

        Dim k = If(_instrumen.Count > _currentKompIndex, _instrumen(_currentKompIndex), Nothing)
        If k IsNot Nothing AndAlso _lblKompBadge IsNot Nothing Then
            Dim jwbKomp As Integer = HitungTerjawabKompetensi(k)
            Dim fullKomp As Boolean = (jwbKomp >= k.Butir.Count AndAlso k.Butir.Count > 0)
            _lblKompBadge.Text = If(fullKomp, jwbKomp & "/" & k.Butir.Count & " Terisi ✓", jwbKomp & "/" & k.Butir.Count & " Terisi")
            _lblKompBadge.ForeColor = If(fullKomp, Color.FromArgb(21, 128, 61), AppTheme.Primary)
            Dim parentPill = TryCast(_lblKompBadge.Parent, RoundedPanel)
            If parentPill IsNot Nothing Then
                parentPill.BackColor = If(fullKomp, Color.FromArgb(220, 252, 231), Color.FromArgb(238, 245, 255))
            End If
        End If

        Dim isFirst As Boolean = (_currentKompIndex = 0)
        Dim isLast As Boolean = (_currentKompIndex >= _instrumen.Count - 1)

        btnSebelumnya.Visible = Not isFirst
        btnSebelumnya.Enabled = Not isFirst

        btnLanjut.Visible = Not isLast
        If Not isLast AndAlso _currentKompIndex + 1 < _instrumen.Count Then
            Dim nextName As String = _instrumen(_currentKompIndex + 1).Nama.Replace("Kompetensi ", "")
            btnLanjut.Text = "Lanjut ke " & nextName & " →"
        End If

        btnKirim.Visible = isLast AndAlso Not _locked
        btnKirim.Enabled = Not _locked

        If _locked Then
            lblFooterStatus.Text = "Evaluasi ini sudah dikirim permanen (mode baca)."
            lblFooterStatus.ForeColor = Color.FromArgb(21, 128, 61)
        Else
            lblFooterStatus.Text = String.Format("Langkah {0} dari {1}  •  Jawaban tersimpan otomatis", _currentKompIndex + 1, _instrumen.Count)
            lblFooterStatus.ForeColor = AppTheme.TextSecondary
        End If

        LayoutFocusBottom()
    End Sub

    Private Sub SimpanSementara()
        If _current IsNot Nothing AndAlso Not _locked AndAlso _pilihan.Count > 0 Then
            Try
                IsiEdomController.SimpanDraft(_current.PengampuanId, _pilihan, KomentarSaatIni())
            Catch
                ' Simpan sementara senyap agar tidak mengganggu proses pengisian
            End Try
        End If
    End Sub

    Private Function KomentarSaatIni() As String
        If _txtKomentar IsNot Nothing AndAlso Not _txtKomentar.IsDisposed Then
            _komentarDraft = _txtKomentar.Text
        End If
        Return If(_komentarDraft, "")
    End Function

    Private Function CariButirKosong() As ButirEdomDetailModel
        For Each k As KompetensiEdomDetailModel In _instrumen
            For Each b As ButirEdomDetailModel In k.Butir
                If Not _pilihan.ContainsKey(b.Id) Then Return b
            Next
        Next
        Return Nothing
    End Function

#End Region

#Region "Kontrol Progres Bar Tipis"

    Private Class SlimProgressBar
        Inherits Control

        Private _percent As Integer = 0

        Public Property Percent As Integer
            Get
                Return _percent
            End Get
            Set(value As Integer)
                Dim c As Integer = Math.Max(0, Math.Min(100, value))
                If _percent <> c Then
                    _percent = c
                    Invalidate()
                End If
            End Set
        End Property

        Public Sub New()
            SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.UserPaint Or
                     ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
            DoubleBuffered = True
            Height = 7
        End Sub

        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            Dim g = e.Graphics
            g.Clear(RoundedHelper.GetParentBackColor(Me, Color.White))
            RoundedHelper.HighQuality(g)

            Dim r As New Rectangle(0, 0, Math.Max(1, Width - 1), Math.Max(1, Height - 1))
            Dim rad As Integer = Math.Max(2, r.Height \ 2)

            Using pTrack = RoundedHelper.RoundedRectPath(r, rad)
                Using brTrack As New SolidBrush(Color.FromArgb(226, 232, 240))
                    g.FillPath(brTrack, pTrack)
                End Using
            End Using

            If _percent > 0 Then
                Dim fillW As Integer = Math.Max(rad * 2, CInt(Math.Round((_percent / 100.0) * r.Width)))
                fillW = Math.Min(r.Width, fillW)
                Dim rFill As New Rectangle(0, 0, fillW, r.Height)
                Dim fillCol As Color = If(_percent >= 100, Color.FromArgb(5, 150, 105), AppTheme.Primary)
                Using pFill = RoundedHelper.RoundedRectPath(rFill, rad)
                    Using brFill As New SolidBrush(fillCol)
                        g.FillPath(brFill, pFill)
                    End Using
                End Using
            End If
        End Sub
    End Class

    Private Sub IsiEdomPage_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

#End Region

End Class
