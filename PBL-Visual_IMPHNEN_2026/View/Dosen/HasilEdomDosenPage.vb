Imports System.IO
Imports System.Text

''' <summary>
''' Halaman Hasil EDOM Dosen: menampilkan hasil evaluasi mahasiswa secara transparan per butir kuesioner
''' untuk setiap mata kuliah yang diampu, ringkasan capaian 4 kompetensi, dan masukan/saran anonim mahasiswa.
''' </summary>
Public Class HasilEdomDosenPage

#Region "Fields / State"

    Private _pengampuanList As New List(Of DosenPengampuanItemModel)()
    Private _selectedPengampuanId As Long = 0

#End Region

#Region "Konstruktor & Inisialisasi"

    Public Sub New()
        InitializeComponent()
        SetupGridColumns()
    End Sub

    Private Sub SetupGridColumns()
        gridHasil.Columns.Clear()
        gridHasil.Columns.Add("colNo", "No")
        gridHasil.Columns.Add("colKompetensi", "Kompetensi")
        gridHasil.Columns.Add("colPertanyaan", "Indikator / Pernyataan Evaluasi")
        gridHasil.Columns.Add("colSkor", "Skor Rata-rata")
        gridHasil.Columns.Add("colPredikat", "Kategori Nilai")

        gridHasil.Columns("colNo").FillWeight = 8
        gridHasil.Columns("colKompetensi").FillWeight = 20
        gridHasil.Columns("colPertanyaan").FillWeight = 48
        gridHasil.Columns("colSkor").FillWeight = 12
        gridHasil.Columns("colPredikat").FillWeight = 12

        GridHelper.StyleGrid(gridHasil)
        GridHelper.AttachStatusPills(gridHasil, "colPredikat")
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
            Return "Rincian penilaian mahasiswa, capaian kompetensi, dan masukan konstruktif"
        End Get
    End Property

    Public Overrides Sub SetParameter(parameter As Object)
        If parameter IsNot Nothing Then
            Long.TryParse(parameter.ToString(), _selectedPengampuanId)
        End If
    End Sub

    Public Overrides Sub OnPageShown()
        LoadPilihanPengampuan()
    End Sub

#End Region

#Region "Muat Data"

    Private Sub LoadPilihanPengampuan()
        Dim dosenId As Long = 1
        If AppSession.CurrentUser IsNot Nothing AndAlso AppSession.CurrentUser.DosenId.HasValue Then
            dosenId = AppSession.CurrentUser.DosenId.Value
        End If

        _pengampuanList = HasilEdomDosenController.GetDaftarPengampuan(dosenId)

        cmbPengampuan.Items.Clear()
        If _pengampuanList.Count = 0 Then
            cmbPengampuan.Items.Add("Tidak ada mata kuliah")
            cmbPengampuan.SelectedIndex = 0
            gridHasil.Rows.Clear()
            pnlKomentar.Controls.Clear()
            Return
        End If

        For Each p In _pengampuanList
            cmbPengampuan.Items.Add(p.KodeMataKuliah & " - " & p.MataKuliah & " (" & p.Kelas & ")")
        Next

        Dim targetIdx As Integer = 0
        If _selectedPengampuanId > 0 Then
            Dim foundIdx = _pengampuanList.FindIndex(Function(x) x.PengampuanId = _selectedPengampuanId)
            If foundIdx >= 0 Then targetIdx = foundIdx
        End If

        cmbPengampuan.SelectedIndex = targetIdx
        LoadDetailHasil()
    End Sub

    Private Sub LoadDetailHasil()
        If _pengampuanList.Count = 0 OrElse cmbPengampuan.SelectedIndex < 0 Then Return

        Dim terpilih = _pengampuanList(cmbPengampuan.SelectedIndex)
        Dim listButir = HasilEdomDosenController.GetDetailHasilButir(terpilih.PengampuanId)

        ' 1. Perbarui Kartu Statistik
        statResponden.Value = terpilih.JumlahResponden & " / " & terpilih.JumlahPeserta & " Mhs (" & terpilih.PersenTerisi.ToString("0.#") & "%)"
        statSkorRataRata.Value = If(terpilih.SkorRataRata > 0, terpilih.SkorRataRata.ToString("0.00") & " / 5.00", "-")
        statPredikat.Value = terpilih.Predikat

        ' 2. Hitung Rata-Rata Kompetensi
        Dim ped = listButir.Where(Function(b) b.Kompetensi.ToLower().Contains("pedagogik") AndAlso b.SkorRataRata > 0).Select(Function(b) b.SkorRataRata).ToList()
        Dim prof = listButir.Where(Function(b) b.Kompetensi.ToLower().Contains("profesional") AndAlso b.SkorRataRata > 0).Select(Function(b) b.SkorRataRata).ToList()
        Dim kep = listButir.Where(Function(b) b.Kompetensi.ToLower().Contains("kepribadian") AndAlso b.SkorRataRata > 0).Select(Function(b) b.SkorRataRata).ToList()
        Dim sos = listButir.Where(Function(b) b.Kompetensi.ToLower().Contains("sosial") AndAlso b.SkorRataRata > 0).Select(Function(b) b.SkorRataRata).ToList()

        barPedagogik.Score = If(ped.Count > 0, Math.Round(ped.Average(), 2), 0.0)
        barProfesional.Score = If(prof.Count > 0, Math.Round(prof.Average(), 2), 0.0)
        barKepribadian.Score = If(kep.Count > 0, Math.Round(kep.Average(), 2), 0.0)
        barSosial.Score = If(sos.Count > 0, Math.Round(sos.Average(), 2), 0.0)

        ' 3. Muat DataGridView Butir
        gridHasil.Rows.Clear()
        For Each b In listButir
            Dim predikat As String = "Belum Ada Nilai"
            If b.SkorRataRata >= 4.5 Then
                predikat = "Sangat Baik"
            ElseIf b.SkorRataRata >= 3.75 Then
                predikat = "Baik"
            ElseIf b.SkorRataRata >= 3.0 Then
                predikat = "Cukup"
            ElseIf b.SkorRataRata > 0 Then
                predikat = "Kurang"
            End If

            gridHasil.Rows.Add(
                b.NomorButir.ToString(),
                b.Kompetensi,
                b.Pertanyaan,
                If(b.SkorRataRata > 0, b.SkorRataRata.ToString("0.00"), "-"),
                predikat
            )
        Next

        GridHelper.EnableSorting(gridHasil)
        gridHasil.ClearSelection()

        ' 4. Muat Masukan & Ulasan Mahasiswa
        LoadKomentar(terpilih.PengampuanId)
    End Sub

    Private Sub LoadKomentar(pengampuanId As Long)
        pnlKomentar.SuspendLayout()
        pnlKomentar.Controls.Clear()

        Dim daftar = HasilEdomDosenController.GetDaftarKomentarPengampuan(pengampuanId)
        tabKomentar.Text = " Masukan & Ulasan Mahasiswa (" & daftar.Count & ") "

        If daftar.Count = 0 Then
            Dim lblEmpty As New Label With {
                .Text = "Belum ada saran atau masukan tertulis dari mahasiswa untuk mata kuliah dan kelas ini.",
                .Dock = DockStyle.Fill,
                .TextAlign = ContentAlignment.MiddleCenter,
                .Font = New Font("Arial", 10.0F, FontStyle.Italic),
                .ForeColor = Color.FromArgb(148, 163, 184)
            }
            pnlKomentar.Controls.Add(lblEmpty)
        Else
            For i As Integer = daftar.Count - 1 To 0 Step -1
                Dim k = daftar(i)
                Dim card As New FeedbackCard With {
                    .Komentar = k.Komentar,
                    .MataKuliah = k.MataKuliah,
                    .Kelas = k.Kelas,
                    .Tanggal = k.DikirimPada.ToString("dd MMM yyyy, HH:mm"),
                    .Dock = DockStyle.Top
                }
                pnlKomentar.Controls.Add(card)
            Next
        End If

        pnlKomentar.ResumeLayout()
    End Sub

