Imports MySql.Data.MySqlClient
Imports System.Data

Module Koneksi

    ' ==== Connection string. Ubah di sini kalau server/user/password beda. ====
    Public Const connString As String =
        "server=localhost;port=3306;user id=root;password=;database=eyala;"

    ' Membuka koneksi baru ke database MySQL.
    ' Dipakai oleh AmbilData dan Jalankan lewat blok Using,
    ' supaya koneksi otomatis ditutup lagi setelah selesai dipakai.
    Public Function BukaKoneksi() As MySqlConnection
        ' Buat objek koneksi memakai connection string di atas.
        Dim conn As New MySqlConnection(connString)
        ' Buka koneksi ke server.
        conn.Open()
        Return conn
    End Function

    ' Menjalankan query SELECT dan mengembalikan hasilnya sebagai DataTable.
    ' Query memakai parameter (mis. P("@u", username)) supaya aman dari SQL injection.
    ' Koneksi dibuka lewat BukaKoneksi lalu ditutup otomatis oleh blok Using.
    Public Function AmbilData(sql As String, ParamArray prm() As MySqlParameter) As DataTable
        Dim dt As New DataTable()
        Using conn = BukaKoneksi()
            Using cmd As New MySqlCommand(sql, conn)
                ' Masukkan parameter yang dikirim (kalau ada).
                If prm IsNot Nothing Then cmd.Parameters.AddRange(prm)
                Using da As New MySqlDataAdapter(cmd)
                    ' Isi DataTable dari hasil query.
                    da.Fill(dt)
                End Using
            End Using
        End Using
        Return dt
    End Function

    ' Menjalankan perintah INSERT/UPDATE/DELETE ke database.
    ' Nilai baliknya = jumlah baris yang terpengaruh.
    ' Bisa memakai parameter seperti AmbilData, dan koneksi ditutup otomatis.
    Public Function Jalankan(sql As String, ParamArray prm() As MySqlParameter) As Integer
        Using conn = BukaKoneksi()
            Using cmd As New MySqlCommand(sql, conn)
                ' Masukkan parameter (kalau ada).
                If prm IsNot Nothing Then cmd.Parameters.AddRange(prm)
                ' Jalankan perintah, kembalikan jumlah baris yang terpengaruh.
                Return cmd.ExecuteNonQuery()
            End Using
        End Using
    End Function

    ' Membuat satu parameter MySql dengan singkat.
    ' Kalau nilai kosong (Nothing), otomatis diganti DBNull.Value
    ' supaya MySQL menerima nilai NULL tanpa error.
    Public Function P(nama As String, nilai As Object) As MySqlParameter
        ' Bungkus nilai jadi MySqlParameter; nilai kosong -> DBNull.
        Return New MySqlParameter(nama, If(nilai, DBNull.Value))
    End Function

    ' Membuat kode berurut berikutnya, contoh prefix "JNS-" jadi "JNS-001".
    ' Caranya ambil nilai angka terbesar yang sudah ada di tabel, lalu tambah 1.
    ' Prefix, nama tabel, dan kolom berasal dari kode program (bukan input pengguna),
    ' jadi aman disisipkan ke dalam query.
    Public Function NextKode(prefix As String, tabel As String, kolomPk As String, digits As Integer) As String
    ' Query: ambil angka terbesar pada kode yang berawalan prefix.
    Dim sql As String =
        "SELECT COALESCE(MAX(CAST(SUBSTRING(" & kolomPk & ", " & (prefix.Length + 1).ToString() & _
        ") AS UNSIGNED)), 0) FROM " & tabel & " WHERE " & kolomPk & " LIKE @p"
        ' Jalankan query dengan parameter prefix diikuti "%".
        Dim dt = AmbilData(sql, P("@p", prefix & "%"))
        Dim n As Long = 0
        If dt.Rows.Count > 0 AndAlso Not IsDBNull(dt.Rows(0)(0)) Then
            n = Convert.ToInt64(dt.Rows(0)(0))
        End If
        Return prefix & (n + 1).ToString("D" & digits)
    End Function

    ' Mengubah angka menjadi format ribuan gaya Indonesia, contoh 72000 -> "72.000".
    ' Hasilnya TANPA teks "Rp"; pemakai tinggal menambah literal "Rp " di depannya.
    Public Function FormatRupiah(nilai As Decimal) As String
        ' Format pakai budaya id-ID supaya pemisah ribuan = titik.
        Return nilai.ToString("#,##0", System.Globalization.CultureInfo.GetCultureInfo("id-ID"))
    End Function

    ' Mengubah teks angka menjadi Decimal, boleh memakai titik pemisah ribuan.
    ' Contoh "72.000" -> 72000. Kalau teks kosong atau tidak valid, hasilnya 0.
    Public Function ParseAngka(teks As String) As Decimal
        If String.IsNullOrWhiteSpace(teks) Then Return 0D
        ' Buang titik pemisah ribuan sebelum di-parse.
        Dim bersih As String = teks.Replace(".", "").Replace(",", "").Trim()
        Dim hasil As Decimal
        If Decimal.TryParse(bersih, hasil) Then Return hasil
        Return 0D
    End Function

End Module
