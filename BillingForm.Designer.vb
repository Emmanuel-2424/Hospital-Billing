<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class BillingForm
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
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        txtPatient = New TextBox()
        cmbWard = New ComboBox()
        txtDays = New TextBox()
        Label5 = New Label()
        chkLab = New CheckBox()
        chkXray = New CheckBox()
        chkSurgery = New CheckBox()
        btnCalculate = New Button()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(337, 21)
        Label1.Name = "Label1"
        Label1.Size = New Size(102, 25)
        Label1.TabIndex = 0
        Label1.Text = "Patient Info"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(34, 84)
        Label2.Name = "Label2"
        Label2.Size = New Size(117, 25)
        Label2.TabIndex = 1
        Label2.Text = "Patient Name"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(34, 140)
        Label3.Name = "Label3"
        Label3.Size = New Size(96, 25)
        Label3.TabIndex = 2
        Label3.Text = "Ward Type"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(34, 187)
        Label4.Name = "Label4"
        Label4.Size = New Size(131, 25)
        Label4.TabIndex = 3
        Label4.Text = "Days Admitted"
        ' 
        ' txtPatient
        ' 
        txtPatient.Location = New Point(159, 78)
        txtPatient.Name = "txtPatient"
        txtPatient.Size = New Size(150, 31)
        txtPatient.TabIndex = 4
        ' 
        ' cmbWard
        ' 
        cmbWard.FormattingEnabled = True
        cmbWard.Items.AddRange(New Object() {"General Ward-200", "Semi Private-350", "Private-500"})
        cmbWard.Location = New Point(159, 132)
        cmbWard.Name = "cmbWard"
        cmbWard.Size = New Size(182, 33)
        cmbWard.TabIndex = 5
        ' 
        ' txtDays
        ' 
        txtDays.Location = New Point(191, 187)
        txtDays.Name = "txtDays"
        txtDays.Size = New Size(150, 31)
        txtDays.TabIndex = 6
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(606, 73)
        Label5.Name = "Label5"
        Label5.Size = New Size(162, 25)
        Label5.TabIndex = 7
        Label5.Text = "Additional Services"
        ' 
        ' chkLab
        ' 
        chkLab.AutoSize = True
        chkLab.Location = New Point(595, 141)
        chkLab.Name = "chkLab"
        chkLab.Size = New Size(124, 29)
        chkLab.TabIndex = 8
        chkLab.Text = "Laboratory"
        chkLab.UseVisualStyleBackColor = True
        ' 
        ' chkXray
        ' 
        chkXray.AutoSize = True
        chkXray.Location = New Point(600, 190)
        chkXray.Name = "chkXray"
        chkXray.Size = New Size(85, 29)
        chkXray.TabIndex = 9
        chkXray.Text = "X-Ray"
        chkXray.UseVisualStyleBackColor = True
        ' 
        ' chkSurgery
        ' 
        chkSurgery.AutoSize = True
        chkSurgery.Location = New Point(595, 257)
        chkSurgery.Name = "chkSurgery"
        chkSurgery.Size = New Size(99, 29)
        chkSurgery.TabIndex = 10
        chkSurgery.Text = "Surgery"
        chkSurgery.UseVisualStyleBackColor = True
        ' 
        ' btnCalculate
        ' 
        btnCalculate.BackColor = Color.White
        btnCalculate.Location = New Point(315, 296)
        btnCalculate.Name = "btnCalculate"
        btnCalculate.Size = New Size(112, 34)
        btnCalculate.TabIndex = 11
        btnCalculate.Text = "Calculate"
        btnCalculate.UseVisualStyleBackColor = False
        ' 
        ' BillingForm
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.DeepSkyBlue
        ClientSize = New Size(800, 450)
        Controls.Add(btnCalculate)
        Controls.Add(chkSurgery)
        Controls.Add(chkXray)
        Controls.Add(chkLab)
        Controls.Add(Label5)
        Controls.Add(txtDays)
        Controls.Add(cmbWard)
        Controls.Add(txtPatient)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "BillingForm"
        Text = "BillingForm"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents txtPatient As TextBox
    Friend WithEvents cmbWard As ComboBox
    Friend WithEvents txtDays As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents chkLab As CheckBox
    Friend WithEvents chkXray As CheckBox
    Friend WithEvents chkSurgery As CheckBox
    Friend WithEvents btnCalculate As Button
End Class
