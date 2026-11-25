Imports System.ComponentModel

''' <summary>
''' Panel dengan sudut melengkung modern, latar putih, garis batas (border) halus,
''' dan opsi bayangan lembut (soft shadow) untuk membungkus konten menjadi sebuah Card.
''' </summary>
Public Class RoundedPanel
    Inherits Panel

    Private _cornerRadius As Integer = 12
    Private _borderColor As Color = Color.FromArgb(226, 230, 238)
    Private _borderThickness As Integer = 1
    Private _showShadow As Boolean = False

    <Category("Rounded"), DefaultValue(12), Description("Radius sudut (px)")>
    Public Property CornerRadius As Integer
        Get
            Return _cornerRadius
        End Get
        Set(value As Integer)
            _cornerRadius = Math.Max(0, value)
            Invalidate()
        End Set
    End Property

    <Category("Rounded"), Description("Warna garis tepi card")>
    Public Property BorderColor As Color
        Get
            Return _borderColor
        End Get
        Set(value As Color)
            _borderColor = value
            Invalidate()
        End Set
    End Property

    <Category("Rounded"), DefaultValue(1), Description("Tebal garis tepi card (px), 0 = tanpa garis")>
    Public Property BorderThickness As Integer
        Get
            Return _borderThickness
        End Get
        Set(value As Integer)
            _borderThickness = Math.Max(0, value)
            Invalidate()
        End Set
    End Property

    <Category("Rounded"), DefaultValue(False), Description("Tampilkan bayangan lembut di bawah card")>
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
                 ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
        SetStyle(ControlStyles.Selectable, False)
        Me.TabStop = False
        BackColor = Color.White
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        g.Clear(RoundedHelper.GetParentBackColor(Me, Color.FromArgb(244, 246, 250)))
        If Width < 2 OrElse Height < 2 Then Return
        RoundedHelper.HighQuality(g)

        Dim body As Rectangle = RoundedHelper.GetBodyRect(ClientSize, _showShadow)

        If _showShadow Then
            RoundedHelper.DrawSoftShadow(g, body, _cornerRadius, Color.FromArgb(0, 30, 60), 6)
        End If

        Using br As New SolidBrush(BackColor)
            RoundedHelper.FillRounded(g, br, body, _cornerRadius)
        End Using

        If _borderThickness > 0 Then
            Using pen As New Pen(_borderColor, _borderThickness)
                RoundedHelper.DrawRounded(g, pen, body, _cornerRadius)
            End Using
        End If
    End Sub

End Class
