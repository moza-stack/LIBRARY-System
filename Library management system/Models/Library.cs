using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_management_system.Models
{
    public class Library
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
            [MaxLength(50)]
            public string LibraryName { get; set; }

            public string? ContactNo { get; set; }

            public string? LibraryAddress { get; set; }

            // FK
            public int AdminId { get; set; }

            [ForeignKey(nameof(AdminId))]
            public Admin Admin { get; set; }

            // One Library -> Many Books
            public List<Book> Books { get; set; } = new();
        }
    }