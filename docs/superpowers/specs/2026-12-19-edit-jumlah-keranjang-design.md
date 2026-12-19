# Design — Edit jumlah lewat klik baris keranjang + Jumlah NumericUpDown

Tanggal: 2026-12-19
Status: disetujui

## Tujuan
1. Klik baris di grid transaksi → baris input terisi (Id, Menu, Jenis, Jumlah, Harga, Sub Total),
   sama seperti saat memilih menu, lalu Jumlah bisa diubah.
2. Kolom **Jumlah** memakai `NumericUpDown` (panah naik/turun, min 1, maks 1000, default 1)
   menggantikan `TextBox7`.
3. Tombol **+** tetap untuk memasukkan menu terpilih ke keranjang; saat baris diklik (mode edit)
   tombol **+** meng-**set** Jumlah baris itu ke nilai baru. Tombol **−** tetap menghapus baris.

## Perubahan
- **Designer `FormTransaksi.Designer.vb`**: tipe kontrol `TextBox7` diganti `NumericUpDown`
  (Name tetap `TextBox7`), `Minimum=1`, `Maximum=1000`, `Value=1`, `TextAlign=Right`.
- **`FormTransaksi.vb`**:
  - `BersihBarisInput` / `Button4_Click`: `TextBox7.Value = 1`.
  - Hapus `TextBox7_KeyPress`; ganti `TextBox7_TextChanged` → `TextBox7_ValueChanged`
    (`TextBox9 = FormatRupiah(TextBox7.Value * ParseAngka(TextBox8.Text))`).
  - Field `_barisEdit As DataGridViewRow`.
  - `DataGridView1_CellClick` → `MulaiEditBaris(row)` (isi input + `_stokMenu` dari `row.Tag`, fokus Jumlah).
  - `Button5_Click`: validasi `TextBox7.Value`; bila `_barisEdit` aktif → cek stok (qty ≤ stok),
    set qty/sub baris, bersihkan input, keluar mode edit. Selain itu perilaku lama (tambah/gabung)
    dan menyimpan `row.Tag = _stokMenu` untuk validasi edit.
  - `Button4_Click` (pilih menu baru), `btnHapusKeranjang_Click` (hapus baris yang diedit),
    `ResetForm`: keluar mode edit + bersihkan input bila perlu.

## Verifikasi
Harness `eyala_edit_row_test.ps1`: TextBox7 bertipe NumericUpDown (min/max), `MulaiEditBaris`
mengisi input, ubah Jumlah + "+" men-set qty/sub (bukan menambah), baris tidak bertambah,
input bersih kembali. Update harness lama yang memakai `TextBox7.Text` → `.Value`.
Regresi semua harness + build exit 0.
