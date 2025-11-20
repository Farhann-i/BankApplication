using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankApplication.Entity.Dto
{
    public class PassbookDto
    {
        
        public string CustomerName { get; set; }
        public string ContactNumber { get; set; }
        public string? EmailAddress { get; set; }
        public string? ProfilePicture { get; set; }

       
        public string AccountNumber { get; set; }
        public string AccountTypeName { get; set; }
        public DateTime ActivatedOn { get; set; }
        public decimal CurrentBalance { get; set; }
        public decimal InterestRate { get; set; }

       
        public List<PassbookEntryDto> RecentEntries { get; set; }
    }

    public class PassbookEntryDto
    {
        public DateTime Date { get; set; }
        public string Type { get; set; }
        public string Notes { get; set; }
        public decimal Amount { get; set; }
        public decimal Balance { get; set; }
    }
}
