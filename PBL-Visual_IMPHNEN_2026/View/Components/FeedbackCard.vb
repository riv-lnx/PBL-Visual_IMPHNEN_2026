Imports System.ComponentModel
Imports System.Drawing.Drawing2D

''' <summary>
''' Komponen kartu modern untuk menampilkan ulasan, saran, dan kritik anonim mahasiswa
''' terhadap dosen dan mata kuliah secara rapi dan estetis.
''' </summary>
Public Class FeedbackCard
    Inherits Control

    Private _komentar As String = ""
    Private _mataKuliah As String = ""
    Private _kelas As String = ""
    Private _tanggal As String = ""

    <Category("FeedbackCard"), DefaultValue("")>
    Public Property Komentar As String
        Get
            Return _komentar
        End Get
        Set(value As String)
            _komentar = value
            AdjustHeight()
            Invalidate()
        End Set
    End Property

    <Category("FeedbackCard"), DefaultValue("")>
    Public Property MataKuliah As String
        Get
            Return _mataKuliah
        End Get
        Set(value As String)
            _mataKuliah = value
            Invalidate()
        End Set
    End Property

    <Category("FeedbackCard"), DefaultValue("")>
    Public Property Kelas As String
        Get
            Return _kelas
        End Get
        Set(value As String)
            _kelas = value
            Invalidate()
        End Set
    End Property

    <Category("FeedbackCard"), DefaultValue("")>
    Public Property Tanggal As String
        Get
            Return _tanggal
        End Get
        Set(value As String)
            _tanggal = value
            Invalidate()
        End Set
    End Property

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
        Dock = DockStyle.Top
        Height = 100
        Margin = New Padding(0, 0, 0, 10)
    End Sub

    Private Sub AdjustHeight()
        If Width <= 0 Then Return
        Dim padX As Integer = RoundedHelper.Px(Me, 20)
        Dim padTop As Integer = RoundedHelper.Px(Me, 46)
        Dim textW As Integer = Math.Max(50, Width - padX * 2 - RoundedHelper.Px(Me, 30))

        Using f As New Font(Font.FontFamily, 9.5F, FontStyle.Regular)
            Dim size = TextRenderer.MeasureText(_komentar, f, New Size(textW, Integer.MaxValue),
                                                 TextFormatFlags.WordBreak Or TextFormatFlags.TextBoxControl Or TextFormatFlags.NoPrefix)
            Dim targetH As Integer = Math.Max(RoundedHelper.Px(Me, 85), padTop + size.Height + RoundedHelper.Px(Me, 18))
            If Height <> targetH Then Height = targetH
        End Using
    End Sub

    Protected Overrides Sub OnResize(e As EventArgs)
        MyBase.OnResize(e)
        AdjustHeight()
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        g.Clear(RoundedHelper.GetParentBackColor(Me, Color.White))
        If Width < 20 OrElse Height < 20 Then Return
        RoundedHelper.HighQuality(g)

        Dim cardRect As New Rectangle(0, 0, Width - 1, Height - 1)
        Dim cornerRad As Integer = RoundedHelper.Px(Me, 8)

        ' Background & Border
        Using brCard As New SolidBrush(Color.White)
            RoundedHelper.FillRounded(g, brCard, cardRect, cornerRad)
        End Using
        Using penBorder As New Pen(Color.FromArgb(226, 230, 235), 1)
            Using path = RoundedHelper.RoundedRectPath(cardRect, cornerRad)
                g.DrawPath(penBorder, path)
            End Using
        End Using

        ' Strip samping kiri sebagai aksen lembut
        Using brLeft As New SolidBrush(Color.FromArgb(0, 70, 132))
            Using pathLeft = RoundedHelper.RoundedRectPath(New Rectangle(0, 0, RoundedHelper.Px(Me, 4), Height - 1), 2)
                g.FillPath(brLeft, pathLeft)
            End Using
        End Using

        ' Icon kutip / tanda petik
        Using fQuote As New Font("Georgia", 22.0F, FontStyle.Bold)
            TextRenderer.DrawText(g, ChrW(&H201C).ToString(), fQuote,
                                  New Rectangle(RoundedHelper.Px(Me, 14), RoundedHelper.Px(Me, 10), RoundedHelper.Px(Me, 24), RoundedHelper.Px(Me, 28)),
                                  Color.FromArgb(186, 215, 242),
                                  TextFormatFlags.Left Or TextFormatFlags.Top Or TextFormatFlags.NoPadding)
        End Using

        ' Header pill info (Mata kuliah & Kelas)
        Dim infoPill As String = "Mahasiswa"
        If Not String.IsNullOrEmpty(_kelas) Then infoPill &= " • Kelas " & _kelas
        If Not String.IsNullOrEmpty(_mataKuliah) Then infoPill &= " • " & _mataKuliah

        Using fHeader As New Font(Font.FontFamily, 8.5F, FontStyle.Bold)
            Dim headerW As Integer = Math.Max(20, Width - RoundedHelper.Px(Me, 180))
            TextRenderer.DrawText(g, infoPill, fHeader,
                                  New Rectangle(RoundedHelper.Px(Me, 42), RoundedHelper.Px(Me, 14), headerW, RoundedHelper.Px(Me, 20)),
                                  Color.FromArgb(71, 85, 105),
                                  TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPrefix)
        End Using

        ' Tanggal di kanan atas
        If Not String.IsNullOrEmpty(_tanggal) Then
            Using fDate As New Font(Font.FontFamily, 8.0F, FontStyle.Regular)
                TextRenderer.DrawText(g, _tanggal, fDate,
                                      New Rectangle(Width - RoundedHelper.Px(Me, 160), RoundedHelper.Px(Me, 14), RoundedHelper.Px(Me, 144), RoundedHelper.Px(Me, 20)),
                                      Color.FromArgb(148, 163, 184),
                                      TextFormatFlags.Right Or TextFormatFlags.VerticalCenter)
            End Using
        End If

        ' Garis pembatas tipis di bawah header
        Using penDivider As New Pen(Color.FromArgb(241, 245, 249), 1)
            g.DrawLine(penDivider, RoundedHelper.Px(Me, 42), RoundedHelper.Px(Me, 36), Width - RoundedHelper.Px(Me, 16), RoundedHelper.Px(Me, 36))
        End Using

        ' Isi Komentar
        Dim textY As Integer = RoundedHelper.Px(Me, 44)
        Dim textW As Integer = Math.Max(20, Width - RoundedHelper.Px(Me, 58))
        Dim textH As Integer = Math.Max(20, Height - textY - RoundedHelper.Px(Me, 12))

        Using fBody As New Font(Font.FontFamily, 9.25F, FontStyle.Regular)
            TextRenderer.DrawText(g, _komentar, fBody,
                                  New Rectangle(RoundedHelper.Px(Me, 42), textY, textW, textH),
                                  AppTheme.TextDark,
                                  TextFormatFlags.Left Or TextFormatFlags.Top Or TextFormatFlags.WordBreak Or TextFormatFlags.NoPrefix)
        End Using
    End Sub

End Class
