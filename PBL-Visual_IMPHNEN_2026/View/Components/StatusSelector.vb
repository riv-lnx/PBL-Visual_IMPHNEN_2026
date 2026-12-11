Imports System.ComponentModel
Imports System.Drawing.Drawing2D

''' <summary>
''' Komponen pilihan Status Akun modern berbentuk dua kartu radio berdampingan ("• Aktif" dan "• Nonaktif")
''' mengikuti desain formulir modern dengan indikator lingkaran radio, titik status warna, dan bingkai aktif.
''' </summary>
Public Class StatusSelector
    Inherits Control

    Public Event StatusChanged As EventHandler

    Private _selectedStatus As String = "aktif"
    Private _hoverIndex As Integer = -1

    <Category("Status"), DefaultValue("aktif"), Description("Status terpilih: 'aktif' atau 'nonaktif'")>
    Public Property SelectedStatus As String
        Get
            Return _selectedStatus
        End Get
        Set(value As String)
            Dim normalized As String = If(String.IsNullOrWhiteSpace(value), "aktif", value.Trim().ToLowerInvariant())
            If normalized <> "aktif" AndAlso normalized <> "nonaktif" Then normalized = "aktif"
            If _selectedStatus <> normalized Then
                _selectedStatus = normalized
                Invalidate()
                RaiseEvent StatusChanged(Me, EventArgs.Empty)
            End If
        End Set
    End Property

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
        BackColor = Color.White
        Size = New Size(420, 44)
        Cursor = Cursors.Hand
    End Sub

    Private Function GetCardRect(index As Integer) As Rectangle
        Dim gap As Integer = 12
        Dim cardW As Integer = Math.Max(10, (Width - gap) \ 2)
        If index = 0 Then
            Return New Rectangle(0, 0, cardW, Math.Max(1, Height - 1))
        Else
            Dim rightW As Integer = Math.Max(1, Width - cardW - gap - 1)
            Return New Rectangle(cardW + gap, 0, rightW, Math.Max(1, Height - 1))
        End If
    End Function

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        g.Clear(RoundedHelper.GetParentBackColor(Me, Color.White))
        If Width < 100 OrElse Height < 20 Then Return
        RoundedHelper.HighQuality(g)

        DrawOptionCard(g, GetCardRect(0), "Aktif", _selectedStatus = "aktif", _hoverIndex = 0,
                       Color.FromArgb(16, 185, 129), AppTheme.Primary, Color.FromArgb(242, 248, 255))

        DrawOptionCard(g, GetCardRect(1), "Nonaktif", _selectedStatus = "nonaktif", _hoverIndex = 1,
                       Color.FromArgb(239, 68, 68), Color.FromArgb(220, 53, 69), Color.FromArgb(254, 242, 242))
    End Sub

    Private Sub DrawOptionCard(g As Graphics, rect As Rectangle, label As String, isSelected As Boolean,
                               isHovered As Boolean, dotColor As Color, activeBorder As Color, activeBg As Color)
        Dim radius As Integer = 10
        Dim bgCol As Color = If(isSelected, activeBg, If(isHovered, Color.FromArgb(248, 250, 252), Color.White))
        Dim borderCol As Color = If(isSelected, activeBorder, If(isHovered, Color.FromArgb(186, 200, 218), Color.FromArgb(226, 232, 240)))
        Dim borderW As Single = If(isSelected, 1.5F, 1.0F)

        Using br As New SolidBrush(bgCol)
            RoundedHelper.FillRounded(g, br, rect, radius)
        End Using

        Using pen As New Pen(borderCol, borderW)
            RoundedHelper.DrawRounded(g, pen, rect, radius)
        End Using

        ' Lingkaran radio di kiri
        Dim radioSize As Integer = 16
        Dim radioX As Integer = rect.X + 14
        Dim radioY As Integer = rect.Y + (rect.Height - radioSize) \ 2
        Dim radioRect As New Rectangle(radioX, radioY, radioSize, radioSize)

        Using penRadio As New Pen(If(isSelected, activeBorder, Color.FromArgb(203, 213, 225)), If(isSelected, 2.0F, 1.4F))
            g.DrawEllipse(penRadio, radioRect)
        End Using

        If isSelected Then
            Dim innerSize As Integer = 8
            Dim innerRect As New Rectangle(radioX + (radioSize - innerSize) \ 2,
                                           radioY + (radioSize - innerSize) \ 2,
                                           innerSize, innerSize)
            Using brInner As New SolidBrush(activeBorder)
                g.FillEllipse(brInner, innerRect)
            End Using
        End If

        ' Titik status kecil berwarna (hijau/merah)
        Dim dotSize As Integer = 7
        Dim dotX As Integer = radioRect.Right + 10
        Dim dotY As Integer = rect.Y + (rect.Height - dotSize) \ 2
        Using brDot As New SolidBrush(dotColor)
            g.FillEllipse(brDot, dotX, dotY, dotSize, dotSize)
        End Using

        ' Label teks
        Dim textX As Integer = dotX + dotSize + 7
        Dim textW As Integer = Math.Max(10, rect.Right - textX - 8)
        Dim textRect As New Rectangle(textX, rect.Y, textW, rect.Height)
        Dim textCol As Color = If(isSelected, If(label = "Aktif", Color.FromArgb(4, 120, 87), Color.FromArgb(185, 28, 28)), AppTheme.TextSecondary)
        Using f As New Font("Segoe UI", 9.25F, If(isSelected, FontStyle.Bold, FontStyle.Regular))
            TextRenderer.DrawText(g, label, f, textRect, textCol,
                                  TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPadding)
        End Using
    End Sub

    Protected Overrides Sub OnMouseMove(e As MouseEventArgs)
        MyBase.OnMouseMove(e)
        Dim newHover As Integer = -1
        If GetCardRect(0).Contains(e.Location) Then
            newHover = 0
        ElseIf GetCardRect(1).Contains(e.Location) Then
            newHover = 1
        End If
        If newHover <> _hoverIndex Then
            _hoverIndex = newHover
            Invalidate()
        End If
    End Sub

    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        MyBase.OnMouseLeave(e)
        _hoverIndex = -1
        Invalidate()
    End Sub

    Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
        MyBase.OnMouseDown(e)
        If e.Button <> MouseButtons.Left Then Return
        If GetCardRect(0).Contains(e.Location) Then
            SelectedStatus = "aktif"
        ElseIf GetCardRect(1).Contains(e.Location) Then
            SelectedStatus = "nonaktif"
        End If
    End Sub

End Class
