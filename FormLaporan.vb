Imports MySql.Data.MySqlClient
Imports System.Data
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Drawing
Imports System.Drawing.Printing

Public Class FormLaporan

    ' Hasil query rincian menu per transaksi untuk filter aktif.
    ' Dipakai tab "Rekap Menu" dan Report Viewer.
    Private _dtRekap As DataTable

    ' Dipanggil otomatis saat form laporan pertama kali dibuka.
    ' Mempersiapkan form: mengisi pilihan filter, mengatur tanggal default,
    ' dan mematikan tombol Detail (karena belum ada baris terpilih).
    ' Terakhir memanggil MuatLaporan() sehingga grid, kartu KPI, dan RDLC terisi.
    Private Sub FormLaporan_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        IsiComboFilter()
        AturTanggalDefault()
        AturTabSesuaiPeran()
        btnDetail.Enabled = False
        MuatLaporan()
    End Sub

    ' Menyembunyikan tab "Report Viewer" untuk peran selain OWNER.
    ' Tab itu hanya tampil saat login sebagai OWNER; untuk KASIR cukup tab "Data Grid".
    Private Sub AturTabSesuaiPeran()
        If Not String.Equals(Sesi.Peran, "OWNER", StringComparison.OrdinalIgnoreCase) Then
            If tabLaporan.TabPages.Contains(tabPratinjau) Then tabLaporan.TabPages.Remove(tabPratinjau)
        End If
    End Sub

    ' Mengatur tanggal filter default ke awal bulan sampai hari ini.
    ' Dipanggil saat form dibuka dan saat tombol Reset ditekan.
    ' Tujuannya supaya laporan saat pertama tampil sudah berisi data bulan ini.
    Private Sub AturTanggalDefault()
        dtpMulai.Value = New Date(Date.Today.Year, Date.Today.Month, 1)
        dtpSelesai.Value = Date.Today
    End Sub

    ' Mengisi semua combo filter (jenis pesanan, metode bayar, dan kasir).
    ' Pilihan "- Semua -" berarti tanpa filter tersebut (nilainya 0).
    ' Daftar kasir diambil dari database (tabel pengguna dengan peran 'KASIR'),
    ' ditaruh satu baris "- Semua -" paling atas, lalu di-bind ke combo kasir.
    Private Sub IsiComboFilter()
        cbJenisPesanan.Items.Clear()
        cbJenisPesanan.Items.AddRange(New Object() {"- Semua -", "DINE IN", "TAKE AWAY"})
        cbJenisPesanan.SelectedIndex = 0

        cbMetodeBayar.Items.Clear()
        cbMetodeBayar.Items.AddRange(New Object() {"- Semua -", "TUNAI", "QRIS"})
        cbMetodeBayar.SelectedIndex = 0

        Try
            Dim dtKasir = AmbilData(
                "SELECT id_pengguna, nama_lengkap FROM pengguna WHERE peran = 'KASIR' ORDER BY nama_lengkap")
            Dim barisSemua As DataRow = dtKasir.NewRow()
            barisSemua("id_pengguna") = 0
            barisSemua("nama_lengkap") = "- Semua -"
            dtKasir.Rows.InsertAt(barisSemua, 0)

            cbKasir.DataSource = dtKasir
            cbKasir.DisplayMember = "nama_lengkap"
            cbKasir.ValueMember = "id_pengguna"
        Catch ex As Exception
            MessageBox.Show("Gagal memuat daftar kasir: " & ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Menyusun klausa WHERE tambahan dan daftar parameter MySQL dari filter.
    ' Dipakai agar kombinasi filter (tanggal + jenis + metode + kasir) bisa
    ' dipasang ke banyak query tanpa menulis ulang kondisinya.
    ' Filter tanggal setengah terbuka: tanggal >= @awal DAN tanggal < @akhir.
    ' Klausa dikembalikan lewat Return, parameternya dikumpulkan lewat ByRef prm.
    Private Function BangunFilter(hariAwal As Date, hariAkhir As Date,
                                  ByRef prm As List(Of MySqlParameter)) As String
        ' @akhir = hari akhir + 1 hari, sehingga "tanggal < @akhir" mencakup seluruh hari akhir.
        prm = New List(Of MySqlParameter) From {
            P("@awal", hariAwal),
            P("@akhir", hariAkhir.AddDays(1))
        }

        Dim k As String = ""
        If cbJenisPesanan.SelectedIndex > 0 Then
            k &= " AND t.jenis_pesanan = @jenis"
            prm.Add(P("@jenis", cbJenisPesanan.SelectedItem.ToString()))
        End If
        If cbMetodeBayar.SelectedIndex > 0 Then
            k &= " AND t.metode_bayar = @metode"
            prm.Add(P("@metode", cbMetodeBayar.SelectedItem.ToString()))
        End If
        If cbKasir.SelectedValue IsNot Nothing AndAlso Convert.ToInt32(cbKasir.SelectedValue) > 0 Then
            k &= " AND t.id_kasir = @kasir"
            prm.Add(P("@kasir", Convert.ToInt32(cbKasir.SelectedValue)))
        End If
        Return k
    End Function

    ' Memuat seluruh data laporan sesuai filter yang sedang dipilih user.
    ' Mula-mula memeriksa tanggal (Dari tidak boleh lebih besar dari Sampai).
    ' Lalu beberapa query ke database: ringkasan jumlah+total, jumlah menu
    ' terjual, dan daftar transaksi. Hasilnya mengisi grid, kartu KPI, dan RDLC.
    Private Sub MuatLaporan()
        If dtpMulai.Value.Date > dtpSelesai.Value.Date Then
            MessageBox.Show("Tanggal 'Dari' tidak boleh lebih besar dari 'Sampai'.",
                            "Filter Tidak Valid", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim awal As Date = dtpMulai.Value.Date
        Dim akhir As Date = dtpSelesai.Value.Date

        Try
            Dim prm As New List(Of MySqlParameter)()
            Dim klausa As String = BangunFilter(awal, akhir, prm)
            Dim prmA = prm.ToArray()

            ' Ringkasan: jumlah + total
            Dim dtRingkasan = AmbilData(
                "SELECT COUNT(*) AS jml, COALESCE(SUM(t.grand_total),0) AS total " &
                "FROM transaksi t WHERE t.tanggal >= @awal AND t.tanggal < @akhir" & klausa, prmA)
            Dim jml As Integer = Convert.ToInt32(dtRingkasan.Rows(0)("jml"))
            Dim total As Decimal = Convert.ToDecimal(dtRingkasan.Rows(0)("total"))

            ' Ringkasan: menu terjual
            Dim dtMenu = AmbilData(
                "SELECT COALESCE(SUM(d.jumlah),0) AS menu FROM detail_transaksi d " &
                "JOIN transaksi t ON d.id_transaksi = t.id_transaksi " &
                "WHERE t.tanggal >= @awal AND t.tanggal < @akhir" & klausa, prmA)
            Dim menuTerjual As Integer = Convert.ToInt32(dtMenu.Rows(0)("menu"))

            ' Daftar transaksi -> grid
            Dim dtTrx = AmbilData(
                "SELECT t.id_transaksi, t.tanggal, p.nama_lengkap AS kasir, " &
                "t.nama_pelanggan, t.nomor_meja, t.metode_bayar, t.grand_total " &
                "FROM transaksi t LEFT JOIN pengguna p ON t.id_kasir = p.id_pengguna " &
                "WHERE t.tanggal >= @awal AND t.tanggal < @akhir" & klausa & " ORDER BY t.tanggal", prmA)
            IsiGrid(dtTrx)

            ' Rekap menu per transaksi -> tab "Rekap Menu" (+ dipakai Report Viewer).
            _dtRekap = AmbilRekapMenu(klausa, prmA)
            IsiRekap(_dtRekap)

            ' Kartu KPI
            lblKpi4Val.Text = "Rp " & FormatRupiah(total)
            Label11.Text = jml.ToString()
            Label10.Text = "Rp " & FormatRupiah(If(jml > 0, total / jml, 0D))
            Label12.Text = menuTerjual.ToString()

            ' Periode + baris total
            Label13.Text = awal.ToString("dd MMM yyyy", CultureInfo.GetCultureInfo("id-ID")) & " - " &
                           akhir.ToString("dd MMM yyyy", CultureInfo.GetCultureInfo("id-ID"))
            Label14.Text = jml.ToString() & " transaksi ditampilkan"
            Label15.Text = "Total : Rp " & FormatRupiah(total)

            ' Isi ReportViewer RDLC memakai daftar transaksi yang sama dengan grid.
            IsiReport(dtTrx)
        Catch ex As Exception
            MessageBox.Show("Gagal memuat laporan: " & ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Mengisi grid dgvLaporan dengan daftar transaksi dari DataTable.
    ' Dipanggil MuatLaporan() setelah query daftar transaksi berhasil.
    ' Tiap baris diberi nomor urut; tanggal dan rupiah diformat; nilai kosong
    ' (kasir/meja NULL atau string kosong) ditampilkan sebagai tanda "-".
    Private Sub IsiGrid(dt As DataTable)
        dgvLaporan.Rows.Clear()
        Dim n As Integer = 0
        For Each r As DataRow In dt.Rows
            n += 1
            dgvLaporan.Rows.Add(
                n,
                Convert.ToDateTime(r("tanggal")).ToString("dd/MM/yyyy HH:mm"),
                r("id_transaksi").ToString(),
                If(IsDBNull(r("kasir")), "-", r("kasir").ToString()),
                r("nama_pelanggan").ToString(),
                If(IsDBNull(r("nomor_meja")) OrElse r("nomor_meja").ToString() = "", "-", r("nomor_meja").ToString()),
                r("metode_bayar").ToString(),
                "Rp " & FormatRupiah(Convert.ToDecimal(r("grand_total"))))
        Next
    End Sub

    ' Mengambil rincian menu per transaksi sesuai filter yang sedang aktif.
    ' Query memakai klausa + parameter yang sama dengan daftar transaksi (BangunFilter),
    ' satu baris = satu item menu dalam satu transaksi, urut tanggal lalu ID transaksi.
    Private Function AmbilRekapMenu(klausa As String, prmA() As MySqlParameter) As DataTable
        Return AmbilData(
            "SELECT t.id_transaksi, t.tanggal, t.grand_total, m.nama_menu, " &
            "COALESCE(d.jumlah,0) AS qty, COALESCE(d.sub_total,0) AS total " &
            "FROM detail_transaksi d " &
            "JOIN transaksi t ON d.id_transaksi = t.id_transaksi " &
            "JOIN menu m ON d.id_menu = m.id_menu " &
            "WHERE t.tanggal >= @awal AND t.tanggal < @akhir" & klausa & " " &
            "ORDER BY t.tanggal, t.id_transaksi, d.id_detail", prmA)
    End Function

    ' Menyusun teks header satu transaksi untuk rekap menu:
    ' "ID - dd/MM/yyyy HH:mm - Total Rp <grand_total>".
    ' Dipakai bersama oleh grid "Rekap Menu" dan Report Viewer supaya formatnya sama.
    Private Function HeaderTransaksiRekap(r As DataRow) As String
        Dim totalTrx As Decimal = If(IsDBNull(r("grand_total")), 0D, Convert.ToDecimal(r("grand_total")))
        Return r("id_transaksi").ToString() & " - " &
               Convert.ToDateTime(r("tanggal")).ToString("dd/MM/yyyy HH:mm") & " - Total Rp " &
               FormatRupiah(totalTrx)
    End Function

    ' Mengisi grid dgvRekap dengan rincian menu yang dikelompokkan per transaksi.
    ' Tiap transaksi diawali baris header (ID, tanggal, grand total; bold + latar abu),
    ' lalu baris detail menu: Nama Menu | Qty | Sub Total Rp.
    Private Sub IsiRekap(dt As DataTable)
        dgvRekap.Rows.Clear()
        If dt Is Nothing Then Return
        Dim idLalu As String = Nothing
        For Each r As DataRow In dt.Rows
            Dim idTrx As String = r("id_transaksi").ToString()
            If idTrx <> idLalu Then
                Dim idxHeader As Integer = dgvRekap.Rows.Add(HeaderTransaksiRekap(r), "", "")
                Dim barisHeader As DataGridViewRow = dgvRekap.Rows(idxHeader)
                barisHeader.DefaultCellStyle.Font = New Font(dgvRekap.Font, FontStyle.Bold)
                barisHeader.DefaultCellStyle.BackColor = Color.Gainsboro
                idLalu = idTrx
            End If
            dgvRekap.Rows.Add(
                "  " & r("nama_menu").ToString(),
                Convert.ToInt32(r("qty")).ToString(),
                "Rp " & FormatRupiah(Convert.ToDecimal(r("total"))))
        Next
    End Sub

    ' Mengisi ReportViewer1 dengan laporan RDLC "DaftarTransaksi" (1 baris = 1 trx).
    ' Data dari dtTrx disalin ke DataTable baru yang kolomnya sesuai RDLC.
    ' File definisi .rdlc dimuat dari resource assembly, lalu datanya di-bind.
    ' Parameter "NamaToko" dan "Periode" diisi sebelum laporan di-refresh.
    Private Sub IsiReport(dtTrx As DataTable)
        Dim dt As New DataTable("DaftarTransaksi")
        For Each kolom As String In {"no", "tanggal", "id", "kasir", "pelanggan", "meja", "metode"}
            dt.Columns.Add(kolom, GetType(String))
        Next
        dt.Columns.Add("total", GetType(Decimal))

        Dim n As Integer = 0
        For Each r As DataRow In dtTrx.Rows
            n += 1
            dt.Rows.Add(
                n.ToString(),
                Convert.ToDateTime(r("tanggal")).ToString("dd/MM/yyyy HH:mm"),
                r("id_transaksi").ToString(),
                If(IsDBNull(r("kasir")), "-", r("kasir").ToString()),
                r("nama_pelanggan").ToString(),
                If(IsDBNull(r("nomor_meja")) OrElse r("nomor_meja").ToString() = "", "-", r("nomor_meja").ToString()),
                r("metode_bayar").ToString(),
                Convert.ToDecimal(r("grand_total")))
        Next

        Dim lr = ReportViewer1.LocalReport
        lr.DataSources.Clear()
        ' Buka file definisi laporan .rdlc yang dibenamkan di dalam assembly.
        Using s = GetType(FormLaporan).Assembly.GetManifestResourceStream("Eyala_V2.DaftarTransaksi.rdlc")
            If s Is Nothing Then Return
            lr.LoadReportDefinition(s)
        End Using
        lr.DataSources.Add(New Microsoft.Reporting.WinForms.ReportDataSource("DaftarTransaksi", dt))

        ' Dataset kedua: rekap menu per transaksi (tab "Rekap Menu").
        ' Satu baris = header transaksi (jenis "H") atau detail menu (jenis "D").
        Dim dtRekap As New DataTable("RekapMenu")
        dtRekap.Columns.Add("jenis", GetType(String))
        dtRekap.Columns.Add("menu", GetType(String))
        dtRekap.Columns.Add("qty", GetType(Decimal))
        dtRekap.Columns.Add("total", GetType(Decimal))
        If _dtRekap IsNot Nothing Then
            Dim idLalu As String = Nothing
            For Each r As DataRow In _dtRekap.Rows
                Dim idTrx As String = r("id_transaksi").ToString()
                If idTrx <> idLalu Then
                    dtRekap.Rows.Add("H", HeaderTransaksiRekap(r), 0D, 0D)
                    idLalu = idTrx
                End If
                dtRekap.Rows.Add("D", "  " & r("nama_menu").ToString(),
                                  Convert.ToDecimal(r("qty")),
                                  Convert.ToDecimal(r("total")))
            Next
        End If
        lr.DataSources.Add(New Microsoft.Reporting.WinForms.ReportDataSource("RekapMenu", dtRekap))
        ' Isi parameter laporan: nama toko dan periode tanggal laporan.
        lr.SetParameters(New Microsoft.Reporting.WinForms.ReportParameter() {
            New Microsoft.Reporting.WinForms.ReportParameter("NamaToko", Pengaturan.NAMA_TOKO),
            New Microsoft.Reporting.WinForms.ReportParameter("Periode", Label13.Text)
        })
        ReportViewer1.RefreshReport()
        ReportViewer1.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout)
        ReportViewer1.ZoomMode = Microsoft.Reporting.WinForms.ZoomMode.PageWidth
    End Sub

    ' Menangani klik tombol Tampilkan.
    ' Memuat ulang laporan memakai setting filter yang sedang dipilih user.
    ' Cukup memanggil MuatLaporan() sebab method itu sudah menangani validasi,
    ' query database, serta pengisian grid, kartu KPI, dan RDLC.
    Private Sub btnTampilkan_Click(sender As Object, e As EventArgs) Handles btnTampilkan.Click
        MuatLaporan()
    End Sub

    ' Menangani klik tombol Reset.
    ' Mengembalikan semua filter ke kondisi default: tanggal kembali ke awal
    ' bulan s/d hari ini dan semua combo kembali ke "- Semua -".
    ' Setelah itu laporan dimuat ulang supaya tampilan kembali netral.
    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        AturTanggalDefault()
        If cbJenisPesanan.Items.Count > 0 Then cbJenisPesanan.SelectedIndex = 0
        If cbMetodeBayar.Items.Count > 0 Then cbMetodeBayar.SelectedIndex = 0
        If cbKasir.Items.Count > 0 Then cbKasir.SelectedIndex = 0
        MuatLaporan()
    End Sub

    Private _cetakIndeks As Integer

    ' Menangani klik tombol Cetak pada form laporan.
    ' Menampilkan pratinjau cetak (PrintPreview) isi grid laporan memakai
    ' PrintDocument, dengan handler Cetak_BeginPrint dan Cetak_PrintPage.
    ' Bila grid masih kosong, cetak dibatalkan dan muncul pesan informasi.
    Private Sub btnCetak_Click(sender As Object, e As EventArgs) Handles btnCetak.Click
        If dgvLaporan.Rows.Count = 0 Then
            MessageBox.Show("Tidak ada data untuk dicetak.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        Try
            Using dok As New PrintDocument()
                AddHandler dok.BeginPrint, AddressOf Cetak_BeginPrint
                AddHandler dok.PrintPage, AddressOf Cetak_PrintPage
                Using pratinjau As New PrintPreviewDialog()
                    pratinjau.Document = dok
                    pratinjau.WindowState = FormWindowState.Maximized
                    pratinjau.ShowDialog(Me)
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal mencetak: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Handler event BeginPrint milik PrintDocument saat tombol Cetak ditekan.
    ' Mengembalikan indeks baris cetak (_cetakIndeks) ke 0.
    ' Artinya pencetakan selalu dimulai lagi dari baris pertama grid.
    Private Sub Cetak_BeginPrint(sender As Object, e As PrintEventArgs)
        _cetakIndeks = 0
    End Sub

    ' Handler event PrintPage: menggambar satu halaman cetak grid laporan.
    ' Di halaman pertama digambar judul, periode, dan baris kepala kolom.
    ' Selama masih muat, tiap baris grid digambar; setelah baris habis
    ' ditulis baris total. Bila masih ada sisa baris, HasMorePages di-set True
    ' sehingga sisa itu tercetak ke halaman berikutnya.
    Private Sub Cetak_PrintPage(sender As Object, e As PrintPageEventArgs)
        Dim g As Graphics = e.Graphics
        ' Area yang boleh dicetak pada halaman ini (di dalam margin kertas).
        Dim area As Rectangle = e.MarginBounds
        Dim lebar() As Integer = LebarKolomCetak()
        Dim totalLebar As Integer = 0
        For Each w In lebar
            totalLebar += w
        Next
        ' Skala: lebar kolom grid disesuaikan agar pas dengan lebar area cetak.
        Dim skala As Single = CSng(area.Width) / totalLebar
        ' Tinggi satu baris cetak (dalam pixel).
        Const tinggiBaris As Single = 18
        Dim x0 As Single = area.Left
        Dim y As Single = area.Top

        Dim fJudul As New Font("Segoe UI", 14, FontStyle.Bold)
        Dim fKepala As New Font("Segoe UI", 9, FontStyle.Bold)
        Dim fIsi As New Font("Segoe UI", 9)

        If _cetakIndeks = 0 Then
            g.DrawString("Laporan Penjualan", fJudul, Brushes.Black, x0, y)
            y += 28
            g.DrawString(Label13.Text, fIsi, Brushes.Black, x0, y)
            y += 22
            CetakBarisGrid(g, Nothing, fKepala, x0, y, lebar, skala)
            y += tinggiBaris
            g.DrawLine(Pens.Black, x0, y - 3, x0 + area.Width, y - 3)
        End If

        While _cetakIndeks < dgvLaporan.Rows.Count AndAlso y + tinggiBaris <= area.Bottom
            CetakBarisGrid(g, dgvLaporan.Rows(_cetakIndeks), fIsi, x0, y, lebar, skala)
            y += tinggiBaris
            _cetakIndeks += 1
        End While

        If _cetakIndeks >= dgvLaporan.Rows.Count AndAlso y + 20 <= area.Bottom Then
            y += 6
            g.DrawLine(Pens.Black, x0, y, x0 + area.Width, y)
            g.DrawString(Label15.Text, fKepala, Brushes.Black, x0, y + 4)
        End If

        e.HasMorePages = (_cetakIndeks < dgvLaporan.Rows.Count)
    End Sub

    ' Menghitung lebar tiap kolom cetak dari lebar kolom DataGridView.
    ' Lebar minimum dipaksa 40 pixel supaya kolom yang sempit tetap terbaca.
    ' Hasilnya berupa array Integer yang dipakai Cetak_PrintPage/CetakBarisGrid.
    Private Function LebarKolomCetak() As Integer()
        Dim w(dgvLaporan.Columns.Count - 1) As Integer
        For i As Integer = 0 To dgvLaporan.Columns.Count - 1
            ' Pakai lebar kolom asli, tetapi tidak boleh kurang dari 40 px.
            w(i) = Math.Max(40, dgvLaporan.Columns(i).Width)
        Next
        Return w
    End Function

    ' Menggambar satu baris grid ke halaman cetak.
    ' Dipakai untuk baris kepala kolom (baris = Nothing) maupun baris data.
    ' Tiap sel digambar sesuai lebar kolom; bila kolomnya rata kanan, teks
    ' ikut rata kanan; teks yang kepanjangan dipotong dan diberi elipsis (...).
    Private Sub CetakBarisGrid(g As Graphics, baris As DataGridViewRow, f As Font,
                               x As Single, y As Single, lebar() As Integer, skala As Single)
        Dim cx As Single = x
        For i As Integer = 0 To dgvLaporan.Columns.Count - 1
            Dim teks As String =
                If(baris Is Nothing, dgvLaporan.Columns(i).HeaderText,
                   If(baris.Cells(i).Value Is Nothing, "", baris.Cells(i).Value.ToString()))
            Dim lebarSel As Single = lebar(i) * skala
            Using sf As New StringFormat()
                sf.Trimming = StringTrimming.EllipsisCharacter
                sf.FormatFlags = StringFormatFlags.NoWrap
                If dgvLaporan.Columns(i).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight Then
                    sf.Alignment = StringAlignment.Far
                End If
                g.DrawString(teks, f, Brushes.Black, New RectangleF(cx, y, lebarSel, 18), sf)
            End Using
            cx += lebarSel
        Next
    End Sub

    ' Handler saat baris terpilih pada grid laporan berubah atau baris dihapus.
    ' Mengaktifkan tombol Detail hanya bila ada baris yang sedang dipilih.
    ' Ini mencegah user menekan Detail tanpa memilih transaksi dulu.
    Private Sub dgvLaporan_SelectionChanged(sender As Object, e As EventArgs) _
            Handles dgvLaporan.SelectionChanged, dgvLaporan.RowsRemoved
        btnDetail.Enabled = (dgvLaporan.CurrentRow IsNot Nothing)
    End Sub

    ' Menangani klik tombol Detail.
    ' Bila belum ada baris terpilih, muncul pesan peringatan lalu berhenti.
    ' Bila ada, id transaksi baris terpilih diambil dan FormDetailTransaksi
    ' dibuka secara modal (ShowDialog) untuk menampilkan rinciannya.
    Private Sub btnDetail_Click(sender As Object, e As EventArgs) Handles btnDetail.Click
        If dgvLaporan.CurrentRow Is Nothing Then
            MessageBox.Show("Pilih satu transaksi dulu.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        Dim id As String = dgvLaporan.CurrentRow.Cells("cId").Value.ToString()
        Using f As New FormDetailTransaksi()
            f.Tampilkan(id)
            f.ShowDialog(Me)
        End Using
    End Sub


End Class
