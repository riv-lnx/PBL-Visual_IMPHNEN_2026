Imports MySql.Data.MySqlClient

''' <summary>
''' Controller untuk menangani logika bisnis dan query data pada halaman-halaman Admin,
''' termasuk operasi CRUD Akun Mahasiswa, Akun Dosen, Pengaturan Jadwal EDOM, dan Instrumen Kuesioner.
''' Mengambil data dari database MySQL dengan fallback data contoh (seed data dummy) jika database offline.
''' </summary>
Public Class AdminController

#Region "Cache / Memory State untuk Mode Offline"

    Private Shared ReadOnly _mhsDummy As New List(Of MahasiswaDetailModel) From {
        New MahasiswaDetailModel With {.MahasiswaId = 1, .AkunId = 12, .Nim = "2507411010", .Nama = "Rafid Ismail", .Email = "rafid.ismail@student.pnj.ac.id", .ProgramStudiId = 1, .NamaProdi = "D4 - Teknik Informatika", .KelasId = 5, .NamaKelas = "TI-3A", .Angkatan = 2024, .StatusAkun = "aktif", .StatusMahasiswa = "aktif"},
        New MahasiswaDetailModel With {.MahasiswaId = 2, .AkunId = 13, .Nim = "2507411011", .Nama = "Ahmad Maulana", .Email = "ahmad.maulana@student.pnj.ac.id", .ProgramStudiId = 1, .NamaProdi = "D4 - Teknik Informatika", .KelasId = 5, .NamaKelas = "TI-3A", .Angkatan = 2024, .StatusAkun = "aktif", .StatusMahasiswa = "aktif"},
        New MahasiswaDetailModel With {.MahasiswaId = 3, .AkunId = 14, .Nim = "2507411012", .Nama = "Siti Nurhaliza", .Email = "siti.nurhaliza@student.pnj.ac.id", .ProgramStudiId = 1, .NamaProdi = "D4 - Teknik Informatika", .KelasId = 5, .NamaKelas = "TI-3A", .Angkatan = 2024, .StatusAkun = "aktif", .StatusMahasiswa = "aktif"},
        New MahasiswaDetailModel With {.MahasiswaId = 4, .AkunId = 15, .Nim = "2507411013", .Nama = "Budi Santoso", .Email = "budi.santoso@student.pnj.ac.id", .ProgramStudiId = 1, .NamaProdi = "D4 - Teknik Informatika", .KelasId = 5, .NamaKelas = "TI-3A", .Angkatan = 2024, .StatusAkun = "aktif", .StatusMahasiswa = "aktif"},
        New MahasiswaDetailModel With {.MahasiswaId = 5, .AkunId = 16, .Nim = "2507411014", .Nama = "Dimas Pratama", .Email = "dimas.pratama@student.pnj.ac.id", .ProgramStudiId = 1, .NamaProdi = "D4 - Teknik Informatika", .KelasId = 5, .NamaKelas = "TI-3A", .Angkatan = 2024, .StatusAkun = "aktif", .StatusMahasiswa = "aktif"},
        New MahasiswaDetailModel With {.MahasiswaId = 6, .AkunId = 17, .Nim = "2507411015", .Nama = "Anisa Rahmawati", .Email = "anisa.rahma@student.pnj.ac.id", .ProgramStudiId = 1, .NamaProdi = "D4 - Teknik Informatika", .KelasId = 5, .NamaKelas = "TI-3A", .Angkatan = 2024, .StatusAkun = "aktif", .StatusMahasiswa = "aktif"},
        New MahasiswaDetailModel With {.MahasiswaId = 7, .AkunId = 18, .Nim = "2507411016", .Nama = "Fajar Hidayat", .Email = "fajar.hidayat@student.pnj.ac.id", .ProgramStudiId = 1, .NamaProdi = "D4 - Teknik Informatika", .KelasId = 5, .NamaKelas = "TI-3A", .Angkatan = 2024, .StatusAkun = "aktif", .StatusMahasiswa = "aktif"},
        New MahasiswaDetailModel With {.MahasiswaId = 8, .AkunId = 19, .Nim = "2507411017", .Nama = "Gita Permata", .Email = "gita.permata@student.pnj.ac.id", .ProgramStudiId = 1, .NamaProdi = "D4 - Teknik Informatika", .KelasId = 5, .NamaKelas = "TI-3A", .Angkatan = 2024, .StatusAkun = "aktif", .StatusMahasiswa = "aktif"},
        New MahasiswaDetailModel With {.MahasiswaId = 9, .AkunId = 20, .Nim = "2507411018", .Nama = "Hendra Wijaya", .Email = "hendra.wijaya@student.pnj.ac.id", .ProgramStudiId = 1, .NamaProdi = "D4 - Teknik Informatika", .KelasId = 5, .NamaKelas = "TI-3A", .Angkatan = 2024, .StatusAkun = "aktif", .StatusMahasiswa = "aktif"},
        New MahasiswaDetailModel With {.MahasiswaId = 10, .AkunId = 21, .Nim = "2507411019", .Nama = "Indah Lestari", .Email = "indah.lestari@student.pnj.ac.id", .ProgramStudiId = 1, .NamaProdi = "D4 - Teknik Informatika", .KelasId = 5, .NamaKelas = "TI-3A", .Angkatan = 2024, .StatusAkun = "aktif", .StatusMahasiswa = "aktif"},
        New MahasiswaDetailModel With {.MahasiswaId = 11, .AkunId = 22, .Nim = "2507411020", .Nama = "Kevin Sanjaya", .Email = "kevin.sanjaya@student.pnj.ac.id", .ProgramStudiId = 1, .NamaProdi = "D4 - Teknik Informatika", .KelasId = 6, .NamaKelas = "TI-3B", .Angkatan = 2024, .StatusAkun = "aktif", .StatusMahasiswa = "aktif"},
        New MahasiswaDetailModel With {.MahasiswaId = 12, .AkunId = 23, .Nim = "2507411021", .Nama = "Laila Putri", .Email = "laila.putri@student.pnj.ac.id", .ProgramStudiId = 1, .NamaProdi = "D4 - Teknik Informatika", .KelasId = 6, .NamaKelas = "TI-3B", .Angkatan = 2024, .StatusAkun = "aktif", .StatusMahasiswa = "aktif"}
    }

    Private Shared ReadOnly _dosenDummy As New List(Of DosenDetailModel) From {
        New DosenDetailModel With {.DosenId = 1, .AkunId = 2, .Nip = "52000000000000481", .Nama = "Dr. Maryono, S.Kom., M.T.", .Email = "maryono@pnj.ac.id", .StatusAkun = "aktif"},
        New DosenDetailModel With {.DosenId = 2, .AkunId = 3, .Nip = "199007252020122012", .Nama = "Defi Triana, S.Pd., M.Kom.", .Email = "defi.triana@pnj.ac.id", .StatusAkun = "aktif"},
        New DosenDetailModel With {.DosenId = 3, .AkunId = 4, .Nip = "52000000000000596", .Nama = "Fitri Prasetyo, S.Kom., M.Sc.", .Email = "fitri.prasetyo@pnj.ac.id", .StatusAkun = "aktif"},
        New DosenDetailModel With {.DosenId = 4, .AkunId = 5, .Nip = "52000000000000588", .Nama = "Rahmat Hidayat, S.Kom., M.T.", .Email = "rahmat.hidayat@pnj.ac.id", .StatusAkun = "aktif"},
        New DosenDetailModel With {.DosenId = 5, .AkunId = 6, .Nip = "199108142025061008", .Nama = "Muhammad Fikri, S.Kom., M.Kom.", .Email = "muhammad.fikri@pnj.ac.id", .StatusAkun = "aktif"},
        New DosenDetailModel With {.DosenId = 6, .AkunId = 7, .Nip = "52000000000000301", .Nama = "Nur Azizah, S.Kom., M.Kom.", .Email = "nur.azizah@pnj.ac.id", .StatusAkun = "aktif"},
        New DosenDetailModel With {.DosenId = 7, .AkunId = 8, .Nip = "198606072019031011", .Nama = "Mauldy Laya, S.Kom., M.Kom.", .Email = "mauldy.laya@pnj.ac.id", .StatusAkun = "aktif"},
        New DosenDetailModel With {.DosenId = 8, .AkunId = 9, .Nip = "197908032003122003", .Nama = "Dr. Prihatin Oktivasari, S.Si., M.Si.", .Email = "prihatin.oktivasari@pnj.ac.id", .StatusAkun = "aktif"},
        New DosenDetailModel With {.DosenId = 9, .AkunId = 10, .Nip = "52000000000000191", .Nama = "Endah Triastuti, S.T., M.Kom.", .Email = "endah.triastuti@pnj.ac.id", .StatusAkun = "aktif"},
        New DosenDetailModel With {.DosenId = 10, .AkunId = 11, .Nip = "198501292010121003", .Nama = "Asep Taufik Muharram, S.Kom., M.Kom.", .Email = "asep.taufik@pnj.ac.id", .StatusAkun = "aktif"}
    }

    Private Shared _periodeAktifDummy As New PeriodeAkademikModel With {
        .Id = 1,
        .TahunAjaran = "2026/2027",
        .Semester = "ganjil",
        .TanggalMulai = New Date(2026, 9, 1),
        .TanggalSelesai = New Date(2027, 1, 31),
        .Status = "aktif",
        .StatusEdom = "dibuka",
        .TanggalBukaEdom = New Date(2026, 11, 1),
        .TanggalTutupEdom = New Date(2026, 12, 31),
        .InstrumenEdomId = 1,
        .NamaInstrumenEdom = "Instrumen EDOM Standar Politeknik Negeri Jakarta"
    }

    Private Shared ReadOnly _periodeDummy As New List(Of PeriodeAkademikModel) From {
        New PeriodeAkademikModel With {
            .Id = 1,
            .TahunAjaran = "2026/2027",
            .Semester = "ganjil",
            .TanggalMulai = New Date(2026, 9, 1),
            .TanggalSelesai = New Date(2027, 1, 31),
            .Status = "aktif",
            .StatusEdom = "dibuka",
            .TanggalBukaEdom = New Date(2026, 11, 1),
            .TanggalTutupEdom = New Date(2026, 12, 31),
            .InstrumenEdomId = 1,
            .NamaInstrumenEdom = "Instrumen EDOM Standar Politeknik Negeri Jakarta"
        },
        New PeriodeAkademikModel With {
            .Id = 2,
            .TahunAjaran = "2025/2026",
            .Semester = "genap",
            .TanggalMulai = New Date(2026, 2, 1),
            .TanggalSelesai = New Date(2026, 7, 31),
            .Status = "nonaktif",
            .StatusEdom = "dipublikasi",
            .TanggalBukaEdom = New Date(2026, 5, 1),
            .TanggalTutupEdom = New Date(2026, 6, 30),
            .InstrumenEdomId = 1,
            .NamaInstrumenEdom = "Instrumen EDOM Standar Politeknik Negeri Jakarta"
        },
        New PeriodeAkademikModel With {
            .Id = 3,
            .TahunAjaran = "2025/2026",
            .Semester = "ganjil",
            .TanggalMulai = New Date(2025, 9, 1),
            .TanggalSelesai = New Date(2026, 1, 31),
            .Status = "nonaktif",
            .StatusEdom = "dipublikasi",
            .TanggalBukaEdom = New Date(2025, 11, 1),
            .TanggalTutupEdom = New Date(2025, 12, 31),
            .InstrumenEdomId = 1,
            .NamaInstrumenEdom = "Instrumen EDOM Standar Politeknik Negeri Jakarta"
        }
    }

    Private Shared ReadOnly _kelasDummy As New List(Of KelasDetailModel) From {
        New KelasDetailModel With {.Id = 1, .ProgramStudiId = 1, .NamaProdi = "D4 - Teknik Informatika", .NamaJurusan = "Teknik Informatika dan Komputer", .NamaKelas = "TI-1A", .JumlahMahasiswa = 0},
        New KelasDetailModel With {.Id = 2, .ProgramStudiId = 1, .NamaProdi = "D4 - Teknik Informatika", .NamaJurusan = "Teknik Informatika dan Komputer", .NamaKelas = "TI-1B", .JumlahMahasiswa = 0},
        New KelasDetailModel With {.Id = 3, .ProgramStudiId = 1, .NamaProdi = "D4 - Teknik Informatika", .NamaJurusan = "Teknik Informatika dan Komputer", .NamaKelas = "TI-2A", .JumlahMahasiswa = 0},
        New KelasDetailModel With {.Id = 4, .ProgramStudiId = 1, .NamaProdi = "D4 - Teknik Informatika", .NamaJurusan = "Teknik Informatika dan Komputer", .NamaKelas = "TI-2B", .JumlahMahasiswa = 0},
        New KelasDetailModel With {.Id = 5, .ProgramStudiId = 1, .NamaProdi = "D4 - Teknik Informatika", .NamaJurusan = "Teknik Informatika dan Komputer", .NamaKelas = "TI-3A", .JumlahMahasiswa = 10},
        New KelasDetailModel With {.Id = 6, .ProgramStudiId = 1, .NamaProdi = "D4 - Teknik Informatika", .NamaJurusan = "Teknik Informatika dan Komputer", .NamaKelas = "TI-3B", .JumlahMahasiswa = 5},
        New KelasDetailModel With {.Id = 7, .ProgramStudiId = 1, .NamaProdi = "D4 - Teknik Informatika", .NamaJurusan = "Teknik Informatika dan Komputer", .NamaKelas = "TI-4A", .JumlahMahasiswa = 0},
        New KelasDetailModel With {.Id = 8, .ProgramStudiId = 1, .NamaProdi = "D4 - Teknik Informatika", .NamaJurusan = "Teknik Informatika dan Komputer", .NamaKelas = "TI-4B", .JumlahMahasiswa = 0}
    }

    Private Shared ReadOnly _matkulDummy As New List(Of MataKuliahDetailModel) From {
        New MataKuliahDetailModel With {.Id = 1, .Kode = "TIK1401", .Nama = "Matematika Diskrit", .Sks = 3},
        New MataKuliahDetailModel With {.Id = 2, .Kode = "TIK1402", .Nama = "Pengantar Teknologi Informasi & Komunikasi", .Sks = 2},
        New MataKuliahDetailModel With {.Id = 3, .Kode = "TIF1401", .Nama = "Algoritma & Pemrograman", .Sks = 3},
        New MataKuliahDetailModel With {.Id = 4, .Kode = "TIK1403", .Nama = "Pendidikan Agama dalam TIK", .Sks = 2},
        New MataKuliahDetailModel With {.Id = 5, .Kode = "TIK1404", .Nama = "Bahasa Inggris untuk TIK 1", .Sks = 2},
        New MataKuliahDetailModel With {.Id = 6, .Kode = "TIK1405", .Nama = "Sistem Operasi", .Sks = 3},
        New MataKuliahDetailModel With {.Id = 7, .Kode = "PNJ1400", .Nama = "Pendidikan Kewarganegaraan", .Sks = 2},
        New MataKuliahDetailModel With {.Id = 8, .Kode = "TIK1406", .Nama = "Pengantar Multimedia", .Sks = 2},
        New MataKuliahDetailModel With {.Id = 9, .Kode = "TIF2401", .Nama = "Aljabar Linier", .Sks = 3},
        New MataKuliahDetailModel With {.Id = 10, .Kode = "TIF2402", .Nama = "Struktur Data", .Sks = 3},
        New MataKuliahDetailModel With {.Id = 11, .Kode = "TIK2401", .Nama = "Bahasa Indonesia untuk TIK", .Sks = 2},
        New MataKuliahDetailModel With {.Id = 12, .Kode = "TIF2403", .Nama = "Pemrograman Web 1", .Sks = 3},
        New MataKuliahDetailModel With {.Id = 13, .Kode = "TIF2404", .Nama = "Basis Data 1", .Sks = 3},
        New MataKuliahDetailModel With {.Id = 14, .Kode = "TIK2402", .Nama = "Bahasa Inggris untuk TIK 2", .Sks = 2},
        New MataKuliahDetailModel With {.Id = 15, .Kode = "TIF2403", .Nama = "Rekayasa Perangkat Lunak", .Sks = 3},
        New MataKuliahDetailModel With {.Id = 16, .Kode = "TIF2404", .Nama = "Jaringan Komputer dan Komunikasi", .Sks = 3},
        New MataKuliahDetailModel With {.Id = 17, .Kode = "TIF3401", .Nama = "Metode Numerik", .Sks = 3},
        New MataKuliahDetailModel With {.Id = 18, .Kode = "TIF3402", .Nama = "Pemrograman Berorientasi Objek", .Sks = 3},
        New MataKuliahDetailModel With {.Id = 19, .Kode = "TIK3401", .Nama = "Bahasa Inggris untuk TIK 3", .Sks = 2},
        New MataKuliahDetailModel With {.Id = 20, .Kode = "TIF3403", .Nama = "Perancangan dan Analisa Berorientasi Objek", .Sks = 3},
        New MataKuliahDetailModel With {.Id = 21, .Kode = "TIF3404", .Nama = "Kepemimpinan Dan Pengembangan Karakter dalam TIK", .Sks = 2},
        New MataKuliahDetailModel With {.Id = 22, .Kode = "TIF3405", .Nama = "Basis Data 2", .Sks = 3},
        New MataKuliahDetailModel With {.Id = 23, .Kode = "TIF3406", .Nama = "Keamanan Komputer dan Pemulihan Bencana", .Sks = 3},
        New MataKuliahDetailModel With {.Id = 24, .Kode = "TIF3407", .Nama = "Pemrograman Visual", .Sks = 3},
        New MataKuliahDetailModel With {.Id = 25, .Kode = "TIF4401", .Nama = "Grafika Komputer", .Sks = 3},
        New MataKuliahDetailModel With {.Id = 26, .Kode = "TIF4402", .Nama = "Sistem Informasi Manajemen", .Sks = 3},
        New MataKuliahDetailModel With {.Id = 27, .Kode = "TIK4401", .Nama = "Bahasa Inggris Komunikasi 1", .Sks = 2},
        New MataKuliahDetailModel With {.Id = 28, .Kode = "TIF4403", .Nama = "Analisis dan Perancangan Sistem", .Sks = 3},
        New MataKuliahDetailModel With {.Id = 29, .Kode = "TIK4402", .Nama = "Metodologi Penelitian 1", .Sks = 2},
        New MataKuliahDetailModel With {.Id = 30, .Kode = "TIF4404", .Nama = "Kecerdasan Buatan", .Sks = 3},
        New MataKuliahDetailModel With {.Id = 31, .Kode = "TIF4405", .Nama = "Pemrograman Berorientasi Objek 2", .Sks = 3},
        New MataKuliahDetailModel With {.Id = 32, .Kode = "TIF4406", .Nama = "Perancangan Antarmuka", .Sks = 3},
        New MataKuliahDetailModel With {.Id = 33, .Kode = "TIF4407", .Nama = "Data Warehouse", .Sks = 3},
        New MataKuliahDetailModel With {.Id = 34, .Kode = "TIF5401", .Nama = "Probabilitas dan Statistik", .Sks = 3},
        New MataKuliahDetailModel With {.Id = 35, .Kode = "TIF5402", .Nama = "Pembelajaran Mesin", .Sks = 3},
        New MataKuliahDetailModel With {.Id = 36, .Kode = "TIF5403", .Nama = "Pemrograman Web 2", .Sks = 3},
        New MataKuliahDetailModel With {.Id = 37, .Kode = "TIF5404", .Nama = "Perencanaan Strategis Sistem Informasi", .Sks = 3},
        New MataKuliahDetailModel With {.Id = 38, .Kode = "TIK5401", .Nama = "Bahasa Inggris Komunikasi 2", .Sks = 2},
        New MataKuliahDetailModel With {.Id = 39, .Kode = "TIF5405", .Nama = "E-Business", .Sks = 3},
        New MataKuliahDetailModel With {.Id = 40, .Kode = "TIF5406", .Nama = "Penjaminan Kualitas Perangkat Lunak", .Sks = 3},
        New MataKuliahDetailModel With {.Id = 41, .Kode = "TIF5407", .Nama = "Manajemen Proyek TIK", .Sks = 3},
        New MataKuliahDetailModel With {.Id = 42, .Kode = "TIF5408", .Nama = "Sistem Pendukung Keputusan", .Sks = 3},
        New MataKuliahDetailModel With {.Id = 43, .Kode = "TIF6401", .Nama = "Pemrograman Web 3", .Sks = 3},
        New MataKuliahDetailModel With {.Id = 44, .Kode = "TIF6402", .Nama = "Perencanaan Sumber Daya Perusahaan", .Sks = 3},
        New MataKuliahDetailModel With {.Id = 45, .Kode = "TIF6403", .Nama = "Hukum dan Etika Dalam TIK", .Sks = 2},
        New MataKuliahDetailModel With {.Id = 46, .Kode = "TIF6404", .Nama = "Kewirausahaan dalam Bidang Teknologi", .Sks = 2},
        New MataKuliahDetailModel With {.Id = 47, .Kode = "TIF6405", .Nama = "Proyek Sesuai Kekhususan Bidang Teknik Informatika", .Sks = 3},
        New MataKuliahDetailModel With {.Id = 48, .Kode = "TIF6406", .Nama = "Data Mining", .Sks = 3},
        New MataKuliahDetailModel With {.Id = 49, .Kode = "TIF6407", .Nama = "Sistem Terdistribusi", .Sks = 3},
        New MataKuliahDetailModel With {.Id = 50, .Kode = "TIF6408", .Nama = "Pemrograman Bergerak", .Sks = 3},
        New MataKuliahDetailModel With {.Id = 51, .Kode = "TIF6409", .Nama = "Pengolahan Citra Digital", .Sks = 3},
        New MataKuliahDetailModel With {.Id = 52, .Kode = "TIK7401", .Nama = "Kapita Selekta I", .Sks = 2},
        New MataKuliahDetailModel With {.Id = 53, .Kode = "TIK7402", .Nama = "Praktek Kerja Lapangan", .Sks = 4},
        New MataKuliahDetailModel With {.Id = 54, .Kode = "TIK7405", .Nama = "Seminar", .Sks = 2},
        New MataKuliahDetailModel With {.Id = 55, .Kode = "TIK8401", .Nama = "Kapita Selekta 2", .Sks = 2},
        New MataKuliahDetailModel With {.Id = 56, .Kode = "TIK8402", .Nama = "Skripsi", .Sks = 6},
        New MataKuliahDetailModel With {.Id = 57, .Kode = "TIK8403", .Nama = "Metodologi Penelitian 2", .Sks = 2},
        New MataKuliahDetailModel With {.Id = 58, .Kode = "TIK8404", .Nama = "Bahasa Inggris Komunikasi 3", .Sks = 2}
    }

    Private Shared ReadOnly _pengampuanDummy As New List(Of PengampuanDetailModel) From {
        New PengampuanDetailModel With {.Id = 1, .PeriodeAkademikId = 1, .NamaPeriode = "2026/2027 Ganjil", .KelasId = 5, .NamaKelas = "TI-3A", .ProgramStudiId = 1, .NamaProdi = "D4 - Teknik Informatika", .MataKuliahId = 24, .KodeMataKuliah = "TIF3407", .NamaMataKuliah = "Pemrograman Visual", .DosenId = 2, .NipDosen = "199007252020122012", .NamaDosen = "Defi Triana, S.Pd., M.Kom.", .IsTeamTeaching = False, .JumlahDosenTeam = 1},
        New PengampuanDetailModel With {.Id = 2, .PeriodeAkademikId = 1, .NamaPeriode = "2026/2027 Ganjil", .KelasId = 5, .NamaKelas = "TI-3A", .ProgramStudiId = 1, .NamaProdi = "D4 - Teknik Informatika", .MataKuliahId = 18, .KodeMataKuliah = "TIF3402", .NamaMataKuliah = "Pemrograman Berorientasi Objek", .DosenId = 5, .NipDosen = "199108142025061008", .NamaDosen = "Muhammad Fikri, S.Kom., M.Kom.", .IsTeamTeaching = True, .JumlahDosenTeam = 2},
        New PengampuanDetailModel With {.Id = 3, .PeriodeAkademikId = 1, .NamaPeriode = "2026/2027 Ganjil", .KelasId = 5, .NamaKelas = "TI-3A", .ProgramStudiId = 1, .NamaProdi = "D4 - Teknik Informatika", .MataKuliahId = 18, .KodeMataKuliah = "TIF3402", .NamaMataKuliah = "Pemrograman Berorientasi Objek", .DosenId = 1, .NipDosen = "52000000000000481", .NamaDosen = "Dr. Maryono, S.Kom., M.T.", .IsTeamTeaching = True, .JumlahDosenTeam = 2},
        New PengampuanDetailModel With {.Id = 4, .PeriodeAkademikId = 1, .NamaPeriode = "2026/2027 Ganjil", .KelasId = 5, .NamaKelas = "TI-3A", .ProgramStudiId = 1, .NamaProdi = "D4 - Teknik Informatika", .MataKuliahId = 22, .KodeMataKuliah = "TIF3405", .NamaMataKuliah = "Basis Data 2", .DosenId = 3, .NipDosen = "52000000000000596", .NamaDosen = "Fitri Prasetyo, S.Kom., M.Sc.", .IsTeamTeaching = False, .JumlahDosenTeam = 1},
        New PengampuanDetailModel With {.Id = 5, .PeriodeAkademikId = 1, .NamaPeriode = "2026/2027 Ganjil", .KelasId = 5, .NamaKelas = "TI-3A", .ProgramStudiId = 1, .NamaProdi = "D4 - Teknik Informatika", .MataKuliahId = 23, .KodeMataKuliah = "TIF3406", .NamaMataKuliah = "Keamanan Komputer dan Pemulihan Bencana", .DosenId = 4, .NipDosen = "52000000000000588", .NamaDosen = "Rahmat Hidayat, S.Kom., M.T.", .IsTeamTeaching = False, .JumlahDosenTeam = 1},
        New PengampuanDetailModel With {.Id = 6, .PeriodeAkademikId = 1, .NamaPeriode = "2026/2027 Ganjil", .KelasId = 5, .NamaKelas = "TI-3A", .ProgramStudiId = 1, .NamaProdi = "D4 - Teknik Informatika", .MataKuliahId = 17, .KodeMataKuliah = "TIF3401", .NamaMataKuliah = "Metode Numerik", .DosenId = 8, .NipDosen = "197908032003122003", .NamaDosen = "Dr. Prihatin Oktivasari, S.Si., M.Si.", .IsTeamTeaching = False, .JumlahDosenTeam = 1},
        New PengampuanDetailModel With {.Id = 7, .PeriodeAkademikId = 1, .NamaPeriode = "2026/2027 Ganjil", .KelasId = 5, .NamaKelas = "TI-3A", .ProgramStudiId = 1, .NamaProdi = "D4 - Teknik Informatika", .MataKuliahId = 20, .KodeMataKuliah = "TIF3403", .NamaMataKuliah = "Perancangan dan Analisa Berorientasi Objek", .DosenId = 7, .NipDosen = "198606072019031011", .NamaDosen = "Mauldy Laya, S.Kom., M.Kom.", .IsTeamTeaching = False, .JumlahDosenTeam = 1},
        New PengampuanDetailModel With {.Id = 8, .PeriodeAkademikId = 1, .NamaPeriode = "2026/2027 Ganjil", .KelasId = 5, .NamaKelas = "TI-3A", .ProgramStudiId = 1, .NamaProdi = "D4 - Teknik Informatika", .MataKuliahId = 19, .KodeMataKuliah = "TIK3401", .NamaMataKuliah = "Bahasa Inggris untuk TIK 3", .DosenId = 6, .NipDosen = "52000000000000301", .NamaDosen = "Nur Azizah, S.Kom., M.Kom.", .IsTeamTeaching = False, .JumlahDosenTeam = 1},
        New PengampuanDetailModel With {.Id = 9, .PeriodeAkademikId = 1, .NamaPeriode = "2026/2027 Ganjil", .KelasId = 5, .NamaKelas = "TI-3A", .ProgramStudiId = 1, .NamaProdi = "D4 - Teknik Informatika", .MataKuliahId = 21, .KodeMataKuliah = "TIF3404", .NamaMataKuliah = "Kepemimpinan Dan Pengembangan Karakter dalam TIK", .DosenId = 9, .NipDosen = "52000000000000191", .NamaDosen = "Endah Triastuti, S.T., M.Kom.", .IsTeamTeaching = False, .JumlahDosenTeam = 1},
        New PengampuanDetailModel With {.Id = 10, .PeriodeAkademikId = 1, .NamaPeriode = "2026/2027 Ganjil", .KelasId = 6, .NamaKelas = "TI-3B", .ProgramStudiId = 1, .NamaProdi = "D4 - Teknik Informatika", .MataKuliahId = 24, .KodeMataKuliah = "TIF3407", .NamaMataKuliah = "Pemrograman Visual", .DosenId = 2, .NipDosen = "199007252020122012", .NamaDosen = "Defi Triana, S.Pd., M.Kom.", .IsTeamTeaching = False, .JumlahDosenTeam = 1},
        New PengampuanDetailModel With {.Id = 11, .PeriodeAkademikId = 1, .NamaPeriode = "2026/2027 Ganjil", .KelasId = 6, .NamaKelas = "TI-3B", .ProgramStudiId = 1, .NamaProdi = "D4 - Teknik Informatika", .MataKuliahId = 18, .KodeMataKuliah = "TIF3402", .NamaMataKuliah = "Pemrograman Berorientasi Objek", .DosenId = 5, .NipDosen = "199108142025061008", .NamaDosen = "Muhammad Fikri, S.Kom., M.Kom.", .IsTeamTeaching = True, .JumlahDosenTeam = 2},
        New PengampuanDetailModel With {.Id = 12, .PeriodeAkademikId = 1, .NamaPeriode = "2026/2027 Ganjil", .KelasId = 6, .NamaKelas = "TI-3B", .ProgramStudiId = 1, .NamaProdi = "D4 - Teknik Informatika", .MataKuliahId = 18, .KodeMataKuliah = "TIF3402", .NamaMataKuliah = "Pemrograman Berorientasi Objek", .DosenId = 10, .NipDosen = "198501292010121003", .NamaDosen = "Asep Taufik Muharram, S.Kom., M.Kom.", .IsTeamTeaching = True, .JumlahDosenTeam = 2},
        New PengampuanDetailModel With {.Id = 13, .PeriodeAkademikId = 1, .NamaPeriode = "2026/2027 Ganjil", .KelasId = 6, .NamaKelas = "TI-3B", .ProgramStudiId = 1, .NamaProdi = "D4 - Teknik Informatika", .MataKuliahId = 22, .KodeMataKuliah = "TIF3405", .NamaMataKuliah = "Basis Data 2", .DosenId = 3, .NipDosen = "52000000000000596", .NamaDosen = "Fitri Prasetyo, S.Kom., M.Sc.", .IsTeamTeaching = False, .JumlahDosenTeam = 1}
    }

    Private Shared ReadOnly _instrumenDummy As New List(Of InstrumenPilihanModel) From {
        New InstrumenPilihanModel With {.Id = 1, .Nama = "Instrumen EDOM Standar Politeknik Negeri Jakarta"},
        New InstrumenPilihanModel With {.Id = 2, .Nama = "Instrumen Evaluasi Praktikum & Bengkel 2026"},
        New InstrumenPilihanModel With {.Id = 3, .Nama = "Instrumen Evaluasi Pembelajaran Teori Khusus"}
    }

#End Region

#Region "Dasbor Admin"

    ''' <summary>
    ''' Mengambil ringkasan statistik untuk Dasbor Admin.
    ''' </summary>
    Public Shared Function GetDashboardStats() As AdminDashboardStatsModel
        Dim stats As New AdminDashboardStatsModel()

        Try
            Dim dtPeriode = DBConnection.ExecuteQuery("SELECT id, tahun_ajaran, semester, status_edom, tanggal_buka_edom, tanggal_tutup_edom FROM periode_akademik WHERE status = 'aktif' LIMIT 1;")
            If dtPeriode.Rows.Count > 0 Then
                Dim row = dtPeriode.Rows(0)
                stats.PeriodeId = Convert.ToInt64(row("id"))
                stats.TahunAjaranAktif = row("tahun_ajaran").ToString()
                stats.SemesterAktif = row("semester").ToString().ToUpper()
                stats.StatusEdom = row("status_edom").ToString()
                If row("tanggal_buka_edom") IsNot DBNull.Value Then stats.TanggalBukaEdom = Convert.ToDateTime(row("tanggal_buka_edom"))
                If row("tanggal_tutup_edom") IsNot DBNull.Value Then stats.TanggalTutupEdom = Convert.ToDateTime(row("tanggal_tutup_edom"))
            End If

            Dim objMhs = DBConnection.ExecuteScalar("SELECT COUNT(*) FROM mahasiswa WHERE status_mahasiswa = 'aktif';")
            If objMhs IsNot Nothing AndAlso Not Convert.IsDBNull(objMhs) Then stats.TotalMahasiswa = Convert.ToInt32(objMhs)

            Dim objDosen = DBConnection.ExecuteScalar("SELECT COUNT(*) FROM dosen;")
            If objDosen IsNot Nothing AndAlso Not Convert.IsDBNull(objDosen) Then stats.TotalDosen = Convert.ToInt32(objDosen)

            Dim objMatkul = DBConnection.ExecuteScalar("SELECT COUNT(*) FROM mata_kuliah;")
            If objMatkul IsNot Nothing AndAlso Not Convert.IsDBNull(objMatkul) Then stats.TotalMataKuliah = Convert.ToInt32(objMatkul)

            Dim objPengampuan = DBConnection.ExecuteScalar("SELECT COUNT(*) FROM pengampuan;")
            If objPengampuan IsNot Nothing AndAlso Not Convert.IsDBNull(objPengampuan) Then stats.TotalPengampuan = Convert.ToInt32(objPengampuan)

            Dim objSelesai = DBConnection.ExecuteScalar("SELECT COUNT(*) FROM evaluasi WHERE status = 'selesai';")
            Dim objDraft = DBConnection.ExecuteScalar("SELECT COUNT(*) FROM evaluasi WHERE status = 'draft';")
            If objSelesai IsNot Nothing AndAlso Not Convert.IsDBNull(objSelesai) Then stats.JumlahEvaluasiSelesai = Convert.ToInt32(objSelesai)
            If objDraft IsNot Nothing AndAlso Not Convert.IsDBNull(objDraft) Then stats.JumlahEvaluasiDraft = Convert.ToInt32(objDraft)

            Dim totalKewajiban As Integer = stats.TotalMahasiswa * stats.TotalPengampuan
            If totalKewajiban > 0 Then
                stats.JumlahEvaluasiBelum = Math.Max(0, totalKewajiban - (stats.JumlahEvaluasiSelesai + stats.JumlahEvaluasiDraft))
                stats.PersenPartisipasi = Math.Round((stats.JumlahEvaluasiSelesai * 100.0) / totalKewajiban, 1)
            Else
                stats.JumlahEvaluasiBelum = 0
                stats.PersenPartisipasi = 0.0
            End If

            Return stats

        Catch ex As Exception
            Dim dummy = BuatStatsDummy()
            dummy.StatusEdom = _periodeAktifDummy.StatusEdom
            dummy.TanggalBukaEdom = _periodeAktifDummy.TanggalBukaEdom
            dummy.TanggalTutupEdom = _periodeAktifDummy.TanggalTutupEdom
            Return dummy
        End Try
    End Function

    ''' <summary>
    ''' Mengambil rekapitulasi pengisian EDOM per pengampuan dosen dari view v_rekap_pengisian.
    ''' </summary>
    Public Shared Function GetRekapPengisian() As List(Of RekapPengisianAdminModel)
        Dim list As New List(Of RekapPengisianAdminModel)()

        Try
            Dim sql As String = "SELECT pengampuan_id, nama_dosen, mata_kuliah, kelas, jumlah_peserta, jumlah_responden, persen_terisi " &
                                "FROM v_rekap_pengisian ORDER BY persen_terisi DESC, nama_dosen ASC;"
            Dim dt = DBConnection.ExecuteQuery(sql)

            For Each row As DataRow In dt.Rows
                Dim item As New RekapPengisianAdminModel()
                item.PengampuanId = Convert.ToInt64(row("pengampuan_id"))
                item.NamaDosen = row("nama_dosen").ToString()
                item.MataKuliah = row("mata_kuliah").ToString()
                item.Kelas = row("kelas").ToString()
                item.JumlahPeserta = If(row("jumlah_peserta") Is DBNull.Value, 0, Convert.ToInt32(row("jumlah_peserta")))
                item.JumlahResponden = If(row("jumlah_responden") Is DBNull.Value, 0, Convert.ToInt32(row("jumlah_responden")))
                item.PersenTerisi = If(row("persen_terisi") Is DBNull.Value, 0.0, Convert.ToDouble(row("persen_terisi")))
                list.Add(item)
            Next

            If list.Count > 0 Then Return list
        Catch
        End Try

        Return BuatRekapPengisianDummy()
    End Function

#End Region

#Region "Bantuan Koneksi & Pesan Error"

    ''' <summary>
    ''' Mengecek apakah database dapat dihubungi.
    ''' Bila TIDAK, operasi tulis memakai data memori (mode offline) supaya aplikasi tetap bisa dicoba.
    ''' Bila YA, kegagalan query dilaporkan apa adanya (tidak dianggap berhasil).
    ''' </summary>
    Private Shared Function DatabaseTersedia() As Boolean
        Dim pesan As String = ""
        Return DBConnection.TestConnection(pesan)
    End Function

    ''' <summary>Menerjemahkan error MySQL menjadi pesan yang mudah dipahami admin.</summary>
    Private Shared Function PesanErrorDb(ex As Exception, aksi As String) As String
        Dim mex As MySqlException = TryCast(ex, MySqlException)
        If mex IsNot Nothing Then
            Select Case mex.Number
                Case 1062 : Return aksi & " gagal: data yang sama (NIM/NIP/username/email/nomor) sudah terdaftar."
                Case 1451 : Return aksi & " gagal: data masih dipakai oleh data lain (mis. evaluasi, pengampuan, atau jawaban)." &
                                   vbCrLf & "Saran: ubah status menjadi Nonaktif sebagai pengganti hapus."
                Case 1452 : Return aksi & " gagal: data referensi (prodi / kelas / kompetensi) tidak ditemukan."
                Case 1644 : Return aksi & " ditolak oleh database: " & mex.Message      ' SIGNAL dari trigger
            End Select
        End If
        Return aksi & " gagal: " & ex.Message
    End Function

    ''' <summary>Menjalankan satu perintah SQL di dalam transaksi. Mengembalikan id baris terakhir yang di-INSERT.</summary>
    Private Shared Function JalankanDalamTransaksi(conn As MySqlConnection, trans As MySqlTransaction,
                                                   sql As String, ParamArray parameters() As MySqlParameter) As Long
        Using cmd As New MySqlCommand(sql, conn, trans)
            If parameters IsNot Nothing Then cmd.Parameters.AddRange(parameters)
            cmd.ExecuteNonQuery()
            Return cmd.LastInsertedId
        End Using
    End Function

    ''' <summary>Nilai NULL untuk teks kosong (dipakai kolom email yang boleh kosong).</summary>
    Private Shared Function NullJikaKosong(teks As String) As Object
        If String.IsNullOrWhiteSpace(teks) Then Return DBNull.Value
        Return teks.Trim()
    End Function

#End Region

#Region "Pengaturan Periode & Waktu EDOM"

    ''' <summary>
    ''' Mengambil data periode akademik aktif beserta waktu buka/tutup EDOM dan instrumen yang digunakan.
    ''' </summary>
    Public Shared Function GetPeriodeAktif() As PeriodeAkademikModel
        Try
            Dim dt = DBConnection.ExecuteQuery("SELECT p.id, p.tahun_ajaran, p.semester, p.tanggal_mulai, p.tanggal_selesai, " &
                                              "p.status, p.status_edom, p.tanggal_buka_edom, p.tanggal_tutup_edom, " &
                                              "p.instrumen_edom_id, COALESCE(ie.nama, 'Instrumen Standar EDOM') AS nama_instrumen " &
                                              "FROM periode_akademik p " &
                                              "LEFT JOIN instrumen_edom ie ON p.instrumen_edom_id = ie.id " &
                                              "WHERE p.status = 'aktif' LIMIT 1;")
            If dt.Rows.Count > 0 Then
                Dim row = dt.Rows(0)
                Dim p As New PeriodeAkademikModel With {
                    .Id = Convert.ToInt64(row("id")),
                    .TahunAjaran = row("tahun_ajaran").ToString(),
                    .Semester = row("semester").ToString(),
                    .TanggalMulai = Convert.ToDateTime(row("tanggal_mulai")),
                    .TanggalSelesai = Convert.ToDateTime(row("tanggal_selesai")),
                    .Status = row("status").ToString(),
                    .StatusEdom = row("status_edom").ToString(),
                    .InstrumenEdomId = If(row("instrumen_edom_id") Is DBNull.Value, Nothing, CType(Convert.ToInt64(row("instrumen_edom_id")), Long?)),
                    .NamaInstrumenEdom = row("nama_instrumen").ToString()
                }
                p.TanggalBukaEdom = If(row("tanggal_buka_edom") Is DBNull.Value, Nothing, CType(Convert.ToDateTime(row("tanggal_buka_edom")), Date?))
                p.TanggalTutupEdom = If(row("tanggal_tutup_edom") Is DBNull.Value, Nothing, CType(Convert.ToDateTime(row("tanggal_tutup_edom")), Date?))
                Return p
            End If
        Catch
        End Try

        Return _periodeAktifDummy
    End Function

    ''' <summary>
    ''' Mengambil seluruh daftar periode akademik untuk menu Data Akademik.
    ''' </summary>
    Public Shared Function GetDaftarPeriode(Optional keyword As String = "") As List(Of PeriodeAkademikModel)
        Dim list As New List(Of PeriodeAkademikModel)()

        Try
            Dim dt = DBConnection.ExecuteQuery("SELECT p.id, p.tahun_ajaran, p.semester, p.tanggal_mulai, p.tanggal_selesai, " &
                                              "p.status, p.status_edom, p.tanggal_buka_edom, p.tanggal_tutup_edom, " &
                                              "p.instrumen_edom_id, COALESCE(ie.nama, 'Instrumen Standar EDOM') AS nama_instrumen " &
                                              "FROM periode_akademik p " &
                                              "LEFT JOIN instrumen_edom ie ON p.instrumen_edom_id = ie.id " &
                                              "ORDER BY p.id DESC;")
            For Each row As DataRow In dt.Rows
                Dim p As New PeriodeAkademikModel With {
                    .Id = Convert.ToInt64(row("id")),
                    .TahunAjaran = row("tahun_ajaran").ToString(),
                    .Semester = row("semester").ToString(),
                    .TanggalMulai = Convert.ToDateTime(row("tanggal_mulai")),
                    .TanggalSelesai = Convert.ToDateTime(row("tanggal_selesai")),
                    .Status = row("status").ToString(),
                    .StatusEdom = row("status_edom").ToString(),
                    .InstrumenEdomId = If(row("instrumen_edom_id") Is DBNull.Value, Nothing, CType(Convert.ToInt64(row("instrumen_edom_id")), Long?)),
                    .NamaInstrumenEdom = row("nama_instrumen").ToString()
                }
                p.TanggalBukaEdom = If(row("tanggal_buka_edom") Is DBNull.Value, Nothing, CType(Convert.ToDateTime(row("tanggal_buka_edom")), Date?))
                p.TanggalTutupEdom = If(row("tanggal_tutup_edom") Is DBNull.Value, Nothing, CType(Convert.ToDateTime(row("tanggal_tutup_edom")), Date?))
                list.Add(p)
            Next

            If list.Count > 0 Then
                If Not String.IsNullOrWhiteSpace(keyword) Then
                    Dim kw As String = keyword.Trim().ToLower()
                    list = list.Where(Function(x) x.TahunAjaran.ToLower().Contains(kw) OrElse
                                                  x.Semester.ToLower().Contains(kw) OrElse
                                                  x.NamaInstrumenEdom.ToLower().Contains(kw)).ToList()
                End If
                Return list
            End If
        Catch
        End Try

        Dim result = New List(Of PeriodeAkademikModel)(_periodeDummy)
        If Not String.IsNullOrWhiteSpace(keyword) Then
            Dim kw As String = keyword.Trim().ToLower()
            result = result.Where(Function(x) x.TahunAjaran.ToLower().Contains(kw) OrElse
                                              x.Semester.ToLower().Contains(kw) OrElse
                                              x.NamaInstrumenEdom.ToLower().Contains(kw)).ToList()
        End If
        Return result
    End Function

    ''' <summary>
    ''' Menyimpan (tambah atau edit) data periode akademik.
    ''' Aturan penting: Hanya satu periode yang boleh berstatus aktif.
    ''' </summary>
    Public Shared Function SimpanPeriodeAkademik(p As PeriodeAkademikModel, isNew As Boolean) As OperationResult
        If p Is Nothing Then Return OperationResult.Fail("Data periode tidak boleh kosong.")
        If String.IsNullOrWhiteSpace(p.TahunAjaran) Then Return OperationResult.Fail("Tahun ajaran wajib diisi (contoh: 2026/2027).")
        If String.IsNullOrWhiteSpace(p.Semester) Then Return OperationResult.Fail("Semester wajib dipilih (ganjil / genap).")

        Dim sem As String = p.Semester.Trim().ToLower()
        If sem <> "ganjil" AndAlso sem <> "genap" Then Return OperationResult.Fail("Semester harus 'ganjil' atau 'genap'.")

        If p.TanggalSelesai < p.TanggalMulai Then
            Return OperationResult.Fail("Tanggal selesai periode tidak boleh lebih awal dari tanggal mulai.")
        End If

        If p.TanggalBukaEdom.HasValue AndAlso p.TanggalTutupEdom.HasValue Then
            If p.TanggalTutupEdom.Value < p.TanggalBukaEdom.Value Then
                Return OperationResult.Fail("Tanggal tutup pengisian EDOM tidak boleh lebih awal dari tanggal buka.")
            End If
        End If

        Dim statusPeriode As String = If(p.Status, "nonaktif").Trim().ToLower()
        If statusPeriode <> "aktif" Then statusPeriode = "nonaktif"

        Dim statusEdom As String = If(p.StatusEdom, "belum_dibuka").Trim().ToLower()

        ' Mode offline
        If Not DatabaseTersedia() Then
            If statusPeriode = "aktif" Then
                For Each item In _periodeDummy
                    item.Status = "nonaktif"
                Next
            End If

            Dim ins = _instrumenDummy.FirstOrDefault(Function(i) p.InstrumenEdomId.HasValue AndAlso i.Id = p.InstrumenEdomId.Value)
            p.NamaInstrumenEdom = If(ins IsNot Nothing, ins.Nama, "Instrumen Standar EDOM")

            If isNew Then
                p.Id = If(_periodeDummy.Count > 0, _periodeDummy.Max(Function(x) x.Id), 0L) + 1
                _periodeDummy.Insert(0, p)
            Else
                Dim existing = _periodeDummy.FirstOrDefault(Function(x) x.Id = p.Id)
                If existing IsNot Nothing Then
                    existing.TahunAjaran = p.TahunAjaran.Trim()
                    existing.Semester = sem
                    existing.TanggalMulai = p.TanggalMulai
                    existing.TanggalSelesai = p.TanggalSelesai
                    existing.Status = statusPeriode
                    existing.StatusEdom = statusEdom
                    existing.TanggalBukaEdom = p.TanggalBukaEdom
                    existing.TanggalTutupEdom = p.TanggalTutupEdom
                    existing.InstrumenEdomId = p.InstrumenEdomId
                    existing.NamaInstrumenEdom = p.NamaInstrumenEdom
                End If
            End If

            If statusPeriode = "aktif" Then
                _periodeAktifDummy = p
            End If

            Return OperationResult.Ok("Periode akademik berhasil disimpan (mode offline).")
        End If

        ' Mode database
        Try
            Using conn = DBConnection.GetConnection()
                conn.Open()
                Using trans = conn.BeginTransaction()
                    ' Bila periode ini berstatus aktif, nonaktifkan seluruh periode lainnya
                    If statusPeriode = "aktif" Then
                        Dim sqlNonaktif As String = "UPDATE periode_akademik SET status = 'nonaktif';"
                        Using cmdNonaktif As New MySqlCommand(sqlNonaktif, conn, trans)
                            cmdNonaktif.ExecuteNonQuery()
                        End Using
                    End If

                    Dim pBuka As Object = If(p.TanggalBukaEdom.HasValue, CObj(p.TanggalBukaEdom.Value), DBNull.Value)
                    Dim pTutup As Object = If(p.TanggalTutupEdom.HasValue, CObj(p.TanggalTutupEdom.Value), DBNull.Value)
                    Dim pIns As Object = If(p.InstrumenEdomId.HasValue, CObj(p.InstrumenEdomId.Value), DBNull.Value)

                    If isNew Then
                        Dim sqlInsert As String = "INSERT INTO periode_akademik " &
                            "(tahun_ajaran, semester, tanggal_mulai, tanggal_selesai, status, instrumen_edom_id, status_edom, tanggal_buka_edom, tanggal_tutup_edom) " &
                            "VALUES (@ta, @sem, @tm, @ts, @st, @ins, @se, @tb, @tt);"
                        JalankanDalamTransaksi(conn, trans, sqlInsert,
                                               New MySqlParameter("@ta", p.TahunAjaran.Trim()),
                                               New MySqlParameter("@sem", sem),
                                               New MySqlParameter("@tm", p.TanggalMulai),
                                               New MySqlParameter("@ts", p.TanggalSelesai),
                                               New MySqlParameter("@st", statusPeriode),
                                               New MySqlParameter("@ins", pIns),
                                               New MySqlParameter("@se", statusEdom),
                                               New MySqlParameter("@tb", pBuka),
                                               New MySqlParameter("@tt", pTutup))
                    Else
                        Dim sqlUpdate As String = "UPDATE periode_akademik SET " &
                            "tahun_ajaran = @ta, semester = @sem, tanggal_mulai = @tm, tanggal_selesai = @ts, " &
                            "status = @st, instrumen_edom_id = @ins, status_edom = @se, " &
                            "tanggal_buka_edom = @tb, tanggal_tutup_edom = @tt WHERE id = @id;"
                        JalankanDalamTransaksi(conn, trans, sqlUpdate,
                                               New MySqlParameter("@ta", p.TahunAjaran.Trim()),
                                               New MySqlParameter("@sem", sem),
                                               New MySqlParameter("@tm", p.TanggalMulai),
                                               New MySqlParameter("@ts", p.TanggalSelesai),
                                               New MySqlParameter("@st", statusPeriode),
                                               New MySqlParameter("@ins", pIns),
                                               New MySqlParameter("@se", statusEdom),
                                               New MySqlParameter("@tb", pBuka),
                                               New MySqlParameter("@tt", pTutup),
                                               New MySqlParameter("@id", p.Id))
                    End If

                    trans.Commit()
                End Using
            End Using

            Return OperationResult.Ok("Periode akademik berhasil disimpan.")
        Catch ex As Exception
            Return OperationResult.Fail(PesanErrorDb(ex, "Simpan periode akademik"))
        End Try
    End Function

    ''' <summary>
    ''' Mengaktifkan salah satu periode akademik dan menonaktifkan semua periode lainnya (hanya satu aktif).
    ''' </summary>
    Public Shared Function SetPeriodeAktif(periodeId As Long) As OperationResult
        If periodeId <= 0 Then Return OperationResult.Fail("Periode tidak valid.")

        ' Mode offline
        If Not DatabaseTersedia() Then
            Dim target = _periodeDummy.FirstOrDefault(Function(x) x.Id = periodeId)
            If target Is Nothing Then Return OperationResult.Fail("Periode akademik tidak ditemukan.")
            For Each item In _periodeDummy
                item.Status = If(item.Id = periodeId, "aktif", "nonaktif")
            Next
            target.Status = "aktif"
            _periodeAktifDummy = target
            Return OperationResult.Ok("Periode " & target.NamaPeriode & " berhasil diaktifkan (mode offline).")
        End If

        Try
            Using conn = DBConnection.GetConnection()
                conn.Open()
                Using trans = conn.BeginTransaction()
                    JalankanDalamTransaksi(conn, trans, "UPDATE periode_akademik SET status = 'nonaktif';")
                    JalankanDalamTransaksi(conn, trans, "UPDATE periode_akademik SET status = 'aktif' WHERE id = @id;",
                                           New MySqlParameter("@id", periodeId))
                    trans.Commit()
                End Using
            End Using
            Return OperationResult.Ok("Periode akademik berhasil diaktifkan sebagai periode tunggal yang aktif.")
        Catch ex As Exception
            Return OperationResult.Fail(PesanErrorDb(ex, "Aktifkan periode akademik"))
        End Try
    End Function

    ''' <summary>
    ''' Menghapus data periode akademik. Periode yang berstatus aktif tidak boleh dihapus.
    ''' </summary>
    Public Shared Function HapusPeriodeAkademik(periodeId As Long) As OperationResult
        If periodeId <= 0 Then Return OperationResult.Fail("Periode tidak valid.")

        ' Mode offline
        If Not DatabaseTersedia() Then
            Dim target = _periodeDummy.FirstOrDefault(Function(x) x.Id = periodeId)
            If target Is Nothing Then Return OperationResult.Fail("Periode tidak ditemukan.")
            If target.Status.ToLower() = "aktif" Then
                Return OperationResult.Fail("Periode yang sedang aktif tidak dapat dihapus. Silakan aktifkan periode lain terlebih dahulu.")
            End If
            _periodeDummy.Remove(target)
            Return OperationResult.Ok("Periode akademik berhasil dihapus (mode offline).")
        End If

        Try
            ' Cek status aktif
            Dim st = DBConnection.ExecuteScalar("SELECT status FROM periode_akademik WHERE id = @id;", New MySqlParameter("@id", periodeId))
            If st IsNot Nothing AndAlso st.ToString().ToLower() = "aktif" Then
                Return OperationResult.Fail("Periode yang sedang aktif tidak dapat dihapus. Silakan aktifkan periode lain terlebih dahulu.")
            End If

            DBConnection.ExecuteNonQuery("DELETE FROM periode_akademik WHERE id = @id;", New MySqlParameter("@id", periodeId))
            Return OperationResult.Ok("Periode akademik berhasil dihapus.")
        Catch ex As Exception
            Return OperationResult.Fail(PesanErrorDb(ex, "Hapus periode akademik"))
        End Try
    End Function

    ''' <summary>
    ''' Mengambil daftar instrumen kuesioner EDOM untuk ComboBox periode akademik.
    ''' </summary>
    Public Shared Function GetPilihanInstrumenEdom() As List(Of InstrumenPilihanModel)
        Dim list As New List(Of InstrumenPilihanModel)()
        Try
            Dim dt = DBConnection.ExecuteQuery("SELECT id, nama FROM instrumen_edom ORDER BY id;")
            For Each r As DataRow In dt.Rows
                list.Add(New InstrumenPilihanModel With {
                    .Id = Convert.ToInt64(r("id")),
                    .Nama = r("nama").ToString()
                })
            Next
            If list.Count > 0 Then Return list
        Catch
        End Try

        Return New List(Of InstrumenPilihanModel)(_instrumenDummy)
    End Function

    ''' <summary>
    ''' Mengatur status dan jadwal (tanggal buka / tutup) pengisian EDOM pada periode tertentu.
    ''' statusEdom: belum_dibuka | dibuka | ditutup | dipublikasi
    ''' </summary>
    Public Shared Function UpdateWaktuEdom(periodeId As Long, statusEdom As String, tglBuka As Date?, tglTutup As Date?) As OperationResult
        Dim cleanStatus As String = If(statusEdom, "").Trim().ToLower()

        ' --- Validasi ---
        Dim statusValid As String() = {"belum_dibuka", "dibuka", "ditutup", "dipublikasi"}
        If Not statusValid.Contains(cleanStatus) Then Return OperationResult.Fail("Status EDOM tidak dikenal.")
        If cleanStatus = "dibuka" AndAlso (Not tglBuka.HasValue OrElse Not tglTutup.HasValue) Then
            Return OperationResult.Fail("Tanggal buka dan tanggal tutup wajib diisi untuk membuka pengisian EDOM.")
        End If
        If tglBuka.HasValue AndAlso tglTutup.HasValue AndAlso tglTutup.Value.Date < tglBuka.Value.Date Then
            Return OperationResult.Fail("Tanggal tutup tidak boleh lebih awal dari tanggal buka.")
        End If

        ' --- Mode offline ---
        If Not DatabaseTersedia() Then
            _periodeAktifDummy.StatusEdom = cleanStatus
            _periodeAktifDummy.TanggalBukaEdom = tglBuka
            _periodeAktifDummy.TanggalTutupEdom = tglTutup
            Return OperationResult.Ok("Pengaturan EDOM berhasil disimpan (mode offline).")
        End If

        ' --- Simpan ke database ---
        Try
            Dim sql As String = "UPDATE periode_akademik SET status_edom = @status, " &
                                "tanggal_buka_edom = @tglBuka, tanggal_tutup_edom = @tglTutup " &
                                "WHERE id = @id;"

            Dim pBuka As Object = If(tglBuka.HasValue, CObj(tglBuka.Value), DBNull.Value)
            Dim pTutup As Object = If(tglTutup.HasValue, CObj(tglTutup.Value), DBNull.Value)

            DBConnection.ExecuteNonQuery(sql,
                                         New MySqlParameter("@status", cleanStatus),
                                         New MySqlParameter("@tglBuka", pBuka),
                                         New MySqlParameter("@tglTutup", pTutup),
                                         New MySqlParameter("@id", periodeId))

            Return OperationResult.Ok("Pengaturan waktu dan status EDOM berhasil disimpan.")
        Catch ex As Exception
            Return OperationResult.Fail(PesanErrorDb(ex, "Simpan pengaturan EDOM"))
        End Try
    End Function

