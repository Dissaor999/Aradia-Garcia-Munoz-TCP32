<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class cuenta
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
        charlbl = New Label()
        TextBox1 = New TextBox()
        returnbtn = New Button()
        SuspendLayout()
        ' 
        ' charlbl
        ' 
        charlbl.AutoSize = True
        charlbl.Font = New Font("Showcard Gothic", 20.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        charlbl.Location = New Point(56, 46)
        charlbl.Name = "charlbl"
        charlbl.Size = New Size(203, 33)
        charlbl.TabIndex = 0
        charlbl.Text = "Caracteres :"
        ' 
        ' TextBox1
        ' 
        TextBox1.Location = New Point(56, 98)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(132, 25)
        TextBox1.TabIndex = 1
        ' 
        ' returnbtn
        ' 
        returnbtn.Location = New Point(56, 188)
        returnbtn.Name = "returnbtn"
        returnbtn.Size = New Size(103, 41)
        returnbtn.TabIndex = 5
        returnbtn.Text = "Regresar"
        returnbtn.UseVisualStyleBackColor = True
        ' 
        ' cuenta
        ' 
        AutoScaleDimensions = New SizeF(7F, 17F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(454, 260)
        Controls.Add(returnbtn)
        Controls.Add(TextBox1)
        Controls.Add(charlbl)
        Name = "cuenta"
        Text = "cuenta"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents charlbl As Label
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents returnbtn As Button
End Class
