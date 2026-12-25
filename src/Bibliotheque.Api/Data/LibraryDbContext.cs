using Microsoft.EntityFrameworkCore;

namespace Bibliotheque.Api.Data;

public class LibraryDbContext(DbContextOptions<LibraryDbContext> options)
    : DbContext(options)
{
    public DbSet<Book> Books => Set<Book>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>(book =>
        {
            book.Property(b => b.Title).HasMaxLength(200).UseCollation("NOCASE");
            book.Property(b => b.Author).HasMaxLength(100).UseCollation("NOCASE");
            modelBuilder.Entity<Book>()
                .HasIndex(b => new { b.Title, b.Author })
                .IsUnique();
            book.ToTable(t => t.HasCheckConstraint(
                "CK_Books_Rating",
                "Rating IS NULL OR (Rating BETWEEN 1 AND 5 AND IsRead = 1)"));
            book.Property(b => b.Copies).HasDefaultValue(1);
            book.ToTable(t => t.HasCheckConstraint("CK_Books_Copies", "Copies >= 1"));
        });
    }
}