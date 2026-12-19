<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormLaporan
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.pnlFilter = New System.Windows.Forms.Panel()
        Me.btnDetail = New System.Windows.Forms.Button()
        Me.btnCetak = New System.Windows.Forms.Button()
        Me.btnReset = New System.Windows.Forms.Button()
        Me.btnTampilkan = New System.Windows.Forms.Button()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.cbKasir = New System.Windows.Forms.ComboBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.cbMetodeBayar = New System.Windows.Forms.ComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.cbJenisPesanan = New System.Windows.Forms.ComboBox()
        Me.dtpSelesai = New System.Windows.Forms.DateTimePicker()
        Me.dtpMulai = New System.Windows.Forms.DateTimePicker()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.lblKpi4Val = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.pnlTotal = New System.Windows.Forms.Panel()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.dgvLaporan = New System.Windows.Forms.DataGridView()
        Me.cNo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.cTanggal = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.cId = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.cKasir = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.cPelanggan = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.cMeja = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.cMetode = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.cTotal = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvRekap = New System.Windows.Forms.DataGridView()
        Me.cNamaMenu = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.cQtyRekap = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.cTotalRekap = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.tabLaporan = New System.Windows.Forms.TabControl()
        Me.tabData = New System.Windows.Forms.TabPage()
        Me.tabPratinjau = New System.Windows.Forms.TabPage()
        Me.tabRekap = New System.Windows.Forms.TabPage()
        Me.ReportViewer1 = New Microsoft.Reporting.WinForms.ReportViewer()
        Me.pnlFilter.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.Panel4.SuspendLayout()
        Me.pnlTotal.SuspendLayout()
        CType(Me.dgvLaporan, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tabLaporan.SuspendLayout()
        Me.tabData.SuspendLayout()
        Me.tabPratinjau.SuspendLayout()
        Me.SuspendLayout()
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(59, Byte), Integer), CType(CType(36, Byte), Integer), CType(CType(25, Byte), Integer))
        Me.lblTitle.Location = New System.Drawing.Point(12, 9)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(277, 41)
        Me.lblTitle.TabIndex = 1
        Me.lblTitle.Text = "Laporan Penjualan"
        '
        'pnlFilter
        '
        Me.pnlFilter.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlFilter.Controls.Add(Me.btnDetail)
        Me.pnlFilter.Controls.Add(Me.btnCetak)
        Me.pnlFilter.Controls.Add(Me.btnReset)
        Me.pnlFilter.Controls.Add(Me.btnTampilkan)
        Me.pnlFilter.Controls.Add(Me.Label5)
        Me.pnlFilter.Controls.Add(Me.cbKasir)
        Me.pnlFilter.Controls.Add(Me.Label4)
        Me.pnlFilter.Controls.Add(Me.cbMetodeBayar)
        Me.pnlFilter.Controls.Add(Me.Label3)
        Me.pnlFilter.Controls.Add(Me.Label2)
        Me.pnlFilter.Controls.Add(Me.Label1)
        Me.pnlFilter.Controls.Add(Me.cbJenisPesanan)
        Me.pnlFilter.Controls.Add(Me.dtpSelesai)
        Me.pnlFilter.Controls.Add(Me.dtpMulai)
        Me.pnlFilter.Location = New System.Drawing.Point(19, 62)
        Me.pnlFilter.Name = "pnlFilter"
        Me.pnlFilter.Size = New System.Drawing.Size(1050, 138)
        Me.pnlFilter.TabIndex = 7
        '
        'btnDetail
        '
        Me.btnDetail.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnDetail.Location = New System.Drawing.Point(803, 78)
        Me.btnDetail.Name = "btnDetail"
        Me.btnDetail.Size = New System.Drawing.Size(99, 35)
        Me.btnDetail.TabIndex = 23
        Me.btnDetail.Text = "Detail"
        Me.btnDetail.UseVisualStyleBackColor = True
        '
        'btnCetak
        '
        Me.btnCetak.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnCetak.Location = New System.Drawing.Point(932, 78)
        Me.btnCetak.Name = "btnCetak"
        Me.btnCetak.Size = New System.Drawing.Size(99, 35)
        Me.btnCetak.TabIndex = 22
        Me.btnCetak.Text = "Cetak"
        Me.btnCetak.UseVisualStyleBackColor = True
        '
        'btnReset
        '
        Me.btnReset.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnReset.Location = New System.Drawing.Point(932, 24)
        Me.btnReset.Name = "btnReset"
        Me.btnReset.Size = New System.Drawing.Size(99, 35)
        Me.btnReset.TabIndex = 20
        Me.btnReset.Text = "Reset"
        Me.btnReset.UseVisualStyleBackColor = True
        '
        'btnTampilkan
        '
        Me.btnTampilkan.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnTampilkan.Location = New System.Drawing.Point(803, 24)
        Me.btnTampilkan.Name = "btnTampilkan"
        Me.btnTampilkan.Size = New System.Drawing.Size(99, 35)
        Me.btnTampilkan.TabIndex = 19
        Me.btnTampilkan.Text = "Tampilkan"
        Me.btnTampilkan.UseVisualStyleBackColor = True
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(610, 35)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(37, 16)
        Me.Label5.TabIndex = 18
        Me.Label5.Text = "Kasir"
        '
        'cbKasir
        '
        Me.cbKasir.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbKasir.FormattingEnabled = True
        Me.cbKasir.Items.AddRange(New Object() {"Semua"})
        Me.cbKasir.Location = New System.Drawing.Point(613, 54)
        Me.cbKasir.Name = "cbKasir"
        Me.cbKasir.Size = New System.Drawing.Size(118, 24)
        Me.cbKasir.TabIndex = 17
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(468, 35)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(92, 16)
        Me.Label4.TabIndex = 16
        Me.Label4.Text = "Metode Bayar"
        '
        'cbMetodeBayar
        '
        Me.cbMetodeBayar.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbMetodeBayar.FormattingEnabled = True
        Me.cbMetodeBayar.Items.AddRange(New Object() {"Semua", "Tunai", "QRIS"})
        Me.cbMetodeBayar.Location = New System.Drawing.Point(471, 54)
        Me.cbMetodeBayar.Name = "cbMetodeBayar"
        Me.cbMetodeBayar.Size = New System.Drawing.Size(118, 24)
        Me.cbMetodeBayar.TabIndex = 15
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(327, 35)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(96, 16)
        Me.Label3.TabIndex = 14
        Me.Label3.Text = "Jenis Pesanan"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(172, 35)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(108, 16)
        Me.Label2.TabIndex = 13
        Me.Label2.Text = "Sampai Tanggal"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(22, 35)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(86, 16)
        Me.Label1.TabIndex = 12
        Me.Label1.Text = "Dari Tanggal"
        '
        'cbJenisPesanan
        '
        Me.cbJenisPesanan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbJenisPesanan.FormattingEnabled = True
        Me.cbJenisPesanan.Items.AddRange(New Object() {"Semua", "Dine In", "Take Away"})
        Me.cbJenisPesanan.Location = New System.Drawing.Point(330, 54)
        Me.cbJenisPesanan.Name = "cbJenisPesanan"
        Me.cbJenisPesanan.Size = New System.Drawing.Size(118, 24)
        Me.cbJenisPesanan.TabIndex = 11
        '
        'dtpSelesai
        '
        Me.dtpSelesai.CustomFormat = "dd MMM yyyy"
        Me.dtpSelesai.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpSelesai.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpSelesai.Location = New System.Drawing.Point(175, 54)
        Me.dtpSelesai.Name = "dtpSelesai"
        Me.dtpSelesai.Size = New System.Drawing.Size(125, 27)
        Me.dtpSelesai.TabIndex = 8
        '
        'dtpMulai
        '
        Me.dtpMulai.CustomFormat = "dd MMM yyyy"
        Me.dtpMulai.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpMulai.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpMulai.Location = New System.Drawing.Point(25, 54)
        Me.dtpMulai.Name = "dtpMulai"
        Me.dtpMulai.Size = New System.Drawing.Size(125, 27)
        Me.dtpMulai.TabIndex = 7
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.lblKpi4Val)
        Me.Panel1.Controls.Add(Me.Label6)
        Me.Panel1.Location = New System.Drawing.Point(19, 217)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(202, 90)
        Me.Panel1.TabIndex = 8
        '
        'lblKpi4Val
        '
        Me.lblKpi4Val.AutoSize = True
        Me.lblKpi4Val.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblKpi4Val.ForeColor = System.Drawing.Color.Black
        Me.lblKpi4Val.Location = New System.Drawing.Point(3, 39)
        Me.lblKpi4Val.Name = "lblKpi4Val"
        Me.lblKpi4Val.Size = New System.Drawing.Size(82, 41)
        Me.lblKpi4Val.TabIndex = 16
        Me.lblKpi4Val.Text = "Rp 0"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(3, 13)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(101, 16)
        Me.Label6.TabIndex = 23
        Me.Label6.Text = "Total Penjualan"
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.Label11)
        Me.Panel2.Controls.Add(Me.Label7)
        Me.Panel2.Location = New System.Drawing.Point(302, 217)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(202, 90)
        Me.Panel2.TabIndex = 9
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.ForeColor = System.Drawing.Color.Black
        Me.Label11.Location = New System.Drawing.Point(3, 39)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(35, 41)
        Me.Label11.TabIndex = 15
        Me.Label11.Text = "0"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(3, 13)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(113, 16)
        Me.Label7.TabIndex = 24
        Me.Label7.Text = "Jumlah Transaksi"
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.Label10)
        Me.Panel3.Controls.Add(Me.Label8)
        Me.Panel3.Location = New System.Drawing.Point(585, 217)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(202, 90)
        Me.Panel3.TabIndex = 9
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.ForeColor = System.Drawing.Color.Black
        Me.Label10.Location = New System.Drawing.Point(4, 39)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(82, 41)
        Me.Label10.TabIndex = 24
        Me.Label10.Text = "Rp 0"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(3, 13)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(156, 16)
        Me.Label8.TabIndex = 25
        Me.Label8.Text = "Rata-Rata Per Transaksi"
        '
        'Panel4
        '
        Me.Panel4.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel4.Controls.Add(Me.Label12)
        Me.Panel4.Controls.Add(Me.Label9)
        Me.Panel4.Location = New System.Drawing.Point(867, 217)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(202, 90)
        Me.Panel4.TabIndex = 9
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.ForeColor = System.Drawing.Color.Black
        Me.Label12.Location = New System.Drawing.Point(3, 39)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(35, 41)
        Me.Label12.TabIndex = 25
        Me.Label12.Text = "0"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(3, 13)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(85, 16)
        Me.Label9.TabIndex = 26
        Me.Label9.Text = "Menu Terjual"
        '
        'Label13
        '
        Me.Label13.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label13.Location = New System.Drawing.Point(709, 29)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(360, 16)
        Me.Label13.TabIndex = 23
        Me.Label13.Text = "1 Nov 2026 - 29 Nov 2026"
        Me.Label13.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'pnlTotal
        '
        Me.pnlTotal.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlTotal.Controls.Add(Me.Label15)
        Me.pnlTotal.Controls.Add(Me.Label14)
        Me.pnlTotal.Location = New System.Drawing.Point(19, 674)
        Me.pnlTotal.Name = "pnlTotal"
        Me.pnlTotal.Size = New System.Drawing.Size(1050, 29)
        Me.pnlTotal.TabIndex = 25
        '
        'Label15
        '
        Me.Label15.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label15.Location = New System.Drawing.Point(831, 7)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(200, 16)
        Me.Label15.TabIndex = 28
        Me.Label15.Text = "Total : Rp 0"
        Me.Label15.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Location = New System.Drawing.Point(3, 7)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(143, 16)
        Me.Label14.TabIndex = 27
        Me.Label14.Text = "0 transaksi ditampilkan"
        '
        'dgvLaporan
        '
        Me.dgvLaporan.AllowUserToAddRows = False
        Me.dgvLaporan.AllowUserToDeleteRows = False
        Me.dgvLaporan.AllowUserToResizeColumns = False
        Me.dgvLaporan.AllowUserToResizeRows = False
        Me.dgvLaporan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvLaporan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvLaporan.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.cNo, Me.cTanggal, Me.cId, Me.cKasir, Me.cPelanggan, Me.cMeja, Me.cMetode, Me.cTotal})
        Me.dgvLaporan.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvLaporan.Location = New System.Drawing.Point(3, 3)
        Me.dgvLaporan.MultiSelect = False
        Me.dgvLaporan.Name = "dgvLaporan"
        Me.dgvLaporan.ReadOnly = True
        Me.dgvLaporan.RowHeadersVisible = False
        Me.dgvLaporan.RowHeadersWidth = 51
        Me.dgvLaporan.RowTemplate.Height = 24
        Me.dgvLaporan.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvLaporan.Size = New System.Drawing.Size(1036, 305)
        Me.dgvLaporan.TabIndex = 0
        '
        'cNo
        '
        Me.cNo.HeaderText = "No"
        Me.cNo.MinimumWidth = 6
        Me.cNo.Name = "cNo"
        Me.cNo.ReadOnly = True
        '
        'cTanggal
        '
        Me.cTanggal.HeaderText = "Tanggal"
        Me.cTanggal.MinimumWidth = 6
        Me.cTanggal.Name = "cTanggal"
        Me.cTanggal.ReadOnly = True
        '
        'cId
        '
        Me.cId.HeaderText = "ID"
        Me.cId.MinimumWidth = 6
        Me.cId.Name = "cId"
        Me.cId.ReadOnly = True
        '
        'cKasir
        '
        Me.cKasir.HeaderText = "Kasir"
        Me.cKasir.MinimumWidth = 6
        Me.cKasir.Name = "cKasir"
        Me.cKasir.ReadOnly = True
        '
        'cPelanggan
        '
        Me.cPelanggan.HeaderText = "Pelanggan"
        Me.cPelanggan.MinimumWidth = 6
        Me.cPelanggan.Name = "cPelanggan"
        Me.cPelanggan.ReadOnly = True
        '
        'cMeja
        '
        Me.cMeja.HeaderText = "Meja"
        Me.cMeja.MinimumWidth = 6
        Me.cMeja.Name = "cMeja"
        Me.cMeja.ReadOnly = True
        '
        'cMetode
        '
        Me.cMetode.HeaderText = "Metode"
        Me.cMetode.MinimumWidth = 6
        Me.cMetode.Name = "cMetode"
        Me.cMetode.ReadOnly = True
        '
        'cTotal
        '
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.cTotal.DefaultCellStyle = DataGridViewCellStyle1
        Me.cTotal.HeaderText = "Total"
        Me.cTotal.MinimumWidth = 6
        Me.cTotal.Name = "cTotal"
        Me.cTotal.ReadOnly = True
        '
        'tabLaporan
        '
        Me.tabLaporan.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.tabLaporan.Controls.Add(Me.tabData)
        Me.tabLaporan.Controls.Add(Me.tabPratinjau)
        Me.tabLaporan.Controls.Add(Me.tabRekap)
        Me.tabLaporan.Location = New System.Drawing.Point(19, 327)
        Me.tabLaporan.Name = "tabLaporan"
        Me.tabLaporan.SelectedIndex = 0
        Me.tabLaporan.Size = New System.Drawing.Size(1050, 340)
        Me.tabLaporan.TabIndex = 26
        '
        'tabData
        '
        Me.tabData.Controls.Add(Me.dgvLaporan)
        Me.tabData.Location = New System.Drawing.Point(4, 25)
        Me.tabData.Name = "tabData"
        Me.tabData.Padding = New System.Windows.Forms.Padding(3)
        Me.tabData.Size = New System.Drawing.Size(1042, 311)
        Me.tabData.TabIndex = 0
        Me.tabData.Text = "Data Grid"
        Me.tabData.UseVisualStyleBackColor = True
        '
        'tabPratinjau
        '
        Me.tabPratinjau.Controls.Add(Me.ReportViewer1)
        Me.tabPratinjau.Location = New System.Drawing.Point(4, 25)
        Me.tabPratinjau.Name = "tabPratinjau"
        Me.tabPratinjau.Padding = New System.Windows.Forms.Padding(3)
        Me.tabPratinjau.Size = New System.Drawing.Size(1042, 311)
        Me.tabPratinjau.TabIndex = 1
        Me.tabPratinjau.Text = "Report Viewer"
        Me.tabPratinjau.UseVisualStyleBackColor = True
        '
        'ReportViewer1
        '
        Me.ReportViewer1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ReportViewer1.Location = New System.Drawing.Point(3, 3)
        Me.ReportViewer1.Name = "ReportViewer1"
        Me.ReportViewer1.ServerReport.BearerToken = Nothing
        Me.ReportViewer1.Size = New System.Drawing.Size(1036, 305)
        Me.ReportViewer1.TabIndex = 0
        '
        'tabRekap
        '
        Me.tabRekap.Controls.Add(Me.dgvRekap)
        Me.tabRekap.Location = New System.Drawing.Point(4, 25)
        Me.tabRekap.Name = "tabRekap"
        Me.tabRekap.Padding = New System.Windows.Forms.Padding(3)
        Me.tabRekap.Size = New System.Drawing.Size(1042, 311)
        Me.tabRekap.TabIndex = 2
        Me.tabRekap.Text = "Rekap Menu"
        Me.tabRekap.UseVisualStyleBackColor = True
        '
        'dgvRekap
        '
        Me.dgvRekap.AllowUserToAddRows = False
        Me.dgvRekap.AllowUserToDeleteRows = False
        Me.dgvRekap.AllowUserToResizeColumns = False
        Me.dgvRekap.AllowUserToResizeRows = False
        Me.dgvRekap.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvRekap.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvRekap.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.cNamaMenu, Me.cQtyRekap, Me.cTotalRekap})
        Me.dgvRekap.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvRekap.Location = New System.Drawing.Point(3, 3)
        Me.dgvRekap.MultiSelect = False
        Me.dgvRekap.Name = "dgvRekap"
        Me.dgvRekap.ReadOnly = True
        Me.dgvRekap.RowHeadersVisible = False
        Me.dgvRekap.RowHeadersWidth = 51
        Me.dgvRekap.RowTemplate.Height = 24
        Me.dgvRekap.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvRekap.Size = New System.Drawing.Size(1036, 305)
        Me.dgvRekap.TabIndex = 0
        '
        'cNamaMenu
        '
        Me.cNamaMenu.HeaderText = "Transaksi / Menu"
        Me.cNamaMenu.MinimumWidth = 6
        Me.cNamaMenu.Name = "cNamaMenu"
        Me.cNamaMenu.ReadOnly = True
        '
        'cQtyRekap
        '
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.cQtyRekap.DefaultCellStyle = DataGridViewCellStyle2
        Me.cQtyRekap.HeaderText = "Qty"
        Me.cQtyRekap.MinimumWidth = 6
        Me.cQtyRekap.Name = "cQtyRekap"
        Me.cQtyRekap.ReadOnly = True
        '
        'cTotalRekap
        '
        Me.cTotalRekap.HeaderText = "Sub Total Rp"
        Me.cTotalRekap.MinimumWidth = 6
        Me.cTotalRekap.Name = "cTotalRekap"
        Me.cTotalRekap.ReadOnly = True
        '
        'FormLaporan
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1088, 712)
        Me.Controls.Add(Me.tabLaporan)
        Me.Controls.Add(Me.pnlTotal)
        Me.Controls.Add(Me.Label13)
        Me.Controls.Add(Me.Panel4)
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.pnlFilter)
        Me.Controls.Add(Me.lblTitle)
        Me.Name = "FormLaporan"
        Me.Text = "FormLaporan"
        Me.pnlFilter.ResumeLayout(False)
        Me.pnlFilter.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.Panel3.ResumeLayout(False)
        Me.Panel3.PerformLayout()
        Me.Panel4.ResumeLayout(False)
        Me.Panel4.PerformLayout()
        Me.pnlTotal.ResumeLayout(False)
        Me.pnlTotal.PerformLayout()
        CType(Me.dgvLaporan, System.ComponentModel.ISupportInitialize).EndInit()
        Me.tabLaporan.ResumeLayout(False)
        Me.tabData.ResumeLayout(False)
        Me.tabPratinjau.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents pnlFilter As Panel
    Friend WithEvents dtpSelesai As DateTimePicker
    Friend WithEvents dtpMulai As DateTimePicker
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents cbJenisPesanan As ComboBox
    Friend WithEvents cbKasir As ComboBox
    Friend WithEvents Label4 As Label
    Friend WithEvents cbMetodeBayar As ComboBox
    Friend WithEvents Label3 As Label
    Friend WithEvents btnCetak As Button
    Friend WithEvents btnReset As Button
    Friend WithEvents btnTampilkan As Button
    Friend WithEvents Label5 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label6 As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Label7 As Label
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Label8 As Label
    Friend WithEvents Panel4 As Panel
    Friend WithEvents Label9 As Label
    Friend WithEvents lblKpi4Val As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents pnlTotal As Panel
    Friend WithEvents Label14 As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents btnDetail As Button
    Friend WithEvents dgvLaporan As DataGridView
    Friend WithEvents tabLaporan As TabControl
    Friend WithEvents tabData As TabPage
    Friend WithEvents tabPratinjau As TabPage
    Friend WithEvents tabRekap As TabPage
    Friend WithEvents dgvRekap As DataGridView
    Friend WithEvents ReportViewer1 As Microsoft.Reporting.WinForms.ReportViewer
    Friend WithEvents cNo As DataGridViewTextBoxColumn
    Friend WithEvents cTanggal As DataGridViewTextBoxColumn
    Friend WithEvents cId As DataGridViewTextBoxColumn
    Friend WithEvents cKasir As DataGridViewTextBoxColumn
    Friend WithEvents cPelanggan As DataGridViewTextBoxColumn
    Friend WithEvents cMeja As DataGridViewTextBoxColumn
    Friend WithEvents cMetode As DataGridViewTextBoxColumn
    Friend WithEvents cTotal As DataGridViewTextBoxColumn
    Friend WithEvents cNamaMenu As DataGridViewTextBoxColumn
    Friend WithEvents cQtyRekap As DataGridViewTextBoxColumn
    Friend WithEvents cTotalRekap As DataGridViewTextBoxColumn
End Class
