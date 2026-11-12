''' <summary>
''' Halaman Data Akademik: menampilkan data master Jurusan, Program Studi, Kelas, Mata Kuliah, dan Pengampuan.
''' </summary>
Public Class DataAkademikPage

#Region "Konstruktor & Inisialisasi"

    Public Sub New()
        InitializeComponent()

        ' Setup kolom DataGridView
        gridAkademik.Columns.Add("colKategori", "Kategori")
        gridAkademik.Columns.Add("colKode", "Kode / Identitas")
        gridAkademik.Columns.Add("colNama", "Nama / Deskripsi")
        gridAkademik.Columns.Add("colKeterangan", "Keterangan")

        gridAkademik.Columns("colKategori").FillWeight = 18
        gridAkademik.Columns("colKode").FillWeight = 18
        gridAkademik.Columns("colNama").FillWeight = 42
        gridAkademik.Columns("colKeterangan").FillWeight = 22

        cmbKategori.SelectedIndex = 0
    End Sub

#End Region

#Region "Siklus halaman"

    Public Overrides ReadOnly Property PageTitle As String
        Get
            Return "Data Akademik"
        End Get
    End Property

    Public Overrides ReadOnly Property PageSubtitle As String
        Get
            Return "Master Jurusan, Program Studi, Kelas, Mata Kuliah, dan Pengampuan Dosen"
        End Get
    End Property

    Public Overrides Sub OnPageShown()
        GridHelper.StyleGrid(gridAkademik)
        LoadData()
    End Sub

#End Region

#Region "Muat Data"

    Private Sub LoadData()
        Dim selectedKategori As String = "semua"
        If cmbKategori.SelectedIndex > 0 Then
            selectedKategori = cmbKategori.SelectedItem.ToString()
        End If

        Dim keyword As String = txtCari.Text.Trim().ToLower()
        Dim listData As List(Of DataAkademikItemModel) = AdminController.GetDataAkademik(selectedKategori)

        If Not String.IsNullOrWhiteSpace(keyword) Then
            listData = listData.Where(Function(x) x.Kode.ToLower().Contains(keyword) OrElse
                                                  x.Nama.ToLower().Contains(keyword) OrElse
                                                  x.Keterangan.ToLower().Contains(keyword)).ToList()
        End If

        gridAkademik.Rows.Clear()
        For Each item As DataAkademikItemModel In listData
            gridAkademik.Rows.Add(
                item.Kategori,
                item.Kode,
                item.Nama,
                item.Keterangan
            )
        Next

        gridAkademik.ClearSelection()
        hdrAkademik.SideText = listData.Count & " data terdaftar"
    End Sub

#End Region

#Region "Event Handlers"

    Private Sub txtCari_TextChanged(sender As Object, e As EventArgs) Handles txtCari.TextChanged
        LoadData()
    End Sub

    Private Sub cmbKategori_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbKategori.SelectedIndexChanged
        LoadData()
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        txtCari.Clear()
        cmbKategori.SelectedIndex = 0
        LoadData()
    End Sub

#End Region

End Class
