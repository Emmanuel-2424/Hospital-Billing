Public Class BillingForm

    Private Sub btnCalculate_Click(sender As Object, e As EventArgs) Handles btnCalculate.Click
        Dim wardRate As Integer
        Dim days As Integer
        Dim treatment As Integer = 0

        days = Val(txtDays.Text)

        If cmbWard.Text.Contains("General") Then
            wardRate = 200
        Else
            If cmbWard.Text.Contains("Semi") Then
                wardRate = 350
            Else
                If cmbWard.Text.Contains("Private") Then
                    wardRate = 500
                End If
                If chkLab.Checked Then
                    treatment += 150

                End If
                If chkXray.Checked Then
                    treatment += 100

                End If
                If chkSurgery.Checked Then
                    treatment += 1000
                End If

                Dim wardCharges = wardRate * days
                Dim subtotal = wardCharges + treatment
                Dim vat = subtotal * 0.12
                Dim total = subtotal + vat
                MessageBox.Show("Total Bill=" & total)


            End If

            End If
    End Sub
End Class