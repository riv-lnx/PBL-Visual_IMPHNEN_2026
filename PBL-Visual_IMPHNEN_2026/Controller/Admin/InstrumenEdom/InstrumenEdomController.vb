Imports MySql.Data.MySqlClient

''' <summary>
''' Controller untuk Instrumen Kuesioner EDOM (Menu: Instrumen EDOM).
''' Mengatur alur pemuatan hierarki kompetensi, butir kuesioner, dan validasi butir.
''' Tidak mengandung sintaks query SQL; seluruh operasi query berada di masing-masing Model tabel.
''' </summary>
Public Class InstrumenEdomController

    Public Shared Function GetInstrumen() As List(Of KompetensiEdomDetailModel)
        Dim list As New List(Of KompetensiEdomDetailModel)()

        Try
            Dim instrumenId = InstrumenEdomModel.GetActiveInstrumenId()
            Dim dtKomp = KompetensiEdomModel.GetByInstrumenId(instrumenId)
            Dim kompIds As New List(Of Long)()

            For Each rKomp As DataRow In dtKomp.Rows
                Dim kId = Convert.ToInt64(rKomp("id"))
                kompIds.Add(kId)
                list.Add(New KompetensiEdomDetailModel With {
                    .Id = kId,
                    .Kode = rKomp("kode").ToString(),
                    .Nama = rKomp("nama").ToString()
                })
            Next

            If kompIds.Count > 0 Then
                Dim dtButir = ButirEdomModel.GetByKompetensiIds(kompIds)
                For Each rButir As DataRow In dtButir.Rows
                    Dim kId = Convert.ToInt64(rButir("kompetensi_edom_id"))
                    Dim targetKomp = list.FirstOrDefault(Function(x) x.Id = kId)
                    If targetKomp IsNot Nothing Then
                        targetKomp.Butir.Add(New ButirEdomDetailModel With {
                            .Id = Convert.ToInt64(rButir("id")),
                            .Nomor = Convert.ToInt32(rButir("nomor")),
                            .Pertanyaan = rButir("pertanyaan").ToString()
                        })
                    End If
                Next
            End If

        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine("Error GetInstrumen: " & ex.Message)
        End Try

        Return list
    End Function

    Public Shared Function GetNomorButirBerikutnya() As Integer
        Try
            Return ButirEdomModel.GetMaxNomor() + 1
        Catch
            Return 1
        End Try
    End Function

    Public Shared Function SimpanButirEdom(id As Long, kompetensiId As Long, nomor As Integer, pertanyaan As String, isNew As Boolean) As OperationResult
        If kompetensiId <= 0 Then Return OperationResult.Fail("Pilih kelompok kompetensi terlebih dahulu.")
        If nomor <= 0 Then Return OperationResult.Fail("Nomor urut butir harus lebih besar dari 0.")
        If String.IsNullOrWhiteSpace(pertanyaan) Then Return OperationResult.Fail("Teks butir pertanyaan wajib diisi.")

        Try
            If isNew Then
                ButirEdomModel.Insert(kompetensiId, nomor, pertanyaan)
                Return OperationResult.Ok("Butir kuesioner berhasil ditambahkan.")
            Else
                ButirEdomModel.Update(id, kompetensiId, nomor, pertanyaan)
                Return OperationResult.Ok("Butir kuesioner berhasil diperbarui.")
            End If
        Catch ex As Exception
            Return OperationResult.Fail(PesanErrorDb(ex, "Simpan butir kuesioner"))
        End Try
    End Function

    Public Shared Function HapusButirEdom(id As Long) As OperationResult
        If id <= 0 Then Return OperationResult.Fail("ID butir kuesioner tidak valid.")

        Try
            ButirEdomModel.Delete(id)
            Return OperationResult.Ok("Butir kuesioner berhasil dihapus.")
        Catch ex As Exception
            Return OperationResult.Fail(PesanErrorDb(ex, "Hapus butir kuesioner"))
        End Try
    End Function

    Private Shared Function PesanErrorDb(ex As Exception, aksi As String) As String
        Dim mex As MySqlException = TryCast(ex, MySqlException)
        If mex IsNot Nothing Then
            Select Case mex.Number
                Case 1062 : Return aksi & " gagal: nomor butir sudah digunakan dalam kelompok kompetensi ini."
                Case 1451 : Return aksi & " gagal: butir ini sudah memiliki data jawaban dari mahasiswa."
            End Select
        End If
        Return aksi & " gagal: " & ex.Message
    End Function

End Class
