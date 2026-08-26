using LibraryCatalog.Models;
using LibraryCatalog.Models.BookDTO;

namespace LibraryCatalog.Services;

public interface IBookService
{
    public Task<ServiceResult<GetBookDto>> CreateAsync(CreateBookDto dto);
    public Task<ServiceResult<PagedResult<GetBookDto>>> GetAllAsync(int pageNumber, int pageSize);
    public Task<ServiceResult<List<GetBookDto>>> GetByAuthorNameAsync(string authorName);
    public Task<ServiceResult<GetBookDto>> GetByIdAsync(int id);
    public Task<ServiceResult<bool>> UpdateAsync(int id, UpdateBookDto dto);
    public Task<ServiceResult<bool>> DeleteAsync(int id);
}