# Hapus TRANSFER + Popup QRIS — Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Hapus metode pembayaran TRANSFER dan tampilkan popup gambar QR QRIS saat kasir memilih QRIS.

**Architecture:** TRANSFER dibuang dari combobox FormTransaksi, filter FormLaporan, dan ENUM DB (baris lama dimigrasi ke TUNAI). Gambar QRIS statis (`docs/qris.jpeg`) di-embed jadi resource exe; saat QRIS dipilih, `FormTransaksi` menampilkan dialog kecil (dibangun di kode, tanpa file Designer) berisi gambar + label total + tombol Tutup.

**Tech Stack:** VB.NET WinForms (.NET Framework 4.8), MySQL (MySql.Data), MSBuild, PowerShell harness (reflection + MySql.Data) untuk verifikasi.

**Spec:** `docs/superpowers/specs/2026-12-16-qris-pembayaran-design.md`

## Global Constraints

- Query berparameter; semua akses DB dibungkus `Try...Catch` + `MessageBox`.
- Setiap method diberi komentar (header + inline), bahasa Indonesia.
- Jangan ubah `*.Designer.vb` di luar keperluan; jaga `Name=` kontrol (user kadang edit di VS).
- `MAX_QTY`/aturan stok tak boleh berubah.
- Jangan `source eyala.sql` apa adanya ke DB live: file itu berisi `DROP DATABASE eyala`. DB live hanya `ALTER`/`UPDATE`. `eyala_test` dibangun dari salinan yang nama DB-nya ditukar (`eyala`→`eyala_test`).
- DB live `eyala` (data nyata) TIDAK boleh di-drop. MySQL XAMPP, `root` tanpa password, port 3306.
- Build: `& "C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe" "Eyala_V2.vbproj" /t:Rebuild /p:Configuration=Debug /v:minimal /nologo` → exit 0. Tutup app Eyala dulu kalau exe terkunci.
- Harness: `powershell -NoProfile -STA -ExecutionPolicy Bypass -File "$env:TEMP\<nama>.ps1"`. Reflection: load `bin\Debug\MySql.Data.dll` lalu `bin\Debug\Eyala_V2.exe`. Kontrol VB `WithEvents` = field backing `_Nama` (mis. `_cmbMetode`).
- Commit langsung di `main`; `git add <file>`; pesan `feat:`/`fix:`/`docs:` Bahasa Indonesia.

## Review Focus

- QRIS dipilih saat keranjang kosong (grand total Rp 0) → popup tetap muncul dengan label "Rp 0" tanpa error.
- Resource gambar hilang/corrupt (exe tanpa resource, atau jpeg rusak) → MessageBox ramah, aplikasi tak crash.
- Ganti metode QRIS → TUNAI → QRIS lagi → popup tetap muncul benar, tak ada dialog yatim.
- Migrasi ENUM gagal bila masih ada baris TRANSFER → harus update dulu, baru `MODIFY`; urutannya wajib.
- Filter FormLaporan setelah "Transfer" dibuang: index default & filter metode tetap benar (tak mengirim nilai kosong/aneh).

---

### Task 1: Hapus metode TRANSFER (UI + DB)

**Files:**
- Modify: `FormTransaksi.Designer.vb:434`
- Modify: `FormTransaksi.vb:545-555`
- Modify: `FormLaporan.Designer.vb:189`
- Modify: `FormLaporan.vb:39`
- Modify: `eyala.sql:70`
- Test: `C:\Users\Hp\AppData\Local\Temp\eyala_transfer_test.ps1` (buat)

**Interfaces:**
- Consumes: tidak ada.
- Produces: nilai metode bayar sah hanya `"TUNAI"` dan `"QRIS"` (`MetodeTerpilih()` mengembalikan salah satu dari itu, atau `""` bila belum dipilih). ENUM `transaksi.metode_bayar` = `('TUNAI','QRIS')`.

- [ ] **Step 1: Tulis test yang gagal**

Buat `C:\Users\Hp\AppData\Local\Temp\eyala_transfer_test.ps1`:

