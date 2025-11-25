USE EmployeeManagementDB;
GO

-- =============================================
-- Dashboard Statistics Stored Procedures
-- =============================================

-- Get Dashboard Statistics
CREATE OR ALTER PROCEDURE sp_GetDashboardStats
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Total Employees
    DECLARE @TotalEmployees INT = (SELECT COUNT(*) FROM Employees WHERE IsActive = 1);
    
    -- Total Departments
    DECLARE @TotalDepartments INT = (SELECT COUNT(*) FROM Departments WHERE IsActive = 1);
    
    -- Average Salary
    DECLARE @AverageSalary DECIMAL(18,2) = (SELECT AVG(Salary) FROM Employees WHERE IsActive = 1);
    
    -- New Hires This Month
    DECLARE @NewHiresThisMonth INT = (
        SELECT COUNT(*) 
        FROM Employees 
        WHERE IsActive = 1 
        AND MONTH(HireDate) = MONTH(GETDATE()) 
        AND YEAR(HireDate) = YEAR(GETDATE())
    );
    
    SELECT 
        @TotalEmployees AS TotalEmployees,
        @TotalDepartments AS TotalDepartments,
        @AverageSalary AS AverageSalary,
        @NewHiresThisMonth AS NewHiresThisMonth;
END
GO

-- Get Employees By Department (for charts)
CREATE OR ALTER PROCEDURE sp_GetEmployeesByDepartment
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        d.DepartmentName,
        COUNT(e.EmployeeId) AS EmployeeCount
    FROM Departments d
    LEFT JOIN Employees e ON d.DepartmentId = e.DepartmentId AND e.IsActive = 1
    WHERE d.IsActive = 1
    GROUP BY d.DepartmentName
    ORDER BY EmployeeCount DESC;
END
GO

-- Get Employees By Role (for charts)
CREATE OR ALTER PROCEDURE sp_GetEmployeesByRole
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        r.RoleName,
        COUNT(e.EmployeeId) AS EmployeeCount
    FROM Roles r
    LEFT JOIN Employees e ON r.RoleId = e.RoleId AND e.IsActive = 1
    WHERE r.IsActive = 1
    GROUP BY r.RoleName
    ORDER BY EmployeeCount DESC;
END
GO

-- Get Salary Distribution
CREATE OR ALTER PROCEDURE sp_GetSalaryDistribution
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        CASE 
            WHEN Salary < 50000 THEN '0-50K'
            WHEN Salary >= 50000 AND Salary < 70000 THEN '50K-70K'
            WHEN Salary >= 70000 AND Salary < 90000 THEN '70K-90K'
            ELSE '90K+'
        END AS SalaryRange,
        COUNT(*) AS EmployeeCount
    FROM Employees
    WHERE IsActive = 1
    GROUP BY 
        CASE 
            WHEN Salary < 50000 THEN '0-50K'
            WHEN Salary >= 50000 AND Salary < 70000 THEN '50K-70K'
            WHEN Salary >= 70000 AND Salary < 90000 THEN '70K-90K'
            ELSE '90K+'
        END
    ORDER BY 
        CASE 
            WHEN SalaryRange = '0-50K' THEN 1
            WHEN SalaryRange = '50K-70K' THEN 2
            WHEN SalaryRange = '70K-90K' THEN 3
            ELSE 4
        END;
END
GO

-- Get Recent Hires
CREATE OR ALTER PROCEDURE sp_GetRecentHires
    @TopCount INT = 5
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT TOP (@TopCount)
        e.EmployeeId,
        CONCAT(e.FirstName, ' ', e.LastName) AS FullName,
        e.Email,
        d.DepartmentName,
        r.RoleName,
        e.HireDate
    FROM Employees e
    LEFT JOIN Departments d ON e.DepartmentId = d.DepartmentId
    INNER JOIN Roles r ON e.RoleId = r.RoleId
    WHERE e.IsActive = 1
    ORDER BY e.HireDate DESC;
END
GO

-- Get Monthly Hiring Trend (Last 12 Months)
CREATE OR ALTER PROCEDURE sp_GetMonthlyHiringTrend
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        FORMAT(HireDate, 'MMM yyyy') AS Month,
        COUNT(*) AS HireCount
    FROM Employees
    WHERE 
        HireDate >= DATEADD(MONTH, -12, GETDATE())
        AND IsActive = 1
    GROUP BY FORMAT(HireDate, 'MMM yyyy'), YEAR(HireDate), MONTH(HireDate)
    ORDER BY YEAR(HireDate), MONTH(HireDate);
END
GO
