namespace EmployeeManagementAPI.DTOs
{
    public class DashboardStatsDto
    {
        public int TotalEmployees { get; set; }
        public int TotalDepartments { get; set; }
        public decimal AverageSalary { get; set; }
        public int NewHiresThisMonth { get; set; }
    }

    public class EmployeesByDepartmentDto
    {
        public string DepartmentName { get; set; } = string.Empty;
        public int EmployeeCount { get; set; }
    }

    public class EmployeesByRoleDto
    {
        public string RoleName { get; set; } = string.Empty;
        public int EmployeeCount { get; set; }
    }

    public class SalaryDistributionDto
    {
        public string SalaryRange { get; set; } = string.Empty;
        public int EmployeeCount { get; set; }
    }

    public class RecentHireDto
    {
        public int EmployeeId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? DepartmentName { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public DateTime HireDate { get; set; }
    }

    public class MonthlyHiringTrendDto
    {
        public string Month { get; set; } = string.Empty;
        public int HireCount { get; set; }
    }
}
