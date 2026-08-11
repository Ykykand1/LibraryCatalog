using LibraryCatalog.Data;
using LibraryCatalog.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LibraryCatalog.Repositories;

public class BookRepository : IBookRepository
{
    private readonly IDbContextFactory<LibraryCatalogContext> _context;
    private readonly ILogger<BookRepository> _logger;
    
    public BookRepository(IDbContextFactory<LibraryCatalogContext> context ,  ILogger<BookRepository> logger)
    {
        _context = context;
        _logger = logger;   
    }

    public async Task<List<Book>> GetAllAsync()
    {
        await using var context = await _context.CreateDbContextAsync();
        return await context.Books
            .Include(b => b.Author)
            .ToListAsync();
    }

    public async Task<Book?> GetByIdAsync(int id)
    {
        await using var context = await _context.CreateDbContextAsync();
        return await context.Books
            .Include(b => b.Author)
            .FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task<Book?> GetByIdIncludingDeletedAsync(int id)
    {
        await using var context = await _context.CreateDbContextAsync();
        return await context.Books
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task AddAsync(Book book)
    {
        await using var context = await _context.CreateDbContextAsync();
        context.Books.Add(book);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Book book)
    {
        await using var context = await _context.CreateDbContextAsync();
        context.Books.Update(book);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        await using var context = await _context.CreateDbContextAsync();
        var book = await context.Books.FindAsync(id);
        if (book is not null)
        {
            book.IsDeleted = true;
            book.UpdatedAt = DateTime.UtcNow;
            await context.SaveChangesAsync();
        }
    }
}