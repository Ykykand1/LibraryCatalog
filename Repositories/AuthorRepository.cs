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
            if (author.Books.Any(b => b.IsDeleted))
            {
                throw new InvalidOperationException(
                    $"Cannot delete author '{author.Name}' - {author.Books.Count(b => !b.IsDeleted)} book(s) refered to this author.");
            }
            _context.Authors.Remove(author);
            await _context.SaveChangesAsync();
        }
    }
}