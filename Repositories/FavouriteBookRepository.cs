using LibraryCatalog.Data;
using LibraryCatalog.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryCatalog.Repositories;

public class FavouriteBookRepository : IFavouriteBookRepository
{
    private readonly LibraryCatalogContext _context;

    public FavouriteBookRepository(LibraryCatalogContext context)
    {
        _context = context;
    }
    
    public async Task<List<Book>> GetFavoritesByUserIdAsync(string userId)
    //kontrollojme id e userit specifik
    => await  _context.FavouriteBooks.Where(b => b.UserId == userId)
        //marrim librat
        .Include(b => b.Book)
        //kthen cdo favourite ne book
        .Select(b => b.Book!)   
        .ToListAsync();
    
    public async Task<bool> IsFavouriteBookAsync(string userId, int bookId)
    => await _context.FavouriteBooks
            //kontrollojme nqs perputhen te dyja id : user dhe book
    .Where(b => b.UserId == userId && b.BookId == bookId)
            //kthen true nqs ka perndryshe false
    .AnyAsync();

    public async Task AddFavouriteAsync(string userId, int bookId)
    {
        _context.FavouriteBooks.Add(new FavouriteBook
        {
            BookId = bookId,
            UserId = userId,
            CreatedAt  = DateTime.UtcNow,
        });
        
        await _context.SaveChangesAsync();
    }

    public async Task RemoveFavouriteAsync(string userId, int bookId)
    {
        var favouriteBook = await _context.FavouriteBooks.FirstOrDefaultAsync(b => b.UserId == userId && b.BookId == bookId);
        if (favouriteBook is not null)
        {
            _context.FavouriteBooks.Remove(favouriteBook);
            await _context.SaveChangesAsync();
        }
    }
}