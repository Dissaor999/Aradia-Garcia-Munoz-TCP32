Public Class colores
    Private Sub grenbtn_Click(sender As Object, e As EventArgs) Handles grenbtn.Click
        Me.BackColor = Color.Green
    End Sub

    Private Sub bluebtn_Click(sender As Object, e As EventArgs) Handles bluebtn.Click
        Me.BackColor = Color.Blue
    End Sub

    Private Sub redbtn_Click(sender As Object, e As EventArgs) Handles redbtn.Click
        Me.BackColor = Color.Red
    End Sub

    Private Sub returnbtn_Click(sender As Object, e As EventArgs) Handles returnbtn.Click
        Me.Hide()
        Aradia.Show()
    End Sub
End Class