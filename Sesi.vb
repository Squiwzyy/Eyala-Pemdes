Imports System.Globalization

' Satu tempat untuk pengguna yang sedang login dan aturan hak akses.
Public Module Sesi

    Public IdPengguna As Integer = 0
    Public Username As String = ""
    Public NamaLengkap As String = ""
    Public Peran As String = ""

    ' Mengosongkan seluruh data sesi pengguna (logout).
    ' IdPengguna dikembalikan ke 0, username/nama/peran dikosongkan,
    ' supaya tidak ada sisa data pengguna lama yang terbawa ke sesi berikutnya.
    Public Sub Bersihkan()
        IdPengguna = 0
        Username = ""
        NamaLengkap = ""
        Peran = ""
    End Sub

    ' Cek apakah sebuah peran boleh membuka sebuah halaman (matriks hak akses).
    ' Owner boleh semua halaman; Admin boleh Dashboard, Transaksi, Jenis Menu,
    ' Menu, dan Laporan; Kasir hanya boleh Transaksi. Dipakai tombol sidebar
    ' dan BukaForm. Hasil True = boleh, False = tidak boleh.
    Public Function BolehAkses(peran As String, halaman As String) As Boolean
        ' Samakan peran dan halaman jadi huruf besar dan tanpa spasi tepi.
        Dim r As String = If(peran, "").Trim().ToUpperInvariant()
        Dim h As String = If(halaman, "").Trim().ToUpperInvariant()

        ' Bandingkan berdasarkan peran pengguna.
        Select Case r
            Case "OWNER"
                ' Owner boleh semua halaman.
                Return True
            Case "ADMIN"
                Select Case h
                    ' Admin boleh semua halaman operasional.
                    Case "DASHBOARD", "TRANSAKSI", "JENIS MENU", "MENU", "LAPORAN"
                        Return True
                End Select
            Case "KASIR"
                Select Case h
                    ' Kasir hanya boleh halaman Transaksi.
                    Case "TRANSAKSI"
                        Return True
                End Select
        End Select

        ' Halaman di luar daftar di atas: tidak dapat akses.
        Return False
    End Function

    ' Mengubah nama peran menjadi bentuk rapi untuk ditampilkan.
    ' Contoh "KASIR" -> "Kasir", "ADMIN" -> "Admin", "OWNER" -> "Owner".
    ' Dipakai di sidebar supaya tulisan peran tidak kapital semua.
    Public Function PeranTampil() As String
        If String.IsNullOrWhiteSpace(Peran) Then Return ""
        Return CultureInfo.CurrentCulture.TextInfo.ToTitleCase(Peran.Trim().ToLowerInvariant())
    End Function

End Module