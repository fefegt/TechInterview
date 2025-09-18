using Microsoft.EntityFrameworkCore;
using TechInterview.Api.Models;

namespace TechInterview.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> opt) : base(opt) {}

    public DbSet<Author> Authors => Set<Author>();
    public DbSet<Book> Books => Set<Book>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<Author>(e =>
        {
            e.ToTable("Authors");
            e.HasKey(x => x.AuthorId);
            e.Property(x => x.Name).IsRequired();
        });
        
        //El modelo esta bien mapeado?
        mb.Entity<Book>(e =>
        {
            e.ToTable("Book");

            e.HasKey(x => x.BookId);
            e.Property(x => x.Title).IsRequired();
            e.Property(x => x.Price).HasColumnType("decimal(10,2)");

            e.Property(x => x.PublishedOn).HasColumnName("PublishedOn");

            e.HasOne(x => x.Author)
             .WithMany(a => a.Books)
             .HasForeignKey(x => x.AuthorId);
        });
    }
}