```powershell
$ErrorActionPreference='Stop'
$g=0; function Cek($kond,$m){ if($kond){"  OK   $m"}else{"  GAGAL $m";$script:g++} }

# reflection: combobox FormTransaksi tak punya Transfer
$asm=[Reflection.Assembly]::LoadFrom("D:\Kuyliah\PEMDES\FP\EAS\Eyala_V2\bin\Debug\Eyala_V2.exe")
$bf=[Reflection.BindingFlags]'Instance,NonPublic,Public'
function Fld($t,$n){ $f=$t.GetField($n,$bf); if($f -eq $null){$f=$t.GetField("_$n",$bf)}; return $f }
$ft=$asm.GetType('Eyala_V2.FormTransaksi')
$cmb=(& { $f=Fld $ft 'cmbMetode'
    if($f -eq $null){return $null}
    # instansiasi form untuk baca Items kontrol
    $form=[Activator]::CreateInstance($ft)
    $f.GetValue($form) })
$items=@(); if($cmb -ne $null){ foreach($i in $cmb.Items){ $items+=$i.ToString() } }
Cek ($items -notcontains 'Transfer' -and $items -notcontains 'TRANSFER') "FormTransaksi cmbMetode tanpa Transfer"
Cek ($items -contains 'Tunai' -and ($items -contains 'Qris' -or $items -contains 'QRIS')) "cmbMetode punya Tunai & Qris (items: $($items -join ','))"

# FormLaporan combo
$fl=$asm.GetType('Eyala_V2.FormLaporan')
$cmb2=(& { $f=Fld $fl 'cbMetodeBayar'; if($f -eq $null){return $null}; $form=[Activator]::CreateInstance($fl); $f.GetValue($form) })
$items2=@(); if($cmb2 -ne $null){ foreach($i in $cmb2.Items){ $items2+=$i.ToString() } }
Cek ($items2 -notcontains 'TRANSFER' -and $items2 -notcontains 'Transfer') "FormLaporan cbMetodeBayar tanpa Transfer (items: $($items2 -join ','))"

# DB live: tak ada TRANSFER, ENUM baru
Add-Type -Path "D:\Kuyliah\PEMDES\FP\EAS\Eyala_V2\bin\Debug\MySql.Data.dll"
$c=New-Object MySql.Data.MySqlClient.MySqlConnection("server=localhost;port=3306;user id=root;password=;database=eyala;"); $c.Open()
function S($sql){ $k=$c.CreateCommand(); $k.CommandText=$sql; $k.ExecuteScalar() }
Cek ([int](S "SELECT COUNT(*) FROM transaksi WHERE metode_bayar='TRANSFER'") -eq 0) "live: 0 baris TRANSFER"
$ct=[string](S "SELECT column_type FROM information_schema.columns WHERE table_schema='eyala' AND table_name='transaksi' AND column_name='metode_bayar'")
Cek ($ct -eq "enum('TUNAI','QRIS')") "live ENUM = enum('TUNAI','QRIS') (dapat: $ct)"
$c.Close()
if($g){"GAGAL: $g"; exit 1}else{"TRANSFER OK"}
```

- [ ] **Step 2: Jalankan test, pastikan GAGAL**

Run: `powershell -NoProfile -STA -ExecutionPolicy Bypass -File "$env:TEMP\eyala_transfer_test.ps1"`
Expected: GAGAL — masih ada "Transfer" di combobox, ada baris TRANSFER, ENUM masih 3 nilai.

- [ ] **Step 3: Buang Transfer dari UI**

`FormTransaksi.Designer.vb:434`, ubah:
```vb
Me.cmbMetode.Items.AddRange(New Object() {"Tunai", "Qris"})
```
(dari `{"Tunai", "Transfer", "Qris"}`)

`FormTransaksi.vb` `MetodeTerpilih()` (sekitar 541-555): ubah komentar jadi `"TUNAI"` atau `"QRIS"`, buang baris `Case "TRANSFER" : Return "TRANSFER"`.

