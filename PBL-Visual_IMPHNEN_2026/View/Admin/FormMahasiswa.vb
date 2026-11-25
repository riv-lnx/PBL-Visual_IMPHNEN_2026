Imports System.Runtime.InteropServices

''' <summary>
''' Dialog Tambah / Edit akun mahasiswa bergaya modal modern dengan card terstruktur,
''' pilihan status radio-card, dan generasi NIM/Email/Password otomatis.
''' </summary>
Public Class FormMahasiswa

#Region "Win32 Drag Support"

    <DllImport("user32.dll")>
    Private Shared Function ReleaseCapture() As Boolean
    End Function

    <DllImport("user32.dll")>
    Private Shared Function SendMessage(hWnd As IntPtr, msg As Integer, wParam As Integer, lParam As Integer) As IntPtr
    End Function

    Private Const WM_NCLBUTTONDOWN As Integer = &HA1
    Private Const HTCAPTION As Integer = 2

#End Region

#Region "Fields / State"

    Private ReadOnly _dataLama As MahasiswaDetailModel
    Private ReadOnly _isNew As Boolean
    Private _isInitializing As Boolean = True
    Private _isAutoNim As Boolean = True
    Private _isAutoEmail As Boolean = True

    Private ReadOnly _statusMhsDb As String() = {"aktif", "cuti", "lulus", "nonaktif"}

#End Region

