''' <summary>
''' Halaman Manajemen Akun Mahasiswa:
''' Mendukung pencarian, filter minimal (Prodi, Status Studi, Status Akun), pilih massal & ubah status,
''' tabel 2 baris dengan status dot-pill, tombol Lihat Detail, tombol Edit & Hapus di kolom Aksi, serta paginasi.
''' </summary>
Public Class AkunMahasiswaPage

#Region "Fields & State"

    Private Const PageSize As Integer = 10
    Private _allData As New List(Of MahasiswaDetailModel)()
    Private _currentPage As Integer = 1
    Private _suppressCheckEvent As Boolean = False

    ' State Filter
    Private _filterProdi As String = ""
    Private _filterStatusStudi As String = ""  ' "" = semua, "aktif", "tidak_aktif"
    Private _filterStatusAkun As String = ""   ' "" = semua, "aktif", "tidak_aktif"

    Private _filterDropDown As ToolStripDropDown
    Private _cmbFilterProdi As ComboBox
    Private _cmbFilterStatusStudi As ComboBox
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
        gridMahasiswa.Columns.Add(colCheck)
        gridMahasiswa.Columns.Add("colNamaNim", "NAMA & NIM")
        gridMahasiswa.Columns.Add("colEmail", "EMAIL")
        gridMahasiswa.Columns.Add("colProdiKelas", "PRODI & KELAS")
        gridMahasiswa.Columns.Add("colStatusMhs", "STATUS STUDI")
        gridMahasiswa.Columns.Add("colStatusAkun", "STATUS")
        gridMahasiswa.Columns.Add("colDetail", "DETAIL")
        gridMahasiswa.Columns.Add("colAksi", "AKSI")

        gridMahasiswa.Columns("colNamaNim").FillWeight = 22
        gridMahasiswa.Columns("colEmail").FillWeight = 17
        gridMahasiswa.Columns("colProdiKelas").FillWeight = 19
        gridMahasiswa.Columns("colStatusMhs").FillWeight = 10
        gridMahasiswa.Columns("colStatusAkun").FillWeight = 10
        gridMahasiswa.Columns("colDetail").FillWeight = 9
        gridMahasiswa.Columns("colAksi").FillWeight = 14

        gridMahasiswa.Columns("colCheck").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        gridMahasiswa.Columns("colStatusMhs").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        gridMahasiswa.Columns("colStatusAkun").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        gridMahasiswa.Columns("colDetail").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        gridMahasiswa.Columns("colAksi").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

        GridHelper.StyleModernAccountGrid(gridMahasiswa)
        GridHelper.AutoFitHeaderWidths(gridMahasiswa)
        gridMahasiswa.Columns("colCheck").MinimumWidth = 42
        gridMahasiswa.Columns("colCheck").Width = 42
        gridMahasiswa.Columns("colDetail").MinimumWidth = 86
        gridMahasiswa.Columns("colAksi").MinimumWidth = 142

        GridHelper.AttachTwoLineCell(gridMahasiswa, "colNamaNim", "colProdiKelas")
        GridHelper.AttachDotStatusPills(gridMahasiswa, "colStatusMhs", "colStatusAkun")
        GridHelper.AttachLihatButton(gridMahasiswa, "colDetail")
        GridHelper.AttachEditDeleteButtons(gridMahasiswa, "colAksi")
    End Sub

    Private Sub SetupFilterPopup()
        Dim pnl As New Panel() With {
            .Size = New Size(256, 224),
            .BackColor = Color.White,
            .Padding = New Padding(14)
        }

        Dim lblProdi As New Label() With {
            .Text = "Program Studi",
            .Font = New Font("Segoe UI", 8.25F, FontStyle.Bold),
            .ForeColor = AppTheme.TextSecondary,
            .AutoSize = True,
            .Location = New Point(14, 12)
        }
        _cmbFilterProdi = New ComboBox() With {
            .DropDownStyle = ComboBoxStyle.DropDownList,
            .Font = New Font("Segoe UI", 9.0F),
            .Location = New Point(14, 30),
            .Size = New Size(228, 24)
        }

        Dim lblStudi As New Label() With {
            .Text = "Status Studi",
            .Font = New Font("Segoe UI", 8.25F, FontStyle.Bold),
            .ForeColor = AppTheme.TextSecondary,
            .AutoSize = True,
            .Location = New Point(14, 64)
        }
        _cmbFilterStatusStudi = New ComboBox() With {
            .DropDownStyle = ComboBoxStyle.DropDownList,
            .Font = New Font("Segoe UI", 9.0F),
            .Location = New Point(14, 82),
            .Size = New Size(228, 24)
        }
        _cmbFilterStatusStudi.Items.AddRange(New Object() {"Semua", "Aktif", "Tidak Aktif"})
        _cmbFilterStatusStudi.SelectedIndex = 0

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
                                       _cmbFilterProdi.SelectedIndex = 0
                                       _cmbFilterStatusStudi.SelectedIndex = 0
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

        pnl.Controls.AddRange({lblProdi, _cmbFilterProdi, lblStudi, _cmbFilterStatusStudi, lblAkun, _cmbFilterStatusAkun, btnReset, btnTerapkan})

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

    Private Sub PopulateProdiOptions()
        Dim prevSelected As String = If(_cmbFilterProdi.SelectedItem IsNot Nothing, _cmbFilterProdi.SelectedItem.ToString(), "Semua Program Studi")
        _cmbFilterProdi.Items.Clear()
        _cmbFilterProdi.Items.Add("Semua Program Studi")

        Dim prodis = _allData.Select(Function(m) m.NamaProdi).
            Where(Function(p) Not String.IsNullOrWhiteSpace(p) AndAlso p <> "-").
            Distinct(StringComparer.OrdinalIgnoreCase).
            OrderBy(Function(p) p).ToList()

        For Each p In prodis
            _cmbFilterProdi.Items.Add(p)
        Next

        Dim idx As Integer = _cmbFilterProdi.Items.IndexOf(prevSelected)
        _cmbFilterProdi.SelectedIndex = If(idx >= 0, idx, 0)
    End Sub

    Private Sub ApplyFilterSelection()
        _filterProdi = If(_cmbFilterProdi.SelectedIndex > 0, _cmbFilterProdi.SelectedItem.ToString(), "")
        Select Case _cmbFilterStatusStudi.SelectedIndex
            Case 1 : _filterStatusStudi = "aktif"
            Case 2 : _filterStatusStudi = "tidak_aktif"
            Case Else : _filterStatusStudi = ""
        End Select
        Select Case _cmbFilterStatusAkun.SelectedIndex
            Case 1 : _filterStatusAkun = "aktif"
            Case 2 : _filterStatusAkun = "tidak_aktif"
            Case Else : _filterStatusAkun = ""
        End Select

        Dim activeCount As Integer = 0
        If _filterProdi <> "" Then activeCount += 1
        If _filterStatusStudi <> "" Then activeCount += 1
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
            Return "Akun Mahasiswa"
        End Get
    End Property

    Public Overrides ReadOnly Property PageSubtitle As String
        Get
            Return "Kelola akun dan data mahasiswa terdaftar"
        End Get
    End Property

    Public Overrides Sub OnPageShown()
        LoadData()
    End Sub

#End Region

#Region "Muat & Render Data"

    Private Sub LoadData()
        _allData = AkunMahasiswaController.GetDaftarMahasiswa(txtCari.Text.Trim())
        PopulateProdiOptions()

        Dim aktifCount As Integer = _allData.Where(Function(m) m.StatusAkun.ToLowerInvariant() = "aktif").Count()
        lblActiveCount.Text = "JUMLAH MAHASISWA AKTIF : " & aktifCount & " AKUN"

        ApplyFilterAndRender()
    End Sub

    Private Sub ApplyFilterAndRender()
        Dim filtered As IEnumerable(Of MahasiswaDetailModel) = _allData

        If Not String.IsNullOrEmpty(_filterProdi) Then
            filtered = filtered.Where(Function(m) String.Equals(m.NamaProdi, _filterProdi, StringComparison.OrdinalIgnoreCase))
        End If
        If _filterStatusStudi = "aktif" Then
            filtered = filtered.Where(Function(m) m.StatusMahasiswa.ToLowerInvariant() = "aktif")
        ElseIf _filterStatusStudi = "tidak_aktif" Then
            filtered = filtered.Where(Function(m) m.StatusMahasiswa.ToLowerInvariant() <> "aktif")
        End If
        If _filterStatusAkun = "aktif" Then
            filtered = filtered.Where(Function(m) m.StatusAkun.ToLowerInvariant() = "aktif")
        ElseIf _filterStatusAkun = "tidak_aktif" Then
            filtered = filtered.Where(Function(m) m.StatusAkun.ToLowerInvariant() <> "aktif")
        End If

        Dim orderedList = filtered.OrderBy(Function(m) m.Nama).ToList()
        Dim totalPages As Integer = Math.Max(1, CInt(Math.Ceiling(orderedList.Count / CDbl(PageSize))))
        If _currentPage > totalPages Then _currentPage = totalPages
        If _currentPage < 1 Then _currentPage = 1

        Dim pageItems = orderedList.Skip((_currentPage - 1) * PageSize).Take(PageSize).ToList()

        _suppressCheckEvent = True
        chkPilihSemua.Checked = False
        _suppressCheckEvent = False

        gridMahasiswa.Rows.Clear()
        For Each m As MahasiswaDetailModel In pageItems
            Dim namaNim As String = m.Nama & "|NIM: " & m.Nim
            Dim prodiKelas As String = m.NamaProdi & "|" & m.NamaKelas & " • Angkatan " & m.Angkatan
            Dim rowIndex As Integer = gridMahasiswa.Rows.Add(
                False,
                namaNim,
                If(String.IsNullOrEmpty(m.Email), "-", m.Email),
                prodiKelas,
                KapitalAwal(m.StatusMahasiswa),
                m.StatusText,
                "Lihat",
                ""
            )
            gridMahasiswa.Rows(rowIndex).Tag = m
        Next

        gridMahasiswa.ClearSelection()
        paginationBar.UpdateState(_currentPage, PageSize, orderedList.Count, "mahasiswa")
    End Sub

#End Region

#Region "Operasi CRUD & Ubah Status"

    Private Sub TambahMahasiswa()
        Using dlg As New FormMahasiswa()
            If dlg.ShowDialog(FindForm()) = DialogResult.OK Then LoadData()
        End Using
    End Sub

    Private Sub EditMahasiswa(m As MahasiswaDetailModel)
        If m Is Nothing Then Return
        Using dlg As New FormMahasiswa(m)
            If dlg.ShowDialog(FindForm()) = DialogResult.OK Then LoadData()
        End Using
    End Sub

    Private Sub LihatDetailMahasiswa(m As MahasiswaDetailModel)
        If m Is Nothing Then Return
        Using dlg As New FormDetailAkun(m)
            dlg.ShowDialog(FindForm())
        End Using
    End Sub

    Private Sub HapusSatuMahasiswa(m As MahasiswaDetailModel)
        If m Is Nothing Then Return
        Dim pesan As String = "Hapus akun mahasiswa berikut?" & vbCrLf & vbCrLf &
                              m.Nim & " - " & m.Nama & vbCrLf & vbCrLf &
                              "Akun login mahasiswa ini juga akan dihapus dan tidak dapat dikembalikan."
        If Not FormHelper.Confirm(pesan, "Hapus Akun Mahasiswa") Then Return

        Dim hasil As OperationResult = AkunMahasiswaController.HapusMahasiswa(m.MahasiswaId, m.AkunId)
        If hasil.Success Then
            FormHelper.ShowInfo(hasil.Message, "Berhasil")
            LoadData()
        Else
            FormHelper.ShowError(hasil.Message, "Gagal Menghapus")
        End If
    End Sub

    Private Function GetTargetRows() As List(Of MahasiswaDetailModel)
        Dim list As New List(Of MahasiswaDetailModel)()
        For Each row As DataGridViewRow In gridMahasiswa.Rows
            Dim isChecked As Boolean = (row.Cells("colCheck").Value IsNot Nothing AndAlso Convert.ToBoolean(row.Cells("colCheck").Value))
            If isChecked Then
                Dim m = TryCast(row.Tag, MahasiswaDetailModel)
                If m IsNot Nothing Then list.Add(m)
            End If
        Next

        If list.Count = 0 AndAlso gridMahasiswa.CurrentRow IsNot Nothing AndAlso gridMahasiswa.CurrentRow.Selected Then
            Dim m = TryCast(gridMahasiswa.CurrentRow.Tag, MahasiswaDetailModel)
            If m IsNot Nothing Then list.Add(m)
        End If

        Return list
    End Function

    Private Sub UbahStatusMassal(statusBaru As String)
        Dim targets = GetTargetRows()
        If targets.Count = 0 Then
            FormHelper.ShowWarning("Centang atau pilih minimal satu akun mahasiswa pada tabel terlebih dahulu.")
            Return
        End If

        Dim labelAksi As String = If(statusBaru = "aktif", "Mengaktifkan", "Menonaktifkan")
        If Not FormHelper.Confirm(labelAksi & " " & targets.Count & " akun mahasiswa terpilih?", "Konfirmasi Ubah Status") Then Return

        Dim sukses As Integer = 0
        Dim gagalMsg As String = ""
        For Each m In targets
            Dim res = AkunMahasiswaController.ToggleStatusMahasiswa(m.MahasiswaId, m.AkunId, statusBaru)
            If res.Success Then
                sukses += 1
            ElseIf String.IsNullOrEmpty(gagalMsg) Then
                gagalMsg = res.Message
            End If
        Next

        If sukses > 0 Then
            FormHelper.ShowInfo(sukses & " akun mahasiswa berhasil diubah menjadi " & statusBaru & ".", "Status Diperbarui")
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
        TambahMahasiswa()
    End Sub

    Private Sub chkPilihSemua_CheckedChanged(sender As Object, e As EventArgs) Handles chkPilihSemua.CheckedChanged
        If _suppressCheckEvent Then Return
        For Each row As DataGridViewRow In gridMahasiswa.Rows
            row.Cells("colCheck").Value = chkPilihSemua.Checked
        Next
    End Sub

    Private Sub paginationBar_PageChanged(newPage As Integer) Handles paginationBar.PageChanged
        _currentPage = newPage
        ApplyFilterAndRender()
    End Sub

    Private Sub gridMahasiswa_CellMouseClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles gridMahasiswa.CellMouseClick
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 OrElse e.Button <> MouseButtons.Left Then Return
        Dim colName As String = gridMahasiswa.Columns(e.ColumnIndex).Name
        Dim row = gridMahasiswa.Rows(e.RowIndex)
        Dim m = TryCast(row.Tag, MahasiswaDetailModel)

        Select Case colName
            Case "colCheck"
                Dim curVal As Boolean = (row.Cells("colCheck").Value IsNot Nothing AndAlso Convert.ToBoolean(row.Cells("colCheck").Value))
                row.Cells("colCheck").Value = Not curVal
                SinkronkanPilihSemua()
            Case "colDetail"
                LihatDetailMahasiswa(m)
            Case "colAksi"
                Dim cellRect As Rectangle = gridMahasiswa.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, False)
                Dim action As String = GridHelper.GetEditDeleteAction(cellRect.Size, e.Location)
                If action = "edit" Then
                    EditMahasiswa(m)
                ElseIf action = "hapus" Then
                    HapusSatuMahasiswa(m)
                End If
        End Select
    End Sub

    Private Sub gridMahasiswa_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles gridMahasiswa.CellDoubleClick
        If e.RowIndex < 0 Then Return
        Dim colName As String = gridMahasiswa.Columns(e.ColumnIndex).Name
        If colName = "colCheck" OrElse colName = "colDetail" OrElse colName = "colAksi" Then Return
        EditMahasiswa(TryCast(gridMahasiswa.Rows(e.RowIndex).Tag, MahasiswaDetailModel))
    End Sub

    Private Sub gridMahasiswa_CellMouseEnter(sender As Object, e As DataGridViewCellEventArgs) Handles gridMahasiswa.CellMouseEnter
        If e.RowIndex >= 0 AndAlso e.ColumnIndex >= 0 Then
            Dim colName As String = gridMahasiswa.Columns(e.ColumnIndex).Name
            gridMahasiswa.Cursor = If(colName = "colCheck" OrElse colName = "colDetail" OrElse colName = "colAksi", Cursors.Hand, Cursors.Default)
        End If
    End Sub

    Private Sub gridMahasiswa_CellMouseLeave(sender As Object, e As DataGridViewCellEventArgs) Handles gridMahasiswa.CellMouseLeave
        gridMahasiswa.Cursor = Cursors.Default
    End Sub

    Private Sub SinkronkanPilihSemua()
        If gridMahasiswa.Rows.Count = 0 Then Return
        Dim allChecked As Boolean = True
        For Each r As DataGridViewRow In gridMahasiswa.Rows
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

#Region "Bantuan"

    Private Shared Function KapitalAwal(teks As String) As String
        If String.IsNullOrEmpty(teks) Then Return "-"
        Return Char.ToUpper(teks(0)) & teks.Substring(1).ToLower()
    End Function

#End Region

End Class
