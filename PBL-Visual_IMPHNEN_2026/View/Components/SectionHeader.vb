Imports System.ComponentModel

''' <summary>
''' Judul bagian: judul tebal di kiri, teks samping di kanan.
'''   SideIsLink = True  -> teks samping berwarna biru, bisa diklik (event SideClick)
'''   SideIsLink = False -> teks samping hanya keterangan abu-abu
''' </summary>
Public Class SectionHeader
    Inherits Control

    Public Event SideClick As EventHandler

    Private _title As String = ""
    Private _sideText As String = ""
    Private _sideIsLink As Boolean = False
    Private _sideRect As Rectangle = Rectangle.Empty

    <Category("SectionHeader"), DefaultValue("")>
    Public Property Title As String
        Get
            Return _title
        End Get
        Set(value As String)
            _title = value
            Invalidate()
        End Set
    End Property

    <Category("SectionHeader"), DefaultValue("")>
    Public Property SideText As String
        Get
            Return _sideText
        End Get
        Set(value As String)
            _sideText = value
            Invalidate()
        End Set
    End Property

    <Category("SectionHeader"), DefaultValue(False)>
    Public Property SideIsLink As Boolean
        Get
            Return _sideIsLink
        End Get
        Set(value As Boolean)
            _sideIsLink = value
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

        Dim flags As TextFormatFlags = TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or
                                       TextFormatFlags.NoPadding Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPrefix
        Dim sideWidth As Integer = 0
        _sideRect = Rectangle.Empty

        ' Teks samping (kanan)
        If _sideText <> "" Then
            Dim shown As String = If(_sideIsLink, _sideText & "  " & ChrW(&H203A), _sideText)
            sideWidth = TextRenderer.MeasureText(shown, Font, New Size(Integer.MaxValue, Integer.MaxValue),
                                                 TextFormatFlags.NoPadding).Width
            _sideRect = New Rectangle(Width - sideWidth, 0, sideWidth, Height)
            TextRenderer.DrawText(g, shown, Font, _sideRect,
                                  If(_sideIsLink, AppTheme.Primary, AppTheme.TextSecondary), flags)
        End If

        ' Judul (kiri)
        Using fb As New Font(Font.FontFamily, Font.SizeInPoints + 1.5F, FontStyle.Bold)
            Dim titleWidth As Integer = Math.Max(0, Width - sideWidth - RoundedHelper.Px(Me, 12))
            TextRenderer.DrawText(g, _title, fb, New Rectangle(0, 0, titleWidth, Height), AppTheme.TextDark, flags)
        End Using
    End Sub

    Protected Overrides Sub OnMouseMove(e As MouseEventArgs)
        Cursor = If(_sideIsLink AndAlso _sideRect.Contains(e.Location), Cursors.Hand, Cursors.Default)
        MyBase.OnMouseMove(e)
    End Sub

    Protected Overrides Sub OnMouseClick(e As MouseEventArgs)
        If _sideIsLink AndAlso _sideRect.Contains(e.Location) Then
            RaiseEvent SideClick(Me, EventArgs.Empty)
        End If
        MyBase.OnMouseClick(e)
    End Sub

End Class