using BankApplication.Entity.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankApplication.Entity.Dto
{
    public class TransactionDto
    {
        public int TransactionID { get; set; }
        public int AccountID { get; set; }
        public string AccountNumber { get; set; }
        public TransactionType TransactionType { get; set; }
        public decimal Amount { get; set; }
        public DateTime TransactionDate { get; set; }
        public string? Notes { get; set; }
        public int? BeneficiaryAccountID { get; set; }
        public string? BeneficiaryAccountNumber { get; set; }
        public TransactionStatus Status { get; set; }
        public string? ProcessedByName { get; set; }
        public DateTime? ProcessedOn { get; set; }
    }
}
