-- =====================================================================
--  SISTEM EVALUASI DOSEN OLEH MAHASISWA (EDOM)
--  SEED DATA MATA KULIAH PRODI D4 TEKNIK INFORMATIKA (TI)
--  Semester 1 s.d. Semester 8 - Jurusan TIK PNJ
-- =====================================================================

USE db_edom;

-- Pastikan jurusan dan program studi TI tersedia
INSERT INTO jurusan (id, kode, nama)
VALUES (1, 'JTIK', 'Teknik Informatika dan Komputer')
ON DUPLICATE KEY UPDATE nama = VALUES(nama);

INSERT INTO program_studi (id, jurusan_id, kode, nama, jenjang)
VALUES (1, 1, 'TI', 'Teknik Informatika', 'D4')
ON DUPLICATE KEY UPDATE nama = VALUES(nama), jenjang = VALUES(jenjang);

-- =====================================================================
-- DAFTAR MATA KULIAH PRODI TEKNIK INFORMATIKA (SEMESTER 1 - 8)
-- =====================================================================

INSERT INTO mata_kuliah (kode, nama, sks) VALUES
-- Semester 1
('TIK1401', 'Matematika Diskrit', 3),
('TIK1402', 'Pengantar Teknologi Informasi & Komunikasi', 2),
('TIF1401', 'Algoritma & Pemrograman', 4),
('TIK1403', 'Pendidikan Agama dalam TIK', 2),
('TIK1404', 'Bahasa Inggris untuk TIK 1', 2),
('TIK1405', 'Sistem operasi', 3),
('PNJ1400', 'Pendidikan Kewarganegaraan', 2),
('TIK1406', 'Pengantar Multimedia', 3),

-- Semester 2
('TIF2401', 'Aljabar Linier', 3),
('TIF2402', 'Struktur Data', 3),
('TIK2401', 'Bahasa Indonesia untuk TIK', 2),
('TIF2403', 'Pemrograman Web 1', 3),
('TIF2404', 'Basis Data 1', 3),
('TIK2402', 'Bahasa Inggris untuk TIK 2', 2),
('TIF2405', 'Rekayasa Perangkat Lunak', 3),
('TIF2406', 'Jaringan Komputer dan Komunikasi', 3),

-- Semester 3
('TIF3401', 'Metode Numerik', 3),
('TIF3402', 'Pemrograman Berorientasi Objek', 3),
('TIK3401', 'Bahasa Inggris untuk TIK 3', 2),
('TIF3403', 'Perancangan dan analisa berorientasi objek', 3),
('TIF3404', 'Kepemimpinan Dan Pengembangan Karakter dalam TIK', 2),
('TIF3405', 'Basis Data 2', 3),
('TIF3406', 'Keamanan komputer dan pemulihan bencana', 3),
('TIF3407', 'Pemrograman Visual', 3),

-- Semester 4
('TIF4401', 'Grafika Komputer', 3),
('TIF4402', 'Sistem Informasi Manajemen', 3),
('TIK4401', 'Bahasa Inggris Komunikasi 1', 2),
('TIF4403', 'Analisis dan Perancangan Sistem', 3),
('TIK4402', 'Metodologi Penelitian 1', 2),
('TIF4404', 'Kecerdasan Buatan', 3),
('TIF4405', 'Pemrograman berorientasi Objek 2', 3),
('TIF4406', 'Perancangan Antarmuka', 3),
('TIF4407', 'Data Warehouse', 3),

-- Semester 5
('TIF5401', 'Probabilitas dan Statistik', 3),
('TIF5402', 'Pembelajaran Mesin', 3),
('TIF5403', 'Pemrograman web 2', 3),
('TIF5404', 'Perencanaan Strategis Sistem Informasi', 3),
('TIK5401', 'Bahasa Inggris Komunikasi 2', 2),
('TIF5405', 'E-Business', 3),
('TIF5406', 'Penjaminan Kualitas Perangkat Lunak', 3),
('TIF5407', 'Manajemen Proyek TIK', 3),
('TIF5408', 'Sistem pendukung keputusan', 3),

-- Semester 6
('TIF6401', 'Pemrograman Web 3', 3),
('TIF6402', 'Perencanaan Sumber Daya Perusahaan', 3),
('TIF6403', 'Hukum dan Etika Dalam TIK', 2),
('TIF6404', 'Kewirausahaan dalam bidang teknologi', 2),
('TIF6405', 'Proyek sesuai kekhususan bidang Teknik Informatika', 4),
('TIF6406', 'Data Mining', 3),
('TIF6407', 'Sistem Terdistribusi', 3),
('TIF6408', 'Pemrograman Bergerak', 3),
('TIF6409', 'Pengolahan Citra Digital', 3),

-- Semester 7
('TIK7401', 'Kapita Selekta I', 2),
('TIK7402', 'Praktek Kerja Lapangan', 4),
('TIK7405', 'Seminar', 2),

-- Semester 8
('TIK8401', 'Kapita Selekta 2', 2),
('TIK8402', 'Skripsi', 6),
('TIK8403', 'Metodologi Penelitian 2', 2),
('TIK8404', 'Bahasa Inggris Komunikasi 3', 2)

ON DUPLICATE KEY UPDATE
    sks = VALUES(sks);
