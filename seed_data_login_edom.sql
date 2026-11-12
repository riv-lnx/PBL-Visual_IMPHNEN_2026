-- =====================================================================
--  SISTEM EDOM - DATA AKUN LOGIN (ADMIN FIX & DUMMY DOSEN/MAHASISWA)
-- =====================================================================
--  File ini berisi:
--  1. Data Akademik Master (Jurusan, Prodi, Kelas, Mata Kuliah, Periode)
--  2. Akun Fix ADMIN:
--       Username : admin
--       Password : admin123
--  3. Akun Dummy DOSEN (Password semua: password123):
--       198501012010011001 - Dosen Contoh Satu
--       198702022011012002 - Dosen Contoh Dua
--       199003032015011003 - Dosen Contoh Tiga
--  4. Akun Dummy MAHASISWA (Password semua: password123):
--       2407411001 - Mahasiswa Contoh 1 (Kelas TI-3A)
--       2407411002 - Mahasiswa Contoh 2 (Kelas TI-3A)
--       2407411003 - Mahasiswa Contoh 3 (Kelas TI-3A)
--       2407411004 - Mahasiswa Contoh 4 (Kelas TI-3A)
--       2407411005 - Mahasiswa Contoh 5 (Kelas TI-3B)
--       2407411006 - Mahasiswa Contoh 6 (Kelas TI-3B)
-- =====================================================================

USE db_edom;

-- ---------------------------------------------------------------------
-- 1. Data Akademik Pendukung
-- ---------------------------------------------------------------------
INSERT INTO jurusan (id, kode, nama) 
VALUES (1, 'TIK', 'Teknik Informatika dan Komputer')
ON DUPLICATE KEY UPDATE kode = VALUES(kode), nama = VALUES(nama);

INSERT INTO program_studi (id, jurusan_id, kode, nama, jenjang) 
VALUES (1, 1, 'TI', 'Teknik Informatika', 'D4')
ON DUPLICATE KEY UPDATE kode = VALUES(kode), nama = VALUES(nama);

INSERT INTO kelas (id, program_studi_id, nama) 
VALUES 
    (1, 1, 'TI-3A'),
    (2, 1, 'TI-3B')
ON DUPLICATE KEY UPDATE nama = VALUES(nama);

INSERT INTO mata_kuliah (id, kode, nama, sks) 
VALUES
    (1, 'TI301', 'Algoritma dan Struktur Data', 3),
    (2, 'TI302', 'Pengolahan Citra Digital', 3),
    (3, 'TI303', 'Machine Learning', 3),
    (4, 'TI304', 'Natural Language Processing', 3)
ON DUPLICATE KEY UPDATE nama = VALUES(nama), sks = VALUES(sks);

-- ---------------------------------------------------------------------
-- 2. AKUN FIX: ADMINISTRATOR
--    Username: admin
--    Password: admin123
--    Hash BCrypt: $2a$11$r6RZQT8VR.gUyBwKoVM78er.HhrPffyIcvQA1PBjdsR/uir9lPJI.
-- ---------------------------------------------------------------------
INSERT INTO akun (id, username, email, password, tipe_profil, status)
VALUES (1, 'admin', 'admin@edom.local', '$2a$11$r6RZQT8VR.gUyBwKoVM78er.HhrPffyIcvQA1PBjdsR/uir9lPJI.', 'admin', 'aktif')
ON DUPLICATE KEY UPDATE 
    password = VALUES(password),
    tipe_profil = 'admin',
    status = 'aktif';

INSERT INTO admin (id, akun_id, tipe_profil, nip, nama)
VALUES (1, 1, 'admin', 'ADM001', 'Administrator TIK')
ON DUPLICATE KEY UPDATE 
    nip = VALUES(nip),
    nama = VALUES(nama);

-- ---------------------------------------------------------------------
-- 3. AKUN DUMMY: DOSEN
--    Username: NIP masing-masing
--    Password: password123
--    Hash BCrypt: $2b$10$x7oJpKXy99KVQSvAiQELgeMZiZfHe/.6rjUaCa4eokvhp/jIeDhYC
-- ---------------------------------------------------------------------
INSERT INTO akun (id, username, password, tipe_profil, status) VALUES
(2, '198501012010011001', '$2b$10$x7oJpKXy99KVQSvAiQELgeMZiZfHe/.6rjUaCa4eokvhp/jIeDhYC', 'dosen', 'aktif'),
(3, '198702022011012002', '$2b$10$x7oJpKXy99KVQSvAiQELgeMZiZfHe/.6rjUaCa4eokvhp/jIeDhYC', 'dosen', 'aktif'),
(4, '199003032015011003', '$2b$10$x7oJpKXy99KVQSvAiQELgeMZiZfHe/.6rjUaCa4eokvhp/jIeDhYC', 'dosen', 'aktif')
ON DUPLICATE KEY UPDATE 
    password = VALUES(password),
    tipe_profil = 'dosen',
    status = 'aktif';

