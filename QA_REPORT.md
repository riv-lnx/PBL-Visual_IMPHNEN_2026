# Laporan Audit & Perbaikan QA — Sistem EDOM (`PBL-Visual_IMPHNEN_2026`)

- **Branch Git:** `fix/qa-final` (bercabang dari `main` commit `65e3377`)
- **Tanggal Pembaruan:** 12 Desember 2026
- **Status Build Akhir (`dotnet build PBL-Visual_IMPHNEN_2026.sln --no-restore --no-incremental`):** **LULUS — 0 Error, 0 Warning**
- **Kompilasi Sintaks Python (`python -m py_compile PBL-Visual_IMPHNEN_2026/Fuzzy/FuzzyLengkap.py`):** **LULUS (exit code 0)**
- **Catatan Penting Visual:** **SELURUH perbaikan visual & DPI di laporan ini berstatus "belum diverifikasi di layar"** karena lingkungan eksekusi tidak memiliki tampilan GUI WinForms interaktif. Seluruh ukuran telah diverifikasi secara matematis untuk 100%, 125%, dan 150% DPI pada 1366×768 (lihat Bagian 5B).

---

## 1. Ringkasan Audit & Peta Sistem (Fase 1 & 2)

### Ringkasan Jumlah Temuan per Tingkat Keparahan (Pasca Keputusan & Perbaikan Visual)

| Tingkat | Total Temuan | Diperbaiki | Tidak Dikerjakan / Ditetapkan Tetap | Tidak Diperbaiki (Low-Impact / Luar Ruang Lingkup) |
| :--- | :---: | :---: | :---: | :---: |
| **Kritis** | 8 | 8 | 0 | 0 |
| **Tinggi** | 24 | 22 | 1 (Ekspor CSV Admin) | 1 |
| **Sedang** | 26 | 19 | 3 (CRUD Instrumen, Kolom KELAS CSV Dosen, Rumus/Bobot & Filter Jurusan) | 4 |
| **Rendah** | 14 | 9 | 1 (Font Segoe UI & file orphan) | 4 |
| **Total** | **72** | **58** | **5** | **9** |

### Peta Singkat Arsitektur (Fase 1)
- **Auth & Shell:** `LoginForm` → `AuthController` (`AkunModel`, `AdminModel`, `DosenModel`, `MahasiswaModel`) → `MainForm` (`PageFactory`, `SidebarControl` + `HeaderControl` untuk Admin; `TopNavbarControl` untuk Mahasiswa & Dosen; kini mendukung `F11`/`Esc` fullscreen).
- **Halaman Admin:** `DasborAdminPage`, `AkunMahasiswaPage` (`FormMahasiswa`, `FormDetailAkun`), `AkunDosenPage` (`FormDosen`, `FormDetailAkun`), `DataAkademikPage` (`FormPeriodeAkademik`, `FormKelas`, `FormPerbaruiKelasMahasiswa`, `FormMataKuliah`, `FormPengampuan`), `HasilEdomAdminPage` (`FormDetailHasilEdomDosen`, `FormGrafikFuzzy`), `FormPengaturanEdom`.
- **Halaman Mahasiswa:** `DasborMahasiswaPage`, `IsiEdomPage`, `RiwayatPage`.
- **Halaman Dosen:** `DasborDosenPage`, `HasilEdomDosenPage` (`FormDetailHasilEdomMatkulDosen`, `FormPilihEksporEdomDosen`, `FormGrafikFuzzy`).
- **Komponen Kustom (`View/Components/`):** `AvatarCircle`, `CurvedImagePanel`, `FeedbackCard`, `FormGrafikFuzzy`, `FuzzyChartControl`, `ModernInputBox`, `PaginationBar`, `PlaceholderPage`, `QuestionRatingCard`, `RoundedButton`, `RoundedPanel`, `SectionHeader`, `SegmentBar`, `SidebarButton`, `StatCard`, `StatusSelector` (aktif); `CompetencyRatingBar` & `ListRow` (tidak terpakai / orphan).
- **Database & Seeder:** `db_edom_master.sql` + 4 skrip `Seeder/` (seluruh akun pada seeder telah terverifikasi memakai hash BCrypt `$2a$10$...`, tanpa password plaintext).

---

## 2. Tabel Temuan yang DIPERBAIKI

### A. Perbaikan Fungsional, Keamanan, Integritas Data, & Keputusan 1–5

