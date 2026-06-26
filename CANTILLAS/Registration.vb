Imports MySql.Data.MySqlClient
Imports System.Security.Cryptography
Imports System.Text
Imports System.Text.RegularExpressions

Public Class Registration

    Private Function EncryptString(plainText As String, key As String) As String
        Dim rijndaelCipher As New RijndaelManaged()
        Dim plainTextData() As Byte = Encoding.Unicode.GetBytes(plainText)
        Dim secretKey() As Byte = New MD5CryptoServiceProvider().ComputeHash(Encoding.Unicode.GetBytes(key))
        Dim transform As ICryptoTransform = rijndaelCipher.CreateEncryptor(secretKey, secretKey)
        Dim cipherText As Byte() = transform.TransformFinalBlock(plainTextData, 0, plainTextData.Length)
        Return Convert.ToBase64String(cipherText)
    End Function

    Private Function IsValidEmail(email As String) As Boolean
        Dim pattern As String = "^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$"
        Dim regex As New Regex(pattern)
        Return regex.IsMatch(email)
    End Function

    Private Sub registerbtn_Click(sender As Object, e As EventArgs) Handles registerbtn.Click
        If Firstnametxt.Text <> "" AndAlso Lastnametxt.Text <> "" AndAlso Usernametxt.Text <> "" AndAlso Emailtxt.Text <> "" AndAlso Phonetxt.Text <> "" AndAlso Passwordtxt.Text <> "" AndAlso Conpassword.Text <> "" Then
            Try
                Database.connection()

                If Passwordtxt.Text <> Conpassword.Text Then
                    MessageBox.Show("Password and confirm password do not match.")
                    Return
                End If

                If Not IsValidEmail(Emailtxt.Text) Then
                    MessageBox.Show("Invalid email format.")
                    Return
                End If

                If Phonetxt.Text.Length <> 11 Then
                    MessageBox.Show("Please enter a valid phone number.")
                    Return
                End If

                If Passwordtxt.Text.Length < 6 Then
                    MessageBox.Show("Password Atleast 6 characters")
                    Return
                End If

                Dim encryptedPassword As String = EncryptString(Conpassword.Text, "YourSecretKey")

                Dim checkUsernameQuery As String = "SELECT COUNT(*) FROM account WHERE Username = @Username"
                Using cmdCheckUsername As New MySqlCommand(checkUsernameQuery, Database.conn)
                    cmdCheckUsername.Parameters.AddWithValue("@Username", Usernametxt.Text)
                    Dim usernameCount As Integer = Convert.ToInt32(cmdCheckUsername.ExecuteScalar())
                    If usernameCount > 0 Then
                        MessageBox.Show("Username already exists. Please choose a different username.")
                        Return
                    End If
                End Using

                Dim register As String = "INSERT INTO account (FirstName, LastName, Username, Email, Phone, Password) VALUES (@Firstname, @Lastname, @Username, @Email, @Phone, @Password)"
                Using cmd As New MySqlCommand(register, Database.conn)
                    cmd.Parameters.AddWithValue("@Firstname", Firstnametxt.Text)
                    cmd.Parameters.AddWithValue("@Lastname", Lastnametxt.Text)
                    cmd.Parameters.AddWithValue("@Username", Usernametxt.Text)
                    cmd.Parameters.AddWithValue("@Email", Emailtxt.Text)
                    cmd.Parameters.AddWithValue("@Phone", Phonetxt.Text)
                    cmd.Parameters.AddWithValue("@Password", encryptedPassword)
                    cmd.ExecuteNonQuery()
                End Using
                Firstnametxt.Text = ""
                Lastnametxt.Text = ""
                Usernametxt.Text = ""
                Emailtxt.Text = ""
                Phonetxt.Text = ""
                Passwordtxt.Text = ""
                MessageBox.Show("Successfully Registered!")
                Login.Show()
                Me.Hide()
            Catch ex As Exception
                MessageBox.Show("Error: " & ex.Message)
            End Try
        Else
            MessageBox.Show("Please fill in all required fields.")
        End If
    End Sub

    Private Sub shwpassword_CheckedChanged(sender As Object, e As EventArgs) Handles shwpassword.CheckedChanged
        If shwpassword.Checked Then
            Passwordtxt.PasswordChar = ControlChars.NullChar
            Conpassword.PasswordChar = ControlChars.NullChar
        Else
            Passwordtxt.PasswordChar = "*"
            Conpassword.PasswordChar = "*"
        End If
    End Sub

    Private Sub Registration_KeyPress(sender As Object, e As KeyPressEventArgs) Handles MyBase.KeyPress, Lastnametxt.KeyPress, Firstnametxt.KeyPress
        If Not Char.IsLetter(e.KeyChar) AndAlso e.KeyChar <> ControlChars.Back AndAlso e.KeyChar <> " " Then
            e.Handled = True
        End If
    End Sub

    Private Sub Passwordtxt_KeyPress(sender As Object, e As KeyPressEventArgs) Handles Passwordtxt.KeyPress, Conpassword.KeyPress
        If Not Char.IsLetterOrDigit(e.KeyChar) AndAlso e.KeyChar <> ControlChars.Back Then
            e.Handled = True
        End If
    End Sub

    Private Sub Lastnametxt_TextChanged(sender As Object, e As EventArgs) Handles Lastnametxt.TextChanged
        updateusername()
    End Sub

    Private Sub updateusername()
        Dim username As String = Firstnametxt.Text & "." & Lastnametxt.Text
        Usernametxt.Text = username
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Hide()
        Login.Show()
    End Sub

    Private Sub Phonetxt_KeyPress(sender As Object, e As KeyPressEventArgs) Handles Phonetxt.KeyPress
        If Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> ControlChars.Back Then
            e.Handled = True
        End If
    End Sub

End Class
