' Titik masuk aplikasi: login tampil lebih dulu, bukan FormUtama.
Public Module Program

    ' Titik masuk aplikasi (entry point), dijalankan pertama kali saat program dibuka.
    ' EnableVisualStyles mengaktifkan tampilan modern Windows untuk kontrol WinForms.
    ' SetCompatibleTextRenderingDefault(False) memakai pengukuran teks yang lebih baru.
    ' Application.Run(New FormLogin()) menjalankan form login sebagai form pertama.
    <STAThread>
    Public Sub Main()
        ' Aktifkan gaya visual bawaan Windows.
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)
        ' Jalankan form login; setelah login sukses, form login menyembunyikan diri.
        Application.Run(New FormLogin())
    End Sub

End Module