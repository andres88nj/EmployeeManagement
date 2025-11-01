Imports EmployeeManagement.Domain
Imports MediatR

Public Class SearchEmployeesQuery
 Implements IRequest(Of List(Of Employee))
 Public Property Query As String
End Class
