Public Class Dashboard
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles btnLogout.Click

    End Sub

    Private Sub btnBilling_Click(sender As Object, e As EventArgs) Handles btnBilling.Click
        BillingForm.Show()
    End Sub

    Private Sub btnLoan_Click(sender As Object, e As EventArgs) Handles btnLoan.Click
        LoanForm.Show()
    End Sub
End Class