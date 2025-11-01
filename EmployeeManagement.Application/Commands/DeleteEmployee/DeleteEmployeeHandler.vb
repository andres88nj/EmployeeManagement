Imports System.Threading
Imports System.Threading.Tasks
Imports EmployeeManagement.Domain
Imports MediatR

Public Class DeleteEmployeeHandler
 Implements IRequestHandler(Of DeleteEmployeeCommand, Boolean)

 Private ReadOnly _repo As IEmployeeRepository

 Public Sub New(repo As IEmployeeRepository)
 _repo = repo
 End Sub

 Public Function Handle(request As DeleteEmployeeCommand, cancellationToken As CancellationToken) As Task(Of Boolean) Implements IRequestHandler(Of DeleteEmployeeCommand, Boolean).Handle
 Return Task.FromResult(_repo.Delete(request.Id))
 End Function
End Class
