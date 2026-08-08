using LibraryCatalog.Models;

namespace LibraryCatalog.Repositories;

public interface IFavouriteBookRepository
{
    Task<List<Book>> GetFavoritesByUserIdAsync(string userId);
    
    Task<bool> IsFavouriteBookAsync(string userId , int bookId);

    Task AddFavouriteAsync(string userId, int bookId);
    
    Task RemoveFavouriteAsync(string userId, int bookId);
}