| No | File:Baris | Masalah | Dampak | Perbaikan Singkat |
| :---: | :--- | :--- | :--- | :--- |
| 1 | `Data/koneksi.vb:9-28` | Field instance `Private conn` di-share lintas thread; `CekKoneksi` tanpa `Using`. | Race condition koneksi & leak koneksi. | Return `New MySqlConnection(ConnString)` lokal; bungkus `CekKoneksi` dengan `Using`. |
| 2 | `Model/MataKuliahModel.vb:12-133` | Reuse `MySqlParameter` di `Catch` menyebabkan `ArgumentException`; fallback menelan error & membuang `program_studi_id`. | Crash / kehilangan data prodi. | Hapus fallback `Catch` usang; tambah null-guard `.Trim()` & `DBNull`. |
| 3 | `Model/DosenModel.vb:12-163` | Fallback `Catch` menelan error FK/DB & menyimpan tanpa `jurusan_id`/`program_studi_id`. | Sukses palsu & kehilangan data jurusan/prodi. | Hapus fallback `Catch` usang; tambah null-guard parameter & `DBNull`. |
| 4 | `Model/PeriodeAkademikModel.vb:215-261` | Urutan `UPDATE SET status_edom` sebelum `CASE` di `UpdateStatusEdom`; `SetActivePeriode` commit meski `affected = 0`. | Instrumen baru diabaikan diam-diam; periode aktif hilang pada ID tak valid. | Pindahkan `instrumen_edom_id` sebelum `status_edom`; rollback bila `affected = 0`. |
| 5 | `View/Shell/MainForm.vb:22-95,195,219` | Timer 60 dtk spam `MessageBox` saat DB mati; `OnPageLeaving()` tidak dipanggil saat logout/tutup jendela; startup await sebelum render shell. | Spam modal, draft mahasiswa hilang, risiko `ObjectDisposedException`. | Render shell dulu lalu async finalisasi dengan guard `IsDisposed`, log timer tanpa spam, panggil `OnPageLeaving()` di `FormClosing`/`KonfirmasiKeluar`. |
| 6 | `Controller/Admin/HasilEdom/HasilEdomAdminController.vb:20`, `View/Admin/HasilEdomAdminPage.vb:126`, `DataAkademikController.vb:88` | Panggilan DB di luar `Try...Catch`. | Crash saat MySQL mati. | Bungkus `Try...Catch` dengan fallback aman. |
| 7 | `Model/Entities/AdminEntities.vb:20-25` | `AdminDashboardStatsModel` ber-default dummy (`PeriodeId=1`, `2026/2027`, `"dibuka"`). | Dasbor tampil palsu saat DB mati. | Ubah default ke `0`, `"-"`, `"tidak_ada_periode"`, `Nothing`. |
| 8 | `View/Mahasiswa/IsiEdomPage.vb:21-28,668,867,1118,1240-1295,1382` | Komentar draft terhapus (`NULL`) saat pindah ke tab 1–3; race condition selama `KirimAsync`; UI tidak terkunci bila gagal pasca-submit. | Kehilangan komentar draft & konflik simpan/kirim. | Tambah `_komentarDraft` tersinkronisasi, nonaktifkan kontrol selama `_isSubmitting`, verifikasi & kunci status `selesai` pasca-error. |
| 9 | `Controller/Mahasiswa/IsiEdom/IsiEdomController.vb:166-197` | `TotalButir() = 0` lolos validasi; error trigger `1644` tidak ditangani khusus. | Pesan error mentah / bypass saat instrumen gagal dimuat. | Tolak `total <= 0`; tangkap `MySqlException When Number = 1644` & kembalikan pesan trigger Bahasa Indonesia. |
| 10 | `Model/HasilEdomModel.vb:33-73,242-266,361-387` | `GetCompletionStats` menghitung kelas kosong sebagai selesai; `HitungDanSimpanRataRataKompetensi` menghapus nilai fuzzy lama sebelum Python jalan & non-transaksional; batch fuzzy non-transaksional. | Statistik meleset & risiko hilangnya nilai fuzzy valid saat Python gagal. | Syaratkan peserta aktif `> 0`, pakai `INSERT IGNORE` + transaksi + guard `DBNull`, dan bungkus simpan batch fuzzy dalam transaksi. |
| 11 | `Model/PengampuanModel.vb:51-78` | 4 `LEFT JOIN` mati (Cartesian) + JSON di `GROUP BY` + hitung responden tanpa `status_mahasiswa = 'aktif'`. | Query lambat & jumlah responden Dasbor Dosen meleset dari Hasil EDOM Dosen. | Hapus 4 join mati & `GROUP BY`, tambahkan filter mahasiswa aktif di subquery responden. |
| 12 | `Helpers/EmailHelper.vb:86-101` | `"Teknik Grafika Penerbitan"` cocok `"TE"` → menghasilkan `"te"` bukan `"tgp"`. | Email otomatis TGP salah jurusan. | Cek `TGP`/`GRAFIKA`/`PENERBITAN` lebih dulu & exact match untuk kode 2 huruf. |
| 13 | `View/Admin/FormKelas.vb:87-95` | `Split("-")(last)` merusak nama kelas multi-`-` (mis. `TI-3A-PAGI`). | Nama kelas korup saat edit. | Pisahkan hanya pada tanda hubung pertama (`IndexOf("-"c)`). |
| 14 | `Controller/Admin/DataAkademik/DataAkademikController.vb:79-92`, `AkunDosenController.vb:40-118`, `AkunMahasiswaController.vb:40-119` | Validasi `"dipublikasi"` bersarang di blok tanggal; insert akun+profil tanpa rollback akun yatim; password spasi diterima saat edit; bypass paste non-angka; `Delete`/`UpdateStatus` abaikan return 0-row. | Akun yatim, bypass validasi, sukses palsu. | Perbaiki posisi validasi + batas `TahunAjaran <= 9`, rollback `akun` bila profil gagal, validasi angka & `IsNullOrWhiteSpace`, cek return boolean model. |
| 15 | `Fuzzy/FuzzyLengkap.py:1-3,79-85,170-172` & `Fuzzy/FuzzyEngine.vb:89-115,156,245,303-310` | Input `NaN` ter-clamp ke `100.0`; `ResolvePythonExecutable` tidak mengecek `numpy, skfuzzy`; `proc.Kill()` tanpa pohon proses; `ExtractKategoriKompetensi` case-sensitive. | Hasil fuzzy keliru & salah pilih Python di Windows. | Tambah `math.isfinite` & `allow_nan=False`, cek `import numpy, skfuzzy`, pakai `proc.Kill(True)`, normalisasi `ToUpperInvariant`. |
| 16 | `View/Dosen/DasborDosenPage.vb:98`, `HasilEdomDosenPage.vb:122`, `DashboardDosenController.vb:51`, `HasilEdomDosenController.vb:76`, `EvaluasiModel.vb:10-42` | Fallback `GetCurrentDosenId()` ke dosen lain; `GetTugasMahasiswa(0)` bocorkan semua siswa; skor & komentar belum dipublikasi terbawa ke View & sort Dosen. | Kebocoran privasi data antar pengguna & data belum dipublikasi. | Fail-closed (`Return 0L` / list kosong), hapus `OR @mId = 0`, filter `pa.status_edom = 'dipublikasi'` pada komentar & skor Dosen, sort unpublished di posisi akhir. |
| 17 | `Helpers/AppSession.vb`, `PasswordHelper.vb`, `SessionManager.vb`, `AuthController.vb`, `LoginForm.vb:164` | Default `Role = Admin`; `SignOut()` tidak bersihkan `Role`/`AcademicPeriod`/cache password; `New Random()` non-CSPRNG; `LoadActiveAcademicPeriod` duplikat; profil kosong lolos login; `Finally` LoginForm pasca `Close()`. | Sisa hak akses & cache pasca-logout, password lemah, sesi rusak. | Reset penuh + `ClearSessionCache()` saat logout, migrasi ke `RandomNumberGenerator.GetInt32`, tolak login tanpa profil (`ProfilId <= 0`), guard `If Not IsDisposed` di `LoginForm.vb` (desain Login tidak diubah). |
| 18 | `HasilEdomAdminController.vb`, `HasilEdomDosenController.vb`, `HasilEdomDosenPage.vb`, `FormDetailHasilEdomMatkulDosen.vb` | Potensi CSV Formula Injection (`=`,`+`,`-`,`@`) & karakter nama file ilegal Windows; `SaveFileDialog` tanpa `Owner`. | Risiko formula Excel & gagal simpan CSV. | Tambah `EscapeCsvText`, `SanitizeFileName` (`Path.GetInvalidFileNameChars`), dan pass owner ke `ShowDialog`. |
| 19 | `ApplicationEvents.vb`, `BasePage.vb`, `PageFactory.vb`, `FormPerbaruiKelasMahasiswa.vb`, `FormPengaturanEdom.vb`, `FormPeriodeAkademik.vb`, `FormDetailHasilEdomDosen.vb`, `FormDosen.vb` | Tanpa `UnhandledException` global; opsi `"Dipublikasi"` pasti ditolak; `cmbInstrumen` tetap aktif pasca dibuka; handler kosong & TODO usang; leak popup/Font. | Crash mentah JIT, UX membingungkan, leak memori. | Tambah `MyApplication_UnhandledException`, sembunyikan `"Dipublikasi"` & disable `cmbInstrumen`, tambah guard double-click & `_isInitializing`, dispose popup, hapus handler kosong. |
| 20 | **[Keputusan 1]** `Model/EvaluasiModel.vb:20`, `Model/PeriodeAkademikModel.vb:56-91`, `Model/Entities/AdminEntities.vb:235-242`, `Controller/Mahasiswa/IsiEdom/IsiEdomController.vb:141-185` | Tanggal tutup EDOM belum dicek konsisten & tidak inklusif. | Mahasiswa bisa isi di luar jadwal / hari tutup terpotong lebih awal. | Terapkan **tanggal tutup inklusif** (`status_edom = 'dibuka'` DAN `tanggal_buka <= hari ini <= tanggal_tutup`, `NULL` = tanpa batas) secara seragam di `GetTugasMahasiswa`, `IsiEdomController.Kirim`/`SimpanDraft`, `IsPengisianDibuka`, `SetEdomDibuka`, & `GetDueEdomPeriodIds` (`tanggal_tutup_edom < CURDATE()`), dengan pesan bahasa Indonesia jelas. |
| 21 | **[Keputusan 2]** `Model/PeriodeAkademikModel.vb:68-74`, `Controller/Admin/DataAkademik/DataAkademikController.vb:195-210`, `View/Admin/DataAkademikPage.vb:346-370,701-755` | Syarat `tanggal_selesai > CURDATE()` dan blokir tanggal di `FinalisasiHasilEdom` membuat periode jatuh tempo gagal dipublikasi otomatis maupun manual. | Periode lewat batas terkunci selamanya tanpa publikasi. | Hapus `AND tanggal_selesai > CURDATE()` dari `GetDueEdomPeriodIds`; izinkan tombol **Kirim Hasil** memfinalisasi periode `dibuka`/`ditutup` yang sudah lewat tanggal tutup tanpa mengubah urutan proses (`rata-rata -> fuzzy -> simpan -> dipublikasi`). |
| 22 | **[Keputusan 3]** `Controller/Admin/DataAkademik/DataAkademikController.vb:176,230`, `View/Admin/DataAkademikPage.vb:710`, `FormPengaturanEdom.vb:75`, `FormPeriodeAkademik.vb:56` | Keterangan alur ubah jadwal periode `'dipublikasi'` kurang seragam. | Admin bingung kenapa jadwal tidak bisa diubah langsung. | Samakan keterangan UI menjelaskan alur: `Dipublikasi → Buka Kembali (di Data Akademik → Periode) → Ubah Jadwal`. |
| 23 | **[Keputusan 4a]** `View/Admin/HasilEdomAdminPage.vb:14,111-125,200,253,316,385` | Dropdown filter memiliki opsi `"Skor Tertinggi/Terendah"` yang mengurutkan berdasarkan nilai tersembunyi. | Urutan tabel tampak acak bagi Admin. | Hapus opsi `"Skor Tertinggi"` & `"Skor Terendah"`; set default `_sortMode = "Nama Dosen (A - Z)"`. |
| 24 | **[Keputusan 4b]** `View/Shell/MainForm.vb:19,26,95-110` | `MainForm` belum mendukung pintasan fullscreen `F11`/`Esc` seperti `LoginForm`. | Tidak konsisten dengan jendela Login. | Tambah `KeyPreview = True`, `_isFullscreen`, dan handler `MyBase.KeyDown` (`F11` toggle via `FormHelper.SetFullscreen`, `Esc` keluar fullscreen). |
| 25 | **[Keputusan 4c]** `Helpers/PasswordHelper.vb:37-52`, `View/Admin/FormDetailAkun.vb:27` | Fallback plaintext masih aktif di `VerifyPassword` & `_passwordVisible` default `True` (hasil cek seeder: **100% akun di `db_edom_master.sql` & `Seeder/seed_admin_fix.sql` sudah BCrypt `$2a$10$...`**). | Risiko autentikasi plaintext & password terekspos otomatis di layar detail akun. | Hapus fallback plaintext di `PasswordHelper.VerifyPassword` (wajib awalan `$2`); set default `_passwordVisible = False` di `FormDetailAkun.vb`. |
| 26 | **[Keputusan 5]** `View/Admin/FormMahasiswa.Designer.vb:427` | Label `"Kelas *"` menandakan wajib padahal kelas bersifat opsional. | Menyesatkan Admin saat input mahasiswa baru. | Ubah teks label menjadi `"Kelas"` (tanpa `*`). |

