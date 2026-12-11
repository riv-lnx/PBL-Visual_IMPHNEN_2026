Imports System.ComponentModel
Imports System.Drawing.Drawing2D

''' <summary>
''' Kotak input modern dengan sudut rounded, ikon sisi kiri, efek fokus aktif,
''' dan tombol mata (eye toggle) untuk kolom kata sandi.
''' </summary>
Public Class ModernInputBox
    Inherits UserControl

    Private WithEvents _txtInner As New TextBox()
    Private _icon As IconKind = IconKind.None
    Private _isPassword As Boolean = False
    Private _showTogglePassword As Boolean = False
    Private _passwordRevealed As Boolean = False
    Private _cornerRadius As Integer = 10
    Private _borderColor As Color = Color.FromArgb(226, 230, 238)
    Private _focusedBorderColor As Color = AppTheme.Primary
    Private _iconColor As Color = Color.FromArgb(148, 163, 184)
    Private _isFocused As Boolean = False
    Private _isHovered As Boolean = False
    Private _isEyeHovered As Boolean = False

    Public Shadows Event TextChanged As EventHandler
    Public Shadows Event KeyDown As KeyEventHandler

    <Category("Appearance"), Description("Ikon di sebelah kiri input")>
    Public Property Icon As IconKind
        Get
            Return _icon
        End Get
        Set(value As IconKind)
            _icon = value
            AdjustLayout()
            Invalidate()
        End Set
    End Property

    <Category("Appearance"), DefaultValue(""), Description("Teks placeholder saat input kosong")>
    Public Property PlaceholderText As String
        Get
            Return _txtInner.PlaceholderText
        End Get
        Set(value As String)
            _txtInner.PlaceholderText = value
        End Set
    End Property

    <Category("Behavior"), DefaultValue(False), Description("Apakah input berupa password")>
    Public Property IsPassword As Boolean
        Get
            Return _isPassword
        End Get
        Set(value As Boolean)
            _isPassword = value
            _passwordRevealed = False
            _txtInner.UseSystemPasswordChar = _isPassword
            AdjustLayout()
            Invalidate()
        End Set
    End Property

    <Category("Behavior"), DefaultValue(False), Description("Tampilkan tombol ikon mata untuk melihat/sembunyikan password")>
    Public Property ShowTogglePassword As Boolean
        Get
            Return _showTogglePassword
        End Get
        Set(value As Boolean)
            _showTogglePassword = value
            AdjustLayout()
            Invalidate()
        End Set
    End Property

    <Browsable(False)>
    Public Property PasswordRevealed As Boolean
        Get
            Return _passwordRevealed
        End Get
        Set(value As Boolean)
            _passwordRevealed = value
            If _isPassword Then
                _txtInner.UseSystemPasswordChar = Not _passwordRevealed
            End If
            Invalidate()
        End Set
    End Property

    <Category("Appearance"), DefaultValue(10), Description("Radius kelengkungan sudut (px)")>
    Public Property CornerRadius As Integer
        Get
            Return _cornerRadius
        End Get
        Set(value As Integer)
            _cornerRadius = Math.Max(0, value)
            Invalidate()
        End Set
    End Property

    <Category("Appearance"), Description("Warna garis tepi saat normal")>
    Public Property BorderColor As Color
        Get
            Return _borderColor
        End Get
        Set(value As Color)
            _borderColor = value
            Invalidate()
        End Set
    End Property

    <Category("Appearance"), Description("Warna garis tepi saat input aktif/fokus")>
    Public Property FocusedBorderColor As Color
        Get
            Return _focusedBorderColor
        End Get
        Set(value As Color)
            _focusedBorderColor = value
            Invalidate()
        End Set
    End Property

    <Category("Appearance"), Description("Warna ikon")>
    Public Property IconColor As Color
        Get
            Return _iconColor
        End Get
        Set(value As Color)
            _iconColor = value
            Invalidate()
        End Set
    End Property

    <Browsable(True), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)>
    Public Overrides Property Text As String
        Get
            Return _txtInner.Text
        End Get
        Set(value As String)
            _txtInner.Text = value
        End Set
    End Property

    ''' <summary>Akses langsung ke TextBox internal jika diperlukan kontrol lebih lanjut.</summary>
    <Browsable(False)>
    Public ReadOnly Property InnerTextBox As TextBox
        Get
            Return _txtInner
        End Get
    End Property

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw Or
                 ControlStyles.SupportsTransparentBackColor, True)
        SetStyle(ControlStyles.Selectable, False)
        Me.TabStop = False

        BackColor = Color.FromArgb(248, 250, 252)
        Size = New Size(320, 44)
        Cursor = Cursors.IBeam

        _txtInner.BorderStyle = BorderStyle.None
        _txtInner.BackColor = Color.FromArgb(248, 250, 252)
        _txtInner.Font = New Font("Segoe UI", 10.0F, FontStyle.Regular)
        _txtInner.ForeColor = AppTheme.TextDark
        _txtInner.TabStop = True
        _txtInner.TabIndex = 0

        Controls.Add(_txtInner)
        AdjustLayout()
    End Sub

    Protected Overrides Sub OnEnter(e As EventArgs)
        MyBase.OnEnter(e)
        _txtInner.Focus()
    End Sub

    Protected Overrides Sub OnGotFocus(e As EventArgs)
        MyBase.OnGotFocus(e)
        _txtInner.Focus()
    End Sub

    Protected Overrides Sub OnResize(e As EventArgs)
        MyBase.OnResize(e)
        AdjustLayout()
    End Sub

    Protected Overrides Sub OnFontChanged(e As EventArgs)
        MyBase.OnFontChanged(e)
        _txtInner.Font = Me.Font
        AdjustLayout()
    End Sub

    Private Sub AdjustLayout()
        If Width < 2 OrElse Height < 2 Then Return

        Dim leftPad As Integer = 14
        If _icon <> IconKind.None Then
            leftPad = 42
        End If

        Dim rightPad As Integer = 14
        If _isPassword AndAlso _showTogglePassword Then
            rightPad = 38
        End If

        Dim txtW As Integer = Math.Max(10, Width - leftPad - rightPad)
        Dim txtH As Integer = _txtInner.PreferredHeight
        Dim txtY As Integer = (Height - txtH) \ 2

        _txtInner.Location = New Point(leftPad, txtY)
        _txtInner.Width = txtW
    End Sub

    Private Function GetEyeButtonRect() As Rectangle
        Dim size As Integer = 32
        Return New Rectangle(Width - size - 6, (Height - size) \ 2, size, size)
    End Function

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        g.Clear(RoundedHelper.GetParentBackColor(Me, Color.White))
        If Width < 2 OrElse Height < 2 Then Return
        RoundedHelper.HighQuality(g)

        Dim bodyRect As New Rectangle(0, 0, Width - 1, Height - 1)

        ' 1. Latar Belakang
        Dim currentBg As Color = If(_isFocused, Color.White, BackColor)
        If _txtInner.BackColor <> currentBg Then _txtInner.BackColor = currentBg

        Using brBg As New SolidBrush(currentBg)
            RoundedHelper.FillRounded(g, brBg, bodyRect, _cornerRadius)
        End Using

        ' 2. Garis Tepi (Border)
        Dim currentBorder As Color
        Dim penWidth As Single = 1.0F
        If _isFocused Then
            currentBorder = _focusedBorderColor
            penWidth = 1.5F
        ElseIf _isHovered Then
            currentBorder = ControlPaint.Dark(_borderColor, 0.1F)
        Else
            currentBorder = _borderColor
        End If

        Using penBorder As New Pen(currentBorder, penWidth)
            RoundedHelper.DrawRounded(g, penBorder, bodyRect, _cornerRadius)
        End Using

        ' 3. Ikon Sebelah Kiri
        If _icon <> IconKind.None Then
            Dim glyph As String = IconHelper.GetGlyph(_icon)
            If Not String.IsNullOrEmpty(glyph) Then
                Dim iconFont As Font = IconHelper.GetFont(11.5F)
                Dim activeIconColor As Color = If(_isFocused, _focusedBorderColor, _iconColor)
                Dim iconRect As New Rectangle(12, 0, 24, Height)
                TextRenderer.DrawText(g, glyph, iconFont, iconRect, activeIconColor,
                                      TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPadding)
            End If
        End If

        ' 4. Ikon Toggle Password Mata (Sebelah Kanan)
        If _isPassword AndAlso _showTogglePassword Then
            Dim eyeRect As Rectangle = GetEyeButtonRect()
            Dim eyeGlyph As String = If(_passwordRevealed, IconHelper.GetGlyph(IconKind.EyeSlash), IconHelper.GetGlyph(IconKind.Eye))
            If String.IsNullOrEmpty(eyeGlyph) Then
                eyeGlyph = If(_passwordRevealed, "🐵", "👁")
            End If

            Dim eyeColor As Color = If(_isEyeHovered, _focusedBorderColor, Color.FromArgb(160, 174, 192))
            Dim eyeFont As Font = IconHelper.GetFont(11.0F)
            TextRenderer.DrawText(g, eyeGlyph, eyeFont, eyeRect, eyeColor,
                                  TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPadding)
        End If
    End Sub

    ' --- Event Handlers & Interaktivitas ---

    Private Sub _txtInner_Enter(sender As Object, e As EventArgs) Handles _txtInner.Enter
        _isFocused = True
        Invalidate()
    End Sub

    Private Sub _txtInner_Leave(sender As Object, e As EventArgs) Handles _txtInner.Leave
        _isFocused = False
        Invalidate()
    End Sub

    Private Sub _txtInner_TextChanged(sender As Object, e As EventArgs) Handles _txtInner.TextChanged
        RaiseEvent TextChanged(Me, e)
    End Sub

    Private Sub _txtInner_KeyDown(sender As Object, e As KeyEventArgs) Handles _txtInner.KeyDown
        If e.KeyCode = Keys.Tab Then
            Dim f As Form = Me.FindForm()
            If f IsNot Nothing Then
                f.SelectNextControl(Me, Not e.Shift, True, True, True)
                e.Handled = True
                e.SuppressKeyPress = True
                Return
            End If
        End If
        RaiseEvent KeyDown(Me, e)
    End Sub

    Protected Overrides Sub OnMouseEnter(e As EventArgs)
        MyBase.OnMouseEnter(e)
        _isHovered = True
        Invalidate()
    End Sub

    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        MyBase.OnMouseLeave(e)
        _isHovered = False
        _isEyeHovered = False
        Cursor = Cursors.IBeam
        Invalidate()
    End Sub

    Protected Overrides Sub OnMouseMove(e As MouseEventArgs)
        MyBase.OnMouseMove(e)
        If _isPassword AndAlso _showTogglePassword Then
            Dim wasEyeHovered As Boolean = _isEyeHovered
            _isEyeHovered = GetEyeButtonRect().Contains(e.Location)
            If _isEyeHovered <> wasEyeHovered Then
                Cursor = If(_isEyeHovered, Cursors.Hand, Cursors.IBeam)
                Invalidate()
            End If
        End If
    End Sub

    Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
        MyBase.OnMouseDown(e)
        If _isPassword AndAlso _showTogglePassword AndAlso GetEyeButtonRect().Contains(e.Location) Then
            _passwordRevealed = Not _passwordRevealed
            _txtInner.UseSystemPasswordChar = Not _passwordRevealed
            Invalidate()
            _txtInner.Focus()
        Else
            _txtInner.Focus()
        End If
    End Sub

    Public Shadows Sub Focus()
        _txtInner.Focus()
    End Sub

    Public Sub Clear()
        _txtInner.Clear()
    End Sub

    Public Sub SelectAll()
        _txtInner.SelectAll()
    End Sub

End Class
