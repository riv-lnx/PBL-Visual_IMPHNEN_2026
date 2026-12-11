Imports System.ComponentModel

''' <summary>
''' Tombol menu sidebar: ikon + teks, dengan keadaan aktif dan hover.
'''   Icon     : pilih dari daftar IconKind
'''   IsActive : True = menu yang sedang dibuka
''' </summary>
Public Class SidebarButton
    Inherits Control

    Private _icon As IconKind = IconKind.None
    Private _isActive As Boolean = False
    Private _hover As Boolean = False

    <Category("Sidebar"), DefaultValue(GetType(IconKind), "None")>
    Public Property Icon As IconKind
        Get
            Return _icon
        End Get
        Set(value As IconKind)
            _icon = value
            Invalidate()
        End Set
    End Property

    <Category("Sidebar"), DefaultValue(False)>
    Public Property IsActive As Boolean
        Get
            Return _isActive
        End Get
        Set(value As Boolean)
            _isActive = value
            Invalidate()
        End Set
    End Property

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
        SetStyle(ControlStyles.Selectable, False)
        TabStop = False
        Cursor = Cursors.Hand
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        g.Clear(RoundedHelper.GetParentBackColor(Me, AppTheme.Dark))
        If Width < 4 OrElse Height < 4 Then Return
        RoundedHelper.HighQuality(g)

        Dim body As New Rectangle(0, 0, Width, Height)
        If _isActive Then
            Using br As New SolidBrush(AppTheme.Primary)
                RoundedHelper.FillRounded(g, br, body, RoundedHelper.Px(Me, 8))
            End Using
        ElseIf _hover Then
            Using br As New SolidBrush(Color.FromArgb(24, 255, 255, 255))
                RoundedHelper.FillRounded(g, br, body, RoundedHelper.Px(Me, 8))
            End Using
        End If

        Dim fore As Color = If(_isActive, Color.White, AppTheme.SidebarText)
        Dim flags As TextFormatFlags = TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or
                                       TextFormatFlags.NoPadding Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPrefix

        If _icon <> IconKind.None Then
            TextRenderer.DrawText(g, IconHelper.GetGlyph(_icon), IconHelper.GetFont(12.0F),
                                  New Rectangle(RoundedHelper.Px(Me, 14), 0, RoundedHelper.Px(Me, 24), Height),
                                  fore, TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPadding)
        End If

        Dim textX As Integer = RoundedHelper.Px(Me, 50)
        Dim textW As Integer = Math.Max(0, Width - textX - RoundedHelper.Px(Me, 8))
        If textW > 0 Then
            TextRenderer.DrawText(g, Text, Font,
                                  New Rectangle(textX, 0, textW, Height),
                                  fore, flags)
        End If
    End Sub

    Protected Overrides Sub OnMouseEnter(e As EventArgs)
        _hover = True
        Invalidate()
        MyBase.OnMouseEnter(e)
    End Sub

    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        _hover = False
        Invalidate()
        MyBase.OnMouseLeave(e)
    End Sub

    Protected Overrides Sub OnTextChanged(e As EventArgs)
        Invalidate()
        MyBase.OnTextChanged(e)
    End Sub

End Class