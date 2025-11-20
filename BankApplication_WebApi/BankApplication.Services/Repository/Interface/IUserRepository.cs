using BankApplication.Entity.Dto;
using BankApplication.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankApplication.Services.Repository.Interface
{
    public interface IUserRepository
    {
        Task<Result<UserResponse>> Authenticate(UserRequest request);
        Task<Result<UserResponse>> Register(UserRequest request, string role);
        Task<Result<bool>> ChangePassword(ChangePasswordRequest request, string userId);
        Task<Result<bool>> ValidateUser(UserRequest request);

        Task<ApplicationUser> GetUserByUsername(string username);
    }
}
