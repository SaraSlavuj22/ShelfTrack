using Microsoft.EntityFrameworkCore;
using ShelfTrack.Models;
using System.Reflection.Emit;

namespace ShelfTrack.Data;

/// AppDbContext - EF Core kontekst; definise tabele, indekse i relacije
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

    /// OnModelCreating - jedinstveni indeksi, enum vrednosti kao tekst i strani kljuc pozajmljivaca ka korisniku
    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.Entity<User>().HasIndex(u => u.Email).IsUnique();
        builder.Entity<Book>().HasIndex(b => b.Isbn13).IsUnique();
        builder.Entity<BookCopy>().HasIndex(i => new { i.UserId, i.BookId }).IsUnique();
        builder.Entity<BookCopy>().Property(i => i.Status).HasConversion<string>();
        builder.Entity<BookCopy>().Property(i => i.Condition).HasConversion<string>();
        builder.Entity<Borrower>().HasOne<User>().WithMany().HasForeignKey(c => c.UserId);
    }
}