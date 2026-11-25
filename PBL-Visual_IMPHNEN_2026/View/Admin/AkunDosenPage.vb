''' <summary>
''' Halaman Manajemen Akun Dosen:
''' Mendukung pencarian, filter minimal (Jurusan, Program Studi, Status Akun), pilih massal & ubah status,
''' tabel 2 baris dengan status dot-pill, tombol Lihat Detail, tombol Edit & Hapus di kolom Aksi, serta paginasi.
''' </summary>
Public Class AkunDosenPage

#Region "Fields & State"

    Private Const PageSize As Integer = 10
    Private _allData As New List(Of DosenDetailModel)()
    Private _currentPage As Integer = 1
    Private _suppressCheckEvent As Boolean = False

    ' State Filter
    Private _filterJurusan As String = ""
    Private _filterProdi As String = ""
    Private _filterStatusAkun As String = ""   ' "" = semua, "aktif", "tidak_aktif"

    Private _filterDropDown As ToolStripDropDown
    Private _cmbFilterJurusan As ComboBox
    Private _cmbFilterProdi As ComboBox
    Private _cmbFilterStatusAkun As ComboBox
    Private ReadOnly _cmsUbahStatus As New ContextMenuStrip()

#End Region

#Region "Konstruktor & Inisialisasi"

    Public Sub New()
        InitializeComponent()
        SetupGrid()
        SetupFilterPopup()
        SetupStatusMenu()
    End Sub

    Private Sub SetupGrid()
        Dim colCheck As New DataGridViewCheckBoxColumn() With {
            .Name = "colCheck",
            .HeaderText = "",
            .Width = 42,
            .MinimumWidth = 42,
            .AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
            .Resizable = DataGridViewTriState.False
        }
        gridDosen.Columns.Add(colCheck)
        gridDosen.Columns.Add("colNamaNip", "NAMA & NIP")
        gridDosen.Columns.Add("colEmail", "EMAIL")
        gridDosen.Columns.Add("colJurusanProdi", "JURUSAN & PRODI")
        gridDosen.Columns.Add("colStatusAkun", "STATUS")
        gridDosen.Columns.Add("colDetail", "DETAIL")
        gridDosen.Columns.Add("colAksi", "AKSI")

        gridDosen.Columns("colNamaNip").FillWeight = 24
        gridDosen.Columns("colEmail").FillWeight = 19
        gridDosen.Columns("colJurusanProdi").FillWeight = 22
        gridDosen.Columns("colStatusAkun").FillWeight = 11
        gridDosen.Columns("colDetail").FillWeight = 9
        gridDosen.Columns("colAksi").FillWeight = 15

        gridDosen.Columns("colCheck").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        gridDosen.Columns("colStatusAkun").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        gridDosen.Columns("colDetail").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        gridDosen.Columns("colAksi").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

        GridHelper.StyleModernAccountGrid(gridDosen)
        GridHelper.AutoFitHeaderWidths(gridDosen)
        gridDosen.Columns("colCheck").MinimumWidth = 42
        gridDosen.Columns("colCheck").Width = 42
        gridDosen.Columns("colDetail").MinimumWidth = 86
        gridDosen.Columns("colAksi").MinimumWidth = 142

        GridHelper.AttachTwoLineCell(gridDosen, "colNamaNip", "colJurusanProdi")
        GridHelper.AttachDotStatusPills(gridDosen, "colStatusAkun")
        GridHelper.AttachLihatButton(gridDosen, "colDetail")
        GridHelper.AttachEditDeleteButtons(gridDosen, "colAksi")
    End Sub

    Private Sub SetupFilterPopup()
        Dim pnl As New Panel() With {
            .Size = New Size(256, 224),
            .BackColor = Color.White,
            .Padding = New Padding(14)
        }

        Dim lblJur As New Label() With {
            .Text = "Jurusan",
            .Font = New Font("Segoe UI", 8.25F, FontStyle.Bold),
            .ForeColor = AppTheme.TextSecondary,
            .AutoSize = True,
            .Location = New Point(14, 12)
        }
        _cmbFilterJurusan = New ComboBox() With {
            .DropDownStyle = ComboBoxStyle.DropDownList,
            .Font = New Font("Segoe UI", 9.0F),
            .Location = New Point(14, 30),
            .Size = New Size(228, 24)
        }
        AddHandler _cmbFilterJurusan.SelectedIndexChanged, Sub() PopulateProdiOptions()

        Dim lblProdi As New Label() With {
            .Text = "Program Studi",
            .Font = New Font("Segoe UI", 8.25F, FontStyle.Bold),
            .ForeColor = AppTheme.TextSecondary,
            .AutoSize = True,
            .Location = New Point(14, 64)
        }
        _cmbFilterProdi = New ComboBox() With {
            .DropDownStyle = ComboBoxStyle.DropDownList,
            .Font = New Font("Segoe UI", 9.0F),
            .Location = New Point(14, 82),
            .Size = New Size(228, 24)
        }

        Dim lblAkun As New Label() With {
            .Text = "Status Akun",
            .Font = New Font("Segoe UI", 8.25F, FontStyle.Bold),
            .ForeColor = AppTheme.TextSecondary,
            .AutoSize = True,
            .Location = New Point(14, 116)
        }
        _cmbFilterStatusAkun = New ComboBox() With {
            .DropDownStyle = ComboBoxStyle.DropDownList,
            .Font = New Font("Segoe UI", 9.0F),
            .Location = New Point(14, 134),
            .Size = New Size(228, 24)
        }
        _cmbFilterStatusAkun.Items.AddRange(New Object() {"Semua", "Aktif", "Tidak Aktif"})
        _cmbFilterStatusAkun.SelectedIndex = 0

        Dim btnReset As New RoundedButton() With {
            .Text = "Reset",
            .BackColor = Color.White,
            .ForeColor = AppTheme.TextSecondary,
            .BorderColor = Color.FromArgb(203, 213, 225),
            .BorderThickness = 1,
            .CornerRadius = 7,
            .ShowShadow = False,
            .Font = New Font("Segoe UI", 8.5F, FontStyle.Bold),
            .Location = New Point(14, 176),
            .Size = New Size(90, 32)
        }
        AddHandler btnReset.Click, Sub()
                                       _cmbFilterJurusan.SelectedIndex = 0
                                       PopulateProdiOptions()
                                       _cmbFilterProdi.SelectedIndex = 0
                                       _cmbFilterStatusAkun.SelectedIndex = 0
                                       ApplyFilterSelection()
                                       _filterDropDown.Close()
                                   End Sub

        Dim btnTerapkan As New RoundedButton() With {
            .Text = "Terapkan",
            .BackColor = AppTheme.Primary,
            .ForeColor = Color.White,
            .CornerRadius = 7,
            .ShowShadow = False,
            .Font = New Font("Segoe UI", 8.5F, FontStyle.Bold),
            .Location = New Point(112, 176),
            .Size = New Size(130, 32)
        }
        AddHandler btnTerapkan.Click, Sub()
                                          ApplyFilterSelection()
                                          _filterDropDown.Close()
                                      End Sub

        pnl.Controls.AddRange({lblJur, _cmbFilterJurusan, lblProdi, _cmbFilterProdi, lblAkun, _cmbFilterStatusAkun, btnReset, btnTerapkan})

        Dim host As New ToolStripControlHost(pnl) With {
            .Margin = Padding.Empty,
            .Padding = Padding.Empty,
            .AutoSize = False,
            .Size = pnl.Size
        }
        _filterDropDown = New ToolStripDropDown() With {
            .Padding = New Padding(1),
            .BackColor = Color.FromArgb(203, 213, 225)
        }
        _filterDropDown.Items.Add(host)
    End Sub

    Private Sub SetupStatusMenu()
        Dim miAktif As New ToolStripMenuItem("Aktifkan Akun Terpilih") With {
            .Font = New Font("Segoe UI", 9.0F),
            .ForeColor = AppTheme.Success
        }
        AddHandler miAktif.Click, Sub() UbahStatusMassal("aktif")

        Dim miNonaktif As New ToolStripMenuItem("Nonaktifkan Akun Terpilih") With {
            .Font = New Font("Segoe UI", 9.0F),
            .ForeColor = Color.FromArgb(180, 83, 9)
        }
        AddHandler miNonaktif.Click, Sub() UbahStatusMassal("nonaktif")

        _cmsUbahStatus.Items.Add(miAktif)
        _cmsUbahStatus.Items.Add(miNonaktif)
    End Sub

    Private Sub PopulateFilterOptions()
        Dim prevJur As String = If(_cmbFilterJurusan.SelectedItem IsNot Nothing, _cmbFilterJurusan.SelectedItem.ToString(), "Semua Jurusan")
        _cmbFilterJurusan.Items.Clear()
        _cmbFilterJurusan.Items.Add("Semua Jurusan")

        Dim jurusans = _allData.Select(Function(d) d.NamaJurusan).
            Where(Function(j) Not String.IsNullOrWhiteSpace(j) AndAlso j <> "-").
            Distinct(StringComparer.OrdinalIgnoreCase).
            OrderBy(Function(j) j).ToList()

        For Each j In jurusans
            _cmbFilterJurusan.Items.Add(j)
        Next

        Dim jIdx As Integer = _cmbFilterJurusan.Items.IndexOf(prevJur)
        _cmbFilterJurusan.SelectedIndex = If(jIdx >= 0, jIdx, 0)

        PopulateProdiOptions()
    End Sub

    Private Sub PopulateProdiOptions()
        Dim prevProdi As String = If(_cmbFilterProdi.SelectedItem IsNot Nothing, _cmbFilterProdi.SelectedItem.ToString(), "Semua Program Studi")
        Dim selectedJur As String = If(_cmbFilterJurusan.SelectedIndex > 0, _cmbFilterJurusan.SelectedItem.ToString(), "")

        _cmbFilterProdi.Items.Clear()
        _cmbFilterProdi.Items.Add("Semua Program Studi")

        Dim source As IEnumerable(Of DosenDetailModel) = _allData
        If Not String.IsNullOrEmpty(selectedJur) Then
            source = source.Where(Function(d) String.Equals(d.NamaJurusan, selectedJur, StringComparison.OrdinalIgnoreCase))
        End If

        Dim prodis = source.Select(Function(d) d.NamaProdi).
            Where(Function(p) Not String.IsNullOrWhiteSpace(p) AndAlso p <> "-").
            Distinct(StringComparer.OrdinalIgnoreCase).
            OrderBy(Function(p) p).ToList()

        For Each p In prodis
            _cmbFilterProdi.Items.Add(p)
        Next

        Dim pIdx As Integer = _cmbFilterProdi.Items.IndexOf(prevProdi)
        _cmbFilterProdi.SelectedIndex = If(pIdx >= 0, pIdx, 0)
    End Sub

    Private Sub ApplyFilterSelection()
        _filterJurusan = If(_cmbFilterJurusan.SelectedIndex > 0, _cmbFilterJurusan.SelectedItem.ToString(), "")
        _filterProdi = If(_cmbFilterProdi.SelectedIndex > 0, _cmbFilterProdi.SelectedItem.ToString(), "")
        Select Case _cmbFilterStatusAkun.SelectedIndex
            Case 1 : _filterStatusAkun = "aktif"
            Case 2 : _filterStatusAkun = "tidak_aktif"
            Case Else : _filterStatusAkun = ""
        End Select

        Dim activeCount As Integer = 0
        If _filterJurusan <> "" Then activeCount += 1
        If _filterProdi <> "" Then activeCount += 1
        If _filterStatusAkun <> "" Then activeCount += 1

        If activeCount > 0 Then
            btnFilter.Text = "Filter (" & activeCount & ")  ▾"
            btnFilter.BackColor = Color.FromArgb(238, 245, 255)
            btnFilter.ForeColor = AppTheme.Primary
        Else
            btnFilter.Text = "Filter  ▾"
            btnFilter.BackColor = Color.White
            btnFilter.ForeColor = Color.FromArgb(30, 41, 59)
        End If

        _currentPage = 1
        ApplyFilterAndRender()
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
            Return "Kelola akun dan data dosen pengampu terdaftar"
        End Get
    End Property

    Public Overrides Sub OnPageShown()
        LoadData()
    End Sub

#End Region

#Region "Muat & Render Data"

    Private Sub LoadData()
        _allData = AkunDosenController.GetDaftarDosen(txtCari.Text.Trim())
        PopulateFilterOptions()

        Dim aktifCount As Integer = _allData.Where(Function(d) d.StatusAkun.ToLowerInvariant() = "aktif").Count()
        lblActiveCount.Text = "JUMLAH DOSEN AKTIF : " & aktifCount & " AKUN"

        ApplyFilterAndRender()
    End Sub

    Private Sub ApplyFilterAndRender()
        Dim filtered As IEnumerable(Of DosenDetailModel) = _allData

        If Not String.IsNullOrEmpty(_filterJurusan) Then
            filtered = filtered.Where(Function(d) String.Equals(d.NamaJurusan, _filterJurusan, StringComparison.OrdinalIgnoreCase))
        End If
        If Not String.IsNullOrEmpty(_filterProdi) Then
            filtered = filtered.Where(Function(d) String.Equals(d.NamaProdi, _filterProdi, StringComparison.OrdinalIgnoreCase))
        End If
        If _filterStatusAkun = "aktif" Then
            filtered = filtered.Where(Function(d) d.StatusAkun.ToLowerInvariant() = "aktif")
        ElseIf _filterStatusAkun = "tidak_aktif" Then
            filtered = filtered.Where(Function(d) d.StatusAkun.ToLowerInvariant() <> "aktif")
        End If

        Dim orderedList = filtered.OrderBy(Function(d) d.Nama).ToList()
        Dim totalPages As Integer = Math.Max(1, CInt(Math.Ceiling(orderedList.Count / CDbl(PageSize))))
        If _currentPage > totalPages Then _currentPage = totalPages
        If _currentPage < 1 Then _currentPage = 1

        Dim pageItems = orderedList.Skip((_currentPage - 1) * PageSize).Take(PageSize).ToList()

        _suppressCheckEvent = True
        chkPilihSemua.Checked = False
        _suppressCheckEvent = False

        gridDosen.Rows.Clear()
        For Each d As DosenDetailModel In pageItems
            Dim namaNip As String = d.Nama & "|NIP: " & d.Nip
            Dim prodiText As String = If(String.IsNullOrEmpty(d.NamaProdi), "-", d.NamaProdi)
            Dim jurText As String = If(String.IsNullOrEmpty(d.NamaJurusan), "-", d.NamaJurusan)
            Dim jurProdi As String = prodiText & "|" & jurText

            Dim rowIndex As Integer = gridDosen.Rows.Add(
                False,
                namaNip,
                If(String.IsNullOrEmpty(d.Email), "-", d.Email),
                jurProdi,
                d.StatusText,
                "Lihat",
                ""
            )
            gridDosen.Rows(rowIndex).Tag = d
        Next

        gridDosen.ClearSelection()
        paginationBar.UpdateState(_currentPage, PageSize, orderedList.Count, "dosen")
    End Sub

#End Region

#Region "Operasi CRUD & Ubah Status"

    Private Sub TambahDosen()
        Using dlg As New FormDosen()
            If dlg.ShowDialog(FindForm()) = DialogResult.OK Then LoadData()
        End Using
    End Sub

    Private Sub EditDosen(d As DosenDetailModel)
        If d Is Nothing Then Return
        Using dlg As New FormDosen(d)
            If dlg.ShowDialog(FindForm()) = DialogResult.OK Then LoadData()
        End Using
    End Sub

    Private Sub LihatDetailDosen(d As DosenDetailModel)
        If d Is Nothing Then Return
        Using dlg As New FormDetailAkun(d)
            dlg.ShowDialog(FindForm())
        End Using
    End Sub

    Private Sub HapusSatuDosen(d As DosenDetailModel)
        If d Is Nothing Then Return
        Dim pesan As String = "Hapus akun dosen berikut?" & vbCrLf & vbCrLf &
                              d.Nip & " - " & d.Nama & vbCrLf & vbCrLf &
                              "Akun login dosen ini juga akan dihapus dan tidak dapat dikembalikan."
        If Not FormHelper.Confirm(pesan, "Hapus Akun Dosen") Then Return

        Dim hasil As OperationResult = AkunDosenController.HapusDosen(d.DosenId, d.AkunId)
        If hasil.Success Then
            FormHelper.ShowInfo(hasil.Message, "Berhasil")
            LoadData()
        Else
            FormHelper.ShowError(hasil.Message, "Gagal Menghapus")
        End If
    End Sub

    Private Function GetTargetRows() As List(Of DosenDetailModel)
        Dim list As New List(Of DosenDetailModel)()
        For Each row As DataGridViewRow In gridDosen.Rows
            Dim isChecked As Boolean = (row.Cells("colCheck").Value IsNot Nothing AndAlso Convert.ToBoolean(row.Cells("colCheck").Value))
            If isChecked Then
                Dim d = TryCast(row.Tag, DosenDetailModel)
                If d IsNot Nothing Then list.Add(d)
            End If
        Next

        If list.Count = 0 AndAlso gridDosen.CurrentRow IsNot Nothing AndAlso gridDosen.CurrentRow.Selected Then
            Dim d = TryCast(gridDosen.CurrentRow.Tag, DosenDetailModel)
            If d IsNot Nothing Then list.Add(d)
        End If

        Return list
    End Function

    Private Sub UbahStatusMassal(statusBaru As String)
        Dim targets = GetTargetRows()
        If targets.Count = 0 Then
            FormHelper.ShowWarning("Centang atau pilih minimal satu akun dosen pada tabel terlebih dahulu.")
            Return
        End If

        Dim labelAksi As String = If(statusBaru = "aktif", "Mengaktifkan", "Menonaktifkan")
        If Not FormHelper.Confirm(labelAksi & " " & targets.Count & " akun dosen terpilih?", "Konfirmasi Ubah Status") Then Return

        Dim sukses As Integer = 0
        Dim gagalMsg As String = ""
        For Each d In targets
            Dim res = AkunDosenController.ToggleStatusDosen(d.AkunId, statusBaru)
            If res.Success Then
                sukses += 1
            ElseIf String.IsNullOrEmpty(gagalMsg) Then
                gagalMsg = res.Message
            End If
        Next

        If sukses > 0 Then
            FormHelper.ShowInfo(sukses & " akun dosen berhasil diubah menjadi " & statusBaru & ".", "Status Diperbarui")
            LoadData()
        Else
            FormHelper.ShowError(gagalMsg, "Gagal Mengubah Status")
        End If
    End Sub

#End Region

#Region "Event Handlers"

    Private Sub btnCari_Click(sender As Object, e As EventArgs) Handles btnCari.Click
        _currentPage = 1
        LoadData()
    End Sub

    Private Sub txtCari_TextChanged(sender As Object, e As EventArgs) Handles txtCari.TextChanged
        _currentPage = 1
        LoadData()
    End Sub

    Private Sub txtCari_KeyDown(sender As Object, e As KeyEventArgs) Handles txtCari.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.Handled = True
            e.SuppressKeyPress = True
            _currentPage = 1
            LoadData()
        End If
    End Sub

    Private Sub btnFilter_Click(sender As Object, e As EventArgs) Handles btnFilter.Click
        Dim xOffset As Integer = btnFilter.Width - _filterDropDown.Width
        _filterDropDown.Show(btnFilter, New Point(xOffset, btnFilter.Height + 4))
    End Sub

    Private Sub btnUbahStatus_Click(sender As Object, e As EventArgs) Handles btnUbahStatus.Click
        _cmsUbahStatus.Show(btnUbahStatus, New Point(0, btnUbahStatus.Height + 2))
    End Sub

    Private Sub btnTambah_Click(sender As Object, e As EventArgs) Handles btnTambah.Click
        TambahDosen()
    End Sub

    Private Sub chkPilihSemua_CheckedChanged(sender As Object, e As EventArgs) Handles chkPilihSemua.CheckedChanged
        If _suppressCheckEvent Then Return
        For Each row As DataGridViewRow In gridDosen.Rows
            row.Cells("colCheck").Value = chkPilihSemua.Checked
        Next
    End Sub

    Private Sub paginationBar_PageChanged(newPage As Integer) Handles paginationBar.PageChanged
        _currentPage = newPage
        ApplyFilterAndRender()
    End Sub

    Private Sub gridDosen_CellMouseClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles gridDosen.CellMouseClick
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 OrElse e.Button <> MouseButtons.Left Then Return
        Dim colName As String = gridDosen.Columns(e.ColumnIndex).Name
        Dim row = gridDosen.Rows(e.RowIndex)
        Dim d = TryCast(row.Tag, DosenDetailModel)

        Select Case colName
            Case "colCheck"
                Dim curVal As Boolean = (row.Cells("colCheck").Value IsNot Nothing AndAlso Convert.ToBoolean(row.Cells("colCheck").Value))
                row.Cells("colCheck").Value = Not curVal
                SinkronkanPilihSemua()
            Case "colDetail"
                LihatDetailDosen(d)
            Case "colAksi"
                Dim cellRect As Rectangle = gridDosen.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, False)
                Dim action As String = GridHelper.GetEditDeleteAction(cellRect.Size, e.Location)
                If action = "edit" Then
                    EditDosen(d)
                ElseIf action = "hapus" Then
                    HapusSatuDosen(d)
                End If
        End Select
    End Sub

    Private Sub gridDosen_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles gridDosen.CellDoubleClick
        If e.RowIndex < 0 Then Return
        Dim colName As String = gridDosen.Columns(e.ColumnIndex).Name
        If colName = "colCheck" OrElse colName = "colDetail" OrElse colName = "colAksi" Then Return
        EditDosen(TryCast(gridDosen.Rows(e.RowIndex).Tag, DosenDetailModel))
    End Sub

    Private Sub gridDosen_CellMouseEnter(sender As Object, e As DataGridViewCellEventArgs) Handles gridDosen.CellMouseEnter
        If e.RowIndex >= 0 AndAlso e.ColumnIndex >= 0 Then
            Dim colName As String = gridDosen.Columns(e.ColumnIndex).Name
            gridDosen.Cursor = If(colName = "colCheck" OrElse colName = "colDetail" OrElse colName = "colAksi", Cursors.Hand, Cursors.Default)
        End If
    End Sub

    Private Sub gridDosen_CellMouseLeave(sender As Object, e As DataGridViewCellEventArgs) Handles gridDosen.CellMouseLeave
        gridDosen.Cursor = Cursors.Default
    End Sub

    Private Sub SinkronkanPilihSemua()
        If gridDosen.Rows.Count = 0 Then Return
        Dim allChecked As Boolean = True
        For Each r As DataGridViewRow In gridDosen.Rows
            If r.Cells("colCheck").Value Is Nothing OrElse Not Convert.ToBoolean(r.Cells("colCheck").Value) Then
                allChecked = False
                Exit For
            End If
        Next
        _suppressCheckEvent = True
        chkPilihSemua.Checked = allChecked
        _suppressCheckEvent = False
    End Sub

#End Region

End Class
