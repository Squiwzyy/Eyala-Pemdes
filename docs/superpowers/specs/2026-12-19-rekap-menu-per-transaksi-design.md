# Design — Rekap Menu dikelompokkan per transaksi

Tanggal: 2026-12-19
Status: disetujui

## Tujuan
Tab **Rekap Menu** dan tabel rekap di Report Viewer menampilkan menu **per transaksi**
(bukan digabung per nama menu): tiap transaksi punya baris header (ID transaksi, tanggal,
grand total), lalu baris rincian menu di bawahnya.

## Bentuk tampilan
Kolom: **Transaksi / Menu | Qty | Sub Total Rp**

```
TRX001 - 19/12/2026 10:30 - Total Rp 50.000   (header tebal, latar abu)
  Nasi Goreng                      2        Rp 20.000
  Es Teh                           1        Rp 5.000
TRX002 - 19/12/2026 11:00 - Total Rp 30.000
  Nasi Goreng                      1        Rp 10.000
```

## Perubahan
- **`FormLaporan.vb`**:
  - `AmbilRekapMenu`: query rincian per transaksi
    (`detail_transaksi JOIN transaksi JOIN menu`, kolom `id_transaksi, tanggal,
    grand_total, nama_menu, qty, total`), tetap memakai `BangunFilter` semua filter aktif,
    urut `t.tanggal, t.id_transaksi, d.id_detail`.
  - `IsiRekap`: kelompokkan berurutan per `id_transaksi`; tambah baris header
    `"<id> - <dd/MM/yyyy HH:mm> - Total Rp <grand_total>"` (bold, latar abu, kolom lain kosong),
    lalu baris detail `nama_menu | qty | Rp <sub_total>`.
  - `IsiReport`: dataset `RekapMenu` berisi baris header + detail yang sama (flat), dipakai
    `tblRekap` dengan tampilan header tebal/latar abu.
- **`FormLaporan.Designer.vb`**: header kolom `dgvRekap` → `Transaksi / Menu`, `Qty`,
  `Sub Total Rp` (Name kontrol kolom tetap).
- **`DaftarTransaksi.rdlc`**: dataset `RekapMenu` + `tblRekap` menampilkan baris header
  transaksi dan baris detail menu dengan format yang sama.

## Non-goal
- Filter, KPI, daftar transaksi, dan cetak/export lain tidak berubah.

## Verifikasi
Update harness `eyala_rekap_test.ps1` dan `eyala_rdlc_test.ps1`:
- `AmbilRekapMenu` terhadap `eyala_test` dengan 2 transaksi berisi menu yang sama
  → 2 baris detail (bukan digabung 1 baris), tiap baris bawa `id_transaksi`/`tanggal`/`grand_total`.
- `IsiRekap` menghasilkan baris header + detail dengan teks/format benar, header bold/latar abu.
- RDLC memuat definisi tanpa error, dataset `RekapMenu` punya field yang dipakai `tblRekap`.
- Semua harness regresi hijau + build exit 0.
