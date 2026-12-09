# Desain: Form Laporan Penjualan (grid + detail + rekap harian)

Tanggal: 2026-12-07 (revisi)
Status: disetujui

## 1. Maksud dan alasan

Melengkapi halaman **Laporan Penjualan** aplikasi kasir Eyala untuk final project.
Bentuk final: daftar transaksi tampil di **DataGridView**, tiap transaksi bisa
dibuka **detail-nya di form terpisah** (`FormDetailTransaksi`, mirip struk), dan
versi **cetak/Excel** berupa **rekap harian** lewat RDLC.

Revisi ini menggantikan desain v1 (ReportViewer menampilkan daftar transaksi).
Alasan revisi: pemilik proyek ingin daftar transaksi di grid (bisa dilihat
nyaman), detail per transaksi di form sendiri, dan laporan cetak berupa rekap
harian.

## 2. Tujuan

- Menampilkan daftar transaksi sesuai filter di `DataGridView`, plus ringkasan
  (total penjualan, jumlah transaksi, rata-rata, menu terjual).
- Membuka **detail satu transaksi** di form terpisah: header (No, tanggal,
  pelanggan, pesanan, kasir, metode bayar) + rincian menu + total/bayar/kembalian.
- **Cetak ulang** struk transaksi itu dari form detail.
- **Cetak / export Excel rekap harian** (per tanggal: jumlah trx, total) lewat RDLC.

## 3. Di luar cakupan (non-goal)

- Grafik / chart.
- Laporan per menu atau per kasir sebagai halaman cetak terpisah.
- Jadwal / kirim otomatis.

## 4. Anti-goal (gagal walau "jalan")

- Angka laporan tidak sama dengan data DB.
- Menambah dependency baru yang harus di-install di komputer lain.
- Mengubah perilaku form lain yang sudah jalan (khususnya `FormTransaksi`).

## 5. Kondisi yang sudah ada

- `FormLaporan.Designer.vb`: panel filter, 4 kartu KPI, `pnlTotal`+status,
  `dgvLaporan` (grid daftar transaksi) dan `btnDetail` (di `pnlFilter`) **sudah
  ada** (diedit pemilik di VS). **`ReportViewer1` sudah dihapus** → **akan
  dikembalikan** di bawah grid untuk menampilkan + mencetak rekap harian.
- `FormLaporan.vb`: sudah berisi kode v1 (mengisi `ReportViewer1` dengan data
  `Transaksi`), tapi masih merujuk `ReportViewer1` yang sudah hilang → build
  gagal. Akan ditulis ulang (grid + KPI + rekap).
- `LaporanHarian.rdlc`: sekarang dataset `Transaksi` (daftar transaksi).
  **Akan dibalik** ke `RekapHarian`.
- `DataSetLaporan.xsd`: tabel `Transaksi`. **Akan dibalik** ke `RekapHarian`.
- `FormTransaksi.vb`: punya `CetakStruk()` (baris 606), `SusunBarisStruk()` (688),
  helper `Tengah`/`Potong`/`RataKanan`/`BarisInfo`, `AturKertas`, handler
  `Cetak_BeginPrint`/`Cetak_PrintPage` — semua **Private**. Ini sumber logika struk.
- `FormDetailTransaksi`: **belum ada** (form baru).
- `FormSideBar`: `bttnLaporan` sudah tersambung; hak akses `LAPORAN` untuk
  ADMIN/OWNER sudah jalan (tidak diubah lagi).
- NuGet `Microsoft.ReportingServices.ReportViewerControl.Winforms` terpasang.

### Peta kontrol `FormLaporan` (target)

| Kontrol | Isi |
|---|---|
| `lblTitle` | "Laporan Penjualan" |
| `dtpMulai`, `dtpSelesai` | Dari/Sampai Tanggal |
| `cbJenisPesanan`, `cbMetodeBayar`, `cbKasir` | filter |
| `btnTampilkan`, `btnReset`, `btnCetak` | aksi |
| `dgvLaporan` (sudah ada) | daftar transaksi sesuai filter |
| `btnDetail` (sudah ada, di `pnlFilter`) | buka `FormDetailTransaksi` untuk baris terpilih |
| `Panel1`/`lblKpi4Val`, `Panel2`/`Label11`, `Panel3`/`Label10`, `Panel4`/`Label12` | KPI |
| `Label13`, `Label14`, `Label15` | teks periode + status |
| `ReportViewer1` | **rekap harian** (surface cetak/Excel) |

