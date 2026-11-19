Imports System.IO
Imports System.Text

''' <summary>
''' Halaman Hasil EDOM Dosen: menampilkan tabel rekapitulasi evaluasi seluruh mata kuliah & kelas yang diampu
''' dengan format kolom standar sesuai output.png (Kompetensi Pedagogik, Profesional, Kepribadian, Sosial, Nilai EDOM, Jumlah Mhs).
''' Setiap baris dilengkapi tombol aksi "Lihat Detail" untuk membuka rincian butir kuesioner dan masukan mahasiswa.
''' Dilengkapi opsi pemilihan mata kuliah sebelum ekspor CSV agar pengguna mengetahui cakupan data yang diekspor.
''' </summary>
Public Class HasilEdomDosenPage

#Region "Fields / State"

    Private _rekapList As New List(Of HasilEdomDosenModel)()
    Private _selectedPengampuanId As Long = 0
    Private _selectedRowItem As HasilEdomDosenModel = Nothing

#End Region

#Region "Konstruktor & Inisialisasi"

    Public Sub New()
        InitializeComponent()
        SetupGridColumns()
    End Sub

    Private Sub SetupGridColumns()
        gridHasil.Columns.Clear()
        gridHasil.Columns.Add("colNo", "No")
        gridHasil.Columns.Add("colMataKuliah", "Mata Kuliah")
        gridHasil.Columns.Add("colKelas", "Kelas")
        gridHasil.Columns.Add("colPedagogik", "Kompetensi Pedagogik")
        gridHasil.Columns.Add("colProfesional", "Kompetensi Profesional")
        gridHasil.Columns.Add("colKepribadian", "Kompetensi Kepribadian")
        gridHasil.Columns.Add("colSosial", "Kompetensi Sosial")
        gridHasil.Columns.Add("colNilaiEdom", "Nilai EDOM")
        gridHasil.Columns.Add("colJumlahMhs", "Jumlah Mahasiswa")
        gridHasil.Columns.Add("colStatus", "Status Konfirmasi")

        ' Kolom Tombol Aksi "Lihat Detail"
        Dim colAksi As New DataGridViewButtonColumn With {
            .Name = "colAksi",
            .HeaderText = "Aksi",
            .Text = "Lihat Detail",
            .UseColumnTextForButtonValue = True,
            .FlatStyle = FlatStyle.Flat
        }
        gridHasil.Columns.Add(colAksi)

        gridHasil.Columns("colNo").FillWeight = 4
        gridHasil.Columns("colMataKuliah").FillWeight = 22
        gridHasil.Columns("colKelas").FillWeight = 7
        gridHasil.Columns("colPedagogik").FillWeight = 11
        gridHasil.Columns("colProfesional").FillWeight = 11
        gridHasil.Columns("colKepribadian").FillWeight = 11
        gridHasil.Columns("colSosial").FillWeight = 11
        gridHasil.Columns("colNilaiEdom").FillWeight = 10
        gridHasil.Columns("colJumlahMhs").FillWeight = 10
        gridHasil.Columns("colStatus").FillWeight = 12
        gridHasil.Columns("colAksi").FillWeight = 11

        gridHasil.Columns("colNo").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        gridHasil.Columns("colKelas").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        gridHasil.Columns("colPedagogik").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        gridHasil.Columns("colProfesional").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        gridHasil.Columns("colKepribadian").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        gridHasil.Columns("colSosial").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        gridHasil.Columns("colNilaiEdom").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        gridHasil.Columns("colJumlahMhs").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        gridHasil.Columns("colStatus").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        gridHasil.Columns("colAksi").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

        GridHelper.StyleGrid(gridHasil)
        GridHelper.AutoFitHeaderWidths(gridHasil)
        GridHelper.AttachStatusPills(gridHasil, "colStatus")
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
            Return "Rekapitulasi capaian 4 kompetensi mengajar dan nilai EDOM per mata kuliah"
        End Get
    End Property

    Public Overrides Sub SetParameter(parameter As Object)
        If parameter IsNot Nothing Then
            Long.TryParse(parameter.ToString(), _selectedPengampuanId)
        End If
    End Sub

    Public Overrides Sub OnPageShown()
        LoadData()

        ' Jika dipicu dari Dasbor dengan ID pengampuan spesifik, buka langsung detailnya
        If _selectedPengampuanId > 0 Then
            Dim target = _rekapList.FirstOrDefault(Function(x) x.PengampuanId = _selectedPengampuanId)
            _selectedPengampuanId = 0
            If target IsNot Nothing Then
                BukaDetail(target)
            End If
        End If
    End Sub

