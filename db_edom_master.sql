-- =====================================================================
--  SISTEM EVALUASI DOSEN OLEH MAHASISWA (EDOM)
--  MASTER DATABASE SCHEMA (DDL - CLEAN SCHEMA TANPA DATA DUMMY)
--  Jurusan Teknik Informatika dan Komputer (JTIK) - PNJ
-- =====================================================================
--  Petunjuk Import / Eksekusi:
--  1. Buka MySQL Client / phpMyAdmin / MySQL Workbench
--  2. Jalankan seluruh perintah di dalam file ini.
--  3. Script ini akan membuat database `db_edom` secara bersih dengan
--     seluruh tabel, relasi foreign key, view, stored procedure, dan trigger.
-- =====================================================================

DROP DATABASE IF EXISTS db_edom;
CREATE DATABASE db_edom CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE db_edom;

SET NAMES utf8mb4;
SET FOREIGN_KEY_CHECKS = 0;

-- =====================================================================
-- 1. DATA AKADEMIK DASAR (JURUSAN, PRODI, KELAS, MATA KULIAH)
-- =====================================================================

CREATE TABLE jurusan (
    id          BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
    kode        VARCHAR(20)  NOT NULL,
    nama        VARCHAR(120) NOT NULL,
    created_at  DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at  DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    UNIQUE KEY uq_jurusan_kode (kode)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE program_studi (
    id          BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
    jurusan_id  BIGINT UNSIGNED NOT NULL,
    kode        VARCHAR(20)  NOT NULL,
    nama        VARCHAR(120) NOT NULL,
    jenjang     VARCHAR(10)  NOT NULL DEFAULT 'D4',
    created_at  DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at  DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    UNIQUE KEY uq_prodi_kode (kode),
    CONSTRAINT fk_prodi_jurusan FOREIGN KEY (jurusan_id) REFERENCES jurusan (id) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE kelas (
    id                BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
    program_studi_id  BIGINT UNSIGNED NOT NULL,
    nama              VARCHAR(30) NOT NULL COMMENT 'Contoh: TI-3A',
    created_at        DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at        DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    UNIQUE KEY uq_kelas_prodi_nama (program_studi_id, nama),
    UNIQUE KEY uq_kelas_id_prodi (id, program_studi_id),
    CONSTRAINT fk_kelas_prodi FOREIGN KEY (program_studi_id) REFERENCES program_studi (id) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE mata_kuliah (
    id                BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
    program_studi_id  BIGINT UNSIGNED NULL,
    kode              VARCHAR(20)  NOT NULL,
    nama              VARCHAR(150) NOT NULL,
    sks               TINYINT UNSIGNED NOT NULL DEFAULT 3,
    created_at        DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at        DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    UNIQUE KEY uq_matkul_kode_nama (kode, nama),
    CONSTRAINT fk_matkul_prodi FOREIGN KEY (program_studi_id) REFERENCES program_studi (id) ON DELETE SET NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- =====================================================================
-- 2. AKUN & PROFIL (ADMIN, DOSEN, MAHASISWA)
-- =====================================================================

CREATE TABLE akun (
    id           BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
    username     VARCHAR(50)  NOT NULL COMMENT 'NIM / NIP / username admin',
    email        VARCHAR(150) NULL,
    password     VARCHAR(255) NOT NULL COMMENT 'BCrypt Hash',
    tipe_profil  VARCHAR(20)  NOT NULL,
    status       VARCHAR(20)  NOT NULL DEFAULT 'aktif',
    created_at   DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at   DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    UNIQUE KEY uq_akun_username (username),
    UNIQUE KEY uq_akun_email (email),
    UNIQUE KEY uq_akun_id_tipe (id, tipe_profil),
    CONSTRAINT ck_akun_tipe   CHECK (tipe_profil IN ('admin','mahasiswa','dosen')),
    CONSTRAINT ck_akun_status CHECK (status IN ('aktif','nonaktif'))
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE admin (
    id           BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
    akun_id      BIGINT UNSIGNED NOT NULL,
    tipe_profil  VARCHAR(20) NOT NULL DEFAULT 'admin',
    nip          VARCHAR(30)  NULL,
    nama         VARCHAR(120) NOT NULL,
    created_at   DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at   DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    UNIQUE KEY uq_admin_akun (akun_id),
    CONSTRAINT ck_admin_tipe CHECK (tipe_profil = 'admin'),
    CONSTRAINT fk_admin_akun FOREIGN KEY (akun_id, tipe_profil) REFERENCES akun (id, tipe_profil) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE dosen (
    id                BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
    akun_id           BIGINT UNSIGNED NOT NULL,
    tipe_profil       VARCHAR(20) NOT NULL DEFAULT 'dosen',
    nip               VARCHAR(30)  NOT NULL,
    nama              VARCHAR(120) NOT NULL,
    jurusan_id        BIGINT UNSIGNED NULL,
    program_studi_id  BIGINT UNSIGNED NULL,
    created_at        DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at        DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    UNIQUE KEY uq_dosen_akun (akun_id),
    UNIQUE KEY uq_dosen_nip (nip),
    CONSTRAINT ck_dosen_tipe CHECK (tipe_profil = 'dosen'),
    CONSTRAINT fk_dosen_akun FOREIGN KEY (akun_id, tipe_profil) REFERENCES akun (id, tipe_profil) ON DELETE CASCADE,
    CONSTRAINT fk_dosen_jurusan FOREIGN KEY (jurusan_id) REFERENCES jurusan (id) ON DELETE SET NULL,
    CONSTRAINT fk_dosen_prodi FOREIGN KEY (program_studi_id) REFERENCES program_studi (id) ON DELETE SET NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE mahasiswa (
    id                BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
    akun_id           BIGINT UNSIGNED NOT NULL,
    tipe_profil       VARCHAR(20) NOT NULL DEFAULT 'mahasiswa',
    nim               VARCHAR(25)  NOT NULL,
    nama              VARCHAR(120) NOT NULL,
    program_studi_id  BIGINT UNSIGNED NOT NULL,
    kelas_id          BIGINT UNSIGNED NULL COMMENT 'Kelas saat ini. Diperbarui setiap pergantian semester',
    angkatan          SMALLINT UNSIGNED NULL,
    status_mahasiswa  VARCHAR(20) NOT NULL DEFAULT 'aktif',
    created_at        DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at        DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    UNIQUE KEY uq_mahasiswa_akun (akun_id),
    UNIQUE KEY uq_mahasiswa_nim (nim),
    KEY idx_mahasiswa_kelas (kelas_id),
    CONSTRAINT ck_mahasiswa_tipe   CHECK (tipe_profil = 'mahasiswa'),
    CONSTRAINT ck_mahasiswa_status CHECK (status_mahasiswa IN ('aktif','cuti','lulus','nonaktif')),
    CONSTRAINT fk_mahasiswa_akun  FOREIGN KEY (akun_id, tipe_profil) REFERENCES akun (id, tipe_profil) ON DELETE CASCADE,
    CONSTRAINT fk_mahasiswa_prodi FOREIGN KEY (program_studi_id) REFERENCES program_studi (id),
    CONSTRAINT fk_mahasiswa_kelas FOREIGN KEY (kelas_id) REFERENCES kelas (id) ON DELETE SET NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- =====================================================================
-- 3. INSTRUMEN EDOM
-- =====================================================================

CREATE TABLE instrumen_edom (
    id          BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
    nama        VARCHAR(150) NOT NULL,
    tahun       SMALLINT UNSIGNED NULL,
    skala_min   TINYINT UNSIGNED NOT NULL DEFAULT 1,
    skala_maks  TINYINT UNSIGNED NOT NULL DEFAULT 5,
    status      VARCHAR(10) NOT NULL DEFAULT 'draft',
    keterangan  VARCHAR(255) NULL,
    created_at  DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    CONSTRAINT ck_instrumen_skala  CHECK (skala_maks > skala_min),
    CONSTRAINT ck_instrumen_status CHECK (status IN ('draft','aktif','arsip'))
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE skala_edom (
    instrumen_edom_id  BIGINT UNSIGNED NOT NULL,
    nilai              TINYINT UNSIGNED NOT NULL,
    label              VARCHAR(30) NOT NULL,
    PRIMARY KEY (instrumen_edom_id, nilai),
    CONSTRAINT fk_skala_instrumen FOREIGN KEY (instrumen_edom_id) REFERENCES instrumen_edom (id) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE kompetensi_edom (
    id                 BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
    instrumen_edom_id  BIGINT UNSIGNED NOT NULL,
    kode               VARCHAR(5)   NOT NULL COMMENT 'A, B, C, D',
    nama               VARCHAR(100) NOT NULL,
    urutan             TINYINT UNSIGNED NOT NULL,
    bobot              DECIMAL(5,2) NOT NULL DEFAULT 1.00 COMMENT 'Bobot relatif untuk nilai EDOM',
    PRIMARY KEY (id),
    UNIQUE KEY uq_kompetensi_kode (instrumen_edom_id, kode),
    CONSTRAINT ck_kompetensi_bobot CHECK (bobot > 0),
    CONSTRAINT fk_kompetensi_instrumen FOREIGN KEY (instrumen_edom_id) REFERENCES instrumen_edom (id) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE butir_edom (
    id                  BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
    kompetensi_edom_id  BIGINT UNSIGNED NOT NULL,
    nomor               SMALLINT UNSIGNED NOT NULL,
    pertanyaan          VARCHAR(500) NOT NULL,
    PRIMARY KEY (id),
    UNIQUE KEY uq_butir_nomor (kompetensi_edom_id, nomor),
    CONSTRAINT fk_butir_kompetensi FOREIGN KEY (kompetensi_edom_id) REFERENCES kompetensi_edom (id) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- =====================================================================
-- 4. PERIODE AKADEMIK (Hanya satu periode aktif yang diperbolehkan)
-- =====================================================================

CREATE TABLE periode_akademik (
    id                  BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
    tahun_ajaran        VARCHAR(9)  NOT NULL COMMENT 'Contoh: 2026/2027',
    semester            VARCHAR(10) NOT NULL COMMENT 'ganjil | genap',
    tanggal_mulai       DATE NOT NULL,
    tanggal_selesai     DATE NOT NULL,
    status              VARCHAR(20) NOT NULL DEFAULT 'direncanakan',
    instrumen_edom_id   BIGINT UNSIGNED NULL,
    status_edom         VARCHAR(20) NOT NULL DEFAULT 'belum_dibuka',
    tanggal_buka_edom   DATE NULL,
    tanggal_tutup_edom  DATE NULL,
    aktif_key           TINYINT GENERATED ALWAYS AS (CASE WHEN status = 'aktif' THEN 1 END) VIRTUAL,
    PRIMARY KEY (id),
    UNIQUE KEY uq_periode (tahun_ajaran, semester),
    UNIQUE KEY uq_satu_periode_aktif (aktif_key),
    KEY idx_periode_instrumen (instrumen_edom_id),
    CONSTRAINT ck_periode_semester    CHECK (semester IN ('ganjil','genap')),
    CONSTRAINT ck_periode_status      CHECK (status IN ('direncanakan','aktif','selesai','nonaktif')),
    CONSTRAINT ck_periode_status_edom CHECK (status_edom IN ('belum_dibuka','dibuka','ditutup','dipublikasi')),
    CONSTRAINT ck_periode_tanggal     CHECK (tanggal_selesai >= tanggal_mulai),
    CONSTRAINT ck_periode_tgl_edom    CHECK (tanggal_tutup_edom IS NULL OR tanggal_buka_edom IS NULL OR tanggal_tutup_edom >= tanggal_buka_edom),
    CONSTRAINT fk_periode_instrumen FOREIGN KEY (instrumen_edom_id) REFERENCES instrumen_edom (id) ON DELETE SET NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- =====================================================================
-- 5. PENGAMPUAN (Mendukung Team Teaching per Dosen)
-- =====================================================================

CREATE TABLE pengampuan (
    id                  BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
    periode_akademik_id BIGINT UNSIGNED NOT NULL,
    mata_kuliah_id      BIGINT UNSIGNED NOT NULL,
    kelas_id            BIGINT UNSIGNED NOT NULL,
    dosen_id            BIGINT UNSIGNED NOT NULL,
    created_at          DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    UNIQUE KEY uq_pengampuan (periode_akademik_id, mata_kuliah_id, kelas_id, dosen_id),
    KEY idx_pengampuan_dosen (dosen_id, periode_akademik_id),
    KEY idx_pengampuan_kelas (kelas_id, periode_akademik_id),
    CONSTRAINT fk_pengampuan_periode FOREIGN KEY (periode_akademik_id) REFERENCES periode_akademik (id) ON DELETE CASCADE,
    CONSTRAINT fk_pengampuan_matkul  FOREIGN KEY (mata_kuliah_id)      REFERENCES mata_kuliah (id) ON DELETE CASCADE,
    CONSTRAINT fk_pengampuan_kelas   FOREIGN KEY (kelas_id)            REFERENCES kelas (id) ON DELETE CASCADE,
    CONSTRAINT fk_pengampuan_dosen   FOREIGN KEY (dosen_id)            REFERENCES dosen (id) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- =====================================================================
-- 6. PENGISIAN EVALUASI MAHASISWA & JAWABAN
-- =====================================================================

CREATE TABLE evaluasi (
    id             BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
    pengampuan_id  BIGINT UNSIGNED NOT NULL,
    mahasiswa_id   BIGINT UNSIGNED NOT NULL,
    status         VARCHAR(10) NOT NULL DEFAULT 'draft',
    komentar       TEXT NULL COMMENT 'Saran/kritik bebas (opsional)',
    dikirim_pada   DATETIME NULL,
    created_at     DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at     DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    UNIQUE KEY uq_evaluasi (pengampuan_id, mahasiswa_id),
    KEY idx_evaluasi_mahasiswa (mahasiswa_id),
    CONSTRAINT ck_evaluasi_status CHECK (status IN ('draft','selesai')),
    CONSTRAINT fk_evaluasi_pengampuan FOREIGN KEY (pengampuan_id) REFERENCES pengampuan (id) ON DELETE CASCADE,
    CONSTRAINT fk_evaluasi_mahasiswa  FOREIGN KEY (mahasiswa_id)  REFERENCES mahasiswa (id) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE evaluasi_jawaban (
    evaluasi_id    BIGINT UNSIGNED NOT NULL,
    butir_edom_id  BIGINT UNSIGNED NOT NULL,
    nilai          TINYINT UNSIGNED NOT NULL,
    PRIMARY KEY (evaluasi_id, butir_edom_id),
    KEY idx_jawaban_butir (butir_edom_id),
    CONSTRAINT ck_jawaban_nilai CHECK (nilai >= 1),
    CONSTRAINT fk_jawaban_evaluasi FOREIGN KEY (evaluasi_id)   REFERENCES evaluasi (id) ON DELETE CASCADE,
    CONSTRAINT fk_jawaban_butir    FOREIGN KEY (butir_edom_id) REFERENCES butir_edom (id) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- =====================================================================
-- 7. HASIL EDOM
-- =====================================================================

CREATE TABLE hasil_edom (
    pengampuan_id     BIGINT UNSIGNED NOT NULL,
    jumlah_responden  INT UNSIGNED NOT NULL DEFAULT 0,
    nilai_rata_rata   DECIMAL(5,2) NULL,
    nilai_fuzzy       DECIMAL(5,2) NULL,
    kategori          VARCHAR(30) NULL COMMENT 'Sangat Baik / Baik / Cukup / Kurang',
    detail_fuzzy      JSON NULL COMMENT 'Derajat keanggotaan fuzzy',
    dihitung_pada     DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (pengampuan_id),
    CONSTRAINT ck_hasil_rata  CHECK (nilai_rata_rata IS NULL OR (nilai_rata_rata >= 0 AND nilai_rata_rata <= 100)),
    CONSTRAINT ck_hasil_fuzzy CHECK (nilai_fuzzy IS NULL OR (nilai_fuzzy >= 0 AND nilai_fuzzy <= 100)),
    CONSTRAINT fk_hasil_pengampuan FOREIGN KEY (pengampuan_id) REFERENCES pengampuan (id) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE hasil_edom_kompetensi (
    pengampuan_id       BIGINT UNSIGNED NOT NULL,
    kompetensi_edom_id  BIGINT UNSIGNED NOT NULL,
    skor_rata_rata      DECIMAL(5,2) NULL,
    skor_fuzzy          DECIMAL(5,2) NULL,
    PRIMARY KEY (pengampuan_id, kompetensi_edom_id),
    CONSTRAINT ck_hk_rata  CHECK (skor_rata_rata IS NULL OR (skor_rata_rata >= 0 AND skor_rata_rata <= 100)),
    CONSTRAINT ck_hk_fuzzy CHECK (skor_fuzzy IS NULL OR (skor_fuzzy >= 0 AND skor_fuzzy <= 100)),
    CONSTRAINT fk_hk_hasil      FOREIGN KEY (pengampuan_id)      REFERENCES hasil_edom (pengampuan_id) ON DELETE CASCADE,
    CONSTRAINT fk_hk_kompetensi FOREIGN KEY (kompetensi_edom_id) REFERENCES kompetensi_edom (id) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- =====================================================================
-- 8. DATABASE VIEWS
-- =====================================================================

CREATE VIEW v_skor_mentah AS
SELECT p.id AS pengampuan_id, p.periode_akademik_id, p.dosen_id, p.mata_kuliah_id, p.kelas_id,
       k.id AS kompetensi_edom_id, k.kode AS kode_kompetensi, k.nama AS kompetensi, k.bobot,
       COUNT(DISTINCT e.id)                        AS jumlah_responden,
       ROUND(AVG(j.nilai), 2)                      AS rata_skala,
       ROUND(AVG(j.nilai) * 100 / i.skala_maks, 2) AS skor_100
FROM pengampuan p
JOIN periode_akademik pa  ON pa.id = p.periode_akademik_id
JOIN instrumen_edom i     ON i.id = pa.instrumen_edom_id
JOIN kompetensi_edom k    ON k.instrumen_edom_id = i.id
JOIN butir_edom b         ON b.kompetensi_edom_id = k.id
JOIN evaluasi_jawaban j   ON j.butir_edom_id = b.id
JOIN evaluasi e           ON e.id = j.evaluasi_id AND e.pengampuan_id = p.id AND e.status = 'selesai'
GROUP BY p.id, p.periode_akademik_id, p.dosen_id, p.mata_kuliah_id, p.kelas_id,
         k.id, k.kode, k.nama, k.bobot, i.skala_maks;

CREATE VIEW v_skor_butir AS
SELECT p.id AS pengampuan_id, p.periode_akademik_id, p.dosen_id,
       k.kode AS kode_kompetensi, b.id AS butir_edom_id, b.nomor, b.pertanyaan,
       COUNT(j.nilai)         AS jumlah_jawaban,
       ROUND(AVG(j.nilai), 2) AS rata_skala
FROM pengampuan p
JOIN evaluasi e          ON e.pengampuan_id = p.id AND e.status = 'selesai'
JOIN evaluasi_jawaban j  ON j.evaluasi_id = e.id
JOIN butir_edom b        ON b.id = j.butir_edom_id
JOIN kompetensi_edom k   ON k.id = b.kompetensi_edom_id
GROUP BY p.id, p.periode_akademik_id, p.dosen_id, k.kode, b.id, b.nomor, b.pertanyaan;

CREATE VIEW v_tugas_evaluasi AS
SELECT m.id AS mahasiswa_id, m.nim,
       p.id AS pengampuan_id, pa.id AS periode_akademik_id, pa.tahun_ajaran, pa.semester,
       d.id AS dosen_id, d.nama AS nama_dosen,
       mk.kode AS kode_mata_kuliah, mk.nama AS mata_kuliah, kl.nama AS kelas,
       e.id AS evaluasi_id,
       COALESCE(e.status, 'belum') AS status_pengisian
FROM mahasiswa m
JOIN pengampuan p        ON p.kelas_id = m.kelas_id
JOIN periode_akademik pa ON pa.id = p.periode_akademik_id AND (pa.status_edom = 'dibuka' OR (pa.status = 'aktif' AND pa.status_edom IN ('dibuka', 'aktif')))
JOIN dosen d             ON d.id = p.dosen_id
JOIN mata_kuliah mk      ON mk.id = p.mata_kuliah_id
JOIN kelas kl            ON kl.id = p.kelas_id
LEFT JOIN evaluasi e     ON e.pengampuan_id = p.id AND e.mahasiswa_id = m.id
WHERE m.status_mahasiswa = 'aktif';

CREATE VIEW v_rekap_pengisian AS
SELECT x.*, ROUND(x.jumlah_responden * 100 / NULLIF(x.jumlah_peserta, 0), 1) AS persen_terisi
FROM (
    SELECT p.id AS pengampuan_id, p.periode_akademik_id, p.dosen_id, d.nip AS nip_dosen, d.nama AS nama_dosen,
           mk.kode AS kode_mata_kuliah, mk.nama AS mata_kuliah, kl.nama AS kelas,
           (SELECT COUNT(*) FROM mahasiswa m
             WHERE m.kelas_id = p.kelas_id AND m.status_mahasiswa = 'aktif') AS jumlah_peserta,
           (SELECT COUNT(*) FROM evaluasi e
             WHERE e.pengampuan_id = p.id AND e.status = 'selesai')           AS jumlah_responden
    FROM pengampuan p
    JOIN dosen d        ON d.id = p.dosen_id
    JOIN mata_kuliah mk ON mk.id = p.mata_kuliah_id
    JOIN kelas kl       ON kl.id = p.kelas_id
) x;

CREATE VIEW v_hasil_edom_dosen AS
SELECT pa.id AS periode_akademik_id, pa.tahun_ajaran, pa.semester, pa.status_edom,
       d.id AS dosen_id, d.nip, d.nama AS nama_dosen,
       p.id AS pengampuan_id, mk.kode AS kode_mata_kuliah, mk.nama AS mata_kuliah, kl.nama AS kelas,
       MAX(CASE WHEN k.kode = 'A' THEN COALESCE(hk.skor_fuzzy, hk.skor_rata_rata) END) AS kompetensi_pedagogik,
       MAX(CASE WHEN k.kode = 'B' THEN COALESCE(hk.skor_fuzzy, hk.skor_rata_rata) END) AS kompetensi_profesional,
       MAX(CASE WHEN k.kode = 'C' THEN COALESCE(hk.skor_fuzzy, hk.skor_rata_rata) END) AS kompetensi_kepribadian,
       MAX(CASE WHEN k.kode = 'D' THEN COALESCE(hk.skor_fuzzy, hk.skor_rata_rata) END) AS kompetensi_sosial,
       COALESCE(h.nilai_fuzzy, h.nilai_rata_rata) AS nilai_edom,
       h.kategori,
       h.jumlah_responden AS jumlah_mahasiswa
FROM hasil_edom h
JOIN pengampuan p        ON p.id = h.pengampuan_id
JOIN periode_akademik pa ON pa.id = p.periode_akademik_id
JOIN dosen d             ON d.id = p.dosen_id
JOIN mata_kuliah mk      ON mk.id = p.mata_kuliah_id
JOIN kelas kl            ON kl.id = p.kelas_id
LEFT JOIN hasil_edom_kompetensi hk ON hk.pengampuan_id = p.id
LEFT JOIN kompetensi_edom k        ON k.id = hk.kompetensi_edom_id
GROUP BY pa.id, pa.tahun_ajaran, pa.semester, pa.status_edom, d.id, d.nip, d.nama,
         p.id, mk.kode, mk.nama, kl.nama, h.nilai_fuzzy, h.nilai_rata_rata, h.kategori, h.jumlah_responden;

-- =====================================================================
-- 9. STORED PROCEDURES & TRIGGERS
-- =====================================================================

DELIMITER $$

CREATE PROCEDURE sp_validasi_jawaban (
    IN p_evaluasi_id BIGINT UNSIGNED,
    IN p_butir_id BIGINT UNSIGNED,
    IN p_nilai TINYINT UNSIGNED
)
BEGIN
    DECLARE v_status VARCHAR(10);
    DECLARE v_instr_periode BIGINT UNSIGNED;
    DECLARE v_instr_butir BIGINT UNSIGNED;
    DECLARE v_min TINYINT UNSIGNED DEFAULT 1;
    DECLARE v_maks TINYINT UNSIGNED DEFAULT 5;

    SELECT e.status, pa.instrumen_edom_id, COALESCE(i.skala_min, 1), COALESCE(i.skala_maks, 5)
      INTO v_status, v_instr_periode, v_min, v_maks
    FROM evaluasi e
    JOIN pengampuan p        ON p.id = e.pengampuan_id
    JOIN periode_akademik pa ON pa.id = p.periode_akademik_id
    LEFT JOIN instrumen_edom i ON i.id = pa.instrumen_edom_id
    WHERE e.id = p_evaluasi_id;

    IF v_status <> 'draft' THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Jawaban tidak dapat diubah: evaluasi sudah dikirim';
    END IF;

    SELECT k.instrumen_edom_id INTO v_instr_butir
    FROM butir_edom b JOIN kompetensi_edom k ON k.id = b.kompetensi_edom_id
    WHERE b.id = p_butir_id;

    IF v_instr_periode IS NOT NULL AND v_instr_butir <> v_instr_periode THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Butir tidak termasuk instrumen EDOM pada periode ini';
    END IF;

    IF p_nilai < v_min OR p_nilai > v_maks THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Nilai di luar skala instrumen';
    END IF;
END$$

CREATE PROCEDURE sp_hitung_rata_rata_edom (IN p_periode_id BIGINT UNSIGNED)
BEGIN
    INSERT INTO hasil_edom (pengampuan_id, jumlah_responden, nilai_rata_rata, dihitung_pada)
    SELECT s.pengampuan_id, MAX(s.jumlah_responden),
           ROUND(SUM(s.skor_100 * s.bobot) / SUM(s.bobot), 2), NOW()
    FROM v_skor_mentah s
    WHERE s.periode_akademik_id = p_periode_id
    GROUP BY s.pengampuan_id
    ON DUPLICATE KEY UPDATE jumlah_responden = VALUES(jumlah_responden),
                            nilai_rata_rata  = VALUES(nilai_rata_rata),
                            dihitung_pada    = VALUES(dihitung_pada);

    INSERT INTO hasil_edom_kompetensi (pengampuan_id, kompetensi_edom_id, skor_rata_rata)
    SELECT s.pengampuan_id, s.kompetensi_edom_id, s.skor_100
    FROM v_skor_mentah s
    WHERE s.periode_akademik_id = p_periode_id
    ON DUPLICATE KEY UPDATE skor_rata_rata = VALUES(skor_rata_rata);
END$$

CREATE TRIGGER trg_periode_bi BEFORE INSERT ON periode_akademik FOR EACH ROW
BEGIN
    IF NEW.status_edom <> 'belum_dibuka' AND NEW.instrumen_edom_id IS NULL THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Pilih instrumen EDOM sebelum membuka pengisian';
    END IF;
END$$

CREATE TRIGGER trg_periode_bu BEFORE UPDATE ON periode_akademik FOR EACH ROW
BEGIN
    IF NEW.status_edom <> 'belum_dibuka' AND NEW.instrumen_edom_id IS NULL THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Pilih instrumen EDOM sebelum membuka pengisian';
    END IF;
    IF OLD.status_edom <> 'belum_dibuka' AND NOT (NEW.instrumen_edom_id <=> OLD.instrumen_edom_id) THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Instrumen tidak dapat diganti setelah pengisian dibuka';
    END IF;
END$$

CREATE TRIGGER trg_evaluasi_bi BEFORE INSERT ON evaluasi FOR EACH ROW
BEGIN
    DECLARE v_status_edom VARCHAR(20);
    DECLARE v_kelas_pengampuan BIGINT UNSIGNED;
    DECLARE v_kelas_mahasiswa BIGINT UNSIGNED;

    SELECT pa.status_edom, p.kelas_id INTO v_status_edom, v_kelas_pengampuan
    FROM pengampuan p JOIN periode_akademik pa ON pa.id = p.periode_akademik_id
    WHERE p.id = NEW.pengampuan_id;

    SELECT kelas_id INTO v_kelas_mahasiswa FROM mahasiswa WHERE id = NEW.mahasiswa_id;

    IF v_status_edom NOT IN ('dibuka', 'aktif') THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Pengisian EDOM belum dibuka atau sudah ditutup';
    END IF;
    IF v_kelas_mahasiswa IS NULL OR v_kelas_mahasiswa <> v_kelas_pengampuan THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Mahasiswa bukan anggota kelas pada pengampuan ini';
    END IF;
    IF NEW.status <> 'draft' THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Evaluasi baru harus berstatus draft';
    END IF;
END$$

CREATE TRIGGER trg_evaluasi_bu BEFORE UPDATE ON evaluasi FOR EACH ROW
BEGIN
    DECLARE v_status_edom VARCHAR(20);
    DECLARE v_total INT;
    DECLARE v_terjawab INT;

    IF OLD.status = 'selesai' THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Evaluasi yang sudah dikirim tidak dapat diubah';
    END IF;
    IF NEW.pengampuan_id <> OLD.pengampuan_id OR NEW.mahasiswa_id <> OLD.mahasiswa_id THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Dosen/mahasiswa pada evaluasi tidak dapat diganti';
    END IF;

    SELECT pa.status_edom INTO v_status_edom
    FROM pengampuan p JOIN periode_akademik pa ON pa.id = p.periode_akademik_id
    WHERE p.id = OLD.pengampuan_id;

    IF v_status_edom NOT IN ('dibuka', 'aktif') THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Pengisian EDOM sudah ditutup';
    END IF;

    IF NEW.status = 'selesai' THEN
        SELECT COUNT(*) INTO v_total
        FROM pengampuan p
        JOIN periode_akademik pa ON pa.id = p.periode_akademik_id
        JOIN kompetensi_edom k   ON k.instrumen_edom_id = pa.instrumen_edom_id
        JOIN butir_edom b        ON b.kompetensi_edom_id = k.id
        WHERE p.id = OLD.pengampuan_id;

        SELECT COUNT(*) INTO v_terjawab FROM evaluasi_jawaban WHERE evaluasi_id = OLD.id;

        IF v_total = 0 OR v_terjawab < v_total THEN
            SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Semua butir wajib dijawab sebelum evaluasi dikirim';
        END IF;
        SET NEW.dikirim_pada = NOW();
    END IF;
END$$

CREATE TRIGGER trg_jawaban_bi BEFORE INSERT ON evaluasi_jawaban FOR EACH ROW
BEGIN
    CALL sp_validasi_jawaban(NEW.evaluasi_id, NEW.butir_edom_id, NEW.nilai);
END$$

CREATE TRIGGER trg_jawaban_bu BEFORE UPDATE ON evaluasi_jawaban FOR EACH ROW
BEGIN
    CALL sp_validasi_jawaban(NEW.evaluasi_id, NEW.butir_edom_id, NEW.nilai);
END$$

DELIMITER ;

SET FOREIGN_KEY_CHECKS = 1;

-- =====================================================================
-- SEED AKUN ADMINISTRATOR DEFAULT (WAJIB UNTUK AKSES AWAL SISTEM)
-- =====================================================================
-- Kredensial Login Administrator:
-- Username : admin
-- Password : adminEdomK4
-- =====================================================================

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

-- =====================================================================
-- AKHIR DARI FILE SKEMA MASTER
-- =====================================================================
