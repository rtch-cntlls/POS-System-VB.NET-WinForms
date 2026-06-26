Imports MySql.Data.MySqlClient
Imports System.IO

Public Class Client
    Public Property LoggedInUsername As String
    Private Sub Client_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If Not String.IsNullOrEmpty(LoggedInUsername) Then
            account.Text = LoggedInUsername
            LoadId()
        End If
        Try
            Database.connection()

            Dim pastries As String = "SELECT ItemName, Price, Stock, Category, Image FROM pastries"
            Using command As New MySqlCommand(pastries, Database.conn)
                Using reader As MySqlDataReader = command.ExecuteReader()
                    Dim pictureBoxList As New List(Of PictureBox) From {img1, img2, img3, img4, img5, img6, img7, img8, img9, img10, img11, img12, img13, img14, img15, img16, img17, img18}
                    Dim nameLabelList As New List(Of Label) From {name1, name2, name3, name4, name5, name6, name7, name8, name9, name10, name11, name12, name13, name14, name15, name16, name17, name18}
                    Dim priceLabelList As New List(Of Label) From {price1, price2, price3, price4, price5, price6, price7, price8, price9, price10, price11, price12, price13, price14, price15, price16, price17, price18}
                    Dim stockLabelList As New List(Of Label) From {stock1, stock2, stock3, stock4, stock5, stock6, stock7, stock8, stock9, stock10, stock11, stock12, stock13, stock14, stock15, stock16, stock17, stock18}
                    Dim item As New List(Of GroupBox) From {item1, item2, item3, item4, item5, item6, item7, item8, item9, item10, item11, item12, item13, item14, item15, item16, item17, item18}

                    Dim i As Integer = 0
                    If reader.HasRows Then
                        While reader.Read() AndAlso i < pictureBoxList.Count
                            Dim imgBytes As Byte() = CType(reader("Image"), Byte())
                            Using ms As New MemoryStream(imgBytes)
                                pictureBoxList(i).Image = Image.FromStream(ms)
                            End Using

                            nameLabelList(i).Text = reader("ItemName").ToString()
                            priceLabelList(i).Text = String.Format(System.Globalization.CultureInfo.GetCultureInfo("en-PH"), "{0:C}", reader("Price"))
                            stockLabelList(i).Text = "Left: " & reader("Stock").ToString()
                            item(i).Visible = True
                            stockLabelList(i).Visible = False
                            i += 1
                        End While
                    Else
                        emptypastries.Visible = True
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
        Try
            Database.connection()
            Dim pastries As String = "SELECT ItemName, Price, Stock, Category, Image FROM chips"
            Using command As New MySqlCommand(pastries, Database.conn)
                Using reader As MySqlDataReader = command.ExecuteReader()
                    Dim chipsPictureBoxList As New List(Of PictureBox) From {chipsimg1, chipsimg2, chipsimg3, chipsimg4, chipsimg5, chipsimg6, chipsimg7, chipsimg8, chipsimg9, chipsimg10, chipsimg11, chipsimg12, chipsimg13, chipsimg14, chipsimg15, chipsimg16, chipsimg17, chipsimg18}
                    Dim chipsNameLabelList As New List(Of Label) From {chipsname1, chipsname2, chipsname3, chipsname4, chipsname5, chipsname6, chipsname7, chipsname8, chipsname9, chipsname10, chipsname11, chipsname12, chipsname13, chipsname14, chipsname15, chipsname16, chipsname17, chipsname18}
                    Dim chipsPriceLabelList As New List(Of Label) From {chipsprice1, chipsprice2, chipsprice3, chipsprice4, chipsprice5, chipsprice6, chipsprice7, chipsprice8, chipsprice9, chipsprice10, chipsprice11, chipsprice12, chipsprice13, chipsprice14, chipsprice15, chipsprice16, chipsprice17, chipsprice18}
                    Dim chipsStockLabelList As New List(Of Label) From {chipstock1, chipstock2, chipstock3, chipstock4, chipstock5, chipstock6, chipstock7, chipstock8, chipstock9, chipstock10, chipstock11, chipstock12, chipstock13, chipstock14, chipstock15, chipstock16, chipstock17, chipstock18}
                    Dim chipsItemList As New List(Of GroupBox) From {chips1, chips2, chips3, chips4, chips5, chips6, chips7, chips8, chips9, chips10, chips11, chips12, chips13, chips14, chips15, chips16, chips17, chips18}

                    Dim i As Integer = 0
                    If reader.HasRows Then
                        While reader.Read() AndAlso i < chipsPictureBoxList.Count
                            Dim imgBytes As Byte() = CType(reader("Image"), Byte())
                            Using ms As New MemoryStream(imgBytes)
                                chipsPictureBoxList(i).Image = Image.FromStream(ms)
                            End Using

                            chipsNameLabelList(i).Text = reader("ItemName").ToString()
                            chipsPriceLabelList(i).Text = String.Format(System.Globalization.CultureInfo.GetCultureInfo("en-PH"), "{0:C}", reader("Price"))
                            chipsStockLabelList(i).Text = "Left: " & reader("Stock").ToString()
                            chipsItemList(i).Visible = True
                            chipsStockLabelList(i).Visible = False
                            i += 1
                        End While
                    Else
                        emptychips.Visible = True
                    End If

                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
        Try
            Database.connection()
            Dim pastries As String = "SELECT ItemName, Price, Stock, Category, Image FROM drinks"
            Using command As New MySqlCommand(pastries, Database.conn)
                Using reader As MySqlDataReader = command.ExecuteReader()
                    Dim drinksPictureBoxList As New List(Of PictureBox) From {Drinksimg1, Drinksimg2, Drinksimg3, Drinksimg4, Drinksimg5, Drinksimg6, Drinksimg7, Drinksimg8, Drinksimg9, Drinksimg10, Drinksimg11, Drinksimg12, Drinksimg13, Drinksimg14, Drinksimg15, Drinksimg16, Drinksimg17, Drinksimg18}
                    Dim drinksNameLabelList As New List(Of Label) From {Drinksname1, Drinksname2, Drinksname3, Drinksname4, Drinksname5, Drinksname6, Drinksname7, Drinksname8, Drinksname9, Drinksname10, Drinksname11, Drinksname12, Drinksname13, Drinksname14, Drinksname15, Drinksname16, Drinksname17, Drinksname18}
                    Dim drinksPriceLabelList As New List(Of Label) From {Drinkprice1, Drinkprice2, Drinkprice3, Drinkprice4, Drinkprice5, Drinkprice6, Drinkprice7, Drinkprice8, Drinkprice9, Drinkprice10, Drinkprice11, Drinkprice12, Drinkprice13, Drinkprice14, Drinkprice15, Drinkprice16, Drinkprice17, Drinkprice18}
                    Dim drinksStockLabelList As New List(Of Label) From {Drinkstock1, Drinkstock2, Drinkstock3, Drinkstock4, Drinkstock5, Drinkstock6, Drinkstock7, Drinkstock8, Drinkstock9, Drinkstock10, Drinkstock11, Drinkstock12, Drinkstock13, Drinkstock14, Drinkstock15, Drinkstock16, Drinkstock17, Drinkstock18}
                    Dim drinksItemList As New List(Of GroupBox) From {Drinks1, Drinks2, Drinks3, Drinks4, Drinks5, Drinks6, Drinks7, Drinks8, Drinks9, Drinks10, Drinks11, Drinks12, Drinks13, Drinks14, Drinks15, Drinks16, Drinks17, Drinks18}

                    Dim i As Integer = 0
                    If reader.HasRows Then
                        While reader.Read() AndAlso i < drinksPictureBoxList.Count
                            Dim imgBytes As Byte() = CType(reader("Image"), Byte())
                            Using ms As New MemoryStream(imgBytes)
                                drinksPictureBoxList(i).Image = Image.FromStream(ms)
                            End Using

                            drinksNameLabelList(i).Text = reader("ItemName").ToString()
                            drinksPriceLabelList(i).Text = String.Format(System.Globalization.CultureInfo.GetCultureInfo("en-PH"), "{0:C}", reader("Price"))
                            drinksStockLabelList(i).Text = "Left: " & reader("Stock").ToString()
                            drinksItemList(i).Visible = True
                            drinksStockLabelList(i).Visible = False
                            i += 1
                        End While
                    Else
                        emptydrinks.Visible = True
                    End If

                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub pastriesbtn_Click(sender As Object, e As EventArgs) Handles pastriesbtn.Click
        pastriespage.Show()
        chipspage.Hide()
        Drinkspage.Hide()
        pastriesbtn.BackColor = Color.White
        pastriesbtn.ForeColor = Color.Black
        chipsbtn.BackColor = Color.Transparent
        chipsbtn.ForeColor = Color.White
        drinksbtn.BackColor = Color.Transparent
        drinksbtn.ForeColor = Color.White
    End Sub

    Private Sub chipsbtn_Click(sender As Object, e As EventArgs) Handles chipsbtn.Click
        chipspage.Show()
        pastriespage.Hide()
        Drinkspage.Hide()
        chipsbtn.BackColor = Color.White
        chipsbtn.ForeColor = Color.Black
        pastriesbtn.BackColor = Color.Transparent
        pastriesbtn.ForeColor = Color.White
        drinksbtn.BackColor = Color.Transparent
        drinksbtn.ForeColor = Color.White
    End Sub

    Private Sub drinksbtn_Click(sender As Object, e As EventArgs) Handles drinksbtn.Click
        Drinkspage.Show()
        chipspage.Hide()
        pastriespage.Hide()
        drinksbtn.BackColor = Color.White
        drinksbtn.ForeColor = Color.Black
        chipsbtn.BackColor = Color.Transparent
        chipsbtn.ForeColor = Color.White
        pastriesbtn.BackColor = Color.Transparent
        pastriesbtn.ForeColor = Color.White
    End Sub

    Private Sub one_Click(sender As Object, e As EventArgs) Handles one.Click
        If quantxt.Text <> "" Then
            quantxt.Text += 1
        Else
            quantxt.Text = "1"
        End If
    End Sub

    Private Sub two_Click(sender As Object, e As EventArgs) Handles two.Click
        If quantxt.Text <> "" Then
            quantxt.Text += 2
        Else
            quantxt.Text = "2"
        End If
    End Sub

    Private Sub four_Click(sender As Object, e As EventArgs) Handles four.Click
        If quantxt.Text <> "" Then
            quantxt.Text += 4
        Else
            quantxt.Text = "4"
        End If
    End Sub

    Private Sub five_Click(sender As Object, e As EventArgs) Handles five.Click
        If quantxt.Text <> "" Then
            quantxt.Text += 5
        Else
            quantxt.Text = "5"
        End If
    End Sub

    Private Sub eight_Click(sender As Object, e As EventArgs) Handles eight.Click
        If quantxt.Text <> "" Then
            quantxt.Text += 8
        Else
            quantxt.Text = "8"
        End If
    End Sub

    Private Sub ten_Click(sender As Object, e As EventArgs) Handles ten.Click
        If quantxt.Text <> "" Then
            quantxt.Text += 10
        Else
            quantxt.Text = "10"
        End If
    End Sub

    Private Sub okaybtn_Click(sender As Object, e As EventArgs) Handles okaybtn.Click
        Try
            Database.connection()
            If CategoryTxt.Text = "Drinks" Then
                If order3.Visible = True Then
                    Dim itemName3 As String = ordername3.Text
                    Dim stockQuery As String = "SELECT Stock FROM drinks WHERE ItemName = @Name"
                    Dim stockValue As Integer

                    Using command As New MySqlCommand(stockQuery, Database.conn)
                        command.Parameters.AddWithValue("@Name", itemName3)
                        Dim result = command.ExecuteScalar()

                        If result IsNot Nothing Then
                            stockValue = Convert.ToInt32(result)

                            Dim quan As Integer = Convert.ToInt32(quantxt.Text)
                            If stockValue < quan Then
                                MessageBox.Show("Invalid Order")
                                Dim deleteQuery As String = "DELETE FROM orderTable WHERE ItemName = @Name"
                                Try
                                    Dim itemName As String = ordername3.Text
                                    Using cmd As New MySqlCommand(deleteQuery, Database.conn)
                                        cmd.Parameters.AddWithValue("@Name", itemName)
                                        Dim rowsAffected As Integer = cmd.ExecuteNonQuery()
                                        If rowsAffected > 0 Then
                                            ordername3.Text = ""
                                            orderprice3.Text = ""
                                            orderstock3.Text = ""
                                            orderimg3.Image = Nothing
                                            order3.Visible = False
                                        End If
                                    End Using
                                Catch ex As Exception
                                    Console.WriteLine(ex.Message)
                                End Try
                            Else
                                If quantitytxt3.Text = "0" Then
                                    quantitytxt3.Text = quantxt.Text
                                End If
                                Dim UpdateStock As Integer = stockValue - quan
                                orderstock3.Text = UpdateStock.ToString()
                                Dim updateQuery As String = "UPDATE drinks SET Stock = @UpdateStock WHERE ItemName = @Name"
                                Using updateCommand As New MySqlCommand(updateQuery, Database.conn)
                                    updateCommand.Parameters.AddWithValue("@UpdateStock", UpdateStock)
                                    updateCommand.Parameters.AddWithValue("@Name", itemName3)
                                    updateCommand.ExecuteNonQuery()
                                End Using
                            End If
                        End If
                    End Using
                    calcu.Visible = False
                    quantxt.Text = ""
                    cancelorder3.Visible = True
                ElseIf order2.Visible = True Then
                    Dim itemName2 As String = ordername2.Text
                    Dim stockQuery As String = "SELECT Stock FROM drinks WHERE ItemName = @Name"
                    Dim stockValue As Integer

                    Using command As New MySqlCommand(stockQuery, Database.conn)
                        command.Parameters.AddWithValue("@Name", itemName2)
                        Dim result = command.ExecuteScalar()
                        If quantitytxt2.Text = "0" Then
                            quantitytxt2.Text = quantxt.Text
                        End If
                        If result IsNot Nothing Then
                            stockValue = Convert.ToInt32(result)

                            Dim quan As Integer = Convert.ToInt32(quantxt.Text)
                            If stockValue < quan Then
                                MessageBox.Show("Invalid Order")
                                Dim deleteQuery As String = "DELETE FROM orderTable WHERE ItemName = @Name"
                                Try
                                    Dim itemName As String = ordername2.Text
                                    Using cmd As New MySqlCommand(deleteQuery, Database.conn)
                                        cmd.Parameters.AddWithValue("@Name", itemName)
                                        Dim rowsAffected As Integer = cmd.ExecuteNonQuery()
                                        If rowsAffected > 0 Then
                                            ordername2.Text = ""
                                            orderprice2.Text = ""
                                            orderstock2.Text = ""
                                            orderimg2.Image = Nothing
                                            order2.Visible = False
                                        End If
                                    End Using
                                Catch ex As Exception
                                    Console.WriteLine(ex.Message)
                                End Try
                            Else
                                If quantitytxt2.Text = "0" Then
                                    quantitytxt2.Text = quantxt.Text
                                End If
                                Dim UpdateStock As Integer = stockValue - quan
                                orderstock2.Text = UpdateStock.ToString()
                                Dim updateQuery As String = "UPDATE drinks SET Stock = @UpdateStock WHERE ItemName = @Name"
                                Using updateCommand As New MySqlCommand(updateQuery, Database.conn)
                                    updateCommand.Parameters.AddWithValue("@UpdateStock", UpdateStock)
                                    updateCommand.Parameters.AddWithValue("@Name", itemName2)
                                    updateCommand.ExecuteNonQuery()
                                End Using
                            End If
                        End If
                    End Using
                    calcu.Visible = False
                    quantxt.Text = ""
                    cancelorder2.Visible = True
                ElseIf order1.Visible = True Then
                    Dim itemName1 As String = ordername1.Text
                    Dim stockQuery As String = "SELECT Stock FROM drinks WHERE ItemName = @Name"
                    Dim stockValue As Integer

                    Using command As New MySqlCommand(stockQuery, Database.conn)
                        command.Parameters.AddWithValue("@Name", itemName1)
                        Dim result = command.ExecuteScalar()
                        If result IsNot Nothing Then
                            stockValue = Convert.ToInt32(result)

                            Dim quan As Integer = Convert.ToInt32(quantxt.Text)
                            If stockValue < quan Then
                                MessageBox.Show("Invalid Order")
                                Dim deleteQuery As String = "DELETE FROM orderTable WHERE ItemName = @Name"
                                Try
                                    Dim itemName As String = ordername1.Text
                                    Using cmd As New MySqlCommand(deleteQuery, Database.conn)
                                        cmd.Parameters.AddWithValue("@Name", itemName)
                                        Dim rowsAffected As Integer = cmd.ExecuteNonQuery()
                                        If rowsAffected > 0 Then
                                            ordername1.Text = ""
                                            orderprice1.Text = ""
                                            orderstock1.Text = ""
                                            orderimg1.Image = Nothing
                                            order1.Visible = False
                                        End If
                                    End Using
                                Catch ex As Exception
                                    Console.WriteLine(ex.Message)
                                End Try
                            Else
                                If quantitytxt1.Text = "0" Then
                                    quantitytxt1.Text = quantxt.Text
                                End If
                                Dim UpdateStock As Integer = stockValue - quan
                                orderstock1.Text = UpdateStock.ToString()
                                Dim updateQuery As String = "UPDATE drinks SET Stock = @UpdateStock WHERE ItemName = @Name"
                                Using updateCommand As New MySqlCommand(updateQuery, Database.conn)
                                    updateCommand.Parameters.AddWithValue("@UpdateStock", UpdateStock)
                                    updateCommand.Parameters.AddWithValue("@Name", itemName1)
                                    updateCommand.ExecuteNonQuery()
                                End Using
                            End If
                        End If
                    End Using
                    calcu.Visible = False
                    quantxt.Text = ""
                    cancelorder1.Visible = True
                End If
            ElseIf CategoryTxt.Text = "Chips" Then
                If order3.Visible = True Then
                    Dim itemName3 As String = ordername3.Text
                    Dim stockQuery As String = "SELECT Stock FROM chips WHERE ItemName = @Name"
                    Dim stockValue As Integer

                    Using command As New MySqlCommand(stockQuery, Database.conn)
                        command.Parameters.AddWithValue("@Name", itemName3)
                        Dim result = command.ExecuteScalar()
                        If result IsNot Nothing Then
                            stockValue = Convert.ToInt32(result)

                            Dim quan As Integer = Convert.ToInt32(quantxt.Text)
                            If stockValue < quan Then
                                MessageBox.Show("Invalid Order")
                                Dim deleteQuery As String = "DELETE FROM orderTable WHERE ItemName = @Name"
                                Try
                                    Dim itemName As String = ordername3.Text
                                    Using cmd As New MySqlCommand(deleteQuery, Database.conn)
                                        cmd.Parameters.AddWithValue("@Name", itemName)
                                        Dim rowsAffected As Integer = cmd.ExecuteNonQuery()
                                        If rowsAffected > 0 Then
                                            ordername3.Text = ""
                                            orderprice3.Text = ""
                                            orderstock3.Text = ""
                                            orderimg3.Image = Nothing
                                            order3.Visible = False
                                        End If
                                    End Using
                                Catch ex As Exception
                                    MessageBox.Show(ex.Message)
                                End Try
                            Else
                                If quantitytxt3.Text = "0" Then
                                    quantitytxt3.Text = quantxt.Text
                                End If
                                Dim UpdateStock As Integer = stockValue - quan
                                orderstock3.Text = UpdateStock.ToString()
                                Dim updateQuery As String = "UPDATE chips SET Stock = @UpdateStock WHERE ItemName = @Name"
                                Using updateCommand As New MySqlCommand(updateQuery, Database.conn)
                                    updateCommand.Parameters.AddWithValue("@UpdateStock", UpdateStock)
                                    updateCommand.Parameters.AddWithValue("@Name", itemName3)
                                    updateCommand.ExecuteNonQuery()
                                End Using
                            End If
                        End If
                    End Using
                    calcu.Visible = False
                    quantxt.Text = ""
                    cancelorder3.Visible = True
                ElseIf order2.Visible = True Then
                    Dim itemName2 As String = ordername2.Text
                    Dim stockQuery As String = "SELECT Stock FROM chips WHERE ItemName = @Name"
                    Dim stockValue As Integer

                    Using command As New MySqlCommand(stockQuery, Database.conn)
                        command.Parameters.AddWithValue("@Name", itemName2)
                        Dim result = command.ExecuteScalar()
                        If result IsNot Nothing Then
                            stockValue = Convert.ToInt32(result)
                            Dim quan As Integer = Convert.ToInt32(quantxt.Text)
                            If stockValue < quan Then
                                MessageBox.Show("Invalid Order")
                                Dim deleteQuery As String = "DELETE FROM orderTable WHERE ItemName = @Name"
                                Try
                                    Dim itemName As String = ordername2.Text
                                    Using cmd As New MySqlCommand(deleteQuery, Database.conn)
                                        cmd.Parameters.AddWithValue("@Name", itemName)
                                        Dim rowsAffected As Integer = cmd.ExecuteNonQuery()
                                        If rowsAffected > 0 Then
                                            ordername2.Text = ""
                                            orderprice2.Text = ""
                                            orderstock2.Text = ""
                                            orderimg2.Image = Nothing
                                            order2.Visible = False
                                        End If
                                    End Using
                                Catch ex As Exception
                                    Console.WriteLine(ex.Message)
                                End Try
                            Else
                                If quantitytxt2.Text = "0" Then
                                    quantitytxt2.Text = quantxt.Text
                                End If
                                Dim UpdateStock As Integer = stockValue - quan
                                orderstock2.Text = UpdateStock.ToString()
                                Dim updateQuery As String = "UPDATE chips SET Stock = @UpdateStock WHERE ItemName = @Name"
                                Using updateCommand As New MySqlCommand(updateQuery, Database.conn)
                                    updateCommand.Parameters.AddWithValue("@UpdateStock", UpdateStock)
                                    updateCommand.Parameters.AddWithValue("@Name", itemName2)
                                    updateCommand.ExecuteNonQuery()
                                End Using
                            End If
                        End If
                    End Using
                    calcu.Visible = False
                    quantxt.Text = ""
                    cancelorder2.Visible = True
                ElseIf order1.Visible = True Then
                    Dim itemName1 As String = ordername1.Text
                    Dim stockQuery As String = "SELECT Stock FROM chips WHERE ItemName = @Name"
                    Dim stockValue As Integer

                    Using command As New MySqlCommand(stockQuery, Database.conn)
                        command.Parameters.AddWithValue("@Name", itemName1)
                        Dim result = command.ExecuteScalar()
                        If result IsNot Nothing Then
                            stockValue = Convert.ToInt32(result)
                            Dim quan As Integer = Convert.ToInt32(quantxt.Text)
                            If stockValue < quan Then
                                MessageBox.Show("Invalid Order")
                                Dim deleteQuery As String = "DELETE FROM orderTable WHERE ItemName = @Name"
                                Try
                                    Dim itemName As String = ordername1.Text
                                    Using cmd As New MySqlCommand(deleteQuery, Database.conn)
                                        cmd.Parameters.AddWithValue("@Name", itemName)
                                        Dim rowsAffected As Integer = cmd.ExecuteNonQuery()
                                        If rowsAffected > 0 Then
                                            ordername1.Text = ""
                                            orderprice1.Text = ""
                                            orderstock1.Text = ""
                                            orderimg1.Image = Nothing
                                            order1.Visible = False
                                        End If
                                    End Using
                                Catch ex As Exception
                                    Console.WriteLine(ex.Message)
                                End Try
                            Else
                                If quantitytxt1.Text = "0" Then
                                    quantitytxt1.Text = quantxt.Text
                                End If
                                Dim UpdateStock As Integer = stockValue - quan
                                orderstock1.Text = UpdateStock.ToString()
                                Dim updateQuery As String = "UPDATE chips SET Stock = @UpdateStock WHERE ItemName = @Name"
                                Using updateCommand As New MySqlCommand(updateQuery, Database.conn)
                                    updateCommand.Parameters.AddWithValue("@UpdateStock", UpdateStock)
                                    updateCommand.Parameters.AddWithValue("@Name", itemName1)
                                    updateCommand.ExecuteNonQuery()
                                End Using
                            End If
                        End If
                    End Using
                    calcu.Visible = False
                    quantxt.Text = ""
                    cancelorder1.Visible = True
                End If
            ElseIf CategoryTxt.Text = "Pastries" Then
                If order3.Visible = True Then
                    Dim itemName3 As String = ordername3.Text
                    Dim stockQuery As String = "SELECT Stock FROM pastries WHERE ItemName = @Name"
                    Dim stockValue As Integer

                    Using command As New MySqlCommand(stockQuery, Database.conn)
                        command.Parameters.AddWithValue("@Name", itemName3)
                        Dim result = command.ExecuteScalar()
                        If result IsNot Nothing Then
                            stockValue = Convert.ToInt32(result)

                            Dim quan As Integer = Convert.ToInt32(quantxt.Text)
                            If stockValue < quan Then
                                MessageBox.Show("Invalid Order")
                                Dim deleteQuery As String = "DELETE FROM orderTable WHERE ItemName = @Name"
                                Try
                                    Dim itemName As String = ordername3.Text
                                    Using cmd As New MySqlCommand(deleteQuery, Database.conn)
                                        cmd.Parameters.AddWithValue("@Name", itemName)
                                        Dim rowsAffected As Integer = cmd.ExecuteNonQuery()
                                        If rowsAffected > 0 Then
                                            ordername3.Text = ""
                                            orderprice3.Text = ""
                                            orderstock3.Text = ""
                                            orderimg3.Image = Nothing
                                            order3.Visible = False
                                        End If
                                    End Using
                                Catch ex As Exception
                                    Console.WriteLine(ex.Message)
                                End Try
                            Else
                                If quantitytxt3.Text = "0" Then
                                    quantitytxt3.Text = quantxt.Text
                                End If
                                Dim UpdateStock As Integer = stockValue - quan
                                orderstock3.Text = UpdateStock.ToString()
                                Dim updateQuery As String = "UPDATE pastries SET Stock = @UpdateStock WHERE ItemName = @Name"
                                Using updateCommand As New MySqlCommand(updateQuery, Database.conn)
                                    updateCommand.Parameters.AddWithValue("@UpdateStock", UpdateStock)
                                    updateCommand.Parameters.AddWithValue("@Name", itemName3)
                                    updateCommand.ExecuteNonQuery()
                                End Using
                            End If
                        End If
                    End Using
                    calcu.Visible = False
                    quantxt.Text = ""
                    cancelorder3.Visible = True
                ElseIf order2.Visible = True Then
                    Dim itemName2 As String = ordername2.Text
                    Dim stockQuery As String = "SELECT Stock FROM pastries WHERE ItemName = @Name"
                    Dim stockValue As Integer

                    Using command As New MySqlCommand(stockQuery, Database.conn)
                        command.Parameters.AddWithValue("@Name", itemName2)
                        Dim result = command.ExecuteScalar()
                        If result IsNot Nothing Then
                            stockValue = Convert.ToInt32(result)
                            Dim quan As Integer = Convert.ToInt32(quantxt.Text)
                            If stockValue < quan Then
                                MessageBox.Show("Invalid Order")
                                Dim deleteQuery As String = "DELETE FROM orderTable WHERE ItemName = @Name"
                                Try
                                    Dim itemName As String = ordername2.Text
                                    Using cmd As New MySqlCommand(deleteQuery, Database.conn)
                                        cmd.Parameters.AddWithValue("@Name", itemName)
                                        Dim rowsAffected As Integer = cmd.ExecuteNonQuery()
                                        If rowsAffected > 0 Then
                                            ordername2.Text = ""
                                            orderprice2.Text = ""
                                            orderstock2.Text = ""
                                            orderimg2.Image = Nothing
                                            order2.Visible = False
                                        End If
                                    End Using
                                Catch ex As Exception
                                    Console.WriteLine(ex.Message)
                                End Try
                            Else
                                If quantitytxt2.Text = "0" Then
                                    quantitytxt2.Text = quantxt.Text
                                End If
                                Dim UpdateStock As Integer = stockValue - quan
                                orderstock2.Text = UpdateStock.ToString()
                                Dim updateQuery As String = "UPDATE pastries SET Stock = @UpdateStock WHERE ItemName = @Name"
                                Using updateCommand As New MySqlCommand(updateQuery, Database.conn)
                                    updateCommand.Parameters.AddWithValue("@UpdateStock", UpdateStock)
                                    updateCommand.Parameters.AddWithValue("@Name", itemName2)
                                    updateCommand.ExecuteNonQuery()
                                End Using
                            End If
                        End If
                    End Using
                    calcu.Visible = False
                    quantxt.Text = ""
                    cancelorder2.Visible = True
                ElseIf order1.Visible = True Then
                    Dim itemName1 As String = ordername1.Text
                    Dim stockQuery As String = "SELECT Stock FROM pastries WHERE ItemName = @Name"
                    Dim stockValue As Integer

                    Using command As New MySqlCommand(stockQuery, Database.conn)
                        command.Parameters.AddWithValue("@Name", itemName1)
                        Dim result = command.ExecuteScalar()
                        If result IsNot Nothing Then
                            stockValue = Convert.ToInt32(result)
                            Dim quan As Integer = Convert.ToInt32(quantxt.Text)
                            If stockValue < quan Then
                                MessageBox.Show("Invalid Order")
                                Dim deleteQuery As String = "DELETE FROM orderTable WHERE ItemName = @Name"
                                Try
                                    Dim itemName As String = ordername1.Text
                                    Using cmd As New MySqlCommand(deleteQuery, Database.conn)
                                        cmd.Parameters.AddWithValue("@Name", itemName)
                                        Dim rowsAffected As Integer = cmd.ExecuteNonQuery()
                                        If rowsAffected > 0 Then
                                            ordername1.Text = ""
                                            orderprice1.Text = ""
                                            orderstock1.Text = ""
                                            orderimg1.Image = Nothing
                                            order1.Visible = False
                                        End If
                                    End Using
                                Catch ex As Exception
                                    Console.WriteLine(ex.Message)
                                End Try
                            Else
                                If quantitytxt1.Text = "0" Then
                                    quantitytxt1.Text = quantxt.Text
                                End If
                                Dim UpdateStock As Integer = stockValue - quan
                                orderstock1.Text = UpdateStock.ToString()
                                Dim updateQuery As String = "UPDATE pastries SET Stock = @UpdateStock WHERE ItemName = @Name"
                                Using updateCommand As New MySqlCommand(updateQuery, Database.conn)
                                    updateCommand.Parameters.AddWithValue("@UpdateStock", UpdateStock)
                                    updateCommand.Parameters.AddWithValue("@Name", itemName1)
                                    updateCommand.ExecuteNonQuery()
                                End Using
                            End If
                        End If
                    End Using
                    calcu.Visible = False
                    quantxt.Text = ""
                    cancelorder1.Visible = True
                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub LoadChips(chipName As String)
        Try
            Database.connection()
            Dim drinksquery As String = "SELECT ItemName, Price, Stock, Category, Image FROM chips WHERE ItemName = @Name"
            Using command As New MySqlCommand(drinksquery, Database.conn)
                command.Parameters.AddWithValue("@Name", chipName)
                Using reader As MySqlDataReader = command.ExecuteReader()
                    If reader.Read() Then
                        Dim itemName As String = reader("ItemName").ToString()
                        Dim price As Double = Convert.ToDouble(reader("Price"))
                        Dim stock As Integer = Convert.ToInt32(reader("Stock"))
                        Dim category As String = reader("Category").ToString()
                        Dim imageData As Byte() = CType(reader("Image"), Byte())
                        CategoryTxt.Text = category
                        ProductName.Text = itemName.ToUpper

                        If ordername1.Text = itemName OrElse ordername2.Text = itemName OrElse ordername3.Text = itemName Then
                            MessageBox.Show("This item is already added to the order.")
                            Return
                        End If

                        If orderimg1.Image Is Nothing Then
                            ordername1.Text = itemName
                            orderprice1.Text = price.ToString("C")
                            itemStock.Text = stock.ToString()
                            quantitytxt1.Visible = True
                            calcu.Visible = True
                            order1.Visible = True

                            Using ms As New System.IO.MemoryStream(imageData)
                                orderimg1.Image = Image.FromStream(ms)
                                Dim imageBytes As Byte() = ms.ToArray()
                                Database.connection()
                                Dim query As String = "INSERT INTO orderTable (ItemName, Price, Image) VALUES (@itemName, @price, @image)"
                                Using cmd As New MySqlCommand(query, Database.conn)
                                    cmd.Parameters.AddWithValue("@itemName", itemName)
                                    cmd.Parameters.AddWithValue("@price", price)
                                    cmd.Parameters.AddWithValue("@image", imageBytes)
                                    cmd.ExecuteNonQuery()
                                End Using
                            End Using
                        ElseIf orderimg2.Image Is Nothing Then
                            ordername2.Text = itemName
                            orderprice2.Text = price.ToString("C")
                            itemStock.Text = stock.ToString()
                            quantitytxt2.Visible = True
                            calcu.Visible = True
                            order2.Visible = True
                            Using ms As New System.IO.MemoryStream(imageData)
                                orderimg2.Image = Image.FromStream(ms)
                                Dim imageBytes As Byte() = ms.ToArray()
                                Database.connection()
                                Dim query As String = "INSERT INTO orderTable (ItemName, Price, Image) VALUES (@itemName, @price, @image)"
                                Using cmd As New MySqlCommand(query, Database.conn)
                                    cmd.Parameters.AddWithValue("@itemName", itemName)
                                    cmd.Parameters.AddWithValue("@price", price)
                                    cmd.Parameters.AddWithValue("@image", imageBytes)
                                    cmd.ExecuteNonQuery()
                                End Using
                            End Using
                        ElseIf orderimg3.Image Is Nothing Then
                            ordername3.Text = itemName
                            orderprice3.Text = price.ToString("C")
                            itemStock.Text = stock.ToString()
                            quantitytxt3.Visible = True
                            calcu.Visible = True
                            order3.Visible = True
                            Using ms As New System.IO.MemoryStream(imageData)
                                orderimg3.Image = Image.FromStream(ms)
                                Dim imageBytes As Byte() = ms.ToArray()
                                Database.connection()
                                Dim query As String = "INSERT INTO orderTable (ItemName, Price, Image) VALUES (@itemName, @price, @image)"
                                Using cmd As New MySqlCommand(query, Database.conn)
                                    cmd.Parameters.AddWithValue("@itemName", itemName)
                                    cmd.Parameters.AddWithValue("@price", price)
                                    cmd.Parameters.AddWithValue("@image", imageBytes)
                                    cmd.ExecuteNonQuery()
                                End Using
                            End Using
                        Else
                            MessageBox.Show("Order Panel is full")
                        End If
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub
    Private Sub LoadDrink(drinkName As String)
        Try
            Database.connection()
            Dim drinksquery As String = "SELECT ItemName, Price, Stock, Category, Image FROM drinks WHERE ItemName = @Name"
            Using command As New MySqlCommand(drinksquery, Database.conn)
                command.Parameters.AddWithValue("@Name", drinkName)
                Using reader As MySqlDataReader = command.ExecuteReader()
                    If reader.Read() Then
                        Dim itemName As String = reader("ItemName").ToString()
                        Dim price As Double = Convert.ToDouble(reader("Price"))
                        Dim stock As Integer = Convert.ToInt32(reader("Stock"))
                        Dim category As String = reader("Category").ToString()
                        Dim imageData As Byte() = CType(reader("Image"), Byte())
                        CategoryTxt.Text = category
                        ProductName.Text = itemName.ToUpper

                        If ordername1.Text = itemName OrElse ordername2.Text = itemName OrElse ordername3.Text = itemName Then
                            MessageBox.Show("This drink is already added to the order.")
                            Return
                        End If

                        If orderimg1.Image Is Nothing Then
                            ordername1.Text = itemName
                            orderprice1.Text = price.ToString("C")
                            itemStock.Text = stock.ToString()
                            quantitytxt1.Visible = True
                            calcu.Visible = True
                            order1.Visible = True
                            Using ms As New System.IO.MemoryStream(imageData)
                                orderimg1.Image = Image.FromStream(ms)
                                Dim imageBytes As Byte() = ms.ToArray()
                                Database.connection()
                                Dim query As String = "INSERT INTO orderTable (ItemName, Price, Image) VALUES (@itemName, @price, @image)"
                                Using cmd As New MySqlCommand(query, Database.conn)
                                    cmd.Parameters.AddWithValue("@itemName", itemName)
                                    cmd.Parameters.AddWithValue("@price", price)
                                    cmd.Parameters.AddWithValue("@image", imageBytes)
                                    cmd.ExecuteNonQuery()
                                End Using
                            End Using
                        ElseIf orderimg2.Image Is Nothing Then
                            ordername2.Text = itemName
                            orderprice2.Text = price.ToString("C")
                            itemStock.Text = stock.ToString()
                            quantitytxt2.Visible = True
                            calcu.Visible = True
                            order2.Visible = True
                            Using ms As New System.IO.MemoryStream(imageData)
                                orderimg2.Image = Image.FromStream(ms)
                                Dim imageBytes As Byte() = ms.ToArray()
                                Database.connection()
                                Dim query As String = "INSERT INTO orderTable (ItemName, Price, Image) VALUES (@itemName, @price, @image)"
                                Using cmd As New MySqlCommand(query, Database.conn)
                                    cmd.Parameters.AddWithValue("@itemName", itemName)
                                    cmd.Parameters.AddWithValue("@price", price)
                                    cmd.Parameters.AddWithValue("@image", imageBytes)
                                    cmd.ExecuteNonQuery()
                                End Using
                            End Using
                        ElseIf orderimg3.Image Is Nothing Then
                            ordername3.Text = itemName
                            orderprice3.Text = price.ToString("C")
                            itemStock.Text = stock.ToString()
                            quantitytxt3.Visible = True
                            calcu.Visible = True
                            order3.Visible = True
                            Using ms As New System.IO.MemoryStream(imageData)
                                orderimg3.Image = Image.FromStream(ms)
                                Dim imageBytes As Byte() = ms.ToArray()
                                Database.connection()
                                Dim query As String = "INSERT INTO orderTable (ItemName, Price, Image) VALUES (@itemName, @price, @image)"
                                Using cmd As New MySqlCommand(query, Database.conn)
                                    cmd.Parameters.AddWithValue("@itemName", itemName)
                                    cmd.Parameters.AddWithValue("@price", price)
                                    cmd.Parameters.AddWithValue("@image", imageBytes)
                                    cmd.ExecuteNonQuery()
                                End Using
                            End Using
                        Else
                            MessageBox.Show("Order Panel is full")
                        End If
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub
    Private Sub LoadPastries(pastriesName As String)
        Try
            Database.connection()
            Dim drinksquery As String = "SELECT ItemName, Price, Stock, Category, Image FROM pastries WHERE ItemName = @Name"
            Using command As New MySqlCommand(drinksquery, Database.conn)
                command.Parameters.AddWithValue("@Name", pastriesName)
                Using reader As MySqlDataReader = command.ExecuteReader()
                    If reader.Read() Then
                        Dim itemName As String = reader("ItemName").ToString()
                        Dim price As Double = Convert.ToDouble(reader("Price"))
                        Dim stock As Integer = Convert.ToInt32(reader("Stock"))
                        Dim category As String = reader("Category").ToString()
                        Dim imageData As Byte() = CType(reader("Image"), Byte())
                        ProductName.Text = itemName.ToUpper
                        CategoryTxt.Text = category

                        If ordername1.Text = itemName OrElse ordername2.Text = itemName OrElse ordername3.Text = itemName Then
                            MessageBox.Show("This drink is already added to the order.")
                            Return
                        End If

                        If orderimg1.Image Is Nothing Then
                            ordername1.Text = itemName
                            orderprice1.Text = price.ToString("C")
                            itemStock.Text = stock.ToString()
                            quantitytxt1.Visible = True
                            calcu.Visible = True
                            order1.Visible = True

                            Using ms As New System.IO.MemoryStream(imageData)
                                orderimg1.Image = Image.FromStream(ms)
                                Dim imageBytes As Byte() = ms.ToArray()
                                Database.connection()
                                Dim query As String = "INSERT INTO orderTable (ItemName, Price, Image) VALUES (@itemName, @price, @image)"
                                Using cmd As New MySqlCommand(query, Database.conn)
                                    cmd.Parameters.AddWithValue("@itemName", itemName)
                                    cmd.Parameters.AddWithValue("@price", price)
                                    cmd.Parameters.AddWithValue("@image", imageBytes)
                                    cmd.ExecuteNonQuery()
                                End Using
                            End Using
                        ElseIf orderimg2.Image Is Nothing Then
                            ordername2.Text = itemName
                            orderprice2.Text = price.ToString("C")
                            itemStock.Text = stock.ToString()
                            quantitytxt2.Visible = True
                            calcu.Visible = True
                            order2.Visible = True
                            Using ms As New System.IO.MemoryStream(imageData)
                                orderimg2.Image = Image.FromStream(ms)
                                Dim imageBytes As Byte() = ms.ToArray()
                                Database.connection()
                                Dim query As String = "INSERT INTO orderTable (ItemName, Price, Image) VALUES (@itemName, @price, @image)"
                                Using cmd As New MySqlCommand(query, Database.conn)
                                    cmd.Parameters.AddWithValue("@itemName", itemName)
                                    cmd.Parameters.AddWithValue("@price", price)
                                    cmd.Parameters.AddWithValue("@image", imageBytes)
                                    cmd.ExecuteNonQuery()
                                End Using
                            End Using
                        ElseIf orderimg3.Image Is Nothing Then
                            ordername3.Text = itemName
                            orderprice3.Text = price.ToString("C")
                            itemStock.Text = stock.ToString()
                            quantitytxt3.Visible = True
                            calcu.Visible = True
                            order3.Visible = True
                            Using ms As New System.IO.MemoryStream(imageData)
                                orderimg3.Image = Image.FromStream(ms)
                                Dim imageBytes As Byte() = ms.ToArray()
                                Database.connection()
                                Dim query As String = "INSERT INTO orderTable (ItemName, Price, Image) VALUES (@itemName, @price, @image)"
                                Using cmd As New MySqlCommand(query, Database.conn)
                                    cmd.Parameters.AddWithValue("@itemName", itemName)
                                    cmd.Parameters.AddWithValue("@price", price)
                                    cmd.Parameters.AddWithValue("@image", imageBytes)
                                    cmd.ExecuteNonQuery()
                                End Using
                            End Using
                        Else
                            MessageBox.Show("Order Panel is full")
                        End If
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub
    Private Sub LoadId()
        Try
            Database.connection()
            Dim username As String = LoggedInUsername
            Dim query As String = "SELECT Id FROM account WHERE Username = @Username"
            Using cmd As New MySqlCommand(query, Database.conn)
                cmd.Parameters.AddWithValue("@Username", username)
                Dim id As Object = cmd.ExecuteScalar()
                If id IsNot Nothing Then
                    idtxt.Text = id.ToString()
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try

    End Sub

    Private Sub clearbtn_Click(sender As Object, e As EventArgs) Handles clearbtn.Click
        quantxt.Text = ""
    End Sub

    Private Sub cancelbtn_Click(sender As Object, e As EventArgs) Handles cancelbtn.Click
        calcu.Visible = False
        If order3.Visible = True Then
            If CategoryTxt.Text = "Pastries" Then
                Dim deleteQuery As String = "DELETE FROM orderTable WHERE ItemName = @Name"
                Try
                    Dim itemName As String = ordername3.Text
                    Using command As New MySqlCommand(deleteQuery, Database.conn)
                        command.Parameters.AddWithValue("@Name", itemName)
                        Dim rowsAffected As Integer = command.ExecuteNonQuery()
                        If rowsAffected > 0 Then
                            MessageBox.Show("Order Cancel")
                            ordername3.Text = ""
                            orderprice3.Text = ""
                            orderstock3.Text = ""
                            orderimg3.Image = Nothing
                            order3.Visible = False
                        End If
                    End Using
                Catch ex As Exception
                    MessageBox.Show(ex.Message)
                End Try
            ElseIf CategoryTxt.Text = "Chips" Then
                Dim deleteQuery As String = "DELETE FROM orderTable WHERE ItemName = @Name"
                Try
                    Dim itemName As String = ordername3.Text
                    Using command As New MySqlCommand(deleteQuery, Database.conn)
                        command.Parameters.AddWithValue("@Name", itemName)
                        Dim rowsAffected As Integer = command.ExecuteNonQuery()
                        If rowsAffected > 0 Then
                            MessageBox.Show("Order Cancel")
                            ordername3.Text = ""
                            orderprice3.Text = ""
                            orderstock3.Text = ""
                            orderimg3.Image = Nothing
                            order3.Visible = False
                        End If
                    End Using
                Catch ex As Exception
                    MessageBox.Show(ex.Message)
                End Try
            ElseIf CategoryTxt.Text = "Drinks" Then
                Dim deleteQuery As String = "DELETE FROM orderTable WHERE ItemName = @Name"
                Try
                    Dim itemName As String = ordername3.Text
                    Using command As New MySqlCommand(deleteQuery, Database.conn)
                        command.Parameters.AddWithValue("@Name", itemName)
                        Dim rowsAffected As Integer = command.ExecuteNonQuery()
                        If rowsAffected > 0 Then
                            MessageBox.Show("Order Cancel")
                            ordername3.Text = ""
                            orderprice3.Text = ""
                            orderstock3.Text = ""
                            orderimg3.Image = Nothing
                            order3.Visible = False
                        End If
                    End Using
                Catch ex As Exception
                    MessageBox.Show(ex.Message)
                End Try
            End If

        ElseIf order2.Visible = True Then
            If CategoryTxt.Text = "Pastries" Then
                Dim deleteQuery As String = "DELETE FROM orderTable WHERE ItemName = @Name"
                Try
                    Dim itemName As String = ordername2.Text
                    Using command As New MySqlCommand(deleteQuery, Database.conn)
                        command.Parameters.AddWithValue("@Name", itemName)
                        Dim rowsAffected As Integer = command.ExecuteNonQuery()
                        If rowsAffected > 0 Then
                            MessageBox.Show("Order Cancel")
                            ordername2.Text = ""
                            orderprice2.Text = ""
                            orderstock2.Text = ""
                            orderimg2.Image = Nothing
                            order2.Visible = False
                        End If
                    End Using
                Catch ex As Exception
                    MessageBox.Show(ex.Message)
                End Try
            ElseIf CategoryTxt.Text = "Chips" Then
                Dim deleteQuery As String = "DELETE FROM orderTable WHERE ItemName = @Name"
                Try
                    Dim itemName As String = ordername2.Text
                    Using command As New MySqlCommand(deleteQuery, Database.conn)
                        command.Parameters.AddWithValue("@Name", itemName)
                        Dim rowsAffected As Integer = command.ExecuteNonQuery()
                        If rowsAffected > 0 Then
                            MessageBox.Show("Order Cancel")
                            ordername2.Text = ""
                            orderprice2.Text = ""
                            orderstock2.Text = ""
                            orderimg2.Image = Nothing
                            order2.Visible = False
                        End If
                    End Using
                Catch ex As Exception
                    MessageBox.Show(ex.Message)
                End Try
            ElseIf CategoryTxt.Text = "Drinks" Then
                Dim deleteQuery As String = "DELETE FROM orderTable WHERE ItemName = @Name"
                Try
                    Dim itemName As String = ordername2.Text
                    Using command As New MySqlCommand(deleteQuery, Database.conn)
                        command.Parameters.AddWithValue("@Name", itemName)
                        Dim rowsAffected As Integer = command.ExecuteNonQuery()
                        If rowsAffected > 0 Then
                            MessageBox.Show("Order Cancel")
                            ordername2.Text = ""
                            orderprice2.Text = ""
                            orderstock2.Text = ""
                            orderimg2.Image = Nothing
                            order2.Visible = False
                        End If
                    End Using
                Catch ex As Exception
                    MessageBox.Show(ex.Message)
                End Try
            End If

        ElseIf order1.Visible = True Then
            If CategoryTxt.Text = "Pastries" Then
                Dim deleteQuery As String = "DELETE FROM orderTable WHERE ItemName = @Name"
                Try
                    Dim itemName As String = ordername1.Text
                    Using command As New MySqlCommand(deleteQuery, Database.conn)
                        command.Parameters.AddWithValue("@Name", itemName)
                        Dim rowsAffected As Integer = command.ExecuteNonQuery()
                        If rowsAffected > 0 Then
                            MessageBox.Show("Order Cancel")
                            ordername1.Text = ""
                            orderprice1.Text = ""
                            orderstock1.Text = ""
                            orderimg1.Image = Nothing
                            order1.Visible = False
                        End If
                    End Using
                Catch ex As Exception
                    MessageBox.Show(ex.Message)
                End Try
            ElseIf CategoryTxt.Text = "Chips" Then
                Dim deleteQuery As String = "DELETE FROM orderTable WHERE ItemName = @Name"
                Try
                    Dim itemName As String = ordername1.Text
                    Using command As New MySqlCommand(deleteQuery, Database.conn)
                        command.Parameters.AddWithValue("@Name", itemName)
                        Dim rowsAffected As Integer = command.ExecuteNonQuery()
                        If rowsAffected > 0 Then
                            MessageBox.Show("Order Cancel")
                            ordername1.Text = ""
                            orderprice1.Text = ""
                            orderstock1.Text = ""
                            orderimg1.Image = Nothing
                            order1.Visible = False
                        End If
                    End Using
                Catch ex As Exception
                    MessageBox.Show(ex.Message)
                End Try
            ElseIf CategoryTxt.Text = "Drinks" Then
                Dim deleteQuery As String = "DELETE FROM orderTable WHERE ItemName = @Name"
                Try
                    Dim itemName As String = ordername1.Text
                    Using command As New MySqlCommand(deleteQuery, Database.conn)
                        command.Parameters.AddWithValue("@Name", itemName)
                        Dim rowsAffected As Integer = command.ExecuteNonQuery()
                        If rowsAffected > 0 Then
                            MessageBox.Show("Order Cancel")
                            ordername1.Text = ""
                            orderprice1.Text = ""
                            orderstock1.Text = ""
                            orderimg1.Image = Nothing
                            order1.Visible = False
                        End If
                    End Using
                Catch ex As Exception
                    MessageBox.Show(ex.Message)
                End Try
            End If

        End If

    End Sub
    Private Sub d1_Click(sender As Object, e As EventArgs) Handles d1.Click
        LoadDrink(Drinksname1.Text)
    End Sub

    Private Sub d2_Click(sender As Object, e As EventArgs) Handles d2.Click
        LoadDrink(Drinksname2.Text)
    End Sub

    Private Sub d3_Click(sender As Object, e As EventArgs) Handles d3.Click
        LoadDrink(Drinksname3.Text)
    End Sub

    Private Sub d4_Click(sender As Object, e As EventArgs) Handles d4.Click
        LoadDrink(Drinksname4.Text)
    End Sub

    Private Sub d5_Click(sender As Object, e As EventArgs) Handles d5.Click
        LoadDrink(Drinksname5.Text)
    End Sub

    Private Sub d6_Click(sender As Object, e As EventArgs) Handles d6.Click
        LoadDrink(Drinksname6.Text)
    End Sub

    Private Sub d7_Click(sender As Object, e As EventArgs) Handles d7.Click
        LoadDrink(Drinksname7.Text)
    End Sub

    Private Sub d8_Click(sender As Object, e As EventArgs) Handles d8.Click
        LoadDrink(Drinksname8.Text)
    End Sub

    Private Sub d9_Click(sender As Object, e As EventArgs) Handles d9.Click
        LoadDrink(Drinksname9.Text)
    End Sub

    Private Sub d10_Click(sender As Object, e As EventArgs) Handles d10.Click
        LoadDrink(Drinksname10.Text)
    End Sub

    Private Sub d11_Click(sender As Object, e As EventArgs) Handles d11.Click
        LoadDrink(Drinksname11.Text)
    End Sub

    Private Sub d12_Click(sender As Object, e As EventArgs) Handles d12.Click
        LoadDrink(Drinksname12.Text)
    End Sub

    Private Sub d13_Click(sender As Object, e As EventArgs) Handles d13.Click
        LoadDrink(Drinksname13.Text)
    End Sub

    Private Sub d14_Click(sender As Object, e As EventArgs) Handles d14.Click
        LoadDrink(Drinksname14.Text)
    End Sub

    Private Sub d15_Click(sender As Object, e As EventArgs) Handles d15.Click
        LoadDrink(Drinksname15.Text)
    End Sub

    Private Sub d16_Click(sender As Object, e As EventArgs) Handles d16.Click
        LoadDrink(Drinksname16.Text)
    End Sub

    Private Sub d17_Click(sender As Object, e As EventArgs) Handles d17.Click
        LoadDrink(Drinksname17.Text)
    End Sub

    Private Sub d18_Click(sender As Object, e As EventArgs) Handles d18.Click
        LoadDrink(Drinksname18.Text)
    End Sub

    Private Sub c1_Click(sender As Object, e As EventArgs) Handles c1.Click
        LoadChips(chipsname1.Text)
    End Sub

    Private Sub c2_Click(sender As Object, e As EventArgs) Handles c2.Click
        LoadChips(chipsname2.Text)
    End Sub

    Private Sub c3_Click(sender As Object, e As EventArgs) Handles c3.Click
        LoadChips(chipsname3.Text)
    End Sub

    Private Sub c4_Click(sender As Object, e As EventArgs) Handles c4.Click
        LoadChips(chipsname4.Text)
    End Sub

    Private Sub c5_Click(sender As Object, e As EventArgs) Handles c5.Click
        LoadChips(chipsname5.Text)
    End Sub

    Private Sub c6_Click(sender As Object, e As EventArgs) Handles c6.Click
        LoadChips(chipsname6.Text)
    End Sub

    Private Sub c7_Click(sender As Object, e As EventArgs) Handles c7.Click
        LoadChips(chipsname7.Text)
    End Sub

    Private Sub c8_Click(sender As Object, e As EventArgs) Handles c8.Click
        LoadChips(chipsname8.Text)
    End Sub

    Private Sub c9_Click(sender As Object, e As EventArgs) Handles c9.Click
        LoadChips(chipsname9.Text)
    End Sub

    Private Sub c10_Click(sender As Object, e As EventArgs) Handles c10.Click
        LoadChips(chipsname10.Text)
    End Sub

    Private Sub c11_Click(sender As Object, e As EventArgs) Handles c11.Click
        LoadChips(chipsname11.Text)
    End Sub

    Private Sub c12_Click(sender As Object, e As EventArgs) Handles c12.Click
        LoadChips(chipsname13.Text)
    End Sub

    Private Sub c13_Click(sender As Object, e As EventArgs) Handles c13.Click
        LoadChips(chipsname13.Text)
    End Sub

    Private Sub c14_Click(sender As Object, e As EventArgs) Handles c14.Click
        LoadChips(chipsname14.Text)
    End Sub

    Private Sub c15_Click(sender As Object, e As EventArgs) Handles c15.Click
        LoadChips(chipsname15.Text)
    End Sub

    Private Sub c16_Click(sender As Object, e As EventArgs) Handles c16.Click
        LoadChips(chipsname16.Text)
    End Sub

    Private Sub c17_Click(sender As Object, e As EventArgs) Handles c17.Click
        LoadChips(chipsname17.Text)
    End Sub

    Private Sub c18_Click(sender As Object, e As EventArgs) Handles c18.Click
        LoadChips(chipsname18.Text)
    End Sub

    Private Sub cancelorder1_Click(sender As Object, e As EventArgs) Handles cancelorder1.Click
        Try
            If CategoryTxt.Text = "Pastries" Then
                If pastriespage.Visible <> True OrElse pastriespage.Visible <> False Then
                    Dim itemName As String = ordername1.Text
                    Dim storedItemName As String = itemName
                    Dim quantityToRestore As Integer = Convert.ToInt32(orderstock1.Text)

                    Dim deleteQuery As String = "DELETE FROM orderTable WHERE ItemName = @Name"
                    Using deleteCommand As New MySqlCommand(deleteQuery, Database.conn)
                        deleteCommand.Parameters.AddWithValue("@Name", itemName)
                        Dim rowsAffected As Integer = deleteCommand.ExecuteNonQuery()
                        If rowsAffected > 0 Then
                            ordername1.Text = ""
                            orderprice1.Text = ""
                            orderstock1.Text = ""
                            orderimg1.Image = Nothing
                            order1.Visible = False
                        End If
                    End Using

                    Dim quan As Integer = Convert.ToInt32(quantitytxt1.Text)
                    Dim UpdateStock As Integer = quan + quantityToRestore
                    Dim updateQuery As String = "UPDATE pastries SET Stock = @UpdateStock WHERE ItemName = @Name"
                    Using updateCommand As New MySqlCommand(updateQuery, Database.conn)
                        updateCommand.Parameters.AddWithValue("@UpdateStock", UpdateStock)
                        updateCommand.Parameters.AddWithValue("@Name", storedItemName)
                        updateCommand.ExecuteNonQuery()
                        quantitytxt1.Text = "0"
                        cancelorder1.Visible = False
                    End Using
                End If
            ElseIf CategoryTxt.Text = "Chips" Then
                If chipspage.Visible <> True OrElse chipspage.Visible <> False Then
                    Dim itemName As String = ordername1.Text
                    Dim storedItemName As String = itemName
                    Dim quantityToRestore As Integer = Convert.ToInt32(orderstock1.Text)

                    Dim deleteQuery As String = "DELETE FROM orderTable WHERE ItemName = @Name"
                    Using deleteCommand As New MySqlCommand(deleteQuery, Database.conn)
                        deleteCommand.Parameters.AddWithValue("@Name", itemName)
                        Dim rowsAffected As Integer = deleteCommand.ExecuteNonQuery()
                        If rowsAffected > 0 Then
                            ordername1.Text = ""
                            orderprice1.Text = ""
                            orderstock1.Text = ""
                            orderimg1.Image = Nothing
                            order1.Visible = False
                        End If
                    End Using

                    Dim quan As Integer = Convert.ToInt32(quantitytxt1.Text)
                    Dim UpdateStock As Integer = quan + quantityToRestore
                    Dim updateQuery As String = "UPDATE chips SET Stock = @UpdateStock WHERE ItemName = @Name"
                    Using updateCommand As New MySqlCommand(updateQuery, Database.conn)
                        updateCommand.Parameters.AddWithValue("@UpdateStock", UpdateStock)
                        updateCommand.Parameters.AddWithValue("@Name", storedItemName)
                        updateCommand.ExecuteNonQuery()
                        quantitytxt1.Text = "0"
                        cancelorder1.Visible = False
                    End Using
                End If
            ElseIf CategoryTxt.Text = "Drinks" Then
                If Drinkspage.Visible <> True OrElse Drinkspage.Visible <> False Then
                    Dim itemName As String = ordername1.Text
                    Dim storedItemName As String = itemName
                    Dim quantityToRestore As Integer = Convert.ToInt32(orderstock1.Text)

                    Dim deleteQuery As String = "DELETE FROM orderTable WHERE ItemName = @Name"
                    Using deleteCommand As New MySqlCommand(deleteQuery, Database.conn)
                        deleteCommand.Parameters.AddWithValue("@Name", itemName)
                        Dim rowsAffected As Integer = deleteCommand.ExecuteNonQuery()
                        If rowsAffected > 0 Then
                            ordername1.Text = ""
                            orderprice1.Text = ""
                            orderstock1.Text = ""
                            orderimg1.Image = Nothing
                            order1.Visible = False
                        End If
                    End Using
                    Dim quan As Integer = Convert.ToInt32(quantitytxt1.Text)
                    Dim UpdateStock As Integer = quan + quantityToRestore
                    Dim updateQuery As String = "UPDATE drinks SET Stock = @UpdateStock WHERE ItemName = @Name"
                    Using updateCommand As New MySqlCommand(updateQuery, Database.conn)
                        updateCommand.Parameters.AddWithValue("@UpdateStock", UpdateStock)
                        updateCommand.Parameters.AddWithValue("@Name", storedItemName)
                        updateCommand.ExecuteNonQuery()
                        cancelorder1.Visible = False
                        quantitytxt1.Text = "0"
                    End Using
                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub p1_Click(sender As Object, e As EventArgs) Handles p1.Click
        LoadPastries(name1.Text)
    End Sub

    Private Sub p2_Click(sender As Object, e As EventArgs) Handles p2.Click
        LoadPastries(name2.Text)
    End Sub

    Private Sub p3_Click(sender As Object, e As EventArgs) Handles p3.Click
        LoadPastries(name3.Text)
    End Sub

    Private Sub p4_Click(sender As Object, e As EventArgs) Handles p4.Click
        LoadPastries(name4.Text)
    End Sub

    Private Sub p5_Click(sender As Object, e As EventArgs) Handles p5.Click
        LoadPastries(name5.Text)
    End Sub

    Private Sub p6_Click(sender As Object, e As EventArgs) Handles p6.Click
        LoadPastries(name6.Text)
    End Sub

    Private Sub p7_Click(sender As Object, e As EventArgs) Handles p7.Click
        LoadPastries(name7.Text)
    End Sub

    Private Sub p8_Click(sender As Object, e As EventArgs) Handles p8.Click
        LoadPastries(name8.Text)
    End Sub

    Private Sub p9_Click(sender As Object, e As EventArgs) Handles p9.Click
        LoadPastries(name9.Text)
    End Sub

    Private Sub p10_Click(sender As Object, e As EventArgs) Handles p10.Click
        LoadPastries(name10.Text)
    End Sub

    Private Sub p11_Click(sender As Object, e As EventArgs) Handles p11.Click
        LoadPastries(name11.Text)
    End Sub

    Private Sub p12_Click(sender As Object, e As EventArgs) Handles p12.Click
        LoadPastries(name12.Text)
    End Sub

    Private Sub p13_Click(sender As Object, e As EventArgs) Handles p13.Click
        LoadPastries(name13.Text)
    End Sub

    Private Sub p14_Click(sender As Object, e As EventArgs) Handles p14.Click
        LoadPastries(name14.Text)
    End Sub

    Private Sub p15_Click(sender As Object, e As EventArgs) Handles p15.Click
        LoadPastries(name15.Text)
    End Sub

    Private Sub p16_Click(sender As Object, e As EventArgs) Handles p16.Click
        LoadPastries(name16.Text)
    End Sub

    Private Sub p17_Click(sender As Object, e As EventArgs) Handles p17.Click
        LoadPastries(name17.Text)
    End Sub

    Private Sub p18_Click(sender As Object, e As EventArgs) Handles p18.Click
        LoadPastries(name18.Text)
    End Sub

    Private Sub cancelorder2_Click(sender As Object, e As EventArgs) Handles cancelorder2.Click
        Try
            If CategoryTxt.Text = "Pastries" Then
                If pastriespage.Visible <> True OrElse pastriespage.Visible <> False Then
                    Dim itemName As String = ordername2.Text
                    Dim storedItemName As String = itemName
                    Dim quantityToRestore As Integer = Convert.ToInt32(orderstock2.Text)

                    Dim deleteQuery As String = "DELETE FROM orderTable WHERE ItemName = @Name"
                    Using deleteCommand As New MySqlCommand(deleteQuery, Database.conn)
                        deleteCommand.Parameters.AddWithValue("@Name", itemName)
                        Dim rowsAffected As Integer = deleteCommand.ExecuteNonQuery()
                        If rowsAffected > 0 Then
                            ordername2.Text = ""
                            orderprice2.Text = ""
                            orderstock2.Text = ""
                            orderimg2.Image = Nothing
                            order2.Visible = False
                        End If
                    End Using

                    Dim quan As Integer = Convert.ToInt32(quantitytxt2.Text)
                    Dim UpdateStock As Integer = quan + quantityToRestore
                    Dim updateQuery As String = "UPDATE pastries SET Stock = @UpdateStock WHERE ItemName = @Name"
                    Using updateCommand As New MySqlCommand(updateQuery, Database.conn)
                        updateCommand.Parameters.AddWithValue("@UpdateStock", UpdateStock)
                        updateCommand.Parameters.AddWithValue("@Name", storedItemName)
                        updateCommand.ExecuteNonQuery()
                        quantitytxt2.Text = "0"
                        cancelorder2.Visible = False
                    End Using
                End If
            ElseIf CategoryTxt.Text = "Chips" Then
                If chipspage.Visible <> True OrElse chipspage.Visible <> False Then
                    Dim itemName As String = ordername2.Text
                    Dim storedItemName As String = itemName
                    Dim quantityToRestore As Integer = Convert.ToInt32(orderstock2.Text)

                    Dim deleteQuery As String = "DELETE FROM orderTable WHERE ItemName = @Name"
                    Using deleteCommand As New MySqlCommand(deleteQuery, Database.conn)
                        deleteCommand.Parameters.AddWithValue("@Name", itemName)
                        Dim rowsAffected As Integer = deleteCommand.ExecuteNonQuery()
                        If rowsAffected > 0 Then
                            ordername2.Text = ""
                            orderprice2.Text = ""
                            orderstock2.Text = ""
                            orderimg2.Image = Nothing
                            order2.Visible = False
                        End If
                    End Using

                    Dim quan As Integer = Convert.ToInt32(quantitytxt2.Text)
                    Dim UpdateStock As Integer = quan + quantityToRestore
                    Dim updateQuery As String = "UPDATE chips SET Stock = @UpdateStock WHERE ItemName = @Name"
                    Using updateCommand As New MySqlCommand(updateQuery, Database.conn)
                        updateCommand.Parameters.AddWithValue("@UpdateStock", UpdateStock)
                        updateCommand.Parameters.AddWithValue("@Name", storedItemName)
                        updateCommand.ExecuteNonQuery()
                        quantitytxt2.Text = "0"
                        cancelorder2.Visible = False
                    End Using
                End If
            ElseIf CategoryTxt.Text = "Drinks" Then
                If Drinkspage.Visible <> True OrElse Drinkspage.Visible <> False Then
                    Dim itemName As String = ordername2.Text
                    Dim storedItemName As String = itemName
                    Dim quantityToRestore As Integer = Convert.ToInt32(orderstock2.Text)

                    Dim deleteQuery As String = "DELETE FROM orderTable WHERE ItemName = @Name"
                    Using deleteCommand As New MySqlCommand(deleteQuery, Database.conn)
                        deleteCommand.Parameters.AddWithValue("@Name", itemName)
                        Dim rowsAffected As Integer = deleteCommand.ExecuteNonQuery()
                        If rowsAffected > 0 Then
                            ordername2.Text = ""
                            orderprice2.Text = ""
                            orderstock2.Text = ""
                            orderimg2.Image = Nothing
                            order2.Visible = False
                        End If
                    End Using

                    Dim quan As Integer = Convert.ToInt32(quantitytxt2.Text)
                    Dim UpdateStock As Integer = quan + quantityToRestore
                    Dim updateQuery As String = "UPDATE chips SET Stock = @UpdateStock WHERE ItemName = @Name"
                    Using updateCommand As New MySqlCommand(updateQuery, Database.conn)
                        updateCommand.Parameters.AddWithValue("@UpdateStock", UpdateStock)
                        updateCommand.Parameters.AddWithValue("@Name", storedItemName)
                        updateCommand.ExecuteNonQuery()
                        quantitytxt2.Text = "0"
                        cancelorder2.Visible = False
                    End Using
                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub cancelorder3_Click(sender As Object, e As EventArgs) Handles cancelorder3.Click
        Try
            If CategoryTxt.Text = "Pastries" Then
                If pastriespage.Visible <> True OrElse pastriespage.Visible <> False Then
                    Dim itemName As String = ordername3.Text
                    Dim storedItemName As String = itemName
                    Dim quantityToRestore As Integer = Convert.ToInt32(orderstock3.Text)

                    Dim deleteQuery As String = "DELETE FROM orderTable WHERE ItemName = @Name"
                    Using deleteCommand As New MySqlCommand(deleteQuery, Database.conn)
                        deleteCommand.Parameters.AddWithValue("@Name", itemName)
                        Dim rowsAffected As Integer = deleteCommand.ExecuteNonQuery()
                        If rowsAffected > 0 Then
                            ordername3.Text = ""
                            orderprice3.Text = ""
                            orderstock3.Text = ""
                            orderimg3.Image = Nothing
                            order3.Visible = False
                        End If
                    End Using

                    Dim quan As Integer = Convert.ToInt32(quantitytxt3.Text)
                    Dim UpdateStock As Integer = quan + quantityToRestore
                    Dim updateQuery As String = "UPDATE pastries SET Stock = @UpdateStock WHERE ItemName = @Name"
                    Using updateCommand As New MySqlCommand(updateQuery, Database.conn)
                        updateCommand.Parameters.AddWithValue("@UpdateStock", UpdateStock)
                        updateCommand.Parameters.AddWithValue("@Name", storedItemName)
                        updateCommand.ExecuteNonQuery()
                        quantitytxt3.Text = "0"
                        cancelorder3.Visible = False
                    End Using
                End If

            ElseIf CategoryTxt.Text = "Chips" Then
                If chipspage.Visible <> True OrElse chipspage.Visible <> False Then
                    Dim itemName As String = ordername2.Text
                    Dim storedItemName As String = itemName
                    Dim quantityToRestore As Integer = Convert.ToInt32(orderstock3.Text)

                    Dim deleteQuery As String = "DELETE FROM orderTable WHERE ItemName = @Name"
                    Using deleteCommand As New MySqlCommand(deleteQuery, Database.conn)
                        deleteCommand.Parameters.AddWithValue("@Name", itemName)
                        Dim rowsAffected As Integer = deleteCommand.ExecuteNonQuery()
                        If rowsAffected > 0 Then
                            ordername3.Text = ""
                            orderprice3.Text = ""
                            orderstock3.Text = ""
                            orderimg3.Image = Nothing
                            order3.Visible = False
                        End If
                    End Using

                    Dim quan As Integer = Convert.ToInt32(quantitytxt3.Text)
                    Dim UpdateStock As Integer = quan + quantityToRestore
                    Dim updateQuery As String = "UPDATE chips SET Stock = @UpdateStock WHERE ItemName = @Name"
                    Using updateCommand As New MySqlCommand(updateQuery, Database.conn)
                        updateCommand.Parameters.AddWithValue("@UpdateStock", UpdateStock)
                        updateCommand.Parameters.AddWithValue("@Name", storedItemName)
                        updateCommand.ExecuteNonQuery()
                        quantitytxt3.Text = "0"
                        cancelorder3.Visible = False
                    End Using
                End If

            ElseIf CategoryTxt.Text = "Drinks" Then
                If Drinkspage.Visible <> True OrElse Drinkspage.Visible <> False Then
                    Dim itemName As String = ordername2.Text
                    Dim storedItemName As String = itemName
                    Dim quantityToRestore As Integer = Convert.ToInt32(orderstock3.Text)

                    Dim deleteQuery As String = "DELETE FROM orderTable WHERE ItemName = @Name"
                    Using deleteCommand As New MySqlCommand(deleteQuery, Database.conn)
                        deleteCommand.Parameters.AddWithValue("@Name", itemName)
                        Dim rowsAffected As Integer = deleteCommand.ExecuteNonQuery()
                        If rowsAffected > 0 Then
                            ordername3.Text = ""
                            orderprice3.Text = ""
                            orderstock3.Text = ""
                            orderimg3.Image = Nothing
                            order3.Visible = False
                        End If
                    End Using

                    Dim quan As Integer = Convert.ToInt32(quantitytxt3.Text)
                    Dim UpdateStock As Integer = quan + quantityToRestore
                    Dim updateQuery As String = "UPDATE chips SET Stock = @UpdateStock WHERE ItemName = @Name"
                    Using updateCommand As New MySqlCommand(updateQuery, Database.conn)
                        updateCommand.Parameters.AddWithValue("@UpdateStock", UpdateStock)
                        updateCommand.Parameters.AddWithValue("@Name", storedItemName)
                        updateCommand.ExecuteNonQuery()
                        quantitytxt3.Text = "0"
                        cancelorder3.Visible = False
                    End Using
                End If

            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub
    Private Sub homebtn_Click(sender As Object, e As EventArgs) Handles homebtn.Click
        navpanel.Show()
        Drinkspage.Show()
        OrderPanel.Show()
        historypage.Hide()

    End Sub

    Private Sub paynow_Click(sender As Object, e As EventArgs) Handles paynow.Click
        LoadId()
        If order1.Visible = True Then
            Try
                Dim itemName As String = ordername1.Text
                Dim priceText As String = orderprice1.Text.Replace("$", String.Empty).Trim()
                Dim price As Double = priceText
                Dim quant As Integer = Convert.ToInt32(quantitytxt1.Text)

                Database.connection()
                Dim query As String = "INSERT INTO yourorder (ItemName, Price, Quantity) VALUES (@itemName, @price, @quant)"
                Using cmd As New MySqlCommand(query, Database.conn)
                    cmd.Parameters.AddWithValue("@itemName", itemName)
                    cmd.Parameters.AddWithValue("@price", price)
                    cmd.Parameters.AddWithValue("@quant", quant)
                    cmd.ExecuteNonQuery()
                End Using
            Catch ex As Exception
                MessageBox.Show("An error occurred: " & ex.Message)
            End Try
        End If
        If order2.Visible = True Then
            Try
                Dim itemName As String = ordername2.Text
                Dim priceText As String = orderprice2.Text.Replace("$", String.Empty).Trim()
                Dim price As Double = priceText
                Dim quant As Integer = Convert.ToInt32(quantitytxt2.Text)

                Database.connection()
                Dim query As String = "INSERT INTO yourorder (ItemName, Price, Quantity) VALUES (@itemName, @price, @quant)"
                Using cmd As New MySqlCommand(query, Database.conn)
                    cmd.Parameters.AddWithValue("@itemName", itemName)
                    cmd.Parameters.AddWithValue("@price", price)
                    cmd.Parameters.AddWithValue("@quant", quant)
                    cmd.ExecuteNonQuery()
                End Using
            Catch ex As Exception
                MessageBox.Show("An error occurred: " & ex.Message)
            End Try
        End If
        If order3.Visible = True Then
            Try
                Dim itemName As String = ordername3.Text
                Dim priceText As String = orderprice3.Text.Replace("$", String.Empty).Trim()
                Dim price As Double = priceText
                Dim quant As Integer = Convert.ToInt32(quantitytxt3.Text)

                Database.connection()
                Dim query As String = "INSERT INTO yourorder (ItemName, Price, Quantity) VALUES (@itemName, @price, @quant)"
                Using cmd As New MySqlCommand(query, Database.conn)
                    cmd.Parameters.AddWithValue("@itemName", itemName)
                    cmd.Parameters.AddWithValue("@price", price)
                    cmd.Parameters.AddWithValue("@quant", quant)
                    cmd.ExecuteNonQuery()
                End Using
            Catch ex As Exception
                MessageBox.Show("An error occurred: " & ex.Message)
            End Try
        End If
        Me.Hide()
        Dim paymentForm As New Payment()
        paymentForm.Username = account.Text
        paymentForm.Show()

    End Sub

    Private Sub recentbtn_Click(sender As Object, e As EventArgs) Handles recentbtn.Click
        historypageLoad()
        historypage.Show()
        navpanel.Hide()
        Drinkspage.Hide()
        OrderPanel.Hide()
    End Sub
    Private Sub historypageLoad()
        Try
            Database.connection()
            transactionTable.Rows.Clear()
            Dim selectItem As String = "SELECT * FROM items WHERE Account_id = (SELECT Id FROM account WHERE Username = @username)"
            Using command As New MySqlCommand(selectItem, Database.conn)
                command.Parameters.AddWithValue("@username", account.Text)
                Using reader As MySqlDataReader = command.ExecuteReader()
                    While reader.Read()
                        transactionTable.Rows.Add(reader("ItemName"), reader("Price"), reader("Quantity"), reader("Date"), reader("Cash"), reader("Cash_Change"), reader("Total_Price"))
                    End While
                End Using
            End Using
            If transactionTable.RowCount > 0 Then
                transactionTable.Rows(0).Selected = True
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        accountpanel.Show()
    End Sub

    Private Sub logoutbtn_Click(sender As Object, e As EventArgs) Handles logoutbtn.Click
        Login.Show()
        Me.Hide()
    End Sub

    Private Sub hideback_Click_1(sender As Object, e As EventArgs) Handles hideback.Click
        accountpanel.Hide()
    End Sub
End Class
