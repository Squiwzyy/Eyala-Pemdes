# Hak Akses Per Peran — Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Tiap peran hanya bisa membuka halamannya sendiri (OWNER: Dashboard+Laporan; ADMIN: Jenis Menu+Menu; KASIR: Transaksi), dan halaman awal login selalu halaman yang diizinkan.

**Architecture:** Hak akses terpusat di `Sesi.BolehAkses`. Tambah `Sesi.HalamanAwal` yang mengembalikan halaman pertama yang boleh (urutan tetap), lalu `FormSideBar_Load` memakainya untuk membuka halaman awal. UI (tombol/form) tetap di `FormSideBar`.

**Tech Stack:** VB.NET WinForms, .NET Framework 4.8, MSBuild, verifikasi via harness PowerShell (reflection ke assembly).

**Spec:** `docs/superpowers/specs/2026-12-14-hak-akses-per-peran-design.md`

## Global Constraints

- Matriks: OWNER = {DASHBOARD, LAPORAN}; ADMIN = {JENIS MENU, MENU}; KASIR = {TRANSAKSI}. Nama halaman persis: `"DASHBOARD"`, `"TRANSAKSI"`, `"JENIS MENU"`, `"MENU"`, `"LAPORAN"`.
- Jangan ubah perilaku lain: `FormCariMenu`, `Struk`, `FormDetailTransaksi`, dan isi tiap halaman tak disentuh.
- Target .NET Framework 4.8; pesan tetap Bahasa Indonesia.
- Build: `& "C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe" "<proj>" /t:Rebuild /p:Configuration=Debug /p:OutputPath="$env:TEMP\eyala_verify\" /v:minimal /nologo` → exit 0 (warning `BC40004` diizinkan).
- Harness: `powershell -NoProfile -STA -ExecutionPolicy Bypass -File "$env:TEMP\eyala_akses_test.ps1"`; sukses ditandai `SEMUA CEK LULUS`.

## Review Focus

- Peran dengan spasi/kapital campur (`"admin"`, `" Admin "`) tetap dikenali benar — `BolehAkses` wajib normalize (`Trim().ToUpperInvariant()`).
- Halaman di luar daftar (mis. `"X"`) → `False`, bukan malah `True`.
- ADMIN tidak boleh kena popup "Akses Ditolak" saat login: halaman awalnya harus `JENIS MENU`.
- KASIR tetap bisa memakai `FormCariMenu` + cetak struk (bagian halaman Transaksi) — tidak diregresi.
- OWNER tetap bisa membuka DetailTransaksi dari halaman Laporan — tidak diregresi.

---

### Task 1: Matriks hak akses + halaman awal di `Sesi.vb`

**Files:**
- Modify: `Sesi.vb` (`BolehAkses`, tambah `HalamanAwal`)
- Test: `%TEMP%\eyala_akses_test.ps1` (buat ulang; file lama terhapus)

**Interfaces:**
- Produces:
  - `Sesi.BolehAkses(peran As String, halaman As String) As Boolean`
  - `Sesi.HalamanAwal(peran As String) As String` — mengembalikan `"DASHBOARD"`, `"TRANSAKSI"`, `"JENIS MENU"`, `"MENU"`, `"LAPORAN"`, atau `""` bila tak ada.

- [ ] **Step 1: Tulis harness yang gagal**

Buat `%TEMP%\eyala_akses_test.ps1`:

