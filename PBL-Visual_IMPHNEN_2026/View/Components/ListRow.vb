Imports System.ComponentModel

''' <summary>Jenis lencana status. Selalu tampil bersama teks, tidak hanya warna.</summary>
Public Enum BadgeKind
    None
    Success
    Warning
    Info
    Danger
End Enum

''' <summary>
''' Satu baris daftar: [kotak tanggal opsional] judul + subjudul, [lencana status] di kanan.
''' Dibuat lewat kode dan dimasukkan ke panel dengan FormHelper.FillRows.
''' </summary>
Public Class ListRow
    Inherits Control

    ''' <summary>Tinggi baris pada 96 DPI. Skala DPI diterapkan oleh FormHelper.FillRows.</summary>
    Public Const DefaultRowHeight As Integer = 60

    Private _title As String = ""
    Private _subtitle As String = ""
    Private _badgeText As String = ""
    Private _badgeStyle As BadgeKind = BadgeKind.None
    Private _dayText As String = ""
    Private _monthText As String = ""
    Private _hover As Boolean = False

    <Category("ListRow"), DefaultValue("")>
    Public Property Title As String
        Get
            Return _title
        End Get
        Set(value As String)
            _title = value
            Invalidate()
        End Set
    End Property

    <Category("ListRow"), DefaultValue("")>
    Public Property Subtitle As String
        Get
            Return _subtitle
        End Get
        Set(value As String)
            _subtitle = value
            Invalidate()
        End Set
    End Property

    <Category("ListRow"), DefaultValue("")>
    Public Property BadgeText As String
        Get
            Return _badgeText
        End Get
        Set(value As String)
            _badgeText = value
            Invalidate()
        End Set
    End Property

    <Category("ListRow"), DefaultValue(GetType(BadgeKind), "None")>
    Public Property BadgeStyle As BadgeKind
        Get
            Return _badgeStyle
        End Get
        Set(value As BadgeKind)
            _badgeStyle = value
            Invalidate()
        End Set
    End Property

    <Category("ListRow"), DefaultValue(""), Description("Isi untuk menampilkan kotak tanggal di kiri")>
    Public Property DayText As String
        Get
            Return _dayText
        End Get
        Set(value As String)
            _dayText = value
            Invalidate()
        End Set
    End Property

    <Category("ListRow"), DefaultValue("")>
    Public Property MonthText As String
        Get
            Return _monthText
        End Get
        Set(value As String)
            _monthText = value
            Invalidate()
        End Set
    End Property

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        g.Clear(If(Parent IsNot Nothing, Parent.BackColor, Color.White))
        If Width < 10 OrElse Height < 10 Then Return
        RoundedHelper.HighQuality(g)

        ' Highlight latar saat di-hover (jika baris interaktif)
        If _hover AndAlso Cursor = Cursors.Hand Then
            Using brHover As New SolidBrush(Color.FromArgb(244, 247, 251))
                RoundedHelper.FillRounded(g, brHover, New Rectangle(2, 2, Width - 4, Height - 4), RoundedHelper.Px(Me, 6))
            End Using
        End If

        ' Garis tipis di atas baris
        Using pen As New Pen(AppTheme.Border)
            g.DrawLine(pen, 0, 0, Width, 0)
        End Using

        Dim textX As Integer = RoundedHelper.Px(Me, 6)
        If _dayText <> "" Then textX = DrawDateBox(g)

        Dim badgeWidth As Integer = 0
        If _badgeText <> "" Then badgeWidth = DrawBadge(g)

        ' Ikon panah panah kanan jika interaktif
        If Cursor = Cursors.Hand Then
            Dim arrowX As Integer = Width - RoundedHelper.Px(Me, 18)
            Dim arrowY As Integer = (Height - Font.Height) \ 2
            Using fArrow As New Font("Arial", 10.0F, FontStyle.Bold)
                TextRenderer.DrawText(g, ChrW(&H203A).ToString(), fArrow,
                                      New Rectangle(arrowX, arrowY, RoundedHelper.Px(Me, 14), Font.Height),
                                      If(_hover, AppTheme.Primary, Color.FromArgb(180, 190, 200)),
                                      TextFormatFlags.Right Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPadding)
            End Using
        End If

        DrawTexts(g, textX, badgeWidth)
    End Sub

    Protected Overrides Sub OnMouseEnter(e As EventArgs)
        _hover = True
        If Cursor = Cursors.Hand Then Invalidate()
        MyBase.OnMouseEnter(e)
    End Sub

    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        _hover = False
        If Cursor = Cursors.Hand Then Invalidate()
        MyBase.OnMouseLeave(e)
    End Sub

    ''' <summary>Gambar kotak tanggal. Mengembalikan posisi X awal teks.</summary>
    Private Function DrawDateBox(g As Graphics) As Integer
        Dim box As Integer = RoundedHelper.Px(Me, 44)
        Dim boxRect As New Rectangle(0, (Height - box) \ 2, box, box)
        Dim center As TextFormatFlags = TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPadding

        Using br As New SolidBrush(AppTheme.SurfaceMuted)
            RoundedHelper.FillRounded(g, br, boxRect, RoundedHelper.Px(Me, 8))
        End Using

        Using fd As New Font(Font.FontFamily, Font.SizeInPoints + 1.5F, FontStyle.Bold)
            TextRenderer.DrawText(g, _dayText, fd,
                                  New Rectangle(boxRect.X, boxRect.Y + RoundedHelper.Px(Me, 3), box, RoundedHelper.Px(Me, 22)),
                                  AppTheme.TextDark, center)
        End Using
        Using fm As New Font(Font.FontFamily, Font.SizeInPoints - 1.0F)
            TextRenderer.DrawText(g, _monthText, fm,
                                  New Rectangle(boxRect.X, boxRect.Y + RoundedHelper.Px(Me, 25), box, RoundedHelper.Px(Me, 14)),
                                  AppTheme.TextSecondary, center)
        End Using

        Return box + RoundedHelper.Px(Me, 12)
    End Function

    ''' <summary>Gambar lencana di kanan. Mengembalikan lebarnya.</summary>
    Private Function DrawBadge(g As Graphics) As Integer
        Dim back As Color
        Dim fore As Color
        GetBadgeColors(_badgeStyle, back, fore)

        Using fb As New Font(Font.FontFamily, Font.SizeInPoints - 1.0F)
            Dim textW As Integer = TextRenderer.MeasureText(_badgeText, fb, New Size(Integer.MaxValue, Integer.MaxValue),
                                                            TextFormatFlags.NoPadding).Width
            Dim w As Integer = textW + RoundedHelper.Px(Me, 20)
            Dim h As Integer = RoundedHelper.Px(Me, 22)
            Dim r As New Rectangle(Width - w, (Height - h) \ 2, w, h)

            Using br As New SolidBrush(back)
                RoundedHelper.FillRounded(g, br, r, RoundedHelper.Px(Me, 6))
            End Using
            TextRenderer.DrawText(g, _badgeText, fb, r, fore,
                                  TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPadding)
            Return w
        End Using
    End Function

    Private Sub DrawTexts(g As Graphics, textX As Integer, badgeWidth As Integer)
        Dim rightGap As Integer = If(badgeWidth > 0, badgeWidth + RoundedHelper.Px(Me, 28), RoundedHelper.Px(Me, 24))
        Dim w As Integer = Math.Max(0, Width - textX - rightGap)
        Dim lineH As Integer = Font.Height + 1
        Dim y As Integer = (Height - (lineH * 2 + RoundedHelper.Px(Me, 2))) \ 2
        Dim flags As TextFormatFlags = TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or
                                       TextFormatFlags.NoPadding Or TextFormatFlags.EndEllipsis

        Using ft As New Font(Font, FontStyle.Bold)
            TextRenderer.DrawText(g, _title, ft, New Rectangle(textX, y, w, lineH), AppTheme.TextDark, flags)
        End Using
        TextRenderer.DrawText(g, _subtitle, Font, New Rectangle(textX, y + lineH + RoundedHelper.Px(Me, 2), w, lineH),
                              AppTheme.TextSecondary, flags)
    End Sub

    Private Shared Sub GetBadgeColors(kind As BadgeKind, ByRef back As Color, ByRef fore As Color)
        Select Case kind
            Case BadgeKind.Success
                back = AppTheme.BadgeSuccessBack : fore = AppTheme.BadgeSuccessFore
            Case BadgeKind.Warning
                back = AppTheme.BadgeWarningBack : fore = AppTheme.BadgeWarningFore
            Case BadgeKind.Info
                back = AppTheme.Secondary : fore = AppTheme.Primary
            Case BadgeKind.Danger
                back = AppTheme.BadgeDangerBack : fore = AppTheme.BadgeDangerFore
            Case Else
                back = AppTheme.SurfaceMuted : fore = AppTheme.TextSecondary
        End Select
    End Sub

End Class