IF DB_ID(N'PayrollDb_Test') IS NULL
BEGIN
    CREATE DATABASE PayrollDb_Test;
END
GO

USE PayrollDb_Test;
GO

IF OBJECT_ID(N'dbo.Employees', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Employees
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        FullName NVARCHAR(150) NOT NULL,
        Position NVARCHAR(100) NOT NULL,
        Salary FLOAT NOT NULL,
        ExperienceYears INT NOT NULL
    );
END
GO
