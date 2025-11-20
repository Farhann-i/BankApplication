using BankApplication.Entity.Enums;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankApplication.Entity.Models
{
    [Table("tblCustomerApplications")]
    public class CustomerApplication : BaseEntity
    {
        [Key]
        public int ApplicationID { get; set; }

        [Required]
        [MaxLength(100)]
        public string FullName { get; set; }

        [Required]
        public DateTime DOB { get; set; }

        [Required]
        [MaxLength(10)]
        public string? Gender { get; set; }

        [MaxLength(50)]
        public string? JobTitle { get; set; }

        [Required]
        [MaxLength(10)]
        public string ContactNumber { get; set; }

        [MaxLength(100)]
        public string? EmailAddress { get; set; }

        [Required]
        [MaxLength(12)]
        public string AadharNumber { get; set; }

        [Required]
        [MaxLength(10)]
        public string PanCardNumber { get; set; }

        public string? ProfilePicture { get; set; }

        [NotMapped]
        public IFormFile? ImageFile { get; set; }

        [Required]
        public int AccountTypeID { get; set; }

        [ForeignKey("AccountTypeID")]
        public AccountType AccountType { get; set; }

        public ApplicationStatus RequestStatus { get; set; } = ApplicationStatus.Pending;

        public string? AuthorizedBy { get; set; }

        [ForeignKey("AuthorizedBy")]
        public ApplicationUser? AuthorizedByUser { get; set; }

        public DateTime? AuthorizedOn { get; set; }

        [MaxLength(500)]
        public string? DeclineReason { get; set; }

        public DateTime SubmittedOn { get; set; } = DateTime.Now;
    }
}
