Public Interface IEmployeeRepository
    Function GetAll() As List(Of Employee)
    Function GetById(id As Integer) As Employee
    Function Search(query As String) As List(Of Employee)
    Function Create(emp As Employee) As Boolean
    Function Update(emp As Employee) As Boolean
    Function Delete(id As Integer) As Boolean
End Interface