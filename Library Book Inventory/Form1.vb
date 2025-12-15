
Imports MySql.Data.MySqlClient

Public Class Form1
    Dim conn As MySqlConnection
    Dim COMMAND As MySqlCommand

    Private Sub btnConnect_Click(sender As Object, e As EventArgs) Handles btnConnect.Click
        conn = New MySqlConnection
        conn.ConnectionString = "server=localhost; userid=root; password=root; database=librarydb;"

        Try
            conn.Open()
            MessageBox.Show("Connected")
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            conn.Close()
        End Try
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Dim query As String = "INSERT INTO library_tbl (Title, Author, Category) VALUES (@Title, @Author, @Category)"
        Try
            Using conn As New MySqlConnection("server=localhost; userid=root; password=root; database=librarydb;")
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@Title", txtTitle.Text)
                    cmd.Parameters.AddWithValue("@Author", txtAuthor.Text)
                    cmd.Parameters.AddWithValue("@Category", txtCategory.Text)
                    cmd.Parameters.AddWithValue("@isAvailable", If(chkAvailable.Checked, 1, 0))
                    cmd.ExecuteNonQuery()
                    MessageBox.Show("Record insert successfully!")
                    txtTitle.Clear()
                    txtAuthor.Clear()
                    txtCategory.Clear()
                    chkAvailable.Checked = True
                End Using
            End Using
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnLoad_Click(sender As Object, e As EventArgs) Handles btnLoad.Click
        Dim query As String = "SELECT * FROM librarydb.library_tbl WHERE is_deleted=0;"
        Try
            Using conn As New MySqlConnection("server=localhost; userid=root; password=root; database=librarydb;")
                Dim adapter As New MySqlDataAdapter(query, conn)
                Dim table As New DataTable() 
                adapter.Fill(table)
                DataGridView1.DataSource = table
                DataGridView1.Columns("id").Visible = False
                DataGridView1.Columns("is_deleted").Visible = False
            End Using
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        If e.RowIndex >= 0 Then
            Dim selectedRow As DataGridViewRow = DataGridView1.Rows(e.RowIndex)
            txtTitle.Text = selectedRow.Cells("Title").Value.ToString()
            txtAuthor.Text = selectedRow.Cells("Author").Value.ToString()
            txtCategory.Text = selectedRow.Cells("Category").Value.ToString()
            Dim avail As Integer = Convert.ToInt32(selectedRow.Cells("Availability").Value)
            chkAvailable.Checked = (avail = 1)

            txtID.Text = selectedRow.Cells("id").Value.ToString()
        End If
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Dim query As String = "UPDATE `librarydb`.`library_tbl` 
                                SET `Title` = @Title, 
                                `Author` = @Author, 
                                `Category` = @Category 
                                WHERE (`id` = @id);"
        Try
            Using conn As New MySqlConnection("server=localhost; userid=root; password=root; database=librarydb;")
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("id", CInt(txtID.Text))
                    cmd.Parameters.AddWithValue("Title", txtTitle.Text)
                    cmd.Parameters.AddWithValue("Author", txtAuthor.Text)
                    cmd.Parameters.AddWithValue("Category", txtCategory.Text)
                    cmd.Parameters.AddWithValue("@isAvailable", If(chkAvailable.Checked, 1, 0))
                    cmd.ExecuteNonQuery()
                    MessageBox.Show("Record updated successfully!")
                    txtTitle.Clear()
                    txtAuthor.Clear()
                    txtCategory.Clear()
                    chkAvailable.Checked = True
                End Using
            End Using
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Dim query As String = "UPDATE `librarydb`.`library_tbl` 
                                SET `is_deleted` = 1 
                                WHERE (`id` = @id);"

        Try
            Using conn As New MySqlConnection("server=localhost; userid=root; password=root; database=librarydb;")
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("id", CInt(txtID.Text))
                    cmd.ExecuteNonQuery()
                    MessageBox.Show("Record deleted successfully!")
                    txtTitle.Clear()
                    txtAuthor.Clear()
                    txtCategory.Clear()
                    chkAvailable.Checked = True
                End Using
            End Using
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
End Class