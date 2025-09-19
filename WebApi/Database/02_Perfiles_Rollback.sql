
-- ========================================
-- ROLLBACK SCRIPT (DROP OBJECTS)
-- ========================================

-- Drop stored procedures if they exist
IF OBJECT_ID('dbo.usp_CreateDepartment', 'P') IS NOT NULL
    DROP PROCEDURE dbo.usp_CreateDepartment;
GO

IF OBJECT_ID('dbo.usp_CreateEmployee', 'P') IS NOT NULL
    DROP PROCEDURE dbo.usp_CreateEmployee;
GO

IF OBJECT_ID('dbo.usp_UpdateEmployee', 'P') IS NOT NULL
    DROP PROCEDURE dbo.usp_UpdateEmployee;
GO

IF OBJECT_ID('dbo.usp_UpdateDepartment', 'P') IS NOT NULL
    DROP PROCEDURE dbo.usp_UpdateDepartment;
GO

IF OBJECT_ID('dbo.usp_DisableEmployeesByDepartment', 'P') IS NOT NULL
    DROP PROCEDURE dbo.usp_DisableEmployeesByDepartment;
GO

IF OBJECT_ID('dbo.usp_GetDepartmentsById', 'P') IS NOT NULL
    DROP PROCEDURE dbo.usp_GetDepartmentsById;
GO

IF OBJECT_ID('dbo.usp_GetEmployeesById', 'P') IS NOT NULL
    DROP PROCEDURE dbo.usp_GetEmployeesById;
GO

-- Drop the Employees table
IF OBJECT_ID('dbo.Employees', 'U') IS NOT NULL
    DROP TABLE dbo.Employees;
GO

-- Drop the Departments table
IF OBJECT_ID('dbo.Departments', 'U') IS NOT NULL
    DROP TABLE dbo.Departments;
GO