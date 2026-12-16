# Design — Hapus metode TRANSFER + tampilkan QR QRIS

Tanggal: 2026-12-16
Status: selesai

## Tujuan
1. Hapus metode pembayaran **TRANSFER** dari aplikasi dan database.
2. Saat kasir memilih **QRIS** di FormTransaksi, muncul **jendela popup berisi gambar QR QRIS** milik toko.

## Keputusan (dari user)
- **Gambar QR**: PNG/JPEG statis, file nyata toko — `docs/qris.jpeg` (merchant "Squiwzy",
  NMID `ID1025409810773`). Bukan QR yang digenerate runtime. Nol dependency baru.
- **Lokasi tampil**: popup dialog, muncul begitu kasir memilih QRIS di combobox metode bayar.
- **Transaksi TRANSFER lama** (6 baris di DB live): diubah jadi **TUNAI**, lalu TRANSFER dibuang dari ENUM.

## Perubahan

### A. Hapus TRANSFER
- `FormTransaksi.Designer.vb`: item `cmbMetode` → `{"Tunai", "Qris"}` (buang "Transfer").
- `FormTransaksi.vb` `MetodeTerpilih()`: buang `Case "TRANSFER"`.
- `FormLaporan.vb` `cbMetodeBayar` + `FormLaporan.Designer.vb`: buang "TRANSFER"/"Transfer".
- `eyala.sql`: `metode_bayar ENUM('TUNAI','QRIS')`.
- DB live `eyala`: `UPDATE transaksi SET metode_bayar='TUNAI' WHERE metode_bayar='TRANSFER'`,
  lalu `ALTER TABLE transaksi MODIFY metode_bayar ENUM('TUNAI','QRIS')`. (Data diubah, tidak dihapus.)

### B. Popup QRIS
- `Eyala_V2.vbproj`: embed gambar sebagai resource:
  `<EmbeddedResource Include="docs\qris.jpeg"><LogicalName>Eyala_V2.qris.jpeg</LogicalName></EmbeddedResource>`.
  Nama manifest dipin ke `Eyala_V2.qris.jpeg` lewat `LogicalName` (tanpa ini, penamaan VB
  menghasilkan `Eyala_V2.qris.jpeg` juga, tapi dipin agar stabil).
- `FormTransaksi.vb`:
  - `cmbMetode_SelectedIndexChanged`: kalau metode = QRIS → panggil `TampilkanQris()`.
  - `TampilkanQris()`: bangun dialog kecil di kode (tanpa file Designer): `PictureBox`
    (gambar dari embedded resource) + label "Scan QRIS untuk bayar: Rp <grand total>" +
    tombol **Tutup**. `ShowDialog(Me)`.
  - Gambar dibaca dari `GetManifestResourceStream("Eyala_V2.qris.jpeg")`. Kalau tak
    ditemui, coba file `qris.jpeg` di sebelah exe; kalau tetap tak ada → MessageBox ramah
    (tidak crash).
- Tidak ada perubahan skema untuk QRIS: transaksi QRIS tetap TIDAK mengurangi kolom uang tunai
  (perilaku lama dipertahankan: `metode` hanya memengaruhi kolom Bayar/Kembalian).

## Yang TIDAK berubah
- Struk, FormDetailTransaksi, laporan agregat, stok: tak tersentuh (TRANSFER cuma nilai data).
- Pembayaran TUNAI & QRIS tetap punya perilaku lama (tunai boleh isi bayar manual; non-tunai auto = total).

## Verifikasi (TDD, harness PowerShell + reflection/DB)
1. `FormTransaksi` combobox `cmbMetode` tidak punya item "Transfer"; `MetodeTerpilih` tak mengenal TRANSFER.
2. ENUM `transaksi.metode_bayar` = `('TUNAI','QRIS')`; 0 baris TRANSFER tersisa; count per metode waras.
3. Embedded resource `Eyala_V2.qris.jpeg` ada & bisa dibaca jadi `Image`.
4. `FormLaporan` combobox metode bayar tanpa TRANSFER.
5. Build `bin\Debug` exit 0.

## Catatan
- File gambar tetap di `docs/qris.jpeg` (dipakai juga sebagai dokumentasi). Disalin/embedded ke exe.
- Kalau user ganti gambar: ganti file `docs/qris.jpeg`, rebuild.
