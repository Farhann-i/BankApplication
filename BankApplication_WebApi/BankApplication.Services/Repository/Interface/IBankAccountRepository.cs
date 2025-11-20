using BankApplication.Entity.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankApplication.Services.Repository.Interface
{
    public interface IBankAccountRepository
    {
        Task<Result<List<AccountDto>>> GetAccountsByCustomerId(int customerId);
        Task<Result<AccountDto>> GetAccountById(int id);
        Task<Result<AccountDto>> CreateAccount(AccountDto accountDto, string createdBy);
        Task<Result<bool>> CloseAccount(int id, string deletedBy);
    }
}
