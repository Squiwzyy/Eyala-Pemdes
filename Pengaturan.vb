' Pengaturan struk. Ubah nilai di sini saja.
Public Module Pengaturan

    Public Const NAMA_TOKO As String = "EYALA"
    Public Const CABANG As String = "Cabang Utama"

    ' Boleh beberapa baris. "Thank You" ditambahkan otomatis oleh kode struk.
    Public ReadOnly FooterStruk As String() = {
        "Terima kasih atas kunjungan Anda",
        "Sampai jumpa kembali"
    }

    ' 80 mm = 42 karakter, 58 mm = 32 karakter.
    Public Const LEBAR_STRUK As Integer = 42
    Public Const LEBAR_KERTAS_MM As Integer = 80

    ' False = tampilkan PrintPreviewDialog dulu. True = langsung ke printer bawaan.
    Public Const CETAK_LANGSUNG As Boolean = False

End Module