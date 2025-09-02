<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Calculator
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        txtDisplay = New TextBox()
        btn7 = New Button()
        btn8 = New Button()
        btn9 = New Button()
        btn4 = New Button()
        btn5 = New Button()
        btn6 = New Button()
        btn1 = New Button()
        btn2 = New Button()
        btn3 = New Button()
        btn0 = New Button()
        btnEquals = New Button()
        btnDot = New Button()
        btnBackspace = New Button()
        btnDiv = New Button()
        btnMul = New Button()
        btnMinus = New Button()
        btnPlus = New Button()
        btnClear = New Button()
        lblDisplay = New Label()
        SuspendLayout()
        ' 
        ' txtDisplay
        ' 
        txtDisplay.BackColor = Color.LightCyan
        txtDisplay.BorderStyle = BorderStyle.FixedSingle
        txtDisplay.Cursor = Cursors.Hand
        txtDisplay.Font = New Font("Lucida Bright", 22F, FontStyle.Bold)
        txtDisplay.Location = New Point(34, 83)
        txtDisplay.Margin = New Padding(5)
        txtDisplay.Multiline = True
        txtDisplay.Name = "txtDisplay"
        txtDisplay.Size = New Size(504, 100)
        txtDisplay.TabIndex = 0
        ' 
        ' btn7
        ' 
        btn7.BackColor = Color.LightCyan
        btn7.Font = New Font("Lucida Bright", 22F, FontStyle.Bold)
        btn7.ForeColor = SystemColors.ControlText
        btn7.Location = New Point(34, 246)
        btn7.Name = "btn7"
        btn7.Size = New Size(96, 95)
        btn7.TabIndex = 1
        btn7.Text = "7"
        btn7.UseVisualStyleBackColor = False
        ' 
        ' btn8
        ' 
        btn8.BackColor = Color.LightCyan
        btn8.Font = New Font("Lucida Bright", 22F, FontStyle.Bold)
        btn8.ForeColor = SystemColors.ControlText
        btn8.Location = New Point(136, 246)
        btn8.Name = "btn8"
        btn8.Size = New Size(96, 95)
        btn8.TabIndex = 2
        btn8.Text = "8"
        btn8.UseVisualStyleBackColor = False
        ' 
        ' btn9
        ' 
        btn9.BackColor = Color.LightCyan
        btn9.Font = New Font("Lucida Bright", 22F, FontStyle.Bold)
        btn9.ForeColor = SystemColors.ControlText
        btn9.Location = New Point(238, 246)
        btn9.Name = "btn9"
        btn9.Size = New Size(96, 95)
        btn9.TabIndex = 3
        btn9.Text = "9"
        btn9.UseVisualStyleBackColor = False
        ' 
        ' btn4
        ' 
        btn4.BackColor = Color.LightCyan
        btn4.Font = New Font("Lucida Bright", 22F, FontStyle.Bold)
        btn4.ForeColor = SystemColors.ControlText
        btn4.Location = New Point(34, 347)
        btn4.Name = "btn4"
        btn4.Size = New Size(96, 95)
        btn4.TabIndex = 4
        btn4.Text = "4"
        btn4.UseVisualStyleBackColor = False
        ' 
        ' btn5
        ' 
        btn5.BackColor = Color.LightCyan
        btn5.Font = New Font("Lucida Bright", 22F, FontStyle.Bold)
        btn5.ForeColor = SystemColors.ControlText
        btn5.Location = New Point(136, 347)
        btn5.Name = "btn5"
        btn5.Size = New Size(96, 95)
        btn5.TabIndex = 5
        btn5.Text = "5"
        btn5.UseVisualStyleBackColor = False
        ' 
        ' btn6
        ' 
        btn6.BackColor = Color.LightCyan
        btn6.Font = New Font("Lucida Bright", 22F, FontStyle.Bold)
        btn6.ForeColor = SystemColors.ControlText
        btn6.Location = New Point(238, 347)
        btn6.Name = "btn6"
        btn6.Size = New Size(96, 95)
        btn6.TabIndex = 6
        btn6.Text = "6"
        btn6.UseVisualStyleBackColor = False
        ' 
        ' btn1
        ' 
        btn1.BackColor = Color.LightCyan
        btn1.Font = New Font("Lucida Bright", 22F, FontStyle.Bold)
        btn1.ForeColor = SystemColors.ControlText
        btn1.Location = New Point(34, 448)
        btn1.Name = "btn1"
        btn1.Size = New Size(96, 95)
        btn1.TabIndex = 7
        btn1.Text = "1"
        btn1.UseVisualStyleBackColor = False
        ' 
        ' btn2
        ' 
        btn2.BackColor = Color.LightCyan
        btn2.Font = New Font("Lucida Bright", 22F, FontStyle.Bold)
        btn2.ForeColor = SystemColors.ControlText
        btn2.Location = New Point(136, 448)
        btn2.Name = "btn2"
        btn2.Size = New Size(96, 95)
        btn2.TabIndex = 8
        btn2.Text = "2"
        btn2.UseVisualStyleBackColor = False
        ' 
        ' btn3
        ' 
        btn3.BackColor = Color.LightCyan
        btn3.Font = New Font("Lucida Bright", 22F, FontStyle.Bold)
        btn3.ForeColor = SystemColors.ControlText
        btn3.Location = New Point(238, 448)
        btn3.Name = "btn3"
        btn3.Size = New Size(96, 95)
        btn3.TabIndex = 9
        btn3.Text = "3"
        btn3.UseVisualStyleBackColor = False
        ' 
        ' btn0
        ' 
        btn0.BackColor = Color.LightCyan
        btn0.Font = New Font("Lucida Bright", 22F, FontStyle.Bold)
        btn0.ForeColor = SystemColors.ControlText
        btn0.Location = New Point(34, 549)
        btn0.Name = "btn0"
        btn0.Size = New Size(198, 95)
        btn0.TabIndex = 10
        btn0.Text = "0"
        btn0.UseVisualStyleBackColor = False
        ' 
        ' btnEquals
        ' 
        btnEquals.BackColor = Color.Lavender
        btnEquals.Font = New Font("Lucida Bright", 22F, FontStyle.Bold)
        btnEquals.ForeColor = SystemColors.ControlText
        btnEquals.Location = New Point(337, 549)
        btnEquals.Name = "btnEquals"
        btnEquals.Size = New Size(198, 95)
        btnEquals.TabIndex = 11
        btnEquals.Text = "="
        btnEquals.UseVisualStyleBackColor = False
        ' 
        ' btnDot
        ' 
        btnDot.BackColor = Color.Lavender
        btnDot.Font = New Font("Lucida Bright", 22F, FontStyle.Bold)
        btnDot.ForeColor = SystemColors.ControlText
        btnDot.Location = New Point(235, 549)
        btnDot.Name = "btnDot"
        btnDot.Size = New Size(96, 95)
        btnDot.TabIndex = 12
        btnDot.Text = "."
        btnDot.UseVisualStyleBackColor = False
        ' 
        ' btnBackspace
        ' 
        btnBackspace.BackColor = Color.LightCoral
        btnBackspace.Font = New Font("Lucida Bright", 22F, FontStyle.Bold)
        btnBackspace.ForeColor = SystemColors.ControlText
        btnBackspace.Location = New Point(439, 246)
        btnBackspace.Name = "btnBackspace"
        btnBackspace.Size = New Size(96, 95)
        btnBackspace.TabIndex = 13
        btnBackspace.Text = "⌫"
        btnBackspace.UseVisualStyleBackColor = False
        ' 
        ' btnDiv
        ' 
        btnDiv.BackColor = Color.Lavender
        btnDiv.Font = New Font("Lucida Bright", 22F, FontStyle.Bold)
        btnDiv.ForeColor = SystemColors.ControlText
        btnDiv.Location = New Point(439, 448)
        btnDiv.Name = "btnDiv"
        btnDiv.Size = New Size(96, 95)
        btnDiv.TabIndex = 14
        btnDiv.Text = "÷"
        btnDiv.UseVisualStyleBackColor = False
        ' 
        ' btnMul
        ' 
        btnMul.BackColor = Color.Lavender
        btnMul.Font = New Font("Lucida Bright", 22F, FontStyle.Bold)
        btnMul.ForeColor = SystemColors.ControlText
        btnMul.Location = New Point(340, 448)
        btnMul.Name = "btnMul"
        btnMul.Size = New Size(96, 95)
        btnMul.TabIndex = 15
        btnMul.Text = "*"
        btnMul.UseVisualStyleBackColor = False
        ' 
        ' btnMinus
        ' 
        btnMinus.BackColor = Color.Lavender
        btnMinus.Font = New Font("Lucida Bright", 22F, FontStyle.Bold)
        btnMinus.ForeColor = SystemColors.ControlText
        btnMinus.Location = New Point(442, 347)
        btnMinus.Name = "btnMinus"
        btnMinus.Size = New Size(96, 95)
        btnMinus.TabIndex = 16
        btnMinus.Text = "-"
        btnMinus.UseVisualStyleBackColor = False
        ' 
        ' btnPlus
        ' 
        btnPlus.BackColor = Color.Lavender
        btnPlus.Font = New Font("Lucida Bright", 22F, FontStyle.Bold)
        btnPlus.ForeColor = SystemColors.ControlText
        btnPlus.Location = New Point(340, 347)
        btnPlus.Name = "btnPlus"
        btnPlus.Size = New Size(96, 95)
        btnPlus.TabIndex = 17
        btnPlus.Text = "+"
        btnPlus.UseVisualStyleBackColor = False
        ' 
        ' btnClear
        ' 
        btnClear.BackColor = Color.PaleGoldenrod
        btnClear.Font = New Font("Lucida Bright", 22F, FontStyle.Bold)
        btnClear.ForeColor = SystemColors.ControlText
        btnClear.Location = New Point(340, 246)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(96, 95)
        btnClear.TabIndex = 18
        btnClear.Text = "C"
        btnClear.UseVisualStyleBackColor = False
        ' 
        ' lblDisplay
        ' 
        lblDisplay.AutoSize = True
        lblDisplay.BackColor = Color.Transparent
        lblDisplay.Font = New Font("Lucida Bright", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblDisplay.ForeColor = SystemColors.ActiveCaptionText
        lblDisplay.Location = New Point(34, 44)
        lblDisplay.Name = "lblDisplay"
        lblDisplay.Size = New Size(27, 27)
        lblDisplay.TabIndex = 19
        lblDisplay.Text = "0"
        lblDisplay.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' Calculator
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        AutoSize = True
        BackColor = Color.Pink
        ClientSize = New Size(578, 844)
        Controls.Add(lblDisplay)
        Controls.Add(btnClear)
        Controls.Add(btnPlus)
        Controls.Add(btnMinus)
        Controls.Add(btnMul)
        Controls.Add(btnDiv)
        Controls.Add(btnBackspace)
        Controls.Add(btnDot)
        Controls.Add(btnEquals)
        Controls.Add(btn0)
        Controls.Add(btn3)
        Controls.Add(btn2)
        Controls.Add(btn1)
        Controls.Add(btn6)
        Controls.Add(btn5)
        Controls.Add(btn4)
        Controls.Add(btn9)
        Controls.Add(btn8)
        Controls.Add(btn7)
        Controls.Add(txtDisplay)
        ForeColor = SystemColors.ActiveBorder
        Location = New Point(20, 20)
        Name = "Calculator"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Calculator"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtDisplay As TextBox
    Friend WithEvents btn7 As Button
    Friend WithEvents btn8 As Button
    Friend WithEvents btn9 As Button
    Friend WithEvents btn4 As Button
    Friend WithEvents btn5 As Button
    Friend WithEvents btn6 As Button
    Friend WithEvents btn1 As Button
    Friend WithEvents btn2 As Button
    Friend WithEvents btn3 As Button
    Friend WithEvents btn0 As Button
    Friend WithEvents btnEquals As Button
    Friend WithEvents btnDot As Button
    Friend WithEvents btnBackspace As Button
    Friend WithEvents btnDiv As Button
    Friend WithEvents btnMul As Button
    Friend WithEvents btnMinus As Button
    Friend WithEvents btnPlus As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents lblDisplay As Label

End Class
