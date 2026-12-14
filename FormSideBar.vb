Imports System.Collections.Generic

Public Class FormSideBar

    ' Form yang sedang tampil di panel konten.
    Private _formAktif As Form = Nothing

    ' Simpan warna asli tombol supaya bisa dikembalikan saat tidak aktif.
    Private ReadOnly _warnaAsli As New Dictionary(Of Button, Color)()

    ' Dipanggil otomatis saat FormSideBar pertama kali dibuka.
    ' Menyiapkan tampilan awal sidebar: cek sesi login, atur ukuran jendela,
    ' simpan warna asli tombol, isi label pengguna, aktifkan hak akses per peran,
    ' lalu buka halaman awal sesuai Sesi.HalamanAwal (halaman pertama yang
    ' diizinkan untuk peran tersebut).
    Private Sub FormSideBar_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Kalau tidak ada sesi login, tutup sidebar dan minta login ulang.
        If Sesi.IdPengguna = 0 Then
            MessageBox.Show("Sesi login tidak ditemukan. Silakan login kembali.", "Info",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            Me.Close()
            Exit Sub
        End If

        ' PERBAIKAN: panel konten harus berada di depan pnlSidebar.
        pnlKonten.BringToFront()

        ' PERBAIKAN ukuran jendela: muat untuk dashboard, bisa maximize, di tengah.
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.MinimumSize = New Size(1000, 600)
        Me.Size = New Size(1100, 650)

        ' Panel konten bisa di-scroll kalau isinya melebihi area.
        pnlKonten.AutoScroll = True

        ' Catat warna asli tiap tombol navigasi (dari desain)
        For Each b As Button In {btnDashboard, btnTransaksi, btnJenisMenu, btnMenu, bttnLaporan}
            _warnaAsli(b) = b.BackColor
        Next

        TampilkanPengguna()
        AturHakAkses()

        ' Halaman awal mengikuti hak akses peran: pakai halaman pertama
        ' yang diizinkan oleh Sesi.HalamanAwal, bukan asumsi Dashboard.
        Select Case Sesi.HalamanAwal(Sesi.Peran)
            Case "DASHBOARD"
                BukaForm(New FormDashboard(), btnDashboard, "DASHBOARD")
            Case "TRANSAKSI"
                BukaForm(New FormTransaksi(), btnTransaksi, "TRANSAKSI")
            Case "JENIS MENU"
                BukaForm(New FormJenisMenu(), btnJenisMenu, "JENIS MENU")
            Case "MENU"
                BukaForm(New FormMenu(), btnMenu, "MENU")
            Case "LAPORAN"
                BukaForm(New FormLaporan(), bttnLaporan, "LAPORAN")
        End Select
    End Sub

    ' Mengisi dan mengatur posisi label pengguna di sidebar.
    ' Menampilkan nama lengkap (kalau kosong pakai username) dan nama peran.
    ' Dipakai supaya pengguna tahu siapa yang sedang login.
    Private Sub TampilkanPengguna()
        ' Blok pengguna lebih tinggi dari label, padding bawah 10 px sebagai
        ' jarak ke tombol Keluar. Urutan: username, peran.
        pnluser.Height = 64
        AturLabelPengguna(lblUsername, 8, 22)
        AturLabelPengguna(lblRole, 34, 20)

        ' Sidebar menampilkan nama lengkap, bukan username login.
        Dim namaTampil As String = Sesi.NamaLengkap.Trim()
        If namaTampil = "" Then namaTampil = Sesi.Username
        lblUsername.Text = namaTampil
        lblRole.Text = Sesi.PeranTampil()
    End Sub

    ' Menata satu label pengguna agar rata tengah selebar sidebar.
    ' AutoSize dimatikan dan AutoEllipsis dinyalakan supaya teks panjang
    ' dipotong dengan tanda titik-titik, bukan merusak tata letak.
    ' Parameter: label, jarak atas dari blok pengguna, dan tinggi label.
    Private Sub AturLabelPengguna(lbl As Label, atas As Integer, tinggi As Integer)
        lbl.AutoSize = False
        lbl.AutoEllipsis = True
        lbl.TextAlign = ContentAlignment.MiddleCenter
        lbl.Left = 0
        lbl.Width = pnluser.ClientSize.Width
        lbl.Top = atas
        lbl.Height = tinggi
    End Sub

    ' Menyalakan atau mematikan tombol navigasi sesuai hak akses peran.
    ' Tiap tombol dipetakan ke nama halaman, lalu dicek lewat Sesi.BolehAkses.
    ' Tombol yang tidak boleh diakses akan tampil disabled (tidak bisa diklik).
    Private Sub AturHakAkses()
        ' Peta tombol -> nama halaman yang dipakai saat cek hak akses.
        Dim halaman As New Dictionary(Of Button, String) From {
            {btnDashboard, "DASHBOARD"},
            {btnTransaksi, "TRANSAKSI"},
            {btnJenisMenu, "JENIS MENU"},
            {btnMenu, "MENU"},
            {bttnLaporan, "LAPORAN"}
        }

        For Each item In halaman
            ' Nyalakan tombol hanya kalau peran boleh membuka halamannya.
            item.Key.Enabled = Sesi.BolehAkses(Sesi.Peran, item.Value)
        Next
    End Sub

    ' Menampilkan form tujuan di dalam panel konten sidebar.
    ' Hak akses halaman dicek ulang di sini; kalau tidak boleh, form dibuang
    ' dan muncul peringatan. Form lama ditutup dulu supaya tidak menumpuk,
    ' lalu form baru dipasang dengan Dock = Fill agar mengisi seluruh panel konten.
    Private Sub BukaForm(f As Form, tombolAktif As Button, halaman As String)
        ' Cek ulang saat form dibuka, bukan hanya mengandalkan tombol disabled.
        If Not Sesi.BolehAkses(Sesi.Peran, halaman) Then
            f.Dispose()
            MessageBox.Show("Anda tidak memiliki akses ke halaman ini.", "Akses Ditolak",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' Bungkus dengan Try supaya error saat membuka form tidak membuat aplikasi crash.
        Try
            ' Buang form lama dulu supaya tidak menumpuk di memori
            If _formAktif IsNot Nothing Then
                pnlKonten.Controls.Remove(_formAktif)
                _formAktif.Close()
                _formAktif.Dispose()
                _formAktif = Nothing
            End If

            ' Atur form tujuan agar tampil di dalam panel
            f.TopLevel = False
            f.FormBorderStyle = FormBorderStyle.None
            f.Dock = DockStyle.Fill
            f.AutoScroll = True

            pnlKonten.Controls.Add(f)
            f.Show()
            _formAktif = f

            TandaiAktif(tombolAktif)
        Catch ex As Exception
            MessageBox.Show("Gagal membuka halaman: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Menandai tombol navigasi yang sedang aktif.
    ' Semua tombol dikembalikan ke warna aslinya lebih dulu, lalu tombol aktif
    ' diberi warna oranye dengan teks putih sebagai penanda halaman sekarang.
    Private Sub TandaiAktif(aktif As Button)
        ' Kembalikan warna dan teks semua tombol ke tampilan normal.
        For Each b As Button In {btnDashboard, btnTransaksi, btnJenisMenu, btnMenu, bttnLaporan}
            If _warnaAsli.ContainsKey(b) Then b.BackColor = _warnaAsli(b)
            b.ForeColor = Color.Black
        Next
        If aktif IsNot Nothing Then
            ' Warnai tombol yang sedang aktif supaya jelas terlihat.
            aktif.BackColor = Color.FromArgb(255, 159, 43)
            aktif.ForeColor = Color.White
        End If
    End Sub

    ' Event klik tombol Dashboard.
    ' Memanggil BukaForm untuk menampilkan FormDashboard di panel konten.
    ' Hanya terbuka kalau peran punya akses DASHBOARD (dicek lagi di BukaForm).
    Private Sub btnDashboard_Click(sender As Object, e As EventArgs) Handles btnDashboard.Click
        BukaForm(New FormDashboard(), btnDashboard, "DASHBOARD")
    End Sub

    ' Event klik tombol Transaksi.
    ' Memanggil BukaForm untuk menampilkan FormTransaksi di panel konten.
    ' Kasir memakai halaman ini sebagai halaman utama setelah login.
    Private Sub btnTransaksi_Click(sender As Object, e As EventArgs) Handles btnTransaksi.Click
        BukaForm(New FormTransaksi(), btnTransaksi, "TRANSAKSI")
    End Sub

    ' Event klik tombol Jenis Menu.
    ' Memanggil BukaForm untuk menampilkan FormJenisMenu di panel konten.
    ' Dipakai untuk mengelola data jenis atau kategori menu.
    Private Sub btnJenisMenu_Click(sender As Object, e As EventArgs) Handles btnJenisMenu.Click
        BukaForm(New FormJenisMenu(), btnJenisMenu, "JENIS MENU")
    End Sub

    ' Event klik tombol Menu.
    ' Memanggil BukaForm untuk menampilkan FormMenu di panel konten.
    ' Dipakai untuk mengelola daftar menu beserta harganya.
    Private Sub btnMenu_Click(sender As Object, e As EventArgs) Handles btnMenu.Click
        BukaForm(New FormMenu(), btnMenu, "MENU")
    End Sub

    ' Event klik tombol Laporan.
    ' Memanggil BukaForm untuk menampilkan FormLaporan di panel konten.
    ' Dipakai untuk melihat laporan penjualan.
    Private Sub bttnLaporan_Click(sender As Object, e As EventArgs) Handles bttnLaporan.Click
        BukaForm(New FormLaporan(), bttnLaporan, "LAPORAN")
    End Sub

    ' Event klik tombol Keluar, dipakai untuk logout.
    ' Minta konfirmasi dulu; kalau setuju, label dibersihkan, sesi dikosongkan,
    ' lalu FormSideBar ditutup. FormLogin akan muncul lagi lewat event FormClosed,
    ' jadi aplikasi sebenarnya tidak keluar.
    Private Sub btnKeluar_Click(sender As Object, e As EventArgs) Handles btnKeluar.Click
        If MessageBox.Show("Yakin mau logout?", "Konfirmasi",
                           MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            lblUsername.Text = ""
            lblRole.Text = ""
            Sesi.Bersihkan()
            Me.Close()      ' FormLogin akan muncul lagi lewat event FormClosed
        End If
    End Sub


End Class