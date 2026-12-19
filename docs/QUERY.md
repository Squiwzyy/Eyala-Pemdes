# Query SQL per Form — Eyala

Daftar seluruh query SQL di kode `.vb` beserta fungsinya. Semua query memakai **parameter `@...`** (aman dari SQL injection). `AmbilData` = pembungkus SELECT → DataTable; `Jalankan` = pembungkus INSERT/UPDATE/DELETE.
Tidak ada query di: `FormSideBar.vb`, `Sesi.vb`, `Pengaturan.vb`, `Program.vb`.

---

## Koneksi.vb — `NextKode` (baris 65)
```sql
SELECT COALESCE(MAX(CAST(SUBSTRING(<kolomPk>, <lenPrefix+1>) AS UNSIGNED)), 0)
FROM <tabel> WHERE <kolomPk> LIKE @p        -- @p = prefix%
```
**Fungsi:** membuat kode/ID berikutnya otomatis (mis. `JNS-004`, `M-118`, `TRX-20261216-0007`). Ambil angka terbesar berawalan tertentu, +1, format jadi kode urut. Nama tabel/kolom berasal dari kode program, bukan input user.
**Dipakai:** `JNS-`/`jenis_menu`/`id_jenis`, `M-`/`menu`/`id_menu`, `TRX-yyyyMMdd-`/`transaksi`/`id_transaksi`.

---

## FormLogin.vb — `ProsesLogin` (baris 51)
```sql
SELECT id_pengguna, username, nama_lengkap, peran, password
FROM pengguna WHERE username = @u AND aktif = 1 LIMIT 1
```
**Fungsi:** cek login. Ambil 1 pengguna aktif dengan username itu, lalu bandingkan password. Datanya dipakai mengisi sesi setelah berhasil.

---

## FormDashboard.vb
```sql
-- baris 185 — total omzet periode
SELECT COALESCE(SUM(grand_total),0) FROM transaksi
WHERE tanggal >= @awal AND tanggal < @akhir

-- baris 193 — jumlah transaksi periode
SELECT COUNT(*) FROM transaksi WHERE tanggal >= @awal AND tanggal < @akhir

-- baris 200 — jumlah item/menu terjual periode
SELECT COALESCE(SUM(d.jumlah),0) FROM detail_transaksi d
JOIN transaksi t ON d.id_transaksi = t.id_transaksi
WHERE t.tanggal >= @awal AND t.tanggal < @akhir

-- baris 208 — menu terlaris #1 periode
SELECT m.nama_menu, SUM(d.jumlah) AS total FROM detail_transaksi d
JOIN transaksi t ON d.id_transaksi = t.id_transaksi
JOIN menu m ON d.id_menu = m.id_menu
WHERE t.tanggal >= @awal AND t.tanggal < @akhir
GROUP BY m.id_menu, m.nama_menu ORDER BY total DESC LIMIT 1

-- baris 222 — 5 transaksi terakhir (tanpa filter tanggal)
SELECT id_transaksi, tanggal, nama_pelanggan, grand_total FROM transaksi
ORDER BY id_transaksi DESC LIMIT 5
```
**Fungsi:** isi kartu KPI dashboard (omzet, jumlah transaksi, item terjual), menu terlaris, dan daftar aktivitas terkini.

---

## FormTransaksi.vb — `Button2_Click` (simpan, transaksi DB)
```sql
-- baris 630 — header nota (1 baris)
INSERT INTO transaksi
(id_transaksi, tanggal, nama_pelanggan, grand_total, bayar, kembalian,
 jenis_pesanan, nomor_meja, metode_bayar, id_kasir)
VALUES (@id, @tgl, @pel, @total, @bayar, @kembali, @jenis, @meja, @metode, @kasir)

-- baris 656 — rincian item (1 baris per menu di keranjang)
INSERT INTO detail_transaksi (id_transaksi, id_menu, jumlah, harga_satuan, sub_total)
VALUES (@id, @menu, @qty, @harga, @sub)

-- kurangi stok menu secara atomik (0 baris = stok tak cukup -> rollback)
UPDATE menu SET stok = stok - @qty WHERE id_menu = @menu AND stok >= @qty
```
**Fungsi:** menyimpan satu nota (header) + semua itemnya, sekaligus **mengurangi stok** tiap menu. Dijalankan di dalam **satu transaksi DB** (`BeginTransaction`/`Commit`/`Rollback`), jadi header, detail, dan stok konsisten. Predikat `stok >= @qty` menolak penjualan melebihi stok (anti-oversell). `@metode` hanya boleh bernilai `TUNAI` atau `QRIS` (ENUM `metode_bayar`). **Terkait:** `NextKode("TRX-...")` (baris 340) untuk membuat nomor nota.

