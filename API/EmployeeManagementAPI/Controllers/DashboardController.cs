using EmployeeManagementAPI.DTOs;
using EmployeeManagementAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _dashboardService;
        private readonly ILogger<DashboardController> _logger;

        public DashboardController(IDashboardService dashboardService, ILogger<DashboardController> logger)
        {
            _dashboardService = dashboardService;
            _logger = logger;
        }

        [HttpGet("stats")]
        public async Task<ActionResult<DashboardStatsDto>> GetDashboardStats()
        {
            try
            {
                var stats = await _dashboardService.GetDashboardStatsAsync();
                return Ok(stats);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting dashboard stats");
                return StatusCode(500, new { message = "An error occurred while retrieving dashboard statistics" });
            }
        }

        [HttpGet("employees-by-department")]
        public async Task<ActionResult<IEnumerable<EmployeesByDepartmentDto>>> GetEmployeesByDepartment()
        {
            try
            {
                var data = await _dashboardService.GetEmployeesByDepartmentAsync();
                return Ok(data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting employees by department");
                return StatusCode(500, new { message = "An error occurred while retrieving employees by department" });
            }
        }

        [HttpGet("employees-by-role")]
        public async Task<ActionResult<IEnumerable<EmployeesByRoleDto>>> GetEmployeesByRole()
        {
            try
            {
                var data = await _dashboardService.GetEmployeesByRoleAsync();
                return Ok(data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting employees by role");
                return StatusCode(500, new { message = "An error occurred while retrieving employees by role" });
            }
        }

        [HttpGet("salary-distribution")]
        public async Task<ActionResult<IEnumerable<SalaryDistributionDto>>> GetSalaryDistribution()
        {
            try
            {
                var data = await _dashboardService.GetSalaryDistributionAsync();
                return Ok(data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting salary distribution");
                return StatusCode(500, new { message = "An error occurred while retrieving salary distribution" });
            }
        }

        [HttpGet("recent-hires")]
        public async Task<ActionResult<IEnumerable<RecentHireDto>>> GetRecentHires([FromQuery] int count = 5)
        {
            try
            {
                var data = await _dashboardService.GetRecentHiresAsync(count);
                return Ok(data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting recent hires");
                return StatusCode(500, new { message = "An error occurred while retrieving recent hires" });
            }
        }

        [HttpGet("monthly-hiring-trend")]
        public async Task<ActionResult<IEnumerable<MonthlyHiringTrendDto>>> GetMonthlyHiringTrend()
        {
            try
            {
                var data = await _dashboardService.GetMonthlyHiringTrendAsync();
                return Ok(data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting monthly hiring trend");
                return StatusCode(500, new { message = "An error occurred while retrieving monthly hiring trend" });
            }
        }
    }
}
