# Skrip Demo — Eyala (Aplikasi Kasir)

Durasi ±10 menit. Rubrik: kelompok A = 55% (Auto Generate, Error Handling, Form Lengkap, Nota, Report), individu B = 45% (Code, Query).
Tanda **[A-n]** / **[B-n]** = poin rubrik yang kena di langkah itu.

## Persiapan (5 menit sebelum tampil)
- [ ] XAMPP → start **MySQL**. Import `eyala.sql` (phpMyAdmin → Import) supaya DB bersih + seed (13 jenis, 118 menu, semua menu stok 100).
- [ ] Jalankan dari VS (F5) atau folder `bin\Debug` lengkap (DLL ReportViewer harus ada).
- [ ] Pastikan sudah ada **beberapa transaksi** hari ini (biar Dashboard & Laporan berisi).
- [ ] Printer/PDF default siap (untuk struk & report).
- [ ] Ingat akun: `owner/owner123`, `kasir01/kasir123`.

---

## Skenario Demo

### 1. Login & Error Handling — [A-2][A-3][B-6]
- Login **`kasir01` / `salah`** → muncul label "Username atau password salah".
- Login **`kasir01` / `kasir123`** → masuk.
- *Jelaskan:* login dibandingkan ke kolom `password`; semua akses DB pakai `Try…Catch` + pesan.

### 2. Hak Akses per Peran (Form Lengkap) — [A-3][B-6]
- Tunjukkan sidebar sebagai **KASIR**: aktif **Transaksi**, **Menu**, **Laporan**, sisanya disabled.
- Logout, login **`owner`** → aktif **Dashboard**, **Jenis Menu**, **Menu**, **Laporan** (tanpa Transaksi).
- *Jelaskan:* aturan terpusat di `Sesi.BolehAkses` (`Sesi.vb`); ini fitur, bukan bug.

### 3. Auto Generate ID — [A-1]
- Sebagai **OWNER**: buka **Jenis Menu** → **Tambah** → kolom ID otomatis `JNS-00x`.
- Buka **Menu** (OWNER atau KASIR) → **Tambah** → ID otomatis `M-00x`.
- *Jelaskan:* `NextKode()` (`Koneksi.vb`) ambil nomor terbesar + 1.

### 4. CRUD + Validasi — [A-2][A-3][B-7]
- **Menu**: coba **hapus** menu yang sudah dipakai transaksi → ditolak ("tidak bisa dihapus").
- Hapus menu yang belum dipakai → berhasil (konfirmasi).
- *Jelaskan:* query `SELECT COUNT(*) FROM detail_transaksi WHERE id_menu=@id` sebagai penjaga.

### 5. Transaksi (Kasir) — [A-2][A-3][B-7]
- Login **`kasir01`** → **Transaksi**.
- **Cari Menu**: ketik kata kunci (mis. "es") → filter `LIKE`. Sebelum menu dipilih, **Jumlah** dan **Sub Total** tampil kosong; setelah menu dipilih keduanya terisi (Jumlah = 1). Atur **Jumlah** (NumericUpDown), lalu tekan tombol **+** di baris input untuk masuk keranjang; baris input kembali kosong.
- **Edit jumlah**: klik satu baris di tabel keranjang → baris input terisi lagi → ubah **Jumlah** → tekan **+** → jumlah baris itu di-set ke nilai baru (bukan ditambah). Tombol **−** menghapus baris terpilih.
- (Lihat kolom **Stok**.) Menu dengan stok 0 tampil merah + "HABIS" dan **tak bisa dipilih**.
- Metode bayar baru **bisa dipilih setelah ada menu** di keranjang (sebelum itu combobox abu-abu).
- Isi nama pelanggan, pilih **Dine In** + nomor meja. Nomor meja yang sudah terpakai hari ini **tidak muncul** di combo.
- Tombol **Reset Meja** → pilih nomor dari daftar meja terpakai → **Bebaskan** → nomor itu muncul lagi di combo (data transaksi tidak berubah).
- Pilih metode **TUNAI**.
- Bayar **kurang** dari total → ditolak. Bayar **pas/lebih** → simpan → **struk muncul**.
- Ganti metode bayar jadi **QRIS** → muncul **popup gambar QR QRIS** (tinggal di-scan). Metode sah hanya **TUNAI** dan **QRIS**.
- *Jelaskan:* simpan header+detail dalam **satu transaksi DB** (commit/rollback), sekaligus kurangi stok menu.

