Imports System.Drawing.Text

''' <summary>Daftar ikon yang tersedia. Dipakai sebagai properti di Designer (SidebarButton.Icon, RoundedButton.Icon).</summary>
Public Enum IconKind
    None
    Dashboard
    Users
    Calendar
    Document
    Checklist
    School
    Report
    Edit
    History
    Power
    Add
    Delete
    Refresh
    Save
    Cancel
    Lock
    Unlock
    Star
    Check
    Export
    Filter
    Search
    Eye
    EyeSlash
End Enum

''' <summary>
''' Ikon memakai font bawaan Windows (Segoe Fluent Icons di Windows 11, Segoe MDL2 Assets di Windows 10),
''' jadi tidak perlu file gambar. Ingin ikon lain? Buka aplikasi Character Map, pilih font itu,
''' lalu tambahkan kode karakternya di GetGlyph.
''' </summary>
Public Module IconHelper

    Private _family As String = Nothing
    Private ReadOnly _fonts As New Dictionary(Of Single, Font)

    Private Function ResolveFamily() As String
        If _family Is Nothing Then
            _family = "Segoe MDL2 Assets"
            Using installed As New InstalledFontCollection()
                For Each fam As FontFamily In installed.Families
                    If fam.Name = "Segoe Fluent Icons" Then
                        _family = fam.Name
                        Exit For
                    End If
                Next
            End Using
        End If
        Return _family
    End Function

    ''' <summary>Font ikon (di-cache, jangan di-Dispose).</summary>
    Public Function GetFont(sizeInPoints As Single) As Font
        Dim cached As Font = Nothing
        If Not _fonts.TryGetValue(sizeInPoints, cached) Then
            cached = New Font(ResolveFamily(), sizeInPoints, FontStyle.Regular, GraphicsUnit.Point)
            _fonts(sizeInPoints) = cached
        End If
        Return cached
    End Function

    Public Function GetGlyph(kind As IconKind) As String
        Select Case kind
            Case IconKind.Dashboard : Return ChrW(&HE80F)
            Case IconKind.Users : Return ChrW(&HE716)
            Case IconKind.Calendar : Return ChrW(&HE787)
            Case IconKind.Document : Return ChrW(&HE8A5)
            Case IconKind.Checklist : Return ChrW(&HE73E)
            Case IconKind.School : Return ChrW(&HE7BE)
            Case IconKind.Report : Return ChrW(&HE9D2)
            Case IconKind.Edit : Return ChrW(&HE70F)
            Case IconKind.History : Return ChrW(&HE81C)
            Case IconKind.Power : Return ChrW(&HE7E8)
            Case IconKind.Add : Return ChrW(&HE710)
            Case IconKind.Delete : Return ChrW(&HE74D)
            Case IconKind.Refresh : Return ChrW(&HE72C)
            Case IconKind.Save : Return ChrW(&HE74E)
            Case IconKind.Cancel : Return ChrW(&HE711)
            Case IconKind.Lock : Return ChrW(&HE72E)
            Case IconKind.Unlock : Return ChrW(&HE785)
            Case IconKind.Star : Return ChrW(&HE735)
            Case IconKind.Check : Return ChrW(&HE73E)
            Case IconKind.Export : Return ChrW(&HEDE1)
            Case IconKind.Filter : Return ChrW(&HE71C)
            Case IconKind.Search : Return ChrW(&HE721)
            Case IconKind.Eye : Return ChrW(&HE890)
            Case IconKind.EyeSlash : Return ChrW(&HED1A)
            Case Else : Return ""
        End Select
    End Function

End Module
