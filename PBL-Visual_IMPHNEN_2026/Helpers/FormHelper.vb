''' <summary>
''' Fungsi umum untuk Form: dialog pesan seragam dan fullscreen.
''' Gunakan ini, bukan MessageBox.Show(...) langsung, agar judul dan ikon konsisten.
''' </summary>
Public Module FormHelper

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

End Module