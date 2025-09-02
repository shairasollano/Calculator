Public Class Calculator

    Dim firstNum As Double = 0
    Dim secondNum As Double = 0
    Dim operation As String = ""
    Dim currentValue As Double = 0       ' current value in calculation
    Dim lastOperator As String = ""      ' last operator pressed
    Dim isOperationClicked As Boolean = False

    Private Sub Calculator_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtDisplay.Text = "0"
        lblDisplay.Text = ""
    End Sub

    Private Sub btnNumber_Click(sender As Object, e As EventArgs) _
    Handles btn0.Click, btn1.Click, btn2.Click, btn3.Click, btn4.Click, btn5.Click, btn6.Click, btn7.Click, btn8.Click, btn9.Click, btnDot.Click

        Dim btn As Button = CType(sender, Button)

        ' Clear display if an operator was just clicked or display shows "0"
        If isOperationClicked OrElse txtDisplay.Text = "0" Then
            txtDisplay.Text = ""
            isOperationClicked = False
        End If

        ' Prevent multiple decimals
        If btn.Text = "." AndAlso txtDisplay.Text.Contains(".") Then Exit Sub

        ' Append the clicked number
        txtDisplay.Text &= btn.Text

        ' Update lblDisplay live
        If lastOperator <> "" Then
            ' Show first number + operator + current input
            lblDisplay.Text = currentValue.ToString() & " " & lastOperator & " " & txtDisplay.Text
        Else
            ' No operator yet → show only current input
            lblDisplay.Text = txtDisplay.Text
        End If

    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnPlus.Click
        HandleOperator("+")
    End Sub

    Private Sub btnSub_Click(sender As Object, e As EventArgs) Handles btnMinus.Click
        HandleOperator("-")
    End Sub

    Private Sub btnMul_Click(sender As Object, e As EventArgs) Handles btnMul.Click
        HandleOperator("*")
    End Sub

    Private Sub btnDiv_Click(sender As Object, e As EventArgs) Handles btnDiv.Click
        HandleOperator("/")
    End Sub


    Private Sub HandleOperator(op As String)
        Dim inputNumber As Double

        If Double.TryParse(txtDisplay.Text, inputNumber) Then
            If lastOperator <> "" Then
                ' Perform the pending operation
                Select Case lastOperator
                    Case "+"
                        currentValue += inputNumber
                    Case "-"
                        currentValue -= inputNumber
                    Case "*"
                        currentValue *= inputNumber
                    Case "/"
                        If inputNumber = 0 Then
                            txtDisplay.Text = "Error"
                            lblDisplay.Text = ""
                            currentValue = 0
                            lastOperator = ""
                            isOperationClicked = True
                            Exit Sub
                        Else
                            currentValue /= inputNumber
                        End If
                End Select

                ' After calculation, show only result in lblDisplay
                lblDisplay.Text = currentValue.ToString()
            Else
                ' First operator press → just store value
                currentValue = inputNumber
                lblDisplay.Text = inputNumber.ToString() & " " & op
            End If

            ' Update main display
            txtDisplay.Text = currentValue.ToString()

            lastOperator = op
            isOperationClicked = True
        End If

    End Sub

    Private Sub btnEquals_Click(sender As Object, e As EventArgs) Handles btnEquals.Click
        Dim inputNumber As Double

        If Double.TryParse(txtDisplay.Text, inputNumber) Then
            Select Case lastOperator
                Case "+"
                    currentValue += inputNumber
                Case "-"
                    currentValue -= inputNumber
                Case "*"
                    currentValue *= inputNumber
                Case "/"
                    If inputNumber = 0 Then
                        txtDisplay.Text = "Error"
                        lblDisplay.Text = ""
                        currentValue = 0
                        lastOperator = ""
                        isOperationClicked = True
                        Exit Sub
                    Else
                        currentValue /= inputNumber
                    End If
            End Select

            ' Show result in both displays
            txtDisplay.Text = currentValue.ToString()
            lblDisplay.Text = currentValue.ToString()

            lastOperator = ""
            isOperationClicked = True
        End If

    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ' Reset display
        txtDisplay.Text = "0"
        lblDisplay.Text = ""

        ' Reset all calculation variables
        currentValue = 0
        lastOperator = ""
        isOperationClicked = False
    End Sub

    Private Sub btnBackspace_Click(sender As Object, e As EventArgs) Handles btnBackspace.Click
        ' Remove last character from txtDisplay
        If txtDisplay.Text.Length > 0 Then
            txtDisplay.Text = txtDisplay.Text.Substring(0, txtDisplay.Text.Length - 1)
        End If

        ' Remove last character from lblDisplay
        If lblDisplay.Text.Length > 0 Then
            lblDisplay.Text = lblDisplay.Text.Substring(0, lblDisplay.Text.Length - 1)
        End If

        ' If txtDisplay is empty, reset to "0"
        If txtDisplay.Text = "" Then
            txtDisplay.Text = "0"
            lblDisplay.Text = ""
        End If
    End Sub

    
End Class
