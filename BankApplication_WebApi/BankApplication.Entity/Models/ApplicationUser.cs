using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankApplication.Entity.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        [MaxLength(100)]
        public string FullName { get; set; }

        [MaxLength(200)]
        public string? Address { get; set; }

        [MaxLength(50)]
        public string? City { get; set; }

        [MaxLength(50)]
        public string? State { get; set; }

        [MaxLength(10)]
        public string? PinCode { get; set; }

        public bool IsActive { get; set; } = true;

        //public bool? MustChangePassword { get; set; } = false;
        public bool IsDeleted { get; set; } = false;

        [MaxLength(450)]
        public string? AddedBy { get; set; }

        public DateTime? AddedOn { get; set; }

        [MaxLength(450)]
        public string? UpdatedBy { get; set; }

        public DateTime? UpdatedOn { get; set; }

        [MaxLength(450)]
        public string? RemovedBy { get; set; }

        public DateTime? RemovedOn { get; set; }
    }
}
