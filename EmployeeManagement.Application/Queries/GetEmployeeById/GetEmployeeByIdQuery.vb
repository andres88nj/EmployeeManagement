Imports MediatR
Imports EmployeeManagement.Domain

Public Class GetEmployeeByIdQuery
    Implements IRequest(Of Employee)

    Public Sub New(id As Integer)
        Me.Id = id
    End Sub

    Public Property Id As Integer
End Class