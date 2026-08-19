using LibraryCatalog.Data;
using LibraryCatalog.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LibraryCatalog.Repositories;

public class BookRepository : IBookRepository
{
    private readonly IDbContextFactory<LibraryCatalogContext> _factory;
    private readonly LibraryCatalogContext _dbContext;
    private readonly ILogger<BookRepository> _logger;
    
    public BookRepository(IDbContextFactory<LibraryCatalogContext> factory ,  ILogger<BookRepository> logger, LibraryCatalogContext dbContext)
    {
        _factory = factory;
        _logger = logger;   
        _dbContext = dbContext;
    }

    public async Task<List<Book>> GetAllAsync()
    {
        await using var context = await _factory.CreateDbContextAsync();
        return await context.Books
            .Include(b => b.Author)
            .ToListAsync();
    }

    public async Task<Book?> GetByIdAsync(int id)
    {
        await using var context = await _factory.CreateDbContextAsync();
        return await context.Books
            .Include(b => b.Author)
            .FirstOrDefaultAsync(b => b.Id == id);
    }
    
    public async Task<Book?> GetByContextByIdAsync(int id)
    {
        return await _dbContext.Books
            .Include(b => b.Author)
            .FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task<Book?> GetByIdIncludingDeletedAsync(int id)
    {
        await using var context = await _factory.CreateDbContextAsync();
        return await context.Books
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task AddAsync(Book book)
    {
        await using var context = await _factory.CreateDbContextAsync();
        var author = await context.Authors.FirstOrDefaultAsync(a => a.Id == book.AuthorId);
        if(author is null)
            throw new Exception("Author not found");
        context.Books.Add(book);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Book book)
    {
        await using var context = await _factory.CreateDbContextAsync();
        context.Books.Update(book);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        await using var context = await _factory.CreateDbContextAsync();
        var book = await context.Books.FindAsync(id);
        if (book is not null)
        {
            book.IsDeleted = true;
            book.UpdatedAt = DateTime.UtcNow;
            await context.SaveChangesAsync();
        }
    }

    public async Task<List<Book>> GetByAuthorIdAsync(int authorId)
    {
        await using var context = await _factory.CreateDbContextAsync();
        return await context.Books
            .Where(b => b.AuthorId == authorId)
            .ToListAsync();
    }
}