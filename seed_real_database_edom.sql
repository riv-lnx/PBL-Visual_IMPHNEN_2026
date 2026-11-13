-- =====================================================================
--  SISTEM EVALUASI DOSEN OLEH MAHASISWA (EDOM)
--  DATABASE SCHEMA & REAL SEED DATA
--  Jurusan Teknik Informatika dan Komputer (JTIK) - PNJ
-- =====================================================================

DROP DATABASE IF EXISTS db_edom;
CREATE DATABASE db_edom CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE db_edom;
SET NAMES utf8mb4;
SET FOREIGN_KEY_CHECKS = 0;

-- =====================================================================
-- 1. STRUKTUR TABEL DATA AKADEMIK DASAR
-- =====================================================================

CREATE TABLE jurusan (
    id    BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
    kode  VARCHAR(20)  NOT NULL,
    nama  VARCHAR(120) NOT NULL,
    PRIMARY KEY (id),
    UNIQUE KEY uq_jurusan_kode (kode)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE program_studi (
    id          BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
    jurusan_id  BIGINT UNSIGNED NOT NULL,
    kode        VARCHAR(20)  NOT NULL,
    nama        VARCHAR(120) NOT NULL,
    jenjang     VARCHAR(10)  NOT NULL DEFAULT 'D4',
    PRIMARY KEY (id),
    UNIQUE KEY uq_prodi_kode (kode),
    CONSTRAINT fk_prodi_jurusan FOREIGN KEY (jurusan_id) REFERENCES jurusan (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE kelas (
    id                BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
    program_studi_id  BIGINT UNSIGNED NOT NULL,
    nama              VARCHAR(30) NOT NULL COMMENT 'Contoh: TI-3A',
    PRIMARY KEY (id),
    UNIQUE KEY uq_kelas_prodi_nama (program_studi_id, nama),
    UNIQUE KEY uq_kelas_id_prodi (id, program_studi_id),
    CONSTRAINT fk_kelas_prodi FOREIGN KEY (program_studi_id) REFERENCES program_studi (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE mata_kuliah (
    id    BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
    kode  VARCHAR(20)  NOT NULL,
    nama  VARCHAR(150) NOT NULL,
    sks   TINYINT UNSIGNED NULL,
    PRIMARY KEY (id),
    UNIQUE KEY uq_matkul_kode_nama (kode, nama)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- =====================================================================
-- 2. AKUN & PROFIL (Admin, Dosen, Mahasiswa)
-- =====================================================================

CREATE TABLE akun (
    id           BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
    username     VARCHAR(50)  NOT NULL COMMENT 'NIM / NIP / username admin',
    email        VARCHAR(150) NULL,
    password     VARCHAR(255) NOT NULL COMMENT 'Bcrypt Hash',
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
    CONSTRAINT fk_admin_akun FOREIGN KEY (akun_id, tipe_profil) REFERENCES akun (id, tipe_profil)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE dosen (
    id           BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
    akun_id      BIGINT UNSIGNED NOT NULL,
    tipe_profil  VARCHAR(20) NOT NULL DEFAULT 'dosen',
    nip          VARCHAR(30)  NOT NULL,
    nama         VARCHAR(120) NOT NULL,
    created_at   DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at   DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    UNIQUE KEY uq_dosen_akun (akun_id),
    UNIQUE KEY uq_dosen_nip (nip),
    CONSTRAINT ck_dosen_tipe CHECK (tipe_profil = 'dosen'),
    CONSTRAINT fk_dosen_akun FOREIGN KEY (akun_id, tipe_profil) REFERENCES akun (id, tipe_profil)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE mahasiswa (
    id                BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
    akun_id           BIGINT UNSIGNED NOT NULL,
    tipe_profil       VARCHAR(20) NOT NULL DEFAULT 'mahasiswa',
    nim               VARCHAR(25)  NOT NULL,
    nama              VARCHAR(120) NOT NULL,
    program_studi_id  BIGINT UNSIGNED NOT NULL,
    kelas_id          BIGINT UNSIGNED NULL COMMENT 'Kelas saat ini. Admin memperbarui tiap pergantian semester',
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
    CONSTRAINT fk_mahasiswa_akun  FOREIGN KEY (akun_id, tipe_profil) REFERENCES akun (id, tipe_profil),
    CONSTRAINT fk_mahasiswa_prodi FOREIGN KEY (program_studi_id) REFERENCES program_studi (id),
    CONSTRAINT fk_mahasiswa_kelas FOREIGN KEY (kelas_id, program_studi_id) REFERENCES kelas (id, program_studi_id)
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
    bobot              DECIMAL(5,2) NOT NULL DEFAULT 1.00 COMMENT 'Bobot relatif untuk nilai EDOM keseluruhan',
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
    CONSTRAINT fk_periode_instrumen FOREIGN KEY (instrumen_edom_id) REFERENCES instrumen_edom (id)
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
    CONSTRAINT fk_pengampuan_periode FOREIGN KEY (periode_akademik_id) REFERENCES periode_akademik (id),
    CONSTRAINT fk_pengampuan_matkul  FOREIGN KEY (mata_kuliah_id)      REFERENCES mata_kuliah (id),
    CONSTRAINT fk_pengampuan_kelas   FOREIGN KEY (kelas_id)            REFERENCES kelas (id),
    CONSTRAINT fk_pengampuan_dosen   FOREIGN KEY (dosen_id)            REFERENCES dosen (id)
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
    CONSTRAINT fk_evaluasi_pengampuan FOREIGN KEY (pengampuan_id) REFERENCES pengampuan (id),
    CONSTRAINT fk_evaluasi_mahasiswa  FOREIGN KEY (mahasiswa_id)  REFERENCES mahasiswa (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE evaluasi_jawaban (
    evaluasi_id    BIGINT UNSIGNED NOT NULL,
    butir_edom_id  BIGINT UNSIGNED NOT NULL,
    nilai          TINYINT UNSIGNED NOT NULL,
    PRIMARY KEY (evaluasi_id, butir_edom_id),
    KEY idx_jawaban_butir (butir_edom_id),
    CONSTRAINT ck_jawaban_nilai CHECK (nilai >= 1),
    CONSTRAINT fk_jawaban_evaluasi FOREIGN KEY (evaluasi_id)   REFERENCES evaluasi (id) ON DELETE CASCADE,
    CONSTRAINT fk_jawaban_butir    FOREIGN KEY (butir_edom_id) REFERENCES butir_edom (id)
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
    CONSTRAINT ck_hasil_rata  CHECK (nilai_rata_rata IS NULL OR nilai_rata_rata BETWEEN 0 AND 100),
    CONSTRAINT ck_hasil_fuzzy CHECK (nilai_fuzzy IS NULL OR nilai_fuzzy BETWEEN 0 AND 100),
    CONSTRAINT fk_hasil_pengampuan FOREIGN KEY (pengampuan_id) REFERENCES pengampuan (id) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE hasil_edom_kompetensi (
    pengampuan_id       BIGINT UNSIGNED NOT NULL,
    kompetensi_edom_id  BIGINT UNSIGNED NOT NULL,
    skor_rata_rata      DECIMAL(5,2) NULL,
    skor_fuzzy          DECIMAL(5,2) NULL,
    PRIMARY KEY (pengampuan_id, kompetensi_edom_id),
    CONSTRAINT ck_hk_rata  CHECK (skor_rata_rata IS NULL OR skor_rata_rata BETWEEN 0 AND 100),
    CONSTRAINT ck_hk_fuzzy CHECK (skor_fuzzy IS NULL OR skor_fuzzy BETWEEN 0 AND 100),
    CONSTRAINT fk_hk_hasil      FOREIGN KEY (pengampuan_id)      REFERENCES hasil_edom (pengampuan_id) ON DELETE CASCADE,
    CONSTRAINT fk_hk_kompetensi FOREIGN KEY (kompetensi_edom_id) REFERENCES kompetensi_edom (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- =====================================================================
-- 8. VIEWS
-- =====================================================================

CREATE VIEW v_skor_mentah AS
SELECT p.id AS pengampuan_id, p.periode_akademik_id, p.dosen_id, p.mata_kuliah_id, p.kelas_id,
       k.id AS kompetensi_edom_id, k.kode AS kode_kompetensi, k.nama AS kompetensi, k.bobot,
       COUNT(DISTINCT e.id)                      AS jumlah_responden,
       ROUND(AVG(j.nilai), 2)                    AS rata_skala,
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
JOIN periode_akademik pa ON pa.id = p.periode_akademik_id AND pa.status_edom = 'dibuka'
JOIN dosen d             ON d.id = p.dosen_id
JOIN mata_kuliah mk      ON mk.id = p.mata_kuliah_id
JOIN kelas kl            ON kl.id = p.kelas_id
LEFT JOIN evaluasi e     ON e.pengampuan_id = p.id AND e.mahasiswa_id = m.id
WHERE m.status_mahasiswa = 'aktif';

CREATE VIEW v_rekap_pengisian AS
SELECT x.*, ROUND(x.jumlah_responden * 100 / NULLIF(x.jumlah_peserta, 0), 1) AS persen_terisi
FROM (
    SELECT p.id AS pengampuan_id, p.periode_akademik_id, p.dosen_id, d.nama AS nama_dosen,
           mk.nama AS mata_kuliah, kl.nama AS kelas,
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

CREATE PROCEDURE sp_validasi_jawaban (IN p_evaluasi_id BIGINT UNSIGNED, IN p_butir_id BIGINT UNSIGNED, IN p_nilai TINYINT UNSIGNED)
BEGIN
    DECLARE v_status VARCHAR(10);
    DECLARE v_instr_periode BIGINT UNSIGNED;
    DECLARE v_instr_butir BIGINT UNSIGNED;
    DECLARE v_min TINYINT UNSIGNED;
    DECLARE v_maks TINYINT UNSIGNED;

    SELECT e.status, pa.instrumen_edom_id, i.skala_min, i.skala_maks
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

    IF v_instr_periode IS NULL OR v_instr_butir <> v_instr_periode THEN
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

    IF v_status_edom <> 'dibuka' THEN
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

    IF v_status_edom <> 'dibuka' THEN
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
-- 10. REAL SEED DATA
-- =====================================================================

-- ---------------------------------------------------------------------
-- 10.1 INSTRUMEN EVALUASI EDOM STANDAR
-- ---------------------------------------------------------------------
INSERT INTO instrumen_edom (id, nama, tahun, skala_min, skala_maks, status, keterangan)
VALUES (1, 'Instrumen EDOM Standar Politeknik Negeri Jakarta', 2026, 1, 5, 'aktif', '27 butir standar 4 kompetensi dosen');

INSERT INTO skala_edom (instrumen_edom_id, nilai, label) VALUES
(1, 1, 'Sangat Kurang'),
(1, 2, 'Kurang'),
(1, 3, 'Cukup'),
(1, 4, 'Baik'),
(1, 5, 'Sangat Baik');

INSERT INTO kompetensi_edom (id, instrumen_edom_id, kode, nama, urutan, bobot) VALUES
(1, 1, 'A', 'Kompetensi Pedagogik', 1, 1.00),
(2, 1, 'B', 'Kompetensi Profesional', 2, 1.00),
(3, 1, 'C', 'Kompetensi Kepribadian', 3, 1.00),
(4, 1, 'D', 'Kompetensi Sosial', 4, 1.00);

INSERT INTO butir_edom (id, kompetensi_edom_id, nomor, pertanyaan) VALUES
(1, 1, 1, 'Kesiapan memberikan kuliah dan/atau praktek/praktikum'),
(2, 1, 2, 'Keteraturan dan ketertiban penyelenggaraan perkuliahan'),
(3, 1, 3, 'Kemampuan menghidupkan suasana kelas'),
(4, 1, 4, 'Kejelasan penyampaian materi dan jawaban terhadap pertanyaan di kelas'),
(5, 1, 5, 'Pemanfaatan media dan teknologi pembelajaran'),
(6, 1, 6, 'Keanekaragaman cara pengukuran/penilaian hasil belajar'),
(7, 1, 7, 'Pemberian umpan balik terhadap tugas/penilaian'),
(8, 1, 8, 'Kesesuaian materi ujian dan/atau tugas dengan tujuan mata kuliah'),
(9, 1, 9, 'Kesesuaian nilai yang diberikan dengan hasil belajar'),
(10, 2, 10, 'Kemampuan menjelaskan pokok bahasan/topik secara tepat sesuai Garis-garis Besar Pengajaran (GBPP) dan Satuan Acara Pengajaran (SAP)'),
(11, 2, 11, 'Kemampuan memberi contoh relevan dari konsep yang diajarkan berdasarkan Program Studi'),
(12, 2, 12, 'Kemampuan menjelaskan keterkaitan bidang/topik yang diajarkan dengan bidang/topik lain'),
(13, 2, 13, 'Kemampuan menjelaskan keterkaitan bidang/topik yang diajarkan dengan konteks kehidupan'),
(14, 2, 14, 'Penguasaan akan isu-isu mutakhir dalam bidang yang diajarkan (kemutakhiran bahan/referensi kuliah)'),
(15, 2, 15, 'Penggunaan hasil-hasil penelitian untuk meningkatkan kualitas perkuliahan'),
(16, 2, 16, 'Pelibatan mahasiswa dalam penelitian/kajian dan atau pengembangan/rekayasa/desain yang dilakukan dosen'),
(17, 2, 17, 'Kemampuan menggunakan beragam teknologi komunikasi'),
(18, 3, 18, 'Kewibawaan sebagai pribadi dosen'),
(19, 3, 19, 'Kearifan dalam mengambil keputusan'),
(20, 3, 20, 'Menjadi contoh dalam bersikap dan berperilaku'),
(21, 3, 21, 'Satu kata dan tindakan'),
(22, 3, 22, 'Kemampuan mengendalikan diri dalam berbagai situasi dan kondisi'),
(23, 3, 23, 'Adil dalam memperlakukan mahasiswa'),
(24, 4, 24, 'Kemampuan menyampaikan pendapat'),
(25, 4, 25, 'Kemampuan menerima kritik, saran, dan pendapat dari mahasiswa'),
(26, 4, 26, 'Mengenal dengan baik mahasiswa yang mengikuti kuliahnya'),
(27, 4, 27, 'Toleransi terhadap keberagaman mahasiswa');

-- ---------------------------------------------------------------------
-- 10.2 JURUSAN, PROGRAM STUDI & KELAS
-- ---------------------------------------------------------------------
INSERT INTO jurusan (id, kode, nama) VALUES
(1, 'JTIK', 'Teknik Informatika dan Komputer');

INSERT INTO program_studi (id, jurusan_id, kode, nama, jenjang) VALUES
(1, 1, 'TI', 'Teknik Informatika', 'D4'),
(2, 1, 'TMD', 'Teknik Multimedia Digital', 'D4'),
(3, 1, 'TMJ', 'Teknik Multimedia & Jaringan', 'D4');

INSERT INTO kelas (id, program_studi_id, nama) VALUES
(1, 1, 'TI-1A'),
(2, 1, 'TI-1B'),
(3, 1, 'TI-2A'),
(4, 1, 'TI-2B'),
(5, 1, 'TI-3A'),
(6, 1, 'TI-3B'),
(7, 1, 'TI-4A'),
(8, 1, 'TI-4B'),
(9, 2, 'TMD-1A'),
(10, 2, 'TMD-3A'),
(11, 3, 'TMJ-1A'),
(12, 3, 'TMJ-3A');

-- ---------------------------------------------------------------------
-- 10.3 PERIODE AKADEMIK (Hanya satu periode aktif: 2026/2027 Ganjil)
-- ---------------------------------------------------------------------
INSERT INTO periode_akademik (id, tahun_ajaran, semester, tanggal_mulai, tanggal_selesai, status, instrumen_edom_id, status_edom, tanggal_buka_edom, tanggal_tutup_edom)
VALUES
(1, '2026/2027', 'ganjil', '2026-09-01', '2027-01-31', 'aktif', 1, 'dibuka', '2026-11-01', '2026-12-31'),
(2, '2025/2026', 'genap',  '2026-02-01', '2026-07-31', 'nonaktif', 1, 'dipublikasi', '2026-05-01', '2026-06-30'),
(3, '2025/2026', 'ganjil', '2025-09-01', '2026-01-31', 'nonaktif', 1, 'dipublikasi', '2025-11-01', '2025-12-31');

-- ---------------------------------------------------------------------
-- 10.4 MATA KULIAH KURIKULUM PRODI TEKNIK INFORMATIKA (SEMESTER 1 s.d. 8)
-- ---------------------------------------------------------------------
INSERT INTO mata_kuliah (kode, nama, sks) VALUES
-- Semester 1
('TIK1401', 'Matematika Diskrit', 3),
('TIK1402', 'Pengantar Teknologi Informasi & Komunikasi', 2),
('TIF1401', 'Algoritma & Pemrograman', 3),
('TIK1403', 'Pendidikan Agama dalam TIK', 2),
('TIK1404', 'Bahasa Inggris untuk TIK 1', 2),
('TIK1405', 'Sistem Operasi', 3),
('PNJ1400', 'Pendidikan Kewarganegaraan', 2),
('TIK1406', 'Pengantar Multimedia', 2),

-- Semester 2
('TIF2401', 'Aljabar Linier', 3),
('TIF2402', 'Struktur Data', 3),
('TIK2401', 'Bahasa Indonesia untuk TIK', 2),
('TIF2403', 'Pemrograman Web 1', 3),
('TIF2404', 'Basis Data 1', 3),
('TIK2402', 'Bahasa Inggris untuk TIK 2', 2),
('TIF2403', 'Rekayasa Perangkat Lunak', 3),
('TIF2404', 'Jaringan Komputer dan Komunikasi', 3),

-- Semester 3
('TIF3401', 'Metode Numerik', 3),
('TIF3402', 'Pemrograman Berorientasi Objek', 3),
('TIK3401', 'Bahasa Inggris untuk TIK 3', 2),
('TIF3403', 'Perancangan dan Analisa Berorientasi Objek', 3),
('TIF3404', 'Kepemimpinan Dan Pengembangan Karakter dalam TIK', 2),
('TIF3405', 'Basis Data 2', 3),
('TIF3406', 'Keamanan Komputer dan Pemulihan Bencana', 3),
('TIF3407', 'Pemrograman Visual', 3),

-- Semester 4
('TIF4401', 'Grafika Komputer', 3),
('TIF4402', 'Sistem Informasi Manajemen', 3),
('TIK4401', 'Bahasa Inggris Komunikasi 1', 2),
('TIF4403', 'Analisis dan Perancangan Sistem', 3),
('TIK4402', 'Metodologi Penelitian 1', 2),
('TIF4404', 'Kecerdasan Buatan', 3),
('TIF4405', 'Pemrograman Berorientasi Objek 2', 3),
('TIF4406', 'Perancangan Antarmuka', 3),
('TIF4407', 'Data Warehouse', 3),

-- Semester 5
('TIF5401', 'Probabilitas dan Statistik', 3),
('TIF5402', 'Pembelajaran Mesin', 3),
('TIF5403', 'Pemrograman Web 2', 3),
('TIF5404', 'Perencanaan Strategis Sistem Informasi', 3),
('TIK5401', 'Bahasa Inggris Komunikasi 2', 2),
('TIF5405', 'E-Business', 3),
('TIF5406', 'Penjaminan Kualitas Perangkat Lunak', 3),
('TIF5407', 'Manajemen Proyek TIK', 3),
('TIF5408', 'Sistem Pendukung Keputusan', 3),

-- Semester 6
('TIF6401', 'Pemrograman Web 3', 3),
('TIF6402', 'Perencanaan Sumber Daya Perusahaan', 3),
('TIF6403', 'Hukum dan Etika Dalam TIK', 2),
('TIF6404', 'Kewirausahaan dalam Bidang Teknologi', 2),
('TIF6405', 'Proyek Sesuai Kekhususan Bidang Teknik Informatika', 3),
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
('TIK8404', 'Bahasa Inggris Komunikasi 3', 2);

-- ---------------------------------------------------------------------
-- 10.5 AKUN ADMIN & DOSEN & MAHASISWA
-- Password default:
-- Admin     : admin123  ($2a$11$r6RZQT8VR.gUyBwKoVM78er.HhrPffyIcvQA1PBjdsR/uir9lPJI.)
-- Dosen/Mhs : password123 ($2b$10$x7oJpKXy99KVQSvAiQELgeMZiZfHe/.6rjUaCa4eokvhp/jIeDhYC)
-- ---------------------------------------------------------------------

-- Akun Admin
INSERT INTO akun (id, username, email, password, tipe_profil, status) VALUES
(1, 'admin', 'admin.edom@pnj.ac.id', '$2a$11$r6RZQT8VR.gUyBwKoVM78er.HhrPffyIcvQA1PBjdsR/uir9lPJI.', 'admin', 'aktif');

INSERT INTO admin (id, akun_id, nip, nama) VALUES
(1, 1, '198001012005011001', 'Administrator EDOM JTIK');

-- Akun Dosen (10 Dosen Nyata dengan 10 NIP dari Gambar)
INSERT INTO akun (id, username, email, password, tipe_profil, status) VALUES
(2, '52000000000000481',  'maryono@pnj.ac.id',          '$2b$10$x7oJpKXy99KVQSvAiQELgeMZiZfHe/.6rjUaCa4eokvhp/jIeDhYC', 'dosen', 'aktif'),
(3, '199007252020122012', 'defi.triana@pnj.ac.id',      '$2b$10$x7oJpKXy99KVQSvAiQELgeMZiZfHe/.6rjUaCa4eokvhp/jIeDhYC', 'dosen', 'aktif'),
(4, '52000000000000596',  'fitri.prasetyo@pnj.ac.id',   '$2b$10$x7oJpKXy99KVQSvAiQELgeMZiZfHe/.6rjUaCa4eokvhp/jIeDhYC', 'dosen', 'aktif'),
(5, '52000000000000588',  'rahmat.hidayat@pnj.ac.id',   '$2b$10$x7oJpKXy99KVQSvAiQELgeMZiZfHe/.6rjUaCa4eokvhp/jIeDhYC', 'dosen', 'aktif'),
(6, '199108142025061008', 'muhammad.fikri@pnj.ac.id',   '$2b$10$x7oJpKXy99KVQSvAiQELgeMZiZfHe/.6rjUaCa4eokvhp/jIeDhYC', 'dosen', 'aktif'),
(7, '52000000000000301',  'nur.azizah@pnj.ac.id',       '$2b$10$x7oJpKXy99KVQSvAiQELgeMZiZfHe/.6rjUaCa4eokvhp/jIeDhYC', 'dosen', 'aktif'),
(8, '198606072019031011', 'mauldy.laya@pnj.ac.id',      '$2b$10$x7oJpKXy99KVQSvAiQELgeMZiZfHe/.6rjUaCa4eokvhp/jIeDhYC', 'dosen', 'aktif'),
(9, '197908032003122003', 'prihatin.oktivasari@pnj.ac.id','$2b$10$x7oJpKXy99KVQSvAiQELgeMZiZfHe/.6rjUaCa4eokvhp/jIeDhYC', 'dosen', 'aktif'),
(10,'52000000000000191',  'endah.triastuti@pnj.ac.id',   '$2b$10$x7oJpKXy99KVQSvAiQELgeMZiZfHe/.6rjUaCa4eokvhp/jIeDhYC', 'dosen', 'aktif'),
(11,'198501292010121003', 'asep.taufik@pnj.ac.id',       '$2b$10$x7oJpKXy99KVQSvAiQELgeMZiZfHe/.6rjUaCa4eokvhp/jIeDhYC', 'dosen', 'aktif');

INSERT INTO dosen (id, akun_id, nip, nama) VALUES
(1, 2,  '52000000000000481',  'Dr. Maryono, S.Kom., M.T.'),
(2, 3,  '199007252020122012', 'Defi Triana, S.Pd., M.Kom.'),
(3, 4,  '52000000000000596',  'Fitri Prasetyo, S.Kom., M.Sc.'),
(4, 5,  '52000000000000588',  'Rahmat Hidayat, S.Kom., M.T.'),
(5, 6,  '199108142025061008', 'Muhammad Fikri, S.Kom., M.Kom.'),
(6, 7,  '52000000000000301',  'Nur Azizah, S.Kom., M.Kom.'),
(7, 8,  '198606072019031011', 'Mauldy Laya, S.Kom., M.Kom.'),
(8, 9,  '197908032003122003', 'Dr. Prihatin Oktivasari, S.Si., M.Si.'),
(9, 10, '52000000000000191',  'Endah Triastuti, S.T., M.Kom.'),
(10,11, '198501292010121003', 'Asep Taufik Muharram, S.Kom., M.Kom.');

-- Akun Mahasiswa Nyata (Termasuk NIM 2507411010 - Rafid Ismail, TI-3A)
INSERT INTO akun (id, username, email, password, tipe_profil, status) VALUES
(12, '2507411010', 'rafid.ismail@student.pnj.ac.id',   '$2b$10$x7oJpKXy99KVQSvAiQELgeMZiZfHe/.6rjUaCa4eokvhp/jIeDhYC', 'mahasiswa', 'aktif'),
(13, '2507411011', 'ahmad.maulana@student.pnj.ac.id',  '$2b$10$x7oJpKXy99KVQSvAiQELgeMZiZfHe/.6rjUaCa4eokvhp/jIeDhYC', 'mahasiswa', 'aktif'),
(14, '2507411012', 'siti.nurhaliza@student.pnj.ac.id', '$2b$10$x7oJpKXy99KVQSvAiQELgeMZiZfHe/.6rjUaCa4eokvhp/jIeDhYC', 'mahasiswa', 'aktif'),
(15, '2507411013', 'budi.santoso@student.pnj.ac.id',   '$2b$10$x7oJpKXy99KVQSvAiQELgeMZiZfHe/.6rjUaCa4eokvhp/jIeDhYC', 'mahasiswa', 'aktif'),
(16, '2507411014', 'dimas.pratama@student.pnj.ac.id',  '$2b$10$x7oJpKXy99KVQSvAiQELgeMZiZfHe/.6rjUaCa4eokvhp/jIeDhYC', 'mahasiswa', 'aktif'),
(17, '2507411015', 'anisa.rahma@student.pnj.ac.id',    '$2b$10$x7oJpKXy99KVQSvAiQELgeMZiZfHe/.6rjUaCa4eokvhp/jIeDhYC', 'mahasiswa', 'aktif'),
(18, '2507411016', 'fajar.hidayat@student.pnj.ac.id',  '$2b$10$x7oJpKXy99KVQSvAiQELgeMZiZfHe/.6rjUaCa4eokvhp/jIeDhYC', 'mahasiswa', 'aktif'),
(19, '2507411017', 'gita.permata@student.pnj.ac.id',   '$2b$10$x7oJpKXy99KVQSvAiQELgeMZiZfHe/.6rjUaCa4eokvhp/jIeDhYC', 'mahasiswa', 'aktif'),
(20, '2507411018', 'hendra.wijaya@student.pnj.ac.id',  '$2b$10$x7oJpKXy99KVQSvAiQELgeMZiZfHe/.6rjUaCa4eokvhp/jIeDhYC', 'mahasiswa', 'aktif'),
(21, '2507411019', 'indah.lestari@student.pnj.ac.id',  '$2b$10$x7oJpKXy99KVQSvAiQELgeMZiZfHe/.6rjUaCa4eokvhp/jIeDhYC', 'mahasiswa', 'aktif'),
(22, '2507411020', 'kevin.sanjaya@student.pnj.ac.id',  '$2b$10$x7oJpKXy99KVQSvAiQELgeMZiZfHe/.6rjUaCa4eokvhp/jIeDhYC', 'mahasiswa', 'aktif'),
(23, '2507411021', 'laila.putri@student.pnj.ac.id',    '$2b$10$x7oJpKXy99KVQSvAiQELgeMZiZfHe/.6rjUaCa4eokvhp/jIeDhYC', 'mahasiswa', 'aktif'),
(24, '2507411022', 'muh.rizky@student.pnj.ac.id',      '$2b$10$x7oJpKXy99KVQSvAiQELgeMZiZfHe/.6rjUaCa4eokvhp/jIeDhYC', 'mahasiswa', 'aktif'),
(25, '2507411023', 'nadia.safitri@student.pnj.ac.id',  '$2b$10$x7oJpKXy99KVQSvAiQELgeMZiZfHe/.6rjUaCa4eokvhp/jIeDhYC', 'mahasiswa', 'aktif'),
(26, '2507411024', 'oki.setiawan@student.pnj.ac.id',   '$2b$10$x7oJpKXy99KVQSvAiQELgeMZiZfHe/.6rjUaCa4eokvhp/jIeDhYC', 'mahasiswa', 'aktif');

INSERT INTO mahasiswa (id, akun_id, nim, nama, program_studi_id, kelas_id, angkatan, status_mahasiswa) VALUES
(1,  12, '2507411010', 'Rafid Ismail',       1, 5, 2024, 'aktif'), -- TI-3A
(2,  13, '2507411011', 'Ahmad Maulana',      1, 5, 2024, 'aktif'), -- TI-3A
(3,  14, '2507411012', 'Siti Nurhaliza',     1, 5, 2024, 'aktif'), -- TI-3A
(4,  15, '2507411013', 'Budi Santoso',       1, 5, 2024, 'aktif'), -- TI-3A
(5,  16, '2507411014', 'Dimas Pratama',      1, 5, 2024, 'aktif'), -- TI-3A
(6,  17, '2507411015', 'Anisa Rahmawati',    1, 5, 2024, 'aktif'), -- TI-3A
(7,  18, '2507411016', 'Fajar Hidayat',      1, 5, 2024, 'aktif'), -- TI-3A
(8,  19, '2507411017', 'Gita Permata',       1, 5, 2024, 'aktif'), -- TI-3A
(9,  20, '2507411018', 'Hendra Wijaya',      1, 5, 2024, 'aktif'), -- TI-3A
(10, 21, '2507411019', 'Indah Lestari',      1, 5, 2024, 'aktif'), -- TI-3A
(11, 22, '2507411020', 'Kevin Sanjaya',      1, 6, 2024, 'aktif'), -- TI-3B
(12, 23, '2507411021', 'Laila Putri',        1, 6, 2024, 'aktif'), -- TI-3B
(13, 24, '2507411022', 'Muhammad Rizky',     1, 6, 2024, 'aktif'), -- TI-3B
(14, 25, '2507411023', 'Nadia Safitri',      1, 6, 2024, 'aktif'), -- TI-3B
(15, 26, '2507411024', 'Oki Setiawan',       1, 6, 2024, 'aktif'); -- TI-3B

-- ---------------------------------------------------------------------
-- 10.6 PENETAPAN PENGAMPUAN (MENDUKUNG TEAM TEACHING)
-- Contoh Semester 3 Kelas TI-3A (ID 5) & TI-3B (ID 6)
-- Mata Kuliah:
-- TIF3407 (Pemrograman Visual): Defi Triana (Dosen ID 2)
-- TIF3402 (Pemrograman Berorientasi Objek) [TEAM TEACHING]:
--   - Muhammad Fikri (Dosen ID 5)
--   - Dr. Maryono (Dosen ID 1)
-- TIF3405 (Basis Data 2): Fitri Prasetyo (Dosen ID 3)
-- TIF3406 (Keamanan Komputer & Pemulihan Bencana): Rahmat Hidayat (Dosen ID 4)
-- TIF3401 (Metode Numerik): Dr. Prihatin Oktivasari (Dosen ID 8)
-- TIF3403 (Perancangan dan Analisa Berorientasi Objek): Mauldy Laya (Dosen ID 7)
-- TIK3401 (Bahasa Inggris untuk TIK 3): Nur Azizah (Dosen ID 6)
-- TIF3404 (Kepemimpinan Dan Karakter): Endah Triastuti (Dosen ID 9)
-- ---------------------------------------------------------------------

-- Mengambil ID mata kuliah berdasarkan kode
INSERT INTO pengampuan (id, periode_akademik_id, mata_kuliah_id, kelas_id, dosen_id)
SELECT 1, 1, m.id, 5, 2 FROM mata_kuliah m WHERE m.kode = 'TIF3407' LIMIT 1;

-- Team Teaching PBO di TI-3A (Dosen Muhammad Fikri & Dr. Maryono)
INSERT INTO pengampuan (id, periode_akademik_id, mata_kuliah_id, kelas_id, dosen_id)
SELECT 2, 1, m.id, 5, 5 FROM mata_kuliah m WHERE m.kode = 'TIF3402' LIMIT 1;
INSERT INTO pengampuan (id, periode_akademik_id, mata_kuliah_id, kelas_id, dosen_id)
SELECT 3, 1, m.id, 5, 1 FROM mata_kuliah m WHERE m.kode = 'TIF3402' LIMIT 1;

-- Basis Data 2 di TI-3A
INSERT INTO pengampuan (id, periode_akademik_id, mata_kuliah_id, kelas_id, dosen_id)
SELECT 4, 1, m.id, 5, 3 FROM mata_kuliah m WHERE m.kode = 'TIF3405' LIMIT 1;

-- Keamanan Komputer di TI-3A
INSERT INTO pengampuan (id, periode_akademik_id, mata_kuliah_id, kelas_id, dosen_id)
SELECT 5, 1, m.id, 5, 4 FROM mata_kuliah m WHERE m.kode = 'TIF3406' LIMIT 1;

-- Metode Numerik di TI-3A
INSERT INTO pengampuan (id, periode_akademik_id, mata_kuliah_id, kelas_id, dosen_id)
SELECT 6, 1, m.id, 5, 8 FROM mata_kuliah m WHERE m.kode = 'TIF3401' LIMIT 1;

-- PABO di TI-3A
INSERT INTO pengampuan (id, periode_akademik_id, mata_kuliah_id, kelas_id, dosen_id)
SELECT 7, 1, m.id, 5, 7 FROM mata_kuliah m WHERE m.kode = 'TIF3403' LIMIT 1;

-- Bahasa Inggris TIK 3 di TI-3A
INSERT INTO pengampuan (id, periode_akademik_id, mata_kuliah_id, kelas_id, dosen_id)
SELECT 8, 1, m.id, 5, 6 FROM mata_kuliah m WHERE m.kode = 'TIK3401' LIMIT 1;

-- Kepemimpinan & Karakter di TI-3A
INSERT INTO pengampuan (id, periode_akademik_id, mata_kuliah_id, kelas_id, dosen_id)
SELECT 9, 1, m.id, 5, 9 FROM mata_kuliah m WHERE m.kode = 'TIF3404' LIMIT 1;

-- Pengampuan di TI-3B (ID 6)
INSERT INTO pengampuan (id, periode_akademik_id, mata_kuliah_id, kelas_id, dosen_id)
SELECT 10, 1, m.id, 6, 2 FROM mata_kuliah m WHERE m.kode = 'TIF3407' LIMIT 1;

-- Team Teaching PBO di TI-3B (Muhammad Fikri & Asep Taufik)
INSERT INTO pengampuan (id, periode_akademik_id, mata_kuliah_id, kelas_id, dosen_id)
SELECT 11, 1, m.id, 6, 5 FROM mata_kuliah m WHERE m.kode = 'TIF3402' LIMIT 1;
INSERT INTO pengampuan (id, periode_akademik_id, mata_kuliah_id, kelas_id, dosen_id)
SELECT 12, 1, m.id, 6, 10 FROM mata_kuliah m WHERE m.kode = 'TIF3402' LIMIT 1;

INSERT INTO pengampuan (id, periode_akademik_id, mata_kuliah_id, kelas_id, dosen_id)
SELECT 13, 1, m.id, 6, 3 FROM mata_kuliah m WHERE m.kode = 'TIF3405' LIMIT 1;

-- ---------------------------------------------------------------------
-- 10.7 DATA SAMPEL PENGISIAN EVALUASI EDOM (Mahasiswa TI-3A Mengisi)
-- Alur sistem: Buat draft -> Masukkan jawaban 27 butir -> Update status 'selesai'
-- ---------------------------------------------------------------------

-- Evaluasi 1: Rafid Ismail (ID 1) mengevaluasi Pengampuan 1 (Pemrograman Visual - Defi Triana)
INSERT INTO evaluasi (id, pengampuan_id, mahasiswa_id, status, komentar)
VALUES (1, 1, 1, 'draft', 'Penjelasan materi sangat jelas, praktikum terstruktur rapi dan interaktif.');

INSERT INTO evaluasi_jawaban (evaluasi_id, butir_edom_id, nilai) VALUES
(1, 1, 5), (1, 2, 5), (1, 3, 5), (1, 4, 5), (1, 5, 5), (1, 6, 4), (1, 7, 5), (1, 8, 5), (1, 9, 5),
(1, 10, 5), (1, 11, 5), (1, 12, 4), (1, 13, 5), (1, 14, 5), (1, 15, 4), (1, 16, 4), (1, 17, 5),
(1, 18, 5), (1, 19, 5), (1, 20, 5), (1, 21, 5), (1, 22, 5), (1, 23, 5),
(1, 24, 5), (1, 25, 5), (1, 26, 5), (1, 27, 5);

UPDATE evaluasi SET status = 'selesai' WHERE id = 1;

-- Evaluasi 2: Ahmad Maulana (ID 2) mengevaluasi Pengampuan 1 (Pemrograman Visual - Defi Triana)
INSERT INTO evaluasi (id, pengampuan_id, mahasiswa_id, status, komentar)
VALUES (2, 1, 2, 'draft', 'Dosen sangat ramah dan sabar membimbing saat pembuatan form GUI visual.');

INSERT INTO evaluasi_jawaban (evaluasi_id, butir_edom_id, nilai) VALUES
(2, 1, 5), (2, 2, 4), (2, 3, 5), (2, 4, 4), (2, 5, 5), (2, 6, 5), (2, 7, 4), (2, 8, 5), (2, 9, 4),
(2, 10, 4), (2, 11, 5), (2, 12, 5), (2, 13, 4), (2, 14, 4), (2, 15, 4), (2, 16, 4), (2, 17, 5),
(2, 18, 5), (2, 19, 5), (2, 20, 5), (2, 21, 5), (2, 22, 4), (2, 23, 5),
(2, 24, 5), (2, 25, 5), (2, 26, 4), (2, 27, 5);

UPDATE evaluasi SET status = 'selesai' WHERE id = 2;

-- Evaluasi 3: Siti Nurhaliza (ID 3) mengevaluasi Pengampuan 1 (Pemrograman Visual - Defi Triana)
INSERT INTO evaluasi (id, pengampuan_id, mahasiswa_id, status, komentar)
VALUES (3, 1, 3, 'draft', 'Materi dan modul sangat membantu dalam memahami pemrograman WinForms.');

INSERT INTO evaluasi_jawaban (evaluasi_id, butir_edom_id, nilai) VALUES
(3, 1, 5), (3, 2, 5), (3, 3, 4), (3, 4, 5), (3, 5, 5), (3, 6, 4), (3, 7, 5), (3, 8, 4), (3, 9, 5),
(3, 10, 5), (3, 11, 4), (3, 12, 5), (3, 13, 5), (3, 14, 5), (3, 15, 4), (3, 16, 4), (3, 17, 5),
(3, 18, 5), (3, 19, 5), (3, 20, 5), (3, 21, 5), (3, 22, 5), (3, 23, 5),
(3, 24, 5), (3, 25, 5), (3, 26, 5), (3, 27, 5);

UPDATE evaluasi SET status = 'selesai' WHERE id = 3;

-- Evaluasi 4: Rafid Ismail (ID 1) mengevaluasi Pengampuan 2 (PBO Team 1 - Muhammad Fikri)
INSERT INTO evaluasi (id, pengampuan_id, mahasiswa_id, status, komentar)
VALUES (4, 2, 1, 'draft', 'Konsep OOP dan design pattern dijelaskan dengan sangat mendalam.');

INSERT INTO evaluasi_jawaban (evaluasi_id, butir_edom_id, nilai) VALUES
(4, 1, 5), (4, 2, 5), (4, 3, 4), (4, 4, 5), (4, 5, 5), (4, 6, 4), (4, 7, 4), (4, 8, 5), (4, 9, 5),
(4, 10, 5), (4, 11, 5), (4, 12, 5), (4, 13, 5), (4, 14, 5), (4, 15, 4), (4, 16, 4), (4, 17, 5),
(4, 18, 5), (4, 19, 5), (4, 20, 5), (4, 21, 5), (4, 22, 5), (4, 23, 5),
(4, 24, 5), (4, 25, 5), (4, 26, 5), (4, 27, 5);

UPDATE evaluasi SET status = 'selesai' WHERE id = 4;

-- Evaluasi 5: Rafid Ismail (ID 1) mengevaluasi Pengampuan 3 (PBO Team 2 - Dr. Maryono)
INSERT INTO evaluasi (id, pengampuan_id, mahasiswa_id, status, komentar)
VALUES (5, 3, 1, 'draft', 'Bimbingan studi kasus nyata dan arsitektur perangkat lunak sangat komprehensif.');

INSERT INTO evaluasi_jawaban (evaluasi_id, butir_edom_id, nilai) VALUES
(5, 1, 5), (5, 2, 5), (5, 3, 5), (5, 4, 5), (5, 5, 5), (5, 6, 5), (5, 7, 5), (5, 8, 5), (5, 9, 5),
(5, 10, 5), (5, 11, 5), (5, 12, 5), (5, 13, 5), (5, 14, 5), (5, 15, 5), (5, 16, 5), (5, 17, 5),
(5, 18, 5), (5, 19, 5), (5, 20, 5), (5, 21, 5), (5, 22, 5), (5, 23, 5),
(5, 24, 5), (5, 25, 5), (5, 26, 5), (5, 27, 5);

UPDATE evaluasi SET status = 'selesai' WHERE id = 5;

-- Hitung rata-rata EDOM awal via Stored Procedure
CALL sp_hitung_rata_rata_edom(1);

-- Injeksi skor Fuzzy & Kategori untuk hasil visualisasi Dasbor & Dosen
UPDATE hasil_edom SET
    nilai_fuzzy = 93.50,
    kategori = 'Sangat Baik',
    detail_fuzzy = '{"derajat_sangat_baik": 0.85, "derajat_baik": 0.15}'
WHERE pengampuan_id = 1;

UPDATE hasil_edom_kompetensi SET skor_fuzzy = 95.00 WHERE pengampuan_id = 1 AND kompetensi_edom_id = 1;
UPDATE hasil_edom_kompetensi SET skor_fuzzy = 92.50 WHERE pengampuan_id = 1 AND kompetensi_edom_id = 2;
UPDATE hasil_edom_kompetensi SET skor_fuzzy = 96.00 WHERE pengampuan_id = 1 AND kompetensi_edom_id = 3;
UPDATE hasil_edom_kompetensi SET skor_fuzzy = 94.00 WHERE pengampuan_id = 1 AND kompetensi_edom_id = 4;

UPDATE hasil_edom SET
    nilai_fuzzy = 91.20,
    kategori = 'Sangat Baik',
    detail_fuzzy = '{"derajat_sangat_baik": 0.78, "derajat_baik": 0.22}'
WHERE pengampuan_id = 2;

UPDATE hasil_edom SET
    nilai_fuzzy = 97.80,
    kategori = 'Sangat Baik',
    detail_fuzzy = '{"derajat_sangat_baik": 0.95, "derajat_baik": 0.05}'
WHERE pengampuan_id = 3;

-- Selesai!
