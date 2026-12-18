Imports MySql.Data.MySqlClient
Imports System.Data
Imports System.Collections.Generic

Public Class FormTransaksi

    ' True kalau transaksi terakhir sudah tersimpan (mengaktifkan tombol Cetak).
    Private _tersimpan As Boolean = False
    Private _idTersimpan As String = ""

    ' Mencegah event TextChanged memicu penyesuaian pembayaran berulang.
    Private _sedangSesuaikan As Boolean = False

    ' Stok menu yang sedang dipilih di baris input (dibaca dari FormCariMenu).
    ' Dipakai untuk menolak jumlah yang melebihi stok saat menekan "+".
    Private _stokMenu As Integer = 0

    ' Indeks kolom DataGridView1
    Private Const K_ID As Integer = 0
    Private Const K_MENU As Integer = 1
    Private Const K_JENIS As Integer = 2
    Private Const K_QTY As Integer = 3
    Private Const K_HARGA As Integer = 4
    Private Const K_SUB As Integer = 5

    ' Batas maksimal jumlah (qty) per baris menu. Dipakai saat validasi input
    ' dan saat menu yang sama digabung, supaya total tetap <= batas ini.
    Private Const MAX_QTY As Integer = 1000

    ' Ukuran kolom asli (diambil sekali) supaya tidak menumpuk tiap Resize.
    Private _wId As Integer
    Private _wJenis As Integer
    Private _wJumlah As Integer
    Private _wHarga As Integer
    Private _wSub As Integer
    Private _kolomSiap As Boolean = False
    Private _sedangAtur As Boolean = False

    ' Jarak & ukuran tetap tata letak (px).
    Private Const MARGIN_KONTEN As Integer = 16
    Private Const JARAK_BARIS As Integer = 8
    Private Const TINGGI_BARIS_ATAS As Integer = 32
    Private Const ATAS_ISI_GROUP As Integer = 24
    Private Const LEBAR_INPUT_BAWAH As Integer = 230

    ' Dijalankan sekali saat form transaksi pertama kali dibuka.
    ' Menyiapkan kolom input jadi ReadOnly dan mematikan baris tambah di grid.
    ' Lalu menyimpan ukuran kolom asli dan merapikan seluruh tata letak.
    ' Terakhir memanggil ResetForm agar form siap untuk transaksi baru.
    Private Sub FormTransaksi_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Pastikan kolom baris input ReadOnly lewat kode
        For Each t As TextBox In {TextBox1, TextBox2, TextBox4, TextBox5, TextBox6, TextBox8, TextBox9, TextBox10, TextBox12}
            t.ReadOnly = True
        Next
        DataGridView1.AllowUserToAddRows = False
        DataGridView1.ReadOnly = True

        ' Tata letak dihitung ulang sendiri, jadi panel konten tidak perlu scroll.
        Me.AutoScroll = False

        ' Simpan ukuran kolom asli sekali saja, lalu rapikan tata letak.
        DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None
        SiapkanKolom()
        AturTataLetak()

        ResetForm()
    End Sub

    ' Menyimpan lebar asli tiap kolom grid satu kali saja.
    ' Dipakai sebagai patokan saat merapikan tata letak pada resize,
    ' supaya lebar kolom tidak menumpuk membesar tiap kali dipanggil.
    ' Kalau sudah pernah dijalankan, langsung keluar.
    Private Sub SiapkanKolom()
        If _kolomSiap Then Exit Sub
        _wId = DataGridView1.Columns("Idmenu").Width
        _wJenis = DataGridView1.Columns("Jenis").Width
        _wJumlah = DataGridView1.Columns("Jumlah").Width
        _wHarga = DataGridView1.Columns("HargaSatuan").Width
        _wSub = DataGridView1.Columns("SubTotal").Width
        _kolomSiap = True
    End Sub

    ' Dijalankan tiap kali ukuran form berubah (diperbesar atau diperkecil).
    ' Hanya memanggil AturTataLetak agar semua kontrol ikut menyesuaikan
    ' lebar dan tinggi area konten, sehingga tampilan tetap rapi.
    Private Sub FormTransaksi_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
        AturTataLetak()
    End Sub

    ' Menghitung dan menerapkan posisi semua kontrol mengikuti ukuran area konten.
    ' Dipanggil saat form dibuka dan setiap kali form di-resize.
    ' Memakai penanda _sedangAtur agar tidak terjadi pemanggilan berulang
    ' atau rekursif yang bisa membuat tata letak kacau.
    Private Sub AturTataLetak()
        If _sedangAtur Then Exit Sub
        _sedangAtur = True
        Try
            SiapkanKolom()

            Dim lebarKonten As Integer = Math.Max(640, Me.ClientSize.Width - MARGIN_KONTEN * 2)
            Dim tinggiKonten As Integer = Me.ClientSize.Height

            AturKotakAtas(lebarKonten)
            AturBlokBawah(lebarKonten, tinggiKonten)
            AturGrid(lebarKonten)
            AturTombolKeranjang(lebarKonten)
            AturBarisInput(lebarKonten)
        Finally
            _sedangAtur = False
        End Try
    End Sub

    ' Menghitung lebar area di tepi kanan kolom Sub Total.
    ' Area itu dipakai sebagai tempat tombol "+" (masukkan menu) dan "-" (hapus baris)
    ' yang menempel di baris input. Lebarnya = lebar kedua tombol ditambah sedikit jarak pemisah.
    Private Function LebarAreaTombol() As Integer
        Return Button5.Width + 2 + btnHapusKeranjang.Width + 4
    End Function

    ' Mengatur posisi kontrol di kotak atas (GroupBox1).
    ' Kolom kiri berisi Id transaksi & Tanggal; kolom kanan berisi Pelanggan,
    ' Jenis pesanan (Dine In/Take Away), dan Nomor meja.
    ' Hitungan kolom dibuat relatif terhadap lebar area konten agar ikut menyesuaikan saat resize.
    Private Sub AturKotakAtas(lebarKonten As Integer)
        Dim pad As Integer = 16

        GroupBox1.Left = MARGIN_KONTEN
        GroupBox1.Top = MARGIN_KONTEN
        GroupBox1.Width = lebarKonten
        GroupBox1.Height = ATAS_ISI_GROUP + TINGGI_BARIS_ATAS * 3 + 8
        Dim dalam As Integer = GroupBox1.ClientSize.Width

        ' Kolom kiri: label di garis yang sama, input di garis yang sama.
        Dim labelKiri As Integer = pad
        Dim inputKiri As Integer = pad + 120
        Dim lebarInputKiri As Integer = Math.Max(100, dalam \ 2 - 8 - inputKiri)

        ' Kolom kanan: label mulai sekitar setengah kotak, input 162 px di kanannya.
        Dim labelKanan As Integer = dalam \ 2 + 12
        Dim inputKanan As Integer = labelKanan + 162
        Dim lebarInputKanan As Integer = Math.Max(100, dalam - pad - inputKanan)

        Label1.Left = labelKiri
        Label1.Top = ATAS_ISI_GROUP + (TINGGI_BARIS_ATAS - Label1.Height) \ 2
        TextBox1.Left = inputKiri
        TextBox1.Top = ATAS_ISI_GROUP + (TINGGI_BARIS_ATAS - TextBox1.Height) \ 2
        TextBox1.Width = lebarInputKiri

        Label2.Left = labelKiri
        Label2.Top = ATAS_ISI_GROUP + TINGGI_BARIS_ATAS + (TINGGI_BARIS_ATAS - Label2.Height) \ 2
        TextBox2.Left = inputKiri
        TextBox2.Top = ATAS_ISI_GROUP + TINGGI_BARIS_ATAS + (TINGGI_BARIS_ATAS - TextBox2.Height) \ 2
        TextBox2.Width = lebarInputKiri

        Label3.Left = labelKanan
        Label3.Top = ATAS_ISI_GROUP + (TINGGI_BARIS_ATAS - Label3.Height) \ 2
        TextBox3.Left = inputKanan
        TextBox3.Top = ATAS_ISI_GROUP + (TINGGI_BARIS_ATAS - TextBox3.Height) \ 2
        TextBox3.Width = lebarInputKanan

        Label8.Left = labelKanan
        Label8.Top = ATAS_ISI_GROUP + TINGGI_BARIS_ATAS + (TINGGI_BARIS_ATAS - Label8.Height) \ 2
        rbDineIn.Left = inputKanan
        rbDineIn.Top = ATAS_ISI_GROUP + TINGGI_BARIS_ATAS + (TINGGI_BARIS_ATAS - rbDineIn.Height) \ 2
        rbTakeAway.Left = rbDineIn.Right + 16
        rbTakeAway.Top = rbDineIn.Top

        Label9.Left = labelKanan
        Label9.Top = ATAS_ISI_GROUP + TINGGI_BARIS_ATAS * 2 + (TINGGI_BARIS_ATAS - Label9.Height) \ 2
        cbNoMeja.Left = inputKanan
        cbNoMeja.Top = ATAS_ISI_GROUP + TINGGI_BARIS_ATAS * 2 + (TINGGI_BARIS_ATAS - cbNoMeja.Height) \ 2
        ' Sisakan ruang di kanan untuk tombol Reset Meja.
        Dim lebarReset As Integer = 96
        cbNoMeja.Width = Math.Max(80, lebarInputKanan - lebarReset - 6)
        btnResetMeja.Left = cbNoMeja.Right + 6
        btnResetMeja.Top = cbNoMeja.Top
        btnResetMeja.Width = lebarReset
    End Sub

    ' Mengatur tata letak blok pembayaran di kanan bawah form.
    ' Berisi baris Total, Metode bayar, Bayar, dan Kembalian, ditambah label-nya yang rata kanan.
    ' Juga menempatkan tombol aksi (Baru/Simpan/Cetak) di kiri bawah sejajar baris Kembalian.
    ' Semua posisi dihitung dari tepi bawah area konten agar tetap menempel saat form di-resize.
    Private Sub AturBlokBawah(lebarKonten As Integer, tinggiKonten As Integer)
        Dim kananIsi As Integer = MARGIN_KONTEN + lebarKonten
        Dim kiriIsi As Integer = kananIsi - LEBAR_INPUT_BAWAH
        Dim bawah As Integer = tinggiKonten - MARGIN_KONTEN
        Dim slot As Integer = TextBox10.Height
        Dim pitch As Integer = slot + 6

        Dim yKembali As Integer = bawah - slot
        Dim yBayar As Integer = yKembali - pitch
        Dim yMetode As Integer = yBayar - pitch
        Dim yGrand As Integer = yMetode - pitch

        TextBox12.Left = kiriIsi : TextBox12.Top = yKembali : TextBox12.Width = LEBAR_INPUT_BAWAH
        TextBox11.Left = kiriIsi : TextBox11.Top = yBayar : TextBox11.Width = LEBAR_INPUT_BAWAH
        TextBox10.Left = kiriIsi : TextBox10.Top = yGrand : TextBox10.Width = LEBAR_INPUT_BAWAH
        cmbMetode.Left = kiriIsi
        cmbMetode.Top = yMetode + (slot - cmbMetode.Height) \ 2
        cmbMetode.Width = LEBAR_INPUT_BAWAH

        ' Label rata kanan ke tepi kolom label, sejajar tengah tiap baris.
        RataKananLabel(Label4, kiriIsi - 8, yGrand, slot)
        RataKananLabel(Label7, kiriIsi - 8, yMetode, slot)
        RataKananLabel(Label5, kiriIsi - 8, yBayar, slot)
        RataKananLabel(Label6, kiriIsi - 8, yKembali, slot)

        ' Tombol aksi kiri bawah: alas bawah sama dengan baris Kembalian.
        Button1.Left = MARGIN_KONTEN
        Button1.Top = bawah - Button1.Height
        Button2.Left = Button1.Right + 6
        Button2.Top = Button1.Top
        Button3.Left = Button2.Right + 6
        Button3.Top = Button1.Top
    End Sub

    ' Menempatkan sebuah label supaya rata kanan pada koordinat tertentu.
    ' Posisi vertikalnya disejajarkan tengah terhadap tinggi slot barisnya.
    ' Dipakai agar label pembayaran sejajar rapi dengan kotak input di sebelahnya.
    Private Sub RataKananLabel(lbl As Label, kanan As Integer, atasSlot As Integer, tinggiSlot As Integer)
        lbl.Left = kanan - lbl.Width
        lbl.Top = atasSlot + (tinggiSlot - lbl.Height) \ 2
    End Sub

    ' Mengatur posisi dan ukuran DataGridView1 (daftar transaksi).
    ' Grid dibuat selebar area konten, dengan tinggi menyesuaikan ruang antara kotak atas dan blok pembayaran.
    ' Lebar tiap kolom dikunci memakai ukuran asli yang sudah disimpan; kolom Sub Total diberi ruang ekstra untuk tombol.
    ' Kolom Menu dijadikan satu-satunya kolom Fill agar tidak ada celah kosong di sebelah kanan.
    Private Sub AturGrid(lebarKonten As Integer)
        Dim tinggiBaris As Integer = Math.Max(Button4.Height,
                                   Math.Max(Button5.Height, Math.Max(btnHapusKeranjang.Height, TextBox4.Height)))
        Dim barisTop As Integer = GroupBox1.Bottom + JARAK_BARIS
        Dim gridTop As Integer = barisTop + tinggiBaris + JARAK_BARIS
        ' Sisakan ruang di bawah grid untuk baris tombol qty keranjang (+ / -),
        ' supaya tombol itu tidak menimpa blok pembayaran di kanan bawah.
        Dim tinggiTombolKeranjang As Integer = Math.Max(btnTambahKeranjang.Height, btnKurangKeranjang.Height)
        Dim gridBawah As Integer = Math.Min(Button1.Top, TextBox10.Top) - JARAK_BARIS - tinggiTombolKeranjang - JARAK_BARIS

        DataGridView1.Left = MARGIN_KONTEN
        DataGridView1.Top = gridTop
        DataGridView1.Width = lebarKonten
        DataGridView1.Height = Math.Max(60, gridBawah - gridTop)

        DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None
        AturKolomTetap("Idmenu", _wId)
        AturKolomTetap("Jenis", _wJenis)
        AturKolomTetap("Jumlah", _wJumlah)
        AturKolomTetap("HargaSatuan", _wHarga)
        AturKolomTetap("SubTotal", _wSub + LebarAreaTombol())

        ' Menu = satu-satunya kolom Fill, supaya tidak ada celah di kanan.
        Dim kolomMenu As DataGridViewColumn = DataGridView1.Columns("Menu")
        kolomMenu.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        kolomMenu.MinimumWidth = 72
    End Sub

    ' Mengunci lebar satu kolom DataGridView berdasarkan namanya.
    ' Mode autoscale kolom itu dimatikan, lalu lebarnya diset ke nilai tetap yang diberikan.
    ' Dipakai supaya lebar kolom tidak ikut berubah-ubah saat grid menyesuaikan ukuran.
    Private Sub AturKolomTetap(nama As String, lebar As Integer)
        Dim kolom As DataGridViewColumn = DataGridView1.Columns(nama)
        kolom.AutoSizeMode = DataGridViewAutoSizeColumnMode.None
        kolom.Width = lebar
    End Sub

    ' Mengatur tata letak baris input menu di bawah grid.
    ' Tiap kotak input (Id, Menu, Jenis, Jumlah, Harga, Sub Total) diposisikan tepat di bawah kolom grid yang bersesuaian.
    ' Tombol "+" (masukkan menu) dan "-" (hapus baris) diletakkan rapat di tepi kanan area grid.
    ' Dipanggil ulang saat ukuran grid atau jumlah baris berubah agar tetap sejajar.
    Private Sub AturBarisInput(lebarKonten As Integer)
        If Not _kolomSiap Then Exit Sub

        Dim tinggiBaris As Integer = Math.Max(Button4.Height,
                                   Math.Max(Button5.Height, Math.Max(btnHapusKeranjang.Height, TextBox4.Height)))
        Dim barisTop As Integer = GroupBox1.Bottom + JARAK_BARIS
        Dim yTeks As Integer = barisTop + (tinggiBaris - TextBox4.Height) \ 2

        ' Lebar Menu = sisa area grid (sama dengan perhitungan kolom Fill).
        ' DisplayRectangle mengecualikan scrollbar vertikal, jadi tetap akurat.
        Dim lebarTersedia As Integer = DataGridView1.DisplayRectangle.Width -
                                       DataGridView1.RowHeadersWidth - 2
        Dim wSub As Integer = _wSub + LebarAreaTombol()
        Dim wMenu As Integer = Math.Max(72, lebarTersedia - _wId - _wJenis - _wJumlah - _wHarga - wSub)

        Dim x As Integer = MARGIN_KONTEN + 1 + DataGridView1.RowHeadersWidth
        Dim kananGrid As Integer = MARGIN_KONTEN + lebarKonten
        TextBox4.Left = x + 2 : TextBox4.Top = yTeks : TextBox4.Width = Math.Max(40, _wId - 4) : x += _wId
        TextBox5.Left = x + 2 : TextBox5.Top = yTeks : TextBox5.Width = Math.Max(40, wMenu - 4) : x += wMenu
        TextBox6.Left = x + 2 : TextBox6.Top = yTeks : TextBox6.Width = Math.Max(40, _wJenis - 4) : x += _wJenis
        TextBox7.Left = x + 2 : TextBox7.Top = yTeks : TextBox7.Width = Math.Max(40, _wJumlah - 4) : x += _wJumlah
        TextBox8.Left = x + 2 : TextBox8.Top = yTeks : TextBox8.Width = Math.Max(40, _wHarga - 4) : x += _wHarga

        btnHapusKeranjang.Left = kananGrid - btnHapusKeranjang.Width - 1
        Button5.Left = btnHapusKeranjang.Left - 2 - Button5.Width
        TextBox9.Left = x + 2
        TextBox9.Top = yTeks
        TextBox9.Width = Math.Max(40, Button5.Left - 4 - TextBox9.Left)

        Button4.Left = MARGIN_KONTEN
        Button4.Top = barisTop + (tinggiBaris - Button4.Height) \ 2
        Button5.Top = barisTop + (tinggiBaris - Button5.Height) \ 2
        btnHapusKeranjang.Top = Button5.Top
    End Sub

    ' Menempatkan tombol qty keranjang (+ / -) di bawah grid.
    ' Tombol "+" menambah jumlah (qty) baris keranjang terpilih, tombol "-" menguranginya.
    ' Keduanya diletakkan rata kiri sejajar margin konten, tepat di bawah grid.
    Private Sub AturTombolKeranjang(lebarKonten As Integer)
        btnTambahKeranjang.Left = MARGIN_KONTEN
        btnTambahKeranjang.Top = DataGridView1.Bottom + JARAK_BARIS
        btnKurangKeranjang.Left = btnTambahKeranjang.Right + 4
        btnKurangKeranjang.Top = btnTambahKeranjang.Top
    End Sub

    ' Dijalankan saat ukuran area dalam grid berubah.
    ' Perubahan ini biasanya terjadi saat scrollbar vertikal muncul atau hilang,
    ' yang membuat lebar kolom Menu ikut berubah.
    ' Baris input di bawah grid dirapikan ulang agar tetap sejajar dengan kolom grid.
    Private Sub DataGridView1_ClientSizeChanged(sender As Object, e As EventArgs) Handles DataGridView1.ClientSizeChanged
        AturBarisInput(DataGridView1.Width)
    End Sub

    ' Dijalankan saat ada baris baru ditambahkan ke grid.
    ' Kemunculan scrollbar atau perubahan tinggi grid bisa menggeser kolom,
    ' jadi baris input di bawahnya dirapikan ulang agar tetap sejajar.
    Private Sub DataGridView1_RowsAdded(sender As Object, e As DataGridViewRowsAddedEventArgs) Handles DataGridView1.RowsAdded
        AturBarisInput(DataGridView1.Width)
    End Sub

    ' Dijalankan saat ada baris dihapus dari grid.
    ' Lebar area grid berubah karena baris berkurang atau scrollbar hilang,
    ' jadi baris input dirapikan ulang agar tetap sejajar dengan kolom grid.
    Private Sub DataGridView1_RowsRemoved(sender As Object, e As DataGridViewRowsRemovedEventArgs) Handles DataGridView1.RowsRemoved
        AturBarisInput(DataGridView1.Width)
    End Sub

    ' Mengosongkan form dan menyiapkannya untuk transaksi baru.
    ' Menghapus keranjang, mereset Total/Bayar/Kembalian ke 0, dan mengatur ulang jenis pesanan, meja, serta metode bayar.
    ' Membuat ID transaksi baru lewat NextKode dengan format TRX-tanggal-urutan dari database.
    ' Bila pembuatan ID gagal, kolom ID dikosongkan dan muncul kotak pesan error.
    Private Sub ResetForm()
        _tersimpan = False
        _idTersimpan = ""
        Button3.Enabled = False          ' Cetak nonaktif sampai transaksi disimpan

        TextBox3.Clear()
        BersihBarisInput()
        DataGridView1.Rows.Clear()

        TextBox10.Text = "0"
        TextBox11.Text = "0"
        TextBox12.Text = "0"

        ' Dine In default, meja kosong, metode bayar kembali ke Tunai.
        ' Muat ulang daftar meja supaya nomor yang sudah terpakai hari ini tak muncul.
        rbDineIn.Checked = True
        MuatNomorMeja()
        cbNoMeja.SelectedIndex = -1
        cbNoMeja.Enabled = True
        If cmbMetode.Items.Count > 0 Then cmbMetode.SelectedIndex = 0
        TextBox11.ReadOnly = False
        AturJenisPesanan()
        SesuaikanPembayaran()
        HitungKembalian()
        PerbaruiStatusMetode()   ' keranjang baru dikosongkan: metode bayar terkunci

        TextBox2.Text = Date.Now.ToString("dd/MM/yyyy HH:mm")
        Try
            ' Buat kode transaksi baru: prefix TRX-tanggal-, urutan 4 digit, ambil dari database.
            TextBox1.Text = NextKode("TRX-" & Date.Today.ToString("yyyyMMdd") & "-", "transaksi", "id_transaksi", 4)
        Catch ex As Exception
            TextBox1.Text = ""
            MessageBox.Show("Gagal membuat ID transaksi: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        TextBox3.Focus()
    End Sub

    ' Mengisi ulang combo Nomor Meja dengan nomor 1..20 dikurangi nomor yang
    ' tercatat sudah terpakai hari ini di tabel meja_terpakai. Angka 1..20 tetap
    ' jadi sumbernya, jadi nomor yang dibebaskan (Reset Meja) otomatis muncul lagi.
    Private Sub MuatNomorMeja()
        Dim terpakai As DataTable = MejaTerpakaiHariIni()
        Dim dipakai As New List(Of String)()
        If terpakai IsNot Nothing Then
            For Each r As DataRow In terpakai.Rows
                dipakai.Add(r("nomor_meja").ToString())
            Next
        End If

        cbNoMeja.Items.Clear()
        For i As Integer = 1 To 20
            Dim nomor As String = i.ToString()
            If Not dipakai.Contains(nomor) Then cbNoMeja.Items.Add(nomor)
        Next
    End Sub

    ' Mengambil daftar nomor meja yang sudah terpakai pada tanggal hari ini.
    ' Dipakai oleh combo (untuk disembunyikan) dan oleh dialog Reset Meja.
    ' Bila query gagal, tampilkan pesan error dan kembalikan Nothing.
    Private Function MejaTerpakaiHariIni() As DataTable
        Try
            Return AmbilData("SELECT nomor_meja FROM meja_terpakai WHERE tanggal = CURDATE()")
        Catch ex As Exception
            MessageBox.Show("Gagal membaca daftar meja terpakai: " & ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function

    ' Membebaskan satu nomor meja hari ini: hapus penandanya dari meja_terpakai,
    ' lalu muat ulang combo supaya nomor itu bisa dipilih lagi. Tidak menyentuh data transaksi.
    Private Sub BebaskanMeja(nomor As String)
        If String.IsNullOrWhiteSpace(nomor) Then Exit Sub
        Try
            Jalankan("DELETE FROM meja_terpakai WHERE nomor_meja = @n AND tanggal = CURDATE()", P("@n", nomor))
            MuatNomorMeja()
        Catch ex As Exception
            MessageBox.Show("Gagal membebaskan meja " & nomor & ": " & ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Menangani klik tombol "Reset Meja".
    ' Membuka dialog kecil berisi daftar nomor meja yang terpakai hari ini.
    ' Pilih satu nomor lalu tekan "Bebaskan" untuk memakainya kembali.
    Private Sub btnResetMeja_Click(sender As Object, e As EventArgs) Handles btnResetMeja.Click
        Dim terpakai As DataTable = MejaTerpakaiHariIni()
        If terpakai Is Nothing Then Exit Sub
        If terpakai.Rows.Count = 0 Then
            MessageBox.Show("Tidak ada meja yang terpakai hari ini.", "Reset Meja",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Using dlg As New Form()
            dlg.Text = "Reset Meja"
            dlg.FormBorderStyle = FormBorderStyle.FixedDialog
            dlg.StartPosition = FormStartPosition.CenterParent
            dlg.MinimizeBox = False
            dlg.MaximizeBox = False
            dlg.ClientSize = New Size(220, 300)

            Dim lbl As New Label()
            lbl.Text = "Pilih nomor meja yang mau dibebaskan:"
            lbl.AutoSize = False
            lbl.SetBounds(12, 12, 196, 20)
            dlg.Controls.Add(lbl)

            Dim lst As New ListBox()
            lst.SetBounds(12, 38, 196, 208)
            For Each r As DataRow In terpakai.Rows
                lst.Items.Add(r("nomor_meja").ToString())
            Next
            If lst.Items.Count > 0 Then lst.SelectedIndex = 0
            dlg.Controls.Add(lst)

            Dim btnBebas As New Button()
            btnBebas.Text = "Bebaskan"
            btnBebas.SetBounds(12, 256, 96, 30)
            btnBebas.DialogResult = DialogResult.OK
            dlg.Controls.Add(btnBebas)

            Dim btnTutup As New Button()
            btnTutup.Text = "Tutup"
            btnTutup.SetBounds(112, 256, 96, 30)
            btnTutup.DialogResult = DialogResult.Cancel
            dlg.Controls.Add(btnTutup)

            dlg.AcceptButton = btnBebas
            dlg.CancelButton = btnTutup

            If dlg.ShowDialog(Me) = DialogResult.OK AndAlso lst.SelectedItem IsNot Nothing Then
                BebaskanMeja(lst.SelectedItem.ToString())
            End If
        End Using
    End Sub

    ' Mengosongkan baris input menu di bawah grid.
    ' Dipakai setelah menu ditambahkan ke keranjang atau saat form direset.
    ' Kolom Jumlah (TextBox7) diisi default "1" supaya kasir tak perlu ketik ulang untuk 1 porsi.
    ' Kolom Sub Total (TextBox9) dikosongkan, tetapi diisi "0".
    Private Sub BersihBarisInput()
        TextBox4.Clear()
        TextBox5.Clear()
        TextBox6.Clear()
        TextBox7.Text = "1"
        TextBox8.Clear()
        TextBox9.Text = "0"
        _stokMenu = 0
    End Sub

    ' Menangani klik tombol "..." untuk memilih menu.
    ' Membuka FormCariMenu sebagai dialog; kalau pengguna menekan OK,
    ' data menu terpilih (id, nama, jenis, harga) diisikan ke baris input.
    ' Jumlah diisi default "1" (sub total = harga x 1) dan fokus dipindah ke kolom Jumlah agar siap diubah.
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Using f As New FormCariMenu()
            If f.ShowDialog() = DialogResult.OK Then
                TextBox4.Text = f.SelectedId
                TextBox5.Text = f.SelectedNama
                TextBox6.Text = f.SelectedJenis
                TextBox8.Text = FormatRupiah(f.SelectedHarga)
                _stokMenu = f.SelectedStok
                TextBox7.Text = "1"
                TextBox9.Text = FormatRupiah(f.SelectedHarga)
                TextBox7.Focus()
            End If
        End Using
    End Sub

    ' Membatasi input kolom Jumlah agar hanya menerima angka.
    ' Tombol kontrol seperti Backspace dan Delete tetap dibiarkan,
    ' sedangkan karakter selain angka langsung ditolak (Handled = True).
    Private Sub TextBox7_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TextBox7.KeyPress
        If Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsDigit(e.KeyChar) Then e.Handled = True
    End Sub

    ' Dijalankan otomatis setiap isi kolom Jumlah berubah.
    ' Mengambil harga satuan dan jumlah, lalu menghitung sub total = jumlah x harga.
    ' Qty di luar rentang wajar (mis. paste angka raksasa) langsung ditampilkan 0
    ' agar perkalian qty x harga tidak meluap (OverflowException).
    ' Hasilnya langsung ditampilkan terformat rupiah di kolom Sub Total (TextBox9).
    Private Sub TextBox7_TextChanged(sender As Object, e As EventArgs) Handles TextBox7.TextChanged
        Dim harga As Decimal = ParseAngka(TextBox8.Text)
        Dim qty As Decimal = ParseAngka(TextBox7.Text)
        ' Qty di luar 0..1000 memang akan ditolak saat klik "+"; di sini cukup
        ' tidak dihitung supaya perkalian tak overflow dan UI tidak crash.
        If qty < 0D OrElse qty > MAX_QTY Then
            TextBox9.Text = "0"
            Return
        End If
        ' Sub total = jumlah x harga satuan, tampilkan terformat rupiah.
        TextBox9.Text = FormatRupiah(qty * harga)
    End Sub

    ' Menangani klik tombol "+" untuk menambah menu ke keranjang (grid).
    ' Memvalidasi menu sudah dipilih dan jumlah berupa angka bulat lebih dari 0.
    ' Kalau menu yang sama sudah ada di grid, jumlahnya ditambahkan; kalau belum, baris baru dibuat.
    ' Setelah itu baris input dikosongkan dan grand total dihitung ulang.
    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        If TextBox4.Text.Trim() = "" Then
            MessageBox.Show("Pilih dulu menu lewat tombol '...'.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' Validasi qty sebagai Decimal dulu, baru dikonversi ke Integer.
        ' Pengecekan batas (1..1000) mencegah OverflowException bila pengguna
        ' menempel (paste) angka sangat besar lalu menekan "+".
        Dim qtyAngka As Decimal = ParseAngka(TextBox7.Text)
        If qtyAngka < 1D OrElse qtyAngka > MAX_QTY Then
            MessageBox.Show("Jumlah harus angka bulat 1 sampai " & MAX_QTY & ".", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            TextBox7.Focus() : Exit Sub
        End If
        Dim qty As Integer = CInt(qtyAngka)

        Dim idMenu As String = TextBox4.Text.Trim()
        Dim harga As Decimal = ParseAngka(TextBox8.Text)

        ' Hitung qty menu ini yang sudah ada di keranjang (0 bila belum ada),
        ' lalu tolak bila totalnya melebihi stok yang tersedia.
        Dim qtySudah As Integer = 0
        For Each row As DataGridViewRow In DataGridView1.Rows
            If row.Cells(K_ID).Value IsNot Nothing AndAlso row.Cells(K_ID).Value.ToString() = idMenu Then
                qtySudah = CInt(row.Cells(K_QTY).Value)
                Exit For
            End If
        Next
        If (qtySudah + qty) > _stokMenu Then
            MessageBox.Show("Stok menu " & TextBox5.Text & " tinggal " & StokTersisa(_stokMenu, qtySudah) & ". Kurangi jumlahnya.", "Stok Kurang", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            TextBox7.Focus() : Exit Sub
        End If

        ' Kalau menu sama sudah ada di grid, tambahkan jumlahnya. Total per baris
        ' tetap dibatasi MAX_QTY supaya tidak bisa dilewati dengan menambah menu
        ' yang sama berulang kali.
        Dim ketemu As Boolean = False
        For Each row As DataGridViewRow In DataGridView1.Rows
            If row.Cells(K_ID).Value IsNot Nothing AndAlso row.Cells(K_ID).Value.ToString() = idMenu Then
                Dim qtyLama As Integer = CInt(row.Cells(K_QTY).Value)
                Dim qtyBaru As Integer = qtyLama + qty
                If qtyBaru > MAX_QTY Then
                    MessageBox.Show("Jumlah total untuk menu ini melebihi " & MAX_QTY & ". Kurangi atau hapus barisnya dulu.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If
                row.Cells(K_QTY).Value = qtyBaru
                ' Perbarui sub total = jumlah gabungan x harga satuan.
                row.Cells(K_SUB).Value = FormatRupiah(qtyBaru * harga)
                ' Simpan stok menu di Tag baris (dipakai tombol + / - bawah grid untuk cek batas stok).
                If row.Tag Is Nothing Then row.Tag = _stokMenu
                ketemu = True
                Exit For
            End If
        Next

        If Not ketemu Then
            ' Menu belum ada: tambahkan baris baru (id, nama, jenis, qty, harga, sub total),
            ' lalu simpan stok menu di Tag baris (dipakai tombol + / - bawah grid).
            Dim idxBaru As Integer = DataGridView1.Rows.Add(idMenu, TextBox5.Text, TextBox6.Text, qty, FormatRupiah(harga), FormatRupiah(qty * harga))
            DataGridView1.Rows(idxBaru).Tag = _stokMenu
        End If

        BersihBarisInput()
        HitungGrandTotal()
        PerbaruiStatusMetode()
    End Sub

    ' Menangani klik tombol "-" pada baris input untuk menghapus baris terpilih dari keranjang.
    ' Kalau belum ada baris yang dipilih, muncul peringatan dan proses dibatalkan.
    ' Setelah baris dihapus, grand total dihitung ulang dan status metode bayar diperbarui.
    Private Sub btnHapusKeranjang_Click(sender As Object, e As EventArgs) Handles btnHapusKeranjang.Click
        If DataGridView1.CurrentRow Is Nothing OrElse DataGridView1.CurrentRow.Index < 0 Then
            MessageBox.Show("Pilih dulu baris yang mau dihapus di tabel.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
        DataGridView1.Rows.Remove(DataGridView1.CurrentRow)
        HitungGrandTotal()
        PerbaruiStatusMetode()
    End Sub

    ' Mengambil baris keranjang yang sedang dipilih (baris aktif) di grid.
    ' Mengembalikan Nothing bila tak ada baris terpilih, supaya pemanggil bisa menampilkan peringatan.
    Private Function BarisKeranjang() As DataGridViewRow
        If DataGridView1.CurrentRow Is Nothing OrElse DataGridView1.CurrentRow.Index < 0 Then Return Nothing
        Return DataGridView1.CurrentRow
    End Function

    ' Mengubah jumlah (qty) satu baris keranjang dan menghitung ulang sub totalnya.
    ' Sub total = qty baru x harga satuan, lalu grand total dihitung ulang.
    Private Sub SetQty(row As DataGridViewRow, qtyBaru As Integer)
        row.Cells(K_QTY).Value = qtyBaru
        Dim harga As Decimal = ParseAngka(row.Cells(K_HARGA).Value.ToString())
        row.Cells(K_SUB).Value = FormatRupiah(qtyBaru * harga)
        HitungGrandTotal()
    End Sub

    ' Menangani klik tombol "+" di bawah grid: menambah qty baris keranjang terpilih sebanyak 1.
    ' Ditolak dengan popup bila qty sudah menyentuh stok menu (atau batas MAX_QTY).
    Private Sub btnTambahKeranjang_Click(sender As Object, e As EventArgs) Handles btnTambahKeranjang.Click
        Dim row As DataGridViewRow = BarisKeranjang()
        If row Is Nothing Then
            MessageBox.Show("Pilih dulu baris keranjang yang mau ditambah jumlahnya.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Dim qtyLama As Integer = CInt(row.Cells(K_QTY).Value)
        If qtyLama >= MAX_QTY Then
            MessageBox.Show("Jumlah untuk menu ini sudah mencapai batas " & MAX_QTY & ".", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' Stok menu disimpan di Tag baris; 0 bila tak diketahui (tak boleh menahan penambahan).
        Dim stok As Integer = 0
        If row.Tag IsNot Nothing Then stok = CInt(row.Tag)

        If (qtyLama + 1) > stok Then
            MessageBox.Show("Stok menu " & row.Cells(K_MENU).Value.ToString() & " tinggal " & StokTersisa(stok, qtyLama) & ". Tidak bisa ditambah.", "Stok Kurang", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        SetQty(row, qtyLama + 1)
    End Sub

    ' Menangani klik tombol "-" di bawah grid: mengurangi qty baris keranjang terpilih sebanyak 1.
    ' Berhenti di qty 1 (tidak menghapus baris); menghapus baris dilakukan lewat tombol "-" di baris input.
    Private Sub btnKurangKeranjang_Click(sender As Object, e As EventArgs) Handles btnKurangKeranjang.Click
        Dim row As DataGridViewRow = BarisKeranjang()
        If row Is Nothing Then
            MessageBox.Show("Pilih dulu baris keranjang yang mau dikurangi jumlahnya.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Dim qtyLama As Integer = CInt(row.Cells(K_QTY).Value)
        If qtyLama <= 1 Then Exit Sub
        SetQty(row, qtyLama - 1)
    End Sub

    ' Menghitung grand total dari seluruh baris di keranjang (grid).
    ' Menjumlahkan nilai kolom Sub Total tiap baris, lalu menampilkannya terformat rupiah di kolom Total (TextBox10).
    ' Setelah itu menyesuaikan pembayaran dan menghitung kembalian.
    Private Sub HitungGrandTotal()
        Dim total As Decimal = 0D
        For Each row As DataGridViewRow In DataGridView1.Rows
            ' Jumlahkan nilai Sub Total tiap baris (lewati baris yang kosong).
            If row.Cells(K_SUB).Value IsNot Nothing Then total += ParseAngka(row.Cells(K_SUB).Value.ToString())
        Next
        TextBox10.Text = FormatRupiah(total)
        SesuaikanPembayaran()
        HitungKembalian()
    End Sub

    ' Menghitung sisa stok yang masih bisa ditambahkan ke keranjang untuk satu menu.
    ' Memperhitungkan jumlah (qty) menu itu yang sudah ada di keranjang, supaya
    ' popup "stok tinggal ..." menampilkan angka yang benar. Hasil tak pernah negatif.
    Public Shared Function StokTersisa(stok As Integer, qtySudah As Integer) As Integer
        Dim sisa As Integer = stok - qtySudah
        If sisa < 0 Then sisa = 0
        Return sisa
    End Function

    ' Mengaktifkan atau menonaktifkan combobox metode bayar sesuai isi keranjang.
    ' Metode bayar hanya bisa dipilih setelah ada minimal satu menu di keranjang;
    ' selama keranjang kosong combobox dinonaktifkan (abu-abu) agar tak bisa dipilih.
    Private Sub PerbaruiStatusMetode()
        cmbMetode.Enabled = DataGridView1.Rows.Count > 0
    End Sub

    ' Mengatur status kotak Nomor Meja sesuai jenis pesanan yang dipilih.
    ' Kalau Take Away, pilihan meja dikosongkan dan dinonaktifkan karena tidak perlu meja.
    ' Kalau Dine In, kotak Nomor Meja diaktifkan kembali.
    Private Sub AturJenisPesanan()
        If rbTakeAway.Checked Then
            cbNoMeja.SelectedIndex = -1
            cbNoMeja.Enabled = False
        Else
            cbNoMeja.Enabled = True
        End If
    End Sub

    ' Dijalankan saat pilihan radio Dine In berubah status.
    ' Kalau Dine In baru terpilih, status nomor meja diatur ulang lewat AturJenisPesanan
    ' sehingga kotak meja kembali aktif.
    Private Sub rbDineIn_CheckedChanged(sender As Object, e As EventArgs) Handles rbDineIn.CheckedChanged
        If rbDineIn.Checked Then AturJenisPesanan()
    End Sub

    ' Dijalankan saat pilihan radio Take Away berubah status.
    ' Kalau Take Away baru terpilih, nomor meja dikosongkan dan dinonaktifkan
    ' lewat AturJenisPesanan.
    Private Sub rbTakeAway_CheckedChanged(sender As Object, e As EventArgs) Handles rbTakeAway.CheckedChanged
        If rbTakeAway.Checked Then AturJenisPesanan()
    End Sub

    ' Mengambil metode bayar yang sedang dipilih dalam bentuk nilai siap disimpan ke database.
    ' Pilihan combobox diseragamkan ke huruf besar lalu diterjemahkan menjadi
    ' "TUNAI" atau "QRIS".
    ' Kalau belum ada pilihan yang sah, mengembalikan string kosong.
    Private Function MetodeTerpilih() As String
        If cmbMetode.SelectedIndex < 0 OrElse cmbMetode.SelectedItem Is Nothing Then Return ""

        ' Seragamkan teks pilihan (buang spasi, jadikan huruf besar) lalu cocokkan ke nilai baku.
        Select Case cmbMetode.SelectedItem.ToString().Trim().ToUpperInvariant()
            Case "TUNAI" : Return "TUNAI"
            Case "QRIS" : Return "QRIS"
        End Select
        Return ""
    End Function

    ' Menyesuaikan kolom Bayar (TextBox11) mengikuti metode bayar yang dipilih.
    ' Untuk metode tunai, kolom Bayar bisa diisi manual (ReadOnly = False).
    ' Untuk non-tunai (QRIS), kolom Bayar otomatis diisi grand total dan dibikin ReadOnly.
    ' Memakai penanda _sedangSesuaikan agar tidak memicu perhitungan kembalian berulang.
    Private Sub SesuaikanPembayaran()
        If _sedangSesuaikan Then Exit Sub
        _sedangSesuaikan = True
        Try
            Dim metode As String = MetodeTerpilih()
            If metode = "" OrElse metode = "TUNAI" Then
                TextBox11.ReadOnly = False
            Else
                ' Non-tunai: isi otomatis uang bayar = grand total, lalu kunci kolomnya.
                TextBox11.Text = FormatRupiah(ParseAngka(TextBox10.Text))
                TextBox11.ReadOnly = True
            End If
        Finally
            _sedangSesuaikan = False
        End Try
    End Sub

    ' Dijalankan saat pilihan metode bayar di combobox berubah.
    ' Menyesuaikan isi kolom Bayar lewat SesuaikanPembayaran, menghitung ulang
    ' kembalian, lalu menampilkan popup gambar QR bila metode QRIS dipilih.
    Private Sub cmbMetode_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbMetode.SelectedIndexChanged
        SesuaikanPembayaran()
        HitungKembalian()
        If MetodeTerpilih() = "QRIS" Then TampilkanQris()
    End Sub

    ' Menampilkan popup berisi gambar QR QRIS toko saat kasir memilih QRIS.
    ' Gambar diambil dari resource yang di-embed (nama manifest "Eyala_V2.qris.jpeg");
    ' bila tidak ada, dicoba file "qris.jpeg" di sebelah program. Kalau dua-duanya
    ' gagal, muncul MessageBox ramah (aplikasi tidak crash). Dialog dibangun di
    ' kode (tanpa file Designer) dan ditutup lewat tombol Tutup.
    ' Stream, gambar, dan font dibuang di blok Finally supaya tidak bocor GDI.
    Private Sub TampilkanQris()
        Dim gambar As System.Drawing.Image = Nothing
        Dim aliran As System.IO.Stream = Nothing
        Try
            Dim asm = System.Reflection.Assembly.GetExecutingAssembly()
            aliran = asm.GetManifestResourceStream("Eyala_V2.qris.jpeg")
            If aliran IsNot Nothing Then
                gambar = System.Drawing.Image.FromStream(aliran)
            Else
                Dim path As String = System.IO.Path.Combine(Application.StartupPath, "qris.jpeg")
                If System.IO.File.Exists(path) Then gambar = System.Drawing.Image.FromFile(path)
            End If
        Catch ex As Exception
            gambar = Nothing
        End Try

        If gambar Is Nothing Then
            If aliran IsNot Nothing Then aliran.Dispose()
            MessageBox.Show("Gambar QR QRIS tidak ditemukan.", "QRIS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Bangun dialog popup: label total, gambar QR, dan tombol Tutup.
        Try
            Using dlg As New Form()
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

                ' PictureBox mengisi sisa ruang; gambar diperkecil (Zoom) agar muat tanpa distorsi.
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

                ' Font khusus label, dibuang setelah dialog ditutup.
                Using fnt As New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
                    lbl.Font = fnt
                    dlg.ShowDialog(Me)
                End Using
            End Using
        Finally
            If aliran IsNot Nothing Then aliran.Dispose()
            gambar.Dispose()
        End Try
    End Sub

    ' Membatasi input kolom Bayar agar hanya menerima angka.
    ' Tombol kontrol seperti Backspace dan Delete tetap dibiarkan,
    ' sedangkan karakter selain angka langsung ditolak (Handled = True).
    Private Sub TextBox11_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TextBox11.KeyPress
        If Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsDigit(e.KeyChar) Then e.Handled = True
    End Sub

    ' Dijalankan otomatis setiap isi kolom Bayar berubah.
    ' Setiap perubahan langsung memicu perhitungan ulang kembalian
    ' supaya angka kembalian yang sudah dibayar selalu tampil terbaru.
    Private Sub TextBox11_TextChanged(sender As Object, e As EventArgs) Handles TextBox11.TextChanged
        HitungKembalian()
    End Sub

    ' Menghitung uang kembalian dari (Bayar - Total).
    ' Kalau hasilnya negatif (bayar kurang dari total), kembalian dibuat 0 agar tidak ada angka minus.
    ' Hasil akhir ditampilkan terformat rupiah di kolom Kembalian (TextBox12).
    Private Sub HitungKembalian()
        Dim total As Decimal = ParseAngka(TextBox10.Text)
        Dim bayar As Decimal = ParseAngka(TextBox11.Text)
        Dim kembali As Decimal = bayar - total
        If kembali < 0 Then kembali = 0D
        TextBox12.Text = FormatRupiah(kembali)
    End Sub

    ' Menangani klik tombol "Baru".
    ' Cukup memanggil ResetForm untuk mengosongkan seluruh isian
    ' dan menyiapkan form untuk transaksi baru.
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ResetForm()
    End Sub

    ' Menangani klik tombol "Simpan" transaksi.
    ' Memvalidasi dulu: keranjang tidak boleh kosong, nama pelanggan, nomor meja (Dine In),
    ' metode bayar, sesi kasir, dan kecukupan uang bayar untuk tunai.
    ' Lalu menyimpan header + detail transaksi ke database dalam satu transaksi (commit/rollback),
    ' sekaligus mengurangi stok tiap menu secara atomik (ditolak bila stok tak cukup).
    ' Bila sukses, tombol Cetak diaktifkan dan struk ditawarkan untuk dicetak.
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If DataGridView1.Rows.Count = 0 Then
            MessageBox.Show("Belum ada menu di daftar transaksi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        If TextBox3.Text.Trim() = "" Then
            MessageBox.Show("Nama pelanggan harus diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            TextBox3.Focus() : Exit Sub
        End If

        ' Validasi baru: jenis pesanan, nomor meja, dan metode bayar.
        If rbDineIn.Checked AndAlso cbNoMeja.SelectedIndex < 0 Then
            MessageBox.Show("Dine In wajib memilih nomor meja.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cbNoMeja.Focus() : Exit Sub
        End If

        Dim metode As String = MetodeTerpilih()
        If metode = "" Then
            MessageBox.Show("Metode bayar wajib dipilih.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cmbMetode.Focus() : Exit Sub
        End If

        If Sesi.IdPengguna = 0 Then
            MessageBox.Show("Sesi kasir tidak ditemukan. Silakan login ulang.", "Validasi",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim total As Decimal = ParseAngka(TextBox10.Text)
        Dim bayar As Decimal = ParseAngka(TextBox11.Text)

        If metode = "TUNAI" AndAlso bayar < total Then
            MessageBox.Show("Uang bayar kurang dari grand total. Tidak bisa disimpan.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            TextBox11.Focus() : Exit Sub
        End If

        ' Non-tunai selalu dibayar pas.
        If metode <> "TUNAI" Then bayar = total
        ' Kembalian hanya berlaku untuk tunai; non-tunai dianggap 0, dan tidak boleh minus.
        Dim kembali As Decimal = If(metode = "TUNAI", bayar - total, 0D)
        If kembali < 0 Then kembali = 0D

        Dim idTrx As String = TextBox1.Text.Trim()
        Dim pelanggan As String = TextBox3.Text.Trim()
        Dim jenis As String = If(rbDineIn.Checked, "DINE IN", "TAKE AWAY")
        Dim meja As Object = DBNull.Value
        ' Isi nomor meja hanya kalau Dine In; selain itu tetap NULL di database.
        If rbDineIn.Checked AndAlso cbNoMeja.SelectedIndex >= 0 Then meja = cbNoMeja.Text.Trim()

        Dim waktu As DateTime = DateTime.Now
        Dim conn As MySqlConnection = Nothing
        Dim tr As MySqlTransaction = Nothing
        Try
            conn = BukaKoneksi()
            tr = conn.BeginTransaction()

            ' Simpan header transaksi + kolom baru.
            Using cmd As New MySqlCommand(
                "INSERT INTO transaksi " &
                "(id_transaksi, tanggal, nama_pelanggan, grand_total, bayar, kembalian, " &
                " jenis_pesanan, nomor_meja, metode_bayar, id_kasir) " &
                "VALUES (@id, @tgl, @pel, @total, @bayar, @kembali, " &
                "        @jenis, @meja, @metode, @kasir)", conn, tr)
                ' Isi tiap parameter query (aman dari SQL injection).
                cmd.Parameters.AddWithValue("@id", idTrx)
                cmd.Parameters.AddWithValue("@tgl", waktu)
                cmd.Parameters.AddWithValue("@pel", pelanggan)
                cmd.Parameters.AddWithValue("@total", total)
                cmd.Parameters.AddWithValue("@bayar", bayar)
                cmd.Parameters.AddWithValue("@kembali", kembali)
                cmd.Parameters.AddWithValue("@jenis", jenis)
                cmd.Parameters.AddWithValue("@meja", meja)
                cmd.Parameters.AddWithValue("@metode", metode)
                cmd.Parameters.AddWithValue("@kasir", Sesi.IdPengguna)
                cmd.ExecuteNonQuery()
            End Using

            ' Tandai nomor meja terpakai untuk DINE IN hari ini. INSERT IGNORE supaya
            ' dua kasir yang menyimpan meja sama tidak membuat error/duplikat.
            If jenis = "DINE IN" AndAlso meja IsNot DBNull.Value Then
                Using cmd As New MySqlCommand(
                    "INSERT IGNORE INTO meja_terpakai (nomor_meja, tanggal) VALUES (@n, CURDATE())", conn, tr)
                    cmd.Parameters.AddWithValue("@n", meja)
                    cmd.ExecuteNonQuery()
                End Using
            End If

            ' Simpan detail transaksi
            For Each row As DataGridViewRow In DataGridView1.Rows
                ' Ambil jumlah, harga satuan, dan sub total dari tiap baris keranjang.
                Dim qty As Integer = CInt(row.Cells(K_QTY).Value)
                Dim harga As Decimal = ParseAngka(row.Cells(K_HARGA).Value.ToString())
                Dim sub_ As Decimal = ParseAngka(row.Cells(K_SUB).Value.ToString())
                Using cmd As New MySqlCommand(
                    "INSERT INTO detail_transaksi (id_transaksi, id_menu, jumlah, harga_satuan, sub_total) " &
                    "VALUES (@id, @menu, @qty, @harga, @sub)", conn, tr)
                    cmd.Parameters.AddWithValue("@id", idTrx)
                    cmd.Parameters.AddWithValue("@menu", row.Cells(K_ID).Value.ToString())
                    cmd.Parameters.AddWithValue("@qty", qty)
                    cmd.Parameters.AddWithValue("@harga", harga)
                    cmd.Parameters.AddWithValue("@sub", sub_)
                    cmd.ExecuteNonQuery()
                End Using

                ' Kurangi stok menu secara atomik. Predikat "stok >= @qty" membuat
                ' pengurangan gagal (0 baris) bila stok tak cukup, sehingga dua
                ' kasir tidak bisa menjual melebihi stok. Gagal di sini melempar
                ' error yang memicu rollback seluruh transaksi.
                Using cmd As New MySqlCommand(
                    "UPDATE menu SET stok = stok - @qty WHERE id_menu = @menu AND stok >= @qty", conn, tr)
                    cmd.Parameters.AddWithValue("@qty", qty)
                    cmd.Parameters.AddWithValue("@menu", row.Cells(K_ID).Value.ToString())
                    If cmd.ExecuteNonQuery() = 0 Then
                        Throw New Exception("Stok menu tidak cukup untuk salah satu item.")
                    End If
                End Using
            Next

            ' Semua insert berhasil: simpan permanen transaksi ke database.
            tr.Commit()
            _tersimpan = True
            _idTersimpan = idTrx
            Button3.Enabled = True
            TextBox12.Text = FormatRupiah(kembali)
            TextBox2.Text = waktu.ToString("dd/MM/yyyy HH:mm")

            If MessageBox.Show("Transaksi berhasil disimpan. Cetak struk sekarang?", "Sukses",
                               MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                CetakStruk()
            End If
        Catch ex As Exception
            Try
                ' Batalkan (rollback) transaksi database bila ada error.
                If tr IsNot Nothing Then tr.Rollback()
            Catch
                ' Rollback gagal tidak boleh menutupi pesan error asli.
            End Try
            ' Tampilkan pesan error asli ke pengguna.
            MessageBox.Show("Gagal menyimpan transaksi: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            ' Bersihkan objek transaksi dan tutup koneksi, apa pun hasilnya.
            If tr IsNot Nothing Then tr.Dispose()
            If conn IsNot Nothing Then conn.Close()
        End Try
    End Sub

    ' Menangani klik tombol "Cetak".
    ' Kalau transaksi belum disimpan, muncul peringatan dan keluar lebih dulu.
    ' Kalau sudah tersimpan, struk langsung dicetak lewat CetakStruk.
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        If Not _tersimpan Then
            MessageBox.Show("Simpan dulu transaksi sebelum mencetak.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
        CetakStruk()
    End Sub

    ' Mencetak struk transaksi yang terakhir disimpan.
    ' Meneruskan ID transaksi tersimpan ke method Struk.CetakStruk,
    ' yang membaca data transaksi dari database lalu mencetaknya.
    Private Sub CetakStruk()
        Struk.CetakStruk(_idTersimpan)
    End Sub

End Class
