''' <summary>
''' Halaman Akun Mahasiswa: menampilkan daftar mahasiswa dan menyediakan operasi CRUD
''' (Tambah, Edit, Hapus) melalui dialog FormMahasiswa.
''' </summary>
Public Class AkunMahasiswaPage

#Region "Konstruktor & Inisialisasi"

    Public Sub New()
        InitializeComponent()

        ' Setup kolom DataGridView (data lengkap baris disimpan di Row.Tag)
        gridMahasiswa.Columns.Add("colNim", "NIM")
        gridMahasiswa.Columns.Add("colNama", "Nama Lengkap")
        gridMahasiswa.Columns.Add("colEmail", "Email")
        gridMahasiswa.Columns.Add("colJurusan", "Jurusan")
        gridMahasiswa.Columns.Add("colProdi", "Program Studi")
        gridMahasiswa.Columns.Add("colKelas", "Kelas")
        gridMahasiswa.Columns.Add("colAngkatan", "Angkatan")
        gridMahasiswa.Columns.Add("colStatusMhs", "Status Studi")
        gridMahasiswa.Columns.Add("colStatusAkun", "Status Akun")

        gridMahasiswa.Columns("colNim").FillWeight = 11
        gridMahasiswa.Columns("colNama").FillWeight = 18
        gridMahasiswa.Columns("colEmail").FillWeight = 16
        gridMahasiswa.Columns("colJurusan").FillWeight = 14
        gridMahasiswa.Columns("colProdi").FillWeight = 15
        gridMahasiswa.Columns("colKelas").FillWeight = 8
        gridMahasiswa.Columns("colAngkatan").FillWeight = 6
        gridMahasiswa.Columns("colStatusMhs").FillWeight = 6
        gridMahasiswa.Columns("colStatusAkun").FillWeight = 6

        gridMahasiswa.Columns("colKelas").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        gridMahasiswa.Columns("colAngkatan").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        gridMahasiswa.Columns("colStatusMhs").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        gridMahasiswa.Columns("colStatusAkun").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

        GridHelper.StyleGrid(gridMahasiswa)
        GridHelper.AutoFitHeaderWidths(gridMahasiswa)
        GridHelper.AttachStatusPills(gridMahasiswa, "colStatusAkun", "colStatusMhs")
    End Sub

#End Region

#Region "Siklus halaman"

    Public Overrides ReadOnly Property PageTitle As String
        Get
            Return "Akun Mahasiswa"
        End Get
    End Property

    Public Overrides ReadOnly Property PageSubtitle As String
        Get
            Return "Tambah, ubah, dan nonaktifkan akun mahasiswa"
        End Get
    End Property

    Public Overrides Sub OnPageShown()
        LoadData()
    End Sub

#End Region

#Region "Muat Data"

    Private Sub LoadData()
        Dim daftar As List(Of MahasiswaDetailModel) = AkunMahasiswaController.GetDaftarMahasiswa(txtCari.Text.Trim())

        gridMahasiswa.Rows.Clear()
        For Each m As MahasiswaDetailModel In daftar
            Dim rowIndex As Integer = gridMahasiswa.Rows.Add(
                m.Nim,
                m.Nama,
                If(String.IsNullOrEmpty(m.Email), "-", m.Email),
                If(String.IsNullOrEmpty(m.NamaJurusan), "-", m.NamaJurusan),
                m.NamaProdi,
                m.NamaKelas,
                m.Angkatan.ToString(),
                KapitalAwal(m.StatusMahasiswa),
                m.StatusText
            )
            gridMahasiswa.Rows(rowIndex).Tag = m
        Next

        GridHelper.EnableSorting(gridMahasiswa)
        gridMahasiswa.ClearSelection()
        hdrMahasiswa.SideText = daftar.Count & " mahasiswa ditemukan"
    End Sub

#End Region

