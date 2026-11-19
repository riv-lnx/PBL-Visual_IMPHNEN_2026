Imports System.IO

''' <summary>
''' Dialog rincian detail evaluasi EDOM untuk satu mata kuliah/kelas tertentu pada sisi Dosen.
''' Menampilkan capaian 4 pilar kompetensi, rincian penilaian per butir kuesioner,
''' masukan/ulasan tertulis dari mahasiswa, serta ekspor CSV khusus kelas terpilih.
''' </summary>
Public Class FormDetailHasilEdomMatkulDosen

    Private ReadOnly _pengampuan As HasilEdomDosenModel

    Public Sub New(pengampuan As HasilEdomDosenModel)
        InitializeComponent()
        _pengampuan = pengampuan
        SetupGridColumns()
    End Sub

    Private Sub SetupGridColumns()
        gridButir.Columns.Clear()
        gridButir.Columns.Add("colNo", "No")
        gridButir.Columns.Add("colKompetensi", "Kompetensi")
        gridButir.Columns.Add("colPertanyaan", "Indikator / Pernyataan Evaluasi")
        gridButir.Columns.Add("colSkor", "Skor Rata-rata")
        gridButir.Columns.Add("colPredikat", "Kategori Nilai")

        gridButir.Columns("colNo").FillWeight = 6
        gridButir.Columns("colKompetensi").FillWeight = 18
        gridButir.Columns("colPertanyaan").FillWeight = 52
        gridButir.Columns("colSkor").FillWeight = 12
        gridButir.Columns("colPredikat").FillWeight = 12

        gridButir.Columns("colNo").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        gridButir.Columns("colSkor").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        gridButir.Columns("colPredikat").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

        GridHelper.StyleGrid(gridButir)
        GridHelper.AutoFitHeaderWidths(gridButir)
        GridHelper.AttachStatusPills(gridButir, "colPredikat")
    End Sub

    Private Sub FormDetailHasilEdomMatkulDosen_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If _pengampuan Is Nothing Then
            FormHelper.ShowWarning("Data mata kuliah tidak ditemukan.", "Peringatan")
            Close()
            Return
        End If

        ' Perbesar dialog secara proporsional sesuai layar
        Dim screenArea = Screen.FromControl(Me).WorkingArea
        Dim targetW = Math.Min(1440, Math.Max(1200, CInt(screenArea.Width * 0.90)))
        Dim targetH = Math.Min(880, Math.Max(720, CInt(screenArea.Height * 0.86)))
        Me.Size = New Size(targetW, targetH)
        Me.CenterToScreen()

        Text = "Detail Hasil EDOM - " & _pengampuan.MataKuliah & " (" & _pengampuan.Kelas & ")"
        lblTitle.Text = "Detail Hasil Evaluasi: " & _pengampuan.MataKuliah
        lblSubtitle.Text = "Kelas: " & _pengampuan.Kelas & "  •  Kode MK: " & _pengampuan.KodeMataKuliah & "  •  Dosen: " & _pengampuan.NamaDosen & "  •  Semester Aktif"

        If _pengampuan.IsDikonfirmasi Then
            lblDosenInfo.Text = "Status: Terkirim ke Dosen ✓"
            lblDosenInfo.ForeColor = Color.FromArgb(220, 252, 231)
        Else
            lblDosenInfo.Text = "Status: Menunggu Konfirmasi Admin"
            lblDosenInfo.ForeColor = Color.FromArgb(254, 218, 106)
        End If

        ' Statistik Ringkasan
        Dim persen As Double = If(_pengampuan.JumlahPeserta > 0, (_pengampuan.JumlahResponden / CDbl(_pengampuan.JumlahPeserta)) * 100.0, 0.0)
        lblStatVal1.Text = _pengampuan.JumlahResponden & " / " & _pengampuan.JumlahPeserta & " Mahasiswa (" & persen.ToString("0.#") & "%)"

        If _pengampuan.SkorRataRata > 0 Then
            Dim skor100 = HasilEdomDosenController.FormatSkor100(_pengampuan.SkorRataRata)
            lblStatVal2.Text = skor100 & " / 100 (" & _pengampuan.SkorRataRata.ToString("0.00") & " / 5.00)"
        Else
            lblStatVal2.Text = "- / 100"
        End If

        lblStatVal3.Text = If(String.IsNullOrEmpty(_pengampuan.Predikat), "Belum Ada Nilai", _pengampuan.Predikat)

        LoadDataGrid()
        LoadKomentarMahasiswa()
    End Sub

    Private Sub LoadDataGrid()
        Dim listButir = HasilEdomDosenController.GetDetailHasilButir(_pengampuan.PengampuanId)

        gridButir.Rows.Clear()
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

            gridButir.Rows.Add(
                b.NomorButir.ToString(),
                b.Kompetensi,
                b.Pertanyaan,
                If(b.SkorRataRata > 0, b.SkorRataRata.ToString("0.00"), "-"),
                predikat
            )
        Next

        GridHelper.EnableSorting(gridButir)
        gridButir.ClearSelection()
    End Sub

    Private Sub LoadKomentarMahasiswa()
        pnlKomentar.SuspendLayout()
        pnlKomentar.Controls.Clear()

        Dim daftar = HasilEdomDosenController.GetDaftarKomentarPengampuan(_pengampuan.PengampuanId)
        tabKomentar.Text = " Masukan & Ulasan Mahasiswa (" & daftar.Count & ") "

        If daftar.Count = 0 Then
            Dim lblEmpty As New Label With {
                .Text = "Belum ada saran atau ulasan tertulis dari mahasiswa untuk mata kuliah dan kelas ini.",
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

    Private Sub btnEkspor_Click(sender As Object, e As EventArgs) Handles btnEkspor.Click
        Using sfd As New SaveFileDialog()
            sfd.Filter = "CSV File (*.csv)|*.csv"
            Dim safeMk = _pengampuan.MataKuliah.Replace(" ", "_").Replace(".", "").Replace("/", "-")
            Dim safeKelas = _pengampuan.Kelas.Replace(" ", "_").Replace(".", "").Replace("/", "-")
            sfd.FileName = "Rekap_EDOM_" & safeMk & "_" & safeKelas & "_" & DateTime.Now.ToString("yyyyMMdd") & ".csv"
            If sfd.ShowDialog() = DialogResult.OK Then
                Dim hasil = HasilEdomDosenController.EksporCsvDosen(_pengampuan.DosenId, sfd.FileName, _pengampuan.PengampuanId)
                If hasil.Success Then
                    FormHelper.ShowInfo(hasil.Message, "Berhasil Ekspor")
                Else
                    FormHelper.ShowWarning(hasil.Message, "Gagal Ekspor")
                End If
            End If
        End Using
    End Sub

    Private Sub btnTutup_Click(sender As Object, e As EventArgs) Handles btnTutup.Click
        Close()
    End Sub

End Class
