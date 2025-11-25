USE EmployeeManagementDB;
GO

-- Create Roles Table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Roles')
BEGIN
    CREATE TABLE Roles (
        RoleId INT IDENTITY(1,1) PRIMARY KEY,
        RoleName NVARCHAR(50) NOT NULL UNIQUE,
        Description NVARCHAR(255),
        CreatedDate DATETIME DEFAULT GETDATE(),
        IsActive BIT DEFAULT 1
    );
END
GO

-- Create Departments Table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Departments')
BEGIN
    CREATE TABLE Departments (
        DepartmentId INT IDENTITY(1,1) PRIMARY KEY,
        DepartmentName NVARCHAR(100) NOT NULL UNIQUE,
        Description NVARCHAR(255),
        ManagerId INT NULL,
        CreatedDate DATETIME DEFAULT GETDATE(),
        ModifiedDate DATETIME DEFAULT GETDATE(),
        IsActive BIT DEFAULT 1
    );
END
GO

-- Create Employees Table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Employees')
BEGIN
    CREATE TABLE Employees (
        EmployeeId INT IDENTITY(1,1) PRIMARY KEY,
        FirstName NVARCHAR(50) NOT NULL,
        LastName NVARCHAR(50) NOT NULL,
        Email NVARCHAR(100) NOT NULL UNIQUE,
        Phone NVARCHAR(20),
        DepartmentId INT,
        RoleId INT NOT NULL,
        PasswordHash NVARCHAR(255) NOT NULL,
        DateOfBirth DATE,
        HireDate DATE DEFAULT CAST(GETDATE() AS DATE),
        Salary DECIMAL(18,2),
        IsActive BIT DEFAULT 1,
        CreatedDate DATETIME DEFAULT GETDATE(),
        ModifiedDate DATETIME DEFAULT GETDATE(),
        CONSTRAINT FK_Employee_Department FOREIGN KEY (DepartmentId) REFERENCES Departments(DepartmentId),
        CONSTRAINT FK_Employee_Role FOREIGN KEY (RoleId) REFERENCES Roles(RoleId)
    );
END
GO

-- Add Foreign Key for Department Manager
IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_Department_Manager')
BEGIN
    ALTER TABLE Departments
    ADD CONSTRAINT FK_Department_Manager FOREIGN KEY (ManagerId) REFERENCES Employees(EmployeeId);
END
GO

-- Create RefreshTokens Table for JWT
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'RefreshTokens')
BEGIN
    CREATE TABLE RefreshTokens (
        TokenId INT IDENTITY(1,1) PRIMARY KEY,
        EmployeeId INT NOT NULL,
        Token NVARCHAR(500) NOT NULL,
        ExpiryDate DATETIME NOT NULL,
        CreatedDate DATETIME DEFAULT GETDATE(),
        IsRevoked BIT DEFAULT 0,
        CONSTRAINT FK_RefreshToken_Employee FOREIGN KEY (EmployeeId) REFERENCES Employees(EmployeeId)
    );
END
GO

-- Create Indexes
CREATE NONCLUSTERED INDEX IX_Employees_Email ON Employees(Email);
CREATE NONCLUSTERED INDEX IX_Employees_DepartmentId ON Employees(DepartmentId);
CREATE NONCLUSTERED INDEX IX_Employees_RoleId ON Employees(RoleId);
CREATE NONCLUSTERED INDEX IX_RefreshTokens_Token ON RefreshTokens(Token);
GO