### 6. Nota / Struk — [A-4]
- Struk tampil di **Print Preview** (tinggi kertas pas isi) → **Print**.
- Pindah ke tab **Detail Transaksi** → buka nota tadi → **Cetak Ulang**.
- *Jelaskan:* `Struk.vb`, format fixed-width, cetak via `PrintDocument`.

### 7. Report — [A-5][B-7]
- Login **`owner`** → **Laporan**.
- Atur filter (tanggal/kasir/metode) → **Tampilkan** → grid + KPI terisi.
- Pindah tab **Rekap Menu** → rincian menu **per transaksi** sesuai filter: baris header transaksi (ID + tanggal + Total Rp, tebal/latar abu), lalu baris menu (**Nama Menu | Qty | Sub Total Rp**) di bawahnya.
- Pindah tab **Report Viewer** (RDLC `DaftarTransaksi.rdlc`) → memuat **dua tabel**: daftar transaksi + **Rekap Menu per transaksi** di bawahnya → **Print / Export PDF**.
- *(Bonus)* buka **Dashboard**: omzet, jumlah transaksi, menu terlaris otomatis.
- *Jelaskan:* filter tanggal setengah terbuka (`>= awal AND < akhir`).

### 8. Stok Menu — [A-2][A-3]
- Login **`kasir01`** atau **`owner`** → **Menu**: perhatikan kolom **Stok**; atur satu menu jadi `3` (kolom Stok) lalu **Simpan**.
- Login **`kasir01`** → **Transaksi** → **Cari Menu** → pilih menu tadi → isi **Jumlah `5`** → **+**.
- Muncul popup **"Stok menu ... tinggal 3."** → jumlah ditolak.
- Isi **Jumlah `3`** → **+** → masuk keranjang. Simpan transaksi → buka **Menu** lagi → stok menu itu jadi `0` (tampil merah/HABIS).
- *Jelaskan:* stok dikurangi **atomik di DB** saat Simpan (`UPDATE ... WHERE stok >= @qty`), jadi stok tak bisa minus walau dua kasir bersamaan; `CHECK (stok >= 0)` sebagai lapis kedua.

---

## Bagian Individu — Code & Query [B-6][B-7]
Tunjukkan 2–3 file ini saat ditanya:

- **Query berparameter** (aman SQL injection): `AmbilData("... WHERE username=@u", P("@u", username))` di `FormLogin.vb` / `Koneksi.vb`.
- **Query kompleks**: daftar transaksi (`FormLaporan.vb` — `JOIN` + `WHERE` dinamis + `ORDER BY`) dan menu terlaris (`FormDashboard.vb` — `SUM` + `GROUP BY`).
- **Auto Generate**: `NextKode` (`Koneksi.vb` — `MAX`+`SUBSTRING`).
- **Transaksi DB**: `BeginTransaction` / `Commit` / `Rollback` di `FormTransaksi.vb`.
- **Arsitektur**: module `Koneksi`/`Sesi`/`Struk`/`Pengaturan`; hak akses terpusat; semua method berkomentar; ada `README.md`.

---

## Antisipasi pertanyaan dosen
| Pertanyaan | Jawab |
|---|---|
| Kenapa SQL Injection aman? | Semua nilai lewat parameter `@...`, tak pernah disambung ke string query. |
| Kenapa password teks biasa? | Demi kemudahan tugas (diketahui kurang aman; produksi harus di-hash). |
| Kenapa menu tak bisa dihapus? | Ada data transaksi yang memakainya (FK + cek count) agar riwayat utuh. |
| Kenapa Report error di PC lain? | Butuh DLL ReportViewer 15 — jalankan dari `bin\Debug` lengkap, bukan `.exe` saja. |
| Kenapa OWNER tak bisa Transaksi? | Pemisahan peran memang dirancang begitu (OWNER = laporan). |

## Catatan
- Import DB dulu kalau layar kosong/error "Unknown database".
- Kalau struk/printer nyata beda tinggi: driver printer membulatkan ukuran kertas custom (preview sudah pas).