''' <summary>
''' Halaman Akun Dosen: menampilkan daftar dosen dan menyediakan operasi CRUD
''' (Tambah, Edit, Hapus) melalui dialog FormDosen.
''' </summary>
Public Class AkunDosenPage

#Region "Konstruktor & Inisialisasi"

    Public Sub New()
        InitializeComponent()

        ' Setup kolom DataGridView (data lengkap baris disimpan di Row.Tag)
        gridDosen.Columns.Add("colNip", "NIP")
        gridDosen.Columns.Add("colNama", "Nama Lengkap")
        gridDosen.Columns.Add("colEmail", "Email")
        gridDosen.Columns.Add("colStatusAkun", "Status Akun")

        gridDosen.Columns("colNip").FillWeight = 22
        gridDosen.Columns("colNama").FillWeight = 34
        gridDosen.Columns("colEmail").FillWeight = 30
        gridDosen.Columns("colStatusAkun").FillWeight = 14
    End Sub

#End Region

#Region "Siklus halaman"

    Public Overrides ReadOnly Property PageTitle As String
        Get
            Return "Akun Dosen"
        End Get
    End Property

    Public Overrides ReadOnly Property PageSubtitle As String
        Get
            Return "Tambah, ubah, dan hapus akun dosen"
        End Get
    End Property

    Public Overrides Sub OnPageShown()
        GridHelper.StyleGrid(gridDosen)
        LoadData()
    End Sub

#End Region

#Region "Muat Data"

    Private Sub LoadData()
        Dim daftar As List(Of DosenDetailModel) = AdminController.GetDaftarDosen(txtCari.Text.Trim())

        gridDosen.Rows.Clear()
        For Each d As DosenDetailModel In daftar
            Dim rowIndex As Integer = gridDosen.Rows.Add(
                d.Nip,
                d.Nama,
                If(String.IsNullOrEmpty(d.Email), "-", d.Email),
                d.StatusText
            )
            gridDosen.Rows(rowIndex).Tag = d

            ' Akun nonaktif ditandai merah
            If d.StatusAkun.ToLower() <> "aktif" Then
                gridDosen.Rows(rowIndex).DefaultCellStyle.ForeColor = AppTheme.Danger
            End If
        Next

        gridDosen.ClearSelection()
        hdrDosen.SideText = daftar.Count & " dosen ditemukan"
    End Sub

#End Region

#Region "Operasi CRUD"

    Private Sub TambahDosen()
        Using dlg As New FormDosen()
            If dlg.ShowDialog(FindForm()) = DialogResult.OK Then LoadData()
        End Using
    End Sub

    Private Sub EditDosen()
        Dim terpilih As DosenDetailModel = GetDosenTerpilih()
        If terpilih Is Nothing Then Return

        Using dlg As New FormDosen(terpilih)
            If dlg.ShowDialog(FindForm()) = DialogResult.OK Then LoadData()
        End Using
    End Sub

    Private Sub HapusDosen()
        Dim terpilih As DosenDetailModel = GetDosenTerpilih()
        If terpilih Is Nothing Then Return

        Dim pesan As String = "Hapus akun dosen berikut?" & vbCrLf & vbCrLf &
                              terpilih.Nip & " - " & terpilih.Nama & vbCrLf & vbCrLf &
                              "Akun login dosen ini juga akan dihapus dan tidak dapat dikembalikan."
        If Not FormHelper.Confirm(pesan, "Hapus Akun Dosen") Then Return

        Dim hasil As OperationResult = AdminController.HapusDosen(terpilih.DosenId, terpilih.AkunId)
        If hasil.Success Then
            FormHelper.ShowInfo(hasil.Message, "Berhasil")
            LoadData()
        Else
            FormHelper.ShowError(hasil.Message, "Gagal Menghapus")
        End If
    End Sub

#End Region

#Region "Event Handlers"

    Private Sub btnTambah_Click(sender As Object, e As EventArgs) Handles btnTambah.Click
        TambahDosen()
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        EditDosen()
    End Sub

    Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
        HapusDosen()
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        txtCari.Clear()
        LoadData()
    End Sub

    Private Sub txtCari_TextChanged(sender As Object, e As EventArgs) Handles txtCari.TextChanged
        LoadData()
    End Sub

    Private Sub gridDosen_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles gridDosen.CellDoubleClick
        If e.RowIndex >= 0 Then EditDosen()
    End Sub

#End Region

#Region "Bantuan"

    ''' <summary>Mengambil data dosen pada baris terpilih. Menampilkan peringatan bila belum ada yang dipilih.</summary>
    Private Function GetDosenTerpilih() As DosenDetailModel
        If gridDosen.CurrentRow Is Nothing OrElse Not gridDosen.CurrentRow.Selected Then
            FormHelper.ShowWarning("Pilih salah satu dosen pada tabel terlebih dahulu.")
            Return Nothing
        End If
        Return TryCast(gridDosen.CurrentRow.Tag, DosenDetailModel)
    End Function

#End Region

End Class