## 6. Pendekatan yang dipertimbangkan

- **Detail per transaksi.**
  - **A. Form terpisah `FormDetailTransaksi` (dipilih).** Header + grid rincian +
    total, tombol "Cetak ulang" & "Tutup". Rapi, sesuai mockup.
  - B. Dialog berisi teks struk fixed-width. Ditolak: kurang rapi untuk dilihat,
    mockup sudah menentukan bentuk yang lebih baik.
- **Pakai ulang logika struk (untuk "Cetak ulang").**
  - **A. Tarik ke modul `Struk.vb` (dipilih).** `FormTransaksi` & `FormDetailTransaksi`
    sama-sama panggil. Satu layout struk, tidak ada duplikat.
  - B. Salin logika struk ke form detail. Ditolak: ~60 baris kembar yang bisa
    beda satu sama lain nanti.

## 7. Rancangan

### 7.1 FormLaporan (layout & alur)

```
filter (tanggal setengah terbuka · jenis · metode · kasir)   [Tampilkan][Reset][Cetak]
KPI: Total Penjualan | Jumlah Transaksi | Rata-rata | Menu Terjual
[dgvLaporan: No | Tanggal | ID | Kasir | Pelanggan | Meja | Metode | Total]   [Detail]
ReportViewer1 → rekap harian (print / export Excel)
```

Alur:

```
FormLaporan_Load
  -> IsiComboFilter() (jenis, metode, kasir)
  -> dtpMulai = awal bulan, dtpSelesai = hari ini
  -> MuatLaporan()

btnTampilkan -> MuatLaporan()
btnReset     -> filter default, MuatLaporan()
btnDetail    -> buka FormDetailTransaksi(id baris terpilih)
btnCetak     -> ReportViewer1.PrintDialog()  (rekap harian)

MuatLaporan():
  -> query daftar transaksi (rentang setengah terbuka + filter opsional)
  -> isi dgvLaporan
  -> hitung KPI (query ringkasan) -> kartu KPI, Label13/14/15
  -> query rekap harian -> isi ReportViewer1 (dataset "RekapHarian")
```

Semua akses DB lewat `AmbilData` berparameter, dibungkus `Try...Catch` + `MessageBox`.

### 7.2 Query

**Daftar transaksi (isi grid):**

```sql
SELECT t.id_transaksi, t.tanggal, p.nama_lengkap AS kasir,
       t.nama_pelanggan, t.nomor_meja, t.metode_bayar, t.grand_total
FROM transaksi t
LEFT JOIN pengguna p ON t.id_kasir = p.id_pengguna
WHERE t.tanggal >= @awal AND t.tanggal < @akhir
  [AND t.jenis_pesanan = @jenis]
  [AND t.metode_bayar  = @metode]
  [AND t.id_kasir      = @kasir]
ORDER BY t.tanggal
```

**Ringkasan (KPI)** dan **menu terjual** — sama seperti v1 (COUNT/SUM grand_total
dan SUM(d.jumlah)). Rata-rata = total/jumlah (0 bila jumlah = 0).

**Rekap harian (isi ReportViewer):**

```sql
SELECT DATE(t.tanggal) AS tanggal, COUNT(*) AS jumlah, COALESCE(SUM(t.grand_total),0) AS total
FROM transaksi t
WHERE t.tanggal >= @awal AND t.tanggal < @akhir
  [AND t.jenis_pesanan = @jenis]
  [AND t.metode_bayar  = @metode]
  [AND t.id_kasir      = @kasir]
GROUP BY DATE(t.tanggal)
ORDER BY DATE(t.tanggal)
```

- Rentang setengah terbuka: `@awal = dtpMulai`, `@akhir = dtpSelesai.AddDays(1)`.
- Filter kosong (combo "- Semua -") tidak menambah klausa. **Daftar klausa dan
  daftar parameter dibangun dari satu sumber** (lihat 7.3) supaya tidak pernah
  beda.
- Format uang `Rp #,##0` via `FormatRupiah()`.

### 7.3 Satu sumber klausa + parameter

Agar klausa `WHERE` dan daftar parameter tidak bisa desinkron, filter opsional
dibangun sekali:

```vb
' hasil: klausa (String) + daftar parameter (List(Of MySqlParameter))
Private Function BangunFilter() As (Klausa As String, Params As List(Of MySqlParameter))
```

Ketiga query memakai `BangunFilter()` yang sama.

