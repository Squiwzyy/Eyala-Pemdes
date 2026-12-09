# Form Laporan Penjualan Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Menambah halaman Laporan Penjualan (VB.NET WinForms + MySQL + RDLC) yang
menampilkan transaksi sesuai filter periode/jenis/metode/kasir, dengan ringkasan KPI,
cetak, dan export Excel.

**Architecture:** Satu form `FormLaporan` sudah memiliki desain (filter, 4 kartu KPI,
`ReportViewer1`, panel total). Kode di `FormLaporan.vb` mengisi combo dari DB, menyusun
query berparameter, mengisi kartu KPI + baris total, lalu menyuapkan `DataTable` ke
`ReportViewer1`. Laporan RDLC disimpan sebagai *embedded resource* (bukan file lepas),
jadi dimuat lewat `LoadReportDefinition(stream)`.

**Tech Stack:** VB.NET (.NET Framework 4.8, WinForms), MySQL (`MySql.Data`),
`Microsoft.ReportingServices.ReportViewerControl.Winforms`, MSBuild.

**Spec:** `docs/superpowers/specs/2026-12-07-form-laporan-design.md`

## Global Constraints

- Semua query **berparameter**; tidak pernah menyambung nilai pengguna ke string SQL.
- Semua akses DB dibungkus `Try...Catch` dan menampilkan `MessageBox` saat gagal.
- Jangan mengubah `*.Designer.vb` / `*.resx` kecuali properti tata letak
  (`Location`, `Size`, `Anchor`, `Dock`, `MinimumSize`, `AutoScroll`,
  `Visible`, `Text`). Tidak menambah/menghapus kontrol di Designer.
- Filter tanggal memakai rentang setengah terbuka: `tanggal >= @awal AND tanggal < @akhir`,
  dengan `@akhir = dtpSelesai + 1 hari`.
- Format uang pakai `FormatRupiah()` (Koneksi.vb) → gaya `id-ID`, contoh `Rp 163.000`.
- Semua akses DB lewat helper `AmbilData(sql, P(...))` dan `P(nama, nilai)` (Koneksi.vb).
- Build: `MSBuild.exe` di `C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe`.
- Proyek **bukan** git repo → tidak ada langkah commit. Verifikasi = build + harness.
- Harness pola tetap: `powershell -NoProfile -STA -ExecutionPolicy Bypass -File <file>`.

## Review Focus

Kelas input/kegagalan yang tidak diuji langsung oleh tugas, kemungkinan besar menggigit:
paling mungkin lebih dulu.

1. `Dari Tanggal` == `Sampai Tanggal` → harus tetap memuat satu hari (bukan kosong).
2. Periode tanpa transaksi → KPI = 0, `ReportViewer` tetap render, Label14 = "0 transaksi ditampilkan".
3. `Dari Tanggal` > `Sampai Tanggal` → peringatan, tidak crash.
4. Transaksi dengan `id_kasir` NULL → kolom Kasir kosong (LEFT JOIN), tidak error.
5. Nama menu/pelanggan/ID panjang → baris tabel tetap tampil (CanGrow), tidak memotong layout.

## File Structure

- Modify: `Sesi.vb` — tambah halaman `LAPORAN` di `BolehAkses`.
- Modify: `FormSideBar.vb` — sambungkan `bttnLaporan`, loop enable, halaman awal.
- Modify: `DataSetLaporan.xsd` — ganti isi jadi satu tabel `Transaksi` (Appendix A).
- Modify: `LaporanHarian.rdlc` — laporan `Transaksi` (Appendix B).
- Modify: `FormLaporan.vb` — seluruh kode form.
- Create: `%TEMP%\eyala_rdlc_test.ps1`, `%TEMP%\eyala_laporan_test.ps1`
  (harness; `%TEMP%\eyala_akses_test.ps1` sudah ada, ditambah).

---

### Task 1: Definisi laporan RDLC

**Files:**
- Modify: `DataSetLaporan.xsd` (lihat Appendix A)
- Modify: `LaporanHarian.rdlc` (lihat Appendix B)
- Test: `%TEMP%\eyala_rdlc_test.ps1`

**Interfaces:**
- Produces: laporan bernama resource `Eyala_V2.LaporanHarian.rdlc`, dengan
  dataset **`Transaksi`** (field: `no` Int32, `id_transaksi`, `tanggal`, `kasir`,
  `pelanggan`, `meja`, `metode` String, `total` Decimal) dan parameter
  **`NamaToko`**, **`Periode`**, **`JumlahTrx`**, **`TotalPenjualan`** (semua String).
  Task 3 bergantung pada nama-nama ini persis.

- [ ] **Step 1: Tulis harness yang gagal**

Buat `%TEMP%\eyala_rdlc_test.ps1`:

