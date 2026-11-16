''' <summary>
''' Dialog rincian detail evaluasi dosen (EDOM) untuk seorang dosen tertentu.
''' Menampilkan seluruh mata kuliah dan kelas yang diampu, jumlah responden,
''' breakdown penilaian per kompetensi (Pedagogik, Profesional, Kepribadian, Sosial),
''' serta skor akhir dan predikat evaluasi.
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
        gridPengampuan.Columns.Add("colKode", "Kode MK")
        gridPengampuan.Columns.Add("colMataKuliah", "Mata Kuliah")
        gridPengampuan.Columns.Add("colKelas", "Kelas")
        gridPengampuan.Columns.Add("colResponden", "Responden")
        gridPengampuan.Columns.Add("colPedagogik", "Pedagogik")
        gridPengampuan.Columns.Add("colProfesional", "Profesional")
        gridPengampuan.Columns.Add("colKepribadian", "Kepribadian")
        gridPengampuan.Columns.Add("colSosial", "Sosial")
        gridPengampuan.Columns.Add("colSkor", "Skor Akhir")
        gridPengampuan.Columns.Add("colPredikat", "Predikat")

        gridPengampuan.Columns("colNo").FillWeight = 5
        gridPengampuan.Columns("colKode").FillWeight = 10
        gridPengampuan.Columns("colMataKuliah").FillWeight = 22
        gridPengampuan.Columns("colKelas").FillWeight = 9
        gridPengampuan.Columns("colResponden").FillWeight = 10
        gridPengampuan.Columns("colPedagogik").FillWeight = 9
        gridPengampuan.Columns("colProfesional").FillWeight = 9
        gridPengampuan.Columns("colKepribadian").FillWeight = 9
        gridPengampuan.Columns("colSosial").FillWeight = 9
        gridPengampuan.Columns("colSkor").FillWeight = 10
        gridPengampuan.Columns("colPredikat").FillWeight = 12

        GridHelper.StyleGrid(gridPengampuan)
        GridHelper.AttachStatusPills(gridPengampuan, "colPredikat")
    End Sub

    Private Sub FormDetailHasilEdomDosen_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If _dosen Is Nothing Then
            FormHelper.ShowWarning("Data dosen tidak ditemukan.", "Peringatan")
            Close()
            Return
        End If

        Text = "Detail Hasil EDOM - " & _dosen.NamaDosen
        lblTitle.Text = "Detail Hasil Evaluasi: " & _dosen.NamaDosen
        lblDosenInfo.Text = _dosen.NamaDosen & "  •  NIP: " & _dosen.Nip & "  •  " & _dosen.JurusanProdiText

        lblStatVal1.Text = _dosen.JumlahPengampuan & " Pengampuan"
        lblStatVal2.Text = _dosen.TotalResponden & " Mahasiswa"
        lblStatVal3.Text = _dosen.SkorText
        lblStatVal4.Text = _dosen.Predikat

        Select Case _dosen.Predikat
            Case "Sangat Baik"
                lblStatVal4.ForeColor = Color.FromArgb(21, 128, 61)
            Case "Baik"
                lblStatVal4.ForeColor = Color.FromArgb(0, 70, 132)
            Case "Cukup"
                lblStatVal4.ForeColor = Color.FromArgb(180, 83, 9)
            Case Else
                lblStatVal4.ForeColor = Color.FromArgb(100, 116, 139)
        End Select

        LoadKompetensiBars()
        LoadDataGrid()
        LoadKomentarMahasiswa()
    End Sub

    Private Sub LoadKompetensiBars()
        If _dosen.DaftarPengampuan.Count = 0 Then Return

        Dim pedList = _dosen.DaftarPengampuan.Where(Function(p) p.KompetensiPedagogik.HasValue AndAlso p.KompetensiPedagogik.Value > 0).Select(Function(p) p.KompetensiPedagogik.Value).ToList()
        Dim profList = _dosen.DaftarPengampuan.Where(Function(p) p.KompetensiProfesional.HasValue AndAlso p.KompetensiProfesional.Value > 0).Select(Function(p) p.KompetensiProfesional.Value).ToList()
        Dim kepList = _dosen.DaftarPengampuan.Where(Function(p) p.KompetensiKepribadian.HasValue AndAlso p.KompetensiKepribadian.Value > 0).Select(Function(p) p.KompetensiKepribadian.Value).ToList()
        Dim sosList = _dosen.DaftarPengampuan.Where(Function(p) p.KompetensiSosial.HasValue AndAlso p.KompetensiSosial.Value > 0).Select(Function(p) p.KompetensiSosial.Value).ToList()

        barPedagogik.Score = If(pedList.Count > 0, Math.Round(pedList.Average(), 2), 0.0)
        barProfesional.Score = If(profList.Count > 0, Math.Round(profList.Average(), 2), 0.0)
        barKepribadian.Score = If(kepList.Count > 0, Math.Round(kepList.Average(), 2), 0.0)
        barSosial.Score = If(sosList.Count > 0, Math.Round(sosList.Average(), 2), 0.0)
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
            ' Tumpuk dari atas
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
            Dim skorTeks = If(p.SkorRataRata > 0, p.SkorRataRata.ToString("0.00") & " / 5.00", "-")
            Dim pedTeks = If(p.KompetensiPedagogik.HasValue AndAlso p.KompetensiPedagogik.Value > 0, p.KompetensiPedagogik.Value.ToString("0.00"), "-")
            Dim profTeks = If(p.KompetensiProfesional.HasValue AndAlso p.KompetensiProfesional.Value > 0, p.KompetensiProfesional.Value.ToString("0.00"), "-")
            Dim kepTeks = If(p.KompetensiKepribadian.HasValue AndAlso p.KompetensiKepribadian.Value > 0, p.KompetensiKepribadian.Value.ToString("0.00"), "-")
            Dim sosTeks = If(p.KompetensiSosial.HasValue AndAlso p.KompetensiSosial.Value > 0, p.KompetensiSosial.Value.ToString("0.00"), "-")

            Dim rowIdx = gridPengampuan.Rows.Add(
                no.ToString(),
                If(String.IsNullOrEmpty(p.KodeMataKuliah), "-", p.KodeMataKuliah),
                p.MataKuliah,
                p.Kelas,
                p.JumlahResponden & " mhs",
                pedTeks,
                profTeks,
                kepTeks,
                sosTeks,
                skorTeks,
                p.Predikat
            )
            gridPengampuan.Rows(rowIdx).Tag = p
            no += 1
        Next

        GridHelper.EnableSorting(gridPengampuan)
        gridPengampuan.ClearSelection()
    End Sub

    Private Sub btnEkspor_Click(sender As Object, e As EventArgs) Handles btnEkspor.Click
        Using sfd As New SaveFileDialog()
            sfd.Filter = "CSV File (*.csv)|*.csv"
            Dim safeNama = _dosen.NamaDosen.Replace(" ", "_").Replace(".", "").Replace(",", "")
            sfd.FileName = "Detail_EDOM_" & safeNama & "_" & DateTime.Now.ToString("yyyyMMdd") & ".csv"
            If sfd.ShowDialog() = DialogResult.OK Then
                Dim hasil = HasilEdomAdminController.EksporDetailDosenCsv(_dosen, sfd.FileName)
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
