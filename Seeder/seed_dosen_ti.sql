-- =====================================================================
--  SISTEM EVALUASI DOSEN OLEH MAHASISWA (EDOM)
--  SEED DATA AKUN DOSEN PRODI D4 TEKNIK INFORMATIKA (TI)
--  Jurusan Teknik Informatika dan Komputer (TIK) - PNJ
-- =====================================================================
--  Informasi Login Default Seluruh Akun Dosen:
--  - Username : NIP masing-masing dosen
--  - Email    : {nama}@tik.pnj.ac.id
--  - Password : dosen123
--  - Tipe     : dosen
--  - Status   : aktif
--  Total Data : 46 Dosen
-- =====================================================================

USE db_edom;

START TRANSACTION;

-- Pastikan Jurusan TIK dan Program Studi TI tersedia (konsisten dengan seed_jurusan_prodi_pnj.sql)
INSERT INTO jurusan (id, kode, nama)
VALUES (1, 'TIK', 'Teknik Informatika dan Komputer')
ON DUPLICATE KEY UPDATE nama = VALUES(nama);

INSERT INTO program_studi (id, jurusan_id, kode, nama, jenjang)
VALUES (1, 1, 'TI', 'Teknik Informatika', 'D4')
ON DUPLICATE KEY UPDATE
    jurusan_id = VALUES(jurusan_id),
    nama       = VALUES(nama),
    jenjang    = VALUES(jenjang);

SET @jurusan_tik_id = (SELECT id FROM jurusan WHERE kode = 'TIK' LIMIT 1);
SET @prodi_ti_id    = (SELECT id FROM program_studi WHERE kode = 'TI' LIMIT 1);

-- BCrypt hash (cost 10) untuk password default: dosen123
SET @default_password_hash = '$2a$10$T8hiXTZyL/sLenncGdSeRugD6fBOvvSfMv5Tu9w4e1ahozokQJFr2';

