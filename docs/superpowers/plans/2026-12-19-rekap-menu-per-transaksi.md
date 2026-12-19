# Rekap Menu per Transaksi Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Rekap Menu di tab Laporan dan Report Viewer menampilkan rincian menu dikelompokkan per transaksi (header ID + tanggal + grand total, lalu baris menu).

**Architecture:** `AmbilRekapMenu` mengembalikan rincian per transaksi (satu baris = satu item menu dalam satu transaksi, urut tanggal/ID/detail). `IsiRekap` dan `IsiReport` mengelompokkan berurutan berdasarkan `id_transaksi`: menyisipkan baris header transaksi lalu baris detail menu. RDLC memakai dataset `RekapMenu` flat berisi baris header (`jenis="H"`) dan detail (`jenis="D"`) dengan ekspresi styling.

**Tech Stack:** VB.NET WinForms, MySQL (MySql.Data), Microsoft ReportViewer RDLC, PowerShell reflection harness.

**Spec:** `docs/superpowers/specs/2026-12-19-rekap-menu-per-transaksi-design.md`

## Global Constraints
- Query berparameter; semua akses DB dibungkus `Try...Catch` + `MessageBox`; method dikomentari Bahasa Indonesia.
- Filter setengah terbuka `tanggal >= @awal AND tanggal < @akhir`; rekap wajib memakai `BangunFilter` yang sama dengan daftar transaksi.
- `FormatRupiah()` angka `id-ID` tanpa `Rp`; pemakai menambah literal `"Rp "`.
- Jaga `Name=` kontrol di Designer; jangan ubah Designer di luar perlu.
- Harness PowerShell: `powershell -NoProfile -STA -ExecutionPolicy Bypass -File "$env:TEMP\<name>.ps1"`.
- Build: `& "C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe" "D:\Kuyliah\PEMDES\FP\EAS\Eyala_V2\Eyala_V2.vbproj" /t:Rebuild /p:Configuration=Debug /v:minimal /nologo` harus exit 0.
- Harness yang terpengaruh: `eyala_rekap_test.ps1`, `eyala_rdlc_test.ps1`; regresi 14 harness lain tetap hijau.

## Review Focus
- Transaksi dengan beberapa menu: header muncul sekali, semua detail di bawahnya berurutan.
- Dua transaksi berbeda berisi menu yang sama: tetap dua kelompok terpisah (tidak digabung).
- Rentang tanggal kosong: grid kosong, tidak error, RDLC tetap render.
- `grand_total` NULL/0: header tetap menampilkan `Total Rp 0` tanpa error konversi.
- Tanggal transaksi berformat `dd/MM/yyyy HH:mm` konsisten di grid dan RDLC.

---

### Task 1: Query rekap per transaksi + grid kelompok

**Files:**
- Modify: `FormLaporan.vb` (`AmbilRekapMenu`, `IsiRekap`, tambah `HeaderTransaksiRekap`)
- Modify: `FormLaporan.Designer.vb` (header kolom `dgvRekap` saja)
- Test: `C:\Users\Hp\AppData\Local\Temp\eyala_rekap_test.ps1`

**Interfaces:**
- Consumes: `BangunFilter`, `AmbilData`, `FormatRupiah`, kolom `dgvRekap` (`cNamaMenu`, `cQtyRekap`, `cTotalRekap`).
- Produces:
  - `Private Function AmbilRekapMenu(klausa As String, prmA() As MySqlParameter) As DataTable` dengan kolom `id_transaksi, tanggal, grand_total, nama_menu, qty, total`.
  - `Private Function HeaderTransaksiRekap(r As DataRow) As String` → `"<id> - <dd/MM/yyyy HH:mm> - Total Rp <grand_total>"`.
  - `Private Sub IsiRekap(dt As DataTable)` → baris header (bold, `Color.Gainsboro`) lalu detail `"  " & nama_menu`, qty, `"Rp " & FormatRupiah(sub_total)`.

- [ ] **Step 1: Update harness `eyala_rekap_test.ps1` (RED)**

Ganti cek header kolom jadi `Transaksi / Menu`, `Qty`, `Sub Total Rp`. Ganti cek skema `AmbilRekapMenu` jadi `id_transaksi, tanggal, grand_total, nama_menu, qty, total` (6 kolom). Bagian DB `eyala_test`: 2 transaksi (`TESTRK1`, `TESTRK2`) berisi menu sama qty 2 → hasil query harus **2 baris** masing-masing qty 2 total 20000, dengan `id_transaksi` berbeda dan `grand_total` = 20000. Tambah cek `IsiRekap`: buat DataTable manual (2 transaksi, transaksi pertama 2 menu) lalu panggil `IsiRekap`, cek jumlah baris = 2 header + 3 detail, teks header `TESTRK1 - 03/02/2001 10:00 - Total Rp 40.000`, header bold & `BackColor` Gainsboro, baris detail berisi nama menu/qty/`Rp ...`.

- [ ] **Step 2: Jalankan harness, pastikan GAGAL** (header lama, skema lama, belum grouping).

