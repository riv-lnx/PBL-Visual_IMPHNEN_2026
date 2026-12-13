# Database Seeder — Sistem EDOM PNJ

Urutan eksekusi SQL untuk menyiapkan database `db_edom` dari awal:

1. **`../db_edom_master.sql`** — Membuat skema database lengkap (tabel, foreign key, views, stored procedures, triggers).
2. **`seed_jurusan_prodi_pnj.sql`** — Mengisi 7 Jurusan dan 44 Program Studi resmi Politeknik Negeri Jakarta.
3. **`seed_admin_fix.sql`** — Mengisi akun Administrator utama (`admin` / `adminEdomK4`).
4. **`seed_instrumen_edom.sql`** — Mengisi Instrumen EDOM resmi PPMPP PNJ (skala 1–5, 4 kompetensi, 27 butir pertanyaan).
5. **`seed_matakuliah_ti.sql`** — Mengisi 58 Mata Kuliah Prodi D4 Teknik Informatika (Semester 1–8) yang sudah terhubung ke `program_studi_id` TI.
6. **`seed_dosen_ti.sql`** — Mengisi 46 akun dan profil Dosen Prodi D4 Teknik Informatika (username: NIP, email: `{nama}@tik.pnj.ac.id`, password default: `dosen123`).
