Namespace EmployeeManagement.Infrastructure.Data
    Public Module StoredProcedureInitializer
        Public Sub Ensure(context As EmployeeDbContext)
            ' Ensure DB exists (EF initializer will create if needed)
            context.Database.Initialize(False)

            ' Create or update all required stored procedures
            EnsureCreate(context)
            EnsureUpdate(context)
            EnsureDelete(context)
            EnsureGetById(context)
            EnsureGetAll(context)
            EnsureSearch(context)
        End Sub

        Private Sub EnsureCreate(context As EmployeeDbContext)
            ' Optional: for SQL Server 2016 SP1+ you can replace the stub with CREATE OR ALTER
            context.Database.ExecuteSqlCommand(
                "IF OBJECT_ID('dbo.usp_Employee_Create','P') IS NULL " &
                "EXEC('CREATE PROCEDURE dbo.usp_Employee_Create AS BEGIN SET NOCOUNT ON; END')")

            Dim nl = Environment.NewLine
            Dim sql As String =
                "ALTER PROCEDURE dbo.usp_Employee_Create" & nl &
                " @FullName NVARCHAR(200)," & nl &
                " @HireDate DATETIME," & nl &
                " @JobTitle NVARCHAR(100)," & nl &
                " @Salary DECIMAL(18,2)," & nl &
                " @Department NVARCHAR(100)" & nl &
                "AS" & nl &
                "BEGIN" & nl &
                " SET NOCOUNT ON;" & nl &
                " INSERT INTO dbo.Employees(FullName, HireDate, JobTitle, Salary, Department)" & nl &
                " VALUES(@FullName, @HireDate, @JobTitle, @Salary, @Department);" & nl &
                " SELECT @@ROWCOUNT;" & nl &
                "END"

            context.Database.ExecuteSqlCommand(sql)
        End Sub

        Private Sub EnsureUpdate(context As EmployeeDbContext)
            context.Database.ExecuteSqlCommand(
                "IF OBJECT_ID('dbo.usp_Employee_Update','P') IS NULL " &
                "EXEC('CREATE PROCEDURE dbo.usp_Employee_Update AS BEGIN SET NOCOUNT ON; END')")

            Dim nl = Environment.NewLine
            Dim sql As String =
                "ALTER PROCEDURE dbo.usp_Employee_Update" & nl &
                " @Id INT," & nl &
                " @FullName NVARCHAR(200)," & nl &
                " @HireDate DATETIME," & nl &
                " @JobTitle NVARCHAR(100)," & nl &
                " @Salary DECIMAL(18,2)," & nl &
                " @Department NVARCHAR(100)" & nl &
                "AS" & nl &
                "BEGIN" & nl &
                " SET NOCOUNT OFF;" & nl &
                " UPDATE dbo.Employees" & nl &
                " SET FullName = @FullName," & nl &
                "     HireDate = @HireDate," & nl &
                "     JobTitle = @JobTitle," & nl &
                "     Salary = @Salary," & nl &
                "     Department = @Department" & nl &
                " WHERE Id = @Id;" & nl &
                "END"

            context.Database.ExecuteSqlCommand(sql)
        End Sub

        Private Sub EnsureDelete(context As EmployeeDbContext)
            context.Database.ExecuteSqlCommand(
                "IF OBJECT_ID('dbo.usp_Employee_Delete','P') IS NULL " &
                "EXEC('CREATE PROCEDURE dbo.usp_Employee_Delete AS BEGIN SET NOCOUNT ON; END')")

            Dim nl = Environment.NewLine
            Dim sql As String =
                "ALTER PROCEDURE dbo.usp_Employee_Delete" & nl &
                " @Id INT" & nl &
                "AS" & nl &
                "BEGIN" & nl &
                " SET NOCOUNT OFF;" & nl &
                " DELETE FROM dbo.Employees WHERE Id = @Id;" & nl &
                "END"

            context.Database.ExecuteSqlCommand(sql)
        End Sub

        Private Sub EnsureGetById(context As EmployeeDbContext)
            context.Database.ExecuteSqlCommand(
                "IF OBJECT_ID('dbo.usp_Employee_GetById','P') IS NULL " &
                "EXEC('CREATE PROCEDURE dbo.usp_Employee_GetById AS BEGIN SET NOCOUNT ON; END')")

            Dim nl = Environment.NewLine
            Dim sql As String =
                "ALTER PROCEDURE dbo.usp_Employee_GetById" & nl &
                " @Id INT" & nl &
                "AS" & nl &
                "BEGIN" & nl &
                " SET NOCOUNT ON;" & nl &
                " SELECT Id, FullName, HireDate, JobTitle, Salary, Department" & nl &
                " FROM dbo.Employees WHERE Id = @Id;" & nl &
                "END"

            context.Database.ExecuteSqlCommand(sql)
        End Sub

        Private Sub EnsureGetAll(context As EmployeeDbContext)
            context.Database.ExecuteSqlCommand("IF OBJECT_ID('dbo.usp_Employee_GetAll','P') IS NULL EXEC('CREATE PROCEDURE dbo.usp_Employee_GetAll AS SET NOCOUNT ON;')")

            Dim sql As String = String.Join(vbCrLf, {
                "CREATE OR ALTER PROCEDURE dbo.usp_Employee_GetAll",
                "AS",
                "BEGIN",
                "    SET NOCOUNT ON;",
                "    SELECT Id, FullName, HireDate, JobTitle, Salary, Department FROM dbo.Employees;",
                "END"
            })

            context.Database.ExecuteSqlCommand(sql)
        End Sub

        Private Sub EnsureSearch(context As EmployeeDbContext)
            Dim nl = Environment.NewLine
            Dim sql As String = String.Join(nl, {
                "CREATE OR ALTER PROCEDURE dbo.usp_Employee_Search",
                " @Query NVARCHAR(200)",
                "AS",
                "BEGIN",
                "    SET NOCOUNT ON;",
                "    DECLARE @QueryInt INT = TRY_CONVERT(INT, @Query);",
                "    SELECT Id, FullName, HireDate, JobTitle, Salary, Department",
                "    FROM dbo.Employees",
                "    WHERE FullName LIKE '%' + @Query + '%'",
                "       OR (@QueryInt IS NOT NULL AND Id = @QueryInt);",
                "END"
            })
            context.Database.ExecuteSqlCommand(sql)
        End Sub
    End Module
End Namespace