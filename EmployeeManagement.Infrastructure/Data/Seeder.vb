Imports System.Data.Entity
Imports EmployeeManagement.Domain

Namespace EmployeeManagement.Infrastructure.Data
    Public Class Seeder
        Inherits CreateDatabaseIfNotExists(Of EmployeeDbContext)

        Protected Overrides Sub Seed(context As EmployeeDbContext)
            Dim seedEmployees As New List(Of Employee) From {
                New Employee With {
                    .FullName = "Andres Navarrete",
                    .HireDate = New Date(2022, 5, 10),
                    .JobTitle = "Software Engineer",
                    .Salary = 4200D,
                    .Department = "Engineering"
                },
                New Employee With {
                    .FullName = "Jorge Jara",
                    .HireDate = New Date(2021, 3, 15),
                    .JobTitle = "HR Manager",
                    .Salary = 3800D,
                    .Department = "Human Resources"
                },
                New Employee With {
                    .FullName = "Pedro Lopez",
                    .HireDate = New Date(2023, 1, 5),
                    .JobTitle = "Finance Analyst",
                    .Salary = 4000D,
                    .Department = "Finance"
                }
            }

            context.Employees.AddRange(seedEmployees)
            context.SaveChanges()
        End Sub
    End Class
End Namespace