-- =====================================================================
-- 1. INSERT AKUN LOGIN DOSEN KE TABEL `akun`
-- =====================================================================
INSERT INTO akun (username, email, password, tipe_profil, status) VALUES
('199007252020122012', 'ade.rahma.yuly@tik.pnj.ac.id',           @default_password_hash, 'dosen', 'aktif'),
('520000000000000596', 'afifah.muharikah@tik.pnj.ac.id',         @default_password_hash, 'dosen', 'aktif'),
('520000000000000588', 'agus.setiawan@tik.pnj.ac.id',            @default_password_hash, 'dosen', 'aktif'),
('198606072019031011', 'anggi.mardiyono@tik.pnj.ac.id',          @default_password_hash, 'dosen', 'aktif'),
('197908032003122003', 'anita.hidayati@tik.pnj.ac.id',           @default_password_hash, 'dosen', 'aktif'),
('198501292010121003', 'ariawan.andi.suhandana@tik.pnj.ac.id',   @default_password_hash, 'dosen', 'aktif'),
('520000000000000676', 'aryajaya.alamsyah@tik.pnj.ac.id',        @default_password_hash, 'dosen', 'aktif'),
('199109262019031012', 'asep.kurniawan@tik.pnj.ac.id',           @default_password_hash, 'dosen', 'aktif'),
('198410282019031005', 'asep.taufik.muharram@tik.pnj.ac.id',     @default_password_hash, 'dosen', 'aktif'),
('198709122022032005', 'ayres.pradiptyas@tik.pnj.ac.id',         @default_password_hash, 'dosen', 'aktif'),
('198910112018032002', 'ayu.rosyida.zain@tik.pnj.ac.id',         @default_password_hash, 'dosen', 'aktif'),
('198411292020121002', 'bambang.warsuta@tik.pnj.ac.id',          @default_password_hash, 'dosen', 'aktif'),
('199708172025061006', 'chairul.fikri@tik.pnj.ac.id',            @default_password_hash, 'dosen', 'aktif'),
('198112012015041001', 'defiana.arnaldy@tik.pnj.ac.id',          @default_password_hash, 'dosen', 'aktif'),
('198111162005012004', 'dewi.yanti.liliana@tik.pnj.ac.id',       @default_password_hash, 'dosen', 'aktif'),
('199403102022032016', 'dinda.kadarwati@tik.pnj.ac.id',          @default_password_hash, 'dosen', 'aktif'),
('199106202025062002', 'dwi.ermawati@tik.pnj.ac.id',             @default_password_hash, 'dosen', 'aktif'),
('198010272023212008', 'euis.oktavianti@tik.pnj.ac.id',          @default_password_hash, 'dosen', 'aktif'),
('9202017012019840513', 'fachroni.arbi.murad@tik.pnj.ac.id',     @default_password_hash, 'dosen', 'aktif'),
('198909092025061002', 'fajar.septian@tik.pnj.ac.id',            @default_password_hash, 'dosen', 'aktif'),
('198905102022032006', 'fitria.nugrahani@tik.pnj.ac.id',         @default_password_hash, 'dosen', 'aktif'),
('198410232014041001', 'hata.maulana@tik.pnj.ac.id',             @default_password_hash, 'dosen', 'aktif'),
('199408202022031009', 'iik.muhamad.malik.matin@tik.pnj.ac.id',  @default_password_hash, 'dosen', 'aktif'),
('198807122018032001', 'iklima.ermis.ismail@tik.pnj.ac.id',      @default_password_hash, 'dosen', 'aktif'),
('520000000000000302', 'indah.sari.mukarrahmah@tik.pnj.ac.id',   @default_password_hash, 'dosen', 'aktif'),
('198703132019031012', 'indra.hermawan@tik.pnj.ac.id',           @default_password_hash, 'dosen', 'aktif'),
('520000000000000228', 'irawati@tik.pnj.ac.id',                  @default_password_hash, 'dosen', 'aktif'),
('197605302008121002', 'iwan.sonjaya@tik.pnj.ac.id',             @default_password_hash, 'dosen', 'aktif'),
('199110042019032024', 'malisa.huzaifa@tik.pnj.ac.id',           @default_password_hash, 'dosen', 'aktif'),
('197509152003122003', 'maria.agustin@tik.pnj.ac.id',            @default_password_hash, 'dosen', 'aktif'),
('199209092025061007', 'mauli.denil@tik.pnj.ac.id',              @default_password_hash, 'dosen', 'aktif'),
('520000000000000594', 'melisa.gustiarna@tik.pnj.ac.id',         @default_password_hash, 'dosen', 'aktif'),
('197904282005012002', 'mera.kartika.delimayanti@tik.pnj.ac.id', @default_password_hash, 'dosen', 'aktif'),
('198701072022032004', 'mira.rosalina@tik.pnj.ac.id',            @default_password_hash, 'dosen', 'aktif'),
('520000000000000226', 'muhammad.abdul.hadi@tik.pnj.ac.id',      @default_password_hash, 'dosen', 'aktif'),
('520000000000000303', 'muhammad.yusuf.khadafi@tik.pnj.ac.id',   @default_password_hash, 'dosen', 'aktif'),
('199303022019032022', 'noorlela.marcheta@tik.pnj.ac.id',        @default_password_hash, 'dosen', 'aktif'),
('520000000000000589', 'nur.fauzi.soelaiman@tik.pnj.ac.id',      @default_password_hash, 'dosen', 'aktif'),
('197910062003122001', 'prihatin.oktivasari@tik.pnj.ac.id',      @default_password_hash, 'dosen', 'aktif'),
('199206052022032008', 'ratna.widya.iswara@tik.pnj.ac.id',       @default_password_hash, 'dosen', 'aktif'),
('198502272015042001', 'risna.sari@tik.pnj.ac.id',               @default_password_hash, 'dosen', 'aktif'),
('199201302019032018', 'rizki.elisa.nalawati@tik.pnj.ac.id',     @default_password_hash, 'dosen', 'aktif'),
('199302012022032010', 'sinantya.feranti.anindya@tik.pnj.ac.id', @default_password_hash, 'dosen', 'aktif'),
('198605222023212032', 'susana.dwi.yulianti@tik.pnj.ac.id',      @default_password_hash, 'dosen', 'aktif'),
('59152016040119890406', 'syamsi.dwi.cahya@tik.pnj.ac.id',       @default_password_hash, 'dosen', 'aktif'),
('197011061998021001', 'yoyok.sabar.waluyo@tik.pnj.ac.id',       @default_password_hash, 'dosen', 'aktif')
ON DUPLICATE KEY UPDATE
    email       = VALUES(email),
    tipe_profil = VALUES(tipe_profil),
    status      = VALUES(status);

