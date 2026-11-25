Imports System.Drawing.Drawing2D
Imports System.IO
Imports System.Reflection
Imports System.Runtime.InteropServices

''' <summary>
''' Helper untuk memuat dan menggambar logo resmi aplikasi dari Assets\img\logoPNJ.png.
''' Otomatis memangkas padding transparan berlebih agar logo tampil tajam dan proporsional.
''' </summary>
Public Module AppLogoHelper

    Private _cachedLogo As Image
    Private _cachedIcon As Icon
    Private _loaded As Boolean = False

    <DllImport("user32.dll", SetLastError:=True)>
    Private Function DestroyIcon(hIcon As IntPtr) As Boolean
    End Function

    ''' <summary>Mengembalikan gambar logo aplikasi (di-cache, jangan di-Dispose).</summary>
    Public Function GetLogoImage() As Image
        If Not _loaded Then
            _loaded = True
            _cachedLogo = LoadAndTrimLogo()
        End If
        Return _cachedLogo
    End Function

    ''' <summary>Mengembalikan ikon jendela (Form.Icon) dari logo aplikasi.</summary>
    Public Function GetAppIcon() As Icon
        If _cachedIcon IsNot Nothing Then Return _cachedIcon

        Dim logo As Image = GetLogoImage()
        If logo Is Nothing Then Return Nothing

        Try
            Using bmp As New Bitmap(64, 64)
                Using g As Graphics = Graphics.FromImage(bmp)
                    g.Clear(Color.Transparent)
                    DrawLogo(g, New Rectangle(2, 2, 60, 60))
                End Using
                Dim hIcon As IntPtr = bmp.GetHicon()
                Try
                    Using raw As Icon = Icon.FromHandle(hIcon)
                        _cachedIcon = DirectCast(raw.Clone(), Icon)
                    End Using
                Finally
                    DestroyIcon(hIcon)
                End Try
            End Using
        Catch
            _cachedIcon = Nothing
        End Try

        Return _cachedIcon
    End Function

    ''' <summary>Menggambar logo ke Graphics di dalam targetRect secara proporsional dengan kualitas tinggi.</summary>
    Public Sub DrawLogo(g As Graphics, targetRect As Rectangle)
        Dim logo As Image = GetLogoImage()
        If logo Is Nothing OrElse targetRect.Width <= 0 OrElse targetRect.Height <= 0 Then Return

        Dim prevInterp = g.InterpolationMode
        Dim prevSmooth = g.SmoothingMode
        Dim prevOffset = g.PixelOffsetMode

        g.InterpolationMode = InterpolationMode.HighQualityBicubic
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.PixelOffsetMode = PixelOffsetMode.HighQuality

        Dim scale As Single = Math.Min(CSng(targetRect.Width) / logo.Width, CSng(targetRect.Height) / logo.Height)
        Dim drawW As Single = logo.Width * scale
        Dim drawH As Single = logo.Height * scale
        Dim drawX As Single = targetRect.X + (targetRect.Width - drawW) / 2.0F
        Dim drawY As Single = targetRect.Y + (targetRect.Height - drawH) / 2.0F

        g.DrawImage(logo, drawX, drawY, drawW, drawH)

        g.InterpolationMode = prevInterp
        g.SmoothingMode = prevSmooth
        g.PixelOffsetMode = prevOffset
    End Sub

    Private Function LoadAndTrimLogo() As Image
        Dim raw As Bitmap = LoadRawBitmap()
        If raw Is Nothing Then Return Nothing

        Try
            Return TrimTransparentPadding(raw)
        Finally
            raw.Dispose()
        End Try
    End Function

    Private Function LoadRawBitmap() As Bitmap
        ' 1. Prioritas utama: Embedded Resource di assembly
        Try
            Dim asm As Assembly = GetType(AppLogoHelper).Assembly
            Dim resName As String = asm.GetManifestResourceNames().
                FirstOrDefault(Function(n) n.EndsWith("logoPNJ.png", StringComparison.OrdinalIgnoreCase))

            If Not String.IsNullOrEmpty(resName) Then
                Using stream As Stream = asm.GetManifestResourceStream(resName)
                    If stream IsNot Nothing Then
                        Using temp As New Bitmap(stream)
                            Return New Bitmap(temp)
                        End Using
                    End If
                End Using
            End If
        Catch
        End Try

        ' 2. Fallback: cari file Assets\img\logoPNJ.png pada direktori kerja / induk (termasuk mode Designer)
        Try
            Dim dir As New DirectoryInfo(AppContext.BaseDirectory)
            For i As Integer = 0 To 5
                If dir Is Nothing Then Exit For
                Dim candidate As String = Path.Combine(dir.FullName, "Assets", "img", "logoPNJ.png")
                If File.Exists(candidate) Then
                    Using fs As New FileStream(candidate, FileMode.Open, FileAccess.Read, FileShare.ReadWrite)
                        Using temp As New Bitmap(fs)
                            Return New Bitmap(temp)
                        End Using
                    End Using
                End If
                dir = dir.Parent
            Next
        Catch
        End Try

        Return Nothing
    End Function

    ''' <summary>Memangkas area transparan kosong di tepi gambar agar ukuran tampil optimal.</summary>
    Private Function TrimTransparentPadding(source As Bitmap) As Bitmap
        Dim w As Integer = source.Width
        Dim h As Integer = source.Height
        Dim minX As Integer = w
        Dim minY As Integer = h
        Dim maxX As Integer = -1
        Dim maxY As Integer = -1

        ' Pemindaian cepat langkah 2px untuk menemukan batas konten non-transparan
        For y As Integer = 0 To h - 1 Step 2
            For x As Integer = 0 To w - 1 Step 2
                If source.GetPixel(x, y).A > 15 Then
                    If x < minX Then minX = x
                    If y < minY Then minY = y
                    If x > maxX Then maxX = x
                    If y > maxY Then maxY = y
                End If
            Next
        Next

        If maxX < minX OrElse maxY < minY Then
            Return New Bitmap(source)
        End If

        ' Tambahkan sedikit margin aman 4px agar tepi anti-alias tidak terpotong
        Dim margin As Integer = 4
        minX = Math.Max(0, minX - margin)
        minY = Math.Max(0, minY - margin)
        maxX = Math.Min(w - 1, maxX + margin)
        maxY = Math.Min(h - 1, maxY + margin)

        Dim cropRect As New Rectangle(minX, minY, maxX - minX + 1, maxY - minY + 1)
        Dim result As New Bitmap(cropRect.Width, cropRect.Height, Imaging.PixelFormat.Format32bppArgb)
        Using g As Graphics = Graphics.FromImage(result)
            g.DrawImage(source, New Rectangle(0, 0, cropRect.Width, cropRect.Height), cropRect, GraphicsUnit.Pixel)
        End Using
        Return result
    End Function

End Module
