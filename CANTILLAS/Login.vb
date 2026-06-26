Imports MySql.Data.MySqlClient
Imports System.Security.Cryptography
Imports System.Text
Public Class Login
    Private Function DecryptPassword(encryptedPassword As String, key As String) As String
        Dim rijndaelCipher As New RijndaelManaged()
        Dim encryptedData() As Byte = Convert.FromBase64String(encryptedPassword)
        Dim secretKey() As Byte = New MD5CryptoServiceProvider().ComputeHash(Encoding.Unicode.GetBytes(key))
        Dim transform As ICryptoTransform = rijndaelCipher.CreateDecryptor(secretKey, secretKey)
        Dim plainTextData As Byte() = transform.TransformFinalBlock(encryptedData, 0, encryptedData.Length)
        Return Encoding.Unicode.GetString(plainTextData)
    End Function
    Private Sub loginbtn_Click(sender As Object, e As EventArgs) Handles loginbtn.Click

        If Usernametxt.Text <> "" OrElse Passwordtxt.Text <> "" Then
            Try
                Database.connection()
                Dim username As String = Usernametxt.Text
                Dim password As String = Passwordtxt.Text

                Dim login As String = "SELECT Username, Password FROM account WHERE Username = @Username"
                Using cmd As New MySqlCommand(login, Database.conn)
                    cmd.Parameters.AddWithValue("@Username", username)
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            Dim storedEncryptedPassword As String = reader("password").ToString()
                            Dim decryptedPassword As String = DecryptPassword(storedEncryptedPassword, "YourSecretKey")

                            If password = decryptedPassword Then
                                MessageBox.Show("Login Successful!")
                                Usernametxt.Text = ""
                                Passwordtxt.Text = ""
                                If username.ToLower() = "admin.admin" Then
                                    AdminPage.Show()
                                    Me.Hide()
                                Else
                                    Dim clientForm As New Client()
                                    clientForm.LoggedInUsername = username
                                    clientForm.Show()
                                    Me.Hide()
                                End If
                            Else
                                MessageBox.Show("Invalid Password.")
                            End If
                        Else
                            MessageBox.Show("Username not found.")
                        End If
                    End Using
                End Using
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
        Else
            Passwordtxt.PasswordChar = "*"
        End If
    End Sub

    Private Sub register_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles register.LinkClicked
        Me.Hide()
        Registration.Show()
    End Sub
End Class