''' <summary>
''' Controller untuk Dasbor Mahasiswa (Menu: Dasbor).
''' Mengatur ringkasan tugas evaluasi yang harus diisi mahasiswa.
''' Tidak mengandung sintaks query SQL; seluruh operasi query berada di masing-masing Model tabel.
''' </summary>
Public Class DashboardMahasiswaController

    Public Shared Function GetTugas() As List(Of TugasEvaluasiModel)
        Return IsiEdomController.GetTugas()
    End Function

    Public Shared Function GetTugasById(pengampuanId As Long) As TugasEvaluasiModel
        Return IsiEdomController.GetTugasById(pengampuanId)
    End Function

End Class