```powershell
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Windows.Forms
$bin = "$env:TEMP\eyala_verify"
$asm = [Reflection.Assembly]::LoadFrom("$bin\Eyala_V2.exe")

$rv = New-Object Microsoft.Reporting.WinForms.ReportViewer
$rv.ProcessingMode = [Microsoft.Reporting.WinForms.ProcessingMode]::Local
$lr = $rv.LocalReport
$n = "Eyala_V2.LaporanHarian.rdlc"
$s = $asm.GetManifestResourceStream($n)
if ($null -eq $s) { throw "resource $n tidak ditemukan" }
$lr.LoadReportDefinition($s)

$dt = New-Object System.Data.DataTable("Transaksi")
[void]$dt.Columns.Add("no", [int])
[void]$dt.Columns.Add("id_transaksi", [string])
[void]$dt.Columns.Add("tanggal", [string])
[void]$dt.Columns.Add("kasir", [string])
[void]$dt.Columns.Add("pelanggan", [string])
[void]$dt.Columns.Add("meja", [string])
[void]$dt.Columns.Add("metode", [string])
[void]$dt.Columns.Add("total", [decimal])
[void]$dt.Rows.Add(1, "TRX-20261130-0001", "30/11/2026 13:37", "Budi", "Umum", "-", "TUNAI", [decimal]86000)
# Review Focus 4 & 5: baris dengan kasir NULL dan teks panjang harus tetap ter-render
[void]$dt.Rows.Add(2, "TRX-20261201-0002", "01/12/2026 09:10", [DBNull]::Value,
    "Pelanggan Dengan Nama Sangat Panjang Sekali Untuk Menguji Lebar Kolom", "-", "QRIS", [decimal]1234567)

$lr.DataSources.Clear()
$lr.DataSources.Add((New-Object Microsoft.Reporting.WinForms.ReportDataSource("Transaksi", $dt)))
$lr.SetParameters(@(
    (New-Object Microsoft.Reporting.WinForms.ReportParameter("NamaToko", "EYALA")),
    (New-Object Microsoft.Reporting.WinForms.ReportParameter("Periode", "01-12-2026 s/d 07-12-2026")),
    (New-Object Microsoft.Reporting.WinForms.ReportParameter("JumlahTrx", "1")),
    (New-Object Microsoft.Reporting.WinForms.ReportParameter("TotalPenjualan", "Rp 86.000"))
))

$bytes = $lr.Render("PDF", $null, $null, $null, $null, $null, $null)
if ($bytes.Length -gt 0) { Write-Host "RDLC OK ($($bytes.Length) byte)"; exit 0 }
Write-Host "RDLC GAGAL"; exit 1
```

- [ ] **Step 2: Jalankan, pastikan gagal**

Run: `powershell -NoProfile -STA -ExecutionPolicy Bypass -File "$env:TEMP\eyala_rdlc_test.ps1"`
Expected: FAIL — dataset/parameter belum ada di `.rdlc` (error definisi laporan).

- [ ] **Step 3: Ganti isi `DataSetLaporan.xsd`**

Tulis ulang seluruh file sesuai **Appendix A** (satu DataTable `Transaksi`).

- [ ] **Step 4: Ganti isi `LaporanHarian.rdlc`**

Tulis ulang seluruh file sesuai **Appendix B**.

- [ ] **Step 5: Build ke `%TEMP%\eyala_verify`**

Run:
```
& "C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe" "D:\Kuyliah\PEMDES\FP\EAS\Eyala_V2\Eyala_V2.vbproj" /t:Rebuild /p:Configuration=Debug /p:OutputPath="$env:TEMP\eyala_verify\" /v:minimal /nologo
```
Expected: build sukses (warning `BC40004` lama boleh ada).

- [ ] **Step 6: Jalankan harness, pastikan lulus**

Run: `powershell -NoProfile -STA -ExecutionPolicy Bypass -File "$env:TEMP\eyala_rdlc_test.ps1"`
Expected: `RDLC OK (n byte)`.

---

### Task 2: Hak akses halaman LAPORAN

**Files:**
- Modify: `Sesi.vb:27-30` (Select Case ADMIN)
- Modify: `Sesi.vb:31-35` (Select Case KASIR — tidak berubah)
- Modify: `FormSideBar.vb:32`, `:41-45`, `:76-81`, `:125`, tambah handler
- Test: `%TEMP%\eyala_akses_test.ps1`

**Interfaces:**
- Produces: `Sesi.BolehAkses(peran, "LAPORAN") As Boolean` → True untuk ADMIN & OWNER,
  False untuk KASIR. Tombol sidebar `bttnLaporan` diaktifkan mengikuti nilai ini.

- [ ] **Step 1: Tambah cek yang gagal ke harness**

Di akhir `%TEMP%\eyala_akses_test.ps1`, sebelum ringkasan akhir, tambah:

```powershell
Write-Host "=== Halaman LAPORAN ==="
Cek (-not $akses.Invoke($null, @('KASIR','LAPORAN'))) 'KASIR tidak boleh LAPORAN'
Cek ($akses.Invoke($null, @('ADMIN','LAPORAN'))) 'ADMIN boleh LAPORAN'
Cek ($akses.Invoke($null, @('OWNER','LAPORAN'))) 'OWNER boleh LAPORAN'
```
Catatan: cek peran lain (tanpa `-not`) diharapkan gagal sekarang.

- [ ] **Step 2: Jalankan, pastikan gagal**

Run: `powershell -NoProfile -STA -ExecutionPolicy Bypass -File "$env:TEMP\eyala_akses_test.ps1"`
Expected: `GAGAL ADMIN boleh LAPORAN`.

- [ ] **Step 3: Tambah `LAPORAN` di `Sesi.BolehAkses`**

Ubah daftar halaman ADMIN jadi:

```vb
Case "DASHBOARD", "TRANSAKSI", "JENIS MENU", "MENU", "LAPORAN"
```
(OWNER sudah `Return True`; KASIR tetap hanya `TRANSAKSI`.)

- [ ] **Step 4: Sambungkan `bttnLaporan` di `FormSideBar.vb`**

