using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_management_system.Models
{
    public class Book
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int BookId { get; set; }   //system generated

        public double BookPrice { get; set; }

        public string? BookStatus { get; set; }

        //================ Author =================

        public string AuthorCode { get; set; }

        [ForeignKey("AuthorCode")]
        
        public Author Author { get; set; }

        //================ Publisher =================

        public string PublisherCode { get; set; }

        [ForeignKey("PublisherCode")]
        public Publisher Publisher { get; set; }

        //================ Vendor =================

        public string VendorCode { get; set; }

        [ForeignKey("VendorCode")]
        public Vendor Vendor { get; set; }

        //================ Library =================

        public string LibraryName { get; set; }

        [ForeignKey("LibraryName")]
        public Library Library { get; set; }

        //================ Employee =================

        public int EmployeeId { get; set; }

        [ForeignKey(" EmployeeId")]
         public Employee Employee { get; set; }

    }
}