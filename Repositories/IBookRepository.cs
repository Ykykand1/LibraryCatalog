using LibraryCatalog.Models;

namespace LibraryCatalog.Repositories;

public interface IBookRepository
{
    //merr te gjitha librat
    Task<List<Book>> GetAllAsync();
    //merr librin sipas id
    Task<Book?> GetByIdAsync(int id);
    //shton nje liber
    Task AddAsync(Book book);
    //perditeson te dhenat e librit
    Task UpdateAsync(Book book);
    //fshine nje liber sipas id
    Task DeleteAsync(int id);
    //kthen librat e autorit sipas id se autorit
    Task<List<Book>> GetByAuthorIdAsync(int authorId);
    //kthen librat me kontekst
    Task<Book?> GetByContextByIdAsync(int id);
    //kthen librat e fq aktuale dhe nmr total te librave 
    Task<(List<Book> Books , int TotalCount)> GetPagedAsync(int pageNumber, int pageSize);
}