Imports MySql.Data.MySqlClient
Imports System.Data

Public Class FormJenisMenu

    ' True = sedang mengubah data yang dipilih, False = mode tambah baru.
    Private _isEdit As Boolean = False

    ' Menangani event Load saat Form Jenis Menu pertama kali dibuka.
    ' Mengunci TextBox1 (ID Jenis) agar tidak bisa diketik, mengatur tata letak,
    ' memuat daftar jenis ke ListView, lalu mengosongkan form ke mode tambah.
    ' Efek: form siap dipakai; ListView terisi daftar jenis menu dari DB.
    Private Sub FormJenisMenu_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TextBox1.ReadOnly = True          ' ID Jenis tidak bisa diketik manual
        AturTataLetak()
        MuatGrid()
        ModeTambah()
    End Sub

    ' Menangani event Resize saat ukuran jendela Form Jenis Menu berubah.
    ' Memanggil AturTataLetak agar GroupBox, isian, tombol, dan ListView
    ' ikut menyesuaikan area konten.
    ' Efek: tampilan tetap rapi saat jendela diperbesar/diperkecil.
    Private Sub FormJenisMenu_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
        AturTataLetak()
    End Sub

    ' Menghitung ulang posisi & ukuran GroupBox, kolom isian, tombol, dan ListView.
    ' Dipanggil saat form dibuka dan setiap di-resize.
    ' Menata tombol Baru/Simpan/Ubah rata kanan, kolom isian melebar, dan
    ' kolom Deskripsi ListView mengisi sisa lebar.
    ' Efek: tata letak responsif; tidak ada akses database di sini.
    Private Sub AturTataLetak()
        Dim margin As Integer = 16
        Dim jarak As Integer = 6
        Dim cw As Integer = Me.ClientSize.Width
        Dim ch As Integer = Me.ClientSize.Height

        ' GroupBox "Jenis Menu" melebar mengikuti area (margin kiri/atas/kanan 16)
        GroupBox1.Left = margin
        GroupBox1.Top = margin
        GroupBox1.Width = Math.Max(320, cw - margin * 2)

        ' TextBox ID/Nama/Deskripsi melebar sampai sisi kanan GroupBox
        Dim kanan As Integer = GroupBox1.ClientSize.Width - 12
        TextBox1.Width = Math.Max(120, kanan - TextBox1.Left)
        TextBox2.Width = TextBox1.Width
        TextBox3.Width = TextBox1.Width

        ' Tombol Baru/Simpan/Ubah/Hapus rata kanan GroupBox
        btnHapus.Left = GroupBox1.Right - btnHapus.Width
        btnUbah.Left = btnHapus.Left - jarak - btnUbah.Width
        btnSimpan.Left = btnUbah.Left - jarak - btnSimpan.Width
        btBaru.Left = btnSimpan.Left - jarak - btBaru.Width
        Dim yTombol As Integer = GroupBox1.Bottom + 8
        btBaru.Top = yTombol
        btnSimpan.Top = yTombol
        btnUbah.Top = yTombol
        btnHapus.Top = yTombol

        ' ListView mengisi lebar penuh & sisa tinggi
        lvJenis.Left = margin
        lvJenis.Top = yTombol + btBaru.Height + 8
        lvJenis.Width = Math.Max(200, cw - margin * 2)
        lvJenis.Height = Math.Max(80, ch - lvJenis.Top - margin)

        ' Kolom ID & Nama tetap; Deskripsi mengisi sisa (tanpa scrollbar horizontal)
        Dim lebarTetap As Integer = ColumnHeader1.Width + ColumnHeader2.Width
        ColumnHeader3.Width = Math.Max(100, lvJenis.ClientSize.Width - lebarTetap -
                                       SystemInformation.VerticalScrollBarWidth)
    End Sub

    ' Memuat semua jenis menu ke ListView lvJenis.
    ' Menjalankan query SELECT id_jenis, nama_jenis, deskripsi dari tabel jenis_menu,
    ' lalu menambah tiap baris sebagai ListViewItem.
    ' Efek: lvJenis terisi daftar jenis; menampilkan MessageBox bila query gagal.
    Private Sub MuatGrid()
        Try
            lvJenis.Items.Clear()
            Dim dt As DataTable = AmbilData("SELECT id_jenis, nama_jenis, deskripsi FROM jenis_menu ORDER BY id_jenis")
            For Each r As DataRow In dt.Rows
                Dim it As New ListViewItem(r("id_jenis").ToString())
                it.SubItems.Add(r("nama_jenis").ToString())
                it.SubItems.Add(If(IsDBNull(r("deskripsi")), "", r("deskripsi").ToString()))
                lvJenis.Items.Add(it)
            Next
        Catch ex As Exception
            MessageBox.Show("Gagal memuat data jenis menu: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Mengembalikan form ke mode tambah (bersih / tidak sedang mengubah).
    ' Mengosongkan isian nama & deskripsi, lalu membuat ID jenis baru
    ' otomatis lewat NextKode dan memfokuskan kursor ke kolom nama.
    ' Efek: _isEdit = False; kolom ID terisi kode berikutnya atau MessageBox bila gagal.
    Private Sub ModeTambah()
        _isEdit = False
        TextBox2.Clear()
        TextBox3.Clear()
        Try
            TextBox1.Text = NextKode("JNS-", "jenis_menu", "id_jenis", 3)
        Catch ex As Exception
            TextBox1.Text = ""
            MessageBox.Show("Gagal membuat ID jenis: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        TextBox2.Focus()
    End Sub

    ' Menangani klik baris ListView untuk memilih jenis yang akan diubah.
    ' Mengisi kolom isian (id, nama, deskripsi) dari item yang diklik.
    ' Efek: _isEdit = True; form siap menyimpan perubahan.
    Private Sub lvJenis_Click(sender As Object, e As EventArgs) Handles lvJenis.Click
        If lvJenis.SelectedItems.Count = 0 Then Exit Sub
        Dim it = lvJenis.SelectedItems(0)
        _isEdit = True
        TextBox1.Text = it.SubItems(0).Text
        TextBox2.Text = it.SubItems(1).Text
        TextBox3.Text = it.SubItems(2).Text
    End Sub

    ' Menangani klik tombol Baru (sekaligus Batal/bersih).
    ' Memanggil ModeTambah untuk mengosongkan form dan membuat ID baru.
    ' Efek: form kembali ke mode tambah.
    Private Sub btBaru_Click(sender As Object, e As EventArgs) Handles btBaru.Click
        ModeTambah()
    End Sub

    ' Menangani klik tombol Simpan.
    ' Mendelegasikan validasi & penyimpanan ke SimpanData.
    ' Efek: data jenis menu ditambah/diubah bila validasi lolos.
    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        SimpanData()
    End Sub

    ' Menangani klik tombol Ubah.
    ' Memastikan dulu ada jenis terpilih (mode edit); jika belum, menampilkan
    ' MessageBox dan berhenti. Jika sudah, memanggil SimpanData.
    ' Efek: perubahan hanya bisa dilakukan pada jenis yang dipilih.
    Private Sub btnUbah_Click(sender As Object, e As EventArgs) Handles btnUbah.Click
        If Not _isEdit Then
            MessageBox.Show("Pilih dulu jenis menu di daftar yang mau diubah.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
        SimpanData()
    End Sub

    ' Menangani klik tombol Hapus.
    ' Memastikan ada jenis terpilih (mode edit), minta konfirmasi, lalu menolak
    ' hapus bila jenis itu masih dipakai oleh menu mana pun. Kalau kosong
    ' (tak ada menu yang memakai), baris jenis dihapus dari database.
    ' Efek: baris dihapus dari tabel jenis_menu bila aman; MessageBox pada tiap kondisi.
    Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
        If Not _isEdit Then
            MessageBox.Show("Pilih dulu jenis menu di daftar yang mau dihapus.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Dim id As String = TextBox1.Text.Trim()
        Dim nama As String = TextBox2.Text.Trim()

        If MessageBox.Show("Yakin hapus jenis '" & nama & "'?", "Konfirmasi",
                           MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Exit Sub

        Try
            ' Jenis yang masih dipakai menu tidak boleh dihapus (jaga integritas).
            Dim cek = AmbilData("SELECT COUNT(*) FROM menu WHERE id_jenis = @id", P("@id", id))
            If Convert.ToInt32(cek.Rows(0)(0)) > 0 Then
                MessageBox.Show("Jenis ini masih dipakai oleh menu, tidak boleh dihapus.", "Ditolak", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            Jalankan("DELETE FROM jenis_menu WHERE id_jenis = @id", P("@id", id))
            MessageBox.Show("Jenis menu berhasil dihapus.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            MuatGrid()
            ModeTambah()
        Catch ex As Exception
            MessageBox.Show("Gagal menghapus jenis menu: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Menyimpan data jenis menu: menambah baru (INSERT) atau mengubah (UPDATE).
    ' Memvalidasi nama tidak kosong dan tidak duplikat (kecuali dirinya saat diubah),
    ' lalu menjalankan query sesuai mode (_isEdit), menyegarkan ListView, dan mengosongkan form.
    ' Efek: tabel jenis_menu berubah di DB; menampilkan MessageBox sukses/gagal.
    Private Sub SimpanData()
        Dim id As String = TextBox1.Text.Trim()
        Dim nama As String = TextBox2.Text.Trim()
        Dim desk As String = TextBox3.Text.Trim()

        ' Validasi nama tidak kosong
        If nama = "" Then
            MessageBox.Show("Nama jenis tidak boleh kosong.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            TextBox2.Focus()
            Exit Sub
        End If

        Try
            ' Validasi tidak boleh duplikat (kecuali dirinya sendiri saat diubah)
            Dim cek = AmbilData("SELECT COUNT(*) FROM jenis_menu WHERE nama_jenis = @nama AND id_jenis <> @id",
                                P("@nama", nama), P("@id", id))
            If Convert.ToInt32(cek.Rows(0)(0)) > 0 Then
                MessageBox.Show("Nama jenis '" & nama & "' sudah ada. Pakai nama lain.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                TextBox2.Focus()
                Exit Sub
            End If

            If _isEdit Then
                Jalankan("UPDATE jenis_menu SET nama_jenis = @nama, deskripsi = @desk WHERE id_jenis = @id",
                         P("@nama", nama), P("@desk", desk), P("@id", id))
                MessageBox.Show("Data jenis menu berhasil diubah.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                Jalankan("INSERT INTO jenis_menu (id_jenis, nama_jenis, deskripsi) VALUES (@id, @nama, @desk)",
                         P("@id", id), P("@nama", nama), P("@desk", desk))
                MessageBox.Show("Jenis menu baru berhasil disimpan.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If

            MuatGrid()
            ModeTambah()
        Catch ex As Exception
            MessageBox.Show("Gagal menyimpan data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

End Class
