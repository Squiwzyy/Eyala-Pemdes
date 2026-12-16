Imports MySql.Data.MySqlClient
Imports System.Data

Public Class FormMenu

    ' True = sedang mengubah data yang dipilih, False = mode tambah baru.
    Private _isEdit As Boolean = False

    ' Ambang stok dianggap menipis; baris ListView ditandai bila stok <= nilai ini.
    Private Const STOK_MENIPIS As Integer = 5

    ' Menangani event Load saat Form Menu pertama kali dibuka.
    ' Mengunci TextBox1 (ID Menu) agar tidak bisa diketik, mengatur tata letak,
    ' mengisi ComboBox jenis dari tabel jenis_menu, memuat daftar menu ke ListView,
    ' lalu mengosongkan form ke mode tambah.
    ' Efek: form siap dipakai; ListView terisi daftar menu dari DB.
    Private Sub FormMenu_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TextBox1.ReadOnly = True          ' ID Menu tidak bisa diketik manual
        TextBox5.MaxLength = 6            ' Stok maksimal 6 digit
        AturTataLetak()
        IsiComboJenis()
        MuatGrid()
        ModeTambah()
    End Sub

    ' Menangani event Resize saat ukuran jendela Form Menu berubah.
    ' Memanggil AturTataLetak agar tombol, GroupBox, kolom isian, dan ListView
    ' ikut menyesuaikan area konten.
    ' Efek: tampilan tetap rapi saat jendela diperbesar/diperkecil.
    Private Sub FormMenu_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
        AturTataLetak()
    End Sub

    ' Menghitung ulang posisi & ukuran tombol, GroupBox, kolom isian, dan ListView.
    ' Dipanggil saat form dibuka dan setiap di-resize.
    ' Menata tombol 2x2 di kanan, GroupBox isian melebar, kolom Nama Menu mengisi sisa,
    ' dan ListView mengisi lebar penuh & sisa tinggi.
    ' Efek: tata letak responsif; tidak ada akses database di sini.
    Private Sub AturTataLetak()
        Dim margin As Integer = 16
        Dim jarak As Integer = 8
        Dim cw As Integer = Me.ClientSize.Width
        Dim ch As Integer = Me.ClientSize.Height

        ' Tombol 2 x 2 menempel tepi kanan
        btnUbah.Left = cw - margin - btnUbah.Width
        btnHapus.Left = btnUbah.Left
        btnBaru.Left = btnUbah.Left - jarak - btnBaru.Width
        btnSimpan.Left = btnBaru.Left

        ' GroupBox isian melebar, berhenti sebelum kolom tombol
        GroupBox1.Left = margin
        GroupBox1.Top = margin
        GroupBox1.Width = Math.Max(320, btnBaru.Left - jarak - margin)

        ' TextBox Nama Menu melebar sampai sisi kanan GroupBox
        Dim kanan As Integer = GroupBox1.ClientSize.Width - 12
        TextBox2.Width = Math.Max(120, kanan - TextBox2.Left)

        ' Satuan & Harga tetap 2 kolom kanan, ikut bergeser ke kanan
        Dim kiriMin As Integer = ComboBox1.Right + 8
        TextBox3.Left = Math.Max(kiriMin, kanan - TextBox3.Width)
        TextBox4.Left = TextBox3.Left
        Label4.Left = Math.Max(kiriMin, TextBox3.Left - Label4.Width - 6)
        Label5.Left = Math.Max(kiriMin, TextBox4.Left - Label5.Width - 6)

        ' Stok di baris ketiga kolom kanan (di bawah Harga).
        TextBox5.Left = TextBox4.Left
        TextBox5.Top = TextBox2.Top + TextBox2.Height + 10
        Label6.Left = Math.Max(kiriMin, TextBox5.Left - Label6.Width - 6)
        Label6.Top = TextBox5.Top + (TextBox5.Height - Label6.Height) \ 2

        ' ListView mengisi lebar penuh & sisa tinggi
        ListView1.Left = margin
        ListView1.Top = Math.Max(GroupBox1.Bottom, btnHapus.Bottom) + 8
        ListView1.Width = Math.Max(200, cw - margin * 2)
        ListView1.Height = Math.Max(80, ch - ListView1.Top - margin)

        ' Kolom Nama Menu mengisi sisa; kolom lain lebar tetap (tanpa scrollbar horizontal)
        Dim lebarTetap As Integer = ColumnHeader1.Width + ColumnHeader2.Width +
                                    ColumnHeader4.Width + ColumnHeader5.Width +
                                    ColumnHeader6.Width
        ColumnHeader3.Width = Math.Max(100, ListView1.ClientSize.Width - lebarTetap -
                                       SystemInformation.VerticalScrollBarWidth)
    End Sub

    ' Mengisi dropdown (ComboBox1) dengan daftar jenis menu.
    ' Mengambil id_jenis & nama_jenis dari tabel jenis_menu lewat AmbilData,
    ' lalu memasangnya sebagai DataSource (DisplayMember = nama, ValueMember = id).
    ' Efek: pilihan jenis tersedia di form; menampilkan MessageBox bila query gagal.
    Private Sub IsiComboJenis()
        Try
            Dim dt As DataTable = AmbilData("SELECT id_jenis, nama_jenis FROM jenis_menu ORDER BY nama_jenis")
            ComboBox1.DataSource = dt
            ComboBox1.DisplayMember = "nama_jenis"
            ComboBox1.ValueMember = "id_jenis"
            ComboBox1.SelectedIndex = -1
        Catch ex As Exception
            MessageBox.Show("Gagal memuat data jenis menu: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Memuat semua data menu ke ListView1.
    ' Menjalankan query JOIN tabel menu dengan jenis_menu, lalu menambah tiap
    ' baris sebagai ListViewItem (id, jenis, nama, satuan, harga, stok).
    ' id_jenis disimpan di Tag tiap item agar bisa dipakai saat mode edit.
    ' Baris dengan stok menipis (<= STOK_MENIPIS) diberi warna merah.
    ' Efek: ListView1 berisi daftar menu; menampilkan MessageBox bila query gagal.
    Private Sub MuatGrid()
        Try
            ListView1.Items.Clear()
            Dim sql As String =
                "SELECT m.id_menu, j.nama_jenis, m.nama_menu, m.satuan, m.harga, m.stok, m.id_jenis " &
                "FROM menu m JOIN jenis_menu j ON m.id_jenis = j.id_jenis ORDER BY m.id_menu"
            Dim dt As DataTable = AmbilData(sql)
            For Each r As DataRow In dt.Rows
                Dim it As New ListViewItem(r("id_menu").ToString())
                it.SubItems.Add(r("nama_jenis").ToString())
                it.SubItems.Add(r("nama_menu").ToString())
                it.SubItems.Add(If(IsDBNull(r("satuan")), "", r("satuan").ToString()))
                it.SubItems.Add(FormatRupiah(Convert.ToDecimal(r("harga"))))
                Dim stok As Integer = Convert.ToInt32(r("stok"))
                it.SubItems.Add(stok.ToString())
                ' Tandai stok menipis dengan warna teks merah agar mudah terlihat.
                If stok <= STOK_MENIPIS Then it.ForeColor = System.Drawing.Color.Firebrick
                it.Tag = r("id_jenis").ToString()   ' simpan id_jenis asli untuk edit
                ListView1.Items.Add(it)
            Next
        Catch ex As Exception
            MessageBox.Show("Gagal memuat data menu: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Mengembalikan form ke mode tambah (bersih / tidak sedang mengubah).
    ' Mengosongkan isian nama/satuan/harga dan mereset ComboBox,
    ' lalu membuat ID menu baru otomatis lewat NextKode.
    ' Efek: _isEdit = False; kolom ID terisi kode berikutnya atau MessageBox bila gagal.
    Private Sub ModeTambah()
        _isEdit = False
        TextBox2.Clear()
        TextBox3.Clear()
        TextBox4.Clear()
        TextBox5.Text = "0"
        ComboBox1.SelectedIndex = -1
        Try
            ' Ambil kode ID berikutnya (format M-xxx) dari DB.
            TextBox1.Text = NextKode("M-", "menu", "id_menu", 3)
        Catch ex As Exception
            TextBox1.Text = ""
            MessageBox.Show("Gagal membuat ID menu: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Menangani klik baris ListView untuk memilih menu yang akan diubah.
    ' Mengisi kolom-kolom isian dari item yang diklik (id, nama, satuan, harga)
    ' dan menyeleksi jenis yang sesuai; harga diubah dari format rupiah ke angka polos.
    ' Efek: _isEdit = True; form siap menyimpan perubahan.
    Private Sub ListView1_Click(sender As Object, e As EventArgs) Handles ListView1.Click
        If ListView1.SelectedItems.Count = 0 Then Exit Sub
        Dim it = ListView1.SelectedItems(0)
        _isEdit = True
        TextBox1.Text = it.SubItems(0).Text
        TextBox2.Text = it.SubItems(2).Text
        TextBox3.Text = it.SubItems(3).Text
        ' Harga di ListView berformat rupiah; ubah balik ke angka polos.
        TextBox4.Text = ParseAngka(it.SubItems(4).Text).ToString("0")
        TextBox5.Text = it.SubItems(5).Text
        ComboBox1.SelectedValue = it.Tag
    End Sub

    ' Menangani penekanan tombol di kolom harga (TextBox4).
    ' Hanya menerima angka dan tombol kontrol; karakter lain dibatalkan.
    ' Efek: kolom harga tidak bisa diisi huruf/simbol.
    Private Sub TextBox4_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TextBox4.KeyPress
        ' Boleh angka & tombol kontrol (Backspace, dll); karakter lain dibatalkan.
        If Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsDigit(e.KeyChar) Then e.Handled = True
    End Sub

    ' Menangani penekanan tombol di kolom Stok (TextBox5).
    ' Hanya menerima angka dan tombol kontrol; karakter lain dibatalkan.
    ' Efek: kolom stok tidak bisa diisi huruf/simbol.
    Private Sub TextBox5_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TextBox5.KeyPress
        If Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsDigit(e.KeyChar) Then e.Handled = True
    End Sub

    ' Menangani klik tombol Baru (sekaligus berfungsi sebagai Batal/bersih).
    ' Memanggil ModeTambah untuk mengosongkan form dan membuat ID baru.
    ' Efek: form kembali ke mode tambah.
    Private Sub btnBaru_Click(sender As Object, e As EventArgs) Handles btnBaru.Click
        ModeTambah()
    End Sub

    ' Menangani klik tombol Simpan.
    ' Mendelegasikan proses validasi & penyimpanan ke SimpanData.
    ' Efek: data menu ditambah/diubah bila validasi lolos.
    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        SimpanData()
    End Sub

    ' Menangani klik tombol Ubah.
    ' Memastikan dulu ada baris menu yang dipilih (mode edit); jika belum,
    ' menampilkan MessageBox dan berhenti. Jika sudah, memanggil SimpanData.
    ' Efek: perubahan data hanya bisa dilakukan pada menu yang dipilih.
    Private Sub btnUbah_Click(sender As Object, e As EventArgs) Handles btnUbah.Click
        If Not _isEdit Then
            MessageBox.Show("Pilih dulu menu di daftar yang mau diubah.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
        SimpanData()
    End Sub

    ' Menangani klik tombol Hapus.
    ' Memastikan ada menu terpilih, meminta konfirmasi, lalu mengecek apakah
    ' menu masih dipakai di transaksi sebelum menghapusnya dari tabel menu.
    ' Efek: baris dihapus dari DB bila aman; MessageBox muncul pada tiap kondisi
    ' (belum pilih, batal konfirmasi, sedang dipakai, sukses, atau error).
    Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
        If Not _isEdit Then
            MessageBox.Show("Pilih dulu menu di daftar yang mau dihapus.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Dim id As String = TextBox1.Text.Trim()
        Dim nama As String = TextBox2.Text.Trim()

        If MessageBox.Show("Yakin hapus menu '" & nama & "'?", "Konfirmasi",
                           MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Exit Sub

        Try
            ' Menu yang sudah dipakai di transaksi tidak boleh dihapus
            Dim cek = AmbilData("SELECT COUNT(*) FROM detail_transaksi WHERE id_menu = @id", P("@id", id))
            If Convert.ToInt32(cek.Rows(0)(0)) > 0 Then
                MessageBox.Show("Menu ini sudah dipakai di transaksi, tidak boleh dihapus.", "Ditolak", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            Jalankan("DELETE FROM menu WHERE id_menu = @id", P("@id", id))
            MessageBox.Show("Menu berhasil dihapus.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            MuatGrid()
            ModeTambah()
        Catch ex As Exception
            MessageBox.Show("Gagal menghapus menu: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Menyimpan data menu: menambah baru (INSERT) atau mengubah (UPDATE).
    ' Mula-mula memvalidasi nama, jenis, dan harga, lalu menolak nama menu yang
    ' sudah ada (walau harga/jenis berbeda); lalu menjalankan query sesuai mode
    ' (_isEdit), menyegarkan ListView, dan mengosongkan form.
    ' Efek: tabel menu berubah di DB; menampilkan MessageBox sukses/gagal.
    Private Sub SimpanData()
        Dim id As String = TextBox1.Text.Trim()
        Dim nama As String = TextBox2.Text.Trim()
        Dim satuan As String = TextBox3.Text.Trim()
        Dim harga As Decimal = ParseAngka(TextBox4.Text)
        ' Stok dibaca sebagai Decimal dulu lalu dibatasi, supaya paste angka
        ' raksasa tidak meluap saat dikonversi ke Integer.
        Dim stokAngka As Decimal = ParseAngka(TextBox5.Text)

        ' Validasi
        If nama = "" Then
            MessageBox.Show("Nama menu tidak boleh kosong.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            TextBox2.Focus() : Exit Sub
        End If
        If ComboBox1.SelectedValue Is Nothing OrElse ComboBox1.SelectedIndex < 0 Then
            MessageBox.Show("Jenis menu harus dipilih.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            ComboBox1.Focus() : Exit Sub
        End If
        If harga <= 0 Then
            MessageBox.Show("Harga harus angka lebih dari 0.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            TextBox4.Focus() : Exit Sub
        End If
        If stokAngka < 0D OrElse stokAngka > 999999D Then
            MessageBox.Show("Stok harus angka bulat 0 sampai 999999.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            TextBox5.Focus() : Exit Sub
        End If
        Dim stok As Integer = CInt(stokAngka)

        Dim idJenis As String = ComboBox1.SelectedValue.ToString()

        Try
            ' Nama menu harus unik: tolak bila sudah ada menu lain dengan nama sama,
            ' meskipun harga dan jenisnya berbeda. Saat mengubah, dirinya sendiri
            ' diabaikan (id_menu <> @id).
            Dim cek = AmbilData("SELECT COUNT(*) FROM menu WHERE nama_menu = @nama AND id_menu <> @id",
                                P("@nama", nama), P("@id", id))
            If Convert.ToInt32(cek.Rows(0)(0)) > 0 Then
                MessageBox.Show("Nama menu '" & nama & "' sudah ada. Pakai nama lain.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                TextBox2.Focus()
                Exit Sub
            End If

            If _isEdit Then
                Jalankan("UPDATE menu SET nama_menu = @nama, id_jenis = @jenis, satuan = @satuan, harga = @harga, stok = @stok WHERE id_menu = @id",
                         P("@nama", nama), P("@jenis", idJenis), P("@satuan", satuan), P("@harga", harga), P("@stok", stok), P("@id", id))
                MessageBox.Show("Data menu berhasil diubah.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                Jalankan("INSERT INTO menu (id_menu, nama_menu, id_jenis, satuan, harga, stok) VALUES (@id, @nama, @jenis, @satuan, @harga, @stok)",
                         P("@id", id), P("@nama", nama), P("@jenis", idJenis), P("@satuan", satuan), P("@harga", harga), P("@stok", stok))
                MessageBox.Show("Menu baru berhasil disimpan.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If

            MuatGrid()
            ModeTambah()
        Catch ex As Exception
            MessageBox.Show("Gagal menyimpan menu: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

End Class
