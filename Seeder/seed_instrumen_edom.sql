-- =====================================================================
--  SISTEM EVALUASI DOSEN OLEH MAHASISWA (EDOM)
--  SEED DATA INSTRUMEN & BUTIR KUESIONER EDOM RESMI (PPMPP PNJ)
--  4 Kompetensi (Pedagogik, Profesional, Kepribadian, Sosial) & 27 Butir
-- =====================================================================

USE db_edom;

-- 1. Instrumen EDOM Master
INSERT INTO instrumen_edom (id, nama, tahun, skala_min, skala_maks, status, keterangan)
VALUES (
    1,
    'Instrumen EDOM Resmi PPMPP PNJ',
    2026,
    1,
    5,
    'aktif',
    'Kuesioner resmi evaluasi dosen oleh mahasiswa PPMPP Politeknik Negeri Jakarta'
)
ON DUPLICATE KEY UPDATE
    nama       = VALUES(nama),
    tahun      = VALUES(tahun),
    skala_min  = VALUES(skala_min),
    skala_maks = VALUES(skala_maks),
    status     = VALUES(status),
    keterangan = VALUES(keterangan);

-- 2. Skala Penilaian Kuesioner (1 s.d. 5)
INSERT INTO skala_edom (instrumen_edom_id, nilai, label) VALUES
(1, 1, 'Sangat Kurang'),
(1, 2, 'Kurang'),
(1, 3, 'Cukup'),
(1, 4, 'Baik'),
(1, 5, 'Sangat Baik')
ON DUPLICATE KEY UPDATE label = VALUES(label);

-- 3. Empat Pilar Kompetensi Dosen
INSERT INTO kompetensi_edom (id, instrumen_edom_id, kode, nama, urutan, bobot) VALUES
(1, 1, 'A', 'Kompetensi Pedagogik', 1, 1.00),
(2, 1, 'B', 'Kompetensi Profesional', 2, 1.00),
(3, 1, 'C', 'Kompetensi Kepribadian', 3, 1.00),
(4, 1, 'D', 'Kompetensi Sosial', 4, 1.00)
ON DUPLICATE KEY UPDATE
    nama   = VALUES(nama),
    urutan = VALUES(urutan),
    bobot  = VALUES(bobot);

-- 4. Butir-Butir Indikator Penilaian Kuesioner (Total 27 Butir)
INSERT INTO butir_edom (id, kompetensi_edom_id, nomor, pertanyaan) VALUES
-- A. Kompetensi Pedagogik (Nomor 1 - 9)
(1, 1, 1, 'Kesiapan memberikan kuliah dan/atau praktek/praktikum'),
(2, 1, 2, 'Keteraturan dan ketertiban penyelenggaraan perkuliahan'),
(3, 1, 3, 'Kemampuan menghidupkan suasana kelas'),
(4, 1, 4, 'Kejelasan penyampaian materi dan jawaban terhadap pertanyaan di kelas'),
(5, 1, 5, 'Pemanfaatan media dan teknologi pembelajaran'),
(6, 1, 6, 'Keanekaragaman cara pengukuran/penilaian hasil belajar'),
(7, 1, 7, 'Pemberian umpan balik terhadap tugas/penilaian'),
(8, 1, 8, 'Kesesuaian materi ujian dan/atau tugas dengan tujuan mata kuliah'),
(9, 1, 9, 'Kesesuaian nilai yang diberikan dengan hasil belajar'),

-- B. Kompetensi Profesional (Nomor 10 - 17)
(10, 2, 10, 'Kemampuan menjelaskan pokok bahasan/topik secara tepat sesuai Garis-garis Besar Pengajaran (GBPP) dan Satuan Acara Pengajaran (SAP)'),
(11, 2, 11, 'Kemampuan memberi contoh relevan dari konsep yang diajarkan berdasarkan Program Studi'),
(12, 2, 12, 'Kemampuan menjelaskan keterkaitan bidang/topik yang diajarkan dengan bidang/topik lain'),
(13, 2, 13, 'Kemampuan menjelaskan keterkaitan bidang/topik yang diajarkan dengan konteks kehidupan'),
(14, 2, 14, 'Penguasaan akan isu-isu mutakhir dalam bidang yang diajarkan (kemutakhiran bahan/referensi kuliah)'),
(15, 2, 15, 'Penggunaan hasil-hasil penelitian untuk meningkatkan kualitas perkuliahan'),
(16, 2, 16, 'Pelibatan mahasiswa dalam penelitian/kajian dan atau pengembangan/rekayasa/desain yang dilakukan dosen'),
(17, 2, 17, 'Kemampuan menggunakan beragam teknologi komunikasi'),

-- C. Kompetensi Kepribadian (Nomor 18 - 23)
(18, 3, 18, 'Kewibawaan sebagai pribadi dosen'),
(19, 3, 19, 'Kearifan dalam mengambil keputusan'),
(20, 3, 20, 'Menjadi contoh dalam bersikap dan berperilaku'),
(21, 3, 21, 'Satu kata dan tindakan'),
(22, 3, 22, 'Kemampuan mengendalikan diri dalam berbagai situasi dan kondisi'),
(23, 3, 23, 'Adil dalam memperlakukan mahasiswa'),

-- D. Kompetensi Sosial (Nomor 24 - 27)
(24, 4, 24, 'Kemampuan menyampaikan pendapat'),
(25, 4, 25, 'Kemampuan menerima kritik, saran, dan pendapat dari mahasiswa'),
(26, 4, 26, 'Mengenal dengan baik mahasiswa yang mengikuti kuliahnya'),
(27, 4, 27, 'Toleransi terhadap keberagaman mahasiswa')

ON DUPLICATE KEY UPDATE
    kompetensi_edom_id = VALUES(kompetensi_edom_id),
    nomor              = VALUES(nomor),
    pertanyaan         = VALUES(pertanyaan);
