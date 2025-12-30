<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class estado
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
        bloqbtn = New Button()
        desbtn = New Button()
        txttest = New TextBox()
        returnbtn = New Button()
        SuspendLayout()
        ' 
        ' bloqbtn
        ' 
        bloqbtn.Location = New Point(40, 93)
        bloqbtn.Name = "bloqbtn"
        bloqbtn.Size = New Size(88, 31)
        bloqbtn.TabIndex = 0
        bloqbtn.Text = "Bloquea"
        bloqbtn.UseVisualStyleBackColor = True
        ' 
        ' desbtn
        ' 
        desbtn.Location = New Point(167, 93)
        desbtn.Name = "desbtn"
        desbtn.Size = New Size(85, 31)
        desbtn.TabIndex = 1
        desbtn.Text = "Desloquea"
        desbtn.UseVisualStyleBackColor = True
        ' 
        ' txttest
        ' 
        txttest.Location = New Point(40, 38)
        txttest.Name = "txttest"
        txttest.Size = New Size(212, 25)
        txttest.TabIndex = 2
        ' 
        ' returnbtn
        ' 
        returnbtn.Location = New Point(96, 158)
        returnbtn.Name = "returnbtn"
        returnbtn.Size = New Size(103, 41)
        returnbtn.TabIndex = 6
        returnbtn.Text = "Regresar"
        returnbtn.UseVisualStyleBackColor = True
        ' 
        ' estado
        ' 
        AutoScaleDimensions = New SizeF(7F, 17F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(288, 237)
        Controls.Add(returnbtn)
        Controls.Add(txttest)
        Controls.Add(desbtn)
        Controls.Add(bloqbtn)
        Name = "estado"
        Text = "estado"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents bloqbtn As Button
    Friend WithEvents desbtn As Button
    Friend WithEvents txttest As TextBox
    Friend WithEvents returnbtn As Button
End Class
