<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Me.img1 = New System.Windows.Forms.PictureBox()
        Me.img2 = New System.Windows.Forms.PictureBox()
        Me.img3 = New System.Windows.Forms.PictureBox()
        Me.img4 = New System.Windows.Forms.PictureBox()
        Me.Panel1.SuspendLayout()
        CType(Me.img1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.img2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.img3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.img4, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.AutoScroll = True
        Me.Panel1.Controls.Add(Me.img4)
        Me.Panel1.Controls.Add(Me.img3)
        Me.Panel1.Controls.Add(Me.img2)
        Me.Panel1.Controls.Add(Me.img1)
        Me.Panel1.Location = New System.Drawing.Point(13, 13)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(585, 637)
        Me.Panel1.TabIndex = 0
        '
        'img1
        '
        Me.img1.Location = New System.Drawing.Point(33, 34)
        Me.img1.Name = "img1"
        Me.img1.Size = New System.Drawing.Size(130, 171)
        Me.img1.TabIndex = 0
        Me.img1.TabStop = False
        '
        'img2
        '
        Me.img2.Location = New System.Drawing.Point(222, 34)
        Me.img2.Name = "img2"
        Me.img2.Size = New System.Drawing.Size(130, 171)
        Me.img2.TabIndex = 1
        Me.img2.TabStop = False
        '
        'img3
        '
        Me.img3.Location = New System.Drawing.Point(411, 34)
        Me.img3.Name = "img3"
        Me.img3.Size = New System.Drawing.Size(130, 171)
        Me.img3.TabIndex = 2
        Me.img3.TabStop = False
        '
        'img4
        '
        Me.img4.Location = New System.Drawing.Point(33, 257)
        Me.img4.Name = "img4"
        Me.img4.Size = New System.Drawing.Size(130, 171)
        Me.img4.TabIndex = 3
        Me.img4.TabStop = False
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1146, 662)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.Panel1.ResumeLayout(False)
        CType(Me.img1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.img2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.img3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.img4, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents img3 As PictureBox
    Friend WithEvents img2 As PictureBox
    Friend WithEvents img1 As PictureBox
    Friend WithEvents img4 As PictureBox
End Class
