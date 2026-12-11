Imports System.ComponentModel
Imports System.Drawing.Drawing2D

''' <summary>
''' Komponen Kartu Statistik Modern (StatCard):
''' Menampilkan label kategori di atas, nilai angka besar di tengah, keterangan tambahan di bawah,
''' serta badge ikon di sudut kanan atas dalam balutan card putih berbingkai rapi (seperti pada standar dashboard modern).
''' </summary>
Public Class StatCard
    Inherits Control

    Private _value As String = "0"
    Private _caption As String = ""
    Private _subtitle As String = ""
    Private _actionText As String = ""
    Private _filled As Boolean = True
    Private _showLeftDivider As Boolean = False
    Private _hover As Boolean = False
    Private _accentColor As Color = Color.Empty
    Private _valueColor As Color = Color.Empty
    Private _borderColor As Color = Color.FromArgb(226, 230, 238)
    Private _icon As IconKind = IconKind.None

    <Category("StatCard"), Description("Ikon badge pada sudut kanan atas kartu")>
    Public Property Icon As IconKind
        Get
            Return _icon
        End Get
        Set(value As IconKind)
            _icon = value
            Invalidate()
        End Set
    End Property

    <Category("StatCard"), DefaultValue(GetType(Color), "Empty")>
    Public Property AccentColor As Color
        Get
            Return _accentColor
        End Get
        Set(value As Color)
            _accentColor = value
            Invalidate()
        End Set
    End Property

    <Category("StatCard"), DefaultValue(GetType(Color), "Empty")>
    Public Property ValueColor As Color
        Get
            Return _valueColor
        End Get
        Set(value As Color)
            _valueColor = value
            Invalidate()
        End Set
    End Property

    <Category("StatCard")>
    Public Property BorderColor As Color
        Get
            Return _borderColor
        End Get
        Set(value As Color)
            _borderColor = value
            Invalidate()
        End Set
    End Property

    <Category("StatCard"), DefaultValue("0")>
    Public Property Value As String
        Get
            Return _value
        End Get
        Set(value As String)
            _value = value
            Invalidate()
        End Set
    End Property

    <Category("StatCard"), DefaultValue(""), Description("Label kategori di bagian atas kartu")>
    Public Property Caption As String
        Get
            Return _caption
        End Get
        Set(value As String)
            _caption = value
            Invalidate()
        End Set
    End Property

    <Category("StatCard"), DefaultValue(""), Description("Teks keterangan tambahan di bawah angka statistik")>
    Public Property Subtitle As String
        Get
            Return _subtitle
        End Get
        Set(value As String)
            _subtitle = value
            Invalidate()
        End Set
    End Property

    <Category("StatCard"), DefaultValue(""), Description("Teks tautan aksi (menjadikan kartu interaktif)")>
    Public Property ActionText As String
        Get
            Return _actionText
        End Get
        Set(value As String)
            _actionText = value
            Invalidate()
        End Set
    End Property

    <Category("StatCard"), DefaultValue(True)>
    Public Property Filled As Boolean
        Get
            Return _filled
        End Get
        Set(value As Boolean)
            _filled = value
            Invalidate()
        End Set
    End Property

    <Category("StatCard"), DefaultValue(False)>
    Public Property ShowLeftDivider As Boolean
        Get
            Return _showLeftDivider
        End Get
        Set(value As Boolean)
            _showLeftDivider = value
            Invalidate()
        End Set
    End Property

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
        SetStyle(ControlStyles.Selectable, False)
        Me.TabStop = False
    End Sub

    ''' <summary>
    ''' Menghitung tinggi minimum kartu secara dinamis berdasarkan tinggi font aktual dan skala DPI
    ''' agar judul, angka nilai besar, dan keterangan tidak pernah saling menimpa pada 100%/125%/150% DPI.
    ''' </summary>
    Public Function GetRequiredHeight() As Integer
        Dim accentH As Integer = If(_accentColor <> Color.Empty, RoundedHelper.Px(Me, 4), 0)
        Dim padTop As Integer = RoundedHelper.Px(Me, 12)
        Dim padBottom As Integer = RoundedHelper.Px(Me, 12)
        Dim gapCapVal As Integer = RoundedHelper.Px(Me, 4)
        Dim gapValSub As Integer = RoundedHelper.Px(Me, 6)
        Dim flags As TextFormatFlags = TextFormatFlags.NoPadding Or TextFormatFlags.SingleLine

        Dim capH As Integer
        Dim valH As Integer
        Dim subH As Integer
        Using fCap As New Font("Segoe UI", 8.0F, FontStyle.Bold)
            capH = TextRenderer.MeasureText("A", fCap, Size.Empty, flags).Height
        End Using
        Using fVal As New Font("Segoe UI", 19.0F, FontStyle.Bold)
            valH = TextRenderer.MeasureText("0", fVal, Size.Empty, flags).Height
        End Using
        Using fSub As New Font("Segoe UI", 8.5F, FontStyle.Regular)
            subH = TextRenderer.MeasureText("A", fSub, Size.Empty, flags).Height
        End Using

        Return accentH + padTop + capH + gapCapVal + valH + gapValSub + subH + padBottom
    End Function

    Public Overrides Function GetPreferredSize(proposedSize As Size) As Size
        Dim reqH As Integer = GetRequiredHeight()
        Dim w As Integer = If(proposedSize.Width > 0, proposedSize.Width, Math.Max(RoundedHelper.Px(Me, 180), Width))
        Return New Size(w, reqH)
    End Function

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        g.Clear(RoundedHelper.GetParentBackColor(Me, Color.FromArgb(244, 246, 250)))
        If Width < 4 OrElse Height < 4 Then Return
        RoundedHelper.HighQuality(g)

        Dim clickable As Boolean = Not String.IsNullOrEmpty(_actionText)
        Dim accentH As Integer = If(_accentColor <> Color.Empty, RoundedHelper.Px(Me, 4), 0)

        ' 1. Latar Kartu Putih Bergaris Tepi (Card Container)
        If _filled Then
            Dim cardRect As New Rectangle(0, 0, Width - 1, Height - 1)
            Dim cornerRad As Integer = RoundedHelper.Px(Me, 12)

            Using br As New SolidBrush(If(_hover AndAlso clickable, AppTheme.SurfaceHover, Color.White))
                RoundedHelper.FillRounded(g, br, cardRect, cornerRad)
            End Using

            Using pen As New Pen(_borderColor, 1)
                Using path = RoundedHelper.RoundedRectPath(cardRect, cornerRad)
                    g.DrawPath(pen, path)
                End Using
            End Using

            ' Aksen warna strip atas jika disetel
            If _accentColor <> Color.Empty Then
                Using brAccent As New SolidBrush(_accentColor)
                    Using pathTop = RoundedHelper.RoundedRectTopPath(New Rectangle(0, 0, Width - 1, accentH), cornerRad)
                        g.FillPath(brAccent, pathTop)
                    End Using
                End Using
            End If
        End If

        ' Garis pemisah kiri jika aktif
        If _showLeftDivider Then
            Using pen As New Pen(AppTheme.Border)
                g.DrawLine(pen, 0, RoundedHelper.Px(Me, 8), 0, Height - RoundedHelper.Px(Me, 8))
            End Using
        End If

        Dim padX As Integer = RoundedHelper.Px(Me, 16)
        Dim padTop As Integer = accentH + RoundedHelper.Px(Me, 12)
        Dim padBottom As Integer = RoundedHelper.Px(Me, 12)
        Dim gapCapVal As Integer = RoundedHelper.Px(Me, 4)
        Dim gapValSub As Integer = RoundedHelper.Px(Me, 6)
        Dim measureFlags As TextFormatFlags = TextFormatFlags.NoPadding Or TextFormatFlags.SingleLine

        ' 2. Ikon Badge di Sudut Kanan Atas
        Dim iconBadgeW As Integer = 0
        If _icon <> IconKind.None Then
            Dim badgeSize As Integer = RoundedHelper.Px(Me, 36)
            Dim badgeX As Integer = Width - padX - badgeSize
            Dim badgeY As Integer = padTop
            Dim badgeRect As New Rectangle(badgeX, badgeY, badgeSize, badgeSize)
            iconBadgeW = badgeSize + RoundedHelper.Px(Me, 10)

            Dim badgeBgColor As Color
            Dim badgeIconColor As Color
            If _accentColor <> Color.Empty Then
                badgeBgColor = Color.FromArgb(32, _accentColor)
                badgeIconColor = _accentColor
            Else
                badgeBgColor = Color.FromArgb(238, 246, 255)
                badgeIconColor = AppTheme.Primary
            End If

            Using brBadge As New SolidBrush(badgeBgColor)
                Using pathBadge = RoundedHelper.RoundedRectPath(badgeRect, RoundedHelper.Px(Me, 8))
                    g.FillPath(brBadge, pathBadge)
                End Using
            End Using

            Dim glyph As String = IconHelper.GetGlyph(_icon)
            If Not String.IsNullOrEmpty(glyph) Then
                Dim iconFont As Font = IconHelper.GetFont(11.5F)
                TextRenderer.DrawText(g, glyph, iconFont, badgeRect, badgeIconColor,
                                      TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPadding)
            End If
        End If

        Dim innerW As Integer = Math.Max(0, Width - padX * 2 - iconBadgeW)
        Dim fullInnerW As Integer = Math.Max(0, Width - padX * 2)
        Dim hasBottomText As Boolean = clickable OrElse Not String.IsNullOrEmpty(_subtitle)

        ' Ukur tinggi teks aktual agar susunan vertikal selalu bebas tumpang tindih
        Dim capH As Integer = 0
        Dim subH As Integer = 0
        Using fCap As New Font("Segoe UI", 8.0F, FontStyle.Bold)
            If Not String.IsNullOrEmpty(_caption) Then
                capH = TextRenderer.MeasureText("A", fCap, Size.Empty, measureFlags).Height
            End If
        End Using
        If hasBottomText Then
            Using fSubMeasure As New Font("Segoe UI", If(clickable, 8.75F, 8.5F), If(clickable, FontStyle.Bold, FontStyle.Regular))
                subH = TextRenderer.MeasureText("A", fSubMeasure, Size.Empty, measureFlags).Height
            End Using
        End If

        ' Pilih ukuran font nilai yang paling pas bila tinggi kontainer terbatas
        Dim availForValue As Integer = Height - padTop - padBottom - capH - If(capH > 0, gapCapVal, 0) - If(hasBottomText, gapValSub + subH, 0)
        Dim valFontSize As Single = 19.0F
        For Each candidateSize As Single In New Single() {19.0F, 16.0F, 13.5F, 11.5F}
            Using fTest As New Font("Segoe UI", candidateSize, FontStyle.Bold)
                Dim hTest As Integer = TextRenderer.MeasureText("0", fTest, Size.Empty, measureFlags).Height
                valFontSize = candidateSize
                If hTest <= availForValue Then Exit For
            End Using
        Next

        ' Bila masih sempit, kurangi padding vertikal secara proporsional
        Dim curY As Integer = padTop
        Using fVal As New Font("Segoe UI", valFontSize, FontStyle.Bold)
            Dim valH As Integer = TextRenderer.MeasureText("0", fVal, Size.Empty, measureFlags).Height
            Dim totalContentH As Integer = capH + If(capH > 0, gapCapVal, 0) + valH + If(hasBottomText, gapValSub + subH, 0)
            If curY + totalContentH + padBottom > Height Then
                curY = Math.Max(accentH + RoundedHelper.Px(Me, 4), (Height - totalContentH) \ 2)
            End If

            ' 3. Label Kategori di Atas (Uppercase Bold)
            If capH > 0 Then
                Using fCap As New Font("Segoe UI", 8.0F, FontStyle.Bold)
                    Dim capColor As Color = If(_accentColor <> Color.Empty, _accentColor, AppTheme.Primary)
                    TextRenderer.DrawText(g, _caption.ToUpper(), fCap, New Rectangle(padX, curY, innerW, capH + 2), capColor,
                                          TextFormatFlags.Left Or TextFormatFlags.Top Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPadding Or TextFormatFlags.NoPrefix)
                End Using
                curY += capH + gapCapVal
            End If

            ' 4. Angka Nilai Besar di Tengah (Value)
            Dim vCol As Color = If(_valueColor <> Color.Empty, _valueColor, AppTheme.TextDark)
            TextRenderer.DrawText(g, _value, fVal, New Rectangle(padX, curY, innerW, valH + 2), vCol,
                                  TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPadding Or TextFormatFlags.NoPrefix)
            curY += valH + gapValSub
        End Using

        ' 5. Keterangan Subtitle di Bawah atau Tautan Aksi (dijamin di bawah angka nilai)
        Dim bottomY As Integer = Math.Max(curY, Height - padBottom - subH)
        If clickable Then
            Using fAct As New Font("Segoe UI", 8.75F, FontStyle.Bold)
                TextRenderer.DrawText(g, _actionText & "  " & ChrW(&H203A), fAct,
                                      New Rectangle(padX, bottomY, fullInnerW, subH + 2), AppTheme.Primary,
                                      TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPadding Or TextFormatFlags.NoPrefix)
            End Using
        ElseIf Not String.IsNullOrEmpty(_subtitle) Then
            Using fSub As New Font("Segoe UI", 8.5F, FontStyle.Regular)
                TextRenderer.DrawText(g, _subtitle, fSub,
                                      New Rectangle(padX, bottomY, fullInnerW, subH + 2), AppTheme.TextSecondary,
                                      TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPadding Or TextFormatFlags.NoPrefix)
            End Using
        End If
    End Sub

    Protected Overrides Sub OnMouseEnter(e As EventArgs)
        _hover = True
        Cursor = If(_actionText <> "", Cursors.Hand, Cursors.Default)
        Invalidate()
        MyBase.OnMouseEnter(e)
    End Sub

    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        _hover = False
        Cursor = Cursors.Default
        Invalidate()
        MyBase.OnMouseLeave(e)
    End Sub

End Class
