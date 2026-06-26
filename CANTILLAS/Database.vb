Imports MySql.Data.MySqlClient
Module Database
    Public conn As MySqlConnection
    Public cm As MySqlCommand
    Sub connection()
        Try
            conn = New MySqlConnection("server=localhost;username=root;password=;database=Cantillas")
            conn.Open()
        Catch ex As Exception
        End Try
    End Sub
End Module
