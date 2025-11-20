using BankApplication.Entity.Data;
using BankApplication.Entity.Dto;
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
    public class AccountTypeRepository : IAccountTypeRepository
    {
        private readonly ApplicationDbContext _context;

        public AccountTypeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Result<List<AccountTypeDto>>> GetAllAccountTypes()
        {
            Result<List<AccountTypeDto>> response = new();

            try
            {
                
                var accountTypes = await _context.AccountTypes
                    .Where(at => !at.IsDeleted)
                    .ToListAsync();

                
                var accountTypeDtos = accountTypes.Select(at => new AccountTypeDto
                {
                    AccountTypeID = at.AccountTypeID,
                    TypeName = at.TypeName,
                    Description = at.Description,
                    InterestRate = at.InterestRate,
                    Category = at.Category
                }).ToList();

                response.Response = accountTypeDtos;
            }
            catch (Exception ex)
            {
                response.Errors.Add(new Errors
                {
                    ErrorCode = "301",
                    ErrorMessage = ex.Message
                });
            }

            return response;
        }

        public async Task<Result<AccountTypeDto>> GetAccountTypeById(int id)
        {
            Result<AccountTypeDto> response = new();

            try
            {
                var accountType = await _context.AccountTypes
                    .Where(at => at.AccountTypeID == id && !at.IsDeleted)
                    .FirstOrDefaultAsync();

                if (accountType == null)
                {
                    response.Errors.Add(new Errors
                    {
                        ErrorCode = "302",
                        ErrorMessage = "Account type not found"
                    });
                    return response;
                }

                var accountTypeDto = new AccountTypeDto
                {
                    AccountTypeID = accountType.AccountTypeID,
                    TypeName = accountType.TypeName,
                    Description = accountType.Description,
                    InterestRate = accountType.InterestRate,
                    Category = accountType.Category
                };

                response.Response = accountTypeDto;
            }
            catch (Exception ex)
            {
                response.Errors.Add(new Errors
                {
                    ErrorCode = "301",
                    ErrorMessage = ex.Message
                });
            }

            return response;
        }

        public async Task<Result<AccountTypeDto>> CreateAccountType(AccountTypeDto accountTypeDto)
        {
            Result<AccountTypeDto> response = new();

            try
            {
                
                var exists = await _context.AccountTypes
                    .AnyAsync(at => at.TypeName == accountTypeDto.TypeName && !at.IsDeleted);

                if (exists)
                {
                    response.Errors.Add(new Errors
                    {
                        ErrorCode = "303",
                        ErrorMessage = "Account type with same name already exists"
                    });
                    return response;
                }

                var accountType = new AccountType
                {
                    TypeName = accountTypeDto.TypeName,
                    Description = accountTypeDto.Description,
                    InterestRate = accountTypeDto.InterestRate,
                    Category = accountTypeDto.Category,
                    IsDeleted = false
                };

                _context.AccountTypes.Add(accountType);
                await _context.SaveChangesAsync();

                accountTypeDto.AccountTypeID = accountType.AccountTypeID;
                response.Response = accountTypeDto;
            }
            catch (Exception ex)
            {
                response.Errors.Add(new Errors
                {
                    ErrorCode = "301",
                    ErrorMessage = ex.Message
                });
            }

            return response;
        }

        public async Task<Result<bool>> UpdateAccountType(int id, AccountTypeDto accountTypeDto)
        {
            Result<bool> response = new();

            try
            {
                
                if (id != accountTypeDto.AccountTypeID)
                {
                    response.Errors.Add(new Errors
                    {
                        ErrorCode = "304",
                        ErrorMessage = "Account type ID mismatch"
                    });
                    return response;
                }

                var accountType = await _context.AccountTypes.FindAsync(id);

                if (accountType == null || accountType.IsDeleted)
                {
                    response.Errors.Add(new Errors
                    {
                        ErrorCode = "302",
                        ErrorMessage = "Account type not found"
                    });
                    return response;
                }

                
                var exists = await _context.AccountTypes
                    .AnyAsync(at => at.TypeName == accountTypeDto.TypeName &&
                                    at.AccountTypeID != id &&
                                    !at.IsDeleted);

                if (exists)
                {
                    response.Errors.Add(new Errors
                    {
                        ErrorCode = "303",
                        ErrorMessage = "Account type with same name already exists"
                    });
                    return response;
                }

                accountType.TypeName = accountTypeDto.TypeName;
                accountType.Description = accountTypeDto.Description;
                accountType.InterestRate = accountTypeDto.InterestRate;
                accountType.Category = accountTypeDto.Category;

                await _context.SaveChangesAsync();
                response.Response = true;
            }
            catch (Exception ex)
            {
                response.Errors.Add(new Errors
                {
                    ErrorCode = "301",
                    ErrorMessage = ex.Message
                });
            }

            return response;
        }

        public async Task<Result<bool>> DeleteAccountType(int id)
        {
            Result<bool> response = new();

            try
            {
                var accountType = await _context.AccountTypes.FindAsync(id);

                if (accountType == null || accountType.IsDeleted)
                {
                    response.Errors.Add(new Errors
                    {
                        ErrorCode = "302",
                        ErrorMessage = "Account type not found"
                    });
                    return response;
                }

              
                var hasAccounts = await _context.Accounts
                    .AnyAsync(a => a.AccountTypeID == id && !a.IsDeleted);

                if (hasAccounts)
                {
                    response.Errors.Add(new Errors
                    {
                        ErrorCode = "305",
                        ErrorMessage = "Cannot delete account type that is in use"
                    });
                    return response;
                }

                
                accountType.IsDeleted = true;

                await _context.SaveChangesAsync();
                response.Response = true;
            }
            catch (Exception ex)
            {
                response.Errors.Add(new Errors
                {
                    ErrorCode = "301",
                    ErrorMessage = ex.Message
                });
            }

            return response;
        }
    }
}