#Region "Konstruktor & Inisialisasi"

    Public Sub New()
        Me.New(Nothing)
    End Sub

    Public Sub New(data As MahasiswaDetailModel)
        InitializeComponent()

        _dataLama = data
        _isNew = (data Is Nothing)

        RoundedHelper.ApplyRegion(pnlAccent, 2)
        RoundedHelper.ApplyRegion(lblBadge1, 6)
        RoundedHelper.ApplyRegion(lblBadge2, 6)

        txtNim.InnerTextBox.MaxLength = 20
        txtNama.InnerTextBox.MaxLength = 100
        txtEmail.InnerTextBox.MaxLength = 100
        txtPassword.InnerTextBox.MaxLength = 50
        AddHandler txtNim.InnerTextBox.KeyPress, AddressOf txtNim_KeyPress

        AddHandler pnlHeader.MouseDown, AddressOf Header_MouseDown
        AddHandler lblJudul.MouseDown, AddressOf Header_MouseDown
        AddHandler lblSubjudul.MouseDown, AddressOf Header_MouseDown

        KeyPreview = True
        AddHandler Me.KeyDown, Sub(s, e)
                                   If e.KeyCode = Keys.Escape Then
                                       DialogResult = DialogResult.Cancel
                                       Close()
                                   End If
                               End Sub
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)
        Using pen As New Pen(Color.FromArgb(203, 213, 225), 1)
            e.Graphics.DrawRectangle(pen, 0, 0, ClientSize.Width - 1, ClientSize.Height - 1)
        End Using
    End Sub

    Private Sub FormMahasiswa_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        _isInitializing = True
        IsiPilihanDropdown()

        If _isNew AndAlso cmbProdi.Items.Count = 0 Then
            FormHelper.ShowWarning("Data Program Studi belum ada di database." & vbCrLf &
                                   "Silakan pastikan data Jurusan dan Program Studi sudah tersedia pada Data Akademik.", "Data Belum Lengkap")
            BeginInvoke(New Action(Sub() Me.Close()))
            Return
        End If

        If _isNew Then
            SiapkanModeTambah()
        Else
            SiapkanModeEdit(_dataLama)
        End If

        _isInitializing = False
        txtNama.Focus()
    End Sub

    Private Sub FormMahasiswa_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        If Not _isNew AndAlso _dataLama IsNot Nothing Then
            If _dataLama.ProgramStudiId > 0 Then
                FormHelper.SetSelectedId(cmbProdi, _dataLama.ProgramStudiId)
            End If
            If _dataLama.KelasId > 0 Then
                FormHelper.SetSelectedId(cmbKelas, _dataLama.KelasId)
            End If
        End If
    End Sub

    Private Sub IsiPilihanDropdown()
        cmbJurusan.DisplayMember = "Value"
        cmbJurusan.ValueMember = "Key"
        cmbJurusan.DataSource = DataAkademikController.GetPilihanJurusan()

        cmbJalur.Items.Clear()
        cmbJalur.Items.Add("1 - Reguler (SNBP / SNBT)")
        cmbJalur.Items.Add("2 - Mandiri (SIMAK PNJ)")
        cmbJalur.Items.Add("3 - Kerjasama / Lainnya")
        cmbJalur.Items.Add("4 - Alih Jenjang / Fast Track")
        cmbJalur.SelectedIndex = 0

        PerbaruiPilihanProdi()
        PerbaruiPilihanKelas()
    End Sub

    Private Sub PerbaruiPilihanProdi()
        Dim jurusanId As Long = FormHelper.GetSelectedId(cmbJurusan)
        Dim listProdi = If(jurusanId > 0, DataAkademikController.GetPilihanProdiByJurusan(jurusanId), DataAkademikController.GetPilihanProdi())
        cmbProdi.DisplayMember = "Value"
        cmbProdi.ValueMember = "Key"
        cmbProdi.DataSource = listProdi
    End Sub

    Private Sub PerbaruiPilihanKelas()
        Dim prodiId As Long = FormHelper.GetSelectedId(cmbProdi)
        Dim listKelas = DataAkademikController.GetPilihanKelasByProdi(prodiId)
        cmbKelas.DisplayMember = "Value"
        cmbKelas.ValueMember = "Key"
        cmbKelas.DataSource = listKelas
    End Sub

    Private Sub GenerateNimOtomatis()
        Dim prodiId As Long = FormHelper.GetSelectedId(cmbProdi)
        Dim angkatan As Integer = CInt(numAngkatan.Value)
        Dim jalurKode As String = (cmbJalur.SelectedIndex + 1).ToString()

        If prodiId > 0 Then
            Dim nimBaru As String = AkunMahasiswaController.GenerateNimMahasiswa(prodiId, angkatan, jalurKode)
            txtNim.Text = nimBaru
        End If
    End Sub

    Private Sub GenerateEmailOtomatis()
        Dim nama As String = txtNama.Text.Trim()
        Dim jurusanId As Long = FormHelper.GetSelectedId(cmbJurusan)
        Dim angkatan As Integer = CInt(numAngkatan.Value)
        If nama.Length > 0 Then
            Dim emailBaru As String = AkunMahasiswaController.GenerateEmailMahasiswa(nama, jurusanId, angkatan, cmbJurusan.Text)
            If Not String.IsNullOrEmpty(emailBaru) Then
                txtEmail.Text = emailBaru
            End If
        End If
    End Sub

    Private Sub GeneratePasswordOtomatis()
        Dim passBaru As String = PasswordHelper.GeneratePasswordMahasiswa(8)
        txtPassword.Text = passBaru
        txtPassword.PasswordRevealed = True
    End Sub

    Private Sub SiapkanModeTambah()
        Text = "Formulir Tambah Akun Mahasiswa"
        lblJudul.Text = "Formulir Tambah Akun Mahasiswa"
        lblSubjudul.Text = "Sistem EDOM PNJ • Kelola Data & Akun Terdaftar"
        btnSimpan.Text = "Simpan Data Mahasiswa"
        numAngkatan.Value = Math.Min(numAngkatan.Maximum, Date.Today.Year)
        cmbStatusMhs.SelectedIndex = 0
        statusAkun.SelectedStatus = "aktif"

        _isAutoNim = True
        _isAutoEmail = True
        GenerateNimOtomatis()
        GeneratePasswordOtomatis()
        lblInfoPassword.Text = "Password otomatis 8-digit telah dibuat. Anda dapat menyalin atau mengubahnya."
    End Sub

    Private Sub SiapkanModeEdit(data As MahasiswaDetailModel)
        Text = "Formulir Edit Akun Mahasiswa"
        lblJudul.Text = "Formulir Edit Akun Mahasiswa"
        lblSubjudul.Text = "Mengubah data " & data.Nim & " • " & data.Nama
        btnSimpan.Text = "Perbarui Data Mahasiswa"

        Dim targetJurusanId As Long = data.JurusanId
        If targetJurusanId <= 0 AndAlso data.ProgramStudiId > 0 Then
            Try
                Dim dtProdi = ProgramStudiModel.GetById(data.ProgramStudiId)
                If dtProdi.Rows.Count > 0 Then
                    targetJurusanId = Convert.ToInt64(dtProdi.Rows(0)("jurusan_id"))
                End If
            Catch
            End Try
        End If

        If targetJurusanId > 0 Then FormHelper.SetSelectedId(cmbJurusan, targetJurusanId)
        PerbaruiPilihanProdi()
        FormHelper.SetSelectedId(cmbProdi, data.ProgramStudiId)
        PerbaruiPilihanKelas()
        FormHelper.SetSelectedId(cmbKelas, data.KelasId)
        numAngkatan.Value = Math.Max(numAngkatan.Minimum, Math.Min(numAngkatan.Maximum, data.Angkatan))

        If data.Nim.Length >= 6 Then
            Dim c As Char = data.Nim(5)
            Select Case c
                Case "1"c : cmbJalur.SelectedIndex = 0
                Case "2"c : cmbJalur.SelectedIndex = 1
                Case "3"c : cmbJalur.SelectedIndex = 2
                Case "4"c : cmbJalur.SelectedIndex = 3
                Case Else : cmbJalur.SelectedIndex = 0
            End Select
        End If

        txtNim.Text = data.Nim
        txtNama.Text = data.Nama
        txtEmail.Text = data.Email
        txtPassword.Text = ""
        txtPassword.PasswordRevealed = False
        cmbStatusMhs.SelectedIndex = Math.Max(0, Array.IndexOf(_statusMhsDb, data.StatusMahasiswa.ToLower()))
        statusAkun.SelectedStatus = data.StatusAkun
        lblInfoPassword.Text = "Kosongkan bila password tidak diubah, atau klik Auto Pass."

        _isAutoNim = False
        _isAutoEmail = False
    End Sub

