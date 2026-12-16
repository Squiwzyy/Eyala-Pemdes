# Pemetaan Rubrik Penilaian → Fitur Eyala

Rubrik: **Kelompok (A, bobot 55%)** = Auto Generate, Error Handling, Form Lengkap, Nota, Report.
**Individu (B, bobot 45%)** = Code, Query.
Nilai Akhir = (A × 0,55) + (B × 0,45).

Skrip demo langkah-demi-langkah ada di `docs/DEMO.md`. Dokumen ini fokus memetakan tiap kriteria ke bagian project.

---

## A. Penilaian Kelompok

### 1. Auto Generate — `NextKode()` (`Koneksi.vb:65`)
- ID otomatis: `JNS-001` (jenis menu), `M-001` (menu), `TRX-20261216-0001` (transaksi).
- **Demo:** klik Tambah di Jenis Menu / Menu / Transaksi → kolom ID terisi otomatis dan naik tiap tambah.
- **Alternatif tafsir (auto-generate laporan):** Dashboard menghitung omzet/jumlah/menu terlaris otomatis.

### 2. Error Handling — `Try…Catch` + validasi
- **DB:** semua akses DB dalam `Try…Catch` + `MessageBox` (mis. `FormLogin.vb`, `Struk.vb`, CRUD).
- **Validasi:** password salah (label error), field kosong, bayar tunai < total, metode wajib, Dine In wajib meja (`FormTransaksi.vb`); nama jenis ganda (`FormJenisMenu.vb:163`); larang hapus menu terpakai (`FormMenu.vb:206`).
- **Integritas:** `BeginTransaction` / `Commit` / `Rollback` (`FormTransaksi.vb`).
- **Demo:** sengaja salah login, kosongkan form, bayar kurang, hapus menu terpakai.

### 3. Form Lengkap — 9 form
`FormLogin`, `FormSideBar`, `FormDashboard`, `FormTransaksi`, `FormJenisMenu`, `FormMenu`, `FormLaporan`, `FormDetailTransaksi`, `FormCariMenu`.
- CRUD penuh (Jenis Menu, Menu), transaksi lengkap, navigasi sidebar, dan **hak akses per peran** (OWNER/ADMIN/KASIR) via `Sesi.BolehAkses`.
- **Demo:** login tiap peran → tombol/menu yang aktif berbeda.

### 4. Nota / Struk — `Struk.vb`
- Struk teks fixed-width, `PrintPreviewDialog`, tinggi kertas otomatis mengikuti isi.
- Cetak ulang dari `FormDetailTransaksi`.
- **Demo:** simpan transaksi → struk tampil → cetak → cetak ulang.

### 5. Report — `FormLaporan.vb` (+ `FormDashboard`)
- Filter (tanggal/kasir/jenis/metode) → grid + tab **Report Viewer** (`DaftarTransaksi.rdlc`) → print/export PDF.
- Dashboard: KPI omzet, jumlah transaksi, item terjual, menu terlaris.
- **Demo:** atur filter → Tampilkan → tab Report → PDF/print.

---

## B. Penilaian Individu

### 6. Code
- Struktur rapi: module `Koneksi`/`Sesi`/`Struk`/`Pengaturan`; form terpisah per tanggung jawab.
- Pola: query berparameter, transaksi DB (commit/rollback), RBAC terpusat, helper `AmbilData`/`Jalankan`/`P`/`FormatRupiah`.
- Semua method berkomentar + ada `README.md`.
- **Tunjukkan:** `Koneksi.vb`, `Sesi.vb`, `FormTransaksi.vb` (bagian simpan), `README.md`.

### 7. Query
- Variasi SQL: SELECT + JOIN, INSERT, UPDATE, DELETE, agregat SUM/COUNT, GROUP BY, LIKE (cari), WHERE dinamis (filter), MAX+SUBSTRING (`NextKode`).
- Detail lengkap di `docs/QUERY.md`.
- **Tunjukkan:** daftar transaksi (`FormLaporan.vb`) & menu terlaris (`FormDashboard.vb`).

---

## Ringkasan bobot
| Kriteria | Kelompok/Individu | Fitur utama | File kunci |
|---|---|---|---|
| Auto Generate | A-1 | `NextKode` (ID otomatis) | `Koneksi.vb` |
| Error Handling | A-2 | Try/Catch + validasi + rollback | banyak form |
| Form Lengkap | A-3 | 9 form + RBAC | semua form, `Sesi.vb` |
| Nota | A-4 | cetak struk + cetak ulang | `Struk.vb`, `FormDetailTransaksi.vb` |
| Report | A-5 | filter + RDLC + dashboard | `FormLaporan.vb`, `FormDashboard.vb` |
| Code | B-6 | arsitektur + komentar | `Koneksi.vb`, `Sesi.vb`, `README.md` |
| Query | B-7 | SQL berparameter & variatif | `docs/QUERY.md` |

## Catatan persiapan
- Import `eyala.sql` + MySQL jalan sebelum demo.
- Jalankan dari `bin\Debug` lengkap (butuh DLL ReportViewer), bukan `.exe` saja.
- Sediakan data transaksi agar laporan/dashboard tidak kosong.