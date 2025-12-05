using LibraryManagementSystem.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Data
{
    public class ApplicationDbContext : DbContext
    { 
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<Book> Book { get; set; }
        public DbSet<Library> Libraries { get; set; }
        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<Faculty> Faculty {  get; set; }
        public DbSet<Fine> Fine {  get; set; }
        public DbSet<Loan> Loan { get; set; }
        public DbSet<Reservation> Reservation { get; set; }
        public DbSet<Student> Student { get; set; }
        public DbSet<User> User { get; set; }

    }

}
