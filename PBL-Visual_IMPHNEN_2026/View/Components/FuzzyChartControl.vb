Imports System.Drawing.Drawing2D
Imports System.Globalization
Imports System.Text.Json

Public Class FuzzyChartControl
    Inherits Control

    Private Shared ReadOnly InputNames As String() = {
        "Sangat Kecil", "Kecil", "Sedang", "Besar", "Sangat Besar"
    }
    Private Shared ReadOnly OutputNames As String() = {
        "Sangat Kurang", "Kurang", "Cukup", "Baik", "Sangat Baik"
    }
    Private Shared ReadOnly MfPoints As Double(,) = {
        {20.0, 20.0, 40.0},
        {20.0, 40.0, 60.0},
        {40.0, 60.0, 80.0},
        {60.0, 80.0, 100.0},
        {80.0, 100.0, 100.0}
    }
    Private Shared ReadOnly CategoryColors As Color() = {
        Color.FromArgb(220, 38, 38),
        Color.FromArgb(234, 88, 12),
        Color.FromArgb(202, 138, 4),
        Color.FromArgb(2, 132, 199),
        Color.FromArgb(22, 163, 74)
    }

    Private _title As String = "Fungsi Keanggotaan"
    Private _isOutput As Boolean
    Private _value As Double
    Private _category As String = ""
    Private _average As Double?
    Private _degrees As Double() = New Double(4) {}
    Private _errorMessage As String = ""
    Private _outOfRange As Boolean

    Public ReadOnly Property HasDataError As Boolean
        Get
            Return _errorMessage <> ""
        End Get
    End Property

    Public Sub New()
        SetStyle(ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.UserPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or
                 ControlStyles.ResizeRedraw, True)
        DoubleBuffered = True
        BackColor = Color.White
        Font = New Font("Segoe UI", 9.0F, FontStyle.Regular)
        MinimumSize = New Size(320, 210)
    End Sub

    Public Sub SetInputGraph(title As String, json As String, inputKey As String)
        _title = title
        _isOutput = False
        _average = Nothing
        _errorMessage = ""
        Array.Clear(_degrees, 0, _degrees.Length)
        Try
            If String.IsNullOrWhiteSpace(json) Then Throw New JsonException("Data fuzzy belum tersedia.")
            Using document = JsonDocument.Parse(json)
                Dim root = document.RootElement
                Dim input = root.GetProperty("input")
                Dim inputValues = root.GetProperty("derajat_input")
                _value = input.GetProperty(inputKey).GetDouble()
                Dim degrees = inputValues.GetProperty(inputKey)
                For i As Integer = 0 To InputNames.Length - 1
                    _degrees(i) = degrees.GetProperty(InputNames(i)).GetDouble()
                    If _degrees(i) < 0 OrElse _degrees(i) > 1 Then
                        Throw New JsonException("Derajat keanggotaan input harus berada pada rentang 0-1.")
                    End If
                Next
            End Using
            _outOfRange = _value < 20.0 OrElse _value > 100.0
        Catch ex As Exception
            _errorMessage = "Data grafik tidak lengkap atau rusak: " & ex.Message
        End Try
        Invalidate()
    End Sub

    Public Sub SetOutputGraph(json As String, rataRataKriteria As Double?)
        _title = "Nilai EDOM"
        _isOutput = True
        _average = rataRataKriteria
        _errorMessage = ""
        Array.Clear(_degrees, 0, _degrees.Length)
        Try
            If String.IsNullOrWhiteSpace(json) Then Throw New JsonException("Data fuzzy belum tersedia.")
            Using document = JsonDocument.Parse(json)
                Dim output = document.RootElement.GetProperty("output")
                _value = output.GetProperty("nilai_fuzzy").GetDouble()
                _category = output.GetProperty("kategori").GetString()
                If String.IsNullOrWhiteSpace(_category) Then Throw New JsonException("Kategori hasil tidak tersedia.")
                Dim activations = output.GetProperty("aktivasi")
                For i As Integer = 0 To OutputNames.Length - 1
                    _degrees(i) = activations.GetProperty(OutputNames(i)).GetDouble()
                    If _degrees(i) < 0 OrElse _degrees(i) > 1 Then
                        Throw New JsonException("Derajat aktivasi harus berada pada rentang 0-1.")
                    End If
                Next
            End Using
            _outOfRange = _value < 20.0 OrElse _value > 100.0
        Catch ex As Exception
            _errorMessage = "Data grafik tidak lengkap atau rusak: " & ex.Message
        End Try
        Invalidate()
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)
        Dim g = e.Graphics
        g.Clear(RoundedHelper.GetParentBackColor(Me, Color.FromArgb(245, 247, 250)))
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.PixelOffsetMode = PixelOffsetMode.HighQuality
        g.TextRenderingHint = Drawing.Text.TextRenderingHint.ClearTypeGridFit

        Dim card = New Rectangle(0, 0, Math.Max(1, Width - 1), Math.Max(1, Height - 1))
        Using path = RoundedHelper.RoundedRectPath(card, 10)
            Using fill As New SolidBrush(Color.White)
                g.FillPath(fill, path)
            End Using
            Using border As New Pen(Color.FromArgb(226, 232, 240), 1.0F)
                g.DrawPath(border, path)
            End Using
        End Using

        Using titleFont As New Font("Segoe UI", 10.0F, FontStyle.Bold)
            TextRenderer.DrawText(g, _title, titleFont, New Rectangle(14, 9, Width - 28, 22),
                                  AppTheme.Dark, TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis)
        End Using

        If _isOutput Then
            DrawOutputBadge(g)
            Dim averageText = If(_average.HasValue,
                "Rata-rata kriteria: " & _average.Value.ToString("0.00", CultureInfo.InvariantCulture),
                "Rata-rata kriteria: -")
            Using averageFont As New Font("Segoe UI", 8.0F, FontStyle.Regular)
                TextRenderer.DrawText(g, averageText, averageFont, New Rectangle(14, 31, Width - 28, 16),
                                      AppTheme.TextSecondary, TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis)
            End Using
        ElseIf _outOfRange AndAlso _errorMessage = "" Then
            Using warningFont As New Font("Segoe UI", 7.5F, FontStyle.Regular)
                TextRenderer.DrawText(g, "Nilai " & _value.ToString("0.00", CultureInfo.InvariantCulture) &
                                      " di luar rentang; garis ditampilkan pada batas sumbu.",
                                      warningFont, New Rectangle(14, 31, Width - 28, 16),
                                      Color.FromArgb(185, 28, 28),
                                      TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis)
            End Using
        End If

        Dim plot = New Rectangle(48, 53, Math.Max(1, Width - 64), Math.Max(1, Height - 96))
        If plot.Width < 80 OrElse plot.Height < 70 Then Return
        DrawAxes(g, plot)

        If _errorMessage <> "" Then
            Using errorFont As New Font("Segoe UI", 8.5F, FontStyle.Regular)
                TextRenderer.DrawText(g, _errorMessage, errorFont,
                                      New Rectangle(plot.Left + 8, plot.Top + 8, plot.Width - 16, plot.Height - 16),
                                      Color.FromArgb(185, 28, 28),
                                      TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.WordBreak)
            End Using
            Return
        End If

        If _isOutput Then
            DrawAggregate(g, plot)
            DrawMembershipCurves(g, plot, OutputNames, 1.0F)
            DrawValueLine(g, plot, _value, True)
        Else
            DrawInputAreas(g, plot)
            DrawMembershipCurves(g, plot, InputNames, 2.0F)
            DrawValueLine(g, plot, _value, False)
            DrawInputDegreeLabels(g, plot)
        End If
        DrawLegend(g, plot)
    End Sub

    Private Sub DrawAxes(g As Graphics, plot As Rectangle)
        Using plotBackground As New SolidBrush(Color.FromArgb(248, 250, 252))
            g.FillRectangle(plotBackground, plot)
        End Using
        Using gridPen As New Pen(Color.FromArgb(226, 232, 240), 1.0F) With {.DashStyle = DashStyle.Dot}
            Using axisFont As New Font("Segoe UI", 7.0F)
                For i As Integer = 0 To 4
                    Dim mu = i / 4.0
                    Dim y = MapY(mu, plot)
                    g.DrawLine(gridPen, plot.Left, y, plot.Right, y)
                    TextRenderer.DrawText(g, mu.ToString("0.0", CultureInfo.InvariantCulture), axisFont,
                                          New Rectangle(14, CInt(y) - 8, 29, 16), AppTheme.TextSecondary,
                                          TextFormatFlags.Right Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPadding)
                Next
                For x As Integer = 20 To 100 Step 20
                    Dim px = MapX(x, plot)
                    g.DrawLine(gridPen, px, plot.Top, px, plot.Bottom)
                    TextRenderer.DrawText(g, x.ToString(CultureInfo.InvariantCulture), axisFont,
                                          New Rectangle(CInt(px) - 15, plot.Bottom + 3, 30, 13), AppTheme.TextSecondary,
                                          TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPadding)
                Next
            End Using
        End Using
        Using axisPen As New Pen(Color.FromArgb(100, 116, 139), 1.0F)
            g.DrawLine(axisPen, plot.Left, plot.Top, plot.Left, plot.Bottom)
            g.DrawLine(axisPen, plot.Left, plot.Bottom, plot.Right, plot.Bottom)
        End Using
        Dim state = g.Save()
        g.TranslateTransform(11, plot.Top + plot.Height / 2.0F)
        g.RotateTransform(-90)
        Using axisTitleFont As New Font("Segoe UI", 7.5F, FontStyle.Regular)
            Using axisTitleBrush As New SolidBrush(AppTheme.TextSecondary)
                Using sf As New StringFormat() With {
                    .Alignment = StringAlignment.Center,
                    .LineAlignment = StringAlignment.Center
                }
                    g.DrawString("Membership", axisTitleFont, axisTitleBrush, New RectangleF(-45, -8, 90, 16), sf)
                End Using
            End Using
        End Using
        g.Restore(state)
    End Sub

    Private Sub DrawInputAreas(g As Graphics, plot As Rectangle)
        For i As Integer = 0 To 4
            If _degrees(i) <= 0 Then Continue For
            Dim points As New List(Of PointF) From {New PointF(MapX(20, plot), plot.Bottom)}
            For x As Integer = 20 To 100
                Dim y = Math.Min(_degrees(i), Membership(x, i))
                points.Add(New PointF(MapX(x, plot), MapY(y, plot)))
            Next
            points.Add(New PointF(MapX(100, plot), plot.Bottom))
            Using brush As New SolidBrush(Color.FromArgb(48, CategoryColors(i)))
                g.FillPolygon(brush, points.ToArray())
            End Using
        Next
    End Sub

    Private Sub DrawAggregate(g As Graphics, plot As Rectangle)
        Dim points As New List(Of PointF) From {New PointF(MapX(20, plot), plot.Bottom)}
        For x As Integer = 20 To 100
            points.Add(New PointF(MapX(x, plot), MapY(AggregateMembership(x), plot)))
        Next
        points.Add(New PointF(MapX(100, plot), plot.Bottom))
        Using brush As New SolidBrush(Color.FromArgb(72, 0, 105, 180))
            g.FillPolygon(brush, points.ToArray())
        End Using
        Using line As New Pen(Color.FromArgb(0, 91, 159), 1.8F)
            g.DrawLines(line, points.Skip(1).Take(81).ToArray())
        End Using
    End Sub

    Private Sub DrawMembershipCurves(g As Graphics, plot As Rectangle, names As String(), thickness As Single)
        For i As Integer = 0 To 4
            Dim points As New List(Of PointF)()
            For x As Integer = 20 To 100
                points.Add(New PointF(MapX(x, plot), MapY(Membership(x, i), plot)))
            Next
            Using line As New Pen(Color.FromArgb(155, CategoryColors(i)), thickness)
                g.DrawLines(line, points.ToArray())
            End Using
        Next
    End Sub

    Private Sub DrawInputDegreeLabels(g As Graphics, plot As Rectangle)
        For i As Integer = 0 To 4
            If _degrees(i) <= 0.001 Then Continue For
            Dim x = MfPoints(i, 1)
            Dim px = MapX(x, plot)
            Dim py = MapY(_degrees(i), plot)
            Using dot As New SolidBrush(CategoryColors(i))
                g.FillEllipse(dot, px - 3.0F, py - 3.0F, 6.0F, 6.0F)
            End Using
            Dim label = InputNames(i) & " " & _degrees(i).ToString("0.00", CultureInfo.InvariantCulture)
            Using labelFont As New Font("Segoe UI", 7.0F, FontStyle.Bold)
                Dim labelLeft = Math.Max(plot.Left, Math.Min(plot.Right - 82, CInt(px) - 41))
                Dim labelTop = If(py - 20 < plot.Top + 2, CInt(py) + 5, CInt(py) - 20)
                Dim rect = New Rectangle(labelLeft, labelTop, 82, 16)
                TextRenderer.DrawText(g, label, labelFont, rect, CategoryColors(i),
                                      TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis)
            End Using
        Next
    End Sub

    Private Sub DrawValueLine(g As Graphics, plot As Rectangle, value As Double, isCentroid As Boolean)
        Dim x = MapX(value, plot)
        Using line As New Pen(Color.Black, If(isCentroid, 2.8F, 2.4F))
            g.DrawLine(line, x, plot.Top, x, plot.Bottom)
        End Using
        Dim label = value.ToString("0.00", CultureInfo.InvariantCulture)
        If isCentroid Then label &= " • " & _category
        Using labelFont As New Font("Segoe UI", 7.5F, FontStyle.Bold)
            Dim boxW As Integer = If(isCentroid, 136, 92)
            Dim labelLeft As Integer = Math.Max(plot.Left + 2, Math.Min(plot.Right - boxW - 2, CInt(x) - boxW \ 2))
            Dim rect = New Rectangle(labelLeft, plot.Top + 2, Math.Min(boxW, Math.Max(10, plot.Width - 4)), 16)
            TextRenderer.DrawText(g, label, labelFont, rect, Color.Black,
                                  TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPrefix)
        End Using
    End Sub

    Private Sub DrawOutputBadge(g As Graphics)
        If _errorMessage <> "" Then Return
        Dim badge = New Rectangle(Math.Max(Width - 142, 150), 10, 128, 22)
        Using brush As New SolidBrush(Color.FromArgb(224, 242, 254))
            Using path = RoundedHelper.RoundedRectPath(badge, 8)
                g.FillPath(brush, path)
            End Using
        End Using
        Using badgeFont As New Font("Segoe UI", 8.0F, FontStyle.Bold)
            TextRenderer.DrawText(g, _category, badgeFont, badge, Color.FromArgb(3, 105, 161),
                                  TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis)
        End Using
    End Sub

    Private Sub DrawLegend(g As Graphics, plot As Rectangle)
        Dim names = If(_isOutput, OutputNames, InputNames)
        Dim x = plot.Left
        Dim y = Height - 19
        Using legendFont As New Font("Segoe UI", 7.0F, FontStyle.Regular)
            For i As Integer = 0 To names.Length - 1
                Dim labelWidth = TextRenderer.MeasureText(names(i), legendFont).Width
                Dim itemWidth = labelWidth + 18
                If x + itemWidth > Width - 6 Then Exit For
                Using swatch As New SolidBrush(CategoryColors(i))
                    g.FillRectangle(swatch, x, y + 4, 8, 8)
                End Using
                TextRenderer.DrawText(g, names(i), legendFont, New Rectangle(x + 11, y, labelWidth + 4, 16),
                                      AppTheme.TextSecondary, TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPadding)
                x += itemWidth + 4
            Next
        End Using
    End Sub

    Private Function AggregateMembership(x As Double) As Double
        Dim result As Double = 0
        For i As Integer = 0 To 4
            result = Math.Max(result, Math.Min(_degrees(i), Membership(x, i)))
        Next
        Return result
    End Function

    Private Shared Function Membership(x As Double, index As Integer) As Double
        Dim a = MfPoints(index, 0)
        Dim b = MfPoints(index, 1)
        Dim c = MfPoints(index, 2)
        If x < a OrElse x > c Then Return 0
        If x = b Then Return 1
        If x < b Then Return If(b = a, 1, (x - a) / (b - a))
        Return If(c = b, 1, (c - x) / (c - b))
    End Function

    Private Shared Function MapX(value As Double, plot As Rectangle) As Single
        Dim bounded = Math.Max(20.0, Math.Min(100.0, value))
        Return CSng(plot.Left + ((bounded - 20.0) / 80.0) * plot.Width)
    End Function

    Private Shared Function MapY(value As Double, plot As Rectangle) As Single
        Return CSng(plot.Bottom - Math.Max(0.0, Math.Min(1.0, value)) * plot.Height)
    End Function
End Class
