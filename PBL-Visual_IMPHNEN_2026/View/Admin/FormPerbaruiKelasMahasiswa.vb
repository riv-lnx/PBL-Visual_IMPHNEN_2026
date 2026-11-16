''' <summary>
''' Dialog untuk memperbarui kelas mahasiswa secara massal saat pergantian semester.
''' Admin dapat memilih kelas asal, kelas semester baru tujuan, dan memilih mahasiswa yang akan dipindahkan.
''' </summary>
Public Class FormPerbaruiKelasMahasiswa

#Region "Fields"

    Private _isInitializing As Boolean = True
    Private _daftarMahasiswaKelas As List(Of MahasiswaDetailModel)

#End Region

#Region "Inisialisasi"

    Public Sub New()
        InitializeComponent()
    End Sub

    Public Sub New(kelasAsalId As Long)
        Me.New()
        Tag = kelasAsalId
    End Sub

    Private Sub FormPerbaruiKelasMahasiswa_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        SetupGrid()
        MuatPilihanDropdown()

        _isInitializing = False
        MuatMahasiswaKelasAsal()
    End Sub

    Private Sub SetupGrid()
        GridHelper.StyleGrid(gridMahasiswa)

        ' Biarkan grid bisa diedit khusus checkbox
        gridMahasiswa.ReadOnly = False

        Dim colCheck As New DataGridViewCheckBoxColumn() With {
            .Name = "colCheck",
            .HeaderText = "[v]",
            .FillWeight = 8,
            .ReadOnly = False
        }
        gridMahasiswa.Columns.Add(colCheck)

        Dim colNim As New DataGridViewTextBoxColumn() With {
            .Name = "colNim",
            .HeaderText = "NIM",
            .FillWeight = 18,
            .ReadOnly = True
        }
        gridMahasiswa.Columns.Add(colNim)

        Dim colNama As New DataGridViewTextBoxColumn() With {
            .Name = "colNama",
            .HeaderText = "Nama Lengkap",
            .FillWeight = 36,
            .ReadOnly = True
        }
        gridMahasiswa.Columns.Add(colNama)

        Dim colAngkatan As New DataGridViewTextBoxColumn() With {
            .Name = "colAngkatan",
            .HeaderText = "Angkatan",
            .FillWeight = 14,
            .ReadOnly = True
        }
        gridMahasiswa.Columns.Add(colAngkatan)

        Dim colStatus As New DataGridViewTextBoxColumn() With {
            .Name = "colStatus",
            .HeaderText = "Status Studi",
            .FillWeight = 16,
            .ReadOnly = True
        }
        gridMahasiswa.Columns.Add(colStatus)

        Dim colAkun As New DataGridViewTextBoxColumn() With {
            .Name = "colAkun",
            .HeaderText = "Status Akun",
            .FillWeight = 14,
            .ReadOnly = True
        }
        gridMahasiswa.Columns.Add(colAkun)
    End Sub

    Private Sub MuatPilihanDropdown()
        _isInitializing = True

        ' Program Studi
        cmbProdi.DisplayMember = "Value"
        cmbProdi.ValueMember = "Key"
        cmbProdi.DataSource = DataAkademikController.GetPilihanProdi()

        ' Kelas Asal
        cmbKelasAsal.DisplayMember = "Value"
        cmbKelasAsal.ValueMember = "Key"
        cmbKelasAsal.DataSource = DataAkademikController.GetPilihanKelas()

        ' Kelas Tujuan (Semester Baru)
        Dim listTujuan = DataAkademikController.GetPilihanKelas()
        If listTujuan.Count = 0 Then
            FormHelper.ShowWarning("Belum ada data Kelas di database." & vbCrLf &
                                   "Silakan tambahkan data Kelas pada menu Data Akademik terlebih dahulu.", "Data Kelas Belum Ada")
            BeginInvoke(New Action(Sub() Me.Close()))
            Return
        End If
        cmbKelasTujuan.DisplayMember = "Value"
        cmbKelasTujuan.ValueMember = "Key"
        cmbKelasTujuan.DataSource = New List(Of DropdownItemModel)(listTujuan)

        If Tag IsNot Nothing AndAlso TypeOf Tag Is Long Then
            Dim targetId As Long = CLng(Tag)
            If targetId > 0 Then FormHelper.SetSelectedId(cmbKelasAsal, targetId)
        End If

        If cmbKelasTujuan.Items.Count > 1 Then
            ' Set default kelas tujuan berbeda dengan kelas asal
            cmbKelasTujuan.SelectedIndex = Math.Min(1, cmbKelasTujuan.Items.Count - 1)
        End If
    End Sub

#End Region

#Region "Muat Data Mahasiswa"

    Private Sub MuatMahasiswaKelasAsal()
        If _isInitializing Then Return
        Dim kelasId As Long = FormHelper.GetSelectedId(cmbKelasAsal)
        If kelasId <= 0 Then Return
        Dim semuaMhs = AkunMahasiswaController.GetDaftarMahasiswa()

        _daftarMahasiswaKelas = semuaMhs.Where(Function(m) m.KelasId = kelasId).ToList()

        gridMahasiswa.Rows.Clear()
        For Each m In _daftarMahasiswaKelas
            Dim rowIndex As Integer = gridMahasiswa.Rows.Add(
                True,
                m.Nim,
                m.Nama,
                m.Angkatan.ToString(),
                KapitalAwal(m.StatusMahasiswa),
                m.StatusText
            )
            gridMahasiswa.Rows(rowIndex).Tag = m
            If m.StatusAkun.ToLower() <> "aktif" Then
                gridMahasiswa.Rows(rowIndex).DefaultCellStyle.ForeColor = AppTheme.Danger
            End If
        Next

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

        Dim namaKelasAsal As String = If(cmbKelasAsal.Text, "")
        Dim namaKelasTujuan As String = If(cmbKelasTujuan.Text, "")
        lblRingkasan.Text = terpilih & " dari " & total & " mahasiswa dipilih untuk dipindahkan ke kelas " & namaKelasTujuan & "."
    End Sub

    Private Shared Function KapitalAwal(teks As String) As String
        If String.IsNullOrEmpty(teks) Then Return "-"
        Return Char.ToUpper(teks(0)) & teks.Substring(1).ToLower()
    End Function

#End Region

#Region "Aksi Pilihan Checkbox"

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

    Private Sub gridMahasiswa_CellValueChanged(sender As Object, e As DataGridViewCellEventArgs) Handles gridMahasiswa.CellValueChanged
        If e.RowIndex >= 0 AndAlso e.ColumnIndex = 0 Then
            PerbaruiRingkasan()
        End If
    End Sub

    Private Sub gridMahasiswa_CurrentCellDirtyStateChanged(sender As Object, e As EventArgs) Handles gridMahasiswa.CurrentCellDirtyStateChanged
        If gridMahasiswa.IsCurrentCellDirty Then
            gridMahasiswa.CommitEdit(DataGridViewDataErrorContexts.Commit)
        End If
    End Sub

    Private Sub cmbKelasAsal_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbKelasAsal.SelectedIndexChanged
        MuatMahasiswaKelasAsal()
    End Sub

    Private Sub cmbKelasTujuan_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbKelasTujuan.SelectedIndexChanged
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

#End Region

End Class
