Public Class Form1


    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        If txtUsername.Text = "admin" And
                txtPassword.Text = "level300" Then
            Dashboard.Show()
            Me.Hide()
        Else
            MessageBox.Show("Invalid Login Credentials")
        End If
    End Sub
End Class
