using BestStoreApi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;

namespace BestStoreApi.Services
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {

        }
        public DbSet<Contact> Contacts { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<PasswordReset> PasswordResets { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Order> Orders { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Subject>().
                HasIndex(t => t.SubjectName).IsUnique();


            modelBuilder.Entity<Subject>().HasData(

                new Subject() { SubjectId=1, SubjectName = "Order Status"},
                new Subject() { SubjectId=2, SubjectName = "Refund Request" },
                new Subject() { SubjectId=3, SubjectName = "Job Application" },
                new Subject() { SubjectId=4, SubjectName = "Other" }
                );


        }


    }
}
