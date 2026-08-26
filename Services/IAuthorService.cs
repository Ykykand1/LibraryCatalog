using LibraryCatalog.Models.AuthorDTO;
using LibraryCatalog.Models.BookDTO;

namespace LibraryCatalog.Services;

public interface IAuthorService
{
    public Task<ServiceResult<GetAuthorDto>> CreateAsync(CreateAuthorDto dto);
    
    public Task<ServiceResult<GetAuthorDto>> GetByIdAsync(int id);
    
    public Task<ServiceResult<List<GetAuthorDto>>> GetAllAsync();
    
    public Task<ServiceResult<bool>> UpdateAsync(int id, UpdateAuthorDto dto);
    
    public Task<ServiceResult<bool>> DeleteAsync(int id);

}