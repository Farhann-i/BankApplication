using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankApplication.Entity.Dto
{
    public class BankStatementDto
    {
        public string AccountNumber { get; set; }
        public string CustomerName { get; set; }
        public string ContactNumber { get; set; }
        public DateTime StatementDate { get; set; }
        public decimal OpeningBalance { get; set; }
        public decimal ClosingBalance { get; set; }
        public List<StatementTransactionDto> Transactions { get; set; }
    }

    public class StatementTransactionDto
    {
        public DateTime Date { get; set; }
        public string Notes { get; set; }
        public string Type { get; set; }
        public decimal? Debit { get; set; }
        public decimal? Credit { get; set; }
        public decimal Balance { get; set; }
    }
}
