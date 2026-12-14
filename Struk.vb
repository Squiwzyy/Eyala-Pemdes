Imports System.Collections.Generic
Imports System.Data
Imports System.Drawing.Printing

' Logika struk yang dipakai bersama FormTransaksi & FormDetailTransaksi.
Public Module Struk

    Private _barisCetak As New List(Of String)()
    Private _barisMulai As Integer = 0

    ' Menyusun daftar baris struk (teks fixed-width) untuk satu transaksi.
    ' Mengambil header transaksi dan rincian itemnya dari database, lalu
    ' diserahkan ke SusunBarisStruk untuk diformat per baris.
    ' Bila transaksi tidak ada di database, dikembalikan list kosong.
    Public Function BarisStruk(idTransaksi As String) As List(Of String)
        ' Query header transaksi + data kasir.
        Dim dtHeader = AmbilData(
            "SELECT t.id_transaksi, t.tanggal, t.nama_pelanggan, t.grand_total, t.bayar, t.kembalian, " &
            "       t.jenis_pesanan, t.nomor_meja, t.metode_bayar, p.nama_lengkap, p.username " &
            "FROM transaksi t LEFT JOIN pengguna p ON p.id_pengguna = t.id_kasir " &
            "WHERE t.id_transaksi = @id", P("@id", idTransaksi))
        If dtHeader.Rows.Count = 0 Then Return New List(Of String)()

        ' Query rincian item transaksi (join menu untuk nama menunya).
        Dim dtDetail = AmbilData(
            "SELECT m.nama_menu, d.jumlah, d.harga_satuan, d.sub_total " &
            "FROM detail_transaksi d INNER JOIN menu m ON m.id_menu = d.id_menu " &
            "WHERE d.id_transaksi = @id ORDER BY d.id_detail", P("@id", idTransaksi))

        Return SusunBarisStruk(dtHeader.Rows(0), dtDetail)
    End Function

    ' Mencetak (atau menampilkan pratinjau) struk satu transaksi.
    ' Bila id kosong atau data tidak ada di database, muncul pesan dan batal.
    ' Menyiapkan PrintDocument, mengatur ukuran kertas, lalu mencetak
    ' langsung atau menampilkan preview sesuai Pengaturan.CETAK_LANGSUNG.
    Public Sub CetakStruk(idTransaksi As String)
        If String.IsNullOrEmpty(idTransaksi) Then
            MessageBox.Show("Belum ada transaksi tersimpan untuk dicetak.", "Info",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Try
            _barisCetak = BarisStruk(idTransaksi)
            If _barisCetak.Count = 0 Then
                MessageBox.Show("Data transaksi tidak ditemukan di database.", "Info",
                                MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            _barisMulai = 0

            Using pd As New PrintDocument()
                pd.DocumentName = "Struk " & idTransaksi
                AturKertas(pd, _barisCetak.Count)
                AddHandler pd.BeginPrint, AddressOf Cetak_BeginPrint
                AddHandler pd.PrintPage, AddressOf Cetak_PrintPage

                ' Kalau CETAK_LANGSUNG aktif, cetak langsung; kalau tidak, tampilkan preview.
                If Pengaturan.CETAK_LANGSUNG Then
                    pd.Print()
                Else
                    Using prev As New PrintPreviewDialog()
                        prev.Document = pd
                        prev.Width = 800
                        prev.Height = 700
                        prev.ShowDialog()
                    End Using
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal mencetak: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ---------- Dipindah verbatim dari FormTransaksi.vb ----------

    ' Mengatur ukuran kertas struk pada PrintDocument.
    ' Lebar dari Pengaturan.LEBAR_KERTAS_MM (mm dikonversi ke satuan PaperSize).
    ' Tinggi mengikuti jumlah baris struk supaya tidak menyisakan ruang kosong
    ' panjang: tinggi = margin + jumlah baris x tinggi satu baris (satuan 1/100 inci).
    Private Sub AturKertas(pd As PrintDocument, jumlahBaris As Integer)
        Const MARGIN As Integer = 2

        ' Konversi lebar mm ke satuan PaperSize (1 inch = 100 satuan).
        Dim lebarKertas As Integer = CInt(Pengaturan.LEBAR_KERTAS_MM * 100 / 25.4)

        ' Ukur tinggi 1 baris: tinggi font Consolas 9pt (px layar) dikonversi ke
        ' satuan 1/100 inci, ditambah 1 sebagai jarak antar baris.
        Dim tinggiBaris As Integer
        Using bmp As New Bitmap(1, 1)
            Using g As Graphics = Graphics.FromImage(bmp)
                Using f As New Font("Consolas", 9.0F)
                    tinggiBaris = CInt(Math.Ceiling(f.GetHeight(g) * 100.0 / g.DpiY)) + 1
                End Using
            End Using
        End Using

        ' Tinggi kertas = margin atas+bawah + semua baris + sedikit kelonggaran.
        Dim tinggi As Integer = MARGIN * 2 + jumlahBaris * tinggiBaris + 4
        If tinggi < 200 Then tinggi = 200

        pd.DefaultPageSettings.Landscape = False
        pd.DefaultPageSettings.Margins = New Margins(MARGIN, MARGIN, MARGIN, MARGIN)
        pd.DefaultPageSettings.PaperSize = New PaperSize("Struk", lebarKertas, tinggi)
    End Sub

    ' Handler event BeginPrint milik PrintDocument saat struk dicetak.
    ' Mengembalikan posisi baris struk (_barisMulai) ke 0.
    ' Jadi pencetakan selalu dimulai lagi dari baris paling atas struk.
    Private Sub Cetak_BeginPrint(sender As Object, e As PrintEventArgs)
        _barisMulai = 0
    End Sub

    ' Handler event PrintPage: menggambar baris-baris struk ke halaman cetak.
    ' Dipakai font Consolas (monospace) supaya kolom teks tetap sejajar.
    ' Bila baris tidak muat lagi di halaman, HasMorePages di-set True
    ' sehingga sisa baris dilanjutkan ke halaman berikutnya.
    Private Sub Cetak_PrintPage(sender As Object, e As PrintPageEventArgs)
        Using f As New Font("Consolas", 9.0F)
            Dim x As Single = e.MarginBounds.Left
            Dim y As Single = e.MarginBounds.Top
            ' Tinggi satu baris teks ditambah 1 px jarak antar baris.
            Dim lh As Single = f.GetHeight(e.Graphics) + 1

            Do While _barisMulai < _barisCetak.Count
                If y + lh > e.MarginBounds.Bottom Then
                    e.HasMorePages = True
                    Return
                End If
                e.Graphics.DrawString(_barisCetak(_barisMulai), f, Brushes.Black, x, y)
                y += lh
                _barisMulai += 1
            Loop

            e.HasMorePages = False
        End Using
    End Sub

    ' Menyusun seluruh baris struk dari data header dan rincian.
    ' Urutannya: nama toko, info transaksi, daftar item, total, pembayaran,
    ' lalu footer toko. Tiap baris dirapikan/dipotong sesuai lebar struk
    ' memakai helper Potong, Tengah, dan RataKanan.
    Private Function SusunBarisStruk(header As DataRow, detail As DataTable) As List(Of String)
        Dim lebar As Integer = Pengaturan.LEBAR_STRUK
        Dim baris As New List(Of String)()

        baris.Add(Tengah(Pengaturan.NAMA_TOKO & " - " & Pengaturan.CABANG, lebar))
        baris.Add(New String("-"c, lebar))
        baris.Add(BarisInfo("No", header("id_transaksi").ToString().Trim()))
        baris.Add(BarisInfo("Date", Convert.ToDateTime(header("tanggal")).ToString("dd-MM-yyyy HH:mm")))
        baris.Add(BarisInfo("Info", header("nama_pelanggan").ToString().Trim()))

        Dim jenis As String = header("jenis_pesanan").ToString().Trim().ToUpperInvariant()
        If jenis = "DINE IN" Then
            Dim meja As String = If(IsDBNull(header("nomor_meja")), "-", header("nomor_meja").ToString().Trim())
            baris.Add(BarisInfo("Table", meja))
        End If
        baris.Add(BarisInfo("Purpose", jenis))

        Dim kasir As String = ""
        If Not IsDBNull(header("nama_lengkap")) Then kasir = header("nama_lengkap").ToString().Trim()
        If kasir = "" AndAlso Not IsDBNull(header("username")) Then kasir = header("username").ToString().Trim()
        baris.Add(BarisInfo("Cashier", kasir))
        baris.Add(New String("-"c, lebar))

        Dim totalQty As Integer = 0
        For Each r As DataRow In detail.Rows
            Dim namaMenu As String = Potong(r("nama_menu").ToString().Trim(), lebar)
            baris.Add(namaMenu)

            Dim qty As Integer = Convert.ToInt32(r("jumlah"))
            Dim harga As Decimal = Convert.ToDecimal(r("harga_satuan"))
            Dim subTotal As Decimal = Convert.ToDecimal(r("sub_total"))
            totalQty += qty

            ' Susun "qty x @harga" di kiri dan subtotal di kanan; bila tak cukup
            ' ruang, baris dipecah jadi dua (kiri lalu kanan).
            Dim kiri As String = " " & qty.ToString() & "x  @" & FormatRupiah(harga)
            Dim kanan As String = FormatRupiah(subTotal)
            Dim spasi As Integer = lebar - kiri.Length - kanan.Length
            If spasi < 1 Then
                baris.Add(Potong(kiri, lebar))
                baris.Add(RataKanan(kanan, lebar))
            Else
                baris.Add(kiri & New String(" "c, spasi) & kanan)
            End If
        Next

        baris.Add(New String("-"c, lebar))
        baris.Add(totalQty.ToString() & " items")
        baris.Add(RataKanan("Grand Total : " & FormatRupiah(Convert.ToDecimal(header("grand_total"))), lebar))

        Dim metode As String = header("metode_bayar").ToString().Trim().ToUpperInvariant()
        Dim labelBayar As String = If(metode = "TUNAI", "CASH", metode)
        baris.Add(RataKanan(labelBayar & " : " & FormatRupiah(Convert.ToDecimal(header("bayar"))), lebar))
        If metode = "TUNAI" Then
            baris.Add(RataKanan("Change : " & FormatRupiah(Convert.ToDecimal(header("kembalian"))), lebar))
        End If

        baris.Add(New String("-"c, lebar))
        For Each footer As String In Pengaturan.FooterStruk
            If Not String.IsNullOrWhiteSpace(footer) Then baris.Add(Tengah(footer, lebar))
        Next
        baris.Add(Tengah("Thank You", lebar))

        Return baris
    End Function

    ' Membuat satu baris struk berformat "label : nilai".
    ' Label dirapikan rata kiri selebar 8 karakter, lalu seluruh baris
    ' dipotong supaya tidak melebihi lebar struk.
    Private Function BarisInfo(label As String, nilai As String) As String
        Return Potong(label.PadRight(8) & ": " & If(nilai, ""), Pengaturan.LEBAR_STRUK)
    End Function

    ' Membuat teks rata tengah sesuai lebar struk.
    ' Teks dipotong dulu, lalu diberi spasi di kiri sejumlah setengah sisa.
    ' Dipakai untuk nama toko, footer, dan tulisan terima kasih.
    Private Function Tengah(teks As String, lebar As Integer) As String
        teks = Potong(teks, lebar)
        Dim kiri As Integer = (lebar - teks.Length) \ 2
        If kiri < 0 Then kiri = 0
        Return New String(" "c, kiri) & teks
    End Function

    ' Membuat teks rata kanan sesuai lebar struk.
    ' Teks dipotong dulu, lalu di-pad kiri (spasi di depan) sampai lebar.
    ' Dipakai untuk baris total, bayar, dan kembalian.
    Private Function RataKanan(teks As String, lebar As Integer) As String
        teks = Potong(teks, lebar)
        Return teks.PadLeft(lebar)
    End Function

    ' Memotong teks agar panjangnya tidak melebihi lebar struk.
    ' Bila teks kosong/null dikembalikan string kosong; bila lebih pendek
    ' dari lebar dikembalikan apa adanya; bila lebih panjang dipotong.
    Private Function Potong(teks As String, lebar As Integer) As String
        If String.IsNullOrEmpty(teks) Then Return ""
        If lebar < 0 Then lebar = 0
        If teks.Length <= lebar Then Return teks
        Return teks.Substring(0, lebar)
    End Function

End Module