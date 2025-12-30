<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class mensaje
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
        returnbtn = New Button()
        msgtxt = New TextBox()
        Label1 = New Label()
        msgbtn = New Button()
        SuspendLayout()
        ' 
        ' returnbtn
        ' 
        returnbtn.Location = New Point(544, 144)
        returnbtn.Name = "returnbtn"
        returnbtn.Size = New Size(103, 41)
        returnbtn.TabIndex = 6
        returnbtn.Text = "Regresar"
        returnbtn.UseVisualStyleBackColor = True
        ' 
        ' msgtxt
        ' 
        msgtxt.Location = New Point(90, 84)
        msgtxt.Name = "msgtxt"
        msgtxt.Size = New Size(557, 25)
        msgtxt.TabIndex = 7
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Showcard Gothic", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(90, 49)
        Label1.Name = "Label1"
        Label1.Size = New Size(220, 23)
        Label1.TabIndex = 8
        Label1.Text = "Escribe el mensaje:"
        ' 
        ' msgbtn
        ' 
        msgbtn.Location = New Point(436, 144)
        msgbtn.Name = "msgbtn"
        msgbtn.Size = New Size(102, 41)
        msgbtn.TabIndex = 9
        msgbtn.Text = "Ver Mensaje"
        msgbtn.UseVisualStyleBackColor = True
        ' 
        ' mensaje
        ' 
        AutoScaleDimensions = New SizeF(7F, 17F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(691, 271)
        Controls.Add(msgbtn)
        Controls.Add(Label1)
        Controls.Add(msgtxt)
        Controls.Add(returnbtn)
        Name = "mensaje"
        Text = "mensaje"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents returnbtn As Button
    Friend WithEvents msgtxt As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents msgbtn As Button
End Class
