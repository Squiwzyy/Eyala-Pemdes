# Form Laporan Penjualan (Grid + Detail + Rekap Harian) Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Halaman Laporan Penjualan menampilkan daftar transaksi di DataGridView, detail satu transaksi di form sendiri (mirip struk, dengan tombol "Cetak ulang"), dan cetak/export **rekap harian** lewat RDLC.

**Architecture:** `FormLaporan` (grid daftar transaksi + KPI + `btnDetail` + `ReportViewer1` berisi rekap harian). `FormDetailTransaksi` (form baru, read-only: header + rincian menu + total). Logika struk ditarik ke modul `Struk.vb` supaya dipakai ulang oleh `FormTransaksi` dan `FormDetailTransaksi`. `.rdlc`/`.xsd` dibalik dari `Transaksi` ke `RekapHarian`.

**Tech Stack:** VB.NET WinForms (.NET Framework), MySQL (`MySql.Data`), ReportViewer 15 (RDLC local report), MSBuild.

**Spec:** `docs/superpowers/specs/2026-12-07-form-laporan-design.md`

## Global Constraints

- Semua query **berparameter**; tidak pernah menyambung nilai pengguna ke string SQL.
- Semua akses DB dibungkus `Try...Catch` dan menampilkan `MessageBox` saat gagal.
- Jangan mengubah kontrol di `*.Designer.vb` / `*.resx` **selain** yang PLAN ini perintahkan (mengembalikan `ReportViewer1` di `FormLaporan` — `dgvLaporan` + `btnDetail` sudah ada dari editan pemilik — dan file form baru `FormDetailTransaksi`).
- Filter tanggal setengah terbuka: `tanggal >= @awal AND tanggal < @akhir`, dengan `@akhir = dtpSelesai + 1 hari`.
- Format uang pakai `FormatRupiah()` (Koneksi.vb) → **angka** gaya `id-ID` **tanpa** awalan, contoh `163.000`; di form/laporan tampil dengan awalan literal `"Rp "`.
- Semua akses DB lewat `AmbilData(sql, P(...))` dan `P(nama, nilai)` (Koneksi.vb).
- Hak akses `LAPORAN` = ADMIN + OWNER saja (sudah jalan; tidak diubah).
- Proyek **bukan** git repo → tidak ada langkah commit. Verifikasi = build + harness.
- Harness pola tetap: `powershell -NoProfile -STA -ExecutionPolicy Bypass -File <file>`.
- MSBuild: `C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe`.
- Warning yang diizinkan: `BC40004 WithEvents variable 'Menu' conflicts ...` (pre-existing).

## Review Focus

Lima mode gagal yang tidak dijamin spec, paling mungkin menggigit pemakai; tiap baris punya tes di task pemiliknya.

1. **Filter konsisten di ketiga query** (grid, KPI, rekap). Kalau `BangunFilter` menaruh parameter tanpa klausa (atau sebaliknya) → error SQL atau angka beda. Tes: Task 4 langkah filter.
2. **Rentang tanggal.** `Dari == Sampai` = satu hari penuh (tidak kosong); `Dari > Sampai` → warning, tidak crash. Tes: Task 4 langkah tanggal + cek manual.
3. **Periode kosong** (tak ada transaksi): grid kosong, KPI 0, rekap 0 baris, rata-rata 0, tidak crash. Tes: Task 4 langkah periode kosong.
4. **Detail transaksi dengan `nomor_meja`/kasir NULL** (TAKE AWAY): tidak crash, tampil teks yang masuk akal. Tes: Task 3 langkah TAKE AWAY.
5. **Output struk tak berubah** setelah dipindah ke modul. Tes: Task 2 membandingkan baris struk hasil modul dengan yang diharapkan.

## File Structure

| File | Aksi | Tanggung jawab |
|---|---|---|
| `DataSetLaporan.xsd` | ubah | tabel `RekapHarian` (tanggal, jumlah, total) |
| `LaporanHarian.rdlc` | ubah | desain rekap harian (EmbeddedResource, tetap nama sama) |
| `Struk.vb` | baru | modul: susun + cetak struk (dipakai ulang) |
| `FormTransaksi.vb` | ubah | panggil `Struk.CetakStruk`; buang logika struk lama |
| `FormDetailTransaksi.vb` | baru | form detail 1 transaksi |
| `FormDetailTransaksi.Designer.vb` | baru | desain form detail |
| `FormLaporan.vb` | ubah | grid daftar transaksi, `btnDetail`, rekap ke viewer |
| `FormLaporan.Designer.vb` | ubah | kembalikan `ReportViewer1` di bawah grid (`dgvLaporan`/`btnDetail` sudah ada) |
| `Eyala_V2.vbproj` | ubah | daftarkan `Struk.vb` + `FormDetailTransaksi.*` |

---

### Task 1: Definisi laporan RekapHarian (`.xsd` + `.rdlc`)

**Files:**
- Modify: `DataSetLaporan.xsd`
- Modify: `LaporanHarian.rdlc`
- Test: `%TEMP%\eyala_rdlc_test.ps1`

**Interfaces:**
- Produces: resource `Eyala_V2.LaporanHarian.rdlc`, dataset `RekapHarian` (fields `tanggal` String, `jumlah` Int32, `total` Decimal), parameters `NamaToko`, `Periode` (String).

- [ ] **Step 1: Tulis ulang harness supaya RED**

