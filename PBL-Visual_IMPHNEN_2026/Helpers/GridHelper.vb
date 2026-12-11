Imports System.Drawing.Drawing2D

''' <summary>
''' Menyeragamkan tampilan DataGridView (bawaan Visual Studio) dengan tema aplikasi modern,
''' mencakup alternating rows, padding proporsional, serta pill badge renderer untuk kolom status.
''' </summary>
Public Module GridHelper

    Private ReadOnly _defaultHeaderFont As New Font("Segoe UI", 9.0F, FontStyle.Bold)
    Private ReadOnly _modernHeaderFont As New Font("Segoe UI", 8.25F, FontStyle.Bold)
    Private ReadOnly _modernCellFont As New Font("Segoe UI", 9.0F, FontStyle.Regular)
    Private ReadOnly _emptyStateFont As New Font("Segoe UI", 9.5F, FontStyle.Italic)

    Public Sub StyleGrid(grid As DataGridView)
        grid.SuspendLayout()

        grid.BorderStyle = BorderStyle.None
        grid.BackgroundColor = AppTheme.Surface
        grid.GridColor = AppTheme.Border
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single
        grid.EnableHeadersVisualStyles = False
        grid.RowHeadersVisible = False
        grid.ShowCellToolTips = True

        grid.AllowUserToAddRows = False
        grid.AllowUserToDeleteRows = False
        grid.AllowUserToResizeRows = False
        grid.ReadOnly = True
        grid.MultiSelect = False
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        grid.ColumnHeadersHeight = RoundedHelper.Px(grid, 44)
        grid.RowTemplate.Height = RoundedHelper.Px(grid, 42)

        With grid.ColumnHeadersDefaultCellStyle
            .BackColor = Color.FromArgb(241, 245, 249)
            .ForeColor = Color.FromArgb(71, 85, 105)
            .Font = _defaultHeaderFont
            .SelectionBackColor = Color.FromArgb(241, 245, 249)
            .SelectionForeColor = Color.FromArgb(71, 85, 105)
            .Alignment = DataGridViewContentAlignment.MiddleLeft
            .Padding = New Padding(RoundedHelper.Px(grid, 12), 0, RoundedHelper.Px(grid, 12), 0)
            .WrapMode = DataGridViewTriState.False
        End With

        With grid.DefaultCellStyle
            .BackColor = AppTheme.Surface
            .ForeColor = AppTheme.TextDark
            .SelectionBackColor = Color.FromArgb(226, 238, 252)
            .SelectionForeColor = AppTheme.TextDark
            .Padding = New Padding(RoundedHelper.Px(grid, 12), 0, RoundedHelper.Px(grid, 12), 0)
            .WrapMode = DataGridViewTriState.False
        End With

        With grid.AlternatingRowsDefaultCellStyle
            .BackColor = Color.FromArgb(248, 250, 252)
            .ForeColor = AppTheme.TextDark
            .SelectionBackColor = Color.FromArgb(226, 238, 252)
            .SelectionForeColor = AppTheme.TextDark
            .Padding = New Padding(RoundedHelper.Px(grid, 12), 0, RoundedHelper.Px(grid, 12), 0)
            .WrapMode = DataGridViewTriState.False
        End With

        ' Terapkan batas minimum lebar kolom agar teks header tidak terpotong atau ter-enter ke bawah
        AutoFitHeaderWidths(grid)

        ' Pastikan setiap kolom yang ditambahkan kemudian juga memiliki MinimumWidth dan WrapMode yang rapi
        RemoveHandler grid.ColumnAdded, AddressOf Grid_ColumnAdded
        AddHandler grid.ColumnAdded, AddressOf Grid_ColumnAdded

        EnableSorting(grid)
        grid.ResumeLayout()
    End Sub

    Private Sub Grid_ColumnAdded(sender As Object, e As DataGridViewColumnEventArgs)
        If e.Column Is Nothing Then Return
        Dim grid = TryCast(sender, DataGridView)
        If grid Is Nothing Then Return

        e.Column.HeaderCell.Style.WrapMode = DataGridViewTriState.False
        e.Column.DefaultCellStyle.WrapMode = DataGridViewTriState.False

        If Not String.IsNullOrEmpty(e.Column.HeaderText) Then
            Dim font = grid.ColumnHeadersDefaultCellStyle.Font
            If font Is Nothing Then font = grid.Font
            Dim textSize = TextRenderer.MeasureText(e.Column.HeaderText, font)
            Dim reqWidth = textSize.Width + RoundedHelper.Px(grid, 24)
            If e.Column.MinimumWidth < reqWidth Then
                e.Column.MinimumWidth = reqWidth
            End If
        End If

        If e.Column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter Then
            e.Column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
        End If
    End Sub

    ''' <summary>
    ''' Menyesuaikan MinimumWidth setiap kolom secara cerdas berdasarkan panjang teks HeaderText,
    ''' ditambah padding dan indikator sorting, agar judul kolom tidak terpotong atau ter-enter ke bawah.
    ''' </summary>
    Public Sub AutoFitHeaderWidths(grid As DataGridView)
        If grid Is Nothing OrElse grid.Columns.Count = 0 Then Return

        Dim headerFont = grid.ColumnHeadersDefaultCellStyle.Font
        If headerFont Is Nothing Then headerFont = grid.Font

        For Each col As DataGridViewColumn In grid.Columns
            col.HeaderCell.Style.WrapMode = DataGridViewTriState.False
            col.DefaultCellStyle.WrapMode = DataGridViewTriState.False

            If Not String.IsNullOrEmpty(col.HeaderText) Then
                Dim textSize = TextRenderer.MeasureText(col.HeaderText, headerFont)
                ' Text width + padding (16px) + sort icon space (8px) = +24px agar kolom banyak tetap muat tanpa scroll horizontal
                Dim reqWidth = textSize.Width + RoundedHelper.Px(grid, 24)
                If col.MinimumWidth < reqWidth Then
                    col.MinimumWidth = reqWidth
                End If
            End If

            ' Jika sel diatur rata tengah (center), selaraskan juga posisi teks header di tengah
            If col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter Then
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
            End If
        Next
    End Sub

    ''' <summary>
    ''' Mengaktifkan sorting interaktif cerdas pada DataGridView saat header kolom diklik.
    ''' Mendukung perbandingan angka, tanggal, dan teks alami, serta memperbarui nomor urut kolom 'No'.
    ''' </summary>
    Public Sub EnableSorting(grid As DataGridView)
        If grid Is Nothing Then Return

        For Each col As DataGridViewColumn In grid.Columns
            col.SortMode = DataGridViewColumnSortMode.Programmatic
        Next

        RemoveHandler grid.ColumnHeaderMouseClick, AddressOf Grid_ColumnHeaderMouseClick
        AddHandler grid.ColumnHeaderMouseClick, AddressOf Grid_ColumnHeaderMouseClick
    End Sub

    Private Sub Grid_ColumnHeaderMouseClick(sender As Object, e As DataGridViewCellMouseEventArgs)
        Dim grid As DataGridView = TryCast(sender, DataGridView)
        If grid Is Nothing OrElse e.ColumnIndex < 0 OrElse e.ColumnIndex >= grid.Columns.Count Then Return

        Dim col As DataGridViewColumn = grid.Columns(e.ColumnIndex)
        If col.Name = "colNo" OrElse col.Name = "colAksi" Then Return

        Dim order As SortOrder = If(col.HeaderCell.SortGlyphDirection = SortOrder.Ascending, SortOrder.Descending, SortOrder.Ascending)

        For Each c As DataGridViewColumn In grid.Columns
            If c IsNot col Then c.HeaderCell.SortGlyphDirection = SortOrder.None
        Next
        col.HeaderCell.SortGlyphDirection = order

        Dim comparer As New DataGridSmartRowComparer(e.ColumnIndex, order)
        grid.Sort(comparer)

        RenumberRows(grid)
    End Sub

    ''' <summary>Memperbarui nomor urut pada kolom No / kolom pertama agar tetap 1, 2, 3... setelah sorting.</summary>
    Public Sub RenumberRows(grid As DataGridView)
        If grid Is Nothing OrElse grid.Rows.Count = 0 Then Return

        Dim noColIdx As Integer = -1
        If grid.Columns.Contains("colNo") Then
            noColIdx = grid.Columns("colNo").Index
        ElseIf grid.Columns.Count > 0 AndAlso (grid.Columns(0).HeaderText.Trim().ToLower() = "no" OrElse grid.Columns(0).HeaderText.Trim() = "#") Then
            noColIdx = 0
        End If

        If noColIdx >= 0 Then
            For i As Integer = 0 To grid.Rows.Count - 1
                grid.Rows(i).Cells(noColIdx).Value = (i + 1).ToString()
            Next
        End If
    End Sub

    ''' <summary>
    ''' Comparer pintar yang membedakan angka numerik, tanggal, dan teks biasa.
    ''' </summary>
    Private Class DataGridSmartRowComparer
        Implements IComparer

        Private ReadOnly _colIndex As Integer
        Private ReadOnly _order As SortOrder

        Public Sub New(colIndex As Integer, order As SortOrder)
            _colIndex = colIndex
            _order = order
        End Sub

        Public Function Compare(x As Object, y As Object) As Integer Implements IComparer.Compare
            Dim row1 As DataGridViewRow = TryCast(x, DataGridViewRow)
            Dim row2 As DataGridViewRow = TryCast(y, DataGridViewRow)
            If row1 Is Nothing OrElse row2 Is Nothing Then Return 0

            Dim val1 = row1.Cells(_colIndex).Value
            Dim val2 = row2.Cells(_colIndex).Value

            Dim res As Integer = CompareValues(val1, val2)
            If _order = SortOrder.Descending Then res = -res
            Return res
        End Function

        Private Function CompareValues(val1 As Object, val2 As Object) As Integer
            If val1 Is Nothing AndAlso val2 Is Nothing Then Return 0
            If val1 Is Nothing Then Return -1
            If val2 Is Nothing Then Return 1

            Dim str1 As String = val1.ToString().Trim()
            Dim str2 As String = val2.ToString().Trim()

            If str1 = "-" AndAlso str2 <> "-" Then Return -1
            If str2 = "-" AndAlso str1 <> "-" Then Return 1

            ' Bersihkan suffix seperti " mhs", " butir", " pengampuan", " sks", " / 5.00", "%"
            Dim clean1 = BersihkanAngka(str1)
            Dim clean2 = BersihkanAngka(str2)

            Dim num1 As Double
            Dim num2 As Double
            If Double.TryParse(clean1, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, num1) AndAlso
               Double.TryParse(clean2, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, num2) Then
                Return num1.CompareTo(num2)
            End If

            Dim d1 As Date
            Dim d2 As Date
            If Date.TryParse(str1, d1) AndAlso Date.TryParse(str2, d2) Then
                Return d1.CompareTo(d2)
            End If

            Return String.Compare(str1, str2, StringComparison.OrdinalIgnoreCase)
        End Function

        Private Function BersihkanAngka(input As String) As String
            Dim s = input
            Dim slashIdx = s.IndexOf("/"c)
            If slashIdx > 0 Then s = s.Substring(0, slashIdx).Trim()
            s = s.Replace("mhs", "").Replace("butir", "").Replace("pengampuan", "").Replace("kelas", "").Replace("sks", "").Replace("%", "").Trim()
            Return s
        End Function
    End Class

    ''' <summary>
    ''' Merender teks status pada kolom-kolom tertentu sebagai rounded badge / pill modern yang elegan.
    ''' </summary>
    Public Sub AttachStatusPills(grid As DataGridView, ParamArray columnNames() As String)
        AddHandler grid.CellPainting, Sub(sender As Object, e As DataGridViewCellPaintingEventArgs)
            If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Return
            Dim colName As String = grid.Columns(e.ColumnIndex).Name
            If Not columnNames.Contains(colName) Then Return
            If e.Value Is Nothing OrElse String.IsNullOrWhiteSpace(e.Value.ToString()) Then Return

            ' Gambar latar belakang dan garis batas sel default
            e.Paint(e.CellBounds, DataGridViewPaintParts.Background Or DataGridViewPaintParts.Border)

            Dim text As String = e.Value.ToString().Trim()
            Dim backColor As Color = Color.FromArgb(241, 245, 249)
            Dim foreColor As Color = Color.FromArgb(71, 85, 105)

            Dim tLower As String = text.ToLower()
            If tLower = "aktif" OrElse tLower = "dibuka" OrElse tLower = "lengkap" OrElse tLower = "sangat baik" OrElse tLower = "selesai" OrElse tLower = "terkirim" OrElse tLower.Contains("sudah dikirim") OrElse tLower.Contains("terkirim ke dosen") Then
                backColor = Color.FromArgb(220, 252, 231)  ' soft emerald/green
                foreColor = Color.FromArgb(21, 128, 61)
            ElseIf tLower = "baik" OrElse (tLower.Contains("terisi") AndAlso Not tLower.Contains("belum")) Then
                backColor = Color.FromArgb(224, 242, 254)  ' soft sky blue
                foreColor = Color.FromArgb(3, 105, 161)
            ElseIf tLower = "nonaktif" OrElse tLower = "ditutup" OrElse tLower = "kurang" OrElse tLower = "sangat kurang" OrElse tLower = "belum" OrElse tLower = "belum diisi" OrElse tLower = "belum terisi" Then
                backColor = Color.FromArgb(254, 226, 226)  ' soft red/rose
                foreColor = Color.FromArgb(185, 28, 28)
            ElseIf tLower = "team teaching" OrElse tLower = "dipublikasi" Then
                backColor = Color.FromArgb(224, 231, 255)  ' soft indigo
                foreColor = Color.FromArgb(67, 56, 202)
            ElseIf tLower = "mandiri" Then
                backColor = Color.FromArgb(241, 245, 249)  ' soft slate
                foreColor = Color.FromArgb(71, 85, 105)
            ElseIf tLower = "belum dibuka" OrElse tLower = "cuti" OrElse tLower = "berlangsung" OrElse tLower = "cukup" OrElse tLower = "draft" OrElse tLower.Contains("belum dikirim") OrElse tLower.Contains("menunggu") OrElse tLower.Contains("sebagian") Then
                backColor = Color.FromArgb(254, 243, 199)  ' soft amber
                foreColor = Color.FromArgb(180, 83, 9)
            ElseIf tLower = "belum ada nilai" OrElse tLower = "-" Then
                backColor = Color.FromArgb(241, 245, 249)  ' soft neutral
                foreColor = Color.FromArgb(100, 116, 139)
            End If

            RoundedHelper.HighQuality(e.Graphics)
            Using font As New Font(e.CellStyle.Font.FontFamily, 8.5F, FontStyle.Bold)
                Dim textSize = TextRenderer.MeasureText(text, font)
                Dim pillWidth As Integer = Math.Min(e.CellBounds.Width - 16, textSize.Width + 18)
                Dim pillHeight As Integer = Math.Min(e.CellBounds.Height - 14, 24)
                Dim isCenter As Boolean = (e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter) OrElse
                                          (grid.Columns(e.ColumnIndex).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter)
                Dim pillX As Integer = If(isCenter, e.CellBounds.X + (e.CellBounds.Width - pillWidth) \ 2, e.CellBounds.X + 8)
                Dim pillY As Integer = e.CellBounds.Y + (e.CellBounds.Height - pillHeight) \ 2

                Dim rect As New Rectangle(pillX, pillY, pillWidth, pillHeight)
                Using brushBack As New SolidBrush(backColor)
                    Using path = RoundedHelper.RoundedRectPath(rect, 6)
                        e.Graphics.FillPath(brushBack, path)
                    End Using
                End Using

                Using sf As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
                    Using brushFore As New SolidBrush(foreColor)
                        e.Graphics.DrawString(text, font, brushFore, rect, sf)
                    End Using
                End Using
            End Using

            e.Handled = True
        End Sub
    End Sub

    ''' <summary>
    ''' Merender tombol aksi pada DataGridView dengan tampilan modern (rounded pill / button flat bergaris)
    ''' menggantikan tampilan tombol kotak default Windows Forms yang kuno.
    ''' </summary>
    Public Sub AttachActionButton(grid As DataGridView, columnName As String, Optional defaultText As String = "Lihat Detail")
        AddHandler grid.CellPainting, Sub(sender As Object, e As DataGridViewCellPaintingEventArgs)
            If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Return
            If grid.Columns(e.ColumnIndex).Name <> columnName Then Return

            ' Gambar latar belakang sel
            e.Paint(e.CellBounds, DataGridViewPaintParts.Background Or DataGridViewPaintParts.Border)

            Dim text As String = defaultText
            If e.Value IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(e.Value.ToString()) Then
                text = e.Value.ToString().Trim()
            End If

            RoundedHelper.HighQuality(e.Graphics)
            Using font As New Font(e.CellStyle.Font.FontFamily, 8.5F, FontStyle.Bold)
                Dim textSize = TextRenderer.MeasureText(text, font)
                Dim btnWidth As Integer = Math.Min(e.CellBounds.Width - 16, textSize.Width + 24)
                Dim btnHeight As Integer = Math.Min(e.CellBounds.Height - 12, 28)
                Dim btnX As Integer = e.CellBounds.X + (e.CellBounds.Width - btnWidth) \ 2
                Dim btnY As Integer = e.CellBounds.Y + (e.CellBounds.Height - btnHeight) \ 2

                Dim rect As New Rectangle(btnX, btnY, btnWidth, btnHeight)

                ' Cek apakah baris sedang terpilih atau cell di-hover
                Dim isSelected As Boolean = (e.State And DataGridViewElementStates.Selected) <> 0
                Dim backCol As Color = If(isSelected, Color.FromArgb(0, 70, 132), Color.FromArgb(232, 241, 250))
                Dim foreCol As Color = If(isSelected, Color.White, Color.FromArgb(0, 70, 132))
                Dim borderCol As Color = If(isSelected, Color.FromArgb(0, 70, 132), Color.FromArgb(186, 215, 242))

                Using brushBack As New SolidBrush(backCol)
                    Using penBorder As New Pen(borderCol, 1)
                        Using path = RoundedHelper.RoundedRectPath(rect, 6)
                            e.Graphics.FillPath(brushBack, path)
                            e.Graphics.DrawPath(penBorder, path)
                        End Using
                    End Using
                End Using

                Using sf As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
                    Using brushFore As New SolidBrush(foreCol)
                        e.Graphics.DrawString(text, font, brushFore, rect, sf)
                    End Using
                End Using
            End Using

            e.Handled = True
        End Sub
    End Sub

    ''' <summary>
    ''' Menyeragamkan tampilan DataGridView gaya tabel Manajemen Akun modern (seperti referensi):
    ''' header biru lembut dengan teks navy kapital, baris lega 56px untuk sel 2 baris, dan garis halus.
    ''' </summary>
    Public Sub StyleModernAccountGrid(grid As DataGridView)
        StyleGrid(grid)
        grid.SuspendLayout()

        Dim line1H As Integer
        Dim line2H As Integer
        Using f1 As New Font("Segoe UI", 9.25F, FontStyle.Bold)
            line1H = TextRenderer.MeasureText("Ag", f1, Size.Empty, TextFormatFlags.NoPadding).Height
        End Using
        Using f2 As New Font("Segoe UI", 8.0F, FontStyle.Regular)
            line2H = TextRenderer.MeasureText("Ag", f2, Size.Empty, TextFormatFlags.NoPadding).Height
        End Using
        grid.RowTemplate.Height = Math.Max(RoundedHelper.Px(grid, 56), line1H + line2H + RoundedHelper.Px(grid, 18))
        grid.ColumnHeadersHeight = Math.Max(RoundedHelper.Px(grid, 44), TextRenderer.MeasureText("Ag", _modernHeaderFont, Size.Empty, TextFormatFlags.NoPadding).Height + RoundedHelper.Px(grid, 20))
        grid.GridColor = Color.FromArgb(226, 232, 240)
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single
        grid.BackgroundColor = Color.White

        With grid.ColumnHeadersDefaultCellStyle
            .BackColor = Color.FromArgb(232, 241, 250)
            .ForeColor = AppTheme.Primary
            .Font = _modernHeaderFont
            .SelectionBackColor = Color.FromArgb(232, 241, 250)
            .SelectionForeColor = AppTheme.Primary
            .Padding = New Padding(RoundedHelper.Px(grid, 8), RoundedHelper.Px(grid, 4), RoundedHelper.Px(grid, 8), RoundedHelper.Px(grid, 4))
        End With

        With grid.DefaultCellStyle
            .BackColor = Color.White
            .ForeColor = AppTheme.TextDark
            .Font = _modernCellFont
            .SelectionBackColor = Color.FromArgb(219, 234, 254)
            .SelectionForeColor = AppTheme.TextDark
            .Padding = New Padding(RoundedHelper.Px(grid, 8), 0, RoundedHelper.Px(grid, 8), 0)
        End With

        With grid.AlternatingRowsDefaultCellStyle
            .BackColor = Color.White
            .ForeColor = AppTheme.TextDark
            .Font = _modernCellFont
            .SelectionBackColor = Color.FromArgb(219, 234, 254)
            .SelectionForeColor = AppTheme.TextDark
            .Padding = New Padding(RoundedHelper.Px(grid, 8), 0, RoundedHelper.Px(grid, 8), 0)
        End With

        RemoveHandler grid.RowPostPaint, AddressOf Grid_ModernSelectionRowPostPaint
        AddHandler grid.RowPostPaint, AddressOf Grid_ModernSelectionRowPostPaint
        RemoveHandler grid.Paint, AddressOf Grid_EmptyStatePaint
        AddHandler grid.Paint, AddressOf Grid_EmptyStatePaint
        RemoveHandler grid.CellToolTipTextNeeded, AddressOf Grid_CellToolTipTextNeeded
        AddHandler grid.CellToolTipTextNeeded, AddressOf Grid_CellToolTipTextNeeded

        grid.ResumeLayout()
    End Sub

    Private Sub Grid_CellToolTipTextNeeded(sender As Object, e As DataGridViewCellToolTipTextNeededEventArgs)
        Dim grid = TryCast(sender, DataGridView)
        If grid Is Nothing OrElse e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Return
        Dim val = grid.Rows(e.RowIndex).Cells(e.ColumnIndex).Value
        If val Is Nothing Then Return
        Dim raw As String = val.ToString().Trim()
        If String.IsNullOrEmpty(raw) OrElse raw = "-" Then Return
        e.ToolTipText = raw.Replace("|", " — ")
    End Sub

    ''' <summary>
    ''' Menyesuaikan MinimumWidth seluruh kolom dan mengizinkan wrap header agar seluruh kolom
    ''' (termasuk kolom aksi/grafik di ujung kanan) selalu muat dalam lebar DataGridView tanpa scroll horizontal.
    ''' </summary>
    Public Sub FitColumnsWithoutHorizontalScroll(grid As DataGridView, Optional baseMinWidths As Dictionary(Of String, Integer) = Nothing)
        If grid Is Nothing OrElse grid.Columns.Count = 0 Then Return

        grid.SuspendLayout()
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Dim headerLineH As Integer = TextRenderer.MeasureText("Ag", _modernHeaderFont, Size.Empty, TextFormatFlags.NoPadding).Height
        grid.ColumnHeadersHeight = Math.Max(RoundedHelper.Px(grid, 46), headerLineH * 2 + RoundedHelper.Px(grid, 14))

        Dim visibleCols = grid.Columns.Cast(Of DataGridViewColumn)().Where(Function(c) c.Visible).ToList()
        If visibleCols.Count = 0 Then
            grid.ResumeLayout()
            Return
        End If

        For Each col In visibleCols
            col.HeaderCell.Style.WrapMode = DataGridViewTriState.True
            Dim desiredMin As Integer = RoundedHelper.Px(grid, 56)
            If baseMinWidths IsNot Nothing AndAlso baseMinWidths.ContainsKey(col.Name) Then
                desiredMin = RoundedHelper.Px(grid, baseMinWidths(col.Name))
            End If
            col.MinimumWidth = Math.Max(20, desiredMin)
        Next

        ' Jika total MinimumWidth melebihi area lebar efektif grid, skalakan proporsional agar tidak muncul scroll horizontal
        Dim scrollbarAllowance As Integer = SystemInformation.VerticalScrollBarWidth + RoundedHelper.Px(grid, 4)
        Dim availW As Integer = grid.ClientSize.Width - scrollbarAllowance
        If availW > 200 Then
            Dim totalMin As Integer = visibleCols.Sum(Function(c) c.MinimumWidth)
            If totalMin > availW Then
                Dim ratio As Double = availW / CDbl(totalMin)
                For Each col In visibleCols
                    col.MinimumWidth = Math.Max(20, CInt(Math.Floor(col.MinimumWidth * ratio)))
                Next
            End If
        End If

        grid.ResumeLayout()
    End Sub

    Private Sub Grid_EmptyStatePaint(sender As Object, e As PaintEventArgs)
        Dim grid = TryCast(sender, DataGridView)
        If grid Is Nothing OrElse grid.Rows.Count > 0 Then Return
        Dim topOffset As Integer = If(grid.ColumnHeadersVisible, grid.ColumnHeadersHeight, 0)
        Dim rect As New Rectangle(0, topOffset, grid.ClientSize.Width, Math.Max(0, grid.ClientSize.Height - topOffset))
        If rect.Width < 40 OrElse rect.Height < 24 Then Return
        TextRenderer.DrawText(e.Graphics, "Belum ada data untuk ditampilkan.", _emptyStateFont, rect,
                              Color.FromArgb(148, 163, 184),
                              TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis)
    End Sub

    Private Sub Grid_ModernSelectionRowPostPaint(sender As Object, e As DataGridViewRowPostPaintEventArgs)
        Dim grid = TryCast(sender, DataGridView)
        If grid Is Nothing OrElse e.RowIndex < 0 OrElse e.RowIndex >= grid.Rows.Count Then Return
        If Not grid.Rows(e.RowIndex).Selected Then Return

        Dim rowBounds = e.RowBounds
        Using brAccent As New SolidBrush(AppTheme.Primary)
            e.Graphics.FillRectangle(brAccent, rowBounds.Left, rowBounds.Top, 4, rowBounds.Height)
        End Using
        Using penEdge As New Pen(Color.FromArgb(147, 197, 253), 1)
            e.Graphics.DrawLine(penEdge, rowBounds.Left + 4, rowBounds.Top, rowBounds.Right - 1, rowBounds.Top)
            e.Graphics.DrawLine(penEdge, rowBounds.Left + 4, rowBounds.Bottom - 1, rowBounds.Right - 1, rowBounds.Bottom - 1)
        End Using
    End Sub

    ''' <summary>
    ''' Merender sel 2 baris (dipisahkan karakter '|'): Baris 1 tebal gelap, Baris 2 lebih kecil abu-abu.
    ''' Contoh nilai sel: "Ahmad Rizky Pratama|NIM: 2207421001"
    ''' </summary>
    Public Sub AttachTwoLineCell(grid As DataGridView, ParamArray columnNames() As String)
        AddHandler grid.CellPainting, Sub(sender As Object, e As DataGridViewCellPaintingEventArgs)
            If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Return
            Dim colName As String = grid.Columns(e.ColumnIndex).Name
            If Not columnNames.Contains(colName) Then Return

            e.Paint(e.CellBounds, DataGridViewPaintParts.Background Or DataGridViewPaintParts.Border)

            Dim raw As String = If(e.Value Is Nothing, "", e.Value.ToString())
            Dim parts() As String = raw.Split("|"c)
            Dim line1 As String = If(parts.Length > 0, parts(0).Trim(), "")
            Dim line2 As String = If(parts.Length > 1, parts(1).Trim(), "")

            Dim padX As Integer = RoundedHelper.Px(grid, 8)
            Dim innerW As Integer = Math.Max(10, e.CellBounds.Width - padX * 2)
            Dim isCentered As Boolean = (e.CellStyle IsNot Nothing AndAlso
                                         (e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter OrElse
                                          e.CellStyle.Alignment = DataGridViewContentAlignment.TopCenter OrElse
                                          e.CellStyle.Alignment = DataGridViewContentAlignment.BottomCenter))
            Dim hAlignFlag As TextFormatFlags = If(isCentered, TextFormatFlags.HorizontalCenter, TextFormatFlags.Left)

            Using f1 As New Font("Segoe UI", 9.0F, FontStyle.Bold)
                Using f2 As New Font("Segoe UI", 7.75F, FontStyle.Regular)
                    Dim h1 As Integer = TextRenderer.MeasureText("Ag", f1, Size.Empty, TextFormatFlags.NoPadding).Height
                    Dim h2 As Integer = If(String.IsNullOrEmpty(line2), 0, TextRenderer.MeasureText("Ag", f2, Size.Empty, TextFormatFlags.NoPadding).Height)
                    Dim gap As Integer = If(String.IsNullOrEmpty(line2), 0, RoundedHelper.Px(grid, 2))
                    Dim startY As Integer = e.CellBounds.Y + Math.Max(2, (e.CellBounds.Height - (h1 + h2 + gap)) \ 2)

                    Dim r1 As New Rectangle(e.CellBounds.X + padX, startY, innerW, h1 + 2)
                    TextRenderer.DrawText(e.Graphics, line1, f1, r1, AppTheme.TextDark,
                                          hAlignFlag Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPadding Or TextFormatFlags.NoPrefix)

                    If Not String.IsNullOrEmpty(line2) Then
                        Dim r2 As New Rectangle(e.CellBounds.X + padX, startY + h1 + gap, innerW, h2 + 2)
                        TextRenderer.DrawText(e.Graphics, line2, f2, r2, AppTheme.TextSecondary,
                                              hAlignFlag Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPadding Or TextFormatFlags.NoPrefix)
                    End If
                End Using
            End Using

            e.Handled = True
        End Sub
    End Sub

    ''' <summary>
    ''' Merender status sebagai pill badge modern dengan titik warna (● Aktif / ● Nonaktif).
    ''' </summary>
    Public Sub AttachDotStatusPills(grid As DataGridView, ParamArray columnNames() As String)
        AddHandler grid.CellPainting, Sub(sender As Object, e As DataGridViewCellPaintingEventArgs)
            If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Return
            Dim colName As String = grid.Columns(e.ColumnIndex).Name
            If Not columnNames.Contains(colName) Then Return
            If e.Value Is Nothing OrElse String.IsNullOrWhiteSpace(e.Value.ToString()) Then Return

            e.Paint(e.CellBounds, DataGridViewPaintParts.Background Or DataGridViewPaintParts.Border)

            Dim text As String = e.Value.ToString().Trim()
            Dim tLower As String = text.ToLowerInvariant()

            Dim backColor As Color = Color.FromArgb(241, 245, 249)
            Dim foreColor As Color = Color.FromArgb(71, 85, 105)
            Dim dotColor As Color = Color.FromArgb(100, 116, 139)

            If tLower = "aktif" OrElse tLower = "selesai" OrElse tLower = "dibuka" OrElse tLower.StartsWith("lengkap") OrElse tLower.Contains("terkirim") OrElse tLower.Contains("sudah dikirim") OrElse tLower = "sangat baik" Then
                backColor = Color.FromArgb(220, 252, 231)
                foreColor = Color.FromArgb(21, 128, 61)
                dotColor = Color.FromArgb(16, 185, 129)
            ElseIf tLower = "nonaktif" OrElse tLower = "ditutup" OrElse tLower.Contains("belum ada respon") OrElse tLower = "belum diisi" OrElse tLower = "belum terisi" OrElse tLower = "kurang" OrElse tLower = "sangat kurang" Then
                backColor = Color.FromArgb(254, 226, 226)
                foreColor = Color.FromArgb(185, 28, 28)
                dotColor = Color.FromArgb(239, 68, 68)
            ElseIf tLower = "cuti" OrElse tLower = "draft" OrElse tLower.StartsWith("berlangsung") OrElse tLower.Contains("menunggu") OrElse tLower.Contains("belum dibuka") OrElse tLower.Contains("belum dikirim") OrElse tLower.Contains("sebagian") OrElse tLower = "cukup" Then
                backColor = Color.FromArgb(254, 243, 199)
                foreColor = Color.FromArgb(180, 83, 9)
                dotColor = Color.FromArgb(245, 158, 11)
            ElseIf tLower = "lulus" OrElse tLower = "baik" OrElse tLower = "team teaching" OrElse tLower = "dipublikasi" OrElse (tLower.Contains("terisi") AndAlso Not tLower.Contains("belum")) Then
                backColor = Color.FromArgb(224, 242, 254)
                foreColor = Color.FromArgb(3, 105, 161)
                dotColor = Color.FromArgb(14, 165, 233)
            End If

            RoundedHelper.HighQuality(e.Graphics)
            Using font As New Font("Segoe UI", 8.0F, FontStyle.Bold)
                Dim measureFlags As TextFormatFlags = TextFormatFlags.NoPadding Or TextFormatFlags.NoPrefix Or TextFormatFlags.SingleLine
                Dim textSize = TextRenderer.MeasureText(e.Graphics, text, font, Size.Empty, measureFlags)
                Dim dotSize As Integer = RoundedHelper.Px(grid, 6)
                Dim dotGap As Integer = RoundedHelper.Px(grid, 5)
                Dim hPad As Integer = RoundedHelper.Px(grid, 8)
                Dim outerPad As Integer = RoundedHelper.Px(grid, 6)
                Dim maxPillW As Integer = Math.Max(16, e.CellBounds.Width - outerPad * 2)
                Dim pillWidth As Integer = Math.Min(maxPillW, textSize.Width + dotSize + dotGap + hPad * 2)
                Dim pillHeight As Integer = Math.Min(e.CellBounds.Height - RoundedHelper.Px(grid, 6), Math.Max(RoundedHelper.Px(grid, 24), textSize.Height + RoundedHelper.Px(grid, 8)))
                Dim pillX As Integer = e.CellBounds.X + (e.CellBounds.Width - pillWidth) \ 2
                Dim pillY As Integer = e.CellBounds.Y + (e.CellBounds.Height - pillHeight) \ 2

                Dim rect As New Rectangle(pillX, pillY, pillWidth, Math.Max(14, pillHeight))
                Using brBack As New SolidBrush(backColor)
                    Using path = RoundedHelper.RoundedRectPath(rect, rect.Height \ 2)
                        e.Graphics.FillPath(brBack, path)
                    End Using
                End Using

                Dim contentW As Integer = dotSize + dotGap + textSize.Width
                Dim startX As Integer = rect.X + Math.Max(hPad, (rect.Width - contentW) \ 2)
                Dim dotY As Integer = rect.Y + (rect.Height - dotSize) \ 2
                Using brDot As New SolidBrush(dotColor)
                    e.Graphics.FillEllipse(brDot, startX, dotY, dotSize, dotSize)
                End Using

                Dim txtX As Integer = startX + dotSize + dotGap
                Dim txtW As Integer = Math.Max(4, rect.Right - txtX - Math.Max(4, hPad \ 2))
                Dim txtRect As New Rectangle(txtX, rect.Y, txtW, rect.Height)
                TextRenderer.DrawText(e.Graphics, text, font, txtRect, foreColor,
                                      TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPadding Or TextFormatFlags.NoPrefix)
            End Using

            e.Handled = True
        End Sub
    End Sub

    ''' <summary>
    ''' Merender tombol "Lihat" bergaya pill biru lembut dengan ikon mata (seperti kolom DETAIL di referensi).
    ''' </summary>
    Public Sub AttachLihatButton(grid As DataGridView, columnName As String)
        AddHandler grid.CellPainting, Sub(sender As Object, e As DataGridViewCellPaintingEventArgs)
            If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Return
            If grid.Columns(e.ColumnIndex).Name <> columnName Then Return

            e.Paint(e.CellBounds, DataGridViewPaintParts.Background Or DataGridViewPaintParts.Border)

            RoundedHelper.HighQuality(e.Graphics)
            Dim eyeGlyph As String = IconHelper.GetGlyph(IconKind.Eye)
            Dim iconFont As Font = IconHelper.GetFont(9.0F)
            Using txtFont As New Font("Segoe UI", 8.25F, FontStyle.Bold)
                Dim iconSz = TextRenderer.MeasureText(e.Graphics, eyeGlyph, iconFont, Size.Empty, TextFormatFlags.NoPadding)
                Dim txtSz = TextRenderer.MeasureText(e.Graphics, "Lihat", txtFont, Size.Empty, TextFormatFlags.NoPadding)
                Dim gap As Integer = RoundedHelper.Px(grid, 4)
                Dim hPad As Integer = RoundedHelper.Px(grid, 10)
                Dim maxBtnW As Integer = Math.Max(20, e.CellBounds.Width - RoundedHelper.Px(grid, 8))
                Dim btnW As Integer = Math.Min(maxBtnW, Math.Max(RoundedHelper.Px(grid, 64), iconSz.Width + gap + txtSz.Width + hPad * 2))
                Dim btnH As Integer = Math.Min(e.CellBounds.Height - RoundedHelper.Px(grid, 6), Math.Max(RoundedHelper.Px(grid, 28), txtSz.Height + RoundedHelper.Px(grid, 10)))
                Dim rect As New Rectangle(e.CellBounds.X + (e.CellBounds.Width - btnW) \ 2,
                                          e.CellBounds.Y + (e.CellBounds.Height - btnH) \ 2,
                                          btnW, Math.Max(16, btnH))

                Using brBack As New SolidBrush(Color.FromArgb(238, 245, 255))
                    Using path = RoundedHelper.RoundedRectPath(rect, RoundedHelper.Px(grid, 7))
                        e.Graphics.FillPath(brBack, path)
                    End Using
                End Using

                Dim totalW As Integer = iconSz.Width + gap + txtSz.Width
                Dim sx As Integer = rect.X + Math.Max(RoundedHelper.Px(grid, 4), (rect.Width - totalW) \ 2)
                Dim txtX As Integer = sx + iconSz.Width + gap
                Dim txtW As Integer = Math.Max(4, rect.Right - txtX - RoundedHelper.Px(grid, 3))

                TextRenderer.DrawText(e.Graphics, eyeGlyph, iconFont, New Rectangle(sx, rect.Y, iconSz.Width, rect.Height),
                                      AppTheme.Primary, TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPadding)
                TextRenderer.DrawText(e.Graphics, "Lihat", txtFont, New Rectangle(txtX, rect.Y, txtW, rect.Height),
                                      AppTheme.Primary, TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPadding)
            End Using

            e.Handled = True
        End Sub
    End Sub

    ''' <summary>
    ''' Merender tombol "Grafik" bergaya pill biru lembut dengan ikon grafik batang untuk membuka visualisasi Fuzzy.
    ''' Bila nilai sel kosong atau "-", ditampilkan teks "-" abu-abu nonaktif.
    ''' </summary>
    Public Sub AttachGrafikButton(grid As DataGridView, columnName As String)
        AddHandler grid.CellPainting, Sub(sender As Object, e As DataGridViewCellPaintingEventArgs)
            If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Return
            If grid.Columns(e.ColumnIndex).Name <> columnName Then Return

            e.Paint(e.CellBounds, DataGridViewPaintParts.Background Or DataGridViewPaintParts.Border)

            Dim text As String = If(e.Value Is Nothing, "", e.Value.ToString().Trim())
            If String.IsNullOrEmpty(text) OrElse text = "-" Then
                Using fMuted As New Font("Segoe UI", 8.5F, FontStyle.Regular)
                    TextRenderer.DrawText(e.Graphics, "-", fMuted, e.CellBounds, Color.FromArgb(148, 163, 184),
                                          TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPadding)
                End Using
                e.Handled = True
                Return
            End If

            RoundedHelper.HighQuality(e.Graphics)
            Dim chartGlyph As String = IconHelper.GetGlyph(IconKind.Report)
            Dim iconFont As Font = IconHelper.GetFont(8.75F)
            Using txtFont As New Font("Segoe UI", 8.0F, FontStyle.Bold)
                Dim iconSz = TextRenderer.MeasureText(e.Graphics, chartGlyph, iconFont, Size.Empty, TextFormatFlags.NoPadding)
                Dim txtSz = TextRenderer.MeasureText(e.Graphics, text, txtFont, Size.Empty, TextFormatFlags.NoPadding)
                Dim gap As Integer = RoundedHelper.Px(grid, 4)
                Dim hPad As Integer = RoundedHelper.Px(grid, 8)
                Dim maxBtnW As Integer = Math.Max(20, e.CellBounds.Width - RoundedHelper.Px(grid, 8))
                Dim btnW As Integer = Math.Min(maxBtnW, Math.Max(RoundedHelper.Px(grid, 64), iconSz.Width + gap + txtSz.Width + hPad * 2))
                Dim btnH As Integer = Math.Min(e.CellBounds.Height - RoundedHelper.Px(grid, 6), Math.Max(RoundedHelper.Px(grid, 28), txtSz.Height + RoundedHelper.Px(grid, 10)))
                Dim rect As New Rectangle(e.CellBounds.X + (e.CellBounds.Width - btnW) \ 2,
                                          e.CellBounds.Y + (e.CellBounds.Height - btnH) \ 2,
                                          btnW, Math.Max(16, btnH))

                Using brBack As New SolidBrush(Color.FromArgb(238, 245, 255))
                    Using penBorder As New Pen(Color.FromArgb(191, 219, 254), 1.0F)
                        Using path = RoundedHelper.RoundedRectPath(rect, RoundedHelper.Px(grid, 7))
                            e.Graphics.FillPath(brBack, path)
                            e.Graphics.DrawPath(penBorder, path)
                        End Using
                    End Using
                End Using

                Dim totalW As Integer = iconSz.Width + gap + txtSz.Width
                Dim sx As Integer = rect.X + Math.Max(RoundedHelper.Px(grid, 4), (rect.Width - totalW) \ 2)
                Dim txtX As Integer = sx + iconSz.Width + gap
                Dim txtW As Integer = Math.Max(4, rect.Right - txtX - RoundedHelper.Px(grid, 3))

                TextRenderer.DrawText(e.Graphics, chartGlyph, iconFont, New Rectangle(sx, rect.Y, iconSz.Width, rect.Height),
                                      AppTheme.Primary, TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPadding)
                TextRenderer.DrawText(e.Graphics, text, txtFont, New Rectangle(txtX, rect.Y, txtW, rect.Height),
                                      AppTheme.Primary, TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPadding)
            End Using

            e.Handled = True
        End Sub
    End Sub

    ''' <summary>
    ''' Merender tombol solid biru utama (contoh: "Edit" pada kolom AKSI di referensi).
    ''' </summary>
    Public Sub AttachPrimaryButton(grid As DataGridView, columnName As String, Optional buttonText As String = "Edit")
        AddHandler grid.CellPainting, Sub(sender As Object, e As DataGridViewCellPaintingEventArgs)
            If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Return
            If grid.Columns(e.ColumnIndex).Name <> columnName Then Return

            e.Paint(e.CellBounds, DataGridViewPaintParts.Background Or DataGridViewPaintParts.Border)

            RoundedHelper.HighQuality(e.Graphics)
            Dim btnW As Integer = Math.Min(e.CellBounds.Width - 12, 62)
            Dim btnH As Integer = 28
            Dim rect As New Rectangle(e.CellBounds.X + (e.CellBounds.Width - btnW) \ 2,
                                      e.CellBounds.Y + (e.CellBounds.Height - btnH) \ 2,
                                      btnW, btnH)

            Using brBack As New SolidBrush(AppTheme.Primary)
                Using path = RoundedHelper.RoundedRectPath(rect, 7)
                    e.Graphics.FillPath(brBack, path)
                End Using
            End Using

            Using txtFont As New Font("Segoe UI", 8.5F, FontStyle.Bold)
                TextRenderer.DrawText(e.Graphics, buttonText, txtFont, rect, Color.White,
                                      TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPadding)
            End Using

            e.Handled = True
        End Sub
    End Sub

    ''' <summary>
    ''' Merender dua tombol aksi berdampingan: [Edit] (biru navy) dan [Hapus] (merah) dalam satu sel AKSI.
    ''' </summary>
    Public Sub AttachEditDeleteButtons(grid As DataGridView, columnName As String)
        AddHandler grid.CellPainting, Sub(sender As Object, e As DataGridViewCellPaintingEventArgs)
            If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Return
            If grid.Columns(e.ColumnIndex).Name <> columnName Then Return

            e.Paint(e.CellBounds, DataGridViewPaintParts.Background Or DataGridViewPaintParts.Border)

            RoundedHelper.HighQuality(e.Graphics)
            Dim rects = ComputeEditDeleteRects(e.CellBounds)
            Dim editRect As Rectangle = rects.Item1
            Dim delRect As Rectangle = rects.Item2

            Using brEdit As New SolidBrush(AppTheme.Primary)
                Using pathEdit = RoundedHelper.RoundedRectPath(editRect, 7)
                    e.Graphics.FillPath(brEdit, pathEdit)
                End Using
            End Using

            Using brDel As New SolidBrush(AppTheme.Danger)
                Using pathDel = RoundedHelper.RoundedRectPath(delRect, 7)
                    e.Graphics.FillPath(brDel, pathDel)
                End Using
            End Using

            Using txtFont As New Font("Segoe UI", 8.5F, FontStyle.Bold)
                TextRenderer.DrawText(e.Graphics, "Edit", txtFont, editRect, Color.White,
                                      TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPadding)
                TextRenderer.DrawText(e.Graphics, "Hapus", txtFont, delRect, Color.White,
                                      TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPadding)
            End Using

            e.Handled = True
        End Sub
    End Sub

    ''' <summary>
    ''' Mendeteksi tombol mana yang diklik ("edit" atau "hapus") pada sel kolom AKSI berdasarkan koordinat lokal sel.
    ''' </summary>
    Public Function GetEditDeleteAction(cellSize As Size, localPoint As Point) As String
        Dim rects = ComputeEditDeleteRects(New Rectangle(0, 0, cellSize.Width, cellSize.Height))
        If rects.Item1.Contains(localPoint) Then Return "edit"
        If rects.Item2.Contains(localPoint) Then Return "hapus"
        Return ""
    End Function

    Private Function ComputeEditDeleteRects(bounds As Rectangle) As (Rectangle, Rectangle)
        Dim editW As Integer = 54
        Dim delW As Integer = 66
        Dim gap As Integer = 6
        Dim btnH As Integer = 28
        Dim totalW As Integer = editW + gap + delW
        Dim startX As Integer = bounds.X + Math.Max(4, (bounds.Width - totalW) \ 2)
        Dim startY As Integer = bounds.Y + (bounds.Height - btnH) \ 2

        Dim editRect As New Rectangle(startX, startY, editW, btnH)
        Dim delRect As New Rectangle(startX + editW + gap, startY, delW, btnH)
        Return (editRect, delRect)
    End Function

    ''' <summary>
    ''' Merender tombol aksi berbentuk pill modern dinamis berdasarkan teks nilai sel
    ''' (misal: "Isi EDOM ›" solid biru navy, "Lanjutkan ›" biru, "Selesai" / "Lihat Detail ›" biru lembut).
    ''' </summary>
    Public Sub AttachPillActionButton(grid As DataGridView, columnName As String)
        AddHandler grid.CellPainting, Sub(sender As Object, e As DataGridViewCellPaintingEventArgs)
            If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Return
            If grid.Columns(e.ColumnIndex).Name <> columnName Then Return

            e.Paint(e.CellBounds, DataGridViewPaintParts.Background Or DataGridViewPaintParts.Border)

            Dim text As String = If(e.Value Is Nothing, "", e.Value.ToString().Trim())
            If String.IsNullOrEmpty(text) Then
                e.Handled = True
                Return
            End If

            RoundedHelper.HighQuality(e.Graphics)
            Using txtFont As New Font("Segoe UI", 8.25F, FontStyle.Bold)
                Dim txtSz = TextRenderer.MeasureText(e.Graphics, text, txtFont, e.CellBounds.Size, TextFormatFlags.NoPadding)
                Dim btnW As Integer = Math.Min(e.CellBounds.Width - 12, Math.Max(84, txtSz.Width + 24))
                Dim btnH As Integer = 28
                Dim rect As New Rectangle(e.CellBounds.X + (e.CellBounds.Width - btnW) \ 2,
                                          e.CellBounds.Y + (e.CellBounds.Height - btnH) \ 2,
                                          btnW, btnH)

                Dim tLow As String = text.ToLowerInvariant()
                Dim isSoft As Boolean = tLow.Contains("lihat") OrElse tLow.Contains("selesai")
                Dim bgCol As Color = If(isSoft, Color.FromArgb(238, 245, 255), AppTheme.Primary)
                Dim fgCol As Color = If(isSoft, AppTheme.Primary, Color.White)

                Using brBack As New SolidBrush(bgCol)
                    Using path = RoundedHelper.RoundedRectPath(rect, 14)
                        e.Graphics.FillPath(brBack, path)
                    End Using
                End Using

                TextRenderer.DrawText(e.Graphics, text, txtFont, rect, fgCol,
                                      TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPadding)
            End Using

            e.Handled = True
        End Sub
    End Sub

End Module
