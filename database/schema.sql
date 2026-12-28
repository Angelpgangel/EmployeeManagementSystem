IF DB_ID('EmployeeDb') IS NULL CREATE DATABASE EmployeeDb;
GO
USE EmployeeDb;
GO
IF OBJECT_ID('dbo.Employees') IS NULL
CREATE TABLE dbo.Employees (
    Id          INT IDENTITY(1,1) PRIMARY KEY,
    FullName    NVARCHAR(100) NOT NULL,
    Email       NVARCHAR(150) NOT NULL CONSTRAINT UQ_Employees_Email UNIQUE,
    Phone       NVARCHAR(15)  NULL,
    Department  NVARCHAR(50)  NOT NULL,
    JoiningDate DATE          NOT NULL
);
GO
