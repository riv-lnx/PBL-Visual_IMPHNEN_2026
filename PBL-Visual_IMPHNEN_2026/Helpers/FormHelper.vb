Imports System.Runtime.InteropServices

''' <summary>
''' Fungsi umum untuk Form: dialog pesan seragam, helper modal modern (drag & border), dan fullscreen.
''' Gunakan ini, bukan MessageBox.Show(...) langsung, agar judul dan ikon konsisten.
''' </summary>
Public Module FormHelper

    <DllImport("user32.dll")>
    Private Function ReleaseCapture() As Boolean
    End Function

    <DllImport("user32.dll")>
    Private Function SendMessage(hWnd As IntPtr, msg As Integer, wParam As Integer, lParam As Integer) As IntPtr
    End Function

    Private Const WM_NCLBUTTONDOWN As Integer = &HA1
    Private Const HTCAPTION As Integer = 2

    ''' <summary>
    ''' Mengaktifkan drag jendela pada header modal tanpa border (FormBorderStyle.None),
    ''' serta menutup form saat tombol Escape ditekan.
    ''' </summary>
    Public Sub SetupModernModal(form As Form, ParamArray dragControls() As Control)
        If form Is Nothing Then Return
        DisableLabelMnemonics(form)
        form.KeyPreview = True
        AddHandler form.KeyDown, Sub(s, e)
                                     If e.KeyCode = Keys.Escape Then
                                         form.DialogResult = DialogResult.Cancel
                                         form.Close()
                                     End If
                                 End Sub
        AddHandler form.Paint, Sub(s, e)
                                   Using pen As New Pen(Color.FromArgb(203, 213, 225), 1)
                                       e.Graphics.DrawRectangle(pen, 0, 0, form.ClientSize.Width - 1, form.ClientSize.Height - 1)
                                   End Using
                               End Sub
        For Each ctrl In dragControls
            If ctrl Is Nothing Then Continue For
            AddHandler ctrl.MouseDown, Sub(s, e)
                                           If e.Button = MouseButtons.Left Then
                                               ReleaseCapture()
                                               SendMessage(form.Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0)
                                           End If
                                       End Sub
        Next
    End Sub

    ''' <summary>Menonaktifkan mnemonic (&amp;) pada seluruh Label anak agar simbol '&amp;' selalu tampil utuh.</summary>
    Public Sub DisableLabelMnemonics(root As Control)
        If root Is Nothing Then Return
        For Each c As Control In root.Controls
            Dim lbl = TryCast(c, Label)
            If lbl IsNot Nothing Then lbl.UseMnemonic = False
            If c.HasChildren Then DisableLabelMnemonics(c)
        Next
    End Sub

#Region "Dialog Pesan"

    Public Sub ShowInfo(message As String, Optional title As String = "Informasi")
        MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Public Sub ShowWarning(message As String, Optional title As String = "Peringatan")
        MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning)
    End Sub

    Public Sub ShowError(message As String, Optional title As String = "Kesalahan")
        MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Sub

    ''' <summary>Dialog Ya/Tidak. True bila pengguna memilih Ya.</summary>
    Public Function Confirm(message As String, Optional title As String = "Konfirmasi") As Boolean
        Return MessageBox.Show(message, title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes
    End Function

#End Region

#Region "Fullscreen"

    ''' <summary>
    ''' enable = True  -> fullscreen tanpa border (menutup taskbar).
    ''' enable = False -> kembali ke maximize biasa dengan title bar.
    ''' </summary>
    Public Sub SetFullscreen(form As Form, enable As Boolean)
        form.WindowState = FormWindowState.Normal   ' reset dulu agar taskbar ikut tertutup
        form.FormBorderStyle = If(enable, FormBorderStyle.None, FormBorderStyle.Sizable)
        form.WindowState = FormWindowState.Maximized
    End Sub

#End Region

#Region "Daftar Baris"

    ''' <summary>
    ''' Isi sebuah panel dengan daftar ListRow (urutan tampil = urutan di list).
    ''' Isi lama dibuang. Dipakai untuk daftar "pengajuan terbaru", "jadwal terdekat", dll.
    ''' </summary>
    Public Sub FillRows(host As Control, rows As IList(Of ListRow))
        host.SuspendLayout()

        For i As Integer = host.Controls.Count - 1 To 0 Step -1
            Dim old As Control = host.Controls(i)
            host.Controls.RemoveAt(i)
            old.Dispose()
        Next

        ' Dock = Top menumpuk dari kontrol yang ditambahkan TERAKHIR, jadi tambahkan dari bawah ke atas
        Dim rowHeight As Integer = RoundedHelper.Px(host, ListRow.DefaultRowHeight)
        For i As Integer = rows.Count - 1 To 0 Step -1
            rows(i).Height = rowHeight
            rows(i).Dock = DockStyle.Top
            host.Controls.Add(rows(i))
        Next

        host.ResumeLayout()
    End Sub

#End Region

#Region "Helper Dropdown / ComboBox"

    ''' <summary>
    ''' Mengambil ID numerik (Long) dari ComboBox secara aman tanpa risiko InvalidCastException.
    ''' </summary>
    Public Function GetSelectedId(cmb As ComboBox) As Long
        If cmb Is Nothing Then Return 0L
        If cmb.SelectedValue Is Nothing AndAlso cmb.SelectedItem Is Nothing Then Return 0L

        If TypeOf cmb.SelectedValue Is Long Then
            Return CLng(cmb.SelectedValue)
        ElseIf TypeOf cmb.SelectedValue Is Integer Then
            Return CLng(CInt(cmb.SelectedValue))
        ElseIf TypeOf cmb.SelectedValue Is DropdownItemModel Then
            Return DirectCast(cmb.SelectedValue, DropdownItemModel).Key
        ElseIf TypeOf cmb.SelectedValue Is KeyValuePair(Of Long, String) Then
            Return DirectCast(cmb.SelectedValue, KeyValuePair(Of Long, String)).Key
        End If

        If TypeOf cmb.SelectedItem Is DropdownItemModel Then
            Return DirectCast(cmb.SelectedItem, DropdownItemModel).Key
        ElseIf TypeOf cmb.SelectedItem Is KeyValuePair(Of Long, String) Then
            Return DirectCast(cmb.SelectedItem, KeyValuePair(Of Long, String)).Key
        End If

        If cmb.SelectedValue IsNot Nothing Then
            Dim strVal As String = cmb.SelectedValue.ToString()
            Dim parsed As Long = 0
            If Long.TryParse(strVal, parsed) Then Return parsed
        End If

        Return 0L
    End Function

    ''' <summary>
    ''' Memilih item ComboBox berdasarkan ID numerik (Long) dengan mencocokkan Item DropdownItemModel secara langsung.
    ''' Sangat andal dalam siklus hidup WinForms dan memastikan SelectedIndex terpilih dengan benar tanpa risiko kegagalan binding.
    ''' </summary>
    Public Sub SetSelectedId(cmb As ComboBox, id As Long)
        If cmb Is Nothing Then Return
        If id <= 0 Then
            If cmb.Items.Count > 0 Then cmb.SelectedIndex = 0
            Return
        End If

        For i As Integer = 0 To cmb.Items.Count - 1
            Dim item As DropdownItemModel = TryCast(cmb.Items(i), DropdownItemModel)
            If item IsNot Nothing AndAlso item.Key = id Then
                cmb.SelectedIndex = i
                Return
            End If
            If TypeOf cmb.Items(i) Is KeyValuePair(Of Long, String) Then
                Dim kv = DirectCast(cmb.Items(i), KeyValuePair(Of Long, String))
                If kv.Key = id Then
                    cmb.SelectedIndex = i
                    Return
                End If
            End If
        Next

        ' Fallback coba set SelectedValue
        Try
            cmb.SelectedValue = id
        Catch
        End Try
    End Sub

#End Region

#Region "Tata Letak Responsif & DPI"

    ''' <summary>
    ''' Mengatur posisi vertikal judul, subjudul, aksen kiri, dan tombol tutup pada header modal
    ''' secara dinamis berdasarkan tinggi font aktual dan DPI agar tidak pernah saling menempel/menumpuk.
    ''' </summary>
    Public Sub LayoutModalHeader(pnlHeader As Panel, pnlAccent As Panel, lblTitle As Label, lblSubtitle As Label,
                                 btnClose As Control, Optional rightBadge As Control = Nothing)
        If pnlHeader Is Nothing OrElse lblTitle Is Nothing Then Return
        Dim padLeft As Integer = RoundedHelper.Px(pnlHeader, 20)
        Dim padRight As Integer = RoundedHelper.Px(pnlHeader, 16)
        Dim padTop As Integer = RoundedHelper.Px(pnlHeader, 12)
        Dim padBottom As Integer = RoundedHelper.Px(pnlHeader, 12)
        Dim gapTitleSub As Integer = RoundedHelper.Px(pnlHeader, 6)
        Dim accentW As Integer = RoundedHelper.Px(pnlHeader, 4)
        Dim textLeft As Integer = padLeft + accentW + RoundedHelper.Px(pnlHeader, 10)

        Dim rightLimit As Integer = pnlHeader.ClientSize.Width - padRight
        If btnClose IsNot Nothing Then
            Dim closeSz As Integer = RoundedHelper.Px(pnlHeader, 34)
            btnClose.Size = New Size(closeSz, closeSz)
            rightLimit -= closeSz + RoundedHelper.Px(pnlHeader, 10)
        End If
        If rightBadge IsNot Nothing AndAlso rightBadge.Visible Then
            Dim badgeH As Integer = Math.Max(RoundedHelper.Px(pnlHeader, 28), rightBadge.PreferredSize.Height + RoundedHelper.Px(pnlHeader, 8))
            Dim badgeW As Integer = Math.Max(RoundedHelper.Px(pnlHeader, 140), rightBadge.PreferredSize.Width + RoundedHelper.Px(pnlHeader, 20))
            rightBadge.Size = New Size(badgeW, badgeH)
            rightLimit -= badgeW + RoundedHelper.Px(pnlHeader, 12)
        End If

        Dim textW As Integer = Math.Max(RoundedHelper.Px(pnlHeader, 120), rightLimit - textLeft)
        Dim titleH As Integer = Math.Max(lblTitle.PreferredHeight, TextRenderer.MeasureText("Ag", lblTitle.Font, Size.Empty, TextFormatFlags.NoPadding).Height)
        lblTitle.AutoSize = False
        lblTitle.AutoEllipsis = True
        lblTitle.Location = New Point(textLeft, padTop)
        lblTitle.Size = New Size(textW, titleH + 2)

        Dim bottomTextY As Integer = lblTitle.Bottom
        If lblSubtitle IsNot Nothing Then
            Dim subH As Integer = Math.Max(lblSubtitle.PreferredHeight, TextRenderer.MeasureText("Ag", lblSubtitle.Font, Size.Empty, TextFormatFlags.NoPadding).Height)
            lblSubtitle.AutoSize = False
            lblSubtitle.AutoEllipsis = True
            lblSubtitle.Location = New Point(textLeft, lblTitle.Bottom + gapTitleSub)
            lblSubtitle.Size = New Size(textW, subH + 2)
            bottomTextY = lblSubtitle.Bottom
        End If

        Dim targetHeaderH As Integer = bottomTextY + padBottom
        If pnlHeader.Height <> targetHeaderH Then pnlHeader.Height = targetHeaderH

        If pnlAccent IsNot Nothing Then
            pnlAccent.Location = New Point(padLeft, lblTitle.Top + RoundedHelper.Px(pnlHeader, 2))
            pnlAccent.Size = New Size(accentW, Math.Max(RoundedHelper.Px(pnlHeader, 24), bottomTextY - lblTitle.Top - RoundedHelper.Px(pnlHeader, 4)))
        End If

        Dim rightX As Integer = pnlHeader.ClientSize.Width - padRight
        If btnClose IsNot Nothing Then
            btnClose.Location = New Point(rightX - btnClose.Width, (pnlHeader.ClientSize.Height - btnClose.Height) \ 2)
            rightX = btnClose.Left - RoundedHelper.Px(pnlHeader, 10)
        End If
        If rightBadge IsNot Nothing AndAlso rightBadge.Visible Then
            rightBadge.Location = New Point(rightX - rightBadge.Width, (pnlHeader.ClientSize.Height - rightBadge.Height) \ 2)
        End If
    End Sub

    ''' <summary>
    ''' Mengatur posisi vertikal heading &amp; subheading pada header halaman (Dasbor / Hasil EDOM)
    ''' berdasarkan tinggi font aktual agar tidak rapat/tumpang tindih pada 125%/150% DPI.
    ''' </summary>
    Public Sub LayoutPageHeader(pnlHeader As Panel, lblHeading As Label, lblSub As Label, Optional rightReserve As Integer = 0)
        If pnlHeader Is Nothing OrElse lblHeading Is Nothing Then Return
        Dim gap As Integer = RoundedHelper.Px(pnlHeader, 4)
        Dim padBottom As Integer = RoundedHelper.Px(pnlHeader, 8)
        Dim textW As Integer = Math.Max(RoundedHelper.Px(pnlHeader, 180), pnlHeader.ClientSize.Width - rightReserve - RoundedHelper.Px(pnlHeader, 12))
        Dim headH As Integer = Math.Max(lblHeading.PreferredHeight, TextRenderer.MeasureText("Ag", lblHeading.Font, Size.Empty, TextFormatFlags.NoPadding).Height)

        lblHeading.AutoSize = False
        lblHeading.AutoEllipsis = True
        lblHeading.Location = New Point(0, 0)
        lblHeading.Size = New Size(textW, headH + 2)

        Dim bottomY As Integer = lblHeading.Bottom
        If lblSub IsNot Nothing Then
            Dim subH As Integer = Math.Max(lblSub.PreferredHeight, TextRenderer.MeasureText("Ag", lblSub.Font, Size.Empty, TextFormatFlags.NoPadding).Height)
            lblSub.AutoSize = False
            lblSub.AutoEllipsis = True
            lblSub.Location = New Point(RoundedHelper.Px(pnlHeader, 2), lblHeading.Bottom + gap)
            lblSub.Size = New Size(textW, subH + 2)
            bottomY = lblSub.Bottom
        End If

        Dim targetH As Integer = Math.Max(RoundedHelper.Px(pnlHeader, 56), bottomY + padBottom)
        If pnlHeader.Height <> targetH Then pnlHeader.Height = targetH
    End Sub

    ''' <summary>
    ''' Menyesuaikan tinggi kontainer kartu statistik (TableLayoutPanel) berdasarkan tinggi font aktual StatCard.
    ''' </summary>
    Public Sub SyncStatCardContainerHeight(tblStats As TableLayoutPanel, Optional parentTable As TableLayoutPanel = Nothing, Optional parentRowIndex As Integer = -1)
        If tblStats Is Nothing Then Return
        Dim maxCardH As Integer = 0
        For Each c As Control In tblStats.Controls
            Dim sc = TryCast(c, StatCard)
            If sc IsNot Nothing Then
                maxCardH = Math.Max(maxCardH, sc.GetRequiredHeight())
            End If
        Next
        If maxCardH <= 0 Then Return

        Dim targetH As Integer = maxCardH + tblStats.Padding.Vertical
        If parentTable IsNot Nothing AndAlso parentRowIndex >= 0 AndAlso parentRowIndex < parentTable.RowStyles.Count Then
            Dim rowH As Single = CSng(targetH + tblStats.Margin.Vertical)
            parentTable.RowStyles(parentRowIndex).SizeType = SizeType.Absolute
            If Math.Abs(parentTable.RowStyles(parentRowIndex).Height - rowH) > 0.5F Then
                parentTable.RowStyles(parentRowIndex).Height = rowH
            End If
        Else
            If tblStats.Height <> targetH Then tblStats.Height = targetH
        End If
    End Sub

#End Region

End Module