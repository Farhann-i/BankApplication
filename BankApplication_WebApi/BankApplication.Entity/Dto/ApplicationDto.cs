using BankApplication.Entity.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankApplication.Entity.Dto
{
    public class ApplicationDto
    {
        public int ApplicationID { get; set; }
        public string FullName { get; set; }
        public DateTime DOB { get; set; }
        public string Gender { get; set; }
        public string? JobTitle { get; set; }
        public string ContactNumber { get; set; }
        public string? EmailAddress { get; set; }
        public string AadharNumber { get; set; }
        public string PanCardNumber { get; set; }
        public string? ProfilePicture { get; set; }
        public int AccountTypeID { get; set; }
        public string? AccountTypeName { get; set; }
        public ApplicationStatus RequestStatus { get; set; }
        public DateTime SubmittedOn { get; set; }
        public DateTime? AuthorizedOn { get; set; }
        public string? DeclineReason { get; set; }
    }
}
