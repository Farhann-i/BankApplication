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
    public class TransactionRepository : ITransactionRepository
    {
        private readonly ApplicationDbContext _context;

        public TransactionRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Result<List<TransactionDto>>> GetAllTransactions()
        {
            Result<List<TransactionDto>> response = new();

            try
            {
                
                var transactions = await _context.Transactions
                    .Where(t => !t.IsDeleted)
                    .Include(t => t.Account)
                    .Include(t => t.BeneficiaryAccount)
                    .Include(t => t.ProcessedByUser)
                    .OrderByDescending(t => t.TransactionDate)
                    .ToListAsync();

                
                var transactionDtos = transactions.Select(t => new TransactionDto
                {
                    TransactionID = t.TransactionID,
                    AccountID = t.AccountID,
                    AccountNumber = t.Account.AccountNumber,
                    TransactionType = t.TransactionType,
                    Amount = t.Amount,
                    TransactionDate = t.TransactionDate,
                    Notes = t.Notes,
                    BeneficiaryAccountID = t.BeneficiaryAccountID,
                    BeneficiaryAccountNumber = t.BeneficiaryAccount != null ? t.BeneficiaryAccount.AccountNumber : null,
                    Status = t.Status,
                    ProcessedByName = t.ProcessedByUser != null ? t.ProcessedByUser.FullName : null,
                    ProcessedOn = t.ProcessedOn
                }).ToList();

                response.Response = transactionDtos;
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

        public async Task<Result<List<TransactionDto>>> GetTransactionsByAccountId(int accountId)
        {
            Result<List<TransactionDto>> response = new();

            try
            {
                var transactions = await _context.Transactions
                    .Where(t => (t.AccountID == accountId || t.BeneficiaryAccountID == accountId) && !t.IsDeleted)
                    .Include(t => t.Account)
                    .Include(t => t.BeneficiaryAccount)
                    .Include(t => t.ProcessedByUser)
                    .OrderByDescending(t => t.TransactionDate)
                    .ToListAsync();

                var transactionDtos = transactions.Select(t => new TransactionDto
                {
                    TransactionID = t.TransactionID,
                    AccountID = t.AccountID,
                    AccountNumber = t.Account.AccountNumber,
                    TransactionType = t.TransactionType,
                    Amount = t.Amount,
                    TransactionDate = t.TransactionDate,
                    Notes = t.Notes,
                    BeneficiaryAccountID = t.BeneficiaryAccountID,
                    BeneficiaryAccountNumber = t.BeneficiaryAccount != null ? t.BeneficiaryAccount.AccountNumber : null,
                    Status = t.Status,
                    ProcessedByName = t.ProcessedByUser != null ? t.ProcessedByUser.FullName : null,
                    ProcessedOn = t.ProcessedOn
                }).ToList();

                response.Response = transactionDtos;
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

        public async Task<Result<List<TransactionDto>>> GetPendingTransactions()
        {
            Result<List<TransactionDto>> response = new();

            try
            {
                var transactions = await _context.Transactions
                    .Where(t => t.Status == TransactionStatus.Pending && !t.IsDeleted)
                    .Include(t => t.Account)
                    .Include(t => t.BeneficiaryAccount)
                    .OrderBy(t => t.TransactionDate)
                    .ToListAsync();

                var transactionDtos = transactions.Select(t => new TransactionDto
                {
                    TransactionID = t.TransactionID,
                    AccountID = t.AccountID,
                    AccountNumber = t.Account.AccountNumber,
                    TransactionType = t.TransactionType,
                    Amount = t.Amount,
                    TransactionDate = t.TransactionDate,
                    Notes = t.Notes,
                    BeneficiaryAccountID = t.BeneficiaryAccountID,
                    BeneficiaryAccountNumber = t.BeneficiaryAccount != null ? t.BeneficiaryAccount.AccountNumber : null,
                    Status = t.Status
                }).ToList();

                response.Response = transactionDtos;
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

        public async Task<Result<TransactionDto>> GetTransactionById(int id)
        {
            Result<TransactionDto> response = new();

            try
            {
                var transaction = await _context.Transactions
                    .Where(t => t.TransactionID == id && !t.IsDeleted)
                    .Include(t => t.Account)
                    .Include(t => t.BeneficiaryAccount)
                    .Include(t => t.ProcessedByUser)
                    .FirstOrDefaultAsync();

                if (transaction == null)
                {
                    response.Errors.Add(new Errors
                    {
                        ErrorCode = "202",
                        ErrorMessage = "Transaction not found"
                    });
                    return response;
                }

                var transactionDto = new TransactionDto
                {
                    TransactionID = transaction.TransactionID,
                    AccountID = transaction.AccountID,
                    AccountNumber = transaction.Account.AccountNumber,
                    TransactionType = transaction.TransactionType,
                    Amount = transaction.Amount,
                    TransactionDate = transaction.TransactionDate,
                    Notes = transaction.Notes,
                    BeneficiaryAccountID = transaction.BeneficiaryAccountID,
                    BeneficiaryAccountNumber = transaction.BeneficiaryAccount != null ? transaction.BeneficiaryAccount.AccountNumber : null,
                    Status = transaction.Status,
                    ProcessedByName = transaction.ProcessedByUser != null ? transaction.ProcessedByUser.FullName : null,
                    ProcessedOn = transaction.ProcessedOn
                };

                response.Response = transactionDto;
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

        public async Task<Result<TransactionDto>> InitiateTransaction(TransactionDto transactionDto, string createdBy)
        {
            Result<TransactionDto> response = new();

            try
            {
                // Validate source account
                var account = await _context.Accounts
                    .Where(a => a.AccountID == transactionDto.AccountID && !a.IsDeleted)
                    .FirstOrDefaultAsync();

                if (account == null || !account.IsActive)
                {
                    response.Errors.Add(new Errors
                    {
                        ErrorCode = "202",
                        ErrorMessage = "Source account not found or inactive"
                    });
                    return response;
                }


                if (transactionDto.TransactionType == TransactionType.Withdrawal ||
                    transactionDto.TransactionType == TransactionType.Transfer)
                {
                    if (account.Balance < transactionDto.Amount)
                    {
                        response.Errors.Add(new Errors
                        {
                            ErrorCode = "203",
                            ErrorMessage = "Insufficient balance"
                        });
                        return response;
                    }
                }


                if (transactionDto.TransactionType == TransactionType.Transfer)
                {
                    if (!transactionDto.BeneficiaryAccountID.HasValue)
                    {
                        response.Errors.Add(new Errors
                        {
                            ErrorCode = "204",
                            ErrorMessage = "Beneficiary account required for transfer"
                        });
                        return response;
                    }

                    var beneficiaryAccount = await _context.Accounts
                        .Where(a => a.AccountID == transactionDto.BeneficiaryAccountID && !a.IsDeleted)
                        .FirstOrDefaultAsync();

                    if (beneficiaryAccount == null || !beneficiaryAccount.IsActive)
                    {
                        response.Errors.Add(new Errors
                        {
                            ErrorCode = "205",
                            ErrorMessage = "Beneficiary account not found or inactive"
                        });
                        return response;
                    }
                }

                var transaction = new Transaction
                {
                    AccountID = transactionDto.AccountID,
                    TransactionType = transactionDto.TransactionType,
                    Amount = transactionDto.Amount,
                    TransactionDate = DateTime.Now,
                    Notes = transactionDto.Notes,
                    BeneficiaryAccountID = transactionDto.BeneficiaryAccountID,
                    Status = TransactionStatus.Pending,
                    AddedBy = createdBy,
                    AddedOn = DateTime.Now
                };

                _context.Transactions.Add(transaction);
                await _context.SaveChangesAsync();

                transactionDto.TransactionID = transaction.TransactionID;
                transactionDto.TransactionDate = transaction.TransactionDate;
                transactionDto.Status = TransactionStatus.Pending;

                response.Response = transactionDto;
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

        public async Task<Result<bool>> VerifyTransaction(int transactionId, string verifiedBy)
        {
            Result<bool> response = new();

            try
            {
                var transaction = await _context.Transactions
                    .Include(t => t.Account)
                    .Include(t => t.BeneficiaryAccount)
                    .FirstOrDefaultAsync(t => t.TransactionID == transactionId && !t.IsDeleted);

                if (transaction == null)
                {
                    response.Errors.Add(new Errors
                    {
                        ErrorCode = "202",
                        ErrorMessage = "Transaction not found"
                    });
                    return response;
                }

                if (transaction.Status != TransactionStatus.Pending)
                {
                    response.Errors.Add(new Errors
                    {
                        ErrorCode = "203",
                        ErrorMessage = "Transaction is not pending"
                    });
                    return response;
                }

               
                if (transaction.TransactionType == TransactionType.Withdrawal ||
                    transaction.TransactionType == TransactionType.Transfer)
                {
                    if (transaction.Account.Balance < transaction.Amount)
                    {
                        response.Errors.Add(new Errors
                        {
                            ErrorCode = "204",
                            ErrorMessage = "Insufficient balance"
                        });
                        return response;
                    }
                }

                
                switch (transaction.TransactionType)
                {
                    case TransactionType.Deposit:
                        transaction.Account.Balance += transaction.Amount;
                        break;

                    case TransactionType.Withdrawal:
                        transaction.Account.Balance -= transaction.Amount;
                        break;

                    case TransactionType.Transfer:
                        transaction.Account.Balance -= transaction.Amount;
                        if (transaction.BeneficiaryAccount != null)
                        {
                            transaction.BeneficiaryAccount.Balance += transaction.Amount;
                        }
                        break;
                }

                transaction.Status = TransactionStatus.Approved;
                transaction.ProcessedBy = verifiedBy;
                transaction.ProcessedOn = DateTime.Now;

                await _context.SaveChangesAsync();
                response.Response = true;
            }
            catch (Exception ex)
            {
                
                var errorMessage = ex.Message;
                if (ex.InnerException != null)
                    errorMessage += " | Inner: " + ex.InnerException.Message;
                if (ex.InnerException?.InnerException != null)
                    errorMessage += " | Inner2: " + ex.InnerException.InnerException.Message;

                response.Errors.Add(new Errors
                {
                    ErrorCode = "201",
                    ErrorMessage = errorMessage
                });
            }

            return response;
        }

        public async Task<Result<bool>> RejectTransaction(int transactionId, string rejectedBy)
        {
            Result<bool> response = new();

            try
            {
                var transaction = await _context.Transactions.FindAsync(transactionId);

                if (transaction == null || transaction.IsDeleted)
                {
                    response.Errors.Add(new Errors
                    {
                        ErrorCode = "202",
                        ErrorMessage = "Transaction not found"
                    });
                    return response;
                }

                if (transaction.Status != TransactionStatus.Pending)
                {
                    response.Errors.Add(new Errors
                    {
                        ErrorCode = "203",
                        ErrorMessage = "Transaction is not pending"
                    });
                    return response;
                }

                transaction.Status = TransactionStatus.Rejected;
                transaction.ProcessedBy = rejectedBy;
                transaction.ProcessedOn = DateTime.Now;

                await _context.SaveChangesAsync();
                response.Response = true;
            }
            catch (Exception ex)
            {
                
                var errorMessage = ex.Message;
                if (ex.InnerException != null)
                    errorMessage += " | Inner: " + ex.InnerException.Message;
                if (ex.InnerException?.InnerException != null)
                    errorMessage += " | Inner2: " + ex.InnerException.InnerException.Message;

                response.Errors.Add(new Errors
                {
                    ErrorCode = "201",
                    ErrorMessage = errorMessage
                });
            }

            return response;
        }


        //public async Task<Result<bool>> VerifyTransaction(int transactionId, string verifiedBy)
        //{
        //    Result<bool> response = new();

        //    try
        //    {
        //        var transaction = await _context.Transactions
        //            .Include(t => t.Account)
        //            .Include(t => t.BeneficiaryAccount)
        //            .FirstOrDefaultAsync(t => t.TransactionID == transactionId && !t.IsDeleted);

        //        if (transaction == null)
        //        {
        //            response.Errors.Add(new Errors
        //            {
        //                ErrorCode = "202",
        //                ErrorMessage = "Transaction not found"
        //            });
        //            return response;
        //        }

        //        if (transaction.Status != TransactionStatus.Pending)
        //        {
        //            response.Errors.Add(new Errors
        //            {
        //                ErrorCode = "203",
        //                ErrorMessage = "Transaction is not pending"
        //            });
        //            return response;
        //        }


        //        if (transaction.TransactionType == TransactionType.Withdrawal ||
        //            transaction.TransactionType == TransactionType.Transfer)
        //        {
        //            if (transaction.Account.Balance < transaction.Amount)
        //            {
        //                response.Errors.Add(new Errors
        //                {
        //                    ErrorCode = "204",
        //                    ErrorMessage = "Insufficient balance"
        //                });
        //                return response;
        //            }
        //        }


        //        switch (transaction.TransactionType)
        //        {
        //            case TransactionType.Deposit:
        //                transaction.Account.Balance += transaction.Amount;
        //                break;

        //            case TransactionType.Withdrawal:
        //                transaction.Account.Balance -= transaction.Amount;
        //                break;

        //            case TransactionType.Transfer:
        //                transaction.Account.Balance -= transaction.Amount;
        //                if (transaction.BeneficiaryAccount != null)
        //                {
        //                    transaction.BeneficiaryAccount.Balance += transaction.Amount;
        //                }
        //                break;
        //        }

        //        transaction.Status = TransactionStatus.Approved;
        //        transaction.ProcessedBy = verifiedBy;
        //        transaction.ProcessedOn = DateTime.Now;

        //        await _context.SaveChangesAsync();
        //        response.Response = true;
        //    }
        //    catch (Exception ex)
        //    {
        //        response.Errors.Add(new Errors
        //        {
        //            ErrorCode = "201",
        //            ErrorMessage = ex.Message
        //        });
        //    }

        //    return response;
        //}

        //public async Task<Result<bool>> RejectTransaction(int transactionId, string rejectedBy)
        //{
        //    Result<bool> response = new();

        //    try
        //    {
        //        var transaction = await _context.Transactions.FindAsync(transactionId);

        //        if (transaction == null || transaction.IsDeleted)
        //        {
        //            response.Errors.Add(new Errors
        //            {
        //                ErrorCode = "202",
        //                ErrorMessage = "Transaction not found"
        //            });
        //            return response;
        //        }

        //        if (transaction.Status != TransactionStatus.Pending)
        //        {
        //            response.Errors.Add(new Errors
        //            {
        //                ErrorCode = "203",
        //                ErrorMessage = "Transaction is not pending"
        //            });
        //            return response;
        //        }

        //        transaction.Status = TransactionStatus.Rejected;
        //        transaction.ProcessedBy = rejectedBy;
        //        transaction.ProcessedOn = DateTime.Now;

        //        await _context.SaveChangesAsync();
        //        response.Response = true;
        //    }
        //    catch (Exception ex)
        //    {
        //        response.Errors.Add(new Errors
        //        {
        //            ErrorCode = "201",
        //            ErrorMessage = ex.Message
        //        });
        //    }

        //    return response;
        //}

        public async Task<Result<List<TransactionDto>>> SearchTransactions(TransactionSearchDto searchDto)
        {
            Result<List<TransactionDto>> response = new();

            try
            {
                
                IQueryable<Transaction> query = _context.Transactions
                    .Where(t => !t.IsDeleted)
                    .Include(t => t.Account)
                        .ThenInclude(a => a.AccountType)
                    .Include(t => t.BeneficiaryAccount)
                    .Include(t => t.ProcessedByUser);

                
                if (!string.IsNullOrEmpty(searchDto.AccountNumber))
                {
                    query = query.Where(t => t.Account.AccountNumber.Contains(searchDto.AccountNumber) ||
                                           (t.BeneficiaryAccount != null && t.BeneficiaryAccount.AccountNumber.Contains(searchDto.AccountNumber)));
                }

                if (searchDto.TransactionType.HasValue)
                {
                    query = query.Where(t => (int)t.TransactionType == searchDto.TransactionType.Value);
                }

                if (searchDto.AccountCategory.HasValue)
                {
                    query = query.Where(t => (int)t.Account.AccountType.Category == searchDto.AccountCategory.Value);
                }

              
                var transactions = await query
                    .OrderByDescending(t => t.TransactionDate)
                    .ToListAsync();

                
                var transactionDtos = transactions.Select(t => new TransactionDto
                {
                    TransactionID = t.TransactionID,
                    AccountID = t.AccountID,
                    AccountNumber = t.Account.AccountNumber,
                    TransactionType = t.TransactionType,
                    Amount = t.Amount,
                    TransactionDate = t.TransactionDate,
                    Notes = t.Notes,
                    BeneficiaryAccountID = t.BeneficiaryAccountID,
                    BeneficiaryAccountNumber = t.BeneficiaryAccount != null ? t.BeneficiaryAccount.AccountNumber : null,
                    Status = t.Status,
                    ProcessedByName = t.ProcessedByUser != null ? t.ProcessedByUser.FullName : null,
                    ProcessedOn = t.ProcessedOn
                }).ToList();

                response.Response = transactionDtos;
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
    }
}