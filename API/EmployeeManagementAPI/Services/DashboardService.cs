using Dapper;
using EmployeeManagementAPI.DTOs;
using Microsoft.Data.SqlClient;
using System.Data;

namespace EmployeeManagementAPI.Services
{
    public interface IDashboardService
    {
        Task<DashboardStatsDto> GetDashboardStatsAsync();
        Task<IEnumerable<EmployeesByDepartmentDto>> GetEmployeesByDepartmentAsync();
        Task<IEnumerable<EmployeesByRoleDto>> GetEmployeesByRoleAsync();
        Task<IEnumerable<SalaryDistributionDto>> GetSalaryDistributionAsync();
        Task<IEnumerable<RecentHireDto>> GetRecentHiresAsync(int topCount = 5);
        Task<IEnumerable<MonthlyHiringTrendDto>> GetMonthlyHiringTrendAsync();
    }

    public class DashboardService : IDashboardService
    {
        private readonly string _connectionString;

        public DashboardService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string not found");
        }

        public async Task<DashboardStatsDto> GetDashboardStatsAsync()
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.QueryFirstAsync<DashboardStatsDto>(
                "sp_GetDashboardStats",
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<IEnumerable<EmployeesByDepartmentDto>> GetEmployeesByDepartmentAsync()
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.QueryAsync<EmployeesByDepartmentDto>(
                "sp_GetEmployeesByDepartment",
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<IEnumerable<EmployeesByRoleDto>> GetEmployeesByRoleAsync()
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.QueryAsync<EmployeesByRoleDto>(
                "sp_GetEmployeesByRole",
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<IEnumerable<SalaryDistributionDto>> GetSalaryDistributionAsync()
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.QueryAsync<SalaryDistributionDto>(
                "sp_GetSalaryDistribution",
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<IEnumerable<RecentHireDto>> GetRecentHiresAsync(int topCount = 5)
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.QueryAsync<RecentHireDto>(
                "sp_GetRecentHires",
                new { TopCount = topCount },
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<IEnumerable<MonthlyHiringTrendDto>> GetMonthlyHiringTrendAsync()
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.QueryAsync<MonthlyHiringTrendDto>(
                "sp_GetMonthlyHiringTrend",
                commandType: CommandType.StoredProcedure
            );
        }
    }
}