#End Region

#Region "Helper Sesi Dosen"

    Private Function GetCurrentDosenId() As Long
        If AppSession.CurrentUser IsNot Nothing AndAlso AppSession.CurrentUser.DosenId.HasValue AndAlso AppSession.CurrentUser.DosenId.Value > 0 Then
            Return AppSession.CurrentUser.DosenId.Value
        ElseIf AppSession.ProfilId > 0 Then
            Return AppSession.ProfilId
        Else
            Try
                Dim dt = DosenModel.GetAll("")
                If dt.Rows.Count > 0 Then
                    Return Convert.ToInt64(dt.Rows(0)("dosen_id"))
                End If
            Catch
            End Try
            Return 1
        End If
    End Function

#End Region

#Region "Muat Data"

    Private Sub LoadData()
        Dim dosenId As Long = GetCurrentDosenId()
        _rekapList = HasilEdomDosenController.GetRekapHasilDosen(dosenId)

        gridHasil.Rows.Clear()
        Dim no As Integer = 1

        For Each p In _rekapList
            Dim pedTeks = HasilEdomDosenController.FormatSkor100(p.KompetensiPedagogik)
            Dim profTeks = HasilEdomDosenController.FormatSkor100(p.KompetensiProfesional)
            Dim kepTeks = HasilEdomDosenController.FormatSkor100(p.KompetensiKepribadian)
            Dim sosTeks = HasilEdomDosenController.FormatSkor100(p.KompetensiSosial)
            Dim nilaiEdomTeks = HasilEdomDosenController.FormatSkor100(p.SkorRataRata)

            Dim statusTeks As String = If(p.IsDikonfirmasi, "Terkirim ✓", "Menunggu Konfirmasi")

            Dim rowIdx = gridHasil.Rows.Add(
                no.ToString(),
                p.MataKuliah,
                p.Kelas,
                pedTeks,
                profTeks,
                kepTeks,
                sosTeks,
                nilaiEdomTeks,
                p.JumlahResponden.ToString(),
                statusTeks,
                "Lihat Detail"
            )
            gridHasil.Rows(rowIdx).Tag = p
            no += 1
        Next

        GridHelper.EnableSorting(gridHasil)
        gridHasil.ClearSelection()
        _selectedRowItem = Nothing
        hdrHasil.SideText = _rekapList.Count & " kelas terdaftar"

        ' Perbarui Kartu Statistik
        Dim totalResponden As Integer = _rekapList.Sum(Function(x) x.JumlahResponden)
        Dim totalPeserta As Integer = _rekapList.Sum(Function(x) x.JumlahPeserta)
        Dim persenTotal As Double = If(totalPeserta > 0, (totalResponden / CDbl(totalPeserta)) * 100.0, 0.0)

        statResponden.Value = totalResponden.ToString("N0") & " Mahasiswa (" & persenTotal.ToString("0.#") & "%)"

        Dim bernilai = _rekapList.Where(Function(x) x.SkorRataRata > 0).ToList()
        If bernilai.Count > 0 Then
            Dim rataRata As Double = Math.Round(bernilai.Average(Function(x) x.SkorRataRata), 2)
            Dim rata100 As String = HasilEdomDosenController.FormatSkor100(rataRata)
            statSkorRataRata.Value = rata100 & " / 100 (" & rataRata.ToString("0.00") & " / 5.00)"
            statPredikat.Value = DashboardDosenController.TentukanPredikat(rataRata)
        Else
            statSkorRataRata.Value = "- / 100"
            statPredikat.Value = "Belum Ada Nilai"
        End If

        Dim semuaDikonfirmasi As Boolean = _rekapList.Count > 0 AndAlso _rekapList.All(Function(x) x.IsDikonfirmasi)
        If semuaDikonfirmasi Then
            statPredikat.Value &= " (Terkirim ✓)"
            statPredikat.ValueColor = Color.FromArgb(21, 128, 61)
        ElseIf _rekapList.Count > 0 AndAlso _rekapList.Any(Function(x) x.IsDikonfirmasi) Then
            statPredikat.Value &= " (Sebagian Terkirim)"
            statPredikat.ValueColor = Color.FromArgb(0, 102, 204)
        Else
            statPredikat.Value &= " (Menunggu Admin)"
            statPredikat.ValueColor = Color.FromArgb(180, 83, 9)
        End If
    End Sub

