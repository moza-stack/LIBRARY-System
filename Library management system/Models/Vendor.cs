using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_management_system.Models
{
    public class Vendor
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
      
            public string VendorCode { get; set; }

            public string? ContactNo { get; set; }

            // One Vendor -> Many Books
            public List<Book> Books { get; set; } 
        }
    }
