Imports System.Media

Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        MsgBox("Кнопка нажата. Мяч сломан.", MsgBoxStyle.YesNo, "Message")
        SystemSound.Equals.Play()
        MsgBox("Спасибо, что использовали нашу игру. Мяч словом. Пока. Спасибо вам.")
        SoundPlayer.deep.Play()
    End Sub
End Class
