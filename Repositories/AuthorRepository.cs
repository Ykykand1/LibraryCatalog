using Microsoft.EntityFrameworkCore;
using LibraryCatalog.Data;
using LibraryCatalog.Models;

namespace LibraryCatalog.Repositories;

public class AuthorRepository : IAuthorRepository
{
    private readonly IDbContextFactory<LibraryCatalogContext> _context;
    public AuthorRepository(IDbContextFactory<LibraryCatalogContext> context)
    {
        _context = context;
    }
    
    public async Task<List<Author>> GetAllAsync()
    {
        await using var context = await _context.CreateDbContextAsync();
        return await context.Authors
            .Include(a => a.Books)
            .ToListAsync();
    }

    public async Task<Author?> GetByIdAsync(int id)
    {
        await using var context = await _context.CreateDbContextAsync();
        return await context.Authors
            .Include(a => a.Books)
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task AddAsync(Author author)
    {
        await using var context = await _context.CreateDbContextAsync();
        context.Authors.Add(author);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Author author)
    {
        await using var context = await _context.CreateDbContextAsync();
        context.Authors.Update(author);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        await using var context = await _context.CreateDbContextAsync();
        var author = await context.Authors
            .Include(a => a.Books)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (author is not null)
        {
            var activeBooks = author.Books.Count(b => !b.IsDeleted);
            if (activeBooks > 0)
            {
                throw new InvalidOperationException(
                    $"Cannot delete author '{author.Name}' - {activeBooks} book(s) refer to this author.");
            }

            author.IsDeleted = true;
            author.UpdatedAt = DateTime.UtcNow;
            await context.SaveChangesAsync();
        }
    }

    public async Task<Author?> GetByNameAsync(string name)
    {
        await using var context = await _context.CreateDbContextAsync();
        return await context.Authors
                //kthen objektin e pare me emrin e dhene
            .FirstOrDefaultAsync(a => a.Name.ToLower() == name.ToLower());
    }
    
}   