`FormLaporan.Designer.vb:189`, ubah:
```vb
Me.cbMetodeBayar.Items.AddRange(New Object() {"Semua", "Tunai", "QRIS"})
```
`FormLaporan.vb:39`, ubah:
```vb
cbMetodeBayar.Items.AddRange(New Object() {"- Semua -", "TUNAI", "QRIS"})
```

- [ ] **Step 4: Ubah skema `eyala.sql:70`**

```sql
    metode_bayar   ENUM('TUNAI','QRIS') NOT NULL DEFAULT 'TUNAI',
```

- [ ] **Step 5: Migrasi DB live + rebuild `eyala_test`**

Buat & jalankan `$env:TEMP\eyala_transfer_apply.ps1`:
```powershell
$ErrorActionPreference='Stop'
Add-Type -Path "D:\Kuyliah\PEMDES\FP\EAS\Eyala_V2\bin\Debug\MySql.Data.dll"
$MYSQL="C:\xampp\mysql\bin\mysql.exe"; $SRC="D:\Kuyliah\PEMDES\FP\EAS\Eyala_V2\eyala.sql"; $TMP="$env:TEMP\eyala_test_build.sql"
function Q($db,$sql){ $c=New-Object MySql.Data.MySqlClient.MySqlConnection("server=localhost;port=3306;user id=root;password=;database=$db;"); $c.Open(); try{$k=$c.CreateCommand();$k.CommandText=$sql;$k.ExecuteNonQuery()}finally{$c.Close()} }
# LIVE: update dulu, baru ubah ENUM (urutan wajib)
Q 'eyala' "UPDATE transaksi SET metode_bayar='TUNAI' WHERE metode_bayar='TRANSFER'"
Q 'eyala' "ALTER TABLE transaksi MODIFY metode_bayar ENUM('TUNAI','QRIS') NOT NULL DEFAULT 'TUNAI'"
# eyala_test dibangun ulang dari salinan nama DB ditukar
$txt=[IO.File]::ReadAllText($SRC)
$txt=$txt -replace 'DROP DATABASE IF EXISTS eyala;','DROP DATABASE IF EXISTS eyala_test;'
$txt=$txt -replace 'CREATE DATABASE eyala ','CREATE DATABASE eyala_test '
$txt=$txt -replace 'USE eyala;','USE eyala_test;'
[IO.File]::WriteAllText($TMP,$txt,(New-Object System.Text.UTF8Encoding($false)))
& $MYSQL -u root -e "source $($TMP -replace '\\','/')" 2>&1 | Out-String | Write-Output
"apply exit=$LASTEXITCODE"
```

- [ ] **Step 6: Build, jalankan test, pastikan LULUS**

Run build (lihat Global Constraints), lalu harness Task 1.
Expected: `Exit 0` build; harness `TRANSFER OK`.

- [ ] **Step 7: Commit**

```bash
git add FormTransaksi.vb FormTransaksi.Designer.vb FormLaporan.vb FormLaporan.Designer.vb eyala.sql
git commit -m "feat: hapus metode pembayaran TRANSFER (UI + ENUM), baris lama jadi TUNAI"
```

---

### Task 2: Embed gambar QRIS + popup saat pilih QRIS

**Files:**
- Modify: `Eyala_V2.vbproj` (ItemGroup `EmbeddedResource`, sekitar 163-196)
- Modify: `FormTransaksi.vb` (`cmbMetode_SelectedIndexChanged` ~581; tambah `TampilkanQris`)
- Test: `C:\Users\Hp\AppData\Local\Temp\eyala_qris_test.ps1` (buat)
- Asset (sudah ada): `docs/qris.jpeg`

**Interfaces:**
- Consumes: `MetodeTerpilih()` (Task 1) mengembalikan `"QRIS"`.
- Produces: `Private Sub TampilkanQris()` di `FormTransaksi`; resource exe bernama `Eyala_V2.qris.jpeg` (dipin lewat `LogicalName`).

