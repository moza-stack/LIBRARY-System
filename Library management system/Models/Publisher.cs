using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_management_system.Models
{
    public class Publisher
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        
            public string PublisherCode { get; set; }

            [Required]
            [MaxLength(50)]
            public string PublisherName { get; set; }

            public string? PublisherCountry { get; set; }

            // One Publisher -> Many Books
            public List<Book> Books { get; set; } 
        }
    }
