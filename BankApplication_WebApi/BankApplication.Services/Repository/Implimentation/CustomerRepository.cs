using BankApplication.Entity.Data;
using BankApplication.Entity.Dto;
using BankApplication.Entity.Models;
using BankApplication.Services.Repository.Interface;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankApplication.Services.Repository.Implimentation
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CustomerRepository(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<Result<List<CustomerDto>>> GetAllCustomers()
        {
            Result<List<CustomerDto>> response = new();

            try
            {
                
                var customers = await _context.Customers
                    .Where(c => !c.IsDeleted)
                    .Include(c => c.ApplicationUser)
                    .Include(c => c.AuthorizedByUser)
                    .Include(c => c.BankAccounts)
                        .ThenInclude(a => a.AccountType)
                    .ToListAsync();

               
                var customerDtos = customers.Select(c => new CustomerDto
                {
                    CustomerID = c.CustomerID,
                    ApplicationUserID = c.ApplicationUserID,
                    UserName = c.ApplicationUser.UserName,
                    FullName = c.ApplicationUser.FullName,
                    DOB = c.DOB,
                    Gender = c.Gender,
                    JobTitle = c.JobTitle,
                    ContactNumber = c.ContactNumber,
                    EmailAddress = c.EmailAddress,
                    AuthorizedBy = c.AuthorizedBy,
                    AuthorizedByName = c.AuthorizedByUser != null ? c.AuthorizedByUser.FullName : null,
                    AuthorizedOn = c.AuthorizedOn,
                    AadharNumber = c.AadharNumber,
                    PanCardNumber = c.PanCardNumber,
                    ProfilePicture = c.ProfilePicture,
                    IsActive = c.IsActive,
                    BankAccounts = c.BankAccounts
                        .Where(a => !a.IsDeleted)
                        .Select(a => new AccountDto
                        {
                            AccountID = a.AccountID,
                            AccountNumber = a.AccountNumber,
                            CustomerID = a.CustomerID,
                            AccountTypeID = a.AccountTypeID,
                            AccountTypeName = a.AccountType.TypeName,
                            Balance = a.Balance,
                            ActivatedOn = a.ActivatedOn,
                            Status = a.Status,
                            IsActive = a.IsActive
                        }).ToList()
                }).ToList();

                response.Response = customerDtos;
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

        public async Task<Result<CustomerDto>> GetCustomerById(int id)
        {
            Result<CustomerDto> response = new();

            try
            {
                var customer = await _context.Customers
                    .Where(c => c.CustomerID == id && !c.IsDeleted)
                    .Include(c => c.ApplicationUser)
                    .Include(c => c.AuthorizedByUser)
                    .Include(c => c.BankAccounts)
                        .ThenInclude(a => a.AccountType)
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

                
                var customerDto = new CustomerDto
                {
                    CustomerID = customer.CustomerID,
                    ApplicationUserID = customer.ApplicationUserID,
                    UserName = customer.ApplicationUser.UserName,
                    FullName = customer.ApplicationUser.FullName,
                    DOB = customer.DOB,
                    Gender = customer.Gender,
                    JobTitle = customer.JobTitle,
                    ContactNumber = customer.ContactNumber,
                    EmailAddress = customer.EmailAddress,
                    AuthorizedBy = customer.AuthorizedBy,
                    AuthorizedByName = customer.AuthorizedByUser != null ? customer.AuthorizedByUser.FullName : null,
                    AuthorizedOn = customer.AuthorizedOn,
                    AadharNumber = customer.AadharNumber,
                    PanCardNumber = customer.PanCardNumber,
                    ProfilePicture = customer.ProfilePicture,
                    IsActive = customer.IsActive,
                    BankAccounts = customer.BankAccounts
                        .Where(a => !a.IsDeleted)
                        .Select(a => new AccountDto
                        {
                            AccountID = a.AccountID,
                            AccountNumber = a.AccountNumber,
                            CustomerID = a.CustomerID,
                            AccountTypeID = a.AccountTypeID,
                            AccountTypeName = a.AccountType.TypeName,
                            Balance = a.Balance,
                            ActivatedOn = a.ActivatedOn,
                            Status = a.Status,
                            IsActive = a.IsActive
                        }).ToList()
                };

                response.Response = customerDto;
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

        public async Task<Result<CustomerDto>> GetCustomerByUserId(string userId)
        {
            Result<CustomerDto> response = new();

            try
            {
                var customer = await _context.Customers
                    .Where(c => c.ApplicationUserID == userId && !c.IsDeleted)
                    .Include(c => c.ApplicationUser)
                    .Include(c => c.AuthorizedByUser)
                    .Include(c => c.BankAccounts)
                        .ThenInclude(a => a.AccountType)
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

                var customerDto = new CustomerDto
                {
                    CustomerID = customer.CustomerID,
                    ApplicationUserID = customer.ApplicationUserID,
                    UserName = customer.ApplicationUser.UserName,
                    FullName = customer.ApplicationUser.FullName,
                    DOB = customer.DOB,
                    Gender = customer.Gender,
                    JobTitle = customer.JobTitle,
                    ContactNumber = customer.ContactNumber,
                    EmailAddress = customer.EmailAddress,
                    AuthorizedBy = customer.AuthorizedBy,
                    AuthorizedByName = customer.AuthorizedByUser != null ? customer.AuthorizedByUser.FullName : null,
                    AuthorizedOn = customer.AuthorizedOn,
                    AadharNumber = customer.AadharNumber,
                    PanCardNumber = customer.PanCardNumber,
                    ProfilePicture = customer.ProfilePicture,
                    IsActive = customer.IsActive,
                    BankAccounts = customer.BankAccounts
                        .Where(a => !a.IsDeleted)
                        .Select(a => new AccountDto
                        {
                            AccountID = a.AccountID,
                            AccountNumber = a.AccountNumber,
                            CustomerID = a.CustomerID,
                            AccountTypeID = a.AccountTypeID,
                            AccountTypeName = a.AccountType.TypeName,
                            Balance = a.Balance,
                            ActivatedOn = a.ActivatedOn,
                            Status = a.Status,
                            IsActive = a.IsActive
                        }).ToList()
                };

                response.Response = customerDto;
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

        public async Task<Result<bool>> UpdateCustomer(int id, CustomerDto customerDto, string modifiedBy)
        {
            Result<bool> response = new();

            try
            {
              
                if (id != customerDto.CustomerID)
                {
                    response.Errors.Add(new Errors
                    {
                        ErrorCode = "203",
                        ErrorMessage = "Customer ID mismatch"
                    });
                    return response;
                }

                
                var customer = await _context.Customers
                    .Include(c => c.ApplicationUser)
                    .FirstOrDefaultAsync(c => c.CustomerID == id);

                if (customer == null || customer.IsDeleted)
                {
                    response.Errors.Add(new Errors
                    {
                        ErrorCode = "202",
                        ErrorMessage = "Customer not found"
                    });
                    return response;
                }

               
                customer.DOB = customerDto.DOB;
                customer.Gender = customerDto.Gender;
                customer.JobTitle = customerDto.JobTitle;
                customer.ContactNumber = customerDto.ContactNumber;
                customer.EmailAddress = customerDto.EmailAddress;
                customer.AadharNumber = customerDto.AadharNumber;
                customer.PanCardNumber = customerDto.PanCardNumber;
                customer.ProfilePicture = customerDto.ProfilePicture;
                customer.UpdatedBy = modifiedBy;
                customer.UpdatedOn = DateTime.Now;

               
                if (!string.IsNullOrEmpty(customerDto.FullName))
                {
                    customer.ApplicationUser.FullName = customerDto.FullName;
                    customer.ApplicationUser.PhoneNumber = customerDto.ContactNumber;
                }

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

        public async Task<Result<bool>> DeleteCustomer(int id, string deletedBy)
        {
            Result<bool> response = new();

            try
            {
                var customer = await _context.Customers.FindAsync(id);
                if (customer == null)
                {
                    response.Errors.Add(new Errors
                    {
                        ErrorCode = "202",
                        ErrorMessage = "Customer not found"
                    });
                    return response;
                }

                customer.IsDeleted = true;
                customer.RemovedBy = deletedBy;
                customer.RemovedOn = DateTime.Now;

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

        public async Task<Result<bool>> DeactivateCustomer(int id, string deletedBy)
        {
            Result<bool> response = new();

            try
            {
                var customer = await _context.Customers
                    .Include(c => c.BankAccounts)
                    .FirstOrDefaultAsync(c => c.CustomerID == id);

                if (customer == null)
                {
                    response.Errors.Add(new Errors
                    {
                        ErrorCode = "202",
                        ErrorMessage = "Customer not found"
                    });
                    return response;
                }

                
                customer.IsActive = false;
                customer.IsDeleted = true;
                customer.RemovedBy = deletedBy;
                customer.RemovedOn = DateTime.Now;

               
                foreach (var account in customer.BankAccounts.Where(a => !a.IsDeleted))
                {
                    account.IsActive = false;
                    account.IsDeleted = true;
                    account.RemovedBy = deletedBy;
                    account.RemovedOn = DateTime.Now;
                    account.Status = "Inactive";
                }

                
                var user = await _userManager.FindByIdAsync(customer.ApplicationUserID);
                if (user != null)
                {
                    user.IsActive = false;
                    await _userManager.UpdateAsync(user);
                }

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
    }
}