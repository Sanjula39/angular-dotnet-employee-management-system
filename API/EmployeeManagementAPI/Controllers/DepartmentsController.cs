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
    public class DepartmentsController : ControllerBase
    {
        private readonly IDepartmentService _departmentService;
        private readonly ILogger<DepartmentsController> _logger;

        public DepartmentsController(IDepartmentService departmentService, ILogger<DepartmentsController> logger)
        {
            _departmentService = departmentService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<DepartmentDto>>> GetAllDepartments()
        {
            try
            {
                var departments = await _departmentService.GetAllDepartmentsAsync();
                var departmentDtos = departments.Select(d => new DepartmentDto
                {
                    DepartmentId = d.DepartmentId,
                    DepartmentName = d.DepartmentName,
                    Description = d.Description,
                    ManagerId = d.ManagerId,
                    ManagerName = d.ManagerName,
                    IsActive = d.IsActive,
                    EmployeeCount = d.EmployeeCount
                });

                return Ok(departmentDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all departments");
                return StatusCode(500, new { message = "An error occurred while retrieving departments" });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<DepartmentDto>> GetDepartmentById(int id)
        {
            try
            {
                var department = await _departmentService.GetDepartmentByIdAsync(id);

                if (department == null)
                {
                    return NotFound(new { message = "Department not found" });
                }

                var departmentDto = new DepartmentDto
                {
                    DepartmentId = department.DepartmentId,
                    DepartmentName = department.DepartmentName,
                    Description = department.Description,
                    ManagerId = department.ManagerId,
                    ManagerName = department.ManagerName,
                    IsActive = department.IsActive,
                    EmployeeCount = department.EmployeeCount
                };

                return Ok(departmentDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting department by ID");
                return StatusCode(500, new { message = "An error occurred while retrieving the department" });
            }
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<DepartmentDto>> CreateDepartment([FromBody] CreateDepartmentDto createDto)
        {
            try
            {
                var department = new Department
                {
                    DepartmentName = createDto.DepartmentName,
                    Description = createDto.Description,
                    ManagerId = createDto.ManagerId
                };

                var createdDepartment = await _departmentService.CreateDepartmentAsync(department);

                var departmentDto = new DepartmentDto
                {
                    DepartmentId = createdDepartment.DepartmentId,
                    DepartmentName = createdDepartment.DepartmentName,
                    Description = createdDepartment.Description,
                    ManagerId = createdDepartment.ManagerId,
                    ManagerName = createdDepartment.ManagerName,
                    IsActive = createdDepartment.IsActive,
                    EmployeeCount = createdDepartment.EmployeeCount
                };

                return CreatedAtAction(nameof(GetDepartmentById), new { id = departmentDto.DepartmentId }, departmentDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating department");
                return StatusCode(500, new { message = "An error occurred while creating the department" });
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<DepartmentDto>> UpdateDepartment(int id, [FromBody] UpdateDepartmentDto updateDto)
        {
            try
            {
                if (id != updateDto.DepartmentId)
                {
                    return BadRequest(new { message = "ID mismatch" });
                }

                var department = new Department
                {
                    DepartmentId = updateDto.DepartmentId,
                    DepartmentName = updateDto.DepartmentName,
                    Description = updateDto.Description,
                    ManagerId = updateDto.ManagerId,
                    IsActive = updateDto.IsActive
                };

                var updatedDepartment = await _departmentService.UpdateDepartmentAsync(department);

                var departmentDto = new DepartmentDto
                {
                    DepartmentId = updatedDepartment.DepartmentId,
                    DepartmentName = updatedDepartment.DepartmentName,
                    Description = updatedDepartment.Description,
                    ManagerId = updatedDepartment.ManagerId,
                    ManagerName = updatedDepartment.ManagerName,
                    IsActive = updatedDepartment.IsActive,
                    EmployeeCount = updatedDepartment.EmployeeCount
                };

                return Ok(departmentDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating department");
                return StatusCode(500, new { message = "An error occurred while updating the department" });
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> DeleteDepartment(int id)
        {
            try
            {
                await _departmentService.DeleteDepartmentAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting department");
                return StatusCode(500, new { message = "An error occurred while deleting the department" });
            }
        }

        [HttpGet("{id}/employees")]
        public async Task<ActionResult<IEnumerable<Employee>>> GetDepartmentEmployees(int id)
        {
            try
            {
                var employees = await _departmentService.GetDepartmentEmployeesAsync(id);
                return Ok(employees);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting department employees");
                return StatusCode(500, new { message = "An error occurred while retrieving department employees" });
            }
        }
    }
}
