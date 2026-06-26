<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Payment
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
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.displayuser = New System.Windows.Forms.Label()
        Me.backbtn = New System.Windows.Forms.Button()
        Me.compute = New System.Windows.Forms.Button()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.order3 = New System.Windows.Forms.Panel()
        Me.pricecompute3 = New System.Windows.Forms.Label()
        Me.quantity3 = New System.Windows.Forms.Label()
        Me.price3 = New System.Windows.Forms.Label()
        Me.product3 = New System.Windows.Forms.Label()
        Me.order2 = New System.Windows.Forms.Panel()
        Me.pricecompute2 = New System.Windows.Forms.Label()
        Me.quantity2 = New System.Windows.Forms.Label()
        Me.price2 = New System.Windows.Forms.Label()
        Me.product2 = New System.Windows.Forms.Label()
        Me.Panel6 = New System.Windows.Forms.Panel()
        Me.changecompute = New System.Windows.Forms.Label()
        Me.change = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.Panel5 = New System.Windows.Forms.Panel()
        Me.totalcompute = New System.Windows.Forms.Label()
        Me.total = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.order1 = New System.Windows.Forms.Panel()
        Me.pricecompute1 = New System.Windows.Forms.Label()
        Me.quantity1 = New System.Windows.Forms.Label()
        Me.price1 = New System.Windows.Forms.Label()
        Me.product1 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.cash = New System.Windows.Forms.TextBox()
        Me.nine = New System.Windows.Forms.Button()
        Me.eight = New System.Windows.Forms.Button()
        Me.seven = New System.Windows.Forms.Button()
        Me.six = New System.Windows.Forms.Button()
        Me.five = New System.Windows.Forms.Button()
        Me.four = New System.Windows.Forms.Button()
        Me.three = New System.Windows.Forms.Button()
        Me.two = New System.Windows.Forms.Button()
        Me.one = New System.Windows.Forms.Button()
        Me.delete = New System.Windows.Forms.Button()
        Me.zero = New System.Windows.Forms.Button()
        Me.clear = New System.Windows.Forms.Button()
        Me.pay = New System.Windows.Forms.Button()
        Me.receipt = New System.Drawing.Printing.PrintDocument()
        Me.PrintDialog1 = New System.Windows.Forms.PrintDialog()
        Me.Panel1.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.order3.SuspendLayout()
        Me.order2.SuspendLayout()
        Me.Panel6.SuspendLayout()
        Me.Panel5.SuspendLayout()
        Me.order1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.BlanchedAlmond
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Controls.Add(Me.displayuser)
        Me.Panel1.Controls.Add(Me.backbtn)
        Me.Panel1.Controls.Add(Me.compute)
        Me.Panel1.Controls.Add(Me.Panel3)
        Me.Panel1.Controls.Add(Me.Panel2)
        Me.Panel1.Controls.Add(Me.pay)
        Me.Panel1.Location = New System.Drawing.Point(13, 13)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1249, 636)
        Me.Panel1.TabIndex = 0
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Impact", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(1133, 151)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(38, 35)
        Me.Label2.TabIndex = 15
        Me.Label2.Text = "Id"
        Me.Label2.Visible = False
        '
        'displayuser
        '
        Me.displayuser.AutoSize = True
        Me.displayuser.Font = New System.Drawing.Font("Impact", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.displayuser.Location = New System.Drawing.Point(1133, 100)
        Me.displayuser.Name = "displayuser"
        Me.displayuser.Size = New System.Drawing.Size(67, 35)
        Me.displayuser.TabIndex = 10
        Me.displayuser.Text = "user"
        Me.displayuser.Visible = False
        '
        'backbtn
        '
        Me.backbtn.BackColor = System.Drawing.Color.White
        Me.backbtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.backbtn.Font = New System.Drawing.Font("Impact", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.backbtn.ForeColor = System.Drawing.Color.Black
        Me.backbtn.Location = New System.Drawing.Point(1139, 3)
        Me.backbtn.Name = "backbtn"
        Me.backbtn.Size = New System.Drawing.Size(107, 48)
        Me.backbtn.TabIndex = 14
        Me.backbtn.Text = "Back"
        Me.backbtn.UseVisualStyleBackColor = False
        '
        'compute
        '
        Me.compute.BackColor = System.Drawing.Color.MediumSeaGreen
        Me.compute.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.compute.Font = New System.Drawing.Font("Impact", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.compute.ForeColor = System.Drawing.Color.White
        Me.compute.Location = New System.Drawing.Point(157, 550)
        Me.compute.Name = "compute"
        Me.compute.Size = New System.Drawing.Size(202, 56)
        Me.compute.TabIndex = 8
        Me.compute.Text = "Pay"
        Me.compute.UseVisualStyleBackColor = False
        '
        'Panel3
        '
        Me.Panel3.BackColor = System.Drawing.Color.Maroon
        Me.Panel3.Controls.Add(Me.order3)
        Me.Panel3.Controls.Add(Me.order2)
        Me.Panel3.Controls.Add(Me.Panel6)
        Me.Panel3.Controls.Add(Me.Panel5)
        Me.Panel3.Controls.Add(Me.order1)
        Me.Panel3.Controls.Add(Me.Label1)
        Me.Panel3.Location = New System.Drawing.Point(606, 41)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(486, 565)
        Me.Panel3.TabIndex = 7
        '
        'order3
        '
        Me.order3.BackColor = System.Drawing.Color.White
        Me.order3.Controls.Add(Me.pricecompute3)
        Me.order3.Controls.Add(Me.quantity3)
        Me.order3.Controls.Add(Me.price3)
        Me.order3.Controls.Add(Me.product3)
        Me.order3.Location = New System.Drawing.Point(33, 275)
        Me.order3.Name = "order3"
        Me.order3.Size = New System.Drawing.Size(424, 60)
        Me.order3.TabIndex = 13
        Me.order3.Visible = False
        '
        'pricecompute3
        '
        Me.pricecompute3.AutoSize = True
        Me.pricecompute3.Font = New System.Drawing.Font("Impact", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pricecompute3.Location = New System.Drawing.Point(175, 13)
        Me.pricecompute3.Name = "pricecompute3"
        Me.pricecompute3.Size = New System.Drawing.Size(74, 35)
        Me.pricecompute3.TabIndex = 9
        Me.pricecompute3.Text = "Price"
        Me.pricecompute3.Visible = False
        '
        'quantity3
        '
        Me.quantity3.AutoSize = True
        Me.quantity3.Font = New System.Drawing.Font("Impact", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.quantity3.Location = New System.Drawing.Point(313, 13)
        Me.quantity3.Name = "quantity3"
        Me.quantity3.Size = New System.Drawing.Size(113, 35)
        Me.quantity3.TabIndex = 8
        Me.quantity3.Text = "Quantity"
        '
        'price3
        '
        Me.price3.AutoSize = True
        Me.price3.Font = New System.Drawing.Font("Impact", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.price3.Location = New System.Drawing.Point(173, 13)
        Me.price3.Name = "price3"
        Me.price3.Size = New System.Drawing.Size(74, 35)
        Me.price3.TabIndex = 7
        Me.price3.Text = "Price"
        '
        'product3
        '
        Me.product3.AutoSize = True
        Me.product3.Font = New System.Drawing.Font("Impact", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.product3.Location = New System.Drawing.Point(16, 13)
        Me.product3.Name = "product3"
        Me.product3.Size = New System.Drawing.Size(106, 35)
        Me.product3.TabIndex = 6
        Me.product3.Text = "Product"
        '
        'order2
        '
        Me.order2.BackColor = System.Drawing.Color.White
        Me.order2.Controls.Add(Me.pricecompute2)
        Me.order2.Controls.Add(Me.quantity2)
        Me.order2.Controls.Add(Me.price2)
        Me.order2.Controls.Add(Me.product2)
        Me.order2.Location = New System.Drawing.Point(33, 186)
        Me.order2.Name = "order2"
        Me.order2.Size = New System.Drawing.Size(424, 60)
        Me.order2.TabIndex = 13
        Me.order2.Visible = False
        '
        'pricecompute2
        '
        Me.pricecompute2.AutoSize = True
        Me.pricecompute2.Font = New System.Drawing.Font("Impact", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pricecompute2.Location = New System.Drawing.Point(175, 13)
        Me.pricecompute2.Name = "pricecompute2"
        Me.pricecompute2.Size = New System.Drawing.Size(74, 35)
        Me.pricecompute2.TabIndex = 9
        Me.pricecompute2.Text = "Price"
        Me.pricecompute2.Visible = False
        '
        'quantity2
        '
        Me.quantity2.AutoSize = True
        Me.quantity2.Font = New System.Drawing.Font("Impact", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.quantity2.Location = New System.Drawing.Point(313, 13)
        Me.quantity2.Name = "quantity2"
        Me.quantity2.Size = New System.Drawing.Size(113, 35)
        Me.quantity2.TabIndex = 8
        Me.quantity2.Text = "Quantity"
        '
        'price2
        '
        Me.price2.AutoSize = True
        Me.price2.Font = New System.Drawing.Font("Impact", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.price2.Location = New System.Drawing.Point(173, 13)
        Me.price2.Name = "price2"
        Me.price2.Size = New System.Drawing.Size(74, 35)
        Me.price2.TabIndex = 7
        Me.price2.Text = "Price"
        '
        'product2
        '
        Me.product2.AutoSize = True
        Me.product2.Font = New System.Drawing.Font("Impact", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.product2.Location = New System.Drawing.Point(16, 13)
        Me.product2.Name = "product2"
        Me.product2.Size = New System.Drawing.Size(106, 35)
        Me.product2.TabIndex = 6
        Me.product2.Text = "Product"
        '
        'Panel6
        '
        Me.Panel6.BackColor = System.Drawing.Color.White
        Me.Panel6.Controls.Add(Me.changecompute)
        Me.Panel6.Controls.Add(Me.change)
        Me.Panel6.Controls.Add(Me.Label12)
        Me.Panel6.Location = New System.Drawing.Point(33, 483)
        Me.Panel6.Name = "Panel6"
        Me.Panel6.Size = New System.Drawing.Size(424, 60)
        Me.Panel6.TabIndex = 10
        '
        'changecompute
        '
        Me.changecompute.AutoSize = True
        Me.changecompute.Font = New System.Drawing.Font("Impact", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.changecompute.Location = New System.Drawing.Point(272, 13)
        Me.changecompute.Name = "changecompute"
        Me.changecompute.Size = New System.Drawing.Size(82, 39)
        Me.changecompute.TabIndex = 8
        Me.changecompute.Text = "Total"
        Me.changecompute.Visible = False
        '
        'change
        '
        Me.change.AutoSize = True
        Me.change.Font = New System.Drawing.Font("Impact", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.change.Location = New System.Drawing.Point(184, 13)
        Me.change.Name = "change"
        Me.change.Size = New System.Drawing.Size(82, 39)
        Me.change.TabIndex = 7
        Me.change.Text = "Total"
        Me.change.Visible = False
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Impact", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.Location = New System.Drawing.Point(16, 13)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(124, 39)
        Me.Label12.TabIndex = 6
        Me.Label12.Text = "Change:"
        '
        'Panel5
        '
        Me.Panel5.BackColor = System.Drawing.Color.White
        Me.Panel5.Controls.Add(Me.totalcompute)
        Me.Panel5.Controls.Add(Me.total)
        Me.Panel5.Controls.Add(Me.Label13)
        Me.Panel5.Location = New System.Drawing.Point(33, 402)
        Me.Panel5.Name = "Panel5"
        Me.Panel5.Size = New System.Drawing.Size(424, 60)
        Me.Panel5.TabIndex = 9
        '
        'totalcompute
        '
        Me.totalcompute.AutoSize = True
        Me.totalcompute.Font = New System.Drawing.Font("Impact", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.totalcompute.Location = New System.Drawing.Point(272, 13)
        Me.totalcompute.Name = "totalcompute"
        Me.totalcompute.Size = New System.Drawing.Size(82, 39)
        Me.totalcompute.TabIndex = 8
        Me.totalcompute.Text = "Total"
        Me.totalcompute.Visible = False
        '
        'total
        '
        Me.total.AutoSize = True
        Me.total.Font = New System.Drawing.Font("Impact", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.total.Location = New System.Drawing.Point(184, 13)
        Me.total.Name = "total"
        Me.total.Size = New System.Drawing.Size(82, 39)
        Me.total.TabIndex = 7
        Me.total.Text = "Total"
        Me.total.Visible = False
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Impact", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.Location = New System.Drawing.Point(16, 13)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(88, 39)
        Me.Label13.TabIndex = 6
        Me.Label13.Text = "Total:"
        '
        'order1
        '
        Me.order1.BackColor = System.Drawing.Color.White
        Me.order1.Controls.Add(Me.pricecompute1)
        Me.order1.Controls.Add(Me.quantity1)
        Me.order1.Controls.Add(Me.price1)
        Me.order1.Controls.Add(Me.product1)
        Me.order1.Location = New System.Drawing.Point(33, 97)
        Me.order1.Name = "order1"
        Me.order1.Size = New System.Drawing.Size(424, 60)
        Me.order1.TabIndex = 12
        Me.order1.Visible = False
        '
        'pricecompute1
        '
        Me.pricecompute1.AutoSize = True
        Me.pricecompute1.Font = New System.Drawing.Font("Impact", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pricecompute1.Location = New System.Drawing.Point(175, 13)
        Me.pricecompute1.Name = "pricecompute1"
        Me.pricecompute1.Size = New System.Drawing.Size(74, 35)
        Me.pricecompute1.TabIndex = 9
        Me.pricecompute1.Text = "Price"
        Me.pricecompute1.Visible = False
        '
        'quantity1
        '
        Me.quantity1.AutoSize = True
        Me.quantity1.Font = New System.Drawing.Font("Impact", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.quantity1.Location = New System.Drawing.Point(313, 13)
        Me.quantity1.Name = "quantity1"
        Me.quantity1.Size = New System.Drawing.Size(113, 35)
        Me.quantity1.TabIndex = 8
        Me.quantity1.Text = "Quantity"
        '
        'price1
        '
        Me.price1.AutoSize = True
        Me.price1.Font = New System.Drawing.Font("Impact", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.price1.Location = New System.Drawing.Point(173, 13)
        Me.price1.Name = "price1"
        Me.price1.Size = New System.Drawing.Size(74, 35)
        Me.price1.TabIndex = 7
        Me.price1.Text = "Price"
        '
        'product1
        '
        Me.product1.AutoSize = True
        Me.product1.Font = New System.Drawing.Font("Impact", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.product1.Location = New System.Drawing.Point(16, 13)
        Me.product1.Name = "product1"
        Me.product1.Size = New System.Drawing.Size(106, 35)
        Me.product1.TabIndex = 6
        Me.product1.Text = "Product"
        '
        'Label1
        '
        Me.Label1.BackColor = System.Drawing.Color.DeepSkyBlue
        Me.Label1.Font = New System.Drawing.Font("Impact", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(33, 14)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(424, 46)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Items Order"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.White
        Me.Panel2.Controls.Add(Me.Label11)
        Me.Panel2.Controls.Add(Me.cash)
        Me.Panel2.Controls.Add(Me.nine)
        Me.Panel2.Controls.Add(Me.eight)
        Me.Panel2.Controls.Add(Me.seven)
        Me.Panel2.Controls.Add(Me.six)
        Me.Panel2.Controls.Add(Me.five)
        Me.Panel2.Controls.Add(Me.four)
        Me.Panel2.Controls.Add(Me.three)
        Me.Panel2.Controls.Add(Me.two)
        Me.Panel2.Controls.Add(Me.one)
        Me.Panel2.Controls.Add(Me.delete)
        Me.Panel2.Controls.Add(Me.zero)
        Me.Panel2.Controls.Add(Me.clear)
        Me.Panel2.Location = New System.Drawing.Point(157, 41)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(427, 503)
        Me.Panel2.TabIndex = 6
        '
        'Label11
        '
        Me.Label11.BackColor = System.Drawing.Color.Maroon
        Me.Label11.Font = New System.Drawing.Font("Impact", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.ForeColor = System.Drawing.Color.White
        Me.Label11.Location = New System.Drawing.Point(13, 14)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(400, 46)
        Me.Label11.TabIndex = 13
        Me.Label11.Text = "Payment"
        Me.Label11.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cash
        '
        Me.cash.BackColor = System.Drawing.Color.White
        Me.cash.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cash.Location = New System.Drawing.Point(80, 97)
        Me.cash.Multiline = True
        Me.cash.Name = "cash"
        Me.cash.ReadOnly = True
        Me.cash.Size = New System.Drawing.Size(264, 39)
        Me.cash.TabIndex = 12
        Me.cash.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'nine
        '
        Me.nine.BackColor = System.Drawing.Color.White
        Me.nine.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.nine.Font = New System.Drawing.Font("Impact", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.nine.ForeColor = System.Drawing.Color.Black
        Me.nine.Location = New System.Drawing.Point(276, 153)
        Me.nine.Name = "nine"
        Me.nine.Size = New System.Drawing.Size(69, 58)
        Me.nine.TabIndex = 11
        Me.nine.Text = "9"
        Me.nine.UseVisualStyleBackColor = False
        '
        'eight
        '
        Me.eight.BackColor = System.Drawing.Color.White
        Me.eight.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.eight.Font = New System.Drawing.Font("Impact", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.eight.ForeColor = System.Drawing.Color.Black
        Me.eight.Location = New System.Drawing.Point(178, 153)
        Me.eight.Name = "eight"
        Me.eight.Size = New System.Drawing.Size(69, 58)
        Me.eight.TabIndex = 10
        Me.eight.Text = "8"
        Me.eight.UseVisualStyleBackColor = False
        '
        'seven
        '
        Me.seven.BackColor = System.Drawing.Color.White
        Me.seven.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.seven.Font = New System.Drawing.Font("Impact", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.seven.ForeColor = System.Drawing.Color.Black
        Me.seven.Location = New System.Drawing.Point(81, 154)
        Me.seven.Name = "seven"
        Me.seven.Size = New System.Drawing.Size(69, 58)
        Me.seven.TabIndex = 9
        Me.seven.Text = "7"
        Me.seven.UseVisualStyleBackColor = False
        '
        'six
        '
        Me.six.BackColor = System.Drawing.Color.White
        Me.six.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.six.Font = New System.Drawing.Font("Impact", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.six.ForeColor = System.Drawing.Color.Black
        Me.six.Location = New System.Drawing.Point(276, 233)
        Me.six.Name = "six"
        Me.six.Size = New System.Drawing.Size(69, 58)
        Me.six.TabIndex = 8
        Me.six.Text = "6"
        Me.six.UseVisualStyleBackColor = False
        '
        'five
        '
        Me.five.BackColor = System.Drawing.Color.White
        Me.five.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.five.Font = New System.Drawing.Font("Impact", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.five.ForeColor = System.Drawing.Color.Black
        Me.five.Location = New System.Drawing.Point(178, 233)
        Me.five.Name = "five"
        Me.five.Size = New System.Drawing.Size(69, 58)
        Me.five.TabIndex = 7
        Me.five.Text = "5"
        Me.five.UseVisualStyleBackColor = False
        '
        'four
        '
        Me.four.BackColor = System.Drawing.Color.White
        Me.four.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.four.Font = New System.Drawing.Font("Impact", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.four.ForeColor = System.Drawing.Color.Black
        Me.four.Location = New System.Drawing.Point(81, 233)
        Me.four.Name = "four"
        Me.four.Size = New System.Drawing.Size(69, 58)
        Me.four.TabIndex = 6
        Me.four.Text = "4"
        Me.four.UseVisualStyleBackColor = False
        '
        'three
        '
        Me.three.BackColor = System.Drawing.Color.White
        Me.three.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.three.Font = New System.Drawing.Font("Impact", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.three.ForeColor = System.Drawing.Color.Black
        Me.three.Location = New System.Drawing.Point(276, 311)
        Me.three.Name = "three"
        Me.three.Size = New System.Drawing.Size(69, 58)
        Me.three.TabIndex = 5
        Me.three.Text = "3"
        Me.three.UseVisualStyleBackColor = False
        '
        'two
        '
        Me.two.BackColor = System.Drawing.Color.White
        Me.two.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.two.Font = New System.Drawing.Font("Impact", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.two.ForeColor = System.Drawing.Color.Black
        Me.two.Location = New System.Drawing.Point(178, 311)
        Me.two.Name = "two"
        Me.two.Size = New System.Drawing.Size(69, 58)
        Me.two.TabIndex = 4
        Me.two.Text = "2"
        Me.two.UseVisualStyleBackColor = False
        '
        'one
        '
        Me.one.BackColor = System.Drawing.Color.White
        Me.one.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.one.Font = New System.Drawing.Font("Impact", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.one.ForeColor = System.Drawing.Color.Black
        Me.one.Location = New System.Drawing.Point(81, 311)
        Me.one.Name = "one"
        Me.one.Size = New System.Drawing.Size(69, 58)
        Me.one.TabIndex = 3
        Me.one.Text = "1"
        Me.one.UseVisualStyleBackColor = False
        '
        'delete
        '
        Me.delete.BackColor = System.Drawing.Color.White
        Me.delete.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.delete.Font = New System.Drawing.Font("Impact", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.delete.ForeColor = System.Drawing.Color.Black
        Me.delete.Location = New System.Drawing.Point(276, 389)
        Me.delete.Name = "delete"
        Me.delete.Size = New System.Drawing.Size(69, 58)
        Me.delete.TabIndex = 2
        Me.delete.Text = "X"
        Me.delete.UseVisualStyleBackColor = False
        '
        'zero
        '
        Me.zero.BackColor = System.Drawing.Color.White
        Me.zero.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.zero.Font = New System.Drawing.Font("Impact", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.zero.ForeColor = System.Drawing.Color.Black
        Me.zero.Location = New System.Drawing.Point(178, 389)
        Me.zero.Name = "zero"
        Me.zero.Size = New System.Drawing.Size(69, 58)
        Me.zero.TabIndex = 1
        Me.zero.Text = "0"
        Me.zero.UseVisualStyleBackColor = False
        '
        'clear
        '
        Me.clear.BackColor = System.Drawing.Color.White
        Me.clear.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.clear.Font = New System.Drawing.Font("Impact", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.clear.ForeColor = System.Drawing.Color.Black
        Me.clear.Location = New System.Drawing.Point(81, 389)
        Me.clear.Name = "clear"
        Me.clear.Size = New System.Drawing.Size(69, 58)
        Me.clear.TabIndex = 0
        Me.clear.Text = "C"
        Me.clear.UseVisualStyleBackColor = False
        '
        'pay
        '
        Me.pay.BackColor = System.Drawing.Color.DeepSkyBlue
        Me.pay.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.pay.Font = New System.Drawing.Font("Impact", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pay.ForeColor = System.Drawing.Color.White
        Me.pay.Location = New System.Drawing.Point(382, 550)
        Me.pay.Name = "pay"
        Me.pay.Size = New System.Drawing.Size(202, 56)
        Me.pay.TabIndex = 5
        Me.pay.Text = "Print"
        Me.pay.UseVisualStyleBackColor = False
        '
        'receipt
        '
        '
        'PrintDialog1
        '
        Me.PrintDialog1.UseEXDialog = True
        '
        'Payment
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(10.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Maroon
        Me.ClientSize = New System.Drawing.Size(1274, 661)
        Me.Controls.Add(Me.Panel1)
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "Payment"
        Me.ShowIcon = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Payment"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.Panel3.ResumeLayout(False)
        Me.order3.ResumeLayout(False)
        Me.order3.PerformLayout()
        Me.order2.ResumeLayout(False)
        Me.order2.PerformLayout()
        Me.Panel6.ResumeLayout(False)
        Me.Panel6.PerformLayout()
        Me.Panel5.ResumeLayout(False)
        Me.Panel5.PerformLayout()
        Me.order1.ResumeLayout(False)
        Me.order1.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Panel6 As Panel
    Friend WithEvents change As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents Panel5 As Panel
    Friend WithEvents total As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents order1 As Panel
    Friend WithEvents quantity1 As Label
    Friend WithEvents price1 As Label
    Friend WithEvents product1 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Label11 As Label
    Friend WithEvents cash As TextBox
    Friend WithEvents nine As Button
    Friend WithEvents eight As Button
    Friend WithEvents seven As Button
    Friend WithEvents six As Button
    Friend WithEvents five As Button
    Friend WithEvents four As Button
    Friend WithEvents three As Button
    Friend WithEvents two As Button
    Friend WithEvents one As Button
    Friend WithEvents delete As Button
    Friend WithEvents zero As Button
    Friend WithEvents clear As Button
    Friend WithEvents pay As Button
    Friend WithEvents order3 As Panel
    Friend WithEvents quantity3 As Label
    Friend WithEvents price3 As Label
    Friend WithEvents product3 As Label
    Friend WithEvents order2 As Panel
    Friend WithEvents quantity2 As Label
    Friend WithEvents price2 As Label
    Friend WithEvents product2 As Label
    Friend WithEvents pricecompute3 As Label
    Friend WithEvents pricecompute2 As Label
    Friend WithEvents pricecompute1 As Label
    Friend WithEvents totalcompute As Label
    Friend WithEvents compute As Button
    Friend WithEvents receipt As Printing.PrintDocument
    Friend WithEvents PrintDialog1 As PrintDialog
    Friend WithEvents changecompute As Label
    Friend WithEvents backbtn As Button
    Friend WithEvents displayuser As Label
    Friend WithEvents Label2 As Label
End Class
