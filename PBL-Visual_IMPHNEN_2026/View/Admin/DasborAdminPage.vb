''' <summary>
''' Halaman Dasbor Admin: ringkasan statistik akademik, progres pengisian EDOM oleh mahasiswa,
''' dan rekapitulasi respon per pengampuan dosen.
''' </summary>
Public Class DasborAdminPage

#Region "Fields / State"

    Private _stats As AdminDashboardStatsModel

#End Region

#Region "Konstruktor & Inisialisasi"

    Public Sub New()
        InitializeComponent()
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
        _stats = DashboardAdminController.GetDashboardStats()

        ' 1. Kartu Statistik Utama
        statMahasiswa.Value = _stats.TotalMahasiswa.ToString()
        statDosen.Value = _stats.TotalDosen.ToString()
        statPengisian.Value = _stats.PersenPartisipasi.ToString("0.#") & "%"
        statPeriode.Value = _stats.StatusEdomText

        ' 2. Progres Partisipasi Pengisian
        Dim selesai As Integer = _stats.JumlahEvaluasiSelesai
        Dim draft As Integer = _stats.JumlahEvaluasiDraft
        Dim belum As Integer = _stats.JumlahEvaluasiBelum
        Dim totalEvaluasi As Integer = selesai + draft + belum

        barProgress.SetSegments(
            New SegmentItem("Selesai", selesai, AppTheme.Success),
            New SegmentItem("Draft", draft, AppTheme.Warning),
            New SegmentItem("Belum Mengisi", belum, AppTheme.Danger)
        )

        hdrProgress.SideText = selesai & " dari " & totalEvaluasi & " evaluasi terkumpul"

        ' 3. Daftar Rekapitulasi per Pengampuan Dosen
        Dim rekapList As List(Of RekapPengisianAdminModel) = DashboardAdminController.GetRekapPengisian()
        Dim rows As New List(Of ListRow)

        If rekapList.Count = 0 Then
            rows.Add(New ListRow With {
                .Title = "Belum ada data pengampuan aktif",
                .Subtitle = "Silakan periksa master data akademik pada menu Data Akademik."
            })
        Else
            For Each r As RekapPengisianAdminModel In rekapList
                Dim badgeStyle As BadgeKind = BadgeKind.Danger
                Dim statusKet As String = "Belum Ada Respon"

                If r.PersenTerisi >= 100 Then
                    badgeStyle = BadgeKind.Success
                    statusKet = "Lengkap (" & r.PersenText & ")"
                ElseIf r.PersenTerisi > 0 Then
                    badgeStyle = BadgeKind.Warning
                    statusKet = "Berlangsung (" & r.PersenText & ")"
                End If

                Dim matkulInfo As String = If(Not String.IsNullOrEmpty(r.KodeMataKuliah), r.KodeMataKuliah & " - ", "") & r.MataKuliah & " (" & r.Kelas & ") • " & r.RasioText
                Dim row As New ListRow With {
                    .Title = r.NamaDosen,
                    .Subtitle = matkulInfo,
                    .BadgeText = statusKet,
                    .BadgeStyle = badgeStyle,
                    .Cursor = Cursors.Hand,
                    .Tag = r.PengampuanId
                }
                AddHandler row.Click, AddressOf RekapRow_Click
                rows.Add(row)
            Next
        End If

        FormHelper.FillRows(pnlRows, rows)
        hdrList.SideText = rekapList.Count & " pengampuan terdata"
    End Sub

#End Region

#Region "Event Handlers"

    Private Sub RekapRow_Click(sender As Object, e As EventArgs)
        ' Navigasi ke menu hasil EDOM
        RequestNavigate("hasil")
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
        Using dlg As New FormPengaturanEdom()
            If dlg.ShowDialog(FindForm()) = DialogResult.OK Then
                LoadData()
            End If
        End Using
    End Sub

    Private Sub hdrList_SideClick(sender As Object, e As EventArgs) Handles hdrList.SideClick
        RequestNavigate("hasil")
    End Sub

#End Region

End Class