#End Region

#Region "CRUD Akun Mahasiswa"

    ''' <summary>
    ''' Mengambil daftar akun mahasiswa untuk halaman khusus Akun Mahasiswa.
    ''' </summary>
    Public Shared Function GetDaftarMahasiswa(Optional keyword As String = "") As List(Of MahasiswaDetailModel)
        Dim list As New List(Of MahasiswaDetailModel)()

        Try
            Dim sql As String = "SELECT m.id AS mahasiswa_id, m.akun_id, m.nim, m.nama, a.email, " &
                                "m.program_studi_id, m.kelas_id, m.angkatan, a.status AS status_akun, m.status_mahasiswa, " &
                                "COALESCE(k.nama, '-') AS nama_kelas, COALESCE(ps.nama, '-') AS nama_prodi " &
                                "FROM mahasiswa m " &
                                "JOIN akun a ON m.akun_id = a.id " &
                                "LEFT JOIN kelas k ON m.kelas_id = k.id " &
                                "LEFT JOIN program_studi ps ON m.program_studi_id = ps.id " &
                                "ORDER BY m.nim ASC;"

            Dim dt = DBConnection.ExecuteQuery(sql)
            For Each row As DataRow In dt.Rows
                Dim item As New MahasiswaDetailModel With {
                    .MahasiswaId = Convert.ToInt64(row("mahasiswa_id")),
                    .AkunId = Convert.ToInt64(row("akun_id")),
                    .Nim = row("nim").ToString(),
                    .Nama = row("nama").ToString(),
                    .Email = If(row("email") Is DBNull.Value, "", row("email").ToString()),
                    .ProgramStudiId = If(row("program_studi_id") Is DBNull.Value, 0, Convert.ToInt64(row("program_studi_id"))),
                    .NamaProdi = row("nama_prodi").ToString(),
                    .KelasId = If(row("kelas_id") Is DBNull.Value, 0, Convert.ToInt64(row("kelas_id"))),
                    .NamaKelas = row("nama_kelas").ToString(),
                    .Angkatan = If(row("angkatan") Is DBNull.Value, 0, Convert.ToInt32(row("angkatan"))),
                    .StatusAkun = row("status_akun").ToString(),
                    .StatusMahasiswa = row("status_mahasiswa").ToString()
                }
                list.Add(item)
            Next

            Return FilterListMahasiswa(list, keyword)
        Catch
        End Try

        Return FilterListMahasiswa(_mhsDummy, keyword)
    End Function

    Private Shared Function FilterListMahasiswa(source As List(Of MahasiswaDetailModel), keyword As String) As List(Of MahasiswaDetailModel)
        If String.IsNullOrWhiteSpace(keyword) Then Return source.ToList()
        Dim kw As String = keyword.Trim().ToLower()
        Return source.Where(Function(m) m.Nim.ToLower().Contains(kw) OrElse
                                       m.Nama.ToLower().Contains(kw) OrElse
                                       m.Email.ToLower().Contains(kw) OrElse
                                       m.NamaKelas.ToLower().Contains(kw) OrElse
                                       m.NamaProdi.ToLower().Contains(kw)).ToList()
    End Function

    ''' <summary>Validasi isian mahasiswa. Mengembalikan "" bila valid, atau pesan kesalahan.</summary>
    Private Shared Function ValidasiMahasiswa(mhs As MahasiswaDetailModel, isNew As Boolean) As String
        If String.IsNullOrWhiteSpace(mhs.Nim) Then Return "NIM wajib diisi."
        If Not mhs.Nim.Trim().All(AddressOf Char.IsDigit) Then Return "NIM hanya boleh berisi angka."
        If String.IsNullOrWhiteSpace(mhs.Nama) Then Return "Nama mahasiswa wajib diisi."
        If Not String.IsNullOrWhiteSpace(mhs.Email) AndAlso Not mhs.Email.Contains("@") Then Return "Format email tidak valid."
        If mhs.ProgramStudiId <= 0 Then Return "Program studi wajib dipilih."
        If mhs.KelasId <= 0 Then Return "Kelas wajib dipilih."
        If mhs.Angkatan < 2000 OrElse mhs.Angkatan > Date.Today.Year + 1 Then Return "Tahun angkatan tidak valid."
        If Not String.IsNullOrEmpty(mhs.Password) AndAlso mhs.Password.Length < 6 Then Return "Password minimal 6 karakter."

        ' Cek NIM ganda di memori (mode offline)
        Dim ganda = _mhsDummy.Any(Function(x) x.Nim = mhs.Nim.Trim() AndAlso (isNew OrElse x.MahasiswaId <> mhs.MahasiswaId))
        If ganda AndAlso Not DatabaseTersedia() Then Return "NIM sudah terdaftar."
        Return ""
    End Function

    ''' <summary>
    ''' Menyimpan penambahan atau perubahan data mahasiswa beserta akunnya (username = NIM).
    ''' Password kosong: akun baru memakai "password123", akun lama tetap memakai password sebelumnya.
    ''' </summary>
    Public Shared Function SimpanMahasiswa(mhs As MahasiswaDetailModel, isNew As Boolean) As OperationResult
        Dim pesanValidasi As String = ValidasiMahasiswa(mhs, isNew)
        If pesanValidasi <> "" Then Return OperationResult.Fail(pesanValidasi)

        ' --- Mode offline ---
        If Not DatabaseTersedia() Then
            SyncDummyMahasiswa(mhs, isNew)
            Return OperationResult.Ok("Data mahasiswa berhasil disimpan (mode offline).")
        End If

        ' --- Simpan ke database (akun + mahasiswa dalam satu transaksi) ---
        Dim gantiPassword As Boolean = isNew OrElse Not String.IsNullOrEmpty(mhs.Password)
        Dim hashPassword As String = If(gantiPassword, PasswordHelper.HashPassword(If(String.IsNullOrEmpty(mhs.Password), "password123", mhs.Password)), "")

        Try
            Using conn = DBConnection.GetConnection()
                conn.Open()
                Using trans = conn.BeginTransaction()
                    If isNew Then
                        Dim newAkunId As Long = JalankanDalamTransaksi(conn, trans,
                            "INSERT INTO akun (username, email, password, tipe_profil, status) VALUES (@u, @e, @p, 'mahasiswa', @st);",
                            New MySqlParameter("@u", mhs.Nim.Trim()),
                            New MySqlParameter("@e", NullJikaKosong(mhs.Email)),
                            New MySqlParameter("@p", hashPassword),
                            New MySqlParameter("@st", mhs.StatusAkun.ToLower()))

                        JalankanDalamTransaksi(conn, trans,
                            "INSERT INTO mahasiswa (akun_id, tipe_profil, nim, nama, program_studi_id, kelas_id, angkatan, status_mahasiswa) " &
                            "VALUES (@aId, 'mahasiswa', @nim, @nama, @prodi, @kelas, @angkatan, @stm);",
                            New MySqlParameter("@aId", newAkunId),
                            New MySqlParameter("@nim", mhs.Nim.Trim()),
                            New MySqlParameter("@nama", mhs.Nama.Trim()),
                            New MySqlParameter("@prodi", mhs.ProgramStudiId),
                            New MySqlParameter("@kelas", mhs.KelasId),
                            New MySqlParameter("@angkatan", mhs.Angkatan),
                            New MySqlParameter("@stm", mhs.StatusMahasiswa.ToLower()))
                    Else
                        JalankanDalamTransaksi(conn, trans,
                            "UPDATE akun SET username = @u, email = @e, status = @st" &
                            If(gantiPassword, ", password = @p", "") & " WHERE id = @aId;",
                            New MySqlParameter("@u", mhs.Nim.Trim()),
                            New MySqlParameter("@e", NullJikaKosong(mhs.Email)),
                            New MySqlParameter("@st", mhs.StatusAkun.ToLower()),
                            New MySqlParameter("@p", hashPassword),
                            New MySqlParameter("@aId", mhs.AkunId))

                        JalankanDalamTransaksi(conn, trans,
                            "UPDATE mahasiswa SET nim = @nim, nama = @nama, program_studi_id = @prodi, " &
                            "kelas_id = @kelas, angkatan = @angkatan, status_mahasiswa = @stm WHERE id = @mId;",
                            New MySqlParameter("@nim", mhs.Nim.Trim()),
                            New MySqlParameter("@nama", mhs.Nama.Trim()),
                            New MySqlParameter("@prodi", mhs.ProgramStudiId),
                            New MySqlParameter("@kelas", mhs.KelasId),
                            New MySqlParameter("@angkatan", mhs.Angkatan),
                            New MySqlParameter("@stm", mhs.StatusMahasiswa.ToLower()),
                            New MySqlParameter("@mId", mhs.MahasiswaId))
                    End If

                    trans.Commit()      ' bila terjadi error sebelum baris ini, transaksi otomatis dibatalkan
                End Using
            End Using

            Return OperationResult.Ok("Data mahasiswa berhasil disimpan.")
        Catch ex As Exception
            Return OperationResult.Fail(PesanErrorDb(ex, "Simpan data mahasiswa"))
        End Try
    End Function

    ''' <summary>
    ''' Menghapus data mahasiswa dan akun yang terkait.
    ''' Ditolak database bila mahasiswa sudah memiliki data evaluasi.
    ''' </summary>
    Public Shared Function HapusMahasiswa(mahasiswaId As Long, akunId As Long) As OperationResult
        ' --- Mode offline ---
        If Not DatabaseTersedia() Then
            _mhsDummy.RemoveAll(Function(x) x.MahasiswaId = mahasiswaId)
            Return OperationResult.Ok("Akun mahasiswa berhasil dihapus (mode offline).")
        End If

        Try
            Using conn = DBConnection.GetConnection()
                conn.Open()
                Using trans = conn.BeginTransaction()
                    JalankanDalamTransaksi(conn, trans, "DELETE FROM mahasiswa WHERE id = @id;", New MySqlParameter("@id", mahasiswaId))
                    JalankanDalamTransaksi(conn, trans, "DELETE FROM akun WHERE id = @id;", New MySqlParameter("@id", akunId))
                    trans.Commit()
                End Using
            End Using
            Return OperationResult.Ok("Akun mahasiswa berhasil dihapus.")
        Catch ex As Exception
            Return OperationResult.Fail(PesanErrorDb(ex, "Hapus akun mahasiswa"))
        End Try
    End Function

    ''' <summary>
    ''' Mengaktifkan atau menonaktifkan akun mahasiswa.
    ''' Mahasiswa yang dinonaktifkan tidak dapat login ke sistem.
    ''' </summary>
    Public Shared Function ToggleStatusMahasiswa(mahasiswaId As Long, akunId As Long, statusBaru As String) As OperationResult
        Dim st As String = If(statusBaru, "").Trim().ToLower()
        If st <> "aktif" AndAlso st <> "nonaktif" Then st = "nonaktif"

        ' --- Mode offline ---
        If Not DatabaseTersedia() Then
            Dim m = _mhsDummy.FirstOrDefault(Function(x) x.MahasiswaId = mahasiswaId)
            If m IsNot Nothing Then
                m.StatusAkun = st
                If st = "nonaktif" Then
                    m.StatusMahasiswa = "nonaktif"
                ElseIf m.StatusMahasiswa = "nonaktif" Then
                    m.StatusMahasiswa = "aktif"
                End If
            End If
            Return OperationResult.Ok("Status akun mahasiswa berhasil diubah menjadi " & If(st = "aktif", "Aktif", "Nonaktif") & " (mode offline).")
        End If

        Try
            Using conn = DBConnection.GetConnection()
                conn.Open()
                Using trans = conn.BeginTransaction()
                    JalankanDalamTransaksi(conn, trans, "UPDATE akun SET status = @st WHERE id = @aId;",
                                           New MySqlParameter("@st", st),
                                           New MySqlParameter("@aId", akunId))
                    If st = "nonaktif" Then
                        JalankanDalamTransaksi(conn, trans, "UPDATE mahasiswa SET status_mahasiswa = 'nonaktif' WHERE id = @mId;",
                                               New MySqlParameter("@mId", mahasiswaId))
                    Else
                        JalankanDalamTransaksi(conn, trans, "UPDATE mahasiswa SET status_mahasiswa = 'aktif' WHERE id = @mId AND status_mahasiswa = 'nonaktif';",
                                               New MySqlParameter("@mId", mahasiswaId))
                    End If
                    trans.Commit()
                End Using
            End Using
            Return OperationResult.Ok("Status akun mahasiswa berhasil diubah menjadi " & If(st = "aktif", "Aktif", "Nonaktif") & ".")
        Catch ex As Exception
            Return OperationResult.Fail(PesanErrorDb(ex, "Ubah status akun mahasiswa"))
        End Try
    End Function

    ''' <summary>
    ''' Memperbarui kelas mahasiswa secara massal saat pergantian semester.
    ''' Mahasiswa yang dipilih dipindahkan ke kelas tujuan baru.
    ''' </summary>
    Public Shared Function PerbaruiKelasMahasiswa(mahasiswaIds As List(Of Long), kelasBaruId As Long) As OperationResult
        If mahasiswaIds Is Nothing OrElse mahasiswaIds.Count = 0 Then
            Return OperationResult.Fail("Tidak ada mahasiswa yang dipilih untuk diperbarui kelasnya.")
        End If
        If kelasBaruId <= 0 Then
            Return OperationResult.Fail("Kelas semester baru wajib dipilih.")
        End If

        ' --- Mode offline ---
        If Not DatabaseTersedia() Then
            Dim k = GetPilihanKelas().FirstOrDefault(Function(x) x.Key = kelasBaruId)
            Dim namaBaru As String = If(String.IsNullOrEmpty(k.Value), "Kelas Baru", k.Value)
            For Each idMhs As Long In mahasiswaIds
                Dim m = _mhsDummy.FirstOrDefault(Function(x) x.MahasiswaId = idMhs)
                If m IsNot Nothing Then
                    m.KelasId = kelasBaruId
                    m.NamaKelas = namaBaru
                End If
            Next
            Return OperationResult.Ok("Berhasil memperbarui kelas untuk " & mahasiswaIds.Count & " mahasiswa ke kelas " & namaBaru & " (mode offline).")
        End If

        Try
            Using conn = DBConnection.GetConnection()
                conn.Open()
                Using trans = conn.BeginTransaction()
                    For Each idMhs As Long In mahasiswaIds
                        JalankanDalamTransaksi(conn, trans, "UPDATE mahasiswa SET kelas_id = @kId WHERE id = @mId;",
                                               New MySqlParameter("@kId", kelasBaruId),
                                               New MySqlParameter("@mId", idMhs))
                    Next
                    trans.Commit()
                End Using
            End Using

            Return OperationResult.Ok("Berhasil memperbarui kelas untuk " & mahasiswaIds.Count & " mahasiswa.")
        Catch ex As Exception
            Return OperationResult.Fail(PesanErrorDb(ex, "Perbarui kelas pergantian semester"))
        End Try
    End Function

    Private Shared Sub SyncDummyMahasiswa(mhs As MahasiswaDetailModel, isNew As Boolean)
        ' Lengkapi nama prodi / kelas agar tampil di tabel
        Dim prodi = GetPilihanProdi().FirstOrDefault(Function(p) p.Key = mhs.ProgramStudiId)
        Dim kelas = GetPilihanKelas().FirstOrDefault(Function(k) k.Key = mhs.KelasId)
        mhs.NamaProdi = If(prodi.Value, "-")
        mhs.NamaKelas = If(kelas.Value, "-")

        If isNew Then
            mhs.MahasiswaId = If(_mhsDummy.Count > 0, _mhsDummy.Max(Function(x) x.MahasiswaId), 0L) + 1
            mhs.AkunId = 1000 + mhs.MahasiswaId
            mhs.Password = ""
            _mhsDummy.Add(mhs)
        Else
            Dim existing = _mhsDummy.FirstOrDefault(Function(x) x.MahasiswaId = mhs.MahasiswaId)
            If existing IsNot Nothing Then
                existing.Nim = mhs.Nim.Trim()
                existing.Nama = mhs.Nama.Trim()
                existing.Email = mhs.Email
                existing.ProgramStudiId = mhs.ProgramStudiId
                existing.NamaProdi = mhs.NamaProdi
                existing.KelasId = mhs.KelasId
                existing.NamaKelas = mhs.NamaKelas
                existing.Angkatan = mhs.Angkatan
                existing.StatusAkun = mhs.StatusAkun
                existing.StatusMahasiswa = mhs.StatusMahasiswa
            End If
        End If
    End Sub

