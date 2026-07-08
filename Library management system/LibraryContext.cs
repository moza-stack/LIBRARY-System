
using Library_management_system.Models;
using Microsoft.EntityFrameworkCore;


namespace Library_management_system
{
    public class LibraryDbContext : DbContext
    {
        public DbSet<Author> Authors { get; set; }

        public DbSet<Book> Books { get; set; }

        public DbSet<Publisher> Publishers { get; set; }

        public DbSet<Vendor> Vendors { get; set; }

        public DbSet<Library> Libraries { get; set; }

        public DbSet<Employee> Employees { get; set; }

        public DbSet<Admin> Admins { get; set; }

        public DbSet<Member> Members { get; set; }

        public DbSet<RequestMember> RequestMembers { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer( "Server=ALMAZIDI;Database=LibraryDB;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }
}