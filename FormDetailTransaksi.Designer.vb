<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormDetailTransaksi
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.lblJudul = New System.Windows.Forms.Label()
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.lblNoL = New System.Windows.Forms.Label()
        Me.lblNo = New System.Windows.Forms.Label()
        Me.lblTglL = New System.Windows.Forms.Label()
        Me.lblTanggal = New System.Windows.Forms.Label()
        Me.lblPelL = New System.Windows.Forms.Label()
        Me.lblPelanggan = New System.Windows.Forms.Label()
        Me.lblPesL = New System.Windows.Forms.Label()
        Me.lblPesanan = New System.Windows.Forms.Label()
        Me.lblKasirL = New System.Windows.Forms.Label()
        Me.lblKasir = New System.Windows.Forms.Label()
        Me.lblMetodeL = New System.Windows.Forms.Label()
        Me.lblMetode = New System.Windows.Forms.Label()
        Me.dgvDetail = New System.Windows.Forms.DataGridView()
        Me.lblJumlahItemL = New System.Windows.Forms.Label()
        Me.lblJumlahItem = New System.Windows.Forms.Label()
        Me.lblGrandTotalL = New System.Windows.Forms.Label()
        Me.lblGrandTotal = New System.Windows.Forms.Label()
        Me.lblBayarL = New System.Windows.Forms.Label()
        Me.lblBayar = New System.Windows.Forms.Label()
        Me.lblKembalianL = New System.Windows.Forms.Label()
        Me.lblKembalian = New System.Windows.Forms.Label()
        Me.btnCetakUlang = New System.Windows.Forms.Button()
        Me.btnTutup = New System.Windows.Forms.Button()
        Me.pnlHeader.SuspendLayout()
        CType(Me.dgvDetail, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblJudul
        '
        Me.lblJudul.AutoSize = True
        Me.lblJudul.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblJudul.Location = New System.Drawing.Point(16, 12)
        Me.lblJudul.Name = "lblJudul"
        Me.lblJudul.Size = New System.Drawing.Size(165, 32)
        Me.lblJudul.TabIndex = 0
        Me.lblJudul.Text = "Detail transaksi"
        '
        'pnlHeader
        '
        Me.pnlHeader.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlHeader.Controls.Add(Me.lblMetode)
        Me.pnlHeader.Controls.Add(Me.lblMetodeL)
        Me.pnlHeader.Controls.Add(Me.lblKasir)
        Me.pnlHeader.Controls.Add(Me.lblKasirL)
        Me.pnlHeader.Controls.Add(Me.lblPesanan)
        Me.pnlHeader.Controls.Add(Me.lblPesL)
        Me.pnlHeader.Controls.Add(Me.lblPelanggan)
        Me.pnlHeader.Controls.Add(Me.lblPelL)
        Me.pnlHeader.Controls.Add(Me.lblTanggal)
        Me.pnlHeader.Controls.Add(Me.lblTglL)
        Me.pnlHeader.Controls.Add(Me.lblNo)
        Me.pnlHeader.Controls.Add(Me.lblNoL)
        Me.pnlHeader.Location = New System.Drawing.Point(16, 50)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(438, 160)
        Me.pnlHeader.TabIndex = 1
        '
        'lblNoL
        '
        Me.lblNoL.AutoSize = True
        Me.lblNoL.Location = New System.Drawing.Point(12, 12)
        Me.lblNoL.Name = "lblNoL"
        Me.lblNoL.Size = New System.Drawing.Size(26, 16)
        Me.lblNoL.TabIndex = 0
        Me.lblNoL.Text = "No"
        '
        'lblNo
        '
        Me.lblNo.AutoSize = True
        Me.lblNo.Location = New System.Drawing.Point(110, 12)
        Me.lblNo.Name = "lblNo"
        Me.lblNo.Size = New System.Drawing.Size(0, 16)
        Me.lblNo.TabIndex = 1
        '
        'lblTglL
        '
        Me.lblTglL.AutoSize = True
        Me.lblTglL.Location = New System.Drawing.Point(12, 36)
        Me.lblTglL.Name = "lblTglL"
        Me.lblTglL.Size = New System.Drawing.Size(57, 16)
        Me.lblTglL.TabIndex = 2
        Me.lblTglL.Text = "Tanggal"
        '
        'lblTanggal
        '
        Me.lblTanggal.AutoSize = True
        Me.lblTanggal.Location = New System.Drawing.Point(110, 36)
        Me.lblTanggal.Name = "lblTanggal"
        Me.lblTanggal.Size = New System.Drawing.Size(0, 16)
        Me.lblTanggal.TabIndex = 3
        '
        'lblPelL
        '
        Me.lblPelL.AutoSize = True
        Me.lblPelL.Location = New System.Drawing.Point(12, 60)
        Me.lblPelL.Name = "lblPelL"
        Me.lblPelL.Size = New System.Drawing.Size(71, 16)
        Me.lblPelL.TabIndex = 4
        Me.lblPelL.Text = "Pelanggan"
        '
        'lblPelanggan
        '
        Me.lblPelanggan.AutoSize = True
        Me.lblPelanggan.Location = New System.Drawing.Point(110, 60)
        Me.lblPelanggan.Name = "lblPelanggan"
        Me.lblPelanggan.Size = New System.Drawing.Size(0, 16)
        Me.lblPelanggan.TabIndex = 5
        '
        'lblPesL
        '
        Me.lblPesL.AutoSize = True
        Me.lblPesL.Location = New System.Drawing.Point(12, 84)
        Me.lblPesL.Name = "lblPesL"
        Me.lblPesL.Size = New System.Drawing.Size(61, 16)
        Me.lblPesL.TabIndex = 6
        Me.lblPesL.Text = "Pesanan"
        '
        'lblPesanan
        '
        Me.lblPesanan.AutoSize = True
        Me.lblPesanan.Location = New System.Drawing.Point(110, 84)
        Me.lblPesanan.Name = "lblPesanan"
        Me.lblPesanan.Size = New System.Drawing.Size(0, 16)
        Me.lblPesanan.TabIndex = 7
        '
        'lblKasirL
        '
        Me.lblKasirL.AutoSize = True
        Me.lblKasirL.Location = New System.Drawing.Point(12, 108)
        Me.lblKasirL.Name = "lblKasirL"
        Me.lblKasirL.Size = New System.Drawing.Size(41, 16)
        Me.lblKasirL.TabIndex = 8
        Me.lblKasirL.Text = "Kasir"
        '
        'lblKasir
        '
        Me.lblKasir.AutoSize = True
        Me.lblKasir.Location = New System.Drawing.Point(110, 108)
        Me.lblKasir.Name = "lblKasir"
        Me.lblKasir.Size = New System.Drawing.Size(0, 16)
        Me.lblKasir.TabIndex = 9
        '
        'lblMetodeL
        '
        Me.lblMetodeL.AutoSize = True
        Me.lblMetodeL.Location = New System.Drawing.Point(12, 132)
        Me.lblMetodeL.Name = "lblMetodeL"
        Me.lblMetodeL.Size = New System.Drawing.Size(95, 16)
        Me.lblMetodeL.TabIndex = 10
        Me.lblMetodeL.Text = "Metode bayar"
        '
        'lblMetode
        '
        Me.lblMetode.AutoSize = True
        Me.lblMetode.Location = New System.Drawing.Point(110, 132)
        Me.lblMetode.Name = "lblMetode"
        Me.lblMetode.Size = New System.Drawing.Size(0, 16)
        Me.lblMetode.TabIndex = 11
        '
        'dgvDetail
        '
        Me.dgvDetail.AllowUserToAddRows = False
        Me.dgvDetail.AllowUserToDeleteRows = False
        Me.dgvDetail.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvDetail.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvDetail.Location = New System.Drawing.Point(16, 224)
        Me.dgvDetail.MultiSelect = False
        Me.dgvDetail.Name = "dgvDetail"
        Me.dgvDetail.ReadOnly = True
        Me.dgvDetail.RowHeadersVisible = False
        Me.dgvDetail.RowTemplate.Height = 24
        Me.dgvDetail.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvDetail.Size = New System.Drawing.Size(438, 160)
        Me.dgvDetail.TabIndex = 2
        '
        'lblJumlahItemL
        '
        Me.lblJumlahItemL.AutoSize = True
        Me.lblJumlahItemL.Location = New System.Drawing.Point(200, 396)
        Me.lblJumlahItemL.Name = "lblJumlahItemL"
        Me.lblJumlahItemL.Size = New System.Drawing.Size(84, 16)
        Me.lblJumlahItemL.TabIndex = 3
        Me.lblJumlahItemL.Text = "Jumlah item"
        '
        'lblJumlahItem
        '
        Me.lblJumlahItem.AutoSize = False
        Me.lblJumlahItem.Location = New System.Drawing.Point(345, 396)
        Me.lblJumlahItem.Name = "lblJumlahItem"
        Me.lblJumlahItem.Size = New System.Drawing.Size(120, 16)
        Me.lblJumlahItem.TabIndex = 4
        Me.lblJumlahItem.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblGrandTotalL
        '
        Me.lblGrandTotalL.AutoSize = True
        Me.lblGrandTotalL.Location = New System.Drawing.Point(200, 420)
        Me.lblGrandTotalL.Name = "lblGrandTotalL"
        Me.lblGrandTotalL.Size = New System.Drawing.Size(82, 16)
        Me.lblGrandTotalL.TabIndex = 5
        Me.lblGrandTotalL.Text = "Grand Total"
        '
        'lblGrandTotal
        '
        Me.lblGrandTotal.AutoSize = False
        Me.lblGrandTotal.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblGrandTotal.Location = New System.Drawing.Point(345, 420)
        Me.lblGrandTotal.Name = "lblGrandTotal"
        Me.lblGrandTotal.Size = New System.Drawing.Size(120, 16)
        Me.lblGrandTotal.TabIndex = 6
        Me.lblGrandTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblBayarL
        '
        Me.lblBayarL.AutoSize = True
        Me.lblBayarL.Location = New System.Drawing.Point(200, 444)
        Me.lblBayarL.Name = "lblBayarL"
        Me.lblBayarL.Size = New System.Drawing.Size(44, 16)
        Me.lblBayarL.TabIndex = 7
        Me.lblBayarL.Text = "Bayar"
        '
        'lblBayar
        '
        Me.lblBayar.AutoSize = False
        Me.lblBayar.Location = New System.Drawing.Point(345, 444)
        Me.lblBayar.Name = "lblBayar"
        Me.lblBayar.Size = New System.Drawing.Size(120, 16)
        Me.lblBayar.TabIndex = 8
        Me.lblBayar.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblKembalianL
        '
        Me.lblKembalianL.AutoSize = True
        Me.lblKembalianL.Location = New System.Drawing.Point(200, 468)
        Me.lblKembalianL.Name = "lblKembalianL"
        Me.lblKembalianL.Size = New System.Drawing.Size(75, 16)
        Me.lblKembalianL.TabIndex = 9
        Me.lblKembalianL.Text = "Kembalian"
        '
        'lblKembalian
        '
        Me.lblKembalian.AutoSize = False
        Me.lblKembalian.Location = New System.Drawing.Point(345, 468)
        Me.lblKembalian.Name = "lblKembalian"
        Me.lblKembalian.Size = New System.Drawing.Size(120, 16)
        Me.lblKembalian.TabIndex = 10
        Me.lblKembalian.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'btnCetakUlang
        '
        Me.btnCetakUlang.Location = New System.Drawing.Point(230, 510)
        Me.btnCetakUlang.Name = "btnCetakUlang"
        Me.btnCetakUlang.Size = New System.Drawing.Size(105, 34)
        Me.btnCetakUlang.TabIndex = 11
        Me.btnCetakUlang.Text = "Cetak ulang"
        Me.btnCetakUlang.UseVisualStyleBackColor = True
        '
        'btnTutup
        '
        Me.btnTutup.Location = New System.Drawing.Point(345, 510)
        Me.btnTutup.Name = "btnTutup"
        Me.btnTutup.Size = New System.Drawing.Size(105, 34)
        Me.btnTutup.TabIndex = 12
        Me.btnTutup.Text = "Tutup"
        Me.btnTutup.UseVisualStyleBackColor = True
        '
        'FormDetailTransaksi
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(470, 560)
        Me.Controls.Add(Me.btnTutup)
        Me.Controls.Add(Me.btnCetakUlang)
        Me.Controls.Add(Me.lblKembalian)
        Me.Controls.Add(Me.lblKembalianL)
        Me.Controls.Add(Me.lblBayar)
        Me.Controls.Add(Me.lblBayarL)
        Me.Controls.Add(Me.lblGrandTotal)
        Me.Controls.Add(Me.lblGrandTotalL)
        Me.Controls.Add(Me.lblJumlahItem)
        Me.Controls.Add(Me.lblJumlahItemL)
        Me.Controls.Add(Me.dgvDetail)
        Me.Controls.Add(Me.pnlHeader)
        Me.Controls.Add(Me.lblJudul)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FormDetailTransaksi"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Detail Transaksi"
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        CType(Me.dgvDetail, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblJudul As Label
    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblNoL As Label
    Friend WithEvents lblNo As Label
    Friend WithEvents lblTglL As Label
    Friend WithEvents lblTanggal As Label
    Friend WithEvents lblPelL As Label
    Friend WithEvents lblPelanggan As Label
    Friend WithEvents lblPesL As Label
    Friend WithEvents lblPesanan As Label
    Friend WithEvents lblKasirL As Label
    Friend WithEvents lblKasir As Label
    Friend WithEvents lblMetodeL As Label
    Friend WithEvents lblMetode As Label
    Friend WithEvents dgvDetail As DataGridView
    Friend WithEvents lblJumlahItemL As Label
    Friend WithEvents lblJumlahItem As Label
    Friend WithEvents lblGrandTotalL As Label
    Friend WithEvents lblGrandTotal As Label
    Friend WithEvents lblBayarL As Label
    Friend WithEvents lblBayar As Label
    Friend WithEvents lblKembalianL As Label
    Friend WithEvents lblKembalian As Label
    Friend WithEvents btnCetakUlang As Button
    Friend WithEvents btnTutup As Button
End Class