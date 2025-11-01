Imports EmployeeManagement.Application
Imports MediatR

Public Class Main
    Inherits Form

    Private ReadOnly _mediator As IMediator

    Public Sub New(mediator As IMediator)
        InitializeComponent()
        _mediator = mediator
    End Sub

    Private Async Sub btnCreate_Click(sender As Object, e As EventArgs) Handles btnCreate.Click
        Try
            Dim salaryValue As Decimal
            If Not Decimal.TryParse(txtSalary.Text, salaryValue) Then
                MessageBox.Show("Invalid salary.")
                Return
            End If
            Dim command = New CreateEmployeeCommand With {
                .FullName = txtName.Text,
                .HireDate = dtpHireDate.Value,
                .JobTitle = txtJobTitle.Text,
                .Salary = salaryValue,
                .Department = txtDepartment.Text
            }
            Dim result = Await _mediator.Send(command)
            If result Then
                MessageBox.Show("Employee created successfully.")
                Await LoadAllEmployees()
                ClearInputs()
            Else
                MessageBox.Show("Failed to create employee.")
            End If
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Sub

    Private Async Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Try
            Dim id As Integer
            If Not Integer.TryParse(txtId.Text, id) Then
                MessageBox.Show("Invalid ID.")
                Return
            End If
            Dim salaryValue As Decimal
            If Not Decimal.TryParse(txtSalary.Text, salaryValue) Then
                MessageBox.Show("Invalid salary.")
                Return
            End If
            Dim cmd = New UpdateEmployeeCommand With {
                .Id = id,
                .FullName = txtName.Text,
                .HireDate = dtpHireDate.Value,
                .JobTitle = txtJobTitle.Text,
                .Salary = salaryValue,
                .Department = txtDepartment.Text
            }
            Dim result = Await _mediator.Send(cmd)
            If result Then
                MessageBox.Show("Employee updated.")
                Await LoadAllEmployees()
            Else
                MessageBox.Show("Employee not updated.")
            End If
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Sub

    Private Async Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Try
            Dim id As Integer
            If Not Integer.TryParse(txtId.Text, id) Then
                MessageBox.Show("Invalid ID.")
                Return
            End If
            If MessageBox.Show("Delete employee?", "Confirm", MessageBoxButtons.YesNo) = DialogResult.Yes Then
                Dim cmd = New DeleteEmployeeCommand With {.Id = id}
                Dim result = Await _mediator.Send(cmd)
                If result Then
                    MessageBox.Show("Employee deleted.")
                    Await LoadAllEmployees()
                    ClearInputs()
                Else
                    MessageBox.Show("Employee not deleted.")
                End If
            End If
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Sub

    Private Async Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Try
            Dim q = txtSearch.Text
            Dim id As Integer
            If Integer.TryParse(q, id) Then
                Dim emp = Await _mediator.Send(New GetEmployeeByIdQuery(id))
                dgvEmployees.DataSource = If(emp Is Nothing, New List(Of Object)(), New List(Of Object) From {emp})
            Else
                Dim list = Await _mediator.Send(New SearchEmployeesQuery With {.Query = q})
                dgvEmployees.DataSource = list
            End If
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Sub

    Private Async Sub btnLoadAll_Click(sender As Object, e As EventArgs) Handles btnLoadAll.Click
        Try
            Await LoadAllEmployees()
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearInputs()
    End Sub

    Private Async Function LoadAllEmployees() As Task
        Dim list = Await _mediator.Send(New GetAllEmployeesQuery())
        dgvEmployees.DataSource = list
    End Function

    Private Sub ClearInputs()
        txtId.Clear()
        txtName.Clear()
        txtJobTitle.Clear()
        txtSalary.Clear()
        txtDepartment.Clear()
        txtSearch.Clear()
        dtpHireDate.Value = DateTime.Now
    End Sub

    Private Sub dgvEmployees_SelectionChanged(sender As Object, e As EventArgs) Handles dgvEmployees.SelectionChanged
        If dgvEmployees.CurrentRow Is Nothing Then Return
        Dim emp = TryCast(dgvEmployees.CurrentRow.DataBoundItem, EmployeeManagement.Domain.Employee)
        If emp Is Nothing Then Return
        txtId.Text = emp.Id.ToString()
        txtName.Text = emp.FullName
        dtpHireDate.Value = emp.HireDate
        txtJobTitle.Text = emp.JobTitle
        txtSalary.Text = emp.Salary.ToString()
        txtDepartment.Text = emp.Department
    End Sub
End Class