**Meja terpakai (Dine In):**
```sql
-- MuatNomorMeja / MejaTerpakaiHariIni — nomor meja yang sudah dipakai hari ini
SELECT nomor_meja FROM meja_terpakai WHERE tanggal = CURDATE()

-- Button2_Click — tandai meja terpakai saat simpan DINE IN (dalam trx DB yang sama)
INSERT IGNORE INTO meja_terpakai (nomor_meja, tanggal) VALUES (@n, CURDATE())

-- BebaskanMeja (tombol Reset Meja) — bebaskan satu nomor
DELETE FROM meja_terpakai WHERE nomor_meja = @n AND tanggal = CURDATE()
```
**Fungsi:** combo meja hanya menampilkan 1..20 yang belum dipakai hari ini; `INSERT IGNORE` mencegah dobel bila dua kasir menyimpan meja sama; **Reset Meja** menghapus penanda (tidak mengubah data transaksi) agar nomor bisa dipakai lagi.

---

## FormJenisMenu.vb
```sql
-- baris 78 — muat grid
SELECT id_jenis, nama_jenis, deskripsi FROM jenis_menu ORDER BY id_jenis

-- baris 163 — cegah nama ganda
SELECT COUNT(*) FROM jenis_menu WHERE nama_jenis = @nama AND id_jenis <> @id

-- baris 172 — ubah
UPDATE jenis_menu SET nama_jenis = @nama, deskripsi = @desk WHERE id_jenis = @id

-- baris 176 — tambah
INSERT INTO jenis_menu (id_jenis, nama_jenis, deskripsi) VALUES (@id, @nama, @desk)
```
**Fungsi:** CRUD jenis/kategori menu + cek nama duplikat sebelum simpan/ubah. ID baru dari `NextKode("JNS-")`.

---

## FormMenu.vb
```sql
-- baris 82 — isi combo jenis
SELECT id_jenis, nama_jenis FROM jenis_menu ORDER BY nama_jenis

-- baris 101 — muat grid
SELECT m.id_menu, j.nama_jenis, m.nama_menu, m.satuan, m.harga, m.stok, m.id_jenis
FROM menu m JOIN jenis_menu j ON m.id_jenis = j.id_jenis ORDER BY m.id_menu

-- baris 206 — cek menu sudah dipakai transaksi (penjaga hapus)
SELECT COUNT(*) FROM detail_transaksi WHERE id_menu = @id

-- baris 212 — hapus
DELETE FROM menu WHERE id_menu = @id

-- baris 249 — ubah
UPDATE menu SET nama_menu = @nama, id_jenis = @jenis, satuan = @satuan, harga = @harga, stok = @stok
WHERE id_menu = @id

-- baris 253 — tambah
INSERT INTO menu (id_menu, nama_menu, id_jenis, satuan, harga, stok)
VALUES (@id, @nama, @jenis, @satuan, @harga, @stok)
```
**Fungsi:** CRUD menu (termasuk **stok**). `JOIN` agar nama jenis tampil (bukan id). Cek `COUNT` mencegah hapus menu yang sudah pernah dipakai transaksi. ID baru dari `NextKode("M-")`.

---

## FormLaporan.vb
```sql
-- baris 44 — isi combo filter Kasir
SELECT id_pengguna, nama_lengkap FROM pengguna WHERE peran = 'KASIR' ORDER BY nama_lengkap

-- baris 108 — ringkasan (jumlah nota + total omzet)
SELECT COUNT(*) AS jml, COALESCE(SUM(t.grand_total),0) AS total
FROM transaksi t WHERE t.tanggal >= @awal AND t.tanggal < @akhir <klausa>

-- baris 115 — total item terjual
SELECT COALESCE(SUM(d.jumlah),0) AS menu FROM detail_transaksi d
JOIN transaksi t ON d.id_transaksi = t.id_transaksi
WHERE t.tanggal >= @awal AND t.tanggal < @akhir <klausa>

-- baris 122 — daftar transaksi (grid + Report Viewer/RDLC)
SELECT t.id_transaksi, t.tanggal, p.nama_lengkap AS kasir,
       t.nama_pelanggan, t.nomor_meja, t.metode_bayar, t.grand_total
FROM transaksi t LEFT JOIN pengguna p ON t.id_kasir = p.id_pengguna
WHERE t.tanggal >= @awal AND t.tanggal < @akhir <klausa>
ORDER BY t.tanggal

-- AmbilRekapMenu — rincian menu per transaksi (tab "Rekap Menu" + dataset RDLC RekapMenu)
SELECT t.id_transaksi, t.tanggal, t.grand_total, m.nama_menu,
       COALESCE(d.jumlah,0) AS qty, COALESCE(d.sub_total,0) AS total
FROM detail_transaksi d
JOIN transaksi t ON d.id_transaksi = t.id_transaksi
JOIN menu m ON d.id_menu = m.id_menu
WHERE t.tanggal >= @awal AND t.tanggal < @akhir <klausa>
ORDER BY t.tanggal, t.id_transaksi, d.id_detail
```
**Fungsi:** laporan penjualan — ringkasan, total item, daftar transaksi (grid & RDLC), dan **rekap menu per transaksi** untuk tab "Rekap Menu" dan tablix kedua di Report Viewer. Tiap transaksi ditampilkan sebagai baris header (ID + tanggal + grand total) diikuti rincian menunya (Nama Menu | Qty | Sub Total Rp). `LEFT JOIN` agar transaksi tanpa kasir tetap muncul.
**`<klausa>`** dari `BangunFilter` (kondisional): `AND t.jenis_pesanan = @jenis`, `AND t.metode_bayar = @metode`, `AND t.id_kasir = @kasir`. Filter tanggal **setengah terbuka**: `>= awal AND < (akhir + 1 hari)`.

