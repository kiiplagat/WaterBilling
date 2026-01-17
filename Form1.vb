Imports System.Data
Imports System.Data.OleDb
Imports System.Windows.Forms

Public Class Form1

    ' Database connection to your Access file
    Dim con As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\Tech\Documents\maji.accdb;")

    ' Calculate button click event
    Private Sub btnCalculate_Click(sender As Object, e As EventArgs) Handles btnCalculate.Click
        ' Read values from textboxes
        Dim prev As Double = Val(txtPrev.Text)
        Dim curr As Double = Val(txtCurrent.Text)
        Dim units As Double = curr - prev
        Dim cost As Double = 0

        ' Calculate cost based on units consumed
        If units <= 4 Then
            cost = units * 10
        ElseIf units <= 6 Then
            cost = units * 20
        ElseIf units <= 10 Then
            cost = units * 15
        Else
            cost = units * 10
        End If

        Dim total As Double = cost + 200 ' Add fixed charges
        txtBill.Text = total.ToString("C") ' Display as currency

        ' Save record to Access database
        Try
            con.Open()
            Dim sql As String = "INSERT INTO Customers (CustomerNumber, CustomerName, PhoneNumber, Residence, PreviousReading, CurrentReading, UnitsConsumed, TotalBill) " &
                                "VALUES (@num, @name, @phone, @res, @prev, @curr, @units, @bill)"
            Dim cmd As New OleDbCommand(sql, con)

            cmd.Parameters.AddWithValue("@num", txtNumber.Text)
            cmd.Parameters.AddWithValue("@name", txtName.Text)
            cmd.Parameters.AddWithValue("@phone", txtPhone.Text)
            cmd.Parameters.AddWithValue("@res", txtResidence.Text)
            cmd.Parameters.AddWithValue("@prev", prev)
            cmd.Parameters.AddWithValue("@curr", curr)
            cmd.Parameters.AddWithValue("@units", units)
            cmd.Parameters.AddWithValue("@bill", total)

            cmd.ExecuteNonQuery()
            MessageBox.Show("✅ Record saved successfully!")

        Catch ex As Exception
            MessageBox.Show("❌ Error: " & ex.Message)
        Finally
            con.Close()
        End Try
    End Sub

    ' Exit button click event
    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class
