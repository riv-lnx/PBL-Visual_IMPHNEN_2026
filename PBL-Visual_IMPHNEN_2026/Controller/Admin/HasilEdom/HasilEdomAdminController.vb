Imports System.IO
Imports System.Text

''' <summary>
''' Controller untuk Hasil EDOM pada sisi Admin (Menu: Hasil EDOM).
''' Mengatur pemuatan hasil evaluasi per pengampuan, perhitungan predikat, dan ekspor data CSV.
''' Tidak mengandung sintaks query SQL; seluruh operasi query berada di HasilEdomModel.
''' </summary>
Public Class HasilEdomAdminController

    Public Shared Function GetHasilEdom() As List(Of HasilEdomDosenModel)
        Dim list As New List(Of HasilEdomDosenModel)()

        Try
            Dim dt = HasilEdomModel.GetHasilRekapitulasi()
            For Each row As DataRow In dt.Rows
                Dim item As New HasilEdomDosenModel()
                item.PengampuanId = If(row("pengampuan_id") IsNot DBNull.Value, Convert.ToInt64(row("pengampuan_id")), Convert.ToInt64(row("dosen_id")))
                item.NamaDosen = row("nama_dosen").ToString()
                item.Nip = If(row("nip") Is DBNull.Value, "-", row("nip").ToString())
                item.MataKuliah = row("mata_kuliah").ToString()
                item.Kelas = row("kelas").ToString()
                item.JumlahResponden = If(row("jumlah_responden") Is DBNull.Value, 0, Convert.ToInt32(row("jumlah_responden")))
                item.SkorRataRata = If(row("skor") Is DBNull.Value, 0.0, Convert.ToDouble(row("skor")))
                item.Predikat = TentukanPredikat(item.SkorRataRata)

                list.Add(item)
            Next
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine("Error GetHasilEdom Admin: " & ex.Message)
        End Try

        Return list
    End Function

    Public Shared Function TentukanPredikat(skor As Double) As String
        If skor >= 4.5 Then
            Return "Sangat Baik"
        ElseIf skor >= 3.75 Then
            Return "Baik"
        ElseIf skor >= 3.0 Then
            Return "Cukup"
        ElseIf skor > 0 Then
            Return "Kurang"
        Else
            Return "Belum Ada Nilai"
        End If
    End Function

    Public Shared Function EksporHasilEdomCsv(data As List(Of HasilEdomDosenModel), filePath As String) As OperationResult
        If data Is Nothing OrElse data.Count = 0 Then Return OperationResult.Fail("Tidak ada data untuk diekspor.")
        If String.IsNullOrWhiteSpace(filePath) Then Return OperationResult.Fail("Lokasi berkas ekspor tidak valid.")

        Try
            Dim sb As New StringBuilder()
            sb.AppendLine("No,Nama Dosen,NIP,Mata Kuliah,Kelas,Jumlah Responden,Skor Rata-Rata,Predikat")

            Dim no As Integer = 1
            For Each row In data
                sb.AppendLine(String.Format("{0},""{1}"",""{2}"",""{3}"",""{4}"",{5},{6},""{7}""",
                    no, row.NamaDosen, row.Nip, row.MataKuliah, row.Kelas, row.JumlahResponden,
                    row.SkorRataRata.ToString("0.00"), row.Predikat))
                no += 1
            Next

            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8)
            Return OperationResult.Ok("Data hasil EDOM berhasil diekspor ke: " & Path.GetFileName(filePath))
        Catch ex As Exception
            Return OperationResult.Fail("Gagal mengekspor data: " & ex.Message)
        End Try
    End Function

End Class
