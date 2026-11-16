''' <summary>
''' Dialog Tambah / Edit butir instrumen evaluasi EDOM.
''' </summary>
Public Class FormButirEdom

#Region "Fields / State"

    Private ReadOnly _butirId As Long = 0
    Private ReadOnly _kompetensiIdAwal As Long = 0
    Private ReadOnly _nomorAwal As Integer = 0
    Private ReadOnly _pertanyaanAwal As String = ""
    Private ReadOnly _isNew As Boolean = True

#End Region

#Region "Konstruktor & Inisialisasi"

    Public Sub New()
        InitializeComponent()
        _isNew = True
    End Sub

    Public Sub New(butirId As Long, kompetensiId As Long, nomor As Integer, pertanyaan As String)
        InitializeComponent()
        _butirId = butirId
        _kompetensiIdAwal = kompetensiId
        _nomorAwal = nomor
        _pertanyaanAwal = pertanyaan
        _isNew = False
    End Sub

    Private Sub FormButirEdom_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        MuatDaftarKompetensi()

        If cmbKompetensi.Items.Count = 0 Then
            FormHelper.ShowWarning("Belum ada kelompok kompetensi EDOM di database." & vbCrLf &
                                   "Silakan jalankan script kuesioner 'seed_instrumen_edom.sql' terlebih dahulu.", "Kompetensi Belum Ada")
            BeginInvoke(New Action(Sub() Me.Close()))
            Return
        End If

        If _isNew Then
            Text = "Tambah Butir Instrumen"
            lblJudul.Text = "Tambah Butir Instrumen"
            numNomor.Value = InstrumenEdomController.GetNomorButirBerikutnya()
            If cmbKompetensi.Items.Count > 0 Then cmbKompetensi.SelectedIndex = 0
        Else
            Text = "Edit Butir Instrumen"
            lblJudul.Text = "Edit Butir Instrumen"
            lblSubjudul.Text = "Mengubah indikator butir nomor " & _nomorAwal
            FormHelper.SetSelectedId(cmbKompetensi, _kompetensiIdAwal)
            numNomor.Value = Math.Max(numNomor.Minimum, Math.Min(numNomor.Maximum, _nomorAwal))
            txtPertanyaan.Text = _pertanyaanAwal
        End If

        txtPertanyaan.Select()
    End Sub

    Private Sub MuatDaftarKompetensi()
        Dim listKomp = InstrumenEdomController.GetInstrumen()
        Dim items As New List(Of DropdownItemModel)()

        For Each k In listKomp
            items.Add(New DropdownItemModel(k.Id, k.Kode & " - " & k.Nama))
        Next

        cmbKompetensi.DisplayMember = "Value"
        cmbKompetensi.ValueMember = "Key"
        cmbKompetensi.DataSource = items
    End Sub

#End Region

#Region "Simpan"

    Private Sub Simpan()
        Dim kompId As Long = FormHelper.GetSelectedId(cmbKompetensi)
        If kompId <= 0 Then
            FormHelper.ShowWarning("Pilih kompetensi terlebih dahulu.")
            Return
        End If
        Dim nomor As Integer = CInt(numNomor.Value)
        Dim pertanyaan As String = txtPertanyaan.Text.Trim()

        Dim hasil = InstrumenEdomController.SimpanButirEdom(_butirId, kompId, nomor, pertanyaan, _isNew)
        If hasil.Success Then
            FormHelper.ShowInfo(hasil.Message, "Berhasil")
            DialogResult = DialogResult.OK
            Close()
        Else
            FormHelper.ShowWarning(hasil.Message, "Gagal Menyimpan")
        End If
    End Sub

#End Region

#Region "Event Handlers"

    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        Simpan()
    End Sub

    Private Sub btnBatal_Click(sender As Object, e As EventArgs) Handles btnBatal.Click
        DialogResult = DialogResult.Cancel
        Close()
    End Sub

#End Region

End Class
