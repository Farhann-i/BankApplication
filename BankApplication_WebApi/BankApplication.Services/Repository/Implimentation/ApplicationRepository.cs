using BankApplication.Entity.Data;
using BankApplication.Entity.Dto;
using BankApplication.Entity.Enums;
using BankApplication.Entity.Models;
using BankApplication.Services.Repository.Interface;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankApplication.Services.Repository.Implimentation
{
    public class ApplicationRepository : IApplicationRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ApplicationRepository(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<Result<List<ApplicationDto>>> GetAllApplications()
        {
            Result<List<ApplicationDto>> response = new();

            try
            {
                
                var applications = await _context.CustomerApplications
                    .Include(a => a.AccountType)
                    .ToListAsync();

                
                var applicationDtos = applications.Select(a => new ApplicationDto
                {
                    ApplicationID = a.ApplicationID,
                    FullName = a.FullName,
                    DOB = a.DOB,
                    Gender = a.Gender,
                    JobTitle = a.JobTitle,
                    ContactNumber = a.ContactNumber,
                    EmailAddress = a.EmailAddress,
                    AadharNumber = a.AadharNumber,
                    PanCardNumber = a.PanCardNumber,
                    ProfilePicture = a.ProfilePicture,
                    AccountTypeID = a.AccountTypeID,
                    AccountTypeName = a.AccountType.TypeName,
                    RequestStatus = a.RequestStatus,
                    SubmittedOn = a.SubmittedOn,
                    AuthorizedOn = a.AuthorizedOn,
                    DeclineReason = a.DeclineReason
                }).ToList();

                response.Response = applicationDtos;
            }
            catch (Exception ex)
            {
                response.Errors.Add(new Errors
                {
                    ErrorCode = "401",
                    ErrorMessage = ex.Message
                });
            }

            return response;
        }

        public async Task<Result<List<ApplicationDto>>> GetPendingApplications()
        {
            Result<List<ApplicationDto>> response = new();

            try
            {
                var applications = await _context.CustomerApplications
                    .Where(a => !a.IsDeleted && a.RequestStatus == ApplicationStatus.Pending)
                    .Include(a => a.AccountType)
                    .ToListAsync();

                var applicationDtos = applications.Select(a => new ApplicationDto
                {
                    ApplicationID = a.ApplicationID,
                    FullName = a.FullName,
                    DOB = a.DOB,
                    Gender = a.Gender,
                    JobTitle = a.JobTitle,
                    ContactNumber = a.ContactNumber,
                    EmailAddress = a.EmailAddress,
                    AadharNumber = a.AadharNumber,
                    PanCardNumber = a.PanCardNumber,
                    ProfilePicture = a.ProfilePicture,
                    AccountTypeID = a.AccountTypeID,
                    AccountTypeName = a.AccountType.TypeName,
                    RequestStatus = a.RequestStatus,
                    SubmittedOn = a.SubmittedOn
                }).ToList();

                response.Response = applicationDtos;
            }
            catch (Exception ex)
            {
                response.Errors.Add(new Errors
                {
                    ErrorCode = "401",
                    ErrorMessage = ex.Message
                });
            }

            return response;
        }

        public async Task<Result<ApplicationDto>> GetApplicationById(int id)
        {
            Result<ApplicationDto> response = new();

            try
            {
                var application = await _context.CustomerApplications
                    .Where(a => a.ApplicationID == id && !a.IsDeleted)
                    .Include(a => a.AccountType)
                    .FirstOrDefaultAsync();

                if (application == null)
                {
                    response.Errors.Add(new Errors
                    {
                        ErrorCode = "402",
                        ErrorMessage = "Application not found"
                    });
                    return response;
                }

                var applicationDto = new ApplicationDto
                {
                    ApplicationID = application.ApplicationID,
                    FullName = application.FullName,
                    DOB = application.DOB,
                    Gender = application.Gender,
                    JobTitle = application.JobTitle,
                    ContactNumber = application.ContactNumber,
                    EmailAddress = application.EmailAddress,
                    AadharNumber = application.AadharNumber,
                    PanCardNumber = application.PanCardNumber,
                    ProfilePicture = application.ProfilePicture,
                    AccountTypeID = application.AccountTypeID,
                    AccountTypeName = application.AccountType.TypeName,
                    RequestStatus = application.RequestStatus,
                    SubmittedOn = application.SubmittedOn,
                    AuthorizedOn = application.AuthorizedOn,
                    DeclineReason = application.DeclineReason
                };

                response.Response = applicationDto;
            }
            catch (Exception ex)
            {
                response.Errors.Add(new Errors
                {
                    ErrorCode = "401",
                    ErrorMessage = ex.Message
                });
            }

            return response;
        }

        public async Task<Result<ApplicationDto>> SubmitApplication(ApplicationDto applicationDto)
        {
            Result<ApplicationDto> response = new();

            try
            {
                
                var mobileExists = await _context.Customers
                    .AnyAsync(c => c.ContactNumber == applicationDto.ContactNumber && !c.IsDeleted);

                if (mobileExists)
                {
                    response.Errors.Add(new Errors
                    {
                        ErrorCode = "407",
                        ErrorMessage = "Mobile number already registered"
                    });
                    return response;
                }

               
                var mobilePendingExists = await _context.CustomerApplications
                    .AnyAsync(a => a.ContactNumber == applicationDto.ContactNumber
                                && a.RequestStatus == ApplicationStatus.Pending
                                && !a.IsDeleted);

                if (mobilePendingExists)
                {
                    response.Errors.Add(new Errors
                    {
                        ErrorCode = "408",
                        ErrorMessage = "Mobile number already in pending applications"
                    });
                    return response;
                }

                
                var aadharExists = await _context.Customers
                    .AnyAsync(c => c.AadharNumber == applicationDto.AadharNumber && !c.IsDeleted);

                if (aadharExists)
                {
                    response.Errors.Add(new Errors
                    {
                        ErrorCode = "409",
                        ErrorMessage = "Aadhar number already registered"
                    });
                    return response;
                }

                
                var aadharPendingExists = await _context.CustomerApplications
                    .AnyAsync(a => a.AadharNumber == applicationDto.AadharNumber
                                && a.RequestStatus == ApplicationStatus.Pending
                                && !a.IsDeleted);

                if (aadharPendingExists)
                {
                    response.Errors.Add(new Errors
                    {
                        ErrorCode = "410",
                        ErrorMessage = "Aadhar number already in pending applications"
                    });
                    return response;
                }

                
                var panExists = await _context.Customers
                    .AnyAsync(c => c.PanCardNumber == applicationDto.PanCardNumber && !c.IsDeleted);

                if (panExists)
                {
                    response.Errors.Add(new Errors
                    {
                        ErrorCode = "411",
                        ErrorMessage = "PAN already registered"
                    });
                    return response;
                }

                
                var panPendingExists = await _context.CustomerApplications
                    .AnyAsync(a => a.PanCardNumber == applicationDto.PanCardNumber
                                && a.RequestStatus == ApplicationStatus.Pending
                                && !a.IsDeleted);

                if (panPendingExists)
                {
                    response.Errors.Add(new Errors
                    {
                        ErrorCode = "412",
                        ErrorMessage = "PAN already in pending applications"
                    });
                    return response;
                }

                var application = new CustomerApplication
                {
                    FullName = applicationDto.FullName,
                    DOB = applicationDto.DOB,
                    Gender = applicationDto.Gender,
                    JobTitle = applicationDto.JobTitle,
                    ContactNumber = applicationDto.ContactNumber,
                    EmailAddress = applicationDto.EmailAddress,
                    AadharNumber = applicationDto.AadharNumber,
                    PanCardNumber = applicationDto.PanCardNumber,
                    ProfilePicture = applicationDto.ProfilePicture,
                    AccountTypeID = applicationDto.AccountTypeID,
                    RequestStatus = ApplicationStatus.Pending,
                    SubmittedOn = DateTime.Now
                };

                _context.CustomerApplications.Add(application);
                await _context.SaveChangesAsync();

                applicationDto.ApplicationID = application.ApplicationID;
                applicationDto.RequestStatus = application.RequestStatus;
                applicationDto.SubmittedOn = application.SubmittedOn;
                response.Response = applicationDto;
            }
            catch (Exception ex)
            {
                response.Errors.Add(new Errors
                {
                    ErrorCode = "401",
                    ErrorMessage = ex.Message
                });
            }

            return response;
        }

        public async Task<Result<bool>> UpdateApplication(int id, ApplicationDto applicationDto, string modifiedBy)
        {
            Result<bool> response = new();

            try
            {
                
                if (id != applicationDto.ApplicationID)
                {
                    response.Errors.Add(new Errors
                    {
                        ErrorCode = "416",
                        ErrorMessage = "Application ID mismatch"
                    });
                    return response;
                }

                var application = await _context.CustomerApplications.FindAsync(id);

                if (application == null || application.IsDeleted)
                {
                    response.Errors.Add(new Errors
                    {
                        ErrorCode = "402",
                        ErrorMessage = "Application not found"
                    });
                    return response;
                }

                
                if (application.RequestStatus != ApplicationStatus.Pending)
                {
                    response.Errors.Add(new Errors
                    {
                        ErrorCode = "417",
                        ErrorMessage = "Only pending applications can be updated"
                    });
                    return response;
                }

                
                var mobileExists = await _context.Customers
                    .AnyAsync(c => c.ContactNumber == applicationDto.ContactNumber && !c.IsDeleted);

                if (!mobileExists)
                {
                    mobileExists = await _context.CustomerApplications
                        .AnyAsync(a => a.ContactNumber == applicationDto.ContactNumber
                                    && a.ApplicationID != id
                                    && a.RequestStatus == ApplicationStatus.Pending
                                    && !a.IsDeleted);
                }

                if (mobileExists)
                {
                    response.Errors.Add(new Errors
                    {
                        ErrorCode = "418",
                        ErrorMessage = "Mobile number already registered"
                    });
                    return response;
                }

                
                var aadharExists = await _context.Customers
                    .AnyAsync(c => c.AadharNumber == applicationDto.AadharNumber && !c.IsDeleted);

                if (!aadharExists)
                {
                    aadharExists = await _context.CustomerApplications
                        .AnyAsync(a => a.AadharNumber == applicationDto.AadharNumber
                                    && a.ApplicationID != id
                                    && a.RequestStatus == ApplicationStatus.Pending
                                    && !a.IsDeleted);
                }

                if (aadharExists)
                {
                    response.Errors.Add(new Errors
                    {
                        ErrorCode = "419",
                        ErrorMessage = "Aadhar number already registered"
                    });
                    return response;
                }

                
                var panExists = await _context.Customers
                    .AnyAsync(c => c.PanCardNumber == applicationDto.PanCardNumber && !c.IsDeleted);

                if (!panExists)
                {
                    panExists = await _context.CustomerApplications
                        .AnyAsync(a => a.PanCardNumber == applicationDto.PanCardNumber
                                    && a.ApplicationID != id
                                    && a.RequestStatus == ApplicationStatus.Pending
                                    && !a.IsDeleted);
                }

                if (panExists)
                {
                    response.Errors.Add(new Errors
                    {
                        ErrorCode = "420",
                        ErrorMessage = "PAN already registered"
                    });
                    return response;
                }

                
                application.FullName = applicationDto.FullName;
                application.DOB = applicationDto.DOB;
                application.Gender = applicationDto.Gender;
                application.JobTitle = applicationDto.JobTitle;
                application.ContactNumber = applicationDto.ContactNumber;
                application.EmailAddress = applicationDto.EmailAddress;
                application.AadharNumber = applicationDto.AadharNumber;
                application.PanCardNumber = applicationDto.PanCardNumber;
                application.AccountTypeID = applicationDto.AccountTypeID;

                
                if (!string.IsNullOrEmpty(applicationDto.ProfilePicture))
                {
                    application.ProfilePicture = applicationDto.ProfilePicture;
                }

                application.UpdatedBy = modifiedBy;
                application.UpdatedOn = DateTime.Now;

                await _context.SaveChangesAsync();
                response.Response = true;
            }
            catch (Exception ex)
            {
                response.Errors.Add(new Errors
                {
                    ErrorCode = "401",
                    ErrorMessage = ex.Message
                });
            }

            return response;
        }

        public async Task<Result<UserResponse>> ApproveApplication(int applicationId, string approvedBy)
        {
            Result<UserResponse> response = new();
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // 1. Get application with AccountType
                var application = await _context.CustomerApplications
                    .Include(a => a.AccountType)
                    .FirstOrDefaultAsync(a => a.ApplicationID == applicationId);

                if (application == null || application.IsDeleted)
                {
                    response.Errors.Add(new Errors
                    {
                        ErrorCode = "402",
                        ErrorMessage = "Application not found"
                    });
                    return response;
                }

                if (application.RequestStatus != ApplicationStatus.Pending)
                {
                    response.Errors.Add(new Errors
                    {
                        ErrorCode = "403",
                        ErrorMessage = "Application already processed"
                    });
                    return response;
                }

                // 2. Check for duplicate records
                var mobileExists = await _context.Customers
                    .AnyAsync(c => c.ContactNumber == application.ContactNumber && !c.IsDeleted);

                if (mobileExists)
                {
                    response.Errors.Add(new Errors
                    {
                        ErrorCode = "413",
                        ErrorMessage = "Mobile number already registered"
                    });
                    await transaction.RollbackAsync();
                    return response;
                }

                var aadharExists = await _context.Customers
                    .AnyAsync(c => c.AadharNumber == application.AadharNumber && !c.IsDeleted);

                if (aadharExists)
                {
                    response.Errors.Add(new Errors
                    {
                        ErrorCode = "414",
                        ErrorMessage = "Aadhar already registered"
                    });
                    await transaction.RollbackAsync();
                    return response;
                }

                var panExists = await _context.Customers
                    .AnyAsync(c => c.PanCardNumber == application.PanCardNumber && !c.IsDeleted);

                if (panExists)
                {
                    response.Errors.Add(new Errors
                    {
                        ErrorCode = "415",
                        ErrorMessage = "PAN already registered"
                    });
                    await transaction.RollbackAsync();
                    return response;
                }

                // 3. Generate new CustomerID
                var maxCustomerId = await _context.Customers
                    .IgnoreQueryFilters()
                    .MaxAsync(c => (int?)c.CustomerID) ?? 29999;

                var newCustomerId = Math.Max(maxCustomerId + 1, 30000);

                // 4. Generate username
                var namePart = new string(application.FullName
                    .Where(char.IsLetterOrDigit)
                    .Take(4)
                    .ToArray())
                    .ToLower();

                if (namePart.Length < 4)
                {
                    namePart = namePart.PadRight(4, 'x');
                }

                var idPart = newCustomerId.ToString();
                if (idPart.Length > 5)
                {
                    idPart = idPart.Substring(idPart.Length - 5);
                }

                var baseUsername = namePart + idPart;
                var username = baseUsername;

                // Check for duplicate username
                var counter = 1;
                while (await _userManager.FindByNameAsync(username) != null)
                {
                    username = baseUsername + counter;
                    counter++;
                }

                // 5. Generate default password
                var passwordNamePart = new string(application.FullName
                    .Where(char.IsLetterOrDigit)
                    .Take(4)
                    .ToArray());

                if (passwordNamePart.Length < 4)
                {
                    passwordNamePart = passwordNamePart.PadRight(4, 'x');
                }
                var defaultPassword = passwordNamePart + "@123";

                // 6. Create ApplicationUser (Identity)
                var user = new ApplicationUser
                {
                    UserName = username,
                    Email = string.IsNullOrEmpty(application.EmailAddress)
                        ? $"{username}@customer.com"
                        : application.EmailAddress,
                    FullName = application.FullName,
                    PhoneNumber = application.ContactNumber,
                    EmailConfirmed = true, // ⭐ ADD THIS
                    IsActive = true,
                    //MustChangePassword = true,
                    AddedBy = approvedBy,
                    AddedOn = DateTime.Now

                };

                var userResult = await _userManager.CreateAsync(user, defaultPassword);

                if (!userResult.Succeeded)
                {
                    foreach (var err in userResult.Errors)
                    {
                        response.Errors.Add(new Errors
                        {
                            ErrorCode = "404",
                            ErrorMessage = err.Description
                        });
                    }
                    await transaction.RollbackAsync();
                    return response;
                }

                // 7. ⭐ ENSURE "Customer" ROLE EXISTS
                var roleExists = await _context.Roles.AnyAsync(r => r.Name == "Customer");
                if (!roleExists)
                {
                    var role = new IdentityRole("Customer");
                    await _context.Roles.AddAsync(role);
                    await _context.SaveChangesAsync();
                }

                // 8. Add role to user
                var roleResult = await _userManager.AddToRoleAsync(user, "Customer");

                if (!roleResult.Succeeded)
                {
                    foreach (var err in roleResult.Errors)
                    {
                        response.Errors.Add(new Errors
                        {
                            ErrorCode = "406",
                            ErrorMessage = err.Description
                        });
                    }
                    await transaction.RollbackAsync();
                    return response;
                }

                // 9. ⭐ FIX: Get AuthorizedBy user ID for foreign key
                var authorizedByUser = await _userManager.FindByNameAsync(approvedBy);

                // 10. Create Customer record
                var customer = new Customer
                {
                    CustomerID = newCustomerId,
                    ApplicationUserID = user.Id,
                    DOB = application.DOB,
                    Gender = application.Gender ?? "Not Specified", // ⭐ Handle NULL
                    JobTitle = application.JobTitle ?? "Not Specified", // ⭐ Handle NULL
                    ContactNumber = application.ContactNumber,
                    EmailAddress = application.EmailAddress ?? $"{username}@customer.com", // ⭐ Handle NULL
                    AuthorizedBy = authorizedByUser?.Id, // ⭐ FIX: Use User ID instead of username
                    AuthorizedOn = DateTime.Now,
                    AadharNumber = application.AadharNumber,
                    PanCardNumber = application.PanCardNumber,
                    ProfilePicture = application.ProfilePicture,
                    IsActive = true,
                    IsDeleted = false, // ⭐ ADD THIS
                    AddedBy = approvedBy,
                    AddedOn = DateTime.Now
                };

                _context.Customers.Add(customer);

                // ⭐ SAVE CUSTOMER FIRST to ensure CustomerID is available
                await _context.SaveChangesAsync();

                // 11. Generate account number
                string newAccountNumber;
                long baseAccountNumber;

                switch (application.AccountType.Category)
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
                    .Where(a => a.AccountType.Category == application.AccountType.Category)
                    .MaxAsync(a => (long?)Convert.ToInt64(a.AccountNumber)) ?? (baseAccountNumber - 1);

                newAccountNumber = Math.Max(maxAccountNumber + 1, baseAccountNumber).ToString();

                // 12. Create Account
                var account = new Account
                {
                    AccountNumber = newAccountNumber,
                    CustomerID = customer.CustomerID,
                    AccountTypeID = application.AccountTypeID,
                    Balance = 0,
                    ActivatedOn = DateTime.Now,
                    Status = "Active",
                    IsActive = true,
                    IsDeleted = false, // ⭐ ADD THIS
                    AddedBy = approvedBy,
                    AddedOn = DateTime.Now
                };

                _context.Accounts.Add(account);

                // 13. Update application status
                application.RequestStatus = ApplicationStatus.Approved;
                application.AuthorizedBy = authorizedByUser?.Id; // ⭐ FIX: Use User ID
                application.AuthorizedOn = DateTime.Now;
                application.UpdatedBy = approvedBy;
                application.UpdatedOn = DateTime.Now;

                // 14. Save all changes
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                // 15. Return response
                response.Response = new UserResponse
                {
                    Id = user.Id,
                    UserName = username,
                    FullName = user.FullName,
                    Roles = new List<string> { "Customer" },
                    TemporaryPassword = defaultPassword,
                 //   MustChangePassword = true,
                    Token = null
                };
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _context.ChangeTracker.Clear();

                response.Errors.Add(new Errors
                {
                    ErrorCode = "401",
                    ErrorMessage = ex.Message + (ex.InnerException != null ? " | Inner: " + ex.InnerException.Message : "")
                });
            }

            return response;
        }


        public async Task<Result<bool>> RejectApplication(int applicationId, string rejectedBy, string reason)
        {
            Result<bool> response = new();

            try
            {
                var application = await _context.CustomerApplications.FindAsync(applicationId);

                if (application == null || application.IsDeleted)
                {
                    response.Errors.Add(new Errors
                    {
                        ErrorCode = "402",
                        ErrorMessage = "Application not found"
                    });
                    return response;
                }

                if (application.RequestStatus != ApplicationStatus.Pending)
                {
                    response.Errors.Add(new Errors
                    {
                        ErrorCode = "403",
                        ErrorMessage = "Application already processed"
                    });
                    return response;
                }

                application.RequestStatus = ApplicationStatus.Rejected;
                application.AuthorizedBy = rejectedBy;
                application.AuthorizedOn = DateTime.Now;
                application.DeclineReason = reason;
                application.UpdatedBy = rejectedBy;
                application.UpdatedOn = DateTime.Now;

                await _context.SaveChangesAsync();
                response.Response = true;
            }
            catch (Exception ex)
            {
                response.Errors.Add(new Errors
                {
                    ErrorCode = "401",
                    ErrorMessage = ex.Message
                });
            }

            return response;
        }
    }
}