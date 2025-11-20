using BankApplication.Entity.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankApplication.Services.Repository.Interface
{
    public interface IAccountTypeRepository
    {
        Task<Result<List<AccountTypeDto>>> GetAllAccountTypes();
        Task<Result<AccountTypeDto>> GetAccountTypeById(int id);
        Task<Result<AccountTypeDto>> CreateAccountType(AccountTypeDto accountTypeDto);
        Task<Result<bool>> UpdateAccountType(int id, AccountTypeDto accountTypeDto);
        Task<Result<bool>> DeleteAccountType(int id);
    }
}
