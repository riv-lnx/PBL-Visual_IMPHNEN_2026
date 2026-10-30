Imports System.ComponentModel
Public Class RoundedButton

    Inherits Button

    Private _cornerRadius As Integer = -1
    Private _showShadow As Boolean = True
    Private _hover As Boolean = False
    Private _pressed As Boolean = False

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

        Using sf As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
            Using br As New SolidBrush(ForeColor)
                g.DrawString(Text, Font, br, New RectangleF(body.X, body.Y, body.Width, body.Height), sf)
            End Using
        End Using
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
