using BankApplication.Entity.Dto;
using BankApplication.Services.Repository.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;

namespace BankApplication.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CustomerController(ICustomerRepository customerRepository, IHttpContextAccessor httpContextAccessor)
        {
            _customerRepository = customerRepository;
            _httpContextAccessor = httpContextAccessor;
        }

        private string GetCurrentUsername()
        {
            return _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.Name)?.Value ?? "System";
        }

        private string GetCurrentUserId()
        {
            return _httpContextAccessor.HttpContext?.User?.FindFirst("UserId")?.Value;
        }

        private bool IsInRole(string role)
        {
            return _httpContextAccessor.HttpContext?.User?.IsInRole(role) ?? false;
        }

        
        [HttpGet]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> GetAllCustomers()
        {
            var result = await _customerRepository.GetAllCustomers();

            if (result.Errors.Count > 0)
            {
                return BadRequest(new { success = false, errors = result.Errors });
            }

            return Ok(new { success = true, data = result.Response });
        }

        
        /// Get customer by ID with IDOR protection
        /// Customer: Can only view their own profile
      
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCustomerById(int id)
        {
            
            if (IsInRole("Customer"))
            {
                
                var currentUserId = GetCurrentUserId();
                var currentCustomer = await _customerRepository.GetCustomerByUserId(currentUserId);

                if (currentCustomer.Errors.Count > 0)
                {
                    return BadRequest(new { success = false, errors = currentCustomer.Errors });
                }

                
                if (currentCustomer.Response.CustomerID != id)
                {
                    return Forbid(); 
                }
            }

            
            var result = await _customerRepository.GetCustomerById(id);

            if (result.Errors.Count > 0)
            {
                return BadRequest(new { success = false, errors = result.Errors });
            }

            return Ok(new { success = true, data = result.Response });
        }

       
        [HttpGet("my-profile")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> GetMyProfile()
        {
            var currentUserId = GetCurrentUserId();
            var result = await _customerRepository.GetCustomerByUserId(currentUserId);

            if (result.Errors.Count > 0)
            {
                return BadRequest(new { success = false, errors = result.Errors });
            }

            return Ok(new { success = true, data = result.Response });
        }

       
        [HttpGet("user/{userId}")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> GetCustomerByUserId(string userId)
        {
            var result = await _customerRepository.GetCustomerByUserId(userId);

            if (result.Errors.Count > 0)
            {
                return BadRequest(new { success = false, errors = result.Errors });
            }

            return Ok(new { success = true, data = result.Response });
        }

       
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> UpdateCustomer(int id, [FromBody] CustomerDto customerDto)
        {
            var modifiedBy = GetCurrentUsername();
            var result = await _customerRepository.UpdateCustomer(id, customerDto, modifiedBy);

            if (result.Errors.Count > 0)
            {
                return BadRequest(new { success = false, errors = result.Errors });
            }

            return Ok(new { success = true, message = "Customer updated successfully" });
        }

       
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> DeleteCustomer(int id)
        {
            var deletedBy = GetCurrentUsername();
            var result = await _customerRepository.DeleteCustomer(id, deletedBy);

            if (result.Errors.Count > 0)
            {
                return BadRequest(new { success = false, errors = result.Errors });
            }

            return Ok(new { success = true, message = "Customer deleted successfully" });
        }

        
        [HttpPost("{id}/deactivate")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> DeactivateCustomer(int id)
        {
            var deletedBy = GetCurrentUsername();
            var result = await _customerRepository.DeactivateCustomer(id, deletedBy);

            if (result.Errors.Count > 0)
            {
                return BadRequest(new { success = false, errors = result.Errors });
            }

            return Ok(new { success = true, message = "Customer deactivated successfully" });
        }
    }
}
