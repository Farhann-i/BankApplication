using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankApplication.Entity.Dto
{
    public class AccountSummaryDto
    {
        public string AccountNumber { get; set; }
        public string CustomerName { get; set; }
        public string AccountTypeName { get; set; }
        public decimal CurrentBalance { get; set; }
        public DateTime ActivatedOn { get; set; }
        public int TotalTransactions { get; set; }
        public decimal TotalDeposits { get; set; }
        public decimal TotalWithdrawals { get; set; }
    }
}
