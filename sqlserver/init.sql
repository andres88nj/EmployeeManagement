CREATE DATABASE EmployeeDB;
GO
USE EmployeeDB;
GO

CREATE TABLE Employees (
    Id INT IDENTITY PRIMARY KEY,
    FullName NVARCHAR(100),
    HireDate DATE,
    JobTitle NVARCHAR(50),
    Salary DECIMAL(10,2),
    Department NVARCHAR(50)
);
GO

-- Example stored procedure
CREATE PROCEDURE CreateEmployee
    @FullName NVARCHAR(100),
    @HireDate DATE,
    @JobTitle NVARCHAR(50),
    @Salary DECIMAL(10,2),
    @Department NVARCHAR(50)
AS
BEGIN
    INSERT INTO Employees (FullName, HireDate, JobTitle, Salary, Department)
    VALUES (@FullName, @HireDate, @JobTitle, @Salary, @Department)
END;
GO
