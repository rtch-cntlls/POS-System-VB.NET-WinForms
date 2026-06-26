Imports MySql.Data.MySqlClient
Imports System.IO

Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Database.connection()

            Dim countQuery As String = "SELECT COUNT(*) FROM item"
            Using countCommand As New MySqlCommand(countQuery, Database.conn)
                Dim rowCount As Integer = Convert.ToInt32(countCommand.ExecuteScalar())

                Dim selectItem As String = "SELECT ItemName, Price, Stock, Image FROM item ORDER BY ItemName ASC"
                Using command As New MySqlCommand(selectItem, Database.conn)
                    Using reader As MySqlDataReader = command.ExecuteReader()
                        Dim pictureBoxList As New List(Of PictureBox) From {img1, img2, img3, img4}
                        Dim i As Integer = 0

                        While reader.Read() AndAlso i < pictureBoxList.Count
                            Dim imgBytes As Byte() = CType(reader("Image"), Byte())
                            Using ms As New MemoryStream(imgBytes)
                                pictureBoxList(i).Image = Image.FromStream(ms)
                            End Using
                            pictureBoxList(i).SizeMode = PictureBoxSizeMode.StretchImage
                            i += 1
                        End While
                    End Using
                End Using
            End Using

            Database.conn.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub
End Class
