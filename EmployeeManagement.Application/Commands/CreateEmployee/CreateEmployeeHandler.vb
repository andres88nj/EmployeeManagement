Imports System.Threading
Imports EmployeeManagement.Domain
Imports MediatR

Public Class CreateEmployeeHandler
    Implements IRequestHandler(Of CreateEmployeeCommand, Boolean)

    Private ReadOnly _repo As IEmployeeRepository

    Public Sub New(repo As IEmployeeRepository)
        _repo = repo
    End Sub

    Public Function Handle(request As CreateEmployeeCommand, cancellationToken As CancellationToken) As Task(Of Boolean) Implements IRequestHandler(Of CreateEmployeeCommand, Boolean).Handle
        Dim emp = New Employee With {
            .FullName = request.FullName,
            .HireDate = request.HireDate,
            .JobTitle = request.JobTitle,
            .Salary = request.Salary,
            .Department = request.Department
        }
        Return Task.FromResult(_repo.Create(emp))
    End Function
End Class