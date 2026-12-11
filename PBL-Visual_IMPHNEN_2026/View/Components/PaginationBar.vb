Imports System.ComponentModel

''' <summary>
''' Komponen footer paginasi modern untuk tabel data:
''' Menampilkan informasi rentang data di sisi kiri ("Menampilkan 1 - 10 dari 48 mahasiswa")
''' dan tombol navigasi halaman di sisi kanan ("Sebelumnya", 1, 2, 3, "Selanjutnya").
''' </summary>
Public Class PaginationBar
    Inherits UserControl

    Public Event PageChanged(newPage As Integer)

    Private _currentPage As Integer = 1
    Private _totalPages As Integer = 1
    Private _totalItems As Integer = 0
    Private _pageSize As Integer = 10
    Private _itemLabel As String = "data"

    Private ReadOnly _lblInfo As New Label()
    Private ReadOnly _flpButtons As New FlowLayoutPanel()
    Private Shared ReadOnly _btnFontBold As New Font("Segoe UI", 8.5F, FontStyle.Bold)
    Private Shared ReadOnly _btnFontRegular As New Font("Segoe UI", 8.5F, FontStyle.Regular)

    Public Sub New()
        SetStyle(ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
        BackColor = Color.White
        Height = 46
        Padding = New Padding(4, 6, 4, 2)

        _lblInfo.AutoSize = False
        _lblInfo.Dock = DockStyle.Fill
        _lblInfo.AutoEllipsis = True
        _lblInfo.Font = New Font("Segoe UI", 8.75F)
        _lblInfo.ForeColor = AppTheme.TextSecondary
        _lblInfo.TextAlign = ContentAlignment.MiddleLeft
        _lblInfo.Text = "Menampilkan 0 data"

        _flpButtons.Dock = DockStyle.Right
        _flpButtons.AutoSize = True
        _flpButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink
        _flpButtons.FlowDirection = FlowDirection.LeftToRight
        _flpButtons.WrapContents = False
        _flpButtons.BackColor = Color.Transparent
        _flpButtons.Padding = New Padding(0, 2, 0, 0)

        Controls.Add(_lblInfo)
        Controls.Add(_flpButtons)
    End Sub

    Public Sub UpdateState(currentPage As Integer, pageSize As Integer, totalItems As Integer, Optional itemLabel As String = "data")
        _pageSize = Math.Max(1, pageSize)
        _totalItems = Math.Max(0, totalItems)
        _totalPages = Math.Max(1, CInt(Math.Ceiling(_totalItems / CDbl(_pageSize))))
        _currentPage = Math.Max(1, Math.Min(currentPage, _totalPages))
        _itemLabel = itemLabel

        If _totalItems = 0 Then
            _lblInfo.Text = "Menampilkan 0 " & _itemLabel
        Else
            Dim startIdx As Integer = (_currentPage - 1) * _pageSize + 1
            Dim endIdx As Integer = Math.Min(_currentPage * _pageSize, _totalItems)
            _lblInfo.Text = String.Format("Menampilkan {0} - {1} dari {2} {3}", startIdx, endIdx, _totalItems, _itemLabel)
        End If

        RebuildButtons()
    End Sub

    Private Sub RebuildButtons()
        _flpButtons.SuspendLayout()
        For i As Integer = _flpButtons.Controls.Count - 1 To 0 Step -1
            Dim oldCtrl = _flpButtons.Controls(i)
            _flpButtons.Controls.RemoveAt(i)
            oldCtrl.Dispose()
        Next

        ' Tombol Sebelumnya
        Dim btnPrev = CreatePageButton("Sebelumnya", 88, False, _currentPage > 1)
        AddHandler btnPrev.Click, Sub() RaiseEvent PageChanged(_currentPage - 1)
        _flpButtons.Controls.Add(btnPrev)

        ' Rentang nomor halaman (maksimal 5 tombol halaman ditampilkan)
        Dim maxButtons As Integer = 5
        Dim startPage As Integer = Math.Max(1, _currentPage - 2)
        Dim endPage As Integer = Math.Min(_totalPages, startPage + maxButtons - 1)
        If endPage - startPage + 1 < maxButtons Then
            startPage = Math.Max(1, endPage - maxButtons + 1)
        End If

        For p As Integer = startPage To endPage
            Dim pageNum As Integer = p
            Dim isActive As Boolean = (pageNum = _currentPage)
            Dim btnNum = CreatePageButton(pageNum.ToString(), 32, isActive, True)
            If Not isActive Then
                AddHandler btnNum.Click, Sub() RaiseEvent PageChanged(pageNum)
            End If
            _flpButtons.Controls.Add(btnNum)
        Next

        ' Tombol Selanjutnya
        Dim btnNext = CreatePageButton("Selanjutnya", 88, False, _currentPage < _totalPages)
        AddHandler btnNext.Click, Sub() RaiseEvent PageChanged(_currentPage + 1)
        _flpButtons.Controls.Add(btnNext)

        _flpButtons.ResumeLayout()
    End Sub

    Private Function CreatePageButton(text As String, width As Integer, isActive As Boolean, isEnabled As Boolean) As RoundedButton
        Dim btn As New RoundedButton() With {
            .Text = text,
            .Size = New Size(width, 30),
            .CornerRadius = 6,
            .ShowShadow = False,
            .Font = If(isActive, _btnFontBold, _btnFontRegular),
            .BackColor = If(isActive, AppTheme.Primary, Color.White),
            .ForeColor = If(isActive, Color.White, If(isEnabled, AppTheme.TextDark, Color.FromArgb(148, 163, 184))),
            .BorderColor = If(isActive, AppTheme.Primary, Color.FromArgb(226, 232, 240)),
            .BorderThickness = If(isActive, 0, 1),
            .Enabled = isEnabled,
            .Margin = New Padding(3, 0, 3, 0)
        }
        Return btn
    End Function

End Class
