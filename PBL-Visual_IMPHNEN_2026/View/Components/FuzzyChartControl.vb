Imports System.Drawing.Drawing2D
Imports System.Globalization

''' <summary>
''' Kontrol grafik vektor (GDI+) untuk menampilkan kurva fungsi keanggotaan (Membership Function),
''' area agregasi inferensi Mamdani, dan garis defuzzifikasi centroid sesuai definisi FuzzyLengkap.py:
'''   Input  : [1,1,2], [1,2,3], [2,3,4], [3,4,5], [4,5,5]
'''   Output : [20,20,40], [20,40,60], [40,60,80], [60,80,100], [80,100,100]
''' </summary>
Public Class FuzzyChartControl
    Inherits Control

    Private Shared ReadOnly KategoriNames As String() = {
        "Sangat Kurang", "Kurang", "Cukup", "Baik", "Sangat Baik"
    }

    Private Shared ReadOnly KategoriColors As Color() = {
        Color.FromArgb(239, 68, 68),   ' Sangat Kurang - Rose/Red
        Color.FromArgb(249, 115, 22),  ' Kurang        - Orange
        Color.FromArgb(217, 159, 6),   ' Cukup         - Amber
        Color.FromArgb(14, 165, 233),  ' Baik          - Sky Blue
        Color.FromArgb(16, 185, 129)   ' Sangat Baik   - Emerald
    }

    ' Parameter trimf input [1..5] persis seperti FuzzyLengkap.py
    Private Shared ReadOnly InputMf As Double(,) = {
        {1.0, 1.0, 2.0},
        {1.0, 2.0, 3.0},
        {2.0, 3.0, 4.0},
        {3.0, 4.0, 5.0},
        {4.0, 5.0, 5.0}
    }

    ' Parameter trimf output [0..100] persis seperti FuzzyLengkap.py
    Private Shared ReadOnly OutputMf As Double(,) = {
        {20.0, 20.0, 40.0},
        {20.0, 40.0, 60.0},
        {40.0, 60.0, 80.0},
        {60.0, 80.0, 100.0},
        {80.0, 100.0, 100.0}
    }

    Private _title As String = "Kompetensi"
    Private _subtitle As String = ""
    Private _score As Double? = Nothing
    Private _category As String = "-"
    Private _activations(4) As Double
    Private _hasData As Boolean = False
    Private _isFinalChart As Boolean = False

    Public Sub New()
        SetStyle(ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.UserPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or
                 ControlStyles.ResizeRedraw Or
                 ControlStyles.SupportsTransparentBackColor, True)
        DoubleBuffered = True
        BackColor = Color.Transparent
        Font = New Font("Segoe UI", 9.0F, FontStyle.Regular)
        MinimumSize = New Size(320, 210)
    End Sub

    ''' <summary>
    ''' Mengisi data grafik untuk satu kompetensi tunggal (Pedagogik / Profesional / Kepribadian / Sosial).
    ''' Menggunakan 5 aturan 1-to-1 yang identik dengan FuzzyLengkap.py.
    ''' </summary>
    Public Sub SetCompetencyData(title As String,
                                 jumlahButir As Integer,
                                 rataInput As Double?,
                                 skorFuzzy As Double?,
                                 kategori As String)
        _title = title
        _isFinalChart = False
        Array.Clear(_activations, 0, _activations.Length)

        Dim hasInput As Boolean = rataInput.HasValue AndAlso rataInput.Value > 0
        Dim hasScore As Boolean = skorFuzzy.HasValue AndAlso skorFuzzy.Value > 0
        _hasData = hasInput OrElse hasScore

        If hasInput Then
            Dim r As Double = Math.Max(1.0, Math.Min(5.0, rataInput.Value))
            For i As Integer = 0 To 4
                _activations(i) = EvalTrimf(r, InputMf(i, 0), InputMf(i, 1), InputMf(i, 2))
            Next
            _subtitle = String.Format(CultureInfo.InvariantCulture,
                                      "Rata-rata input: {0:0.00} / 5.00  •  {1} butir", r, jumlahButir)
        Else
            _subtitle = String.Format("Belum ada jawaban mahasiswa  •  {0} butir", jumlahButir)
        End If

        If hasScore Then
            _score = Math.Max(0.0, Math.Min(100.0, skorFuzzy.Value))
        ElseIf hasInput Then
            _score = ComputeCentroid(_activations)
        Else
            _score = Nothing
        End If

        If _score.HasValue Then
            _category = If(String.IsNullOrWhiteSpace(kategori) OrElse kategori = "-",
                           FuzzyEngine.KategoriDariSkor100(_score.Value),
                           kategori.Trim())
        Else
            _category = "Belum Ada Data"
        End If

        Invalidate()
    End Sub

    ''' <summary>
    ''' Mengisi data grafik untuk Nilai Akhir EDOM gabungan 4 kompetensi
    ''' menggunakan 625 aturan berbobot (9, 8, 6, 4 / 27) yang identik dengan FuzzyLengkap.py.
    ''' </summary>
    Public Sub SetFinalEdomData(rataPed As Double?,
                                rataPro As Double?,
                                rataKep As Double?,
                                rataSos As Double?,
                                nilaiFuzzy As Double?,
                                kategori As String)
        _title = "Nilai Akhir EDOM (Gabungan 4 Kompetensi)"
        _isFinalChart = True
        Array.Clear(_activations, 0, _activations.Length)

        Dim hasInputs As Boolean = rataPed.HasValue AndAlso rataPed.Value > 0 AndAlso
                                   rataPro.HasValue AndAlso rataPro.Value > 0 AndAlso
                                   rataKep.HasValue AndAlso rataKep.Value > 0 AndAlso
                                   rataSos.HasValue AndAlso rataSos.Value > 0
        Dim hasScore As Boolean = nilaiFuzzy.HasValue AndAlso nilaiFuzzy.Value > 0
        _hasData = hasInputs OrElse hasScore

        If hasInputs Then
            Dim muPed = EvalInputMemberships(rataPed.Value)
            Dim muPro = EvalInputMemberships(rataPro.Value)
            Dim muKep = EvalInputMemberships(rataKep.Value)
            Dim muSos = EvalInputMemberships(rataSos.Value)

            ' Evaluasi seluruh 625 kombinasi aturan Mamdani sesuai bobot FuzzyLengkap.py (9, 8, 6, 4)
            For a As Integer = 0 To 4
                If muPed(a) <= 0 Then Continue For
                For b As Integer = 0 To 4
                    If muPro(b) <= 0 Then Continue For
                    Dim minAb As Double = Math.Min(muPed(a), muPro(b))
                    For c As Integer = 0 To 4
                        If muKep(c) <= 0 Then Continue For
                        Dim minAbc As Double = Math.Min(minAb, muKep(c))
                        For d As Integer = 0 To 4
                            If muSos(d) <= 0 Then Continue For
                            Dim firing As Double = Math.Min(minAbc, muSos(d))
                            Dim weightedScore As Double = (a * 9 + b * 8 + c * 6 + d * 4) / 27.0
                            Dim outIdx As Integer = Math.Max(0, Math.Min(4, CInt(Math.Floor(weightedScore + 0.5))))
                            If firing > _activations(outIdx) Then
                                _activations(outIdx) = firing
                            End If
                        Next
                    Next
                Next
            Next

            _subtitle = String.Format(CultureInfo.InvariantCulture,
                                      "Input (Ped {0:0.00} • Pro {1:0.00} • Kep {2:0.00} • Sos {3:0.00})  •  625 Aturan Mamdani",
                                      rataPed.Value, rataPro.Value, rataKep.Value, rataSos.Value)
        Else
            _subtitle = "Menunggu seluruh 4 kompetensi terisi untuk inferensi 625 aturan Mamdani"
        End If

        If hasScore Then
            _score = Math.Max(0.0, Math.Min(100.0, nilaiFuzzy.Value))
        ElseIf hasInputs Then
            _score = ComputeCentroid(_activations)
        Else
            _score = Nothing
        End If

        If _score.HasValue Then
            _category = If(String.IsNullOrWhiteSpace(kategori) OrElse kategori = "-",
                           FuzzyEngine.KategoriDariSkor100(_score.Value),
                           kategori.Trim())
        Else
            _category = "Belum Ada Data"
        End If

        Invalidate()
    End Sub

    Private Shared Function EvalInputMemberships(val As Double) As Double()
        Dim r As Double = Math.Max(1.0, Math.Min(5.0, val))
        Dim res(4) As Double
        For i As Integer = 0 To 4
            res(i) = EvalTrimf(r, InputMf(i, 0), InputMf(i, 1), InputMf(i, 2))
        Next
        Return res
    End Function

    Private Shared Function EvalTrimf(x As Double, a As Double, b As Double, c As Double) As Double
        If x < a OrElse x > c Then Return 0.0
        If Math.Abs(x - b) < 0.0000001 Then Return 1.0
        If x < b Then
            If Math.Abs(b - a) < 0.0000001 Then Return 1.0
            Return (x - a) / (b - a)
        Else
            If Math.Abs(c - b) < 0.0000001 Then Return 1.0
            Return (c - x) / (c - b)
        End If
    End Function

    Private Shared Function EvalAggregated(x As Double, activations As Double()) As Double
        Dim best As Double = 0.0
        For i As Integer = 0 To 4
            If activations(i) <= 0 Then Continue For
            Dim mf As Double = EvalTrimf(x, OutputMf(i, 0), OutputMf(i, 1), OutputMf(i, 2))
            Dim clipped As Double = Math.Min(activations(i), mf)
            If clipped > best Then best = clipped
        Next
        Return best
    End Function

    Private Shared Function ComputeCentroid(activations As Double()) As Double
        Dim num As Double = 0.0
        Dim den As Double = 0.0
        For x As Integer = 0 To 100
            Dim mu As Double = EvalAggregated(x, activations)
            num += x * mu
            den += mu
        Next
        If den <= 0.0000001 Then Return 0.0
        Return Math.Round(num / den, 2)
    End Function

    Protected Overrides Sub OnPaintBackground(pevent As PaintEventArgs)
        ' Dilukis penuh di OnPaint agar bebas flicker & sudut transparan bersih
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        Dim parentBg As Color = RoundedHelper.GetParentBackColor(Me, Color.FromArgb(245, 247, 250))
        g.Clear(parentBg)
        RoundedHelper.HighQuality(g)

        Dim cardRect As New Rectangle(0, 0, Math.Max(1, Width - 1), Math.Max(1, Height - 1))
        Dim radius As Integer = 10

        Using cardPath = RoundedHelper.RoundedRectPath(cardRect, radius)
            Using brCard As New SolidBrush(Color.White)
                g.FillPath(brCard, cardPath)
            End Using
            Dim borderCol As Color = If(_isFinalChart, Color.FromArgb(147, 197, 253), Color.FromArgb(226, 232, 240))
            Using penCard As New Pen(borderCol, If(_isFinalChart, 1.5F, 1.0F))
                g.DrawPath(penCard, cardPath)
            End Using
        End Using

        ' Garis aksen biru tipis di bagian atas kartu
        Using brAccent As New SolidBrush(If(_isFinalChart, AppTheme.Primary, Color.FromArgb(56, 132, 200)))
            Using clipPath = RoundedHelper.RoundedRectPath(cardRect, radius)
                Dim oldClip = g.Clip
                g.SetClip(clipPath)
                g.FillRectangle(brAccent, 0, 0, Width, 3)
                g.Clip = oldClip
            End Using
        End Using

        ' 1. Header Kartu (Judul, Subjudul, dan Badge Nilai/Kategori)
        Dim padX As Integer = 16
        Dim headerTop As Integer = 12
        Dim badgeText As String = If(_score.HasValue,
                                     String.Format(CultureInfo.InvariantCulture, "{0:0.00}% • {1}", _score.Value, _category),
                                     "Belum Ada Data")
        Dim badgeBg As Color
        Dim badgeFg As Color
        GetBadgeColors(_category, _score.HasValue, badgeBg, badgeFg)

        Dim badgeRect As Rectangle
        Using fBadge As New Font("Segoe UI", 8.5F, FontStyle.Bold)
            Dim bSz = TextRenderer.MeasureText(g, badgeText, fBadge, New Size(300, 30), TextFormatFlags.NoPadding)
            Dim bw As Integer = bSz.Width + 20
            Dim bh As Integer = 26
            badgeRect = New Rectangle(Width - padX - bw, headerTop + 2, bw, bh)
            Using brB As New SolidBrush(badgeBg)
                Using pB = RoundedHelper.RoundedRectPath(badgeRect, 13)
                    g.FillPath(brB, pB)
                End Using
            End Using
            TextRenderer.DrawText(g, badgeText, fBadge, badgeRect, badgeFg,
                                  TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPrefix)
        End Using

        Dim titleMaxW As Integer = Math.Max(80, badgeRect.Left - padX - 10)
        Using fTitle As New Font("Segoe UI", If(_isFinalChart, 10.5F, 9.75F), FontStyle.Bold)
            TextRenderer.DrawText(g, _title, fTitle, New Rectangle(padX, headerTop, titleMaxW, 20),
                                  AppTheme.Dark, TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPrefix)
        End Using
        Using fSub As New Font("Segoe UI", 8.0F, FontStyle.Regular)
            TextRenderer.DrawText(g, _subtitle, fSub, New Rectangle(padX, headerTop + 20, titleMaxW, 16),
                                  AppTheme.TextSecondary, TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPrefix)
        End Using

        ' 2. Area Plot Grafik Fuzzy
        Dim plotLeft As Integer = 44
        Dim plotRight As Integer = Width - 18
        Dim plotTop As Integer = 58
        Dim plotBottom As Integer = Height - 44
        If plotRight - plotLeft < 80 OrElse plotBottom - plotTop < 60 Then Return

        Dim plotRect As New Rectangle(plotLeft, plotTop, plotRight - plotLeft, plotBottom - plotTop)

        ' Latar belakang area plot yang sangat lembut
        Using brPlotBg As New SolidBrush(Color.FromArgb(248, 250, 252))
            g.FillRectangle(brPlotBg, plotRect)
        End Using

        ' Gridlines horizontal (μ = 0.0, 0.25, 0.5, 0.75, 1.0)
        Using penGrid As New Pen(Color.FromArgb(226, 232, 240), 1.0F) With {.DashStyle = DashStyle.Dot}
            Using fAxis As New Font("Segoe UI", 7.25F, FontStyle.Regular)
                For stepY As Integer = 0 To 4
                    Dim mu As Double = stepY * 0.25
                    Dim py As Single = MapY(mu, plotRect)
                    If stepY > 0 Then
                        g.DrawLine(penGrid, plotRect.Left, py, plotRect.Right, py)
                    End If
                    Dim lblY As String = mu.ToString("0.0", CultureInfo.InvariantCulture)
                    If stepY = 0 OrElse stepY = 2 OrElse stepY = 4 Then
                        TextRenderer.DrawText(g, lblY, fAxis,
                                              New Rectangle(4, CInt(py) - 8, plotLeft - 10, 16),
                                              Color.FromArgb(100, 116, 139),
                                              TextFormatFlags.Right Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPadding)
                    End If
                Next

                ' Gridlines vertikal (x = 0, 20, 40, 60, 80, 100)
                For xVal As Integer = 0 To 100 Step 20
                    Dim px As Single = MapX(xVal, plotRect)
                    If xVal > 0 AndAlso xVal < 100 Then
                        g.DrawLine(penGrid, px, plotRect.Top, px, plotRect.Bottom)
                    End If
                    TextRenderer.DrawText(g, xVal.ToString(), fAxis,
                                          New Rectangle(CInt(px) - 16, plotRect.Bottom + 3, 32, 14),
                                          Color.FromArgb(100, 116, 139),
                                          TextFormatFlags.HorizontalCenter Or TextFormatFlags.Top Or TextFormatFlags.NoPadding)
                Next
            End Using
        End Using

        ' 3. Area Arsir Agregasi Mamdani (di bawah kurva aktivasi)
        If _hasData Then
            Dim aggPts As New List(Of PointF)(103)
            aggPts.Add(New PointF(MapX(0, plotRect), plotRect.Bottom))
            For x As Integer = 0 To 100
                Dim mu As Double = EvalAggregated(x, _activations)
                aggPts.Add(New PointF(MapX(x, plotRect), MapY(mu, plotRect)))
            Next
            aggPts.Add(New PointF(MapX(100, plotRect), plotRect.Bottom))

            Using brAgg As New SolidBrush(Color.FromArgb(52, 0, 70, 132))
                g.FillPolygon(brAgg, aggPts.ToArray())
            End Using
            Using penAgg As New Pen(Color.FromArgb(180, 0, 70, 132), 1.6F)
                Dim linePts = aggPts.GetRange(1, 101).ToArray()
                g.DrawLines(penAgg, linePts)
            End Using
        End If

        ' 4. Gambar 5 Kurva Fungsi Keanggotaan Segitiga (Sangat Kurang .. Sangat Baik)
        For i As Integer = 0 To 4
            Dim a As Double = OutputMf(i, 0)
            Dim b As Double = OutputMf(i, 1)
            Dim c As Double = OutputMf(i, 2)
            Dim pts As PointF()

            If Math.Abs(a - b) < 0.0001 Then
                ' Bahu kiri [20, 20, 40] -> titik (20,0)-(20,1)-(40,0) sesuai fuzz.trimf
                pts = {
                    New PointF(MapX(a, plotRect), plotRect.Bottom),
                    New PointF(MapX(b, plotRect), plotRect.Top),
                    New PointF(MapX(c, plotRect), plotRect.Bottom)
                }
            ElseIf Math.Abs(b - c) < 0.0001 Then
                ' Bahu kanan [80, 100, 100] -> titik (80,0)-(100,1)-(100,0)
                pts = {
                    New PointF(MapX(a, plotRect), plotRect.Bottom),
                    New PointF(MapX(b, plotRect), plotRect.Top),
                    New PointF(MapX(c, plotRect), plotRect.Bottom)
                }
            Else
                pts = {
                    New PointF(MapX(a, plotRect), plotRect.Bottom),
                    New PointF(MapX(b, plotRect), plotRect.Top),
                    New PointF(MapX(c, plotRect), plotRect.Bottom)
                }
            End If

            Dim isActive As Boolean = _hasData AndAlso _activations(i) > 0.0001
            Dim penWidth As Single = If(isActive, 2.0F, 1.35F)
            Dim curveColor As Color = If(isActive, KategoriColors(i), Color.FromArgb(145, KategoriColors(i)))

            Using penMf As New Pen(curveColor, penWidth)
                penMf.LineJoin = LineJoin.Round
                g.DrawLines(penMf, pts)
            End Using
        Next

        ' Bingkai sumbu X & Y
        Using penAxis As New Pen(Color.FromArgb(148, 163, 184), 1.0F)
            g.DrawLine(penAxis, plotRect.Left, plotRect.Top, plotRect.Left, plotRect.Bottom)
            g.DrawLine(penAxis, plotRect.Left, plotRect.Bottom, plotRect.Right, plotRect.Bottom)
        End Using

        ' 5. Garis Vertikal Defuzzifikasi Centroid (Nilai Fuzzy)
        If _score.HasValue AndAlso _score.Value > 0 Then
            Dim cx As Single = MapX(_score.Value, plotRect)
            Using penCentroid As New Pen(Color.FromArgb(0, 43, 80), 2.2F) With {.DashStyle = DashStyle.Dash}
                g.DrawLine(penCentroid, cx, plotRect.Top, cx, plotRect.Bottom)
            End Using

            ' Titik penanda pada tinggi kurva agregasi di x = score
            Dim muAtScore As Double = If(_hasData, EvalAggregated(_score.Value, _activations), 0.5)
            Dim cy As Single = MapY(muAtScore, plotRect)
            Using brOuter As New SolidBrush(Color.White)
                g.FillEllipse(brOuter, cx - 5.5F, cy - 5.5F, 11.0F, 11.0F)
            End Using
            Using brInner As New SolidBrush(AppTheme.Primary)
                g.FillEllipse(brInner, cx - 3.8F, cy - 3.8F, 7.6F, 7.6F)
            End Using

            ' Label kecil nilai centroid di dekat puncak garis
            Dim tagText As String = String.Format(CultureInfo.InvariantCulture, "{0:0.00}%", _score.Value)
            Using fTag As New Font("Segoe UI", 7.5F, FontStyle.Bold)
                Dim tSz = TextRenderer.MeasureText(g, tagText, fTag, New Size(100, 20), TextFormatFlags.NoPadding)
                Dim tw As Integer = tSz.Width + 10
                Dim th As Integer = 17
                Dim tx As Integer = CInt(cx) - tw \ 2
                tx = Math.Max(plotRect.Left + 2, Math.Min(plotRect.Right - tw - 2, tx))
                Dim ty As Integer = plotRect.Top + 4
                Dim tagRect As New Rectangle(tx, ty, tw, th)
                Using brTag As New SolidBrush(Color.FromArgb(235, 0, 43, 80))
                    Using pTag = RoundedHelper.RoundedRectPath(tagRect, 4)
                        g.FillPath(brTag, pTag)
                    End Using
                End Using
                TextRenderer.DrawText(g, tagText, fTag, tagRect, Color.White,
                                      TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPrefix)
            End Using
        End If

        ' 6. Legenda Ringkas di Bawah Sumbu X
        DrawCompactLegend(g, plotRect.Left, Height - 20, Width - padX)
    End Sub

    Private Sub DrawCompactLegend(g As Graphics, startX As Integer, y As Integer, maxRight As Integer)
        Dim curX As Integer = startX
        Using fLeg As New Font("Segoe UI", 7.25F, FontStyle.Regular)
            For i As Integer = 0 To 4
                Dim label As String = KategoriNames(i)
                Dim lblSz = TextRenderer.MeasureText(g, label, fLeg, New Size(120, 16), TextFormatFlags.NoPadding)
                Dim itemW As Integer = 8 + 4 + lblSz.Width + 10
                If curX + itemW > maxRight Then Exit For

                Using brDot As New SolidBrush(KategoriColors(i))
                    g.FillEllipse(brDot, curX, y + 3, 7, 7)
                End Using
                TextRenderer.DrawText(g, label, fLeg, New Rectangle(curX + 10, y - 1, lblSz.Width + 4, 15),
                                      Color.FromArgb(71, 85, 105),
                                      TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPadding Or TextFormatFlags.NoPrefix)
                curX += itemW
            Next

            ' Tambahkan keterangan derajat keanggotaan aktif pada grafik Nilai Akhir (area lebar)
            If _isFinalChart AndAlso _hasData AndAlso curX + 140 < maxRight Then
                Dim activeParts As New List(Of String)()
                For i As Integer = 0 To 4
                    If _activations(i) > 0.005 Then
                        activeParts.Add(String.Format(CultureInfo.InvariantCulture, "μ({0})={1:0.00}", KategoriNames(i), _activations(i)))
                    End If
                Next
                If activeParts.Count > 0 Then
                    Dim infoText As String = "Aktivasi: " & String.Join("  •  ", activeParts)
                    TextRenderer.DrawText(g, infoText, fLeg,
                                          New Rectangle(curX + 6, y - 1, maxRight - curX - 6, 15),
                                          AppTheme.Primary,
                                          TextFormatFlags.Right Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPrefix)
                End If
            End If
        End Using
    End Sub

    Private Shared Function MapX(val As Double, rect As Rectangle) As Single
        Dim clamped As Double = Math.Max(0.0, Math.Min(100.0, val))
        Return CSng(rect.Left + (clamped / 100.0) * rect.Width)
    End Function

    Private Shared Function MapY(mu As Double, rect As Rectangle) As Single
        Dim clamped As Double = Math.Max(0.0, Math.Min(1.0, mu))
        Return CSng(rect.Bottom - clamped * rect.Height)
    End Function

    Private Shared Sub GetBadgeColors(kategori As String, hasScore As Boolean, ByRef bg As Color, ByRef fg As Color)
        If Not hasScore Then
            bg = Color.FromArgb(241, 245, 249)
            fg = Color.FromArgb(100, 116, 139)
            Return
        End If

        Select Case If(kategori, "").Trim().ToLowerInvariant()
            Case "sangat baik"
                bg = Color.FromArgb(220, 252, 231)
                fg = Color.FromArgb(21, 128, 61)
            Case "baik"
                bg = Color.FromArgb(224, 242, 254)
                fg = Color.FromArgb(3, 105, 161)
            Case "cukup"
                bg = Color.FromArgb(254, 243, 199)
                fg = Color.FromArgb(180, 83, 9)
            Case "kurang", "sangat kurang"
                bg = Color.FromArgb(254, 226, 226)
                fg = Color.FromArgb(185, 28, 28)
            Case Else
                bg = Color.FromArgb(238, 245, 255)
                fg = AppTheme.Primary
        End Select
    End Sub

End Class
