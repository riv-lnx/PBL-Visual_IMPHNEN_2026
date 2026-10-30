Imports System.Drawing.Drawing2D

Public Class CurvedImagePanel

    Inherits Panel

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
    End Sub

    ' Bentuk lengkungan. Ubah angka pecahan di sini jika ingin lengkungan berbeda.
    Private Function BuildShape() As GraphicsPath
        Dim w As Single = Width
        Dim h As Single = Height
        Dim p As New GraphicsPath()
        p.AddLine(0.0F, 0.0F, w, 0.0F)
        p.AddBezier(w, 0.0F, w, h * 0.25F, w * 0.93F, h * 0.4F, w * 0.85F, h * 0.52F)
        p.AddBezier(w * 0.85F, h * 0.52F, w * 0.79F, h * 0.62F, w * 0.93F, h * 0.8F, w, h)
        p.AddLine(w, h, 0.0F, h)
        p.CloseFigure()
        Return p
    End Function

    Private Sub DrawContent(g As Graphics, rect As Rectangle)
        g.SmoothingMode = SmoothingMode.AntiAlias

        If BackgroundImage IsNot Nothing Then
            g.InterpolationMode = InterpolationMode.HighQualityBicubic
            Dim scale As Single = CSng(Math.Max(rect.Width / BackgroundImage.Width,
                                                rect.Height / BackgroundImage.Height))
            Dim dw As Single = BackgroundImage.Width * scale
            Dim dh As Single = BackgroundImage.Height * scale
            g.DrawImage(BackgroundImage, (rect.Width - dw) / 2.0F, (rect.Height - dh) / 2.0F, dw, dh)
            Return
        End If

        ' ===== PLACEHOLDER =====
        Using br1 As New LinearGradientBrush(rect, Color.FromArgb(37, 99, 235), Color.FromArgb(12, 45, 100), 60.0F)
            g.FillRectangle(br1, rect)
        End Using

        Using br2 As New SolidBrush(Color.FromArgb(28, 255, 255, 255))
            g.FillEllipse(br2, rect.Width * 0.08F, rect.Height * 0.12F, rect.Width * 0.55F, rect.Width * 0.55F)
            g.FillEllipse(br2, rect.Width * 0.3F, rect.Height * 0.55F, rect.Width * 0.45F, rect.Width * 0.45F)
        End Using

        Using sf As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
            Using f1 As New Font("Segoe UI", 18.0F, FontStyle.Bold)
                g.DrawString("PLACEHOLDER IMAGE", f1, Brushes.White,
                             New RectangleF(0, rect.Height / 2.0F - 40, rect.Width * 0.82F, 40), sf)
            End Using
            Using f2 As New Font("Segoe UI", 9.0F)
                Using br3 As New SolidBrush(Color.FromArgb(200, 215, 235))
                    g.DrawString("Isi lewat properti BackgroundImage", f2, br3,
                                 New RectangleF(0, rect.Height / 2.0F, rect.Width * 0.82F, 24), sf)
                End Using
            End Using
        End Using
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        g.Clear(If(Parent IsNot Nothing, Parent.BackColor, Color.White))
        If Width < 2 OrElse Height < 2 Then Return

        g.SmoothingMode = SmoothingMode.AntiAlias

        ' Gambar digambar ke bitmap dulu, lalu dipakai sebagai kuas
        ' supaya tepi lengkungan halus (anti-alias).
        Using bmp As New Bitmap(Width, Height)
            Using gb As Graphics = Graphics.FromImage(bmp)
                DrawContent(gb, New Rectangle(0, 0, Width, Height))
            End Using
            Using path As GraphicsPath = BuildShape()
                Using tb As New TextureBrush(bmp)
                    g.FillPath(tb, path)
                End Using
            End Using
        End Using
    End Sub

End Class
