Imports System.ComponentModel
Imports System.Drawing.Drawing2D

''' <summary>
''' Komponen Kartu Statistik Modern (StatCard):
''' Menampilkan label kategori di atas, nilai angka besar di tengah, keterangan tambahan di bawah,
''' serta badge ikon di sudut kanan atas dalam balutan card putih berbingkai rapi (seperti pada standar dashboard modern).
''' </summary>
Public Class StatCard
    Inherits Control

    Private _value As String = "0"
    Private _caption As String = ""
    Private _subtitle As String = ""
    Private _actionText As String = ""
    Private _filled As Boolean = True
    Private _showLeftDivider As Boolean = False
    Private _hover As Boolean = False
    Private _accentColor As Color = Color.Empty
    Private _valueColor As Color = Color.Empty
    Private _borderColor As Color = Color.FromArgb(226, 230, 238)
    Private _icon As IconKind = IconKind.None

    <Category("StatCard"), Description("Ikon badge pada sudut kanan atas kartu")>
    Public Property Icon As IconKind
        Get
            Return _icon
        End Get
        Set(value As IconKind)
            _icon = value
            Invalidate()
        End Set
    End Property

    <Category("StatCard"), DefaultValue(GetType(Color), "Empty")>
    Public Property AccentColor As Color
        Get
            Return _accentColor
        End Get
        Set(value As Color)
            _accentColor = value
            Invalidate()
        End Set
    End Property

    <Category("StatCard"), DefaultValue(GetType(Color), "Empty")>
    Public Property ValueColor As Color
        Get
            Return _valueColor
        End Get
        Set(value As Color)
            _valueColor = value
            Invalidate()
        End Set
    End Property

    <Category("StatCard")>
    Public Property BorderColor As Color
        Get
            Return _borderColor
        End Get
        Set(value As Color)
            _borderColor = value
            Invalidate()
        End Set
    End Property

    <Category("StatCard"), DefaultValue("0")>
    Public Property Value As String
        Get
            Return _value
        End Get
        Set(value As String)
            _value = value
            Invalidate()
        End Set
    End Property

    <Category("StatCard"), DefaultValue(""), Description("Label kategori di bagian atas kartu")>
    Public Property Caption As String
        Get
            Return _caption
        End Get
        Set(value As String)
            _caption = value
            Invalidate()
        End Set
    End Property

    <Category("StatCard"), DefaultValue(""), Description("Teks keterangan tambahan di bawah angka statistik")>
    Public Property Subtitle As String
        Get
            Return _subtitle
        End Get
        Set(value As String)
            _subtitle = value
            Invalidate()
        End Set
    End Property

    <Category("StatCard"), DefaultValue(""), Description("Teks tautan aksi (menjadikan kartu interaktif)")>
    Public Property ActionText As String
        Get
            Return _actionText
        End Get
        Set(value As String)
            _actionText = value
            Invalidate()
        End Set
    End Property

    <Category("StatCard"), DefaultValue(True)>
    Public Property Filled As Boolean
        Get
            Return _filled
        End Get
        Set(value As Boolean)
            _filled = value
            Invalidate()
        End Set
    End Property

    <Category("StatCard"), DefaultValue(False)>
    Public Property ShowLeftDivider As Boolean
        Get
            Return _showLeftDivider
        End Get
        Set(value As Boolean)
            _showLeftDivider = value
            Invalidate()
        End Set
    End Property

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
        SetStyle(ControlStyles.Selectable, False)
        Me.TabStop = False
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        g.Clear(RoundedHelper.GetParentBackColor(Me, Color.FromArgb(244, 246, 250)))
        If Width < 4 OrElse Height < 4 Then Return
        RoundedHelper.HighQuality(g)

        Dim clickable As Boolean = Not String.IsNullOrEmpty(_actionText)

        ' 1. Latar Kartu Putih Bergaris Tepi (Card Container)
        If _filled Then
            Dim cardRect As New Rectangle(0, 0, Width - 1, Height - 1)
            Dim cornerRad As Integer = RoundedHelper.Px(Me, 12)

            Using br As New SolidBrush(If(_hover AndAlso clickable, AppTheme.SurfaceHover, Color.White))
                RoundedHelper.FillRounded(g, br, cardRect, cornerRad)
            End Using

            Using pen As New Pen(_borderColor, 1)
                Using path = RoundedHelper.RoundedRectPath(cardRect, cornerRad)
                    g.DrawPath(pen, path)
                End Using
            End Using

            ' Aksen warna strip atas jika disetel
            If _accentColor <> Color.Empty Then
                Using brAccent As New SolidBrush(_accentColor)
                    Using pathTop = RoundedHelper.RoundedRectTopPath(New Rectangle(0, 0, Width - 1, RoundedHelper.Px(Me, 4)), cornerRad)
                        g.FillPath(brAccent, pathTop)
                    End Using
                End Using
            End If
        End If

        ' Garis pemisah kiri jika aktif
        If _showLeftDivider Then
            Using pen As New Pen(AppTheme.Border)
                g.DrawLine(pen, 0, RoundedHelper.Px(Me, 8), 0, Height - RoundedHelper.Px(Me, 8))
            End Using
        End If

        Dim padX As Integer = RoundedHelper.Px(Me, 18)
        Dim padY As Integer = RoundedHelper.Px(Me, 16)
        Dim top As Integer = padY

        ' 2. Ikon Badge di Sudut Kanan Atas (seperti pada screenshot)
        Dim iconBadgeW As Integer = 0
        If _icon <> IconKind.None Then
            Dim badgeSize As Integer = RoundedHelper.Px(Me, 38)
            Dim badgeX As Integer = Width - padX - badgeSize
            Dim badgeY As Integer = top
            Dim badgeRect As New Rectangle(badgeX, badgeY, badgeSize, badgeSize)
            iconBadgeW = badgeSize + RoundedHelper.Px(Me, 10)

            Dim badgeBgColor As Color
            Dim badgeIconColor As Color
            If _accentColor <> Color.Empty Then
                badgeBgColor = Color.FromArgb(32, _accentColor)
                badgeIconColor = _accentColor
            Else
                badgeBgColor = Color.FromArgb(238, 246, 255)
                badgeIconColor = AppTheme.Primary
            End If

            Using brBadge As New SolidBrush(badgeBgColor)
                Using pathBadge = RoundedHelper.RoundedRectPath(badgeRect, RoundedHelper.Px(Me, 8))
                    g.FillPath(brBadge, pathBadge)
                End Using
            End Using

            Dim glyph As String = IconHelper.GetGlyph(_icon)
            If Not String.IsNullOrEmpty(glyph) Then
                Dim iconFont As Font = IconHelper.GetFont(12.0F)
                TextRenderer.DrawText(g, glyph, iconFont, badgeRect, badgeIconColor,
                                      TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPadding)
            End If
        End If

        Dim innerW As Integer = Math.Max(0, Width - padX * 2 - iconBadgeW)

        ' 3. Label Kategori di Atas (Uppercase Bold)
        Dim captionH As Integer = 0
        If Not String.IsNullOrEmpty(_caption) Then
            Using fCap As New Font("Segoe UI", 8.0F, FontStyle.Bold)
                captionH = fCap.Height + RoundedHelper.Px(Me, 2)
                Dim capColor As Color = If(_accentColor <> Color.Empty, _accentColor, Color.FromArgb(0, 70, 132))
                TextRenderer.DrawText(g, _caption.ToUpper(), fCap, New Rectangle(padX, top, innerW, captionH), capColor,
                                      TextFormatFlags.Left Or TextFormatFlags.Top Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPadding Or TextFormatFlags.NoPrefix)
            End Using
        End If

        ' 4. Angka Nilai Besar di Tengah (Value)
        Dim valueTop As Integer = top + captionH + RoundedHelper.Px(Me, 2)
        Dim valueH As Integer = 0
        Dim vCol As Color = If(_valueColor <> Color.Empty, _valueColor, AppTheme.TextDark)
        Using fv As New Font("Segoe UI", 20.0F, FontStyle.Bold)
            valueH = fv.Height
            Dim valueW As Integer = Math.Max(0, Width - padX * 2 - iconBadgeW)
            TextRenderer.DrawText(g, _value, fv, New Rectangle(padX, valueTop, valueW, valueH), vCol,
                                  TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPadding Or TextFormatFlags.NoPrefix)
        End Using

        ' 5. Keterangan Subtitle di Bawah atau Tautan Aksi
        Dim bottomY As Integer = Height - padY - RoundedHelper.Px(Me, 16)
        Dim fullInnerW As Integer = Math.Max(0, Width - padX * 2)

        If clickable Then
            Using fAct As New Font("Segoe UI", 8.75F, FontStyle.Bold)
                TextRenderer.DrawText(g, _actionText & "  " & ChrW(&H203A), fAct,
                                      New Rectangle(padX, bottomY, fullInnerW, fAct.Height + 2), AppTheme.Primary,
                                      TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPadding Or TextFormatFlags.NoPrefix)
            End Using
        ElseIf Not String.IsNullOrEmpty(_subtitle) Then
            Using fSub As New Font("Segoe UI", 8.5F, FontStyle.Regular)
                TextRenderer.DrawText(g, _subtitle, fSub,
                                      New Rectangle(padX, bottomY, fullInnerW, fSub.Height + 2), AppTheme.TextSecondary,
                                      TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPadding Or TextFormatFlags.NoPrefix)
            End Using
        End If
    End Sub

    Protected Overrides Sub OnMouseEnter(e As EventArgs)
        _hover = True
        Cursor = If(_actionText <> "", Cursors.Hand, Cursors.Default)
        Invalidate()
        MyBase.OnMouseEnter(e)
    End Sub

    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        _hover = False
        Invalidate()
        MyBase.OnMouseLeave(e)
    End Sub

End Class