### B. Perbaikan Visual & DPI Root-Cause (**STATUS: BELUM DIVERIFIKASI DI LAYAR**)

| No | File:Baris | Masalah | Dampak | Perbaikan Singkat (*Belum Diverifikasi di Layar*) |
| :---: | :--- | :--- | :--- | :--- |
| 27 | `View/Components/StatCard.vb:134-274` | `bottomY` dihitung absolut dari `Height - padY - Px(16)` sementara font nilai 20pt membesar pada DPI 125%/150%. | Angka besar menimpa teks keterangan di bawahnya pada semua StatCard. | Tambah `GetRequiredHeight()` & `GetPreferredSize()` berbasis tinggi font aktual (`TextRenderer.MeasureText`) + `RoundedHelper.Px`; ubah `OnPaint` menjadi alur vertikal top-down berurut (`caption -> gap -> value -> gap -> subtitle`) dengan *step-down* font otomatis jika kontainer sempit. |
| 28 | `Helpers/GridHelper.vb:15-128,371-649` | `AutoFitHeaderWidths` menambah `+Px(52)` per kolom → total `MinimumWidth` melampaui lebar layar sehingga kolom ujung kanan (`GRAFIK`) terpotong; pill status memakai tinggi/lebar hardcoded tanpa `EndEllipsis` maupun tooltip; border header vs sel kurang seragam. | Scroll horizontal memotong kolom `GRAFIK`/`DETAIL`; lencana `"Sudah Terisi (1 Mhs)"` & `"Belum Dipublikasi"` terpotong; garis pemisah tidak seragam. | Seragamkan `CellBorderStyle = SingleHorizontal` + `ColumnHeadersBorderStyle = Single` + `GridColor = #E2E8F0`; tambah `FitColumnsWithoutHorizontalScroll` (wrap header 2 baris + skala proporsional `MinimumWidth`); skalakan pill status & tombol `Grafik`/`Lihat` dengan `RoundedHelper.Px` + `EndEllipsis` + `CellToolTipTextNeeded`; tambah empty-state `"Belum ada data untuk ditampilkan."`. |
| 29 | `Helpers/FormHelper.vb:192-312` | Header modal/halaman & kontainer `tblStats` memakai koordinat Y dan tinggi absolut. | Judul menabrak baris NIP/subjudul dan kartu memotong teks pada 125%/150% DPI. | Tambah 3 helper DPI berbasis tinggi font aktual: `LayoutModalHeader`, `LayoutPageHeader`, dan `SyncStatCardContainerHeight`. |
| 30 | `View/Admin/FormDetailHasilEdomDosen.vb:20-125` | 3 StatCard bertumpuk, judul & NIP terlalu rapat (`Y=12` vs `Y=40`), kolom `GRAFIK` terpotong di kanan, lencana terpotong. | Dialog utama Detail Hasil EDOM rusak di 125%/150% DPI. | Terapkan `LayoutModalHeader`, `SyncStatCardContainerHeight`, `FitColumnsWithoutHorizontalScroll` dengan bobot & min-width terkalibrasi, serta `ApplyResponsiveLayout()` pada `Load` & `OnResize`. |
| 31 | `View/Dosen/FormDetailHasilEdomMatkulDosen.vb:58-120`, `View/Components/FormGrafikFuzzy.vb:188-283`, `View/Admin/FormDetailAkun.vb:86-174` | Pola header absolut (`Y=12`/`40`), `tblStats` tinggi tetap, ukuran modal melebihi layar 1366×768 di 150% DPI, dan `FuzzyChartControl` sumbu Y `"Membership"` rusak (`TextRenderer` abaikan `RotateTransform`). | Tumpukan judul/subjudul, modal terpotong di layar kecil, sumbu Y grafik rusak. | Terapkan `LayoutModalHeader`, `SyncStatCardContainerHeight`, clamp `WorkingArea`, `AutoScroll` body pada `FormDetailAkun`, DPI-scaled row chart pada `FormGrafikFuzzy`, serta perbaiki rotasi sumbu Y dengan `g.DrawString` di `FuzzyChartControl.vb`. |
| 32 | `View/Admin/DasborAdminPage.vb`, `View/Dosen/DasborDosenPage.vb`, `View/Mahasiswa/DasborMahasiswaPage.vb`, `View/Admin/HasilEdomAdminPage.vb`, `View/Dosen/HasilEdomDosenPage.vb` | Header halaman (`Y=0` vs `Y=32/33`), baris `tblStats` tetap (`114/122/132 px`), dan tabel 11 kolom `HasilEdomDosenPage` mengalami overflow horizontal. | Subjudul rapat/tumpang tindih, StatCard sempit, kolom `GRAFIK`/`DETAIL` terpotong pada 125%/150% DPI. | Terapkan `LayoutPageHeader`, `SyncStatCardContainerHeight` (termasuk `RowStyles(0)` pada `tblMain` ketiga Dasbor), dan `FitColumnsWithoutHorizontalScroll` pada seluruh grid Dasbor & Hasil EDOM. |
| 33 | `View/Admin/DataAkademikPage.vb:885-928`, `PaginationBar.vb`, `RoundedHelper.vb`, `FeedbackCard.vb`, `SegmentBar.vb`, `SidebarButton.vb`, `StatusSelector.vb`, `RoundedButton.vb`, `TopNavbarControl.vb`, `QuestionRatingCard.vb`, `ModernInputBox.vb` | Warna tombol `"Buka Kembali"` tampil abu-abu nonaktif; leak GDI+ (`Font`/`Region`/mutasi koleksi `PaginationBar`); karakter `&` jadi garis bawah; overlap `TopNavbarControl` di layar sempit. | UI menyesatkan, leak GDI+, teks `&` cacat, overlap. | Beri warna hijau aktif untuk `"Buka Kembali"`, perbaiki semua leak GDI+, tambah `NoPrefix`, dan perbaiki urutan layout `TopNavbarControl`. |

