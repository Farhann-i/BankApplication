using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankApplication.Entity.Models
{
    [Table("Employees")]
    public class Employee : BaseEntity
    {
        [Key]
        public int EmployeeID { get; set; }  // KEPT

        [Required]
        public string ApplicationUserID { get; set; }

        [ForeignKey("ApplicationUserID")]
        public ApplicationUser ApplicationUser { get; set; }

        [Required]
        [MaxLength(20)]
        public string EmpCode { get; set; }

        [Required]
        [MaxLength(50)]
        public string Designation { get; set; }

        [Required]
        public DateTime JoinedOn { get; set; }
    }

}
