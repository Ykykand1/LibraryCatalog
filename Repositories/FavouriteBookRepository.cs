using LibraryCatalog.Data;
using LibraryCatalog.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryCatalog.Repositories;

public class FavouriteBookRepository : IFavouriteBookRepository
{
    private readonly IDbContextFactory<LibraryCatalogContext> _context;

    public FavouriteBookRepository(IDbContextFactory<LibraryCatalogContext> context)
    {
        _context = context;
    }
    
    public async Task<List<Book>> GetFavoritesByUserIdAsync(string userId)
    {
        await using var context = await _context.CreateDbContextAsync();
        return await context.FavouriteBooks
            .Where(f => f.UserId == userId)
            .Include(f => f.Book)
            .Select(f => f.Book!)
            .ToListAsync();
    }

    public async Task<bool> IsFavouriteBookAsync(string userId, int bookId)
    {
        await using var context = await _context.CreateDbContextAsync();
        return await context.FavouriteBooks
            .AnyAsync(f => f.UserId == userId && f.BookId == bookId);
    }

    public async Task AddFavouriteAsync(string userId, int bookId)
    {
        await using var context = await _context.CreateDbContextAsync();
        context.FavouriteBooks.Add(new FavouriteBook
        {
            BookId = bookId,
            UserId = userId,
            CreatedAt = DateTime.UtcNow,
        });
        await context.SaveChangesAsync();
    }

    public async Task RemoveFavouriteAsync(string userId, int bookId)
    {
        await using var context = await _context.CreateDbContextAsync();
        var favouriteBook = await context.FavouriteBooks
            .FirstOrDefaultAsync(f => f.UserId == userId && f.BookId == bookId);

        if (favouriteBook is not null)
        {
            context.FavouriteBooks.Remove(favouriteBook);
            await context.SaveChangesAsync();
        }
    }
}