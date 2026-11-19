''' <summary>
''' Dialog rincian detail evaluasi dosen (EDOM) untuk seorang dosen tertentu pada sisi Admin.
''' Menampilkan mata kuliah dan kelas yang diampu, status pengisian mahasiswa,
''' status konfirmasi pengiriman ke dosen, nilai per kompetensi, nilai EDOM,
''' serta fungsi konfirmasi dan pengiriman hasil EDOM langsung ke akun dosen.
''' </summary>
Public Class FormDetailHasilEdomDosen

    Private ReadOnly _dosen As RingkasanDosenHasilEdomModel

    Public Sub New(dosen As RingkasanDosenHasilEdomModel)
        InitializeComponent()
        _dosen = dosen
        SetupGridColumns()
    End Sub

    Private Sub SetupGridColumns()
        gridPengampuan.Columns.Clear()
        gridPengampuan.Columns.Add("colNo", "No")
        gridPengampuan.Columns.Add("colMataKuliah", "Mata Kuliah")
        gridPengampuan.Columns.Add("colKelas", "Kelas")
        gridPengampuan.Columns.Add("colStatusIsi", "Status Pengisian")
        gridPengampuan.Columns.Add("colStatusKirim", "Status Konfirmasi")
        gridPengampuan.Columns.Add("colPedagogik", "Pedagogik")
        gridPengampuan.Columns.Add("colProfesional", "Profesional")
        gridPengampuan.Columns.Add("colKepribadian", "Kepribadian")
        gridPengampuan.Columns.Add("colSosial", "Sosial")
        gridPengampuan.Columns.Add("colNilaiEdom", "Nilai EDOM")

        ' Kolom Tombol Aksi per baris
        Dim colAksi As New DataGridViewButtonColumn With {
            .Name = "colAksi",
            .HeaderText = "Aksi",
            .Text = "Kirim ke Dosen",
            .UseColumnTextForButtonValue = False,
            .FlatStyle = FlatStyle.Flat
        }
        gridPengampuan.Columns.Add(colAksi)

        gridPengampuan.Columns("colNo").FillWeight = 4
        gridPengampuan.Columns("colMataKuliah").FillWeight = 24
        gridPengampuan.Columns("colKelas").FillWeight = 7
        gridPengampuan.Columns("colStatusIsi").FillWeight = 14
        gridPengampuan.Columns("colStatusKirim").FillWeight = 14
        gridPengampuan.Columns("colPedagogik").FillWeight = 8
        gridPengampuan.Columns("colProfesional").FillWeight = 8
        gridPengampuan.Columns("colKepribadian").FillWeight = 8
        gridPengampuan.Columns("colSosial").FillWeight = 8
        gridPengampuan.Columns("colNilaiEdom").FillWeight = 8
        gridPengampuan.Columns("colAksi").FillWeight = 11

        gridPengampuan.Columns("colNo").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        gridPengampuan.Columns("colKelas").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        gridPengampuan.Columns("colStatusIsi").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        gridPengampuan.Columns("colStatusKirim").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        gridPengampuan.Columns("colPedagogik").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        gridPengampuan.Columns("colProfesional").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        gridPengampuan.Columns("colKepribadian").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        gridPengampuan.Columns("colSosial").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        gridPengampuan.Columns("colNilaiEdom").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        gridPengampuan.Columns("colAksi").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

        GridHelper.StyleGrid(gridPengampuan)
        GridHelper.AutoFitHeaderWidths(gridPengampuan)
        GridHelper.AttachStatusPills(gridPengampuan, "colStatusIsi", "colStatusKirim")
        GridHelper.AttachActionButton(gridPengampuan, "colAksi", "Kirim ke Dosen")
    End Sub

    Private Sub FormDetailHasilEdomDosen_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If _dosen Is Nothing Then
            FormHelper.ShowWarning("Data dosen tidak ditemukan.", "Peringatan")
            Close()
            Return
        End If

        ' Perbesar ukuran window secara proporsional agar seluruh kolom tabel terlihat lapang & jelas tanpa terpotong
        Dim screenArea = Screen.FromControl(Me).WorkingArea
        Dim targetW = Math.Min(1540, Math.Max(1280, CInt(screenArea.Width * 0.92)))
        Dim targetH = Math.Min(920, Math.Max(740, CInt(screenArea.Height * 0.88)))
        Me.Size = New Size(targetW, targetH)
        Me.CenterToScreen()

        Text = "Detail Hasil EDOM - " & _dosen.NamaDosen
        lblTitle.Text = "Detail Hasil Evaluasi: " & _dosen.NamaDosen
        lblDosenInfo.Text = _dosen.NamaDosen & "  •  NIP: " & _dosen.Nip & "  •  " & _dosen.JurusanProdiText

        lblStatVal1.Text = _dosen.JumlahPengampuan & " Pengampuan"
        lblStatVal2.Text = _dosen.TotalResponden & " Mahasiswa"

        If _dosen.SkorRataRata > 0 Then
            Dim skor100 = HasilEdomAdminController.FormatSkor100(_dosen.SkorRataRata)
            lblStatVal3.Text = skor100 & " (" & _dosen.SkorRataRata.ToString("0.00") & " / 5.00)"
        Else
            lblStatVal3.Text = "- / 100"
        End If

        LoadDataGrid()
        LoadKomentarMahasiswa()
    End Sub

    Private Sub LoadKomentarMahasiswa()
        pnlKomentar.SuspendLayout()
        pnlKomentar.Controls.Clear()

        Dim daftar = HasilEdomAdminController.GetDaftarKomentarDosen(_dosen.DosenId)
        tabKomentar.Text = " Masukan & Ulasan Mahasiswa (" & daftar.Count & ") "

        If daftar.Count = 0 Then
            Dim lblEmpty As New Label With {
                .Text = "Belum ada saran atau ulasan tertulis dari mahasiswa untuk dosen ini pada semester aktif.",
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

    Private Sub LoadDataGrid()
        gridPengampuan.Rows.Clear()
        Dim no As Integer = 1

        For Each p In _dosen.DaftarPengampuan
            Dim pedTeks = If(p.KompetensiPedagogik.HasValue AndAlso p.KompetensiPedagogik.Value > 0, HasilEdomAdminController.FormatSkor100(p.KompetensiPedagogik), "-")
            Dim profTeks = If(p.KompetensiProfesional.HasValue AndAlso p.KompetensiProfesional.Value > 0, HasilEdomAdminController.FormatSkor100(p.KompetensiProfesional), "-")
            Dim kepTeks = If(p.KompetensiKepribadian.HasValue AndAlso p.KompetensiKepribadian.Value > 0, HasilEdomAdminController.FormatSkor100(p.KompetensiKepribadian), "-")
            Dim sosTeks = If(p.KompetensiSosial.HasValue AndAlso p.KompetensiSosial.Value > 0, HasilEdomAdminController.FormatSkor100(p.KompetensiSosial), "-")
            Dim nilaiEdomTeks = If(p.SkorRataRata > 0, HasilEdomAdminController.FormatSkor100(p.SkorRataRata), "-")

            Dim btnText As String = If(p.IsDikonfirmasi, "Sudah Terkirim ✓", "Kirim ke Dosen")

            Dim rowIdx = gridPengampuan.Rows.Add(
                no.ToString(),
                p.MataKuliah,
                p.Kelas,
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
            no += 1
        Next

        GridHelper.EnableSorting(gridPengampuan)
        gridPengampuan.ClearSelection()
    End Sub

    Private Sub gridPengampuan_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles gridPengampuan.CellContentClick
        If e.RowIndex < 0 Then Return

        If e.ColumnIndex = gridPengampuan.Columns("colAksi").Index Then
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

End Class