#End Region

#Region "CRUD Akun Dosen"

    ''' <summary>
    ''' Mengambil daftar akun dosen untuk halaman khusus Akun Dosen.
    ''' </summary>
    Public Shared Function GetDaftarDosen(Optional keyword As String = "") As List(Of DosenDetailModel)
        Dim list As New List(Of DosenDetailModel)()

        Try
            Dim sql As String = "SELECT d.id AS dosen_id, d.akun_id, d.nip, d.nama, a.email, a.status AS status_akun " &
                                "FROM dosen d " &
                                "JOIN akun a ON d.akun_id = a.id " &
                                "ORDER BY d.nama ASC;"

            Dim dt = DBConnection.ExecuteQuery(sql)
            For Each row As DataRow In dt.Rows
                Dim item As New DosenDetailModel With {
                    .DosenId = Convert.ToInt64(row("dosen_id")),
                    .AkunId = Convert.ToInt64(row("akun_id")),
                    .Nip = row("nip").ToString(),
                    .Nama = row("nama").ToString(),
                    .Email = If(row("email") Is DBNull.Value, "", row("email").ToString()),
                    .StatusAkun = row("status_akun").ToString()
                }
                list.Add(item)
            Next

            Return FilterListDosen(list, keyword)
        Catch
        End Try

        Return FilterListDosen(_dosenDummy, keyword)
    End Function

    Private Shared Function FilterListDosen(source As List(Of DosenDetailModel), keyword As String) As List(Of DosenDetailModel)
        If String.IsNullOrWhiteSpace(keyword) Then Return source.ToList()
        Dim kw As String = keyword.Trim().ToLower()
        Return source.Where(Function(d) d.Nip.ToLower().Contains(kw) OrElse
                                       d.Nama.ToLower().Contains(kw) OrElse
                                       d.Email.ToLower().Contains(kw)).ToList()
    End Function

    ''' <summary>Validasi isian dosen. Mengembalikan "" bila valid, atau pesan kesalahan.</summary>
    Private Shared Function ValidasiDosen(dosen As DosenDetailModel, isNew As Boolean) As String
        If String.IsNullOrWhiteSpace(dosen.Nip) Then Return "NIP dosen wajib diisi."
        If Not dosen.Nip.Trim().All(AddressOf Char.IsDigit) Then Return "NIP hanya boleh berisi angka."
        If String.IsNullOrWhiteSpace(dosen.Nama) Then Return "Nama dosen wajib diisi."
        If Not String.IsNullOrWhiteSpace(dosen.Email) AndAlso Not dosen.Email.Contains("@") Then Return "Format email tidak valid."
        If Not String.IsNullOrEmpty(dosen.Password) AndAlso dosen.Password.Length < 6 Then Return "Password minimal 6 karakter."

        Dim ganda = _dosenDummy.Any(Function(x) x.Nip = dosen.Nip.Trim() AndAlso (isNew OrElse x.DosenId <> dosen.DosenId))
        If ganda AndAlso Not DatabaseTersedia() Then Return "NIP sudah terdaftar."
        Return ""
    End Function

    ''' <summary>
    ''' Menyimpan penambahan atau perubahan data dosen beserta akunnya (username = NIP).
    ''' Password kosong: akun baru memakai "password123", akun lama tetap memakai password sebelumnya.
    ''' </summary>
    Public Shared Function SimpanDosen(dosen As DosenDetailModel, isNew As Boolean) As OperationResult
        Dim pesanValidasi As String = ValidasiDosen(dosen, isNew)
        If pesanValidasi <> "" Then Return OperationResult.Fail(pesanValidasi)

        ' --- Mode offline ---
        If Not DatabaseTersedia() Then
            SyncDummyDosen(dosen, isNew)
            Return OperationResult.Ok("Data dosen berhasil disimpan (mode offline).")
        End If

        ' --- Simpan ke database (akun + dosen dalam satu transaksi) ---
        Dim gantiPassword As Boolean = isNew OrElse Not String.IsNullOrEmpty(dosen.Password)
        Dim hashPassword As String = If(gantiPassword, PasswordHelper.HashPassword(If(String.IsNullOrEmpty(dosen.Password), "password123", dosen.Password)), "")

        Try
            Using conn = DBConnection.GetConnection()
                conn.Open()
                Using trans = conn.BeginTransaction()
                    If isNew Then
                        Dim newAkunId As Long = JalankanDalamTransaksi(conn, trans,
                            "INSERT INTO akun (username, email, password, tipe_profil, status) VALUES (@u, @e, @p, 'dosen', @st);",
                            New MySqlParameter("@u", dosen.Nip.Trim()),
                            New MySqlParameter("@e", NullJikaKosong(dosen.Email)),
                            New MySqlParameter("@p", hashPassword),
                            New MySqlParameter("@st", dosen.StatusAkun.ToLower()))

                        JalankanDalamTransaksi(conn, trans,
                            "INSERT INTO dosen (akun_id, tipe_profil, nip, nama) VALUES (@aId, 'dosen', @nip, @nama);",
                            New MySqlParameter("@aId", newAkunId),
                            New MySqlParameter("@nip", dosen.Nip.Trim()),
                            New MySqlParameter("@nama", dosen.Nama.Trim()))
                    Else
                        JalankanDalamTransaksi(conn, trans,
                            "UPDATE akun SET username = @u, email = @e, status = @st" &
                            If(gantiPassword, ", password = @p", "") & " WHERE id = @aId;",
                            New MySqlParameter("@u", dosen.Nip.Trim()),
                            New MySqlParameter("@e", NullJikaKosong(dosen.Email)),
                            New MySqlParameter("@st", dosen.StatusAkun.ToLower()),
                            New MySqlParameter("@p", hashPassword),
                            New MySqlParameter("@aId", dosen.AkunId))

                        JalankanDalamTransaksi(conn, trans,
                            "UPDATE dosen SET nip = @nip, nama = @nama WHERE id = @dId;",
                            New MySqlParameter("@nip", dosen.Nip.Trim()),
                            New MySqlParameter("@nama", dosen.Nama.Trim()),
                            New MySqlParameter("@dId", dosen.DosenId))
                    End If

                    trans.Commit()
                End Using
            End Using

            Return OperationResult.Ok("Data dosen berhasil disimpan.")
        Catch ex As Exception
            Return OperationResult.Fail(PesanErrorDb(ex, "Simpan data dosen"))
        End Try
    End Function

    ''' <summary>
    ''' Menghapus data dosen dan akun yang terkait.
    ''' Ditolak database bila dosen masih memiliki data pengampuan.
    ''' </summary>
    Public Shared Function HapusDosen(dosenId As Long, akunId As Long) As OperationResult
        ' --- Mode offline ---
        If Not DatabaseTersedia() Then
            _dosenDummy.RemoveAll(Function(x) x.DosenId = dosenId)
            Return OperationResult.Ok("Akun dosen berhasil dihapus (mode offline).")
        End If

        Try
            Using conn = DBConnection.GetConnection()
                conn.Open()
                Using trans = conn.BeginTransaction()
                    JalankanDalamTransaksi(conn, trans, "DELETE FROM dosen WHERE id = @id;", New MySqlParameter("@id", dosenId))
                    JalankanDalamTransaksi(conn, trans, "DELETE FROM akun WHERE id = @id;", New MySqlParameter("@id", akunId))
                    trans.Commit()
                End Using
            End Using
            Return OperationResult.Ok("Akun dosen berhasil dihapus.")
        Catch ex As Exception
            Return OperationResult.Fail(PesanErrorDb(ex, "Hapus akun dosen"))
        End Try
    End Function

    Private Shared Sub SyncDummyDosen(dosen As DosenDetailModel, isNew As Boolean)
        If isNew Then
            dosen.DosenId = If(_dosenDummy.Count > 0, _dosenDummy.Max(Function(x) x.DosenId), 0L) + 1
            dosen.AkunId = 2000 + dosen.DosenId
            dosen.Password = ""
            _dosenDummy.Add(dosen)
        Else
            Dim existing = _dosenDummy.FirstOrDefault(Function(x) x.DosenId = dosen.DosenId)
            If existing IsNot Nothing Then
                existing.Nip = dosen.Nip.Trim()
                existing.Nama = dosen.Nama.Trim()
                existing.Email = dosen.Email
                existing.StatusAkun = dosen.StatusAkun
            End If
        End If
    End Sub

