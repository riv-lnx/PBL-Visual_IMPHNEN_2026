''' <summary>
''' Bar bertingkat (stacked bar) dengan legenda di bawahnya.
''' Isi lewat kode:  bar.SetSegments(New SegmentItem("Layak", 14, AppTheme.Success), ...)
''' Tinggi kontrol yang disarankan: 50 px (bar + legenda).
''' </summary>
Public Class SegmentBar
    Inherits Control

    Private _segments As New List(Of SegmentItem)

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
    End Sub

    Public Sub SetSegments(ParamArray items() As SegmentItem)
        If items Is Nothing Then
            _segments = New List(Of SegmentItem)()
        Else
            _segments = items.Where(Function(s) s IsNot Nothing).ToList()
        End If
        Invalidate()
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        g.Clear(RoundedHelper.GetParentBackColor(Me, Color.White))
        If Width < 10 OrElse Height < 10 Then Return
        RoundedHelper.HighQuality(g)

        Dim barHeight As Integer = RoundedHelper.Px(Me, 10)
        DrawBar(g, barHeight)
        DrawLegend(g, barHeight)
    End Sub

    Private Sub DrawBar(g As Graphics, barHeight As Integer)
        Dim gap As Integer = RoundedHelper.Px(Me, 3)
        Dim visible As List(Of SegmentItem) = _segments.Where(Function(s) s.Value > 0).ToList()

        ' Belum ada data: gambar jalur kosong
        If visible.Count = 0 Then
            Using br As New SolidBrush(AppTheme.SurfaceMuted)
                RoundedHelper.FillRounded(g, br, New Rectangle(0, 0, Width, barHeight), barHeight \ 2)
            End Using
            Return
        End If

        Dim total As Double = visible.Sum(Function(s) s.Value)
        Dim available As Double = Math.Max(1.0, Width - gap * (visible.Count - 1))
        Dim x As Double = 0

        For Each seg As SegmentItem In visible
            Dim w As Double = available * seg.Value / total
            Dim r As New Rectangle(CInt(Math.Round(x)), 0, Math.Max(1, CInt(Math.Round(w))), barHeight)
            Using br As New SolidBrush(seg.SegmentColor)
                RoundedHelper.FillRounded(g, br, r, Math.Min(barHeight \ 2, r.Width \ 2))
            End Using
            x += w + gap
        Next
    End Sub

    Private Sub DrawLegend(g As Graphics, barHeight As Integer)
        Dim dot As Integer = RoundedHelper.Px(Me, 8)
        Dim textGap As Integer = RoundedHelper.Px(Me, 6)
        Dim itemGap As Integer = RoundedHelper.Px(Me, 20)
        Dim y As Integer = barHeight + RoundedHelper.Px(Me, 12)
        Dim lineHeight As Integer = Font.Height
        Dim flags As TextFormatFlags = TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPadding Or TextFormatFlags.NoPrefix
        Dim x As Integer = 0

        For Each seg As SegmentItem In _segments
            If x >= Width Then Exit For
            Dim text As String = If(seg.Label, "") & ": " & seg.Value.ToString("0")
            Dim textWidth As Integer = TextRenderer.MeasureText(text, Font, New Size(Integer.MaxValue, Integer.MaxValue), flags).Width

            Using br As New SolidBrush(seg.SegmentColor)
                g.FillEllipse(br, x, y + (lineHeight - dot) \ 2, dot, dot)
            End Using

            Dim availW As Integer = Math.Max(0, Width - (x + dot + textGap))
            If availW > 0 Then
                TextRenderer.DrawText(g, text, Font, New Rectangle(x + dot + textGap, y, Math.Min(textWidth + 2, availW), lineHeight),
                                      AppTheme.TextSecondary, flags Or TextFormatFlags.EndEllipsis)
            End If
            x += dot + textGap + textWidth + itemGap
        Next
    End Sub

End Class

''' <summary>Satu segmen pada SegmentBar.</summary>
Public Class SegmentItem
    Public Property Label As String
    Public Property Value As Double
    Public Property SegmentColor As Color

    Public Sub New(label As String, value As Double, segmentColor As Color)
        Me.Label = label
        Me.Value = value
        Me.SegmentColor = segmentColor
    End Sub
End Class