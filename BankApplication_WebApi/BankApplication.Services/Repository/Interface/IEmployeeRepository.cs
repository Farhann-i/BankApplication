using BankApplication.Entity.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankApplication.Services.Repository.Interface
{
    public interface IEmployeeRepository
    {
        Task<Result<List<EmployeeDto>>> GetAllEmployees();
        Task<Result<EmployeeDto>> GetEmployeeById(int id);
        Task<Result<EmployeeDto>> CreateEmployee(EmployeeDto employeeDto, string createdBy);
        Task<Result<bool>> UpdateEmployee(int id, EmployeeDto employeeDto, string modifiedBy);
        Task<Result<bool>> DeleteEmployee(int id, string deletedBy);
    }
}
