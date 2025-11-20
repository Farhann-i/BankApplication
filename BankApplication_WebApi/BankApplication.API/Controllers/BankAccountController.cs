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
    [Authorize]
    public class BankAccountController : ControllerBase
    {
        private readonly IBankAccountRepository _bankAccountRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public BankAccountController(IBankAccountRepository bankAccountRepository, IHttpContextAccessor httpContextAccessor)
        {
            _bankAccountRepository = bankAccountRepository;
            _httpContextAccessor = httpContextAccessor;
        }

        private string GetCurrentUsername()
        {
            return _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.Name)?.Value ?? "System";
        }

      
        [HttpGet("customer/{customerId}")]
        public async Task<IActionResult> GetAccountsByCustomerId(int customerId)
        {
            var result = await _bankAccountRepository.GetAccountsByCustomerId(customerId);

            if (result.Errors.Count > 0)
            {
                return BadRequest(new { success = false, errors = result.Errors });
            }

            return Ok(new { success = true, data = result.Response });
        }

       
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAccountById(int id)
        {
            var result = await _bankAccountRepository.GetAccountById(id);

            if (result.Errors.Count > 0)
            {
                return BadRequest(new { success = false, errors = result.Errors });
            }

            return Ok(new { success = true, data = result.Response });
        }

        
        [HttpPost]
        //[Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> CreateAccount([FromBody] AccountDto accountDto)
        {
            var createdBy = GetCurrentUsername();
            var result = await _bankAccountRepository.CreateAccount(accountDto, createdBy);

            if (result.Errors.Count > 0)
            {
                return BadRequest(new { success = false, errors = result.Errors });
            }

            return CreatedAtAction(nameof(GetAccountById), new { id = result.Response.AccountID }, new { success = true, data = result.Response });
        }

       
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> CloseAccount(int id)
        {
            var deletedBy = GetCurrentUsername();
            var result = await _bankAccountRepository.CloseAccount(id, deletedBy);

            if (result.Errors.Count > 0)
            {
                return BadRequest(new { success = false, errors = result.Errors });
            }

            return Ok(new { success = true, message = "Account closed successfully" });
        }
    }
}