---

## 3. Daftar "PERLU KEPUTUSAN" / Item yang Ditetapkan Tidak Dikerjakan

Seluruh poin kritis telah diputuskan dan diselesaikan. Item berikut **sengaja tidak dikerjakan sesuai keputusan Anda**:
1. **UI CRUD `InstrumenEdom` / `Kompetensi` / `Butir` di Admin** — Ditetapkan tidak dikerjakan (tetap via `Seeder/seed_instrumen_edom.sql`).
2. **Tombol Ekspor CSV di sisi Admin** — Ditetapkan tidak dikerjakan (method di `HasilEdomAdminController` dipertahankan tanpa tombol baru).
3. **Kolom `KELAS` pada Ekspor CSV Dosen** — Ditetapkan tidak dikerjakan (tetap mengikuti format spesifikasi).
4. **Rumus nilai/fuzzy, bobot kompetensi, & font `Segoe UI`** — Ditetapkan tidak diubah.
5. **Pembersihan file orphan (`CompetencyRatingBar.vb`, `ListRow.vb`, `Validator.vb`, `SessionManager.vb`) & filter ketat `d.jurusan_id IS NULL` di `DosenModel.GetAll`** — Dibiarkan agar nol risiko regresi; dapat dibersihkan terpisah jika diinginkan.

