using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankApplication.Entity.Dto
{
    public class EmployeeDto
    {
        public int EmployeeID { get; set; }
        public string ApplicationUserID { get; set; }
        public string UserName { get; set; }
        public string FullName { get; set; }
        public string EmpCode { get; set; }
        public string Designation { get; set; }
        public DateTime JoinedOn { get; set; }
        public string? Password { get; set; }
    }
}
