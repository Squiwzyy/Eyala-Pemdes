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
    ' Owner hanya Dashboard dan Laporan; Admin hanya Jenis Menu dan Menu;
    ' Kasir hanya Transaksi. Dipakai tombol sidebar dan BukaForm.
    ' Hasil True = boleh, False = tidak boleh.
    Public Function BolehAkses(peran As String, halaman As String) As Boolean
        ' Samakan peran dan halaman jadi huruf besar dan tanpa spasi tepi.
        Dim r As String = If(peran, "").Trim().ToUpperInvariant()
        Dim h As String = If(halaman, "").Trim().ToUpperInvariant()

        ' Daftar halaman yang diizinkan untuk peran tersebut.
        Dim daftar As String() = Nothing
        Select Case r
            Case "OWNER"
                daftar = {"DASHBOARD", "LAPORAN"}
            Case "ADMIN"
                daftar = {"JENIS MENU", "MENU"}
            Case "KASIR"
                daftar = {"TRANSAKSI"}
        End Select

        ' Peran tak dikenal atau halaman di luar daftar: tidak dapat akses.
        If daftar Is Nothing Then Return False
        Return Array.IndexOf(daftar, h) >= 0
    End Function

    ' Halaman pertama yang dibuka untuk sebuah peran, memakai urutan tetap.
    ' Mengembalikan nama halaman pertama yang diizinkan, atau "" bila tak ada.
    Public Function HalamanAwal(peran As String) As String
        For Each h As String In {"DASHBOARD", "TRANSAKSI", "JENIS MENU", "MENU", "LAPORAN"}
            If BolehAkses(peran, h) Then Return h
        Next
        Return ""
    End Function

    ' Mengubah nama peran menjadi bentuk rapi untuk ditampilkan.
    ' Contoh "KASIR" -> "Kasir", "ADMIN" -> "Admin", "OWNER" -> "Owner".
    ' Dipakai di sidebar supaya tulisan peran tidak kapital semua.
    Public Function PeranTampil() As String
        If String.IsNullOrWhiteSpace(Peran) Then Return ""
        Return CultureInfo.CurrentCulture.TextInfo.ToTitleCase(Peran.Trim().ToLowerInvariant())
    End Function

End Module