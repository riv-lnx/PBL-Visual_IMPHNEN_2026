Imports System.Drawing.Drawing2D

''' <summary>
''' Panel samping dengan kurva lengkung estetis dan tampilan visual showcase EDOM.
''' Didesain bersih (clean), minimalis, dan elegan tanpa teks berlebih.
''' </summary>
Public Class CurvedImagePanel
    Inherits Panel

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
    End Sub

    ' Bentuk lengkungan kurva sisi kanan (smooth Bezier wave)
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
        RoundedHelper.HighQuality(g)

        If BackgroundImage IsNot Nothing Then
            g.InterpolationMode = InterpolationMode.HighQualityBicubic
            Dim scale As Single = CSng(Math.Max(rect.Width / BackgroundImage.Width,
                                                rect.Height / BackgroundImage.Height))
            Dim dw As Single = BackgroundImage.Width * scale
            Dim dh As Single = BackgroundImage.Height * scale
            g.DrawImage(BackgroundImage, (rect.Width - dw) / 2.0F, (rect.Height - dh) / 2.0F, dw, dh)
            Return
        End If

        ' ===== VISUAL SHOWCASE EDOM (CLEAN & ELEGANT) =====

        ' 1. Gradien Latar Belakang Mewah (Deep Royal Sapphire -> Dark Academic Navy)
        Using bgBrush As New LinearGradientBrush(rect,
                                                 Color.FromArgb(0, 48, 96),
                                                 Color.FromArgb(0, 20, 44),
                                                 130.0F)
            g.FillRectangle(bgBrush, rect)
        End Using

        ' 2. Efek Cahaya Halus (Ambient Glow Minimalis)
        Using glowBrushCyan As New SolidBrush(Color.FromArgb(22, 0, 166, 166))
            g.FillEllipse(glowBrushCyan, rect.Width * 0.4F, -rect.Height * 0.08F, rect.Width * 0.7F, rect.Width * 0.7F)
        End Using
        Using glowBrushBlue As New SolidBrush(Color.FromArgb(24, 59, 130, 246))
            g.FillEllipse(glowBrushBlue, -rect.Width * 0.15F, rect.Height * 0.5F, rect.Width * 0.8F, rect.Width * 0.8F)
        End Using

        ' 3. Pola Kurva & Watermark Geometris Halus
        Using orbitPen As New Pen(Color.FromArgb(14, 255, 255, 255), 1.0F)
            g.DrawEllipse(orbitPen, rect.Width * 0.35F, -rect.Height * 0.05F, rect.Width * 0.85F, rect.Width * 0.85F)
            g.DrawEllipse(orbitPen, rect.Width * 0.2F, -rect.Height * 0.15F, rect.Width * 1.15F, rect.Width * 1.15F)
        End Using

        ' Watermark Monogram Abstrak Transparan di Latar Tengah-Bawah
        Dim wmSize As Integer = CInt(Math.Min(rect.Width * 0.55F, 280.0F))
        Dim wmX As Integer = CInt(rect.Width * 0.32F)
        Dim wmY As Integer = CInt(rect.Height * 0.52F)
        If wmSize > 60 AndAlso wmY + wmSize < rect.Height + 100 Then
            Using wmPen As New Pen(Color.FromArgb(10, 255, 255, 255), 2.0F)
                RoundedHelper.DrawRounded(g, wmPen, New Rectangle(wmX, wmY, wmSize, wmSize), CInt(wmSize * 0.24F))
            End Using
        End If

        ' 4. Header Identitas Brand di Kiri Atas (Rapih & Proporsional)
        Dim leftMargin As Single = Math.Max(42.0F, rect.Width * 0.095F)
        Dim topMargin As Single = Math.Max(42.0F, rect.Height * 0.08F)

        ' Logo resmi dari Assets (46x46)
        Dim emblemSize As Integer = 46
        Dim logoRect As New Rectangle(CInt(leftMargin), CInt(topMargin), emblemSize, emblemSize)
        AppLogoHelper.DrawLogo(g, logoRect)

        ' Teks Nama EDOM & Subtitle Terpadu (Rapih, Vertikal Selaras dengan Logo)
        Dim textX As Single = leftMargin + emblemSize + 14.0F
        Using brandFont As New Font("Segoe UI", 16.5F, FontStyle.Bold)
            Using subBrandFont As New Font("Segoe UI", 8.25F, FontStyle.Regular)
                ' Baris 1: EDOM
                g.DrawString("EDOM", brandFont, Brushes.White, textX, topMargin + 1.0F)
                ' Baris 2: Evaluasi Dosen Oleh Mahasiswa (Warna soft ice-blue, sangat bersih)
                Using softBrush As New SolidBrush(Color.FromArgb(195, 218, 242))
                    g.DrawString("Evaluasi Dosen Oleh Mahasiswa", subBrandFont, softBrush, textX, topMargin + 25.0F)
                End Using
            End Using
        End Using

        ' 5. Headline Utama yang Ringkas, Luas, dan Berkelas
        Dim headlineY As Single = Math.Max(topMargin + 130.0F, rect.Height * 0.36F)
        Using headFont As New Font("Segoe UI", 26.0F, FontStyle.Bold)
            Dim headText As String = "Sistem Evaluasi" & Environment.NewLine & "Pembelajaran"
            g.DrawString(headText, headFont, Brushes.White, New PointF(leftMargin, headlineY))
        End Using

        ' Garis Aksen Toska Modern
        Dim barY As Single = headlineY + 84.0F
        Using barBrush As New SolidBrush(Color.FromArgb(0, 166, 166))
            Using barPath As GraphicsPath = RoundedHelper.RoundedRectPath(
                New Rectangle(CInt(leftMargin), CInt(barY), 46, 3), 1)
                g.FillPath(barBrush, barPath)
            End Using
        End Using

        ' Pesan Ringkas / Tagline Tunggal (Clean, Tidak Banyak Tulisan)
        Dim tagY As Single = barY + 16.0F
        Dim descW As Single = Math.Max(260.0F, rect.Width * 0.72F)
        Using tagFont As New Font("Segoe UI", 10.5F, FontStyle.Regular)
            Using descBrush As New SolidBrush(Color.FromArgb(200, 222, 245))
                Dim tagText As String = "Wujudkan kualitas perkuliahan yang transparan, objektif, dan berkesinambungan."
                Dim tagRect As New RectangleF(leftMargin, tagY, descW, 50.0F)
                g.DrawString(tagText, tagFont, descBrush, tagRect)
            End Using
        End Using

        ' 6. Footer Minimalis di Sudut Kiri Bawah
        Dim footerY As Single = rect.Height - 38.0F
        If footerY > tagY + 60.0F Then
            Using footerFont As New Font("Segoe UI", 8.0F, FontStyle.Regular)
                Using footerBrush As New SolidBrush(Color.FromArgb(135, 170, 205))
                    g.DrawString("Sistem Penjaminan Mutu Internal (SPMI)", footerFont, footerBrush, leftMargin, footerY)
                End Using
            End Using
        End If
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        g.Clear(RoundedHelper.GetParentBackColor(Me, Color.White))
        If Width < 2 OrElse Height < 2 Then Return

        g.SmoothingMode = SmoothingMode.AntiAlias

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
