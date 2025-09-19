

-- Table: Departments
CREATE TABLE Departments (
    DepartmentID INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL UNIQUE,
    Status VARCHAR(8) NOT NULL CHECK (Status IN ('Active', 'Inactive'))
);

-- Table: Employees
CREATE TABLE Employees (
    EmployeeID INT PRIMARY KEY IDENTITY(1,1),
    FirstName NVARCHAR(100) NOT NULL,
    LastName NVARCHAR(100) NOT NULL,
    DPI BIGINT NOT NULL CHECK (DPI BETWEEN 1000000000000 AND 9999999999999),
    BirthDate DATE NOT NULL,
    Gender VARCHAR(6) NOT NULL CHECK (Gender IN ('Male', 'Female')),
    HireDate DATE NOT NULL,
    Status VARCHAR(8) NOT NULL CHECK (Status IN ('Active', 'Inactive')),
    NIT VARCHAR(20) NULL,
    Address NVARCHAR(255) NULL,
    DepartmentID INT NOT NULL,
    CONSTRAINT FK_Employees_Departments FOREIGN KEY (DepartmentID) 
    	REFERENCES Departments(DepartmentID)
		ON DELETE NO ACTION
		ON UPDATE NO ACTION
);

-- SP para Crear Departamentos
CREATE PROCEDURE usp_CreateDepartment
    @Name NVARCHAR(100),
    @Status VARCHAR(8)
AS
BEGIN
    SET NOCOUNT ON;

    IF @Status NOT IN ('Active', 'Inactive')
    BEGIN
        RAISERROR('Invalid status. Must be ''Active'' or ''Inactive''.', 16, 1);
        RETURN;
    END

    INSERT INTO Departments (Name, Status)
    VALUES (@Name, @Status);

    SELECT TOP 1 *
    FROM Departments
    WHERE DepartmentID = SCOPE_IDENTITY();
END;


CREATE PROCEDURE usp_UpdateDepartment
    @DepartmentID INT,
    @Name NVARCHAR(100),
    @Status VARCHAR(8)
AS
BEGIN
    SET NOCOUNT ON;

    IF @Status NOT IN ('Active', 'Inactive')
    BEGIN
        RAISERROR('Invalid status. Must be ''Active'' or ''Inactive''.', 16, 1);
        RETURN;
    END

    UPDATE Departments
    SET Name = @Name, Status = @Status
    WHERE DepartmentID = @DepartmentID;

    SELECT *
    FROM dbo.Departments
    WHERE DepartmentID = @DepartmentID;
END;


CREATE PROCEDURE usp_CreateEmployee
    @FirstName NVARCHAR(100),
    @LastName NVARCHAR(100),
    @DPI BIGINT,
    @BirthDate DATE,
    @Gender VARCHAR(6),
    @HireDate DATE,
    @Status VARCHAR(8),
    @NIT VARCHAR(20) = NULL,
    @Address NVARCHAR(255) = NULL,
    @DepartmentID INT
AS
BEGIN
    SET NOCOUNT ON;

    IF @Status NOT IN ('Active', 'Inactive')
    BEGIN
        RAISERROR('Invalid status. Must be ''Active'' or ''Inactive''.', 16, 1);
        RETURN;
    END

    IF @Gender NOT IN ('Male', 'Female')
    BEGIN
        RAISERROR('Invalid gender. Must be ''Male'' or ''Female''.', 16, 1);
        RETURN;
    END

    IF @DPI < 1000000000000 OR @DPI > 9999999999999
    BEGIN
        RAISERROR('DPI must be a 13-digit numeric value.', 16, 1);
        RETURN;
    END

    INSERT INTO Employees (
        FirstName, LastName, DPI, BirthDate, Gender, HireDate,
        Status, NIT, Address, DepartmentID
    )
    VALUES (
        @FirstName, @LastName, @DPI, @BirthDate, @Gender, @HireDate,
        @Status, @NIT, @Address, @DepartmentID
    );

    SELECT TOP 1 *
    FROM Employees
    WHERE EmployeeID = SCOPE_IDENTITY();
END;


CREATE PROCEDURE usp_UpdateEmployee
    @EmployeeID INT,
    @FirstName NVARCHAR(100),
    @LastName NVARCHAR(100),
    @DPI BIGINT,
    @BirthDate DATE,
    @Gender VARCHAR(6),
    @HireDate DATE,
    @Status VARCHAR(8),
    @NIT VARCHAR(20) = NULL,
    @Address NVARCHAR(255) = NULL,
    @DepartmentID INT
AS
BEGIN
    SET NOCOUNT ON;

    IF @Status NOT IN ('Active', 'Inactive')
    BEGIN
        RAISERROR('Invalid status. Must be ''Active'' or ''Inactive''.', 16, 1);
        RETURN;
    END

    IF @Gender NOT IN ('Male', 'Female')
    BEGIN
        RAISERROR('Invalid gender. Must be ''Male'' or ''Female''.', 16, 1);
        RETURN;
    END

    IF @DPI < 1000000000000 OR @DPI > 9999999999999
    BEGIN
        RAISERROR('DPI must be a 13-digit numeric value.', 16, 1);
        RETURN;
    END

    UPDATE Employees
    SET FirstName = @FirstName,
        LastName = @LastName,
        DPI = @DPI,
        BirthDate = @BirthDate,
        Gender = @Gender,
        HireDate = @HireDate,
        Status = @Status,
        NIT = @NIT,
        Address = @Address,
        DepartmentID = @DepartmentID
    WHERE EmployeeID = @EmployeeID;

    SELECT TOP 1 *
    FROM Employees
    WHERE EmployeeID =  @EmployeeID;
END;


CREATE PROCEDURE usp_DisableEmployeesByDepartment
    @DepartmentID INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM Departments WHERE DepartmentID = @DepartmentID)
    BEGIN
        RAISERROR('Department not found.', 16, 1);
        RETURN;
    END

    UPDATE Employees
    SET Status = 'Inactive'
    WHERE DepartmentID = @DepartmentID;

    SELECT COUNT(*) AS "InactiveEmployees"
    FROM dbo.Employees
    WHERE Status = 'Inactive' AND DepartmentID = @DepartmentID;
END;



-- Get Deparments by @DepartmentID
CREATE OR ALTER PROCEDURE dbo.usp_GetDepartmentsById
    @DepartmentID INT
AS
BEGIN
    SELECT *
    FROM dbo.Departments
    WHERE DepartmentID = @DepartmentID;
END;
GO


-- Get Deparments by @EmployeeID
CREATE OR ALTER PROCEDURE dbo.usp_GetEmployeesById
    @EmployeeID INT
AS
BEGIN
    SELECT *
    FROM dbo.Employees
    WHERE EmployeeID = @EmployeeID;
END;
GO