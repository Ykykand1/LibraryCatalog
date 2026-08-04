using LibraryCatalog.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
namespace LibraryCatalog.Data;

public class LibraryCatalogContext : IdentityDbContext<ApplicationUser>
{
    public LibraryCatalogContext(DbContextOptions<LibraryCatalogContext> options)
        : base(options)
    {
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var entries =  ChangeTracker.Entries()
            .Where(e => e.Entity is Book or Author && 
                        (e.State == EntityState.Added || e.State == EntityState.Modified));

        foreach (var entry in entries)
        {
            var now = DateTime.Now;
            if (entry.State == EntityState.Added)
            {
                entry.Property("CreatedAt").CurrentValue = now;
            }
            else
            {
                entry.Property("UpdatedAt").CurrentValue = now;
            }
        }
        return await base.SaveChangesAsync(cancellationToken);
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
       
        builder.Entity<Book>().HasQueryFilter(b => !b.IsDeleted);
        builder.Entity<Author>().HasQueryFilter(a => !a.IsDeleted);
    }
    
    public DbSet<Author> Authors { get; set; }
    public DbSet<Book> Books { get; set; }
}