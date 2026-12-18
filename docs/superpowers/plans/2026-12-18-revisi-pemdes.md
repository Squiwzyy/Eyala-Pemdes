# Revisi PEMDES Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Filter nomor meja yang terpakai hari ini + tombol Reset Meja, hapus tombol qty di bawah grid, dan tambah rekap menu (tab + Report Viewer).

**Architecture:** Penanda meja terpakai disimpan di tabel `meja_terpakai(nomor_meja,tanggal)`, diisi saat simpan DINE IN, dihapus saat Reset Meja. Combo meja dibangun ulang tiap kali form siap. Tombol qty bawah grid dihapus total. Rekap menu = query `GROUP BY` menu yang mengisi tab baru `dgvRekap` dan dataset kedua pada RDLC.

**Tech Stack:** VB.NET WinForms (.NET Framework 4.8), MySQL (MySql.Data), RDLC (ReportViewer), MSBuild, PowerShell harness.

**Spec:** `docs/superpowers/specs/2026-12-18-revisi-pemdes-design.md`

## Global Constraints
- Query berparameter; akses DB dibungkus `Try...Catch` + `MessageBox`.
- Setiap method diberi komentar (Bahasa Indonesia).
- Jangan ubah `*.Designer.vb` di luar keperluan; jaga `Name=` kontrol.
- Filter tanggal setengah terbuka (`>= @awal AND < @akhir`, `@akhir = +1 hari`).
- Jangan `source eyala.sql` ke DB live; live hanya `ALTER`/seed aman. `eyala_test` dibuat ulang dari salinan nama DB ditukar.
- DB live `eyala` (data nyata) tidak boleh di-drop. MySQL XAMPP, root tanpa password, port 3306.
- Build: `& "C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe" "Eyala_V2.vbproj" /t:Rebuild /p:Configuration=Debug /v:minimal /nologo` → exit 0. Tutup app Eyala dulu bila exe terkunci.
- Harness: `powershell -NoProfile -STA -ExecutionPolicy Bypass -File "$env:TEMP\<nama>.ps1"`. Reflection load `bin\Debug\MySql.Data.dll` + `bin\Debug\Eyala_V2.exe`.
- Commit di `main`; commit + push bila diminta user. `GIT_TERMINAL_PROMPT='0'`.

## Review Focus
- Simpan DINE IN saat meja sudah dipakai barusan (dua kasir) → jangan dobel; `INSERT IGNORE`.
- Reset Meja untuk nomor yang bukan terpakai → tak error, tak menghapus apa pun.
- Take Away tidak menandai meja.
- Rekap dengan 0 transaksi → grid kosong, bukan error; `SUM` NULL di-COALESCE.
- Report Viewer dengan rekap kosong → tetap render (dataset kosong).

---

### Task 1: Default qty = 1 (selesaikan yang sudah dikerjakan)

**Files:**
- Modify: `FormTransaksi.vb` (`BersihBarisInput` ~376, `Button4_Click` ~390) — SUDAH diedit.
- Test: `%TEMP%\eyala_qty_default_test.ps1` (buat)

**Interfaces:**
- Produces: `TextBox7` default `"1"` setelah reset & setelah pilih menu.

- [ ] **Step 1: Tulis test** — instans `FormTransaksi`, set `AllowUserToAddRows=$false`; invokasi `BersihBarisInput`; cek `TextBox7.Text="1"`; set `TextBox8.Text="1000"`, `TextBox7.Text="1"`; cek `TextBox9.Text="1.000"`.
- [ ] **Step 2: Jalankan** → RED bila belum.
- [ ] **Step 3: Implement** (sudah) — pastikan kedua tempat pakai `"1"` + sub total.
- [ ] **Step 4: Build + test** → hijau.
- [ ] **Step 5: Commit** — `feat: default jumlah menu 1`.

---

### Task 2: Tabel `meja_terpakai` (skema + live)

**Files:**
- Modify: `eyala.sql` (tambah `CREATE TABLE meja_terpakai`).
- Test: `%TEMP%\eyala_meja_db_test.ps1`

**Interfaces:**
- Produces: tabel `meja_terpakai(nomor_meja VARCHAR(10) PK part, tanggal DATE PK part)`.

- [ ] **Step 1: Test** — cek `information_schema.columns` di `eyala` and `eyala_test` punya tabel `meja_terpakai` kolom `nomor_meja`,`tanggal`.
- [ ] **Step 2: Jalankan** → RED.
- [ ] **Step 3: Implement** — tambah di `eyala.sql` setelah `detail_transaksi`:
  ```sql
  CREATE TABLE meja_terpakai (
      nomor_meja VARCHAR(10) NOT NULL,
      tanggal    DATE        NOT NULL,
      PRIMARY KEY (nomor_meja, tanggal)
  ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;
  ```
