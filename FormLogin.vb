Imports MySql.Data.MySqlClient

Public Class FormLogin

    ' Form utama yang sedang dibuka setelah login.
    Private _utama As FormSideBar = Nothing

    ' Dipanggil otomatis saat form login dibuka.
    ' Menyiapkan tampilan: password disamarkan, label error disembunyikan,
    ' tombol Enter diarahkan ke Login, dan kursor langsung ke kolom username.
    Private Sub FormLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtPassword.UseSystemPasswordChar = True
        lblError.Visible = False
        Me.AcceptButton = btnLogin          ' Enter di kolom password = klik Login
        txtUsername.Focus()
    End Sub

    ' Event klik tombol Login.
    ' Cukup memanggil ProsesLogin, supaya logika login terpisah dari event klik.
    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        ProsesLogin()
    End Sub

    ' Event klik tombol Keluar.
    ' Minta konfirmasi dulu, kalau "Ya" maka seluruh aplikasi ditutup.
    Private Sub btnBatal_Click(sender As Object, e As EventArgs) Handles btnBatal.Click
        If MessageBox.Show("Keluar dari aplikasi?", "Konfirmasi",
                           MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Application.Exit()
        End If
    End Sub

    ' Proses inti login: cek username dan password ke database.
    ' Password dibandingkan langsung dengan kolom `password` di tabel pengguna
    ' (masih teks biasa, belum di-hash). Kalau cocok, data pengguna disimpan ke
    ' Sesi lalu form utama dibuka; kalau gagal, pesan error ditampilkan.
    Private Sub ProsesLogin()
        Dim username As String = txtUsername.Text.Trim()
        Dim password As String = txtPassword.Text

        ' Username dan password tidak boleh kosong.
        If username = "" OrElse password = "" Then
            TampilkanError("Username dan password wajib diisi.")
            Return
        End If

        btnLogin.Enabled = False
        Try
            ' Ambil data pengguna dari DB berdasarkan username (hanya yang aktif).
            Dim dt = AmbilData(
                "SELECT id_pengguna, username, nama_lengkap, peran, password " &
                "FROM pengguna WHERE username = @u AND aktif = 1 LIMIT 1",
                P("@u", username))

            ' Kalau user tidak ditemukan, langsung anggap login gagal.
            If dt.Rows.Count = 0 Then
                TampilkanError("Username atau password salah")
                txtPassword.SelectAll()
                txtPassword.Focus()
                Return
            End If

            Dim row = dt.Rows(0)
            ' Bandingkan password langsung dengan kolom password DB (teks biasa).
            If password <> row("password").ToString() Then
                TampilkanError("Username atau password salah")
                txtPassword.SelectAll()
                txtPassword.Focus()
                Return
            End If

            ' Simpan pengguna aktif untuk dibaca form lain.
            Sesi.IdPengguna = Convert.ToInt32(row("id_pengguna"))
            Sesi.Username = row("username").ToString()
            Sesi.NamaLengkap = row("nama_lengkap").ToString()
            Sesi.Peran = row("peran").ToString()

            lblError.Visible = False
            txtPassword.Clear()
            BukaUtama()
        Catch ex As MySqlException
            ' Tangani error database, misalnya koneksi ke MySQL gagal.
            MessageBox.Show("Gagal memeriksa login ke database: " & ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            ' Tangani error lain yang tidak terduga saat login.
            MessageBox.Show("Terjadi kesalahan saat login: " & ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            ' Apa pun hasilnya, aktifkan lagi tombol Login.
            btnLogin.Enabled = True
        End Try
    End Sub

    ' Menyembunyikan form login lalu menampilkan FormSideBar.
    ' Event FormClosed FormSideBar dihubungkan ke handler supaya saat logout,
    ' form login bisa muncul kembali.
    Private Sub BukaUtama()
        Me.Hide()
        _utama = New FormSideBar()
        AddHandler _utama.FormClosed, AddressOf Utama_FormClosed
        _utama.Show()
    End Sub

    ' Dipanggil saat FormSideBar ditutup (logout lewat tombol Keluar).
    ' Sesi dikosongkan dan kolom login dibersihkan, lalu form login ditampilkan lagi.
    ' Aplikasi tidak keluar, jadi pengguna bisa login dengan akun lain.
    Private Sub Utama_FormClosed(sender As Object, e As FormClosedEventArgs)
        _utama = Nothing
        Sesi.Bersihkan()

        If Me.IsDisposed OrElse Me.Disposing Then Exit Sub
        txtUsername.Clear()
        txtPassword.Clear()
        lblError.Visible = False
        Me.Show()
        Me.Activate()
        txtUsername.Focus()
    End Sub

    ' Menampilkan pesan error pada label di dalam form (bukan popup).
    ' Dipakai untuk kesalahan login seperti username/password salah atau kosong.
    Private Sub TampilkanError(pesan As String)
        lblError.Text = pesan
        lblError.Visible = True
    End Sub

End Class