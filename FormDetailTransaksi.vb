Imports System.Data

Public Class FormDetailTransaksi

    Private _idTransaksi As String = ""

    ' Menyiapkan form detail untuk satu id transaksi tertentu.
    ' Dipanggil pemanggil (FormLaporan atau tes) SEBELUM ShowDialog.
    ' Menyimpan id transaksi, menyiapkan kolom grid, lalu memuat
    ' header dan rincian transaksi dari database ke kontrol-kontrol form.
    Public Sub Tampilkan(idTransaksi As String)
        _idTransaksi = idTransaksi
        SiapkanKolom()
        MuatDetail()
    End Sub

    ' Dipanggil otomatis saat form detail transaksi dibuka.
    ' Menyiapkan kolom grid rincian sebagai pengaman bila belum dibuat.
    ' Bila form tampil tanpa id transaksi, label Kembalian disembunyikan
    ' sebagai default (Load ini berjalan setelah Tampilkan).
    Private Sub FormDetailTransaksi_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        SiapkanKolom()
        ' Tampilkan() dipanggil SEBELUM ShowDialog, jadi MuatDetail() sudah
        ' mengatur visibilitas Kembalian sesuai TUNAI. Hanya sembunyikan sebagai
        ' default bila form tampil tanpa id (Load ini jalan setelah Tampilkan).
        If _idTransaksi = "" Then
            lblKembalianL.Visible = False
            lblKembalian.Visible = False
        End If
    End Sub

    ' Menyiapkan kolom-kolom grid rincian transaksi (Menu, Qty, Harga, Subtotal).
    ' Dibuat sekali saja; bila kolom sudah ada, method langsung keluar (Return).
    ' Kolom Qty, Harga, dan Subtotal diatur rata kanan supaya angka rapi.
    Private Sub SiapkanKolom()
        ' Kolom sudah pernah dibuat, jadi tidak perlu dibuat ulang.
        If dgvDetail.Columns.Count > 0 Then Return
        dgvDetail.Columns.Clear()
        dgvDetail.Columns.Add("cMenu", "Menu")
        dgvDetail.Columns.Add("cQty", "Qty")
        dgvDetail.Columns.Add("cHarga", "Harga")
        dgvDetail.Columns.Add("cSub", "Subtotal")
        dgvDetail.Columns("cQty").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        dgvDetail.Columns("cHarga").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        dgvDetail.Columns("cSub").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
    End Sub

    ' Memuat data satu transaksi dari database ke form detail.
    ' Query pertama mengambil header transaksi (tanggal, pelanggan, kasir,
    ' metode bayar, grand total, dan seterusnya) ber-join dengan tabel pengguna.
    ' Query kedua mengambil rincian item yang nanti mengisi grid detail.
    ' Bila transaksi tidak ditemukan, muncul pesan dan method berhenti.
    Private Sub MuatDetail()
        Try
            ' Query header transaksi + data kasir yang menanganinya.
            Dim dtHeader = AmbilData(
                "SELECT t.id_transaksi, t.tanggal, t.nama_pelanggan, t.grand_total, t.bayar, t.kembalian, " &
                "       t.jenis_pesanan, t.nomor_meja, t.metode_bayar, p.nama_lengkap, p.username " &
                "FROM transaksi t LEFT JOIN pengguna p ON p.id_pengguna = t.id_kasir " &
                "WHERE t.id_transaksi = @id", P("@id", _idTransaksi))

            If dtHeader.Rows.Count = 0 Then
                MessageBox.Show("Transaksi tidak ditemukan.", "Info",
                                MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            Dim r As DataRow = dtHeader.Rows(0)
            lblNo.Text = r("id_transaksi").ToString()
            lblTanggal.Text = Convert.ToDateTime(r("tanggal")).ToString("dd-MM-yyyy HH:mm")
            lblPelanggan.Text = r("nama_pelanggan").ToString()

            Dim jenis As String = r("jenis_pesanan").ToString()
            Dim meja As String = If(IsDBNull(r("nomor_meja")), "", r("nomor_meja").ToString().Trim())
            If jenis = "DINE IN" AndAlso meja <> "" Then
                lblPesanan.Text = "Dine In, Meja " & meja
            ElseIf jenis = "DINE IN" Then
                lblPesanan.Text = "Dine In"
            Else
                lblPesanan.Text = "Take Away"
            End If

            Dim kasir As String = ""
            If Not IsDBNull(r("nama_lengkap")) Then kasir = r("nama_lengkap").ToString().Trim()
            If kasir = "" AndAlso Not IsDBNull(r("username")) Then kasir = r("username").ToString().Trim()
            lblKasir.Text = kasir

            Dim metode As String = r("metode_bayar").ToString()
            lblMetode.Text = metode

            ' Query rincian item + nama menu (join ke tabel menu).
            Dim dtDetail = AmbilData(
                "SELECT m.nama_menu, d.jumlah, d.harga_satuan, d.sub_total " &
                "FROM detail_transaksi d INNER JOIN menu m ON m.id_menu = d.id_menu " &
                "WHERE d.id_transaksi = @id ORDER BY d.id_detail", P("@id", _idTransaksi))

            ' Rincian item masuk ke grid; total kuantitas dihitung sekalian.
            dgvDetail.Rows.Clear()
            Dim totalQty As Integer = 0
            For Each d As DataRow In dtDetail.Rows
                Dim qty As Integer = Convert.ToInt32(d("jumlah"))
                totalQty += qty
                dgvDetail.Rows.Add(
                    d("nama_menu").ToString(),
                    qty,
                    FormatRupiah(Convert.ToDecimal(d("harga_satuan"))),
                    FormatRupiah(Convert.ToDecimal(d("sub_total"))))
            Next

            lblJumlahItem.Text = totalQty.ToString()
            lblGrandTotal.Text = "Rp " & FormatRupiah(Convert.ToDecimal(r("grand_total")))
            lblBayar.Text = "Rp " & FormatRupiah(Convert.ToDecimal(r("bayar")))

            ' Kembalian hanya relevan untuk pembayaran TUNAI.
            Dim tunai As Boolean = (metode = "TUNAI")
            lblKembalianL.Visible = tunai
            lblKembalian.Visible = tunai
            lblKembalian.Text = "Rp " & FormatRupiah(Convert.ToDecimal(r("kembalian")))
        Catch ex As Exception
            MessageBox.Show("Gagal memuat detail transaksi: " & ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Menangani klik tombol Cetak Ulang.
    ' Mencetak ulang struk transaksi yang sedang dibuka dengan memanggil
    ' Struk.CetakStruk(idTransaksi); hasilnya berupa preview atau cetak
    ' langsung sesuai pengaturan CETAK_LANGSUNG.
    Private Sub btnCetakUlang_Click(sender As Object, e As EventArgs) Handles btnCetakUlang.Click
        Struk.CetakStruk(_idTransaksi)
    End Sub

    ' Menangani klik tombol Tutup.
    ' Menutup form detail transaksi dan kembali ke form pemanggil.
    ' Tidak mengubah data apa pun di database.
    Private Sub btnTutup_Click(sender As Object, e As EventArgs) Handles btnTutup.Click
        Me.Close()
    End Sub

End Class