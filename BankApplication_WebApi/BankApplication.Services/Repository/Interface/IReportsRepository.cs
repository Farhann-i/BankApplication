using BankApplication.Entity.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankApplication.Services.Repository.Interface
{
    public interface IReportsRepository
    {
        Task<Result<AccountSummaryDto>> GenerateAccountSummary(int accountId);
        Task<Result<BankStatementDto>> GenerateBankStatement(int accountId, int recordCount = 10);
        Task<Result<PassbookDto>> GeneratePassbook(int accountId);
    }
}
