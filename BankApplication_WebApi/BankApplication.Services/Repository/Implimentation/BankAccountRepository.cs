using BankApplication.Entity.Data;
using BankApplication.Entity.Dto;
using BankApplication.Entity.Enums;
using BankApplication.Entity.Models;
using BankApplication.Services.Repository.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankApplication.Services.Repository.Implimentation
{
    public class BankAccountRepository : IBankAccountRepository
    {
        private readonly ApplicationDbContext _context;

        public BankAccountRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Result<List<AccountDto>>> GetAccountsByCustomerId(int customerId)
        {
            Result<List<AccountDto>> response = new();

            try
            {
                
                var accounts = await _context.Accounts
                    .Where(a => a.CustomerID == customerId && !a.IsDeleted)
                    .Include(a => a.Customer)
                        .ThenInclude(c => c.ApplicationUser)
                    .Include(a => a.AccountType)
                    .ToListAsync();

                
                var accountDtos = accounts.Select(a => new AccountDto
                {
                    AccountID = a.AccountID,
                    AccountNumber = a.AccountNumber,
                    CustomerID = a.CustomerID,
                    CustomerName = a.Customer.ApplicationUser.FullName,
                    AccountTypeID = a.AccountTypeID,
                    AccountTypeName = a.AccountType.TypeName,
                    Balance = a.Balance,
                    ActivatedOn = a.ActivatedOn,
                    Status = a.Status,
                    IsActive = a.IsActive
                }).ToList();

                response.Response = accountDtos;
            }
            catch (Exception ex)
            {
                response.Errors.Add(new Errors
                {
                    ErrorCode = "201",
                    ErrorMessage = ex.Message
                });
            }

            return response;
        }

        public async Task<Result<AccountDto>> GetAccountById(int id)
        {
            Result<AccountDto> response = new();

            try
            {
                var account = await _context.Accounts
                    .Where(a => a.AccountID == id && !a.IsDeleted)
                    .Include(a => a.Customer)
                        .ThenInclude(c => c.ApplicationUser)
                    .Include(a => a.AccountType)
                    .FirstOrDefaultAsync();

                if (account == null)
                {
                    response.Errors.Add(new Errors
                    {
                        ErrorCode = "202",
                        ErrorMessage = "Account not found"
                    });
                    return response;
                }

                var accountDto = new AccountDto
                {
                    AccountID = account.AccountID,
                    AccountNumber = account.AccountNumber,
                    CustomerID = account.CustomerID,
                    CustomerName = account.Customer.ApplicationUser.FullName,
                    AccountTypeID = account.AccountTypeID,
                    AccountTypeName = account.AccountType.TypeName,
                    Balance = account.Balance,
                    ActivatedOn = account.ActivatedOn,
                    Status = account.Status,
                    IsActive = account.IsActive
                };

                response.Response = accountDto;
            }
            catch (Exception ex)
            {
                response.Errors.Add(new Errors
                {
                    ErrorCode = "201",
                    ErrorMessage = ex.Message
                });
            }

            return response;
        }

        public async Task<Result<AccountDto>> CreateAccount(AccountDto accountDto, string createdBy)
        {
            Result<AccountDto> response = new();

            try
            {
                
                var customer = await _context.Customers
                    .Where(c => c.CustomerID == accountDto.CustomerID && !c.IsDeleted)
                    .FirstOrDefaultAsync();

                if (customer == null)
                {
                    response.Errors.Add(new Errors
                    {
                        ErrorCode = "202",
                        ErrorMessage = "Customer not found"
                    });
                    return response;
                }

               
                var accountType = await _context.AccountTypes
                    .FindAsync(accountDto.AccountTypeID);

                if (accountType == null || accountType.IsDeleted)
                {
                    response.Errors.Add(new Errors
                    {
                        ErrorCode = "203",
                        ErrorMessage = "Account type not found"
                    });
                    return response;
                }

                
                var accountNumber = await GenerateAccountNumber(accountType.Category);

                var account = new Account
                {
                    AccountNumber = accountNumber,
                    CustomerID = accountDto.CustomerID,
                    AccountTypeID = accountDto.AccountTypeID,
                    Balance = 0,
                    ActivatedOn = DateTime.Now,
                    Status = "Active",
                    IsActive = true,
                    AddedBy = createdBy,
                    AddedOn = DateTime.Now
                };

                _context.Accounts.Add(account);
                await _context.SaveChangesAsync();

                accountDto.AccountID = account.AccountID;
                accountDto.AccountNumber = accountNumber;
                accountDto.Balance = 0;
                accountDto.ActivatedOn = account.ActivatedOn;
                accountDto.Status = "Active";
                accountDto.IsActive = true;

                response.Response = accountDto;
            }
            catch (Exception ex)
            {
                response.Errors.Add(new Errors
                {
                    ErrorCode = "201",
                    ErrorMessage = ex.Message
                });
            }

            return response;
        }

        public async Task<Result<bool>> CloseAccount(int id, string deletedBy)
        {
            Result<bool> response = new();

            try
            {
                var account = await _context.Accounts
                    .Include(a => a.TransactionHistory)
                    .FirstOrDefaultAsync(a => a.AccountID == id);

                if (account == null || account.IsDeleted)
                {
                    response.Errors.Add(new Errors
                    {
                        ErrorCode = "202",
                        ErrorMessage = "Account not found"
                    });
                    return response;
                }

               
                if (account.Balance > 0)
                {
                    response.Errors.Add(new Errors
                    {
                        ErrorCode = "204",
                        ErrorMessage = "Cannot close account with remaining balance"
                    });
                    return response;
                }

               
                var hasPendingTransactions = await _context.Transactions
                    .Where(t => !t.IsDeleted)
                    .AnyAsync(t => (t.AccountID == id || t.BeneficiaryAccountID == id) &&
                                   t.Status == TransactionStatus.Pending);

                if (hasPendingTransactions)
                {
                    response.Errors.Add(new Errors
                    {
                        ErrorCode = "205",
                        ErrorMessage = "Cannot close account with pending transactions"
                    });
                    return response;
                }

                
                account.IsActive = false;
                account.IsDeleted = true;
                account.Status = "Closed";
                account.RemovedBy = deletedBy;
                account.RemovedOn = DateTime.Now;

                await _context.SaveChangesAsync();
                response.Response = true;
            }
            catch (Exception ex)
            {
                response.Errors.Add(new Errors
                {
                    ErrorCode = "201",
                    ErrorMessage = ex.Message
                });
            }

            return response;
        }

        
        private async Task<string> GenerateAccountNumber(AccountCategory category)
        {
            long baseAccountNumber;

            switch (category)
            {
                case AccountCategory.Savings:
                    baseAccountNumber = 225000;
                    break;
                case AccountCategory.Current:
                    baseAccountNumber = 335000;
                    break;
                case AccountCategory.FixedDeposit:
                    baseAccountNumber = 665000;
                    break;
                default:
                    baseAccountNumber = 100000;
                    break;
            }

           
            var maxAccountNumber = await _context.Accounts
                .IgnoreQueryFilters()
                .Where(a => a.AccountType.Category == category)
                .MaxAsync(a => (long?)Convert.ToInt64(a.AccountNumber)) ?? (baseAccountNumber - 1);

            var newAccountNumber = Math.Max(maxAccountNumber + 1, baseAccountNumber);

            return newAccountNumber.ToString();
        }
    }
}