''' <summary>
''' Dasbor mahasiswa: ringkasan pengisian + daftar dosen yang perlu dievaluasi.
''' Mengklik sebuah dosen membuka halaman Isi EDOM untuk dosen itu.
''' </summary>
Public Class DasborMahasiswaPage

    Public Sub New()
        InitializeComponent()
    End Sub

    Public Overrides ReadOnly Property PageTitle As String
        Get
            Return "Dasbor"
        End Get
    End Property

    Public Overrides ReadOnly Property PageSubtitle As String
        Get
            Return "Selamat datang, " & AppSession.UserName
        End Get
    End Property

    Public Overrides Sub OnPageShown()
        LoadData()
    End Sub

    Private Sub LoadData()
        Dim tugas As List(Of TugasEvaluasiModel) = DashboardMahasiswaController.GetTugas()
        Dim belum As Integer = tugas.Where(Function(t) t.Status = "belum").Count()
        Dim draft As Integer = tugas.Where(Function(t) t.Status = "draft").Count()
        Dim selesai As Integer = tugas.Where(Function(t) t.Status = "selesai").Count()

        statBelum.Value = belum.ToString()
        statDraft.Value = draft.ToString()
        statSelesai.Value = selesai.ToString()

        barProgress.SetSegments(New SegmentItem("Selesai", selesai, AppTheme.Success),
                                New SegmentItem("Draft", draft, AppTheme.Warning),
                                New SegmentItem("Belum diisi", belum, AppTheme.Danger))
        hdrProgress.SideText = selesai & " dari " & tugas.Count & " dosen selesai"

        Dim rows As New List(Of ListRow)
        If tugas.Count = 0 Then
            rows.Add(New ListRow With {
                .Title = "Tidak ada dosen yang perlu dievaluasi",
                .Subtitle = "Pengisian EDOM belum dibuka atau kelas Anda belum memiliki pengampuan."})
        Else
            For Each t As TugasEvaluasiModel In tugas
                Dim row As New ListRow With {
                    .Title = t.NamaDosen,
                    .Subtitle = t.KodeMataKuliah & "  -  " & t.MataKuliah & "  -  " & t.Kelas,
                    .BadgeText = t.StatusText,
                    .BadgeStyle = t.StatusBadge,
                    .Cursor = Cursors.Hand,
                    .Tag = t.PengampuanId
                }
                AddHandler row.Click, AddressOf Row_Click
                rows.Add(row)
            Next
        End If
        FormHelper.FillRows(pnlRows, rows)
    End Sub

    Private Sub Row_Click(sender As Object, e As EventArgs)
        RequestNavigate("isi", CLng(DirectCast(sender, Control).Tag))
    End Sub

    ' Kartu "belum dievaluasi": buka dosen pertama yang belum diisi
    Private Sub statBelum_Click(sender As Object, e As EventArgs) Handles statBelum.Click
        Dim pertama As TugasEvaluasiModel = DashboardMahasiswaController.GetTugas().FirstOrDefault(Function(t) t.Status <> "selesai")
        If pertama IsNot Nothing Then
            RequestNavigate("isi", pertama.PengampuanId)
        Else
            RequestNavigate("isi")
        End If
    End Sub

    Private Sub statDraft_Click(sender As Object, e As EventArgs) Handles statDraft.Click
        Dim draft As TugasEvaluasiModel = DashboardMahasiswaController.GetTugas().FirstOrDefault(Function(t) t.Status = "draft")
        If draft IsNot Nothing Then
            RequestNavigate("isi", draft.PengampuanId)
        Else
            RequestNavigate("isi")
        End If
    End Sub

    Private Sub statSelesai_Click(sender As Object, e As EventArgs) Handles statSelesai.Click
        RequestNavigate("riwayat")
    End Sub

    Private Sub hdrList_SideClick(sender As Object, e As EventArgs) Handles hdrList.SideClick
        RequestNavigate("isi")
    End Sub

End Class
