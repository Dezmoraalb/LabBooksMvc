using LabBooks.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace LabBooks.Web.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Author> Authors => Set<Author>();
    public DbSet<Book> Books => Set<Book>();
    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // автора й книгу не можна видалити, поки на них хтось посилається
        modelBuilder.Entity<Book>()
            .HasOne(b => b.Author).WithMany(a => a.Books)
            .HasForeignKey(b => b.AuthorId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Order>()
            .HasOne(o => o.Book).WithMany()
            .HasForeignKey(o => o.BookId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Book>().Property(b => b.Price).HasConversion<double>();
    }
}
