Public Class LoanForm


    Private Sub btnCalculate_Click(sender As Object, e As EventArgs) Handles btnCalculate.Click
        Dim amount As Double
        Dim years As Integer
        Dim interest As Double

        amount = Val(txtAmount.Text)
        years = Val(txtYears.Text)
        Dim total = amount + (amount * interest * years)
        MessageBox.Show("Total Loan Repayment=" & total)
    End Sub
End Class