Imports System.ComponentModel
Imports System.Drawing.Drawing2D

''' <summary>
''' Komponen visual bilah penilaian kompetensi EDOM (Pedagogik, Profesional, Kepribadian, Sosial).
''' Menampilkan nama kompetensi, skor numerik, predikat/persentase, dan bar progress membulat yang elegan.
''' </summary>
Public Class CompetencyRatingBar
    Inherits Control

    Private _title As String = "Kompetensi"
    Private _score As Double = 0.0
    Private _maxScore As Double = 5.0
    Private _barColor As Color = Color.Empty

    <Category("CompetencyRatingBar"), DefaultValue("Kompetensi")>
    Public Property Title As String
        Get
            Return _title
        End Get
        Set(value As String)
            _title = value
            Invalidate()
        End Set
    End Property

    <Category("CompetencyRatingBar"), DefaultValue(0.0)>
    Public Property Score As Double
        Get
            Return _score
        End Get
        Set(value As Double)
            _score = Math.Max(0.0, Math.Min(_maxScore, value))
            Invalidate()
        End Set
    End Property

    <Category("CompetencyRatingBar"), DefaultValue(5.0)>
    Public Property MaxScore As Double
        Get
            Return _maxScore
        End Get
        Set(value As Double)
            If value > 0 Then _maxScore = value
            Invalidate()
        End Set
    End Property

    <Category("CompetencyRatingBar"), DefaultValue(GetType(Color), "Empty")>
    Public Property BarColor As Color
        Get
            Return _barColor
        End Get
        Set(value As Color)
            _barColor = value
            Invalidate()
        End Set
    End Property

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
        Height = 48
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        g.Clear(If(Parent IsNot Nothing, Parent.BackColor, Color.White))
        If Width < 10 OrElse Height < 10 Then Return
        RoundedHelper.HighQuality(g)

        Dim barH As Integer = RoundedHelper.Px(Me, 8)
        Dim barY As Integer = Height - barH - RoundedHelper.Px(Me, 4)
        Dim percent As Double = If(_maxScore > 0, (_score / _maxScore) * 100.0, 0.0)

        ' Warna bar
        Dim activeColor As Color = _barColor
        If activeColor = Color.Empty Then
            If _score >= 4.5 Then
                activeColor = Color.FromArgb(21, 128, 61)   ' Emerald Green
            ElseIf _score >= 3.75 Then
                activeColor = Color.FromArgb(0, 102, 204)   ' Royal Blue
            ElseIf _score >= 3.0 Then
                activeColor = Color.FromArgb(217, 119, 6)   ' Amber
            ElseIf _score > 0 Then
                activeColor = Color.FromArgb(220, 53, 69)   ' Danger
            Else
                activeColor = Color.FromArgb(148, 163, 184) ' Slate
            End If
        End If

        ' Judul di kiri atas
        Using fTitle As New Font(Font.FontFamily, 9.0F, FontStyle.Bold)
            TextRenderer.DrawText(g, _title, fTitle, New Rectangle(0, 0, Width \ 2, barY), AppTheme.TextDark,
                                  TextFormatFlags.Left Or TextFormatFlags.Top Or TextFormatFlags.NoPadding)
        End Using

        ' Nilai skor dan persentase di kanan atas
        Dim scoreText As String = If(_score > 0, _score.ToString("0.00") & " / " & _maxScore.ToString("0.0") & "  (" & percent.ToString("0") & "%)", "- / " & _maxScore.ToString("0.0"))
        Using fScore As New Font(Font.FontFamily, 9.0F, FontStyle.Bold)
            TextRenderer.DrawText(g, scoreText, fScore, New Rectangle(Width \ 2, 0, Width \ 2, barY), activeColor,
                                  TextFormatFlags.Right Or TextFormatFlags.Top Or TextFormatFlags.NoPadding)
        End Using

        ' Track latar belakang bar
        Dim trackRect As New Rectangle(0, barY, Width, barH)
        Using brTrack As New SolidBrush(Color.FromArgb(241, 245, 249))
            RoundedHelper.FillRounded(g, brTrack, trackRect, barH \ 2)
        End Using

        ' Isi bar progres
        Dim fillW As Integer = CInt(Math.Round(Width * (percent / 100.0)))
        If fillW > 0 Then
            fillW = Math.Max(barH, Math.Min(Width, fillW))
            Dim fillRect As New Rectangle(0, barY, fillW, barH)
            Using brFill As New SolidBrush(activeColor)
                RoundedHelper.FillRounded(g, brFill, fillRect, barH \ 2)
            End Using
        End If
    End Sub

End Class
