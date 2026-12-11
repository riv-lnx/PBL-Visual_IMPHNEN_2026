''' <summary>
''' Dialog rincian detail evaluasi dosen (EDOM) untuk seorang dosen tertentu pada sisi Admin.
''' Bergaya modal modern seragam dengan StatCard, tab pill modern, tabel 2 baris dengan
''' dot-pill status dan hasil fuzzy terpisah untuk setiap pengampuan.
''' </summary>
Public Class FormDetailHasilEdomDosen

    Private _dosen As RingkasanDosenHasilEdomModel

    Public Sub New(dosen As RingkasanDosenHasilEdomModel)
        InitializeComponent()
        _dosen = dosen
        btnKirimSemua.Visible = False
        lblInfoGrid.Text = "Nilai Fuzzy dihitung dan ditampilkan per pengampuan."
        RoundedHelper.ApplyRegion(pnlAccent, 2)
        FormHelper.SetupModernModal(Me, pnlHeader, lblTitle, lblDosenInfo)
        SetupGridColumns()
    End Sub

    Private ReadOnly _colMinWidths As New Dictionary(Of String, Integer) From {
        {"colMatkulKelas", 145},
        {"colStatusIsi", 118},
        {"colStatusKirim", 112},
        {"colPedagogik", 68},
        {"colProfesional", 68},
        {"colKepribadian", 68},
        {"colSosial", 62},
        {"colNilaiRataRata", 72},
        {"colNilaiEdom", 78},
        {"colGrafik", 78}
    }

    Private Sub SetupGridColumns()
        gridPengampuan.Columns.Clear()
        gridPengampuan.Columns.Add("colMatkulKelas", "MATA KULIAH & KELAS")
        gridPengampuan.Columns.Add("colStatusIsi", "PENGISIAN")
        gridPengampuan.Columns.Add("colStatusKirim", "PUBLIKASI")
        gridPengampuan.Columns.Add("colPedagogik", "PEDAGOGIK")
        gridPengampuan.Columns.Add("colProfesional", "PROFESIONAL")
        gridPengampuan.Columns.Add("colKepribadian", "KEPRIBADIAN")
        gridPengampuan.Columns.Add("colSosial", "SOSIAL")
        gridPengampuan.Columns.Add("colNilaiRataRata", "RATA-RATA")
        gridPengampuan.Columns.Add("colNilaiEdom", "NILAI EDOM")
        gridPengampuan.Columns.Add("colGrafik", "GRAFIK")

        gridPengampuan.Columns("colMatkulKelas").FillWeight = 19
        gridPengampuan.Columns("colStatusIsi").FillWeight = 13
        gridPengampuan.Columns("colStatusKirim").FillWeight = 12
        gridPengampuan.Columns("colPedagogik").FillWeight = 7.5F
        gridPengampuan.Columns("colProfesional").FillWeight = 7.5F
        gridPengampuan.Columns("colKepribadian").FillWeight = 7.5F
        gridPengampuan.Columns("colSosial").FillWeight = 7
        gridPengampuan.Columns("colNilaiRataRata").FillWeight = 8
        gridPengampuan.Columns("colNilaiEdom").FillWeight = 9.5F
        gridPengampuan.Columns("colGrafik").FillWeight = 9

        For Each colName As String In {"colStatusIsi", "colStatusKirim", "colNilaiRataRata", "colGrafik"}
            gridPengampuan.Columns(colName).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            gridPengampuan.Columns(colName).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
        Next

        GridHelper.StyleModernAccountGrid(gridPengampuan)
        GridHelper.AttachTwoLineCell(gridPengampuan, "colMatkulKelas", "colPedagogik", "colProfesional", "colKepribadian", "colSosial", "colNilaiEdom", "colNilaiRataRata")
        GridHelper.AttachDotStatusPills(gridPengampuan, "colStatusIsi", "colStatusKirim")
        GridHelper.AttachGrafikButton(gridPengampuan, "colGrafik")
        GridHelper.FitColumnsWithoutHorizontalScroll(gridPengampuan, _colMinWidths)
    End Sub

    Private Sub FormDetailHasilEdomDosen_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If _dosen Is Nothing Then
            FormHelper.ShowWarning("Data dosen tidak ditemukan.", "Peringatan")
            Close()
            Return
        End If

        Dim screenArea = Screen.FromControl(Me).WorkingArea
        Dim targetW = Math.Min(screenArea.Width - 24, Math.Min(1340, Math.Max(900, CInt(screenArea.Width * 0.90))))
        Dim targetH = Math.Min(screenArea.Height - 24, Math.Min(820, Math.Max(560, CInt(screenArea.Height * 0.88))))
        Me.Size = New Size(targetW, targetH)
        Me.CenterToScreen()

        Text = "Detail Hasil EDOM - " & _dosen.NamaDosen
        lblTitle.Text = "Detail Hasil Evaluasi: " & _dosen.NamaDosen
        lblDosenInfo.Text = "NIP: " & If(String.IsNullOrWhiteSpace(_dosen.Nip), "-", _dosen.Nip) & "  •  " & _dosen.JurusanProdiText

        ApplyResponsiveLayout()
        UpdateSummaryCards()
        LoadDataGrid()
        LoadKomentarMahasiswa()
        SwitchTab(0)
    End Sub

    Protected Overrides Sub OnResize(e As EventArgs)
        MyBase.OnResize(e)
        ApplyResponsiveLayout()
    End Sub

    Private Sub ApplyResponsiveLayout()
        If pnlHeader Is Nothing OrElse lblTitle Is Nothing Then Return
        FormHelper.LayoutModalHeader(pnlHeader, pnlAccent, lblTitle, lblDosenInfo, btnClose)
        FormHelper.SyncStatCardContainerHeight(tblStats)
        If pnlTabBar IsNot Nothing AndAlso btnTabRekap IsNot Nothing AndAlso btnTabKomentar IsNot Nothing Then
            Dim tabH As Integer = Math.Max(RoundedHelper.Px(Me, 34), btnTabRekap.Font.Height + RoundedHelper.Px(Me, 16))
            btnTabRekap.Size = New Size(TextRenderer.MeasureText(btnTabRekap.Text, btnTabRekap.Font).Width + RoundedHelper.Px(Me, 48), tabH)
            btnTabKomentar.Size = New Size(TextRenderer.MeasureText(btnTabKomentar.Text, btnTabKomentar.Font).Width + RoundedHelper.Px(Me, 48), tabH)
            pnlTabBar.Height = tabH + pnlTabBar.Padding.Vertical + RoundedHelper.Px(Me, 2)
        End If
        If pnlFooter IsNot Nothing AndAlso btnTutup IsNot Nothing Then
            Dim fH As Integer = Math.Max(RoundedHelper.Px(Me, 60), btnTutup.Height + RoundedHelper.Px(Me, 22))
            If pnlFooter.Height <> fH Then pnlFooter.Height = fH
            btnTutup.Location = New Point(pnlFooter.ClientSize.Width - btnTutup.Width - RoundedHelper.Px(Me, 20), (pnlFooter.ClientSize.Height - btnTutup.Height) \ 2)
            If lblInfoGrid IsNot Nothing Then
                lblInfoGrid.Location = New Point(RoundedHelper.Px(Me, 20), (pnlFooter.ClientSize.Height - lblInfoGrid.Height) \ 2)
            End If
        End If
        GridHelper.FitColumnsWithoutHorizontalScroll(gridPengampuan, _colMinWidths)
    End Sub

    Private Sub UpdateSummaryCards()
        statPengampuan.Value = _dosen.JumlahPengampuan & " Kelas"
        statResponden.Value = _dosen.TotalResponden.ToString("N0") & " Mhs"

        statRataRata.Caption = "HASIL FUZZY"
        statRataRata.Value = "Per kelas"
        statRataRata.Subtitle = "Nilai tersedia pada tiap pengampuan"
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
            Dim pedTeks = FormatNilaiKategori(p.SkorPedagogikTampil, p.KategoriPedagogik)
            Dim profTeks = FormatNilaiKategori(p.SkorProfesionalTampil, p.KategoriProfesional)
            Dim kepTeks = FormatNilaiKategori(p.SkorKepribadianTampil, p.KategoriKepribadian)
            Dim sosTeks = FormatNilaiKategori(p.SkorSosialTampil, p.KategoriSosial)
            Dim nilaiRataRataTeks = FormatNilai(p.NilaiRataRata)
            Dim nilaiEdomTeks = FormatNilaiKategori(p.NilaiEdomTampil, p.Predikat)
            Dim grafikTeks As String = If(p.JumlahResponden > 0, "Grafik", "-")

            Dim rowIdx = gridPengampuan.Rows.Add(
                p.MataKuliah & "|Kelas " & p.Kelas,
                p.StatusPengisianText,
                p.StatusKonfirmasiText,
                pedTeks,
                profTeks,
                kepTeks,
                sosTeks,
                nilaiRataRataTeks,
                nilaiEdomTeks,
                grafikTeks
            )
            gridPengampuan.Rows(rowIdx).Tag = p
        Next

        gridPengampuan.ClearSelection()

    End Sub

    Private Shared Function FormatNilaiKategori(val As Double?, kategori As String) As String
        If Not val.HasValue OrElse val.Value <= 0 Then Return "-|-"
        Dim kat As String = If(String.IsNullOrWhiteSpace(kategori) OrElse kategori = "-", "-", kategori)
        Return val.Value.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture) & "|" & kat
    End Function

    Private Shared Function FormatNilai(val As Double?) As String
        If Not val.HasValue OrElse val.Value <= 0 Then Return "-"
        Return val.Value.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)
    End Function

    Private Sub gridPengampuan_CellMouseClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles gridPengampuan.CellMouseClick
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

    End Sub

    Private Sub gridPengampuan_CellMouseMove(sender As Object, e As DataGridViewCellMouseEventArgs) Handles gridPengampuan.CellMouseMove
        If e.RowIndex >= 0 AndAlso e.ColumnIndex >= 0 Then
            Dim colName As String = gridPengampuan.Columns(e.ColumnIndex).Name
            If colName = "colGrafik" Then
                gridPengampuan.Cursor = Cursors.Hand
                Return
            End If
        End If
        gridPengampuan.Cursor = Cursors.Default
    End Sub

    Private Sub btnTutup_Click(sender As Object, e As EventArgs) Handles btnTutup.Click
        Close()
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Close()
    End Sub
End Class
