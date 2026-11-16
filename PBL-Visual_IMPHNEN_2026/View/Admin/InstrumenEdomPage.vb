''' <summary>
''' Halaman Instrumen EDOM: menampilkan daftar butir pertanyaan evaluasi berdasarkan 4 pilar kompetensi dosen
''' dan menyediakan operasi CRUD (Tambah, Edit, Hapus butir pertanyaan).
''' </summary>
Public Class InstrumenEdomPage

#Region "Model Baris Grid"

    ''' <summary>Struktur data pembungkus untuk row DataGridView.</summary>
    Private Class ButirGridRowModel
        Public Property ButirId As Long
        Public Property KompetensiId As Long
        Public Property Nomor As Integer
        Public Property Pertanyaan As String = ""
    End Class

#End Region

#Region "Konstruktor & Inisialisasi"

    Public Sub New()
        InitializeComponent()

        ' Setup kolom DataGridView
        gridInstrumen.Columns.Add("colNo", "No")
        gridInstrumen.Columns.Add("colKompetensi", "Kompetensi")
        gridInstrumen.Columns.Add("colKode", "Kode")
        gridInstrumen.Columns.Add("colTeks", "Pernyataan / Indikator Evaluasi")

        gridInstrumen.Columns("colNo").FillWeight = 8
        gridInstrumen.Columns("colKompetensi").FillWeight = 22
        gridInstrumen.Columns("colKode").FillWeight = 12
        gridInstrumen.Columns("colTeks").FillWeight = 58

        cmbKompetensi.SelectedIndex = 0
    End Sub

#End Region

#Region "Siklus halaman"

    Public Overrides ReadOnly Property PageTitle As String
        Get
            Return "Instrumen EDOM"
        End Get
    End Property

    Public Overrides ReadOnly Property PageSubtitle As String
        Get
            Return "Kelola butir indikator penilaian kompetensi dosen"
        End Get
    End Property

    Public Overrides Sub OnPageShown()
        GridHelper.StyleGrid(gridInstrumen)
        LoadData()
    End Sub

#End Region

#Region "Muat Data"

    Private Sub LoadData()
        Dim instrumen As List(Of KompetensiEdomDetailModel) = InstrumenEdomController.GetInstrumen()
        Dim filterIdx As Integer = cmbKompetensi.SelectedIndex

        gridInstrumen.Rows.Clear()
        Dim totalButirTampil As Integer = 0

        For kIdx As Integer = 0 To instrumen.Count - 1
            Dim komp = instrumen(kIdx)

            ' Jika filter aktif dan bukan kompetensi yang dipilih, lewati
            If filterIdx > 0 AndAlso (filterIdx - 1) <> kIdx Then Continue For

            For Each b In komp.Butir
                Dim rowModel As New ButirGridRowModel With {
                    .ButirId = b.Id,
                    .KompetensiId = komp.Id,
                    .Nomor = b.Nomor,
                    .Pertanyaan = b.Pertanyaan
                }

                Dim rowIndex As Integer = gridInstrumen.Rows.Add(
                    b.Nomor.ToString(),
                    komp.Nama,
                    "B" & b.Id.ToString("D2"),
                    b.Pertanyaan
                )
                gridInstrumen.Rows(rowIndex).Tag = rowModel
                totalButirTampil += 1
            Next
        Next

        gridInstrumen.ClearSelection()
        hdrInstrumen.SideText = totalButirTampil & " butir indikator ditampilkan"
    End Sub

#End Region

#Region "Operasi CRUD"

    Private Sub TambahButir()
        Using dlg As New FormButirEdom()
            If dlg.ShowDialog(FindForm()) = DialogResult.OK Then LoadData()
        End Using
    End Sub

    Private Sub EditButir()
        Dim terpilih = GetButirTerpilih()
        If terpilih Is Nothing Then Return

        Using dlg As New FormButirEdom(terpilih.ButirId, terpilih.KompetensiId, terpilih.Nomor, terpilih.Pertanyaan)
            If dlg.ShowDialog(FindForm()) = DialogResult.OK Then LoadData()
        End Using
    End Sub

    Private Sub HapusButir()
        Dim terpilih = GetButirTerpilih()
        If terpilih Is Nothing Then Return

        Dim pesan As String = "Hapus butir nomor " & terpilih.Nomor & " berikut?" & vbCrLf & vbCrLf &
                              """" & terpilih.Pertanyaan & """"
        If Not FormHelper.Confirm(pesan, "Hapus Butir Instrumen") Then Return

        Dim hasil = InstrumenEdomController.HapusButirEdom(terpilih.ButirId)
        If hasil.Success Then
            FormHelper.ShowInfo(hasil.Message, "Berhasil")
            LoadData()
        Else
            FormHelper.ShowError(hasil.Message, "Gagal Menghapus")
        End If
    End Sub

    Private Function GetButirTerpilih() As ButirGridRowModel
        If gridInstrumen.CurrentRow Is Nothing OrElse Not gridInstrumen.CurrentRow.Selected Then
            FormHelper.ShowWarning("Pilih salah satu butir pada tabel terlebih dahulu.")
            Return Nothing
        End If
        Return TryCast(gridInstrumen.CurrentRow.Tag, ButirGridRowModel)
    End Function

#End Region

#Region "Event Handlers"

    Private Sub btnTambah_Click(sender As Object, e As EventArgs) Handles btnTambah.Click
        TambahButir()
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        EditButir()
    End Sub

    Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
        HapusButir()
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        cmbKompetensi.SelectedIndex = 0
        LoadData()
    End Sub

    Private Sub cmbKompetensi_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbKompetensi.SelectedIndexChanged
        LoadData()
    End Sub

    Private Sub gridInstrumen_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles gridInstrumen.CellDoubleClick
        If e.RowIndex >= 0 Then EditButir()
    End Sub

#End Region

End Class
