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

        grid.ResumeLayout()
    End Sub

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
            If tLower = "aktif" OrElse tLower = "dibuka" OrElse tLower = "lengkap" Then
                backColor = Color.FromArgb(220, 252, 231)  ' soft emerald/green
                foreColor = Color.FromArgb(21, 128, 61)
            ElseIf tLower = "nonaktif" OrElse tLower = "ditutup" Then
                backColor = Color.FromArgb(254, 226, 226)  ' soft red/rose
                foreColor = Color.FromArgb(185, 28, 28)
            ElseIf tLower = "team teaching" OrElse tLower = "dipublikasi" Then
                backColor = Color.FromArgb(224, 231, 255)  ' soft indigo
                foreColor = Color.FromArgb(67, 56, 202)
            ElseIf tLower = "mandiri" Then
                backColor = Color.FromArgb(241, 245, 249)  ' soft slate
                foreColor = Color.FromArgb(71, 85, 105)
            ElseIf tLower = "belum dibuka" OrElse tLower = "cuti" OrElse tLower = "berlangsung" Then
                backColor = Color.FromArgb(254, 243, 199)  ' soft amber
                foreColor = Color.FromArgb(180, 83, 9)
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

End Module
