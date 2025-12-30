Public Class estado
    Private Sub bloqbtn_Click(sender As Object, e As EventArgs) Handles bloqbtn.Click
        txttest.Enabled = False
    End Sub

    Private Sub desbtn_Click(sender As Object, e As EventArgs) Handles desbtn.Click
        txttest.Enabled = True
    End Sub

    Private Sub returnbtn_Click(sender As Object, e As EventArgs) Handles returnbtn.Click
        Aradia.Show()
        Me.Hide()
    End Sub
End Class