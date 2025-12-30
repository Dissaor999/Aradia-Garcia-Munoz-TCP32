<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Sumar
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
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

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        num1 = New TextBox()
        num2 = New TextBox()
        sumarbtn = New Button()
        sumalbl = New Label()
        returnbtn = New Button()
        SuspendLayout()
        ' 
        ' num1
        ' 
        num1.Location = New Point(112, 80)
        num1.Name = "num1"
        num1.Size = New Size(100, 25)
        num1.TabIndex = 0
        ' 
        ' num2
        ' 
        num2.Location = New Point(112, 131)
        num2.Name = "num2"
        num2.Size = New Size(100, 25)
        num2.TabIndex = 1
        ' 
        ' sumarbtn
        ' 
        sumarbtn.Location = New Point(261, 80)
        sumarbtn.Name = "sumarbtn"
        sumarbtn.Size = New Size(133, 76)
        sumarbtn.TabIndex = 2
        sumarbtn.Text = "Sumar"
        sumarbtn.UseVisualStyleBackColor = True
        ' 
        ' sumalbl
        ' 
        sumalbl.AutoSize = True
        sumalbl.Font = New Font("Elephant", 47.9999924F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        sumalbl.Location = New Point(261, 219)
        sumalbl.Name = "sumalbl"
        sumalbl.Size = New Size(0, 83)
        sumalbl.TabIndex = 3
        ' 
        ' returnbtn
        ' 
        returnbtn.Location = New Point(261, 363)
        returnbtn.Name = "returnbtn"
        returnbtn.Size = New Size(103, 41)
        returnbtn.TabIndex = 4
        returnbtn.Text = "Regresar"
        returnbtn.UseVisualStyleBackColor = True
        ' 
        ' Sumar
        ' 
        AutoScaleDimensions = New SizeF(7F, 17F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(525, 487)
        Controls.Add(returnbtn)
        Controls.Add(sumalbl)
        Controls.Add(sumarbtn)
        Controls.Add(num2)
        Controls.Add(num1)
        Name = "Sumar"
        Text = "Sumar"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents num1 As TextBox
    Friend WithEvents num2 As TextBox
    Friend WithEvents sumarbtn As Button
    Friend WithEvents sumalbl As Label
    Friend WithEvents returnbtn As Button
End Class
