Imports System.Diagnostics
Imports System.Globalization
Imports System.IO
Imports System.Text
Imports System.Text.Json
Imports System.Threading.Tasks

''' <summary>
''' Input rata-rata 4 kompetensi (skala 1.00 - 5.00) untuk diproses oleh mesin Fuzzy Mamdani Python.
''' </summary>
Public Class FuzzyInputItem

    Public Property PengampuanId As Long
    Public Property RataPedagogik As Double
    Public Property RataProfesional As Double
    Public Property RataKepribadian As Double
    Public Property RataSosial As Double

End Class

''' <summary>
''' Hasil perhitungan Fuzzy Logic Mamdani dari skrip Python `Fuzzy\FuzzyLengkap.py`.
''' Seluruh skor berada pada skala 0 - 100 dan kategori sesuai derajat keanggotaan tertinggi.
''' </summary>
Public Class FuzzyResultModel

    Public Property Success As Boolean = False
    Public Property ErrorMessage As String = ""
    Public Property PengampuanId As Long = 0
    Public Property SkorPedagogik As Double = 0.0
    Public Property KategoriPedagogik As String = ""
    Public Property SkorProfesional As Double = 0.0
    Public Property KategoriProfesional As String = ""
    Public Property SkorKepribadian As Double = 0.0
    Public Property KategoriKepribadian As String = ""
    Public Property SkorSosial As Double = 0.0
    Public Property KategoriSosial As String = ""
    Public Property NilaiEdom As Double = 0.0
    Public Property Kategori As String = "Belum Ada Nilai"
    Public Property DetailFuzzyJson As String = ""

    Public Shared Function Fail(msg As String, Optional pengampuanId As Long = 0) As FuzzyResultModel
        Return New FuzzyResultModel With {
            .Success = False,
            .ErrorMessage = msg,
            .PengampuanId = pengampuanId
        }
    End Function

End Class

''' <summary>
''' Jembatan eksekusi antara VB.NET (.NET 8) dan skrip Python `Fuzzy\FuzzyLengkap.py`
''' (Mamdani 625 aturan dengan scikit-fuzzy). Mendukung pemanggilan tunggal maupun batch
''' via stdin/stdout JSON secara asinkron tanpa dependensi eksternal tambahan.
''' </summary>
Public Class FuzzyEngine

    Private Shared _cachedPythonExe As String = Nothing
    Private Shared ReadOnly _lockObj As New Object()

    ''' <summary>Mencari path berkas FuzzyLengkap.py di folder output maupun folder proyek.</summary>
    Public Shared Function ResolveScriptPath() As String
        Dim candidates As New List(Of String) From {
            Path.Combine(Application.StartupPath, "Fuzzy", "FuzzyLengkap.py"),
            Path.Combine(Application.StartupPath, "FuzzyLengkap.py"),
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Fuzzy", "FuzzyLengkap.py")
        }

        ' Fallback pencarian ke atas saat dijalankan dari bin/Debug/net8.0-windows
        Try
            Dim dir As New DirectoryInfo(Application.StartupPath)
            For i As Integer = 1 To 5
                If dir Is Nothing Then Exit For
                candidates.Add(Path.Combine(dir.FullName, "Fuzzy", "FuzzyLengkap.py"))
                dir = dir.Parent
            Next
        Catch
        End Try

        For Each p In candidates
            If File.Exists(p) Then Return p
        Next

        Return Path.Combine(Application.StartupPath, "Fuzzy", "FuzzyLengkap.py")
    End Function

    ''' <summary>Mendeteksi executable Python yang tersedia pada sistem (python / python3 / py).</summary>
    Public Shared Function ResolvePythonExecutable() As String
        SyncLock _lockObj
            If Not String.IsNullOrEmpty(_cachedPythonExe) Then Return _cachedPythonExe

            For Each candidate In New String() {"python", "python3", "py"}
                Try
                    Dim psi As New ProcessStartInfo() With {
                        .FileName = candidate,
                        .Arguments = "--version",
                        .UseShellExecute = False,
                        .RedirectStandardOutput = True,
                        .RedirectStandardError = True,
                        .CreateNoWindow = True
                    }
                    Using proc = Process.Start(psi)
                        If proc IsNot Nothing AndAlso proc.WaitForExit(4000) AndAlso proc.ExitCode = 0 Then
                            _cachedPythonExe = candidate
                            Return _cachedPythonExe
                        End If
                    End Using
                Catch
                End Try
            Next

            Return "python"
        End SyncLock
    End Function

    ''' <summary>
    ''' Menjalankan perhitungan Fuzzy Mamdani untuk 1 pengampuan (sinkron).
    ''' </summary>
    Public Shared Function HitungFuzzy(rataPed As Double, rataPro As Double,
                                       rataKep As Double, rataSos As Double,
                                       Optional pengampuanId As Long = 0) As FuzzyResultModel
        Dim scriptPath As String = ResolveScriptPath()
        If Not File.Exists(scriptPath) Then
            Return FuzzyResultModel.Fail("Berkas 'FuzzyLengkap.py' tidak ditemukan di: " & scriptPath, pengampuanId)
        End If

        Try
            Dim pythonExe As String = ResolvePythonExecutable()
            Dim psi As New ProcessStartInfo() With {
                .FileName = pythonExe,
                .UseShellExecute = False,
                .RedirectStandardOutput = True,
                .RedirectStandardError = True,
                .CreateNoWindow = True,
                .StandardOutputEncoding = Encoding.UTF8,
                .StandardErrorEncoding = Encoding.UTF8
            }
            psi.EnvironmentVariables("PYTHONIOENCODING") = "utf-8"

            psi.ArgumentList.Add(scriptPath)
            psi.ArgumentList.Add(ClampSkala(rataPed).ToString("0.######", CultureInfo.InvariantCulture))
            psi.ArgumentList.Add(ClampSkala(rataPro).ToString("0.######", CultureInfo.InvariantCulture))
            psi.ArgumentList.Add(ClampSkala(rataKep).ToString("0.######", CultureInfo.InvariantCulture))
            psi.ArgumentList.Add(ClampSkala(rataSos).ToString("0.######", CultureInfo.InvariantCulture))

            Using proc = Process.Start(psi)
                If proc Is Nothing Then
                    Return FuzzyResultModel.Fail("Gagal menjalankan proses Python.", pengampuanId)
                End If

                Dim stdoutTask = proc.StandardOutput.ReadToEndAsync()
                Dim stderrTask = proc.StandardError.ReadToEndAsync()

                If Not proc.WaitForExit(30000) Then
                    Try : proc.Kill() : Catch : End Try
                    Return FuzzyResultModel.Fail("Perhitungan Fuzzy Python melebihi batas waktu (timeout).", pengampuanId)
                End If

                Dim stdout As String = stdoutTask.GetAwaiter().GetResult().Trim()
                Dim stderr As String = stderrTask.GetAwaiter().GetResult().Trim()

                If proc.ExitCode <> 0 OrElse String.IsNullOrWhiteSpace(stdout) Then
                    Dim errMsg As String = If(Not String.IsNullOrWhiteSpace(stderr), stderr, "Output JSON kosong dari Python.")
                    Return FuzzyResultModel.Fail("Python Fuzzy Error: " & errMsg, pengampuanId)
                End If

                Using doc = JsonDocument.Parse(stdout)
                    Return ParseFuzzyJsonElement(doc.RootElement, pengampuanId)
                End Using
            End Using
        Catch ex As Exception
            Return FuzzyResultModel.Fail("Gagal menjalankan Fuzzy Python: " & ex.Message, pengampuanId)
        End Try
    End Function

    ''' <summary>
    ''' Menjalankan perhitungan Fuzzy Mamdani secara asinkron untuk 1 pengampuan.
    ''' </summary>
    Public Shared Function HitungFuzzyAsync(rataPed As Double, rataPro As Double,
                                            rataKep As Double, rataSos As Double,
                                            Optional pengampuanId As Long = 0) As Task(Of FuzzyResultModel)
        Return Task.Run(Function() HitungFuzzy(rataPed, rataPro, rataKep, rataSos, pengampuanId))
    End Function

    ''' <summary>
    ''' Menjalankan perhitungan Fuzzy Mamdani secara batch (1 proses Python untuk banyak pengampuan).
    ''' Jauh lebih cepat saat mengonfirmasi banyak mata kuliah atau seluruh periode aktif.
    ''' </summary>
    Public Shared Function HitungFuzzyBatch(items As List(Of FuzzyInputItem),
                                            Optional ByRef errorMessage As String = "") As Dictionary(Of Long, FuzzyResultModel)
        Dim hasil As New Dictionary(Of Long, FuzzyResultModel)()
        errorMessage = ""

        If items Is Nothing OrElse items.Count = 0 Then Return hasil

        Dim scriptPath As String = ResolveScriptPath()
        If Not File.Exists(scriptPath) Then
            errorMessage = "Berkas 'FuzzyLengkap.py' tidak ditemukan di: " & scriptPath
            Return hasil
        End If

        Try
            Dim payloadList = items.Select(Function(x) New With {
                .id = x.PengampuanId,
                .ped = ClampSkala(x.RataPedagogik),
                .pro = ClampSkala(x.RataProfesional),
                .kep = ClampSkala(x.RataKepribadian),
                .sos = ClampSkala(x.RataSosial)
            }).ToList()

            Dim inputJson As String = JsonSerializer.Serialize(payloadList)
            Dim pythonExe As String = ResolvePythonExecutable()

            Dim psi As New ProcessStartInfo() With {
                .FileName = pythonExe,
                .UseShellExecute = False,
                .RedirectStandardInput = True,
                .RedirectStandardOutput = True,
                .RedirectStandardError = True,
                .CreateNoWindow = True,
                .StandardInputEncoding = Encoding.UTF8,
                .StandardOutputEncoding = Encoding.UTF8,
                .StandardErrorEncoding = Encoding.UTF8
            }
            psi.EnvironmentVariables("PYTHONIOENCODING") = "utf-8"
            psi.ArgumentList.Add(scriptPath)
            psi.ArgumentList.Add("--batch")

            Using proc = Process.Start(psi)
                If proc Is Nothing Then
                    errorMessage = "Gagal menjalankan proses Python."
                    Return hasil
                End If

                Dim stdoutTask = proc.StandardOutput.ReadToEndAsync()
                Dim stderrTask = proc.StandardError.ReadToEndAsync()

                proc.StandardInput.Write(inputJson)
                proc.StandardInput.Flush()
                proc.StandardInput.Close()

                Dim timeoutMs As Integer = Math.Max(30000, items.Count * 1500 + 15000)
                If Not proc.WaitForExit(timeoutMs) Then
                    Try : proc.Kill() : Catch : End Try
                    errorMessage = "Perhitungan Fuzzy Batch melebihi batas waktu (timeout)."
                    Return hasil
                End If

                Dim stdout As String = stdoutTask.GetAwaiter().GetResult().Trim()
                Dim stderr As String = stderrTask.GetAwaiter().GetResult().Trim()

                If proc.ExitCode <> 0 OrElse String.IsNullOrWhiteSpace(stdout) Then
                    errorMessage = If(Not String.IsNullOrWhiteSpace(stderr), "Python Fuzzy Error: " & stderr, "Output JSON batch kosong dari Python.")
                    Return hasil
                End If

                Using doc = JsonDocument.Parse(stdout)
                    If doc.RootElement.ValueKind = JsonValueKind.Array Then
                        For Each elem In doc.RootElement.EnumerateArray()
                            Dim pId As Long = 0
                            Dim idProp As JsonElement
                            If elem.TryGetProperty("id", idProp) Then
                                pId = idProp.GetInt64()
                            End If
                            hasil(pId) = ParseFuzzyJsonElement(elem, pId)
                        Next
                    End If
                End Using
            End Using
        Catch ex As Exception
            errorMessage = "Gagal menjalankan Fuzzy Batch Python: " & ex.Message
        End Try

        Return hasil
    End Function

    ''' <summary>
    ''' Menentukan kategori fuzzy standar dari nilai skala 0 - 100 (sesuai fungsi keanggotaan FuzzyLengkap.py).
    ''' Digunakan untuk label ringkasan agregasi lintas kelas.
    ''' </summary>
    Public Shared Function KategoriDariSkor100(skor100 As Double) As String
        If skor100 <= 0 Then Return "Belum Ada Nilai"
        If skor100 >= 90.0 Then Return "Sangat Baik"
        If skor100 >= 70.0 Then Return "Baik"
        If skor100 >= 50.0 Then Return "Cukup"
        If skor100 >= 30.0 Then Return "Kurang"
        Return "Sangat Kurang"
    End Function

    ''' <summary>
    ''' Menyusun JSON detail_fuzzy untuk disimpan ke kolom `hasil_edom.detail_fuzzy`
    ''' termasuk status verifikasi Admin dan kategori fuzzy tiap kompetensi (A, B, C, D).
    ''' </summary>
    Public Shared Function BuildDetailFuzzyJson(res As FuzzyResultModel, terverifikasi As Boolean) As String
        Dim memObj As Object = Nothing
        If res IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(res.DetailFuzzyJson) Then
            Try
                Using doc = JsonDocument.Parse(res.DetailFuzzyJson)
                    memObj = doc.RootElement.Clone()
                End Using
            Catch
            End Try
        End If

        Dim payload = New With {
            .terverifikasi = terverifikasi,
            .kategori_kompetensi = New Dictionary(Of String, String) From {
                {"A", If(res IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(res.KategoriPedagogik), res.KategoriPedagogik, KategoriDariSkor100(If(res IsNot Nothing, res.SkorPedagogik, 0)))},
                {"B", If(res IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(res.KategoriProfesional), res.KategoriProfesional, KategoriDariSkor100(If(res IsNot Nothing, res.SkorProfesional, 0)))},
                {"C", If(res IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(res.KategoriKepribadian), res.KategoriKepribadian, KategoriDariSkor100(If(res IsNot Nothing, res.SkorKepribadian, 0)))},
                {"D", If(res IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(res.KategoriSosial), res.KategoriSosial, KategoriDariSkor100(If(res IsNot Nothing, res.SkorSosial, 0)))}
            },
            .membership = memObj
        }
        Return JsonSerializer.Serialize(payload)
    End Function

    ''' <summary>
    ''' Membaca kategori fuzzy per kompetensi (A/B/C/D) dari JSON `detail_fuzzy`,
    ''' dengan fallback aman dari skor 0 - 100 bila JSON belum memiliki properti kategori_kompetensi.
    ''' </summary>
    Public Shared Function ExtractKategoriKompetensi(detailJson As String, kode As String, skor100 As Double?) As String
        If Not String.IsNullOrWhiteSpace(detailJson) Then
            Try
                Using doc = JsonDocument.Parse(detailJson)
                    Dim kompObj As JsonElement
                    If doc.RootElement.TryGetProperty("kategori_kompetensi", kompObj) AndAlso kompObj.ValueKind = JsonValueKind.Object Then
                        Dim valEl As JsonElement
                        If kompObj.TryGetProperty(kode, valEl) AndAlso valEl.ValueKind = JsonValueKind.String Then
                            Dim s = valEl.GetString()
                            If Not String.IsNullOrWhiteSpace(s) Then Return s
                        End If
                    End If
                End Using
            Catch
            End Try
        End If

        If skor100.HasValue AndAlso skor100.Value > 0 Then
            Dim s100 As Double = If(skor100.Value <= 5.0, skor100.Value * 20.0, skor100.Value)
            Return KategoriDariSkor100(s100)
        End If
        Return "-"
    End Function

    Private Shared Function ParseFuzzyJsonElement(elem As JsonElement, pengampuanId As Long) As FuzzyResultModel
        Dim res As New FuzzyResultModel With {
            .Success = True,
            .PengampuanId = pengampuanId,
            .SkorPedagogik = Math.Round(elem.GetProperty("pedagogik").GetDouble(), 2),
            .SkorProfesional = Math.Round(elem.GetProperty("profesional").GetDouble(), 2),
            .SkorKepribadian = Math.Round(elem.GetProperty("kepribadian").GetDouble(), 2),
            .SkorSosial = Math.Round(elem.GetProperty("sosial").GetDouble(), 2),
            .NilaiEdom = Math.Round(elem.GetProperty("nilai_edom").GetDouble(), 2),
            .Kategori = elem.GetProperty("kategori").GetString()
        }

        Dim pEl As JsonElement
        res.KategoriPedagogik = If(elem.TryGetProperty("kategori_pedagogik", pEl), pEl.GetString(), KategoriDariSkor100(res.SkorPedagogik))
        res.KategoriProfesional = If(elem.TryGetProperty("kategori_profesional", pEl), pEl.GetString(), KategoriDariSkor100(res.SkorProfesional))
        res.KategoriKepribadian = If(elem.TryGetProperty("kategori_kepribadian", pEl), pEl.GetString(), KategoriDariSkor100(res.SkorKepribadian))
        res.KategoriSosial = If(elem.TryGetProperty("kategori_sosial", pEl), pEl.GetString(), KategoriDariSkor100(res.SkorSosial))

        Dim memProp As JsonElement
        If elem.TryGetProperty("membership", memProp) Then
            res.DetailFuzzyJson = memProp.GetRawText()
        End If

        Return res
    End Function

    Private Shared Function ClampSkala(val As Double) As Double
        If Double.IsNaN(val) OrElse Double.IsInfinity(val) Then Return 1.0
        If val < 1.0 Then Return 1.0
        If val > 5.0 Then Return 5.0
        Return val
    End Function

End Class