INSERT INTO dosen (id, akun_id, tipe_profil, nip, nama) VALUES
(1, 2, 'dosen', '198501012010011001', 'Dosen Contoh Satu'),
(2, 3, 'dosen', '198702022011012002', 'Dosen Contoh Dua'),
(3, 4, 'dosen', '199003032015011003', 'Dosen Contoh Tiga')
ON DUPLICATE KEY UPDATE 
    nip = VALUES(nip),
    nama = VALUES(nama);

-- ---------------------------------------------------------------------
-- 4. AKUN DUMMY: MAHASISWA
--    Username: NIM masing-masing
--    Password: password123
--    Hash BCrypt: $2b$10$x7oJpKXy99KVQSvAiQELgeMZiZfHe/.6rjUaCa4eokvhp/jIeDhYC
-- ---------------------------------------------------------------------
INSERT INTO akun (id, username, password, tipe_profil, status) VALUES
(5,  '2407411001', '$2b$10$x7oJpKXy99KVQSvAiQELgeMZiZfHe/.6rjUaCa4eokvhp/jIeDhYC', 'mahasiswa', 'aktif'),
(6,  '2407411002', '$2b$10$x7oJpKXy99KVQSvAiQELgeMZiZfHe/.6rjUaCa4eokvhp/jIeDhYC', 'mahasiswa', 'aktif'),
(7,  '2407411003', '$2b$10$x7oJpKXy99KVQSvAiQELgeMZiZfHe/.6rjUaCa4eokvhp/jIeDhYC', 'mahasiswa', 'aktif'),
(8,  '2407411004', '$2b$10$x7oJpKXy99KVQSvAiQELgeMZiZfHe/.6rjUaCa4eokvhp/jIeDhYC', 'mahasiswa', 'aktif'),
(9,  '2407411005', '$2b$10$x7oJpKXy99KVQSvAiQELgeMZiZfHe/.6rjUaCa4eokvhp/jIeDhYC', 'mahasiswa', 'aktif'),
(10, '2407411006', '$2b$10$x7oJpKXy99KVQSvAiQELgeMZiZfHe/.6rjUaCa4eokvhp/jIeDhYC', 'mahasiswa', 'aktif')
ON DUPLICATE KEY UPDATE 
    password = VALUES(password),
    tipe_profil = 'mahasiswa',
    status = 'aktif';

INSERT INTO mahasiswa (id, akun_id, tipe_profil, nim, nama, program_studi_id, kelas_id, angkatan, status_mahasiswa) VALUES
(1, 5,  'mahasiswa', '2407411001', 'Mahasiswa Contoh 1', 1, 1, 2024, 'aktif'),
(2, 6,  'mahasiswa', '2407411002', 'Mahasiswa Contoh 2', 1, 1, 2024, 'aktif'),
(3, 7,  'mahasiswa', '2407411003', 'Mahasiswa Contoh 3', 1, 1, 2024, 'aktif'),
(4, 8,  'mahasiswa', '2407411004', 'Mahasiswa Contoh 4', 1, 1, 2024, 'aktif'),
(5, 9,  'mahasiswa', '2407411005', 'Mahasiswa Contoh 5', 1, 2, 2024, 'aktif'),
(6, 10, 'mahasiswa', '2407411006', 'Mahasiswa Contoh 6', 1, 2, 2024, 'aktif')
ON DUPLICATE KEY UPDATE 
    nim = VALUES(nim),
    nama = VALUES(nama),
    program_studi_id = VALUES(program_studi_id),
    kelas_id = VALUES(kelas_id),
    angkatan = VALUES(angkatan);

-- ---------------------------------------------------------------------
-- 5. Periode Akademik Aktif & Pengampuan Dosen
-- ---------------------------------------------------------------------
INSERT INTO periode_akademik (id, tahun_ajaran, semester, tanggal_mulai, tanggal_selesai, status,
                              instrumen_edom_id, tanggal_buka_edom, tanggal_tutup_edom)
VALUES (1, '2026/2027', 'ganjil', '2026-09-01', '2027-01-31', 'aktif', 1, '2026-11-01', '2026-12-20')
ON DUPLICATE KEY UPDATE 
    status = 'aktif';

INSERT INTO pengampuan (id, periode_akademik_id, mata_kuliah_id, kelas_id, dosen_id) VALUES
(1, 1, 1, 1, 1),   -- ASD  | TI-3A | Dosen 1
(2, 1, 2, 1, 2),   -- PCD  | TI-3A | Dosen 2
(3, 1, 3, 1, 3),   -- ML   | TI-3A | Dosen 3
(4, 1, 3, 1, 1),   -- ML   | TI-3A | Dosen 1 (team teaching)
(5, 1, 1, 2, 1),   -- ASD  | TI-3B | Dosen 1
(6, 1, 4, 2, 2)    -- NLP  | TI-3B | Dosen 2
ON DUPLICATE KEY UPDATE 
    periode_akademik_id = VALUES(periode_akademik_id);
