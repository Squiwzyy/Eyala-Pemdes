# Fitur Stok Menu — Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Menu punya stok; menu habis tak bisa diinput; jumlah melebihi stok ditolak dengan popup sisa stok; stok tidak boleh minus/oversell walau dua kasir bersamaan.

**Architecture:** Kolom `stok` di tabel `menu` + `CHECK (stok >= 0)`. Stok dikurangi **atomik di DB saat Simpan** lewat `UPDATE menu SET stok = stok - @qty WHERE id_menu = @id AND stok >= @qty` di dalam transaksi yang sama; 0 baris kena = rollback. `FormCariMenu` menandai menu habis; `FormTransaksi` cek di tombol `+` (UX) dan menegakkan di Simpan (jaminan).

**Tech Stack:** VB.NET WinForms, .NET Framework 4.8, MSBuild, MariaDB/MySQL (XAMPP), verifikasi harness PowerShell (reflection ke assembly + koneksi MySql.Data).

**Spec:** `docs/superpowers/specs/2026-12-16-fitur-stok-menu-design.md`

## Global Constraints

- Kolom baru: `stok INT NOT NULL DEFAULT 0` + `CONSTRAINT ck_menu_stok CHECK (stok >= 0)` di tabel `menu`.
- Seed `eyala.sql`: semua 118 menu `stok = 100`.
- Batas qty per baris tetap `MAX_QTY = 1000` (jangan diubah).
- DB live `eyala` juga di-`ALTER`/`UPDATE` (user minta); hati-hati: data ada, jangan DROP.
- Pesan tetap Bahasa Indonesia. Semua akses DB `Try...Catch` + `MessageBox`.
- Query berparameter (`P("@n", v)` / `AddWithValue`), filter tanggal tak berubah.
- Nomor `TextBox`/`Label`/`ColumnHeader` baru: FormMenu pakai `TextBox5` + `Label6` + `ColumnHeader6` (Stok) — cek Designer terkini dulu (user kadang edit di VS), jaga nama kontrol.
- Build: `& "C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe" "<proj>" /t:Rebuild /p:Configuration=Debug /p:OutputPath="$env:TEMP\eyala_verify\" /v:minimal /nologo` → exit 0 (warning `BC40004` diizinkan). Build ke `bin\Debug` hanya bila app tertutup.
- Harness: `powershell -NoProfile -STA -ExecutionPolicy Bypass -File "$env:TEMP\<nama>.ps1"`; sukses ditandai `... OK`.

## Review Focus

- `UPDATE ... WHERE stok >= @qty` mengembalikan 0 baris saat stok kurang → Simpan **rollback**, stok tak tersentuh.
- Stok tak pernah negatif meski `UPDATE` besar diminta — `CHECK` + predikat `WHERE` sama-sama menjamin.
- Menu `stok = 0` muncul `(HABIS)` di `FormCariMenu` dan **tak bisa** dipilih (double-click ditolak, form tak tertutup).
- Popup saat qty (termasuk gabungan menu sama) melebihi stok menampilkan **sisa stok** yang benar.
- Non-tunai (QRIS/TRANSFER) juga mengurangi stok; jalur tunai tak berubah.

---

### Task 1: Kolom `stok` di `eyala.sql` + terapkan ke DB live & `eyala_test`

**Files:**
- Modify: `eyala.sql` (tabel `menu`, baris ~29-42; blok `INSERT INTO menu`, baris ~136-267)
- Test: `%TEMP%\eyala_stok_db_test.ps1` (buat baru)

**Interfaces:**
- Produces: tabel `menu` punya kolom `stok`; DB live `eyala` dan salinan `eyala_test` punya kolom + constraint + seed.

- [ ] **Step 1: Tulis harness DB yang gagal**

Buat `%TEMP%\eyala_stok_db_test.ps1` (konek ke `eyala_test`, tiru semantik yang akan dipakai `FormTransaksi`):

