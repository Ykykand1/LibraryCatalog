using Microsoft.EntityFrameworkCore;
using LibraryCatalog.Data;
using LibraryCatalog.Models;

namespace LibraryCatalog.Repositories;

public class AuthorRepository : IAuthorRepository
{
    private readonly LibraryCatalogContext _context;
    public AuthorRepository(LibraryCatalogContext context)
    {
        _context = context;
    }
    
    public async Task<List<Author>> GetAllAsync()
    => await _context.Authors.Include(a => a.Books)
        .ToListAsync();
    
    public async Task<Author?>  GetByIdAsync(int id)
    => await _context.Authors.Include(a => a.Books)
    .FirstOrDefaultAsync(a => a.Id == id);

    public async Task AddAsync(Author author)
    {
        _context.Authors.Add(author);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Author author)
    {
        _context.Authors.Update(author);
        await _context.SaveChangesAsync();
    }
    
    
    public async Task DeleteAsync(int id)
    {
        var author = await _context.Authors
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
            author.UpdatedAt =  DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
    }
}