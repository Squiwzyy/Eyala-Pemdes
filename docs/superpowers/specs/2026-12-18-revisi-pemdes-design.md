# Design — Revisi PEMDES: meja terpakai, tombol qty, rekap menu

Tanggal: 2026-12-18
Status: menunggu persetujuan

## Tujuan
1. **Transaksi — nomor meja**: nomor meja yang sudah dipakai (transaksi DINE IN hari ini)
   tidak muncul lagi di combo. Ada tombol **Reset Meja** untuk membebaskan nomor tertentu.
2. **Transaksi — tombol qty**: hapus total tombol `+`/`-` di bawah grid. Tambah/kurangi
   menu cukup lewat tombol baris input (`Button5` `+` tambah menu, `btnHapusKeranjang` `-` hapus baris).
3. **Laporan — rekap menu**: rekap per nama menu (Total Terjual qty + Total Rp) sesuai filter,
   tampil di **tab baru "Rekap Menu"** dan ikut masuk **Report Viewer** (satu laporan, dua tabel).

## Keputusan (dari user)
- Meja "terpakai" = transaksi **DINE IN hari ini**. Reset Meja bisa membebaskan nomor tsb.
- Reset Meja: **dialog pilih dari daftar** meja terpakai hari ini (bukan InputBox).
- Report Viewer: **satu laporan, dua tabel** (daftar transaksi + rekap menu di bawahnya).
- Kolom rekap: **Nama Menu | Total Terjual (qty) | Total Rp**.
- Rekap ikut **semua filter aktif** (tanggal + jenis pesanan + metode bayar + kasir).
- Default qty `TextBox7 = 1` (sudah dikerjakan; ikut di-commit).

## Perubahan

### A. Tabel penanda meja terpakai
- Tambah tabel di `eyala.sql`:
  ```sql
  CREATE TABLE meja_terpakai (
      nomor_meja VARCHAR(10) NOT NULL,
      tanggal    DATE        NOT NULL,
      PRIMARY KEY (nomor_meja, tanggal)
  );
  ```
- Alasan: "reset" harus membebaskan meja tanpa mengubah data `transaksi`. Murni menurunkan
  dari `transaksi` tidak mendukung reset.

### B. FormTransaksi — filter meja + reset meja + hapus tombol bawah
- **Filter combo**: isi `cbNoMeja` dinamis dari 1..20 dikurangi nomor yang ada di
  `meja_terpakai` untuk `CURDATE()`. Method baru `MuatNomorMeja()`; dipanggil saat Load dan
  setiap kali form di-reset (setelah simpan). Daftar statis di Designer tetap sbg sumber angka 1..20
  (dibaca, lalu di-clear & diisi ulang di kode).
- **Tandai terpakai**: di `Button2_Click` (dalam transaksi DB yang sama), setelah insert header
  DINE IN: `INSERT IGNORE INTO meja_terpakai (nomor_meja, tanggal) VALUES (@meja, @tgl)`.
  Hanya bila `jenis = DINE IN`.
- **Tombol Reset Meja**: tombol baru `btnResetMeja` dekat combo meja. Klik →
  dialog dibangun di kode (ListBox berisi meja terpakai hari ini + tombol "Bebaskan"/"Tutup").
  "Bebaskan" → `DELETE FROM meja_terpakai WHERE nomor_meja=@n AND tanggal=CURDATE()`,
  lalu `MuatNomorMeja()`. Sumber tombol: tombol baru di Designer (`Name = btnResetMeja`).
- **Hapus tombol bawah grid**: hapus `btnTambahKeranjang` + `btnKurangKeranjang` dari Designer
  (New, blok definisi, `Controls.Add`, `Friend WithEvents`), hapus `AturTombolKeranjang` + call-nya,
  hapus handler `btnTambahKeranjang_Click`/`btnKurangKeranjang_Click`, helper `SetQty`/`BarisKeranjang`,
  dan reservasi tinggi tombol di `AturGrid`. Hapus penulisan `row.Tag` (tak ada pemakai).

### C. FormLaporan — tab Rekap Menu + Report Viewer
- Designer: tab baru `tabRekap` ("Rekap Menu") berisi `dgvRekap` (kolom: Nama Menu | Total Terjual | Total Rp).
- Query rekap di `MuatLaporan()` (pakai `BangunFilter` yang sama):
  ```sql
  SELECT m.nama_menu, SUM(d.jumlah) AS qty, SUM(d.sub_total) AS total
  FROM detail_transaksi d
  JOIN transaksi t ON d.id_transaksi = t.id_transaksi
  JOIN menu m ON d.id_menu = m.id_menu
  WHERE t.tanggal >= @awal AND t.tanggal < @akhir <klausa>
  GROUP BY d.id_menu, m.nama_menu
  ORDER BY qty DESC
  ```
  Hasil → `dgvRekap` + DataTable kedua untuk Report Viewer.
- `DaftarTransaksi.rdlc`: tambah dataset `RekapMenu` (field menu, qty, total) + tablix kedua
  "Rekap Menu" di bawah tablix transaksi. `IsiReport()` menambah
  `ReportDataSource("RekapMenu", dtRekap)`.

## Yang TIDAK berubah
- Stok, struk, detail transaksi, RBAC, QRIS/TUNAI: tak tersentuh.
- Perilaku simpan (header+detail+stok dalam satu transaksi): tetap; hanya ditambah 1 insert meja.

## Verifikasi (TDD, harness PowerShell + MySQL + reflection)
1. `meja_terpakai` ada di skema; `eyala_test` ter-build.
2. Simpan DINE IN hari ini → nomor hilang dari daftar combo; Take Away tak menandai meja.
3. Reset Meja → nomor bebas lagi (muncul di combo).
4. Tombol bawah grid hilang; `Button5` + `btnHapusKeranjang` tetap jalan.
5. Rekap: query benar (contoh 2 pelanggan ×2 mie → qty 4); tab `dgvRekap` terisi; RDLC dua dataset
   terbaca tanpa error (`LoadReportDefinition`).
6. Regresi: harness lama (metode/transfer/qris/akses/stok/keranjang) tetap hijau; build `bin\Debug` exit 0.

## Catatan
- Tanggal "hari ini" memakai `CURDATE()` MySQL (konsisten dengan zona server).
- Reset Meja hanya membebaskan penanda; tidak mengubah/menghapus transaksi.