Tiga tempat, semuanya soal tombol navigasi:

1. Baris `For Each b As Button In {btnDashboard, btnTransaksi, btnJenisMenu, btnMenu}`
   (dua tempat: `_warnaAsli` dan `TandaiAktif`) → tambah `bttnLaporan` ke daftar.
2. `AturHakAkses()` → tambah entri:
   ```vb
   {bttnLaporan, "LAPORAN"}
   ```
3. Tambah handler:
   ```vb
   Private Sub bttnLaporan_Click(sender As Object, e As EventArgs) Handles bttnLaporan.Click
       BukaForm(New FormLaporan(), bttnLaporan, "LAPORAN")
   End Sub
   ```

- [ ] **Step 5: Build**

Run: build seperti Task 1 Step 5. Expected: sukses.

- [ ] **Step 6: Jalankan harness, pastikan lulus**

Run: `powershell -NoProfile -STA -ExecutionPolicy Bypass -File "$env:TEMP\eyala_akses_test.ps1"`
Expected: `OK KASIR tidak boleh LAPORAN`, `OK ADMIN boleh LAPORAN`, `OK OWNER boleh LAPORAN`,
`SEMUA CEK LULUS`.

---

### Task 3: Kode `FormLaporan`

**Files:**
- Modify: `FormLaporan.vb` (seluruhnya)
- Test: `%TEMP%\eyala_laporan_test.ps1`

**Interfaces:**
- Consumes: dataset `Transaksi` + parameter dari Task 1; `Sesi.BolehAkses` dari Task 2;
  `AmbilData`, `P`, `FormatRupiah` (Koneksi.vb).
- Produces (anggota privat, nama dipakai harness):
  - `MuatLaporan()` — memuat data + KPI + mengisi ReportViewer.
  - `IsiComboFilter()` — mengisi `cbJenisPesanan`, `cbMetodeBayar`, `cbKasir`.
  - Fungsi `SusunFilter(hariAwal As Date, hariAkhir As Date) As Data.MySqlClient.MySqlParameter()`
    mengembalikan daftar parameter lengkap dari filter yang aktif.
  - `KlausaFilter() As String` — potongan ` AND ...` untuk WHERE (sumber filter sama
    dengan `SusunFilter`; keduanya harus diubah bersamaan).

Kontrol yang dipakai (dari desain): `dtpMulai`, `dtpSelesai`, `cbJenisPesanan`,
`cbMetodeBayar`, `cbKasir`, `btnTampilkan`, `btnReset`, `btnDetail`, `btnCetak`,
`ReportViewer1`, `lblKpi4Val` (Total), `Label11` (Jumlah Trx), `Label10` (Rata-rata),
`Label12` (Menu Terjual), `Label13` (periode), `Label14` (n ditampilkan),
`Label15` (Total : Rp).

- [ ] **Step 1: Tulis harness yang gagal**

Buat `%TEMP%\eyala_laporan_test.ps1`:

```powershell
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Windows.Forms
$tmp = "$env:TEMP\eyala_verify"
$asm = [Reflection.Assembly]::LoadFrom("$tmp\Eyala_V2.exe")
$flags = [Reflection.BindingFlags]'Instance,NonPublic,Public'
$sesi = $asm.GetType('Eyala_V2.Sesi')
$sesi.GetField('IdPengguna').SetValue($null, 1)
$sesi.GetField('Username').SetValue($null, 'owner')
$sesi.GetField('NamaLengkap').SetValue($null, 'Budi Setiawan')
$sesi.GetField('Peran').SetValue($null, 'OWNER')

$t = $asm.GetType('Eyala_V2.FormLaporan')
$f = [Activator]::CreateInstance($t)
$f.Show(); Start-Sleep -Milliseconds 600

# Periode yang ada datanya
$t.GetField('dtpMulai', $flags).GetValue($f).Value = [datetime]'2026-11-30'
$t.GetField('dtpSelesai', $flags).GetValue($f).Value = [datetime]'2026-11-30'
$t.GetMethod('MuatLaporan', $flags).Invoke($f, $null)
Start-Sleep -Milliseconds 400

"total penjualan = " + $f.Controls['Panel1'].Controls['lblKpi4Val'].Text
"jumlah trx      = " + $f.Controls['Panel2'].Controls['Label11'].Text
"rata-rata       = " + $f.Controls['Panel3'].Controls['Label10'].Text
"menu terjual    = " + $f.Controls['Panel4'].Controls['Label12'].Text

$f.Close()
```

- [ ] **Step 2: Jalankan, pastikan gagal (MySQL harus hidup)**

Prereq: MySQL/XAMPP jalan dan DB `eyala` ada.
Run: `powershell -NoProfile -STA -ExecutionPolicy Bypass -File "$env:TEMP\eyala_laporan_test.ps1"`
Expected: FAIL — `FormLaporan` belum punya `MuatLaporan`/`dtpMulai`.

- [ ] **Step 3: Tulis isi `FormLaporan.vb`**

Badan lengkap ada di **Appendix C**. Ringkas tanggung jawab tiap bagian:

- `FormLaporan_Load`: `IsiComboFilter()`;
  `AturTanggalDefault()`; `MuatLaporan()`.
- `AturTanggalDefault()`: `dtpMulai.Value` = tanggal 1 bulan berjalan;
  `dtpSelesai.Value` = `Date.Today`.
