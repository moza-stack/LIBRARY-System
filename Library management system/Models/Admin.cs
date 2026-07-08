using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_management_system.Models
{
    public class Admin
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int AdminId { get; set; }    // system generated


        [Required]
        [MaxLength(50)]
        public string AdminName { get; set; } 

        public string ContactNo { get; set; }

        // Navigation Property
      
        public List<Employee> Employees { get; set; } = new List<Employee>();
        public Library Library { get; set; }
    }
}
