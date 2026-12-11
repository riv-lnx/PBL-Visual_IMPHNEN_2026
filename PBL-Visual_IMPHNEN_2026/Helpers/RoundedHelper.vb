Imports System.Drawing.Drawing2D

''' <summary>
''' Kumpulan fungsi GDI+ untuk desain rounded (sudut bulat, pil, bayangan).
''' </summary>
Public Module RoundedHelper

    ' Ukuran bayangan standar (dipakai RoundedButton & RoundedPanel)
    Public Const ShadowSpread As Integer = 6
    Public Const ShadowOffsetY As Integer = 5

    ''' <summary>Path persegi panjang dengan sudut membulat. radius = 0 -> persegi biasa.</summary>
    Public Function RoundedRectPath(r As Rectangle, radius As Integer) As GraphicsPath
        Dim path As New GraphicsPath()
        Dim d As Integer = Math.Min(radius * 2, Math.Min(r.Width, r.Height))
        If d <= 0 Then
            path.AddRectangle(r)
            Return path
        End If
        path.AddArc(r.X, r.Y, d, d, 180, 90)                  ' kiri-atas
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90)          ' kanan-atas
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90)   ' kanan-bawah
        path.AddArc(r.X, r.Bottom - d, d, d, 90, 90)          ' kiri-bawah
        path.CloseFigure()
        Return path
    End Function

    ''' <summary>Path persegi panjang dengan sudut atas membulat (untuk header / strip atas).</summary>
    Public Function RoundedRectTopPath(r As Rectangle, radius As Integer) As GraphicsPath
        Dim path As New GraphicsPath()
        Dim d As Integer = Math.Min(radius * 2, Math.Min(r.Width, r.Height * 2))
        If d <= 0 Then
            path.AddRectangle(r)
            Return path
        End If
        path.AddArc(r.X, r.Y, d, d, 180, 90)
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90)
        path.AddLine(r.Right, r.Bottom, r.X, r.Bottom)
        path.CloseFigure()
        Return path
    End Function

    ''' <summary>Path berbentuk pil (sudut bulat penuh, radius = tinggi / 2).</summary>
    Public Function PillPath(r As Rectangle) As GraphicsPath
        Return RoundedRectPath(r, r.Height \ 2)
    End Function

    ''' <summary>Aktifkan anti-alias supaya tepi dan teks halus. Panggil di awal OnPaint / Paint.</summary>
    Public Sub HighQuality(g As Graphics)
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit
    End Sub

    ''' <summary>Isi bentuk rounded dengan brush.</summary>
    Public Sub FillRounded(g As Graphics, brush As Brush, r As Rectangle, radius As Integer)
        Using path As GraphicsPath = RoundedRectPath(r, radius)
            g.FillPath(brush, path)
        End Using
    End Sub

    ''' <summary>Gambar garis tepi bentuk rounded dengan pen.</summary>
    Public Sub DrawRounded(g As Graphics, pen As Pen, r As Rectangle, radius As Integer)
        If r.Width <= 1 OrElse r.Height <= 1 Then Return
        Dim rr As New Rectangle(r.X, r.Y, r.Width - 1, r.Height - 1)
        Using path As GraphicsPath = RoundedRectPath(rr, radius)
            g.DrawPath(pen, path)
        End Using
    End Sub

    ''' <summary>Bayangan lembut (beberapa lapis transparan) di bawah sebuah bentuk rounded.</summary>
    Public Sub DrawSoftShadow(g As Graphics, body As Rectangle, radius As Integer,
                              shadowColor As Color, Optional alpha As Integer = 10)
        For i As Integer = ShadowSpread To 1 Step -1
            Dim r As New Rectangle(body.X - i, body.Y + ShadowOffsetY - i,
                                   body.Width + i * 2, body.Height + i * 2)
            Using br As New SolidBrush(Color.FromArgb(alpha, shadowColor))
                FillRounded(g, br, r, radius + i)
            End Using
        Next
    End Sub

    ''' <summary>
    ''' Area badan kontrol. Jika bayangan aktif, badan dikecilkan agar bayangan
    ''' punya ruang di dalam batas kontrol.
    ''' </summary>
    Public Function GetBodyRect(size As Size, withShadow As Boolean) As Rectangle
        If Not withShadow Then Return New Rectangle(0, 0, size.Width, size.Height)
        Dim marginTop As Integer = Math.Max(0, ShadowSpread - ShadowOffsetY)
        Dim marginBottom As Integer = ShadowSpread + ShadowOffsetY
        Return New Rectangle(ShadowSpread, marginTop,
                             size.Width - ShadowSpread * 2,
                             size.Height - marginTop - marginBottom)
    End Function

    ''' <summary>
    ''' CARA CEPAT: membulatkan kontrol apa pun (PictureBox, TextBox, dll) lewat Region.
    ''' Catatan: tepi Region tidak anti-alias (agak bergerigi). Untuk hasil halus
    ''' pakai RoundedButton / RoundedPanel, atau gambar sendiri di event Paint.
    ''' </summary>
    Public Sub ApplyRegion(ctrl As Control, radius As Integer)
        UpdateRegion(ctrl, radius)
        AddHandler ctrl.SizeChanged, Sub() UpdateRegion(ctrl, radius)
    End Sub

    Private Sub UpdateRegion(ctrl As Control, radius As Integer)
        If ctrl Is Nothing OrElse ctrl.IsDisposed OrElse ctrl.Width <= 0 OrElse ctrl.Height <= 0 Then Return
        Dim oldRegion As Region = ctrl.Region
        Using path As GraphicsPath = RoundedRectPath(New Rectangle(0, 0, ctrl.Width, ctrl.Height), radius)
            ctrl.Region = New Region(path)
        End Using
        If oldRegion IsNot Nothing Then oldRegion.Dispose()
    End Sub

    ''' <summary>Ukuran piksel yang mengikuti skala DPI layar (96 DPI = 100%). Pakai untuk semua angka ukuran di kode.</summary>
    Public Function Px(ctrl As Control, value As Integer) As Integer
        Return CInt(Math.Round(value * ctrl.DeviceDpi / 96.0))
    End Function

    ''' <summary>
    ''' Mengambil warna latar efektif dari hierarki parent (melewati parent yang BackColor-nya Transparent)
    ''' agar Graphics.Clear tidak menggambar sudut hitam di luar kurva kontrol rounded WinForms.
    ''' </summary>
    Public Function GetParentBackColor(ctrl As Control, fallback As Color) As Color
        Dim p As Control = If(ctrl IsNot Nothing, ctrl.Parent, Nothing)
        While p IsNot Nothing
            If p.BackColor <> Color.Empty AndAlso p.BackColor.A = 255 Then
                Return p.BackColor
            End If
            p = p.Parent
        End While
        Return fallback
    End Function

End Module