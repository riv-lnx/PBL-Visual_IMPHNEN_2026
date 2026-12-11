''' <summary>
''' Dialog untuk memperbarui kelas mahasiswa secara massal saat pergantian semester.
''' Admin dapat memfilter berdasarkan Program Studi, memilih kelas asal dan kelas tujuan,
''' serta menentukan mahasiswa yang akan dipindahkan.
''' </summary>
Public Class FormPerbaruiKelasMahasiswa

#Region "Fields"

    Private _isInitializing As Boolean = True
    Private _daftarMahasiswaKelas As List(Of MahasiswaDetailModel)

#End Region

#Region "Inisialisasi"

    Public Sub New()
        InitializeComponent()
        RoundedHelper.ApplyRegion(pnlAccent, 2)
        FormHelper.SetupModernModal(Me, pnlHeader, lblJudul, lblSubjudul)
    End Sub

    Public Sub New(kelasAsalId As Long)
        Me.New()
        Tag = kelasAsalId
    End Sub

    Private Sub FormPerbaruiKelasMahasiswa_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Tambahkan jarak vertikal 12px antara cardFilter dan cardGrid
        cardGrid.Dock = DockStyle.Fill
        Dim spacer As New Panel() With {.Dock = DockStyle.Top, .Height = 12, .BackColor = Color.Transparent}
        pnlBody.Controls.Add(spacer)
        pnlBody.Controls.SetChildIndex(spacer, 1)

        SetupGrid()
        MuatPilihanDropdown()

        _isInitializing = False
        MuatMahasiswaKelasAsal()
    End Sub

    Private Sub SetupGrid()
        gridMahasiswa.Columns.Clear()

        Dim colCheck As New DataGridViewCheckBoxColumn() With {
            .Name = "colCheck",
            .HeaderText = "",
            .FillWeight = 7,
            .ReadOnly = False
        }
        gridMahasiswa.Columns.Add(colCheck)

        gridMahasiswa.Columns.Add("colNamaNim", "NAMA & NIM")
        gridMahasiswa.Columns.Add("colAngkatan", "ANGKATAN")
        gridMahasiswa.Columns.Add("colStatus", "STATUS STUDI")
        gridMahasiswa.Columns.Add("colAkun", "STATUS AKUN")

        gridMahasiswa.Columns("colNamaNim").FillWeight = 45
        gridMahasiswa.Columns("colAngkatan").FillWeight = 14
        gridMahasiswa.Columns("colStatus").FillWeight = 17
        gridMahasiswa.Columns("colAkun").FillWeight = 17

        gridMahasiswa.Columns("colAngkatan").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        gridMahasiswa.Columns("colStatus").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        gridMahasiswa.Columns("colAkun").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

        GridHelper.StyleModernAccountGrid(gridMahasiswa)
        gridMahasiswa.RowTemplate.Height = RoundedHelper.Px(gridMahasiswa, 50)
        gridMahasiswa.ReadOnly = True
        GridHelper.AttachTwoLineCell(gridMahasiswa, "colNamaNim")
        GridHelper.AttachDotStatusPills(gridMahasiswa, "colStatus", "colAkun")
    End Sub

    Private Sub MuatPilihanDropdown()
        _isInitializing = True

        Dim prodiList As New List(Of DropdownItemModel)()
        prodiList.Add(New DropdownItemModel(0, "Semua Program Studi"))
        prodiList.AddRange(DataAkademikController.GetPilihanProdi())

        cmbProdi.DisplayMember = "Value"
        cmbProdi.ValueMember = "Key"
        cmbProdi.DataSource = prodiList

        MuatPilihanKelas(0)

        If cmbKelasTujuan.Items.Count = 0 Then
            FormHelper.ShowWarning("Belum ada data Kelas di database." & vbCrLf &
                                   "Silakan tambahkan data Kelas pada menu Data Akademik terlebih dahulu.", "Data Kelas Belum Ada")
            BeginInvoke(New Action(Sub() Me.Close()))
            Return
        End If

        If Tag IsNot Nothing AndAlso TypeOf Tag Is Long Then
            Dim targetId As Long = CLng(Tag)
            If targetId > 0 Then FormHelper.SetSelectedId(cmbKelasAsal, targetId)
        End If
    End Sub

    Private Sub MuatPilihanKelas(prodiId As Long)
        Dim listKelas As List(Of DropdownItemModel) = If(prodiId > 0,
            DataAkademikController.GetPilihanKelasByProdi(prodiId),
            DataAkademikController.GetPilihanKelas())

        cmbKelasAsal.DisplayMember = "Value"
        cmbKelasAsal.ValueMember = "Key"
        cmbKelasAsal.DataSource = New List(Of DropdownItemModel)(listKelas)

        cmbKelasTujuan.DisplayMember = "Value"
        cmbKelasTujuan.ValueMember = "Key"
        cmbKelasTujuan.DataSource = New List(Of DropdownItemModel)(listKelas)

        If cmbKelasTujuan.Items.Count > 1 Then
            cmbKelasTujuan.SelectedIndex = 1
        End If
    End Sub

#End Region

#Region "Muat Data Mahasiswa"

    Private Sub MuatMahasiswaKelasAsal()
        If _isInitializing Then Return
        Dim kelasId As Long = FormHelper.GetSelectedId(cmbKelasAsal)
        gridMahasiswa.Rows.Clear()

        If kelasId <= 0 Then
            PerbaruiRingkasan()
            Return
        End If

        Dim semuaMhs = AkunMahasiswaController.GetDaftarMahasiswa()
        _daftarMahasiswaKelas = semuaMhs.Where(Function(m) m.KelasId = kelasId).ToList()

        For Each m In _daftarMahasiswaKelas
            Dim rowIndex As Integer = gridMahasiswa.Rows.Add(
                True,
                m.Nama & "|NIM: " & m.Nim,
                m.Angkatan.ToString(),
                KapitalAwal(m.StatusMahasiswa),
                m.StatusText
            )
            gridMahasiswa.Rows(rowIndex).Tag = m
        Next

        gridMahasiswa.ClearSelection()
        PerbaruiRingkasan()
    End Sub

    Private Sub PerbaruiRingkasan()
        Dim total As Integer = gridMahasiswa.Rows.Count
        Dim terpilih As Integer = 0
        For Each row As DataGridViewRow In gridMahasiswa.Rows
            If Convert.ToBoolean(row.Cells("colCheck").Value) Then
                terpilih += 1
            End If
        Next

        Dim namaKelasTujuan As String = If(cmbKelasTujuan.Text, "-")
        lblRingkasan.Text = String.Format("{0} dari {1} mahasiswa dipilih untuk dipindahkan ke {2}.", terpilih, total, namaKelasTujuan)
    End Sub

    Private Shared Function KapitalAwal(teks As String) As String
        If String.IsNullOrEmpty(teks) Then Return "-"
        Return Char.ToUpper(teks(0)) & teks.Substring(1).ToLower()
    End Function

#End Region

#Region "Aksi Pilihan Checkbox & Filter"

    Private Sub cmbProdi_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbProdi.SelectedIndexChanged
        If _isInitializing Then Return
        _isInitializing = True
        Dim prodiId As Long = FormHelper.GetSelectedId(cmbProdi)
        MuatPilihanKelas(prodiId)
        _isInitializing = False
        MuatMahasiswaKelasAsal()
    End Sub

    Private Sub btnPilihSemua_Click(sender As Object, e As EventArgs) Handles btnPilihSemua.Click
        For Each row As DataGridViewRow In gridMahasiswa.Rows
            row.Cells("colCheck").Value = True
        Next
        PerbaruiRingkasan()
    End Sub

    Private Sub btnBatalPilih_Click(sender As Object, e As EventArgs) Handles btnBatalPilih.Click
        For Each row As DataGridViewRow In gridMahasiswa.Rows
            row.Cells("colCheck").Value = False
        Next
        PerbaruiRingkasan()
    End Sub

    Private Sub gridMahasiswa_CellMouseClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles gridMahasiswa.CellMouseClick
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 OrElse e.Button <> MouseButtons.Left Then Return
        If gridMahasiswa.Columns(e.ColumnIndex).Name = "colCheck" Then
            Dim cur As Boolean = Convert.ToBoolean(gridMahasiswa.Rows(e.RowIndex).Cells("colCheck").Value)
            gridMahasiswa.Rows(e.RowIndex).Cells("colCheck").Value = Not cur
            PerbaruiRingkasan()
        End If
    End Sub

    Private Sub cmbKelasAsal_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbKelasAsal.SelectedIndexChanged
        MuatMahasiswaKelasAsal()
    End Sub

    Private Sub cmbKelasTujuan_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbKelasTujuan.SelectedIndexChanged
        If _isInitializing Then Return
        PerbaruiRingkasan()
    End Sub

#End Region

#Region "Simpan / Terapkan"

    Private Sub btnTerapkan_Click(sender As Object, e As EventArgs) Handles btnTerapkan.Click
        Dim kelasAsalId As Long = FormHelper.GetSelectedId(cmbKelasAsal)
        Dim kelasTujuanId As Long = FormHelper.GetSelectedId(cmbKelasTujuan)

        If kelasAsalId <= 0 OrElse kelasTujuanId <= 0 Then
            FormHelper.ShowWarning("Pilih kelas asal dan kelas semester baru tujuan.")
            Return
        End If

        If kelasAsalId = kelasTujuanId Then
            FormHelper.ShowWarning("Kelas semester baru tujuan tidak boleh sama dengan kelas asal.")
            Return
        End If

        Dim idsTerpilih As New List(Of Long)()
        For Each row As DataGridViewRow In gridMahasiswa.Rows
            If Convert.ToBoolean(row.Cells("colCheck").Value) Then
                Dim m = TryCast(row.Tag, MahasiswaDetailModel)
                If m IsNot Nothing Then idsTerpilih.Add(m.MahasiswaId)
            End If
        Next

        If idsTerpilih.Count = 0 Then
            FormHelper.ShowWarning("Pilih minimal satu mahasiswa yang akan diperbarui kelasnya.")
            Return
        End If

        Dim namaAsal As String = cmbKelasAsal.Text
        Dim namaTujuan As String = cmbKelasTujuan.Text
        Dim pesan As String = "Perbarui kelas untuk pergantian semester?" & vbCrLf & vbCrLf &
                              idsTerpilih.Count & " mahasiswa akan dipindahkan:" & vbCrLf &
                              "Dari: " & namaAsal & vbCrLf &
                              "Ke: " & namaTujuan & vbCrLf & vbCrLf &
                              "Data kelas mahasiswa akan segera diperbarui."

        If Not FormHelper.Confirm(pesan, "Konfirmasi Pergantian Semester") Then Return

        Dim hasil = AkunMahasiswaController.PerbaruiKelasMahasiswa(idsTerpilih, kelasTujuanId)
        If hasil.Success Then
            FormHelper.ShowInfo(hasil.Message, "Berhasil")
            DialogResult = DialogResult.OK
            Close()
        Else
            FormHelper.ShowError(hasil.Message, "Gagal Memperbarui Kelas")
        End If
    End Sub

    Private Sub btnBatal_Click(sender As Object, e As EventArgs) Handles btnBatal.Click
        DialogResult = DialogResult.Cancel
        Close()
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        DialogResult = DialogResult.Cancel
        Close()
    End Sub

#End Region

End Class
