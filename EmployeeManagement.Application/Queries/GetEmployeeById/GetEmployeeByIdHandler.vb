Imports System.Threading
Imports System.Threading.Tasks
Imports EmployeeManagement.Domain
Imports MediatR

Public Class GetEmployeeByIdHandler
    Implements IRequestHandler(Of GetEmployeeByIdQuery, Employee)

    Private ReadOnly _repo As IEmployeeRepository

    Public Sub New(repo As IEmployeeRepository)
        _repo = repo
    End Sub

    Public Function Handle(request As GetEmployeeByIdQuery, cancellationToken As CancellationToken) As Task(Of Employee) Implements IRequestHandler(Of GetEmployeeByIdQuery, Employee).Handle
        Return Task.FromResult(_repo.GetById(request.Id))
    End Function
End Class