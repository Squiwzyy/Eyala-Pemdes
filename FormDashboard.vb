Imports MySql.Data.MySqlClient
Imports System.Data
Imports System.Globalization

Public Class FormDashboard

    ' Font awal nilai "Menu Terlaris" (dikembalikan setiap data dimuat ulang).
    Private _fontAwalTerlaris As Font
    Private _fontKecilTerlaris As Font
    Private ReadOnly _tipTerlaris As New ToolTip()

    ' Menangani event Load saat Form Dashboard pertama kali dibuka.
    ' Mengatur kolom DataGridView1 agar memakai kolom desain (bukan auto),
    ' menyimpan font asli Label7, lalu memanggil AturTataLetak dan MuatDashboard.
    ' Efek: grid siap tampil dan seluruh angka dashboard langsung dimuat dari DB.
    Private Sub FormDashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Siapkan kolom grid (jangan auto-generate, pakai kolom desain)
        DataGridView1.AutoGenerateColumns = False
        colIdTransaksi.DataPropertyName = "id_transaksi"
        colTanggal.DataPropertyName = "tanggal"
        colPelanggan.DataPropertyName = "nama_pelanggan"
        colTotal.DataPropertyName = "grand_total"
        colTanggal.DefaultCellStyle.Format = "dd/MM/yyyy"

        ' PERBAIKAN tata letak: grid ikut melebar/tinggi mengikuti area konten
        DataGridView1.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right Or AnchorStyles.Bottom
        DataGridView1.ColumnHeadersVisible = True
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize

        _fontAwalTerlaris = Label7.Font   ' simpan ukuran font asli sebelum dikecilkan
        AturTataLetak()
        MuatDashboard()
    End Sub

    ' Menangani event Resize saat ukuran jendela Form Dashboard berubah.
    ' Memanggil AturTataLetak agar 4 kartu, tombol, dan grid dibagi rata
    ' mengikuti lebar area konten.
    ' Efek: tata letak tetap rapi (responsif) setiap jendela diubah ukurannya.
    Private Sub FormDashboard_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
        AturTataLetak()
    End Sub

    ' Menangani event FormClosed saat Form Dashboard ditutup.
    ' Membebaskan objek ToolTip dan font kecil yang dibuat saat runtime
    ' agar tidak terjadi kebocoran memori.
    ' Efek: resource (GDI) dibersihkan saat form ditutup.
    Private Sub FormDashboard_FormClosed(sender As Object, e As EventArgs) Handles MyBase.FormClosed
        _tipTerlaris.Dispose()
        If _fontKecilTerlaris IsNot Nothing Then _fontKecilTerlaris.Dispose()
    End Sub

    ' Menghitung ulang posisi & ukuran kartu, tombol, dan grid dashboard.
    ' Dipanggil saat form dibuka dan setiap kali di-resize.
    ' Menata 4 kartu KPI agar lebar & jarak sama, menaruh tombol Segarkan di kanan atas,
    ' dan mengisi grid "Transaksi Terbaru" di bawah kartu.
    ' Efek: tampilan selalu rapi mengikuti ukuran area konten (tidak ada akses DB di sini).
    Private Sub AturTataLetak()
        Dim margin As Integer = 16
        Dim jarak As Integer = 6
        Dim dalam As Integer = 12
        Dim cw As Integer = Me.ClientSize.Width
        Dim ch As Integer = Me.ClientSize.Height

        ' Judul & subjudul sejajar kiri dengan kartu
        lblTitle.Left = margin
        lblSubtitle.Left = margin

        ' PERBAIKAN 1: kartu mulai 12 px di bawah teks terendah judul/subjudul
        Dim atasKartu As Integer = Math.Max(lblTitle.Bottom, lblSubtitle.Bottom) + 12
        If atasKartu < margin Then atasKartu = margin

        ' PERBAIKAN 3: 4 kartu lebar & jarak sama, tepi kanan rata dengan tombol/grid
        Dim tersedia As Integer = cw - margin * 2
        Dim g As Integer = jarak
        Dim lebar As Integer = (tersedia - g * 3) \ 4
        ' cari kombinasi lebar & jarak bulat yang tepat: 4*lebar + 3*jarak = tersedia
        For k As Integer = 0 To 3
            If (tersedia - jarak * 3 - 3 * k) Mod 4 = 0 Then
                g = jarak + k
                lebar = (tersedia - 3 * g) \ 4
                Exit For
            End If
        Next
        If lebar < 120 Then lebar = 120
        Dim kartu() As Panel = {Panel1, Panel2, Panel3, Panel4}
        Dim x As Integer = margin
        For i As Integer = 0 To kartu.Length - 1
            Dim p As Panel = kartu(i)
            p.Location = New Point(x, atasKartu)
            p.Size = New Size(lebar, p.Height)
            x += lebar + g
        Next

        ' Isi kartu rata kiri dengan margin dalam yang sama
        For Each l As Label In {Label2, lblKpi1Val, Label3, Label6, Label4, Label7, Label5, lblKpi4Val}
            l.Left = dalam
        Next
        AturNilaiTerlaris(Label7.Text)

        ' Tombol Segarkan: pojok kanan atas
        btnRefresh.Left = cw - margin - btnRefresh.Width

        ' Label "Transaksi Terbaru" + tabel di bawah kartu (jarak tabel 8 px)
        Label1.Left = margin
        Label1.Top = kartu(0).Bottom + 16
        DataGridView1.Left = margin
        DataGridView1.Top = Label1.Bottom + 8
        DataGridView1.Width = Math.Max(200, cw - margin * 2)
        DataGridView1.Height = Math.Max(80, ch - DataGridView1.Top - margin)
    End Sub

    ' Mengatur label "Menu Terlaris" (Label7) agar teksnya selalu muat di kartu.
    ' Mengembalikan font awal, lalu mengecilkannya bertahap (tidak kurang dari 12 pt)
    ' sampai nama menu muat; nama lengkap tetap bisa dilihat lewat ToolTip.
    ' Parameter teks = nama menu terlaris beserta jumlah terjualnya.
    ' Efek: teks panjang tidak terpotong dan tinggi kartu tidak berubah.
    Private Sub AturNilaiTerlaris(teks As String)
        If _fontAwalTerlaris Is Nothing Then _fontAwalTerlaris = Label7.Font

        ' Kembalikan ukuran font awal setiap data dimuat ulang / resize
        Label7.Font = _fontAwalTerlaris
        If _fontKecilTerlaris IsNot Nothing Then
            _fontKecilTerlaris.Dispose()
            _fontKecilTerlaris = Nothing
        End If

        Label7.Text = teks
        _tipTerlaris.SetToolTip(Label7, teks)   ' nama lengkap saat kursor diarahkan

        Dim dalam As Integer = 12
        Dim lebar As Integer = Math.Max(20, Panel3.ClientSize.Width - dalam * 2)
        Label7.AutoSize = False
        Label7.AutoEllipsis = True
        Label7.Left = dalam
        Label7.Width = lebar
        ' jangan melebihi tinggi kartu
        Label7.Height = Math.Max(20, Math.Min(_fontAwalTerlaris.Height + 8,
                                              Panel3.ClientSize.Height - Label7.Top - 4))

        ' Kecilkan font bertahap sampai muat, tidak kurang dari 12 pt
        Dim ukuran As Single = _fontAwalTerlaris.Size
        Do
            Using uji As New Font(_fontAwalTerlaris.FontFamily, ukuran, _fontAwalTerlaris.Style)
                If TextRenderer.MeasureText(teks, uji).Width <= lebar Then Exit Do
            End Using
            If ukuran <= 12.0F Then Exit Do
            ukuran = Math.Max(12.0F, ukuran - 0.5F)
        Loop

        If ukuran < _fontAwalTerlaris.Size Then
            _fontKecilTerlaris = New Font(_fontAwalTerlaris.FontFamily, ukuran, _fontAwalTerlaris.Style)
            Label7.Font = _fontKecilTerlaris
        End If
    End Sub

    ' Menangani klik tombol Segarkan pada dashboard.
    ' Memanggil MuatDashboard untuk mengambil ulang seluruh angka KPI
    ' dan 5 transaksi terbaru dari database.
    ' Efek: data yang tampil diperbarui tanpa perlu menutup form.
    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        MuatDashboard()
    End Sub

    ' Memuat semua data dashboard dari database.
    ' Menghitung Pendapatan hari ini, jumlah transaksi, total menu terjual, dan menu terlaris
    ' (masing-masing lewat query agregasi), lalu mengisi grid 5 transaksi terbaru.
    ' Dipakai oleh FormDashboard_Load dan tombol Segarkan.
    ' Efek: mengisi Label KPI, Label7, dan DataGridView1; menampilkan MessageBox bila query error.
    Private Sub MuatDashboard()
        Dim tgl As Date = Date.Today
        Dim budayaId As CultureInfo = CultureInfo.GetCultureInfo("id-ID")

        ' Kolom tanggal bertipe DATETIME (ada jam), jadi filter "hari ini" harus
        ' memakai rentang, bukan tanggal = @tgl (jam 00:00 tidak akan cocok).
        Dim awal As Date = tgl
        Dim akhir As Date = tgl.AddDays(1)

        ' Tanggal hari ini bahasa Indonesia di sub-judul (tidak ada label tanggal di desain)
        lblSubtitle.Text = "Ringkasan aktivitas penjualan dan performa menu hari ini - " &
                           tgl.ToString("dddd, dd MMMM yyyy", budayaId)

        Try
            ' Kartu: Pendapatan hari ini (Panel4 / lblKpi4Val)
            Dim dtPendapatan = AmbilData(
                "SELECT COALESCE(SUM(grand_total),0) FROM transaksi " &
                "WHERE tanggal >= @awal AND tanggal < @akhir",
                P("@awal", awal), P("@akhir", akhir))
            Dim pendapatan As Decimal = Convert.ToDecimal(dtPendapatan.Rows(0)(0))
            lblKpi4Val.Text = "Rp " & FormatRupiah(pendapatan)

            ' Kartu: Jumlah transaksi hari ini (Panel1 / lblKpi1Val)
            Dim dtTrx = AmbilData(
                "SELECT COUNT(*) FROM transaksi " &
                "WHERE tanggal >= @awal AND tanggal < @akhir",
                P("@awal", awal), P("@akhir", akhir))
            lblKpi1Val.Text = Convert.ToInt32(dtTrx.Rows(0)(0)).ToString()

            ' Kartu: Menu terjual (Panel2 / Label6) = total kolom jumlah
            Dim dtItem = AmbilData(
                "SELECT COALESCE(SUM(d.jumlah),0) FROM detail_transaksi d " &
                "JOIN transaksi t ON d.id_transaksi = t.id_transaksi " &
                "WHERE t.tanggal >= @awal AND t.tanggal < @akhir",
                P("@awal", awal), P("@akhir", akhir))
            Label6.Text = Convert.ToInt32(dtItem.Rows(0)(0)).ToString() & " item"

            ' Kartu: Menu terlaris (Panel3 / Label7) = menu dengan jumlah terjual terbanyak
            Dim dtLaris = AmbilData(
                "SELECT m.nama_menu, SUM(d.jumlah) AS total FROM detail_transaksi d " &
                "JOIN transaksi t ON d.id_transaksi = t.id_transaksi " &
                "JOIN menu m ON d.id_menu = m.id_menu " &
                "WHERE t.tanggal >= @awal AND t.tanggal < @akhir " &
                "GROUP BY m.id_menu, m.nama_menu ORDER BY total DESC LIMIT 1",
                P("@awal", awal), P("@akhir", akhir))
            If dtLaris.Rows.Count > 0 Then
                AturNilaiTerlaris(dtLaris.Rows(0)("nama_menu").ToString() & " (" & dtLaris.Rows(0)("total").ToString() & ")")
            Else
                AturNilaiTerlaris("-")
            End If

            ' Tabel: 5 transaksi terbaru
            Dim dtTerbaru = AmbilData(
                "SELECT id_transaksi, tanggal, nama_pelanggan, grand_total FROM transaksi " &
                "ORDER BY id_transaksi DESC LIMIT 5")
            DataGridView1.DataSource = dtTerbaru
        Catch ex As Exception
            MessageBox.Show("Gagal memuat data dashboard: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

End Class