- `IsiComboFilter()`: `cbJenisPesanan` = `- Semua -`, `DINE IN`, `TAKE AWAY`;
  `cbMetodeBayar` = `- Semua -`, `TUNAI`, `QRIS`, `TRANSFER`; `cbKasir` diikat ke
  `DataTable` (`id_pengguna`, `nama_lengkap`) dari
  `SELECT id_pengguna, nama_lengkap FROM pengguna WHERE peran='KASIR' ORDER BY nama_lengkap`,
  dengan item pertama `- Semua -`.
- `MuatLaporan()`: validasi `dtpMulai <= dtpSelesai` (kalau tidak, `MessageBox`
  peringatan + `Return` tanpa crash); hitung `awal`/`akhir`; panggil
  `SusunFilter`; jalankan query daftar, query KPI, query menu terjual; isi kartu,
  `Label13`, `Label14`, `Label15`; isi `ReportViewer1` lewat
  `LoadReportDefinition` + `ReportDataSource("Transaksi", dt)` + `SetParameters`.
- `btnTampilkan_Click` → `MuatLaporan()`.
- `btnReset_Click` → `AturTanggalDefault()`, combo balik ke `- Semua -`, `MuatLaporan()`.
- `btnCetak_Click` → `ReportViewer1.PrintDialog()`.
- `FormLaporan_Load` juga mengeset
  `ReportViewer1.Anchor = Top Or Left Or Right Or Bottom`.

- [ ] **Step 4: Build**

Run: build seperti Task 1 Step 5. Expected: sukses.

- [ ] **Step 5: Jalankan harness, pastikan lulus**

Run: `powershell -NoProfile -STA -ExecutionPolicy Bypass -File "$env:TEMP\eyala_laporan_test.ps1"`
Expected (DB dengan data uji 30-11-2026): `total penjualan = Rp 163.000`,
`jumlah trx = 3`, `menu terjual` sesuai DB; tanpa exception.

- [ ] **Step 6: Tambah cek Review Focus ke harness yang sama**

Tambahkan ke `eyala_laporan_test.ps1`:

```powershell
# Review Focus 1: Dari == Sampai harus tetap satu hari penuh
$t.GetField('dtpMulai', $flags).GetValue($f).Value = [datetime]'2026-11-30'
$t.GetField('dtpSelesai', $flags).GetValue($f).Value = [datetime]'2026-11-30'
$t.GetMethod('MuatLaporan', $flags).Invoke($f, $null)
if ($f.Controls['Panel2'].Controls['Label11'].Text -eq '0') { throw "Dari=Sampai jadi kosong" }

# Review Focus 2: periode kosong
$t.GetField('dtpMulai', $flags).GetValue($f).Value = [datetime]'2000-01-01'
$t.GetField('dtpSelesai', $flags).GetValue($f).Value = [datetime]'2000-01-02'
$t.GetMethod('MuatLaporan', $flags).Invoke($f, $null)
if ($f.Controls['Panel1'].Controls['lblKpi4Val'].Text -ne 'Rp 0') { throw "periode kosong bukan Rp 0" }
if ($f.Controls['pnlTotal'].Controls['Label14'].Text -ne '0 transaksi ditampilkan') { throw "Label14 salah" }

# Review Focus 2b: rentang sehari punya data lama (regresi rentang)
$t.GetField('dtpMulai', $flags).GetValue($f).Value = [datetime]'2026-11-30'
$t.GetField('dtpSelesai', $flags).GetValue($f).Value = [datetime]'2026-12-30'
$t.GetMethod('MuatLaporan', $flags).Invoke($f, $null)
if ($f.Controls['Panel2'].Controls['Label11'].Text -eq '0') { throw "rentang 30 Nov-30 Des kosong" }
```
Catatan: Review Focus 1 (Dari == Sampai) sudah tercakup cek pertama di script ini.
Review Focus 3 (Dari > Sampai) **tidak** di otomatiskan karena `MessageBox` memblokir —
diuji manual di Task 4. Review Focus 4 & 5 (id_kasir NULL, teks panjang) diuji di
sisi RDLC pada Task 1; sisi VB dijaga oleh guard `IsDBNull` di Appendix C dan tidak
melempar exception saat periode berisi data dimuat (dicek oleh script ini).

- [ ] **Step 7: Jalankan, pastikan lulus**

Run: `powershell -NoProfile -STA -ExecutionPolicy Bypass -File "$env:TEMP\eyala_laporan_test.ps1"`
Expected: tidak ada `throw`; nilai sesuai.

---

### Task 4: Verifikasi akhir + build ke `bin\Debug`

**Files:**
- Tidak ada perubahan kode.

- [ ] **Step 1: Build ke `bin\Debug`**

Run:
```
& "C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe" "D:\Kuyliah\PEMDES\FP\EAS\Eyala_V2\Eyala_V2.vbproj" /t:Rebuild /p:Configuration=Debug /v:minimal /nologo
```
Expected: sukses; `bin\Debug\Eyala_V2.exe` diperbarui bersama DLL ReportViewer.

- [ ] **Step 2: Jalankan ketiga harness**

Run:
```
powershell -NoProfile -STA -ExecutionPolicy Bypass -File "$env:TEMP\eyala_akses_test.ps1"
powershell -NoProfile -STA -ExecutionPolicy Bypass -File "$env:TEMP\eyala_rdlc_test.ps1"
powershell -NoProfile -STA -ExecutionPolicy Bypass -File "$env:TEMP\eyala_laporan_test.ps1"
```
Expected: semua lulus.