- [ ] **Step 4: Apply** — `CREATE TABLE IF NOT EXISTS meja_terpakai ...` di DB live `eyala`; rebuild `eyala_test` dari salinan `eyala.sql`.
- [ ] **Step 5: Test** → hijau.
- [ ] **Step 6: Commit** — `feat: tabel penanda meja terpakai`.

---

### Task 3: Filter meja + Reset Meja + tandai saat simpan

**Files:**
- Modify: `FormTransaksi.vb`
- Modify: `FormTransaksi.Designer.vb` (tambah `btnResetMeja` dekat `cbNoMeja`)
- Test: `%TEMP%\eyala_meja_test.ps1`

**Interfaces:**
- Produces:
  - `Private Sub MuatNomorMeja()` — isi `cbNoMeja` = 1..20 minus `meja_terpakai` hari ini.
  - `Private Function MejaTerpakaiHariIni() As DataTable` — daftar nomor terpakai hari ini.
  - `Private Sub BebaskanMeja(nomor As String)` — `DELETE ... WHERE nomor_meja=@n AND tanggal=CURDATE()` lalu `MuatNomorMeja()`.
  - `btnResetMeja_Click` — dialog ListBox meja terpakai + tombol Bebaskan/Tutup.

- [ ] **Step 1: Test** — (a) bersihkan `meja_terpakai` hari ini; instans form; `MuatNomorMeja`; cek `cbNoMeja.Items.Count=20`. (b) insert `meja_terpakai('5',CURDATE())`; `MuatNomorMeja`; cek 19 item dan tanpa `"5"`. (c) `BebaskanMeja("5")`; cek 20 item & `"5"` ada.
- [ ] **Step 2: Jalankan** → RED.
- [ ] **Step 3: Implement**:
  - Designer: tambah `btnResetMeja` (Text "Reset Meja"), `Friend WithEvents`, `Controls.Add` (di `GroupBox1` dekat `cbNoMeja`), posisi di `AturKotakAtas` di kanan `cbNoMeja` (atau di bawah bila sempit).
  - `MuatNomorMeja`: `SELECT nomor_meja FROM meja_terpakai WHERE tanggal=CURDATE()` → set; `cbNoMeja.Items.Clear()`; tambah `"1".."20"` yang tak ada di set.
  - Panggil `MuatNomorMeja()` di `FormTransaksi_Load` dan akhir `ResetForm`.
  - `Button2_Click`: setelah insert header, bila `jenis="DINE IN"`:
    ```vb
    Using cmd As New MySqlCommand("INSERT IGNORE INTO meja_terpakai (nomor_meja, tanggal) VALUES (@n, CURDATE())", conn, tr)
        cmd.Parameters.AddWithValue("@n", meja) : cmd.ExecuteNonQuery()
    End Using
    ```
  - `btnResetMeja_Click`: bangun dialog di kode (`Form`, `ListBox`, tombol) berisi `MejaTerpakaiHariIni()`; Bebaskan → `BebaskanMeja(pilihan)`.
- [ ] **Step 4: Build + test** → hijau.
- [ ] **Step 5: Commit** — `feat: sembunyikan meja terpakai + tombol reset meja`.

---

### Task 4: Hapus tombol qty bawah grid

**Files:**
- Modify: `FormTransaksi.Designer.vb` (hapus `btnTambahKeranjang`, `btnKurangKeranjang`)
- Modify: `FormTransaksi.vb`
- Test: `%TEMP%\eyala_hapus_btn_test.ps1`

**Interfaces:**
- Consumes: tidak ada.
- Produces: `FormTransaksi` tanpa field `btnTambahKeranjang`/`btnKurangKeranjang`.

- [ ] **Step 1: Test** — reflection: field `btnTambahKeranjang` & `btnKurangKeranjang` = `$null`; method `AturTombolKeranjang`,`btnTambahKeranjang_Click`,`btnKurangKeranjang_Click`,`SetQty`,`BarisKeranjang` = `$null`; `Button5_Click` & `btnHapusKeranjang_Click` masih ada.
- [ ] **Step 2: Jalankan** → RED.
- [ ] **Step 3: Implement** — hapus kontrol dari Designer (New, blok, Controls.Add, Friend WithEvents); hapus di .vb: `AturTombolKeranjang` + call di `AturTataLetak`, reservasi `tinggiTombolKeranjang` di `AturGrid`, handler2 + `SetQty` + `BarisKeranjang`, dan baris `row.Tag = _stokMenu`.
- [ ] **Step 4: Build + test** → hijau + regresi `eyala_keranjang_test` disesuaikan (hapus bagian tombol bawah).
- [ ] **Step 5: Commit** — `feat: hapus tombol qty bawah grid`.

