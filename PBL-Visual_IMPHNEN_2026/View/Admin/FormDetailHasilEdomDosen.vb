''' <summary>
''' Dialog rincian detail evaluasi dosen (EDOM) untuk seorang dosen tertentu pada sisi Admin.
''' Bergaya modal modern seragam dengan StatCard, tab pill modern, tabel 2 baris dengan
''' dot-pill status dan tombol aksi pill, serta konfirmasi pengiriman ke akun dosen.
''' </summary>
Public Class FormDetailHasilEdomDosen

    Private ReadOnly _dosen As RingkasanDosenHasilEdomModel

    Public Sub New(dosen As RingkasanDosenHasilEdomModel)
        InitializeComponent()
        _dosen = dosen
        RoundedHelper.ApplyRegion(pnlAccent, 2)
        FormHelper.SetupModernModal(Me, pnlHeader, lblTitle, lblDosenInfo)
        SetupGridColumns()
    End Sub

    Private Sub SetupGridColumns()
        gridPengampuan.Columns.Clear()
        gridPengampuan.Columns.Add("colMatkulKelas", "MATA KULIAH & KELAS")
        gridPengampuan.Columns.Add("colStatusIsi", "PENGISIAN")
        gridPengampuan.Columns.Add("colStatusKirim", "KONFIRMASI")
        gridPengampuan.Columns.Add("colPedagogik", "PEDAGOGIK")
        gridPengampuan.Columns.Add("colProfesional", "PROFESIONAL")
        gridPengampuan.Columns.Add("colKepribadian", "KEPRIBADIAN")
        gridPengampuan.Columns.Add("colSosial", "SOSIAL")
        gridPengampuan.Columns.Add("colNilaiEdom", "NILAI EDOM")
        gridPengampuan.Columns.Add("colAksi", "AKSI")

        gridPengampuan.Columns("colMatkulKelas").FillWeight = 24
        gridPengampuan.Columns("colStatusIsi").FillWeight = 13
        gridPengampuan.Columns("colStatusKirim").FillWeight = 13
        gridPengampuan.Columns("colPedagogik").FillWeight = 8
        gridPengampuan.Columns("colProfesional").FillWeight = 8
        gridPengampuan.Columns("colKepribadian").FillWeight = 8
        gridPengampuan.Columns("colSosial").FillWeight = 7
        gridPengampuan.Columns("colNilaiEdom").FillWeight = 8
        gridPengampuan.Columns("colAksi").FillWeight = 13

        For Each colName As String In {"colStatusIsi", "colStatusKirim", "colPedagogik", "colProfesional", "colKepribadian", "colSosial", "colNilaiEdom", "colAksi"}
            gridPengampuan.Columns(colName).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        Next

        gridPengampuan.Columns("colNilaiEdom").DefaultCellStyle.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        gridPengampuan.Columns("colNilaiEdom").DefaultCellStyle.ForeColor = AppTheme.Primary

        GridHelper.StyleModernAccountGrid(gridPengampuan)
        GridHelper.AttachTwoLineCell(gridPengampuan, "colMatkulKelas")
        GridHelper.AttachDotStatusPills(gridPengampuan, "colStatusIsi", "colStatusKirim")
        GridHelper.AttachPillActionButton(gridPengampuan, "colAksi")
    End Sub

    Private Sub FormDetailHasilEdomDosen_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If _dosen Is Nothing Then
            FormHelper.ShowWarning("Data dosen tidak ditemukan.", "Peringatan")
            Close()
            Return
        End If

        Dim screenArea = Screen.FromControl(Me).WorkingArea
        Dim targetW = Math.Min(1340, Math.Max(1080, CInt(screenArea.Width * 0.88)))
        Dim targetH = Math.Min(820, Math.Max(660, CInt(screenArea.Height * 0.85)))
        Me.Size = New Size(targetW, targetH)
        Me.CenterToScreen()

        Text = "Detail Hasil EDOM - " & _dosen.NamaDosen
        lblTitle.Text = "Detail Hasil Evaluasi: " & _dosen.NamaDosen
        lblDosenInfo.Text = "NIP: " & If(String.IsNullOrWhiteSpace(_dosen.Nip), "-", _dosen.Nip) & "  •  " & _dosen.JurusanProdiText

        statPengampuan.Value = _dosen.JumlahPengampuan & " Kelas"
        statResponden.Value = _dosen.TotalResponden.ToString("N0") & " Mhs"

        If _dosen.SkorRataRata > 0 Then
            Dim skor100 = HasilEdomAdminController.FormatSkor100(_dosen.SkorRataRata)
            statRataRata.Value = skor100 & " / 100"
            statRataRata.Subtitle = String.Format("Skala 5: {0:0.00} / 5.00 ({1})", _dosen.SkorRataRata, DashboardDosenController.TentukanPredikat(_dosen.SkorRataRata))
        Else
            statRataRata.Value = "- / 100"
            statRataRata.Subtitle = "Belum ada respon evaluasi"
        End If

        LoadDataGrid()
        LoadKomentarMahasiswa()
        SwitchTab(0)
    End Sub

    Private Sub SwitchTab(tabIndex As Integer)
        Dim showRekap As Boolean = (tabIndex = 0)
        gridPengampuan.Visible = showRekap
        pnlKomentar.Visible = Not showRekap

        btnTabRekap.BackColor = If(showRekap, AppTheme.Primary, Color.White)
        btnTabRekap.ForeColor = If(showRekap, Color.White, Color.FromArgb(71, 85, 105))
        btnTabRekap.BorderThickness = If(showRekap, 0, 1)

        btnTabKomentar.BackColor = If(Not showRekap, AppTheme.Primary, Color.White)
        btnTabKomentar.ForeColor = If(Not showRekap, Color.White, Color.FromArgb(71, 85, 105))
        btnTabKomentar.BorderThickness = If(Not showRekap, 0, 1)
    End Sub

    Private Sub btnTabRekap_Click(sender As Object, e As EventArgs) Handles btnTabRekap.Click
        SwitchTab(0)
    End Sub

    Private Sub btnTabKomentar_Click(sender As Object, e As EventArgs) Handles btnTabKomentar.Click
        SwitchTab(1)
    End Sub

    Private Sub LoadKomentarMahasiswa()
        pnlKomentar.SuspendLayout()
        pnlKomentar.Controls.Clear()

        Dim daftar = HasilEdomAdminController.GetDaftarKomentarDosen(_dosen.DosenId)
        btnTabKomentar.Text = String.Format("Masukan & Ulasan Mahasiswa ({0})", daftar.Count)

        If daftar.Count = 0 Then
            Dim lblEmpty As New Label With {
                .Text = "Belum ada saran atau ulasan tertulis dari mahasiswa untuk dosen ini pada semester aktif.",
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

    Private Sub LoadDataGrid()
        gridPengampuan.Rows.Clear()

        For Each p In _dosen.DaftarPengampuan
            Dim pedTeks = If(p.KompetensiPedagogik.HasValue AndAlso p.KompetensiPedagogik.Value > 0, HasilEdomAdminController.FormatSkor100(p.KompetensiPedagogik), "-")
            Dim profTeks = If(p.KompetensiProfesional.HasValue AndAlso p.KompetensiProfesional.Value > 0, HasilEdomAdminController.FormatSkor100(p.KompetensiProfesional), "-")
            Dim kepTeks = If(p.KompetensiKepribadian.HasValue AndAlso p.KompetensiKepribadian.Value > 0, HasilEdomAdminController.FormatSkor100(p.KompetensiKepribadian), "-")
            Dim sosTeks = If(p.KompetensiSosial.HasValue AndAlso p.KompetensiSosial.Value > 0, HasilEdomAdminController.FormatSkor100(p.KompetensiSosial), "-")
            Dim nilaiEdomTeks = If(p.SkorRataRata > 0, HasilEdomAdminController.FormatSkor100(p.SkorRataRata), "-")
            Dim btnText As String = If(p.IsDikonfirmasi, "Selesai ✓", "Kirim ›")

            Dim rowIdx = gridPengampuan.Rows.Add(
                p.MataKuliah & "|Kelas " & p.Kelas,
                p.StatusPengisianText,
                p.StatusKonfirmasiText,
                pedTeks,
                profTeks,
                kepTeks,
                sosTeks,
                nilaiEdomTeks,
                btnText
            )
            gridPengampuan.Rows(rowIdx).Tag = p
        Next

        gridPengampuan.ClearSelection()

        ' Perbarui status tombol Konfirmasi Semua
        Dim semuaTerkirim As Boolean = _dosen.DaftarPengampuan.Count > 0 AndAlso _dosen.DaftarPengampuan.All(Function(x) x.IsDikonfirmasi)
        If _dosen.DaftarPengampuan.Count = 0 Then
            btnKirimSemua.Enabled = False
            btnKirimSemua.Text = "Tidak Ada Pengampuan"
        ElseIf semuaTerkirim Then
            btnKirimSemua.Enabled = False
            btnKirimSemua.Text = "Semua Sudah Terkirim ✓"
        Else
            btnKirimSemua.Enabled = True
            btnKirimSemua.Text = "Konfirmasi & Kirim Semua"
        End If
    End Sub

    Private Sub gridPengampuan_CellMouseClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles gridPengampuan.CellMouseClick
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 OrElse e.Button <> MouseButtons.Left Then Return
        If gridPengampuan.Columns(e.ColumnIndex).Name <> "colAksi" Then Return

        Dim p = TryCast(gridPengampuan.Rows(e.RowIndex).Tag, HasilEdomDosenModel)
        If p Is Nothing Then Return

        If p.IsDikonfirmasi Then
            FormHelper.ShowInfo("Hasil EDOM untuk mata kuliah " & p.MataKuliah & " (" & p.Kelas & ") sudah dikonfirmasi dan dikirim ke dosen.", "Status Pengiriman")
            Return
        End If

        Dim tanya As String = "Kirim hasil evaluasi EDOM mata kuliah " & p.MataKuliah & " (" & p.Kelas & ") ke akun dosen " & _dosen.NamaDosen & "?"
        If FormHelper.Confirm(tanya, "Konfirmasi Pengiriman Hasil") Then
            Dim hasil = HasilEdomAdminController.KonfirmasiKirimKeDosen(p.PengampuanId)
            If hasil.Success Then
                p.IsDikonfirmasi = True
                _dosen.IsDikonfirmasi = _dosen.DaftarPengampuan.All(Function(x) x.IsDikonfirmasi)
                LoadDataGrid()
                FormHelper.ShowInfo(hasil.Message, "Pengiriman Berhasil")
            Else
                FormHelper.ShowWarning(hasil.Message, "Gagal Mengirim")
            End If
        End If
    End Sub

    Private Sub gridPengampuan_CellMouseMove(sender As Object, e As DataGridViewCellMouseEventArgs) Handles gridPengampuan.CellMouseMove
        If e.RowIndex >= 0 AndAlso e.ColumnIndex >= 0 AndAlso gridPengampuan.Columns(e.ColumnIndex).Name = "colAksi" Then
            gridPengampuan.Cursor = Cursors.Hand
        Else
            gridPengampuan.Cursor = Cursors.Default
        End If
    End Sub

    Private Sub btnKirimSemua_Click(sender As Object, e As EventArgs) Handles btnKirimSemua.Click
        If _dosen.DaftarPengampuan.Count = 0 Then
            FormHelper.ShowWarning("Tidak ada pengampuan untuk dikonfirmasi.", "Peringatan")
            Return
        End If

        Dim tanya As String = "Konfirmasi dan kirim seluruh hasil EDOM (" & _dosen.DaftarPengampuan.Count & " kelas) untuk dosen " & _dosen.NamaDosen & " ke akun dosen?"
        If FormHelper.Confirm(tanya, "Kirim Seluruh Hasil ke Dosen") Then
            Dim hasil = HasilEdomAdminController.KonfirmasiKirimSemuaDosen(_dosen.DosenId)
            If hasil.Success Then
                For Each p In _dosen.DaftarPengampuan
                    p.IsDikonfirmasi = True
                Next
                _dosen.IsDikonfirmasi = True
                LoadDataGrid()
                FormHelper.ShowInfo(hasil.Message, "Pengiriman Berhasil")
            Else
                FormHelper.ShowWarning(hasil.Message, "Gagal Mengirim")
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
