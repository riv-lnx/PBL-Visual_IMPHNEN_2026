''' <summary>
''' Halaman Dasbor Dosen: menampilkan ringkasan pengampuan, partisipasi mahasiswa mengisi EDOM,
''' dan nilai rata-rata evaluasi kinerja mengajar.
''' </summary>
Public Class DasborDosenPage

#Region "Konstruktor & Inisialisasi"

    Public Sub New()
        InitializeComponent()
    End Sub

#End Region

#Region "Siklus halaman"

    Public Overrides ReadOnly Property PageTitle As String
        Get
            Return "Dasbor Dosen"
        End Get
    End Property

    Public Overrides ReadOnly Property PageSubtitle As String
        Get
            Return "Ringkasan kegiatan mengajar dan progres hasil evaluasi EDOM"
        End Get
    End Property

    Public Overrides Sub OnPageShown()
        LoadData()
    End Sub

#End Region

#Region "Muat Data"

    Private Function GetCurrentDosenId() As Long
        If AppSession.CurrentUser IsNot Nothing AndAlso AppSession.CurrentUser.DosenId.HasValue AndAlso AppSession.CurrentUser.DosenId.Value > 0 Then
            Return AppSession.CurrentUser.DosenId.Value
        ElseIf AppSession.ProfilId > 0 Then
            Return AppSession.ProfilId
        Else
            Try
                Dim dt = DosenModel.GetAll("")
                If dt.Rows.Count > 0 Then
                    Return Convert.ToInt64(dt.Rows(0)("dosen_id"))
                End If
            Catch
            End Try
            Return 1
        End If
    End Function

    Private Sub LoadData()
        Dim dosenId As Long = GetCurrentDosenId()
        Dim stats = DashboardDosenController.GetDashboardStats(dosenId)

        ' 1. Kartu Statistik Utama
        statMatkul.Value = stats.TotalMataKuliah.ToString()
        statResponden.Value = stats.TotalResponden & " / " & stats.TotalMahasiswaPeserta
        statSkor.Value = If(stats.SkorRataRata > 0, stats.SkorRataRata.ToString("0.00") & " / 5.0", "-")

        ' 2. Bar Partisipasi Responden
        Dim responden As Integer = stats.TotalResponden
        Dim belum As Integer = Math.Max(0, stats.TotalMahasiswaPeserta - stats.TotalResponden)

        barProgress.SetSegments(
            New SegmentItem("Sudah Mengisi", responden, AppTheme.Success),
            New SegmentItem("Belum Mengisi", belum, AppTheme.Danger)
        )
        hdrProgress.SideText = stats.PersenResponden.ToString("0.#") & "% partisipasi terkumpul"

        ' 3. Baris Pengampuan Kelas
        Dim pengampuanList = DashboardDosenController.GetDaftarPengampuan(dosenId)
        Dim rows As New List(Of ListRow)()

        If pengampuanList.Count = 0 Then
            rows.Add(New ListRow With {
                .Title = "Belum ada kelas yang diampu pada semester aktif",
                .Subtitle = "Silakan hubungi admin akademik bila jadwal belum tertera."
            })
        Else
            For Each p In pengampuanList
                Dim badge As BadgeKind = BadgeKind.Danger
                If p.PersenTerisi >= 100 Then
                    badge = BadgeKind.Success
                ElseIf p.PersenTerisi > 0 Then
                    badge = BadgeKind.Warning
                End If

                Dim statusText As String = If(p.IsDikonfirmasi, "Terkirim Resmi", "Menunggu Konfirmasi Admin")

                Dim row As New ListRow With {
                    .Title = p.KodeMataKuliah & " - " & p.MataKuliah & " (" & p.Kelas & ")",
                    .Subtitle = p.JumlahResponden & " dari " & p.JumlahPeserta & " mhs  •  Skor: " &
                                If(p.SkorRataRata > 0, p.SkorRataRata.ToString("0.00"), "-") & " (" & p.Predikat & ")  •  " & statusText,
                    .BadgeText = p.PersenTerisi.ToString("0.#") & "%",
                    .BadgeStyle = badge,
                    .Cursor = Cursors.Hand,
                    .Tag = p.PengampuanId
                }
                AddHandler row.Click, AddressOf PengampuanRow_Click
                rows.Add(row)
            Next
        End If

        FormHelper.FillRows(pnlRows, rows)
        hdrList.SideText = pengampuanList.Count & " kelas terdata"
    End Sub

#End Region

#Region "Event Handlers"

    Private Sub PengampuanRow_Click(sender As Object, e As EventArgs)
        Dim ctrl = TryCast(sender, Control)
        Dim pengampuanId As Object = If(ctrl IsNot Nothing, ctrl.Tag, Nothing)
        RequestNavigate("hasil", pengampuanId)
    End Sub

    Private Sub statMatkul_Click(sender As Object, e As EventArgs) Handles statMatkul.Click
        RequestNavigate("hasil")
    End Sub

    Private Sub statResponden_Click(sender As Object, e As EventArgs) Handles statResponden.Click
        RequestNavigate("hasil")
    End Sub

    Private Sub statSkor_Click(sender As Object, e As EventArgs) Handles statSkor.Click
        RequestNavigate("hasil")
    End Sub

    Private Sub hdrList_SideClick(sender As Object, e As EventArgs) Handles hdrList.SideClick
        RequestNavigate("hasil")
    End Sub

#End Region

End Class