#End Region

#Region "CRUD Instrumen Kuesioner EDOM"

    ''' <summary>
    ''' Mengambil instrumen EDOM (kompetensi + butir) milik periode aktif.
    ''' Bila periode belum memilih instrumen, dipakai instrumen terbaru. Bila database offline, dipakai data memori.
    ''' </summary>
    Public Shared Function GetInstrumen() As List(Of KompetensiEdomModel)
        Try
            Dim objInstrumen = DBConnection.ExecuteScalar(
                "SELECT COALESCE((SELECT instrumen_edom_id FROM periode_akademik WHERE status = 'aktif' LIMIT 1), " &
                "(SELECT id FROM instrumen_edom ORDER BY id DESC LIMIT 1));")

            If objInstrumen IsNot Nothing AndAlso Not Convert.IsDBNull(objInstrumen) Then
                Dim instrumenId As Long = Convert.ToInt64(objInstrumen)
                Dim daftar As New List(Of KompetensiEdomModel)()

                Dim dtKomp = DBConnection.ExecuteQuery("SELECT id, kode, nama FROM kompetensi_edom WHERE instrumen_edom_id = @id ORDER BY urutan, kode;",
                                                       New MySqlParameter("@id", instrumenId))
                For Each r As DataRow In dtKomp.Rows
                    daftar.Add(New KompetensiEdomModel With {.Id = Convert.ToInt64(r("id")), .Kode = r("kode").ToString(), .Nama = r("nama").ToString()})
                Next

                Dim dtButir = DBConnection.ExecuteQuery("SELECT b.id, b.kompetensi_edom_id, b.nomor, b.pertanyaan FROM butir_edom b " &
                                                        "JOIN kompetensi_edom k ON b.kompetensi_edom_id = k.id " &
                                                        "WHERE k.instrumen_edom_id = @id ORDER BY b.nomor;",
                                                        New MySqlParameter("@id", instrumenId))
                For Each r As DataRow In dtButir.Rows
                    Dim kompId As Long = Convert.ToInt64(r("kompetensi_edom_id"))
                    Dim komp = daftar.FirstOrDefault(Function(k) k.Id = kompId)
                    If komp IsNot Nothing Then
                        komp.Butir.Add(New ButirEdomModel With {
                            .Id = Convert.ToInt64(r("id")),
                            .Nomor = Convert.ToInt32(r("nomor")),
                            .Pertanyaan = r("pertanyaan").ToString()
                        })
                    End If
                Next

                If daftar.Count > 0 Then Return daftar
            End If
        Catch
        End Try

        Return EvaluasiController.GetInstrumen()
    End Function

    ''' <summary>Nomor butir berikutnya (nomor terbesar + 1) untuk usulan saat menambah butir.</summary>
    Public Shared Function GetNomorButirBerikutnya() As Integer
        Dim semua = GetInstrumen().SelectMany(Function(k) k.Butir).ToList()
        Return If(semua.Count > 0, semua.Max(Function(b) b.Nomor), 0) + 1
    End Function

    ''' <summary>
    ''' Menyimpan (tambah atau ubah) butir instrumen evaluasi EDOM.
    ''' </summary>
    Public Shared Function SimpanButirEdom(butirId As Long, kompetensiId As Long, nomor As Integer, pertanyaan As String, isNew As Boolean) As OperationResult
        ' --- Validasi ---
        If kompetensiId <= 0 Then Return OperationResult.Fail("Kompetensi wajib dipilih.")
        If nomor <= 0 Then Return OperationResult.Fail("Nomor butir harus lebih dari 0.")
        If String.IsNullOrWhiteSpace(pertanyaan) Then Return OperationResult.Fail("Pernyataan / butir evaluasi wajib diisi.")

        Dim nomorDipakai = GetInstrumen().SelectMany(Function(k) k.Butir).Any(Function(b) b.Nomor = nomor AndAlso (isNew OrElse b.Id <> butirId))
        If nomorDipakai Then Return OperationResult.Fail("Nomor butir " & nomor & " sudah dipakai butir lain.")

        ' --- Mode offline ---
        If Not DatabaseTersedia() Then
            If isNew Then
                EvaluasiController.TambahButir(kompetensiId, nomor, pertanyaan.Trim())
            Else
                EvaluasiController.UbahButir(butirId, kompetensiId, nomor, pertanyaan.Trim())
            End If
            Return OperationResult.Ok("Butir instrumen EDOM berhasil disimpan (mode offline).")
        End If

        ' --- Simpan ke database ---
        Try
            If isNew Then
                DBConnection.ExecuteNonQuery("INSERT INTO butir_edom (kompetensi_edom_id, nomor, pertanyaan) VALUES (@kId, @nomor, @pertanyaan);",
                                             New MySqlParameter("@kId", kompetensiId),
                                             New MySqlParameter("@nomor", nomor),
                                             New MySqlParameter("@pertanyaan", pertanyaan.Trim()))
            Else
                DBConnection.ExecuteNonQuery("UPDATE butir_edom SET kompetensi_edom_id = @kId, nomor = @nomor, pertanyaan = @pertanyaan WHERE id = @id;",
                                             New MySqlParameter("@kId", kompetensiId),
                                             New MySqlParameter("@nomor", nomor),
                                             New MySqlParameter("@pertanyaan", pertanyaan.Trim()),
                                             New MySqlParameter("@id", butirId))
            End If
            Return OperationResult.Ok("Butir instrumen EDOM berhasil disimpan.")
        Catch ex As Exception
            Return OperationResult.Fail(PesanErrorDb(ex, "Simpan butir instrumen"))
        End Try
    End Function

    ''' <summary>
    ''' Menghapus butir kuesioner. Ditolak database bila butir sudah memiliki jawaban evaluasi.
    ''' </summary>
    Public Shared Function HapusButirEdom(butirId As Long) As OperationResult
        ' --- Mode offline ---
        If Not DatabaseTersedia() Then
            EvaluasiController.HapusButir(butirId)
            Return OperationResult.Ok("Butir instrumen berhasil dihapus (mode offline).")
        End If

        Try
            DBConnection.ExecuteNonQuery("DELETE FROM butir_edom WHERE id = @id;", New MySqlParameter("@id", butirId))
            Return OperationResult.Ok("Butir instrumen berhasil dihapus.")
        Catch ex As Exception
            Return OperationResult.Fail(PesanErrorDb(ex, "Hapus butir instrumen"))
        End Try
    End Function

#End Region

#Region "Pilihan Dropdown Master Data"

    ''' <summary>
    ''' Mengambil daftar Program Studi untuk ComboBox.
    ''' </summary>
    Public Shared Function GetPilihanProdi() As List(Of KeyValuePair(Of Long, String))
        Dim list As New List(Of KeyValuePair(Of Long, String))()
        Try
            Dim dt = DBConnection.ExecuteQuery("SELECT id, nama, jenjang FROM program_studi ORDER BY id;")
            For Each r As DataRow In dt.Rows
                list.Add(New KeyValuePair(Of Long, String)(Convert.ToInt64(r("id")), r("jenjang").ToString() & " - " & r("nama").ToString()))
            Next
            If list.Count > 0 Then Return list
        Catch
        End Try

        list.Add(New KeyValuePair(Of Long, String)(1, "D4 - Teknik Informatika"))
        Return list
    End Function

    ''' <summary>
    ''' Mengambil daftar Kelas untuk ComboBox.
    ''' </summary>
    Public Shared Function GetPilihanKelas() As List(Of KeyValuePair(Of Long, String))
        Dim list As New List(Of KeyValuePair(Of Long, String))()
        Try
            Dim dt = DBConnection.ExecuteQuery("SELECT id, nama FROM kelas ORDER BY nama;")
            For Each r As DataRow In dt.Rows
                list.Add(New KeyValuePair(Of Long, String)(Convert.ToInt64(r("id")), r("nama").ToString()))
            Next
            If list.Count > 0 Then Return list
        Catch
        End Try

        For Each k In _kelasDummy
            list.Add(New KeyValuePair(Of Long, String)(k.Id, k.NamaKelas))
        Next
        Return list
    End Function

    ''' <summary>
    ''' Mengambil daftar Kelas berdasarkan Program Studi tertentu untuk ComboBox.
    ''' </summary>
    Public Shared Function GetPilihanKelasByProdi(prodiId As Long) As List(Of KeyValuePair(Of Long, String))
        Dim list As New List(Of KeyValuePair(Of Long, String))()
        Try
            Dim sql As String = "SELECT id, nama FROM kelas WHERE program_studi_id = @pId ORDER BY nama;"
            Dim dt = DBConnection.ExecuteQuery(sql, New MySqlParameter("@pId", prodiId))
            For Each r As DataRow In dt.Rows
                list.Add(New KeyValuePair(Of Long, String)(Convert.ToInt64(r("id")), r("nama").ToString()))
            Next
            If list.Count > 0 Then Return list
        Catch
        End Try

        For Each k In _kelasDummy.Where(Function(x) prodiId <= 0 OrElse x.ProgramStudiId = prodiId)
            list.Add(New KeyValuePair(Of Long, String)(k.Id, k.NamaKelas))
        Next
        Return list
    End Function

    ''' <summary>
    ''' Mengambil daftar Periode Akademik untuk ComboBox (contoh: "2026/2027 Ganjil (Aktif)").
    ''' </summary>
    Public Shared Function GetPilihanPeriode() As List(Of KeyValuePair(Of Long, String))
        Dim list As New List(Of KeyValuePair(Of Long, String))()
        Try
            Dim dt = DBConnection.ExecuteQuery("SELECT id, tahun_ajaran, semester, status FROM periode_akademik ORDER BY id DESC;")
            For Each r As DataRow In dt.Rows
                Dim isAktif As Boolean = (r("status").ToString().ToLower() = "aktif")
                Dim label As String = r("tahun_ajaran").ToString() & " " & Char.ToUpper(r("semester").ToString()(0)) & r("semester").ToString().Substring(1).ToLower() & If(isAktif, " (Aktif)", "")
                list.Add(New KeyValuePair(Of Long, String)(Convert.ToInt64(r("id")), label))
            Next
            If list.Count > 0 Then Return list
        Catch
        End Try

        For Each p In _periodeDummy
            list.Add(New KeyValuePair(Of Long, String)(p.Id, p.NamaPeriode & If(p.Status.ToLower() = "aktif", " (Aktif)", "")))
        Next
        Return list
    End Function

    ''' <summary>
    ''' Mengambil daftar Mata Kuliah untuk ComboBox (contoh: "TI301 - Algoritma dan Struktur Data (3 SKS)").
    ''' </summary>
    Public Shared Function GetPilihanMataKuliah() As List(Of KeyValuePair(Of Long, String))
        Dim list As New List(Of KeyValuePair(Of Long, String))()
        Try
            Dim dt = DBConnection.ExecuteQuery("SELECT id, kode, nama, sks FROM mata_kuliah ORDER BY kode;")
            For Each r As DataRow In dt.Rows
                Dim label As String = r("kode").ToString() & " - " & r("nama").ToString() & " (" & r("sks").ToString() & " SKS)"
                list.Add(New KeyValuePair(Of Long, String)(Convert.ToInt64(r("id")), label))
            Next
            If list.Count > 0 Then Return list
        Catch
        End Try

        For Each m In _matkulDummy
            list.Add(New KeyValuePair(Of Long, String)(m.Id, m.Kode & " - " & m.Nama & " (" & m.Sks & " SKS)"))
        Next
        Return list
    End Function

    ''' <summary>
    ''' Mengambil daftar Dosen untuk ComboBox (contoh: "198501012010011001 - Dosen Contoh Satu").
    ''' </summary>
    Public Shared Function GetPilihanDosen() As List(Of KeyValuePair(Of Long, String))
        Dim list As New List(Of KeyValuePair(Of Long, String))()
        Try
            Dim dt = DBConnection.ExecuteQuery("SELECT id, nip, nama FROM dosen ORDER BY nama;")
            For Each r As DataRow In dt.Rows
                Dim label As String = r("nip").ToString() & " - " & r("nama").ToString()
                list.Add(New KeyValuePair(Of Long, String)(Convert.ToInt64(r("id")), label))
            Next
            If list.Count > 0 Then Return list
        Catch
        End Try

        For Each d In _dosenDummy
            list.Add(New KeyValuePair(Of Long, String)(d.DosenId, d.Nip & " - " & d.Nama))
        Next
        Return list
    End Function

#End Region

#Region "CRUD Master Kelas"

    ''' <summary>
    ''' Mengambil daftar kelas per program studi.
    ''' </summary>
    Public Shared Function GetDaftarKelas(Optional prodiId As Long = 0, Optional keyword As String = "") As List(Of KelasDetailModel)
        Dim list As New List(Of KelasDetailModel)()

        Try
            Dim sql As String = "SELECT k.id, k.program_studi_id, k.nama AS nama_kelas, " &
                                "ps.nama AS nama_prodi, COALESCE(j.nama, '-') AS nama_jurusan, " &
                                "(SELECT COUNT(*) FROM mahasiswa m WHERE m.kelas_id = k.id) AS jumlah_mahasiswa " &
                                "FROM kelas k " &
                                "JOIN program_studi ps ON k.program_studi_id = ps.id " &
                                "LEFT JOIN jurusan j ON ps.jurusan_id = j.id " &
                                "WHERE 1=1 "
            If prodiId > 0 Then
                sql &= "AND k.program_studi_id = " & prodiId & " "
            End If
            sql &= "ORDER BY ps.nama, k.nama;"

            Dim dt = DBConnection.ExecuteQuery(sql)
            For Each r As DataRow In dt.Rows
                list.Add(New KelasDetailModel With {
                    .Id = Convert.ToInt64(r("id")),
                    .ProgramStudiId = Convert.ToInt64(r("program_studi_id")),
                    .NamaKelas = r("nama_kelas").ToString(),
                    .NamaProdi = r("nama_prodi").ToString(),
                    .NamaJurusan = r("nama_jurusan").ToString(),
                    .JumlahMahasiswa = Convert.ToInt32(r("jumlah_mahasiswa"))
                })
            Next

            If list.Count > 0 Then
                If Not String.IsNullOrWhiteSpace(keyword) Then
                    Dim kw = keyword.Trim().ToLower()
                    list = list.Where(Function(x) x.NamaKelas.ToLower().Contains(kw) OrElse
                                                  x.NamaProdi.ToLower().Contains(kw)).ToList()
                End If
                Return list
            End If
        Catch
        End Try

        Dim fallback = _kelasDummy.Where(Function(x) prodiId <= 0 OrElse x.ProgramStudiId = prodiId).ToList()
        If Not String.IsNullOrWhiteSpace(keyword) Then
            Dim kw = keyword.Trim().ToLower()
            fallback = fallback.Where(Function(x) x.NamaKelas.ToLower().Contains(kw) OrElse
                                                  x.NamaProdi.ToLower().Contains(kw)).ToList()
        End If
        Return fallback
    End Function

    ''' <summary>
    ''' Menyimpan (tambah atau edit) kelas per program studi.
    ''' </summary>
    Public Shared Function SimpanKelas(k As KelasDetailModel, isNew As Boolean) As OperationResult
        If k Is Nothing Then Return OperationResult.Fail("Data kelas tidak boleh kosong.")
        If String.IsNullOrWhiteSpace(k.NamaKelas) Then Return OperationResult.Fail("Nama kelas wajib diisi (contoh: TI-3A).")
        If k.ProgramStudiId <= 0 Then Return OperationResult.Fail("Program studi wajib dipilih.")

        ' Mode offline
        If Not DatabaseTersedia() Then
            Dim prodi = GetPilihanProdi().FirstOrDefault(Function(x) x.Key = k.ProgramStudiId)
            k.NamaProdi = If(prodi.Value, "Teknik Informatika")

            Dim namaKembar = _kelasDummy.Any(Function(x) x.ProgramStudiId = k.ProgramStudiId AndAlso
                                                         x.NamaKelas.Equals(k.NamaKelas.Trim(), StringComparison.OrdinalIgnoreCase) AndAlso
                                                         (isNew OrElse x.Id <> k.Id))
            If namaKembar Then Return OperationResult.Fail("Kelas dengan nama '" & k.NamaKelas & "' sudah ada pada program studi tersebut.")

            If isNew Then
                k.Id = If(_kelasDummy.Count > 0, _kelasDummy.Max(Function(x) x.Id), 0L) + 1
                _kelasDummy.Add(k)
            Else
                Dim exist = _kelasDummy.FirstOrDefault(Function(x) x.Id = k.Id)
                If exist IsNot Nothing Then
                    exist.ProgramStudiId = k.ProgramStudiId
                    exist.NamaProdi = k.NamaProdi
                    exist.NamaKelas = k.NamaKelas.Trim()
                End If
            End If
            Return OperationResult.Ok("Data kelas berhasil disimpan (mode offline).")
        End If

        Try
            ' Cek duplikasi nama di prodi yang sama
            Dim sqlCek As String = "SELECT COUNT(*) FROM kelas WHERE program_studi_id = @pId AND LOWER(nama) = LOWER(@nama) AND id <> @id;"
            Dim jml = Convert.ToInt32(DBConnection.ExecuteScalar(sqlCek,
                                                                New MySqlParameter("@pId", k.ProgramStudiId),
                                                                New MySqlParameter("@nama", k.NamaKelas.Trim()),
                                                                New MySqlParameter("@id", k.Id)))
            If jml > 0 Then Return OperationResult.Fail("Kelas dengan nama '" & k.NamaKelas & "' sudah terdaftar pada program studi ini.")

            If isNew Then
                DBConnection.ExecuteNonQuery("INSERT INTO kelas (program_studi_id, nama) VALUES (@pId, @nama);",
                                             New MySqlParameter("@pId", k.ProgramStudiId),
                                             New MySqlParameter("@nama", k.NamaKelas.Trim()))
            Else
                DBConnection.ExecuteNonQuery("UPDATE kelas SET program_studi_id = @pId, nama = @nama WHERE id = @id;",
                                             New MySqlParameter("@pId", k.ProgramStudiId),
                                             New MySqlParameter("@nama", k.NamaKelas.Trim()),
                                             New MySqlParameter("@id", k.Id))
            End If

            Return OperationResult.Ok("Data kelas berhasil disimpan.")
        Catch ex As Exception
            Return OperationResult.Fail(PesanErrorDb(ex, "Simpan data kelas"))
        End Try
    End Function

    ''' <summary>
    ''' Menghapus kelas. Ditolak bila kelas masih dipakai oleh mahasiswa atau jadwal pengampuan.
    ''' </summary>
    Public Shared Function HapusKelas(kelasId As Long) As OperationResult
        If kelasId <= 0 Then Return OperationResult.Fail("Kelas tidak valid.")

        ' Mode offline
        If Not DatabaseTersedia() Then
            Dim exist = _kelasDummy.FirstOrDefault(Function(x) x.Id = kelasId)
            If exist Is Nothing Then Return OperationResult.Fail("Kelas tidak ditemukan.")
            If _mhsDummy.Any(Function(m) m.KelasId = kelasId) Then
                Return OperationResult.Fail("Kelas '" & exist.NamaKelas & "' tidak dapat dihapus karena masih digunakan oleh data mahasiswa.")
            End If
            If _pengampuanDummy.Any(Function(p) p.KelasId = kelasId) Then
                Return OperationResult.Fail("Kelas '" & exist.NamaKelas & "' tidak dapat dihapus karena masih digunakan dalam pengampuan dosen.")
            End If
            _kelasDummy.Remove(exist)
            Return OperationResult.Ok("Kelas berhasil dihapus (mode offline).")
        End If

        Try
            ' Cek relasi mahasiswa
            Dim jmlMhs = Convert.ToInt32(DBConnection.ExecuteScalar("SELECT COUNT(*) FROM mahasiswa WHERE kelas_id = @id;", New MySqlParameter("@id", kelasId)))
            If jmlMhs > 0 Then Return OperationResult.Fail("Kelas tidak dapat dihapus karena masih terdaftar " & jmlMhs & " mahasiswa di dalamnya.")

            ' Cek relasi pengampuan
            Dim jmlPeng = Convert.ToInt32(DBConnection.ExecuteScalar("SELECT COUNT(*) FROM pengampuan WHERE kelas_id = @id;", New MySqlParameter("@id", kelasId)))
            If jmlPeng > 0 Then Return OperationResult.Fail("Kelas tidak dapat dihapus karena masih digunakan dalam " & jmlPeng & " data pengampuan dosen.")

            DBConnection.ExecuteNonQuery("DELETE FROM kelas WHERE id = @id;", New MySqlParameter("@id", kelasId))
            Return OperationResult.Ok("Kelas berhasil dihapus.")
        Catch ex As Exception
            Return OperationResult.Fail(PesanErrorDb(ex, "Hapus data kelas"))
        End Try
    End Function

