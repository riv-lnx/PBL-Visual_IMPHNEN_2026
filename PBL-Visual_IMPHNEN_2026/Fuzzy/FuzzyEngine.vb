Imports System.Diagnostics
Imports System.Globalization
Imports System.IO
Imports System.Text
Imports System.Text.Json
Imports System.Threading.Tasks

''' <summary>
''' Input rata-rata 4 kompetensi pada skala 20-100 untuk mesin Fuzzy Mamdani Python.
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
''' Data dan derajat keanggotaan input/output mengikuti kontrak JSON Python.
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
    Public Property Kategori As String = ""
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
''' (Mamdani hierarkis 75 aturan dengan scikit-fuzzy). Mendukung pemanggilan tunggal maupun batch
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

    ''' <summary>Mendeteksi executable Python yang tersedia beserta paket numpy, scipy, networkx, &amp; skfuzzy.</summary>
    Public Shared Function ResolvePythonExecutable() As String
        SyncLock _lockObj
            If Not String.IsNullOrEmpty(_cachedPythonExe) Then Return _cachedPythonExe

            Dim candidates = CollectPythonCandidates()
            Dim fallbackExe As String = Nothing

            For Each candidate In candidates
                If TestPythonCandidate(candidate) Then
                    _cachedPythonExe = candidate
                    Return _cachedPythonExe
                ElseIf fallbackExe Is Nothing AndAlso CanStartPython(candidate) Then
                    fallbackExe = candidate
                End If
            Next

            Return If(fallbackExe, "python")
        End SyncLock
    End Function

    Private Shared Function CollectPythonCandidates() As List(Of String)
        Dim result As New List(Of String)()
        Dim seen As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)

        Dim addCandidate As Action(Of String) =
            Sub(raw As String)
                If String.IsNullOrWhiteSpace(raw) Then Return
                Dim cleaned = raw.Trim().Trim(""""c)
                If String.IsNullOrWhiteSpace(cleaned) Then Return
                If cleaned.IndexOf("\WindowsApps\", StringComparison.OrdinalIgnoreCase) >= 0 Then Return
                If (cleaned.Contains(Path.DirectorySeparatorChar) OrElse cleaned.Contains(Path.AltDirectorySeparatorChar)) AndAlso
                   Not File.Exists(cleaned) Then Return
                If seen.Add(cleaned) Then
                    result.Add(cleaned)
                End If
            End Sub

        ' 1. Override opsional via environment variable
        addCandidate(Environment.GetEnvironmentVariable("EDOM_PYTHON_EXE"))

        ' 2. Perintah standar di PATH
        For Each cmd In New String() {"python", "python3", "py"}
            addCandidate(cmd)
        Next

        ' 3. Semua python.exe yang ditemukan di PATH (menangani multi-versi Python di Windows)
        For Each line In RunQuickLines("where.exe", "python")
            addCandidate(line)
        Next

        ' 4. Semua versi Python yang terdaftar di Windows Python Launcher (py --list-paths)
        For Each line In RunQuickLines("py", "--list-paths")
            Dim idxExe = line.IndexOf(":\", StringComparison.Ordinal)
            If idxExe > 0 Then
                Dim pathPart = line.Substring(idxExe - 1).Trim()
                addCandidate(pathPart)
            End If
        Next

        ' 5. Direktori instalasi Python standar di Windows
        Dim baseDirs As New List(Of String)()
        Dim localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)
        If Not String.IsNullOrWhiteSpace(localAppData) Then
            baseDirs.Add(Path.Combine(localAppData, "Programs", "Python"))
        End If
        Dim programFiles = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles)
        If Not String.IsNullOrWhiteSpace(programFiles) Then
            baseDirs.Add(programFiles)
        End If
        baseDirs.Add("C:\")

        For Each baseDir In baseDirs
            Try
                If Not Directory.Exists(baseDir) Then Continue For
                For Each pyDir In Directory.GetDirectories(baseDir, "Python*")
                    addCandidate(Path.Combine(pyDir, "python.exe"))
                Next
            Catch
            End Try
        Next

        Return result
    End Function

    Private Shared Function RunQuickLines(fileName As String, arguments As String) As List(Of String)
        Dim lines As New List(Of String)()
        Try
            Dim psi As New ProcessStartInfo() With {
                .FileName = fileName,
                .Arguments = arguments,
                .UseShellExecute = False,
                .RedirectStandardOutput = True,
                .RedirectStandardError = True,
                .CreateNoWindow = True
            }
            Using proc = Process.Start(psi)
                If proc IsNot Nothing Then
                    Dim outTask = proc.StandardOutput.ReadToEndAsync()
                    Dim errTask = proc.StandardError.ReadToEndAsync()
                    If proc.WaitForExit(3000) Then
                        Dim output = outTask.GetAwaiter().GetResult()
                        For Each rawLine In output.Split({vbCrLf, vbLf}, StringSplitOptions.RemoveEmptyEntries)
                            Dim trimmed = rawLine.Trim()
                            If trimmed <> "" Then lines.Add(trimmed)
                        Next
                    Else
                        Try : proc.Kill(True) : Catch : End Try
                    End If
                End If
            End Using
        Catch
        End Try
        Return lines
    End Function

    Private Shared Function TestPythonCandidate(candidate As String) As Boolean
        Try
            Dim psi As New ProcessStartInfo() With {
                .FileName = candidate,
                .UseShellExecute = False,
                .RedirectStandardOutput = True,
                .RedirectStandardError = True,
                .CreateNoWindow = True
            }
            psi.ArgumentList.Add("-c")
            psi.ArgumentList.Add("import numpy, scipy, networkx, skfuzzy; from skfuzzy import control")
            Using proc = Process.Start(psi)
                If proc IsNot Nothing Then
                    Dim outTask = proc.StandardOutput.ReadToEndAsync()
                    Dim errTask = proc.StandardError.ReadToEndAsync()
                    If proc.WaitForExit(6000) Then
                        Return proc.ExitCode = 0
                    Else
                        Try : proc.Kill(True) : Catch : End Try
                    End If
                End If
            End Using
        Catch
        End Try
        Return False
    End Function

    Private Shared Function CanStartPython(candidate As String) As Boolean
        Try
            Dim psi As New ProcessStartInfo() With {
                .FileName = candidate,
                .UseShellExecute = False,
                .RedirectStandardOutput = True,
                .RedirectStandardError = True,
                .CreateNoWindow = True
            }
            psi.ArgumentList.Add("--version")
            Using proc = Process.Start(psi)
                If proc IsNot Nothing Then
                    Dim outTask = proc.StandardOutput.ReadToEndAsync()
                    Dim errTask = proc.StandardError.ReadToEndAsync()
                    If proc.WaitForExit(3000) Then
                        Return proc.ExitCode = 0
                    Else
                        Try : proc.Kill(True) : Catch : End Try
                    End If
                End If
            End Using
        Catch
        End Try
        Return False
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
                    Try : proc.Kill(True) : Catch : End Try
                    Return FuzzyResultModel.Fail("Perhitungan Fuzzy Python melebihi batas waktu (timeout).", pengampuanId)
                End If

                Dim stdout As String = stdoutTask.GetAwaiter().GetResult().Trim()
                Dim stderr As String = stderrTask.GetAwaiter().GetResult().Trim()

                If proc.ExitCode <> 0 OrElse String.IsNullOrWhiteSpace(stdout) Then
                    Dim errMsg As String = If(Not String.IsNullOrWhiteSpace(stderr), stderr, "Output JSON kosong dari Python.")
                    Return FuzzyResultModel.Fail("Python Fuzzy Error: " & errMsg, pengampuanId)
                End If

                Using doc = JsonDocument.Parse(RemoveUtf8Bom(stdout))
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
    ''' Jauh lebih cepat saat menghitung banyak pengampuan dalam satu periode.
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
                .StandardInputEncoding = New UTF8Encoding(False),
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
                    Try : proc.Kill(True) : Catch : End Try
                    errorMessage = "Perhitungan Fuzzy Batch melebihi batas waktu (timeout)."
                    Return hasil
                End If

                Dim stdout As String = stdoutTask.GetAwaiter().GetResult().Trim()
                Dim stderr As String = stderrTask.GetAwaiter().GetResult().Trim()

                If proc.ExitCode <> 0 OrElse String.IsNullOrWhiteSpace(stdout) Then
                    errorMessage = If(Not String.IsNullOrWhiteSpace(stderr), "Python Fuzzy Error: " & stderr, "Output JSON batch kosong dari Python.")
                    Return hasil
                End If

                Using doc = JsonDocument.Parse(RemoveUtf8Bom(stdout))
                    If doc.RootElement.ValueKind = JsonValueKind.Array Then
                        Dim resultIndex As Integer = 0
                        For Each elem In doc.RootElement.EnumerateArray()
                            If resultIndex >= items.Count Then
                                Throw New JsonException("Python mengembalikan hasil batch lebih banyak dari input.")
                            End If
                            Dim pId As Long = items(resultIndex).PengampuanId
                            hasil(pId) = ParseFuzzyJsonElement(elem, pId)
                            resultIndex += 1
                        Next
                        If resultIndex <> items.Count Then
                            Throw New JsonException("Python tidak mengembalikan hasil untuk semua input batch.")
                        End If
                    Else
                        Throw New JsonException("Format output batch Python bukan array.")
                    End If
                End Using
            End Using
        Catch ex As Exception
            errorMessage = "Gagal menjalankan Fuzzy Batch Python: " & ex.Message
        End Try

        Return hasil
    End Function

    ''' <summary>
    ''' Mengembalikan kontrak JSON Python secara utuh untuk disimpan ke `hasil_edom.detail_fuzzy`.
    ''' </summary>
    Public Shared Function BuildDetailFuzzyJson(res As FuzzyResultModel) As String
        If res Is Nothing OrElse String.IsNullOrWhiteSpace(res.DetailFuzzyJson) Then
            Throw New InvalidOperationException("JSON hasil Fuzzy Python tidak tersedia.")
        End If
        Using doc = JsonDocument.Parse(res.DetailFuzzyJson)
            Return doc.RootElement.GetRawText()
        End Using
    End Function

    ''' <summary>
    ''' Membaca kategori input dari derajat keanggotaan yang dihasilkan Python.
    ''' </summary>
    Public Shared Function ExtractKategoriKompetensi(detailJson As String, kode As String) As String
        If Not String.IsNullOrWhiteSpace(detailJson) Then
            Try
                Using doc = JsonDocument.Parse(detailJson)
                    Dim key As String = ""
                    Select Case If(kode, "").Trim().ToUpperInvariant()
                        Case "A" : key = "pedagogik"
                        Case "B" : key = "profesional"
                        Case "C" : key = "kepribadian"
                        Case "D" : key = "sosial"
                    End Select
                    If key = "" Then Return "-"
                    Dim degrees = doc.RootElement.GetProperty("derajat_input").GetProperty(key)
                    Dim bestName As String = ""
                    Dim bestValue As Double = Double.NegativeInfinity
                    For Each degree In degrees.EnumerateObject()
                        Dim value = degree.Value.GetDouble()
                        If value > bestValue Then
                            bestValue = value
                            bestName = degree.Name
                        End If
                    Next
                    If bestName <> "" Then Return bestName
                End Using
            Catch
            End Try
        End If
        Return "-"
    End Function

    Private Shared Function ParseFuzzyJsonElement(elem As JsonElement, pengampuanId As Long) As FuzzyResultModel
        Dim input = elem.GetProperty("input")
        Dim output = elem.GetProperty("output")
        Dim category = output.GetProperty("kategori").GetString()
        If String.IsNullOrWhiteSpace(category) Then Throw New JsonException("Kategori output tidak ada.")
        Dim res As New FuzzyResultModel With {
            .Success = True,
            .PengampuanId = pengampuanId,
            .SkorPedagogik = input.GetProperty("pedagogik").GetDouble(),
            .SkorProfesional = input.GetProperty("profesional").GetDouble(),
            .SkorKepribadian = input.GetProperty("kepribadian").GetDouble(),
            .SkorSosial = input.GetProperty("sosial").GetDouble(),
            .NilaiEdom = output.GetProperty("nilai_fuzzy").GetDouble(),
            .Kategori = category,
            .DetailFuzzyJson = elem.GetRawText()
        }
        Dim degrees = elem.GetProperty("derajat_input")
        res.KategoriPedagogik = KategoriDariDerajat(degrees.GetProperty("pedagogik"))
        res.KategoriProfesional = KategoriDariDerajat(degrees.GetProperty("profesional"))
        res.KategoriKepribadian = KategoriDariDerajat(degrees.GetProperty("kepribadian"))
        res.KategoriSosial = KategoriDariDerajat(degrees.GetProperty("sosial"))
        Dim activations = output.GetProperty("aktivasi")
        If activations.ValueKind <> JsonValueKind.Object Then
            Throw New JsonException("Derajat aktivasi output tidak valid.")
        End If

        Return res
    End Function

    Private Shared Function KategoriDariDerajat(degrees As JsonElement) As String
        Dim bestName As String = ""
        Dim bestValue As Double = Double.NegativeInfinity
        For Each degree In degrees.EnumerateObject()
            Dim value = degree.Value.GetDouble()
            If value > bestValue Then
                bestValue = value
                bestName = degree.Name
            End If
        Next
        If bestName = "" Then Throw New JsonException("Derajat keanggotaan input kosong.")
        Return bestName
    End Function

    Private Shared Function ClampSkala(val As Double) As Double
        If Double.IsNaN(val) OrElse Double.IsInfinity(val) Then Throw New ArgumentOutOfRangeException(NameOf(val), "Nilai input fuzzy harus berupa angka terbatas.")
        Return val
    End Function

    Private Shared Function RemoveUtf8Bom(value As String) As String
        If Not String.IsNullOrEmpty(value) AndAlso value(0) = ChrW(&HFEFF) Then
            Return value.Substring(1)
        End If
        Return value
    End Function

End Class
