using Dapper;
using EmployeeManagementAPI.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace EmployeeManagementAPI.Services
{
    public interface IDepartmentService
    {
        Task<IEnumerable<Department>> GetAllDepartmentsAsync();
        Task<Department?> GetDepartmentByIdAsync(int departmentId);
        Task<Department> CreateDepartmentAsync(Department department);
        Task<Department> UpdateDepartmentAsync(Department department);
        Task DeleteDepartmentAsync(int departmentId);
        Task<IEnumerable<Employee>> GetDepartmentEmployeesAsync(int departmentId);
    }

    public class DepartmentService : IDepartmentService
    {
        private readonly string _connectionString;

        public DepartmentService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string not found");
        }

        public async Task<IEnumerable<Department>> GetAllDepartmentsAsync()
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.QueryAsync<Department>(
                "sp_GetAllDepartments",
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<Department?> GetDepartmentByIdAsync(int departmentId)
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.QueryFirstOrDefaultAsync<Department>(
                "sp_GetDepartmentById",
                new { DepartmentId = departmentId },
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<Department> CreateDepartmentAsync(Department department)
        {
            using var connection = new SqlConnection(_connectionString);
            var result = await connection.QueryFirstAsync<Department>(
                "sp_CreateDepartment",
                new
                {
                    department.DepartmentName,
                    department.Description,
                    department.ManagerId
                },
                commandType: CommandType.StoredProcedure
            );
            return result;
        }

        public async Task<Department> UpdateDepartmentAsync(Department department)
        {
            using var connection = new SqlConnection(_connectionString);
            var result = await connection.QueryFirstAsync<Department>(
                "sp_UpdateDepartment",
                new
                {
                    department.DepartmentId,
                    department.DepartmentName,
                    department.Description,
                    department.ManagerId,
                    department.IsActive
                },
                commandType: CommandType.StoredProcedure
            );
            return result;
        }

        public async Task DeleteDepartmentAsync(int departmentId)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.ExecuteAsync(
                "sp_DeleteDepartment",
                new { DepartmentId = departmentId },
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<IEnumerable<Employee>> GetDepartmentEmployeesAsync(int departmentId)
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.QueryAsync<Employee>(
                "sp_GetDepartmentEmployees",
                new { DepartmentId = departmentId },
                commandType: CommandType.StoredProcedure
            );
        }
    }
}