- [ ] **Step 1: Tulis test yang gagal**

Buat `$env:TEMP\eyala_qris_test.ps1`:
```powershell
$ErrorActionPreference='Stop'
$g=0; function Cek($kond,$m){ if($kond){"  OK   $m"}else{"  GAGAL $m";$script:g++} }
Add-Type -AssemblyName System.Drawing
$asm=[Reflection.Assembly]::LoadFrom("D:\Kuyliah\PEMDES\FP\EAS\Eyala_V2\bin\Debug\Eyala_V2.exe")
$names=$asm.GetManifestResourceNames()
Cek ($names -contains 'Eyala_V2.qris.jpeg') "resource Eyala_V2.qris.jpeg ada (nama: $($names -join ', '))"
if($names -contains 'Eyala_V2.qris.jpeg'){
  $s=$asm.GetManifestResourceStream('Eyala_V2.qris.jpeg')
  $img=[System.Drawing.Image]::FromStream($s)
  Cek ($img.Width -gt 0 -and $img.Height -gt 0) "gambar QRIS kebaca ($($img.Width)x$($img.Height))"
  $img.Dispose(); $s.Close()
}
$ft=$asm.GetType('Eyala_V2.FormTransaksi')
$m=$ft.GetMethod('TampilkanQris',[Reflection.BindingFlags]'Instance,NonPublic,Public')
Cek ($m -ne $null) "FormTransaksi.TampilkanQris ada"
if($g){"GAGAL: $g"; exit 1}else{"QRIS OK"}
```

- [ ] **Step 2: Jalankan test, pastikan GAGAL**

Run: `powershell -NoProfile -STA -ExecutionPolicy Bypass -File "$env:TEMP\eyala_qris_test.ps1"`
Expected: GAGAL — resource belum ada, `TampilkanQris` belum ada.

- [ ] **Step 3: Embed gambar di `Eyala_V2.vbproj`**

Di dalam `<ItemGroup>` yang memuat `<EmbeddedResource Include="LaporanHarian.rdlc" />` (sekitar baris 188), tambahkan (nama manifest dipin lewat `LogicalName`):
```xml
    <EmbeddedResource Include="docs\qris.jpeg">
      <LogicalName>Eyala_V2.qris.jpeg</LogicalName>
    </EmbeddedResource>
```

- [ ] **Step 4: Tambah popup di `FormTransaksi.vb`**

Ubah `cmbMetode_SelectedIndexChanged` supaya memanggil popup saat QRIS:
```vb
    ' Dijalankan saat pilihan metode bayar di combobox berubah.
    ' Menyesuaikan isi kolom Bayar lewat SesuaikanPembayaran, menghitung ulang
    ' kembalian, lalu menampilkan popup QR bila metode QRIS dipilih.
    Private Sub cmbMetode_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbMetode.SelectedIndexChanged
        SesuaikanPembayaran()
        HitungKembalian()
        If MetodeTerpilih() = "QRIS" Then TampilkanQris()
    End Sub
```

