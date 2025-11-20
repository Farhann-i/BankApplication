using BankApplication.Services.Repository.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BankApplication.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ReportsController : ControllerBase
    {
        private readonly IReportsRepository _reportsRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ReportsController(
            IReportsRepository reportsRepository,
            ICustomerRepository customerRepository,
            IHttpContextAccessor httpContextAccessor)
        {
            _reportsRepository = reportsRepository;
            _customerRepository = customerRepository;
            _httpContextAccessor = httpContextAccessor;
        }

        private string GetCurrentUserId()
        {
            return _httpContextAccessor.HttpContext?.User?.FindFirst("UserId")?.Value;
        }

        private bool IsInRole(string role)
        {
            return _httpContextAccessor.HttpContext?.User?.IsInRole(role) ?? false;
        }

       
        [HttpGet("account-summary/{accountId}")]
        public async Task<IActionResult> GenerateAccountSummary(int accountId)
        {
            // IDOR Protection for customers
            if (IsInRole("Customer"))
            {
                var currentUserId = GetCurrentUserId();
                var customer = await _customerRepository.GetCustomerByUserId(currentUserId);

                if (customer.Errors.Count > 0)
                {
                    return BadRequest(new { success = false, errors = customer.Errors });
                }

               
                var customerAccounts = customer.Response.BankAccounts;
                if (!customerAccounts.Any(a => a.AccountID == accountId))
                {
                    return Forbid(); 
                }
            }

            var result = await _reportsRepository.GenerateAccountSummary(accountId);

            if (result.Errors.Count > 0)
            {
                return BadRequest(new { success = false, errors = result.Errors });
            }

            return Ok(new { success = true, data = result.Response });
        }

        
        [HttpGet("bank-statement/{accountId}")]
        public async Task<IActionResult> GenerateBankStatement(int accountId, [FromQuery] int recordCount = 10)
        {
            
            if (IsInRole("Customer"))
            {
                var currentUserId = GetCurrentUserId();
                var customer = await _customerRepository.GetCustomerByUserId(currentUserId);

                if (customer.Errors.Count > 0)
                {
                    return BadRequest(new { success = false, errors = customer.Errors });
                }

                
                var customerAccounts = customer.Response.BankAccounts;
                if (!customerAccounts.Any(a => a.AccountID == accountId))
                {
                    return Forbid();
                }
            }

            var result = await _reportsRepository.GenerateBankStatement(accountId, recordCount);

            if (result.Errors.Count > 0)
            {
                return BadRequest(new { success = false, errors = result.Errors });
            }

            return Ok(new { success = true, data = result.Response });
        }

      
        [HttpGet("passbook/{accountId}")]
        public async Task<IActionResult> GeneratePassbook(int accountId)
        {
            
            if (IsInRole("Customer"))
            {
                var currentUserId = GetCurrentUserId();
                var customer = await _customerRepository.GetCustomerByUserId(currentUserId);

                if (customer.Errors.Count > 0)
                {
                    return BadRequest(new { success = false, errors = customer.Errors });
                }

                
                var customerAccounts = customer.Response.BankAccounts;
                if (!customerAccounts.Any(a => a.AccountID == accountId))
                {
                    return Forbid();
                }
            }

            var result = await _reportsRepository.GeneratePassbook(accountId);

            if (result.Errors.Count > 0)
            {
                return BadRequest(new { success = false, errors = result.Errors });
            }

            return Ok(new { success = true, data = result.Response });
        }
    }
}