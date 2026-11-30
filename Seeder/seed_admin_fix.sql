-- =====================================================================
--  SISTEM EVALUASI DOSEN OLEH MAHASISWA (EDOM)
--  SEED AKUN ADMINISTRATOR FIX
--  Jurusan Teknik Informatika dan Komputer (JTIK) - PNJ
-- =====================================================================
--  Akun Login Administrator:
--  - Username : admin
--  - Password : adminEdomK4
--  - Tipe     : admin
--  - Status   : aktif
-- =====================================================================

USE db_edom;

-- 1. Insert Akun Administrator ke tabel `akun`
-- Password hash: $2a$10$8RJ80W6Ou5H.Ve.H2cE3wOn2ZEbuoJTZIp20uW8sFzGfnfjS0GPzG (BCrypt hash dari 'adminEdomK4')
INSERT INTO akun (id, username, email, password, tipe_profil, status)
VALUES (
    1,
    'admin',
    'admin@pnj.ac.id',
    '$2a$10$8RJ80W6Ou5H.Ve.H2cE3wOn2ZEbuoJTZIp20uW8sFzGfnfjS0GPzG',
    'admin',
    'aktif'
)
ON DUPLICATE KEY UPDATE
    email       = VALUES(email),
    password    = VALUES(password),
    tipe_profil = VALUES(tipe_profil),
    status      = VALUES(status);

-- 2. Insert Profil Administrator ke tabel `admin`
INSERT INTO admin (id, akun_id, tipe_profil, nip, nama)
VALUES (
    1,
    1,
    'admin',
    '198501012010121001',
    'Administrator Utama'
)
ON DUPLICATE KEY UPDATE
    tipe_profil = VALUES(tipe_profil),
    nip         = VALUES(nip),
    nama        = VALUES(nama);