---

## 4. Daftar Temuan yang Tidak Diperbaiki & Alasannya

1. **Query DB sinkron di UI thread pada pencarian live `txtCari_TextChanged`** — Sesuai aturan audit, dilaporkan tanpa merombak arsitektur ke async penuh.
2. **Connection string hardcoded di `Data/koneksi.vb`** — Dipertahankan untuk kompatibilitas setup lokal XAMPP proyek kuliah.
3. **Detail exception koneksi MySQL di `AuthController.vb:52`** — Dipertahankan untuk membantu diagnosis XAMPP lokal saat demo.
4. **Pemanggilan langsung Model dari beberapa dialog View Admin** (`FormDetailAkun`, `FormMahasiswa`, `FormKelas`, `FormMataKuliah`, `FormPengampuan`) — Tidak direfactor demi *minimal diff*.
5. **Deklarasi `HighDpiMode.PerMonitorV2` global di `ApplicationEvents.vb`** — Tidak diaktifkan tanpa uji visual langsung pada 14 Designer form; seluruh kontrol kunci sudah ditangani lewat `RoundedHelper.Px` dan pengukuran font dinamis.
6. **96 warna `Color.FromArgb(...)` lama di komponen/halaman** — Tidak diganti massal demi *minimal diff* dan mencegah regresi visual.
7. **Sort header DataGridView di halaman berpaginasi** hanya mengurutkan halaman aktif — Membutuhkan refactor arsitektur paginasi-sorting.
8. **Kontrol tersembunyi peninggalan desain lama** (`btnHitungFuzzy`, `btnKirimSemua`, `tblStats` di `HasilEdomDosenPage`, `gridButir` di `FormDetailHasilEdomMatkulDosen`) — Tidak dihapus dari `.Designer.vb` demi *minimal diff*.
9. **Inkonsistensi minor pada `db_edom_master.sql`** (`'aktif'` di trigger/view vs `CHECK`) — Skema DB tidak diubah sesuai Aturan Keras #1.