- [ ] **Step 3: Cek manual**

Login `owner/owner123` → klik **Laporan** di sidebar → periode default terisi →
**Tampilkan** → tabel transaksi tampil → **Cetak** membuka dialog cetak →
toolbar viewer punya tombol Excel. Login `kasir01/kasir123` → tombol **Laporan**
nonaktif.
Cek Review Focus 3: set **Dari** lebih besar dari **Sampai** → klik **Tampilkan**
→ muncul kotak peringatan "Tanggal 'Dari' tidak boleh lebih besar dari 'Sampai'.",
form tidak menutup, tidak error.
Cek Review Focus 5: transaksi dengan nama pelanggan panjang → baris tabel tumbuh
(CanGrow), teks tidak terpotong.

---

## Appendix A — `DataSetLaporan.xsd` (isi persis)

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
        <xs:element name="Transaksi" msprop:Generator_UserTableName="Transaksi" msprop:Generator_TableClassName="TransaksiDataTable" msprop:Generator_TableVarName="tableTransaksi" msprop:Generator_RowClassName="TransaksiRow">
          <xs:complexType>
            <xs:sequence>
              <xs:element name="no" msprop:Generator_UserColumnName="no" type="xs:int" minOccurs="0" />
              <xs:element name="id_transaksi" msprop:Generator_UserColumnName="id_transaksi" type="xs:string" minOccurs="0" />
              <xs:element name="tanggal" msprop:Generator_UserColumnName="tanggal" type="xs:string" minOccurs="0" />
              <xs:element name="kasir" msprop:Generator_UserColumnName="kasir" type="xs:string" minOccurs="0" />
              <xs:element name="pelanggan" msprop:Generator_UserColumnName="pelanggan" type="xs:string" minOccurs="0" />
              <xs:element name="meja" msprop:Generator_UserColumnName="meja" type="xs:string" minOccurs="0" />
              <xs:element name="metode" msprop:Generator_UserColumnName="metode" type="xs:string" minOccurs="0" />
              <xs:element name="total" msprop:Generator_UserColumnName="total" type="xs:decimal" minOccurs="0" />
            </xs:sequence>
          </xs:complexType>
        </xs:element>
      </xs:choice>
    </xs:complexType>
  </xs:element>
