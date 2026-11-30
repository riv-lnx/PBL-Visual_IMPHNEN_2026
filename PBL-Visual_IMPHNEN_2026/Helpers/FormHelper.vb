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

End Module