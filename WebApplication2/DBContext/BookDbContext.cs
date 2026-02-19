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

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Book>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Author).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Price).HasConversion<decimal>().HasPrecision(18, 2);
                entity.Property(e => e.isAvailable).HasConversion<bool>();

            });
        }
    }
}
