-- =====================================================================
-- SEED DATA RESMI JURUSAN & PROGRAM STUDI POLITEKNIK NEGERI JAKARTA (PNJ)
-- Database: db_edom
-- Deskripsi: Berisi 7 Jurusan dan 44 Program Studi (D1, D3, D4) di PNJ
-- Cara Eksekusi: Jalankan di phpMyAdmin, MySQL Workbench, atau MySQL CLI
-- =====================================================================

USE db_edom;

SET NAMES utf8mb4;
SET FOREIGN_KEY_CHECKS = 0;

-- ---------------------------------------------------------------------
-- 1. SEED DATA JURUSAN (7 JURUSAN DI PNJ)
-- ---------------------------------------------------------------------
INSERT INTO jurusan (id, kode, nama) VALUES
(1, 'TIK', 'Teknik Informatika dan Komputer'),
(2, 'TS',  'Teknik Sipil'),
(3, 'TM',  'Teknik Mesin'),
(4, 'TE',  'Teknik Elektro'),
(5, 'AK',  'Akuntansi'),
(6, 'AN',  'Administrasi Niaga'),
(7, 'TGP', 'Teknik Grafika Penerbitan')
ON DUPLICATE KEY UPDATE 
    kode = VALUES(kode), 
    nama = VALUES(nama);

-- ---------------------------------------------------------------------
-- 2. SEED DATA PROGRAM STUDI (44 PRODI DI PNJ)
-- ---------------------------------------------------------------------

-- A. Teknik Informatika dan Komputer (JTIK - ID: 1)
INSERT INTO program_studi (id, jurusan_id, kode, nama, jenjang) VALUES
(1, 1, 'TI',     'Teknik Informatika',                             'D4'),
(2, 1, 'TMD',    'Teknik Multimedia Digital',                      'D4'),
(3, 1, 'TMJ',    'Teknik Multimedia dan Jaringan',                 'D4'),
(4, 1, 'RKS',    'Rekayasa Keamanan Siber',                        'D4'),
(5, 1, 'TKJ',    'Teknik Komputer dan Jaringan',                   'D1')
ON DUPLICATE KEY UPDATE 
    jurusan_id = VALUES(jurusan_id), 
    kode = VALUES(kode), 
    nama = VALUES(nama), 
    jenjang = VALUES(jenjang);

-- B. Teknik Sipil (ID: 2)
INSERT INTO program_studi (id, jurusan_id, kode, nama, jenjang) VALUES
(6, 2, 'KS-D3',   'Konstruksi Sipil',                               'D3'),
(7, 2, 'KG-D3',   'Konstruksi Gedung',                              'D3'),
(8, 2, 'TPJJ-D4', 'Teknik Perancangan Jalan dan Jembatan',          'D4'),
(9, 2, 'TKG-D4',  'Teknik Konstruksi Gedung',                       'D4')
ON DUPLICATE KEY UPDATE 
    jurusan_id = VALUES(jurusan_id), 
    kode = VALUES(kode), 
    nama = VALUES(nama), 
    jenjang = VALUES(jenjang);

-- C. Teknik Mesin (ID: 3)
INSERT INTO program_studi (id, jurusan_id, kode, nama, jenjang) VALUES
(10, 3, 'TM-D3',     'Teknik Mesin',                                                  'D3'),
(11, 3, 'TMDMK-D3',  'Teknik Mesin - Kampus Kab.Demak',                               'D3'),
(12, 3, 'TKE-D3',    'Teknik Konversi Energi',                                        'D3'),
(13, 3, 'AB-D3',     'Alat Berat',                                                    'D3'),
(14, 3, 'MNF-D4',    'Manufaktur',                                                    'D4'),
(15, 3, 'TRM-D4',    'Teknologi Rekayasa Manufaktur (d.h. Manufaktur)',               'D4'),
(16, 3, 'MNFPKL-D4', 'Manufaktur - Kampus Kota Pekalongan',                           'D4'),
(17, 3, 'TRMPKL-D4', 'Teknologi Rekayasa Manufaktur - Kampus Kota Pekalongan (d.h. Manufaktur)', 'D4'),
(18, 3, 'PTL-D4',    'Pembangkit Tenaga Listrik',                                     'D4'),
(19, 3, 'TRPE-D4',   'Teknologi Rekayasa Pembangkit Energi (d.h. Pembangkit Tenaga Listrik)', 'D4'),
(20, 3, 'TRKE-D4',   'Teknologi Rekayasa Konversi Energi',                            'D4'),
(21, 3, 'TRPAB-D4',  'Teknologi Rekayasa Pemeliharaan Alat Berat',                    'D4')
ON DUPLICATE KEY UPDATE 
    jurusan_id = VALUES(jurusan_id), 
    kode = VALUES(kode), 
    nama = VALUES(nama), 
    jenjang = VALUES(jenjang);

