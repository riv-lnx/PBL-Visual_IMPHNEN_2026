Imports System.Globalization
Imports System.IO
Imports System.IO.Compression
Imports System.Text
Imports System.Xml

''' <summary>
''' Baris data standar untuk ekspor rekapitulasi hasil EDOM.
''' </summary>
Public Class EdomExportRow
    Public Property NamaDosen As String = ""
    Public Property MataKuliah As String = ""
    Public Property Pedagogik As Double = 0.0
    Public Property Profesional As Double = 0.0
    Public Property Kepribadian As Double = 0.0
    Public Property Sosial As Double = 0.0
    Public Property NilaiEdom As Double = 0.0
    Public Property JumlahMahasiswa As Integer = 0
End Class

''' <summary>
''' Helper ekspor hasil EDOM ke Excel (.xlsx) minimalis & rapi tanpa dependensi eksternal,
''' serta mendukung format CSV (.csv) yang kompatibel dengan pemisah kolom Excel lokal.
''' </summary>
Public Class EdomExportHelper

    Private Shared ReadOnly Headers As String() = {
        "NAMA DOSEN",
        "MATA KULIAH",
        "KOMPETENSI PEDAGOGIK",
        "KOMPETENSI PROFESIONAL",
        "KOMPETENSI KEPRIBADIAN",
        "KOMPETENSI SOSIAL",
        "NILAI EDOM",
        "JUMLAH MAHASISWA"
    }

    ''' <summary>
    ''' Mengekspor baris data EDOM ke .xlsx (minimalis & rapi) atau .csv sesuai ekstensi berkas.
    ''' </summary>
    Public Shared Sub Export(rows As List(Of EdomExportRow), filePath As String, Optional judul As String = "Rekap Hasil EDOM")
        If rows Is Nothing OrElse rows.Count = 0 Then
            Throw New InvalidOperationException("Tidak ada data untuk diekspor.")
        End If
        If String.IsNullOrWhiteSpace(filePath) Then
            Throw New ArgumentException("Lokasi berkas ekspor tidak valid.", NameOf(filePath))
        End If

        Dim ext As String = Path.GetExtension(filePath).ToLowerInvariant()
        If ext = ".csv" Then
            ExportCsv(rows, filePath)
        Else
            ExportXlsx(rows, filePath, judul)
        End If
    End Sub

    Private Shared Sub ExportCsv(rows As List(Of EdomExportRow), filePath As String)
        Dim sep As String = CultureInfo.CurrentCulture.TextInfo.ListSeparator
        If String.IsNullOrEmpty(sep) Then sep = ";"

        Dim sb As New StringBuilder()
        sb.AppendLine(String.Join(sep, Headers))

        For Each r In rows
            Dim fields As String() = {
                QuoteCsvField(SanitizeSpreadsheetText(r.NamaDosen), sep),
                QuoteCsvField(SanitizeSpreadsheetText(r.MataKuliah), sep),
                FormatNumberCsv(r.Pedagogik, sep),
                FormatNumberCsv(r.Profesional, sep),
                FormatNumberCsv(r.Kepribadian, sep),
                FormatNumberCsv(r.Sosial, sep),
                FormatNumberCsv(r.NilaiEdom, sep),
                r.JumlahMahasiswa.ToString(CultureInfo.InvariantCulture)
            }
            sb.AppendLine(String.Join(sep, fields))
        Next

        ' UTF-8 dengan BOM agar karakter & pemisah terbaca rapi saat dibuka langsung di Excel
        File.WriteAllText(filePath, sb.ToString(), New UTF8Encoding(encoderShouldEmitUTF8Identifier:=True))
    End Sub

    Private Shared Sub ExportXlsx(rows As List(Of EdomExportRow), filePath As String, judul As String)
        Dim colWidths = ComputeColumnWidths(rows)
        Dim lastRow As Integer = 4 + rows.Count

        If File.Exists(filePath) Then File.Delete(filePath)

        Using fs As New FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None)
            Using archive As New ZipArchive(fs, ZipArchiveMode.Create, leaveOpen:=False)
                WriteEntry(archive, "[Content_Types].xml", BuildContentTypesXml())
                WriteEntry(archive, "_rels/.rels", BuildRootRelsXml())
                WriteEntry(archive, "xl/workbook.xml", BuildWorkbookXml())
                WriteEntry(archive, "xl/_rels/workbook.xml.rels", BuildWorkbookRelsXml())
                WriteEntry(archive, "xl/styles.xml", BuildStylesXml())
                WriteEntry(archive, "xl/worksheets/sheet1.xml", BuildSheetXml(rows, colWidths, lastRow, judul))
            End Using
        End Using
    End Sub

    Private Shared Function ComputeColumnWidths(rows As List(Of EdomExportRow)) As Double()
        Dim widths As Double() = {26.0, 30.0, 22.0, 24.0, 24.0, 20.0, 14.0, 20.0}

        For Each r In rows
            Dim lenDosen As Double = If(r.NamaDosen, "").Length + 4
            Dim lenMk As Double = If(r.MataKuliah, "").Length + 4
            If lenDosen > widths(0) Then widths(0) = Math.Min(48.0, lenDosen)
            If lenMk > widths(1) Then widths(1) = Math.Min(50.0, lenMk)
        Next

        Return widths
    End Function

    Private Shared Sub WriteEntry(archive As ZipArchive, entryPath As String, xmlContent As String)
        Dim entry = archive.CreateEntry(entryPath, CompressionLevel.Optimal)
        Using stream = entry.Open()
            Dim bytes = New UTF8Encoding(encoderShouldEmitUTF8Identifier:=False).GetBytes(xmlContent)
            stream.Write(bytes, 0, bytes.Length)
        End Using
    End Sub

    Private Shared Function BuildContentTypesXml() As String
        Return "<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>" &
               "<Types xmlns=""http://schemas.openxmlformats.org/package/2006/content-types"">" &
               "<Default Extension=""rels"" ContentType=""application/vnd.openxmlformats-package.relationships+xml""/>" &
               "<Default Extension=""xml"" ContentType=""application/xml""/>" &
               "<Override PartName=""/xl/workbook.xml"" ContentType=""application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml""/>" &
               "<Override PartName=""/xl/worksheets/sheet1.xml"" ContentType=""application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml""/>" &
               "<Override PartName=""/xl/styles.xml"" ContentType=""application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml""/>" &
               "</Types>"
    End Function

    Private Shared Function BuildRootRelsXml() As String
        Return "<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>" &
               "<Relationships xmlns=""http://schemas.openxmlformats.org/package/2006/relationships"">" &
               "<Relationship Id=""rId1"" Type=""http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument"" Target=""xl/workbook.xml""/>" &
               "</Relationships>"
    End Function

    Private Shared Function BuildWorkbookXml() As String
        Return "<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>" &
               "<workbook xmlns=""http://schemas.openxmlformats.org/spreadsheetml/2006/main"" xmlns:r=""http://schemas.openxmlformats.org/officeDocument/2006/relationships"">" &
               "<sheets><sheet name=""Rekap EDOM"" sheetId=""1"" r:id=""rId1""/></sheets>" &
               "</workbook>"
    End Function

    Private Shared Function BuildWorkbookRelsXml() As String
        Return "<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>" &
               "<Relationships xmlns=""http://schemas.openxmlformats.org/package/2006/relationships"">" &
               "<Relationship Id=""rId1"" Type=""http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet"" Target=""worksheets/sheet1.xml""/>" &
               "<Relationship Id=""rId2"" Type=""http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles"" Target=""styles.xml""/>" &
               "</Relationships>"
    End Function

    Private Shared Function BuildStylesXml() As String
        ' Desain minimalis: Calibri bersih, header abu-abu sangat lembut (#F1F5F9), border tipis (#CBD5E1)
        Return "<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>" &
               "<styleSheet xmlns=""http://schemas.openxmlformats.org/spreadsheetml/2006/main"">" &
               "<fonts count=""4"">" &
               "  <font><sz val=""10.5""/><color rgb=""FF1E293B""/><name val=""Calibri""/></font>" &
               "  <font><b/><sz val=""10""/><color rgb=""FF0F172A""/><name val=""Calibri""/></font>" &
               "  <font><b/><sz val=""13""/><color rgb=""FF0F172A""/><name val=""Calibri""/></font>" &
               "  <font><sz val=""9.5""/><color rgb=""FF64748B""/><name val=""Calibri""/></font>" &
               "</fonts>" &
               "<fills count=""3"">" &
               "  <fill><patternFill patternType=""none""/></fill>" &
               "  <fill><patternFill patternType=""gray125""/></fill>" &
               "  <fill><patternFill patternType=""solid""><fgColor rgb=""FFF1F5F9""/><bgColor indexed=""64""/></patternFill></fill>" &
               "</fills>" &
               "<borders count=""2"">" &
               "  <border><left/><right/><top/><bottom/><diagonal/></border>" &
               "  <border>" &
               "    <left style=""thin""><color rgb=""FFCBD5E1""/></left>" &
               "    <right style=""thin""><color rgb=""FFCBD5E1""/></right>" &
               "    <top style=""thin""><color rgb=""FFCBD5E1""/></top>" &
               "    <bottom style=""thin""><color rgb=""FFCBD5E1""/></bottom>" &
               "    <diagonal/>" &
               "  </border>" &
               "</borders>" &
               "<cellStyleXfs count=""1""><xf numFmtId=""0"" fontId=""0"" fillId=""0"" borderId=""0""/></cellStyleXfs>" &
               "<cellXfs count=""8"">" &
               "  <xf numFmtId=""0"" fontId=""0"" fillId=""0"" borderId=""0"" xfId=""0""/>" &
               "  <xf numFmtId=""0"" fontId=""2"" fillId=""0"" borderId=""0"" xfId=""0"" applyFont=""1"" applyAlignment=""1""><alignment horizontal=""left"" vertical=""center""/></xf>" &
               "  <xf numFmtId=""0"" fontId=""3"" fillId=""0"" borderId=""0"" xfId=""0"" applyFont=""1"" applyAlignment=""1""><alignment horizontal=""left"" vertical=""center""/></xf>" &
               "  <xf numFmtId=""0"" fontId=""1"" fillId=""2"" borderId=""1"" xfId=""0"" applyFont=""1"" applyFill=""1"" applyBorder=""1"" applyAlignment=""1""><alignment horizontal=""left"" vertical=""center"" wrapText=""1""/></xf>" &
               "  <xf numFmtId=""0"" fontId=""1"" fillId=""2"" borderId=""1"" xfId=""0"" applyFont=""1"" applyFill=""1"" applyBorder=""1"" applyAlignment=""1""><alignment horizontal=""center"" vertical=""center"" wrapText=""1""/></xf>" &
               "  <xf numFmtId=""0"" fontId=""0"" fillId=""0"" borderId=""1"" xfId=""0"" applyFont=""1"" applyBorder=""1"" applyAlignment=""1""><alignment horizontal=""left"" vertical=""center""/></xf>" &
               "  <xf numFmtId=""2"" fontId=""0"" fillId=""0"" borderId=""1"" xfId=""0"" applyNumberFormat=""1"" applyFont=""1"" applyBorder=""1"" applyAlignment=""1""><alignment horizontal=""center"" vertical=""center""/></xf>" &
               "  <xf numFmtId=""1"" fontId=""0"" fillId=""0"" borderId=""1"" xfId=""0"" applyNumberFormat=""1"" applyFont=""1"" applyBorder=""1"" applyAlignment=""1""><alignment horizontal=""center"" vertical=""center""/></xf>" &
               "</cellXfs>" &
               "</styleSheet>"
    End Function

    Private Shared Function BuildSheetXml(rows As List(Of EdomExportRow), colWidths As Double(), lastRow As Integer, judul As String) As String
        Dim sb As New StringBuilder()
        sb.Append("<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>")
        Dim settings As New XmlWriterSettings With {
            .OmitXmlDeclaration = True,
            .Indent = False
        }

        Using xw = XmlWriter.Create(sb, settings)
            xw.WriteStartElement("worksheet", "http://schemas.openxmlformats.org/spreadsheetml/2006/main")

            xw.WriteStartElement("dimension")
            xw.WriteAttributeString("ref", "A1:H" & lastRow.ToString(CultureInfo.InvariantCulture))
            xw.WriteEndElement()

            xw.WriteStartElement("sheetViews")
            xw.WriteStartElement("sheetView")
            xw.WriteAttributeString("tabSelected", "1")
            xw.WriteAttributeString("workbookViewId", "0")
            xw.WriteStartElement("pane")
            xw.WriteAttributeString("ySplit", "4")
            xw.WriteAttributeString("topLeftCell", "A5")
            xw.WriteAttributeString("activePane", "bottomLeft")
            xw.WriteAttributeString("state", "frozen")
            xw.WriteEndElement()
            xw.WriteEndElement()
            xw.WriteEndElement()

            xw.WriteStartElement("sheetFormatPr")
            xw.WriteAttributeString("defaultRowHeight", "20")
            xw.WriteEndElement()

            xw.WriteStartElement("cols")
            For i As Integer = 0 To colWidths.Length - 1
                Dim colIdx As String = (i + 1).ToString(CultureInfo.InvariantCulture)
                xw.WriteStartElement("col")
                xw.WriteAttributeString("min", colIdx)
                xw.WriteAttributeString("max", colIdx)
                xw.WriteAttributeString("width", colWidths(i).ToString("0.##", CultureInfo.InvariantCulture))
                xw.WriteAttributeString("customWidth", "1")
                xw.WriteEndElement()
            Next
            xw.WriteEndElement()

            xw.WriteStartElement("sheetData")

            ' Baris 1: Judul minimalis
            WriteRowStart(xw, 1, 24)
            WriteTextCell(xw, "A1", If(String.IsNullOrWhiteSpace(judul), "Rekap Hasil EDOM", judul), styleIdx:=1)
            xw.WriteEndElement()

            ' Baris 2: Tanggal ekspor
            WriteRowStart(xw, 2, 18)
            WriteTextCell(xw, "A2", "Diekspor pada " & DateTime.Now.ToString("dd MMM yyyy, HH:mm", New CultureInfo("id-ID")), styleIdx:=2)
            xw.WriteEndElement()

            ' Baris 4: Header tabel
            WriteRowStart(xw, 4, 28)
            For col As Integer = 0 To Headers.Length - 1
                Dim colLetter As String = ChrW(AscW("A"c) + col)
                Dim styleIdx As Integer = If(col <= 1, 3, 4)
                WriteTextCell(xw, colLetter & "4", Headers(col), styleIdx)
            Next
            xw.WriteEndElement()

            ' Baris 5 dst: Data
            Dim rowNum As Integer = 5
            For Each r In rows
                WriteRowStart(xw, rowNum, 21)
                WriteTextCell(xw, "A" & rowNum, SanitizeSpreadsheetText(r.NamaDosen), styleIdx:=5)
                WriteTextCell(xw, "B" & rowNum, SanitizeSpreadsheetText(r.MataKuliah), styleIdx:=5)
                WriteNumberCell(xw, "C" & rowNum, r.Pedagogik, styleIdx:=6)
                WriteNumberCell(xw, "D" & rowNum, r.Profesional, styleIdx:=6)
                WriteNumberCell(xw, "E" & rowNum, r.Kepribadian, styleIdx:=6)
                WriteNumberCell(xw, "F" & rowNum, r.Sosial, styleIdx:=6)
                WriteNumberCell(xw, "G" & rowNum, r.NilaiEdom, styleIdx:=6)
                WriteIntegerCell(xw, "H" & rowNum, r.JumlahMahasiswa, styleIdx:=7)
                xw.WriteEndElement()
                rowNum += 1
            Next

            xw.WriteEndElement() ' sheetData
            xw.WriteEndElement() ' worksheet
        End Using

        Return sb.ToString()
    End Function

    Private Shared Sub WriteRowStart(xw As XmlWriter, rowIndex As Integer, height As Double)
        xw.WriteStartElement("row")
        xw.WriteAttributeString("r", rowIndex.ToString(CultureInfo.InvariantCulture))
        xw.WriteAttributeString("ht", height.ToString("0.##", CultureInfo.InvariantCulture))
        xw.WriteAttributeString("customHeight", "1")
    End Sub

    Private Shared Sub WriteTextCell(xw As XmlWriter, cellRef As String, value As String, styleIdx As Integer)
        Dim cleaned = StripInvalidXmlChars(If(value, ""))
        xw.WriteStartElement("c")
        xw.WriteAttributeString("r", cellRef)
        xw.WriteAttributeString("t", "inlineStr")
        xw.WriteAttributeString("s", styleIdx.ToString(CultureInfo.InvariantCulture))
        xw.WriteStartElement("is")
        xw.WriteStartElement("t")
        If cleaned.Length > 0 AndAlso (Char.IsWhiteSpace(cleaned(0)) OrElse Char.IsWhiteSpace(cleaned(cleaned.Length - 1))) Then
            xw.WriteAttributeString("xml", "space", Nothing, "preserve")
        End If
        xw.WriteString(cleaned)
        xw.WriteEndElement()
        xw.WriteEndElement()
        xw.WriteEndElement()
    End Sub

    Private Shared Sub WriteNumberCell(xw As XmlWriter, cellRef As String, value As Double, styleIdx As Integer)
        Dim safeVal As Double = If(Double.IsNaN(value) OrElse Double.IsInfinity(value), 0.0, Math.Round(value, 2))
        xw.WriteStartElement("c")
        xw.WriteAttributeString("r", cellRef)
        xw.WriteAttributeString("s", styleIdx.ToString(CultureInfo.InvariantCulture))
        xw.WriteElementString("v", safeVal.ToString("0.00", CultureInfo.InvariantCulture))
        xw.WriteEndElement()
    End Sub

    Private Shared Sub WriteIntegerCell(xw As XmlWriter, cellRef As String, value As Integer, styleIdx As Integer)
        xw.WriteStartElement("c")
        xw.WriteAttributeString("r", cellRef)
        xw.WriteAttributeString("s", styleIdx.ToString(CultureInfo.InvariantCulture))
        xw.WriteElementString("v", value.ToString(CultureInfo.InvariantCulture))
        xw.WriteEndElement()
    End Sub

    Private Shared Function SanitizeSpreadsheetText(value As String) As String
        Dim s As String = If(value, "").Trim()
        If s.Length > 0 AndAlso (s(0) = "="c OrElse s(0) = "+"c OrElse s(0) = "-"c OrElse s(0) = "@"c OrElse s(0) = ControlChars.Tab OrElse s(0) = ControlChars.Cr) Then
            s = "'" & s
        End If
        Return s
    End Function

    Private Shared Function QuoteCsvField(value As String, sep As String) As String
        Dim s As String = If(value, "")
        Dim needsQuote As Boolean = s.Contains(sep) OrElse s.Contains("""") OrElse s.Contains(vbCr) OrElse s.Contains(vbLf)
        If needsQuote Then
            Return """" & s.Replace("""", """""") & """"
        End If
        Return s
    End Function

    Private Shared Function FormatNumberCsv(value As Double, sep As String) As String
        Dim safeVal As Double = If(Double.IsNaN(value) OrElse Double.IsInfinity(value), 0.0, Math.Round(value, 2))
        Dim culture = If(sep = ";", CultureInfo.CurrentCulture, CultureInfo.InvariantCulture)
        Return safeVal.ToString("0.00", culture)
    End Function

    Private Shared Function StripInvalidXmlChars(input As String) As String
        If String.IsNullOrEmpty(input) Then Return ""
        Dim sb As New StringBuilder(input.Length)
        For Each ch In input
            Dim code As Integer = AscW(ch)
            If code = &H9 OrElse code = &HA OrElse code = &HD OrElse (code >= &H20 AndAlso code <= &HD7FF) OrElse (code >= &HE000 AndAlso code <= &HFFFD) Then
                sb.Append(ch)
            End If
        Next
        Return sb.ToString()
    End Function

End Class