</xs:schema>
```

## Appendix B — `LaporanHarian.rdlc` (isi persis)

```xml
<?xml version="1.0" encoding="utf-8"?>
<Report xmlns="http://schemas.microsoft.com/sqlserver/reporting/2008/01/reportdefinition" xmlns:rd="http://schemas.microsoft.com/SQLServer/reporting/reportdesigner">
  <DataSources>
    <DataSource Name="DataSetLaporan">
      <ConnectionProperties>
        <DataProvider>System.Data.DataSet</DataProvider>
        <ConnectString>/* Local Connection */</ConnectString>
      </ConnectionProperties>
    </DataSource>
  </DataSources>
  <DataSets>
    <DataSet Name="Transaksi">
      <Query>
        <DataSourceName>DataSetLaporan</DataSourceName>
        <CommandText>/* Local Query */</CommandText>
      </Query>
      <Fields>
        <Field Name="no"><DataField>no</DataField><rd:TypeName>System.Int32</rd:TypeName></Field>
        <Field Name="id_transaksi"><DataField>id_transaksi</DataField><rd:TypeName>System.String</rd:TypeName></Field>
        <Field Name="tanggal"><DataField>tanggal</DataField><rd:TypeName>System.String</rd:TypeName></Field>
        <Field Name="kasir"><DataField>kasir</DataField><rd:TypeName>System.String</rd:TypeName></Field>
        <Field Name="pelanggan"><DataField>pelanggan</DataField><rd:TypeName>System.String</rd:TypeName></Field>
        <Field Name="meja"><DataField>meja</DataField><rd:TypeName>System.String</rd:TypeName></Field>
        <Field Name="metode"><DataField>metode</DataField><rd:TypeName>System.String</rd:TypeName></Field>
        <Field Name="total"><DataField>total</DataField><rd:TypeName>System.Decimal</rd:TypeName></Field>
      </Fields>
      <rd:DataSetInfo>
        <rd:DataSetName>DataSetLaporan</rd:DataSetName>
        <rd:TableName>Transaksi</rd:TableName>
      </rd:DataSetInfo>
    </DataSet>
  </DataSets>
  <ReportParameters>
    <ReportParameter Name="NamaToko"><DataType>String</DataType><Nullable>true</Nullable><AllowBlank>true</AllowBlank><Prompt>NamaToko</Prompt></ReportParameter>
    <ReportParameter Name="Periode"><DataType>String</DataType><Nullable>true</Nullable><AllowBlank>true</AllowBlank><Prompt>Periode</Prompt></ReportParameter>
    <ReportParameter Name="JumlahTrx"><DataType>String</DataType><Nullable>true</Nullable><AllowBlank>true</AllowBlank><Prompt>JumlahTrx</Prompt></ReportParameter>
    <ReportParameter Name="TotalPenjualan"><DataType>String</DataType><Nullable>true</Nullable><AllowBlank>true</AllowBlank><Prompt>TotalPenjualan</Prompt></ReportParameter>
  </ReportParameters>
  <Body>
    <ReportItems>
      <Textbox Name="txtToko"><Top>0in</Top><Left>0in</Left><Height>0.35in</Height><Width>10.2in</Width><Style><FontSize>16pt</FontSize><FontWeight>Bold</FontWeight><TextAlign>Center</TextAlign></Style><Paragraphs><Paragraph><TextRuns><TextRun><Value>=Parameters!NamaToko.Value</Value></TextRun></TextRuns></Paragraph></Paragraphs></Textbox>
      <Textbox Name="txtJudul"><Top>0.35in</Top><Left>0in</Left><Height>0.25in</Height><Width>10.2in</Width><Style><FontSize>11pt</FontSize><TextAlign>Center</TextAlign></Style><Paragraphs><Paragraph><TextRuns><TextRun><Value>Laporan Penjualan</Value></TextRun></TextRuns></Paragraph></Paragraphs></Textbox>
      <Textbox Name="txtPeriode"><Top>0.65in</Top><Left>0in</Left><Height>0.22in</Height><Width>10.2in</Width><Style><FontSize>9pt</FontSize></Style><Paragraphs><Paragraph><TextRuns><TextRun><Value>="Periode: " &amp; Parameters!Periode.Value</Value></TextRun></TextRuns></Paragraph></Paragraphs></Textbox>
      <Textbox Name="txtKpi"><Top>0.9in</Top><Left>0in</Left><Height>0.22in</Height><Width>10.2in</Width><Style><FontSize>9pt</FontSize></Style><Paragraphs><Paragraph><TextRuns><TextRun><Value>="Transaksi: " &amp; Parameters!JumlahTrx.Value &amp; "    Grand Total: " &amp; Parameters!TotalPenjualan.Value</Value></TextRun></TextRuns></Paragraph></Paragraphs></Textbox>
      <Tablix Name="tblTransaksi">
        <TablixBody>
          <TablixColumns>
            <TablixColumn><Width>0.45in</Width></TablixColumn>
            <TablixColumn><Width>1.6in</Width></TablixColumn>
            <TablixColumn><Width>1.25in</Width></TablixColumn>
            <TablixColumn><Width>1.25in</Width></TablixColumn>
            <TablixColumn><Width>1.5in</Width></TablixColumn>
            <TablixColumn><Width>0.65in</Width></TablixColumn>
            <TablixColumn><Width>1.05in</Width></TablixColumn>
            <TablixColumn><Width>1.25in</Width></TablixColumn>
          </TablixColumns>
          <TablixRows>
            <TablixRow>
              <Height>0.24in</Height>
              <TablixCells>
                <TablixCell><CellContents><Textbox Name="h1"><Style><FontWeight>Bold</FontWeight><BackgroundColor>LightGrey</BackgroundColor><Border><Style>Solid</Style></Border></Style><Paragraphs><Paragraph><TextRuns><TextRun><Value>No</Value></TextRun></TextRuns></Paragraph></Paragraphs></Textbox></CellContents></TablixCell>
                <TablixCell><CellContents><Textbox Name="h2"><Style><FontWeight>Bold</FontWeight><BackgroundColor>LightGrey</BackgroundColor><Border><Style>Solid</Style></Border></Style><Paragraphs><Paragraph><TextRuns><TextRun><Value>ID Transaksi</Value></TextRun></TextRuns></Paragraph></Paragraphs></Textbox></CellContents></TablixCell>
                <TablixCell><CellContents><Textbox Name="h3"><Style><FontWeight>Bold</FontWeight><BackgroundColor>LightGrey</BackgroundColor><Border><Style>Solid</Style></Border></Style><Paragraphs><Paragraph><TextRuns><TextRun><Value>Tanggal</Value></TextRun></TextRuns></Paragraph></Paragraphs></Textbox></CellContents></TablixCell>
                <TablixCell><CellContents><Textbox Name="h4"><Style><FontWeight>Bold</FontWeight><BackgroundColor>LightGrey</BackgroundColor><Border><Style>Solid</Style></Border></Style><Paragraphs><Paragraph><TextRuns><TextRun><Value>Kasir</Value></TextRun></TextRuns></Paragraph></Paragraphs></Textbox></CellContents></TablixCell>
                <TablixCell><CellContents><Textbox Name="h5"><Style><FontWeight>Bold</FontWeight><BackgroundColor>LightGrey</BackgroundColor><Border><Style>Solid</Style></Border></Style><Paragraphs><Paragraph><TextRuns><TextRun><Value>Pelanggan</Value></TextRun></TextRuns></Paragraph></Paragraphs></Textbox></CellContents></TablixCell>
                <TablixCell><CellContents><Textbox Name="h6"><Style><FontWeight>Bold</FontWeight><BackgroundColor>LightGrey</BackgroundColor><Border><Style>Solid</Style></Border></Style><Paragraphs><Paragraph><TextRuns><TextRun><Value>Meja</Value></TextRun></TextRuns></Paragraph></Paragraphs></Textbox></CellContents></TablixCell>
                <TablixCell><CellContents><Textbox Name="h7"><Style><FontWeight>Bold</FontWeight><BackgroundColor>LightGrey</BackgroundColor><Border><Style>Solid</Style></Border></Style><Paragraphs><Paragraph><TextRuns><TextRun><Value>Metode</Value></TextRun></TextRuns></Paragraph></Paragraphs></Textbox></CellContents></TablixCell>
                <TablixCell><CellContents><Textbox Name="h8"><Style><FontWeight>Bold</FontWeight><BackgroundColor>LightGrey</BackgroundColor><Border><Style>Solid</Style></Border><TextAlign>Right</TextAlign></Style><Paragraphs><Paragraph><TextRuns><TextRun><Value>Total</Value></TextRun></TextRuns></Paragraph></Paragraphs></Textbox></CellContents></TablixCell>
              </TablixCells>
            </TablixRow>
            <TablixRow>
              <Height>0.22in</Height>
              <TablixCells>
                <TablixCell><CellContents><Textbox Name="d1"><Style><Border><Style>Solid</Style></Border></Style><CanGrow>true</CanGrow><Paragraphs><Paragraph><TextRuns><TextRun><Value>=RowNumber(Nothing)</Value></TextRun></TextRuns></Paragraph></Paragraphs></Textbox></CellContents></TablixCell>
                <TablixCell><CellContents><Textbox Name="d2"><Style><Border><Style>Solid</Style></Border></Style><CanGrow>true</CanGrow><Paragraphs><Paragraph><TextRuns><TextRun><Value>=Fields!id_transaksi.Value</Value></TextRun></TextRuns></Paragraph></Paragraphs></Textbox></CellContents></TablixCell>
                <TablixCell><CellContents><Textbox Name="d3"><Style><Border><Style>Solid</Style></Border></Style><CanGrow>true</CanGrow><Paragraphs><Paragraph><TextRuns><TextRun><Value>=Fields!tanggal.Value</Value></TextRun></TextRuns></Paragraph></Paragraphs></Textbox></CellContents></TablixCell>
                <TablixCell><CellContents><Textbox Name="d4"><Style><Border><Style>Solid</Style></Border></Style><CanGrow>true</CanGrow><Paragraphs><Paragraph><TextRuns><TextRun><Value>=Fields!kasir.Value</Value></TextRun></TextRuns></Paragraph></Paragraphs></Textbox></CellContents></TablixCell>
                <TablixCell><CellContents><Textbox Name="d5"><Style><Border><Style>Solid</Style></Border></Style><CanGrow>true</CanGrow><Paragraphs><Paragraph><TextRuns><TextRun><Value>=Fields!pelanggan.Value</Value></TextRun></TextRuns></Paragraph></Paragraphs></Textbox></CellContents></TablixCell>
                <TablixCell><CellContents><Textbox Name="d6"><Style><Border><Style>Solid</Style></Border></Style><CanGrow>true</CanGrow><Paragraphs><Paragraph><TextRuns><TextRun><Value>=Fields!meja.Value</Value></TextRun></TextRuns></Paragraph></Paragraphs></Textbox></CellContents></TablixCell>
                <TablixCell><CellContents><Textbox Name="d7"><Style><Border><Style>Solid</Style></Border></Style><CanGrow>true</CanGrow><Paragraphs><Paragraph><TextRuns><TextRun><Value>=Fields!metode.Value</Value></TextRun></TextRuns></Paragraph></Paragraphs></Textbox></CellContents></TablixCell>
                <TablixCell><CellContents><Textbox Name="d8"><Style><Border><Style>Solid</Style></Border><Format>Rp #,##0</Format><TextAlign>Right</TextAlign></Style><CanGrow>true</CanGrow><Paragraphs><Paragraph><TextRuns><TextRun><Value>=Fields!total.Value</Value></TextRun></TextRuns></Paragraph></Paragraphs></Textbox></CellContents></TablixCell>
              </TablixCells>
            </TablixRow>
          </TablixRows>
        </TablixBody>
        <TablixColumnHierarchy><TablixMembers>
          <TablixMember /><TablixMember /><TablixMember /><TablixMember />
          <TablixMember /><TablixMember /><TablixMember /><TablixMember />
        </TablixMembers></TablixColumnHierarchy>
        <TablixRowHierarchy><TablixMembers>
          <TablixMember />
          <TablixMember><Group Name="Details" /></TablixMember>
        </TablixMembers></TablixRowHierarchy>
        <DataSetName>Transaksi</DataSetName>
        <Top>1.2in</Top><Left>0in</Left><Height>0.46in</Height><Width>9in</Width>
      </Tablix>
    </ReportItems>
    <Height>6in</Height>
  </Body>
  <Width>10.2in</Width>
  <Page>
    <PageHeight>8.27in</PageHeight>
    <PageWidth>11.69in</PageWidth>
    <LeftMargin>0.4in</LeftMargin>
    <RightMargin>0.4in</RightMargin>
    <TopMargin>0.4in</TopMargin>
    <BottomMargin>0.4in</BottomMargin>
  </Page>
