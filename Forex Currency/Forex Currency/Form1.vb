Public Class Form1
    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        If ComboBox1.SelectedIndex = 0 Then
            PictureBox1.Image = My.Resources.united_states
        ElseIf ComboBox1.SelectedIndex = 1 Then
            PictureBox1.Image = My.Resources.hong_kong
        ElseIf ComboBox1.SelectedIndex = 2 Then
            PictureBox1.Image = My.Resources.canada
        ElseIf ComboBox1.SelectedIndex = 3 Then
            PictureBox1.Image = My.Resources.india
        ElseIf ComboBox1.SelectedIndex = 4 Then
            PictureBox1.Image = My.Resources.sri_lanka
        ElseIf ComboBox1.SelectedIndex = 5 Then
            PictureBox1.Image = My.Resources.united_arab_emirates
        ElseIf ComboBox1.SelectedIndex = 6 Then
            PictureBox1.Image = My.Resources.philippines
        ElseIf ComboBox1.SelectedIndex = 7 Then
            PictureBox1.Image = My.Resources.united_kingdom
        ElseIf ComboBox1.SelectedIndex = 8 Then
            PictureBox1.Image = My.Resources.japan
        ElseIf ComboBox1.SelectedIndex = 9 Then
            PictureBox1.Image = My.Resources.european
        End If
    End Sub

    Private Sub ComboBox2_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox2.SelectedIndexChanged
        Select Case ComboBox2.SelectedIndex
            Case 0
                PictureBox2.Image = My.Resources.united_states
            Case 1
                PictureBox2.Image = My.Resources.hong_kong
            Case 2
                PictureBox2.Image = My.Resources.canada
            Case 3
                PictureBox2.Image = My.Resources.india
            Case 4
                PictureBox2.Image = My.Resources.sri_lanka
            Case 5
                PictureBox2.Image = My.Resources.united_arab_emirates
            Case 6
                PictureBox2.Image = My.Resources.philippines
            Case 7
                PictureBox2.Image = My.Resources.united_kingdom
            Case 8
                PictureBox2.Image = My.Resources.japan
            Case 9
                PictureBox2.Image = My.Resources.european
        End Select
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim cb1Index As Integer = ComboBox1.SelectedIndex
        Dim cb2Index As Integer = ComboBox2.SelectedIndex
        Dim amount As Double = Val(TextBox2.Text)

        'US CURRENCY
        If cb1Index = 0 And cb2Index = 0 Then
            TextBox1.Text = amount
        ElseIf cb1Index = 0 And cb2Index = 1 Then
            TextBox1.Text = amount * 7.8
        ElseIf cb1Index = 0 And cb2Index = 2 Then
            TextBox1.Text = amount * 1.36
        ElseIf cb1Index = 0 And cb2Index = 3 Then
            TextBox1.Text = amount * 83.89
        ElseIf cb1Index = 0 And cb2Index = 4 Then
            TextBox1.Text = amount * 301.7
        ElseIf cb1Index = 0 And cb2Index = 5 Then
            TextBox1.Text = amount * 3.67
        ElseIf cb1Index = 0 And cb2Index = 6 Then
            TextBox1.Text = amount * 56.01
        ElseIf cb1Index = 0 And cb2Index = 7 Then
            TextBox1.Text = amount * 0.76
        ElseIf cb1Index = 0 And cb2Index = 8 Then
            TextBox1.Text = amount * 140.53
        ElseIf cb1Index = 0 And cb2Index = 6 Then
            TextBox1.Text = amount * 0.9

            'HKG CURRENCY
        ElseIf cb1Index = 1 And cb2Index = 0 Then
            TextBox1.Text = amount * 0.3
        ElseIf cb1Index = 1 And cb2Index = 1 Then
            TextBox1.Text = amount
        ElseIf cb1Index = 1 And cb2Index = 2 Then
            TextBox1.Text = amount * 0.17
        ElseIf cb1Index = 1 And cb2Index = 3 Then
            TextBox1.Text = amount * 10.76
        ElseIf cb1Index = 1 And cb2Index = 4 Then
            TextBox1.Text = amount * 38.69
        ElseIf cb1Index = 1 And cb2Index = 5 Then
            TextBox1.Text = amount * 0.47
        ElseIf cb1Index = 1 And cb2Index = 6 Then
            TextBox1.Text = amount * 7.1725
        ElseIf cb1Index = 1 And cb2Index = 7 Then
            TextBox1.Text = amount * 0.098
        ElseIf cb1Index = 1 And cb2Index = 8 Then
            TextBox1.Text = amount * 18.18
        ElseIf cb1Index = 1 And cb2Index = 9 Then
            TextBox1.Text = amount * 0.12

            'Canada Dollar
        ElseIf cb1Index = 2 And cb2Index = 0 Then
            TextBox1.Text = amount * 0.74
        ElseIf cb1Index = 2 And cb2Index = 1 Then
            TextBox1.Text = amount * 5.74
        ElseIf cb1Index = 2 And cb2Index = 2 Then
            TextBox1.Text = amount
        ElseIf cb1Index = 2 And cb2Index = 3 Then
            TextBox1.Text = amount * 61.62
        ElseIf cb1Index = 2 And cb2Index = 4 Then
            TextBox1.Text = amount * 222.6
        ElseIf cb1Index = 2 And cb2Index = 5 Then
            TextBox1.Text = amount * 2.7
        ElseIf cb1Index = 2 And cb2Index = 6 Then
            TextBox1.Text = amount * 41.01
        ElseIf cb1Index = 2 And cb2Index = 7 Then
            TextBox1.Text = amount * 0.56
        ElseIf cb1Index = 2 And cb2Index = 8 Then
            TextBox1.Text = amount * 104.29
        ElseIf cb1Index = 2 And cb2Index = 9 Then
            TextBox1.Text = amount * 0.66

            'Indian Rupee
        ElseIf cb1Index = 3 And cb2Index = 0 Then
            TextBox1.Text = amount * 0.012
        ElseIf cb1Index = 3 And cb2Index = 1 Then
            TextBox1.Text = amount * 0.093
        ElseIf cb1Index = 3 And cb2Index = 2 Then
            TextBox1.Text = amount * 0.016
        ElseIf cb1Index = 3 And cb2Index = 3 Then
            TextBox1.Text = amount
        ElseIf cb1Index = 3 And cb2Index = 4 Then
            TextBox1.Text = amount * 3.61
        ElseIf cb1Index = 3 And cb2Index = 5 Then
            TextBox1.Text = amount * 0.044
        ElseIf cb1Index = 3 And cb2Index = 6 Then
            TextBox1.Text = amount * 0.67
        ElseIf cb1Index = 3 And cb2Index = 7 Then
            TextBox1.Text = amount * 0.0091
        ElseIf cb1Index = 3 And cb2Index = 8 Then
            TextBox1.Text = amount * 1.69
        ElseIf cb1Index = 3 And cb2Index = 9 Then
            TextBox1.Text = amount * 0.011

            'Sri lanka Rupee
        ElseIf cb1Index = 4 And cb2Index = 0 Then
            TextBox1.Text = amount * 0.0033
        ElseIf cb1Index = 4 And cb2Index = 1 Then
            TextBox1.Text = amount * 0.026
        ElseIf cb1Index = 4 And cb2Index = 2 Then
            TextBox1.Text = amount * 0.0045
        ElseIf cb1Index = 4 And cb2Index = 3 Then
            TextBox1.Text = amount * 0.28
        ElseIf cb1Index = 4 And cb2Index = 4 Then
            TextBox1.Text = amount
        ElseIf cb1Index = 4 And cb2Index = 5 Then
            TextBox1.Text = amount * 0.012
        ElseIf cb1Index = 4 And cb2Index = 6 Then
            TextBox1.Text = amount * 0.18
        ElseIf cb1Index = 4 And cb2Index = 7 Then
            TextBox1.Text = amount * 0.0025
        ElseIf cb1Index = 4 And cb2Index = 8 Then
            TextBox1.Text = amount * 0.47
        ElseIf cb1Index = 4 And cb2Index = 9 Then
            TextBox1.Text = amount * 0.003

            'UAE dinar
        ElseIf cb1Index = 5 And cb2Index = 0 Then
            TextBox1.Text = amount * 0.27
        ElseIf cb1Index = 5 And cb2Index = 1 Then
            TextBox1.Text = amount * 2.12
        ElseIf cb1Index = 5 And cb2Index = 2 Then
            TextBox1.Text = amount * 0.37
        ElseIf cb1Index = 5 And cb2Index = 3 Then
            TextBox1.Text = amount * 22.79
        ElseIf cb1Index = 5 And cb2Index = 4 Then
            TextBox1.Text = amount * 82.34
        ElseIf cb1Index = 5 And cb2Index = 5 Then
            TextBox1.Text = amount
        ElseIf cb1Index = 5 And cb2Index = 6 Then
            TextBox1.Text = amount * 15.17
        ElseIf cb1Index = 5 And cb2Index = 7 Then
            TextBox1.Text = amount * 0.21
        ElseIf cb1Index = 5 And cb2Index = 8 Then
            TextBox1.Text = amount * 38.59
        ElseIf cb1Index = 5 And cb2Index = 9 Then
            TextBox1.Text = amount * 0.24

            'Php Peso
        ElseIf cb1Index = 6 And cb2Index = 0 Then
            TextBox1.Text = amount * 0.018
        ElseIf cb1Index = 6 And cb2Index = 1 Then
            TextBox1.Text = amount * 0.14
        ElseIf cb1Index = 6 And cb2Index = 2 Then
            TextBox1.Text = amount * 0.024
        ElseIf cb1Index = 6 And cb2Index = 3 Then
            TextBox1.Text = amount * 1.5
        ElseIf cb1Index = 6 And cb2Index = 4 Then
            TextBox1.Text = amount * 5.43
        ElseIf cb1Index = 6 And cb2Index = 5 Then
            TextBox1.Text = amount * 0.066
        ElseIf cb1Index = 6 And cb2Index = 6 Then
            TextBox1.Text = amount
        ElseIf cb1Index = 6 And cb2Index = 7 Then
            TextBox1.Text = amount * 0.014
        ElseIf cb1Index = 6 And cb2Index = 8 Then
            TextBox1.Text = amount * 2.54
        ElseIf cb1Index = 6 And cb2Index = 9 Then
            TextBox1.Text = amount * 0.016

            'UK pound
        ElseIf cb1Index = 7 And cb2Index = 0 Then
            TextBox1.Text = amount * 0.032
        ElseIf cb1Index = 7 And cb2Index = 1 Then
            TextBox1.Text = amount * 10.28
        ElseIf cb1Index = 7 And cb2Index = 2 Then
            TextBox1.Text = amount * 1.79
        ElseIf cb1Index = 7 And cb2Index = 3 Then
            TextBox1.Text = amount * 110.41
        ElseIf cb1Index = 7 And cb2Index = 4 Then
            TextBox1.Text = amount * 398.88
        ElseIf cb1Index = 7 And cb2Index = 5 Then
            TextBox1.Text = amount * 4.84
        ElseIf cb1Index = 7 And cb2Index = 6 Then
            TextBox1.Text = amount * 73.53
        ElseIf cb1Index = 7 And cb2Index = 7 Then
            TextBox1.Text = amount
        ElseIf cb1Index = 7 And cb2Index = 8 Then
            TextBox1.Text = amount * 187.0
        ElseIf cb1Index = 7 And cb2Index = 9 Then
            TextBox1.Text = amount * 1.19

            'Jpn Yen
        ElseIf cb1Index = 8 And cb2Index = 0 Then
            TextBox1.Text = amount * 0.0071
        ElseIf cb1Index = 8 And cb2Index = 1 Then
            TextBox1.Text = amount * 0.055
        ElseIf cb1Index = 8 And cb2Index = 2 Then
            TextBox1.Text = amount * 0.0096
        ElseIf cb1Index = 8 And cb2Index = 3 Then
            TextBox1.Text = amount * 2.13
        ElseIf cb1Index = 8 And cb2Index = 4 Then
            TextBox1.Text = amount * 0.026
        ElseIf cb1Index = 8 And cb2Index = 5 Then
            TextBox1.Text = amount * 0.026
        ElseIf cb1Index = 8 And cb2Index = 6 Then
            TextBox1.Text = amount * 0.39
        ElseIf cb1Index = 8 And cb2Index = 7 Then
            TextBox1.Text = amount * 0.0053
        ElseIf cb1Index = 8 And cb2Index = 8 Then
            TextBox1.Text = amount
        ElseIf cb1Index = 8 And cb2Index = 9 Then
            TextBox1.Text = amount * 0.0063

            'Euro
        ElseIf cb1Index = 9 And cb2Index = 0 Then
            TextBox1.Text = amount * 1.11
        ElseIf cb1Index = 9 And cb2Index = 1 Then
            TextBox1.Text = amount * 8.67
        ElseIf cb1Index = 9 And cb2Index = 2 Then
            TextBox1.Text = amount * 1.51
        ElseIf cb1Index = 9 And cb2Index = 3 Then
            TextBox1.Text = amount * 93.17
        ElseIf cb1Index = 9 And cb2Index = 4 Then
            TextBox1.Text = amount * 336.6
        ElseIf cb1Index = 9 And cb2Index = 5 Then
            TextBox1.Text = amount * 4.09
        ElseIf cb1Index = 9 And cb2Index = 6 Then
            TextBox1.Text = amount * 62.03
        ElseIf cb1Index = 9 And cb2Index = 7 Then
            TextBox1.Text = amount * 0.84
        ElseIf cb1Index = 9 And cb2Index = 8 Then
            TextBox1.Text = amount * 157.79
        ElseIf cb1Index = 9 And cb2Index = 9 Then
            TextBox1.Text = amount
        End If
    End Sub

    Private Sub TextBox2_TextChanged(sender As Object, e As EventArgs) Handles TextBox2.TextChanged

    End Sub
End Class
