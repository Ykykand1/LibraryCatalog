using LibraryCatalog.Models;
using LibraryCatalog.Models.AuthorDTO;
using LibraryCatalog.Repositories;

namespace LibraryCatalog.Services;

public class AuthorService : IAuthorService
{
    private readonly Repositories.IAuthorRepository _authorService;
    public AuthorService(Repositories.IAuthorRepository authorService)
    {
        _authorService = authorService;
    }

    public async Task<ServiceResult<GetAuthorDto>> CreateAsync(CreateAuthorDto dto)
    {
        var author = new Author
        {
            Name = dto.Name,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            IsDeleted = false
        };
        await _authorService.AddAsync(author);

        var response = new GetAuthorDto
        {
            Id = author.Id,
            Name = author.Name,
            CreatedAt = author.CreatedAt,
            UpdatedAt = author.UpdatedAt
        };
        
        return ServiceResult<GetAuthorDto>.Ok(response);
    }

    public async Task<ServiceResult<GetAuthorDto>> GetByIdAsync(int id)
    {
        var author = await _authorService.GetByIdAsync(id);
        if (author is null)
            return ServiceResult<GetAuthorDto>.Fail($"Autori me id {id} nuk ekziston");

        var response = new GetAuthorDto
        {
            Id = author.Id,
            Name = author.Name,
            CreatedAt = author.CreatedAt,
            UpdatedAt = author.UpdatedAt
        };
        
        return ServiceResult<GetAuthorDto>.Ok(response);
    }

    public async Task<ServiceResult<List<GetAuthorDto>>> GetAllAsync()
    {
        var authors = await _authorService.GetAllAsync();
        var list = new List<GetAuthorDto>();

        foreach (var author in authors)
        {
            list.Add(new GetAuthorDto
            {
                Id = author.Id,
                Name = author.Name,
                CreatedAt = author.CreatedAt,
                UpdatedAt = author.UpdatedAt
            });
        }
        return ServiceResult<List<GetAuthorDto>>.Ok(list);
    }

    public async Task<ServiceResult<bool>> UpdateAsync(int id, UpdateAuthorDto dto)
    {
        var existingAuthor = await _authorService.GetByIdAsync(id);
        if (existingAuthor is null)
            return ServiceResult<bool>.Fail($"Autori me id {id} nuk ekziston");

        existingAuthor.Name = dto.Name;
        existingAuthor.UpdatedAt = DateTime.UtcNow;

        return ServiceResult<bool>.Ok(true);
    }

    public async Task<ServiceResult<bool>> DeleteAsync(int id)
    {
        var existingAuthor = await _authorService.GetByIdAsync(id);
        
        if (existingAuthor is null)
            return ServiceResult<bool>.Fail($"Autori me id {id} nuk ekziton");
        
        await _authorService.DeleteAsync(existingAuthor.Id);
        
        return ServiceResult<bool>.Ok(true);
    }
}