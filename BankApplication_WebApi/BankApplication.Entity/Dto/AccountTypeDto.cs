using BankApplication.Entity.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankApplication.Entity.Dto
{
    public class AccountTypeDto
    {
        public int AccountTypeID { get; set; }
        public string TypeName { get; set; }
        public string? Description { get; set; }
        public decimal InterestRate { get; set; }
        public AccountCategory Category { get; set; }
    }
}
