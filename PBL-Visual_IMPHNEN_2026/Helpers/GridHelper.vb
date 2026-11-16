Imports System.Drawing.Drawing2D

''' <summary>
''' Menyeragamkan tampilan DataGridView (bawaan Visual Studio) dengan tema aplikasi modern,
''' mencakup alternating rows, padding proporsional, serta pill badge renderer untuk kolom status.
''' </summary>
Public Module GridHelper

    Public Sub StyleGrid(grid As DataGridView)
        grid.SuspendLayout()

        grid.BorderStyle = BorderStyle.None
        grid.BackgroundColor = AppTheme.Surface
        grid.GridColor = AppTheme.Border
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        grid.EnableHeadersVisualStyles = False
        grid.RowHeadersVisible = False

        grid.AllowUserToAddRows = False
        grid.AllowUserToDeleteRows = False
        grid.AllowUserToResizeRows = False
        grid.ReadOnly = True
        grid.MultiSelect = False
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        grid.ColumnHeadersHeight = RoundedHelper.Px(grid, 42)
        grid.RowTemplate.Height = RoundedHelper.Px(grid, 42)

        With grid.ColumnHeadersDefaultCellStyle
            .BackColor = Color.FromArgb(241, 245, 249)
            .ForeColor = Color.FromArgb(71, 85, 105)
            .Font = New Font(grid.Font.FontFamily, 9.0F, FontStyle.Bold)
            .SelectionBackColor = Color.FromArgb(241, 245, 249)
            .SelectionForeColor = Color.FromArgb(71, 85, 105)
            .Alignment = DataGridViewContentAlignment.MiddleLeft
            .Padding = New Padding(RoundedHelper.Px(grid, 12), 0, RoundedHelper.Px(grid, 12), 0)
        End With

        With grid.DefaultCellStyle
            .BackColor = AppTheme.Surface
            .ForeColor = AppTheme.TextDark
            .SelectionBackColor = Color.FromArgb(226, 238, 252)
            .SelectionForeColor = AppTheme.TextDark
            .Padding = New Padding(RoundedHelper.Px(grid, 12), 0, RoundedHelper.Px(grid, 12), 0)
        End With

        With grid.AlternatingRowsDefaultCellStyle
            .BackColor = Color.FromArgb(248, 250, 252)
            .ForeColor = AppTheme.TextDark
            .SelectionBackColor = Color.FromArgb(226, 238, 252)
            .SelectionForeColor = AppTheme.TextDark
            .Padding = New Padding(RoundedHelper.Px(grid, 12), 0, RoundedHelper.Px(grid, 12), 0)
        End With

        EnableSorting(grid)
        grid.ResumeLayout()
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
            If tLower = "aktif" OrElse tLower = "dibuka" OrElse tLower = "lengkap" OrElse tLower = "sangat baik" OrElse tLower = "selesai" OrElse tLower = "terkirim" Then
                backColor = Color.FromArgb(220, 252, 231)  ' soft emerald/green
                foreColor = Color.FromArgb(21, 128, 61)
            ElseIf tLower = "baik" Then
                backColor = Color.FromArgb(224, 242, 254)  ' soft sky blue
                foreColor = Color.FromArgb(3, 105, 161)
            ElseIf tLower = "nonaktif" OrElse tLower = "ditutup" OrElse tLower = "kurang" OrElse tLower = "belum" OrElse tLower = "belum diisi" Then
                backColor = Color.FromArgb(254, 226, 226)  ' soft red/rose
                foreColor = Color.FromArgb(185, 28, 28)
            ElseIf tLower = "team teaching" OrElse tLower = "dipublikasi" Then
                backColor = Color.FromArgb(224, 231, 255)  ' soft indigo
                foreColor = Color.FromArgb(67, 56, 202)
            ElseIf tLower = "mandiri" Then
                backColor = Color.FromArgb(241, 245, 249)  ' soft slate
                foreColor = Color.FromArgb(71, 85, 105)
            ElseIf tLower = "belum dibuka" OrElse tLower = "cuti" OrElse tLower = "berlangsung" OrElse tLower = "cukup" OrElse tLower = "draft" Then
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
                Dim pillX As Integer = e.CellBounds.X + 8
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

End Module
