Imports System.Threading
Imports System.Threading.Tasks
Imports EmployeeManagement.Domain
Imports MediatR

Public Class UpdateEmployeeHandler
 Implements IRequestHandler(Of UpdateEmployeeCommand, Boolean)

 Private ReadOnly _repo As IEmployeeRepository

 Public Sub New(repo As IEmployeeRepository)
 _repo = repo
 End Sub

 Public Function Handle(request As UpdateEmployeeCommand, cancellationToken As CancellationToken) As Task(Of Boolean) Implements IRequestHandler(Of UpdateEmployeeCommand, Boolean).Handle
 Dim existing = _repo.GetById(request.Id)
 If existing Is Nothing Then
 Return Task.FromResult(False)
 End If
 existing.FullName = request.FullName
 existing.HireDate = request.HireDate
 existing.JobTitle = request.JobTitle
 existing.Salary = request.Salary
 existing.Department = request.Department
 Return Task.FromResult(_repo.Update(existing))
 End Function
End Class
