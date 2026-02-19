using Microsoft.EntityFrameworkCore;
using WebApplication2.Models;

namespace WebApplication2.DBContext
{
    public class BookDbContext : DbContext
    {
        public BookDbContext(DbContextOptions<BookDbContext> options) : base(options)
        {
        }

        public DbSet<Book> Books { get; set; }

        // OnModelCreating is optional for in-memory database
        // You can omit it entirely or keep it for data annotations
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // These configurations are optional for in-memory
            // They help with data consistency but aren't strictly required
            modelBuilder.Entity<Book>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Author).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Price).HasPrecision(18, 2);
                entity.Property(e => e.isAvailable);
            });

            // Optional: Seed data directly in the context
            // This is another way to seed data without a separate seed class
            //modelBuilder.Entity<Book>().HasData(
            //    new Book { Id = 1, Title = "The Great Gatsby", Author = "F. Scott Fitzgerald", Price = 12.99m, isAvailable = true },
            //    new Book { Id = 2, Title = "To Kill a Mockingbird", Author = "Harper Lee", Price = 14.99m, isAvailable = true },
            //    new Book { Id = 3, Title = "1984", Author = "George Orwell", Price = 11.99m, isAvailable = false }
            //);
        }
    }
}