#End Region

#Region "CRUD Master Mata Kuliah"

    ''' <summary>
    ''' Mengambil daftar master mata kuliah.
    ''' </summary>
    Public Shared Function GetDaftarMataKuliah(Optional keyword As String = "") As List(Of MataKuliahDetailModel)
        Dim list As New List(Of MataKuliahDetailModel)()

        Try
            Dim dt = DBConnection.ExecuteQuery("SELECT id, kode, nama, sks FROM mata_kuliah ORDER BY kode;")
            For Each r As DataRow In dt.Rows
                list.Add(New MataKuliahDetailModel With {
                    .Id = Convert.ToInt64(r("id")),
                    .Kode = r("kode").ToString(),
                    .Nama = r("nama").ToString(),
                    .Sks = Convert.ToInt32(r("sks"))
                })
            Next

            If list.Count > 0 Then
                If Not String.IsNullOrWhiteSpace(keyword) Then
                    Dim kw = keyword.Trim().ToLower()
                    list = list.Where(Function(x) x.Kode.ToLower().Contains(kw) OrElse
                                                  x.Nama.ToLower().Contains(kw)).ToList()
                End If
                Return list
            End If
        Catch
        End Try

        Dim fallback = New List(Of MataKuliahDetailModel)(_matkulDummy)
        If Not String.IsNullOrWhiteSpace(keyword) Then
            Dim kw = keyword.Trim().ToLower()
            fallback = fallback.Where(Function(x) x.Kode.ToLower().Contains(kw) OrElse
                                                  x.Nama.ToLower().Contains(kw)).ToList()
        End If
        Return fallback
    End Function

    ''' <summary>
    ''' Menyimpan (tambah atau edit) data mata kuliah.
    ''' </summary>
    Public Shared Function SimpanMataKuliah(mk As MataKuliahDetailModel, isNew As Boolean) As OperationResult
        If mk Is Nothing Then Return OperationResult.Fail("Data mata kuliah tidak boleh kosong.")
        If String.IsNullOrWhiteSpace(mk.Kode) Then Return OperationResult.Fail("Kode mata kuliah wajib diisi (contoh: TI301).")
        If String.IsNullOrWhiteSpace(mk.Nama) Then Return OperationResult.Fail("Nama mata kuliah wajib diisi.")
        If mk.Sks < 1 OrElse mk.Sks > 6 Then Return OperationResult.Fail("Bobot SKS harus antara 1 sampai 6.")

        ' Mode offline
        If Not DatabaseTersedia() Then
            Dim ganda = _matkulDummy.Any(Function(x) x.Kode.Equals(mk.Kode.Trim(), StringComparison.OrdinalIgnoreCase) AndAlso (isNew OrElse x.Id <> mk.Id))
            If ganda Then Return OperationResult.Fail("Kode mata kuliah '" & mk.Kode & "' sudah terdaftar.")

            If isNew Then
                mk.Id = If(_matkulDummy.Count > 0, _matkulDummy.Max(Function(x) x.Id), 0L) + 1
                _matkulDummy.Add(mk)
            Else
                Dim exist = _matkulDummy.FirstOrDefault(Function(x) x.Id = mk.Id)
                If exist IsNot Nothing Then
                    exist.Kode = mk.Kode.Trim()
                    exist.Nama = mk.Nama.Trim()
                    exist.Sks = mk.Sks
                End If
            End If
            Return OperationResult.Ok("Data mata kuliah berhasil disimpan (mode offline).")
        End If

        Try
            ' Cek kode kembar
            Dim jml = Convert.ToInt32(DBConnection.ExecuteScalar("SELECT COUNT(*) FROM mata_kuliah WHERE LOWER(kode) = LOWER(@k) AND id <> @id;",
                                                                 New MySqlParameter("@k", mk.Kode.Trim()),
                                                                 New MySqlParameter("@id", mk.Id)))
            If jml > 0 Then Return OperationResult.Fail("Kode mata kuliah '" & mk.Kode & "' sudah terdaftar.")

            If isNew Then
                DBConnection.ExecuteNonQuery("INSERT INTO mata_kuliah (kode, nama, sks) VALUES (@k, @n, @s);",
                                             New MySqlParameter("@k", mk.Kode.Trim().ToUpper()),
                                             New MySqlParameter("@n", mk.Nama.Trim()),
                                             New MySqlParameter("@s", mk.Sks))
            Else
                DBConnection.ExecuteNonQuery("UPDATE mata_kuliah SET kode = @k, nama = @n, sks = @s WHERE id = @id;",
                                             New MySqlParameter("@k", mk.Kode.Trim().ToUpper()),
                                             New MySqlParameter("@n", mk.Nama.Trim()),
                                             New MySqlParameter("@s", mk.Sks),
                                             New MySqlParameter("@id", mk.Id))
            End If
            Return OperationResult.Ok("Data mata kuliah berhasil disimpan.")
        Catch ex As Exception
            Return OperationResult.Fail(PesanErrorDb(ex, "Simpan mata kuliah"))
        End Try
    End Function

    ''' <summary>
    ''' Menghapus data mata kuliah. Ditolak bila sudah ada data pengampuan terkait.
    ''' </summary>
    Public Shared Function HapusMataKuliah(mkId As Long) As OperationResult
        If mkId <= 0 Then Return OperationResult.Fail("Mata kuliah tidak valid.")

        ' Mode offline
        If Not DatabaseTersedia() Then
            Dim exist = _matkulDummy.FirstOrDefault(Function(x) x.Id = mkId)
            If exist Is Nothing Then Return OperationResult.Fail("Mata kuliah tidak ditemukan.")
            If _pengampuanDummy.Any(Function(p) p.MataKuliahId = mkId) Then
                Return OperationResult.Fail("Mata kuliah '" & exist.Nama & "' tidak dapat dihapus karena masih memiliki data pengampuan aktif.")
            End If
            _matkulDummy.Remove(exist)
            Return OperationResult.Ok("Mata kuliah berhasil dihapus (mode offline).")
        End If

        Try
            Dim jmlPeng = Convert.ToInt32(DBConnection.ExecuteScalar("SELECT COUNT(*) FROM pengampuan WHERE mata_kuliah_id = @id;", New MySqlParameter("@id", mkId)))
            If jmlPeng > 0 Then Return OperationResult.Fail("Mata kuliah tidak dapat dihapus karena terdaftar pada " & jmlPeng & " pengampuan dosen.")

            DBConnection.ExecuteNonQuery("DELETE FROM mata_kuliah WHERE id = @id;", New MySqlParameter("@id", mkId))
            Return OperationResult.Ok("Mata kuliah berhasil dihapus.")
        Catch ex As Exception
            Return OperationResult.Fail(PesanErrorDb(ex, "Hapus mata kuliah"))
        End Try
    End Function

#End Region

#Region "CRUD Penetapan Pengampuan (Mendukung Team Teaching)"

    ''' <summary>
    ''' Mengambil daftar penetapan pengampuan dosen.
    ''' Mendeteksi tim pengajar (team teaching): bila suatu mata kuliah di kelas dan periode yang sama
    ''' diajar oleh lebih dari satu dosen, masing-masing dosen tercatat mandiri dan ditandai sebagai Team Teaching.
    ''' </summary>
    Public Shared Function GetDaftarPengampuan(Optional periodeId As Long = 0, Optional kelasId As Long = 0, Optional keyword As String = "") As List(Of PengampuanDetailModel)
        Dim list As New List(Of PengampuanDetailModel)()

        Try
            Dim sql As String = "SELECT p.id, p.periode_akademik_id, " &
                                "CONCAT(pa.tahun_ajaran, ' ', pa.semester) AS nama_periode, " &
                                "p.kelas_id, kl.nama AS nama_kelas, kl.program_studi_id, ps.nama AS nama_prodi, " &
                                "p.mata_kuliah_id, mk.kode AS kode_matkul, mk.nama AS nama_matkul, " &
                                "p.dosen_id, d.nip AS nip_dosen, d.nama AS nama_dosen " &
                                "FROM pengampuan p " &
                                "JOIN periode_akademik pa ON p.periode_akademik_id = pa.id " &
                                "JOIN kelas kl ON p.kelas_id = kl.id " &
                                "JOIN program_studi ps ON kl.program_studi_id = ps.id " &
                                "JOIN mata_kuliah mk ON p.mata_kuliah_id = mk.id " &
                                "JOIN dosen d ON p.dosen_id = d.id " &
                                "WHERE 1=1 "
            If periodeId > 0 Then
                sql &= "AND p.periode_akademik_id = " & periodeId & " "
            End If
            If kelasId > 0 Then
                sql &= "AND p.kelas_id = " & kelasId & " "
            End If
            sql &= "ORDER BY pa.id DESC, kl.nama, mk.nama, d.nama;"

            Dim dt = DBConnection.ExecuteQuery(sql)
            For Each r As DataRow In dt.Rows
                list.Add(New PengampuanDetailModel With {
                    .Id = Convert.ToInt64(r("id")),
                    .PeriodeAkademikId = Convert.ToInt64(r("periode_akademik_id")),
                    .NamaPeriode = r("nama_periode").ToString(),
                    .KelasId = Convert.ToInt64(r("kelas_id")),
                    .NamaKelas = r("nama_kelas").ToString(),
                    .ProgramStudiId = Convert.ToInt64(r("program_studi_id")),
                    .NamaProdi = r("nama_prodi").ToString(),
                    .MataKuliahId = Convert.ToInt64(r("mata_kuliah_id")),
                    .KodeMataKuliah = r("kode_matkul").ToString(),
                    .NamaMataKuliah = r("nama_matkul").ToString(),
                    .DosenId = Convert.ToInt64(r("dosen_id")),
                    .NipDosen = r("nip_dosen").ToString(),
                    .NamaDosen = r("nama_dosen").ToString()
                })
            Next

            If list.Count > 0 Then
                TandaiTeamTeaching(list)
                If Not String.IsNullOrWhiteSpace(keyword) Then
                    Dim kw = keyword.Trim().ToLower()
                    list = list.Where(Function(x) x.NamaDosen.ToLower().Contains(kw) OrElse
                                                  x.NipDosen.ToLower().Contains(kw) OrElse
                                                  x.NamaMataKuliah.ToLower().Contains(kw) OrElse
                                                  x.KodeMataKuliah.ToLower().Contains(kw) OrElse
                                                  x.NamaKelas.ToLower().Contains(kw)).ToList()
                End If
                Return list
            End If
        Catch
        End Try

        Dim fallback = _pengampuanDummy.Where(Function(x) (periodeId <= 0 OrElse x.PeriodeAkademikId = periodeId) AndAlso
                                                          (kelasId <= 0 OrElse x.KelasId = kelasId)).ToList()
        TandaiTeamTeaching(fallback)
        If Not String.IsNullOrWhiteSpace(keyword) Then
            Dim kw = keyword.Trim().ToLower()
            fallback = fallback.Where(Function(x) x.NamaDosen.ToLower().Contains(kw) OrElse
                                                  x.NipDosen.ToLower().Contains(kw) OrElse
                                                  x.NamaMataKuliah.ToLower().Contains(kw) OrElse
                                                  x.KodeMataKuliah.ToLower().Contains(kw) OrElse
                                                  x.NamaKelas.ToLower().Contains(kw)).ToList()
        End If
        Return fallback
    End Function

    ''' <summary>Menandai status Team Teaching bila satu kelas & matkul diajar >1 dosen pada periode yang sama.</summary>
    Private Shared Sub TandaiTeamTeaching(list As List(Of PengampuanDetailModel))
        Dim groups = list.GroupBy(Function(p) p.PeriodeAkademikId & "_" & p.KelasId & "_" & p.MataKuliahId)
        For Each g In groups
            Dim count As Integer = g.Count()
            Dim isTeam As Boolean = (count > 1)
            For Each item In g
                item.IsTeamTeaching = isTeam
                item.JumlahDosenTeam = count
            Next
        Next
    End Sub

    ''' <summary>
    ''' Menetapkan dosen mengajar mata kuliah tertentu di kelas tertentu pada suatu periode.
    ''' Satu kelas dapat diajar lebih dari satu dosen (team teaching), di mana tiap dosen disimpan sebagai
    ''' satu formulir evaluasi tersendiri (satu baris data di tabel pengampuan).
    ''' </summary>
    Public Shared Function SimpanPengampuan(p As PengampuanDetailModel, isNew As Boolean) As OperationResult
        If p Is Nothing Then Return OperationResult.Fail("Data pengampuan tidak boleh kosong.")
        If p.PeriodeAkademikId <= 0 Then Return OperationResult.Fail("Periode akademik wajib dipilih.")
        If p.KelasId <= 0 Then Return OperationResult.Fail("Kelas wajib dipilih.")
        If p.MataKuliahId <= 0 Then Return OperationResult.Fail("Mata kuliah wajib dipilih.")
        If p.DosenId <= 0 Then Return OperationResult.Fail("Dosen pengampu wajib dipilih.")

        ' Mode offline
        If Not DatabaseTersedia() Then
            ' Cek: dosen yang sama tidak boleh didaftarkan 2 kali pada kelas & matkul & periode yang sama
            Dim ganda = _pengampuanDummy.Any(Function(x) x.PeriodeAkademikId = p.PeriodeAkademikId AndAlso
                                                         x.KelasId = p.KelasId AndAlso
                                                         x.MataKuliahId = p.MataKuliahId AndAlso
                                                         x.DosenId = p.DosenId AndAlso
                                                         (isNew OrElse x.Id <> p.Id))
            If ganda Then
                Return OperationResult.Fail("Dosen yang dipilih sudah mengampu mata kuliah dan kelas ini pada periode yang bersangkutan.")
            End If

            ' Lengkapi data teks
            Dim per = _periodeDummy.FirstOrDefault(Function(x) x.Id = p.PeriodeAkademikId)
            Dim kl = _kelasDummy.FirstOrDefault(Function(x) x.Id = p.KelasId)
            Dim mk = _matkulDummy.FirstOrDefault(Function(x) x.Id = p.MataKuliahId)
            Dim ds = _dosenDummy.FirstOrDefault(Function(x) x.DosenId = p.DosenId)

            p.NamaPeriode = If(per IsNot Nothing, per.NamaPeriode, "2026/2027 Ganjil")
            p.NamaKelas = If(kl IsNot Nothing, kl.NamaKelas, "-")
            p.ProgramStudiId = If(kl IsNot Nothing, kl.ProgramStudiId, 1)
            p.NamaProdi = If(kl IsNot Nothing, kl.NamaProdi, "-")
            p.KodeMataKuliah = If(mk IsNot Nothing, mk.Kode, "-")
            p.NamaMataKuliah = If(mk IsNot Nothing, mk.Nama, "-")
            p.NipDosen = If(ds IsNot Nothing, ds.Nip, "-")
            p.NamaDosen = If(ds IsNot Nothing, ds.Nama, "-")

            If isNew Then
                p.Id = If(_pengampuanDummy.Count > 0, _pengampuanDummy.Max(Function(x) x.Id), 0L) + 1
                _pengampuanDummy.Add(p)
            Else
                Dim exist = _pengampuanDummy.FirstOrDefault(Function(x) x.Id = p.Id)
                If exist IsNot Nothing Then
                    exist.PeriodeAkademikId = p.PeriodeAkademikId
                    exist.NamaPeriode = p.NamaPeriode
                    exist.KelasId = p.KelasId
                    exist.NamaKelas = p.NamaKelas
                    exist.ProgramStudiId = p.ProgramStudiId
                    exist.NamaProdi = p.NamaProdi
                    exist.MataKuliahId = p.MataKuliahId
                    exist.KodeMataKuliah = p.KodeMataKuliah
                    exist.NamaMataKuliah = p.NamaMataKuliah
                    exist.DosenId = p.DosenId
                    exist.NipDosen = p.NipDosen
                    exist.NamaDosen = p.NamaDosen
                End If
            End If

            TandaiTeamTeaching(_pengampuanDummy)
            Return OperationResult.Ok("Penetapan pengampuan dosen berhasil disimpan sebagai satu formulir evaluasi mandiri (mode offline).")
        End If

        Try
            ' Cek apakah dosen yang sama sudah ditugaskan pada kelas & matkul & periode yang sama
            Dim sqlCek As String = "SELECT COUNT(*) FROM pengampuan " &
                                   "WHERE periode_akademik_id = @pId AND kelas_id = @kId AND mata_kuliah_id = @mkId AND dosen_id = @dId AND id <> @id;"
            Dim jml = Convert.ToInt32(DBConnection.ExecuteScalar(sqlCek,
                                                                New MySqlParameter("@pId", p.PeriodeAkademikId),
                                                                New MySqlParameter("@kId", p.KelasId),
                                                                New MySqlParameter("@mkId", p.MataKuliahId),
                                                                New MySqlParameter("@dId", p.DosenId),
                                                                New MySqlParameter("@id", p.Id)))
            If jml > 0 Then
                Return OperationResult.Fail("Dosen yang dipilih sudah terdaftar mengajar kelas dan mata kuliah tersebut pada periode ini.")
            End If

            If isNew Then
                DBConnection.ExecuteNonQuery("INSERT INTO pengampuan (periode_akademik_id, kelas_id, mata_kuliah_id, dosen_id) " &
                                             "VALUES (@pId, @kId, @mkId, @dId);",
                                             New MySqlParameter("@pId", p.PeriodeAkademikId),
                                             New MySqlParameter("@kId", p.KelasId),
                                             New MySqlParameter("@mkId", p.MataKuliahId),
                                             New MySqlParameter("@dId", p.DosenId))
            Else
                DBConnection.ExecuteNonQuery("UPDATE pengampuan SET periode_akademik_id = @pId, kelas_id = @kId, " &
                                             "mata_kuliah_id = @mkId, dosen_id = @dId WHERE id = @id;",
                                             New MySqlParameter("@pId", p.PeriodeAkademikId),
                                             New MySqlParameter("@kId", p.KelasId),
                                             New MySqlParameter("@mkId", p.MataKuliahId),
                                             New MySqlParameter("@dId", p.DosenId),
                                             New MySqlParameter("@id", p.Id))
            End If

            Return OperationResult.Ok("Penetapan pengampuan berhasil disimpan. Dosen bersangkutan menjadi satu formulir evaluasi tersendiri bagi mahasiswa.")
        Catch ex As Exception
            Return OperationResult.Fail(PesanErrorDb(ex, "Simpan penetapan pengampuan"))
        End Try
    End Function

    ''' <summary>
    ''' Menghapus penetapan pengampuan. Ditolak bila kuesioner mahasiswa sudah memiliki jawaban.
    ''' </summary>
    Public Shared Function HapusPengampuan(pengampuanId As Long) As OperationResult
        If pengampuanId <= 0 Then Return OperationResult.Fail("Pengampuan tidak valid.")

        ' Mode offline
        If Not DatabaseTersedia() Then
            Dim exist = _pengampuanDummy.FirstOrDefault(Function(x) x.Id = pengampuanId)
            If exist Is Nothing Then Return OperationResult.Fail("Penetapan pengampuan tidak ditemukan.")
            _pengampuanDummy.Remove(exist)
            TandaiTeamTeaching(_pengampuanDummy)
            Return OperationResult.Ok("Penetapan pengampuan berhasil dihapus (mode offline).")
        End If

        Try
            Dim jmlJawaban = Convert.ToInt32(DBConnection.ExecuteScalar("SELECT COUNT(*) FROM evaluasi WHERE pengampuan_id = @id AND status = 'selesai';",
                                                                        New MySqlParameter("@id", pengampuanId)))
            If jmlJawaban > 0 Then
                Return OperationResult.Fail("Pengampuan tidak dapat dihapus karena sudah memiliki " & jmlJawaban & " evaluasi mahasiswa yang telah diselesaikan.")
            End If

            DBConnection.ExecuteNonQuery("DELETE FROM pengampuan WHERE id = @id;", New MySqlParameter("@id", pengampuanId))
            Return OperationResult.Ok("Penetapan pengampuan berhasil dihapus.")
        Catch ex As Exception
            Return OperationResult.Fail(PesanErrorDb(ex, "Hapus pengampuan"))
        End Try
    End Function

#End Region

#Region "Data Akademik & Hasil EDOM"

    ''' <summary>
    ''' Mengambil daftar master data akademik (Jurusan, Prodi, Kelas, Mata Kuliah, Pengampuan).
    ''' </summary>
    Public Shared Function GetDataAkademik(Optional kategori As String = "semua") As List(Of DataAkademikItemModel)
        Dim list As New List(Of DataAkademikItemModel)()

        Try
            Dim dtJurusan = DBConnection.ExecuteQuery("SELECT kode, nama FROM jurusan ORDER BY kode;")
            For Each r As DataRow In dtJurusan.Rows
                list.Add(New DataAkademikItemModel With {.Kategori = "Jurusan", .Kode = r("kode").ToString(), .Nama = r("nama").ToString(), .Keterangan = "Fakultas / Jurusan Utama"})
            Next

            Dim dtProdi = DBConnection.ExecuteQuery("SELECT kode, nama, jenjang FROM program_studi ORDER BY kode;")
            For Each r As DataRow In dtProdi.Rows
                list.Add(New DataAkademikItemModel With {.Kategori = "Program Studi", .Kode = r("kode").ToString(), .Nama = r("nama").ToString(), .Keterangan = "Jenjang " & r("jenjang").ToString()})
            Next

            Dim dtKelas = DBConnection.ExecuteQuery("SELECT k.nama, ps.nama AS prodi FROM kelas k JOIN program_studi ps ON k.program_studi_id = ps.id ORDER BY k.nama;")
            For Each r As DataRow In dtKelas.Rows
                list.Add(New DataAkademikItemModel With {.Kategori = "Kelas", .Kode = r("nama").ToString(), .Nama = "Kelas " & r("nama").ToString(), .Keterangan = "Prodi " & r("prodi").ToString()})
            Next

            Dim dtMatkul = DBConnection.ExecuteQuery("SELECT kode, nama, sks FROM mata_kuliah ORDER BY kode;")
            For Each r As DataRow In dtMatkul.Rows
                list.Add(New DataAkademikItemModel With {.Kategori = "Mata Kuliah", .Kode = r("kode").ToString(), .Nama = r("nama").ToString(), .Keterangan = r("sks").ToString() & " SKS"})
            Next

            Dim dtPengampuan = DBConnection.ExecuteQuery("SELECT d.nama AS dosen, mk.nama AS matkul, mk.kode, kl.nama AS kelas " &
                                                       "FROM pengampuan p " &
                                                       "JOIN dosen d ON p.dosen_id = d.id " &
                                                       "JOIN mata_kuliah mk ON p.mata_kuliah_id = mk.id " &
                                                       "JOIN kelas kl ON p.kelas_id = kl.id;")
            For Each r As DataRow In dtPengampuan.Rows
                list.Add(New DataAkademikItemModel With {.Kategori = "Pengampuan", .Kode = r("kode").ToString(), .Nama = r("dosen").ToString() & " - " & r("matkul").ToString(), .Keterangan = "Kelas " & r("kelas").ToString()})
            Next

            If list.Count > 0 Then
                If Not String.IsNullOrEmpty(kategori) AndAlso kategori.ToLower() <> "semua" Then
                    Return list.Where(Function(x) x.Kategori.Equals(kategori, StringComparison.OrdinalIgnoreCase)).ToList()
                End If
                Return list
            End If

        Catch
        End Try

        Dim dummy = BuatAkademikDummy()
        If Not String.IsNullOrEmpty(kategori) AndAlso kategori.ToLower() <> "semua" Then
            Return dummy.Where(Function(x) x.Kategori.Equals(kategori, StringComparison.OrdinalIgnoreCase)).ToList()
        End If
        Return dummy
    End Function

    ''' <summary>
    ''' Mengambil rekapitulasi penilaian EDOM dosen.
    ''' </summary>
    Public Shared Function GetHasilEdom() As List(Of HasilEdomDosenModel)
        Dim list As New List(Of HasilEdomDosenModel)()

        Try
            Dim sql As String = "SELECT d.id AS dosen_id, d.nama AS nama_dosen, d.nip, mk.nama AS mata_kuliah, kl.nama AS kelas, " &
                                "COALESCE((SELECT COUNT(DISTINCT e.mahasiswa_id) FROM evaluasi e WHERE e.pengampuan_id = p.id AND e.status = 'selesai'), 0) AS jumlah_responden, " &
                                "COALESCE(ROUND(AVG(ej.nilai), 2), 0.0) AS skor " &
                                "FROM pengampuan p " &
                                "JOIN dosen d ON p.dosen_id = d.id " &
                                "JOIN mata_kuliah mk ON p.mata_kuliah_id = mk.id " &
                                "JOIN kelas kl ON p.kelas_id = kl.id " &
                                "LEFT JOIN evaluasi e ON e.pengampuan_id = p.id AND e.status = 'selesai' " &
                                "LEFT JOIN evaluasi_jawaban ej ON ej.evaluasi_id = e.id " &
                                "GROUP BY p.id, d.id, d.nama, d.nip, mk.nama, kl.nama " &
                                "ORDER BY skor DESC, d.nama ASC;"

            Dim dt = DBConnection.ExecuteQuery(sql)
            For Each row As DataRow In dt.Rows
                Dim item As New HasilEdomDosenModel()
                item.PengampuanId = Convert.ToInt64(row("dosen_id"))
                item.NamaDosen = row("nama_dosen").ToString()
                item.Nip = row("nip").ToString()
                item.MataKuliah = row("mata_kuliah").ToString()
                item.Kelas = row("kelas").ToString()
                item.JumlahResponden = If(row("jumlah_responden") Is DBNull.Value, 0, Convert.ToInt32(row("jumlah_responden")))
                item.SkorRataRata = If(row("skor") Is DBNull.Value, 0.0, Convert.ToDouble(row("skor")))

                If item.SkorRataRata >= 4.5 Then
                    item.Predikat = "Sangat Baik"
                ElseIf item.SkorRataRata >= 3.75 Then
                    item.Predikat = "Baik"
                ElseIf item.SkorRataRata >= 3.0 Then
                    item.Predikat = "Cukup"
                ElseIf item.SkorRataRata > 0 Then
                    item.Predikat = "Kurang"
                Else
                    item.Predikat = "Belum Ada Nilai"
                End If

                list.Add(item)
            Next

            If list.Count > 0 Then Return list
        Catch
        End Try

        Return BuatHasilEdomDummy()
    End Function

#End Region

#Region "Pembangkit Data Fallback (Dummy)"

    Private Shared Function BuatStatsDummy() As AdminDashboardStatsModel
        Return New AdminDashboardStatsModel With {
            .TotalMahasiswa = _mhsDummy.Count,
            .TotalDosen = _dosenDummy.Count,
            .TotalMataKuliah = _matkulDummy.Count,
            .TotalPengampuan = _pengampuanDummy.Count,
            .JumlahEvaluasiSelesai = 5,
            .JumlahEvaluasiDraft = 0,
            .JumlahEvaluasiBelum = Math.Max(0, (_mhsDummy.Count * _pengampuanDummy.Count) - 5),
            .PersenPartisipasi = Math.Round((5.0 * 100.0) / Math.Max(1, (_mhsDummy.Count * _pengampuanDummy.Count)), 1),
            .TahunAjaranAktif = "2026/2027",
            .SemesterAktif = "Ganjil",
            .StatusEdom = _periodeAktifDummy.StatusEdom
        }
    End Function

    Private Shared Function BuatRekapPengisianDummy() As List(Of RekapPengisianAdminModel)
        Return New List(Of RekapPengisianAdminModel) From {
            New RekapPengisianAdminModel With {.PengampuanId = 1, .NamaDosen = "Defi Triana, S.Pd., M.Kom.", .MataKuliah = "Pemrograman Visual", .KodeMataKuliah = "TIF3407", .Kelas = "TI-3A", .JumlahPeserta = 10, .JumlahResponden = 3, .PersenTerisi = 30.0},
            New RekapPengisianAdminModel With {.PengampuanId = 2, .NamaDosen = "Muhammad Fikri, S.Kom., M.Kom.", .MataKuliah = "Pemrograman Berorientasi Objek", .KodeMataKuliah = "TIF3402", .Kelas = "TI-3A", .JumlahPeserta = 10, .JumlahResponden = 1, .PersenTerisi = 10.0},
            New RekapPengisianAdminModel With {.PengampuanId = 3, .NamaDosen = "Dr. Maryono, S.Kom., M.T.", .MataKuliah = "Pemrograman Berorientasi Objek", .KodeMataKuliah = "TIF3402", .Kelas = "TI-3A", .JumlahPeserta = 10, .JumlahResponden = 1, .PersenTerisi = 10.0},
            New RekapPengisianAdminModel With {.PengampuanId = 4, .NamaDosen = "Fitri Prasetyo, S.Kom., M.Sc.", .MataKuliah = "Basis Data 2", .KodeMataKuliah = "TIF3405", .Kelas = "TI-3A", .JumlahPeserta = 10, .JumlahResponden = 0, .PersenTerisi = 0.0},
            New RekapPengisianAdminModel With {.PengampuanId = 5, .NamaDosen = "Rahmat Hidayat, S.Kom., M.T.", .MataKuliah = "Keamanan Komputer dan Pemulihan Bencana", .KodeMataKuliah = "TIF3406", .Kelas = "TI-3A", .JumlahPeserta = 10, .JumlahResponden = 0, .PersenTerisi = 0.0},
            New RekapPengisianAdminModel With {.PengampuanId = 6, .NamaDosen = "Dr. Prihatin Oktivasari, S.Si., M.Si.", .MataKuliah = "Metode Numerik", .KodeMataKuliah = "TIF3401", .Kelas = "TI-3A", .JumlahPeserta = 10, .JumlahResponden = 0, .PersenTerisi = 0.0}
        }
    End Function

    Private Shared Function BuatAkademikDummy() As List(Of DataAkademikItemModel)
        Return New List(Of DataAkademikItemModel) From {
            New DataAkademikItemModel With {.Kategori = "Jurusan", .Kode = "JTIK", .Nama = "Teknik Informatika dan Komputer", .Keterangan = "Jurusan Induk"},
            New DataAkademikItemModel With {.Kategori = "Program Studi", .Kode = "TI", .Nama = "Teknik Informatika", .Keterangan = "Jenjang D4"},
            New DataAkademikItemModel With {.Kategori = "Kelas", .Kode = "TI-3A", .Nama = "Kelas TI-3A", .Keterangan = "Angkatan 2024"},
            New DataAkademikItemModel With {.Kategori = "Kelas", .Kode = "TI-3B", .Nama = "Kelas TI-3B", .Keterangan = "Angkatan 2024"},
            New DataAkademikItemModel With {.Kategori = "Mata Kuliah", .Kode = "TIF3407", .Nama = "Pemrograman Visual", .Keterangan = "3 SKS"},
            New DataAkademikItemModel With {.Kategori = "Mata Kuliah", .Kode = "TIF3402", .Nama = "Pemrograman Berorientasi Objek", .Keterangan = "3 SKS"},
            New DataAkademikItemModel With {.Kategori = "Mata Kuliah", .Kode = "TIF3405", .Nama = "Basis Data 2", .Keterangan = "3 SKS"},
            New DataAkademikItemModel With {.Kategori = "Mata Kuliah", .Kode = "TIF3406", .Nama = "Keamanan Komputer dan Pemulihan Bencana", .Keterangan = "3 SKS"},
            New DataAkademikItemModel With {.Kategori = "Pengampuan", .Kode = "TIF3407", .Nama = "Defi Triana, S.Pd., M.Kom. - Pemrograman Visual", .Keterangan = "Kelas TI-3A"},
            New DataAkademikItemModel With {.Kategori = "Pengampuan", .Kode = "TIF3402", .Nama = "Muhammad Fikri & Dr. Maryono - PBO", .Keterangan = "Kelas TI-3A (Team Teaching)"},
            New DataAkademikItemModel With {.Kategori = "Pengampuan", .Kode = "TIF3405", .Nama = "Fitri Prasetyo, S.Kom., M.Sc. - Basis Data 2", .Keterangan = "Kelas TI-3A"}
        }
    End Function

    Private Shared Function BuatHasilEdomDummy() As List(Of HasilEdomDosenModel)
        Return New List(Of HasilEdomDosenModel) From {
            New HasilEdomDosenModel With {.PengampuanId = 1, .NamaDosen = "Dr. Maryono, S.Kom., M.T.", .Nip = "52000000000000481", .MataKuliah = "Pemrograman Berorientasi Objek", .Kelas = "TI-3A", .JumlahResponden = 1, .SkorRataRata = 4.89, .Predikat = "Sangat Baik"},
            New HasilEdomDosenModel With {.PengampuanId = 2, .NamaDosen = "Defi Triana, S.Pd., M.Kom.", .Nip = "199007252020122012", .MataKuliah = "Pemrograman Visual", .Kelas = "TI-3A", .JumlahResponden = 3, .SkorRataRata = 4.68, .Predikat = "Sangat Baik"},
            New HasilEdomDosenModel With {.PengampuanId = 3, .NamaDosen = "Muhammad Fikri, S.Kom., M.Kom.", .Nip = "199108142025061008", .MataKuliah = "Pemrograman Berorientasi Objek", .Kelas = "TI-3A", .JumlahResponden = 1, .SkorRataRata = 4.56, .Predikat = "Sangat Baik"}
        }
    End Function

#End Region

End Class
