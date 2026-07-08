using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_management_system.Models
{
    public class Member
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MemId { get; set; }    //system generated

        public string FName { get; set; } 

        public string LName { get; set; } 

        public string MemType { get; set; }
        
        public string ContactNo { get; set; } 

        //  (Address Composite Attribute)
        public string City { get; set; } 
        public string State { get; set; } 
        public string PinCode { get; set; }

        //  Property

        public List<RequestMember>RequestMembers { get; set; }



    }
}
