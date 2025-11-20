using BankApplication.Entity.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace BankApplication.Entity.Models
{
    [Table("AccountTypes")]
    public class AccountType
    {
        [Key]
        public int AccountTypeID { get; set; }

        [Required]
        [MaxLength(50)]
        public string TypeName { get; set; }

        [MaxLength(200)]
        public string? Description { get; set; }

        public decimal InterestRate { get; set; } = 0;

        public AccountCategory Category { get; set; }

        public bool IsDeleted { get; set; } = false;

        public ICollection<Account> Accounts { get; set; }
    }
}
