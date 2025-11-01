Imports System.Data.Entity
Imports EmployeeManagement.Domain

Public Class EmployeeDbContext
    Inherits DbContext

    Public Sub New()
        MyBase.New("name=EmployeeDbConnection")
        Database.SetInitializer(New EmployeeManagement.Infrastructure.Data.Seeder())

        EmployeeManagement.Infrastructure.Data.StoredProcedureInitializer.Ensure(Me)
    End Sub

    Public Property Employees As DbSet(Of Employee)
End Class