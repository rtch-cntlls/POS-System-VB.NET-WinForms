Imports MySql.Data.MySqlClient
Imports System.Drawing.Printing
Public Class Payment
    Public Property Username As String
    Private Sub Payment_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        displayuser.Text = Username
        Try
            Database.connection()
            Dim pay As String = "SELECT ItemName, Price, Quantity FROM yourorder ORDER BY Order_Id DESC LIMIT 3"

            Using cmd As New MySqlCommand(pay, Database.conn)
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    Dim orderIndex As Integer = 1

                    While reader.Read()
                        Dim itemName As String = reader("ItemName").ToString()
                        Dim price As Double = Convert.ToDouble(reader("Price"))
                        Dim quantity As Integer = Convert.ToInt32(reader("Quantity"))

                        Select Case orderIndex
                            Case 1
                                product1.Text = itemName
                                price1.Text = price.ToString("C")
                                pricecompute1.Text = price.ToString()
                                quantity1.Text = quantity.ToString()
                                order1.Visible = True
                            Case 2
                                product2.Text = itemName
                                price2.Text = price.ToString("C")
                                pricecompute2.Text = price.ToString()
                                quantity2.Text = quantity.ToString()
                                order2.Visible = True
                            Case 3
                                product3.Text = itemName
                                price3.Text = price.ToString("C")
                                pricecompute3.Text = price.ToString()
                                quantity3.Text = quantity.ToString()
                                order3.Visible = True
                        End Select
                        orderIndex += 1
                    End While
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
        changeload()
    End Sub

    Private Sub changeload()
        If price1.Visible = True AndAlso price2.Visible = True AndAlso price3.Visible = True Then
            Dim num1 As Double = Convert.ToDouble(pricecompute1.Text)
            Dim num2 As Double = Convert.ToDouble(pricecompute2.Text)
            Dim num3 As Double = Convert.ToDouble(pricecompute3.Text)
            Dim quan1 As Integer = Convert.ToInt32(quantity1.Text)
            Dim total1 As Double = num1 * quan1
            Dim quan2 As Integer = Convert.ToInt32(quantity2.Text)
            Dim total2 As Double = num2 * quan2
            Dim quan3 As Integer = Convert.ToInt32(quantity3.Text)
            Dim total3 As Double = num3 * quan3
            Dim totalprice As Integer = total1 + total2 + total3

            total.Text = totalprice.ToString("C")
            totalcompute.Text = totalprice.ToString()
            total.Visible = True
            If cash.Text <> "" Then
                Dim cashtxt As Double = Convert.ToDouble(cash.Text)
                Dim changetxt As Double = cashtxt - totalprice
                change.Text = changetxt.ToString("C")
                changecompute.Text = changetxt.ToString()
                change.Visible = True
            End If
        ElseIf price1.Visible = True AndAlso price2.Visible = True Then
            Dim num1 As Double = Convert.ToDouble(pricecompute1.Text)
            Dim num2 As Double = Convert.ToDouble(pricecompute2.Text)
            Dim quan1 As Integer = Convert.ToInt32(quantity1.Text)
            Dim total1 As Double = num1 * quan1
            Dim quan2 As Integer = Convert.ToInt32(quantity2.Text)
            Dim total2 As Double = num2 * quan2
            Dim totalprice As Integer = total1 + total2
            If cash.Text <> "" Then
                Dim cashtxt As Double = Convert.ToDouble(cash.Text)
                Dim changetxt As Double = cashtxt - totalprice
                change.Text = changetxt.ToString("C")
                changecompute.Text = changetxt.ToString()
                change.Visible = True

            End If
            total.Text = totalprice.ToString("C")
            totalcompute.Text = totalprice.ToString()
            total.Visible = True
        Else
            Dim num1 As Double = Convert.ToDouble(pricecompute1.Text)
            Dim quan1 As Double = Convert.ToDouble(quantity1.Text)
            Dim total1 As Double = num1 * quan1
            total.Text = total1.ToString("C")
            totalcompute.Text = total1.ToString()
            If cash.Text <> "" Then
                Dim cashtxt As Double = Convert.ToDouble(cash.Text)
                Dim changetxt As Double = cashtxt - total1
                change.Text = changetxt.ToString("C")
                changecompute.Text = changetxt.ToString()
                change.Visible = True
            End If
            total.Visible = True
        End If
    End Sub

    Private Sub zero_Click(sender As Object, e As EventArgs) Handles zero.Click
        If cash.Text <> "" Then
            cash.Text += "0"
        Else
            cash.Text = "0"
        End If
    End Sub

    Private Sub one_Click(sender As Object, e As EventArgs) Handles one.Click
        If cash.Text <> "" Then
            cash.Text += "1"
        Else
            cash.Text = "1"
        End If
    End Sub

    Private Sub two_Click(sender As Object, e As EventArgs) Handles two.Click
        If cash.Text <> "" Then
            cash.Text += "2"
        Else
            cash.Text = "2"
        End If
    End Sub

    Private Sub three_Click(sender As Object, e As EventArgs) Handles three.Click
        If cash.Text <> "" Then
            cash.Text += "3"
        Else
            cash.Text = "3"
        End If
    End Sub

    Private Sub four_Click(sender As Object, e As EventArgs) Handles four.Click
        If cash.Text <> "" Then
            cash.Text += "4"
        Else
            cash.Text = "4"
        End If
    End Sub

    Private Sub five_Click(sender As Object, e As EventArgs) Handles five.Click
        If cash.Text <> "" Then
            cash.Text += "5"
        Else
            cash.Text = "5"
        End If
    End Sub

    Private Sub six_Click(sender As Object, e As EventArgs) Handles six.Click
        If cash.Text <> "" Then
            cash.Text += "6"
        Else
            cash.Text = "6"
        End If
    End Sub

    Private Sub seven_Click(sender As Object, e As EventArgs) Handles seven.Click
        If cash.Text <> "" Then
            cash.Text += "7"
        Else
            cash.Text = "7"
        End If
    End Sub

    Private Sub eight_Click(sender As Object, e As EventArgs) Handles eight.Click
        If cash.Text <> "" Then
            cash.Text += "8"
        Else
            cash.Text = "8"
        End If
    End Sub

    Private Sub nine_Click(sender As Object, e As EventArgs) Handles nine.Click
        If cash.Text <> "" Then
            cash.Text += "9"
        Else
            cash.Text = "9"
        End If
    End Sub
    Private Sub delete_Click(sender As Object, e As EventArgs) Handles delete.Click
        If cash.Text.Length > 0 Then
            cash.Text = cash.Text.Remove(cash.Text.Length - 1, 1)
        End If
    End Sub

    Private Sub clear_Click(sender As Object, e As EventArgs) Handles clear.Click
        cash.Text = ""
    End Sub

    Private Sub compute_Click(sender As Object, e As EventArgs) Handles compute.Click
        changeload()
    End Sub

    Private Sub pay_Click(sender As Object, e As EventArgs) Handles pay.Click
        If change.Visible = True Then
            PrintDialog1.Document = receipt
            If PrintDialog1.ShowDialog() = DialogResult.OK Then
                receipt.Print()
            End If
        End If
        If order1.Visible = True Then
            Try
                Dim itemName As String = product1.Text
                Dim priceText As String = price1.Text.Replace("$", String.Empty).Trim()
                Dim price As Double = priceText
                Dim quant As Integer = Convert.ToInt32(quantity1.Text)
                Dim dateNow As Date = DateTime.Now
                Dim amount As Double = Convert.ToDouble(cash.Text)
                Dim pchange As Double = Convert.ToDouble(changecompute.Text)
                Dim tamount As Double = Convert.ToDouble(totalcompute.Text)
                Database.connection()

                Dim accountID As Integer = 0
                Dim account As String = "SELECT Id FROM account WHERE Username = @username"

                Using selectCommand As New MySqlCommand(account, Database.conn)
                    selectCommand.Parameters.AddWithValue("@username", displayuser.Text)
                    Dim reader As MySqlDataReader = selectCommand.ExecuteReader()

                    If reader.Read() Then
                        accountID = Convert.ToInt32(reader("id"))
                        Label2.Text = accountID.ToString()
                    End If
                    reader.Close()
                End Using


                Dim deleteQuery As String = "DELETE FROM yourorder WHERE ItemName = @Name"
                Using deleteCommand As New MySqlCommand(deleteQuery, Database.conn)
                    deleteCommand.Parameters.AddWithValue("@Name", itemName)
                    Dim rowsAffected As Integer = deleteCommand.ExecuteNonQuery()
                    If rowsAffected > 0 Then
                        product1.Text = ""
                        price1.Text = ""
                        quantity1.Text = ""
                    End If
                End Using
                Dim query As String = "INSERT INTO items (ItemName, Price, Quantity, Date, Cash, Cash_Change, Total_Price, Account_Id) VALUES (@itemName, @price, @quant, @dateNow, @amount, @pchange, @tamount, @accountID)"
                Using cmd As New MySqlCommand(query, Database.conn)
                    cmd.Parameters.AddWithValue("@itemName", itemName)
                    cmd.Parameters.AddWithValue("@price", price)
                    cmd.Parameters.AddWithValue("@quant", quant)
                    cmd.Parameters.AddWithValue("@dateNow", dateNow)
                    cmd.Parameters.AddWithValue("@amount", amount)
                    cmd.Parameters.AddWithValue("@pchange", pchange)
                    cmd.Parameters.AddWithValue("@tamount", tamount)
                    cmd.Parameters.AddWithValue("@accountID", accountID)
                    cmd.ExecuteNonQuery()
                End Using
            Catch ex As Exception
                MessageBox.Show("An error occurred: " & ex.Message)
            End Try
        End If
        If order2.Visible = True Then
            Try
                Dim itemName As String = product2.Text
                Dim priceText As String = price2.Text.Replace("$", String.Empty).Trim()
                Dim price As Double = priceText
                Dim quant As Integer = Convert.ToInt32(quantity2.Text)
                Dim dateNow As Date = Date.Now
                Dim amount As Double = Convert.ToDouble(cash.Text)
                Dim pchange As Double = Convert.ToDouble(changecompute.Text)
                Dim tamount As Double = Convert.ToDouble(totalcompute.Text)
                Database.connection()

                Dim accountID As Integer = 0
                Dim account As String = "SELECT Id FROM account WHERE Username = @username"

                Using selectCommand As New MySqlCommand(account, Database.conn)
                    selectCommand.Parameters.AddWithValue("@username", displayuser.Text)
                    Dim reader As MySqlDataReader = selectCommand.ExecuteReader()

                    If reader.Read() Then
                        accountID = Convert.ToInt32(reader("id"))
                        Label2.Text = accountID.ToString()
                    End If
                    reader.Close()
                End Using

                Dim deleteQuery As String = "DELETE FROM yourorder WHERE ItemName = @Name"
                Using deleteCommand As New MySqlCommand(deleteQuery, Database.conn)
                    deleteCommand.Parameters.AddWithValue("@Name", itemName)
                    Dim rowsAffected As Integer = deleteCommand.ExecuteNonQuery()
                    If rowsAffected > 0 Then
                        product2.Text = ""
                        price2.Text = ""
                        quantity2.Text = ""
                    End If
                End Using
                Dim query As String = "INSERT INTO items (ItemName, Price, Quantity, Date,Cash,Cash_Change,Total_Price) VALUES (@itemName, @price, @quant, @dateNow,@amount,@pchange,@tamount)"
                Using cmd As New MySqlCommand(query, Database.conn)
                    cmd.Parameters.AddWithValue("@itemName", itemName)
                    cmd.Parameters.AddWithValue("@price", price)
                    cmd.Parameters.AddWithValue("@quant", quant)
                    cmd.Parameters.AddWithValue("@dateNow", dateNow)
                    cmd.Parameters.AddWithValue("@amount", amount)
                    cmd.Parameters.AddWithValue("@pchange", pchange)
                    cmd.Parameters.AddWithValue("@tamount", tamount)
                    cmd.ExecuteNonQuery()
                End Using
            Catch ex As Exception
                MessageBox.Show("An error occurred: " & ex.Message)
            End Try
        End If
        If order3.Visible = True Then
            Try
                Dim itemName As String = product3.Text
                Dim priceText As String = price3.Text.Replace("$", String.Empty).Trim()
                Dim price As Double = priceText
                Dim quant As Integer = Convert.ToInt32(quantity3.Text)
                Dim dateNow As Date = Date.Now
                Dim amount As Double = Convert.ToDouble(cash.Text)
                Dim pchange As Double = Convert.ToDouble(changecompute.Text)
                Dim tamount As Double = Convert.ToDouble(totalcompute.Text)
                Database.connection()
                Dim accountID As Integer = 0
                Dim account As String = "SELECT Id FROM account WHERE Username = @username"

                Using selectCommand As New MySqlCommand(account, Database.conn)
                    selectCommand.Parameters.AddWithValue("@username", displayuser.Text)
                    Dim reader As MySqlDataReader = selectCommand.ExecuteReader()

                    If reader.Read() Then
                        accountID = Convert.ToInt32(reader("id"))
                        Label2.Text = accountID.ToString()
                    End If
                    reader.Close()
                End Using
                Dim deleteQuery As String = "DELETE FROM yourorder WHERE ItemName = @Name"
                Using deleteCommand As New MySqlCommand(deleteQuery, Database.conn)
                    deleteCommand.Parameters.AddWithValue("@Name", itemName)
                    Dim rowsAffected As Integer = deleteCommand.ExecuteNonQuery()
                    If rowsAffected > 0 Then
                        product3.Text = ""
                        price3.Text = ""
                        quantity3.Text = ""
                    End If
                End Using
                Dim query As String = "INSERT INTO items (ItemName, Price, Quantity, Date,Cash,Cash_Change,Total_Price) VALUES (@itemName, @price, @quant, @dateNow,@amount,@pchange,@tamount)"
                Using cmd As New MySqlCommand(query, Database.conn)
                    cmd.Parameters.AddWithValue("@itemName", itemName)
                    cmd.Parameters.AddWithValue("@price", price)
                    cmd.Parameters.AddWithValue("@quant", quant)
                    cmd.Parameters.AddWithValue("@dateNow", dateNow)
                    cmd.Parameters.AddWithValue("@amount", amount)
                    cmd.Parameters.AddWithValue("@pchange", pchange)
                    cmd.Parameters.AddWithValue("@tamount", tamount)
                    cmd.ExecuteNonQuery()
                End Using
            Catch ex As Exception
                MessageBox.Show("An error occurred: " & ex.Message)
            End Try
        End If

    End Sub

    Private Sub receipt_PrintPage(sender As Object, e As PrintPageEventArgs) Handles receipt.PrintPage
        Dim printFont As New Font("Courier New", 10)
        Dim headerFont As New Font("Courier New", 12, FontStyle.Bold)
        Dim titleFont As New Font("Arial", 20, FontStyle.Bold)
        Dim yPos As Single = 0
        Dim leftMargin As Single = e.MarginBounds.Left
        Dim topMargin As Single = e.MarginBounds.Top

        yPos = topMargin
        e.Graphics.DrawString("Snack Stream", titleFont, Brushes.Black, leftMargin, yPos)
        yPos += 40

        yPos += 20
        e.Graphics.DrawString("------------------------------------------------------", printFont, Brushes.Black, leftMargin, yPos)
        yPos += 20

        Dim purchaseDate As String = "Date: " & DateTime.Now.ToString("MM/dd/yyyy")
        Dim purchaseTime As String = "Time: " & DateTime.Now.ToString("hh:mm tt")

        e.Graphics.DrawString(purchaseDate, printFont, Brushes.Black, leftMargin, yPos)
        yPos += 20
        e.Graphics.DrawString(purchaseTime, printFont, Brushes.Black, leftMargin, yPos)
        yPos += 30

        e.Graphics.DrawString("Item Details", headerFont, Brushes.Black, leftMargin, yPos)
        yPos += 30

        e.Graphics.DrawString("Qty   Description           Price     Amount", headerFont, Brushes.Black, leftMargin, yPos)
        yPos += 20
        e.Graphics.DrawString("------------------------------------------------------", printFont, Brushes.Black, leftMargin, yPos)
        yPos += 20

        If product1.Visible Then
            Dim amount1 As Single = Convert.ToSingle(price1.Text.Trim("₱"c)) * Convert.ToInt32(quantity1.Text)
            e.Graphics.DrawString($"{quantity1.Text,-5} {product1.Text,-20} {price1.Text,10}   ₱{amount1,6:0.00}", printFont, Brushes.Black, leftMargin, yPos)
            yPos += 20
        End If

        If product2.Visible Then
            Dim amount2 As Single = Convert.ToSingle(price2.Text.Trim("₱"c)) * Convert.ToInt32(quantity2.Text)
            e.Graphics.DrawString($"{quantity2.Text,-5} {product2.Text,-20} {price2.Text,10}   ₱{amount2,6:0.00}", printFont, Brushes.Black, leftMargin, yPos)
            yPos += 20
        End If

        If product3.Visible Then
            Dim amount3 As Single = Convert.ToSingle(price3.Text.Trim("₱"c)) * Convert.ToInt32(quantity3.Text)
            e.Graphics.DrawString($"{quantity3.Text,-5} {product3.Text,-20} {price3.Text,10}   ₱{amount3,6:0.00}", printFont, Brushes.Black, leftMargin, yPos)
            yPos += 20
        End If

        yPos += 20
        e.Graphics.DrawString("------------------------------------------------------", printFont, Brushes.Black, leftMargin, yPos)
        yPos += 20

        e.Graphics.DrawString($"Total: {total.Text}", headerFont, Brushes.Black, leftMargin, yPos)
        yPos += 20
        e.Graphics.DrawString($"Cash: {cash.Text}", headerFont, Brushes.Black, leftMargin, yPos)
        yPos += 20
        e.Graphics.DrawString($"Change: {change.Text}", headerFont, Brushes.Black, leftMargin, yPos)
        yPos += 30

        e.Graphics.DrawString("Thank you for shopping with us!", printFont, Brushes.Black, leftMargin, yPos)
        yPos += 20
        e.Graphics.DrawString("Please come again!", printFont, Brushes.Black, leftMargin, yPos)
        yPos += 20
        e.Graphics.DrawString("Visit us online at www.snackstream.com", printFont, Brushes.Black, leftMargin, yPos)
        yPos += 20
        e.Graphics.DrawString("Follow us on social media @SnackStream", printFont, Brushes.Black, leftMargin, yPos)
    End Sub

    Private Sub backbtn_Click(sender As Object, e As EventArgs) Handles backbtn.Click
        Me.Hide()
        Login.Show()
    End Sub
End Class