<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class LoanForm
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
        txtStudent = New TextBox()
        txtAmount = New TextBox()
        txtYears = New TextBox()
        btnCalculate = New Button()
        SuspendLayout()
        ' 
        ' txtStudent
        ' 
        txtStudent.Location = New Point(36, 35)
        txtStudent.Name = "txtStudent"
        txtStudent.Size = New Size(150, 31)
        txtStudent.TabIndex = 0
        ' 
        ' txtAmount
        ' 
        txtAmount.Location = New Point(36, 105)
        txtAmount.Name = "txtAmount"
        txtAmount.Size = New Size(150, 31)
        txtAmount.TabIndex = 1
        ' 
        ' txtYears
        ' 
        txtYears.Location = New Point(36, 201)
        txtYears.Name = "txtYears"
        txtYears.Size = New Size(150, 31)
        txtYears.TabIndex = 2
        ' 
        ' btnCalculate
        ' 
        btnCalculate.Location = New Point(62, 275)
        btnCalculate.Name = "btnCalculate"
        btnCalculate.Size = New Size(112, 34)
        btnCalculate.TabIndex = 3
        btnCalculate.Text = " Calculate"
        btnCalculate.UseVisualStyleBackColor = True
        ' 
        ' LoanForm
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.DeepSkyBlue
        ClientSize = New Size(800, 450)
        Controls.Add(btnCalculate)
        Controls.Add(txtYears)
        Controls.Add(txtAmount)
        Controls.Add(txtStudent)
        Name = "LoanForm"
        Text = "LoanForm"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtStudent As TextBox
    Friend WithEvents txtAmount As TextBox
    Friend WithEvents txtYears As TextBox
    Friend WithEvents btnCalculate As Button
End Class
