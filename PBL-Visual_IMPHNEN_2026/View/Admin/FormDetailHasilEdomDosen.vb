''' <summary>
''' Dialog rincian detail evaluasi dosen (EDOM) untuk seorang dosen tertentu pada sisi Admin.
''' Bergaya modal modern seragam dengan StatCard, tab pill modern, tabel 2 baris dengan
''' dot-pill status dan tombol aksi pill, serta konfirmasi pengiriman ke akun dosen.
''' </summary>
Public Class FormDetailHasilEdomDosen

    Private _dosen As RingkasanDosenHasilEdomModel
    Private _isProcessing As Boolean = False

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
        gridPengampuan.Columns.Add("colGrafik", "GRAFIK FUZZY")
        gridPengampuan.Columns.Add("colAksi", "AKSI")

        gridPengampuan.Columns("colMatkulKelas").FillWeight = 19
        gridPengampuan.Columns("colStatusIsi").FillWeight = 11
        gridPengampuan.Columns("colStatusKirim").FillWeight = 11
        gridPengampuan.Columns("colPedagogik").FillWeight = 8
        gridPengampuan.Columns("colProfesional").FillWeight = 8
        gridPengampuan.Columns("colKepribadian").FillWeight = 8
        gridPengampuan.Columns("colSosial").FillWeight = 8
        gridPengampuan.Columns("colNilaiEdom").FillWeight = 9
        gridPengampuan.Columns("colGrafik").FillWeight = 9
        gridPengampuan.Columns("colAksi").FillWeight = 11

        For Each colName As String In {"colStatusIsi", "colStatusKirim", "colGrafik", "colAksi"}
            gridPengampuan.Columns(colName).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        Next

        GridHelper.StyleModernAccountGrid(gridPengampuan)
        GridHelper.AttachTwoLineCell(gridPengampuan, "colMatkulKelas", "colPedagogik", "colProfesional", "colKepribadian", "colSosial", "colNilaiEdom")
        GridHelper.AttachDotStatusPills(gridPengampuan, "colStatusIsi", "colStatusKirim")
        GridHelper.AttachGrafikButton(gridPengampuan, "colGrafik")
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

        UpdateSummaryCards()
        LoadDataGrid()
        LoadKomentarMahasiswa()
        SwitchTab(0)
    End Sub

    Private Sub UpdateSummaryCards()
        statPengampuan.Value = _dosen.JumlahPengampuan & " Kelas"
        statResponden.Value = _dosen.TotalResponden.ToString("N0") & " Mhs"

        If _dosen.HasFuzzy Then
            statRataRata.Caption = "HASIL FUZZY EDOM"
            statRataRata.Value = _dosen.NilaiFuzzyRataRata.ToString("0.00") & "%"
            statRataRata.Subtitle = String.Format("Kategori Fuzzy: {0}  •  Rata-rata: {1:0.00}/5.00", _dosen.KategoriFuzzy, _dosen.SkorRataRata)
        ElseIf _dosen.SkorRataRata > 0 Then
            statRataRata.Caption = "RATA-RATA NILAI EDOM"
            Dim skor100 = HasilEdomAdminController.FormatSkor100(_dosen.SkorRataRata)
            statRataRata.Value = skor100 & "%"
            statRataRata.Subtitle = String.Format("Skala 5: {0:0.00} / 5.00 ({1}) • Klik Kirim untuk proses Fuzzy", _dosen.SkorRataRata, HasilEdomAdminController.TentukanPredikat(_dosen.SkorRataRata))
        Else
            statRataRata.Caption = "HASIL FUZZY EDOM"
            statRataRata.Value = "-"
            statRataRata.Subtitle = "Belum ada respon evaluasi"
        End If
    End Sub

    Private Sub ReloadDosenFromDb()
        Dim fresh = HasilEdomAdminController.GetDetailHasilDosen(_dosen.DosenId, -1)
        If fresh IsNot Nothing Then
            _dosen = fresh
        End If
        UpdateSummaryCards()
        LoadDataGrid()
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
            Dim pedTeks = FormatPersenKategori(p.SkorPedagogikTampil, p.KategoriPedagogik)
            Dim profTeks = FormatPersenKategori(p.SkorProfesionalTampil, p.KategoriProfesional)
            Dim kepTeks = FormatPersenKategori(p.SkorKepribadianTampil, p.KategoriKepribadian)
            Dim sosTeks = FormatPersenKategori(p.SkorSosialTampil, p.KategoriSosial)
            Dim nilaiEdomTeks = FormatPersenKategori(p.NilaiEdomTampil, p.Predikat)
            Dim grafikTeks As String = If(p.JumlahResponden > 0, "Grafik", "-")
            Dim btnText As String = If(p.IsDikonfirmasi AndAlso (p.HasFuzzy OrElse p.JumlahResponden = 0), "Terkirim ✓", If(p.IsDikonfirmasi, "Proses Fuzzy ›", "Verifikasi ›"))

            Dim rowIdx = gridPengampuan.Rows.Add(
                p.MataKuliah & "|Kelas " & p.Kelas,
                p.StatusPengisianText,
                p.StatusKonfirmasiText,
                pedTeks,
                profTeks,
                kepTeks,
                sosTeks,
                nilaiEdomTeks,
                grafikTeks,
                btnText
            )
            gridPengampuan.Rows(rowIdx).Tag = p
        Next

        gridPengampuan.ClearSelection()

        ' Perbarui status tombol Verifikasi & Kirim Semua
        Dim perluProses As Boolean = _dosen.DaftarPengampuan.Any(Function(x) (Not x.IsDikonfirmasi) OrElse (x.JumlahResponden > 0 AndAlso Not x.HasFuzzy))
        If _dosen.DaftarPengampuan.Count = 0 Then
            btnKirimSemua.Enabled = False
            btnKirimSemua.Text = "Tidak Ada Pengampuan"
        ElseIf Not perluProses Then
            btnKirimSemua.Enabled = True
            btnKirimSemua.Text = "Hitung Ulang & Kirim"
        Else
            btnKirimSemua.Enabled = True
            btnKirimSemua.Text = "Verifikasi & Kirim Semua"
        End If
    End Sub

    Private Shared Function FormatPersenKategori(val As Double?, kategori As String) As String
        If Not val.HasValue OrElse val.Value <= 0 Then Return "-|-"
        Dim s100 As Double = HasilEdomAdminController.KonversiSkor100(val)
        Dim kat As String = If(String.IsNullOrWhiteSpace(kategori) OrElse kategori = "-", FuzzyEngine.KategoriDariSkor100(s100), kategori)
        Return s100.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture) & "%|" & kat
    End Function

    Private Async Sub gridPengampuan_CellMouseClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles gridPengampuan.CellMouseClick
        If _isProcessing Then Return
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 OrElse e.Button <> MouseButtons.Left Then Return

        Dim colName As String = gridPengampuan.Columns(e.ColumnIndex).Name
        Dim p = TryCast(gridPengampuan.Rows(e.RowIndex).Tag, HasilEdomDosenModel)
        If p Is Nothing Then Return

        If colName = "colGrafik" Then
            If p.JumlahResponden <= 0 Then
                FormHelper.ShowInfo("Belum ada mahasiswa yang mengisi EDOM untuk kelas " & p.MataKuliah & " (" & p.Kelas & ").", "Grafik Fuzzy")
                Return
            End If
            Using dlg As New FormGrafikFuzzy(p, isDosenMode:=False)
                dlg.ShowDialog(Me)
            End Using
            Return
        End If

        If colName <> "colAksi" Then Return

        Dim tanya As String
        If p.IsDikonfirmasi AndAlso p.HasFuzzy Then
            tanya = "Hasil Fuzzy EDOM untuk " & p.MataKuliah & " (" & p.Kelas & ") sudah terkirim." & vbCrLf &
                    "Apakah Anda ingin menghitung ulang Fuzzy Logic Python dan memperbarui hasilnya?"
        Else
            tanya = "Hitung Fuzzy Logic Python dan kirim hasil evaluasi mata kuliah " & p.MataKuliah & " (" & p.Kelas & ") ke akun dosen " & _dosen.NamaDosen & "?"
        End If

        If Not FormHelper.Confirm(tanya, "Proses Fuzzy & Kirim Hasil") Then Return

        _isProcessing = True
        btnKirimSemua.Enabled = False
        btnTutup.Enabled = False
        Cursor = Cursors.WaitCursor

        Try
            Dim hasil = Await HasilEdomAdminController.KonfirmasiKirimKeDosenAsync(p.PengampuanId)
            If IsDisposed Then Return
            If hasil.Success Then
                ReloadDosenFromDb()
                FormHelper.ShowInfo(hasil.Message, "Pengiriman Berhasil")
            Else
                FormHelper.ShowWarning(hasil.Message, "Gagal Mengirim")
            End If
        Catch ex As Exception
            If Not IsDisposed Then
                FormHelper.ShowError("Terjadi kesalahan saat memproses Fuzzy & mengirim hasil: " & ex.Message, "Kesalahan")
            End If
        Finally
            _isProcessing = False
            If Not IsDisposed Then
                Cursor = Cursors.Default
                btnTutup.Enabled = True
                LoadDataGrid()
            End If
        End Try
    End Sub

    Private Sub gridPengampuan_CellMouseMove(sender As Object, e As DataGridViewCellMouseEventArgs) Handles gridPengampuan.CellMouseMove
        If e.RowIndex >= 0 AndAlso e.ColumnIndex >= 0 Then
            Dim colName As String = gridPengampuan.Columns(e.ColumnIndex).Name
            If colName = "colAksi" OrElse colName = "colGrafik" Then
                gridPengampuan.Cursor = Cursors.Hand
                Return
            End If
        End If
        gridPengampuan.Cursor = Cursors.Default
    End Sub

    Private Async Sub btnKirimSemua_Click(sender As Object, e As EventArgs) Handles btnKirimSemua.Click
        If _isProcessing Then Return
        If _dosen.DaftarPengampuan.Count = 0 Then
            FormHelper.ShowWarning("Tidak ada pengampuan untuk dikonfirmasi.", "Peringatan")
            Return
        End If

        Dim tanya As String = "Proses perhitungan Fuzzy Logic Python dan kirim seluruh hasil EDOM (" & _dosen.DaftarPengampuan.Count & " kelas) untuk dosen " & _dosen.NamaDosen & " ke akun dosen?"
        If Not FormHelper.Confirm(tanya, "Proses Fuzzy & Kirim Semua") Then Return

        _isProcessing = True
        btnKirimSemua.Enabled = False
        btnKirimSemua.Text = "Memproses Fuzzy..."
        btnTutup.Enabled = False
        Cursor = Cursors.WaitCursor

        Try
            Dim hasil = Await HasilEdomAdminController.KonfirmasiKirimSemuaDosenAsync(_dosen.DosenId, -1)
            If IsDisposed Then Return
            If hasil.Success Then
                ReloadDosenFromDb()
                FormHelper.ShowInfo(hasil.Message, "Pengiriman Berhasil")
            Else
                FormHelper.ShowWarning(hasil.Message, "Gagal Mengirim")
            End If
        Catch ex As Exception
            If Not IsDisposed Then
                FormHelper.ShowError("Terjadi kesalahan saat memproses Fuzzy & mengirim seluruh hasil: " & ex.Message, "Kesalahan")
            End If
        Finally
            _isProcessing = False
            If Not IsDisposed Then
                Cursor = Cursors.Default
                btnTutup.Enabled = True
                LoadDataGrid()
            End If
        End Try
    End Sub

    Private Sub btnTutup_Click(sender As Object, e As EventArgs) Handles btnTutup.Click
        Close()
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Close()
    End Sub

End Class
