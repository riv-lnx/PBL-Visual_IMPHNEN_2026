''' <summary>Ringkasan data untuk dasbor admin. Hanya menyimpan data, tanpa akses database atau tampilan.</summary>
Public Class DashboardSummaryModel

#Region "Perlu Tindakan"
    Public Property TopikMenungguVerifikasi As Integer
    Public Property MahasiswaTanpaPembimbing As Integer
    Public Property SidangMenungguJadwal As Integer
    Public Property SidangPekanIni As Integer
#End Region

#Region "Posisi Mahasiswa per Tahapan"
    Public Property TotalMahasiswaAktif As Integer
    Public Property TahapPengajuanTopik As Integer
    Public Property TahapProposal As Integer
    Public Property TahapKelayakan As Integer
    Public Property TahapSkripsi As Integer
    Public Property TahapLulus As Integer
#End Region

#Region "Hasil Kelayakan (Fuzzy)"
    Public Property KelayakanLayak As Integer
    Public Property KelayakanDipertimbangkan As Integer
    Public Property KelayakanTidakLayak As Integer
#End Region

#Region "Daftar"
    Public Property PengajuanTerbaru As New List(Of PengajuanRingkasModel)
    Public Property JadwalTerdekat As New List(Of JadwalRingkasModel)
#End Region

End Class

''' <summary>Satu baris pengajuan pada daftar "Pengajuan terbaru".</summary>
Public Class PengajuanRingkasModel
    Public Property NamaMahasiswa As String = ""
    Public Property Nim As String = ""
    Public Property Jenis As String = ""     ' mis. "Topik skripsi", "Pengajuan sidang"
    Public Property Status As String = ""    ' Menunggu | Disetujui | Perlu jadwal | Ditolak
End Class

''' <summary>Satu agenda pada daftar "Jadwal terdekat".</summary>
Public Class JadwalRingkasModel
    Public Property Tanggal As Date
    Public Property Judul As String = ""
    Public Property Keterangan As String = ""   ' mis. "09.00 - Ruang 301"
End Class
