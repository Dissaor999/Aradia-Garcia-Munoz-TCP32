Public Class Aradia
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub sumabtn_Click(sender As Object, e As EventArgs) Handles sumabtn.Click
        Sumar.Show()
        Me.Hide()
    End Sub

    Private Sub cuentbtn_Click(sender As Object, e As EventArgs) Handles cuentbtn.Click
        cuenta.Show()
        Me.Hide()
    End Sub

    Private Sub estadobtn_Click(sender As Object, e As EventArgs) Handles estadobtn.Click
        estado.Show()
        Me.Hide()
    End Sub

    Private Sub coloresbtn_Click(sender As Object, e As EventArgs) Handles coloresbtn.Click
        colores.Show()
        Me.Hide()
    End Sub

    Private Sub msgbtn_Click(sender As Object, e As EventArgs) Handles msgbtn.Click
        mensaje.Show()
        Me.Hide()
    End Sub
End Class
