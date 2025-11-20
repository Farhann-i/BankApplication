using BankApplication.Entity.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankApplication.Entity.Models
{
    [Table("tblTransactions")]
    public class Transaction : BaseEntity
    {
        [Key]
        public int TransactionID { get; set; }

        [Required]
        public int AccountID { get; set; }

        [ForeignKey("AccountID")]
        public Account Account { get; set; }

        [Required]
        public TransactionType TransactionType { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        public DateTime TransactionDate { get; set; } = DateTime.Now;

        [MaxLength(200)]
        public string? Notes { get; set; }

        public int? BeneficiaryAccountID { get; set; }

        [ForeignKey("BeneficiaryAccountID")]
        public Account? BeneficiaryAccount { get; set; }

        public string? ProcessedBy { get; set; }

        [ForeignKey("ProcessedBy")]
        public ApplicationUser? ProcessedByUser { get; set; }

        public TransactionStatus Status { get; set; } = TransactionStatus.Pending;

        public DateTime? ProcessedOn { get; set; }
    }

}
