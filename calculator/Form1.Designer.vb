<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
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
        btn9 = New Button()
        btn8 = New Button()
        btn7 = New Button()
        btn6 = New Button()
        btn5 = New Button()
        btn4 = New Button()
        btn3 = New Button()
        btn2 = New Button()
        btn1 = New Button()
        btn0 = New Button()
        btnClear = New Button()
        btnSub = New Button()
        btnMul = New Button()
        btnDiv = New Button()
        btnMod = New Button()
        btnDot = New Button()
        btnEqual = New Button()
        btnAdd = New Button()
        btnOpen = New Button()
        btnClose = New Button()
        SuspendLayout()
        ' 
        ' txtDisplay
        ' 
        txtDisplay.BorderStyle = BorderStyle.FixedSingle
        txtDisplay.Font = New Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        txtDisplay.Location = New Point(115, 12)
        txtDisplay.Name = "txtDisplay"
        txtDisplay.ReadOnly = True
        txtDisplay.Size = New Size(387, 61)
        txtDisplay.TabIndex = 0
        txtDisplay.Text = "0"
        txtDisplay.TextAlign = HorizontalAlignment.Right
        ' 
        ' btn9
        ' 
        btn9.BackColor = Color.White
        btn9.FlatStyle = FlatStyle.Flat
        btn9.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        btn9.Location = New Point(114, 166)
        btn9.Name = "btn9"
        btn9.Size = New Size(103, 55)
        btn9.TabIndex = 1
        btn9.Text = "9"
        btn9.UseVisualStyleBackColor = False
        ' 
        ' btn8
        ' 
        btn8.BackColor = Color.White
        btn8.FlatStyle = FlatStyle.Flat
        btn8.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        btn8.Location = New Point(223, 166)
        btn8.Name = "btn8"
        btn8.Size = New Size(89, 55)
        btn8.TabIndex = 2
        btn8.Text = "8"
        btn8.UseVisualStyleBackColor = False
        ' 
        ' btn7
        ' 
        btn7.BackColor = Color.White
        btn7.FlatStyle = FlatStyle.Flat
        btn7.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        btn7.Location = New Point(319, 166)
        btn7.Name = "btn7"
        btn7.Size = New Size(89, 55)
        btn7.TabIndex = 3
        btn7.Text = "7"
        btn7.UseVisualStyleBackColor = False
        ' 
        ' btn6
        ' 
        btn6.BackColor = Color.White
        btn6.FlatStyle = FlatStyle.Flat
        btn6.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        btn6.Location = New Point(114, 240)
        btn6.Name = "btn6"
        btn6.Size = New Size(103, 55)
        btn6.TabIndex = 4
        btn6.Text = "6"
        btn6.UseVisualStyleBackColor = False
        ' 
        ' btn5
        ' 
        btn5.BackColor = Color.White
        btn5.FlatStyle = FlatStyle.Flat
        btn5.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        btn5.Location = New Point(224, 240)
        btn5.Name = "btn5"
        btn5.Size = New Size(89, 55)
        btn5.TabIndex = 5
        btn5.Text = "5"
        btn5.UseVisualStyleBackColor = False
        ' 
        ' btn4
        ' 
        btn4.BackColor = Color.White
        btn4.FlatStyle = FlatStyle.Flat
        btn4.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        btn4.Location = New Point(318, 240)
        btn4.Name = "btn4"
        btn4.Size = New Size(89, 55)
        btn4.TabIndex = 6
        btn4.Text = "4"
        btn4.UseVisualStyleBackColor = False
        ' 
        ' btn3
        ' 
        btn3.BackColor = Color.White
        btn3.FlatStyle = FlatStyle.Flat
        btn3.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        btn3.Location = New Point(115, 312)
        btn3.Name = "btn3"
        btn3.Size = New Size(103, 55)
        btn3.TabIndex = 7
        btn3.Text = "3"
        btn3.UseVisualStyleBackColor = False
        ' 
        ' btn2
        ' 
        btn2.BackColor = Color.White
        btn2.FlatStyle = FlatStyle.Flat
        btn2.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        btn2.Location = New Point(224, 312)
        btn2.Name = "btn2"
        btn2.Size = New Size(89, 55)
        btn2.TabIndex = 8
        btn2.Text = "2"
        btn2.UseVisualStyleBackColor = False
        ' 
        ' btn1
        ' 
        btn1.BackColor = Color.White
        btn1.FlatStyle = FlatStyle.Flat
        btn1.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        btn1.Location = New Point(319, 309)
        btn1.Name = "btn1"
        btn1.Size = New Size(89, 55)
        btn1.TabIndex = 9
        btn1.Text = "1"
        btn1.UseVisualStyleBackColor = False
        ' 
        ' btn0
        ' 
        btn0.BackColor = Color.White
        btn0.FlatStyle = FlatStyle.Flat
        btn0.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        btn0.Location = New Point(114, 388)
        btn0.Name = "btn0"
        btn0.Size = New Size(103, 55)
        btn0.TabIndex = 10
        btn0.Text = "0"
        btn0.UseVisualStyleBackColor = False
        ' 
        ' btnClear
        ' 
        btnClear.BackColor = Color.IndianRed
        btnClear.FlatStyle = FlatStyle.Flat
        btnClear.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        btnClear.ForeColor = Color.White
        btnClear.Location = New Point(414, 87)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(87, 59)
        btnClear.TabIndex = 11
        btnClear.Text = "C"
        btnClear.UseVisualStyleBackColor = False
        ' 
        ' btnSub
        ' 
        btnSub.BackColor = Color.White
        btnSub.FlatStyle = FlatStyle.Flat
        btnSub.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        btnSub.Location = New Point(419, 309)
        btnSub.Name = "btnSub"
        btnSub.Size = New Size(82, 55)
        btnSub.TabIndex = 12
        btnSub.Text = "-"
        btnSub.UseVisualStyleBackColor = False
        ' 
        ' btnMul
        ' 
        btnMul.BackColor = Color.White
        btnMul.FlatStyle = FlatStyle.Flat
        btnMul.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        btnMul.Location = New Point(419, 236)
        btnMul.Name = "btnMul"
        btnMul.Size = New Size(82, 59)
        btnMul.TabIndex = 13
        btnMul.Text = "x"
        btnMul.UseVisualStyleBackColor = False
        ' 
        ' btnDiv
        ' 
        btnDiv.BackColor = Color.White
        btnDiv.FlatStyle = FlatStyle.Flat
        btnDiv.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        btnDiv.Location = New Point(419, 164)
        btnDiv.Name = "btnDiv"
        btnDiv.Size = New Size(81, 59)
        btnDiv.TabIndex = 14
        btnDiv.Text = "÷"
        btnDiv.UseVisualStyleBackColor = False
        ' 
        ' btnMod
        ' 
        btnMod.BackColor = Color.White
        btnMod.FlatStyle = FlatStyle.Flat
        btnMod.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        btnMod.Location = New Point(318, 89)
        btnMod.Name = "btnMod"
        btnMod.Size = New Size(89, 59)
        btnMod.TabIndex = 15
        btnMod.Text = "%"
        btnMod.UseVisualStyleBackColor = False
        ' 
        ' btnDot
        ' 
        btnDot.BackColor = Color.White
        btnDot.FlatStyle = FlatStyle.Flat
        btnDot.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        btnDot.Location = New Point(223, 388)
        btnDot.Name = "btnDot"
        btnDot.Size = New Size(89, 55)
        btnDot.TabIndex = 16
        btnDot.Text = "."
        btnDot.UseVisualStyleBackColor = False
        ' 
        ' btnEqual
        ' 
        btnEqual.BackColor = Color.Blue
        btnEqual.FlatStyle = FlatStyle.Flat
        btnEqual.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        btnEqual.ForeColor = Color.White
        btnEqual.Location = New Point(317, 385)
        btnEqual.Name = "btnEqual"
        btnEqual.Size = New Size(90, 61)
        btnEqual.TabIndex = 17
        btnEqual.Text = "="
        btnEqual.UseVisualStyleBackColor = False
        ' 
        ' btnAdd
        ' 
        btnAdd.BackColor = Color.White
        btnAdd.FlatStyle = FlatStyle.Flat
        btnAdd.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        btnAdd.Location = New Point(420, 384)
        btnAdd.Name = "btnAdd"
        btnAdd.Size = New Size(81, 59)
        btnAdd.TabIndex = 18
        btnAdd.Text = "+"
        btnAdd.UseVisualStyleBackColor = False
        ' 
        ' btnOpen
        ' 
        btnOpen.BackColor = Color.White
        btnOpen.FlatStyle = FlatStyle.Flat
        btnOpen.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        btnOpen.Location = New Point(114, 89)
        btnOpen.Name = "btnOpen"
        btnOpen.Size = New Size(103, 59)
        btnOpen.TabIndex = 19
        btnOpen.Text = "("
        btnOpen.UseVisualStyleBackColor = False
        ' 
        ' btnClose
        ' 
        btnClose.BackColor = Color.White
        btnClose.FlatStyle = FlatStyle.Flat
        btnClose.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        btnClose.Location = New Point(223, 89)
        btnClose.Name = "btnClose"
        btnClose.Size = New Size(89, 59)
        btnClose.TabIndex = 20
        btnClose.Text = ")"
        btnClose.UseVisualStyleBackColor = False
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.GradientActiveCaption
        ClientSize = New Size(599, 564)
        Controls.Add(btnClose)
        Controls.Add(btnOpen)
        Controls.Add(btnAdd)
        Controls.Add(btnEqual)
        Controls.Add(btnDot)
        Controls.Add(btnMod)
        Controls.Add(btnDiv)
        Controls.Add(btnMul)
        Controls.Add(btnSub)
        Controls.Add(btnClear)
        Controls.Add(btn0)
        Controls.Add(btn1)
        Controls.Add(btn2)
        Controls.Add(btn3)
        Controls.Add(btn4)
        Controls.Add(btn5)
        Controls.Add(btn6)
        Controls.Add(btn7)
        Controls.Add(btn8)
        Controls.Add(btn9)
        Controls.Add(txtDisplay)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "Form1"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Calculator"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtDisplay As TextBox
    Friend WithEvents btn9 As Button
    Friend WithEvents btn8 As Button
    Friend WithEvents btn7 As Button
    Friend WithEvents btn6 As Button
    Friend WithEvents btn5 As Button
    Friend WithEvents btn4 As Button
    Friend WithEvents btn3 As Button
    Friend WithEvents btn2 As Button
    Friend WithEvents btn1 As Button
    Friend WithEvents btn0 As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnSub As Button
    Friend WithEvents btnMul As Button
    Friend WithEvents btnDiv As Button
    Friend WithEvents btnMod As Button
    Friend WithEvents btnDot As Button
    Friend WithEvents btnEqual As Button
    Friend WithEvents btnAdd As Button
    Friend WithEvents btnOpen As Button
    Friend WithEvents btnClose As Button

End Class
