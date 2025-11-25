using EmployeeManagementAPI.DTOs;
using EmployeeManagementAPI.Models;
using EmployeeManagementAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;
        private readonly ILogger<EmployeesController> _logger;

        public EmployeesController(IEmployeeService employeeService, ILogger<EmployeesController> logger)
        {
            _employeeService = employeeService;
            _logger = logger;
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<IEnumerable<EmployeeDto>>> GetAllEmployees()
        {
            try
            {
                var employees = await _employeeService.GetAllEmployeesAsync();
                var employeeDtos = employees.Select(e => new EmployeeDto
                {
                    EmployeeId = e.EmployeeId,
                    FirstName = e.FirstName,
                    LastName = e.LastName,
                    Email = e.Email,
                    Phone = e.Phone,
                    DepartmentId = e.DepartmentId,
                    DepartmentName = e.DepartmentName,
                    RoleId = e.RoleId,
                    RoleName = e.RoleName,
                    DateOfBirth = e.DateOfBirth,
                    HireDate = e.HireDate,
                    Salary = e.Salary,
                    IsActive = e.IsActive
                });

                return Ok(employeeDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all employees");
                return StatusCode(500, new { message = "An error occurred while retrieving employees" });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<EmployeeDto>> GetEmployeeById(int id)
        {
            try
            {
                var employee = await _employeeService.GetEmployeeByIdAsync(id);

                if (employee == null)
                {
                    return NotFound(new { message = "Employee not found" });
                }

                var employeeDto = new EmployeeDto
                {
                    EmployeeId = employee.EmployeeId,
                    FirstName = employee.FirstName,
                    LastName = employee.LastName,
                    Email = employee.Email,
                    Phone = employee.Phone,
                    DepartmentId = employee.DepartmentId,
                    DepartmentName = employee.DepartmentName,
                    RoleId = employee.RoleId,
                    RoleName = employee.RoleName,
                    DateOfBirth = employee.DateOfBirth,
                    HireDate = employee.HireDate,
                    Salary = employee.Salary,
                    IsActive = employee.IsActive
                };

                return Ok(employeeDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting employee by ID");
                return StatusCode(500, new { message = "An error occurred while retrieving the employee" });
            }
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<EmployeeDto>> CreateEmployee([FromBody] CreateEmployeeDto createDto)
        {
            try
            {
                var passwordHash = BCrypt.Net.BCrypt.HashPassword(createDto.Password);

                var employee = new Employee
                {
                    FirstName = createDto.FirstName,
                    LastName = createDto.LastName,
                    Email = createDto.Email,
                    Phone = createDto.Phone,
                    DepartmentId = createDto.DepartmentId,
                    RoleId = createDto.RoleId,
                    PasswordHash = passwordHash,
                    DateOfBirth = createDto.DateOfBirth,
                    HireDate = createDto.HireDate,
                    Salary = createDto.Salary
                };

                var createdEmployee = await _employeeService.CreateEmployeeAsync(employee);

                var employeeDto = new EmployeeDto
                {
                    EmployeeId = createdEmployee.EmployeeId,
                    FirstName = createdEmployee.FirstName,
                    LastName = createdEmployee.LastName,
                    Email = createdEmployee.Email,
                    Phone = createdEmployee.Phone,
                    DepartmentId = createdEmployee.DepartmentId,
                    DepartmentName = createdEmployee.DepartmentName,
                    RoleId = createdEmployee.RoleId,
                    RoleName = createdEmployee.RoleName,
                    DateOfBirth = createdEmployee.DateOfBirth,
                    HireDate = createdEmployee.HireDate,
                    Salary = createdEmployee.Salary,
                    IsActive = createdEmployee.IsActive
                };

                return CreatedAtAction(nameof(GetEmployeeById), new { id = employeeDto.EmployeeId }, employeeDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating employee");
                return StatusCode(500, new { message = "An error occurred while creating the employee" });
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<EmployeeDto>> UpdateEmployee(int id, [FromBody] UpdateEmployeeDto updateDto)
        {
            try
            {
                if (id != updateDto.EmployeeId)
                {
                    return BadRequest(new { message = "ID mismatch" });
                }

                var employee = new Employee
                {
                    EmployeeId = updateDto.EmployeeId,
                    FirstName = updateDto.FirstName,
                    LastName = updateDto.LastName,
                    Email = updateDto.Email,
                    Phone = updateDto.Phone,
                    DepartmentId = updateDto.DepartmentId,
                    RoleId = updateDto.RoleId,
                    DateOfBirth = updateDto.DateOfBirth,
                    HireDate = updateDto.HireDate,
                    Salary = updateDto.Salary,
                    IsActive = updateDto.IsActive
                };

                var updatedEmployee = await _employeeService.UpdateEmployeeAsync(employee);

                var employeeDto = new EmployeeDto
                {
                    EmployeeId = updatedEmployee.EmployeeId,
                    FirstName = updatedEmployee.FirstName,
                    LastName = updatedEmployee.LastName,
                    Email = updatedEmployee.Email,
                    Phone = updatedEmployee.Phone,
                    DepartmentId = updatedEmployee.DepartmentId,
                    DepartmentName = updatedEmployee.DepartmentName,
                    RoleId = updatedEmployee.RoleId,
                    RoleName = updatedEmployee.RoleName,
                    DateOfBirth = updatedEmployee.DateOfBirth,
                    HireDate = updatedEmployee.HireDate,
                    Salary = updatedEmployee.Salary,
                    IsActive = updatedEmployee.IsActive
                };

                return Ok(employeeDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating employee");
                return StatusCode(500, new { message = "An error occurred while updating the employee" });
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> DeleteEmployee(int id)
        {
            try
            {
                await _employeeService.DeleteEmployeeAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting employee");
                return StatusCode(500, new { message = "An error occurred while deleting the employee" });
            }
        }

        [HttpGet("search")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<IEnumerable<EmployeeDto>>> SearchEmployees([FromQuery] string term)
        {
            try
            {
                var employees = await _employeeService.SearchEmployeesAsync(term);
                var employeeDtos = employees.Select(e => new EmployeeDto
                {
                    EmployeeId = e.EmployeeId,
                    FirstName = e.FirstName,
                    LastName = e.LastName,
                    Email = e.Email,
                    Phone = e.Phone,
                    DepartmentId = e.DepartmentId,
                    DepartmentName = e.DepartmentName,
                    RoleId = e.RoleId,
                    RoleName = e.RoleName,
                    DateOfBirth = e.DateOfBirth,
                    HireDate = e.HireDate,
                    Salary = e.Salary,
                    IsActive = e.IsActive
                });

                return Ok(employeeDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching employees");
                return StatusCode(500, new { message = "An error occurred while searching employees" });
            }
        }
    }
}
