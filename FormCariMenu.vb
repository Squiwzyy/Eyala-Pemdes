Imports MySql.Data.MySqlClient
Imports System.Data

Public Class FormCariMenu

    ' ---------- Data menu terpilih, dibaca FormTransaksi setelah ShowDialog ----------
    Public Property SelectedId As String = ""
    Public Property SelectedNama As String = ""
    Public Property SelectedJenis As String = ""
    Public Property SelectedSatuan As String = ""
    Public Property SelectedHarga As Decimal = 0D

    ' Stok menu terpilih; dibaca FormTransaksi untuk validasi ketersediaan.
    Public Property SelectedStok As Integer = 0

    ' Menangani event Load saat Form Cari Menu pertama kali dibuka.
    ' Memanggil MuatGrid dengan kata kunci kosong sehingga semua menu ditampilkan.
    ' Efek: ListView1 langsung terisi seluruh daftar menu dari DB.
    Private Sub FormCariMenu_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        MuatGrid("")
    End Sub

    ' Memuat daftar menu ke ListView1, dengan filter opsional.
    ' Parameter q = kata kunci pencarian; jika kosong, semua menu ditampilkan.
    ' Mencari pada nama menu atau nama jenis (LIKE %q%), lalu mengisi ListView
    ' (id, nama, jenis, satuan, harga, stok); harga asli disimpan di Tag untuk
    ' dikembalikan, dan stok asli di Tag sub item Stok (index 5).
    ' Menu dengan stok 0 ditandai "HABIS" dan diberi warna merah.
    ' Efek: ListView1 terisi; menampilkan MessageBox bila query gagal.
    Private Sub MuatGrid(q As String)
        Try
            ListView1.Items.Clear()
            Dim sql As String =
                "SELECT m.id_menu, m.nama_menu, j.nama_jenis, m.satuan, m.harga, m.stok " &
                "FROM menu m JOIN jenis_menu j ON m.id_jenis = j.id_jenis "
            Dim prm As MySqlParameter = Nothing
            If q <> "" Then
                sql &= "WHERE m.nama_menu LIKE @q OR j.nama_jenis LIKE @q "
                prm = P("@q", "%" & q & "%")
            End If
            sql &= "ORDER BY m.id_menu"

            Dim dt As DataTable = AmbilData(sql, If(prm Is Nothing, New MySqlParameter() {}, New MySqlParameter() {prm}))
            For Each r As DataRow In dt.Rows
                Dim it As New ListViewItem(r("id_menu").ToString())
                it.SubItems.Add(r("nama_menu").ToString())
                it.SubItems.Add(r("nama_jenis").ToString())
                it.SubItems.Add(If(IsDBNull(r("satuan")), "", r("satuan").ToString()))
                it.SubItems.Add(FormatRupiah(Convert.ToDecimal(r("harga"))))
                Dim stok As Integer = Convert.ToInt32(r("stok"))
                ' Tampilkan "HABIS" bila stok 0, selain itu angkanya.
                it.SubItems.Add(If(stok <= 0, "HABIS", stok.ToString()))
                If stok <= 0 Then it.ForeColor = System.Drawing.Color.Firebrick
                ' Simpan harga asli (angka) di Tag untuk dikembalikan ke pemanggil.
                it.Tag = r("harga")
                ' Simpan stok asli (angka) di Tag sub item Stok untuk validasi.
                it.SubItems(5).Tag = stok
                ListView1.Items.Add(it)
            Next
        Catch ex As Exception
            MessageBox.Show("Gagal memuat daftar menu: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Menangani event TextChanged saat pengguna mengetik di kotak pencarian.
    ' Memanggil MuatGrid dengan teks yang diketik sehingga daftar tersaring langsung.
    ' Efek: ListView1 terfilter setiap ketikan (pencarian real-time).
    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged
        MuatGrid(TextBox1.Text.Trim())
    End Sub

    ' Menangani klik tombol Cari.
    ' Memanggil MuatGrid dengan teks pencarian saat ini.
    ' Efek: ListView1 disaring ulang sesuai kata kunci (alternatif selain mengetik).
    Private Sub btnCari_Click(sender As Object, e As EventArgs) Handles btnCari.Click
        MuatGrid(TextBox1.Text.Trim())
    End Sub

    ' Menangani klik dua kali pada baris ListView untuk memilih sebuah menu.
    ' Menu yang stoknya habis tidak boleh dipilih: memunculkan MessageBox dan
    ' form tetap terbuka. Kalau stok ada, mengisi properti terpilih
    ' (Id, Nama, Jenis, Satuan, Harga, Stok) lalu menutup form dengan DialogResult.OK.
    ' Efek: FormTransaksi dapat membaca menu terpilih setelah ShowDialog.
    Private Sub ListView1_DoubleClick(sender As Object, e As EventArgs) Handles ListView1.DoubleClick
        If ListView1.SelectedItems.Count = 0 Then Exit Sub
        Dim it = ListView1.SelectedItems(0)
        Dim stok As Integer = 0
        If it.SubItems(5).Tag IsNot Nothing Then stok = Convert.ToInt32(it.SubItems(5).Tag)
        ' Tolak menu yang stoknya habis.
        If stok <= 0 Then
            MessageBox.Show("Menu '" & it.SubItems(1).Text & "' stoknya habis, tidak bisa dipilih.", "Stok Habis", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        SelectedId = it.SubItems(0).Text
        SelectedNama = it.SubItems(1).Text
        SelectedJenis = it.SubItems(2).Text
        SelectedSatuan = it.SubItems(3).Text
        SelectedHarga = Convert.ToDecimal(it.Tag)
        SelectedStok = stok
        DialogResult = DialogResult.OK
        Close()
    End Sub

End Class
