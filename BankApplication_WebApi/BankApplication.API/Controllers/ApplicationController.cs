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
    public class ApplicationController : ControllerBase
    {
        private readonly IApplicationRepository _applicationRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ApplicationController(IApplicationRepository applicationRepository, IHttpContextAccessor httpContextAccessor)
        {
            _applicationRepository = applicationRepository;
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
        public async Task<IActionResult> GetAllApplications()
        {
            var result = await _applicationRepository.GetAllApplications();

            if (result.Errors.Count > 0)
            {
                return BadRequest(new { success = false, errors = result.Errors });
            }

            return Ok(new { success = true, data = result.Response });
        }

       
        [HttpGet("pending")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> GetPendingApplications()
        {
            var result = await _applicationRepository.GetPendingApplications();

            if (result.Errors.Count > 0)
            {
                return BadRequest(new { success = false, errors = result.Errors });
            }

            return Ok(new { success = true, data = result.Response });
        }

        
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> GetApplicationById(int id)
        {
            var result = await _applicationRepository.GetApplicationById(id);

            if (result.Errors.Count > 0)
            {
                return BadRequest(new { success = false, errors = result.Errors });
            }

            return Ok(new { success = true, data = result.Response });
        }

        
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> SubmitApplication([FromBody] ApplicationDto applicationDto)
        {
            var result = await _applicationRepository.SubmitApplication(applicationDto);

            if (result.Errors.Count > 0)
            {
                return BadRequest(new { success = false, errors = result.Errors });
            }

            return CreatedAtAction(nameof(GetApplicationById), new { id = result.Response.ApplicationID }, new { success = true, data = result.Response });
        }

        
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> UpdateApplication(int id, [FromBody] ApplicationDto applicationDto)
        {
            var modifiedBy = GetCurrentUsername();
            var result = await _applicationRepository.UpdateApplication(id, applicationDto, modifiedBy);

            if (result.Errors.Count > 0)
            {
                return BadRequest(new { success = false, errors = result.Errors });
            }

            return Ok(new { success = true, message = "Application updated successfully" });
        }

        
        [HttpPost("{id}/approve")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> ApproveApplication(int id)
        {
            var approvedBy = GetCurrentUsername();
            var result = await _applicationRepository.ApproveApplication(id, approvedBy);

            if (result.Errors.Count > 0)
            {
                return BadRequest(new { success = false, errors = result.Errors });
            }

            return Ok(new { success = true, message = "Application approved successfully", data = result.Response });
        }


        // ⭐ UPDATED: Reject Application - Now uses GetCurrentUserId()
        [HttpPost("{id}/reject")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> RejectApplication(int id, [FromBody] RejectApplicationDto model)
        {
            var rejectedBy = GetCurrentUserId(); // ⭐ CHANGED from GetCurrentUsername()
            var result = await _applicationRepository.RejectApplication(id, rejectedBy, model.Reason);

            if (result.Errors.Count > 0)
            {
                return BadRequest(new { success = false, errors = result.Errors });
            }

            return Ok(new { success = true, message = "Application rejected successfully" });
        }
    }


}
