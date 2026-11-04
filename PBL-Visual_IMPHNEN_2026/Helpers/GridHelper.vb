''' <summary>
''' Menyeragamkan tampilan DataGridView (bawaan Visual Studio) dengan tema aplikasi.
''' Pakai:  GridHelper.StyleGrid(gridRiwayat)   (cukup sekali, di konstruktor halaman)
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
        grid.ColumnHeadersHeight = RoundedHelper.Px(grid, 40)
        grid.RowTemplate.Height = RoundedHelper.Px(grid, 40)

        With grid.ColumnHeadersDefaultCellStyle
            .BackColor = AppTheme.SurfaceMuted
            .ForeColor = AppTheme.TextSecondary
            .Font = New Font(grid.Font, FontStyle.Bold)
            .SelectionBackColor = AppTheme.SurfaceMuted
            .SelectionForeColor = AppTheme.TextSecondary
            .Alignment = DataGridViewContentAlignment.MiddleLeft
            .Padding = New Padding(RoundedHelper.Px(grid, 8), 0, 0, 0)
        End With

        With grid.DefaultCellStyle
            .BackColor = AppTheme.Surface
            .ForeColor = AppTheme.TextDark
            .SelectionBackColor = AppTheme.Secondary
            .SelectionForeColor = AppTheme.TextDark
            .Padding = New Padding(RoundedHelper.Px(grid, 8), 0, 0, 0)
        End With

        grid.ResumeLayout()
    End Sub

End Module
