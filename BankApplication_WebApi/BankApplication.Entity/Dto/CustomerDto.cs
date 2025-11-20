using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankApplication.Entity.Dto
{
    public class CustomerDto
    {
        public int CustomerID { get; set; }
        public string ApplicationUserID { get; set; }
        public string UserName { get; set; }
        public string FullName { get; set; }
        public DateTime DOB { get; set; }
        public string Gender { get; set; }
        public string? JobTitle { get; set; }
        public string ContactNumber { get; set; }
        public string? EmailAddress { get; set; }
        public string? AuthorizedBy { get; set; }
        public string? AuthorizedByName { get; set; }
        public DateTime? AuthorizedOn { get; set; }
        public string? AadharNumber { get; set; }
        public string? PanCardNumber { get; set; }
        public string? ProfilePicture { get; set; }
        public bool IsActive { get; set; }
        public List<AccountDto>? BankAccounts { get; set; }
    }
}