</Report>
```

## Appendix C — `FormLaporan.vb` (isi persis)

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

        IsiComboFilter()
        AturTanggalDefault()
        MuatLaporan()
    End Sub

    ' ---------- Filter default: awal bulan s/d hari ini ----------
    Private Sub AturTanggalDefault()
        dtpMulai.Value = New Date(Date.Today.Year, Date.Today.Month, 1)
        dtpSelesai.Value = Date.Today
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

    ' ---------- Susun daftar parameter dari filter yang aktif ----------
    Private Function SusunFilter(hariAwal As Date, hariAkhir As Date) As MySqlParameter()
        Dim prm As New List(Of MySqlParameter) From {
            P("@awal", hariAwal),
            P("@akhir", hariAkhir.AddDays(1))
        }
        If cbJenisPesanan.SelectedIndex > 0 Then
            prm.Add(P("@jenis", cbJenisPesanan.SelectedItem.ToString()))
        End If
        If cbMetodeBayar.SelectedIndex > 0 Then
            prm.Add(P("@metode", cbMetodeBayar.SelectedItem.ToString()))
        End If
        If cbKasir.SelectedValue IsNot Nothing AndAlso Convert.ToInt32(cbKasir.SelectedValue) > 0 Then
            prm.Add(P("@kasir", Convert.ToInt32(cbKasir.SelectedValue)))
        End If
        Return prm.ToArray()
    End Function

    ' ---------- Klausa filter tambahan (bagian WHERE setelah rentang) ----------
    Private Function KlausaFilter() As String
        Dim k As String = ""
        If cbJenisPesanan.SelectedIndex > 0 Then k &= " AND t.jenis_pesanan = @jenis"
        If cbMetodeBayar.SelectedIndex > 0 Then k &= " AND t.metode_bayar = @metode"
        If cbKasir.SelectedValue IsNot Nothing AndAlso Convert.ToInt32(cbKasir.SelectedValue) > 0 Then
            k &= " AND t.id_kasir = @kasir"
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
        Dim klausa As String = KlausaFilter()

        Try
            Dim prm = SusunFilter(awal, akhir)

            ' Ringkasan: jumlah + total
            Dim dtRingkasan = AmbilData(
                "SELECT COUNT(*) AS jml, COALESCE(SUM(t.grand_total),0) AS total " &
                "FROM transaksi t WHERE t.tanggal >= @awal AND t.tanggal < @akhir" & klausa, prm)
            Dim jml As Integer = Convert.ToInt32(dtRingkasan.Rows(0)("jml"))
            Dim total As Decimal = Convert.ToDecimal(dtRingkasan.Rows(0)("total"))

            ' Ringkasan: menu terjual
            Dim dtMenu = AmbilData(
                "SELECT COALESCE(SUM(d.jumlah),0) AS menu FROM detail_transaksi d " &
                "JOIN transaksi t ON d.id_transaksi = t.id_transaksi " &
                "WHERE t.tanggal >= @awal AND t.tanggal < @akhir" & klausa, prm)
            Dim menuTerjual As Integer = Convert.ToInt32(dtMenu.Rows(0)("menu"))

            ' Daftar transaksi
            Dim dtTrx = AmbilData(
                "SELECT t.id_transaksi, t.tanggal, p.nama_lengkap AS kasir, " &
                "t.nama_pelanggan, t.nomor_meja, t.metode_bayar, t.grand_total " &
                "FROM transaksi t LEFT JOIN pengguna p ON t.id_kasir = p.id_pengguna " &
                "WHERE t.tanggal >= @awal AND t.tanggal < @akhir" & klausa & " ORDER BY t.tanggal", prm)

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

            ' Suapkan ke ReportViewer
            Dim dtLaporan As New DataTable("Transaksi")
            dtLaporan.Columns.Add("no", GetType(Integer))
            dtLaporan.Columns.Add("id_transaksi", GetType(String))
            dtLaporan.Columns.Add("tanggal", GetType(String))
            dtLaporan.Columns.Add("kasir", GetType(String))
            dtLaporan.Columns.Add("pelanggan", GetType(String))
            dtLaporan.Columns.Add("meja", GetType(String))
            dtLaporan.Columns.Add("metode", GetType(String))
            dtLaporan.Columns.Add("total", GetType(Decimal))

            Dim n As Integer = 0
            For Each r As DataRow In dtTrx.Rows
                n += 1
                dtLaporan.Rows.Add(
                    n,
                    r("id_transaksi").ToString(),
                    Convert.ToDateTime(r("tanggal")).ToString("dd/MM/yyyy HH:mm"),
                    If(IsDBNull(r("kasir")), "-", r("kasir").ToString()),
                    r("nama_pelanggan").ToString(),
                    If(IsDBNull(r("nomor_meja")) OrElse r("nomor_meja").ToString() = "", "-", r("nomor_meja").ToString()),
                    r("metode_bayar").ToString(),
                    Convert.ToDecimal(r("grand_total")))
            Next

            Dim lr = ReportViewer1.LocalReport
            lr.DataSources.Clear()
            Using s = GetType(FormLaporan).Assembly.GetManifestResourceStream("Eyala_V2.LaporanHarian.rdlc")
                lr.LoadReportDefinition(s)
            End Using
            lr.DataSources.Add(New Microsoft.Reporting.WinForms.ReportDataSource("Transaksi", dtLaporan))
            lr.SetParameters(New Microsoft.Reporting.WinForms.ReportParameter() {
                New Microsoft.Reporting.WinForms.ReportParameter("NamaToko", Pengaturan.NAMA_TOKO),
                New Microsoft.Reporting.WinForms.ReportParameter("Periode", Label13.Text),
                New Microsoft.Reporting.WinForms.ReportParameter("JumlahTrx", jml.ToString()),
                New Microsoft.Reporting.WinForms.ReportParameter("TotalPenjualan", "Rp " & FormatRupiah(total))
            })
            ReportViewer1.RefreshReport()
        Catch ex As Exception
            MessageBox.Show("Gagal memuat laporan: " & ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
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

End Class
```

Catatan: `Imports System.Globalization` ikut ditambahkan di baris `Imports` bila
`CultureInfo` belum tersedia (Koneksi.vb memakainya dengan nama penuh; di sini
pakai `System.Globalization.CultureInfo` bila ingin tanpa import).