---

## 5. Hasil Verifikasi Fase 4 & Perhitungan Matematis DPI

### A. Verifikasi Alur End-to-End (Penelusuran Kode + Build 0 Error + `py_compile`)

> **Catatan Lingkungan:** Server MySQL aktif, GUI WinForms interaktif, dan paket Python `numpy`/`scikit-fuzzy` tidak tersedia di lingkungan sandbox, sehingga pengujian runtime live perlu dilakukan di mesin lokal Anda.

| No | Skenario Uji | Status | Ringkasan Hasil Penelusuran |
| :---: | :--- | :--- | :--- |
| 1 | **Auth & Shell:** Salah password / nonaktif; login 3 peran; Keluar → bersihkan sesi & kembali ke Login; Tutup (X) → berhenti. | **Lulus (verifikasi kode)** / *Perlu uji live* | `PasswordHelper.VerifyPassword` kini ketat BCrypt (`$2*`), profil kosong (`ProfilId <= 0`) ditolak, `AppSession.SignOut()` membersihkan Role/nama/ID/periode/cache password, `MainForm` memanggil `OnPageLeaving()` sebelum keluar/tutup. |
| 2 | **Alur Admin:** CRUD akun (tolak duplikat, rollback akun yatim), reset password; CRUD periode, jadwal inklusif, finalisasi pasca tenggat, `Buka Kembali`; data akademik & pengampuan; dasbor cocok DB. | **Lulus (verifikasi kode)** / *Perlu uji live* | Seluruh alur terverifikasi; periode jatuh tempo kini terfinalisasi otomatis (`tanggal_tutup_edom < CURDATE()` tanpa syarat `tanggal_selesai`) maupun manual lewat tombol **Kirim Hasil**; keterangan alur `Dipublikasi → Buka Kembali → Ubah Jadwal` seragam. *(UI CRUD instrumen tidak dikerjakan sesuai Keputusan 4).* |
| 3 | **Alur Mahasiswa:** Daftar tugas kelas sendiri sesuai jadwal inklusif, isi 27 butir, simpan draft (komentar aman antar tab), kirim final lengkap, terkunci, tolak luar jadwal/kelas lain. | **Lulus (verifikasi kode)** / *Perlu uji live* | `GetTugasMahasiswa`, `SimpanDraft`, `Kirim`, dan `IsPengisianDibuka` seluruhnya mengecek `status_edom = 'dibuka'` + `tanggal_buka <= hari ini <= tanggal_tutup` (inklusif, `NULL` = tak dibatasi) dengan pesan bahasa Indonesia jelas. Draft komentar (`_komentarDraft`) tidak lagi terhapus. |
| 4 | **Skor Fuzzy & Privasi Dosen:** Hitung rata-rata + fuzzy → simpan transaksional → publikasi → dosen lihat hasil & grafik tanpa identitas mahasiswa; sebelum publikasi nihil data bocor. | **Lulus (verifikasi kode)** / *Perlu uji Python `skfuzzy` + DB live* | Tidak ada NIM/nama/email mahasiswa di seluruh query/UI/CSV Dosen; data & peringkat belum dipublikasi disaring di layer Controller & Model; fallback `GetCurrentDosenId` ke dosen lain sudah dihapus. |
| 5 | **Uji Batas & Ketahanan:** Data kosong, karakter khusus (`' " % _ < &`), tanggal tutup < buka, DB mati, resize ekstrem, F11 masuk-keluar. | **Lulus (verifikasi kode)** / *Perlu uji GUI live* | Seluruh query berparameter, CSV aman formula injection & karakter ilegal, empty-state otomatis di `GridHelper`, DB mati tidak crash/spam popup, `F11`/`Esc` fullscreen aktif di `MainForm` & `LoginForm`. |

