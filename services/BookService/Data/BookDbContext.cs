using BookService.Models;
using Microsoft.EntityFrameworkCore;

namespace BookService.Data;

public class BookDbContext : DbContext
{
    public BookDbContext(DbContextOptions<BookDbContext> options) : base(options) { }

    public DbSet<Book> Books => Set<Book>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>(entity =>
        {
            entity.Property(b => b.Title)
                .HasMaxLength(200)
                .IsRequired();

            entity.Property(b => b.Author)
                .HasMaxLength(200)
                .IsRequired();

            entity.Property(b => b.Price)
                .HasPrecision(10, 2);
        });

    }
}