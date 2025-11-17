<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ISI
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ISI))
        Me.cbJURUSAN = New System.Windows.Forms.ComboBox()
        Me.txtTTL = New System.Windows.Forms.DateTimePicker()
        Me.txtALAMAT = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.cbJK = New System.Windows.Forms.ComboBox()
        Me.LV = New System.Windows.Forms.ListView()
        Me.cbPG = New System.Windows.Forms.ComboBox()
        Me.cbSEMESTER = New System.Windows.Forms.ComboBox()
        Me.txtNIM = New System.Windows.Forms.TextBox()
        Me.txtNAMA = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.WELCOME = New System.Windows.Forms.Label()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.btnKELUAR = New System.Windows.Forms.Button()
        Me.btnHPSPILIHAN = New System.Windows.Forms.Button()
        Me.btnHPSDATA = New System.Windows.Forms.Button()
        Me.btnTAMPILKAN = New System.Windows.Forms.Button()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'cbJURUSAN
        '
        Me.cbJURUSAN.FormattingEnabled = True
        Me.cbJURUSAN.Location = New System.Drawing.Point(679, 177)
        Me.cbJURUSAN.Margin = New System.Windows.Forms.Padding(4)
        Me.cbJURUSAN.Name = "cbJURUSAN"
        Me.cbJURUSAN.Size = New System.Drawing.Size(228, 24)
        Me.cbJURUSAN.TabIndex = 75
        '
        'txtTTL
        '
        Me.txtTTL.Location = New System.Drawing.Point(173, 207)
        Me.txtTTL.Margin = New System.Windows.Forms.Padding(4)
        Me.txtTTL.Name = "txtTTL"
        Me.txtTTL.Size = New System.Drawing.Size(220, 22)
        Me.txtTTL.TabIndex = 74
        '
        'txtALAMAT
        '
        Me.txtALAMAT.Location = New System.Drawing.Point(679, 244)
        Me.txtALAMAT.Margin = New System.Windows.Forms.Padding(4)
        Me.txtALAMAT.Name = "txtALAMAT"
        Me.txtALAMAT.Size = New System.Drawing.Size(228, 22)
        Me.txtALAMAT.TabIndex = 73
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.Label9.Location = New System.Drawing.Point(484, 249)
        Me.Label9.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(63, 17)
        Me.Label9.TabIndex = 72
        Me.Label9.Text = "ALAMAT"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.Label8.Location = New System.Drawing.Point(37, 252)
        Me.Label8.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(109, 17)
        Me.Label8.TabIndex = 71
        Me.Label8.Text = "JENIS KELAMIN"
        '
        'cbJK
        '
        Me.cbJK.FormattingEnabled = True
        Me.cbJK.Location = New System.Drawing.Point(173, 240)
        Me.cbJK.Margin = New System.Windows.Forms.Padding(4)
        Me.cbJK.Name = "cbJK"
        Me.cbJK.Size = New System.Drawing.Size(220, 24)
        Me.cbJK.TabIndex = 70
        '
        'LV
        '
        Me.LV.BackColor = System.Drawing.Color.DarkGray
        Me.LV.GridLines = True
        Me.LV.Location = New System.Drawing.Point(41, 284)
        Me.LV.Margin = New System.Windows.Forms.Padding(4)
        Me.LV.Name = "LV"
        Me.LV.Size = New System.Drawing.Size(865, 271)
        Me.LV.TabIndex = 64
        Me.LV.UseCompatibleStateImageBehavior = False
        '
        'cbPG
        '
        Me.cbPG.FormattingEnabled = True
        Me.cbPG.Location = New System.Drawing.Point(679, 144)
        Me.cbPG.Margin = New System.Windows.Forms.Padding(4)
        Me.cbPG.Name = "cbPG"
        Me.cbPG.Size = New System.Drawing.Size(228, 24)
        Me.cbPG.TabIndex = 63
        '
        'cbSEMESTER
        '
        Me.cbSEMESTER.FormattingEnabled = True
        Me.cbSEMESTER.Location = New System.Drawing.Point(679, 210)
        Me.cbSEMESTER.Margin = New System.Windows.Forms.Padding(4)
        Me.cbSEMESTER.Name = "cbSEMESTER"
        Me.cbSEMESTER.Size = New System.Drawing.Size(228, 24)
        Me.cbSEMESTER.TabIndex = 62
        '
        'txtNIM
        '
        Me.txtNIM.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtNIM.Location = New System.Drawing.Point(173, 140)
        Me.txtNIM.Margin = New System.Windows.Forms.Padding(4)
        Me.txtNIM.Name = "txtNIM"
        Me.txtNIM.Size = New System.Drawing.Size(220, 23)
        Me.txtNIM.TabIndex = 61
        '
        'txtNAMA
        '
        Me.txtNAMA.Location = New System.Drawing.Point(173, 172)
        Me.txtNAMA.Margin = New System.Windows.Forms.Padding(4)
        Me.txtNAMA.Name = "txtNAMA"
        Me.txtNAMA.Size = New System.Drawing.Size(220, 22)
        Me.txtNAMA.TabIndex = 60
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.Label7.Location = New System.Drawing.Point(37, 215)
        Me.Label7.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(119, 17)
        Me.Label7.TabIndex = 59
        Me.Label7.Text = "TANGGAL LAHIR"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.Label6.Location = New System.Drawing.Point(484, 151)
        Me.Label6.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(147, 17)
        Me.Label6.TabIndex = 58
        Me.Label6.Text = "PERGURUAN TINGGI"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.Label5.Location = New System.Drawing.Point(484, 182)
        Me.Label5.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(73, 17)
        Me.Label5.TabIndex = 57
        Me.Label5.Text = "JURUSAN"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.Label4.Location = New System.Drawing.Point(484, 215)
        Me.Label4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(83, 17)
        Me.Label4.TabIndex = 56
        Me.Label4.Text = "SEMESTER"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.Label3.Location = New System.Drawing.Point(37, 181)
        Me.Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(47, 17)
        Me.Label3.TabIndex = 55
        Me.Label3.Text = "NAMA"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.Label2.Location = New System.Drawing.Point(37, 149)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(32, 17)
        Me.Label2.TabIndex = 54
        Me.Label2.Text = "NIM"
        '
        'Label1
        '
        Me.Label1.BackColor = System.Drawing.Color.White
        Me.Label1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Label1.Font = New System.Drawing.Font("Arial", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.Label1.Location = New System.Drawing.Point(-29, -5)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(1005, 127)
        Me.Label1.TabIndex = 53
        Me.Label1.Text = "  BIODATA MAHASISWA UNIVERSITAS PRABUMULIH"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.BackColor = System.Drawing.Color.White
        Me.Label10.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.Location = New System.Drawing.Point(151, 71)
        Me.Label10.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(590, 18)
        Me.Label10.TabIndex = 77
        Me.Label10.Text = "   JL. Patra No.50, Sukaraja, Kota Prabumulih. Sumatra Selatan 31111, (0713) 3224" & _
            "18." & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        '
        'Timer1
        '
        Me.Timer1.Enabled = True
        Me.Timer1.Interval = 250
        '
        'WELCOME
        '
        Me.WELCOME.AutoSize = True
        Me.WELCOME.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.WELCOME.Location = New System.Drawing.Point(-195, 631)
        Me.WELCOME.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.WELCOME.Name = "WELCOME"
        Me.WELCOME.Size = New System.Drawing.Size(1896, 20)
        Me.WELCOME.TabIndex = 80
        Me.WELCOME.Text = resources.GetString("WELCOME.Text")
        '
        'PictureBox1
        '
        Me.PictureBox1.BackColor = System.Drawing.Color.White
        Me.PictureBox1.Image = Global.MENGISI_BIODATA_MAHASIWA_by_Nando.My.Resources.Resources.LOGO_STMIK
        Me.PictureBox1.Location = New System.Drawing.Point(21, -5)
        Me.PictureBox1.Margin = New System.Windows.Forms.Padding(4)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(121, 116)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 79
        Me.PictureBox1.TabStop = False
        '
        'PictureBox2
        '
        Me.PictureBox2.BackColor = System.Drawing.Color.White
        Me.PictureBox2.Image = Global.MENGISI_BIODATA_MAHASIWA_by_Nando.My.Resources.Resources.PRABU_removebg_preview__2_
        Me.PictureBox2.Location = New System.Drawing.Point(793, -5)
        Me.PictureBox2.Margin = New System.Windows.Forms.Padding(4)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(136, 116)
        Me.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox2.TabIndex = 78
        Me.PictureBox2.TabStop = False
        '
        'btnKELUAR
        '
        Me.btnKELUAR.BackColor = System.Drawing.Color.White
        Me.btnKELUAR.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnKELUAR.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold)
        Me.btnKELUAR.Image = Global.MENGISI_BIODATA_MAHASIWA_by_Nando.My.Resources.Resources._57
        Me.btnKELUAR.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnKELUAR.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.btnKELUAR.Location = New System.Drawing.Point(793, 564)
        Me.btnKELUAR.Margin = New System.Windows.Forms.Padding(4)
        Me.btnKELUAR.Name = "btnKELUAR"
        Me.btnKELUAR.Size = New System.Drawing.Size(115, 44)
        Me.btnKELUAR.TabIndex = 69
        Me.btnKELUAR.Text = " KELUAR"
        Me.btnKELUAR.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnKELUAR.UseVisualStyleBackColor = False
        '
        'btnHPSPILIHAN
        '
        Me.btnHPSPILIHAN.BackColor = System.Drawing.Color.White
        Me.btnHPSPILIHAN.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnHPSPILIHAN.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold)
        Me.btnHPSPILIHAN.Image = Global.MENGISI_BIODATA_MAHASIWA_by_Nando.My.Resources.Resources._38
        Me.btnHPSPILIHAN.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnHPSPILIHAN.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.btnHPSPILIHAN.Location = New System.Drawing.Point(332, 564)
        Me.btnHPSPILIHAN.Margin = New System.Windows.Forms.Padding(4)
        Me.btnHPSPILIHAN.Name = "btnHPSPILIHAN"
        Me.btnHPSPILIHAN.Size = New System.Drawing.Size(159, 44)
        Me.btnHPSPILIHAN.TabIndex = 68
        Me.btnHPSPILIHAN.Text = "HAPUS PILIHAN"
        Me.btnHPSPILIHAN.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnHPSPILIHAN.UseVisualStyleBackColor = False
        '
        'btnHPSDATA
        '
        Me.btnHPSDATA.BackColor = System.Drawing.Color.White
        Me.btnHPSDATA.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnHPSDATA.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold)
        Me.btnHPSDATA.Image = Global.MENGISI_BIODATA_MAHASIWA_by_Nando.My.Resources.Resources._33
        Me.btnHPSDATA.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnHPSDATA.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.btnHPSDATA.Location = New System.Drawing.Point(183, 564)
        Me.btnHPSDATA.Margin = New System.Windows.Forms.Padding(4)
        Me.btnHPSDATA.Name = "btnHPSDATA"
        Me.btnHPSDATA.Size = New System.Drawing.Size(141, 44)
        Me.btnHPSDATA.TabIndex = 67
        Me.btnHPSDATA.Text = "HAPUS DATA"
        Me.btnHPSDATA.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnHPSDATA.UseVisualStyleBackColor = False
        '
        'btnTAMPILKAN
        '
        Me.btnTAMPILKAN.BackColor = System.Drawing.Color.White
        Me.btnTAMPILKAN.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnTAMPILKAN.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold)
        Me.btnTAMPILKAN.Image = Global.MENGISI_BIODATA_MAHASIWA_by_Nando.My.Resources.Resources._87
        Me.btnTAMPILKAN.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnTAMPILKAN.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.btnTAMPILKAN.Location = New System.Drawing.Point(41, 564)
        Me.btnTAMPILKAN.Margin = New System.Windows.Forms.Padding(4)
        Me.btnTAMPILKAN.Name = "btnTAMPILKAN"
        Me.btnTAMPILKAN.Size = New System.Drawing.Size(133, 44)
        Me.btnTAMPILKAN.TabIndex = 65
        Me.btnTAMPILKAN.Text = "TAMPILKAN"
        Me.btnTAMPILKAN.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnTAMPILKAN.UseVisualStyleBackColor = False
        '
        'ISI
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.DarkCyan
        Me.ClientSize = New System.Drawing.Size(944, 672)
        Me.ControlBox = False
        Me.Controls.Add(Me.WELCOME)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.PictureBox2)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.cbJURUSAN)
        Me.Controls.Add(Me.txtTTL)
        Me.Controls.Add(Me.txtALAMAT)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.cbJK)
        Me.Controls.Add(Me.btnKELUAR)
        Me.Controls.Add(Me.btnHPSPILIHAN)
        Me.Controls.Add(Me.btnHPSDATA)
        Me.Controls.Add(Me.btnTAMPILKAN)
        Me.Controls.Add(Me.LV)
        Me.Controls.Add(Me.cbPG)
        Me.Controls.Add(Me.cbSEMESTER)
        Me.Controls.Add(Me.txtNIM)
        Me.Controls.Add(Me.txtNAMA)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "ISI"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "BIODATA MAHASISWA UNIVERSITAS PRABUMULIH"
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Private WithEvents cbJURUSAN As System.Windows.Forms.ComboBox
    Private WithEvents txtTTL As System.Windows.Forms.DateTimePicker
    Private WithEvents txtALAMAT As System.Windows.Forms.TextBox
    Private WithEvents Label9 As System.Windows.Forms.Label
    Private WithEvents Label8 As System.Windows.Forms.Label
    Private WithEvents cbJK As System.Windows.Forms.ComboBox
    Private WithEvents btnKELUAR As System.Windows.Forms.Button
    Private WithEvents btnHPSPILIHAN As System.Windows.Forms.Button
    Private WithEvents btnHPSDATA As System.Windows.Forms.Button
    Private WithEvents btnTAMPILKAN As System.Windows.Forms.Button
    Private WithEvents LV As System.Windows.Forms.ListView
    Private WithEvents cbPG As System.Windows.Forms.ComboBox
    Private WithEvents cbSEMESTER As System.Windows.Forms.ComboBox
    Private WithEvents txtNIM As System.Windows.Forms.TextBox
    Private WithEvents txtNAMA As System.Windows.Forms.TextBox
    Private WithEvents Label7 As System.Windows.Forms.Label
    Private WithEvents Label6 As System.Windows.Forms.Label
    Private WithEvents Label5 As System.Windows.Forms.Label
    Private WithEvents Label4 As System.Windows.Forms.Label
    Private WithEvents Label3 As System.Windows.Forms.Label
    Private WithEvents Label2 As System.Windows.Forms.Label
    Private WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents PictureBox2 As System.Windows.Forms.PictureBox
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents Timer1 As System.Windows.Forms.Timer
    Friend WithEvents WELCOME As System.Windows.Forms.Label
End Class
