''' <summary>
''' Halaman Hasil EDOM Admin: menampilkan daftar rekapitulasi penilaian tingkat Dosen
''' (NIP, Nama Dosen, Jurusan, Jumlah Pengampuan, Total Responden, dan Rata-rata Skor).
''' Dilengkapi tombol aksi "Lihat Detail" untuk membuka rincian per mata kuliah/kelas yang diampu.
''' </summary>
Public Class HasilEdomAdminPage

    Private _daftarRingkasan As New List(Of RingkasanDosenHasilEdomModel)()

#Region "Konstruktor & Inisialisasi"

    Public Sub New()
        InitializeComponent()
        SetupGridColumns()
    End Sub

    Private Sub SetupGridColumns()
        gridHasil.Columns.Clear()
        gridHasil.Columns.Add("colNo", "No")
        gridHasil.Columns.Add("colNip", "NIP")
        gridHasil.Columns.Add("colDosen", "Nama Dosen")
        gridHasil.Columns.Add("colJurusan", "Jurusan & Program Studi")
        gridHasil.Columns.Add("colPengampuan", "Pengampuan")
        gridHasil.Columns.Add("colStatusIsi", "Status EDOM")
        gridHasil.Columns.Add("colStatusKirim", "Status Konfirmasi")
        gridHasil.Columns.Add("colSkor", "Rata-Rata Skor")

        ' Kolom Tombol Aksi
        Dim colAksi As New DataGridViewButtonColumn With {
            .Name = "colAksi",
            .HeaderText = "Aksi",
            .Text = "Lihat Detail",
            .UseColumnTextForButtonValue = True,
            .FlatStyle = FlatStyle.Flat
        }
        gridHasil.Columns.Add(colAksi)

        gridHasil.Columns("colNo").FillWeight = 4
        gridHasil.Columns("colNip").FillWeight = 11
        gridHasil.Columns("colDosen").FillWeight = 18
        gridHasil.Columns("colJurusan").FillWeight = 20
        gridHasil.Columns("colPengampuan").FillWeight = 9
        gridHasil.Columns("colStatusIsi").FillWeight = 13
        gridHasil.Columns("colStatusKirim").FillWeight = 13
        gridHasil.Columns("colSkor").FillWeight = 9
        gridHasil.Columns("colAksi").FillWeight = 9

        gridHasil.Columns("colNo").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        gridHasil.Columns("colPengampuan").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        gridHasil.Columns("colStatusIsi").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        gridHasil.Columns("colStatusKirim").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        gridHasil.Columns("colSkor").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        gridHasil.Columns("colAksi").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

        GridHelper.StyleGrid(gridHasil)
        GridHelper.AutoFitHeaderWidths(gridHasil)
        GridHelper.AttachStatusPills(gridHasil, "colStatusIsi", "colStatusKirim")
        GridHelper.AttachActionButton(gridHasil, "colAksi", "Lihat Detail →")
    End Sub

#End Region

#Region "Siklus Halaman"

    Public Overrides ReadOnly Property PageTitle As String
        Get
            Return "Hasil EDOM"
        End Get
    End Property

    Public Overrides ReadOnly Property PageSubtitle As String
        Get
            Return "Rekapitulasi penilaian evaluasi dosen oleh mahasiswa tingkat universitas & jurusan"
        End Get
    End Property

    Public Overrides Sub OnPageShown()
        If cmbSort.SelectedIndex < 0 Then cmbSort.SelectedIndex = 0
        LoadData()
    End Sub

#End Region

#Region "Muat Data"

    Private Sub LoadData()
        Dim keyword As String = txtCari.Text.Trim()
        _daftarRingkasan = HasilEdomAdminController.GetDaftarRingkasanDosen(0, keyword)

        ' Terapkan opsi pengurutan (Sorting ComboBox)
        Select Case cmbSort.SelectedIndex
            Case 0 ' Skor Tertinggi
                _daftarRingkasan = _daftarRingkasan.OrderByDescending(Function(x) x.SkorRataRata).ThenBy(Function(x) x.NamaDosen).ToList()
            Case 1 ' Skor Terendah
                _daftarRingkasan = _daftarRingkasan.OrderBy(Function(x) If(x.SkorRataRata = 0, 999.0, x.SkorRataRata)).ThenBy(Function(x) x.NamaDosen).ToList()
            Case 2 ' Nama A-Z
                _daftarRingkasan = _daftarRingkasan.OrderBy(Function(x) x.NamaDosen).ToList()
            Case 3 ' Nama Z-A
                _daftarRingkasan = _daftarRingkasan.OrderByDescending(Function(x) x.NamaDosen).ToList()
            Case 4 ' Responden Terbanyak
                _daftarRingkasan = _daftarRingkasan.OrderByDescending(Function(x) x.TotalResponden).ThenBy(Function(x) x.NamaDosen).ToList()
            Case 5 ' Pengampuan Terbanyak
                _daftarRingkasan = _daftarRingkasan.OrderByDescending(Function(x) x.JumlahPengampuan).ThenBy(Function(x) x.NamaDosen).ToList()
        End Select

        gridHasil.Rows.Clear()
        Dim nomor As Integer = 1

        For Each d In _daftarRingkasan
            Dim skorTeks As String = d.SkorText
            Dim pengampuanTeks As String = d.JumlahPengampuan & " Kelas"

            Dim rowIndex As Integer = gridHasil.Rows.Add(
                nomor.ToString(),
                d.Nip,
                d.NamaDosen,
                d.JurusanProdiText,
                pengampuanTeks,
                d.StatusPengisian,
                d.StatusKonfirmasiText,
                skorTeks,
                "Lihat Detail"
            )
            gridHasil.Rows(rowIndex).Tag = d

            nomor += 1
        Next

        GridHelper.EnableSorting(gridHasil)
        gridHasil.ClearSelection()
        hdrHasil.SideText = _daftarRingkasan.Count & " dosen terdaftar"

        ' Perbarui kartu ringkasan eksekutif
        Dim totalDosen As Integer = _daftarRingkasan.Count
        Dim totalResponden As Integer = _daftarRingkasan.Sum(Function(x) x.TotalResponden)
        Dim bernilai = _daftarRingkasan.Where(Function(x) x.SkorRataRata > 0).ToList()
        Dim rataRata As Double = If(bernilai.Count > 0, Math.Round(bernilai.Average(Function(x) x.SkorRataRata), 2), 0.0)

        statTotalDosen.Value = totalDosen.ToString() & " Dosen"
        statTotalResponden.Value = totalResponden.ToString("N0") & " Mhs"
        statRataRataSkor.Value = If(rataRata > 0, rataRata.ToString("0.00") & " / 5.00", "-")
    End Sub

#End Region

#Region "Detail & Aksi"

    Private Sub BukaDetailTerpilih()
        If gridHasil.CurrentRow Is Nothing Then
            FormHelper.ShowWarning("Silakan pilih dosen terlebih dahulu untuk melihat rincian pengampuannya.", "Pilih Dosen")
            Return
        End If

        Dim dosen As RingkasanDosenHasilEdomModel = TryCast(gridHasil.CurrentRow.Tag, RingkasanDosenHasilEdomModel)
        If dosen IsNot Nothing Then
            BukaFormDetail(dosen)
        End If
    End Sub

    Private Sub BukaFormDetail(dosen As RingkasanDosenHasilEdomModel)
        Using dlg As New FormDetailHasilEdomDosen(dosen)
            dlg.ShowDialog(FindForm())
        End Using
        LoadData()
    End Sub

    Private Sub gridHasil_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles gridHasil.CellContentClick
        If e.RowIndex < 0 Then Return

        ' Cek jika kolom tombol 'Aksi' diklik
        If e.ColumnIndex = gridHasil.Columns("colAksi").Index Then
            Dim dosen As RingkasanDosenHasilEdomModel = TryCast(gridHasil.Rows(e.RowIndex).Tag, RingkasanDosenHasilEdomModel)
            If dosen IsNot Nothing Then
                BukaFormDetail(dosen)
            End If
        End If
    End Sub

    Private Sub gridHasil_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles gridHasil.CellDoubleClick
        If e.RowIndex < 0 Then Return
        Dim dosen As RingkasanDosenHasilEdomModel = TryCast(gridHasil.Rows(e.RowIndex).Tag, RingkasanDosenHasilEdomModel)
        If dosen IsNot Nothing Then
            BukaFormDetail(dosen)
        End If
    End Sub

    Private Sub txtCari_TextChanged(sender As Object, e As EventArgs) Handles txtCari.TextChanged
        LoadData()
    End Sub

    Private Sub cmbSort_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbSort.SelectedIndexChanged
        LoadData()
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        txtCari.Clear()
        cmbSort.SelectedIndex = 0
        LoadData()
    End Sub

#End Region

End Class
