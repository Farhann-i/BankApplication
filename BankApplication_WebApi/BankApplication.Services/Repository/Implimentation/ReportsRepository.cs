using BankApplication.Entity.Data;
using BankApplication.Entity.Dto;
using BankApplication.Entity.Enums;
using BankApplication.Services.Repository.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankApplication.Services.Repository.Implimentation
{
    public class ReportsRepository : IReportsRepository
    {
        private readonly ApplicationDbContext _context;

        public ReportsRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Result<AccountSummaryDto>> GenerateAccountSummary(int accountId)
        {
            Result<AccountSummaryDto> response = new();

            try
            {
                var account = await _context.Accounts
                    .Where(a => a.AccountID == accountId && !a.IsDeleted)
                    .Include(a => a.Customer)
                        .ThenInclude(c => c.ApplicationUser)
                    .Include(a => a.AccountType)
                    .Include(a => a.TransactionHistory.Where(t => !t.IsDeleted && t.Status == TransactionStatus.Approved))
                    .FirstOrDefaultAsync();

                if (account == null)
                {
                    response.Errors.Add(new Errors
                    {
                        ErrorCode = "501",
                        ErrorMessage = "Account not found"
                    });
                    return response;
                }

                var totalDeposits = account.TransactionHistory
                    .Where(t => t.TransactionType == TransactionType.Deposit ||
                               (t.TransactionType == TransactionType.Transfer && t.BeneficiaryAccountID == accountId))
                    .Sum(t => t.Amount);

                var totalWithdrawals = account.TransactionHistory
                    .Where(t => t.TransactionType == TransactionType.Withdrawal ||
                               (t.TransactionType == TransactionType.Transfer && t.AccountID == accountId))
                    .Sum(t => t.Amount);

                var accountSummary = new AccountSummaryDto
                {
                    AccountNumber = account.AccountNumber,
                    CustomerName = account.Customer.ApplicationUser.FullName,
                    AccountTypeName = account.AccountType.TypeName,
                    CurrentBalance = account.Balance,
                    ActivatedOn = account.ActivatedOn,
                    TotalTransactions = account.TransactionHistory.Count,
                    TotalDeposits = totalDeposits,
                    TotalWithdrawals = totalWithdrawals
                };

                response.Response = accountSummary;
            }
            catch (Exception ex)
            {
                response.Errors.Add(new Errors
                {
                    ErrorCode = "500",
                    ErrorMessage = ex.Message
                });
            }

            return response;
        }

        public async Task<Result<BankStatementDto>> GenerateBankStatement(int accountId, int recordCount = 10)
        {
            Result<BankStatementDto> response = new();

            try
            {
                var account = await _context.Accounts
                    .Where(a => a.AccountID == accountId && !a.IsDeleted)
                    .Include(a => a.Customer)
                        .ThenInclude(c => c.ApplicationUser)
                    .Include(a => a.TransactionHistory.Where(t => !t.IsDeleted && t.Status == TransactionStatus.Approved))
                    .FirstOrDefaultAsync();

                if (account == null)
                {
                    response.Errors.Add(new Errors
                    {
                        ErrorCode = "501",
                        ErrorMessage = "Account not found"
                    });
                    return response;
                }

                var transactions = account.TransactionHistory
                    .OrderByDescending(t => t.TransactionDate)
                    .Take(recordCount)
                    .ToList();

                var statementTransactions = new List<StatementTransactionDto>();
                decimal runningBalance = account.Balance;

              
                foreach (var trans in transactions.OrderBy(t => t.TransactionDate))
                {
                    decimal debit = 0;
                    decimal credit = 0;

                    if (trans.TransactionType == TransactionType.Deposit)
                    {
                        credit = trans.Amount;
                    }
                    else if (trans.TransactionType == TransactionType.Withdrawal)
                    {
                        debit = trans.Amount;
                    }
                    else if (trans.TransactionType == TransactionType.Transfer)
                    {
                        if (trans.AccountID == accountId)
                        {
                            debit = trans.Amount;
                        }
                        else if (trans.BeneficiaryAccountID == accountId)
                        {
                            credit = trans.Amount;
                        }
                    }

                    statementTransactions.Add(new StatementTransactionDto
                    {
                        Date = trans.TransactionDate,
                        Notes = trans.Notes ?? trans.TransactionType.ToString(),
                        Type = trans.TransactionType.ToString(),
                        Debit = debit > 0 ? debit : null,
                        Credit = credit > 0 ? credit : null,
                        Balance = runningBalance
                    });
                }

                var openingBalance = account.Balance -
                    transactions.Sum(t => t.TransactionType == TransactionType.Deposit ? t.Amount :
                                         t.TransactionType == TransactionType.Withdrawal ? -t.Amount : 0);

                var statement = new BankStatementDto
                {
                    AccountNumber = account.AccountNumber,
                    CustomerName = account.Customer.ApplicationUser.FullName,
                    ContactNumber = account.Customer.ContactNumber,
                    StatementDate = DateTime.Now,
                    OpeningBalance = openingBalance,
                    ClosingBalance = account.Balance,
                    Transactions = statementTransactions.OrderByDescending(t => t.Date).ToList()
                };

                response.Response = statement;
            }
            catch (Exception ex)
            {
                response.Errors.Add(new Errors
                {
                    ErrorCode = "500",
                    ErrorMessage = ex.Message
                });
            }

            return response;
        }

        public async Task<Result<PassbookDto>> GeneratePassbook(int accountId)
        {
            Result<PassbookDto> response = new();

            try
            {
                var account = await _context.Accounts
                    .Where(a => a.AccountID == accountId && !a.IsDeleted)
                    .Include(a => a.Customer)
                        .ThenInclude(c => c.ApplicationUser)
                    .Include(a => a.AccountType)
                    .Include(a => a.TransactionHistory.Where(t => !t.IsDeleted && t.Status == TransactionStatus.Approved))
                    .FirstOrDefaultAsync();

                if (account == null)
                {
                    response.Errors.Add(new Errors
                    {
                        ErrorCode = "501",
                        ErrorMessage = "Account not found"
                    });
                    return response;
                }

                var recentTransactions = account.TransactionHistory
                    .OrderByDescending(t => t.TransactionDate)
                    .Take(20)
                    .Select(t => new PassbookEntryDto
                    {
                        Date = t.TransactionDate,
                        Type = t.TransactionType.ToString(),
                        Notes = t.Notes ?? t.TransactionType.ToString(),
                        Amount = t.Amount,
                        Balance = account.Balance 
                    })
                    .ToList();

                var passbook = new PassbookDto
                {
                    CustomerName = account.Customer.ApplicationUser.FullName,
                    ContactNumber = account.Customer.ContactNumber,
                    EmailAddress = account.Customer.EmailAddress,
                    ProfilePicture = account.Customer.ProfilePicture,
                    AccountNumber = account.AccountNumber,
                    AccountTypeName = account.AccountType.TypeName,
                    ActivatedOn = account.ActivatedOn,
                    CurrentBalance = account.Balance,
                    InterestRate = account.AccountType.InterestRate,
                    RecentEntries = recentTransactions
                };

                response.Response = passbook;
            }
            catch (Exception ex)
            {
                response.Errors.Add(new Errors
                {
                    ErrorCode = "500",
                    ErrorMessage = ex.Message
                });
            }

            return response;
        }
    }
}