### 7.4 FormDetailTransaksi (form baru)

Read-only. Kontrol:

```
"Detail transaksi"
Header (label pasangan label:nilai):
  No · Tanggal · Pelanggan · Pesanan (jenis + meja bila DINE IN) · Kasir · Metode bayar
dgvDetail: Menu | Qty | Harga | Subtotal
Footer: Jumlah item · Grand Total · Bayar · Kembalian (Kembalian hanya bila TUNAI)
[Cetak ulang]  [Tutup]
```

- Konstruktor/`Show(idTransaksi)` menerima `id_transaksi`.
- Query header:
  ```sql
  SELECT t.id_transaksi, t.tanggal, t.nama_pelanggan, t.grand_total, t.bayar,
         t.kembalian, t.jenis_pesanan, t.nomor_meja, t.metode_bayar,
         p.nama_lengkap, p.username
  FROM transaksi t LEFT JOIN pengguna p ON p.id_pengguna = t.id_kasir
  WHERE t.id_transaksi = @id
  ```
- Query detail:
  ```sql
  SELECT m.nama_menu, d.jumlah, d.harga_satuan, d.sub_total
  FROM detail_transaksi d INNER JOIN menu m ON m.id_menu = d.id_menu
  WHERE d.id_transaksi = @id ORDER BY d.id_detail
  ```
- Angka uang via `FormatRupiah()`. Jumlah item = Σ qty.
- `btnCetakUlang` → `Struk.CetakStruk(idTransaksi)`.
- `btnTutup` → `Me.Close()`.

### 7.5 Modul Struk.vb (pakai ulang)

Pindahkan logika struk murni dari `FormTransaksi` ke modul `Struk.vb`:

- `Public Sub CetakStruk(idTransaksi As String)` — lakukan 2 query (header+detail),
  susun baris, print/preview (hormati `Pengaturan.CETAK_LANGSUNG`).
- `Public Function BarisStruk(idTransaksi As String) As List(Of String)` — hanya
  menyusun baris (untuk keperluan lain/test).
- Helper murni: `Tengah`, `Potong`, `RataKanan`, `BarisInfo`.

`FormTransaksi.CetakStruk()` lama diubah memanggil `Struk.CetakStruk(_idTersimpan)`
sehingga **output struk tetap sama**. Fungsi/field print (`AturKertas`,
`Cetak_BeginPrint`, `Cetak_PrintPage`, `_barisCetak`, `_barisMulai`) juga pindah
ke modul.

### 7.6 RDLC: RekapHarian

- `DataSetLaporan.xsd`: satu tabel `RekapHarian`
  `tanggal` (DateTime), `jumlah` (Int32), `total` (Decimal).
- `LaporanHarian.rdlc`: dataset `RekapHarian`; parameter `NamaToko`, `Periode`;
  tabel 3 kolom (Tanggal, Jumlah Transaksi, Total); baris total; format total
  `Rp #,##0`; **A4 Landscape** (atau Portrait — lihat 8).
- Dimuat lewat resource `Eyala_V2.LaporanHarian.rdlc` (`LoadReportDefinition`).

### 7.7 Hak akses

Tidak berubah dari versi sebelumnya: `LAPORAN` untuk ADMIN dan OWNER; KASIR
tombol Laporan nonaktif.

## 8. Yang diserahkan ke pelaksana

- Nama persis kontrol form baru (`dgvDetail`, `btnCetakUlang`, dll) dan label.
- Orientasi kertas rekap (A4 Portrait lebih pas untuk 3 kolom — default Portrait).
- Apakah `FormDetailTransaksi` modal (`ShowDialog`) — ya, default.

## 9. Verifikasi

- Harness: jalankan query rekap harian untuk periode berisi data (mis. 2026-11-30)
  dan periode kosong; pastikan angka cocok dengan DB.
- Harness: `FormLaporan` mengisi `dgvLaporan` dengan jumlah baris = jumlah
  transaksi periode; KPI cocok DB.
- Harness: `FormDetailTransaksi` untuk satu `id_transaksi` menampilkan header &
  rincian yang benar, total cocok.
- Harness: `Struk.BarisStruk(id)` menghasilkan baris yang sama seperti struk lama.
- Cek hak akses lewat `eyala_akses_test.ps1` (KASIR=False, ADMIN/OWNER=True).
- Build `bin\Debug` sukses (hanya warning `BC40004` yang diizinkan).
