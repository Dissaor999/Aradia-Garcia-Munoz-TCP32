Public Class Sumar
    Private Sub sumarbtn_Click(sender As Object, e As EventArgs) Handles sumarbtn.Click
        If num1.Text = "" Or num2.Text = "" Then
            MessageBox.Show("Por favor, ingrese ambos números.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If
        sumalbl.Text = Val(num1.Text) + Val(num2.Text)
    End Sub

    Private Sub returnbtn_Click(sender As Object, e As EventArgs) Handles returnbtn.Click
        Aradia.Show()
        Me.Hide()
    End Sub
End Class