using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankApplication.Entity.Dto
{
    public class TransactionSearchDto
    {
        public string? AccountNumber { get; set; }
        public int? TransactionType { get; set; }
        public int? AccountCategory { get; set; }
    }
}
