using LibraryCatalog.Data;
using LibraryCatalog.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LibraryCatalog.Repositories;

public class BookRepository : IBookRepository
{
    private readonly LibraryCatalogContext _context;
    private readonly ILogger<BookRepository> _logger;
    
    public BookRepository(LibraryCatalogContext context ,  ILogger<BookRepository> logger)
    {
        _context = context;
        _logger = logger;   
    }

    public async Task<List<Book>> GetAllAsync()
    => await  _context.Books.Include(b => b.Author)
                              .ToListAsync();
    
    
    public async Task<Book?> GetByIdAsync(int id) 
        => await _context.Books
            .AsNoTracking()
            .Include(b => b.Author)
            .FirstOrDefaultAsync(b => b.Id == id);

    public async Task AddAsync(Book book)
    {
        _context.Books.Add(book);
        await _context.SaveChangesAsync();
        _logger.LogInformation($"Book created: {book.Title} (Id: {book.Id})" , book.Title , book.Id);
    }

    public async Task UpdateAsync(Book book)
    {
        _context.Books.Update(book);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var book = await _context.Books.FindAsync(id);
        if (book is not null)
        {
            
           book.IsDeleted = true;
           book.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            _logger.LogInformation($"Book deleted: {book.Title} (Id: {book.Id})");
        }
        else
        {
            _logger.LogWarning($"Attempted to delete non-existent book: {book.Title} (Id: {book.Id})");
        }
    }
}