Ganti `%TEMP%\eyala_rdlc_test.ps1` supaya: bangun `DataTable("RekapHarian")` (kolom `tanggal` String, `jumlah` Int32, `total` Decimal; 1 baris `2026-11-30 / 3 / 163000`), load resource `Eyala_V2.LaporanHarian.rdlc`, set parameter `NamaToko`=`EYALA`, `Periode`=`1 Nov 2026 - 30 Nov 2026`, render → cetak `RDLC OK (<n> byte)` bila sukses. (Pakai pola probe-exe yang sudah ada karena ReportViewer 15 tidak di GAC; kalau pola lama hilang, kompilasi exe kecil di `$env:TEMP\eyala_verify\` yang membuat `LocalReport` dan memanggil `LoadReportDefinition` + `SetParameters` + `Render("PDF")`.)

- [ ] **Step 2: Jalankan, pastikan GAGAL**

Run: `powershell -NoProfile -STA -ExecutionPolicy Bypass -File "$env:TEMP\eyala_rdlc_test.ps1"`
Expected: GAGAL — `.rdlc` lama masih dataset `Transaksi` / parameter `JumlahTrx`,`TotalPenjualan`, jadi render error atau output beda.

- [ ] **Step 3: Ganti `DataSetLaporan.xsd` (Appendix A) dan `LaporanHarian.rdlc` (Appendix B)**

Tulis persis isi Appendix A ke `DataSetLaporan.xsd` dan Appendix B ke `LaporanHarian.rdlc`. `.vbproj` tidak berubah (sudah `<EmbeddedResource Include="LaporanHarian.rdlc" />`).

- [ ] **Step 4: Build ke folder harness**

Run: `& "C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe" "D:\Kuyliah\PEMDES\FP\EAS\Eyala_V2\Eyala_V2.vbproj" /t:Rebuild /p:Configuration=Debug /p:OutputPath="$env:TEMP\eyala_verify\" /v:minimal /nologo`
Expected: sukses, hanya warning `BC40004`.

- [ ] **Step 5: Jalankan harness, pastikan LULUS**

Run: `powershell -NoProfile -STA -ExecutionPolicy Bypass -File "$env:TEMP\eyala_rdlc_test.ps1"`
Expected: `RDLC OK (<n> byte)`.

- [ ] **Step 6: Lapor** — status, file berubah, output RED & GREEN.

---

### Task 2: Modul `Struk.vb` (pakai ulang logika struk)

**Files:**
- Create: `Struk.vb`
- Modify: `FormTransaksi.vb` (buang logika struk, panggil modul)
- Modify: `Eyala_V2.vbproj` (daftarkan `Struk.vb`)
- Test: `%TEMP%\eyala_struk_test.ps1`

**Interfaces:**
- Consumes: `AmbilData`, `P`, `FormatRupiah` (Koneksi.vb); `Pengaturan.*` (Pengaturan.vb).
- Produces:
  - `Struk.BarisStruk(idTransaksi As String) As List(Of String)` — menyusun baris struk dari DB.
  - `Struk.CetakStruk(idTransaksi As String)` — menyusun lalu print/preview (hormati `Pengaturan.CETAK_LANGSUNG`).

- [ ] **Step 1: Tulis harness baru `%TEMP%\eyala_struk_test.ps1`, jalankan → RED**

Harness memuat exe `%TEMP%\eyala_verify\Eyala_V2.exe`, ambil sebuah `id_transaksi` dari DB (mis. `TRX-20261130-0001`), panggil `Eyala_V2.Struk.BarisStruk(id)` via reflection, lalu assersi:
- hasil bukan kosong,
- salah satu baris memuat `No      : <id>`,
- salah satu baris memuat `Grand Total : ` (catatan: `FormatRupiah()` TIDAK memberi awalan `Rp` — struk lama juga `Grand Total : 86.000`; jangan tambah `Rp`),
- baris terakhir yang tidak kosong (setelah trim) mengandung `Thank You`.

Run: `powershell -NoProfile -STA -ExecutionPolicy Bypass -File "$env:TEMP\eyala_struk_test.ps1"`
Expected: GAGAL — `Struk.BarisStruk` belum ada.

- [ ] **Step 2: Buat `Struk.vb` (Appendix C)**

Module `Struk` berisi `BarisStruk`, `CetakStruk`, dan helper yang dipindah **verbatim** dari `FormTransaksi.vb` (`SusunBarisStruk`, `BarisInfo`, `Tengah`, `RataKanan`, `Potong`, `AturKertas`, `Cetak_BeginPrint`, `Cetak_PrintPage`) + field `_barisCetak`/`_barisMulai`.

- [ ] **Step 3: daftarkan `Struk.vb` di `Eyala_V2.vbproj`**

Tambah `<Compile Include="Struk.vb" />` di dekat `<Compile Include="Koneksi.vb" />`.

- [ ] **Step 4: Ubah `FormTransaksi.vb`**

- Hapus field `_barisCetak` dan `_barisMulai` (baris 12–14).
- Ganti badan `Private Sub CetakStruk()` (baris 606–654) menjadi hanya:
  ```vb
  Private Sub CetakStruk()
      Struk.CetakStruk(_idTersimpan)
  End Sub
  ```
- Hapus method yang sudah pindah: `AturKertas`, `Cetak_BeginPrint`, `Cetak_PrintPage`, `SusunBarisStruk`, `BarisInfo`, `Tengah`, `RataKanan`, `Potong`.
- Biarkan `Handles Button3.Click` (baris 597) dan pemanggilan di baris 581 & 602 apa adanya.

- [ ] **Step 5: Build + jalankan → GREEN**

Build (Step 4 Task 1 command) lalu:
Run: `powershell -NoProfile -STA -ExecutionPolicy Bypass -File "$env:TEMP\eyala_struk_test.ps1"`
Expected: LULUS (`STRUK OK`).

- [ ] **Step 6: Lapor.**

---

### Task 3: Form baru `FormDetailTransaksi`

**Files:**
- Create: `FormDetailTransaksi.vb`
- Create: `FormDetailTransaksi.Designer.vb`
- Modify: `Eyala_V2.vbproj`
- Test: `%TEMP%\eyala_detail_test.ps1`

**Interfaces:**
- Consumes: `Struk.CetakStruk` (Task 2), `AmbilData`/`P`/`FormatRupiah`.
- Produces: `FormDetailTransaksi.Tampilkan(idTransaksi As String)` — mengisi header, grid rincian, dan total.
- Control (dipakai Task 4): buka dengan `Using f As New FormDetailTransaksi() : f.Tampilkan(id) : f.ShowDialog(Me) : End Using`.

- [ ] **Step 1: Tulis harness `%TEMP%\eyala_detail_test.ps1`, jalankan → RED**

Harness: muat exe, buat `New Eyala_V2.FormDetailTransaksi()`, panggil `.Tampilkan("TRX-20261130-0001")`, lalu assersi (akses kontrol via reflection, `NonPublic|Instance`):
- `lblNo.Text` = `TRX-20261130-0001`,
- `lblGrandTotal.Text` diawali `Rp ` (dan > `Rp 0`),
- `dgvDetail.Rows.Count` = jumlah detail DB untuk id itu (=2),
- `lblJumlahItem.Text` = Σ qty DB (**=4**; ini Σ `jumlah`, bukan jumlah baris).

Tambahan (menutup celah urutan `Tampilkan`→`Load`): setelah `Tampilkan(id)`, panggil handler `FormDetailTransaksi_Load` via reflection (atau `f.Show()` lalu `f.Close()`) untuk mensimulasikan urutan nyata `Tampilkan` → `Load`, lalu assersi untuk transaksi **TUNAI**: `lblKembalian.Visible = True` dan `lblKembalian.Text` diawali `Rp `; untuk transaksi non-TUNAI: `lblKembalian.Visible = False`. Bila DB tak punya TUNAI pada periode uji, cari transaksi TUNAI mana pun; bila tetap tak ada, catat sebagai tak terverifikasi.

Run: `powershell -NoProfile -STA -ExecutionPolicy Bypass -File "$env:TEMP\eyala_detail_test.ps1"`
Expected: GAGAL — form belum ada.

- [ ] **Step 2: Buat `FormDetailTransaksi.Designer.vb` (Appendix D-1)**

Kontrol (nama, tipe) persis: `lblJudul` (Label), `pnlHeader` (Panel), `lblNo`/`lblTanggal`/`lblPelanggan`/`lblPesanan`/`lblKasir`/`lblMetode` (Label, nilai), `lblNoL`/`lblTglL`/`lblPelL`/`lblPesL`/`lblKasirL`/`lblMetodeL` (Label, judul), `dgvDetail` (DataGridView), `lblJumlahItem`/`lblGrandTotal`/`lblBayar`/`lblKembalian` (Label, nilai), `lblJumlahItemL`/`lblGrandTotalL`/`lblBayarL`/`lblKembalianL` (Label, judul), `btnCetakUlang`, `btnTutup` (Button). Form `FixedDialog`, `CenterParent`, ClientSize ≈ `470 x 560`, tidak ada resx.

- [ ] **Step 3: Buat `FormDetailTransaksi.vb` (Appendix D-2)**

Isi: `Imports System.Data`, field `_idTransaksi`, `Public Sub Tampilkan(idTransaksi)`, `SiapkanKolom()` (buat kolom `dgvDetail`: `cMenu` Menu, `cQty` Qty, `cHarga` Harga, `cSub` Subtotal; Qty/Harga/Subtotal rata kanan), `MuatDetail()` (query header + detail, isi label + grid + total), `btnCetakUlang_Click` → `Struk.CetakStruk(_idTransaksi)`, `btnTutup_Click` → `Me.Close()`. Semua akses DB dalam `Try...Catch` + `MessageBox`.

- [ ] **Step 4: daftarkan di `Eyala_V2.vbproj`**

Tambah, di dekat `FormLaporan`:
```xml
<Compile Include="FormDetailTransaksi.vb">
  <SubType>Form</SubType>
</Compile>
<Compile Include="FormDetailTransaksi.Designer.vb">
  <DependentUpon>FormDetailTransaksi.vb</DependentUpon>
</Compile>
```

- [ ] **Step 5: Build + jalankan → GREEN**

Build lalu Run: `powershell -NoProfile -STA -ExecutionPolicy Bypass -File "$env:TEMP\eyala_detail_test.ps1"`
Expected: LULUS (`DETAIL OK`).

- [ ] **Step 6: Tambah tes mode-gagal TAKE AWAY (Review Focus 4)**

Tambahkan ke harness: cari satu `id_transaksi` dengan `jenis_pesanan='TAKE AWAY'` (query DB). Bila ada, `Tampilkan(id)` harus tidak crash dan `lblPesanan.Text` = `Take Away`. Bila DB tidak punya TAKE AWAY, catat di laporan sebagai tidak terverifikasi (jangan dibuat-buat).

- [ ] **Step 7: Lapor.**

---

### Task 4: Rombak `FormLaporan` (grid daftar transaksi + `btnDetail` + rekap)

**Files:**
- Modify: `FormLaporan.Designer.vb`
- Modify: `FormLaporan.vb`
- Test: `%TEMP%\eyala_laporan_test.ps1`

**Interfaces:**
- Consumes: `FormDetailTransaksi.Tampilkan` (Task 3); dataset `RekapHarian` + parameter `NamaToko`,`Periode` (Task 1).
- Produces: `dgvLaporan` (kolom `cNo`,`cTanggal`,`cId`,`cKasir`,`cPelanggan`,`cMeja`,`cMetode`,`cTotal`), `btnDetail`.

- [ ] **Step 1: Tulis ulang `%TEMP%\eyala_laporan_test.ps1`, jalankan → RED**

Harness: buat `FormLaporan`, set `dtpMulai`/`dtpSelesai` = `2026-11-30`, panggil `MuatLaporan` (reflection), lalu assersi:
- `dgvLaporan.Rows.Count` = jumlah transaksi periode (=3),
- KPI: `lblKpi4Val.Text` = `Rp 163.000`, `Label11.Text` = `3`, `Label10.Text` = `Rp 54.333`, `Label12.Text` = `10`,
- filter `cbJenisPesanan` = `DINE IN` lalu `MuatLaporan` → `lblKpi4Val.Text` = `Rp 122.500`, `Label11.Text` = `2` (bandingkan dengan nilai DB via `mysql.exe`),
- balik `- Semua -` → kembali `Rp 163.000`/`3`,
- periode kosong (mis. `2026-01-01`..`2026-01-01`) → `dgvLaporan.Rows.Count` = 0, `lblKpi4Val.Text` = `Rp 0`, `Label10.Text` = `Rp 0`.

Run: `powershell -NoProfile -STA -ExecutionPolicy Bypass -File "$env:TEMP\eyala_laporan_test.ps1"`
Expected: GAGAL — `dgvLaporan` belum ada.

- [ ] **Step 2: Pastikan `FormLaporan.Designer.vb` siap (Appendix E-1)**

`ReportViewer1` **sudah dikembalikan oleh controller** (`Location=(19,710)`, `Size=(1037,250)`, `Anchor=Top|Left|Right|Bottom`, `TabIndex=27`; `Me.ClientSize=(1088,975)`). `dgvLaporan` (19,347; 1033×281) dan `btnDetail` (di `pnlFilter`, 768,78) sudah ada dari editan pemilik. **JANGAN ubah `FormLaporan.Designer.vb`** — cukup verifikasi `ReportViewer1` ada dan proyek compile (Appendix E-1 = catatan apa yang sudah terpasang). Karena itu, **Step 2 tidak menghasilkan perubahan file**; lompat ke Step 3.

- [ ] **Step 3: Ubah `FormLaporan.vb` (Appendix E-2)**

- Tambah `SiapkanKolomGrid()` (buat 8 kolom; `cId` boleh `Visible=True`), panggil di `FormLaporan_Load`.
- Ganti `SusunFilter`+`KlausaFilter` dengan satu `BangunFilter(hariAwal, hariAkhir, ByRef prm As List(Of MySqlParameter)) As String` (klausa + parameter dari sumber yang sama; rawat Review Focus 1).
- `MuatLaporan()`: `IsiGrid(dtTrx)` (isi `dgvLaporan`; kolom `Total` = `FormatRupiah`), hitung KPI, dan isi `ReportViewer1` dari `dtRekap` (dataset `RekapHarian`, parameter `NamaToko`,`Periode`).
- Aktif/nonaktifkan `btnDetail` sesuai ada/tidaknya baris (`dgvLaporan.SelectionChanged`).
- `btnDetail_Click`: bila ada baris terpilih → `Using f As New FormDetailTransaksi() : f.Tampilkan(id) : f.ShowDialog(Me) : End Using`; kalau tidak → `MessageBox` info.
- `FormLaporan_Load`: set anchor `dgvLaporan`/`ReportViewer1`, `ReportViewer1.ProcessingMode = Local` (tetap).

- [ ] **Step 4: Build + jalankan → GREEN**

Build lalu Run: `powershell -NoProfile -STA -ExecutionPolicy Bypass -File "$env:TEMP\eyala_laporan_test.ps1"`
Expected: LULUS (`LAPORAN OK`).

- [ ] **Step 5: Cek klik Detail (bila bisa di host)**

Jika `FormLaporan` bisa `Show()` di host, tambah assersi: pilih baris pertama lalu `btnDetail.PerformClick()` → `pnlKonten`/form aktif berisi `Eyala_V2.FormDetailTransaksi`. Bila tidak bisa (dialog modal memblokir host), catat sebagai cek manual.

- [ ] **Step 6: Lapor.**

---

### Task 5: Verifikasi akhir + build

**Files:**
- Modify: `%TEMP%\eyala_akses_test.ps1`, `%TEMP%\eyala_laporan_test.ps1`, `%TEMP%\eyala_struk_test.ps1` (bila perlu)
- (tidak ada perubahan source proyek)

- [ ] **Step 1: Build ke output asli `bin\Debug`**

Run: `& "C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe" "D:\Kuyliah\PEMDES\FP\EAS\Eyala_V2\Eyala_V2.vbproj" /t:Rebuild /p:Configuration=Debug /v:minimal /nologo`
Expected: sukses, hanya `BC40004`; `bin\Debug\Eyala_V2.exe` + `Microsoft.ReportViewer.WinForms.dll` ada.

- [ ] **Step 2: Build ke folder harness `%TEMP%\eyala_verify\`**

Run dengan `/p:OutputPath="$env:TEMP\eyala_verify\"`.

- [ ] **Step 3: Jalankan keempat harness**

- `eyala_akses_test.ps1` → `SEMUA CEK LULUS`, exit 0 (hak akses LAPORAN tak berubah).
- `eyala_rdlc_test.ps1` → `RDLC OK`.
- `eyala_struk_test.ps1` → `STRUK OK`.
- `eyala_detail_test.ps1` → `DETAIL OK`.
- `eyala_laporan_test.ps1` → `LAPORAN OK`.
Expected: semua exit 0.

- [ ] **Step 4: Tulis tabel requirement → check + sisa cek manual**

Cek manual yang tak bisa diotomatiskan (MessageBox/dialog): `Dari > Sampai` → warning, tidak crash; klik Detail → form detail muncul; "Cetak ulang" → dialog print/preview struk; print/Excel rekap.

- [ ] **Step 5: Lapor.**

---

## Appendix A — `DataSetLaporan.xsd` (isi penuh)

```xml
<?xml version="1.0" encoding="utf-8"?>
<xs:schema id="DataSetLaporan" targetNamespace="http://tempuri.org/DataSetLaporan.xsd" xmlns:mstns="http://tempuri.org/DataSetLaporan.xsd" xmlns="http://tempuri.org/DataSetLaporan.xsd" xmlns:xs="http://www.w3.org/2001/XMLSchema" xmlns:msdata="urn:schemas-microsoft-com:xml-msdata" xmlns:msprop="urn:schemas-microsoft-com:xml-msprop" attributeFormDefault="qualified" elementFormDefault="qualified">
  <xs:annotation>
    <xs:appinfo source="urn:schemas-microsoft-com:xml-msdatasource">
      <DataSource DefaultConnectionIndex="0" FunctionsComponentName="QueriesTableAdapter" Modifier="AutoLayout, AnsiClass, Class, Public" SchemaSerializationMode="IncludeSchema" xmlns="urn:schemas-microsoft-com:xml-msdatasource">
        <Connections />
        <Tables />
        <Sources />
      </DataSource>
    </xs:appinfo>
  </xs:annotation>
  <xs:element name="DataSetLaporan" msdata:IsDataSet="true" msdata:UseCurrentLocale="true" msprop:EnableTableAdapterManager="true" msprop:Generator_UserDSName="DataSetLaporan" msprop:Generator_DataSetName="DataSetLaporan">
    <xs:complexType>
      <xs:choice minOccurs="0" maxOccurs="unbounded">
        <xs:element name="RekapHarian" msprop:Generator_UserTableName="RekapHarian" msprop:Generator_TableClassName="RekapHarianDataTable" msprop:Generator_TableVarName="tableRekapHarian" msprop:Generator_RowClassName="RekapHarianRow">
          <xs:complexType>
            <xs:sequence>
              <xs:element name="tanggal" msprop:Generator_UserColumnName="tanggal" type="xs:string" minOccurs="0" />
              <xs:element name="jumlah" msprop:Generator_UserColumnName="jumlah" type="xs:int" minOccurs="0" />
              <xs:element name="total" msprop:Generator_UserColumnName="total" type="xs:decimal" minOccurs="0" />
            </xs:sequence>
          </xs:complexType>
        </xs:element>
      </xs:choice>
    </xs:complexType>
  </xs:element>
</xs:schema>
```

## Appendix B — `LaporanHarian.rdlc` (isi penuh)

```xml
<?xml version="1.0" encoding="utf-8"?>
<Report xmlns="http://schemas.microsoft.com/sqlserver/reporting/2016/01/reportdefinition" xmlns:rd="http://schemas.microsoft.com/SQLServer/reporting/reportdesigner">
  <AutoRefresh>0</AutoRefresh>
  <DataSources>
    <DataSource Name="DataSetLaporan">
      <ConnectionProperties>
        <DataProvider>System.Data.DataSet</DataProvider>
        <ConnectString>/* Local Connection */</ConnectString>
      </ConnectionProperties>
      <rd:DataSourceID>3a144354-5dcd-485b-a9a2-c4c1f82bb485</rd:DataSourceID>
    </DataSource>
  </DataSources>
  <DataSets>
    <DataSet Name="RekapHarian">
      <Query>
        <DataSourceName>DataSetLaporan</DataSourceName>
        <CommandText>/* Local Query */</CommandText>
      </Query>
      <Fields>
        <Field Name="tanggal">
          <DataField>tanggal</DataField>
          <rd:TypeName>System.String</rd:TypeName>
        </Field>
        <Field Name="jumlah">
          <DataField>jumlah</DataField>
          <rd:TypeName>System.Int32</rd:TypeName>
        </Field>
        <Field Name="total">
          <DataField>total</DataField>
          <rd:TypeName>System.Decimal</rd:TypeName>
        </Field>
      </Fields>
      <rd:DataSetInfo>
        <rd:DataSetName>DataSetLaporan</rd:DataSetName>
        <rd:TableName>RekapHarian</rd:TableName>
      </rd:DataSetInfo>
    </DataSet>
  </DataSets>
  <ReportSections>
    <ReportSection>
      <Body>
        <ReportItems>
          <Textbox Name="txtToko">
            <Paragraphs>
              <Paragraph>
                <TextRuns>
                  <TextRun>
                    <Value>=Parameters!NamaToko.Value</Value>
                    <Style />
                  </TextRun>
                </TextRuns>
                <Style />
              </Paragraph>
            </Paragraphs>
            <Height>0.35in</Height>
            <Width>7.4in</Width>
            <Style>
              <FontSize>16pt</FontSize>
              <FontWeight>Bold</FontWeight>
              <TextAlign>Center</TextAlign>
            </Style>
          </Textbox>
          <Textbox Name="txtJudul">
            <Paragraphs>
              <Paragraph>
                <TextRuns>
                  <TextRun>
                    <Value>Rekap Penjualan Harian</Value>
                    <Style />
                  </TextRun>
                </TextRuns>
                <Style />
              </Paragraph>
            </Paragraphs>
            <Top>0.35in</Top>
            <Height>0.25in</Height>
            <Width>7.4in</Width>
            <ZIndex>1</ZIndex>
            <Style>
              <FontSize>11pt</FontSize>
              <TextAlign>Center</TextAlign>
            </Style>
          </Textbox>
          <Textbox Name="txtPeriode">
            <Paragraphs>
              <Paragraph>
                <TextRuns>
                  <TextRun>
                    <Value>="Periode: " &amp; Parameters!Periode.Value</Value>
                    <Style />
                  </TextRun>
                </TextRuns>
                <Style />
              </Paragraph>
            </Paragraphs>
            <Top>0.65in</Top>
            <Height>0.22in</Height>
            <Width>7.4in</Width>
            <ZIndex>2</ZIndex>
            <Style>
              <FontSize>9pt</FontSize>
              <TextAlign>Center</TextAlign>
            </Style>
          </Textbox>
          <Tablix Name="tblRekap">
            <TablixBody>
              <TablixColumns>
                <TablixColumn>
                  <Width>2.0in</Width>
                </TablixColumn>
                <TablixColumn>
                  <Width>2.0in</Width>
                </TablixColumn>
                <TablixColumn>
                  <Width>3.4in</Width>
                </TablixColumn>
              </TablixColumns>
              <TablixRows>
                <TablixRow>
                  <Height>0.24in</Height>
                  <TablixCells>
                    <TablixCell>
                      <CellContents>
                        <Textbox Name="h1">
                          <Paragraphs>
                            <Paragraph>
                              <TextRuns>
                                <TextRun>
                                  <Value>Tanggal</Value>
                                  <Style />
                                </TextRun>
                              </TextRuns>
                              <Style />
                            </Paragraph>
                          </Paragraphs>
                          <Style>
                            <Border>
                              <Style>Solid</Style>
                            </Border>
                            <BackgroundColor>LightGrey</BackgroundColor>
                            <FontWeight>Bold</FontWeight>
                          </Style>
                        </Textbox>
                      </CellContents>
                    </TablixCell>
                    <TablixCell>
                      <CellContents>
                        <Textbox Name="h2">
                          <Paragraphs>
                            <Paragraph>
                              <TextRuns>
                                <TextRun>
                                  <Value>Jumlah Transaksi</Value>
                                  <Style />
                                </TextRun>
                              </TextRuns>
                              <Style />
                            </Paragraph>
                          </Paragraphs>
                          <Style>
                            <Border>
                              <Style>Solid</Style>
                            </Border>
                            <BackgroundColor>LightGrey</BackgroundColor>
                            <FontWeight>Bold</FontWeight>
                            <TextAlign>Right</TextAlign>
                          </Style>
                        </Textbox>
                      </CellContents>
                    </TablixCell>
                    <TablixCell>
                      <CellContents>
                        <Textbox Name="h3">
                          <Paragraphs>
                            <Paragraph>
                              <TextRuns>
                                <TextRun>
                                  <Value>Total</Value>
                                  <Style />
                                </TextRun>
                              </TextRuns>
                              <Style />
                            </Paragraph>
                          </Paragraphs>
                          <Style>
                            <Border>
                              <Style>Solid</Style>
                            </Border>
                            <BackgroundColor>LightGrey</BackgroundColor>
                            <FontWeight>Bold</FontWeight>
                            <TextAlign>Right</TextAlign>
                          </Style>
                        </Textbox>
                      </CellContents>
                    </TablixCell>
                  </TablixCells>
                </TablixRow>
                <TablixRow>
                  <Height>0.22in</Height>
                  <TablixCells>
                    <TablixCell>
                      <CellContents>
                        <Textbox Name="d1">
                          <CanGrow>true</CanGrow>
                          <Paragraphs>
                            <Paragraph>
                              <TextRuns>
                                <TextRun>
                                  <Value>=Fields!tanggal.Value</Value>
                                  <Style />
                                </TextRun>
                              </TextRuns>
                              <Style />
                            </Paragraph>
                          </Paragraphs>
                          <Style>
                            <Border>
                              <Style>Solid</Style>
                            </Border>
                          </Style>
                        </Textbox>
                      </CellContents>
                    </TablixCell>
                    <TablixCell>
                      <CellContents>
                        <Textbox Name="d2">
                          <CanGrow>true</CanGrow>
                          <Paragraphs>
                            <Paragraph>
                              <TextRuns>
                                <TextRun>
                                  <Value>=Fields!jumlah.Value</Value>
                                  <Style />
                                </TextRun>
                              </TextRuns>
                              <Style />
                            </Paragraph>
                          </Paragraphs>
                          <Style>
                            <Border>
                              <Style>Solid</Style>
                            </Border>
                            <TextAlign>Right</TextAlign>
                          </Style>
                        </Textbox>
                      </CellContents>
                    </TablixCell>
                    <TablixCell>
                      <CellContents>
                        <Textbox Name="d3">
                          <CanGrow>true</CanGrow>
                          <Paragraphs>
                            <Paragraph>
                              <TextRuns>
                                <TextRun>
                                  <Value>=Fields!total.Value</Value>
                                  <Style />
                                </TextRun>
                              </TextRuns>
                              <Style />
                            </Paragraph>
                          </Paragraphs>
                          <Style>
                            <Border>
                              <Style>Solid</Style>
                            </Border>
                            <Format>Rp #,##0</Format>
                            <TextAlign>Right</TextAlign>
                          </Style>
                        </Textbox>
                      </CellContents>
                    </TablixCell>
                  </TablixCells>
                </TablixRow>
                <TablixRow>
                  <Height>0.24in</Height>
                  <TablixCells>
                    <TablixCell>
                      <CellContents>
                        <Textbox Name="t1">
                          <Paragraphs>
                            <Paragraph>
                              <TextRuns>
                                <TextRun>
                                  <Value>TOTAL</Value>
                                  <Style />
                                </TextRun>
                              </TextRuns>
                              <Style />
                            </Paragraph>
                          </Paragraphs>
                          <Style>
                            <Border>
                              <Style>Solid</Style>
                            </Border>
                            <FontWeight>Bold</FontWeight>
                          </Style>
                        </Textbox>
                      </CellContents>
                    </TablixCell>
                    <TablixCell>
                      <CellContents>
                        <Textbox Name="t2">
                          <Paragraphs>
                            <Paragraph>
                              <TextRuns>
                                <TextRun>
                                  <Value>=Sum(Fields!jumlah.Value)</Value>
                                  <Style />
                                </TextRun>
                              </TextRuns>
                              <Style />
                            </Paragraph>
                          </Paragraphs>
                          <Style>
                            <Border>
                              <Style>Solid</Style>
                            </Border>
                            <FontWeight>Bold</FontWeight>
                            <TextAlign>Right</TextAlign>
                          </Style>
                        </Textbox>
                      </CellContents>
                    </TablixCell>
                    <TablixCell>
                      <CellContents>
                        <Textbox Name="t3">
                          <Paragraphs>
                            <Paragraph>
                              <TextRuns>
                                <TextRun>
                                  <Value>=Sum(Fields!total.Value)</Value>
                                  <Style />
                                </TextRun>
                              </TextRuns>
                              <Style />
                            </Paragraph>
                          </Paragraphs>
                          <Style>
                            <Border>
                              <Style>Solid</Style>
                            </Border>
                            <Format>Rp #,##0</Format>
                            <FontWeight>Bold</FontWeight>
                            <TextAlign>Right</TextAlign>
                          </Style>
                        </Textbox>
                      </CellContents>
                    </TablixCell>
                  </TablixCells>
                </TablixRow>
              </TablixRows>
            </TablixBody>
            <TablixColumnHierarchy>
              <TablixMembers>
                <TablixMember />
                <TablixMember />
                <TablixMember />
              </TablixMembers>
            </TablixColumnHierarchy>
            <TablixRowHierarchy>
              <TablixMembers>
                <TablixMember />
                <TablixMember>
                  <Group Name="Details" />
                </TablixMember>
                <TablixMember />
              </TablixMembers>
            </TablixRowHierarchy>
            <DataSetName>RekapHarian</DataSetName>
            <Top>1.0in</Top>
            <Height>0.7in</Height>
            <Width>7.4in</Width>
            <ZIndex>4</ZIndex>
            <Style />
          </Tablix>
        </ReportItems>
        <Height>6in</Height>
        <Style />
      </Body>
      <Width>7.4in</Width>
      <Page>
        <PageHeight>11.69in</PageHeight>
        <PageWidth>8.27in</PageWidth>
        <LeftMargin>0.4in</LeftMargin>
        <RightMargin>0.4in</RightMargin>
        <TopMargin>0.4in</TopMargin>
        <BottomMargin>0.4in</BottomMargin>
        <Style />
      </Page>
    </ReportSection>
  </ReportSections>
  <ReportParameters>
    <ReportParameter Name="NamaToko">
      <DataType>String</DataType>
      <Nullable>true</Nullable>
      <AllowBlank>true</AllowBlank>
      <Prompt>NamaToko</Prompt>
    </ReportParameter>
    <ReportParameter Name="Periode">
      <DataType>String</DataType>
      <Nullable>true</Nullable>
      <AllowBlank>true</AllowBlank>
      <Prompt>Periode</Prompt>
    </ReportParameter>
  </ReportParameters>
  <Language>id-ID</Language>
  <rd:ReportUnitType>Inch</rd:ReportUnitType>
  <rd:ReportID>24ec3917-7a5e-43d7-b6e5-927859ae4a11</rd:ReportID>
</Report>
```

> Catatan pelaksana: bila render gagal dengan "TablixMember count", pastikan `TablixRows` (3) = leaf `TablixMember` (3) dan total-row di urutan setelah member `Details`.

## Appendix C — `Struk.vb` (isi penuh)

```vb
Imports System.Collections.Generic
Imports System.Data
Imports System.Drawing.Printing

' Logika struk yang dipakai bersama FormTransaksi & FormDetailTransaksi.
Public Module Struk

    Private _barisCetak As New List(Of String)()
    Private _barisMulai As Integer = 0

    ' Susun baris struk (fixed-width) untuk satu transaksi. Kosong bila tak ada.
    Public Function BarisStruk(idTransaksi As String) As List(Of String)
        Dim dtHeader = AmbilData(
            "SELECT t.id_transaksi, t.tanggal, t.nama_pelanggan, t.grand_total, t.bayar, t.kembalian, " &
            "       t.jenis_pesanan, t.nomor_meja, t.metode_bayar, p.nama_lengkap, p.username " &
            "FROM transaksi t LEFT JOIN pengguna p ON p.id_pengguna = t.id_kasir " &
            "WHERE t.id_transaksi = @id", P("@id", idTransaksi))
        If dtHeader.Rows.Count = 0 Then Return New List(Of String)()

        Dim dtDetail = AmbilData(
            "SELECT m.nama_menu, d.jumlah, d.harga_satuan, d.sub_total " &
            "FROM detail_transaksi d INNER JOIN menu m ON m.id_menu = d.id_menu " &
            "WHERE d.id_transaksi = @id ORDER BY d.id_detail", P("@id", idTransaksi))

        Return SusunBarisStruk(dtHeader.Rows(0), dtDetail)
    End Function

    ' Cetak (atau preview) struk satu transaksi.
    Public Sub CetakStruk(idTransaksi As String)
        If String.IsNullOrEmpty(idTransaksi) Then
            MessageBox.Show("Belum ada transaksi tersimpan untuk dicetak.", "Info",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Try
            _barisCetak = BarisStruk(idTransaksi)
            If _barisCetak.Count = 0 Then
                MessageBox.Show("Data transaksi tidak ditemukan di database.", "Info",
                                MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            _barisMulai = 0

            Using pd As New PrintDocument()
                pd.DocumentName = "Struk " & idTransaksi
                AturKertas(pd)
                AddHandler pd.BeginPrint, AddressOf Cetak_BeginPrint
                AddHandler pd.PrintPage, AddressOf Cetak_PrintPage

                If Pengaturan.CETAK_LANGSUNG Then
                    pd.Print()
                Else
                    Using prev As New PrintPreviewDialog()
                        prev.Document = pd
                        prev.Width = 800
                        prev.Height = 700
                        prev.ShowDialog()
                    End Using
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal mencetak: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ---------- Dipindah verbatim dari FormTransaksi.vb ----------

    Private Sub AturKertas(pd As PrintDocument)
        Dim lebarKertas As Integer = CInt(Pengaturan.LEBAR_KERTAS_MM * 100 / 25.4)
        pd.DefaultPageSettings.Landscape = False
        pd.DefaultPageSettings.Margins = New Margins(2, 2, 2, 2)
        pd.DefaultPageSettings.PaperSize = New PaperSize("Struk", lebarKertas, 1200)
    End Sub

    Private Sub Cetak_BeginPrint(sender As Object, e As PrintEventArgs)
        _barisMulai = 0
    End Sub

    Private Sub Cetak_PrintPage(sender As Object, e As PrintPageEventArgs)
        Using f As New Font("Consolas", 9.0F)
            Dim x As Single = e.MarginBounds.Left
            Dim y As Single = e.MarginBounds.Top
            Dim lh As Single = f.GetHeight(e.Graphics) + 1

            Do While _barisMulai < _barisCetak.Count
                If y + lh > e.MarginBounds.Bottom Then
                    e.HasMorePages = True
                    Return
                End If
                e.Graphics.DrawString(_barisCetak(_barisMulai), f, Brushes.Black, x, y)
                y += lh
                _barisMulai += 1
            Loop

            e.HasMorePages = False
        End Using
    End Sub

    Private Function SusunBarisStruk(header As DataRow, detail As DataTable) As List(Of String)
        Dim lebar As Integer = Pengaturan.LEBAR_STRUK
        Dim baris As New List(Of String)()

        baris.Add(Tengah(Pengaturan.NAMA_TOKO & " - " & Pengaturan.CABANG, lebar))
        baris.Add(New String("-"c, lebar))
        baris.Add(BarisInfo("No", header("id_transaksi").ToString().Trim()))
        baris.Add(BarisInfo("Date", Convert.ToDateTime(header("tanggal")).ToString("dd-MM-yyyy HH:mm")))
        baris.Add(BarisInfo("Info", header("nama_pelanggan").ToString().Trim()))

        Dim jenis As String = header("jenis_pesanan").ToString().Trim().ToUpperInvariant()
        If jenis = "DINE IN" Then
            Dim meja As String = If(IsDBNull(header("nomor_meja")), "-", header("nomor_meja").ToString().Trim())
            baris.Add(BarisInfo("Table", meja))
        End If
        baris.Add(BarisInfo("Purpose", jenis))

        Dim kasir As String = ""
        If Not IsDBNull(header("nama_lengkap")) Then kasir = header("nama_lengkap").ToString().Trim()
        If kasir = "" AndAlso Not IsDBNull(header("username")) Then kasir = header("username").ToString().Trim()
        baris.Add(BarisInfo("Cashier", kasir))
        baris.Add(New String("-"c, lebar))

        Dim totalQty As Integer = 0
        For Each r As DataRow In detail.Rows
            Dim namaMenu As String = Potong(r("nama_menu").ToString().Trim(), lebar)
            baris.Add(namaMenu)

            Dim qty As Integer = Convert.ToInt32(r("jumlah"))
            Dim harga As Decimal = Convert.ToDecimal(r("harga_satuan"))
            Dim subTotal As Decimal = Convert.ToDecimal(r("sub_total"))
            totalQty += qty

            Dim kiri As String = " " & qty.ToString() & "x  @" & FormatRupiah(harga)
            Dim kanan As String = FormatRupiah(subTotal)
            Dim spasi As Integer = lebar - kiri.Length - kanan.Length
            If spasi < 1 Then
                baris.Add(Potong(kiri, lebar))
                baris.Add(RataKanan(kanan, lebar))
            Else
                baris.Add(kiri & New String(" "c, spasi) & kanan)
            End If
        Next

        baris.Add(New String("-"c, lebar))
        baris.Add(totalQty.ToString() & " items")
        baris.Add(RataKanan("Grand Total : " & FormatRupiah(Convert.ToDecimal(header("grand_total"))), lebar))

        Dim metode As String = header("metode_bayar").ToString().Trim().ToUpperInvariant()
        Dim labelBayar As String = If(metode = "TUNAI", "CASH", metode)
        baris.Add(RataKanan(labelBayar & " : " & FormatRupiah(Convert.ToDecimal(header("bayar"))), lebar))
        If metode = "TUNAI" Then
            baris.Add(RataKanan("Change : " & FormatRupiah(Convert.ToDecimal(header("kembalian"))), lebar))
        End If

        baris.Add(New String("-"c, lebar))
        For Each footer As String In Pengaturan.FooterStruk
            If Not String.IsNullOrWhiteSpace(footer) Then baris.Add(Tengah(footer, lebar))
        Next
        baris.Add(Tengah("Thank You", lebar))

        Return baris
    End Function

    Private Function BarisInfo(label As String, nilai As String) As String
        Return Potong(label.PadRight(8) & ": " & If(nilai, ""), Pengaturan.LEBAR_STRUK)
    End Function

    Private Function Tengah(teks As String, lebar As Integer) As String
        teks = Potong(teks, lebar)
        Dim kiri As Integer = (lebar - teks.Length) \ 2
        If kiri < 0 Then kiri = 0
        Return New String(" "c, kiri) & teks
    End Function

    Private Function RataKanan(teks As String, lebar As Integer) As String
        teks = Potong(teks, lebar)
        Return teks.PadLeft(lebar)
    End Function

    Private Function Potong(teks As String, lebar As Integer) As String
        If String.IsNullOrEmpty(teks) Then Return ""
        If lebar < 0 Then lebar = 0
        If teks.Length <= lebar Then Return teks
        Return teks.Substring(0, lebar)
    End Function

End Module
```

## Appendix D-1 — `FormDetailTransaksi.Designer.vb` (peta kontrol)

Buat file Designer standard (pola `FormLaporan.Designer.vb`: `DesignerGenerated`, `Dispose`, `InitializeComponent`, deklarasi `Friend WithEvents`). **Tidak ada `.resx`.**

Form: `Name="FormDetailTransaksi"`, `Text="Detail Transaksi"`, `FormBorderStyle=FixedDialog`, `StartPosition=CenterParent`, `MaximizeBox=False`, `MinimizeBox=False`, `ClientSize=New Size(470,560)`, `Font` = Segoe UI 9.

Kontrol (Location/Size/Text):

| Kontrol | Tipe | Location | Size | Text/Properti |
|---|---|---|---|---|
| `lblJudul` | Label | (16,12) | auto | "Detail transaksi", Font Segoe UI 14 Bold |
| `pnlHeader` | Panel | (16,50) | (438,160) | BorderStyle=FixedSingle |
| `lblNoL` | Label | (12,12) di pnlHeader | auto | "No" |
| `lblNo` | Label | (110,12) | auto | "" |
| `lblTglL` | Label | (12,36) | auto | "Tanggal" |
| `lblTanggal` | Label | (110,36) | auto | "" |
| `lblPelL` | Label | (12,60) | auto | "Pelanggan" |
| `lblPelanggan` | Label | (110,60) | auto | "" |
| `lblPesL` | Label | (12,84) | auto | "Pesanan" |
| `lblPesanan` | Label | (110,84) | auto | "" |
| `lblKasirL` | Label | (12,108) | auto | "Kasir" |
| `lblKasir` | Label | (110,108) | auto | "" |
| `lblMetodeL` | Label | (12,132) | auto | "Metode bayar" |
| `lblMetode` | Label | (110,132) | auto | "" |
| `dgvDetail` | DataGridView | (16,224) | (438,160) | AllowUserToAddRows=False, ReadOnly=True, RowHeadersVisible=False, SelectionMode=FullRowSelect, MultiSelect=False, AutoSizeColumnsMode=Fill |
| `lblJumlahItemL` | Label | (200,396) | auto | "Jumlah item" |
| `lblJumlahItem` | Label | (345,396) | (120,16) | "" (AutoSize=False, TextAlign=MiddleRight) |
| `lblGrandTotalL` | Label | (200,420) | auto | "Grand Total" |
| `lblGrandTotal` | Label | (345,420) | (120,16) | "" (AutoSize=False, Font Bold, TextAlign=MiddleRight) |
| `lblBayarL` | Label | (200,444) | auto | "Bayar" |
| `lblBayar` | Label | (345,444) | (120,16) | "" (AutoSize=False, TextAlign=MiddleRight) |
| `lblKembalianL` | Label | (200,468) | auto | "Kembalian" |
| `lblKembalian` | Label | (345,468) | (120,16) | "" (AutoSize=False, TextAlign=MiddleRight) |
| `btnCetakUlang` | Button | (230,510) | (105,34) | "Cetak ulang" |
| `btnTutup` | Button | (345,510) | (105,34) | "Tutup" |

Kontrol `lblJudul`, `pnlHeader` (+isinya), `dgvDetail`, label total, dua tombol ditambahkan ke `Me.Controls` (yang di dalam `pnlHeader` ke `Me.pnlHeader.Controls`).

## Appendix D-2 — `FormDetailTransaksi.vb` (isi penuh)

```vb
Imports System.Data

Public Class FormDetailTransaksi

    Private _idTransaksi As String = ""

    ' Dipanggil FormLaporan (atau tes) SEBELUM ShowDialog.
    Public Sub Tampilkan(idTransaksi As String)
        _idTransaksi = idTransaksi
        SiapkanKolom()
        MuatDetail()
    End Sub

    Private Sub FormDetailTransaksi_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        SiapkanKolom()
        ' Tampilkan() dipanggil SEBELUM ShowDialog, jadi MuatDetail() sudah
        ' mengatur visibilitas Kembalian sesuai TUNAI. Hanya sembunyikan sebagai
        ' default bila form tampil tanpa id (Load ini jalan setelah Tampilkan).
        If _idTransaksi = "" Then
            lblKembalianL.Visible = False
            lblKembalian.Visible = False
        End If
    End Sub

    ' ---------- Kolom grid rincian ----------
    Private Sub SiapkanKolom()
        If dgvDetail.Columns.Count > 0 Then Return
        dgvDetail.Columns.Clear()
        dgvDetail.Columns.Add("cMenu", "Menu")
        dgvDetail.Columns.Add("cQty", "Qty")
        dgvDetail.Columns.Add("cHarga", "Harga")
        dgvDetail.Columns.Add("cSub", "Subtotal")
        dgvDetail.Columns("cQty").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        dgvDetail.Columns("cHarga").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        dgvDetail.Columns("cSub").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
    End Sub

    ' ---------- Muat header + rincian dari DB ----------
    Private Sub MuatDetail()
        Try
            Dim dtHeader = AmbilData(
                "SELECT t.id_transaksi, t.tanggal, t.nama_pelanggan, t.grand_total, t.bayar, t.kembalian, " &
                "       t.jenis_pesanan, t.nomor_meja, t.metode_bayar, p.nama_lengkap, p.username " &
                "FROM transaksi t LEFT JOIN pengguna p ON p.id_pengguna = t.id_kasir " &
                "WHERE t.id_transaksi = @id", P("@id", _idTransaksi))

            If dtHeader.Rows.Count = 0 Then
                MessageBox.Show("Transaksi tidak ditemukan.", "Info",
                                MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            Dim r As DataRow = dtHeader.Rows(0)
            lblNo.Text = r("id_transaksi").ToString()
            lblTanggal.Text = Convert.ToDateTime(r("tanggal")).ToString("dd-MM-yyyy HH:mm")
            lblPelanggan.Text = r("nama_pelanggan").ToString()

            Dim jenis As String = r("jenis_pesanan").ToString()
            Dim meja As String = If(IsDBNull(r("nomor_meja")), "", r("nomor_meja").ToString().Trim())
            If jenis = "DINE IN" AndAlso meja <> "" Then
                lblPesanan.Text = "Dine In, Meja " & meja
            ElseIf jenis = "DINE IN" Then
                lblPesanan.Text = "Dine In"
            Else
                lblPesanan.Text = "Take Away"
            End If

            Dim kasir As String = ""
            If Not IsDBNull(r("nama_lengkap")) Then kasir = r("nama_lengkap").ToString().Trim()
            If kasir = "" AndAlso Not IsDBNull(r("username")) Then kasir = r("username").ToString().Trim()
            lblKasir.Text = kasir

            Dim metode As String = r("metode_bayar").ToString()
            lblMetode.Text = metode

            Dim dtDetail = AmbilData(
                "SELECT m.nama_menu, d.jumlah, d.harga_satuan, d.sub_total " &
                "FROM detail_transaksi d INNER JOIN menu m ON m.id_menu = d.id_menu " &
                "WHERE d.id_transaksi = @id ORDER BY d.id_detail", P("@id", _idTransaksi))

            dgvDetail.Rows.Clear()
            Dim totalQty As Integer = 0
            For Each d As DataRow In dtDetail.Rows
                Dim qty As Integer = Convert.ToInt32(d("jumlah"))
                totalQty += qty
                dgvDetail.Rows.Add(
                    d("nama_menu").ToString(),
                    qty,
                    FormatRupiah(Convert.ToDecimal(d("harga_satuan"))),
                    FormatRupiah(Convert.ToDecimal(d("sub_total"))))
            Next

            lblJumlahItem.Text = totalQty.ToString()
            lblGrandTotal.Text = "Rp " & FormatRupiah(Convert.ToDecimal(r("grand_total")))
            lblBayar.Text = "Rp " & FormatRupiah(Convert.ToDecimal(r("bayar")))

            Dim tunai As Boolean = (metode = "TUNAI")
            lblKembalianL.Visible = tunai
            lblKembalian.Visible = tunai
            lblKembalian.Text = "Rp " & FormatRupiah(Convert.ToDecimal(r("kembalian")))
        Catch ex As Exception
            MessageBox.Show("Gagal memuat detail transaksi: " & ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnCetakUlang_Click(sender As Object, e As EventArgs) Handles btnCetakUlang.Click
        Struk.CetakStruk(_idTransaksi)
    End Sub

    Private Sub btnTutup_Click(sender As Object, e As EventArgs) Handles btnTutup.Click
        Me.Close()
    End Sub

End Class
```

## Appendix E-1 — `FormLaporan.Designer.vb` (delta)

`dgvLaporan` (19,347; 1033×281) dan `btnDetail` (di `pnlFilter`, 768,78) **sudah ada** — jangan diubah. Yang hilang cuma `ReportViewer1`; kembalikan:

Tambah di blok `New` (setelah `Me.dgvLaporan = New ...`):
```vb
        Me.ReportViewer1 = New Microsoft.Reporting.WinForms.ReportViewer()
```
Tambah `Me.ReportViewer1.SuspendLayout()` di blok SuspendLayout (dekat `Me.pnlTotal.SuspendLayout()`) dan `Me.ReportViewer1.ResumeLayout(False)` di blok ResumeLayout (dekat `Me.ResumeLayout(False)`).

Lalu sebelum blok `'FormLaporan`, tambah:
```vb
        '
        'ReportViewer1
        '
        Me.ReportViewer1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right) _
            Or System.Windows.Forms.AnchorStyles.Bottom), System.Windows.Forms.AnchorStyles)
        Me.ReportViewer1.Location = New System.Drawing.Point(19, 710)
        Me.ReportViewer1.Name = "ReportViewer1"
        Me.ReportViewer1.Size = New System.Drawing.Size(1037, 250)
        Me.ReportViewer1.TabIndex = 27
```
Ubah `Me.ClientSize`:
```vb
        Me.ClientSize = New System.Drawing.Size(1088, 975)
```
Tambah ke `Me.Controls`:
```vb
        Me.Controls.Add(Me.ReportViewer1)
```
Tambah deklarasi `Friend WithEvents`:
```vb
    Friend WithEvents ReportViewer1 As Microsoft.Reporting.WinForms.ReportViewer
```

## Appendix E-2 — `FormLaporan.vb` (isi penuh)

```vb
Imports MySql.Data.MySqlClient
Imports System.Data
Imports System.Collections.Generic
Imports System.Globalization

Public Class FormLaporan

    ' ---------- Saat form dibuka ----------
    Private Sub FormLaporan_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ReportViewer1.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right Or AnchorStyles.Bottom
        ReportViewer1.ProcessingMode = Microsoft.Reporting.WinForms.ProcessingMode.Local

        SiapkanKolomGrid()
        IsiComboFilter()
        AturTanggalDefault()
        MuatLaporan()
    End Sub

    ' ---------- Filter default: awal bulan s/d hari ini ----------
    Private Sub AturTanggalDefault()
        dtpMulai.Value = New Date(Date.Today.Year, Date.Today.Month, 1)
        dtpSelesai.Value = Date.Today
    End Sub

    ' ---------- Kolom grid daftar transaksi ----------
    Private Sub SiapkanKolomGrid()
        If dgvLaporan.Columns.Count > 0 Then Return
        ' Properti grid diset di kode (Designer bawaan pemilik tak menyetelnya).
        dgvLaporan.AllowUserToAddRows = False
        dgvLaporan.ReadOnly = True
        dgvLaporan.RowHeadersVisible = False
        dgvLaporan.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvLaporan.MultiSelect = False
        dgvLaporan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None
        dgvLaporan.Columns.Clear()
        dgvLaporan.Columns.Add("cNo", "No")
        dgvLaporan.Columns.Add("cTanggal", "Tanggal")
        dgvLaporan.Columns.Add("cId", "ID")
        dgvLaporan.Columns.Add("cKasir", "Kasir")
        dgvLaporan.Columns.Add("cPelanggan", "Pelanggan")
        dgvLaporan.Columns.Add("cMeja", "Meja")
        dgvLaporan.Columns.Add("cMetode", "Metode")
        dgvLaporan.Columns.Add("cTotal", "Total")
        dgvLaporan.Columns("cTotal").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
    End Sub

    ' ---------- Isi combo filter ("- Semua -" = tanpa filter) ----------
    Private Sub IsiComboFilter()
        cbJenisPesanan.Items.Clear()
        cbJenisPesanan.Items.AddRange(New Object() {"- Semua -", "DINE IN", "TAKE AWAY"})
        cbJenisPesanan.SelectedIndex = 0

        cbMetodeBayar.Items.Clear()
        cbMetodeBayar.Items.AddRange(New Object() {"- Semua -", "TUNAI", "QRIS", "TRANSFER"})
        cbMetodeBayar.SelectedIndex = 0

        Try
            Dim dtKasir = AmbilData(
                "SELECT id_pengguna, nama_lengkap FROM pengguna WHERE peran = 'KASIR' ORDER BY nama_lengkap")
            Dim barisSemua As DataRow = dtKasir.NewRow()
            barisSemua("id_pengguna") = 0
            barisSemua("nama_lengkap") = "- Semua -"
            dtKasir.Rows.InsertAt(barisSemua, 0)

            cbKasir.DataSource = dtKasir
            cbKasir.DisplayMember = "nama_lengkap"
            cbKasir.ValueMember = "id_pengguna"
        Catch ex As Exception
            MessageBox.Show("Gagal memuat daftar kasir: " & ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ---------- Satu sumber untuk klausa WHERE + daftar parameter ----------
    Private Function BangunFilter(hariAwal As Date, hariAkhir As Date,
                                  ByRef prm As List(Of MySqlParameter)) As String
        prm = New List(Of MySqlParameter) From {
            P("@awal", hariAwal),
            P("@akhir", hariAkhir.AddDays(1))
        }

        Dim k As String = ""
        If cbJenisPesanan.SelectedIndex > 0 Then
            k &= " AND t.jenis_pesanan = @jenis"
            prm.Add(P("@jenis", cbJenisPesanan.SelectedItem.ToString()))
        End If
        If cbMetodeBayar.SelectedIndex > 0 Then
            k &= " AND t.metode_bayar = @metode"
            prm.Add(P("@metode", cbMetodeBayar.SelectedItem.ToString()))
        End If
        If cbKasir.SelectedValue IsNot Nothing AndAlso Convert.ToInt32(cbKasir.SelectedValue) > 0 Then
            k &= " AND t.id_kasir = @kasir"
            prm.Add(P("@kasir", Convert.ToInt32(cbKasir.SelectedValue)))
        End If
        Return k
    End Function

    ' ---------- Muat data laporan ----------
    Private Sub MuatLaporan()
        If dtpMulai.Value.Date > dtpSelesai.Value.Date Then
            MessageBox.Show("Tanggal 'Dari' tidak boleh lebih besar dari 'Sampai'.",
                            "Filter Tidak Valid", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim awal As Date = dtpMulai.Value.Date
        Dim akhir As Date = dtpSelesai.Value.Date

        Try
            Dim prm As New List(Of MySqlParameter)()
            Dim klausa As String = BangunFilter(awal, akhir, prm)
            Dim prmA = prm.ToArray()

            ' Ringkasan: jumlah + total
            Dim dtRingkasan = AmbilData(
                "SELECT COUNT(*) AS jml, COALESCE(SUM(t.grand_total),0) AS total " &
                "FROM transaksi t WHERE t.tanggal >= @awal AND t.tanggal < @akhir" & klausa, prmA)
            Dim jml As Integer = Convert.ToInt32(dtRingkasan.Rows(0)("jml"))
            Dim total As Decimal = Convert.ToDecimal(dtRingkasan.Rows(0)("total"))

            ' Ringkasan: menu terjual
            Dim dtMenu = AmbilData(
                "SELECT COALESCE(SUM(d.jumlah),0) AS menu FROM detail_transaksi d " &
                "JOIN transaksi t ON d.id_transaksi = t.id_transaksi " &
                "WHERE t.tanggal >= @awal AND t.tanggal < @akhir" & klausa, prmA)
            Dim menuTerjual As Integer = Convert.ToInt32(dtMenu.Rows(0)("menu"))

            ' Daftar transaksi -> grid
            Dim dtTrx = AmbilData(
                "SELECT t.id_transaksi, t.tanggal, p.nama_lengkap AS kasir, " &
                "t.nama_pelanggan, t.nomor_meja, t.metode_bayar, t.grand_total " &
                "FROM transaksi t LEFT JOIN pengguna p ON t.id_kasir = p.id_pengguna " &
                "WHERE t.tanggal >= @awal AND t.tanggal < @akhir" & klausa & " ORDER BY t.tanggal", prmA)
            IsiGrid(dtTrx)

            ' Rekap harian -> ReportViewer
            Dim dtRekap = AmbilData(
                "SELECT DATE(t.tanggal) AS tanggal, COUNT(*) AS jumlah, COALESCE(SUM(t.grand_total),0) AS total " &
                "FROM transaksi t WHERE t.tanggal >= @awal AND t.tanggal < @akhir" & klausa & " " &
                "GROUP BY DATE(t.tanggal) ORDER BY DATE(t.tanggal)", prmA)

            ' Kartu KPI
            lblKpi4Val.Text = "Rp " & FormatRupiah(total)
            Label11.Text = jml.ToString()
            Label10.Text = "Rp " & FormatRupiah(If(jml > 0, total / jml, 0D))
            Label12.Text = menuTerjual.ToString()

            ' Periode + baris total
            Label13.Text = awal.ToString("dd MMM yyyy", CultureInfo.GetCultureInfo("id-ID")) & " - " &
                           akhir.ToString("dd MMM yyyy", CultureInfo.GetCultureInfo("id-ID"))
            Label14.Text = jml.ToString() & " transaksi ditampilkan"
            Label15.Text = "Total : Rp " & FormatRupiah(total)

            IsiReport(dtRekap)
        Catch ex As Exception
            MessageBox.Show("Gagal memuat laporan: " & ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ---------- Isi grid daftar transaksi ----------
    Private Sub IsiGrid(dt As DataTable)
        dgvLaporan.Rows.Clear()
        Dim n As Integer = 0
        For Each r As DataRow In dt.Rows
            n += 1
            dgvLaporan.Rows.Add(
                n,
                Convert.ToDateTime(r("tanggal")).ToString("dd/MM/yyyy HH:mm"),
                r("id_transaksi").ToString(),
                If(IsDBNull(r("kasir")), "-", r("kasir").ToString()),
                r("nama_pelanggan").ToString(),
                If(IsDBNull(r("nomor_meja")) OrElse r("nomor_meja").ToString() = "", "-", r("nomor_meja").ToString()),
                r("metode_bayar").ToString(),
                "Rp " & FormatRupiah(Convert.ToDecimal(r("grand_total"))))
        Next
        btnDetail.Enabled = (dgvLaporan.Rows.Count > 0)
    End Sub

    ' ---------- Isi ReportViewer dengan rekap harian ----------
    Private Sub IsiReport(dtRekap As DataTable)
        Dim dtLaporan As New DataTable("RekapHarian")
        dtLaporan.Columns.Add("tanggal", GetType(String))
        dtLaporan.Columns.Add("jumlah", GetType(Integer))
        dtLaporan.Columns.Add("total", GetType(Decimal))

        For Each r As DataRow In dtRekap.Rows
            dtLaporan.Rows.Add(
                Convert.ToDateTime(r("tanggal")).ToString("dd/MM/yyyy"),
                Convert.ToInt32(r("jumlah")),
                Convert.ToDecimal(r("total")))
        Next

        Dim lr = ReportViewer1.LocalReport
        lr.DataSources.Clear()
        Using s = GetType(FormLaporan).Assembly.GetManifestResourceStream("Eyala_V2.LaporanHarian.rdlc")
            lr.LoadReportDefinition(s)
        End Using
        lr.DataSources.Add(New Microsoft.Reporting.WinForms.ReportDataSource("RekapHarian", dtLaporan))
        lr.SetParameters(New Microsoft.Reporting.WinForms.ReportParameter() {
            New Microsoft.Reporting.WinForms.ReportParameter("NamaToko", Pengaturan.NAMA_TOKO),
            New Microsoft.Reporting.WinForms.ReportParameter("Periode", Label13.Text)
        })
        ReportViewer1.RefreshReport()
    End Sub

    ' ---------- Tombol ----------
    Private Sub btnTampilkan_Click(sender As Object, e As EventArgs) Handles btnTampilkan.Click
        MuatLaporan()
    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        AturTanggalDefault()
        If cbJenisPesanan.Items.Count > 0 Then cbJenisPesanan.SelectedIndex = 0
        If cbMetodeBayar.Items.Count > 0 Then cbMetodeBayar.SelectedIndex = 0
        If cbKasir.Items.Count > 0 Then cbKasir.SelectedIndex = 0
        MuatLaporan()
    End Sub

    Private Sub btnCetak_Click(sender As Object, e As EventArgs) Handles btnCetak.Click
        ReportViewer1.PrintDialog()
    End Sub

    Private Sub dgvLaporan_SelectionChanged(sender As Object, e As EventArgs) Handles dgvLaporan.SelectionChanged
        btnDetail.Enabled = (dgvLaporan.CurrentRow IsNot Nothing)
    End Sub

    Private Sub btnDetail_Click(sender As Object, e As EventArgs) Handles btnDetail.Click
        If dgvLaporan.CurrentRow Is Nothing Then
            MessageBox.Show("Pilih satu transaksi dulu.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        Dim id As String = dgvLaporan.CurrentRow.Cells("cId").Value.ToString()
        Using f As New FormDetailTransaksi()
            f.Tampilkan(id)
            f.ShowDialog(Me)
        End Using
    End Sub

End Class
```