#End Region

#Region "Event Handlers"

    Private Sub cmbPengampuan_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbPengampuan.SelectedIndexChanged
        LoadDetailHasil()
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        LoadPilihanPengampuan()
    End Sub

    Private Sub btnEkspor_Click(sender As Object, e As EventArgs) Handles btnEkspor.Click
        If _pengampuanList.Count = 0 OrElse cmbPengampuan.SelectedIndex < 0 Then
            FormHelper.ShowWarning("Tidak ada data mata kuliah yang dapat diekspor.", "Peringatan")
            Return
        End If

        Dim terpilih = _pengampuanList(cmbPengampuan.SelectedIndex)
        Dim listButir = HasilEdomDosenController.GetDetailHasilButir(terpilih.PengampuanId)

        Using sfd As New SaveFileDialog()
            sfd.Filter = "CSV File (*.csv)|*.csv"
            Dim safeMk = terpilih.MataKuliah.Replace(" ", "_").Replace(".", "").Replace("/", "-")
            sfd.FileName = "Hasil_EDOM_" & safeMk & "_" & terpilih.Kelas & "_" & DateTime.Now.ToString("yyyyMMdd") & ".csv"
            If sfd.ShowDialog() = DialogResult.OK Then
                Try
                    Dim sb As New StringBuilder()
                    sb.AppendLine("HASIL EVALUASI DOSEN (EDOM) - DOSEN")
                    sb.AppendLine("Mata Kuliah:,""" & terpilih.MataKuliah & """")
                    sb.AppendLine("Kode MK:,""" & terpilih.KodeMataKuliah & """")
                    sb.AppendLine("Kelas:,""" & terpilih.Kelas & """")
                    sb.AppendLine("Responden:,""" & terpilih.JumlahResponden & " dari " & terpilih.JumlahPeserta & " mahasiswa (" & terpilih.PersenTerisi.ToString("0.#") & "%)""")
                    sb.AppendLine("Skor Rata-Rata:," & terpilih.SkorRataRata.ToString("0.00") & " / 5.00")
                    sb.AppendLine("Predikat:,""" & terpilih.Predikat & """")
                    sb.AppendLine()
                    sb.AppendLine("No,Kompetensi,Indikator Pernyataan,Skor Rata-Rata,Kategori Nilai")

                    For Each b In listButir
                        Dim pred As String = If(b.SkorRataRata >= 4.5, "Sangat Baik", If(b.SkorRataRata >= 3.75, "Baik", If(b.SkorRataRata >= 3.0, "Cukup", If(b.SkorRataRata > 0, "Kurang", "Belum Ada Nilai"))))
                        sb.AppendLine(String.Format("{0},""{1}"",""{2}"",{3},""{4}""",
                            b.NomorButir, b.Kompetensi, b.Pertanyaan.Replace("""", """"""),
                            b.SkorRataRata.ToString("0.00"), pred))
                    Next

                    File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8)
                    FormHelper.ShowInfo("Hasil evaluasi berhasil diekspor ke file CSV.", "Berhasil Ekspor")
                Catch ex As Exception
                    FormHelper.ShowError("Gagal mengekspor data: " & ex.Message, "Kesalahan Ekspor")
                End Try
            End If
        End Using
    End Sub

#End Region

End Class