Tambah method baru (letakkan dekat `SesuaikanPembayaran`):
```vb
    ' Menampilkan popup berisi gambar QR QRIS toko saat kasir memilih QRIS.
    ' Gambar diambil dari resource yang di-embed (Eyala_V2.qris.jpeg);
    ' bila tidak ada, dicoba file "qris.jpeg" di sebelah program. Kalau dua-duanya
    ' gagal, muncul MessageBox ramah (aplikasi tidak crash). Dialog dibangun di kode
    ' (tanpa file Designer) dan ditutup lewat tombol Tutup.
    Private Sub TampilkanQris()
        Dim gambar As System.Drawing.Image = Nothing
        Try
            Dim asm = System.Reflection.Assembly.GetExecutingAssembly()
            Dim s = asm.GetManifestResourceStream("Eyala_V2.qris.jpeg")
            If s IsNot Nothing Then
                gambar = System.Drawing.Image.FromStream(s)
            Else
                Dim path As String = System.IO.Path.Combine(Application.StartupPath, "qris.jpeg")
                If System.IO.File.Exists(path) Then gambar = System.Drawing.Image.FromFile(path)
            End If
        Catch ex As Exception
            gambar = Nothing
        End Try

        If gambar Is Nothing Then
            MessageBox.Show("Gambar QR QRIS tidak ditemukan.", "QRIS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Bangun dialog popup: judul, label, gambar QR, dan tombol Tutup.
        Dim dlg As New Form()
        dlg.Text = "Pembayaran QRIS"
        dlg.StartPosition = FormStartPosition.CenterParent
        dlg.FormBorderStyle = FormBorderStyle.FixedDialog
        dlg.MinimizeBox = False
        dlg.MaximizeBox = False
        dlg.ClientSize = New System.Drawing.Size(360, 470)

        Dim lbl As New Label()
        lbl.Text = "Scan QRIS untuk bayar: Rp " & FormatRupiah(ParseAngka(TextBox10.Text))
        lbl.Dock = DockStyle.Top
        lbl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        lbl.Height = 40
        lbl.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)

        ' PictureBox ukuran tetap, gambar diperkecil (Zoom) agar muat tanpa distorsi.
        Dim pic As New PictureBox()
        pic.Image = gambar
        pic.SizeMode = PictureBoxSizeMode.Zoom
        pic.Dock = DockStyle.Fill

        Dim btn As New Button()
        btn.Text = "Tutup"
        btn.Dock = DockStyle.Bottom
        btn.Height = 40
        AddHandler btn.Click, Sub(sender2, e2) dlg.Close()

        dlg.Controls.Add(pic)
        dlg.Controls.Add(lbl)
        dlg.Controls.Add(btn)
        dlg.ShowDialog(Me)
        gambar.Dispose()
    End Sub
```

Catatan: kontrol `TextBox10` = kolom Grand Total (sudah ada). `FormatRupiah`/`ParseAngka` dari `Koneksi.vb`.

- [ ] **Step 5: Build, jalankan test, pastikan LULUS**

Run build, lalu harness Task 2.
Expected: build `Exit 0`; harness `QRIS OK`.

- [ ] **Step 6: Commit**

```bash
git add Eyala_V2.vbproj FormTransaksi.vb docs/qris.jpeg
git commit -m "feat: embed gambar QRIS + popup QRIS saat metode QRIS dipilih"
```

---

### Task 3: Verifikasi menyeluruh + dokumen

**Files:**
- Modify: `docs/QUERY.md` (bagian metode bayar / FormTransaksi)
- Modify: `docs/DEMO.md` (skenario pembayaran)
- Modify: `docs/superpowers/specs/2026-12-16-qris-pembayaran-design.md` (tandai selesai)

**Interfaces:**
- Consumes: perubahan Task 1 & Task 2.
- Produces: tidak ada.

- [ ] **Step 1: Jalankan seluruh harness**

Run: `eyala_transfer_test.ps1`, `eyala_qris_test.ps1`, dan harness stok lama (`eyala_stok_db_test.ps1`, `eyala_stok_e2e_test.ps1`).
Expected: semua `OK`, tak ada regresi.

- [ ] **Step 2: Update `docs/DEMO.md`**

Di skenario pembayaran, sebut pilihan metode cuma **TUNAI** dan **QRIS**; pilih QRIS → muncul popup gambar QR. Hapus semua penyebutan "Transfer".

- [ ] **Step 3: Update `docs/QUERY.md`**

Hapus penyebutan/`TRANSFER` pada bagian nilai `metode_bayar`; sebut daftar sah = `TUNAI`, `QRIS`.

- [ ] **Step 4: Tandai spec selesai**

Ubah `Status: menunggu persetujuan` → `Status: selesai` di design doc.

- [ ] **Step 5: Commit**

```bash
git add docs/DEMO.md docs/QUERY.md docs/superpowers/specs/2026-12-16-qris-pembayaran-design.md
git commit -m "docs: metode TUNAI/QRIS + skenario popup QRIS"
```
