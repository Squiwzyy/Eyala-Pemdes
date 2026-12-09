<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormSideBar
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
        Me.pnlSidebar = New System.Windows.Forms.Panel()
        Me.pnluser = New System.Windows.Forms.Panel()
        Me.lblRole = New System.Windows.Forms.Label()
        Me.lblUsername = New System.Windows.Forms.Label()
        Me.btnKeluar = New System.Windows.Forms.Button()
        Me.btnTransaksi = New System.Windows.Forms.Button()
        Me.btnMenu = New System.Windows.Forms.Button()
        Me.btnJenisMenu = New System.Windows.Forms.Button()
        Me.btnDashboard = New System.Windows.Forms.Button()
        Me.pnlKonten = New System.Windows.Forms.Panel()
        Me.bttnLaporan = New System.Windows.Forms.Button()
        Me.pnlSidebar.SuspendLayout()
        Me.pnluser.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlSidebar
        '
        Me.pnlSidebar.BackColor = System.Drawing.SystemColors.AppWorkspace
        Me.pnlSidebar.Controls.Add(Me.bttnLaporan)
        Me.pnlSidebar.Controls.Add(Me.pnluser)
        Me.pnlSidebar.Controls.Add(Me.btnKeluar)
        Me.pnlSidebar.Controls.Add(Me.btnTransaksi)
        Me.pnlSidebar.Controls.Add(Me.btnMenu)
        Me.pnlSidebar.Controls.Add(Me.btnJenisMenu)
        Me.pnlSidebar.Controls.Add(Me.btnDashboard)
        Me.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlSidebar.Location = New System.Drawing.Point(0, 0)
        Me.pnlSidebar.Name = "pnlSidebar"
        Me.pnlSidebar.Size = New System.Drawing.Size(175, 450)
        Me.pnlSidebar.TabIndex = 0
        '
        'pnluser
        '
        Me.pnluser.Controls.Add(Me.lblRole)
        Me.pnluser.Controls.Add(Me.lblUsername)
        Me.pnluser.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnluser.Location = New System.Drawing.Point(0, 343)
        Me.pnluser.Name = "pnluser"
        Me.pnluser.Size = New System.Drawing.Size(175, 56)
        Me.pnluser.TabIndex = 0
        '
        'lblRole
        '
        Me.lblRole.Location = New System.Drawing.Point(59, 30)
        Me.lblRole.Name = "lblRole"
        Me.lblRole.Size = New System.Drawing.Size(100, 23)
        Me.lblRole.TabIndex = 1
        Me.lblRole.Text = "Kasir"
        '
        'lblUsername
        '
        Me.lblUsername.Location = New System.Drawing.Point(49, 0)
        Me.lblUsername.Name = "lblUsername"
        Me.lblUsername.Size = New System.Drawing.Size(100, 23)
        Me.lblUsername.TabIndex = 0
        Me.lblUsername.Text = "Username"
        '
        'btnKeluar
        '
        Me.btnKeluar.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.btnKeluar.FlatAppearance.BorderSize = 0
        Me.btnKeluar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnKeluar.Location = New System.Drawing.Point(0, 399)
        Me.btnKeluar.Name = "btnKeluar"
        Me.btnKeluar.Size = New System.Drawing.Size(175, 51)
        Me.btnKeluar.TabIndex = 5
        Me.btnKeluar.Text = "Keluar"
        Me.btnKeluar.UseVisualStyleBackColor = True
        '
        'btnTransaksi
        '
        Me.btnTransaksi.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnTransaksi.FlatAppearance.BorderSize = 0
        Me.btnTransaksi.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnTransaksi.Location = New System.Drawing.Point(0, 153)
        Me.btnTransaksi.Name = "btnTransaksi"
        Me.btnTransaksi.Size = New System.Drawing.Size(175, 51)
        Me.btnTransaksi.TabIndex = 4
        Me.btnTransaksi.Text = "Transaksi"
        Me.btnTransaksi.UseVisualStyleBackColor = True
        '
        'btnMenu
        '
        Me.btnMenu.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnMenu.FlatAppearance.BorderSize = 0
        Me.btnMenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnMenu.Location = New System.Drawing.Point(0, 102)
        Me.btnMenu.Name = "btnMenu"
        Me.btnMenu.Size = New System.Drawing.Size(175, 51)
        Me.btnMenu.TabIndex = 3
        Me.btnMenu.Text = "Menu"
        Me.btnMenu.UseVisualStyleBackColor = True
        '
        'btnJenisMenu
        '
        Me.btnJenisMenu.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnJenisMenu.FlatAppearance.BorderSize = 0
        Me.btnJenisMenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnJenisMenu.Location = New System.Drawing.Point(0, 51)
        Me.btnJenisMenu.Name = "btnJenisMenu"
        Me.btnJenisMenu.Size = New System.Drawing.Size(175, 51)
        Me.btnJenisMenu.TabIndex = 2
        Me.btnJenisMenu.Text = "Jenis Menu"
        Me.btnJenisMenu.UseVisualStyleBackColor = True
        '
        'btnDashboard
        '
        Me.btnDashboard.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnDashboard.FlatAppearance.BorderSize = 0
        Me.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDashboard.Location = New System.Drawing.Point(0, 0)
        Me.btnDashboard.Name = "btnDashboard"
        Me.btnDashboard.Size = New System.Drawing.Size(175, 51)
        Me.btnDashboard.TabIndex = 1
        Me.btnDashboard.Text = "Dashboard"
        Me.btnDashboard.UseVisualStyleBackColor = True
        '
        'pnlKonten
        '
        Me.pnlKonten.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlKonten.Location = New System.Drawing.Point(0, 0)
        Me.pnlKonten.Name = "pnlKonten"
        Me.pnlKonten.Size = New System.Drawing.Size(800, 450)
        Me.pnlKonten.TabIndex = 1
        '
        'bttnLaporan
        '
        Me.bttnLaporan.Dock = System.Windows.Forms.DockStyle.Top
        Me.bttnLaporan.FlatAppearance.BorderSize = 0
        Me.bttnLaporan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.bttnLaporan.Location = New System.Drawing.Point(0, 204)
        Me.bttnLaporan.Name = "bttnLaporan"
        Me.bttnLaporan.Size = New System.Drawing.Size(175, 51)
        Me.bttnLaporan.TabIndex = 6
        Me.bttnLaporan.Text = "Laporan"
        Me.bttnLaporan.UseVisualStyleBackColor = True
        '
        'FormSideBar
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.pnlSidebar)
        Me.Controls.Add(Me.pnlKonten)
        Me.Name = "FormSideBar"
        Me.Text = "FormUtama"
        Me.pnlSidebar.ResumeLayout(False)
        Me.pnluser.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlSidebar As Panel
    Friend WithEvents btnTransaksi As Button
    Friend WithEvents btnMenu As Button
    Friend WithEvents btnJenisMenu As Button
    Friend WithEvents btnDashboard As Button
    Friend WithEvents btnKeluar As Button
    Friend WithEvents pnlKonten As Panel
    Friend WithEvents pnluser As Panel
    Friend WithEvents lblUsername As Label
    Friend WithEvents lblRole As Label
    Friend WithEvents bttnLaporan As Button
End Class
