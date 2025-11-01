Imports System.Threading
Imports EmployeeManagement.Domain
Imports MediatR

Public Class SearchEmployeesHandler
 Implements IRequestHandler(Of SearchEmployeesQuery, List(Of Employee))

 Private ReadOnly _repo As IEmployeeRepository

 Public Sub New(repo As IEmployeeRepository)
 _repo = repo
 End Sub

 Public Function Handle(request As SearchEmployeesQuery, cancellationToken As CancellationToken) As Task(Of List(Of Employee)) Implements IRequestHandler(Of SearchEmployeesQuery, List(Of Employee)).Handle
 Return Task.FromResult(_repo.Search(request.Query))
 End Function
End Class