-- D. Teknik Elektro (ID: 4)
INSERT INTO program_studi (id, jurusan_id, kode, nama, jenjang) VALUES
(22, 4, 'ELI-D3',  'Elektronika Industri',                           'D3'),
(23, 4, 'TL-D3',   'Teknik Listrik',                                 'D3'),
(24, 4, 'TEL-D3',  'Telekomunikasi',                                 'D3'),
(25, 4, 'IKI-D4',  'Instrumentasi Kontrol Industri',                 'D4'),
(26, 4, 'TOLI-D4', 'Teknik Otomasi Listrik Industri',                'D4'),
(27, 4, 'BM-D4',   'Broadband Multimedia',                           'D4')
ON DUPLICATE KEY UPDATE 
    jurusan_id = VALUES(jurusan_id), 
    kode = VALUES(kode), 
    nama = VALUES(nama), 
    jenjang = VALUES(jenjang);

-- E. Akuntansi (ID: 5)
INSERT INTO program_studi (id, jurusan_id, kode, nama, jenjang) VALUES
(28, 5, 'AKT-D3', 'Akuntansi',                                      'D3'),
(29, 5, 'KP-D3',  'Keuangan dan Perbankan',                         'D3'),
(30, 5, 'MP-D3',  'Manajemen Pemasaran (WNBK)',                     'D3'),
(31, 5, 'AK-D4',  'Akuntansi Keuangan',                             'D4'),
(32, 5, 'KP-D4',  'Keuangan dan Perbankan',                         'D4'),
(33, 5, 'KPS-D4', 'Keuangan dan Perbankan Syariah',                 'D4'),
(34, 5, 'MK-D4',  'Manajemen Keuangan',                             'D4')
ON DUPLICATE KEY UPDATE 
    jurusan_id = VALUES(jurusan_id), 
    kode = VALUES(kode), 
    nama = VALUES(nama), 
    jenjang = VALUES(jenjang);

-- F. Administrasi Niaga (ID: 6)
INSERT INTO program_studi (id, jurusan_id, kode, nama, jenjang) VALUES
(35, 6, 'ABIS-D3',    'Administrasi Bisnis',                                                         'D3'),
(36, 6, 'ABT-D4',     'Administrasi Bisnis Terapan',                                                 'D4'),
(37, 6, 'MICE-D4',    'Usaha Jasa Konvensi, Perjalanan Insentif dan Pameran / MICE',                 'D4'),
(38, 6, 'MICEDMK-D4', 'Usaha Jasa Konvensi, Perjalanan Insentif dan Pameran / MICE - Kampus Kab. Demak', 'D4'),
(39, 6, 'BIKBP-D4',   'Bahasa Inggris untuk Komunikasi Bisnis dan Profesional',                      'D4')
ON DUPLICATE KEY UPDATE 
    jurusan_id = VALUES(jurusan_id), 
    kode = VALUES(kode), 
    nama = VALUES(nama), 
    jenjang = VALUES(jenjang);

-- G. Teknik Grafika Penerbitan (ID: 7)
INSERT INTO program_studi (id, jurusan_id, kode, nama, jenjang) VALUES
(40, 7, 'PNR-D3',   'Penerbitan',                                     'D3'),
(41, 7, 'TG-D3',    'Teknik Grafika',                                 'D3'),
(42, 7, 'DG-D4',    'Desain Grafis',                                  'D4'),
(43, 7, 'TICK-D4',  'Teknologi Industri Cetak Kemasan',               'D4'),
(44, 7, 'TRC3D-D4', 'Teknologi Rekayasa Cetak Dan Grafis 3 Dimensi',  'D4')
ON DUPLICATE KEY UPDATE 
    jurusan_id = VALUES(jurusan_id), 
    kode = VALUES(kode), 
    nama = VALUES(nama), 
    jenjang = VALUES(jenjang);

SET FOREIGN_KEY_CHECKS = 1;

-- Verifikasi hasil insert:
SELECT j.nama AS jurusan, ps.id, ps.kode, ps.nama AS prodi, ps.jenjang
FROM program_studi ps
JOIN jurusan j ON ps.jurusan_id = j.id
ORDER BY j.id, ps.id;