#Region "Operasi CRUD"

    Private Sub TambahMahasiswa()
        Using dlg As New FormMahasiswa()
            If dlg.ShowDialog(FindForm()) = DialogResult.OK Then LoadData()
        End Using
    End Sub

    Private Sub EditMahasiswa()
        Dim terpilih As MahasiswaDetailModel = GetMahasiswaTerpilih()
        If terpilih Is Nothing Then Return

        Using dlg As New FormMahasiswa(terpilih)
            If dlg.ShowDialog(FindForm()) = DialogResult.OK Then LoadData()
        End Using
    End Sub

    Private Sub HapusMahasiswa()
        Dim terpilih As MahasiswaDetailModel = GetMahasiswaTerpilih()
        If terpilih Is Nothing Then Return

        Dim pesan As String = "Hapus akun mahasiswa berikut?" & vbCrLf & vbCrLf &
                              terpilih.Nim & " - " & terpilih.Nama & vbCrLf & vbCrLf &
                              "Akun login mahasiswa ini juga akan dihapus dan tidak dapat dikembalikan."
        If Not FormHelper.Confirm(pesan, "Hapus Akun Mahasiswa") Then Return

        Dim hasil As OperationResult = AkunMahasiswaController.HapusMahasiswa(terpilih.MahasiswaId, terpilih.AkunId)
        If hasil.Success Then
            FormHelper.ShowInfo(hasil.Message, "Berhasil")
            LoadData()
        Else
            FormHelper.ShowError(hasil.Message, "Gagal Menghapus")
        End If
    End Sub

    Private Sub ToggleStatusAkun()
        Dim terpilih As MahasiswaDetailModel = GetMahasiswaTerpilih()
        If terpilih Is Nothing Then Return

        Dim isAktif As Boolean = (terpilih.StatusAkun.ToLower() = "aktif")
        Dim statusBaru As String = If(isAktif, "nonaktif", "aktif")
        Dim pesan As String

        If isAktif Then
            pesan = "Nonaktifkan akun mahasiswa berikut?" & vbCrLf & vbCrLf &
                    terpilih.Nim & " - " & terpilih.Nama & vbCrLf & vbCrLf &
                    "Mahasiswa yang dinonaktifkan tidak akan dapat masuk (login) ke dalam sistem EDOM."
        Else
            pesan = "Aktifkan kembali akun mahasiswa berikut?" & vbCrLf & vbCrLf &
                    terpilih.Nim & " - " & terpilih.Nama & vbCrLf & vbCrLf &
                    "Mahasiswa akan dapat kembali login dan mengisi evaluasi."
        End If

        If Not FormHelper.Confirm(pesan, If(isAktif, "Nonaktifkan Akun", "Aktifkan Akun")) Then Return

        Dim hasil As OperationResult = AkunMahasiswaController.ToggleStatusMahasiswa(terpilih.MahasiswaId, terpilih.AkunId, statusBaru)
        If hasil.Success Then
            FormHelper.ShowInfo(hasil.Message, "Status Akun Diperbarui")
            LoadData()
        Else
            FormHelper.ShowError(hasil.Message, "Gagal Mengubah Status")
        End If
    End Sub

#End Region

#Region "Event Handlers"

    Private Sub btnTambah_Click(sender As Object, e As EventArgs) Handles btnTambah.Click
        TambahMahasiswa()
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        EditMahasiswa()
    End Sub

    Private Sub btnToggleStatus_Click(sender As Object, e As EventArgs) Handles btnToggleStatus.Click
        ToggleStatusAkun()
    End Sub

    Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
        HapusMahasiswa()
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        txtCari.Clear()
        LoadData()
    End Sub

    Private Sub txtCari_TextChanged(sender As Object, e As EventArgs) Handles txtCari.TextChanged
        LoadData()
    End Sub

    Private Sub gridMahasiswa_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles gridMahasiswa.CellDoubleClick
        If e.RowIndex >= 0 Then EditMahasiswa()
    End Sub

    Private Sub gridMahasiswa_SelectionChanged(sender As Object, e As EventArgs) Handles gridMahasiswa.SelectionChanged
        If gridMahasiswa.CurrentRow IsNot Nothing AndAlso gridMahasiswa.CurrentRow.Tag IsNot Nothing Then
            Dim m = TryCast(gridMahasiswa.CurrentRow.Tag, MahasiswaDetailModel)
            If m IsNot Nothing Then
                If m.StatusAkun.ToLower() = "aktif" Then
                    btnToggleStatus.Icon = IconKind.Lock
                    btnToggleStatus.Text = "Nonaktifkan"
                    btnToggleStatus.BackColor = Color.FromArgb(217, 119, 6)
                Else
                    btnToggleStatus.Icon = IconKind.Unlock
                    btnToggleStatus.Text = "Aktifkan"
                    btnToggleStatus.BackColor = AppTheme.Success
                End If
                Return
            End If
        End If
        btnToggleStatus.Icon = IconKind.Lock
        btnToggleStatus.Text = "Nonaktifkan"
        btnToggleStatus.BackColor = Color.FromArgb(217, 119, 6)
    End Sub

#End Region

#Region "Bantuan"

    ''' <summary>Mengambil data mahasiswa pada baris terpilih. Menampilkan peringatan bila belum ada yang dipilih.</summary>
    Private Function GetMahasiswaTerpilih() As MahasiswaDetailModel
        If gridMahasiswa.CurrentRow Is Nothing OrElse Not gridMahasiswa.CurrentRow.Selected Then
            FormHelper.ShowWarning("Pilih salah satu mahasiswa pada tabel terlebih dahulu.")
            Return Nothing
        End If
        Return TryCast(gridMahasiswa.CurrentRow.Tag, MahasiswaDetailModel)
    End Function

    Private Shared Function KapitalAwal(teks As String) As String
        If String.IsNullOrEmpty(teks) Then Return "-"
        Return Char.ToUpper(teks(0)) & teks.Substring(1).ToLower()
    End Function

#End Region

End Class
