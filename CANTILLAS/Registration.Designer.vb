<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Registration
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.registerbtn = New System.Windows.Forms.Button()
        Me.shwpassword = New System.Windows.Forms.CheckBox()
        Me.Conpassword = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Passwordtxt = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Usernametxt = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Emailtxt = New System.Windows.Forms.TextBox()
        Me.Phonetxt = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Lastnametxt = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Firstnametxt = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Label9 = New System.Windows.Forms.Label()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'registerbtn
        '
        Me.registerbtn.BackColor = System.Drawing.Color.MediumSpringGreen
        Me.registerbtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.registerbtn.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.registerbtn.ForeColor = System.Drawing.Color.Black
        Me.registerbtn.Location = New System.Drawing.Point(94, 531)
        Me.registerbtn.Name = "registerbtn"
        Me.registerbtn.Size = New System.Drawing.Size(488, 46)
        Me.registerbtn.TabIndex = 47
        Me.registerbtn.Text = "Register"
        Me.registerbtn.UseVisualStyleBackColor = False
        '
        'shwpassword
        '
        Me.shwpassword.AutoSize = True
        Me.shwpassword.Font = New System.Drawing.Font("Impact", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.shwpassword.Location = New System.Drawing.Point(367, 450)
        Me.shwpassword.Name = "shwpassword"
        Me.shwpassword.Size = New System.Drawing.Size(221, 39)
        Me.shwpassword.TabIndex = 46
        Me.shwpassword.Text = "Show password"
        Me.shwpassword.UseVisualStyleBackColor = True
        '
        'Conpassword
        '
        Me.Conpassword.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Conpassword.Location = New System.Drawing.Point(367, 380)
        Me.Conpassword.Multiline = True
        Me.Conpassword.Name = "Conpassword"
        Me.Conpassword.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.Conpassword.Size = New System.Drawing.Size(217, 33)
        Me.Conpassword.TabIndex = 45
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Impact", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(360, 352)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(254, 39)
        Me.Label6.TabIndex = 44
        Me.Label6.Text = "Confirm Password"
        '
        'Passwordtxt
        '
        Me.Passwordtxt.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Passwordtxt.Location = New System.Drawing.Point(365, 309)
        Me.Passwordtxt.Multiline = True
        Me.Passwordtxt.Name = "Passwordtxt"
        Me.Passwordtxt.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.Passwordtxt.Size = New System.Drawing.Size(217, 33)
        Me.Passwordtxt.TabIndex = 43
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Impact", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(360, 280)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(144, 39)
        Me.Label7.TabIndex = 42
        Me.Label7.Text = "Password"
        '
        'Usernametxt
        '
        Me.Usernametxt.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Usernametxt.Location = New System.Drawing.Point(365, 236)
        Me.Usernametxt.Multiline = True
        Me.Usernametxt.Name = "Usernametxt"
        Me.Usernametxt.Size = New System.Drawing.Size(217, 33)
        Me.Usernametxt.TabIndex = 41
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Impact", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(360, 207)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(151, 39)
        Me.Label8.TabIndex = 40
        Me.Label8.Text = "Username"
        '
        'Emailtxt
        '
        Me.Emailtxt.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Emailtxt.Location = New System.Drawing.Point(96, 450)
        Me.Emailtxt.Multiline = True
        Me.Emailtxt.Name = "Emailtxt"
        Me.Emailtxt.Size = New System.Drawing.Size(217, 33)
        Me.Emailtxt.TabIndex = 39
        '
        'Phonetxt
        '
        Me.Phonetxt.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Phonetxt.Location = New System.Drawing.Point(96, 380)
        Me.Phonetxt.Multiline = True
        Me.Phonetxt.Name = "Phonetxt"
        Me.Phonetxt.Size = New System.Drawing.Size(217, 33)
        Me.Phonetxt.TabIndex = 38
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Impact", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(89, 352)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(208, 39)
        Me.Label5.TabIndex = 37
        Me.Label5.Text = "Phone Number"
        '
        'Lastnametxt
        '
        Me.Lastnametxt.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Lastnametxt.Location = New System.Drawing.Point(94, 309)
        Me.Lastnametxt.Multiline = True
        Me.Lastnametxt.Name = "Lastnametxt"
        Me.Lastnametxt.Size = New System.Drawing.Size(217, 33)
        Me.Lastnametxt.TabIndex = 36
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Impact", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(89, 280)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(150, 39)
        Me.Label3.TabIndex = 35
        Me.Label3.Text = "Last Name"
        '
        'Firstnametxt
        '
        Me.Firstnametxt.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Firstnametxt.Location = New System.Drawing.Point(94, 236)
        Me.Firstnametxt.Multiline = True
        Me.Firstnametxt.Name = "Firstnametxt"
        Me.Firstnametxt.Size = New System.Drawing.Size(217, 33)
        Me.Firstnametxt.TabIndex = 34
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Impact", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(89, 207)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(154, 39)
        Me.Label2.TabIndex = 33
        Me.Label2.Text = "First Name"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Showcard Gothic", 48.0!, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.SandyBrown
        Me.Label1.Location = New System.Drawing.Point(24, 61)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(724, 119)
        Me.Label1.TabIndex = 32
        Me.Label1.Text = "REGISTRATION"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Humnst777 Blk BT", 20.0!, CType((System.Drawing.FontStyle.Italic Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.Maroon
        Me.Label4.Location = New System.Drawing.Point(850, 553)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(299, 50)
        Me.Label4.TabIndex = 49
        Me.Label4.Text = "Snack Stream"
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.CANTILLAS.My.Resources.Resources.BITE_BUDDY_LOGO
        Me.PictureBox1.Location = New System.Drawing.Point(754, 167)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(434, 383)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 48
        Me.PictureBox1.TabStop = False
        '
        'Button1
        '
        Me.Button1.BackColor = System.Drawing.Color.Maroon
        Me.Button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button1.Font = New System.Drawing.Font("Impact", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.ForeColor = System.Drawing.Color.White
        Me.Button1.Location = New System.Drawing.Point(1126, 12)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(136, 45)
        Me.Button1.TabIndex = 50
        Me.Button1.Text = "Back"
        Me.Button1.UseVisualStyleBackColor = False
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Impact", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(89, 416)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(87, 39)
        Me.Label9.TabIndex = 51
        Me.Label9.Text = "Email"
        '
        'Registration
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(10.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.BlanchedAlmond
        Me.ClientSize = New System.Drawing.Size(1274, 661)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.registerbtn)
        Me.Controls.Add(Me.shwpassword)
        Me.Controls.Add(Me.Conpassword)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Passwordtxt)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Usernametxt)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.Emailtxt)
        Me.Controls.Add(Me.Phonetxt)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Lastnametxt)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Firstnametxt)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "Registration"
        Me.ShowIcon = False
        Me.Text = "Registration"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents registerbtn As Button
    Friend WithEvents shwpassword As CheckBox
    Friend WithEvents Conpassword As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents Passwordtxt As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents Usernametxt As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents Emailtxt As TextBox
    Friend WithEvents Phonetxt As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Lastnametxt As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Firstnametxt As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Button1 As Button
    Friend WithEvents Label9 As Label
End Class
