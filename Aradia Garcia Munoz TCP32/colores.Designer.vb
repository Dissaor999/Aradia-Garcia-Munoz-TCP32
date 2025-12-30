<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class colores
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
        redbtn = New Button()
        bluebtn = New Button()
        grenbtn = New Button()
        returnbtn = New Button()
        SuspendLayout()
        ' 
        ' redbtn
        ' 
        redbtn.Location = New Point(46, 39)
        redbtn.Name = "redbtn"
        redbtn.Size = New Size(75, 23)
        redbtn.TabIndex = 0
        redbtn.Text = "Rojo"
        redbtn.UseVisualStyleBackColor = True
        ' 
        ' bluebtn
        ' 
        bluebtn.Location = New Point(46, 84)
        bluebtn.Name = "bluebtn"
        bluebtn.Size = New Size(75, 23)
        bluebtn.TabIndex = 1
        bluebtn.Text = "Azul"
        bluebtn.UseVisualStyleBackColor = True
        ' 
        ' grenbtn
        ' 
        grenbtn.Location = New Point(46, 124)
        grenbtn.Name = "grenbtn"
        grenbtn.Size = New Size(75, 23)
        grenbtn.TabIndex = 2
        grenbtn.Text = "Verde"
        grenbtn.UseVisualStyleBackColor = True
        ' 
        ' returnbtn
        ' 
        returnbtn.Location = New Point(46, 168)
        returnbtn.Name = "returnbtn"
        returnbtn.Size = New Size(75, 26)
        returnbtn.TabIndex = 6
        returnbtn.Text = "Regresar"
        returnbtn.UseVisualStyleBackColor = True
        ' 
        ' colores
        ' 
        AutoScaleDimensions = New SizeF(7F, 17F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(214, 216)
        Controls.Add(returnbtn)
        Controls.Add(grenbtn)
        Controls.Add(bluebtn)
        Controls.Add(redbtn)
        Name = "colores"
        Text = "colores"
        ResumeLayout(False)
    End Sub

    Friend WithEvents redbtn As Button
    Friend WithEvents bluebtn As Button
    Friend WithEvents grenbtn As Button
    Friend WithEvents returnbtn As Button
End Class
