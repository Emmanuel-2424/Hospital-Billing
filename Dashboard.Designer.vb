<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Dashboard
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
        btnBilling = New Button()
        btnLoan = New Button()
        btnLogout = New Button()
        SuspendLayout()
        ' 
        ' btnBilling
        ' 
        btnBilling.Location = New Point(38, 51)
        btnBilling.Name = "btnBilling"
        btnBilling.Size = New Size(165, 34)
        btnBilling.TabIndex = 0
        btnBilling.Text = "Hospital Billing"
        btnBilling.UseVisualStyleBackColor = True
        ' 
        ' btnLoan
        ' 
        btnLoan.Location = New Point(38, 131)
        btnLoan.Name = "btnLoan"
        btnLoan.Size = New Size(147, 34)
        btnLoan.TabIndex = 1
        btnLoan.Text = "Student Loan"
        btnLoan.UseVisualStyleBackColor = True
        ' 
        ' btnLogout
        ' 
        btnLogout.Location = New Point(38, 195)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(112, 34)
        btnLogout.TabIndex = 2
        btnLogout.Text = "Logout"
        btnLogout.UseVisualStyleBackColor = True
        ' 
        ' Dashboard
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.DeepSkyBlue
        ClientSize = New Size(800, 450)
        Controls.Add(btnLogout)
        Controls.Add(btnLoan)
        Controls.Add(btnBilling)
        Name = "Dashboard"
        Text = "Dashboard"
        ResumeLayout(False)
    End Sub

    Friend WithEvents btnBilling As Button
    Friend WithEvents btnLoan As Button
    Friend WithEvents btnLogout As Button
End Class
