using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_management_system.Models
{
    public class Employee
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int EmpId { get; set; }  //system generated

        [Required]
        [MaxLength(50)]
        public string EmpName { get; set; }

        public string Designation { get; set; }

        public string MobileNo { get; set; }

        // Employee add by Admin
        public int AdminId { get; set; }
        public Admin Admin { get; set; }
        public List<Book> Books { get; set; }

    }
}
