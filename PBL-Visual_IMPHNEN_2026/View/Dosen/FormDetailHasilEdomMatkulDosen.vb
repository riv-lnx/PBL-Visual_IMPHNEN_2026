Imports System.IO

''' <summary>
''' Dialog rincian detail evaluasi EDOM untuk satu mata kuliah/kelas tertentu pada sisi Dosen.
''' Bergaya modal modern seragam dengan StatCard, tab pill modern, tabel butir evaluasi yang rapi,
''' kartu masukan anonim mahasiswa, serta ekspor CSV khusus kelas terpilih.
''' </summary>
Public Class FormDetailHasilEdomMatkulDosen

    Private ReadOnly _pengampuan As HasilEdomDosenModel

    Public Sub New(pengampuan As HasilEdomDosenModel)
        InitializeComponent()
        _pengampuan = pengampuan
        RoundedHelper.ApplyRegion(pnlAccent, 2)
        RoundedHelper.ApplyRegion(lblStatusBadge, 10)
        FormHelper.SetupModernModal(Me, pnlHeader, lblTitle, lblSubtitle)
        SetupGridColumns()
    End Sub

    Private Sub SetupGridColumns()
        gridButir.Columns.Clear()
        gridButir.Columns.Add("colNo", "NO")
        gridButir.Columns.Add("colKompetensi", "KOMPETENSI")
        gridButir.Columns.Add("colPertanyaan", "INDIKATOR / PERNYATAAN EVALUASI")
        gridButir.Columns.Add("colSkor", "SKOR")
        gridButir.Columns.Add("colPredikat", "KATEGORI")

        gridButir.Columns("colNo").FillWeight = 6
        gridButir.Columns("colKompetensi").FillWeight = 18
        gridButir.Columns("colPertanyaan").FillWeight = 52
        gridButir.Columns("colSkor").FillWeight = 10
        gridButir.Columns("colPredikat").FillWeight = 14

        gridButir.Columns("colNo").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        gridButir.Columns("colSkor").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        gridButir.Columns("colPredikat").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

        gridButir.Columns("colSkor").DefaultCellStyle.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        gridButir.Columns("colSkor").DefaultCellStyle.ForeColor = AppTheme.Primary
        gridButir.Columns("colPertanyaan").DefaultCellStyle.Font = New Font("Segoe UI", 9.5F)
        gridButir.Columns("colPertanyaan").DefaultCellStyle.Padding = New Padding(10, 8, 10, 8)

        GridHelper.StyleModernAccountGrid(gridButir)
        gridButir.Columns("colPertanyaan").DefaultCellStyle.WrapMode = DataGridViewTriState.True
        gridButir.RowTemplate.Height = RoundedHelper.Px(gridButir, 50)
        gridButir.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCells
        GridHelper.AttachDotStatusPills(gridButir, "colPredikat")
    End Sub

    Private Sub FormDetailHasilEdomMatkulDosen_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If _pengampuan Is Nothing Then
            FormHelper.ShowWarning("Data mata kuliah tidak ditemukan.", "Peringatan")
            Close()
            Return
        End If

        Dim screenArea = Screen.FromControl(Me).WorkingArea
        Dim targetW = Math.Min(1320, Math.Max(1060, CInt(screenArea.Width * 0.88)))
        Dim targetH = Math.Min(820, Math.Max(660, CInt(screenArea.Height * 0.85)))
        Me.Size = New Size(targetW, targetH)
        Me.CenterToScreen()

        Text = "Detail Hasil EDOM - " & _pengampuan.MataKuliah & " (" & _pengampuan.Kelas & ")"
        lblTitle.Text = "Detail Hasil Evaluasi: " & _pengampuan.MataKuliah
        lblSubtitle.Text = "Kelas " & _pengampuan.Kelas & "  •  Kode MK: " & _pengampuan.KodeMataKuliah & "  •  " & _pengampuan.NamaDosen

        If _pengampuan.IsDikonfirmasi Then
            lblStatusBadge.Text = "● Terkirim ke Dosen"
            lblStatusBadge.BackColor = Color.FromArgb(220, 252, 231)
            lblStatusBadge.ForeColor = Color.FromArgb(21, 128, 61)
        Else
            lblStatusBadge.Text = "● Menunggu Konfirmasi Admin"
            lblStatusBadge.BackColor = Color.FromArgb(254, 243, 199)
            lblStatusBadge.ForeColor = Color.FromArgb(180, 83, 9)
        End If

        Dim persen As Double = If(_pengampuan.JumlahPeserta > 0, (_pengampuan.JumlahResponden / CDbl(_pengampuan.JumlahPeserta)) * 100.0, 0.0)
        statResponden.Value = _pengampuan.JumlahResponden & " / " & _pengampuan.JumlahPeserta & " Mhs"
        statResponden.Subtitle = String.Format("Tingkat partisipasi {0:0.#}%", persen)

        If Not _pengampuan.IsDikonfirmasi Then
            statNilai.Value = "-"
            statNilai.Subtitle = "Menunggu verifikasi Admin"
            statPredikat.Value = "Menunggu"
        ElseIf _pengampuan.HasFuzzy Then
            statNilai.Value = _pengampuan.NilaiFuzzy.Value.ToString("0.00") & "%"
            statNilai.Subtitle = String.Format("Ped: {0} ({1}) • Pro: {2} ({3})",
                HasilEdomDosenController.FormatSkor100(_pengampuan.SkorPedagogikTampil) & "%", _pengampuan.KategoriPedagogik,
                HasilEdomDosenController.FormatSkor100(_pengampuan.SkorProfesionalTampil) & "%", _pengampuan.KategoriProfesional)
            statPredikat.Value = If(String.IsNullOrEmpty(_pengampuan.Predikat), "Belum Ada Nilai", _pengampuan.Predikat)
            statPredikat.Subtitle = String.Format("Kep: {0} ({1}) • Sos: {2} ({3})",
                HasilEdomDosenController.FormatSkor100(_pengampuan.SkorKepribadianTampil) & "%", _pengampuan.KategoriKepribadian,
                HasilEdomDosenController.FormatSkor100(_pengampuan.SkorSosialTampil) & "%", _pengampuan.KategoriSosial)
        ElseIf _pengampuan.SkorRataRata > 0 Then
            Dim skor100 = HasilEdomDosenController.FormatSkor100(_pengampuan.SkorRataRata)
            statNilai.Value = skor100 & "%"
            statNilai.Subtitle = String.Format("Skala 5: {0:0.00} / 5.00", _pengampuan.SkorRataRata)
            statPredikat.Value = If(String.IsNullOrEmpty(_pengampuan.Predikat), "Belum Ada Nilai", _pengampuan.Predikat)
        Else
            statNilai.Value = "-"
            statNilai.Subtitle = "Belum ada respon evaluasi"
            statPredikat.Value = "Belum Ada Nilai"
        End If

        LoadDataGrid()
        LoadKomentarMahasiswa()
        SwitchTab(0)
    End Sub

    Private Sub SwitchTab(tabIndex As Integer)
        Dim showButir As Boolean = (tabIndex = 0)
        gridButir.Visible = showButir
        pnlKomentar.Visible = Not showButir

        btnTabButir.BackColor = If(showButir, AppTheme.Primary, Color.White)
        btnTabButir.ForeColor = If(showButir, Color.White, Color.FromArgb(71, 85, 105))
        btnTabButir.BorderThickness = If(showButir, 0, 1)

        btnTabKomentar.BackColor = If(Not showButir, AppTheme.Primary, Color.White)
        btnTabKomentar.ForeColor = If(Not showButir, Color.White, Color.FromArgb(71, 85, 105))
        btnTabKomentar.BorderThickness = If(Not showButir, 0, 1)
    End Sub

    Private Sub btnTabButir_Click(sender As Object, e As EventArgs) Handles btnTabButir.Click
        SwitchTab(0)
    End Sub

    Private Sub btnTabKomentar_Click(sender As Object, e As EventArgs) Handles btnTabKomentar.Click
        SwitchTab(1)
    End Sub

    Private Sub LoadDataGrid()
        Dim listButir = HasilEdomDosenController.GetDetailHasilButir(_pengampuan.PengampuanId)

        gridButir.Rows.Clear()
        For Each b In listButir
            If Not _pengampuan.IsDikonfirmasi Then
                gridButir.Rows.Add(
                    b.NomorButir.ToString(),
                    b.Kompetensi.Replace("Kompetensi ", "").Trim(),
                    b.Pertanyaan,
                    "-",
                    "Menunggu"
                )
                Continue For
            End If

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
                b.Kompetensi.Replace("Kompetensi ", "").Trim(),
                b.Pertanyaan,
                If(b.SkorRataRata > 0, b.SkorRataRata.ToString("0.00"), "-"),
                predikat
            )
        Next

        gridButir.ClearSelection()
    End Sub

    Private Sub LoadKomentarMahasiswa()
        pnlKomentar.SuspendLayout()
        pnlKomentar.Controls.Clear()

        If Not _pengampuan.IsDikonfirmasi Then
            btnTabKomentar.Text = "Masukan & Ulasan Mahasiswa (0)"
            Dim lblWait As New Label With {
                .Text = "Masukan & ulasan mahasiswa akan ditampilkan setelah Admin memverifikasi & mengirim hasil evaluasi kelas ini.",
                .Dock = DockStyle.Fill,
                .TextAlign = ContentAlignment.MiddleCenter,
                .Font = New Font("Segoe UI", 10.0F, FontStyle.Italic),
                .ForeColor = Color.FromArgb(148, 163, 184)
            }
            pnlKomentar.Controls.Add(lblWait)
            pnlKomentar.ResumeLayout()
            Return
        End If

        Dim daftar = HasilEdomDosenController.GetDaftarKomentarPengampuan(_pengampuan.PengampuanId)
        btnTabKomentar.Text = String.Format("Masukan & Ulasan Mahasiswa ({0})", daftar.Count)

        If daftar.Count = 0 Then
            Dim lblEmpty As New Label With {
                .Text = "Belum ada saran atau ulasan tertulis dari mahasiswa untuk mata kuliah dan kelas ini.",
                .Dock = DockStyle.Fill,
                .TextAlign = ContentAlignment.MiddleCenter,
                .Font = New Font("Segoe UI", 10.0F, FontStyle.Italic),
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
        If Not _pengampuan.IsDikonfirmasi Then
            FormHelper.ShowWarning("Hasil evaluasi kelas ini belum diverifikasi & dikirim oleh Admin sehingga belum dapat diekspor.", "Menunggu Verifikasi Admin")
            Return
        End If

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

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Close()
    End Sub

End Class
