''' <summary>
''' Halaman Hasil EDOM (Admin): rekapitulasi penilaian dan skor EDOM per dosen dan mata kuliah.
''' </summary>
Public Class HasilEdomAdminPage

#Region "Konstruktor & Inisialisasi"

    Public Sub New()
        InitializeComponent()

        ' Setup kolom DataGridView
        gridHasil.Columns.Add("colNo", "No")
        gridHasil.Columns.Add("colDosen", "Nama Dosen")
        gridHasil.Columns.Add("colNip", "NIP")
        gridHasil.Columns.Add("colMatkul", "Mata Kuliah & Kelas")
        gridHasil.Columns.Add("colResponden", "Responden")
        gridHasil.Columns.Add("colSkor", "Skor Rata-Rata")
        gridHasil.Columns.Add("colPredikat", "Predikat")

        gridHasil.Columns("colNo").FillWeight = 6
        gridHasil.Columns("colDosen").FillWeight = 26
        gridHasil.Columns("colNip").FillWeight = 16
        gridHasil.Columns("colMatkul").FillWeight = 26
        gridHasil.Columns("colResponden").FillWeight = 10
        gridHasil.Columns("colSkor").FillWeight = 12
        gridHasil.Columns("colPredikat").FillWeight = 14
    End Sub

#End Region

#Region "Siklus halaman"

    Public Overrides ReadOnly Property PageTitle As String
        Get
            Return "Hasil EDOM"
        End Get
    End Property

    Public Overrides ReadOnly Property PageSubtitle As String
        Get
            Return "Rekapitulasi penilaian evaluasi dosen oleh mahasiswa"
        End Get
    End Property

    Public Overrides Sub OnPageShown()
        GridHelper.StyleGrid(gridHasil)
        LoadData()
    End Sub

#End Region

#Region "Muat Data"

    Private Sub LoadData()
        Dim keyword As String = txtCari.Text.Trim().ToLower()
        Dim listHasil As List(Of HasilEdomDosenModel) = HasilEdomAdminController.GetHasilEdom()

        If Not String.IsNullOrWhiteSpace(keyword) Then
            listHasil = listHasil.Where(Function(x) x.NamaDosen.ToLower().Contains(keyword) OrElse
                                                    x.Nip.ToLower().Contains(keyword) OrElse
                                                    x.MataKuliah.ToLower().Contains(keyword) OrElse
                                                    x.Kelas.ToLower().Contains(keyword)).ToList()
        End If

        gridHasil.Rows.Clear()
        Dim nomor As Integer = 1

        For Each h As HasilEdomDosenModel In listHasil
            Dim skorTeks As String = If(h.SkorRataRata > 0, h.SkorRataRata.ToString("0.00") & " / 5.00", "-")
            Dim rowIndex As Integer = gridHasil.Rows.Add(
                nomor.ToString(),
                h.NamaDosen,
                h.Nip,
                h.MataKuliah & " (" & h.Kelas & ")",
                h.JumlahResponden & " mhs",
                skorTeks,
                h.Predikat
            )

            ' Pewarnaan teks berdasarkan predikat
            If h.Predikat = "Sangat Baik" Then
                gridHasil.Rows(rowIndex).Cells("colPredikat").Style.ForeColor = AppTheme.Success
                gridHasil.Rows(rowIndex).Cells("colPredikat").Style.Font = New Font(gridHasil.Font, FontStyle.Bold)
            ElseIf h.Predikat = "Baik" Then
                gridHasil.Rows(rowIndex).Cells("colPredikat").Style.ForeColor = AppTheme.Primary
            ElseIf h.Predikat = "Cukup" Then
                gridHasil.Rows(rowIndex).Cells("colPredikat").Style.ForeColor = AppTheme.Warning
            End If

            nomor += 1
        Next

        gridHasil.ClearSelection()
        hdrHasil.SideText = listHasil.Count & " pengampuan terdata"
    End Sub

#End Region

#Region "Event Handlers"

    Private Sub txtCari_TextChanged(sender As Object, e As EventArgs) Handles txtCari.TextChanged
        LoadData()
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        txtCari.Clear()
        LoadData()
    End Sub

#End Region

End Class