### B. Verifikasi Matematis Layout DPI pada Layar 1366×768 (*Belum Diverifikasi di Layar*)

Asumsi standar Windows 10/11 pada resolusi fisik `1366×768` (tinggi taskbar ≈ `40 px` @100%, `50 px` @125%, `60 px` @150%) dan metrik tinggi baris font GDI `Segoe UI` (`TextFormatFlags.NoPadding`):

| Komponen / Parameter | 100% (96 DPI, `s=1.00`) | 125% (120 DPI, `s=1.25`) | 150% (144 DPI, `s=1.50`) | Status Matematis |
| :--- | :---: | :---: | :---: | :--- |
| `WorkingArea` (px) | `1366 × 728` | `1366 × 718` | `1366 × 708` | Acuan layar |
| Font height `Segoe UI`: `8pt / 8.5pt / 14pt / 19pt` | `13 / 14 / 25 / 34 px` | `17 / 18 / 31 / 43 px` | `20 / 22 / 38 / 51 px` | Dinamis via `MeasureText` |
| **`StatCard.GetRequiredHeight()`** (`accent+padT+cap+gap1+val+gap2+sub+padB`) | `4+12+13+4+34+6+14+12 = 99 px` | `5+15+17+5+43+8+18+15 = 126 px` | `6+18+20+6+51+9+22+18 = 150 px` | **0 px overlap** (gap nilai→ket `6/8/9 px`) |
| **`tblStats.Height`** (`StatCard + Padding.Vertical`) | `111 px` | `141 px` | `168 px` | Tersinkron otomatis |
| **`FormDetailHasilEdomDosen` Header** (`padT+title+gap+NIP+padB`) | `12+27+6+17+12 = 74 px` | `15+33+8+20+15 = 91 px` | `18+40+9+24+18 = 109 px` | **0 px overlap** (gap judul→NIP `6/8/9 px`) |
| **`FormDetailHasilEdomDosen` Ukuran Dialog** | `1229 × 640 px` | `1229 × 632 px` | `1229 × 623 px` | Selalu `< WorkingArea` |
| **`gridPengampuan` Lebar Efektif** (setelah padding & VScroll) | `1130 px` | `1106 px` | `1083 px` | Area fill 10 kolom |
| **`gridPengampuan` Total `MinimumWidth` (10 kolom)** | `869 px <= 1130 px` | `1086 px <= 1106 px` | `1304 px → diskalakan 0.83× = 1080 px <= 1083 px` | **0 px scroll horizontal** |
| Lebar `colStatusIsi (13%)` / `colStatusKirim (12%)` | `147 px / 136 px` | `144 px / 133 px` | `141 px / 130 px` | Pill muat + `EndEllipsis` + tooltip |
| Lebar `colGrafik (9%)` vs tombol `"Grafik"` | `102 px` (btn `78 px`) | `100 px` (btn `92 px`) | `97 px` (btn `90 px`) | **100% terlihat, tidak terpotong** |
| **`HasilEdomDosenPage` (`gridHasil`, 11 kolom) Lebar Efektif** | `1245 px` | `1215 px` | `1185 px` | Area fill 11 kolom |
| **`HasilEdomDosenPage` Total `MinimumWidth` (11 kolom)** | `834 px <= 1245 px` | `1043 px <= 1215 px` | `1251 px → diskalakan 0.94× = 1182 px <= 1185 px` | **0 px scroll horizontal** |
| **`HasilEdomDosenPage` `colGrafik (8%)` & `colDetail (8%)`** | `100 px / 100 px` | `97 px / 97 px` | `95 px / 95 px` | **Keduanya tampil penuh** |
| **`FormDetailHasilEdomMatkulDosen` Header + 3 StatCard** | `74 px + 111 px` | `91 px + 141 px` | `109 px + 168 px` | **0 px overlap**, badge kanan terukur otomatis |
| **`FormDetailAkun` Modal** | `640 × 560 px` | `800 × 694 px` (`AutoScroll`) | `960 × 684 px` (`AutoScroll`) | Tidak terpotong di 768px |
| **Dasbor Admin / Dosen / Mahasiswa (`tblMain.RowStyles(0)`)** | `113 px` | `144 px` | `171 px` | Sinkron dengan `StatCard.GetRequiredHeight()` |

