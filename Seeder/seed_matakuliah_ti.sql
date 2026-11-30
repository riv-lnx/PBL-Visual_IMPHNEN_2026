-- =====================================================================
--  SISTEM EVALUASI DOSEN OLEH MAHASISWA (EDOM)
--  SEED DATA MATA KULIAH PRODI D4 TEKNIK INFORMATIKA (TI)
--  Semester 1 s.d. Semester 8 - Jurusan TIK PNJ
-- =====================================================================

USE db_edom;

-- Pastikan jurusan TIK dan program studi TI tersedia (konsisten dengan seed_jurusan_prodi_pnj.sql)
INSERT INTO jurusan (id, kode, nama)
VALUES (1, 'TIK', 'Teknik Informatika dan Komputer')
ON DUPLICATE KEY UPDATE nama = VALUES(nama);

INSERT INTO program_studi (id, jurusan_id, kode, nama, jenjang)
VALUES (1, 1, 'TI', 'Teknik Informatika', 'D4')
ON DUPLICATE KEY UPDATE jurusan_id = VALUES(jurusan_id), nama = VALUES(nama), jenjang = VALUES(jenjang);

SET @prodi_ti_id = (SELECT id FROM program_studi WHERE kode = 'TI' LIMIT 1);

-- =====================================================================
-- DAFTAR MATA KULIAH PRODI TEKNIK INFORMATIKA (SEMESTER 1 - 8)
-- =====================================================================

INSERT INTO mata_kuliah (program_studi_id, kode, nama, sks) VALUES
-- Semester 1
(@prodi_ti_id, 'TIK1401', 'Matematika Diskrit', 3),
(@prodi_ti_id, 'TIK1402', 'Pengantar Teknologi Informasi & Komunikasi', 2),
(@prodi_ti_id, 'TIF1401', 'Algoritma & Pemrograman', 4),
(@prodi_ti_id, 'TIK1403', 'Pendidikan Agama dalam TIK', 2),
(@prodi_ti_id, 'TIK1404', 'Bahasa Inggris untuk TIK 1', 2),
(@prodi_ti_id, 'TIK1405', 'Sistem Operasi', 3),
(@prodi_ti_id, 'PNJ1400', 'Pendidikan Kewarganegaraan', 2),
(@prodi_ti_id, 'TIK1406', 'Pengantar Multimedia', 3),

-- Semester 2
(@prodi_ti_id, 'TIF2401', 'Aljabar Linier', 3),
(@prodi_ti_id, 'TIF2402', 'Struktur Data', 3),
(@prodi_ti_id, 'TIK2401', 'Bahasa Indonesia untuk TIK', 2),
(@prodi_ti_id, 'TIF2403', 'Pemrograman Web 1', 3),
(@prodi_ti_id, 'TIF2404', 'Basis Data 1', 3),
(@prodi_ti_id, 'TIK2402', 'Bahasa Inggris untuk TIK 2', 2),
(@prodi_ti_id, 'TIF2405', 'Rekayasa Perangkat Lunak', 3),
(@prodi_ti_id, 'TIF2406', 'Jaringan Komputer dan Komunikasi', 3),

-- Semester 3
(@prodi_ti_id, 'TIF3401', 'Metode Numerik', 3),
(@prodi_ti_id, 'TIF3402', 'Pemrograman Berorientasi Objek', 3),
(@prodi_ti_id, 'TIK3401', 'Bahasa Inggris untuk TIK 3', 2),
(@prodi_ti_id, 'TIF3403', 'Perancangan dan Analisa Berorientasi Objek', 3),
(@prodi_ti_id, 'TIF3404', 'Kepemimpinan dan Pengembangan Karakter dalam TIK', 2),
(@prodi_ti_id, 'TIF3405', 'Basis Data 2', 3),
(@prodi_ti_id, 'TIF3406', 'Keamanan Komputer dan Pemulihan Bencana', 3),
(@prodi_ti_id, 'TIF3407', 'Pemrograman Visual', 3),

-- Semester 4
(@prodi_ti_id, 'TIF4401', 'Grafika Komputer', 3),
(@prodi_ti_id, 'TIF4402', 'Sistem Informasi Manajemen', 3),
(@prodi_ti_id, 'TIK4401', 'Bahasa Inggris Komunikasi 1', 2),
(@prodi_ti_id, 'TIF4403', 'Analisis dan Perancangan Sistem', 3),
(@prodi_ti_id, 'TIK4402', 'Metodologi Penelitian 1', 2),
(@prodi_ti_id, 'TIF4404', 'Kecerdasan Buatan', 3),
(@prodi_ti_id, 'TIF4405', 'Pemrograman Berorientasi Objek 2', 3),
(@prodi_ti_id, 'TIF4406', 'Perancangan Antarmuka', 3),
(@prodi_ti_id, 'TIF4407', 'Data Warehouse', 3),

-- Semester 5
(@prodi_ti_id, 'TIF5401', 'Probabilitas dan Statistik', 3),
(@prodi_ti_id, 'TIF5402', 'Pembelajaran Mesin', 3),
(@prodi_ti_id, 'TIF5403', 'Pemrograman Web 2', 3),
(@prodi_ti_id, 'TIF5404', 'Perencanaan Strategis Sistem Informasi', 3),
(@prodi_ti_id, 'TIK5401', 'Bahasa Inggris Komunikasi 2', 2),
(@prodi_ti_id, 'TIF5405', 'E-Business', 3),
(@prodi_ti_id, 'TIF5406', 'Penjaminan Kualitas Perangkat Lunak', 3),
(@prodi_ti_id, 'TIF5407', 'Manajemen Proyek TIK', 3),
(@prodi_ti_id, 'TIF5408', 'Sistem Pendukung Keputusan', 3),

-- Semester 6
(@prodi_ti_id, 'TIF6401', 'Pemrograman Web 3', 3),
(@prodi_ti_id, 'TIF6402', 'Perencanaan Sumber Daya Perusahaan', 3),
(@prodi_ti_id, 'TIF6403', 'Hukum dan Etika dalam TIK', 2),
(@prodi_ti_id, 'TIF6404', 'Kewirausahaan dalam Bidang Teknologi', 2),
(@prodi_ti_id, 'TIF6405', 'Proyek Sesuai Kekhususan Bidang Teknik Informatika', 4),
(@prodi_ti_id, 'TIF6406', 'Data Mining', 3),
(@prodi_ti_id, 'TIF6407', 'Sistem Terdistribusi', 3),
(@prodi_ti_id, 'TIF6408', 'Pemrograman Bergerak', 3),
(@prodi_ti_id, 'TIF6409', 'Pengolahan Citra Digital', 3),

-- Semester 7
(@prodi_ti_id, 'TIK7401', 'Kapita Selekta 1', 2),
(@prodi_ti_id, 'TIK7402', 'Praktek Kerja Lapangan', 4),
(@prodi_ti_id, 'TIK7405', 'Seminar', 2),

-- Semester 8
(@prodi_ti_id, 'TIK8401', 'Kapita Selekta 2', 2),
(@prodi_ti_id, 'TIK8402', 'Skripsi', 6),
(@prodi_ti_id, 'TIK8403', 'Metodologi Penelitian 2', 2),
(@prodi_ti_id, 'TIK8404', 'Bahasa Inggris Komunikasi 3', 2)

ON DUPLICATE KEY UPDATE
    program_studi_id = VALUES(program_studi_id),
    sks              = VALUES(sks);
