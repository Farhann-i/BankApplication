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
    [Table("Customers")]
    public class Customer : BaseEntity
    {
        [Key]

        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int CustomerID { get; set; }  

        [Required]
        public string ApplicationUserID { get; set; }

        [ForeignKey("ApplicationUserID")]
        public ApplicationUser ApplicationUser { get; set; }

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

        public string? AuthorizedBy { get; set; }

        [ForeignKey("AuthorizedBy")]
        public ApplicationUser? AuthorizedByUser { get; set; }

        public DateTime? AuthorizedOn { get; set; }

        [MaxLength(12)]
        public string? AadharNumber { get; set; }

        [MaxLength(10)]
        public string? PanCardNumber { get; set; }

        public string? ProfilePicture { get; set; }

        [MaxLength(100)]
        public string? EmailAddress { get; set; }

        public bool IsActive { get; set; } = true;

        public ICollection<Account> BankAccounts { get; set; }
    }
}
