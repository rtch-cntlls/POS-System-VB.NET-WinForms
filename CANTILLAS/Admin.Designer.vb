<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class AdminPage
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim DataGridViewCellStyle33 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle34 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle35 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle36 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim ChartArea9 As System.Windows.Forms.DataVisualization.Charting.ChartArea = New System.Windows.Forms.DataVisualization.Charting.ChartArea()
        Dim Legend9 As System.Windows.Forms.DataVisualization.Charting.Legend = New System.Windows.Forms.DataVisualization.Charting.Legend()
        Dim Series9 As System.Windows.Forms.DataVisualization.Charting.Series = New System.Windows.Forms.DataVisualization.Charting.Series()
        Dim ChartArea10 As System.Windows.Forms.DataVisualization.Charting.ChartArea = New System.Windows.Forms.DataVisualization.Charting.ChartArea()
        Dim Legend10 As System.Windows.Forms.DataVisualization.Charting.Legend = New System.Windows.Forms.DataVisualization.Charting.Legend()
        Dim Series10 As System.Windows.Forms.DataVisualization.Charting.Series = New System.Windows.Forms.DataVisualization.Charting.Series()
        Dim DataGridViewCellStyle37 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle38 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle39 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle40 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.transaction = New System.Windows.Forms.Label()
        Me.productpage = New System.Windows.Forms.Label()
        Me.out = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.homebtn = New System.Windows.Forms.Label()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.ItemDetails = New System.Windows.Forms.Panel()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.list = New System.Windows.Forms.ComboBox()
        Me.cancelbtn = New System.Windows.Forms.Button()
        Me.updatebtn = New System.Windows.Forms.Button()
        Me.ItemStock = New System.Windows.Forms.TextBox()
        Me.ItemPrice = New System.Windows.Forms.TextBox()
        Me.ItemName = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.UploadItem = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.ItemImg = New System.Windows.Forms.PictureBox()
        Me.ItemList = New System.Windows.Forms.Panel()
        Me.ItemTable = New System.Windows.Forms.DataGridView()
        Me.item = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.price = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.stock = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.caterogy = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.pic = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.SalesPanel = New System.Windows.Forms.Panel()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.btnMonthly = New System.Windows.Forms.Button()
        Me.btnWeekly = New System.Windows.Forms.Button()
        Me.btnDaily = New System.Windows.Forms.Button()
        Me.saleschart = New System.Windows.Forms.DataVisualization.Charting.Chart()
        Me.ProductPanel = New System.Windows.Forms.Panel()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.productchart = New System.Windows.Forms.DataVisualization.Charting.Chart()
        Me.Transactionpanel = New System.Windows.Forms.Panel()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.TransactionTable = New System.Windows.Forms.DataGridView()
        Me.namee = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.pricee = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.quantity = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dateOrder = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.cash = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.change = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.total = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.ItemDetails.SuspendLayout()
        CType(Me.ItemImg, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ItemList.SuspendLayout()
        CType(Me.ItemTable, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SalesPanel.SuspendLayout()
        CType(Me.saleschart, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ProductPanel.SuspendLayout()
        CType(Me.productchart, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Transactionpanel.SuspendLayout()
        CType(Me.TransactionTable, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.BlanchedAlmond
        Me.Panel1.Controls.Add(Me.transaction)
        Me.Panel1.Controls.Add(Me.productpage)
        Me.Panel1.Controls.Add(Me.out)
        Me.Panel1.Controls.Add(Me.Label8)
        Me.Panel1.Controls.Add(Me.homebtn)
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(177, 661)
        Me.Panel1.TabIndex = 0
        '
        'transaction
        '
        Me.transaction.BackColor = System.Drawing.Color.Transparent
        Me.transaction.Font = New System.Drawing.Font("Impact", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.transaction.ForeColor = System.Drawing.Color.Black
        Me.transaction.Location = New System.Drawing.Point(6, 354)
        Me.transaction.Name = "transaction"
        Me.transaction.Size = New System.Drawing.Size(168, 56)
        Me.transaction.TabIndex = 8
        Me.transaction.Text = "Transaction"
        Me.transaction.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'productpage
        '
        Me.productpage.BackColor = System.Drawing.Color.Transparent
        Me.productpage.Font = New System.Drawing.Font("Impact", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.productpage.ForeColor = System.Drawing.Color.Black
        Me.productpage.Location = New System.Drawing.Point(6, 270)
        Me.productpage.Name = "productpage"
        Me.productpage.Size = New System.Drawing.Size(168, 74)
        Me.productpage.TabIndex = 7
        Me.productpage.Text = "Product"
        Me.productpage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'out
        '
        Me.out.BackColor = System.Drawing.Color.Transparent
        Me.out.Font = New System.Drawing.Font("Impact", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.out.ForeColor = System.Drawing.Color.Maroon
        Me.out.Location = New System.Drawing.Point(3, 546)
        Me.out.Name = "out"
        Me.out.Size = New System.Drawing.Size(168, 74)
        Me.out.TabIndex = 6
        Me.out.Text = "Log Out"
        Me.out.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label8
        '
        Me.Label8.BackColor = System.Drawing.Color.Transparent
        Me.Label8.Font = New System.Drawing.Font("Impact", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.ForeColor = System.Drawing.Color.Black
        Me.Label8.Location = New System.Drawing.Point(6, 188)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(168, 74)
        Me.Label8.TabIndex = 5
        Me.Label8.Text = "Sales"
        Me.Label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'homebtn
        '
        Me.homebtn.BackColor = System.Drawing.Color.Transparent
        Me.homebtn.Font = New System.Drawing.Font("Impact", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.homebtn.ForeColor = System.Drawing.Color.Black
        Me.homebtn.Location = New System.Drawing.Point(6, 113)
        Me.homebtn.Name = "homebtn"
        Me.homebtn.Size = New System.Drawing.Size(171, 74)
        Me.homebtn.TabIndex = 4
        Me.homebtn.Text = "Item"
        Me.homebtn.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.BlanchedAlmond
        Me.Panel2.Controls.Add(Me.Label6)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel2.Location = New System.Drawing.Point(0, 0)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(1274, 100)
        Me.Panel2.TabIndex = 1
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Showcard Gothic", 28.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.Maroon
        Me.Label6.Location = New System.Drawing.Point(12, 18)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(424, 68)
        Me.Label6.TabIndex = 0
        Me.Label6.Text = "Snack Stream"
        '
        'ItemDetails
        '
        Me.ItemDetails.BackColor = System.Drawing.Color.White
        Me.ItemDetails.Controls.Add(Me.Button3)
        Me.ItemDetails.Controls.Add(Me.Label7)
        Me.ItemDetails.Controls.Add(Me.list)
        Me.ItemDetails.Controls.Add(Me.cancelbtn)
        Me.ItemDetails.Controls.Add(Me.updatebtn)
        Me.ItemDetails.Controls.Add(Me.ItemStock)
        Me.ItemDetails.Controls.Add(Me.ItemPrice)
        Me.ItemDetails.Controls.Add(Me.ItemName)
        Me.ItemDetails.Controls.Add(Me.Label4)
        Me.ItemDetails.Controls.Add(Me.Label3)
        Me.ItemDetails.Controls.Add(Me.Label2)
        Me.ItemDetails.Controls.Add(Me.UploadItem)
        Me.ItemDetails.Controls.Add(Me.Label1)
        Me.ItemDetails.Controls.Add(Me.ItemImg)
        Me.ItemDetails.Location = New System.Drawing.Point(192, 119)
        Me.ItemDetails.Name = "ItemDetails"
        Me.ItemDetails.Size = New System.Drawing.Size(510, 530)
        Me.ItemDetails.TabIndex = 2
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Swis721 BlkCn BT", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(250, 328)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(179, 34)
        Me.Label7.TabIndex = 12
        Me.Label7.Text = "Item Category"
        '
        'list
        '
        Me.list.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.list.FormattingEnabled = True
        Me.list.Items.AddRange(New Object() {"Chips", "Pastries", "Drinks"})
        Me.list.Location = New System.Drawing.Point(255, 365)
        Me.list.Name = "list"
        Me.list.Size = New System.Drawing.Size(227, 54)
        Me.list.TabIndex = 11
        '
        'cancelbtn
        '
        Me.cancelbtn.BackColor = System.Drawing.Color.DodgerBlue
        Me.cancelbtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cancelbtn.Font = New System.Drawing.Font("Swis721 BlkCn BT", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cancelbtn.ForeColor = System.Drawing.Color.White
        Me.cancelbtn.Location = New System.Drawing.Point(31, 424)
        Me.cancelbtn.Name = "cancelbtn"
        Me.cancelbtn.Size = New System.Drawing.Size(194, 45)
        Me.cancelbtn.TabIndex = 10
        Me.cancelbtn.Text = "Cancel"
        Me.cancelbtn.UseVisualStyleBackColor = False
        '
        'updatebtn
        '
        Me.updatebtn.BackColor = System.Drawing.Color.DarkTurquoise
        Me.updatebtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.updatebtn.Font = New System.Drawing.Font("Swis721 BlkCn BT", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.updatebtn.ForeColor = System.Drawing.Color.White
        Me.updatebtn.Location = New System.Drawing.Point(31, 361)
        Me.updatebtn.Name = "updatebtn"
        Me.updatebtn.Size = New System.Drawing.Size(194, 45)
        Me.updatebtn.TabIndex = 9
        Me.updatebtn.Text = "Update"
        Me.updatebtn.UseVisualStyleBackColor = False
        '
        'ItemStock
        '
        Me.ItemStock.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ItemStock.Location = New System.Drawing.Point(256, 274)
        Me.ItemStock.Multiline = True
        Me.ItemStock.Name = "ItemStock"
        Me.ItemStock.Size = New System.Drawing.Size(227, 42)
        Me.ItemStock.TabIndex = 8
        '
        'ItemPrice
        '
        Me.ItemPrice.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ItemPrice.Location = New System.Drawing.Point(256, 183)
        Me.ItemPrice.Multiline = True
        Me.ItemPrice.Name = "ItemPrice"
        Me.ItemPrice.Size = New System.Drawing.Size(227, 42)
        Me.ItemPrice.TabIndex = 7
        '
        'ItemName
        '
        Me.ItemName.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ItemName.Location = New System.Drawing.Point(256, 91)
        Me.ItemName.Multiline = True
        Me.ItemName.Name = "ItemName"
        Me.ItemName.Size = New System.Drawing.Size(227, 42)
        Me.ItemName.TabIndex = 6
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Swis721 BlkCn BT", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(249, 237)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(140, 34)
        Me.Label4.TabIndex = 5
        Me.Label4.Text = "Item Stock"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Swis721 BlkCn BT", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(249, 146)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(135, 34)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "Item Price"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Swis721 BlkCn BT", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(249, 53)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(140, 34)
        Me.Label2.TabIndex = 3
        Me.Label2.Text = "Item Name"
        '
        'UploadItem
        '
        Me.UploadItem.BackColor = System.Drawing.Color.Maroon
        Me.UploadItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.UploadItem.Font = New System.Drawing.Font("Swis721 BlkCn BT", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.UploadItem.ForeColor = System.Drawing.Color.White
        Me.UploadItem.Location = New System.Drawing.Point(31, 296)
        Me.UploadItem.Name = "UploadItem"
        Me.UploadItem.Size = New System.Drawing.Size(194, 45)
        Me.UploadItem.TabIndex = 2
        Me.UploadItem.Text = "Upload"
        Me.UploadItem.UseVisualStyleBackColor = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Swis721 BlkCn BT", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(23, 7)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(202, 43)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Item Details"
        '
        'ItemImg
        '
        Me.ItemImg.BackColor = System.Drawing.Color.Gainsboro
        Me.ItemImg.Location = New System.Drawing.Point(31, 53)
        Me.ItemImg.Name = "ItemImg"
        Me.ItemImg.Size = New System.Drawing.Size(191, 218)
        Me.ItemImg.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.ItemImg.TabIndex = 0
        Me.ItemImg.TabStop = False
        '
        'ItemList
        '
        Me.ItemList.AutoScroll = True
        Me.ItemList.BackColor = System.Drawing.Color.White
        Me.ItemList.Controls.Add(Me.ItemTable)
        Me.ItemList.Controls.Add(Me.Label5)
        Me.ItemList.Location = New System.Drawing.Point(720, 119)
        Me.ItemList.Name = "ItemList"
        Me.ItemList.Size = New System.Drawing.Size(540, 530)
        Me.ItemList.TabIndex = 9
        '
        'ItemTable
        '
        DataGridViewCellStyle33.ForeColor = System.Drawing.Color.Black
        Me.ItemTable.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle33
        Me.ItemTable.BackgroundColor = System.Drawing.Color.White
        Me.ItemTable.BorderStyle = System.Windows.Forms.BorderStyle.None
        DataGridViewCellStyle34.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopCenter
        DataGridViewCellStyle34.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle34.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle34.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle34.SelectionBackColor = System.Drawing.Color.Maroon
        DataGridViewCellStyle34.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle34.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.ItemTable.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle34
        Me.ItemTable.ColumnHeadersHeight = 30
        Me.ItemTable.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.item, Me.price, Me.stock, Me.caterogy, Me.pic})
        Me.ItemTable.GridColor = System.Drawing.Color.Black
        Me.ItemTable.Location = New System.Drawing.Point(26, 71)
        Me.ItemTable.Name = "ItemTable"
        Me.ItemTable.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken
        DataGridViewCellStyle35.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopCenter
        DataGridViewCellStyle35.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle35.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle35.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle35.SelectionBackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle35.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle35.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.ItemTable.RowHeadersDefaultCellStyle = DataGridViewCellStyle35
        Me.ItemTable.RowHeadersWidth = 62
        DataGridViewCellStyle36.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopCenter
        DataGridViewCellStyle36.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle36.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ItemTable.RowsDefaultCellStyle = DataGridViewCellStyle36
        Me.ItemTable.RowTemplate.Height = 28
        Me.ItemTable.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.ItemTable.Size = New System.Drawing.Size(666, 261)
        Me.ItemTable.TabIndex = 10
        '
        'item
        '
        Me.item.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        Me.item.Frozen = True
        Me.item.HeaderText = "Item Name"
        Me.item.MinimumWidth = 8
        Me.item.Name = "item"
        Me.item.ReadOnly = True
        Me.item.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.item.Width = 150
        '
        'price
        '
        Me.price.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        Me.price.Frozen = True
        Me.price.HeaderText = "Price"
        Me.price.MinimumWidth = 8
        Me.price.Name = "price"
        Me.price.ReadOnly = True
        Me.price.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.price.Width = 150
        '
        'stock
        '
        Me.stock.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        Me.stock.Frozen = True
        Me.stock.HeaderText = "Stock"
        Me.stock.MinimumWidth = 8
        Me.stock.Name = "stock"
        Me.stock.ReadOnly = True
        Me.stock.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.stock.Width = 150
        '
        'caterogy
        '
        Me.caterogy.HeaderText = "Category"
        Me.caterogy.MinimumWidth = 8
        Me.caterogy.Name = "caterogy"
        Me.caterogy.ReadOnly = True
        Me.caterogy.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.caterogy.Width = 150
        '
        'pic
        '
        Me.pic.HeaderText = "Image"
        Me.pic.MinimumWidth = 8
        Me.pic.Name = "pic"
        Me.pic.Visible = False
        Me.pic.Width = 150
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Swis721 BlkCn BT", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(18, 7)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(167, 43)
        Me.Label5.TabIndex = 9
        Me.Label5.Text = "Item Lists"
        '
        'SalesPanel
        '
        Me.SalesPanel.BackColor = System.Drawing.Color.White
        Me.SalesPanel.Controls.Add(Me.Label9)
        Me.SalesPanel.Controls.Add(Me.btnMonthly)
        Me.SalesPanel.Controls.Add(Me.btnWeekly)
        Me.SalesPanel.Controls.Add(Me.btnDaily)
        Me.SalesPanel.Controls.Add(Me.saleschart)
        Me.SalesPanel.Location = New System.Drawing.Point(192, 119)
        Me.SalesPanel.Name = "SalesPanel"
        Me.SalesPanel.Size = New System.Drawing.Size(1067, 530)
        Me.SalesPanel.TabIndex = 13
        Me.SalesPanel.Visible = False
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Impact", 20.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.ForeColor = System.Drawing.Color.Black
        Me.Label9.Location = New System.Drawing.Point(16, 19)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(208, 48)
        Me.Label9.TabIndex = 1
        Me.Label9.Text = "Sales Chart"
        '
        'btnMonthly
        '
        Me.btnMonthly.BackColor = System.Drawing.Color.DodgerBlue
        Me.btnMonthly.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnMonthly.Font = New System.Drawing.Font("Swis721 BlkCn BT", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnMonthly.ForeColor = System.Drawing.Color.White
        Me.btnMonthly.Location = New System.Drawing.Point(829, 250)
        Me.btnMonthly.Name = "btnMonthly"
        Me.btnMonthly.Size = New System.Drawing.Size(123, 42)
        Me.btnMonthly.TabIndex = 3
        Me.btnMonthly.Text = "Monthly"
        Me.btnMonthly.UseVisualStyleBackColor = False
        '
        'btnWeekly
        '
        Me.btnWeekly.BackColor = System.Drawing.Color.Orange
        Me.btnWeekly.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnWeekly.Font = New System.Drawing.Font("Swis721 BlkCn BT", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnWeekly.ForeColor = System.Drawing.Color.White
        Me.btnWeekly.Location = New System.Drawing.Point(829, 175)
        Me.btnWeekly.Name = "btnWeekly"
        Me.btnWeekly.Size = New System.Drawing.Size(123, 42)
        Me.btnWeekly.TabIndex = 2
        Me.btnWeekly.Text = "Weekly"
        Me.btnWeekly.UseVisualStyleBackColor = False
        '
        'btnDaily
        '
        Me.btnDaily.BackColor = System.Drawing.Color.Maroon
        Me.btnDaily.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDaily.Font = New System.Drawing.Font("Swis721 BlkCn BT", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDaily.ForeColor = System.Drawing.Color.White
        Me.btnDaily.Location = New System.Drawing.Point(829, 104)
        Me.btnDaily.Name = "btnDaily"
        Me.btnDaily.Size = New System.Drawing.Size(123, 42)
        Me.btnDaily.TabIndex = 1
        Me.btnDaily.Text = "Daily"
        Me.btnDaily.UseVisualStyleBackColor = False
        '
        'saleschart
        '
        ChartArea9.Name = "ChartArea1"
        Me.saleschart.ChartAreas.Add(ChartArea9)
        Legend9.Name = "Legend1"
        Me.saleschart.Legends.Add(Legend9)
        Me.saleschart.Location = New System.Drawing.Point(74, 88)
        Me.saleschart.Name = "saleschart"
        Series9.ChartArea = "ChartArea1"
        Series9.Legend = "Legend1"
        Series9.Name = "Series1"
        Me.saleschart.Series.Add(Series9)
        Me.saleschart.Size = New System.Drawing.Size(707, 416)
        Me.saleschart.TabIndex = 0
        '
        'ProductPanel
        '
        Me.ProductPanel.BackColor = System.Drawing.Color.White
        Me.ProductPanel.Controls.Add(Me.Button1)
        Me.ProductPanel.Controls.Add(Me.Label10)
        Me.ProductPanel.Controls.Add(Me.productchart)
        Me.ProductPanel.Location = New System.Drawing.Point(193, 106)
        Me.ProductPanel.Name = "ProductPanel"
        Me.ProductPanel.Size = New System.Drawing.Size(1067, 530)
        Me.ProductPanel.TabIndex = 14
        Me.ProductPanel.Visible = False
        '
        'Button1
        '
        Me.Button1.BackColor = System.Drawing.Color.DeepSkyBlue
        Me.Button1.Font = New System.Drawing.Font("Impact", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.Location = New System.Drawing.Point(922, 15)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(133, 46)
        Me.Button1.TabIndex = 2
        Me.Button1.Text = "Refresh"
        Me.Button1.UseVisualStyleBackColor = False
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Impact", 20.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.ForeColor = System.Drawing.Color.Black
        Me.Label10.Location = New System.Drawing.Point(16, 19)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(240, 48)
        Me.Label10.TabIndex = 1
        Me.Label10.Text = "Top Products "
        '
        'productchart
        '
        ChartArea10.Name = "ChartArea1"
        Me.productchart.ChartAreas.Add(ChartArea10)
        Legend10.Name = "Legend1"
        Me.productchart.Legends.Add(Legend10)
        Me.productchart.Location = New System.Drawing.Point(74, 88)
        Me.productchart.Name = "productchart"
        Series10.ChartArea = "ChartArea1"
        Series10.Legend = "Legend1"
        Series10.Name = "Series1"
        Me.productchart.Series.Add(Series10)
        Me.productchart.Size = New System.Drawing.Size(707, 416)
        Me.productchart.TabIndex = 0
        '
        'Transactionpanel
        '
        Me.Transactionpanel.BackColor = System.Drawing.Color.White
        Me.Transactionpanel.Controls.Add(Me.Button2)
        Me.Transactionpanel.Controls.Add(Me.TransactionTable)
        Me.Transactionpanel.Controls.Add(Me.Label11)
        Me.Transactionpanel.Location = New System.Drawing.Point(187, 122)
        Me.Transactionpanel.Name = "Transactionpanel"
        Me.Transactionpanel.Size = New System.Drawing.Size(1070, 536)
        Me.Transactionpanel.TabIndex = 15
        Me.Transactionpanel.Visible = False
        '
        'Button2
        '
        Me.Button2.BackColor = System.Drawing.Color.DeepSkyBlue
        Me.Button2.Font = New System.Drawing.Font("Impact", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button2.Location = New System.Drawing.Point(883, 13)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(169, 46)
        Me.Button2.TabIndex = 4
        Me.Button2.Text = "Refresh Table"
        Me.Button2.UseVisualStyleBackColor = False
        '
        'TransactionTable
        '
        DataGridViewCellStyle37.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle37.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TransactionTable.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle37
        Me.TransactionTable.BackgroundColor = System.Drawing.Color.White
        DataGridViewCellStyle38.Alignment = System.Windows.Forms.DataGridViewContentAlignment.BottomCenter
        DataGridViewCellStyle38.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle38.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle38.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle38.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle38.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle38.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.TransactionTable.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle38
        Me.TransactionTable.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.TransactionTable.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.namee, Me.pricee, Me.quantity, Me.dateOrder, Me.cash, Me.change, Me.total})
        DataGridViewCellStyle39.Alignment = System.Windows.Forms.DataGridViewContentAlignment.BottomCenter
        DataGridViewCellStyle39.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle39.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle39.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle39.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle39.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle39.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.TransactionTable.DefaultCellStyle = DataGridViewCellStyle39
        Me.TransactionTable.Location = New System.Drawing.Point(21, 77)
        Me.TransactionTable.Name = "TransactionTable"
        Me.TransactionTable.RowHeadersWidth = 62
        DataGridViewCellStyle40.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle40.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TransactionTable.RowsDefaultCellStyle = DataGridViewCellStyle40
        Me.TransactionTable.RowTemplate.Height = 28
        Me.TransactionTable.Size = New System.Drawing.Size(1031, 427)
        Me.TransactionTable.TabIndex = 3
        '
        'namee
        '
        Me.namee.HeaderText = "Item Name"
        Me.namee.MinimumWidth = 8
        Me.namee.Name = "namee"
        Me.namee.ReadOnly = True
        Me.namee.Width = 150
        '
        'pricee
        '
        Me.pricee.HeaderText = "Item Price"
        Me.pricee.MinimumWidth = 8
        Me.pricee.Name = "pricee"
        Me.pricee.ReadOnly = True
        Me.pricee.Width = 150
        '
        'quantity
        '
        Me.quantity.HeaderText = "Item Qty"
        Me.quantity.MinimumWidth = 8
        Me.quantity.Name = "quantity"
        Me.quantity.ReadOnly = True
        Me.quantity.Width = 150
        '
        'dateOrder
        '
        Me.dateOrder.HeaderText = "Date"
        Me.dateOrder.MinimumWidth = 8
        Me.dateOrder.Name = "dateOrder"
        Me.dateOrder.ReadOnly = True
        Me.dateOrder.Width = 150
        '
        'cash
        '
        Me.cash.HeaderText = "Cash Amount"
        Me.cash.MinimumWidth = 8
        Me.cash.Name = "cash"
        Me.cash.ReadOnly = True
        Me.cash.Width = 150
        '
        'change
        '
        Me.change.HeaderText = "Change Amount"
        Me.change.MinimumWidth = 8
        Me.change.Name = "change"
        Me.change.ReadOnly = True
        Me.change.Width = 150
        '
        'total
        '
        Me.total.HeaderText = "Total Price"
        Me.total.MinimumWidth = 8
        Me.total.Name = "total"
        Me.total.ReadOnly = True
        Me.total.Width = 150
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Impact", 20.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.ForeColor = System.Drawing.Color.Black
        Me.Label11.Location = New System.Drawing.Point(16, 19)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(235, 48)
        Me.Label11.TabIndex = 1
        Me.Label11.Text = "Transactions"
        '
        'Button3
        '
        Me.Button3.BackColor = System.Drawing.Color.DodgerBlue
        Me.Button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button3.Font = New System.Drawing.Font("Swis721 BlkCn BT", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button3.ForeColor = System.Drawing.Color.White
        Me.Button3.Location = New System.Drawing.Point(255, 427)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(226, 45)
        Me.Button3.TabIndex = 13
        Me.Button3.Text = "Refresh"
        Me.Button3.UseVisualStyleBackColor = False
        '
        'AdminPage
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(10.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1274, 661)
        Me.Controls.Add(Me.Transactionpanel)
        Me.Controls.Add(Me.ProductPanel)
        Me.Controls.Add(Me.SalesPanel)
        Me.Controls.Add(Me.ItemList)
        Me.Controls.Add(Me.ItemDetails)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "AdminPage"
        Me.ShowIcon = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "ADMIN"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.Panel1.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.ItemDetails.ResumeLayout(False)
        Me.ItemDetails.PerformLayout()
        CType(Me.ItemImg, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ItemList.ResumeLayout(False)
        Me.ItemList.PerformLayout()
        CType(Me.ItemTable, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SalesPanel.ResumeLayout(False)
        Me.SalesPanel.PerformLayout()
        CType(Me.saleschart, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ProductPanel.ResumeLayout(False)
        Me.ProductPanel.PerformLayout()
        CType(Me.productchart, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Transactionpanel.ResumeLayout(False)
        Me.Transactionpanel.PerformLayout()
        CType(Me.TransactionTable, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents ItemDetails As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents ItemImg As PictureBox
    Friend WithEvents ItemStock As TextBox
    Friend WithEvents ItemPrice As TextBox
    Friend WithEvents ItemName As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents UploadItem As Button
    Friend WithEvents ItemList As Panel
    Friend WithEvents Label5 As Label
    Friend WithEvents ItemTable As DataGridView
    Friend WithEvents updatebtn As Button
    Friend WithEvents HomePanel As Panel
    Friend WithEvents Label6 As Label
    Friend WithEvents cancelbtn As Button
    Friend WithEvents list As ComboBox
    Friend WithEvents Label7 As Label
    Friend WithEvents item As DataGridViewTextBoxColumn
    Friend WithEvents price As DataGridViewTextBoxColumn
    Friend WithEvents stock As DataGridViewTextBoxColumn
    Friend WithEvents caterogy As DataGridViewTextBoxColumn
    Friend WithEvents pic As DataGridViewTextBoxColumn
    Friend WithEvents Label8 As Label
    Friend WithEvents homebtn As Label
    Friend WithEvents SalesPanel As Panel
    Friend WithEvents saleschart As DataVisualization.Charting.Chart
    Friend WithEvents btnMonthly As Button
    Friend WithEvents btnWeekly As Button
    Friend WithEvents btnDaily As Button
    Friend WithEvents Label9 As Label
    Friend WithEvents out As Label
    Friend WithEvents productpage As Label
    Friend WithEvents ProductPanel As Panel
    Friend WithEvents Label10 As Label
    Friend WithEvents productchart As DataVisualization.Charting.Chart
    Friend WithEvents Button1 As Button
    Friend WithEvents transaction As Label
    Friend WithEvents Transactionpanel As Panel
    Friend WithEvents Label11 As Label
    Friend WithEvents TransactionTable As DataGridView
    Friend WithEvents namee As DataGridViewTextBoxColumn
    Friend WithEvents pricee As DataGridViewTextBoxColumn
    Friend WithEvents quantity As DataGridViewTextBoxColumn
    Friend WithEvents dateOrder As DataGridViewTextBoxColumn
    Friend WithEvents cash As DataGridViewTextBoxColumn
    Friend WithEvents change As DataGridViewTextBoxColumn
    Friend WithEvents total As DataGridViewTextBoxColumn
    Friend WithEvents Button2 As Button
    Friend WithEvents Button3 As Button
End Class
