Public Class cuenta
    Private Sub returnbtn_Click(sender As Object, e As EventArgs) Handles returnbtn.Click
        Aradia.Show()
        Me.Hide()
    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged
        charlbl.Text = "Caracteres: " & TextBox1.Text.Length
    End Sub
End Class