''' <summary>Halaman sementara untuk menu yang belum dibuat. Dibuat murni lewat kode (tanpa Designer).</summary>
Public Class PlaceholderPage
    Inherits BasePage

    Private ReadOnly _title As String

    Public Sub New(title As String)
        _title = title
        Padding = New Padding(28, 24, 28, 24)

        Dim lblInfo As New Label With {
            .Text = "Halaman ini belum dibuat.",
            .AutoSize = True,
            .Font = New Font("Segoe UI", 10.5F),
            .ForeColor = AppTheme.TextSecondary,
            .Location = New Point(32, 28)
        }
        Controls.Add(lblInfo)
    End Sub

    Public Overrides ReadOnly Property PageTitle As String
        Get
            Return _title
        End Get
    End Property

    Public Overrides ReadOnly Property PageSubtitle As String
        Get
            Return "Segera hadir"
        End Get
    End Property

End Class
