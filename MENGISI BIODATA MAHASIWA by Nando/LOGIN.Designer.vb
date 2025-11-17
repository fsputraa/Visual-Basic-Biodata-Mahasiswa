<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class LOGIN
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(LOGIN))
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.NAMA = New System.Windows.Forms.TextBox()
        Me.NIM = New System.Windows.Forms.TextBox()
        Me.SELAMATDATANG = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.WELCOME = New System.Windows.Forms.Label()
        Me.Timer3 = New System.Windows.Forms.Timer(Me.components)
        Me.WELCOME2 = New System.Windows.Forms.Label()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.bCANCEL = New System.Windows.Forms.Button()
        Me.bLOGIN = New System.Windows.Forms.Button()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(135, 119)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(32, 17)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "NIM"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(135, 145)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(47, 17)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "NAMA"
        '
        'NAMA
        '
        Me.NAMA.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.NAMA.Location = New System.Drawing.Point(179, 138)
        Me.NAMA.Name = "NAMA"
        Me.NAMA.Size = New System.Drawing.Size(132, 23)
        Me.NAMA.TabIndex = 3
        '
        'NIM
        '
        Me.NIM.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.NIM.Location = New System.Drawing.Point(179, 112)
        Me.NIM.Name = "NIM"
        Me.NIM.Size = New System.Drawing.Size(132, 23)
        Me.NIM.TabIndex = 1
        '
        'SELAMATDATANG
        '
        Me.SELAMATDATANG.BackColor = System.Drawing.SystemColors.ButtonShadow
        Me.SELAMATDATANG.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.SELAMATDATANG.Font = New System.Drawing.Font("Microsoft Sans Serif", 35.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SELAMATDATANG.Location = New System.Drawing.Point(-22, -3)
        Me.SELAMATDATANG.Name = "SELAMATDATANG"
        Me.SELAMATDATANG.Size = New System.Drawing.Size(509, 70)
        Me.SELAMATDATANG.TabIndex = 7
        Me.SELAMATDATANG.Text = "  SELAMAT DATANG HARAP LOGIN UNTUK MASUK !!"
        Me.SELAMATDATANG.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.Label11.Location = New System.Drawing.Point(326, 214)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(136, 17)
        Me.Label11.TabIndex = 53
        Me.Label11.Text = "NIM    : 2021210069"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.Label10.Location = New System.Drawing.Point(326, 227)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(205, 17)
        Me.Label10.TabIndex = 52
        Me.Label10.Text = "NAMA : FERNANDO SAPUTRA"
        '
        'Timer1
        '
        Me.Timer1.Enabled = True
        Me.Timer1.Interval = 280
        '
        'WELCOME
        '
        Me.WELCOME.AutoSize = True
        Me.WELCOME.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.WELCOME.Location = New System.Drawing.Point(-149, 288)
        Me.WELCOME.Name = "WELCOME"
        Me.WELCOME.Size = New System.Drawing.Size(2457, 18)
        Me.WELCOME.TabIndex = 57
        Me.WELCOME.Text = resources.GetString("WELCOME.Text")
        '
        'Timer3
        '
        Me.Timer3.Enabled = True
        Me.Timer3.Interval = 200
        '
        'WELCOME2
        '
        Me.WELCOME2.AutoSize = True
        Me.WELCOME2.Location = New System.Drawing.Point(-56, 54)
        Me.WELCOME2.Name = "WELCOME2"
        Me.WELCOME2.Size = New System.Drawing.Size(665, 17)
        Me.WELCOME2.TabIndex = 58
        Me.WELCOME2.Text = "~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~"
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.MENGISI_BIODATA_MAHASIWA_by_Nando.My.Resources.Resources.LOGIN
        Me.PictureBox1.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.PictureBox1.Location = New System.Drawing.Point(12, 100)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(126, 140)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage
        Me.PictureBox1.TabIndex = 55
        Me.PictureBox1.TabStop = False
        '
        'PictureBox2
        '
        Me.PictureBox2.Image = Global.MENGISI_BIODATA_MAHASIWA_by_Nando.My.Resources.Resources.FOTO_MERAH
        Me.PictureBox2.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.PictureBox2.Location = New System.Drawing.Point(331, 100)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(102, 110)
        Me.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox2.TabIndex = 54
        Me.PictureBox2.TabStop = False
        '
        'bCANCEL
        '
        Me.bCANCEL.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.bCANCEL.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.bCANCEL.Image = Global.MENGISI_BIODATA_MAHASIWA_by_Nando.My.Resources.Resources._33
        Me.bCANCEL.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.bCANCEL.Location = New System.Drawing.Point(224, 170)
        Me.bCANCEL.Name = "bCANCEL"
        Me.bCANCEL.Size = New System.Drawing.Size(87, 40)
        Me.bCANCEL.TabIndex = 5
        Me.bCANCEL.Text = "CANCEL"
        Me.bCANCEL.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage
        Me.bCANCEL.UseVisualStyleBackColor = True
        '
        'bLOGIN
        '
        Me.bLOGIN.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.bLOGIN.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.bLOGIN.Image = Global.MENGISI_BIODATA_MAHASIWA_by_Nando.My.Resources.Resources._93
        Me.bLOGIN.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.bLOGIN.Location = New System.Drawing.Point(144, 170)
        Me.bLOGIN.Name = "bLOGIN"
        Me.bLOGIN.Size = New System.Drawing.Size(74, 40)
        Me.bLOGIN.TabIndex = 4
        Me.bLOGIN.Text = "LOGIN"
        Me.bLOGIN.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage
        Me.bLOGIN.UseVisualStyleBackColor = True
        '
        'LOGIN
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 17.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Control
        Me.ClientSize = New System.Drawing.Size(490, 310)
        Me.ControlBox = False
        Me.Controls.Add(Me.WELCOME2)
        Me.Controls.Add(Me.WELCOME)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.PictureBox2)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.SELAMATDATANG)
        Me.Controls.Add(Me.bCANCEL)
        Me.Controls.Add(Me.bLOGIN)
        Me.Controls.Add(Me.NAMA)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.NIM)
        Me.Controls.Add(Me.Label1)
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.HelpButton = True
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "LOGIN"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "LOGIN"
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents bLOGIN As System.Windows.Forms.Button
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents bCANCEL As System.Windows.Forms.Button
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents NAMA As System.Windows.Forms.TextBox
    Friend WithEvents NIM As System.Windows.Forms.TextBox
    Friend WithEvents SELAMATDATANG As System.Windows.Forms.Label
    Private WithEvents PictureBox2 As System.Windows.Forms.PictureBox
    Private WithEvents Label11 As System.Windows.Forms.Label
    Private WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents Timer1 As System.Windows.Forms.Timer
    Private WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents WELCOME As System.Windows.Forms.Label
    Friend WithEvents Timer3 As System.Windows.Forms.Timer
    Friend WithEvents WELCOME2 As System.Windows.Forms.Label

End Class
