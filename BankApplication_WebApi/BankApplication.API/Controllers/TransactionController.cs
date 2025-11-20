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
    public class TransactionController : ControllerBase
    {
        private readonly ITransactionRepository _transactionRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public TransactionController(ITransactionRepository transactionRepository, IHttpContextAccessor httpContextAccessor)
        {
            _transactionRepository = transactionRepository;
            _httpContextAccessor = httpContextAccessor;
        }

        private string GetCurrentUsername()
        {
            return _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.Name)?.Value ?? "System";
        }

        private string GetCurrentUserId()
        {
            return _httpContextAccessor.HttpContext?.User?.FindFirst("UserId")?.Value
                ?? _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? "System";
        }



        [HttpGet]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> GetAllTransactions()
        {
            var result = await _transactionRepository.GetAllTransactions();

            if (result.Errors.Count > 0)
            {
                return BadRequest(new { success = false, errors = result.Errors });
            }

            return Ok(new { success = true, data = result.Response });
        }

        
        [HttpGet("account/{accountId}")]
        public async Task<IActionResult> GetTransactionsByAccountId(int accountId)
        {
            var result = await _transactionRepository.GetTransactionsByAccountId(accountId);

            if (result.Errors.Count > 0)
            {
                return BadRequest(new { success = false, errors = result.Errors });
            }

            return Ok(new { success = true, data = result.Response });
        }

        
        [HttpGet("pending")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> GetPendingTransactions()
        {
            var result = await _transactionRepository.GetPendingTransactions();

            if (result.Errors.Count > 0)
            {
                return BadRequest(new { success = false, errors = result.Errors });
            }

            return Ok(new { success = true, data = result.Response });
        }

        
        [HttpGet("{id}")]
        public async Task<IActionResult> GetTransactionById(int id)
        {
            var result = await _transactionRepository.GetTransactionById(id);

            if (result.Errors.Count > 0)
            {
                return BadRequest(new { success = false, errors = result.Errors });
            }

            return Ok(new { success = true, data = result.Response });
        }

        
        [HttpPost]
        public async Task<IActionResult> InitiateTransaction([FromBody] TransactionDto transactionDto)
        {
            var createdBy = GetCurrentUsername();
            var result = await _transactionRepository.InitiateTransaction(transactionDto, createdBy);

            if (result.Errors.Count > 0)
            {
                return BadRequest(new { success = false, errors = result.Errors });
            }

            return CreatedAtAction(nameof(GetTransactionById), new { id = result.Response.TransactionID }, new { success = true, data = result.Response });
        }


        [HttpPost("{id}/verify")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> VerifyTransaction(int id)
        {
            var verifiedBy = GetCurrentUserId(); 
            var result = await _transactionRepository.VerifyTransaction(id, verifiedBy);

            if (result.Errors.Count > 0)
            {
                return BadRequest(new { success = false, errors = result.Errors });
            }

            return Ok(new { success = true, message = "Transaction verified successfully" });
        }

        
        [HttpPost("{id}/reject")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> RejectTransaction(int id)
        {
            var rejectedBy = GetCurrentUserId(); 
            var result = await _transactionRepository.RejectTransaction(id, rejectedBy);

            if (result.Errors.Count > 0)
            {
                return BadRequest(new { success = false, errors = result.Errors });
            }

            return Ok(new { success = true, message = "Transaction rejected successfully" });
        }


        /*  [HttpPost("{id}/verify")]
          [Authorize(Roles = "Admin,Manager")]
          public async Task<IActionResult> VerifyTransaction(int id)
          {
              var verifiedBy = GetCurrentUsername();
              var result = await _transactionRepository.VerifyTransaction(id, verifiedBy);

              if (result.Errors.Count > 0)
              {
                  return BadRequest(new { success = false, errors = result.Errors });
              }

              return Ok(new { success = true, message = "Transaction verified successfully" });
          }


          [HttpPost("{id}/reject")]
          [Authorize(Roles = "Admin,Manager")]
          public async Task<IActionResult> RejectTransaction(int id)
          {
              var rejectedBy = GetCurrentUsername();
              var result = await _transactionRepository.RejectTransaction(id, rejectedBy);

              if (result.Errors.Count > 0)
              {
                  return BadRequest(new { success = false, errors = result.Errors });
              }

              return Ok(new { success = true, message = "Transaction rejected successfully" });
          }*/


        [HttpPost("search")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> SearchTransactions([FromBody] TransactionSearchDto searchDto)
        {
            var result = await _transactionRepository.SearchTransactions(searchDto);

            if (result.Errors.Count > 0)
            {
                return BadRequest(new { success = false, errors = result.Errors });
            }

            return Ok(new { success = true, data = result.Response });
        }
    }
}

