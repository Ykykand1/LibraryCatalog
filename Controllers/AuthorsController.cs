using LibraryCatalog.Models;
using LibraryCatalog.Models.AuthorDTO;
using LibraryCatalog.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace LibraryCatalog.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthorsController : ControllerBase
{
    private readonly IAuthorRepository _authorRepository;

    public AuthorsController(IAuthorRepository authorRepository)
    {
        _authorRepository = authorRepository;
    }

    [HttpGet("all-authors")]
    public async Task<ActionResult<List<GetAuthorDto>>> GetAll()
    {
        var authors = await _authorRepository.GetAllAsync();
        var result = new List<GetAuthorDto>();
        foreach (var author in authors)
        {
            var dtoAuthor = new GetAuthorDto
            {
                Id = author.Id,
                Name = author.Name,
                CreatedAt = author.CreatedAt,
                UpdatedAt = author.UpdatedAt
            };
            result.Add(dtoAuthor);
        }
        return Ok(result);
    }

    [HttpGet("author/{id}")]
    public async Task<ActionResult<GetAuthorDto>> GetById(int id)
    {
        var author = await _authorRepository.GetByIdAsync(id);
        if (author is null)
            return NotFound();

        var dtoAuthor = new GetAuthorDto
        {
            Id = author.Id,
            Name = author.Name,
            CreatedAt = author.CreatedAt,
            UpdatedAt = author.UpdatedAt
        };
        return Ok(dtoAuthor);
    }
    

    [HttpPost("create-author")]
    public async Task<ActionResult> Create([FromBody] CreateAuthorDto authorDto)
    {
        var author = new Author
        {
           Name = authorDto.Name,
           CreatedAt = DateTime.UtcNow,
           UpdatedAt = DateTime.UtcNow,
           IsDeleted = false,
        };
        
        await _authorRepository.AddAsync(author);

        var response = new GetAuthorDto
        {
            Id = author.Id,
            Name = author.Name,
            CreatedAt = author.CreatedAt,
            UpdatedAt = author.UpdatedAt
        };
        
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpPut("update/{id}")]
    public async Task<ActionResult> Update(int id, [FromBody] UpdateAuthorDto authorDto)
    {
        var existingAuthor = await _authorRepository.GetByIdAsync(id);
        if (existingAuthor is null)
            return NotFound();
        
        existingAuthor.Name = authorDto.Name;
        existingAuthor.UpdatedAt = DateTime.UtcNow;

        await _authorRepository.UpdateAsync(existingAuthor);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        var existing = await _authorRepository.GetByIdAsync(id);
        if (existing is null)
            return NotFound();

        await _authorRepository.DeleteAsync(id);
        return NoContent();
    }
}