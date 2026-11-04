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
            Using br As New SolidBrush(If(_hover AndAlso clickable, AppTheme.SurfaceHover, AppTheme.SurfaceMuted))
                RoundedHelper.FillRounded(g, br, New Rectangle(0, 0, Width, Height), RoundedHelper.Px(Me, 10))
            End Using
        End If

        ' Garis pemisah kiri
        If _showLeftDivider Then
            Using pen As New Pen(AppTheme.Border)
                g.DrawLine(pen, 0, RoundedHelper.Px(Me, 4), 0, Height - RoundedHelper.Px(Me, 4))
            End Using
        End If

        Dim padX As Integer = If(_filled OrElse _showLeftDivider, RoundedHelper.Px(Me, 16), 0)
        Dim top As Integer = RoundedHelper.Px(Me, If(_filled, 14, 6))
        Dim innerW As Integer = Math.Max(0, Width - padX * 2)

        ' Angka besar
        Dim valueH As Integer
        Using fv As New Font(Font.FontFamily, 18.0F, FontStyle.Bold)
            valueH = fv.Height
            TextRenderer.DrawText(g, _value, fv, New Rectangle(padX, top, innerW, valueH), AppTheme.TextDark,
                                  TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPadding)
        End Using

        ' Keterangan (maksimal 2 baris)
        TextRenderer.DrawText(g, _caption, Font,
                              New Rectangle(padX, top + valueH + RoundedHelper.Px(Me, 2), innerW, Font.Height * 2),
                              AppTheme.TextSecondary,
                              TextFormatFlags.Left Or TextFormatFlags.Top Or TextFormatFlags.WordBreak Or TextFormatFlags.NoPadding)

        ' Tautan aksi
        If clickable Then
            Dim y As Integer = Height - RoundedHelper.Px(Me, 14) - Font.Height
            TextRenderer.DrawText(g, _actionText & "  " & ChrW(&H203A), Font,
                                  New Rectangle(padX, y, innerW, Font.Height), AppTheme.Primary,
                                  TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPadding)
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