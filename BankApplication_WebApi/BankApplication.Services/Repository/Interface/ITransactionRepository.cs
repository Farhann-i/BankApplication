using BankApplication.Entity.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankApplication.Services.Repository.Interface
{
    public interface ITransactionRepository
    {
        Task<Result<List<TransactionDto>>> GetAllTransactions();
        Task<Result<List<TransactionDto>>> GetTransactionsByAccountId(int accountId);
        Task<Result<List<TransactionDto>>> GetPendingTransactions();
        Task<Result<TransactionDto>> GetTransactionById(int id);
        Task<Result<TransactionDto>> InitiateTransaction(TransactionDto transactionDto, string createdBy);
        Task<Result<bool>> VerifyTransaction(int transactionId, string verifiedBy);
        Task<Result<bool>> RejectTransaction(int transactionId, string rejectedBy);
        Task<Result<List<TransactionDto>>> SearchTransactions(TransactionSearchDto searchDto);
    }
}