#End Region

#Region "Detail & Aksi"

    Private Sub BukaDetail(item As HasilEdomDosenModel)
        If item Is Nothing Then Return
        Using dlg As New FormDetailHasilEdomMatkulDosen(item)
            dlg.ShowDialog(FindForm())
        End Using
    End Sub

    Private Sub gridHasil_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles gridHasil.CellContentClick
        If e.RowIndex < 0 Then Return
        If e.ColumnIndex = gridHasil.Columns("colAksi").Index Then
            Dim item = TryCast(gridHasil.Rows(e.RowIndex).Tag, HasilEdomDosenModel)
            If item IsNot Nothing Then
                BukaDetail(item)
            End If
        End If
    End Sub

    Private Sub gridHasil_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles gridHasil.CellClick
        If e.RowIndex >= 0 Then
            _selectedRowItem = TryCast(gridHasil.Rows(e.RowIndex).Tag, HasilEdomDosenModel)
        End If
    End Sub

    Private Sub gridHasil_SelectionChanged(sender As Object, e As EventArgs) Handles gridHasil.SelectionChanged
        If gridHasil.CurrentRow IsNot Nothing AndAlso gridHasil.CurrentRow.Index >= 0 Then
            _selectedRowItem = TryCast(gridHasil.CurrentRow.Tag, HasilEdomDosenModel)
        End If
    End Sub

    Private Sub gridHasil_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles gridHasil.CellDoubleClick
        If e.RowIndex < 0 Then Return
        Dim item = TryCast(gridHasil.Rows(e.RowIndex).Tag, HasilEdomDosenModel)
        If item IsNot Nothing Then
            BukaDetail(item)
        End If
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        LoadData()
    End Sub

    Private Sub btnEkspor_Click(sender As Object, e As EventArgs) Handles btnEkspor.Click
        Dim dosenId As Long = GetCurrentDosenId()

        If _rekapList.Count = 0 Then
            FormHelper.ShowWarning("Tidak ada data evaluasi EDOM yang dapat diekspor.", "Peringatan")
            Return
        End If

        ' Tampilkan dialog pilihan cakupan ekspor agar dosen dapat memilih mata kuliah yang diinginkan
        Using dlgPilih As New FormPilihEksporEdomDosen(_rekapList, _selectedRowItem)
            If dlgPilih.ShowDialog(FindForm()) <> DialogResult.OK Then Return

            Using sfd As New SaveFileDialog()
                sfd.Filter = "CSV File (*.csv)|*.csv"

                Dim namaFileDefault As String
                If dlgPilih.IsEksporSemua Then
                    Dim safeDosen = If(_rekapList.Count > 0, _rekapList(0).NamaDosen.Replace(" ", "_").Replace(".", ""), "Dosen")
                    namaFileDefault = "Rekap_EDOM_Semua_Mata_Kuliah_" & safeDosen & "_" & DateTime.Now.ToString("yyyyMMdd") & ".csv"
                Else
                    Dim safeMk = dlgPilih.SelectedMataKuliahNama.Replace(" ", "_").Replace(".", "").Replace("/", "-")
                    Dim safeKelas = dlgPilih.SelectedKelas.Replace(" ", "_").Replace(".", "").Replace("/", "-")
                    namaFileDefault = "Rekap_EDOM_" & safeMk & "_" & safeKelas & "_" & DateTime.Now.ToString("yyyyMMdd") & ".csv"
                End If

                sfd.FileName = namaFileDefault
                If sfd.ShowDialog() = DialogResult.OK Then
                    Dim hasil = HasilEdomDosenController.EksporCsvDosen(dosenId, sfd.FileName, dlgPilih.SelectedPengampuanId)
                    If hasil.Success Then
                        FormHelper.ShowInfo(hasil.Message, "Berhasil Ekspor CSV")
                    Else
                        FormHelper.ShowWarning(hasil.Message, "Gagal Ekspor")
                    End If
                End If
            End Using
        End Using
    End Sub

#End Region

End Class
