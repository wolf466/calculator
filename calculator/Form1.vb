Imports System.Data

Public Class Form1

    Dim expression As String = ""

    ' ===============================
    ' NUMBER BUTTONS
    ' ===============================
    Private Sub Number_Click(sender As Object, e As EventArgs) _
        Handles btn0.Click, btn1.Click, btn2.Click, btn3.Click, btn4.Click,
                btn5.Click, btn6.Click, btn7.Click, btn8.Click, btn9.Click

        Dim btn As Button = CType(sender, Button)
        expression &= btn.Text
        txtDisplay.Text = expression
    End Sub

    ' ===============================
    ' OPERATOR BUTTONS
    ' ===============================
    Private Sub Operator_Click(sender As Object, e As EventArgs) _
        Handles btnAdd.Click, btnSub.Click, btnMul.Click, btnDiv.Click, btnMod.Click

        Dim btn As Button = CType(sender, Button)

        Select Case btn.Text
            Case "x"
                expression &= "*"
            Case "÷"
                expression &= "/"
            Case Else
                expression &= btn.Text
        End Select

        txtDisplay.Text = expression
    End Sub

    ' ===============================
    ' BRACKETS
    ' ===============================
    Private Sub Bracket_Click(sender As Object, e As EventArgs) _
        Handles btnOpen.Click, btnClose.Click

        Dim btn As Button = CType(sender, Button)
        expression &= btn.Text
        txtDisplay.Text = expression
    End Sub

    ' ===============================
    ' DECIMAL
    ' ===============================
    Private Sub btnDot_Click(sender As Object, e As EventArgs) Handles btnDot.Click
        expression &= "."
        txtDisplay.Text = expression
    End Sub

    ' ===============================
    ' EQUALS
    ' ===============================
    Private Sub btnEqual_Click(sender As Object, e As EventArgs) Handles btnEqual.Click
        Try
            ' Check for division by zero in simple cases
            If expression.Contains("/0") Then
                MessageBox.Show("Cannot divide by zero", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                expression = ""
                txtDisplay.Text = "0"
                Exit Sub
            End If

            Dim table As New DataTable()
            Dim result = table.Compute(expression, Nothing)
            Dim num As Double = Convert.ToDouble(result)

            ' Show whole numbers without .00, else 2 decimal places
            If num = Math.Floor(num) Then
                txtDisplay.Text = num.ToString()
            Else
                txtDisplay.Text = Math.Round(num, 2).ToString("F2")
            End If

            expression = txtDisplay.Text
        Catch
            MessageBox.Show("Invalid Expression", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            expression = ""
            txtDisplay.Text = "0"
        End Try
    End Sub

    ' ===============================
    ' CLEAR
    ' ===============================
    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        expression = ""
        txtDisplay.Text = "0"
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class
