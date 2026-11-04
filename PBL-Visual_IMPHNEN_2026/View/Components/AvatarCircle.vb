Imports System.ComponentModel

''' <summary>Lingkaran berisi inisial pengguna. Warna lingkaran = BackColor, teks = ForeColor.</summary>
Public Class AvatarCircle
    Inherits Control

    Private _initials As String = "A"

    <Category("Avatar"), DefaultValue("A")>
    Public Property Initials As String
        Get
            Return _initials
        End Get
        Set(value As String)
            _initials = value
            Invalidate()
        End Set
    End Property

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
        BackColor = AppTheme.Primary
        ForeColor = Color.White
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        g.Clear(If(Parent IsNot Nothing, Parent.BackColor, Color.White))
        If Width < 4 OrElse Height < 4 Then Return
        RoundedHelper.HighQuality(g)

        Using br As New SolidBrush(BackColor)
            g.FillEllipse(br, 0, 0, Width - 1, Height - 1)
        End Using

        TextRenderer.DrawText(g, _initials, Font, ClientRectangle, ForeColor,
                              TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPadding)
    End Sub

End Class