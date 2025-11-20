using BankApplication.Entity.Data;
using BankApplication.Entity.Dto;
using BankApplication.Entity.Models;
using BankApplication.Services.Repository.Interface;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankApplication.Services.Repository.Implimentation
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;
        public readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public UserRepository(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager)
        {
            _context = context;
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public async Task<Result<UserResponse>> Authenticate(UserRequest request)
        {
            Result<UserResponse> response = new();

            try
            {
                var user = await _userManager.FindByNameAsync(request.UserName);

                if (user == null || !user.IsActive || user.IsDeleted)
                {
                    response.Errors.Add(new Errors
                    {
                        ErrorCode = "101",
                        ErrorMessage = "Invalid username or password"
                    });
                    return response;
                }

                var result = await _signInManager.CheckPasswordSignInAsync(user, request.Password, false);

                if (!result.Succeeded)
                {
                    response.Errors.Add(new Errors
                    {
                        ErrorCode = "101",
                        ErrorMessage = "Invalid username or password"
                    });
                    return response;
                }

                var roles = await _userManager.GetRolesAsync(user);

                response.Response = new UserResponse
                {
                    Id = user.Id,
                    UserName = user.UserName,
                    FullName = user.FullName,
                    Roles = roles.ToList(),
                    //MustChangePassword = user.MustChangePassword,
                    Token = null,
                    
                };
            }
            catch (Exception ex)
            {
                response.Errors.Add(new Errors
                {
                    ErrorCode = "100",
                    ErrorMessage = ex.Message
                });
            }

            return response;
        }

        public async Task<Result<UserResponse>> Register(UserRequest request, string role)
        {
            Result<UserResponse> response = new();

            try
            {
               
                var existingUser = await _userManager.FindByNameAsync(request.UserName);
                if (existingUser != null)
                {
                    response.Errors.Add(new Errors
                    {
                        ErrorCode = "102",
                        ErrorMessage = "Username already exists"
                    });
                    return response;
                }

                var user = new ApplicationUser
                {
                    UserName = request.UserName,
                    Email = request.UserName + "@bankapp.com",
                    FullName = request.UserName,
                    EmailConfirmed = true,
                    IsActive = true
                };

                var result = await _userManager.CreateAsync(user, request.Password);

                if (!result.Succeeded)
                {
                    foreach (var error in result.Errors)
                    {
                        response.Errors.Add(new Errors
                        {
                            ErrorCode = "103",
                            ErrorMessage = error.Description
                        });
                    }
                    return response;
                }

               
                if (!string.IsNullOrEmpty(role))
                {
                    await _userManager.AddToRoleAsync(user, role);
                }

                var roles = await _userManager.GetRolesAsync(user);

                response.Response = new UserResponse
                {
                    Id = user.Id,
                    UserName = user.UserName,
                    FullName = user.FullName,
                    Roles = roles.ToList(),
                    Token = null
                };
            }
            catch (Exception ex)
            {
                response.Errors.Add(new Errors
                {
                    ErrorCode = "100",
                    ErrorMessage = ex.Message
                });
            }

            return response;
        }

        public async Task<Result<bool>> ChangePassword(ChangePasswordRequest request, string userId)
        {
            Result<bool> response = new();

            try
            {
                var user = await _userManager.FindByIdAsync(userId);

                if (user == null || !user.IsActive || user.IsDeleted)
                {
                    response.Errors.Add(new Errors
                    {
                        ErrorCode = "104",
                        ErrorMessage = "User not found"
                    });
                    return response;
                }

                var result = await _userManager.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);

                if (!result.Succeeded)
                {
                    foreach (var error in result.Errors)
                    {
                        response.Errors.Add(new Errors
                        {
                            ErrorCode = "105",
                            ErrorMessage = error.Description
                        });
                    }
                    return response;
                }

                response.Response = true;
            }
            catch (Exception ex)
            {
                response.Errors.Add(new Errors
                {
                    ErrorCode = "100",
                    ErrorMessage = ex.Message
                });
            }

            return response;
        }


        public async Task<Result<bool>> ValidateUser(UserRequest request)
        {
            Result<bool> response = new();

            try
            {
                var user = await _userManager.FindByNameAsync(request.UserName);

                if (user == null || !user.IsActive || user.IsDeleted)
                {
                    response.Response = false;
                    return response;
                }

                var passwordValid = await _signInManager.CheckPasswordSignInAsync(user, request.Password, false);

                response.Response = passwordValid.Succeeded;
            }
            catch (Exception ex)
            {
                response.Errors.Add(new Errors
                {
                    ErrorCode = "100",
                    ErrorMessage = ex.Message
                });
                response.Response = false;
            }

            return response;
        }

        public async Task<ApplicationUser> GetUserByUsername(string username)
        {
            return await _userManager.FindByNameAsync(username);
        }

    }

}