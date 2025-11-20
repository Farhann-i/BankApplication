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
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public EmployeeRepository(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<Result<List<EmployeeDto>>> GetAllEmployees()
        {
            Result<List<EmployeeDto>> response = new();

            try
            {
                
                var employees = await _context.Employees
                    .Where(e => !e.IsDeleted)
                    .Include(e => e.ApplicationUser)
                    .ToListAsync();

                
                var employeeDtos = employees.Select(e => new EmployeeDto
                {
                    EmployeeID = e.EmployeeID,
                    ApplicationUserID = e.ApplicationUserID,
                    UserName = e.ApplicationUser.UserName,
                    FullName = e.ApplicationUser.FullName,
                    EmpCode = e.EmpCode,
                    Designation = e.Designation,
                    JoinedOn = e.JoinedOn
                }).ToList();

                response.Response = employeeDtos;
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

        public async Task<Result<EmployeeDto>> GetEmployeeById(int id)
        {
            Result<EmployeeDto> response = new();

            try
            {
                var employee = await _context.Employees
                    .Where(e => e.EmployeeID == id && !e.IsDeleted)
                    .Include(e => e.ApplicationUser)
                    .FirstOrDefaultAsync();

                if (employee == null)
                {
                    response.Errors.Add(new Errors
                    {
                        ErrorCode = "202",
                        ErrorMessage = "Employee not found"
                    });
                    return response;
                }

                var employeeDto = new EmployeeDto
                {
                    EmployeeID = employee.EmployeeID,
                    ApplicationUserID = employee.ApplicationUserID,
                    UserName = employee.ApplicationUser.UserName,
                    FullName = employee.ApplicationUser.FullName,
                    EmpCode = employee.EmpCode,
                    Designation = employee.Designation,
                    JoinedOn = employee.JoinedOn
                };

                response.Response = employeeDto;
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

        public async Task<Result<EmployeeDto>> CreateEmployee(EmployeeDto employeeDto, string createdBy)
        {
            Result<EmployeeDto> response = new();

            try
            {
                
                var existingUser = await _userManager.FindByNameAsync(employeeDto.UserName);
                if (existingUser != null)
                {
                    response.Errors.Add(new Errors
                    {
                        ErrorCode = "203",
                        ErrorMessage = "Username already exists"
                    });
                    return response;
                }

               
                var applicationUser = new ApplicationUser
                {
                    UserName = employeeDto.UserName,
                    Email = employeeDto.UserName + "@kakanadbank.com",
                    FullName = employeeDto.FullName,
                    EmailConfirmed = true,
                    IsActive = true
                };

                var result = await _userManager.CreateAsync(applicationUser, employeeDto.Password ?? "Employee@123");

                if (!result.Succeeded)
                {
                    response.Errors.Add(new Errors
                    {
                        ErrorCode = "204",
                        ErrorMessage = string.Join(", ", result.Errors.Select(e => e.Description))
                    });
                    return response;
                }

                
                await _userManager.AddToRoleAsync(applicationUser, "Manager");

                
                var employee = new Employee
                {
                    ApplicationUserID = applicationUser.Id,
                    EmpCode = employeeDto.EmpCode,
                    Designation = employeeDto.Designation,
                    JoinedOn = employeeDto.JoinedOn,
                    AddedBy = createdBy,
                    AddedOn = DateTime.Now
                };

                _context.Employees.Add(employee);
                await _context.SaveChangesAsync();

                employeeDto.EmployeeID = employee.EmployeeID;
                employeeDto.ApplicationUserID = applicationUser.Id;
                response.Response = employeeDto;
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

        public async Task<Result<bool>> UpdateEmployee(int id, EmployeeDto employeeDto, string modifiedBy)
        {
            Result<bool> response = new();

            try
            {
               
                if (id != employeeDto.EmployeeID)
                {
                    response.Errors.Add(new Errors
                    {
                        ErrorCode = "203",
                        ErrorMessage = "Employee ID mismatch"
                    });
                    return response;
                }

                var employee = await _context.Employees
                    .Include(e => e.ApplicationUser)
                    .FirstOrDefaultAsync(e => e.EmployeeID == id);

                if (employee == null || employee.IsDeleted)
                {
                    response.Errors.Add(new Errors
                    {
                        ErrorCode = "202",
                        ErrorMessage = "Employee not found"
                    });
                    return response;
                }

                
                employee.EmpCode = employeeDto.EmpCode;
                employee.Designation = employeeDto.Designation;
                employee.JoinedOn = employeeDto.JoinedOn;
                employee.UpdatedBy = modifiedBy;
                employee.UpdatedOn = DateTime.Now;

                
                if (!string.IsNullOrEmpty(employeeDto.FullName))
                {
                    employee.ApplicationUser.FullName = employeeDto.FullName;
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

        public async Task<Result<bool>> DeleteEmployee(int id, string deletedBy)
        {
            Result<bool> response = new();

            try
            {
                var employee = await _context.Employees.FindAsync(id);
                if (employee == null)
                {
                    response.Errors.Add(new Errors
                    {
                        ErrorCode = "202",
                        ErrorMessage = "Employee not found"
                    });
                    return response;
                }

                
                employee.IsDeleted = true;
                employee.RemovedBy = deletedBy;
                employee.RemovedOn = DateTime.Now;

                
                var user = await _userManager.FindByIdAsync(employee.ApplicationUserID);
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