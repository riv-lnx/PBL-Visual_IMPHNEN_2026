Imports System.ComponentModel

''' <summary>
''' Angka besar + keterangan, opsional dengan tautan aksi.
'''   Filled          : True = kartu abu-abu membulat, False = tanpa latar (dipakai pada baris tahapan)
'''   ShowLeftDivider : garis pemisah tipis di sisi kiri
'''   ActionText      : jika diisi, kartu bisa diklik (pakai event Click bawaan)
''' </summary>
Public Class StatCard
    Inherits Control

    Private _value As String = "0"
    Private _caption As String = ""
    Private _actionText As String = ""
    Private _filled As Boolean = True
    Private _showLeftDivider As Boolean = False
    Private _hover As Boolean = False
    Private _accentColor As Color = Color.Empty
    Private _valueColor As Color = Color.Empty
    Private _borderColor As Color = Color.FromArgb(226, 230, 235)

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

    <Category("StatCard"), DefaultValue(GetType(Color), "226, 230, 235")>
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

    <Category("StatCard"), DefaultValue("")>
    Public Property Caption As String
        Get
            Return _caption
        End Get
        Set(value As String)
            _caption = value
            Invalidate()
        End Set
    End Property

    <Category("StatCard"), DefaultValue("")>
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
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        g.Clear(If(Parent IsNot Nothing, Parent.BackColor, Color.White))
        If Width < 4 OrElse Height < 4 Then Return
        RoundedHelper.HighQuality(g)

        Dim clickable As Boolean = _actionText <> ""

        ' Latar kartu
        If _filled Then
            Dim cardRect As New Rectangle(0, 0, Width - 1, Height - 1)
            Dim cornerRad As Integer = RoundedHelper.Px(Me, 10)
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

        ' Garis pemisah kiri
        If _showLeftDivider Then
            Using pen As New Pen(AppTheme.Border)
                g.DrawLine(pen, 0, RoundedHelper.Px(Me, 4), 0, Height - RoundedHelper.Px(Me, 4))
            End Using
        End If

        Dim padX As Integer = If(_filled OrElse _showLeftDivider, RoundedHelper.Px(Me, 16), 0)
        Dim top As Integer = RoundedHelper.Px(Me, If(_filled, 16, 6))
        Dim innerW As Integer = Math.Max(0, Width - padX * 2)

        ' Angka besar
        Dim valueH As Integer
        Dim vCol As Color = If(_valueColor <> Color.Empty, _valueColor, AppTheme.TextDark)
        Using fv As New Font(Font.FontFamily, 18.0F, FontStyle.Bold)
            valueH = fv.Height
            TextRenderer.DrawText(g, _value, fv, New Rectangle(padX, top, innerW, valueH), vCol,
                                  TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPadding Or TextFormatFlags.NoPrefix)
        End Using

        ' Keterangan (maksimal 2 baris)
        TextRenderer.DrawText(g, _caption, Font,
                              New Rectangle(padX, top + valueH + RoundedHelper.Px(Me, 2), innerW, Font.Height * 2),
                              AppTheme.TextSecondary,
                              TextFormatFlags.Left Or TextFormatFlags.Top Or TextFormatFlags.WordBreak Or TextFormatFlags.NoPadding Or TextFormatFlags.NoPrefix)

        ' Tautan aksi
        If clickable Then
            Dim y As Integer = Height - RoundedHelper.Px(Me, 14) - Font.Height
            TextRenderer.DrawText(g, _actionText & "  " & ChrW(&H203A), Font,
                                  New Rectangle(padX, y, innerW, Font.Height), AppTheme.Primary,
                                  TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPadding Or TextFormatFlags.NoPrefix)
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