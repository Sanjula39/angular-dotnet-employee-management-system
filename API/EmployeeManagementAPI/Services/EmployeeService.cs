using Dapper;
using EmployeeManagementAPI.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace EmployeeManagementAPI.Services
{
    public interface IEmployeeService
    {
        Task<IEnumerable<Employee>> GetAllEmployeesAsync();
        Task<Employee?> GetEmployeeByIdAsync(int employeeId);
        Task<Employee?> GetEmployeeByEmailAsync(string email);
        Task<Employee> CreateEmployeeAsync(Employee employee);
        Task<Employee> UpdateEmployeeAsync(Employee employee);
        Task DeleteEmployeeAsync(int employeeId);
        Task<IEnumerable<Employee>> SearchEmployeesAsync(string searchTerm);
    }

    public class EmployeeService : IEmployeeService
    {
        private readonly string _connectionString;

        public EmployeeService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") 
                ?? throw new InvalidOperationException("Connection string not found");
        }

        public async Task<IEnumerable<Employee>> GetAllEmployeesAsync()
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.QueryAsync<Employee>(
                "sp_GetAllEmployees",
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<Employee?> GetEmployeeByIdAsync(int employeeId)
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.QueryFirstOrDefaultAsync<Employee>(
                "sp_GetEmployeeById",
                new { EmployeeId = employeeId },
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<Employee?> GetEmployeeByEmailAsync(string email)
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.QueryFirstOrDefaultAsync<Employee>(
                "sp_GetEmployeeByEmail",
                new { Email = email },
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<Employee> CreateEmployeeAsync(Employee employee)
        {
            using var connection = new SqlConnection(_connectionString);
            var result = await connection.QueryFirstAsync<Employee>(
                "sp_CreateEmployee",
                new
                {
                    employee.FirstName,
                    employee.LastName,
                    employee.Email,
                    employee.Phone,
                    employee.DepartmentId,
                    employee.RoleId,
                    employee.PasswordHash,
                    employee.DateOfBirth,
                    employee.HireDate,
                    employee.Salary
                },
                commandType: CommandType.StoredProcedure
            );
            return result;
        }

        public async Task<Employee> UpdateEmployeeAsync(Employee employee)
        {
            using var connection = new SqlConnection(_connectionString);
            var result = await connection.QueryFirstAsync<Employee>(
                "sp_UpdateEmployee",
                new
                {
                    employee.EmployeeId,
                    employee.FirstName,
                    employee.LastName,
                    employee.Email,
                    employee.Phone,
                    employee.DepartmentId,
                    employee.RoleId,
                    employee.DateOfBirth,
                    employee.HireDate,
                    employee.Salary,
                    employee.IsActive
                },
                commandType: CommandType.StoredProcedure
            );
            return result;
        }

        public async Task DeleteEmployeeAsync(int employeeId)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.ExecuteAsync(
                "sp_DeleteEmployee",
                new { EmployeeId = employeeId },
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<IEnumerable<Employee>> SearchEmployeesAsync(string searchTerm)
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.QueryAsync<Employee>(
                "sp_SearchEmployees",
                new { SearchTerm = searchTerm },
                commandType: CommandType.StoredProcedure
            );
        }
    }
}
