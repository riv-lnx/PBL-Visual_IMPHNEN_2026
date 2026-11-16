Imports System.ComponentModel

''' <summary>
''' Tombol rounded modern dengan dukungan ikon bawaan Windows (Segoe Fluent / MDL2 Assets)
''' yang anti-bug/tofu di Windows Forms, efek hover, klik, dan bayangan lembut.
''' </summary>
Public Class RoundedButton

    Inherits Button

    Private _cornerRadius As Integer = -1
    Private _showShadow As Boolean = True
    Private _hover As Boolean = False
    Private _pressed As Boolean = False
    Private _icon As IconKind = IconKind.None
    Private _iconSpacing As Integer = 6

    <Category("Rounded"), DefaultValue(GetType(IconKind), "None"), Description("Ikon bawaan Windows (Segoe Fluent / MDL2 Assets)")>
    Public Property Icon As IconKind
        Get
            Return _icon
        End Get
        Set(value As IconKind)
            _icon = value
            Invalidate()
        End Set
    End Property

    <Category("Rounded"), DefaultValue(6), Description("Jarak pixel antara ikon dan teks")>
    Public Property IconSpacing As Integer
        Get
            Return _iconSpacing
        End Get
        Set(value As Integer)
            _iconSpacing = value
            Invalidate()
        End Set
    End Property

    <Category("Rounded"), DefaultValue(-1), Description("-1 = pil, 0 = persegi, lainnya = radius sudut (px)")>
    Public Property CornerRadius As Integer
        Get
            Return _cornerRadius
        End Get
        Set(value As Integer)
            _cornerRadius = value
            Invalidate()
        End Set
    End Property

    <Category("Rounded"), DefaultValue(True), Description("Tampilkan bayangan lembut")>
    Public Property ShowShadow As Boolean
        Get
            Return _showShadow
        End Get
        Set(value As Boolean)
            _showShadow = value
            Invalidate()
        End Set
    End Property

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.OptimizedDoubleBuffer, True)
        FlatStyle = FlatStyle.Flat
        FlatAppearance.BorderSize = 0
        Cursor = Cursors.Hand
    End Sub

    Protected Overrides Sub OnPaint(pevent As PaintEventArgs)
        Dim g As Graphics = pevent.Graphics
        g.Clear(If(Parent IsNot Nothing, Parent.BackColor, SystemColors.Control))
        If Width < 2 OrElse Height < 2 Then Return
        RoundedHelper.HighQuality(g)

        Dim body As Rectangle = RoundedHelper.GetBodyRect(ClientSize, _showShadow)
        Dim radius As Integer = If(_cornerRadius < 0, body.Height \ 2, _cornerRadius)

        Dim warna As Color = BackColor
        If Not Enabled Then
            warna = Color.FromArgb(175, 175, 175)
        ElseIf _pressed Then
            warna = ControlPaint.Dark(BackColor, 0.1F)
        ElseIf _hover Then
            warna = ControlPaint.Light(BackColor, 0.15F)
        End If

        If _showShadow AndAlso Enabled Then
            RoundedHelper.DrawSoftShadow(g, body, radius, BackColor)
        End If

        Using br As New SolidBrush(warna)
            RoundedHelper.FillRounded(g, br, body, radius)
        End Using

        If _icon <> IconKind.None Then
            Dim iconGlyph As String = IconHelper.GetGlyph(_icon)
            Dim iconFont As Font = IconHelper.GetFont(Math.Max(9.0F, Me.Font.Size))
            Dim iconSize As Size = TextRenderer.MeasureText(g, iconGlyph, iconFont, New Size(body.Width, body.Height), TextFormatFlags.NoPadding)

            Dim hasText As Boolean = Not String.IsNullOrEmpty(Text)
            Dim textSize As Size = If(hasText, TextRenderer.MeasureText(g, Text, Font, New Size(body.Width, body.Height), TextFormatFlags.NoPadding), Size.Empty)

            Dim totalWidth As Integer = iconSize.Width + If(hasText, _iconSpacing + textSize.Width, 0)
            Dim startX As Integer = body.X + Math.Max(0, (body.Width - totalWidth) \ 2)

            Dim iconRect As New Rectangle(startX, body.Y, iconSize.Width, body.Height)
            TextRenderer.DrawText(g, iconGlyph, iconFont, iconRect, ForeColor,
                                  TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPadding)

            If hasText Then
                Dim textRect As New Rectangle(startX + iconSize.Width + _iconSpacing, body.Y, textSize.Width + 4, body.Height)
                TextRenderer.DrawText(g, Text, Font, textRect, ForeColor,
                                      TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPadding)
            End If
        Else
            Using sf As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
                Using br As New SolidBrush(ForeColor)
                    g.DrawString(Text, Font, br, New RectangleF(body.X, body.Y, body.Width, body.Height), sf)
                End Using
            End Using
        End If
    End Sub

    Protected Overrides Sub OnMouseEnter(e As EventArgs)
        _hover = True : Invalidate() : MyBase.OnMouseEnter(e)
    End Sub

    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        _hover = False : _pressed = False : Invalidate() : MyBase.OnMouseLeave(e)
    End Sub

    Protected Overrides Sub OnMouseDown(mevent As MouseEventArgs)
        _pressed = True : Invalidate() : MyBase.OnMouseDown(mevent)
    End Sub

    Protected Overrides Sub OnMouseUp(mevent As MouseEventArgs)
        _pressed = False : Invalidate() : MyBase.OnMouseUp(mevent)
    End Sub

    Protected Overrides Sub OnEnabledChanged(e As EventArgs)
        Invalidate() : MyBase.OnEnabledChanged(e)
    End Sub

End Class