#End Region

#Region "Simpan"

    Private Function BacaIsianForm() As MahasiswaDetailModel
        Return New MahasiswaDetailModel With {
            .MahasiswaId = If(_isNew, 0, _dataLama.MahasiswaId),
            .AkunId = If(_isNew, 0, _dataLama.AkunId),
            .Nim = txtNim.Text.Trim(),
            .Nama = txtNama.Text.Trim(),
            .Email = txtEmail.Text.Trim(),
            .Password = txtPassword.Text,
            .JurusanId = FormHelper.GetSelectedId(cmbJurusan),
            .NamaJurusan = cmbJurusan.Text,
            .ProgramStudiId = FormHelper.GetSelectedId(cmbProdi),
            .NamaProdi = cmbProdi.Text,
            .KelasId = FormHelper.GetSelectedId(cmbKelas),
            .NamaKelas = cmbKelas.Text,
            .Angkatan = CInt(numAngkatan.Value),
            .StatusMahasiswa = _statusMhsDb(Math.Max(0, cmbStatusMhs.SelectedIndex)),
            .StatusAkun = statusAkun.SelectedStatus
        }
    End Function

    Private Sub Simpan()
        Dim hasil As OperationResult = AkunMahasiswaController.SimpanMahasiswa(BacaIsianForm(), _isNew)

        If hasil.Success Then
            FormHelper.ShowInfo(hasil.Message, "Berhasil")
            DialogResult = DialogResult.OK
            Close()
        Else
            FormHelper.ShowWarning(hasil.Message, "Data Belum Valid")
        End If
    End Sub

#End Region

#Region "Event Handlers"

    Private Sub Header_MouseDown(sender As Object, e As MouseEventArgs)
        If e.Button = MouseButtons.Left Then
            ReleaseCapture()
            SendMessage(Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0)
        End If
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        DialogResult = DialogResult.Cancel
        Close()
    End Sub

    Private Sub cmbJurusan_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbJurusan.SelectedIndexChanged
        If Not _isInitializing Then
            PerbaruiPilihanProdi()
            PerbaruiPilihanKelas()
            If _isNew AndAlso _isAutoNim Then GenerateNimOtomatis()
            If _isNew AndAlso _isAutoEmail Then GenerateEmailOtomatis()
        End If
    End Sub

    Private Sub cmbProdi_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbProdi.SelectedIndexChanged
        If Not _isInitializing Then
            PerbaruiPilihanKelas()
            If _isNew AndAlso _isAutoNim Then GenerateNimOtomatis()
        End If
    End Sub

    Private Sub numAngkatan_ValueChanged(sender As Object, e As EventArgs) Handles numAngkatan.ValueChanged
        If Not _isInitializing AndAlso _isNew Then
            If _isAutoNim Then GenerateNimOtomatis()
            If _isAutoEmail Then GenerateEmailOtomatis()
        End If
    End Sub

    Private Sub cmbJalur_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbJalur.SelectedIndexChanged
        If Not _isInitializing AndAlso _isNew AndAlso _isAutoNim Then
            GenerateNimOtomatis()
        End If
    End Sub

    Private Sub txtNama_TextChanged(sender As Object, e As EventArgs) Handles txtNama.TextChanged
        If Not _isInitializing AndAlso _isNew AndAlso _isAutoEmail Then
            GenerateEmailOtomatis()
        End If
    End Sub

    Private Sub btnGenerateNim_Click(sender As Object, e As EventArgs) Handles btnGenerateNim.Click
        GenerateNimOtomatis()
        _isAutoNim = True
    End Sub

    Private Sub txtNim_TextChanged(sender As Object, e As EventArgs) Handles txtNim.TextChanged
        If ActiveControl Is txtNim OrElse txtNim.InnerTextBox.Focused Then
            _isAutoNim = False
        End If
    End Sub

    Private Sub btnGenerateEmail_Click(sender As Object, e As EventArgs) Handles btnGenerateEmail.Click
        GenerateEmailOtomatis()
        _isAutoEmail = True
    End Sub

    Private Sub txtEmail_TextChanged(sender As Object, e As EventArgs) Handles txtEmail.TextChanged
        If ActiveControl Is txtEmail OrElse txtEmail.InnerTextBox.Focused Then
            _isAutoEmail = False
        End If
    End Sub

    Private Sub btnGeneratePassword_Click(sender As Object, e As EventArgs) Handles btnGeneratePassword.Click
        GeneratePasswordOtomatis()
        lblInfoPassword.Text = "Password baru 8-digit berhasil di-generate."
    End Sub

    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        Simpan()
    End Sub

    Private Sub btnBatal_Click(sender As Object, e As EventArgs) Handles btnBatal.Click
        DialogResult = DialogResult.Cancel
        Close()
    End Sub

    Private Sub txtNim_KeyPress(sender As Object, e As KeyPressEventArgs)
        If Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsDigit(e.KeyChar) Then e.Handled = True
    End Sub

#End Region

End Class
