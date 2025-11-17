Public Class LOGIN
    Dim SELAMAT As Integer
    Dim TEKS As String
    Dim LOGIN As Integer
    Dim TEKS2 As String
    Private Sub LOGIN_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        NIM.Text = "2021210069"
        NAMA.Text = "FERNANDO SAPUTRA"
        NIM.Focus()
        TEKS = SELAMATDATANG.Text
        TEKS2 = WELCOME.Text
    End Sub
    Private Sub bLOGIN_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles bLOGIN.Click
        If NIM.Text = "" And NAMA.Text = "" Then
            MsgBox("NIM & NAMA TIDAK BOLEH KOSONG", MsgBoxStyle.Exclamation, "Login Kembali Untuk Masuk")
            NIM.Focus()
        ElseIf NIM.Text = "2021210069" And NAMA.Text = "FERNANDO SAPUTRA" Then
            MsgBox("HELLO SIR, WELCOME  -Mr.Nando", MsgBoxStyle.Information, "LOGIN BERHASIL")
            ISI.Show()
            Me.Hide()
        Else
            MsgBox("NIM & NAMA SALAH", MsgBoxStyle.Critical, "LOGIN KEMBALI")
            Call HAPUS()
            NIM.Focus()
        End If
    End Sub
    Private Sub NIM_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles NIM.KeyPress
        If e.KeyChar = Chr(13) Then NAMA.Focus()
    End Sub
    Private Sub NAMA_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles NAMA.KeyPress
        If e.KeyChar = Chr(13) Then bLOGIN.Focus()
    End Sub
    Sub HAPUS()
        NIM.Text = ""
        NAMA.Text = ""
    End Sub
    Private Sub bCANCEL_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles bCANCEL.Click
        Dim PESAN As String
        PESAN = MsgBox("Yakin Ingin Keluar ?", MsgBoxStyle.Question + vbYesNo, "Konfirmasi")
        If PESAN = vbYes Then
            End
        End If
    End Sub
    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        SELAMATDATANG.Text = SELAMAT
        TEKS = Microsoft.VisualBasic.Right(TEKS, Len(TEKS) - 1) & Microsoft.VisualBasic.Left(TEKS, 1)
        SELAMATDATANG.Text = TEKS
    End Sub
    Private Sub Timer3_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer3.Tick
        WELCOME.Text = LOGIN
        TEKS2 = Microsoft.VisualBasic.Right(TEKS2, Len(TEKS2) - 1) & Microsoft.VisualBasic.Left(TEKS2, 1)
        WELCOME.Text = TEKS2
    End Sub
End Class
