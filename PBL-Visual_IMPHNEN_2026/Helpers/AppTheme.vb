''' <summary>
''' Warna standar aplikasi (mengikuti Mini Design System).
''' Pakai ini di kode, jangan menulis Color.FromArgb(...) berulang-ulang.
''' Ingin mengganti tema? Cukup ubah di sini.
''' </summary>
Public Module AppTheme

#Region "Warna Merek"
    Public ReadOnly Primary As Color = Color.FromArgb(0, 70, 132)       ' 004684
    Public ReadOnly Dark As Color = Color.FromArgb(0, 43, 80)           ' 002B50
    Public ReadOnly Secondary As Color = Color.FromArgb(232, 241, 250)  ' E8F1FA
    Public ReadOnly Tertiary As Color = Color.FromArgb(0, 166, 166)     ' 00A6A6
#End Region

#Region "Warna Status (selalu sertai label teks)"
    Public ReadOnly Success As Color = Color.FromArgb(5, 150, 105)      ' 059669
    Public ReadOnly Warning As Color = Color.FromArgb(255, 193, 7)      ' FFC107
    Public ReadOnly Danger As Color = Color.FromArgb(220, 53, 69)       ' DC3545

    Public ReadOnly BadgeSuccessBack As Color = Color.FromArgb(220, 243, 232)
    Public ReadOnly BadgeSuccessFore As Color = Color.FromArgb(4, 120, 87)
    Public ReadOnly BadgeWarningBack As Color = Color.FromArgb(255, 243, 205)
    Public ReadOnly BadgeWarningFore As Color = Color.FromArgb(133, 100, 4)
    Public ReadOnly BadgeDangerBack As Color = Color.FromArgb(252, 228, 230)
    Public ReadOnly BadgeDangerFore As Color = Color.FromArgb(176, 34, 48)
#End Region

#Region "Teks"
    Public ReadOnly TextDark As Color = Color.FromArgb(26, 26, 26)
    Public ReadOnly TextSecondary As Color = Color.FromArgb(96, 106, 119)
    Public ReadOnly TextMuted As Color = Color.FromArgb(110, 110, 110)
#End Region

#Region "Permukaan & Garis"
    Public ReadOnly Surface As Color = Color.White
    Public ReadOnly SurfaceMuted As Color = Color.FromArgb(244, 246, 249)
    Public ReadOnly SurfaceHover As Color = Color.FromArgb(235, 239, 244)
    Public ReadOnly Border As Color = Color.FromArgb(226, 230, 235)

    Public ReadOnly LineNormal As Color = Color.FromArgb(200, 200, 200)  ' garis bawah input
    Public ReadOnly LineActive As Color = Color.FromArgb(0, 70, 132)     ' garis bawah input saat fokus
#End Region

#Region "Sidebar"
    Public ReadOnly SidebarText As Color = Color.FromArgb(201, 217, 232)
    Public ReadOnly SidebarMuted As Color = Color.FromArgb(143, 168, 194)
#End Region

End Module