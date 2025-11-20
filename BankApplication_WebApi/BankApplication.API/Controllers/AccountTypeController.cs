using BankApplication.Entity.Dto;
using BankApplication.Services.Repository.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BankApplication.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountTypeController : ControllerBase
    {
        private readonly IAccountTypeRepository _accountTypeRepository;

        public AccountTypeController(IAccountTypeRepository accountTypeRepository)
        {
            _accountTypeRepository = accountTypeRepository;
        }

        
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAllAccountTypes()
        {
            var result = await _accountTypeRepository.GetAllAccountTypes();

            if (result.Errors.Count > 0)
            {
                return BadRequest(new { success = false, errors = result.Errors });
            }

            return Ok(new { success = true, data = result.Response });
        }

       
        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetAccountTypeById(int id)
        {
            var result = await _accountTypeRepository.GetAccountTypeById(id);

            if (result.Errors.Count > 0)
            {
                return BadRequest(new { success = false, errors = result.Errors });
            }

            return Ok(new { success = true, data = result.Response });
        }

        
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateAccountType([FromBody] AccountTypeDto accountTypeDto)
        {
            var result = await _accountTypeRepository.CreateAccountType(accountTypeDto);

            if (result.Errors.Count > 0)
            {
                return BadRequest(new { success = false, errors = result.Errors });
            }

            return CreatedAtAction(nameof(GetAccountTypeById), new { id = result.Response.AccountTypeID }, new { success = true, data = result.Response });
        }

        
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateAccountType(int id, [FromBody] AccountTypeDto accountTypeDto)
        {
            var result = await _accountTypeRepository.UpdateAccountType(id, accountTypeDto);

            if (result.Errors.Count > 0)
            {
                return BadRequest(new { success = false, errors = result.Errors });
            }

            return Ok(new { success = true, message = "Account type updated successfully" });
        }

       
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteAccountType(int id)
        {
            var result = await _accountTypeRepository.DeleteAccountType(id);

            if (result.Errors.Count > 0)
            {
                return BadRequest(new { success = false, errors = result.Errors });
            }

            return Ok(new { success = true, message = "Account type deleted successfully" });
        }
    }
}