---

### Task 5: Laporan — tab Rekap Menu + query

**Files:**
- Modify: `FormLaporan.Designer.vb` (tab `tabRekap` + `dgvRekap`)
- Modify: `FormLaporan.vb`
- Test: `%TEMP%\eyala_rekap_test.ps1`

**Interfaces:**
- Produces:
  - `Private Function AmbilRekapMenu(klausa As String, prmA() As MySqlParameter) As DataTable` — query rekap.
  - `Private Sub IsiRekap(dt As DataTable)` — isi `dgvRekap`.
- Query:
  ```sql
  SELECT m.nama_menu, COALESCE(SUM(d.jumlah),0) AS qty, COALESCE(SUM(d.sub_total),0) AS total
  FROM detail_transaksi d
  JOIN transaksi t ON d.id_transaksi = t.id_transaksi
  JOIN menu m ON d.id_menu = m.id_menu
  WHERE t.tanggal >= @awal AND t.tanggal < @akhir <klausa>
  GROUP BY d.id_menu, m.nama_menu
  ORDER BY qty DESC, m.nama_menu
  ```

- [ ] **Step 1: Test** — reflection: `FormLaporan` punya tab `tabRekap` (Text "Rekap Menu") + `dgvRekap` dengan 3 kolom; instans, panggil query rekap utk rentang luas → DataTable punya kolom `nama_menu,qty,total`. (DB `eyala_test`: buat 2 transaksi uji berisi menu sama qty 2+2, cek `qty=4` untuk menu itu; bersihkan.)
- [ ] **Step 2: Jalankan** → RED.
- [ ] **Step 3: Implement** — Designer tambah TabPage `tabRekap`, DataGridView `dgvRekap` (kolom Nama Menu/Total Terjual/Total Rp) + tambah ke `tabLaporan.Controls`; `.vb` tambah `AmbilRekapMenu`, `IsiRekap`, panggil di `MuatLaporan` (setelah `IsiGrid`), isi Rp pakai `FormatRupiah`.
- [ ] **Step 4: Build + test** → hijau.
- [ ] **Step 5: Commit** — `feat: rekap menu per tanggal di laporan`.

---

### Task 6: Report Viewer — dataset RekapMenu + tablix kedua

**Files:**
- Modify: `DaftarTransaksi.rdlc` (dataset `RekapMenu` + tablix kedua)
- Modify: `FormLaporan.vb` (`IsiReport` tambah `ReportDataSource("RekapMenu", dtRekap)`)
- Test: `%TEMP%\eyala_rdlc_test.ps1`

**Interfaces:**
- Consumes: `AmbilRekapMenu` (Task 5).
- Produces: RDLC berisi 2 dataset (`DaftarTransaksi`, `RekapMenu`) + 2 tablix.

- [ ] **Step 1: Test** — muat resource `Eyala_V2.DaftarTransaksi.rdlc`; parse XML; cek ada `DataSet Name="RekapMenu"` dengan field `menu,qty,total`; cek ada `Tablix Name="tblRekap"`. (Reflection/assembly manifest.)
- [ ] **Step 2: Jalankan** → RED.
- [ ] **Step 3: Implement** — tambah `<DataSet Name="RekapMenu">` (field menu=String, qty=Decimal/int, total=Decimal); tambah `<Tablix Name="tblRekap">` 3 kolom sebelum `</ReportItems>`, dengan judul "Rekap Menu" dan `PageBreak` sebelum tablix; `IsiReport` bangun `dtRekap` (kolom menu,qty,total) dan `lr.DataSources.Add(New ReportDataSource("RekapMenu", dtRekap))`. Verifikasi `LoadReportDefinition` tidak throw.
- [ ] **Step 4: Build + test** → hijau.
- [ ] **Step 5: Commit** — `feat: rekap menu di Report Viewer`.

---

### Task 7: Verifikasi menyeluruh + docs

**Files:**
- Modify: `docs/QUERY.md` (query meja & rekap), `docs/DEMO.md` (skenario meja + rekap), spec (Status selesai).

- [ ] **Step 1:** Jalankan semua harness (`qty_default`, `meja_db`, `meja`, `hapus_btn`, `rekap`, `rdlc`) + regresi (`keranjang`, `metode`, `transfer`, `qris`, `akses2`, `stok_e2e`) → semua OK.
- [ ] **Step 2:** Update `docs/QUERY.md`, `docs/DEMO.md`; spec `Status: selesai`.
- [ ] **Step 3:** Build final exit 0.
- [ ] **Step 4:** Commit docs.