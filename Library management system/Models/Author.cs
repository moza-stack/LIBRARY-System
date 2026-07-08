using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_management_system.Models
{

    public class Author
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public string AuthorCode { get; set; }

        [Required]
        [MaxLength(50)]
        public string AuthorName { get; set; }

        public string? AuthorSubject { get; set; }

        public string? AuthorQualification { get; set; }

        // One Author -> Many Books
        public List<Book> Books { get; set; } 
    }
}
