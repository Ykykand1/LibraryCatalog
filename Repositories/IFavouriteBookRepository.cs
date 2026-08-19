using LibraryCatalog.Models;

namespace LibraryCatalog.Repositories;

public interface IFavouriteBookRepository
{
    //shfaqim preferencat e userit sipas id se tij
    Task<List<Book>> GetFavoritesByUserIdAsync(string userId);
    //kontrollojme nqs nje liber eshte e preferuar nga useri
    Task<bool> IsFavouriteBookAsync(string userId , int bookId);
    //shtojme nje liber te preferuar
    Task AddFavouriteAsync(string userId, int bookId);
    //fshijm enje liber te preferuar
    Task RemoveFavouriteAsync(string userId, int bookId);
}