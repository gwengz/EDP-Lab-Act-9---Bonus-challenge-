Imports System.Linq

Public Class Form1

    ' User will enter a name and required to enter their 3 subject's grade
    Public Class Student
        Public Property Name As String
        Public Property Average As Double
    End Class

    Private students As New List(Of Student)

    Private Sub btnAverage_Click(sender As Object, e As EventArgs) Handles btnAverage.Click
        If String.IsNullOrWhiteSpace(txtName.Text) OrElse
           Not IsNumeric(txtGrade1.Text) OrElse
           Not IsNumeric(txtGrade2.Text) OrElse
           Not IsNumeric(txtGrade3.Text) Then
            MessageBox.Show("Please enter valid name and grades.")
            Return
        End If

        Dim name As String = txtName.Text
        Dim g1 As Integer = Convert.ToInt32(txtGrade1.Text)
        Dim g2 As Integer = Convert.ToInt32(txtGrade2.Text)
        Dim g3 As Integer = Convert.ToInt32(txtGrade3.Text)

        ' LINQ Method 1 - AVERAGE: Calculate average using .Average()
        Dim grades = New List(Of Integer) From {g1, g2, g3}
        Dim avg = grades.Average()

        students.Add(New Student With {.Name = name, .Average = avg})

        ' result
        lstResults.Items.Add($"{name} - Avg: {avg:F2}")

        txtName.Clear()
        txtGrade1.Clear()
        txtGrade2.Clear()
        txtGrade3.Clear()
    End Sub

    Private Sub btnSort_Click(sender As Object, e As EventArgs) Handles btnSort.Click
        ' LINQ Method 2 - ORDERBY: Sort by names alphabetically
        Dim sortedStudents = students.OrderBy(Function(s) s.Name)

        lstResults.Items.Clear()
        For Each s In sortedStudents
            lstResults.Items.Add($" {s.Name} - Avg: {s.Average:F2}")
        Next
    End Sub

End Class
