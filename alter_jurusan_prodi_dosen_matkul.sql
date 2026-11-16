-- =====================================================================
--  SISTEM EVALUASI DOSEN OLEH MAHASISWA (EDOM)
--  MIGRASI SKEMA: PENAMBAHAN JURUSAN & PROGRAM STUDI PADA DOSEN & MATA KULIAH
--  PNJ - Politeknik Negeri Jakarta
-- =====================================================================
--  Petunjuk Penggunaan:
--  Jalankan script ini di database `db_edom` Anda via phpMyAdmin / HeidiSQL / DBeaver / MySQL CLI.
-- =====================================================================

USE db_edom;

SET FOREIGN_KEY_CHECKS = 0;

-- ---------------------------------------------------------------------
-- 1. Tambah kolom `program_studi_id` pada tabel `mata_kuliah`
-- ---------------------------------------------------------------------
SET @col_exist_matkul = (
    SELECT COUNT(*) FROM information_schema.COLUMNS
    WHERE TABLE_SCHEMA = DATABASE()
      AND TABLE_NAME = 'mata_kuliah'
      AND COLUMN_NAME = 'program_studi_id'
);

SET @stmt_matkul = IF(@col_exist_matkul = 0,
    'ALTER TABLE mata_kuliah ADD COLUMN program_studi_id BIGINT UNSIGNED NULL AFTER id, ADD CONSTRAINT fk_matkul_prodi FOREIGN KEY (program_studi_id) REFERENCES program_studi (id) ON DELETE SET NULL',
    'SELECT "Kolom program_studi_id pada tabel mata_kuliah sudah ada."'
);

PREPARE exec_sql FROM @stmt_matkul;
EXECUTE exec_sql;
DEALLOCATE PREPARE exec_sql;

-- Hubungkan mata kuliah prodi TI ke ID Program Studi Teknik Informatika (jika ada)
UPDATE mata_kuliah
SET program_studi_id = (SELECT id FROM program_studi WHERE kode = 'TI' LIMIT 1)
WHERE program_studi_id IS NULL AND (kode LIKE 'TI%' OR kode LIKE 'PNJ%');


-- ---------------------------------------------------------------------
-- 2. Tambah kolom `jurusan_id` dan `program_studi_id` pada tabel `dosen`
-- ---------------------------------------------------------------------
SET @col_exist_dosen_jurusan = (
    SELECT COUNT(*) FROM information_schema.COLUMNS
    WHERE TABLE_SCHEMA = DATABASE()
      AND TABLE_NAME = 'dosen'
      AND COLUMN_NAME = 'jurusan_id'
);

SET @stmt_dosen_jurusan = IF(@col_exist_dosen_jurusan = 0,
    'ALTER TABLE dosen ADD COLUMN jurusan_id BIGINT UNSIGNED NULL AFTER nama, ADD CONSTRAINT fk_dosen_jurusan FOREIGN KEY (jurusan_id) REFERENCES jurusan (id) ON DELETE SET NULL',
    'SELECT "Kolom jurusan_id pada tabel dosen sudah ada."'
);

PREPARE exec_sql FROM @stmt_dosen_jurusan;
EXECUTE exec_sql;
DEALLOCATE PREPARE exec_sql;


SET @col_exist_dosen_prodi = (
    SELECT COUNT(*) FROM information_schema.COLUMNS
    WHERE TABLE_SCHEMA = DATABASE()
      AND TABLE_NAME = 'dosen'
      AND COLUMN_NAME = 'program_studi_id'
);

SET @stmt_dosen_prodi = IF(@col_exist_dosen_prodi = 0,
    'ALTER TABLE dosen ADD COLUMN program_studi_id BIGINT UNSIGNED NULL AFTER jurusan_id, ADD CONSTRAINT fk_dosen_prodi FOREIGN KEY (program_studi_id) REFERENCES program_studi (id) ON DELETE SET NULL',
    'SELECT "Kolom program_studi_id pada tabel dosen sudah ada."'
);

PREPARE exec_sql FROM @stmt_dosen_prodi;
EXECUTE exec_sql;
DEALLOCATE PREPARE exec_sql;

-- Sinkronisasi awal dosen: jika ada dosen yang belum terpasang jurusan/prodi,
-- kaitkan ke Jurusan TIK dan Prodi TI sebagai default
UPDATE dosen
SET jurusan_id = (SELECT id FROM jurusan WHERE kode IN ('TIK', 'JTIK') OR nama LIKE '%Informatika%' ORDER BY id ASC LIMIT 1),
    program_studi_id = (SELECT id FROM program_studi WHERE kode = 'TI' OR nama LIKE '%Informatika%' ORDER BY id ASC LIMIT 1)
WHERE jurusan_id IS NULL OR program_studi_id IS NULL;

SET FOREIGN_KEY_CHECKS = 1;

SELECT 'Migrasi penambahan Jurusan & Prodi pada Dosen dan Mata Kuliah berhasil diselesaikan.' AS Status;
