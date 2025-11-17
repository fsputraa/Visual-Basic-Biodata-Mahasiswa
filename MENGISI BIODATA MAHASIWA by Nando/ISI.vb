Public Class ISI
    Dim LOGIN As Integer
    Dim TEKS2 As String
    Private Sub ISI_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        TEKS2 = WELCOME.Text
        txtNIM.Text = "2021210069"
        txtNAMA.Text = "FERNANDO SAPUTRA"
        LV.Columns.Add("NIM", 80, HorizontalAlignment.Left)
        LV.Columns.Add("NAMA", 150, HorizontalAlignment.Center)
        LV.Columns.Add("TANGGAL LAHIR", 100, HorizontalAlignment.Center)
        LV.Columns.Add("JENIS KELAMIN", 95, HorizontalAlignment.Left)
        LV.Columns.Add("PERGURUAN TINGGI", 130, HorizontalAlignment.Center)
        LV.Columns.Add(" JURUSAN", 180, HorizontalAlignment.Center)
        LV.Columns.Add("SEMESTER", 75, HorizontalAlignment.Center)
        LV.Columns.Add("ALAMAT", 300, HorizontalAlignment.Center)
        cbJK.Items.Add("LAKI - LAKI")
        cbJK.Items.Add("PEREMPUAN")
        cbJURUSAN.Items.Add("EKONOMI MANAJEMEN (S1)")
        cbJURUSAN.Items.Add("EKONOMI AKUTANSI (S1)")
        cbJURUSAN.Items.Add("SISTEM INFORMASI (S1)")
        cbJURUSAN.Items.Add("KOMPUTERISASI AKUNTASI (D3)")
        cbJURUSAN.Items.Add("TEKNIK PERTAMBANGAN (D3)")
        cbSEMESTER.Items.Add("SATU")
        cbSEMESTER.Items.Add("DUA")
        cbSEMESTER.Items.Add("TIGA")
        cbSEMESTER.Items.Add("EMPAT")
        cbSEMESTER.Items.Add("SATU")
        cbSEMESTER.Items.Add("LIMA")
        cbSEMESTER.Items.Add("ENAM")
        cbSEMESTER.Items.Add("TUJUH")
        cbSEMESTER.Items.Add("DELAPAN")
        cbPG.Items.Add("STIE PRABUMULIH")
        cbPG.Items.Add("STMIK PRABUMULIH")
        cbPG.Items.Add("STIT PRABUMULIH")
        LV.View = View.Details
        LV.GridLines = True
        LV.FullRowSelect = True
    End Sub
    Private Sub btnTAMPILKAN_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnTAMPILKAN.Click
        If txtNIM.Text <> "" And txtNAMA.Text <> "" And txtTTL.Text <> "" And cbJK.Text <> "" And cbPG.Text <> "" And cbJURUSAN.Text <> "" And cbSEMESTER.Text <> "" And txtALAMAT.Text <> "" Then
            Dim TAMPILKAN As New ListViewItem
            TAMPILKAN.Text = txtNIM.Text
            TAMPILKAN.SubItems.Add(txtNAMA.Text)
            TAMPILKAN.SubItems.Add(txtTTL.Text)
            TAMPILKAN.SubItems.Add(cbJK.Text)
            TAMPILKAN.SubItems.Add(cbPG.Text)
            TAMPILKAN.SubItems.Add(cbJURUSAN.Text)
            TAMPILKAN.SubItems.Add(cbSEMESTER.Text)
            TAMPILKAN.SubItems.Add(txtALAMAT.Text)
            LV.Items.Add(TAMPILKAN)
            Call DELETE()
        Else
            MsgBox("Masih Ada Data Yang Kosong", MsgBoxStyle.Exclamation, "Info")
        End If
    End Sub
    Private Sub btnKELUAR_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnKELUAR.Click
        Dim PESAN As String
        PESAN = MsgBox("Yakin Ingin Keluar ?", MsgBoxStyle.Question + vbYesNo, "Terima Kasih !!  Jangan Lupa Kembali >_<")
        If PESAN = vbYes Then
            End
        End If
    End Sub
    Private Sub btnHPSDATA_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHPSDATA.Click
        Call DELETE()
        LV.Items.Clear()
    End Sub
    Private Sub btnHPSPILIHAN_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHPSPILIHAN.Click
        LV.Items.Remove(LV.SelectedItems(0))
    End Sub
    Private Sub txtNIM_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtNIM.KeyPress
        If e.KeyChar = Chr(13) Then txtNAMA.Focus()
    End Sub
    Private Sub txtNAMA_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtNAMA.KeyPress
        If e.KeyChar = Chr(13) Then txtTTL.Focus()
    End Sub
    Private Sub txtTTL_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtTTL.KeyPress
        If e.KeyChar = Chr(13) Then cbJK.Focus()
    End Sub
    Private Sub cbJK_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles cbJK.KeyPress
        If e.KeyChar = Chr(13) Then cbPG.Focus()
    End Sub
    Private Sub cbPG_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles cbPG.KeyPress
        If e.KeyChar = Chr(13) Then cbJURUSAN.Focus()
    End Sub
    Private Sub cbJURUSAN_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles cbJURUSAN.KeyPress
        If e.KeyChar = Chr(13) Then cbSEMESTER.Focus()
    End Sub
    Private Sub cbSEMESTER_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles cbSEMESTER.KeyPress
        If e.KeyChar = Chr(13) Then txtALAMAT.Focus()
    End Sub
    Private Sub txtALAMAT_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtALAMAT.KeyPress
        If e.KeyChar = Chr(13) Then btnTAMPILKAN.Focus()
    End Sub
    Sub DELETE()
        txtNIM.Text = ""
        txtNAMA.Text = ""
        txtTTL.Text = ""
        cbJK.Text = ""
        cbPG.Text = ""
        cbJURUSAN.Text = ""
        cbSEMESTER.Text = ""
        txtALAMAT.Text = ""
        txtNIM.Focus()
    End Sub
    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        WELCOME.Text = LOGIN
        TEKS2 = Microsoft.VisualBasic.Right(TEKS2, Len(TEKS2) - 1) & Microsoft.VisualBasic.Left(TEKS2, 1)
        WELCOME.Text = TEKS2
    End Sub
End Class