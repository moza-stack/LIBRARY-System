using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_management_system.Models
{
    public class RequestMember
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public string RequestMemberId { get; set; }    //system generated
        public int MemId { get; set; } //FK
        public Member Member { get; set; }
        public int EmpId { get; set; } //FK
        public Employee Employee { get; set; }


        
        




    }
}
