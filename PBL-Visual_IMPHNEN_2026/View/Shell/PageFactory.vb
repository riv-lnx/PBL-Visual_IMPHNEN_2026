''' <summary>Satu menu di sidebar.</summary>
Public Class MenuItemInfo
    Public Property Key As String
    Public Property Text As String
    Public Property Icon As IconKind

    Public Sub New(key As String, text As String, icon As IconKind)
        Me.Key = key
        Me.Text = text
        Me.Icon = icon
    End Sub
End Class

''' <summary>
''' Daftar menu dan pembuat halaman per peran.
''' Menambah halaman baru cukup 2 langkah: tambahkan menunya di GetMenu, lalu tambahkan Case-nya di Create.
''' </summary>
Public Module PageFactory

    Public Function GetMenu(role As UserRole) As List(Of MenuItemInfo)
        Dim m As New List(Of MenuItemInfo)

        Select Case role
            Case UserRole.Mahasiswa
                m.Add(New MenuItemInfo("dasbor", "Dasbor", IconKind.Dashboard))
                m.Add(New MenuItemInfo("isi", "Isi EDOM", IconKind.Edit))
                m.Add(New MenuItemInfo("riwayat", "Riwayat", IconKind.History))

            Case UserRole.Dosen
                m.Add(New MenuItemInfo("dasbor", "Dasbor", IconKind.Dashboard))
                m.Add(New MenuItemInfo("hasil", "Hasil EDOM", IconKind.Report))

            Case Else   ' Admin
                m.Add(New MenuItemInfo("dasbor", "Dasbor", IconKind.Dashboard))
                m.Add(New MenuItemInfo("akun-mahasiswa", "Akun Mahasiswa", IconKind.Users))
                m.Add(New MenuItemInfo("akun-dosen", "Akun Dosen", IconKind.Users))
                m.Add(New MenuItemInfo("akademik", "Data Akademik", IconKind.School))
                m.Add(New MenuItemInfo("instrumen", "Instrumen EDOM", IconKind.Document))
                m.Add(New MenuItemInfo("hasil", "Hasil EDOM", IconKind.Report))
        End Select

        Return m
    End Function

    ''' <summary>Membuat halaman baru untuk menu tertentu. Menu yang belum dibuat menampilkan PlaceholderPage.</summary>
    Public Function Create(role As UserRole, key As String) As BasePage
        If role = UserRole.Mahasiswa Then
            Select Case key
                Case "dasbor" : Return New DasborMahasiswaPage()
                Case "isi" : Return New IsiEdomPage()
                Case "riwayat" : Return New RiwayatPage()
            End Select
        ElseIf role = UserRole.Dosen Then
            Select Case key
                Case "dasbor" : Return New DasborDosenPage()
                Case "hasil" : Return New HasilEdomDosenPage()
            End Select
        ElseIf role = UserRole.Admin Then
            Select Case key
                Case "dasbor" : Return New DasborAdminPage()
                Case "akun-mahasiswa" : Return New AkunMahasiswaPage()
                Case "akun-dosen" : Return New AkunDosenPage()
                Case "akun" : Return New AkunMahasiswaPage() ' Fallback kompatibilitas
                Case "akademik" : Return New DataAkademikPage()
                Case "instrumen" : Return New InstrumenEdomPage()
                Case "hasil" : Return New HasilEdomAdminPage()
            End Select
        End If

        ' TODO: tambahkan Case untuk Dosen di sini saat halamannya sudah dibuat.

        Dim item As MenuItemInfo = GetMenu(role).FirstOrDefault(Function(x) x.Key = key)
        Return New PlaceholderPage(If(item IsNot Nothing, item.Text, key))
    End Function

End Module
