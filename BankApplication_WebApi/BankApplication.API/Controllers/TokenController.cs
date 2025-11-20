using BankApplication.API.Helpers;
using BankApplication.Entity.Dto;
using BankApplication.Entity.Models;
using BankApplication.Services.Repository.Interface;
using BankApplication.Services.Repository.Implimentation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BankApplication.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TokenController : ControllerBase
    {
        private readonly IUserRepository _userRepository;
        private readonly JwtTokenService _jwtTokenService;

        public TokenController(IUserRepository userRepository, JwtTokenService jwtTokenService)
        {
            _userRepository = userRepository;
            _jwtTokenService = jwtTokenService;
        }

        
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] UserRequest request)
        {
            var result = await _userRepository.Authenticate(request);

            if (result.Errors.Count > 0)
            {
                return BadRequest(new
                {
                    success = false,
                    errors = result.Errors
                });
            }

         
            var user = await _userRepository.GetUserByUsername(request.UserName);
            if (user != null)
            {
                var token = await _jwtTokenService.GenerateJwtToken(user);
                result.Response.Token = token;
            }

            return Ok(new
            {
                success = true,
                data = result.Response
            });
        }

       
        [HttpPost("register")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Register([FromBody] UserRequest request, [FromQuery] string role = "Customer")
        {
            var result = await _userRepository.Register(request, role);

            if (result.Errors.Count > 0)
            {
                return BadRequest(new
                {
                    success = false,
                    errors = result.Errors
                });
            }

            return Ok(new
            {
                success = true,
                data = result.Response
            });
        }

        
        [HttpPost("change-password")]
        [Authorize]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
        {
            var userId = User.FindFirst("UserId")?.Value;

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new
                {
                    success = false,
                    message = "User not authenticated"
                });
            }

            var result = await _userRepository.ChangePassword(request, userId);

            if (result.Errors.Count > 0)
            {
                return BadRequest(new
                {
                    success = false,
                    errors = result.Errors
                });
            }

            return Ok(new
            {
                success = true,
                message = "Password changed successfully"
            });
        }

       
        [HttpPost("validate")]
        [AllowAnonymous]
        public async Task<IActionResult> ValidateUser([FromBody] UserRequest request)
        {
            var result = await _userRepository.ValidateUser(request);

            if (result.Errors.Count > 0)
            {
                return BadRequest(new
                {
                    success = false,
                    errors = result.Errors
                });
            }

            return Ok(new
            {
                success = true,
                isValid = result.Response
            });
        }
    }
}