---

## FormDetailTransaksi.vb
```sql
-- baris 57 — header + kasir
SELECT t.id_transaksi, t.tanggal, t.nama_pelanggan, t.grand_total, t.bayar, t.kembalian,
       t.jenis_pesanan, t.nomor_meja, t.metode_bayar, p.nama_lengkap, p.username
FROM transaksi t LEFT JOIN pengguna p ON p.id_pengguna = t.id_kasir
WHERE t.id_transaksi = @id

-- baris 93 — rincian item
SELECT m.nama_menu, d.jumlah, d.harga_satuan, d.sub_total
FROM detail_transaksi d INNER JOIN menu m ON m.id_menu = d.id_menu
WHERE d.id_transaksi = @id ORDER BY d.id_detail
```
**Fungsi:** menampilkan 1 nota lengkap (header + kasir + rincian) untuk layar detail dan cetak ulang.

---

## FormCariMenu.vb — `MuatGrid` (baris 28)
```sql
SELECT m.id_menu, m.nama_menu, j.nama_jenis, m.satuan, m.harga, m.stok
FROM menu m JOIN jenis_menu j ON m.id_jenis = j.id_jenis
<WHERE m.nama_menu LIKE @q OR j.nama_jenis LIKE @q>   -- hanya jika ada kata kunci
ORDER BY m.id_menu
```
**Fungsi:** daftar menu di dialog pencarian saat transaksi (termasuk **stok**). Ada kata kunci → filter nama menu/jenis (`LIKE`); kosong → tampilkan semua. Menu stok 0 ditandai "HABIS" dan tak bisa dipilih.

---

## Struk.vb
```sql
-- baris 18 — header (pola sama dgn DetailTransaksi)
SELECT t.id_transaksi, t.tanggal, t.nama_pelanggan, t.grand_total, t.bayar, t.kembalian,
       t.jenis_pesanan, t.nomor_meja, t.metode_bayar, p.nama_lengkap, p.username
FROM transaksi t LEFT JOIN pengguna p ON p.id_pengguna = t.id_kasir
WHERE t.id_transaksi = @id

-- baris 26 — rincian item
SELECT m.nama_menu, d.jumlah, d.harga_satuan, d.sub_total
FROM detail_transaksi d INNER JOIN menu m ON m.id_menu = d.id_menu
WHERE d.id_transaksi = @id ORDER BY d.id_detail
```
**Fungsi:** sumber data cetak struk (header + item), lalu diformat jadi teks struk fixed-width. Sama polanya dengan DetailTransaksi, beda tujuan (cetak).

---

## Ringkasan pola
- **Baca untuk tampil:** SELECT (grid, combo, dashboard, laporan, struktur nota).
- **Tambah:** INSERT + `NextKode` (auto ID).
- **Ubah:** UPDATE.
- **Hapus:** DELETE (dengan cek `COUNT` pemakaian).
- **Stok:** `UPDATE menu SET stok = stok - @qty WHERE ... AND stok >= @qty` (atomic, cegah oversell) + `CHECK (stok >= 0)` di DB.
- **Cari:** LIKE (`FormCariMenu`).
- **Agregat:** SUM / COUNT / GROUP BY (dashboard & laporan).
- **Dinamis:** WHERE kondisional (filter laporan) + nama tabel NextKode (dari kode, bukan user).