- [ ] **Step 3: Implementasi**
  - `AmbilRekapMenu`: query `SELECT t.id_transaksi, t.tanggal, t.grand_total, m.nama_menu, COALESCE(d.jumlah,0) AS qty, COALESCE(d.sub_total,0) AS total FROM detail_transaksi d JOIN transaksi t ON d.id_transaksi = t.id_transaksi JOIN menu m ON d.id_menu = m.id_menu WHERE t.tanggal >= @awal AND t.tanggal < @akhir<klausa> ORDER BY t.tanggal, t.id_transaksi, d.id_detail`.
  - `HeaderTransaksiRekap(r)`: `r("id_transaksi") & " - " & Convert.ToDateTime(r("tanggal")).ToString("dd/MM/yyyy HH:mm") & " - Total Rp " & FormatRupiah(Convert.ToDecimal(r("grand_total")))` (pakai `If(IsDBNull(...), 0D, ...)` untuk `grand_total`).
  - `IsiRekap(dt)`: clear grid; jika `dt Is Nothing` return; lacak `idLalu`; saat `id_transaksi` berubah tambah baris `(HeaderTransaksiRekap(r), "", "")` lalu set `DefaultCellStyle.Font = New Font(dgvRekap.Font, FontStyle.Bold)` dan `DefaultCellStyle.BackColor = Color.Gainsboro`; setiap baris tambah `("  " & r("nama_menu"), qty, "Rp " & FormatRupiah(total))`.
  - Designer: `cNamaMenu.HeaderText = "Transaksi / Menu"`, `cQtyRekap.HeaderText = "Qty"`, `cTotalRekap.HeaderText = "Sub Total Rp"`.

- [ ] **Step 4: Build + jalankan `eyala_rekap_test.ps1` → `REKAP OK`.**

- [ ] **Step 5: Commit** `feat: rekap menu dikelompokkan per transaksi (grid)`.

---

### Task 2: RDLC + Report Viewer per transaksi

**Files:**
- Modify: `FormLaporan.vb` (`IsiReport`, pakai `HeaderTransaksiRekap`)
- Modify: `DaftarTransaksi.rdlc` (dataset `RekapMenu`, `tblRekap`)
- Modify: `C:\Users\Hp\AppData\Local\Temp\eyala_rdlc_test.ps1`

**Interfaces:**
- Consumes: `_dtRekap` (kolom Task 1), `HeaderTransaksiRekap`.
- Produces: dataset `RekapMenu` berisi field `jenis` (String `"H"`/`"D"`), `menu` (String: header text untuk H, `"  " & nama_menu` untuk D), `qty` (Decimal), `total` (Decimal).

- [ ] **Step 1: Update `eyala_rdlc_test.ps1` (RED)**

Field `RekapMenu` dicek berisi `jenis, menu, qty, total`. Cek `tblRekap` punya 3 kolom, label header `Transaksi / Menu`, `Qty`, `Sub Total Rp`, dan sel data memakai `Fields!jenis.Value` (mis. ekspresi di textbox `rd1`/`rd2`/`rd3`). LoadReportDefinition tetap harus berhasil.

- [ ] **Step 2: Jalankan harness, pastikan GAGAL.**

- [ ] **Step 3: Implementasi**
  - `IsiReport`: bangun `dtRekap` dengan kolom `jenis` String, `menu` String, `qty` Decimal, `total` Decimal. Iterasi `_dtRekap`, lacak `idLalu`; saat transaksi baru tambah `("H", HeaderTransaksiRekap(r), 0D, 0D)`; tiap baris tambah `("D", "  " & r("nama_menu"), Convert.ToDecimal(r("qty")), Convert.ToDecimal(r("total")))`.
  - RDLC dataset `RekapMenu`: tambah field `jenis` String (field lama `menu`, `qty`, `total` dipertahankan).
  - `tblRekap`: label header kolom jadi `Transaksi / Menu`, `Qty`, `Sub Total Rp`. Baris data (`rd1`/`rd2`/`rd3`):
    - `rd1` value `=Fields!menu.Value`
    - `rd2` value `=IIF(Fields!jenis.Value = "D", CStr(Fields!qty.Value), "")`
    - `rd3` value `=IIF(Fields!jenis.Value = "D", "Rp " &amp; Format(Fields!total.Value, "#,##0"), "")`
    - tiap sel `rd1`/`rd2`/`rd3`: `FontWeight` → `=IIF(Fields!jenis.Value = "H", "Bold", "Normal")`; `BackgroundColor` → `=IIF(Fields!jenis.Value = "H", "Gainsboro", "White")`.

- [ ] **Step 4: Build + jalankan `eyala_rdlc_test.ps1` → `RDLC OK` + `eyala_rekap_test.ps1` → `REKAP OK`.**

- [ ] **Step 5: Commit** `feat: rekap menu per transaksi di Report Viewer`.

---

### Task 3: Docs + regresi penuh

**Files:**
- Modify: `docs/DEMO.md`, `docs/QUERY.md`

- [ ] **Step 1: Update docs**
  - `DEMO.md`: deskripsi tab Rekap Menu jadi kelompok per transaksi (header ID + tanggal + total, rincian menu di bawah) dan Report Viewer sama.
  - `QUERY.md`: deskripsi `AmbilRekapMenu` jadi rincian per transaksi (bukan `GROUP BY` per menu).
- [ ] **Step 2: Jalankan semua 14 harness regresi + 2 harness rekap/rdlc → semua exit 0, build exit 0.**
- [ ] **Step 3: Commit** `docs: rekap menu per transaksi`.