```powershell
$ErrorActionPreference='Stop'
Add-Type -Path "D:\Kuyliah\PEMDES\FP\EAS\Eyala_V2\bin\Debug\MySql.Data.dll"
$M=[MySql.Data.MySqlClient.MySqlConnection]
$c=New-Object $M("server=localhost;port=3306;user id=root;password=;database=eyala_test;"); $c.Open()
function S($sql,$p=@{}){ $k=$c.CreateCommand(); $k.CommandText=$sql; foreach($n in $p.Keys){$k.Parameters.AddWithValue($n,$p[$n])|Out-Null}; $k.ExecuteScalar() }
function X($sql,$p=@{}){ $k=$c.CreateCommand(); $k.CommandText=$sql; foreach($n in $p.Keys){$k.Parameters.AddWithValue($n,$p[$n])|Out-Null}; $k.ExecuteNonQuery() }
$g=0; function Cek($kond,$m){ if($kond){"  OK   $m"}else{"  GAGAL $m";$script:g++} }

# 1) kolom stok ada
$ada = [int](S "SELECT COUNT(*) FROM information_schema.columns WHERE table_schema='eyala_test' AND table_name='menu' AND column_name='stok'")
Cek ($ada -eq 1) "kolom menu.stok ada"

# 2) seed semua 118 menu stok 100
$min=[int](S "SELECT COALESCE(MIN(stok),-1) FROM menu"); $cnt=[int](S "SELECT COUNT(*) FROM menu")
Cek ($min -eq 100 -and $cnt -eq 118) "seed 118 menu stok=100 (min=$min, n=$cnt)"

# 3) CHECK menolak minus
$tolak=$false; try { X "UPDATE menu SET stok=-1 WHERE id_menu='M-001'"; $tolak=$true } catch { $tolak=$false }
Cek (-not $tolak) "CHECK (stok>=0) menolak stok=-1"

# 4) anti-oversell: stok 1, dua update -1 berturut
X "UPDATE menu SET stok=1 WHERE id_menu='M-001'"
$r1=X "UPDATE menu SET stok=stok-1 WHERE id_menu='M-001' AND stok>=1"   # 1 baris
$r2=X "UPDATE menu SET stok=stok-1 WHERE id_menu='M-001' AND stok>=1"   # 0 baris
$sisa=[int](S "SELECT stok FROM menu WHERE id_menu='M-001'")
Cek ($r1 -eq 1) "update ke-1 kena 1 baris"
Cek ($r2 -eq 0) "update ke-2 kena 0 baris (stok habis, tak oversell)"
Cek ($sisa -eq 0) "stok akhir = 0 (tak minus)"
X "UPDATE menu SET stok=100 WHERE id_menu='M-001'"   # pulihkan
$c.Close()
if($g){"GAGAL: $g"; exit 1}else{"STOK DB OK"}
```

- [ ] **Step 2: Jalankan, pastikan gagal**

Run: `powershell -NoProfile -ExecutionPolicy Bypass -File "$env:TEMP\eyala_stok_db_test.ps1"`
Expected: GAGAL (kolom `stok` belum ada).

- [ ] **Step 3: Ubah `eyala.sql`**

Di `CREATE TABLE menu` tambah setelah `harga`:
```sql
    stok      INT           NOT NULL DEFAULT 0,
```
lalu setelah `UNIQUE KEY uq_menu_nama (nama_menu),` tambah:
```sql
    CONSTRAINT ck_menu_stok CHECK (stok >= 0),
```
Di blok `INSERT INTO menu (id_menu, nama_menu, id_jenis, satuan, harga) VALUES` ubah daftar kolom jadi `..., harga, stok)` dan tiap baris nilai tambah `, 100` di akhir. Update juga komentar penutup bila perlu.

- [ ] **Step 4: Terapkan ke DB (live `eyala` + ulang `eyala_test`)**

