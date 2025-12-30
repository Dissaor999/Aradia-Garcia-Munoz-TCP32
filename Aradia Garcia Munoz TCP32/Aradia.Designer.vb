<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Aradia
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        sumabtn = New Button()
        cuentbtn = New Button()
        estadobtn = New Button()
        coloresbtn = New Button()
        msgbtn = New Button()
        Label1 = New Label()
        SuspendLayout()
        ' 
        ' sumabtn
        ' 
        sumabtn.Location = New Point(79, 298)
        sumabtn.Name = "sumabtn"
        sumabtn.Size = New Size(133, 50)
        sumabtn.TabIndex = 0
        sumabtn.Text = "Suma"
        sumabtn.UseVisualStyleBackColor = True
        ' 
        ' cuentbtn
        ' 
        cuentbtn.Location = New Point(218, 298)
        cuentbtn.Name = "cuentbtn"
        cuentbtn.Size = New Size(133, 50)
        cuentbtn.TabIndex = 1
        cuentbtn.Text = "Cuenta"
        cuentbtn.UseVisualStyleBackColor = True
        ' 
        ' estadobtn
        ' 
        estadobtn.Location = New Point(496, 298)
        estadobtn.Name = "estadobtn"
        estadobtn.Size = New Size(133, 50)
        estadobtn.TabIndex = 2
        estadobtn.Text = "Estado"
        estadobtn.UseVisualStyleBackColor = True
        ' 
        ' coloresbtn
        ' 
        coloresbtn.Location = New Point(359, 298)
        coloresbtn.Name = "coloresbtn"
        coloresbtn.Size = New Size(133, 50)
        coloresbtn.TabIndex = 3
        coloresbtn.Text = "Colores"
        coloresbtn.UseVisualStyleBackColor = True
        ' 
        ' msgbtn
        ' 
        msgbtn.Location = New Point(635, 298)
        msgbtn.Name = "msgbtn"
        msgbtn.Size = New Size(133, 50)
        msgbtn.TabIndex = 4
        msgbtn.Text = "Msg"
        msgbtn.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Showcard Gothic", 36F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(59, 159)
        Label1.Name = "Label1"
        Label1.Size = New Size(735, 60)
        Label1.TabIndex = 5
        Label1.Text = "Aradia Garcia Muñoz TCP32"
        ' 
        ' Aradia
        ' 
        AutoScaleDimensions = New SizeF(7F, 17F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(845, 485)
        Controls.Add(Label1)
        Controls.Add(msgbtn)
        Controls.Add(coloresbtn)
        Controls.Add(estadobtn)
        Controls.Add(cuentbtn)
        Controls.Add(sumabtn)
        Name = "Aradia"
        Text = "Aradia"
        TransparencyKey = Color.Transparent
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents sumabtn As Button
    Friend WithEvents cuentbtn As Button
    Friend WithEvents estadobtn As Button
    Friend WithEvents coloresbtn As Button
    Friend WithEvents msgbtn As Button
    Friend WithEvents Label1 As Label

End Class
