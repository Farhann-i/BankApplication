using BankApplication.Entity.Dto;
using BankApplication.Services.Repository.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BankApplication.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")] 
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public EmployeeController(IEmployeeRepository employeeRepository, IHttpContextAccessor httpContextAccessor)
        {
            _employeeRepository = employeeRepository;
            _httpContextAccessor = httpContextAccessor;
        }

        private string GetCurrentUsername()
        {
            return _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.Name)?.Value ?? "System";
        }

        
        [HttpGet]
        public async Task<IActionResult> GetAllEmployees()
        {
            var result = await _employeeRepository.GetAllEmployees();

            if (result.Errors.Count > 0)
            {
                return BadRequest(new { success = false, errors = result.Errors });
            }

            return Ok(new { success = true, data = result.Response });
        }

       
        [HttpGet("{id}")]
        public async Task<IActionResult> GetEmployeeById(int id)
        {
            var result = await _employeeRepository.GetEmployeeById(id);

            if (result.Errors.Count > 0)
            {
                return BadRequest(new { success = false, errors = result.Errors });
            }

            return Ok(new { success = true, data = result.Response });
        }

        
        [HttpPost]
        public async Task<IActionResult> CreateEmployee([FromBody] EmployeeDto employeeDto)
        {
            var createdBy = GetCurrentUsername();
            var result = await _employeeRepository.CreateEmployee(employeeDto, createdBy);

            if (result.Errors.Count > 0)
            {
                return BadRequest(new { success = false, errors = result.Errors });
            }

            return CreatedAtAction(nameof(GetEmployeeById), new { id = result.Response.EmployeeID }, new { success = true, data = result.Response });
        }

        
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmployee(int id, [FromBody] EmployeeDto employeeDto)
        {
            var modifiedBy = GetCurrentUsername();
            var result = await _employeeRepository.UpdateEmployee(id, employeeDto, modifiedBy);

            if (result.Errors.Count > 0)
            {
                return BadRequest(new { success = false, errors = result.Errors });
            }

            return Ok(new { success = true, message = "Employee updated successfully" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var deletedBy = GetCurrentUsername();
            var result = await _employeeRepository.DeleteEmployee(id, deletedBy);

            if (result.Errors.Count > 0)
            {
                return BadRequest(new { success = false, errors = result.Errors });
            }

            return Ok(new { success = true, message = "Employee deleted successfully" });
        }
    }
}