---

## 6. Daftar Commit & Saran Uji Manual di Layar

### Riwayat Commit di Branch `fix/qa-final`
1. `0d5fd6a` — `fix: prevent runtime crashes, thread-safety bugs, and DB-down failures`
2. `f67b70e` — `fix: preserve student draft comments, add transactions, and fix SQL/validation bugs`
3. `7c128a3` — `fix: enforce role/privacy guards, session cleanup, and safe CSV export`
4. `bfa4638` — `fix: eliminate GDI+ resource leaks, fix Fuzzy chart/button rendering, and guard double-clicks`
5. `ab7e377` — `fix: add global exception handler, polish UI copy, and clean up dead handlers`
6. `d468261` — `docs: add QA audit and verification report`
7. `72e0f55` — `fix: enforce inclusive EDOM schedule, allow overdue finalization, and clarify reopen copy`
8. `a494cdb` — `fix: update admin sort default, add F11 fullscreen, enforce BCrypt-only verify, and fix Kelas label`
9. `e4fd067` — `fix: resolve DPI overlap and clipping in StatCard, GridHelper, and FormDetailHasilEdomDosen`
10. `b91754e` — `fix: apply DPI-aware header, StatCard, and no-horizontal-scroll layout to sibling modals and pages`

### Daftar Uji Manual Wajib di Mesin Lokal (Verifikasi Layar + DB + Python)
1. **Verifikasi Visual DPI (100%, 125%, 150% pada 1366×768):**
   - Buka **Admin → Hasil EDOM → Lihat Detail (`FormDetailHasilEdomDosen`)**: pastikan 3 kartu ringkasan tidak saling menimpa, jarak judul ke baris NIP lega, seluruh 10 kolom termasuk **GRAFIK** tampil tanpa scroll horizontal, lencana `"Sudah Terisi (1 Mhs)"` & `"Belum Dipublikasi"` rapi (tooltip muncul saat hover), dan border kolom/header seragam.
   - Cek juga `FormDetailHasilEdomMatkulDosen`, `FormGrafikFuzzy` (label sumbu Y `"Membership"` tegak -90°), `FormDetailAkun` (password tersembunyi default), `HasilEdomAdminPage`, `HasilEdomDosenPage` (11 kolom tanpa scroll horizontal), dan ketiga Dasbor.
2. **Verifikasi Keputusan 1–3 (Jadwal Inklusif & Finalisasi Pasca Tenggat):**
   - Set `tanggal_tutup_edom = hari ini` & `status_edom = 'dibuka'` → pastikan mahasiswa **masih bisa** melihat, mengisi, menyimpan draft (termasuk komentar lintas tab), dan mengirim EDOM; timer tidak menutupnya di hari yang sama.
   - Set `tanggal_tutup_edom = kemarin` (dan uji juga `tanggal_selesai = kemarin`) → pastikan mahasiswa ditolak dengan pesan bahasa Indonesia jelas, dan periode terfinalisasi otomatis (atau bisa diklik **Kirim Hasil** manual).
3. **Verifikasi Keputusan 4–5:**
   - Uji `F11` (masuk/keluar fullscreen borderless) & `Esc` (keluar fullscreen) di `MainForm`.
   - Uji dropdown Filter `HasilEdomAdminPage` (default `Nama Dosen (A - Z)`, tanpa opsi skor).
   - Uji login akun BCrypt (`admin`/`adminEdomK4`) & pastikan password plaintext di DB ditolak; cek label `"Kelas"` (tanpa `*`) di `FormMahasiswa`.
