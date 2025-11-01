Imports MediatR

Public Class UpdateEmployeeCommand
 Implements IRequest(Of Boolean)

 Public Property Id As Integer
 Public Property FullName As String
 Public Property HireDate As Date
 Public Property JobTitle As String
 Public Property Salary As Decimal
 Public Property Department As String
End Class
