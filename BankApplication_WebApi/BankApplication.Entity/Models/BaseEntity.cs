using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankApplication.Entity.Models
{
    public abstract class BaseEntity
    {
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
