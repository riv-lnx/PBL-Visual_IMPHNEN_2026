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
        Dim targetW = Math.Min(screenArea.Width - 24, Math.Min(1320, Math.Max(880, CInt(screenArea.Width * 0.88))))
        Dim targetH = Math.Min(screenArea.Height - 24, Math.Min(820, Math.Max(560, CInt(screenArea.Height * 0.86))))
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

        ApplyResponsiveLayout()

        Dim persen As Double = If(_pengampuan.JumlahPeserta > 0, (_pengampuan.JumlahResponden / CDbl(_pengampuan.JumlahPeserta)) * 100.0, 0.0)
        statResponden.Value = _pengampuan.JumlahResponden & " / " & _pengampuan.JumlahPeserta & " Mhs"
        statResponden.Subtitle = "Mahasiswa yang telah menyelesaikan evaluasi"

        If Not _pengampuan.IsDikonfirmasi Then
            statNilai.Value = "-"
            statNilai.Subtitle = "Menunggu publikasi Admin"
            statPredikat.Value = "Menunggu"
            statPredikat.Subtitle = "Hasil belum dipublikasi"
        ElseIf _pengampuan.HasFuzzy Then
            statNilai.Value = _pengampuan.NilaiFuzzy.Value.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)
            statNilai.Subtitle = "Nilai EDOM hasil defuzzifikasi"
            statPredikat.Value = If(String.IsNullOrEmpty(_pengampuan.Predikat), "Belum Ada Nilai", _pengampuan.Predikat)
            statPredikat.Subtitle = "Kategori Nilai EDOM"
        ElseIf _pengampuan.SkorRataRata > 0 Then
            statNilai.Value = _pengampuan.SkorRataRata.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)
            statNilai.Subtitle = "Nilai rata-rata EDOM"
            statPredikat.Value = If(String.IsNullOrEmpty(_pengampuan.Predikat), "Belum Ada Nilai", _pengampuan.Predikat)
            statPredikat.Subtitle = "Kategori Nilai EDOM"
        Else
            statNilai.Value = "-"
            statNilai.Subtitle = "Belum ada respon evaluasi"
            statPredikat.Value = "Belum Ada Nilai"
            statPredikat.Subtitle = "Kategori Nilai EDOM"
        End If

        ' Rincian per butir kuesioner dihapus dari tampilan dosen.
        pnlTabBar.Visible = False
        gridButir.Visible = False
        pnlKomentar.Dock = DockStyle.Fill
        LoadKomentarMahasiswa()
        SwitchTab(1)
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
        For i As Integer = pnlKomentar.Controls.Count - 1 To 0 Step -1
            Dim oldCtrl = pnlKomentar.Controls(i)
            pnlKomentar.Controls.RemoveAt(i)
            oldCtrl.Dispose()
        Next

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
            sfd.Filter = "Excel Workbook (*.xlsx)|*.xlsx|CSV File (*.csv)|*.csv"
            sfd.DefaultExt = "xlsx"
            Dim safeMk = SanitizeFileName(_pengampuan.MataKuliah)
            Dim safeKelas = SanitizeFileName(_pengampuan.Kelas)
            sfd.FileName = "Rekap_EDOM_" & safeMk & "_" & safeKelas & "_" & DateTime.Now.ToString("yyyyMMdd") & ".xlsx"
            If sfd.ShowDialog(Me) = DialogResult.OK Then
                Dim hasil = HasilEdomDosenController.EksporCsvDosen(_pengampuan.DosenId, sfd.FileName, _pengampuan.PengampuanId)
                If hasil.Success Then
                    FormHelper.ShowInfo(hasil.Message, "Berhasil Ekspor")
                Else
                    FormHelper.ShowWarning(hasil.Message, "Gagal Ekspor")
                End If
            End If
        End Using
    End Sub

    Private Shared Function SanitizeFileName(raw As String) As String
        Dim s As String = If(raw, "").Trim().Replace(" ", "_").Replace(".", "")
        For Each ch In System.IO.Path.GetInvalidFileNameChars()
            s = s.Replace(ch, "-"c)
        Next
        Return If(String.IsNullOrWhiteSpace(s), "EDOM", s)
    End Function

    Protected Overrides Sub OnResize(e As EventArgs)
        MyBase.OnResize(e)
        ApplyResponsiveLayout()
    End Sub

    Private Sub ApplyResponsiveLayout()
        If pnlHeader Is Nothing OrElse lblTitle Is Nothing Then Return
        FormHelper.LayoutModalHeader(pnlHeader, pnlAccent, lblTitle, lblSubtitle, btnClose, lblStatusBadge)
        FormHelper.SyncStatCardContainerHeight(tblStats)
        If pnlFooter IsNot Nothing AndAlso btnTutup IsNot Nothing Then
            Dim fH As Integer = Math.Max(RoundedHelper.Px(Me, 60), btnTutup.Height + RoundedHelper.Px(Me, 22))
            If pnlFooter.Height <> fH Then pnlFooter.Height = fH
            Dim padR As Integer = RoundedHelper.Px(Me, 20)
            Dim gap As Integer = RoundedHelper.Px(Me, 10)
            btnTutup.Location = New Point(pnlFooter.ClientSize.Width - btnTutup.Width - padR, (pnlFooter.ClientSize.Height - btnTutup.Height) \ 2)
            If btnEkspor IsNot Nothing Then
                btnEkspor.Location = New Point(btnTutup.Left - gap - btnEkspor.Width, (pnlFooter.ClientSize.Height - btnEkspor.Height) \ 2)
            End If
            If lblInfoGrid IsNot Nothing Then
                lblInfoGrid.Location = New Point(padR, (pnlFooter.ClientSize.Height - lblInfoGrid.Height) \ 2)
            End If
        End If
    End Sub

    Private Sub btnTutup_Click(sender As Object, e As EventArgs) Handles btnTutup.Click
        Close()
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Close()
    End Sub

End Class
