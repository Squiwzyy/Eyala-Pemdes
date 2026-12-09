# Eyala — Aplikasi Kasir (VB.NET WinForms + MySQL)

Aplikasi kasir sederhana: kelola menu, jenis menu, transaksi kasir, dan laporan penjualan
(grid + Report Viewer). Dibuat dengan VB.NET WinForms (.NET Framework 4.8) dan MySQL.

## Fitur

- Login multi-peran: **OWNER**, **ADMIN**, **KASIR** (hak akses berbeda per fitur).
- Dashboard ringkasan.
- Master data: Jenis Menu, Menu.
- Transaksi penjualan: Dine In / Take Away, pilih menu, hitung total & kembalian, cetak struk.
- Laporan penjualan: filter tanggal/kasir/metode, tampil di grid dan Report Viewer, cetak.

## Persyaratan

| Kebutuhan | Keterangan |
|---|---|
| Windows 10/11 | 64-bit |
| Visual Studio 2022 | Workload **".NET desktop development"** (butuh MSBuild). Versi terbaru mendukung file `.slnx`. |
| .NET Framework 4.8 | Target proyek. Biasanya sudah ada di Windows 10/11; kalau belum, pasang **.NET Framework 4.8 Developer Pack**. |
| XAMPP (Apache + MySQL) | Atau MySQL Server apa pun. MySQL harus berjalan di `localhost:3306`. |
| NuGet packages | Auto-restore saat build: `MySql.Data` 26.7.0 dan `Microsoft.ReportingServices.ReportViewerControl.Winforms` (ReportViewer 15). |

> Report Viewer sudah di-embed lewat NuGet, jadi tidak perlu install ReportViewer manual
> selama project di-build dari Visual Studio.

## Langkah Instalasi

### 1. Siapkan database

1. Install XAMPP, lalu start modul **MySQL** dari XAMPP Control Panel.
2. Import file `eyala.sql`:
   - Cara GUI: buka `http://localhost/phpmyadmin` → tab **Import** → pilih `eyala.sql` → **Go**.
   - Cara CLI (XAMPP): `C:\xampp\mysql\bin\mysql.exe -u root < eyala.sql`

   File `eyala.sql` akan **menghapus lalu membuat ulang** database `eyala` (aman dijalankan berkali-kali).

### 2. Buka & build project

1. Buka `Eyala_V2.slnx` di Visual Studio 2022.
2. Tunggu **NuGet restore** selesai (otomatis; kalau tidak: klik kanan Solution → *Restore NuGet Packages*).
3. Build: **Build → Build Solution** (atau `Ctrl+Shift+B`).

### 3. Cek koneksi database

Connection string ada di `Koneksi.vb`:

```vb
"server=localhost;port=3306;user id=root;password=;database=eyala;"
```

Kalau user/password/port MySQL beda, ubah di situ. Default XAMPP: user `root`, password kosong.

### 4. Jalankan

Tekan **F5** (atau jalankan `bin\Debug\Eyala_V2.exe`). Login pakai akun default:

| Username | Password | Peran |
|---|---|---|
| `owner` | `owner123` | OWNER |
| `admin` | `admin123` | ADMIN |
| `kasir01` | `kasir123` | KASIR |
| `kasir02` | `kasir123` | KASIR |

## Troubleshooting

| Masalah | Penyebab & solusi |
|---|---|
| Gagal memeriksa login ke database | MySQL belum jalan, atau connection string di `Koneksi.vb` salah. Start MySQL, cek user/password. |
| `Unknown database 'eyala'` / tabel tidak ada | `eyala.sql` belum di-import. Ulangi Langkah 1. |
| Error saat membuka tab **Report Viewer** | DLL ReportViewer belum ada. Build ulang dari Visual Studio (NuGet restore), lalu jalankan dari `bin\Debug`. |
| Mau kirim ke teman tanpa Visual Studio | Kirim **seluruh folder `bin\Debug`** (bukan cuma `Eyala_V2.exe`), karena butuh DLL pendamping. Pastikan .NET Framework 4.8 & MySQL terpasang di PC tujuan. |

## Struktur Singkat

```
Program.vb          Titik masuk (menjalankan FormLogin)
FormLogin.vb        Login
FormSideBar.vb      Navigasi utama + hak akses
FormDashboard.vb    Dashboard
FormJenisMenu.vb    Master jenis menu
FormMenu.vb         Master menu
FormTransaksi.vb    Kasir transaksi
FormLaporan.vb      Laporan penjualan (grid + report)
Struk.vb            Cetak struk
Koneksi.vb          Helper database + format rupiah
Sesi.vb             Data pengguna yang sedang login
eyala.sql           Skrip database (DROP + CREATE + seed)
```

## Catatan

- Password disimpan sebagai **teks biasa** di tabel `pengguna` (untuk kemudahan demo/tugas). Untuk produksi, sebaiknya di-hash.
