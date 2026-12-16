# Fitur Stok Menu — Design (perubahan sedang)

Tanggal: 2026-12-16

## Intent

Menu punya stok. Menu habis tidak bisa diinput di transaksi; jumlah yang
melebihi stok ditolak dengan popup sisa stok. Tujuan utama: **tanpa celah** —
stok tidak boleh bisa minus/oversell, termasuk saat dua kasir bertransaksi
bersamaan.

## Keputusan (disetujui)

1. Stok dikurangi **atomik saat Simpan** (commit), di dalam transaksi DB yang
   sama dengan insert transaksi/detail. Cek di tombol `+` hanya untuk UX cepat.
2. `FormCariMenu`: menu stok 0 tetap tampil, ditandai `(HABIS)` dan tak bisa
   dipilih.
3. Seed `eyala.sql`: semua 118 menu diberi `stok = 100` supaya demo langsung
   jalan.
4. `FormMenu`: baris ListView ditandai bila stok menipis (`<= 5`).

## Non-goals

- Tidak ada stok harian / reset otomatis. Satu angka stok per menu.
- Tidak ada halaman riwayat stok masuk/keluar (bukan permintaan).
- Stok tidak ditampilkan di struk.

## Skema DB

`eyala.sql`, tabel `menu` — tambah kolom + jaminan DB:

```sql
stok INT NOT NULL DEFAULT 0,
CONSTRAINT ck_menu_stok CHECK (stok >= 0)
```

Seed `INSERT INTO menu (...)` diberi kolom `stok` = 100 tiap baris.

## Perubahan (file)

### `FormMenu.vb` / `FormMenu.Designer.vb`
- Kontrol baru: `TextBox5` (Stok) + `Label6` ("Stok") di `GroupBox1`, KeyPress
  angka saja.
- `MuatGrid`: sertakan `m.stok`; tambah kolom ListView "Stok"; tandai baris
  `stok <= 5` (warna/teks menipis).
- `ListView1_Click` (mode edit): isi TextBox5 dari stok menu terpilih.
- `SimpanData`: validasi stok integer `>= 0`; sertakan di INSERT & UPDATE.
- `ModeTambah`: kosongkan/`0` TextBox5.
- `AturTataLetak`: posisikan Label6/TextBox5; sesuaikan lebar kolom ListView.

### `FormCariMenu.vb` / Designer
- `MuatGrid`: SELECT `m.stok`, tambah kolom ListView "Stok".
- Baris `stok <= 0`: teks nama diberi sufiks `(HABIS)`, tandai warna; simpan
  stok di `Tag` (jadi perlu struktur Tag menyimpan stok juga).
- `ListView1_DoubleClick`: tolak bila stok 0 → popup, jangan tutup form.

### `FormTransaksi.vb`
- `Button4_Click` (pilih menu): query/baca stok menu terpilih, simpan di field
  `_stokMenu` (dan id menu).
- `Button5_Click` (`+`): total qty (termasuk gabungan menu sama) > `_stokMenu`
  → popup `"Stok menu <nama> tinggal <n>."`, batal.
- `Button2_Click` (Simpan): per baris keranjang jalankan
  `UPDATE menu SET stok = stok - @qty WHERE id_menu = @id AND stok >= @qty`.
  Bila `ExecuteNonQuery()` = 0 → `tr.Rollback()` + pesan `"Stok menu ... tidak
  cukup, transaksi dibatalkan."`. Ini penjamin anti-oversell (atomik).

## Verification

- Build `bin\Debug` exit 0.
- Harness DB (`eyala_test`):
  - `UPDATE ... WHERE stok >= @qty` mengembalikan 1 baris saat cukup, 0 saat
    kurang; stok tak pernah negatif walau request berlebih.
  - `CHECK (stok >= 0)` menolak `UPDATE menu SET stok = -1`.
  - set stok 1 → dua update `-1` berturut: satu sukses, satu 0 baris (bukti
    anti-oversell).
- Uji manual: menu stok 0 muncul `(HABIS)` & tak bisa dipilih; input qty > stok
  → popup sisa stok; Simpan saat stok cukup → stok berkurang.
