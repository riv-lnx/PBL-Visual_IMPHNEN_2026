Imports System.Drawing.Drawing2D

''' <summary>
''' Kartu butir pertanyaan EDOM bergaya website modern (mengikuti referensi):
'''   - Baris atas : badge nomor ("01", "02", ...) + teks pertanyaan lengkap yang wrap rapi.
'''   - Baris bawah: 5 kartu pilihan nilai sejajar penuh (1 Sangat Kurang .. 5 Sangat Baik).
''' Dilukis dengan GDI+ DoubleBuffered agar bebas flicker, responsif, dan sangat ringan saat scroll.
''' </summary>
Public Class QuestionRatingCard
    Inherits Control

    Public Event RatingSelected(butirId As Long, nilai As Integer)

    Private Shared ReadOnly SkalaLabels As String() = {
        "Sangat Kurang", "Kurang", "Cukup", "Baik", "Sangat Baik"
    }

    Private _butirId As Long
    Private _nomor As Integer
    Private _pertanyaan As String = ""
    Private _selectedValue As Integer = 0
    Private _hoverOption As Integer = 0
    Private _isLocked As Boolean = False
    Private _tileRects(4) As Rectangle

    Public Property ButirId As Long
        Get
            Return _butirId
        End Get
        Set(value As Long)
            _butirId = value
        End Set
    End Property

    Public Property Nomor As Integer
        Get
            Return _nomor
        End Get
        Set(value As Integer)
            _nomor = value
            Invalidate()
        End Set
    End Property

    Public Property Pertanyaan As String
        Get
            Return _pertanyaan
        End Get
        Set(value As String)
            _pertanyaan = If(value, "")
            RecalculateHeight()
            Invalidate()
        End Set
    End Property

    Public Property SelectedValue As Integer
        Get
            Return _selectedValue
        End Get
        Set(value As Integer)
            Dim clamped As Integer = Math.Max(0, Math.Min(5, value))
            If _selectedValue <> clamped Then
                _selectedValue = clamped
                Invalidate()
            End If
        End Set
    End Property

    Public Property IsLocked As Boolean
        Get
            Return _isLocked
        End Get
        Set(value As Boolean)
            _isLocked = value
            Invalidate()
        End Set
    End Property

    Public Sub New()
        SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.UserPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw Or
                 ControlStyles.SupportsTransparentBackColor, True)
        DoubleBuffered = True
        BackColor = Color.Transparent
        Font = New Font("Segoe UI", 9.5F, FontStyle.Regular)
        Height = 114
    End Sub

    Public Sub RecalculateHeight()
        Dim availW As Integer = Math.Max(260, Width - 74)
        Dim textH As Integer = 22
        Using fQ As New Font("Segoe UI", 9.5F, FontStyle.Regular)
            Dim measured = TextRenderer.MeasureText(_pertanyaan, fQ, New Size(availW, 400),
                                                    TextFormatFlags.WordBreak Or TextFormatFlags.NoPrefix)
            textH = Math.Max(22, measured.Height)
        End Using
        Dim targetH As Integer = 16 + textH + 14 + 54 + 16
        If Height <> targetH Then
            Height = targetH
        End If
    End Sub

    Protected Overrides Sub OnResize(e As EventArgs)
        MyBase.OnResize(e)
        RecalculateHeight()
        ComputeTileRects()
    End Sub

    Private Sub ComputeTileRects()
        Dim padX As Integer = 16
        Dim gap As Integer = 10
        Dim tileH As Integer = 54
        Dim tileY As Integer = Height - 16 - tileH
        Dim totalW As Integer = Math.Max(200, Width - padX * 2)
        Dim tileW As Integer = (totalW - (gap * 4)) \ 5

        For i As Integer = 0 To 4
            Dim x As Integer = padX + i * (tileW + gap)
            Dim w As Integer = If(i = 4, (padX + totalW) - x, tileW)
            _tileRects(i) = New Rectangle(x, tileY, w, tileH)
        Next
    End Sub

    Protected Overrides Sub OnMouseMove(e As MouseEventArgs)
        MyBase.OnMouseMove(e)
        If _isLocked Then
            Cursor = Cursors.Default
            Return
        End If

        Dim hit As Integer = 0
        For i As Integer = 0 To 4
            If _tileRects(i).Contains(e.Location) Then
                hit = i + 1
                Exit For
            End If
        Next

        Cursor = If(hit > 0, Cursors.Hand, Cursors.Default)
        If _hoverOption <> hit Then
            _hoverOption = hit
            Invalidate()
        End If
    End Sub

    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        MyBase.OnMouseLeave(e)
        If _hoverOption <> 0 Then
            _hoverOption = 0
            Invalidate()
        End If
        Cursor = Cursors.Default
    End Sub

    Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
        MyBase.OnMouseDown(e)
        If _isLocked OrElse e.Button <> MouseButtons.Left Then Return

        For i As Integer = 0 To 4
            If _tileRects(i).Contains(e.Location) Then
                Dim val As Integer = i + 1
                If _selectedValue <> val Then
                    _selectedValue = val
                    Invalidate()
                    RaiseEvent RatingSelected(_butirId, val)
                End If
                Exit For
            End If
        Next
    End Sub

    Protected Overrides Sub OnPaintBackground(pevent As PaintEventArgs)
        ' Dilukis penuh di OnPaint agar bebas flicker & sudut transparan bersih
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g = e.Graphics
        Dim parentBg As Color = RoundedHelper.GetParentBackColor(Me, Color.White)
        g.Clear(parentBg)
        RoundedHelper.HighQuality(g)

        ComputeTileRects()

        Dim answered As Boolean = (_selectedValue > 0)
        Dim cardRect As New Rectangle(0, 0, Math.Max(1, Width - 1), Math.Max(1, Height - 1))

        Dim cardBg As Color = If(answered, Color.FromArgb(248, 251, 255), Color.White)
        Dim cardBorder As Color = If(answered, Color.FromArgb(147, 197, 253), Color.FromArgb(226, 232, 240))

        Using cardPath = RoundedHelper.RoundedRectPath(cardRect, 10)
            Using brCard As New SolidBrush(cardBg)
                g.FillPath(brCard, cardPath)
            End Using
            Using penCard As New Pen(cardBorder, 1.0F)
                g.DrawPath(penCard, cardPath)
            End Using
        End Using

        ' Badge nomor butir ("01", "02", ...)
        Dim numRect As New Rectangle(16, 15, 28, 22)
        Dim numBg As Color = If(answered, Color.FromArgb(219, 234, 254), Color.FromArgb(238, 245, 255))
        Using brNum As New SolidBrush(numBg)
            Using pNum = RoundedHelper.RoundedRectPath(numRect, 6)
                g.FillPath(brNum, pNum)
            End Using
        End Using
        Using fNum As New Font("Segoe UI", 8.0F, FontStyle.Bold)
            TextRenderer.DrawText(g, _nomor.ToString("00"), fNum, numRect, AppTheme.Primary,
                                  TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPadding)
        End Using

        ' Teks pertanyaan
        Dim qTop As Integer = 15
        Dim qBottom As Integer = _tileRects(0).Top - 10
        Dim qRect As New Rectangle(54, qTop, Math.Max(100, Width - 70), Math.Max(22, qBottom - qTop))
        Using fQ As New Font("Segoe UI", 9.5F, FontStyle.Regular)
            TextRenderer.DrawText(g, _pertanyaan, fQ, qRect, Color.FromArgb(15, 23, 42),
                                  TextFormatFlags.Left Or TextFormatFlags.Top Or TextFormatFlags.WordBreak Or TextFormatFlags.NoPrefix)
        End Using

        ' 5 Kartu pilihan skor (1..5)
        Using fScore As New Font("Segoe UI", 10.0F, FontStyle.Bold)
            Using fLbl As New Font("Segoe UI", 7.75F, FontStyle.Regular)
                For i As Integer = 0 To 4
                    Dim optVal As Integer = i + 1
                    Dim r As Rectangle = _tileRects(i)
                    Dim isSel As Boolean = (_selectedValue = optVal)
                    Dim isHov As Boolean = (Not _isLocked AndAlso _hoverOption = optVal AndAlso Not isSel)

                    Dim bgCol As Color
                    Dim bdCol As Color
                    Dim numCol As Color
                    Dim lblCol As Color

                    If isSel Then
                        bgCol = AppTheme.Primary
                        bdCol = AppTheme.Primary
                        numCol = Color.White
                        lblCol = Color.FromArgb(224, 242, 254)
                    ElseIf isHov Then
                        bgCol = Color.FromArgb(238, 245, 255)
                        bdCol = Color.FromArgb(147, 197, 253)
                        numCol = AppTheme.Primary
                        lblCol = AppTheme.Primary
                    Else
                        bgCol = Color.FromArgb(248, 250, 252)
                        bdCol = Color.FromArgb(226, 232, 240)
                        numCol = Color.FromArgb(30, 41, 59)
                        lblCol = Color.FromArgb(100, 116, 139)
                    End If

                    Using pTile = RoundedHelper.RoundedRectPath(r, 8)
                        Using brTile As New SolidBrush(bgCol)
                            g.FillPath(brTile, pTile)
                        End Using
                        Using penTile As New Pen(bdCol, If(isSel, 1.5F, 1.0F))
                            g.DrawPath(penTile, pTile)
                        End Using
                    End Using

                    Dim numBox As New Rectangle(r.X, r.Y + 7, r.Width, 21)
                    Dim lblBox As New Rectangle(r.X + 2, r.Y + 28, r.Width - 4, 18)

                    TextRenderer.DrawText(g, optVal.ToString(), fScore, numBox, numCol,
                                          TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPadding)
                    TextRenderer.DrawText(g, SkalaLabels(i), fLbl, lblBox, lblCol,
                                          TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPrefix)
                Next
            End Using
        End Using
    End Sub

End Class
