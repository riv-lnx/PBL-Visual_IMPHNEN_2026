''' <summary>
''' Halaman Dasbor Admin modern: menampilkan banner sapaan & periode aktif,
''' 4 KPI kritikal (Mahasiswa, Dosen, Partisipasi, Status EDOM), bar progres evaluasi,
''' serta tabel prioritas monitoring kelas dengan partisipasi terendah di atas.
''' </summary>
Public Class DasborAdminPage

#Region "Fields / State"

    Private _stats As AdminDashboardStatsModel
    Private _rekapList As New List(Of RekapPengisianAdminModel)()
    Private _currentPage As Integer = 1
    Private Const PageSize As Integer = 5

#End Region

#Region "Konstruktor & Inisialisasi"

    Public Sub New()
        InitializeComponent()
        SetupGridColumns()
    End Sub

    Private ReadOnly _colMinWidths As New Dictionary(Of String, Integer) From {
        {"colDosenMatkul", 200},
        {"colKelas", 76},
        {"colRasio", 104},
        {"colStatus", 136},
        {"colAksi", 112}
    }

    Private Sub SetupGridColumns()
        gridMonitoring.Columns.Clear()
        gridMonitoring.Columns.Add("colDosenMatkul", "DOSEN & MATA KULIAH")
        gridMonitoring.Columns.Add("colKelas", "KELAS")
        gridMonitoring.Columns.Add("colRasio", "PARTISIPASI")
        gridMonitoring.Columns.Add("colStatus", "STATUS")
        gridMonitoring.Columns.Add("colAksi", "AKSI")

        gridMonitoring.Columns("colDosenMatkul").FillWeight = 38
        gridMonitoring.Columns("colKelas").FillWeight = 12
        gridMonitoring.Columns("colRasio").FillWeight = 16
        gridMonitoring.Columns("colStatus").FillWeight = 20
        gridMonitoring.Columns("colAksi").FillWeight = 14

        gridMonitoring.Columns("colKelas").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        gridMonitoring.Columns("colRasio").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        gridMonitoring.Columns("colStatus").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        gridMonitoring.Columns("colAksi").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

        GridHelper.StyleModernAccountGrid(gridMonitoring)
        GridHelper.AttachTwoLineCell(gridMonitoring, "colDosenMatkul")
        GridHelper.AttachDotStatusPills(gridMonitoring, "colStatus")
        GridHelper.AttachPillActionButton(gridMonitoring, "colAksi")
        GridHelper.FitColumnsWithoutHorizontalScroll(gridMonitoring, _colMinWidths)
    End Sub

#End Region

#Region "Siklus halaman"

    Public Overrides ReadOnly Property PageTitle As String
        Get
            Return "Dasbor Admin"
        End Get
    End Property

    Public Overrides ReadOnly Property PageSubtitle As String
        Get
            Return "Ringkasan data akademik dan status pengisian EDOM"
        End Get
    End Property

    Public Overrides Sub OnPageShown()
        LoadData()
    End Sub

#End Region

#Region "Muat Data"

    Private Sub LoadData()
        lblGreeting.Text = "Selamat Datang, " & If(String.IsNullOrWhiteSpace(AppSession.UserName), "Admin", AppSession.UserName)
        LayoutGreetingHeader()

        _stats = DashboardAdminController.GetDashboardStats()
        AppSession.RefreshAcademicPeriod()

        If _stats.PeriodeId > 0 Then
            lblPeriodePill.Text = "Tahun Ajaran: " & AppSession.AcademicPeriod
            statPeriode.ActionText = "Buka / Tutup EDOM"
            btnAturPeriode.Text = "Atur Status EDOM"
        Else
            lblPeriodePill.Text = "Tahun Ajaran: Belum Ada Periode Aktif"
            statPeriode.ActionText = "Aktifkan periode"
            btnAturPeriode.Text = "Aktifkan Periode"
        End If

        ' 1. Kartu Statistik Utama (warna seragam biru utama)
        statMahasiswa.AccentColor = AppTheme.Primary
        statDosen.AccentColor = AppTheme.Primary
        statPengisian.AccentColor = AppTheme.Primary
        statPeriode.AccentColor = AppTheme.Primary
        statPengisian.ValueColor = Color.Empty
        statPeriode.ValueColor = Color.Empty

        statMahasiswa.Value = _stats.TotalMahasiswa.ToString("N0")
        statDosen.Value = _stats.TotalDosen.ToString("N0")
        statPengisian.Value = _stats.PersenPartisipasi.ToString("0.#") & "%"
        statPeriode.Value = _stats.StatusEdomText

        ' 2. Progres Partisipasi Pengisian (tanpa kategori Draft agar selaras dengan alur mahasiswa)
        Dim selesai As Integer = _stats.JumlahEvaluasiSelesai
        Dim belum As Integer = _stats.JumlahEvaluasiBelum + _stats.JumlahEvaluasiDraft
        Dim totalEvaluasi As Integer = selesai + belum

        barProgress.SetSegments(
            New SegmentItem("Selesai", selesai, AppTheme.Success),
            New SegmentItem("Belum Mengisi", belum, AppTheme.Danger)
        )

        ' 3. Daftar Prioritas Monitoring (periode aktif, partisipasi terendah di atas)
        Dim rawList As List(Of RekapPengisianAdminModel) = DashboardAdminController.GetRekapPengisian(_stats.PeriodeId)
        _rekapList = rawList.OrderBy(Function(r) r.PersenTerisi).ThenBy(Function(r) r.NamaDosen).ToList()

        Dim belumLengkap As Integer = _rekapList.Where(Function(r) r.PersenTerisi < 100).Count()
        hdrProgress.SideText = String.Format("{0:N0} dari {1:N0} evaluasi terkumpul  •  {2} kelas belum 100%", selesai, totalEvaluasi, belumLengkap)

        _currentPage = 1
        RenderCurrentPage()
    End Sub

    Private Sub LayoutGreetingHeader()
        If pnlGreeting Is Nothing OrElse btnAturPeriode Is Nothing OrElse cardPeriodeBadge Is Nothing OrElse pnlGreeting.ClientSize.Width <= 0 Then Return
        Dim w As Integer = pnlGreeting.ClientSize.Width
        Dim gap As Integer = RoundedHelper.Px(Me, 10)
        Dim rightReserve As Integer = btnAturPeriode.Width + If(cardPeriodeBadge.Visible, gap + cardPeriodeBadge.Width, 0) + gap
        FormHelper.LayoutPageHeader(pnlGreeting, lblGreeting, lblGreetSub, rightReserve)
        Dim btnY As Integer = Math.Max(0, (pnlGreeting.ClientSize.Height - btnAturPeriode.Height) \ 2)
        btnAturPeriode.Location = New Point(w - btnAturPeriode.Width, btnY)
        cardPeriodeBadge.Location = New Point(btnAturPeriode.Left - gap - cardPeriodeBadge.Width, btnY)
        FormHelper.SyncStatCardContainerHeight(tblStats, tblMain, 0)
        GridHelper.FitColumnsWithoutHorizontalScroll(gridMonitoring, _colMinWidths)
    End Sub

    Private Sub pnlGreeting_Resize(sender As Object, e As EventArgs) Handles pnlGreeting.Resize
        LayoutGreetingHeader()
    End Sub

    Private Sub RenderCurrentPage()
        Dim totalItems As Integer = _rekapList.Count
        Dim totalPages As Integer = Math.Max(1, CInt(Math.Ceiling(totalItems / CDbl(PageSize))))
        If _currentPage > totalPages Then _currentPage = totalPages

        Dim slice = _rekapList.Skip((_currentPage - 1) * PageSize).Take(PageSize).ToList()

        gridMonitoring.Rows.Clear()
        For Each r In slice
            Dim statusKet As String = "Belum Ada Respon"
            If r.PersenTerisi >= 100 Then
                statusKet = "Lengkap (" & r.PersenText & ")"
            ElseIf r.PersenTerisi > 0 Then
                statusKet = "Berlangsung (" & r.PersenText & ")"
            End If

            Dim matkulLine As String = If(Not String.IsNullOrEmpty(r.KodeMataKuliah), r.KodeMataKuliah & " - ", "") & r.MataKuliah
            Dim rowIdx = gridMonitoring.Rows.Add(
                r.NamaDosen & "|" & matkulLine,
                r.Kelas,
                r.RasioText,
                statusKet,
                "Lihat Hasil ›"
            )
            gridMonitoring.Rows(rowIdx).Tag = r
        Next

        gridMonitoring.ClearSelection()
        paginationBar.UpdateState(_currentPage, PageSize, totalItems, "pengampuan")
    End Sub

#End Region

#Region "Event Handlers"

    Private Sub paginationBar_PageChanged(newPage As Integer) Handles paginationBar.PageChanged
        _currentPage = newPage
        RenderCurrentPage()
    End Sub

    Private Sub gridMonitoring_CellMouseClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles gridMonitoring.CellMouseClick
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 OrElse e.Button <> MouseButtons.Left Then Return
        If gridMonitoring.Columns(e.ColumnIndex).Name = "colAksi" Then
            RequestNavigate("hasil")
        End If
    End Sub

    Private Sub gridMonitoring_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles gridMonitoring.CellDoubleClick
        If e.RowIndex < 0 Then Return
        RequestNavigate("hasil")
    End Sub

    Private Sub gridMonitoring_CellMouseMove(sender As Object, e As DataGridViewCellMouseEventArgs) Handles gridMonitoring.CellMouseMove
        If e.RowIndex >= 0 AndAlso e.ColumnIndex >= 0 AndAlso gridMonitoring.Columns(e.ColumnIndex).Name = "colAksi" Then
            gridMonitoring.Cursor = Cursors.Hand
        Else
            gridMonitoring.Cursor = Cursors.Default
        End If
    End Sub

    Private Sub BukaPengaturanEdom()
        If _stats Is Nothing OrElse _stats.PeriodeId <= 0 Then
            If FormHelper.Confirm("Belum ada periode akademik yang berstatus aktif saat ini." & vbCrLf & vbCrLf &
                                  "Buka menu Data Akademik untuk mengaktifkan periode terlebih dahulu?", "Periode Belum Aktif") Then
                RequestNavigate("akademik")
            End If
            Return
        End If

        Using dlg As New FormPengaturanEdom()
            If dlg.ShowDialog(FindForm()) = DialogResult.OK Then
                Dim mainFrm = TryCast(FindForm(), MainForm)
                If mainFrm IsNot Nothing Then mainFrm.RefreshHeaderPeriod()
                LoadData()
            End If
        End Using
    End Sub

    Private Sub btnAturPeriode_Click(sender As Object, e As EventArgs) Handles btnAturPeriode.Click
        BukaPengaturanEdom()
    End Sub

    Private Sub statMahasiswa_Click(sender As Object, e As EventArgs) Handles statMahasiswa.Click
        RequestNavigate("akun-mahasiswa")
    End Sub

    Private Sub statDosen_Click(sender As Object, e As EventArgs) Handles statDosen.Click
        RequestNavigate("akun-dosen")
    End Sub

    Private Sub statPengisian_Click(sender As Object, e As EventArgs) Handles statPengisian.Click
        RequestNavigate("hasil")
    End Sub

    Private Sub statPeriode_Click(sender As Object, e As EventArgs) Handles statPeriode.Click
        BukaPengaturanEdom()
    End Sub

    Private Sub hdrList_SideClick(sender As Object, e As EventArgs) Handles hdrList.SideClick
        RequestNavigate("hasil")
    End Sub

#End Region

End Class
