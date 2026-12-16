# Hak Akses Per Peran — Design (perubahan kecil)

Tanggal: 2026-12-14

## Intent

Memisahkan hak akses tegas per peran: tiap peran hanya bisa membuka
halamannya sendiri. Pemilik (OWNER) melihat laporan, ADMIN mengurus
data menu, KASIR melayani transaksi.

## Matriks

| Halaman    | OWNER | ADMIN | KASIR |
|------------|:-----:|:-----:|:-----:|
| Dashboard  |  ya   |  -    |  -    |
| Transaksi  |  -    |  -    |  ya   |
| Jenis Menu |  -    |  ya   |  -    |
| Menu       |  -    |  ya   |  -    |
| Laporan    |  ya   |  -    |  -    |

## Goals

- `Sesi.BolehAkses` menerapkan matriks di atas.
- Halaman awal saat login = halaman pertama yang boleh diakses peran itu,
  sehingga tidak muncul popup "Akses Ditolak" (terutama untuk ADMIN yang
  tidak punya Dashboard maupun Transaksi).

## Non-goals

- Tidak membuat form terpisah per peran; mekanisme `BolehAkses` + tombol
  sidebar disabled sudah cukup.
- `FormCariMenu` dan cetak struk tetap bagian dari halaman Transaksi (KASIR).
- `FormDetailTransaksi` tetap dialog dari halaman Laporan (OWNER).

## Approaches

- **Dipilih:** ubah matriks di satu tempat, `Sesi.BolehAkses` (satu sumber
  kebenaran). Halaman awal di `FormSideBar_Load` diganti dari logika
  "Dashboard kalau boleh, selain itu Transaksi" menjadi "cek halaman
  pertama yang boleh" (Dashboard → Transaksi → Jenis Menu → Menu → Laporan).
- **Ditolak:** membuat form terpisah per peran. Duplikasi besar, boros,
  dan hak akses sudah terpusat di `BolehAkses`.

## Perubahan (file)

- `Sesi.vb` — `BolehAkses`: ganti Select Case jadi peta peran → daftar halaman.
- `FormSideBar.vb` — `FormSideBar_Load`: halaman awal = halaman pertama yang
  boleh; sesuaikan komentar.
- Harness akses (buat ulang di `%TEMP%`; file lama terhapus).

## Verification

- Build `bin\Debug` exit 0.
- Harness: matriks lengkap (OWNER: Dashboard+Laporan; ADMIN: Jenis Menu+Menu;
  KASIR: Transaksi) dan halaman awal tiap peran valid (bukan akses ditolak).
