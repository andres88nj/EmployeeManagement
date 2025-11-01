Imports System.Threading
Imports System.Threading.Tasks
Imports EmployeeManagement.Domain
Imports MediatR

Public Class GetAllEmployeesHandler
 Implements IRequestHandler(Of GetAllEmployeesQuery, List(Of Employee))

 Private ReadOnly _repo As IEmployeeRepository

 Public Sub New(repo As IEmployeeRepository)
 _repo = repo
 End Sub

 Public Function Handle(request As GetAllEmployeesQuery, cancellationToken As CancellationToken) As Task(Of List(Of Employee)) Implements IRequestHandler(Of GetAllEmployeesQuery, List(Of Employee)).Handle
 Return Task.FromResult(_repo.GetAll())
 End Function
End Class
