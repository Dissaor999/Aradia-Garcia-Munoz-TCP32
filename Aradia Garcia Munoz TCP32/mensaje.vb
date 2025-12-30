Public Class mensaje
    Private Sub returnbtn_Click(sender As Object, e As EventArgs) Handles returnbtn.Click
        Aradia.Show()
        Me.Hide()
    End Sub

    Private Sub msgbtn_Click(sender As Object, e As EventArgs) Handles msgbtn.Click
        MsgBox(msgtxt.Text, vbInformation, "Saludos")
    End Sub

End Class