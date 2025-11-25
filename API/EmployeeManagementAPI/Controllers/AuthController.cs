using EmployeeManagementAPI.DTOs;
using EmployeeManagementAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;
        private readonly ITokenService _tokenService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(
            IEmployeeService employeeService,
            ITokenService tokenService,
            ILogger<AuthController> logger)
        {
            _employeeService = employeeService;
            _tokenService = tokenService;
            _logger = logger;
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<ActionResult<LoginResponseDto>> Login([FromBody] LoginRequestDto request)
        {
            try
            {
                var employee = await _employeeService.GetEmployeeByEmailAsync(request.Email);

                if (employee == null || !employee.IsActive)
                {
                    return Unauthorized(new { message = "Invalid email or password" });
                }

                // Verify password
                bool isPasswordValid = BCrypt.Net.BCrypt.Verify(request.Password, employee.PasswordHash);

                if (!isPasswordValid)
                {
                    return Unauthorized(new { message = "Invalid email or password" });
                }

                // Generate tokens
                var accessToken = _tokenService.GenerateAccessToken(
                    employee.EmployeeId,
                    employee.Email,
                    employee.RoleName
                );

                var refreshToken = _tokenService.GenerateRefreshToken();

                var response = new LoginResponseDto
                {
                    Token = accessToken,
                    RefreshToken = refreshToken,
                    User = new UserDto
                    {
                        EmployeeId = employee.EmployeeId,
                        FirstName = employee.FirstName,
                        LastName = employee.LastName,
                        Email = employee.Email,
                        Role = employee.RoleName,
                        DepartmentName = employee.DepartmentName
                    }
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during login");
                return StatusCode(500, new { message = "An error occurred during login" });
            }
        }

        [HttpPost("refresh-token")]
        [AllowAnonymous]
        public ActionResult<LoginResponseDto> RefreshToken([FromBody] RefreshTokenRequestDto request)
        {
            try
            {
                var principal = _tokenService.GetPrincipalFromExpiredToken(request.RefreshToken);

                if (principal == null)
                {
                    return Unauthorized(new { message = "Invalid refresh token" });
                }

                var employeeId = int.Parse(principal.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
                var email = principal.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value ?? "";
                var role = principal.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value ?? "";

                var newAccessToken = _tokenService.GenerateAccessToken(employeeId, email, role);
                var newRefreshToken = _tokenService.GenerateRefreshToken();

                var response = new LoginResponseDto
                {
                    Token = newAccessToken,
                    RefreshToken = newRefreshToken,
                    User = new UserDto
                    {
                        EmployeeId = employeeId,
                        Email = email,
                        Role = role
                    }
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during token refresh");
                return Unauthorized(new { message = "Invalid refresh token" });
            }
        }
    }
}