```powershell
$ErrorActionPreference = 'Stop'
$asm = [Reflection.Assembly]::LoadFrom("$env:TEMP\eyala_verify\Eyala_V2.exe")
$sesi = $asm.GetType('Eyala_V2.Sesi')
$akses = $sesi.GetMethod('BolehAkses', [Reflection.BindingFlags]'Static,Public')
$awal  = $sesi.GetMethod('HalamanAwal', [Reflection.BindingFlags]'Static,Public')
$gagal = 0
function Cek($k, $m){ if($k){ "  OK   $m" } else { "  GAGAL $m" -f; $script:gagal++ } }
$pages = @('DASHBOARD','TRANSAKSI','JENIS MENU','MENU','LAPORAN')
$harap = @{
  'OWNER' = @('DASHBOARD','LAPORAN')
  'ADMIN' = @('JENIS MENU','MENU')
  'KASIR' = @('TRANSAKSI')
}
foreach($peran in $harap.Keys){
  foreach($p in $pages){
    $boleh = $akses.Invoke($null,@($peran,$p))
    $ekspektasi = $harap[$peran] -contains $p
    Cek ($boleh -eq $ekspektasi) "$peran $p -> $boleh (harap $ekspektasi)"
  }
}
Cek (-not $akses.Invoke($null,@('ADMIN','X'))) 'halaman X -> False'
Cek ($akses.Invoke($null,@(' admin ','MENU'))) 'peran " admin " dinormalisasi'
Cek ($awal.Invoke($null,@('OWNER')) -eq 'DASHBOARD') 'HalamanAwal OWNER = DASHBOARD'
Cek ($awal.Invoke($null,@('ADMIN')) -eq 'JENIS MENU') 'HalamanAwal ADMIN = JENIS MENU'
Cek ($awal.Invoke($null,@('KASIR')) -eq 'TRANSAKSI') 'HalamanAwal KASIR = TRANSAKSI'
if($gagal -gt 0){ "GAGAL: $gagal"; exit 1 } else { 'SEMUA CEK LULUS' }
```

- [ ] **Step 2: Jalankan, pastikan gagal**

Run: `powershell -NoProfile -STA -ExecutionPolicy Bypass -File "$env:TEMP\eyala_akses_test.ps1"`
Expected: GAGAL (matriks lama masih benar-untuk-semua; `ADMIN MENU` belum ada, `HalamanAwal` belum ada).

- [ ] **Step 3: Ubah `BolehAkses` + tambah `HalamanAwal` di `Sesi.vb`**

`BolehAkses` ganti isi Select Case jadi peta daftar (normalize dulu, lalu cocokkan). `HalamanAwal` memakai urutan tetap:

```vb
Public Function HalamanAwal(peran As String) As String
    For Each h As String In {"DASHBOARD", "TRANSAKSI", "JENIS MENU", "MENU", "LAPORAN"}
        If BolehAkses(peran, h) Then Return h
    Next
    Return ""
End Function
```

- [ ] **Step 4: Build lalu jalankan harness, pastikan lulus**

Run build (Global Constraints) ke `$env:TEMP\eyala_verify\`, lalu harness.
Expected: build exit 0; harness mencetak `SEMUA CEK LULUS`.

- [ ] **Step 5: Commit**

```bash
git add Sesi.vb
git commit -m "feat: matriks hak akses per peran + HalamanAwal"
```

---

### Task 2: Halaman awal `FormSideBar_Load` pakai `Sesi.HalamanAwal`

**Files:**
- Modify: `FormSideBar.vb` (`FormSideBar_Load`, baris ~43-49 + komentar)

**Interfaces:**
- Consumes: `Sesi.HalamanAwal(peran) As String` (Task 1).

- [ ] **Step 1: Ganti logika halaman awal**

Ganti blok `If Sesi.BolehAkses(... "DASHBOARD") Then ... Else ... "TRANSAKSI"` menjadi `Select Case Sesi.HalamanAwal(Sesi.Peran)` yang memetakan hasil ke `BukaForm` yang cocok:
`"DASHBOARD"`→`FormDashboard`/`btnDashboard`; `"TRANSAKSI"`→`FormTransaksi`/`btnTransaksi`; `"JENIS MENU"`→`FormJenisMenu`/`btnJenisMenu`; `"MENU"`→`FormMenu`/`btnMenu`; `"LAPORAN"`→`FormLaporan`/`bttnLaporan`. Sesuaikan komentar di atas method.

- [ ] **Step 2: Build, pastikan lulus**

Run build (Global Constraints).
Expected: exit 0, hanya warning `BC40004`.

- [ ] **Step 3: Jalankan harness**

Run: `powershell -NoProfile -STA -ExecutionPolicy Bypass -File "$env:TEMP\eyala_akses_test.ps1"`
Expected: `SEMUA CEK LULUS`.

- [ ] **Step 4: Build final ke `bin\Debug`**

Run build tanpa `OutputPath` ke `bin\Debug`.
Expected: exit 0.

- [ ] **Step 5: Commit**

```bash
git add FormSideBar.vb
git commit -m "feat: halaman awal sidebar mengikuti hak akses peran"
```
