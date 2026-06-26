Imports MySql.Data.MySqlClient
Imports System.IO
Imports System.Windows.Forms.DataVisualization.Charting
Public Class AdminPage
    Private Sub InitializeChart()
        saleschart.Titles.Add("Sales Summary")
        saleschart.ChartAreas(0).AxisX.Title = "Time Frame"
        saleschart.ChartAreas(0).AxisY.Title = "Sales"
        productchart.Titles.Add("Top Products Summary")
    End Sub

    Private Sub LoadDataIntoChart(timeFrame As String)
        Try
            Database.connection()
            saleschart.Series.Clear()

            Dim selectItem As String = ""
            Select Case timeFrame.ToLower()
                Case "daily"
                    selectItem = "SELECT Date, SUM(Total_Price) AS TotalCash FROM items GROUP BY Date"
                Case "weekly"
                    selectItem = "SELECT YEAR(Date) AS Year, WEEK(Date) AS Week, SUM(Total_Price) AS TotalCash FROM items GROUP BY YEAR(Date), WEEK(Date)"
                Case "monthly"
                    selectItem = "SELECT YEAR(Date) AS Year, MONTH(Date) AS Month, SUM(Total_Price) AS TotalCash FROM items GROUP BY YEAR(Date), MONTH(Date)"
                Case Else
                    MessageBox.Show("Invalid time frame.")
                    Return
            End Select
            Using command As New MySqlCommand(selectItem, Database.conn)
                Using reader As MySqlDataReader = command.ExecuteReader()
                    Dim series As Series
                    While reader.Read()
                        Dim xValue As String = ""
                        Select Case timeFrame.ToLower()
                            Case "daily"
                                xValue = Convert.ToDateTime(reader("Date")).ToString("yyyy-MM-dd")
                            Case "weekly"
                                xValue = $"Week {reader("Week")}, {reader("Year")}"
                            Case "monthly"
                                xValue = $"{MonthName(reader("Month"))}, {reader("Year")}"
                        End Select

                        If saleschart.Series.IsUniqueName(timeFrame) Then
                            series = New Series(timeFrame)
                            series.ChartType = SeriesChartType.Column
                            saleschart.Series.Add(series)
                        Else
                            series = saleschart.Series(timeFrame)
                        End If
                        series.Points.AddXY(xValue, Convert.ToDouble(reader("TotalCash")))
                    End While
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try

    End Sub
    Private Sub ItemImg_Click(sender As Object, e As EventArgs) Handles ItemImg.Click
        Dim openFileDialog As New OpenFileDialog()
        openFileDialog.Filter = "Image Files (*.bmp;*.jpg;*.jpeg;*.png;*.gif)|*.bmp;*.jpg;*.jpeg;*.png;*.gif"
        Dim userClickedOK As DialogResult = openFileDialog.ShowDialog()

        If userClickedOK = DialogResult.OK Then
            Dim filePath As String = openFileDialog.FileName

            ItemImg.Image = Image.FromFile(filePath)
            ItemImg.SizeMode = PictureBoxSizeMode.StretchImage
        End If
    End Sub

    Private Sub UploadItem_Click(sender As Object, e As EventArgs) Handles UploadItem.Click
        If UploadItem.Text = "Upload" Then
            If ItemName.Text <> "" AndAlso ItemPrice.Text <> "" AndAlso ItemStock.Text <> "" AndAlso ItemImg.Image IsNot Nothing Then
                Dim Name As String = ItemName.Text
                Dim Price As Double = ItemPrice.Text
                Dim Stock As Integer = ItemStock.Text
                Dim Category As String = list.SelectedItem
                Dim imageBytes As Byte()

                Using ms As New MemoryStream()
                    ItemImg.Image.Save(ms, ItemImg.Image.RawFormat)
                    imageBytes = ms.ToArray()
                End Using

                Dim tableName As String = ""

                If list.Text = "Chips" Then
                    tableName = "chips"
                ElseIf list.Text = "Pastries" Then
                    tableName = "pastries"
                ElseIf list.Text = "Drinks" Then
                    tableName = "drinks"
                Else
                    MessageBox.Show("Please select item category")
                End If

                Dim insert As String = $"INSERT INTO {tableName} (ItemName, Price, Stock, Category, Image) VALUES (@Name, @Price, @Stock, @Category, @ImageData)"

                Try
                    Database.connection()
                    Using command As New MySqlCommand(insert, Database.conn)
                        command.Parameters.AddWithValue("@Name", Name)
                        command.Parameters.AddWithValue("@Price", Price)
                        command.Parameters.AddWithValue("@Stock", Stock)
                        command.Parameters.AddWithValue("@Category", Category)
                        command.Parameters.AddWithValue("@ImageData", imageBytes)
                        command.ExecuteNonQuery()
                    End Using
                    MessageBox.Show("Item uploaded successfully.")
                    ItemTable.Rows.Add(Name, Price, Stock, Category)
                    ItemName.Text = ""
                    ItemPrice.Text = ""
                    ItemStock.Text = ""
                    ItemImg.Image = Nothing
                    list.SelectedIndex = -1
                Catch ex As Exception
                    MessageBox.Show(ex.Message)
                End Try
            Else
                MessageBox.Show("Please Enter Item Name, Price, Stock and Image")
            End If
        Else
            ItemName.Text = ""
            ItemPrice.Text = ""
            ItemStock.Text = ""
            ItemImg.Image = Nothing
            list.SelectedIndex = -1
            updatebtn.Enabled = False
            UploadItem.Text = "Upload"
            cancelbtn.Text = "Cancel"
            ItemName.ReadOnly = False
            list.Enabled = True
        End If
    End Sub

    Private Sub AdminPage_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ItemTable.Rows(0).Cells(0).Style.Font = New Font("Arial", 14, FontStyle.Italic)
        ItemTable.ColumnHeadersDefaultCellStyle.Font = New Font("Arial", 14, FontStyle.Bold)
        ItemTable.ColumnHeadersHeight = 40
        LoadDataIntoDataGridView()
        updatebtn.Enabled = False
        InitializeChart()
        LoadDataIntoChart("daily")
        LoadproductChart()
        LoadTransaction()
    End Sub

    Private Sub LoadTransaction()
        Try
            Database.connection()
            TransactionTable.Rows.Clear()
            Dim selectItem As String = "SELECT * FROM items"
            Using command As New MySqlCommand(selectItem, Database.conn)
                Using reader As MySqlDataReader = command.ExecuteReader()
                    While reader.Read()
                        TransactionTable.Rows.Add(reader("ItemName"), reader("Price"), reader("Quantity"), reader("Date"), reader("Cash"), reader("Cash_Change"), reader("Total_Price"))
                    End While
                End Using
            End Using
            If TransactionTable.RowCount > 0 Then
                TransactionTable.Rows(0).Selected = True
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub LoadproductChart()
        Try
            Database.connection()
            productchart.Series.Clear()

            Dim selectItem As String = "SELECT ItemName, SUM(Quantity) AS TotalQuantity FROM items GROUP BY ItemName ORDER BY TotalQuantity DESC"

            Using command As New MySqlCommand(selectItem, conn)
                Using reader As MySqlDataReader = command.ExecuteReader()
                    Dim series As New Series("Total Quantity Sold")
                    series.ChartType = SeriesChartType.Column

                    Dim random As New Random()
                    While reader.Read()
                        Dim itemName As String = reader("ItemName").ToString()
                        Dim quantity As Double = Convert.ToDouble(reader("TotalQuantity"))
                        Dim point As New DataPoint()
                        point.SetValueXY(itemName, quantity)
                        point.Color = Color.FromArgb(random.Next(256), random.Next(256), random.Next(256))
                        series.Points.Add(point)
                    End While

                    productchart.Series.Add(series)
                End Using
            End Using
            productchart.ChartAreas(0).AxisX.LabelStyle.Angle = -90
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub ItemList_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles ItemTable.CellContentClick
        If e.RowIndex >= 0 Then
            Dim selectedRow As DataGridViewRow = ItemTable.Rows(e.RowIndex)
            ItemName.Text = selectedRow.Cells(0).Value.ToString()
            ItemPrice.Text = selectedRow.Cells(1).Value.ToString()
            ItemStock.Text = selectedRow.Cells(2).Value.ToString()
            list.Text = selectedRow.Cells(3).Value.ToString()
            Dim imageData As Byte() = DirectCast(selectedRow.Cells("pic").Value, Byte())

            If imageData IsNot Nothing AndAlso imageData.Length > 0 Then
                Using ms As New MemoryStream(imageData)
                    ItemImg.Image = Image.FromStream(ms)
                End Using
            End If
        End If
        list.Enabled = False
        ItemName.ReadOnly = True
        updatebtn.Enabled = True
        cancelbtn.Text = "Delete"
        UploadItem.Text = "Cancel"
    End Sub
    Private Sub LoadDataIntoDataGridView()
        Try
            Database.connection()
            ItemTable.Rows.Clear()
            Dim selectItem As String = "SELECT ItemName, Price, Stock, Category, Image FROM pastries UNION ALL SELECT ItemName, Price, Stock, Category,Image FROM chips UNION ALL
            SELECT ItemName, Price, Stock, Category, Image FROM drinks"
            Using command As New MySqlCommand(selectItem, Database.conn)
                Using reader As MySqlDataReader = command.ExecuteReader()
                    While reader.Read()
                        ItemTable.Rows.Add(reader("ItemName"), reader("Price"), reader("Stock"), reader("Category"), reader("Image"))
                    End While
                End Using
            End Using
            If ItemTable.RowCount > 0 Then
                ItemTable.Rows(0).Selected = True
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub updatebtn_Click(sender As Object, e As EventArgs) Handles updatebtn.Click
        Dim name As String = ItemName.Text
        Dim price As Integer = Convert.ToInt32(ItemPrice.Text)
        Dim stock As Integer = Convert.ToInt32(ItemStock.Text)
        Dim tableName As String = ""

        If list.Text = "Chips" Then
            tableName = "chips"
        ElseIf list.Text = "Pastries" Then
            tableName = "pastries"
        ElseIf list.Text = "Drinks" Then
            tableName = "drinks"
        End If

        If tableName <> "" Then
            Dim update As String = $"UPDATE {tableName} SET ItemName = @name, Price = @price, Stock = @stock WHERE ItemName = @name"
            Try
                Database.connection()
                Using command As New MySqlCommand(update, Database.conn)
                    command.Parameters.AddWithValue("@name", name)
                    command.Parameters.AddWithValue("@price", price)
                    command.Parameters.AddWithValue("@stock", stock)
                    Dim rowsAffected As Integer = command.ExecuteNonQuery()
                    If rowsAffected > 0 Then
                        MessageBox.Show("Data updated successfully!")
                        LoadDataIntoDataGridView()
                        ItemName.Text = ""
                        ItemPrice.Text = ""
                        ItemStock.Text = ""
                        list.SelectedIndex = -1
                        ItemImg.Image = Nothing
                        UploadItem.Text = "Upload"
                        ItemName.ReadOnly = False
                        updatebtn.Enabled = False
                        list.Enabled = True
                    End If
                End Using
            Catch ex As Exception
                MessageBox.Show(ex.Message)
            End Try
        End If
    End Sub

    Private Sub ItemPrice_KeyPress(sender As Object, e As KeyPressEventArgs) Handles ItemPrice.KeyPress
        If Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> "." Then
            e.Handled = True
        End If
    End Sub

    Private Sub ItemStock_KeyPress(sender As Object, e As KeyPressEventArgs) Handles ItemStock.KeyPress
        If Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsDigit(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub

    Private Sub ItemName_KeyPress(sender As Object, e As KeyPressEventArgs) Handles ItemName.KeyPress
        If Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsLetter(e.KeyChar) AndAlso e.KeyChar <> " " AndAlso Not Char.IsDigit(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub

    Private Sub cancelbtn_Click(sender As Object, e As EventArgs) Handles cancelbtn.Click
        If cancelbtn.Text = "Delete" Then
            Dim name As String = ItemName.Text
            Dim tableName As String = ""

            If list.Text = "Chips" Then
                tableName = "chips"
            ElseIf list.Text = "Pastries" Then
                tableName = "pastries"
            ElseIf list.Text = "Drinks" Then
                tableName = "drinks"
            End If

            If tableName <> "" Then
                Dim deleteQuery As String = $"DELETE FROM {tableName} WHERE ItemName = @name"
                Try
                    Database.connection()
                    Using command As New MySqlCommand(deleteQuery, Database.conn)
                        command.Parameters.AddWithValue("@name", name)
                        Dim rowsAffected As Integer = command.ExecuteNonQuery()
                        If rowsAffected > 0 Then
                            MessageBox.Show("Item deleted successfully!")
                            LoadDataIntoDataGridView()
                            ItemName.Text = ""
                            ItemPrice.Text = ""
                            ItemStock.Text = ""
                            list.SelectedIndex = -1
                            ItemImg.Image = Nothing
                            UploadItem.Text = "Upload"
                            ItemName.ReadOnly = False
                            updatebtn.Enabled = False
                            list.Enabled = True
                            cancelbtn.Text = "Cancel"
                        End If
                    End Using
                Catch ex As Exception
                    MessageBox.Show(ex.Message)
                End Try
            End If
        Else
            ItemName.Text = ""
            ItemPrice.Text = ""
            ItemStock.Text = ""
            ItemImg.Image = Nothing
        End If
    End Sub

    Private Sub btnDaily_Click(sender As Object, e As EventArgs) Handles btnDaily.Click
        LoadDataIntoChart("daily")
    End Sub

    Private Sub btnWeekly_Click(sender As Object, e As EventArgs) Handles btnWeekly.Click
        LoadDataIntoChart("weekly")
    End Sub

    Private Sub btnMonthly_Click(sender As Object, e As EventArgs) Handles btnMonthly.Click
        LoadDataIntoChart("monthly")
    End Sub

    Private Sub homebtn_Click(sender As Object, e As EventArgs) Handles homebtn.Click
        ItemDetails.Show()
        ItemList.Show()
        SalesPanel.Hide()
        ProductPanel.Hide()
        Transactionpanel.Hide()
    End Sub

    Private Sub Label8_Click(sender As Object, e As EventArgs) Handles Label8.Click
        SalesPanel.Show()
        ItemDetails.Hide()
        ItemList.Hide()
        ProductPanel.Hide()
        Transactionpanel.Hide()
    End Sub

    Private Sub out_Click(sender As Object, e As EventArgs) Handles out.Click
        Me.Hide()
        Login.Show()
    End Sub

    Private Sub productpage_Click(sender As Object, e As EventArgs) Handles productpage.Click
        ProductPanel.Show()
        SalesPanel.Hide()
        ItemDetails.Hide()
        ItemList.Hide()
        Transactionpanel.Hide()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        LoadproductChart()
    End Sub

    Private Sub transaction_Click(sender As Object, e As EventArgs) Handles transaction.Click
        Transactionpanel.Show()
        SalesPanel.Hide()
        ItemDetails.Hide()
        ItemList.Hide()
        ProductPanel.Hide()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        LoadTransaction()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        LoadDataIntoDataGridView()
    End Sub
End Class