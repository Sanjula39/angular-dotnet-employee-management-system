USE EmployeeManagementDB;
GO

-- =============================================
-- Department CRUD Stored Procedures
-- =============================================

-- Get All Departments
CREATE OR ALTER PROCEDURE sp_GetAllDepartments
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        d.DepartmentId,
        d.DepartmentName,
        d.Description,
        d.ManagerId,
        CONCAT(e.FirstName, ' ', e.LastName) AS ManagerName,
        d.CreatedDate,
        d.ModifiedDate,
        d.IsActive,
        (SELECT COUNT(*) FROM Employees WHERE DepartmentId = d.DepartmentId AND IsActive = 1) AS EmployeeCount
    FROM Departments d
    LEFT JOIN Employees e ON d.ManagerId = e.EmployeeId
    ORDER BY d.DepartmentId;
END
GO

-- Get Department By ID
CREATE OR ALTER PROCEDURE sp_GetDepartmentById
    @DepartmentId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        d.DepartmentId,
        d.DepartmentName,
        d.Description,
        d.ManagerId,
        CONCAT(e.FirstName, ' ', e.LastName) AS ManagerName,
        d.CreatedDate,
        d.ModifiedDate,
        d.IsActive,
        (SELECT COUNT(*) FROM Employees WHERE DepartmentId = d.DepartmentId AND IsActive = 1) AS EmployeeCount
    FROM Departments d
    LEFT JOIN Employees e ON d.ManagerId = e.EmployeeId
    WHERE d.DepartmentId = @DepartmentId;
END
GO

-- Create Department
CREATE OR ALTER PROCEDURE sp_CreateDepartment
    @DepartmentName NVARCHAR(100),
    @Description NVARCHAR(255),
    @ManagerId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Check if department name already exists
        IF EXISTS (SELECT 1 FROM Departments WHERE DepartmentName = @DepartmentName)
        BEGIN
            RAISERROR('Department with this name already exists', 16, 1);
            RETURN;
        END
        
        INSERT INTO Departments (DepartmentName, Description, ManagerId)
        VALUES (@DepartmentName, @Description, @ManagerId);
        
        DECLARE @NewDepartmentId INT = SCOPE_IDENTITY();
        
        SELECT 
            d.DepartmentId,
            d.DepartmentName,
            d.Description,
            d.ManagerId,
            CONCAT(e.FirstName, ' ', e.LastName) AS ManagerName,
            d.CreatedDate,
            d.ModifiedDate,
            d.IsActive,
            0 AS EmployeeCount
        FROM Departments d
        LEFT JOIN Employees e ON d.ManagerId = e.EmployeeId
        WHERE d.DepartmentId = @NewDepartmentId;
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

-- Update Department
CREATE OR ALTER PROCEDURE sp_UpdateDepartment
    @DepartmentId INT,
    @DepartmentName NVARCHAR(100),
    @Description NVARCHAR(255),
    @ManagerId INT = NULL,
    @IsActive BIT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Check if department name exists for another department
        IF EXISTS (SELECT 1 FROM Departments WHERE DepartmentName = @DepartmentName AND DepartmentId != @DepartmentId)
        BEGIN
            RAISERROR('Another department with this name already exists', 16, 1);
            RETURN;
        END
        
        UPDATE Departments
        SET 
            DepartmentName = @DepartmentName,
            Description = @Description,
            ManagerId = @ManagerId,
            IsActive = @IsActive,
            ModifiedDate = GETDATE()
        WHERE DepartmentId = @DepartmentId;
        
        SELECT 
            d.DepartmentId,
            d.DepartmentName,
            d.Description,
            d.ManagerId,
            CONCAT(e.FirstName, ' ', e.LastName) AS ManagerName,
            d.CreatedDate,
            d.ModifiedDate,
            d.IsActive,
            (SELECT COUNT(*) FROM Employees WHERE DepartmentId = d.DepartmentId AND IsActive = 1) AS EmployeeCount
        FROM Departments d
        LEFT JOIN Employees e ON d.ManagerId = e.EmployeeId
        WHERE d.DepartmentId = @DepartmentId;
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

-- Delete Department (Soft Delete)
CREATE OR ALTER PROCEDURE sp_DeleteDepartment
    @DepartmentId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Check if department has employees
        IF EXISTS (SELECT 1 FROM Employees WHERE DepartmentId = @DepartmentId AND IsActive = 1)
        BEGIN
            RAISERROR('Cannot delete department with active employees', 16, 1);
            RETURN;
        END
        
        UPDATE Departments
        SET IsActive = 0, ModifiedDate = GETDATE()
        WHERE DepartmentId = @DepartmentId;
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

-- Get Department Employees
CREATE OR ALTER PROCEDURE sp_GetDepartmentEmployees
    @DepartmentId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        e.EmployeeId,
        e.FirstName,
        e.LastName,
        e.Email,
        e.Phone,
        r.RoleName,
        e.HireDate,
        e.Salary,
        e.IsActive
    FROM Employees e
    INNER JOIN Roles r ON e.RoleId = r.RoleId
    WHERE e.DepartmentId = @DepartmentId
    ORDER BY e.EmployeeId;
END
GO
