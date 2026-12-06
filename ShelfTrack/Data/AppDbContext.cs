using Microsoft.EntityFrameworkCore;
using ShelfTrack.Models;

namespace ShelfTrack.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<BookCopy> BookCopies { get; set; }
        public DbSet<Borrower> Borrowers { get; set; }
        public DbSet<Loan> Loans { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.Entity<User>().HasIndex(u => u.Email).IsUnique();
            builder.Entity<Book>().HasIndex(b => b.Isbn13).IsUnique();
            builder.Entity<BookCopy>().HasIndex(c => new { c.UserId, c.BookId }).IsUnique();
            builder.Entity<BookCopy>().Property(c => c.Status).HasConversion<string>();
            builder.Entity<BookCopy>().Property(c => c.Condition).HasConversion<string>();
            builder.Entity<Borrower>().HasOne<User>().WithMany().HasForeignKey(b => b.UserId);
        }
    }
}
