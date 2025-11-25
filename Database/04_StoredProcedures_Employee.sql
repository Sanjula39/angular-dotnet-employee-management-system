USE EmployeeManagementDB;
GO

-- =============================================
-- Employee CRUD Stored Procedures
-- =============================================

-- Get All Employees
CREATE OR ALTER PROCEDURE sp_GetAllEmployees
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        e.EmployeeId,
        e.FirstName,
        e.LastName,
        e.Email,
        e.Phone,
        e.DepartmentId,
        d.DepartmentName,
        e.RoleId,
        r.RoleName,
        e.DateOfBirth,
        e.HireDate,
        e.Salary,
        e.IsActive,
        e.CreatedDate,
        e.ModifiedDate
    FROM Employees e
    LEFT JOIN Departments d ON e.DepartmentId = d.DepartmentId
    INNER JOIN Roles r ON e.RoleId = r.RoleId
    ORDER BY e.EmployeeId DESC;
END
GO

-- Get Employee By ID
CREATE OR ALTER PROCEDURE sp_GetEmployeeById
    @EmployeeId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        e.EmployeeId,
        e.FirstName,
        e.LastName,
        e.Email,
        e.Phone,
        e.DepartmentId,
        d.DepartmentName,
        e.RoleId,
        r.RoleName,
        e.DateOfBirth,
        e.HireDate,
        e.Salary,
        e.IsActive,
        e.CreatedDate,
        e.ModifiedDate
    FROM Employees e
    LEFT JOIN Departments d ON e.DepartmentId = d.DepartmentId
    INNER JOIN Roles r ON e.RoleId = r.RoleId
    WHERE e.EmployeeId = @EmployeeId;
END
GO

-- Get Employee By Email (for authentication)
CREATE OR ALTER PROCEDURE sp_GetEmployeeByEmail
    @Email NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        e.EmployeeId,
        e.FirstName,
        e.LastName,
        e.Email,
        e.Phone,
        e.DepartmentId,
        d.DepartmentName,
        e.RoleId,
        r.RoleName,
        e.PasswordHash,
        e.DateOfBirth,
        e.HireDate,
        e.Salary,
        e.IsActive,
        e.CreatedDate,
        e.ModifiedDate
    FROM Employees e
    LEFT JOIN Departments d ON e.DepartmentId = d.DepartmentId
    INNER JOIN Roles r ON e.RoleId = r.RoleId
    WHERE e.Email = @Email;
END
GO

-- Create Employee
CREATE OR ALTER PROCEDURE sp_CreateEmployee
    @FirstName NVARCHAR(50),
    @LastName NVARCHAR(50),
    @Email NVARCHAR(100),
    @Phone NVARCHAR(20),
    @DepartmentId INT,
    @RoleId INT,
    @PasswordHash NVARCHAR(255),
    @DateOfBirth DATE,
    @HireDate DATE,
    @Salary DECIMAL(18,2)
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Check if email already exists
        IF EXISTS (SELECT 1 FROM Employees WHERE Email = @Email)
        BEGIN
            RAISERROR('Employee with this email already exists', 16, 1);
            RETURN;
        END
        
        INSERT INTO Employees (
            FirstName, LastName, Email, Phone, DepartmentId, 
            RoleId, PasswordHash, DateOfBirth, HireDate, Salary
        )
        VALUES (
            @FirstName, @LastName, @Email, @Phone, @DepartmentId,
            @RoleId, @PasswordHash, @DateOfBirth, @HireDate, @Salary
        );
        
        SELECT 
            e.EmployeeId,
            e.FirstName,
            e.LastName,
            e.Email,
            e.Phone,
            e.DepartmentId,
            d.DepartmentName,
            e.RoleId,
            r.RoleName,
            e.DateOfBirth,
            e.HireDate,
            e.Salary,
            e.IsActive,
            e.CreatedDate,
            e.ModifiedDate
        FROM Employees e
        LEFT JOIN Departments d ON e.DepartmentId = d.DepartmentId
        INNER JOIN Roles r ON e.RoleId = r.RoleId
        WHERE e.EmployeeId = SCOPE_IDENTITY();
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

-- Update Employee
CREATE OR ALTER PROCEDURE sp_UpdateEmployee
    @EmployeeId INT,
    @FirstName NVARCHAR(50),
    @LastName NVARCHAR(50),
    @Email NVARCHAR(100),
    @Phone NVARCHAR(20),
    @DepartmentId INT,
    @RoleId INT,
    @DateOfBirth DATE,
    @HireDate DATE,
    @Salary DECIMAL(18,2),
    @IsActive BIT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Check if email exists for another employee
        IF EXISTS (SELECT 1 FROM Employees WHERE Email = @Email AND EmployeeId != @EmployeeId)
        BEGIN
            RAISERROR('Another employee with this email already exists', 16, 1);
            RETURN;
        END
        
        UPDATE Employees
        SET 
            FirstName = @FirstName,
            LastName = @LastName,
            Email = @Email,
            Phone = @Phone,
            DepartmentId = @DepartmentId,
            RoleId = @RoleId,
            DateOfBirth = @DateOfBirth,
            HireDate = @HireDate,
            Salary = @Salary,
            IsActive = @IsActive,
            ModifiedDate = GETDATE()
        WHERE EmployeeId = @EmployeeId;
        
        SELECT 
            e.EmployeeId,
            e.FirstName,
            e.LastName,
            e.Email,
            e.Phone,
            e.DepartmentId,
            d.DepartmentName,
            e.RoleId,
            r.RoleName,
            e.DateOfBirth,
            e.HireDate,
            e.Salary,
            e.IsActive,
            e.CreatedDate,
            e.ModifiedDate
        FROM Employees e
        LEFT JOIN Departments d ON e.DepartmentId = d.DepartmentId
        INNER JOIN Roles r ON e.RoleId = r.RoleId
        WHERE e.EmployeeId = @EmployeeId;
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

-- Delete Employee (Soft Delete)
CREATE OR ALTER PROCEDURE sp_DeleteEmployee
    @EmployeeId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        UPDATE Employees
        SET IsActive = 0, ModifiedDate = GETDATE()
        WHERE EmployeeId = @EmployeeId;
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

-- Search Employees
CREATE OR ALTER PROCEDURE sp_SearchEmployees
    @SearchTerm NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        e.EmployeeId,
        e.FirstName,
        e.LastName,
        e.Email,
        e.Phone,
        e.DepartmentId,
        d.DepartmentName,
        e.RoleId,
        r.RoleName,
        e.DateOfBirth,
        e.HireDate,
        e.Salary,
        e.IsActive,
        e.CreatedDate,
        e.ModifiedDate
    FROM Employees e
    LEFT JOIN Departments d ON e.DepartmentId = d.DepartmentId
    INNER JOIN Roles r ON e.RoleId = r.RoleId
    WHERE 
        e.FirstName LIKE '%' + @SearchTerm + '%' OR
        e.LastName LIKE '%' + @SearchTerm + '%' OR
        e.Email LIKE '%' + @SearchTerm + '%'
    ORDER BY e.EmployeeId DESC;
END
GO
