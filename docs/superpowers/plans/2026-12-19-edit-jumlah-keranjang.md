# Edit Jumlah Keranjang + NumericUpDown Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Klik baris grid transaksi mengisi baris input (bisa edit Jumlah), dan kolom Jumlah memakai `NumericUpDown`.

**Architecture:** `TextBox7` (Name tetap) diganti tipe `NumericUpDown` di Designer. Field `_barisEdit` menandai baris yang sedang diedit; `DataGridView1_CellClick` memanggil `MulaiEditBaris(row)`. Saat `_barisEdit` aktif, `Button5_Click` men-set qty/sub baris itu (bukan menambah). Stok per baris disimpan di `row.Tag`.

**Tech Stack:** VB.NET WinForms (.NET Framework 4.8), MySQL, MSBuild, PowerShell reflection harness.

**Spec:** `docs/superpowers/specs/2026-12-19-edit-jumlah-keranjang-design.md`

## Global Constraints
- Query berparameter; akses DB `Try...Catch` + `MessageBox`.
- Setiap method berkomentar (Bahasa Indonesia).
- Jangan ubah `*.Designer.vb` di luar perlu; jaga `Name=` kontrol.
- `MAX_QTY = 1000`; `FormatRupiah` tanpa `Rp`.
- Build: `& "C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe" "Eyala_V2.vbproj" /t:Rebuild /p:Configuration=Debug /v:minimal /nologo` → exit 0.
- Harness: `powershell -NoProfile -STA -ExecutionPolicy Bypass -File "$env:TEMP\<nama>.ps1"`. Reflection load `bin\Debug\MySql.Data.dll` + `bin\Debug\Eyala_V2.exe`; field VB `WithEvents` = `Fld` cek `n` lalu `_n`.
- Commit di `main`; push hanya bila diminta.

## Review Focus
- Klik baris → edit Jumlah → "+" men-set qty (bukan qty lama + baru); baris tidak bertambah/dobel.
- Edit qty melebihi stok → ditolak (popup), qty lama tetap. (Diuji lewat cek batas `_stokMenu` bila memungkinkan tanpa popup; minimal pastikan Tag stok dipakai.)
- Pilih menu baru via "..." saat mode edit → kembali mode tambah biasa.
- Hapus baris yang sedang diedit → mode edit & input bersih.
- NumericUpDown: min 1, maks 1000, default 1.

---

### Task 1: Ganti Jumlah ke NumericUpDown

**Files:**
- Modify: `FormTransaksi.Designer.vb` (blok `TextBox7`, deklarasi `Friend WithEvents`)
- Modify: `FormTransaksi.vb` (`BersihBarisInput`, `Button4_Click`, `TextBox7_KeyPress`/`TextChanged`, `Button5_Click`)
- Test: `%TEMP%\eyala_qty_default_test.ps1` (update ke `.Value`), `%TEMP%\eyala_keranjang_test.ps1` (update `.Value`)

**Interfaces:**
- Produces: `TextBox7 As NumericUpDown` (Minimum=1, Maximum=1000, Value=1).

- [ ] **Step 1: Update test** `eyala_qty_default_test.ps1`: cek `$t7 -is [System.Windows.Forms.NumericUpDown]`, `$t7.Minimum -eq 1`, `$t7.Maximum -eq 1000`; pakai `$t7.Value` untuk sub total.
- [ ] **Step 2: Run** → RED (masih TextBox).
- [ ] **Step 3: Implement** Designer ganti `Me.TextBox7 = New System.Windows.Forms.NumericUpDown()`, blok properti (Minimum/Maximum/Value/TextAlign, hapus `.Text`), `Friend WithEvents TextBox7 As NumericUpDown`. `.vb`: `.Value = 1`, hapus `TextBox7_KeyPress`, ganti `TextBox7_ValueChanged` (`TextBox9 = FormatRupiah(TextBox7.Value * ParseAngka(TextBox8.Text))`), `Button5_Click` pakai `CInt(TextBox7.Value)`.
- [ ] **Step 4: Build + test** → hijau.
- [ ] **Step 5: Commit** — `feat: jumlah menu pakai NumericUpDown`.

---

### Task 2: Klik baris grid → edit jumlah

**Files:**
- Modify: `FormTransaksi.vb` (`_barisEdit`, `DataGridView1_CellClick`, `MulaiEditBaris`, `Button5_Click`, `Button4_Click`, `btnHapusKeranjang_Click`, `ResetForm`, `row.Tag` di add/merge)
- Test: `%TEMP%\eyala_edit_row_test.ps1`

**Interfaces:**
- Consumes: `TextBox7 As NumericUpDown` (Task 1).
- Produces: `Private Sub MulaiEditBaris(row As DataGridViewRow)`; `_barisEdit As DataGridViewRow`.

- [ ] **Step 1: Tulis test** `eyala_edit_row_test.ps1`: instans form, grid `AllowUserToAddRows=$false`; tambah 1 baris via `Button5_Click` (`TextBox7.Value=3`, stok 50); panggil `MulaiEditBaris(grid.Rows[0])`; cek TextBox4/5/6/8/7/9 terisi; ubah `TextBox7.Value=5`, `Button5_Click`; cek qty=5 (bukan 8), sub=5×harga, `Rows.Count=1`, `TextBox4.Text=''`, `TextBox7.Value=1`, `_barisEdit=$null`.
- [ ] **Step 2: Run** → RED (`MulaiEditBaris` tidak ada).
- [ ] **Step 3: Implement** `_barisEdit`, `MulaiEditBaris`, handler `DataGridView1_CellClick`, cabang edit di `Button5_Click` (validasi stok qty ≤ `_stokMenu`), set `row.Tag` saat add/merge, reset `_barisEdit` di `Button4_Click`/`btnHapusKeranjang_Click`/`ResetForm`.
- [ ] **Step 4: Build + test** → hijau; jalankan regresi `eyala_keranjang_test`, `eyala_qty_default_test`.
- [ ] **Step 5: Commit** — `feat: klik baris keranjang untuk edit jumlah`.