Run (import ulang membuat `eyala` dari nol — user sudah setuju DB diupdate; LIVE `eyala` berisi data, jadi untuk LIVE pakai `ALTER`, bukan DROP):

```powershell
$ErrorActionPreference='Stop'
Add-Type -Path "D:\Kuyliah\PEMDES\FP\EAS\Eyala_V2\bin\Debug\MySql.Data.dll"
function X($db,$sql){ $c=New-Object MySql.Data.MySqlClient.MySqlConnection("server=localhost;port=3306;user id=root;password=;database=$db;"); $c.Open(); $k=$c.CreateCommand(); $k.CommandText=$sql; $k.ExecuteNonQuery()|Out-Null; $c.Close() }
function Kolom($db){ $c=New-Object MySql.Data.MySqlClient.MySqlConnection("server=localhost;port=3306;user id=root;password=;database=$db;"); $c.Open(); $k=$c.CreateCommand(); $k.CommandText="SELECT COUNT(*) FROM information_schema.columns WHERE table_schema='$db' AND table_name='menu' AND column_name='stok'"; $n=[int]$k.ExecuteScalar(); $c.Close(); return $n }
# LIVE eyala: tambah kolom + constraint + isi 100
if((Kolom 'eyala') -eq 0){ X 'eyala' "ALTER TABLE menu ADD COLUMN stok INT NOT NULL DEFAULT 0" }
try { X 'eyala' "ALTER TABLE menu ADD CONSTRAINT ck_menu_stok CHECK (stok >= 0)" } catch { "ck_menu_stok sudah ada / dilewati" }
X 'eyala' "UPDATE menu SET stok=100 WHERE stok=0"
# eyala_test: bangun ulang dari eyala.sql
& "C:\xampp\mysql\bin\mysql.exe" -u root -e "CREATE DATABASE IF NOT EXISTS eyala_test CHARACTER SET utf8mb4; DROP DATABASE eyala_test; CREATE DATABASE eyala_test CHARACTER SET utf8mb4;"
cmd /c "`"C:\xampp\mysql\bin\mysql.exe`" -u root eyala_test < `"D:\Kuyliah\PEMDES\FP\EAS\Eyala_V2\eyala.sql`""
"DB diupdate"
```

- [ ] **Step 5: Jalankan harness, pastikan lulus**

Run: `powershell -NoProfile -ExecutionPolicy Bypass -File "$env:TEMP\eyala_stok_db_test.ps1"`
Expected: `STOK DB OK` (semua `OK`).

- [ ] **Step 6: Commit**

```bash
git add eyala.sql
git commit -m "feat(db): kolom stok menu + CHECK stok>=0 + seed 100"
```

---

### Task 2: Input & tampilan stok di `FormMenu`

**Files:**
- Modify: `FormMenu.Designer.vb` (tambah `TextBox5` Stok, `Label6`, `ColumnHeader6` Stok)
- Modify: `FormMenu.vb` (`MuatGrid`, `ListView1_Click`, `ModeTambah`, `SimpanData`, `AturTataLetak`, KeyPress baru)
- Test: `%TEMP%\eyala_stok_menu_test.ps1`

**Interfaces:**
- Consumes: kolom `menu.stok` (Task 1).
- Produces: menu bisa dibuat/diubah dengan stok; ListView menampilkan stok & menandai `stok <= 5`.

- [ ] **Step 1: Tulis harness yang gagal**

Buat `%TEMP%\eyala_stok_menu_test.ps1` — cek assembly memuat method/anggota baru via reflection TIDAK cukup; uji lewat DB (menu dengan stok tersimpan & terbaca). Verifikasi utama di sini: simpan menu baru berstok, baca kembali.

```powershell
$ErrorActionPreference='Stop'
Add-Type -Path "D:\Kuyliah\PEMDES\FP\EAS\Eyala_V2\bin\Debug\MySql.Data.dll"
$c=New-Object MySql.Data.MySqlClient.MySqlConnection("server=localhost;port=3306;user id=root;password=;database=eyala_test;"); $c.Open()
function S($sql,$p=@{}){ $k=$c.CreateCommand(); $k.CommandText=$sql; foreach($n in $p.Keys){$k.Parameters.AddWithValue($n,$p[$n])|Out-Null}; $k.ExecuteScalar() }
function X($sql,$p=@{}){ $k=$c.CreateCommand(); $k.CommandText=$sql; foreach($n in $p.Keys){$k.Parameters.AddWithValue($n,$p[$n])|Out-Null}; $k.ExecuteNonQuery() }
$g=0; function Cek($kond,$m){ if($kond){"  OK   $m"}else{"  GAGAL $m";$script:g++} }
# tiru SimpanData INSERT dgn stok
X "INSERT INTO menu (id_menu,nama_menu,id_jenis,satuan,harga,stok) VALUES (@id,@n,@j,@s,@h,@st)" @{ '@id'='M-T01'; '@n'='UJI STOK'; '@j'='JNS-001'; '@s'='Porsi'; '@h'=1000; '@st'=7 }
$st=[int](S "SELECT stok FROM menu WHERE id_menu='M-T01'")
Cek ($st -eq 7) "stok menu tersimpan & terbaca = 7"
X "UPDATE menu SET stok=@st WHERE id_menu='M-T01'" @{ '@st'=3 }
Cek ([int](S "SELECT stok FROM menu WHERE id_menu='M-T01'") -eq 3) "stok bisa diubah = 3"
X "DELETE FROM menu WHERE id_menu='M-T01'"
$c.Close()
if($g){"GAGAL: $g"; exit 1}else{"STOK MENU OK"}
```

- [ ] **Step 2: Jalankan, pastikan lulus dasar**

Run: `powershell -NoProfile -ExecutionPolicy Bypass -File "$env:TEMP\eyala_stok_menu_test.ps1"`
Expected: `STOK MENU OK` (DB sudah punya `stok` dari Task 1). Harness ini mengunci kontrak DB; kegagalan berarti Task 1 belum jalan.

- [ ] **Step 3: Tambah kontrol di `FormMenu.Designer.vb`**

Baca dulu versi terkini (user bisa sudah mengedit di VS). Tambah di `GroupBox1`: `TextBox5` (nama kontrol `TextBox5`, `TextAlign=Right`, `CharacterCasing` bebas) + `Label6` (`Text="Stok"`). Tambah `ColumnHeader6` (`Text="Stok"`, `Width=90`) ke `ListView1.Columns`. Jaga semua `Name=` kontrol lama. Daftarkan `Me.GroupBox1.Controls.Add(Me.TextBox5)` / `Me.Label6`, `Friend WithEvents` baru.

- [ ] **Step 4: Wire logika di `FormMenu.vb`**

- `FormMenu_Load`: `TextBox5.KeyPress` → hanya angka (pola `TextBox4_KeyPress`); tambahkan handler baru `TextBox5_KeyPress`.
- `MuatGrid`: query tambah `m.stok`; `it.SubItems.Add(r("stok").ToString())`; bila `Convert.ToInt32(r("stok")) <= 5` set `it.ForeColor = Color.Firebrick` (tanda menipis). Update komentar.
- `ListView1_Click`: `TextBox5.Text = it.SubItems(5).Text`.
- `ModeTambah`: `TextBox5.Text = "0"`.
- `SimpanData`: baca `stok` (integer), validasi `< 0` → pesan; sertakan `stok` di `INSERT`/`UPDATE`; `P("@stok", stok)`.
- `AturTataLetak`: posisikan `Label6`/`TextBox5` (mis. baris ke-4 di dalam `GroupBox1`, atau di kolom kanan bawah baris Harga); sesuaikan `lebarTetap` agar kolom Nama Menu menyisakan ruang untuk kolom Stok.

- [ ] **Step 5: Build lalu jalankan harness**

Run build ke `$env:TEMP\eyala_verify\` (Global Constraints), lalu `eyala_stok_menu_test.ps1`.
Expected: build exit 0; `STOK MENU OK`.

- [ ] **Step 6: Commit**

```bash
git add FormMenu.vb FormMenu.Designer.vb
git commit -m "feat: input & tampilan stok menu + tanda stok menipis"
```

---

### Task 3: Stok & tanda `(HABIS)` di `FormCariMenu`

**Files:**
- Modify: `FormCariMenu.Designer.vb` (tambah `ColumnHeader6` Stok)
- Modify: `FormCariMenu.vb` (`MuatGrid`, `ListView1_DoubleClick`, properti baru)
- Test: `%TEMP%\eyala_stok_cari_test.ps1`

**Interfaces:**
- Consumes: kolom `menu.stok` (Task 1).
- Produces: `FormCariMenu.SelectedStok As Integer` — dipakai Task 4.

- [ ] **Step 1: Tulis harness yang gagal**

Buat `%TEMP%\eyala_stok_cari_test.ps1` — pastikan assembly punya properti `SelectedStok`:

```powershell
$ErrorActionPreference='Stop'
$asm=[Reflection.Assembly]::LoadFrom("$env:TEMP\eyala_verify\Eyala_V2.exe")
$t=$asm.GetType('Eyala_V2.FormCariMenu')
$p=$t.GetProperty('SelectedStok')
$g=0; function Cek($kond,$m){ if($kond){"  OK   $m"}else{"  GAGAL $m";$script:g++} }
Cek ($p -ne $null) "FormCariMenu.SelectedStok ada"
Cek ($p -ne $null -and $p.PropertyType.Name -eq 'Int32') "SelectedStok bertipe Int32"
if($g){"GAGAL: $g"; exit 1}else{"STOK CARI OK"}
```

- [ ] **Step 2: Jalankan, pastikan gagal**

Run: `powershell -NoProfile -STA -ExecutionPolicy Bypass -File "$env:TEMP\eyala_stok_cari_test.ps1"`
Expected: GAGAL (`SelectedStok` belum ada).

- [ ] **Step 3: Tambah kolom & properti di `FormCariMenu`**

- Designer: tambah `ColumnHeader6` (`Text="Stok"`, `Width=70`) ke `ListView1.Columns`.
- Kode: tambah `Public Property SelectedStok As Integer = 0`.
- `MuatGrid`: SELECT tambah `m.stok`; `it.SubItems.Add(If(Convert.ToInt32(r("stok")) <= 0, "HABIS", r("stok").ToString()))`; set `it.Tag = r("harga")` tetap; simpan stok di `it.SubItems(5)` (stok mentah) atau properti Tag terpisah — pilih menyimpan angka stok di kolom ke-6 subitem. Menu `stok <= 0`: `it.ForeColor = Color.Firebrick`.
- `ListView1_DoubleClick`: baca stok baris; bila `<= 0` → `MessageBox.Show("Menu '" & nama & "' stoknya habis, tidak bisa dipilih.", ...)` + `Exit Sub` (form tetap terbuka). Kalau cukup: isi juga `SelectedStok = <stok baris>` sebelum `DialogResult = OK`.

- [ ] **Step 4: Build lalu jalankan harness**

Run build (Global Constraints) lalu `eyala_stok_cari_test.ps1`.
Expected: build exit 0; `STOK CARI OK`.

- [ ] **Step 5: Commit**

```bash
git add FormCariMenu.vb FormCariMenu.Designer.vb
git commit -m "feat: tampilkan stok di FormCariMenu, tandai & tolak menu habis"
```

---

### Task 4: Penegakan stok di `FormTransaksi`

**Files:**
- Modify: `FormTransaksi.vb` (`Button4_Click`, `Button5_Click`, `Button2_Click`, field stok menu)
- Test: `%TEMP%\eyala_stok_trx_test.ps1`

**Interfaces:**
- Consumes: `FormCariMenu.SelectedStok As Integer` (Task 3); kolom `menu.stok` (Task 1).
- Produces: stok berkurang saat Simpan; transaksi ditolak bila stok kurang.

- [ ] **Step 1: Tulis harness yang gagal**

Buat `%TEMP%\eyala_stok_trx_test.ps1` — uji semantik Simpan (tiru `Button2_Click`) di `eyala_test`: header+dari detail lalu UPDATE stok atomik, rollback saat kurang.

```powershell
$ErrorActionPreference='Stop'
Add-Type -Path "D:\Kuyliah\PEMDES\FP\EAS\Eyala_V2\bin\Debug\MySql.Data.dll"
$c=New-Object MySql.Data.MySqlClient.MySqlConnection("server=localhost;port=3306;user id=root;password=;database=eyala_test;"); $c.Open()
function S($sql,$p=@{}){ $k=$c.CreateCommand(); $k.CommandText=$sql; foreach($n in $p.Keys){$k.Parameters.AddWithValue($n,$p[$n])|Out-Null}; $k.ExecuteScalar() }
function X($sql,$p=@{}){ $k=$c.CreateCommand(); $k.CommandText=$sql; foreach($n in $p.Keys){$k.Parameters.AddWithValue($n,$p[$n])|Out-Null}; $k.ExecuteNonQuery() }
$g=0; function Cek($kond,$m){ if($kond){"  OK   $m"}else{"  GAGAL $m";$script:g++} }
# tiru Simpan: transaksi DB, kurangi stok atomik; rollback bila 0 baris
function Simpan($id,$qty){
  $t=$c.BeginTransaction()
  try {
    $k=$c.CreateCommand(); $k.Transaction=$t; $k.CommandText="UPDATE menu SET stok=stok-@q WHERE id_menu=@m AND stok>=@q"; $k.Parameters.AddWithValue('@q',$qty)|Out-Null; $k.Parameters.AddWithValue('@m','M-002')|Out-Null
    if($k.ExecuteNonQuery() -eq 0){ throw "stok kurang" }
    $t.Commit(); return $true
  } catch { $t.Rollback(); return $false }
}
$st0=[int](S "SELECT stok FROM menu WHERE id_menu='M-002'")
Cek ((Simpan 'TRX-1' 5) -and ([int](S "SELECT stok FROM menu WHERE id_menu='M-002'") -eq ($st0-5))) "Simpan qty5 -> stok turun 5"
$st1=[int](S "SELECT stok FROM menu WHERE id_menu='M-002'")
Cek (-not (Simpan 'TRX-2' 999999)) "Simpan qty besar -> ditolak (rollback)"
Cek ([int](S "SELECT stok FROM menu WHERE id_menu='M-002'") -eq $st1) "stok tak berubah setelah rollback"
X "UPDATE menu SET stok=100 WHERE id_menu='M-002'"
$c.Close()
if($g){"GAGAL: $g"; exit 1}else{"STOK TRX OK"}
```

- [ ] **Step 2: Jalankan, pastikan lulus semantik**

Run: `powershell -NoProfile -ExecutionPolicy Bypass -File "$env:TEMP\eyala_stok_trx_test.ps1"`
Expected: `STOK TRX OK` (mengunci semantik atomik sebelum ditanam ke kode).

- [ ] **Step 3: Wire `FormTransaksi.vb`**

- Field baru: `Private _stokMenu As Integer = 0`.
- `Button4_Click`: setelah `TextBox8.Text = FormatRupiah(f.SelectedHarga)`, set `_stokMenu = f.SelectedStok` (dari Task 3).
- `BersihBarisInput`: reset `_stokMenu = 0` (opsional; `Button4_Click` sudah menimpanya).
- `Button5_Click` (tombol `+`): setelah validasi qty dan penentuan `qty`, hitung `qtyTotal` (qtyLama kalau menu sama + qty). Bila `qtyTotal > _stokMenu` → `MessageBox.Show("Stok menu " & TextBox5.Text & " tinggal " & _stokMenu & ".", "Stok Kurang", ...)` + `Exit Sub`. Tetap pertahankan cek `MAX_QTY`.
- `Button2_Click` (Simpan): di dalam loop detail (setelah `INSERT INTO detail_transaksi`), tambah:
  ```vb
  Using cmd As New MySqlCommand("UPDATE menu SET stok = stok - @qty WHERE id_menu = @menu AND stok >= @qty", conn, tr)
      cmd.Parameters.AddWithValue("@qty", qty)
      cmd.Parameters.AddWithValue("@menu", row.Cells(K_ID).Value.ToString())
      If cmd.ExecuteNonQuery() = 0 Then
          Throw New Exception("Stok menu tidak cukup untuk salah satu item.")
      End If
  End Using
  ```
  Masuk ke `Catch` yang sudah ada → `tr.Rollback()` → pesan gagal. Sesuaikan pesan error bila perlu (opsional: sertakan nama menu) dan komentar di atas method.

- [ ] **Step 4: Build lalu jalankan harness**

Run build ke `$env:TEMP\eyala_verify\`, lalu `eyala_stok_trx_test.ps1`.
Expected: build exit 0; `STOK TRX OK`.

- [ ] **Step 5: Commit**

```bash
git add FormTransaksi.vb
git commit -m "feat: cek & kurangi stok atomik saat simpan transaksi"
```

---

### Task 5: Build final + verifikasi menyeluruh + dokumentasi

**Files:**
- Modify: `docs/QUERY.md` (tambah query stok: SELECT/UPDATE di transaksi & menu)
- Modify: `docs/DEMO.md` (langkah demo stok)

**Interfaces:**
- Consumes: seluruh Task 1–4.

- [ ] **Step 1: Build final ke `bin\Debug`**

Tutup aplikasi Eyala dulu (exe terkunci), lalu Run build tanpa `OutputPath`.
Expected: exit 0.

- [ ] **Step 2: Jalankan semua harness stok**

Run: `eyala_stok_db_test.ps1`, `eyala_stok_menu_test.ps1`, `eyala_stok_cari_test.ps1`, `eyala_stok_trx_test.ps1`.
Expected: `STOK DB OK`, `STOK MENU OK`, `STOK CARI OK`, `STOK TRX OK`.

- [ ] **Step 3: Uji manual (di aplikasi)**

1. Login admin → Menu → set stok satu menu jadi `3` (atau `0`).
2. Login kasir → Transaksi → pilih menu stok `0` → harus muncul di daftar `(HABIS)` & tak bisa dipilih.
3. Pilih menu stok `3`, input jumlah `5` → popup `"Stok menu ... tinggal 3."`.
4. Input `3` → Simpan → menu stok jadi `0`; buka Transaksi lagi → menu itu `(HABIS)`.

- [ ] **Step 4: Update dokumentasi**

`docs/QUERY.md`: tambah query `SELECT ... stok FROM menu` (FormCariMenu/FormMenu) dan `UPDATE menu SET stok = stok - @qty WHERE id_menu=@id AND stok >= @qty` (FormTransaksi). `docs/DEMO.md`: tambah segmen demo stok (menu habis + popup sisa stok).

- [ ] **Step 5: Commit + push**

```bash
git add docs/QUERY.md docs/DEMO.md
git commit -m "docs: query & skenario demo fitur stok"
git push origin main
```

---

## Catatan penerapan ke DB live

Task 1 Step 4 meng-`ALTER` tabel `menu` di DB live `eyala` (idempoten: kolom hanya ditambah bila belum ada) dan mengisi `stok=100` untuk baris yang masih `0`. `eyala_test` dibangun ulang dari `eyala.sql`. Aplikasi yang sedang berjalan sebaiknya ditutup saat build final (Task 5) karena `bin\Debug\Eyala_V2.exe` terkunci.
