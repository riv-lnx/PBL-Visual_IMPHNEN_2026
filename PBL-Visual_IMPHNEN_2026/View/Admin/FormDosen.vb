''' <summary>
''' Dialog Tambah / Edit akun dosen.
'''   New FormDosen()          -> mode Tambah
'''   New FormDosen(data)      -> mode Edit (data tidak diubah langsung; perubahan dikirim lewat model baru)
''' Mengembalikan DialogResult.OK bila data berhasil disimpan.
''' Mendukung pemetaan Jurusan dan Program Studi untuk setiap Dosen.
''' </summary>
Public Class FormDosen

#Region "Fields / State"

    Private ReadOnly _dataLama As DosenDetailModel
    Private ReadOnly _isNew As Boolean
    Private _isInitializing As Boolean = True
    Private _isAutoEmail As Boolean = True

    ' Urutan item ComboBox status = urutan nilai di database
    Private ReadOnly _statusAkunDb As String() = {"aktif", "nonaktif"}

#End Region

#Region "Konstruktor & Inisialisasi"

    Public Sub New()
        Me.New(Nothing)
    End Sub

    Public Sub New(data As DosenDetailModel)
        InitializeComponent()

        _dataLama = data
        _isNew = (data Is Nothing)
    End Sub

    Private Sub FormDosen_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        _isInitializing = True

        ' Muat daftar Jurusan resmi PNJ
        cmbJurusan.DisplayMember = "Value"
        cmbJurusan.ValueMember = "Key"
        cmbJurusan.DataSource = DataAkademikController.GetPilihanJurusan()

        If _isNew Then
            SiapkanModeTambah()
        Else
            SiapkanModeEdit(_dataLama)
        End If

        _isInitializing = False
        txtNip.Select()
    End Sub

    Private Sub FormDosen_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        If Not _isNew AndAlso _dataLama IsNot Nothing Then
            Dim targetJurusanId As Long = _dataLama.JurusanId
            If targetJurusanId > 0 Then
                FormHelper.SetSelectedId(cmbJurusan, targetJurusanId)
                PerbaruiPilihanProdi(targetJurusanId)
            End If
            If _dataLama.ProgramStudiId > 0 Then
                FormHelper.SetSelectedId(cmbProdi, _dataLama.ProgramStudiId)
            End If
        End If
    End Sub

    Private Sub PerbaruiPilihanProdi(Optional customJurusanId As Long = 0)
        Dim jurusanId As Long = If(customJurusanId > 0, customJurusanId, FormHelper.GetSelectedId(cmbJurusan))
        Dim listProdi = DataAkademikController.GetPilihanProdiByJurusan(jurusanId)
        cmbProdi.DisplayMember = "Value"
        cmbProdi.ValueMember = "Key"
        cmbProdi.DataSource = listProdi
    End Sub

    Private Sub GenerateEmailOtomatis()
        Dim nama As String = txtNama.Text.Trim()
        Dim jurusanId As Long = FormHelper.GetSelectedId(cmbJurusan)
        If nama.Length > 0 Then
            Dim emailBaru As String = AkunDosenController.GenerateEmailDosen(nama, jurusanId, cmbJurusan.Text)
            If Not String.IsNullOrEmpty(emailBaru) Then
                txtEmail.Text = emailBaru
            End If
        End If
    End Sub

    Private Sub GeneratePasswordOtomatis()
        Dim passBaru As String = PasswordHelper.GeneratePasswordDosen(10)
        txtPassword.Text = passBaru
        txtPassword.UseSystemPasswordChar = False
    End Sub

    Private Sub SiapkanModeTambah()
        Text = "Tambah Dosen"
        lblJudul.Text = "Tambah Dosen"
        lblSubjudul.Text = "NIP dipakai sebagai username, email resmi PNJ dan password dibuat otomatis."
        cmbStatusAkun.SelectedIndex = 0

        _isAutoEmail = True
        If cmbJurusan.Items.Count > 0 Then
            cmbJurusan.SelectedIndex = 0
            PerbaruiPilihanProdi()
        End If

        GeneratePasswordOtomatis()
        lblInfoPassword.Text = "Password acak 10-digit telah dibuat otomatis untuk dosen baru."
    End Sub

    Private Sub SiapkanModeEdit(data As DosenDetailModel)
        Text = "Edit Dosen"
        lblJudul.Text = "Edit Dosen"
        lblSubjudul.Text = "Mengubah data " & data.Nip & " - " & data.Nama

        txtNip.Text = data.Nip
        txtNama.Text = data.Nama
        txtEmail.Text = data.Email
        txtPassword.Text = ""
        txtPassword.UseSystemPasswordChar = True
        lblInfoPassword.Text = "Kosongkan bila password tidak ingin diubah, atau klik Auto Pass untuk membuat password baru."

        ' Deteksi jurusan dari model atau inferensi kode/domain email dosen (contoh: @tik.pnj.ac.id -> TIK)
        Dim targetJurusanId As Long = data.JurusanId
        If targetJurusanId <= 0 AndAlso Not String.IsNullOrEmpty(data.KodeJurusan) Then
            For Each obj In cmbJurusan.Items
                Dim item As DropdownItemModel = TryCast(obj, DropdownItemModel)
                If item IsNot Nothing AndAlso item.Value.StartsWith(data.KodeJurusan & " -", StringComparison.OrdinalIgnoreCase) Then
                    targetJurusanId = item.Key
                    Exit For
                End If
            Next
        End If

        If targetJurusanId <= 0 AndAlso Not String.IsNullOrEmpty(data.Email) Then
            Dim inferredCode = EmailHelper.CleanJurusanCode(data.Email)
            For Each obj In cmbJurusan.Items
                Dim item As DropdownItemModel = TryCast(obj, DropdownItemModel)
                If item IsNot Nothing AndAlso EmailHelper.CleanJurusanCode(item.Value) = inferredCode Then
                    targetJurusanId = item.Key
                    Exit For
                End If
            Next
        End If

        If targetJurusanId > 0 Then
            FormHelper.SetSelectedId(cmbJurusan, targetJurusanId)
            PerbaruiPilihanProdi(targetJurusanId)
        Else
            PerbaruiPilihanProdi()
        End If

        If data.ProgramStudiId > 0 Then
            FormHelper.SetSelectedId(cmbProdi, data.ProgramStudiId)
        End If

        cmbStatusAkun.SelectedIndex = Math.Max(0, Array.IndexOf(_statusAkunDb, data.StatusAkun.ToLower()))
        lblInfoPassword.Text = "Kosongkan bila password tidak ingin diubah."

        _isAutoEmail = False
    End Sub

#End Region

#Region "Simpan"

    ''' <summary>Menyusun model dari isian form (data lama tidak diubah sampai simpan berhasil).</summary>
    Private Function BacaIsianForm() As DosenDetailModel
        Return New DosenDetailModel With {
            .DosenId = If(_isNew, 0, _dataLama.DosenId),
            .AkunId = If(_isNew, 0, _dataLama.AkunId),
            .Nip = txtNip.Text.Trim(),
            .Nama = txtNama.Text.Trim(),
            .JurusanId = FormHelper.GetSelectedId(cmbJurusan),
            .NamaJurusan = cmbJurusan.Text,
            .KodeJurusan = EmailHelper.CleanJurusanCode(cmbJurusan.Text).ToUpperInvariant(),
            .ProgramStudiId = FormHelper.GetSelectedId(cmbProdi),
            .NamaProdi = cmbProdi.Text,
            .Email = txtEmail.Text.Trim(),
            .Password = txtPassword.Text,
            .StatusAkun = _statusAkunDb(Math.Max(0, cmbStatusAkun.SelectedIndex))
        }
    End Function

    Private Sub Simpan()
        Dim jurusanId As Long = FormHelper.GetSelectedId(cmbJurusan)
        If jurusanId <= 0 Then
            FormHelper.ShowWarning("Jurusan dosen wajib dipilih.")
            cmbJurusan.Focus()
            Return
        End If

        Dim prodiId As Long = FormHelper.GetSelectedId(cmbProdi)
        If prodiId <= 0 Then
            FormHelper.ShowWarning("Program studi asal dosen wajib dipilih.")
            cmbProdi.Focus()
            Return
        End If

        Dim hasil As OperationResult = AkunDosenController.SimpanDosen(BacaIsianForm(), _isNew)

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

    Private Sub txtNama_TextChanged(sender As Object, e As EventArgs) Handles txtNama.TextChanged
        If Not _isInitializing AndAlso _isNew AndAlso _isAutoEmail Then
            GenerateEmailOtomatis()
        End If
    End Sub

    Private Sub cmbJurusan_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbJurusan.SelectedIndexChanged
        If Not _isInitializing Then
            PerbaruiPilihanProdi()
            If _isNew AndAlso _isAutoEmail Then
                GenerateEmailOtomatis()
            End If
        End If
    End Sub

    Private Sub btnGenerateEmail_Click(sender As Object, e As EventArgs) Handles btnGenerateEmail.Click
        GenerateEmailOtomatis()
        _isAutoEmail = True
    End Sub

    Private Sub txtEmail_TextChanged(sender As Object, e As EventArgs) Handles txtEmail.TextChanged
        If ActiveControl Is txtEmail Then
            _isAutoEmail = False
        End If
    End Sub

    Private Sub btnGeneratePassword_Click(sender As Object, e As EventArgs) Handles btnGeneratePassword.Click
        GeneratePasswordOtomatis()
        lblInfoPassword.Text = "Password baru 10-digit berhasil di-generate."
    End Sub

    Private Sub btnTogglePassword_Click(sender As Object, e As EventArgs) Handles btnTogglePassword.Click
        txtPassword.UseSystemPasswordChar = Not txtPassword.UseSystemPasswordChar
    End Sub

    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        Simpan()
    End Sub

    Private Sub btnBatal_Click(sender As Object, e As EventArgs) Handles btnBatal.Click
        DialogResult = DialogResult.Cancel
        Close()
    End Sub

    ''' <summary>NIP hanya menerima angka.</summary>
    Private Sub txtNip_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtNip.KeyPress
        If Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsDigit(e.KeyChar) Then e.Handled = True
    End Sub

#End Region

End Class
