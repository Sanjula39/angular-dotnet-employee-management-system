USE EmployeeManagementDB;
GO

-- Insert Roles
IF NOT EXISTS (SELECT * FROM Roles WHERE RoleName = 'Admin')
BEGIN
    INSERT INTO Roles (RoleName, Description) VALUES 
    ('Admin', 'System Administrator with full access'),
    ('Manager', 'Department Manager with limited administrative access'),
    ('Employee', 'Regular employee with basic access');
END
GO

-- Insert Departments
IF NOT EXISTS (SELECT * FROM Departments WHERE DepartmentName = 'IT')
BEGIN
    INSERT INTO Departments (DepartmentName, Description) VALUES 
    ('IT', 'Information Technology'),
    ('HR', 'Human Resources'),
    ('Finance', 'Finance and Accounting'),
    ('Sales', 'Sales and Marketing'),
    ('Operations', 'Operations Management');
END
GO

-- Insert Sample Employees
-- Password for all: Password123! (hashed with BCrypt)
-- Note: Replace these hashes with actual BCrypt hashes in production
IF NOT EXISTS (SELECT * FROM Employees WHERE Email = 'admin@company.com')
BEGIN
    INSERT INTO Employees (FirstName, LastName, Email, Phone, DepartmentId, RoleId, PasswordHash, DateOfBirth, HireDate, Salary) VALUES 
    ('John', 'Admin', 'admin@company.com', '555-0101', 1, 1, '$2a$11$qaCvPDqLXfLxGGqXR1QmAecQm/TKjFLiQqWZr0WV.UEHT/bXKGjE6', '1985-01-15', '2020-01-01', 90000.00),
    ('Sarah', 'Manager', 'sarah.manager@company.com', '555-0102', 2, 2, '$2a$11$qaCvPDqLXfLxGGqXR1QmAecQm/TKjFLiQqWZr0WV.UEHT/bXKGjE6', '1987-05-20', '2020-03-15', 75000.00),
    ('Mike', 'Johnson', 'mike.johnson@company.com', '555-0103', 1, 3, '$2a$11$qaCvPDqLXfLxGGqXR1QmAecQm/TKjFLiQqWZr0WV.UEHT/bXKGjE6', '1990-08-10', '2021-06-01', 60000.00),
    ('Emily', 'Davis', 'emily.davis@company.com', '555-0104', 3, 3, '$2a$11$qaCvPDqLXfLxGGqXR1QmAecQm/TKjFLiQqWZr0WV.UEHT/bXKGjE6', '1992-03-25', '2021-09-15', 55000.00),
    ('David', 'Wilson', 'david.wilson@company.com', '555-0105', 4, 3, '$2a$11$qaCvPDqLXfLxGGqXR1QmAecQm/TKjFLiQqWZr0WV.UEHT/bXKGjE6', '1988-11-30', '2020-11-01', 62000.00);
END
GO

-- Update Department Managers
UPDATE Departments SET ManagerId = 1 WHERE DepartmentName = 'IT';
UPDATE Departments SET ManagerId = 2 WHERE DepartmentName = 'HR';
GO
