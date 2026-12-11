''' <summary>
''' Induk semua halaman (Dasbor, Akun, Isi EDOM, dst). Memberi halaman:
'''   - font Segoe UI dan latar abu-abu lembut seragam
'''   - PageTitle / PageSubtitle  : teks yang ditampilkan di header kerangka
'''   - OnPageShown               : dipanggil kerangka tiap halaman ditampilkan (isi/refresh data di sini)
'''   - SetParameter              : menerima data dari halaman lain (mis. id dosen yang dipilih)
'''   - RequestNavigate           : meminta kerangka berpindah ke halaman lain
''' </summary>
Public Class BasePage
    Inherits UserControl

    ''' <summary>Halaman meminta kerangka membuka halaman lain.</summary>
    Public Event NavigateRequested(key As String, parameter As Object)

    ''' <summary>Halaman meminta mode fokus penuh (menyembunyikan navbar/padding luar, mis. saat mengisi EDOM).</summary>
    Public Event FocusModeChanged(isFocusMode As Boolean)

    Private Shared ReadOnly _defaultPageFont As New Font("Segoe UI", 9.5F)

    Public Sub New()
        Font = _defaultPageFont
        BackColor = Color.FromArgb(244, 246, 250)
        Dock = DockStyle.Fill
        DoubleBuffered = True
    End Sub

    Public Overridable ReadOnly Property PageTitle As String
        Get
            Return ""
        End Get
    End Property

    Public Overridable ReadOnly Property PageSubtitle As String
        Get
            Return ""
        End Get
    End Property

    ''' <summary>Dipanggil SEBELUM halaman ditampilkan. Override bila halaman butuh data kiriman.</summary>
    Public Overridable Sub SetParameter(parameter As Object)
    End Sub

    ''' <summary>Dipanggil SETELAH halaman tampil. Override untuk memuat data.</summary>
    Public Overridable Sub OnPageShown()
    End Sub

    ''' <summary>Dipanggil SEBELUM halaman dibuang (pindah menu / keluar). Override untuk menyimpan draft, dsb.</summary>
    Public Overridable Sub OnPageLeaving()
    End Sub

    Protected Overrides Sub OnLoad(e As EventArgs)
        MyBase.OnLoad(e)
        FormHelper.DisableLabelMnemonics(Me)
    End Sub

    Protected Sub RequestNavigate(key As String, Optional parameter As Object = Nothing)
        RaiseEvent NavigateRequested(key, parameter)
    End Sub

    Protected Sub SetFocusMode(enabled As Boolean)
        RaiseEvent FocusModeChanged(enabled)
    End Sub

    ''' <summary>Ukuran piksel yang mengikuti skala DPI layar. Pakai untuk semua angka ukuran di kode.</summary>
    Protected Function Dp(value As Integer) As Integer
        Return RoundedHelper.Px(Me, value)
    End Function

End Class