-- =====================================================================
-- 2. INSERT PROFIL DOSEN KE TABEL `dosen` (TERHUBUNG KE `akun`, TIK, TI)
-- =====================================================================
INSERT INTO dosen (akun_id, tipe_profil, nip, nama, jurusan_id, program_studi_id)
SELECT a.id, 'dosen', src.nip, src.nama, @jurusan_tik_id, @prodi_ti_id
FROM (
    SELECT '199007252020122012' AS nip, 'Ade Rahma Yuly, S.Kom.,M.Ds.' AS nama UNION ALL
    SELECT '520000000000000596', 'Afifah Muharikah, Ph.D.' UNION ALL
    SELECT '520000000000000588', 'Drs. Agus Setiawan, M.Kom.' UNION ALL
    SELECT '198606072019031011', 'Anggi Mardiyono, S.Kom.,M.Kom.' UNION ALL
    SELECT '197908032003122003', 'Dr. Anita Hidayati, S.Kom.,M.Kom.' UNION ALL
    SELECT '198501292010121003', 'Ariawan Andi Suhandana, S.Kom.,M.T.I.' UNION ALL
    SELECT '520000000000000676', 'Aryajaya Alamsyah, S.Kom, M.Kom., MTA.' UNION ALL
    SELECT '199109262019031012', 'Asep Kurniawan, S.Pd.,M.Kom.' UNION ALL
    SELECT '198410282019031005', 'Asep Taufik Muharram, S.Kom.,M.Kom.' UNION ALL
    SELECT '198709122022032005', 'Ayres Pradiptyas, S.ST., M.M.' UNION ALL
    SELECT '198910112018032002', 'Ayu Rosyida Zain, S.ST., M.T.' UNION ALL
    SELECT '198411292020121002', 'Bambang Warsuta, M.T.I.' UNION ALL
    SELECT '199708172025061006', 'Chairul Fikri, M.T.' UNION ALL
    SELECT '198112012015041001', 'Defiana Arnaldy, S.Tp., M.Si.' UNION ALL
    SELECT '198111162005012004', 'Dr. Dewi Yanti Liliana, S.Kom.,M.Kom.' UNION ALL
    SELECT '199403102022032016', 'Dinda Kadarwati, M.Pd.' UNION ALL
    SELECT '199106202025062002', 'Dwi Ermawati, MT.' UNION ALL
    SELECT '198010272023212008', 'Euis Oktavianti, S.Si., M.T.I.' UNION ALL
    SELECT '9202017012019840513', 'Fachroni Arbi Murad, S.Kom.,M.Kom.' UNION ALL
    SELECT '198909092025061002', 'Fajar Septian, S.Pd., S.Kom., M.Kom.' UNION ALL
    SELECT '198905102022032006', 'Fitria Nugrahani, S.Pd., M.Si.' UNION ALL
    SELECT '198410232014041001', 'Hata Maulana, S.Si., M.T.I' UNION ALL
    SELECT '199408202022031009', 'IIK MUHAMAD MALIK MATIN, S.Kom.,M.T.' UNION ALL
    SELECT '198807122018032001', 'Iklima Ermis Ismail, S.Kom.,M.Kom.' UNION ALL
    SELECT '520000000000000302', 'Indah Sari Mukarrahmah, M.T.' UNION ALL
    SELECT '198703132019031012', 'Dr. Indra Hermawan, S.Kom.,M.Kom.' UNION ALL
    SELECT '520000000000000228', 'Irawati, S.T., M.T.' UNION ALL
    SELECT '197605302008121002', 'Iwan Sonjaya, S.T., M.T.' UNION ALL
    SELECT '199110042019032024', 'Malisa Huzaifa, S.Kom.,M.T.' UNION ALL
    SELECT '197509152003122003', 'Maria Agustin, S.Kom., M.Kom.' UNION ALL
    SELECT '199209092025061007', 'Dr. Mauli Denil, S.Hum., M.Hum' UNION ALL
    SELECT '520000000000000594', 'Melisa Gustiarna, M.Pd.I' UNION ALL
    SELECT '197904282005012002', 'MERA KARTIKA DELIMAYANTI, S.Si., M.T., Ph.D.' UNION ALL
    SELECT '198701072022032004', 'Mira Rosalina, S.Pd., M.T.' UNION ALL
    SELECT '520000000000000226', 'Muhammad Abdul Hadi, S.Si., M.T.I.' UNION ALL
    SELECT '520000000000000303', 'Muhammad Yusuf Khadafi, M.T.I.' UNION ALL
    SELECT '199303022019032022', 'Noorlela Marcheta, S.Kom., M.Kom.' UNION ALL
    SELECT '520000000000000589', 'Nur Fauzi Soelaiman, M.Kom.' UNION ALL
    SELECT '197910062003122001', 'Dr. Prihatin Oktivasari, S.Si., M.Si.' UNION ALL
    SELECT '199206052022032008', 'Ratna Widya Iswara, S.Pd., M.Pd.' UNION ALL
    SELECT '198502272015042001', 'Risna Sari, S.T., M.T.I.' UNION ALL
    SELECT '199201302019032018', 'Rizki Elisa Nalawati, S.T., M.T.' UNION ALL
    SELECT '199302012022032010', 'Sinantya Feranti Anindya, S.T., M.T.' UNION ALL
    SELECT '198605222023212032', 'Susana Dwi Yulianti, M.Kom.' UNION ALL
    SELECT '59152016040119890406', 'Syamsi Dwi Cahya, S.ST., M.Kom.' UNION ALL
    SELECT '197011061998021001', 'Yoyok Sabar Waluyo, S.S.,M.Hum.'
) AS src
INNER JOIN akun a ON a.username = src.nip AND a.tipe_profil = 'dosen'
ON DUPLICATE KEY UPDATE
    nama             = VALUES(nama),
    jurusan_id       = VALUES(jurusan_id),
    program_studi_id = VALUES(program_studi_id);

COMMIT;
