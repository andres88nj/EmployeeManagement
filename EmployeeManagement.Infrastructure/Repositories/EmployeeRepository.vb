Imports System.Configuration
Imports System.Data.SqlClient
Imports EmployeeManagement.Domain

Public Class EmployeeRepository
    Implements IEmployeeRepository

    Private ReadOnly _context As EmployeeDbContext
    Private ReadOnly _useStoredProcedures As Boolean

    Public Sub New(context As EmployeeDbContext)
        _context = context

        ' Default to EF; allow override via App.config appSettings("UseStoredProcedures")
        Dim cfg = ConfigurationManager.AppSettings("UseStoredProcedures")
        Dim flag As Boolean = False
        If Not String.IsNullOrWhiteSpace(cfg) Then
            Boolean.TryParse(cfg, flag)
        End If
        _useStoredProcedures = flag
    End Sub

    Public Function Create(emp As Employee) As Boolean Implements IEmployeeRepository.Create
        If _useStoredProcedures Then
            ' SP path: usp_Employee_Create SELECTs @@ROWCOUNT; read it via SqlQuery(Of Integer)
            Dim rc = _context.Database.SqlQuery(Of Integer)(
                "EXEC usp_Employee_Create @FullName, @HireDate, @JobTitle, @Salary, @Department",
                New SqlParameter("@FullName", emp.FullName),
                New SqlParameter("@HireDate", emp.HireDate),
                New SqlParameter("@JobTitle", emp.JobTitle),
                New SqlParameter("@Salary", emp.Salary),
                New SqlParameter("@Department", emp.Department)
            ).FirstOrDefault()
            Return rc > 0
        Else
            ' EF path
            _context.Employees.Add(emp)
            Return _context.SaveChanges() > 0
        End If
    End Function

    Public Function GetAll() As List(Of Employee) Implements IEmployeeRepository.GetAll
        If _useStoredProcedures Then
            Return _context.Database.SqlQuery(Of Employee)("EXEC usp_Employee_GetAll").ToList()
        Else
            Return _context.Employees.AsNoTracking().ToList()
        End If
    End Function

    Public Function GetById(id As Integer) As Employee Implements IEmployeeRepository.GetById
        If _useStoredProcedures Then
            Return _context.Database.SqlQuery(Of Employee)("EXEC usp_Employee_GetById @Id", New SqlParameter("@Id", id)).FirstOrDefault()
        Else
            Return _context.Employees.AsNoTracking().FirstOrDefault(Function(e) e.Id = id)
        End If
    End Function

    Public Function Search(query As String) As List(Of Employee) Implements IEmployeeRepository.Search
        If String.IsNullOrWhiteSpace(query) Then
            Return GetAll()
        End If

        If _useStoredProcedures Then
            Return _context.Database.SqlQuery(Of Employee)("EXEC usp_Employee_Search @Query", New SqlParameter("@Query", query)).ToList()
        Else
            Dim q = _context.Employees.AsNoTracking().AsQueryable()
            Dim id As Integer
            If Integer.TryParse(query, id) Then
                q = q.Where(Function(e) e.Id = id OrElse e.FullName.Contains(query))
            Else
                q = q.Where(Function(e) e.FullName.Contains(query))
            End If
            Return q.ToList()
        End If
    End Function

    Public Function Update(emp As Employee) As Boolean Implements IEmployeeRepository.Update
        If _useStoredProcedures Then
            Dim rows = _context.Database.ExecuteSqlCommand(
                "EXEC usp_Employee_Update @Id, @FullName, @HireDate, @JobTitle, @Salary, @Department",
                New SqlParameter("@Id", emp.Id),
                New SqlParameter("@FullName", emp.FullName),
                New SqlParameter("@HireDate", emp.HireDate),
                New SqlParameter("@JobTitle", emp.JobTitle),
                New SqlParameter("@Salary", emp.Salary),
                New SqlParameter("@Department", emp.Department)
            )
            Return rows > 0
        Else
            _context.Entry(emp).State = System.Data.Entity.EntityState.Modified
            Return _context.SaveChanges() > 0
        End If
    End Function

    Public Function Delete(id As Integer) As Boolean Implements IEmployeeRepository.Delete
        If _useStoredProcedures Then
            Dim rows = _context.Database.ExecuteSqlCommand("EXEC usp_Employee_Delete @Id", New SqlParameter("@Id", id))
            Return rows > 0
        Else
            Dim stub As New Employee With {.Id = id}
            _context.Entry(stub).State = System.Data.Entity.EntityState.Deleted
            Return _context.SaveChanges() > 0
        End If
    End Function

End Class